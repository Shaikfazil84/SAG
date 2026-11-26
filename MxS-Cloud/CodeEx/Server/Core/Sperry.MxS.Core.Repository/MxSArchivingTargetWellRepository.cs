using DocumentFormat.OpenXml.InkML;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.ASA;
using Sperry.MxS.Core.Common.Models.Comms;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Repository
{
    public class MxSArchivingTargetWellRepository : IMxSArchivingTargetWellRepository
    {
        private readonly ILogger _logger;
        private readonly MxSArchiveDBConnectionInfo _mxSArchiveDBConnectionInfo;
        private readonly int RETRY_COUNT = 3;
        private static readonly object _lock = new object();

        public MxSArchivingTargetWellRepository(ILoggerFactory loggerFactory, MxSArchiveDBConnectionInfo mxSArchiveDBConnectionInfo)
        {
            _logger = loggerFactory.CreateLogger<MxSArchivingTargetWellRepository>();
            _mxSArchiveDBConnectionInfo = mxSArchiveDBConnectionInfo;
        }

        public bool WellExistsInArchive(Guid wellId, string insiteWellId = null)
        {
            try
            {
                MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo = new MxSDatabaseConnectionInfo
                {
                    ConnectionString = _mxSArchiveDBConnectionInfo.ConnectionString
                };

                using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                {
                    // Check by GUID first
                    bool existsById = context.Well.Any(w => w.Id == wellId);

                    // Also check by InsiteWellId if provided (prevents unique index violation)
                    if (!string.IsNullOrEmpty(insiteWellId))
                    {
                        bool existsByInsiteId = context.Well.Any(w => w.InsiteWellId == insiteWellId);

                        if (existsByInsiteId && !existsById)
                        {
                            _logger.LogCritical($"[WellExistsInArchive] UNIQUE INDEX CONFLICT - Different well with same InsiteWellId already exists, WellId: {wellId}, InsiteWellId: '{insiteWellId}'");
                        }

                        return existsById || existsByInsiteId;
                    }

                    return existsById;
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, $"[WellExistsInArchive] ERROR - WellId: {wellId}, Exception: {ex.Message}");
            }
            return false;
        }

        public bool SaveSourceWellDataToTargetDatabase(Well well)
        {
            lock (_lock)
            {
                _logger.LogCritical($"[SaveToArchive] START - WellId: {well?.Id}, WellName: '{well?.Name}'");
                Stopwatch sw = Stopwatch.StartNew();

                bool isSaveSuccessful = false;
                Exception exception = null;

                for (int i = 0; i < RETRY_COUNT; i++)
                {
                    try
                    {
                        MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo = new MxSDatabaseConnectionInfo
                        {
                            ConnectionString = _mxSArchiveDBConnectionInfo.ConnectionString
                        };

                        using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                        {
                            if (well != null)
                            {
                                // Check if well already exists using simple query (no includes)

                                bool wellExists = WellExistsInArchive(well.Id, well.InsiteWellId);
                                if (wellExists)
                                {
                                    sw.Stop();
                                    _logger.LogCritical($"[SaveToArchive] SKIPPED - Well already exists in archive, WellId: {well.Id}, WellName: '{well.Name}', Time: {sw.ElapsedMilliseconds}ms");
                                    return true; // Return true since well is already archived
                                }

                                // Handle OdisseusToolCodeSections
                                foreach (var toolCodeSection in well.OdisseusToolCodeSections)
                                {
                                    toolCodeSection.CreatedBy = toolCodeSection.CreatedBy ?? "MXSArchiveServer";
                                    toolCodeSection.LastEditedBy = toolCodeSection.LastEditedBy ?? "MXSArchiveServer";
                                    if (toolCodeSection != null)
                                    {
                                        toolCodeSection.OdisseusToolCodeParams = null;
                                    }
                                }

                                // Handle ObservatoryStations - prevent duplicate key violation
                                int obsStationHandled = 0;
                                foreach (var run in well.Runs)
                                {
                                    foreach (var solution in run.Solutions)
                                    {
                                        if (solution.ObservatoryStation != null)
                                        {
                                            ObservatoryStation existingStation = context.ObservatoryStation
                                                .FirstOrDefault(s => s.Name.Equals(solution.ObservatoryStation.Name));

                                            if (existingStation != null)
                                            {
                                                if (existingStation.Id == solution.ObservatoryStation.Id)
                                                {
                                                    // Same ID - just null out the navigation property
                                                    solution.ObservatoryStation = null;
                                                }
                                                else
                                                {
                                                    // Different ID but same name - use existing station's ID
                                                    solution.ObservatoryStationId = existingStation.Id;
                                                    solution.ObservatoryStation = null;
                                                }
                                            }
                                            else
                                            {
                                                // Station doesn't exist - add it first
                                                context.ObservatoryStation.Add(solution.ObservatoryStation);
                                                context.SaveChanges();
                                                solution.ObservatoryStation = null;
                                            }
                                            obsStationHandled++;
                                        }
                                    }
                                }

                                _logger.LogCritical($"[SaveToArchive] OBSERVATORY STATIONS HANDLED - WellId: {well.Id}, Count: {obsStationHandled}");

                                // Deduplicate entities - same pattern as SaveArchiveWellToMainDB
                                int ruleResponseCount = 0;
                                int actionResultCount = 0;
                                int rulesResponseCount = 0;
                                
                                HashSet<Guid> seenRuleResponseIds = new HashSet<Guid>();
                                HashSet<Guid> seenActionResultIds = new HashSet<Guid>();
                                HashSet<Guid> seenRulesResponseIds = new HashSet<Guid>();
                                
                                foreach (var run in well.Runs)
                                {
                                    if (run.RawSurveys != null)
                                    {
                                        foreach (var rawSurvey in run.RawSurveys)
                                        {
                                            if (rawSurvey.CorrectedSurvey != null)
                                            {
                                                var correctedSurvey = rawSurvey.CorrectedSurvey;
                                                
                                                if (correctedSurvey.MaxSurveyRuleSetResponse != null)
                                                {
                                                    var ruleResponses = correctedSurvey.MaxSurveyRuleSetResponse.ToList();
                                                    foreach (var ruleResponse in ruleResponses)
                                                    {
                                                        if (seenRuleResponseIds.Contains(ruleResponse.Id))
                                                        {
                                                            correctedSurvey.MaxSurveyRuleSetResponse.Remove(ruleResponse);
                                                            ruleResponseCount++;
                                                        }
                                                        else
                                                        {
                                                            seenRuleResponseIds.Add(ruleResponse.Id);
                                                            
                                                            if (ruleResponse.ActionResults != null)
                                                            {
                                                                var actionResults = ruleResponse.ActionResults.ToList();
                                                                foreach (var actionResult in actionResults)
                                                                {
                                                                    if (seenActionResultIds.Contains(actionResult.Id))
                                                                    {
                                                                        ruleResponse.ActionResults.Remove(actionResult);
                                                                        actionResultCount++;
                                                                    }
                                                                    else
                                                                    {
                                                                        seenActionResultIds.Add(actionResult.Id);
                                                                    }
                                                                }
                                                            }
                                                            
                                                            if (ruleResponse.RulesResponse != null)
                                                            {
                                                                var rulesResponses = ruleResponse.RulesResponse.ToList();
                                                                foreach (var rulesResponseItem in rulesResponses)
                                                                {
                                                                    if (seenRulesResponseIds.Contains(rulesResponseItem.Id))
                                                                    {
                                                                        ruleResponse.RulesResponse.Remove(rulesResponseItem);
                                                                        rulesResponseCount++;
                                                                    }
                                                                    else
                                                                    {
                                                                        seenRulesResponseIds.Add(rulesResponseItem.Id);
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                                
                                _logger.LogCritical($"[SaveToArchive] CLEANUP - RuleResponses: {ruleResponseCount}, ActionResults: {actionResultCount}, RulesResponse: {rulesResponseCount}, WellId: {well.Id}");

                                // Mark well as archived
                                well.Archived = true;
                                
                                // Add the well
                                context.Add(well);
                                
                                // Check for entities that already exist in archive database - AFTER context.Add()
                                
                                // 1. Handle MaxSurveyRuleResponse duplicates
                                var ruleResponseEntries = context.ChangeTracker.Entries()
                                    .Where(e => e.State == EntityState.Added && e.Entity.GetType().Name == "MaxSurveyRuleResponse")
                                    .ToList();
                                
                                if (ruleResponseEntries.Any())
                                {
                                    var ruleResponseIds = ruleResponseEntries
                                        .Select(e => (Guid)e.Entity.GetType().GetProperty("Id").GetValue(e.Entity))
                                        .ToList();
                                    
                                    var existingRuleResponseIds = context.Set<MaxSurveyRuleResponse>()
                                        .Where(r => ruleResponseIds.Contains(r.Id))
                                        .Select(r => r.Id)
                                        .ToList();
                                    
                                    if (existingRuleResponseIds.Any())
                                    {
                                        _logger.LogCritical($"[SaveToArchive] DB CONFLICT - {existingRuleResponseIds.Count} MaxSurveyRuleResponse entities already exist, detaching, WellId: {well.Id}");
                                        
                                        int detachedCount = 0;
                                        foreach (var entry in ruleResponseEntries)
                                        {
                                            var id = (Guid)entry.Entity.GetType().GetProperty("Id").GetValue(entry.Entity);
                                            if (existingRuleResponseIds.Contains(id))
                                            {
                                                entry.State = EntityState.Unchanged;
                                                detachedCount++;
                                            }
                                        }
                                        _logger.LogCritical($"[SaveToArchive] DETACHED - Type: MaxSurveyRuleResponse, Count: {detachedCount}, WellId: {well.Id}");
                                    }
                                }
                                
                                // 2. Handle MaxSurveyActionResult duplicates - THIS FIXES THE PRIMARY KEY ERROR!
                                var actionResultEntries = context.ChangeTracker.Entries()
                                    .Where(e => e.State == EntityState.Added && e.Entity.GetType().Name == "MaxSurveyActionResult")
                                    .ToList();
                                
                                if (actionResultEntries.Any())
                                {
                                    var actionResultIds = actionResultEntries
                                        .Select(e => (Guid)e.Entity.GetType().GetProperty("Id").GetValue(e.Entity))
                                        .ToList();
                                    
                                    var existingActionResultIds = context.Set<MaxSurveyActionResult>()
                                        .Where(r => actionResultIds.Contains(r.Id))
                                        .Select(r => r.Id)
                                        .ToList();
                                    
                                    if (existingActionResultIds.Any())
                                    {
                                        _logger.LogCritical($"[SaveToArchive] DB CONFLICT - {existingActionResultIds.Count} MaxSurveyActionResult entities already exist (FIXING ERROR 005e67e0-ab83-41ee-9c93-87115a3e73d4!), detaching, WellId: {well.Id}");
                                        
                                        int detachedActionResultCount = 0;
                                        foreach (var entry in actionResultEntries)
                                        {
                                            var id = (Guid)entry.Entity.GetType().GetProperty("Id").GetValue(entry.Entity);
                                            if (existingActionResultIds.Contains(id))
                                            {
                                                entry.State = EntityState.Unchanged;
                                                detachedActionResultCount++;
                                            }
                                        }
                                        _logger.LogCritical($"[SaveToArchive] DETACHED - Type: MaxSurveyActionResult, Count: {detachedActionResultCount}, WellId: {well.Id}");
                                    }
                                }
                                
                                int rows = context.SaveChanges();
                                isSaveSuccessful = rows > 0;

                                sw.Stop();
                                _logger.LogCritical($"[SaveToArchive] END - WellId: {well.Id}, WellName: '{well.Name}', Success: {isSaveSuccessful}, Rows: {rows}, Time: {sw.ElapsedMilliseconds}ms");

                                return isSaveSuccessful;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        if (i == 0)
                        {
                            exception = ex;
                        }

                        string innerMsg = ex.InnerException?.Message ?? "No inner exception";
                        string innerInnerMsg = ex.InnerException?.InnerException?.Message ?? "No inner-inner exception";

                        _logger.LogCritical(ex, $"[SaveToArchive] ERROR - WellId: {well?.Id}, Attempt: {i + 1}/{RETRY_COUNT}, Exception: {ex.Message}, InnerException: {innerMsg}, InnerInnerException: {innerInnerMsg}");
                    }
                }

                sw.Stop();
                _logger.LogCritical($"[SaveToArchive] FAILED - WellId: {well?.Id}, Time: {sw.ElapsedMilliseconds}ms");

                return isSaveSuccessful;
            }
        }

        public bool DeleteWellInTargetDatabse(Well well)
        {
            {
                Exception exception = null;
                for (int i = 0; i < RETRY_COUNT; i++)
                {
                    MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo = new MxSDatabaseConnectionInfo
                    {
                        ConnectionString = _mxSArchiveDBConnectionInfo.ConnectionString
                    };
                    try
                    {
                        using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                        {
                            context.Remove(well);
                            int rowsAffected = context.SaveChanges();
                            return rowsAffected > 0;
                        }
                    }
                    catch (Exception ex)
                    {
                        if (i == 0)
                            exception = ex;
                        _logger.LogCritical(0, ex, $"Delete Error on Removing well Time:");
                    }
                }
                if (exception != null)
                {
                    throw exception;
                }

                return false;
            }
        }

        public bool ForceDeleteWellsInArchive(DateTime cutOffDateTime)
        {
            bool isDeleted = false;
            List<Guid> failedWell = new List<Guid>();
            while (true)
            {
                MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo = new MxSDatabaseConnectionInfo
                {
                    ConnectionString = _mxSArchiveDBConnectionInfo.ConnectionString
                };
                Well well = GetWellFromArchiveDatabase(Guid.Empty, cutOffDateTime, failedWell);
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        if (well != null)
                        {
                            context.Remove(well);
                            int rowsAffected = context.SaveChanges();
                        }
                        else
                        {
                            _logger.LogCritical("ForceDelete- WellsDeletionCompletedInArchiveDB");
                            isDeleted = true;
                            break;
                        }
                    }
                    ;
                }
                catch (Exception ex)
                {
                    _logger.LogCritical(ex, $"Exception occured while force deleting the wells in target Database{well?.Id}");
                    failedWell.Add(well.Id);
                }
            }
            return isDeleted;
        }

        public Well GetWellFromArchiveDatabase(Guid wellId, DateTime? cutOffDateTime = null, List<Guid> failedWellIds = null)
        {
            _logger.LogCritical($"[GetArchiveWell] START - WellId: {wellId}");
            Stopwatch sw = Stopwatch.StartNew();

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo = new MxSDatabaseConnectionInfo
                    {
                        ConnectionString = _mxSArchiveDBConnectionInfo.ConnectionString
                    };
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        context.Database.SetCommandTimeout(600);

                        IQueryable<Well> query = context.Well;

                        if (wellId != Guid.Empty)
                        {
                            query = query.Where(well => well.Id == wellId);
                        }
                        else if (cutOffDateTime.HasValue)
                        {
                            query = query.Where(well => well.LastEditedTime > cutOffDateTime.Value && (failedWellIds == null || !failedWellIds.Contains(well.Id)));
                        }
                        else
                        {
                            return null;
                        }

                        Well well = query
                            .Include(well => well.Waypoints)
                            .Include(well => well.OdisseusToolCodeSections).ThenInclude(item => item.OdisseusToolCodeParams)
                            .Include(well => well.Runs).ThenInclude(item => item.Solutions).ThenInclude(item => item.ASAPreconditionRules)
                            .Include(well => well.Runs).ThenInclude(item => item.Solutions).ThenInclude(item => item.ASARules)
                            .Include(well => well.Runs).ThenInclude(item => item.Solutions).ThenInclude(item => item.PlanSurveys)
                            .Include(well => well.Runs).ThenInclude(item => item.Solutions).ThenInclude(item => item.ObservatoryStation)
                            .Include(well => well.Runs).ThenInclude(item => item.ShortSurveys)
                            .Include(well => well.Runs).ThenInclude(item => item.RawSurveys).ThenInclude(item => item.CorrectedSurvey)
                            .Include(well => well.Runs).ThenInclude(item => item.RawSurveys).ThenInclude(item => item.CorrectedSurvey.BgsDataPoints)
                            .Include(well => well.Runs).ThenInclude(item => item.RawSurveys).ThenInclude(item => item.CorrectedSurvey.Values)
                            .Include(well => well.Runs).ThenInclude(item => item.RawSurveys).ThenInclude(item => item.CorrectedSurvey.UncertaintyValues)
                            .Include(well => well.Runs).ThenInclude(item => item.RawSurveys).ThenInclude(item => item.CorrectedSurvey.MaxSurveyRuleSetResponse).ThenInclude(item => item.ActionResults)
                            .Include(well => well.Runs).ThenInclude(item => item.RawSurveys).ThenInclude(item => item.CorrectedSurvey.MaxSurveyRuleSetResponse).ThenInclude(item => item.RulesResponse)
                            .FirstOrDefault();

                        UpdateInternalWellData(well);

                        sw.Stop();
                        _logger.LogCritical($"[GetArchiveWell] END - WellId: {wellId}, Found: {well != null}, Time: {sw.ElapsedMilliseconds}ms");
                        return well;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogCritical(ex, $"[GetArchiveWell] ERROR - WellId: {wellId}, Attempt: {i + 1}/{RETRY_COUNT}, Exception: {ex.Message}");
                }
            }

            sw.Stop();
            _logger.LogCritical($"[GetArchiveWell] FAILED - WellId: {wellId}, Time: {sw.ElapsedMilliseconds}ms");
            return null;
        }

        public List<Well> GetArchiveWells()
        {
            try
            {
                MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo = new MxSDatabaseConnectionInfo
                {
                    ConnectionString = _mxSArchiveDBConnectionInfo.ConnectionString
                };

                using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                {
                    return context.Well.ToList();
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical(0, ex, "Exception in GetArchiveWells");
            }
            return new List<Well>();
        }

        public int GetArchiveWellCount()
        {
            try
            {
                MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo = new MxSDatabaseConnectionInfo
                {
                    ConnectionString = _mxSArchiveDBConnectionInfo.ConnectionString
                };

                using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                {
                    return context.Well.Count();
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical(0, ex, "Exception in GetArchiveWellCount");
            }
            return 0;
        }

        private void UpdateInternalWellData(Well well)
        {
            if (well != null)
            {
                well.UpdateObservatoryStationToSameReference();
                well.UpdateToolCodeParamsToSameReference();
                well.UpdatePreConditionToSameReference();
            }
        }
    }
}
