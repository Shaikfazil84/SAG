using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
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
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Repository
{
    public class MxSArchivingSourceWellRepository : IMxSArchivingSourceWellRepository
    {
        private readonly ILogger _logger;
        private readonly MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo;
        private readonly int RETRY_COUNT = 3;
        private readonly IMxSWellRepository _mxSWellRepository;
        private static readonly object _lock = new object();
        public MxSArchivingSourceWellRepository(ILoggerFactory loggerFactory, MxSDatabaseConnectionInfo mxSDatabaseConnectionInfo, IMxSWellRepository mxSWellRepository)
        {
            _logger = loggerFactory.CreateLogger<MxSArchivingSourceWellRepository>();
            _mxSDatabaseConnectionInfo = mxSDatabaseConnectionInfo;
            _mxSWellRepository = mxSWellRepository;
        }

        public Well GetWellWithIncludes(DateTime cutOffDateTime, List<Guid> failedWellIds = null)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        // First, get the list of well IDs that match the criteria
                        List<Guid> eligibleWellIds = context.Well
                            .Where(well => well.LastEditedTime < cutOffDateTime &&
                                           (failedWellIds == null || !failedWellIds.Contains(well.Id)))
                            .OrderBy(well => well.LastEditedTime) // Process oldest first
                            .Select(well => well.Id)
                            .ToList();

                        if (!eligibleWellIds.Any())
                        {
                            _logger.LogCritical("[GetWellWithIncludes] No more wells to process");
                            return null;
                        }

                        // Take the first well ID from the list
                        Guid wellIdToProcess = eligibleWellIds.First();

                        _logger.LogCritical($"[GetWellWithIncludes] Found {eligibleWellIds.Count} eligible wells, processing WellId: {wellIdToProcess}");

                        // Now fetch that specific well with all its includes
                        Well well = context.Well
                            .Where(w => w.Id == wellIdToProcess)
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

                        if (well != null)
                        {
                            UpdateInternalWellData(well);
                        }
                        return well;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(ex, $"Error on Getting Well, attempt {i + 1}/{RETRY_COUNT}");
                }
            }

            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public Well GetWellById(Guid wellId)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        Well well = context.Well
                            .Where(w => w.Id == wellId)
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

                        if (well != null)
                        {
                            UpdateInternalWellData(well);
                        }
                        return well;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(ex, $"Error getting Well by ID: {wellId}");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }
        public bool DeleteWellInSourceDatabseCutoff(Well well)
        {
            {
                Exception exception = null;
                for (int i = 0; i < RETRY_COUNT; i++)
                {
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
        public bool DeleteWellInSourceDatabse(Well well)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    // Reload well using existing GetWellById method
                    Well wellToDelete = GetWellById(well.Id);

                    if (wellToDelete == null)
                    {
                        return true;
                    }

                    // Delete in fresh context
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        context.Remove(wellToDelete);
                        int rowsAffected = context.SaveChanges();
                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(ex, $"Error deleting well {well.Id}, attempt {i + 1}/{RETRY_COUNT}");

                    if (i == RETRY_COUNT - 1)
                    {
                        break;
                    }
                }
            }

            if (exception != null)
            {
                _logger.LogCritical($"Failed to delete well {well.Id} after {RETRY_COUNT} retries");
                throw exception;
            }

            return false;
        }

        public bool ForceDeleteWellsInSourceDB(DateTime cutOffDateTime)
        {
            _logger.LogCritical($"[ForceDeleteWell] Deletion Started - CutoffDate: {cutOffDateTime:yyyy-MM-dd HH:mm:ss}");
            bool isDeleted = false;
            List<Guid> failedWell = new List<Guid>();
            int deletedCount = 0;
            int totalAttempts = 0;

            while (true)
            {
                Well well = GetWellWithIncludes(cutOffDateTime, failedWell);
                totalAttempts++;

                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        if (well != null)
                        {
                            context.Remove(well);
                            int rowsAffected = context.SaveChanges();

                            if (rowsAffected > 0)
                            {
                                deletedCount++;
                                _logger.LogCritical($"[ForceDeleteWell] Successfully deleted WellId: {well.Id}, Progress: {deletedCount} deleted, {failedWell.Count} failed");
                            }
                        }
                        else
                        {
                            _logger.LogCritical($"[ForceDeleteWell] Deletion Completed - TotalDeleted: {deletedCount}, TotalFailed: {failedWell.Count}, TotalAttempts: {totalAttempts}");
                            isDeleted = true;
                            break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogCritical(ex, $"Exception on force deleting the wells in Source Database{well?.Id}");
                    _logger.LogCritical($"FailedWellCount-{failedWell?.Count}");
                    _logger.LogCritical(ex, $"[ForceDeleteWell] Exception deleting WellId: {well?.Id}, FailedWellCount: {failedWell?.Count + 1}");
                    failedWell.Add(well.Id);
                }
            }

            _logger.LogCritical($"[ForceDeleteWell] Deletion Ended - Summary: {deletedCount} wells deleted, {failedWell.Count} wells failed, {totalAttempts} total attempts");
            return isDeleted;
        }

        public bool SaveArchiveWellToMainDB(Well archiveWell)
        {
            lock (_lock)
            {
            _logger.LogCritical($"[SaveArchiveWell] START - WellId: {archiveWell?.Id}");
            Stopwatch sw = Stopwatch.StartNew();
            
            int rowsAffected = 0;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        Well existingWell = context.Well.Where(well => well.Id == archiveWell.Id).FirstOrDefault();
                        if (existingWell != null)
                        {
                            sw.Stop();
                            _logger.LogCritical($"[SaveArchiveWell] EXISTS - WellId: {archiveWell.Id}, Time: {sw.ElapsedMilliseconds}ms");
                            return false;
                        }
                        else
                        {
                            archiveWell.Archived = false;
                            int obsStationCount = 0;
                            int ruleResponseCount = 0;
                            int actionResultCount = 0;
                            int rulesResponseCount = 0;
                            int bgsDataPointCount = 0;
                            int valuesCount = 0;
                            int uncertaintyValuesCount = 0;
                            
                            HashSet<Guid> seenRuleResponseIds = new HashSet<Guid>();
                            HashSet<Guid> seenActionResultIds = new HashSet<Guid>();
                            HashSet<Guid> seenRulesResponseIds = new HashSet<Guid>();
                            HashSet<Guid> seenBgsDataPointIds = new HashSet<Guid>();
                            HashSet<Guid> seenValuesIds = new HashSet<Guid>();
                            HashSet<Guid> seenUncertaintyValuesIds = new HashSet<Guid>();

                            foreach (var toolCodeSection in archiveWell.OdisseusToolCodeSections)
                            {
                                toolCodeSection.CreatedBy = toolCodeSection.CreatedBy ?? "MXSArchiveServer";
                                toolCodeSection.LastEditedBy = toolCodeSection.LastEditedBy ?? "MXSArchiveServer";
                                if (toolCodeSection != null)
                                {
                                    toolCodeSection.OdisseusToolCodeParams = null;
                                }
                            }

                            foreach (var run in archiveWell.Runs)
                            {
                                foreach (var solution in run.Solutions)
                                {
                                    if (solution.ObservatoryStation != null)
                                    {
                                        solution.ObservatoryStation = null;
                                        obsStationCount++;
                                    }
                                }
                                
                                if (run.RawSurveys != null)
                                {
                                    foreach (var rawSurvey in run.RawSurveys)
                                    {
                                        if (rawSurvey.CorrectedSurvey != null)
                                        {
                                            var correctedSurvey = rawSurvey.CorrectedSurvey;
                                            
                                            if (correctedSurvey.BgsDataPoints != null)
                                            {
                                                var bgsDataPoints = correctedSurvey.BgsDataPoints.ToList();
                                                foreach (var bgsDataPoint in bgsDataPoints)
                                                {
                                                    if (seenBgsDataPointIds.Contains(bgsDataPoint.Id))
                                                    {
                                                        correctedSurvey.BgsDataPoints.Remove(bgsDataPoint);
                                                        bgsDataPointCount++;
                                                    }
                                                    else
                                                    {
                                                        seenBgsDataPointIds.Add(bgsDataPoint.Id);
                                                    }
                                                }
                                            }
                                            
                                            if (correctedSurvey.Values != null)
                                            {
                                                var values = correctedSurvey.Values.ToList();
                                                foreach (var value in values)
                                                {
                                                    if (seenValuesIds.Contains(value.Id))
                                                    {
                                                        correctedSurvey.Values.Remove(value);
                                                        valuesCount++;
                                                    }
                                                    else
                                                    {
                                                        seenValuesIds.Add(value.Id);
                                                    }
                                                }
                                            }
                                            
                                            if (correctedSurvey.UncertaintyValues != null)
                                            {
                                                var uncertaintyValues = correctedSurvey.UncertaintyValues.ToList();
                                                foreach (var uncertaintyValue in uncertaintyValues)
                                                {
                                                    if (seenUncertaintyValuesIds.Contains(uncertaintyValue.Id))
                                                    {
                                                        correctedSurvey.UncertaintyValues.Remove(uncertaintyValue);
                                                        uncertaintyValuesCount++;
                                                    }
                                                    else
                                                    {
                                                        seenUncertaintyValuesIds.Add(uncertaintyValue.Id);
                                                    }
                                                }
                                            }
                                            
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
                            
                            _logger.LogCritical($"[SaveArchiveWell] CLEANUP - ObsStations: {obsStationCount}, RuleResponses: {ruleResponseCount}, ActionResults: {actionResultCount}, RulesResponse: {rulesResponseCount}, BgsDataPoints: {bgsDataPointCount}, Values: {valuesCount}, UncertaintyValues: {uncertaintyValuesCount}, WellId: {archiveWell.Id}");
                            
                            context.Well.Add(archiveWell);
                            
                            var ruleResponseEntries = context.ChangeTracker.Entries()
                                .Where(e => e.State == EntityState.Added && e.Entity.GetType().Name == "MaxSurveyRuleResponse")
                                .ToList();
                            
                            if (ruleResponseEntries.Any())
                            {
                                var ruleResponseIds = ruleResponseEntries
                                    .Select(e => (Guid)e.Entity.GetType().GetProperty("Id").GetValue(e.Entity))
                                    .ToList();
                                
                                var existingIds = context.Set<MaxSurveyRuleResponse>()
                                    .Where(r => ruleResponseIds.Contains(r.Id))
                                    .Select(r => r.Id)
                                    .ToList();
                                
                                if (existingIds.Any())
                                {
                                    _logger.LogCritical($"[SaveArchiveWell] DATABASE CONFLICT DETECTED - {existingIds.Count} MaxSurveyRuleResponse entities already exist in main DB, detaching to prevent duplicate insert, WellId: {archiveWell.Id}");
                                    
                                    int detachedCount = 0;
                                    foreach (var entry in ruleResponseEntries)
                                    {
                                        var id = (Guid)entry.Entity.GetType().GetProperty("Id").GetValue(entry.Entity);
                                        if (existingIds.Contains(id))
                                        {
                                            entry.State = EntityState.Unchanged;
                                            detachedCount++;
                                        }
                                    }
                                    _logger.LogCritical($"[SaveArchiveWell] DETACHED EXISTING ENTITIES - Type: MaxSurveyRuleResponse, Count: {detachedCount}, WellId: {archiveWell.Id}");
                                }
                            }
                            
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
                                    _logger.LogCritical($"[SaveArchiveWell] DB CONFLICT - {existingActionResultIds.Count} MaxSurveyActionResult entities already exist in main DB, detaching, WellId: {archiveWell.Id}");
                                    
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
                                    _logger.LogCritical($"[SaveArchiveWell] DETACHED - Type: MaxSurveyActionResult, Count: {detachedActionResultCount}, WellId: {archiveWell.Id}");
                                }
                            }
                            
                            rowsAffected = context.SaveChanges();
                            
                            sw.Stop();
                            _logger.LogCritical($"[SaveArchiveWell] END - WellId: {archiveWell.Id}, Rows: {rowsAffected}, Time: {sw.ElapsedMilliseconds}ms");
                            return rowsAffected > 0;
                        }
                    }
                }
                catch (Exception ex)
                {
                    string innerMsg = ex.InnerException?.Message ?? "No inner exception";
                    string innerInnerMsg = ex.InnerException?.InnerException?.Message ?? "No inner-inner exception";
                    _logger.LogCritical(ex, $"[SaveArchiveWell] ERROR - WellId: {archiveWell?.Id}, Attempt: {i + 1}/{RETRY_COUNT}, Exception: {ex.Message}, InnerException: {innerMsg}, InnerInnerException: {innerInnerMsg}");
                }
            }
            
            sw.Stop();
            _logger.LogCritical($"[SaveArchiveWell] FAILED - WellId: {archiveWell?.Id}, Time: {sw.ElapsedMilliseconds}ms");
            return rowsAffected > 0;
            } // end lock
        }

        private void UpdateInternalWellData(Well well)
        {
            if (well != null)
            {
                well.MappedAppUsers = _mxSWellRepository.GetAppUsersMappedToWell(well.Id).Data;
                well.UpdateObservatoryStationToSameReference();
                well.UpdateToolCodeParamsToSameReference();
                well.UpdatePreConditionToSameReference();
            }
        }

        public int GetWellCountForArchiving(DateTime cutOffDateTime)
        {
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        int count = context.Well.Count(well => well.LastEditedTime < cutOffDateTime);
                        return count;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogCritical(ex, $"Error getting well count for archiving, attempt {i + 1}/{RETRY_COUNT}");
                }
            }
            return 0;
        }
    }
}
