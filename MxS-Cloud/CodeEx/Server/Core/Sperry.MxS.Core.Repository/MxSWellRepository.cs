using System.Linq.Expressions;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models.Comms;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Interfaces;
using Microsoft.AspNetCore.Http;
using Sperry.MxS.Core.Common.Models.Security;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models.Surveys;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Models.Odisseus;
using Newtonsoft.Json.Linq;
using System.Text;
using Sperry.MxS.Core.Common.Models.JsonDiff;
using Sperry.MxS.Core.Common.Helper;

namespace Sperry.MxS.Core.Repository
{
    public class MxSWellRepository : IMxSWellRepository
    {
        private readonly ILogger _logger;
        private readonly IMxSAppUserRepository _appUserRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IMxSClientRealtimeservice _clientRealtimeservice;
        private readonly MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo;
        private readonly IMxSResourceGroupRepository _resourceGroupRepository;
        private readonly IMxSExportImportRepository _exportImportrepository;
        private readonly int RETRY_COUNT = 3;
        private static object _lock = new object();

        public MxSWellRepository(ILoggerFactory loggerFactory,
                                    MxSDatabaseConnectionInfo mxSDatabaseConnectionInfo,
                                    IMxSClientRealtimeservice mxSClientRealtimeservice,
                                    IHttpContextAccessor httpContextAccessor,
                                    IMxSAppUserRepository appUserRepository,
                                    IMxSResourceGroupRepository resourceGroupRepository,
                                    IMxSExportImportRepository exportImportrepository)
        {
            _logger = loggerFactory.CreateLogger<MxSWellRepository>();
            _appUserRepository = appUserRepository;
            _httpContextAccessor = httpContextAccessor;
            _clientRealtimeservice = mxSClientRealtimeservice;
            _resourceGroupRepository = resourceGroupRepository;
            _mxSDatabaseConnectionInfo = mxSDatabaseConnectionInfo;
            _exportImportrepository = exportImportrepository;
        }

        public List<Well> GetWell(Expression<Func<Well, bool>> where)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<Well> wells = context.Well.Where(where).ToList();
                        return wells;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on Getting Well");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public bool DeleteWell(Well well)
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

        public int GetWellCount()
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        int count = context.Well.Count();
                        return count;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting well count");
                }

            }
            if (exception != null)
            {
                throw exception;
            }
            return 0;
        }

        public Well GetWellInfo(Guid wellId)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        Well? well = context.Well.FirstOrDefault(w => w.Id == wellId && !w.Deleted);
                        return well;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, $"Error on getting Well Information with Id {wellId}");
                }

            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public List<Well> GetWells(Expression<Func<Well, bool>> where)
        {
            Exception exception = null;
            for (int i = 0; i < 3; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<Well> wells = context.Well.Where(where).ToList();
                        return wells;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting Well Information");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public Well GetWellWithIncludes(Expression<Func<Well, bool>> where)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {

                        Well well = context.Well.Where(where)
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

                        return well;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, $"Error on Getting Well");
                }

            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public bool UpdateWell(WellUpdates wellToUpdate)
        {
            // Shares _lock with SaveWell so webhook-driven updates can't race a manual save on the same well
            lock (_lock)
            {
            _logger.LogInformation($"Update well called");
            bool isSaveSuccessful = false;
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        if (wellToUpdate != null)
                        {
                            // Begin a transaction to ensure atomicity
                            using (var transaction = context.Database.BeginTransaction())
                            {
                                try
                                {
                                    List<object> listToDelete = new List<object>();
                                    List<object> listToAdd = new List<object>();
                                    foreach (ChangeInfo entity in wellToUpdate.EntitiesToDelete)
                                    {
                                        PropertyNameHelper.NameToTypeDict.TryGetValue(entity.Path, out Type type);
                                        listToDelete.Add(JsonConvert.DeserializeObject(entity.OldValue, type));
                                    }

                                    foreach (ChangeInfo entity in wellToUpdate.EntitiesToAdd)
                                    {
                                        PropertyNameHelper.NameToTypeDict.TryGetValue(entity.Path, out Type type);
                                        object entityToAdd = JsonConvert.DeserializeObject(entity.NewValue, type);
                                        if (entityToAdd != null)
                                        {
                                            entityToAdd.UpdateBaseProperties(RequestInfoHelper.GetEmailFromContextAccessor(_httpContextAccessor), true);
                                            // Added this code to Handle Observatory Stations
                                            if (entityToAdd is Run)
                                            {
                                                Run runEntity = entityToAdd as Run;
                                                foreach (Solution solution in runEntity.Solutions)
                                                {
                                                    solution.ObservatoryStation = null;
                                                }
                                                listToAdd.Add(runEntity);
                                                continue;
                                            }
                                            if (entityToAdd is Solution)
                                            {
                                                Solution solution = entityToAdd as Solution;
                                                solution.ObservatoryStation = null;
                                                listToAdd.Add(solution);
                                                continue;
                                            }
                                            listToAdd.Add(entityToAdd);
                                        }
                                    }

                                    context.RemoveRange(listToDelete);
                                    context.AddRange(listToAdd);
                                    int rows = context.SaveChanges();
                                    isSaveSuccessful = UpdateFromQuery(wellToUpdate.UpdateQuerys, context);

                                    // Commit transaction only if everything succeeds
                                    transaction.Commit();

                                    //Well wellToCache = GetWellWithIncludes(well => well.Id == wellToUpdate.WellId);
                                    //_clientRealtimeservice.BroadcastWellState(wellToCache.Id, wellToCache, MxSUpdateActionType.Save);
                                    //if (broadcastWellChange)
                                    //{
                                    //    _clientRealtimeservice.BroadcastWellChange(wellToCache.Id, saveCallerEnum);
                                    //}
                                    return isSaveSuccessful;
                                }
                                catch
                                {
                                    // Rollback transaction on any error
                                    transaction.Rollback();
                                    throw;
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, $"Error on Saving Well");
                }
            }

            if (exception != null)
            {
                throw exception;
            }
            return isSaveSuccessful;
            }
        }

        public bool SaveWell(Well wellToSave, MxSSaveCallerEnum saveCallerEnum = MxSSaveCallerEnum.Client, bool broadcastWellChange = true, bool isUpdateSurveys = false, bool isBroadcast = false)
        {
            lock (_lock)
            {
                _logger.LogCritical($"Save well called for {wellToSave.Name}");
                bool isNewWell = false;
                bool isSaveSuccessful = false;
                Exception exception = null;
                for (int i = 0; i < RETRY_COUNT; i++)
                {
                    try
                    {
                        using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                        {
                            if (wellToSave != null)
                            {
                                Well existingWell = GetWellWithIncludes(well => well.Id == wellToSave.Id);
                                if (existingWell != null)
                                {
                                    wellToSave.AddForeignKey();

                                    JObject existingData = existingWell.GetJObject(true);
                                    JObject newData = wellToSave.GetJObject(true);

                                    List<ChangeInfo> changes = GetJsonChanges(existingData, newData);

                                    List<object> listToDelete = new List<object>();
                                    List<object> listToAdd = new List<object>();

                                    List<ChangeInfo> entitiesToDelete = changes.Where(a => a.ChangeType == ChangeType.Delete).ToList();
                                    foreach (ChangeInfo entity in entitiesToDelete)
                                    {
                                        PropertyNameHelper.NameToTypeDict.TryGetValue(entity.Path, out Type type);
                                        listToDelete.Add(JsonConvert.DeserializeObject(entity.OldValue, type));
                                    }

                                    List<ChangeInfo> entitiesToAdd = changes.Where(a => a.ChangeType == ChangeType.Add).ToList();
                                    foreach (ChangeInfo entity in entitiesToAdd)
                                    {
                                        PropertyNameHelper.NameToTypeDict.TryGetValue(entity.Path, out Type type);
                                        object entityToAdd = JsonConvert.DeserializeObject(entity.NewValue, type);
                                        if (entityToAdd != null)
                                        {
                                            //entityToAdd.UpdateBaseProperties(RequestInfoHelper.GetEmailFromContextAccessor(_httpContextAccessor), true);
                                            // Added this code to Handle Observatory Stations
                                            if (entityToAdd is Run runEntity)
                                            {
                                                foreach (Solution solution in runEntity.Solutions)
                                                {
                                                    solution.ObservatoryStation = null;
                                                }
                                                listToAdd.Add(runEntity);
                                                continue;
                                            }
                                            if (entityToAdd is Solution solutionEntity)
                                            {
                                                solutionEntity.ObservatoryStation = null;
                                                listToAdd.Add(solutionEntity);
                                                continue;
                                            }
                                            listToAdd.Add(entityToAdd);
                                        }
                                    }

                                    List<ChangeInfo> entitiesToUpdate = changes.Where(a => a.ChangeType == ChangeType.Update).ToList();
                                    List<string> updateQuery = GetSQLUpdateQueries(entitiesToUpdate);

                                    context.RemoveRange(listToDelete);
                                    context.AddRange(listToAdd);
                                    int rows = context.SaveChanges();

                                    isSaveSuccessful = UpdateFromQuery(updateQuery, context);
                                }
                                else
                                {
                                    isNewWell = true;
                                    wellToSave.AddForeignKey();
                                    //  TODO:Kiran P = It is Temporary Solution
                                    foreach (var toolCodeSection in wellToSave.OdisseusToolCodeSections)
                                    {
                                        toolCodeSection.CreatedBy = toolCodeSection.CreatedBy ?? "MXSServer";
                                        toolCodeSection.LastEditedBy = toolCodeSection.LastEditedBy ?? "MXSServer";
                                        if (toolCodeSection != null)
                                        {
                                            toolCodeSection.OdisseusToolCodeParams = null;
                                        }
                                    }

                                    foreach (var run in wellToSave.Runs)
                                    {
                                        foreach (var solution in run.Solutions)
                                        {
                                            if (solution.ObservatoryStation != null)
                                            {
                                                solution.ObservatoryStation = null;
                                            }
                                        }
                                    }
                                    //wellToSave.UpdateBaseProperties(RequestInfoHelper.GetEmailFromContextAccessor(_httpContextAccessor), true);
                                    context.Add(wellToSave);

                                    int rows = context.SaveChanges();
                                    isSaveSuccessful = rows > 0;
                                }

                                if (isBroadcast)
                                {
                                    _clientRealtimeservice.BroadcastWellState(wellToSave.Id, MxSUpdateActionType.Save);
                                    if (broadcastWellChange)
                                    {
                                        _clientRealtimeservice.BroadcastWellChange(wellToSave.Id, saveCallerEnum);
                                    }
                                }
                                if (isNewWell && wellToSave.CreatedBy.Equals("SurveyQC", StringComparison.OrdinalIgnoreCase))
                                {
                                    _clientRealtimeservice.BroadcastNewWellStatus(wellToSave.Name);
                                }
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
                        _logger.LogCritical(0, ex, $"Error on Saving Well");
                    }
                }

                if (exception != null)
                {
                    throw exception;
                }
                return isSaveSuccessful;
            }

        }

        public bool SaveWellFromTransfer(Well wellToSave)
        {
            lock (_lock)
            {
                _logger.LogCritical($"Save well from transfer called for {wellToSave.Name}");
                bool isSaveSuccessful = false;
                Exception exception = null;
                for (int i = 0; i < RETRY_COUNT; i++)
                {
                    try
                    {
                        using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                        {
                            if (wellToSave != null)
                            {
                                Well existingWell = GetWellWithIncludes(well => well.Id == wellToSave.Id);
                                if (existingWell != null)
                                {
                                    context.Remove(existingWell);
                                    context.SaveChanges();
                                }

                                //  TODO:Kiran P = It is Temporary Solution
                                foreach (var toolCodeSection in wellToSave.OdisseusToolCodeSections)
                                {
                                    toolCodeSection.CreatedBy = toolCodeSection.CreatedBy ?? "MXSServer";
                                    toolCodeSection.LastEditedBy = toolCodeSection.LastEditedBy ?? "MXSServer";
                                    if (toolCodeSection != null)
                                    {
                                        toolCodeSection.OdisseusToolCodeParams = null;
                                    }
                                }

                                // Handled ObservatorySttions
                                foreach (var run in wellToSave.Runs)
                                {
                                    foreach (var solution in run.Solutions)
                                    {
                                        if (solution.ObservatoryStation != null)
                                        {
                                            ObservatoryStation existingStation = context.ObservatoryStation.FirstOrDefault(s => s.Name.Equals(solution.ObservatoryStation.Name));
                                            if (existingStation != null)
                                            {
                                                if (existingStation.Id == solution.ObservatoryStation.Id)
                                                {
                                                    if (!existingStation.IsEqual(solution.ObservatoryStation))
                                                    {
                                                        context.ObservatoryStation.Update(solution.ObservatoryStation);
                                                        solution.ObservatoryStation = null;
                                                    }
                                                    solution.ObservatoryStation = null;
                                                }
                                                else
                                                {
                                                    solution.ObservatoryStationId = existingStation.Id;
                                                    solution.ObservatoryStation = null;
                                                }
                                            }
                                            else
                                            {
                                                context.ObservatoryStation.Add(solution.ObservatoryStation);
                                                solution.ObservatoryStation = null;
                                            }
                                            int rowsAffected = context.SaveChanges();
                                        }
                                    }
                                }

                                wellToSave.AddForeignKey();

                                context.Add(wellToSave);
                                int rows = context.SaveChanges();
                                isSaveSuccessful = rows > 0;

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
                        _logger.LogCritical(0, ex, $"Error on Transfering Well");
                    }
                }

                if (exception != null)
                {
                    throw exception;
                }
                return isSaveSuccessful;
            }
        }

        public bool SaveWellOnly(Well wellToSave, MxSSaveCallerEnum saveCallerEnum = MxSSaveCallerEnum.Client, bool broadcastWellChange = true, bool isBroadcast = false)
        {
            _logger.LogCritical($"Save well only called for {wellToSave.Name}");
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        Well existingWell = context.Well.FirstOrDefault(i => i.Id == wellToSave.Id);
                        if (existingWell == null)
                        {
                            context.Well.Add(wellToSave);
                        }
                        else
                        {
                            context.Well.Update(wellToSave);
                        }
                        //wellToSave.CompareAndUpdateBaseProperties(existingWell, RequestInfoHelper.GetEmailFromContextAccessor(_httpContextAccessor));
                        wellToSave.UpdateBaseProperties(RequestInfoHelper.GetEmailFromContextAccessor(_httpContextAccessor));
                        int rowsAffected = context.SaveChanges();
                        UpdateInternalWellData(wellToSave);
                        if (isBroadcast)
                        {
                            if (broadcastWellChange)
                            {
                                _clientRealtimeservice.BroadcastWellOnlyUpdate(wellToSave, saveCallerEnum);
                            }
                            _clientRealtimeservice.BroadcastWellState(wellToSave.Id, MxSUpdateActionType.Save);
                        }

                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, $"Error on Saving Well");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;
        }

        public ResultObject<List<AppUser>> GetAppUsersMappedToWell(Guid wellId)
        {
            ResultObject<List<AppUser>> result = new ResultObject<List<AppUser>>();
            List<ResourceGroup> resources = _resourceGroupRepository.GetResourcesByWell(wellId).ToList();
            if (resources == null || !resources.Any())
            {
                result.AddMessage("No well resource found");
                result.Data = null;
                result.Success = false;
            }
            else
            {
                List<AppUser> internalAppUsers = _appUserRepository.GetAppUser(MxSUserType.Internal);
                List<AppUser> appUsersMappedtoWell = resources.Select(r => r.AppUser).ToList();
                appUsersMappedtoWell.RemoveAll(x => internalAppUsers.Exists(a => a.Id == x.Id));
                result.Data = appUsersMappedtoWell;
                result.Success = true;
            }
            return result;
        }

        #region Private

        private bool UpdateFromQuery(List<string> updateQuery, MxSDBContext context)
        {
            try
            {
                if (updateQuery.Count > 0)
                {
                    int rowsAffected = 0;
                    foreach (string query in updateQuery)
                    {
                        rowsAffected += context.Database.ExecuteSqlRaw(query);
                    }
                    return rowsAffected > 0;
                }
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogCritical(0, ex, $"Error on Updating Well From Query");
                throw;
            }
        }

        private List<ChangeInfo> GetJsonChanges(JObject existingData, JObject newData)
        {
            List<ChangeInfo> changes = new List<ChangeInfo>();
            CompareJsonObjects(existingData, newData, "Well", changes);
            return changes;
        }

        private void CompareJsonObjects(JObject existingData, JObject newData, string currentPath, List<ChangeInfo> changes, bool checkId = false)
        {
            if (checkId)
            {
                Guid existingDataId = existingData.Value<Guid>("Id");
                Guid newDataId = newData.Value<Guid>("Id");

                if (existingDataId != newDataId)
                {
                    changes.Add(new ChangeInfo(currentPath.Split('.').Last(), ChangeType.Delete, existingData.ToString(), "", existingDataId));
                    changes.Add(new ChangeInfo(currentPath.Split('.').Last(), ChangeType.Add, "", newData.ToString(), existingDataId));
                    return;
                }
            }

            foreach (var property in newData.Properties())
            {
                string propertyName = property.Name;
                IgnorePropertiesHelper.ByProperty.TryGetValue(currentPath.Split('.').Last(), out List<string> value);
                if (!propertyName.Equals("State") && !propertyName.Equals("$id") && !propertyName.Equals("$ref") && !value.Contains(propertyName))
                {
                    string propertyPath = string.IsNullOrEmpty(currentPath) ? propertyName : currentPath + "." + propertyName;

                    if (existingData.TryGetValue(propertyName, out JToken value1))
                    {
                        JToken value2 = property.Value;

                        if (value1.Type == JTokenType.Null && value2.Type == JTokenType.Object)
                        {
                            changes.Add(new ChangeInfo(propertyPath.Split('.').Last(), ChangeType.Add, "", property.Value.ToString(), property.Value.Value<Guid>("Id")));
                        }
                        else if (value1.Type == JTokenType.Object && value2.Type == JTokenType.Null)
                        {
                            changes.Add(new ChangeInfo(propertyPath.Split('.').Last(), ChangeType.Delete, value1.ToString(), "", value1.Value<Guid>("Id")));
                        }
                        else if (!JToken.DeepEquals(value1, value2))
                        {
                            if (value2.Type == JTokenType.Object && value1.Type == JTokenType.Object)
                            {
                                CompareJsonObjects((JObject)value1, (JObject)value2, propertyPath, changes, true);
                            }
                            else if (value2.Type == JTokenType.Array && value1.Type == JTokenType.Array)
                            {
                                CompareJsonArrays((JArray)value1, (JArray)value2, propertyPath, changes);
                            }
                            else if (value2.Type == JTokenType.Date && (value1.Type == JTokenType.Date || value1.Type == JTokenType.Null))
                            {
                                string d1 = value1.ToString();
                                string d2 = value2.ToString();
                                if (d1 != d2)
                                {
                                    DateTime date2 = Convert.ToDateTime(value2);
                                    changes.Add(new ChangeInfo(propertyPath, ChangeType.Update, value1.ToString(), date2.ToString("MM-dd-yyyy HH:mm:ss.fff"), newData.Value<Guid>("Id")));
                                }
                            }
                            else if (propertyName == "LastEditedBy" && (value2.Type == JTokenType.Null || value2.ToString() == ""))
                            {
                                changes.Add(new ChangeInfo(propertyPath, ChangeType.Update, value1.ToString(), RequestInfoHelper.GetEmailFromContextAccessor(_httpContextAccessor), newData.Value<Guid>("Id")));
                            }
                            else
                            {
                                changes.Add(new ChangeInfo(propertyPath, ChangeType.Update, value1.ToString(), value2.ToString(), newData.Value<Guid>("Id")));
                            }
                        }
                    }
                    else
                    {
                        changes.Add(new ChangeInfo(propertyPath.Split('.').Last(), ChangeType.Add, "", property.Value.ToString(), property.Value.Value<Guid>("Id")));
                    }
                }
            }
        }

        private void CompareJsonArrays(JArray arr1, JArray arr2, string currentPath, List<ChangeInfo> changes)
        {
            Dictionary<Guid, JToken> dict = new Dictionary<Guid, JToken>();

            foreach (JToken item2 in arr2)
            {
                Guid id = item2.Value<Guid>("Id");
                dict[id] = item2;
            }

            foreach (JToken item1 in arr1)
            {
                Guid id = item1.Value<Guid>("Id");

                if (dict.TryGetValue(id, out JToken item2))
                {
                    if (item1.Type == JTokenType.Object && item2.Type == JTokenType.Object)
                    {
                        CompareJsonObjects((JObject)item1, (JObject)item2, currentPath, changes);
                    }
                    else if (item1.Type == JTokenType.Array && item2.Type == JTokenType.Array)
                    {
                        CompareJsonArrays((JArray)item1, (JArray)item2, currentPath, changes);
                    }
                    else if (!JToken.DeepEquals(item1, item2))
                    {
                        if (item2 == null)
                        {
                            changes.Add(new ChangeInfo(currentPath.Split('.').Last(), ChangeType.Delete, item1.ToString(), "", id));
                        }
                        else
                        {
                            changes.Add(new ChangeInfo(currentPath, ChangeType.Update, item1.ToString(), item2.ToString(), id));
                        }
                    }

                    dict.Remove(id);
                }
                else
                {
                    changes.Add(new ChangeInfo(currentPath.Split('.').Last(), ChangeType.Delete, item1.ToString(), "", id));
                }
            }

            foreach (JToken item2 in dict.Values)
            {
                changes.Add(new ChangeInfo(currentPath.Split('.').Last(), ChangeType.Add, "", item2.ToString(), item2.Value<Guid>("Id")));
            }
        }

        private List<string> GetSQLUpdateQueries(List<ChangeInfo> changeInfos)
        {
            List<string> queries = new List<string>();
            Dictionary<string, List<ChangeInfo>> tableBasedChangeInfos = new Dictionary<string, List<ChangeInfo>>();

            foreach (ChangeInfo changeInfo in changeInfos)
            {
                string[] pathSplit = changeInfo.Path.Split('.');
                string tableName = "Well";

                if (pathSplit.Length > 1)
                {
                    PropertyNameHelper.PropertyToTableName.TryGetValue(pathSplit[pathSplit.Length - 2], out tableName);
                }

                string key = tableName + "|" + changeInfo.Id.ToString();

                if (tableBasedChangeInfos.TryGetValue(key, out List<ChangeInfo> existingChangeInfos))
                {
                    existingChangeInfos.Add(changeInfo);
                }
                else
                {
                    tableBasedChangeInfos[key] = new List<ChangeInfo> { changeInfo };
                }
            }

            foreach (KeyValuePair<string, List<ChangeInfo>> table in tableBasedChangeInfos)
            {
                string[] keySplit = table.Key.Split('|');
                string tableName = keySplit[0];

                StringBuilder queryBuilder = new StringBuilder();
                queryBuilder.Append($"UPDATE [{tableName}] SET ");

                List<string> updateStatements = new List<string>();

                foreach (ChangeInfo changeInfo in table.Value)
                {
                    string value = changeInfo.NewValue;

                    if (value == "")
                    {
                        value = "NULL";
                    }
                    else
                    {
                        value = value.Replace("'", "''").Replace("{", "{{").Replace("}", "}}");
                        value = $"'{value}'";
                    }

                    updateStatements.Add($"[{changeInfo.Path.Split('.').Last()}] = {value}");
                }

                if (!IgnorePropertiesHelper.ByTable.TryGetValue(tableName, out List<string> ignoredProperties))
                {
                    ignoredProperties = new List<string>();
                }

                //if (!ignoredProperties.Contains("LastEditedBy"))
                //{
                //    updateStatements.Add($"[LastEditedBy] = '{RequestInfoHelper.GetEmailFromContextAccessor(_httpContextAccessor)}'");
                //}

                //if (!ignoredProperties.Contains("LastEditedTime"))
                //{
                //    updateStatements.Add($"[LastEditedTime] = '{DateTime.UtcNow:MM-dd-yyyy HH:mm:ss}'");
                //}

                queryBuilder.Append(string.Join(", ", updateStatements));
                queryBuilder.Append($" WHERE [Id] = '{keySplit[1]}';");

                queries.Add(queryBuilder.ToString());
            }

            return queries;
        }

        private void UpdateInternalWellData(Well well)
        {
            if (well != null)
            {
                well.MappedAppUsers = GetAppUsersMappedToWell(well.Id).Data;
                well.UpdateObservatoryStationToSameReference();
                well.UpdateToolCodeParamsToSameReference();
                well.UpdatePreConditionToSameReference();
                // AddChartsData(well);
                GetExportImportTemplateName(well);
            }
        }

        private void AddChartsData(Well well)
        {
            //if (well != null || !well.Runs.Any())
            //{
            //    List<CorrectedSurvey> correctedSurveys = well.GetCorrectedSurveys().Where(item => IsProcessedSurvey(item)).ToList();
            //    well.ChartsData = _chartsService.GetChartData(correctedSurveys);
            //}
        }

        private bool IsProcessedSurvey(CorrectedSurvey survey, bool includeShorSurveys = false)
        {
            bool result = survey.RawSurvey != null
                        && survey.SurveyStatus != MxSSurveyStatus.Error
                        && survey.SurveyStatus != MxSSurveyStatus.WaitObs
                        && survey.SurveyStatus != MxSSurveyStatus.WaitObsOver5Minutes
                        && survey.SurveyStatus != MxSSurveyStatus.WaitObsOver10Minutes
                        && survey.SurveyStatus != MxSSurveyStatus.WaitObsOver20Minutes;
            if (!includeShorSurveys)
            {
                result = result
                         && survey.RawSurvey.Depth > 0
                         && survey.SurveyStatus != MxSSurveyStatus.New;
            }

            return result;
        }

        private void GetExportImportTemplateName(Well well)
        {
            if (well.ImportTemplateId != Guid.Empty || well.ExportTemplateId != Guid.Empty)
            {
                well.ImportTemplateName = _exportImportrepository.GetImportTemplateName(well.ImportTemplateId);
                well.ExportTemplateName = _exportImportrepository.GetExportTemplateName(well.ExportTemplateId);
            }

            if (well.IFSImportTemplateId != Guid.Empty || well.IFSExportTemplateId != Guid.Empty)
            {
                well.IFSImportTemplateName = _exportImportrepository.GetImportTemplateName(well.IFSImportTemplateId);
                well.IFSExportTemplateName = _exportImportrepository.GetExportTemplateName(well.IFSExportTemplateId);
            }
        }

        public void InitializeDatabase()
        {
            EnsureDatabaseCreated();
        }

        private void EnsureDatabaseCreated()
        {
            lock (_lock)
            {
                try
                {
                    using (var context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        bool result = context.Database.EnsureCreated();
                        if (result)
                        {
                            string sqlPath = Path.Combine(AppContext.BaseDirectory, "SeedData", "ExportImportDefaultTemplates.sql");
                            string sqlScript = File.ReadAllText(sqlPath);
                            int rowsInserted = context.Database.ExecuteSqlRaw(sqlScript);
                            _logger.LogCritical($"SQL rowsInserted--{rowsInserted}");

                            if (EnvironmentHelper.IsRigSite())
                            {
                                string sqlPathMg = Path.Combine(AppContext.BaseDirectory, "SeedData", "MagneticModel.sql");
                                string sqlScript2 = File.ReadAllText(sqlPathMg);

                                // Split SQL script into individual INSERT statements
                                var insertStatements = SplitSqlStatements(sqlScript2);
                                int totalRowsInserted = 0;
                                int batchSize = 2;

                                // Process in batches of 2 rows at a time
                                for (int i = 0; i < insertStatements.Count; i += batchSize)
                                {
                                    var batch = insertStatements.Skip(i).Take(batchSize);
                                    string batchSql = string.Join(Environment.NewLine, batch);

                                    try
                                    {
                                        int rowsInserted2 = context.Database.ExecuteSqlRaw(batchSql);
                                        totalRowsInserted += rowsInserted2;
                                        _logger.LogInformation($"MagneticModels batch {i / batchSize + 1}: {rowsInserted2} rows inserted");
                                    }
                                    catch (Exception ex)
                                    {
                                        _logger.LogError(ex, $"Error inserting MagneticModels batch {i / batchSize + 1}");
                                        throw;
                                    }
                                }

                                _logger.LogCritical($"MagneticModels total rows inserted: {totalRowsInserted}");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogCritical(0, ex, $"Error creating database. Connection Info: {_mxSDatabaseConnectionInfo?.ConnectionString}");
                }
            }
        }

        private List<string> SplitSqlStatements(string sqlScript)
        {
            List<string> statements = new List<string>();

            // Split by GO statement or by INSERT INTO statements
            var lines = sqlScript.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            StringBuilder currentStatement = new StringBuilder();

            foreach (var line in lines)
            {
                string trimmedLine = line.Trim();

                // Skip empty lines and comments
                if (string.IsNullOrWhiteSpace(trimmedLine) || trimmedLine.StartsWith("--"))
                    continue;

                // Check for GO statement (batch separator)
                if (trimmedLine.Equals("GO", StringComparison.OrdinalIgnoreCase))
                {
                    if (currentStatement.Length > 0)
                    {
                        statements.Add(currentStatement.ToString());
                        currentStatement.Clear();
                    }
                    continue;
                }

                currentStatement.AppendLine(line);

                // If line ends with semicolon, it's likely end of statement
                if (trimmedLine.EndsWith(";"))
                {
                    statements.Add(currentStatement.ToString());
                    currentStatement.Clear();
                }
            }

            // Add any remaining statement
            if (currentStatement.Length > 0)
            {
                statements.Add(currentStatement.ToString());
            }

            return statements;
        }
    }
    #endregion
}

