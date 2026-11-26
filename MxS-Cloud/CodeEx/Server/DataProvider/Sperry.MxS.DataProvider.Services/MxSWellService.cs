using Sperry.MxS.DataProvider.Common.Interfaces;
using System.Linq.Expressions;
using Newtonsoft.Json;
using LinqKit;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Ifs;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models.Security;
using Sperry.MxS.Core.Common.Models.Template;
using Sperry.MxS.Core.Common.Extensions;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Constants;
using System.Diagnostics;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Models.Okta;
using Microsoft.AspNetCore.Http;
using Sperry.MxS.DataProvider.Common.Extensions;
using Sperry.MxS.DataProvider.Services.Ifs;
using Microsoft.Extensions.Logging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace Sperry.MxS.DataProvider.Services
{
    public class MxSWellService : IMxSWellService
    {
        private readonly ILogger _logger;
        private readonly IMxSWellRepository _wellRepository;
        private readonly IMxSAppUserService _appUserService;
        private readonly IMxSExportImportRepository _exportImportRepository;
        private readonly IMxSClientRealtimeservice _clientRealtimeservice;
        private readonly IMxSWaitObservatoryCorrectedSurveyRepository _waitObservatoryCorrectedSurveyRepository;
        private readonly OktaGroupConfig _oktaGroupConfig;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IMxSObservatoryService _observatoryService;
        private readonly IMxSIfsRepository _ifsRepository;
        private readonly IfsStaleDetector _ifsStaleDetector;
        private static object _lock = new object();

        //public MxSWellService(IMxSWellRepository wellRepository, 
        //                        IMxSAppUserService appUserService, 
        //                        IMxSExportImportRepository exportImportRepository, 
        //                        IMxSClientRealtimeservice clientRealtimeservice)
        //{
        //    _wellRepository = wellRepository;
        //    _appUserService = appUserService;
        //    _exportImportRepository = exportImportRepository;
        //    _clientRealtimeservice = clientRealtimeservice;
        //}

        //ToDO: Kiran - enable above constructor once realtime notification is implemented
        public MxSWellService(ILoggerFactory loggerFactory, IMxSWellRepository wellRepository, IMxSAppUserService appUserService,
                                IMxSClientRealtimeservice clientRealtimeservice, IMxSExportImportRepository exportImportRepository,
                                OktaGroupConfig oktaGroupConfig, IMxSWaitObservatoryCorrectedSurveyRepository waitObservatoryCorrectedSurveyRepository, IHttpContextAccessor httpContextAccessor, IMxSObservatoryService observatoryService,
                                IMxSIfsRepository ifsRepository)
        {
            _logger = loggerFactory.CreateLogger<MxSWellService>();
            _wellRepository = wellRepository;
            _appUserService = appUserService;
            _oktaGroupConfig = oktaGroupConfig;
            _httpContextAccessor = httpContextAccessor;
            _clientRealtimeservice = clientRealtimeservice;
            _exportImportRepository = exportImportRepository;
            _waitObservatoryCorrectedSurveyRepository = waitObservatoryCorrectedSurveyRepository;
            _observatoryService = observatoryService;
            _ifsRepository = ifsRepository;
            _ifsStaleDetector = new IfsStaleDetector(ifsRepository, _logger);
        }

        public ResultObject<List<Well>> GetWells(WellSearchRequest searchRequest)
        {
            ResultObject<List<Well>> result = new ResultObject<List<Well>>();
            Expression<Func<Well, bool>> predicate = BuildSearchExpression(searchRequest);
            result.Data = _wellRepository.GetWells(predicate);
            if (result.Data == null)
            {
                string message = "No Wells were found for the search request";
                result.AddError(message);
            }
            return result;
        }

        public ResultObject<Well> GetWell(Guid wellId)
        {
            ResultObject<Well> result = new ResultObject<Well>();
            Well well = _wellRepository.GetWellWithIncludes(well => well.Id == wellId);
            if (well == null)
            {
                string message = $"Well with id {wellId} was not found";
                result.AddError(message);
            }
            //TODO: Suhail - Moved to repository
            //well.MappedAppUsers = GetAppUsersMappedToWell(wellId);
            //well.UpdateObservatoryStationToSameReference();
            //well.UpdateToolCodeParamsToSameReference();
            result.Data = well;
            return result;
        }

        public ResultObject<Well> GetWellInfo(Guid wellId)
        {
            ResultObject<Well> result = new ResultObject<Well>();
            result.Data = _wellRepository.GetWellInfo(wellId);
            if (result.Data == null)
            {
                string message = $"No Well Information was found with Id {wellId}";
                result.AddError(message);
            }
            return result;
        }

        public ResultObject<List<Well>> GetWellsInfo(List<Guid> wellIds)
        {
            ResultObject<List<Well>> result = new ResultObject<List<Well>>();
            List<Well> wells = new List<Well>();
            foreach (var wellId in wellIds)
            {
                wells.Add(GetWellInfo(wellId).Data);
            }
            if (wells.Count < 1)
            {
                string message = $"No Wells Information was found for the request";
                result.AddError(message);
            }
            result.Data = wells;
            return result;
        }

        public ResultObject<Well> GetWellWithInsiteId(string insiteWellId)
        {
            ResultObject<Well> result = new ResultObject<Well>();
            result.Data = _wellRepository.GetWellWithIncludes(well => well.InsiteWellId == insiteWellId);
            if (result.Data == null)
            {
                string message = $"Well with insiteWellId {insiteWellId} was not found";
                result.AddError(message);
            }
            else
            {
                result.Data = result.Data.ResetState(result.Data);
                result.Data.UpdateObservatoryStationToSameReference();
            }
            return result;
        }

        public ResultObject DeleteWell(Guid wellId, string username)
        {
            ResultObject result = new ResultObject();
            Well well = _wellRepository.GetWellWithIncludes(well => well.Id.Equals(wellId));
            if (well != null)
            {
                if (!well.Locked)
                {
                    string message = $"Well {well.Name} is unlocked! Please lock first!";
                    result.AddError(message);
                }
                else if (well.LockedBy != null && !well.LockedBy.Equals(username, StringComparison.OrdinalIgnoreCase))
                {
                    string message = $"Well {well.Name} is locked by user {well.LockedBy}! You can not delete it!";
                    result.AddError(message);
                }
                else
                {
                    List<AppUser> appUsers = GetAppUsersMappedToWell(wellId);
                    if (appUsers != null)
                    {
                        List<Guid> userIds = appUsers.Select(x => x.Id).ToList();
                        _appUserService.DeleteWellAssociationFor3MWDUser(wellId, well.Name, userIds, _httpContextAccessor.HttpContext.GetMxSUser(), false);
                    }
                    if (_wellRepository.DeleteWell(well))
                    {
                        string message = $"Well with id {wellId} deleted successfully";
                        result.AddError(message);
                        result.Success = true;
                    }
                    else
                    {
                        string message = $"Not able to delete Well with id {wellId}";
                        result.AddError(message);
                    }
                }
            }
            else
            {
                string message = $"No Well was found with Id {wellId} to delete";
                result.AddError(message);
            }
            _clientRealtimeservice.BroadcastWellState(wellId, MxSUpdateActionType.Delete);
            return result;
        }

        public ResultObject ArchiveWell(Guid wellId, string username, bool isBroadcast = false)
        {
            return SetArchiveState(wellId, username, true, isBroadcast: isBroadcast);
        }

        public ResultObject UnArchiveWell(Guid wellId, string username, bool isBroadcast = false)
        {
            return SetArchiveState(wellId, username, false, isBroadcast: isBroadcast);
        }

        public ResultObject LockWell(Guid id, string userName, bool isBroadcast = false)
        {
            return SetLockState(id, userName, true, isBroadcast: isBroadcast);
        }

        public ResultObject UnlockWell(Guid id, string userName, bool isBroadcast = false)
        {
            return SetLockState(id, userName, false, isBroadcast: isBroadcast);
        }

        public ResultObject<bool> SaveWell(Well well, MxSSaveCallerEnum saveCallerEnum = MxSSaveCallerEnum.Client, bool broadcastWellChange = true, bool isOnlyWellUpdate = false, bool isBroadcast = false, Guid? sourceWellId = null)
        {
            ResultObject<bool> result = new ResultObject<bool>();

            _logger.LogCritical($"SaveWell entry - well.Id={well?.Id}, well.Name={well?.Name}, sourceWellId={(sourceWellId.HasValue ? sourceWellId.Value.ToString() : "null")}");

            if (well != null)
            {
                //TODO : Suhail - Not Required related to state
                //well.PreProcessWellBeforeSave(saveCallerEnum);

                // Any client edit to a well with an approved IFS session invalidates it (-> Stale).
                // Guard on HasApprovedSessions so wells without an approved IFS skip the extra lookup.
                bool hasApprovedIfs = !isOnlyWellUpdate
                    && saveCallerEnum == MxSSaveCallerEnum.Client
                    && _ifsStaleDetector.HasApprovedSessions(well.Id);

                // Capture the current run BEFORE the save; a run deletion must not shift "current" onto a surviving run.
                Guid? currentRunIdBeforeSave = hasApprovedIfs ? _ifsStaleDetector.GetCurrentRunId(well.Id) : null;

                if (isOnlyWellUpdate)
                {
                    ResultObject canSaveResult = CanSaveWell(well.Id, well.InsiteWellId, well.LockedBy);
                    if (canSaveResult.Success)
                    {
                        result.Data = _wellRepository.SaveWellOnly(well, saveCallerEnum, broadcastWellChange, isBroadcast: isBroadcast);
                    }
                    else
                    {
                        result.AddResult(canSaveResult);
                    }
                }
                else
                {
                    result.Data = _wellRepository.SaveWell(well, saveCallerEnum, broadcastWellChange);

                }
                if (!result.Data)
                {
                    result.AddError($"Error on saving the well with well id : {well.Id}");
                }

                // Any client edit to a well invalidates the current run's approved IFS session(s) -> Stale.
                // Automatic saves (Agent / ThirdPartyMWD / Server) are never gated here.
                if (result.Data && hasApprovedIfs)
                {
                    bool staled = _ifsStaleDetector.StaleCurrentRunIfUnchanged(well.Id, currentRunIdBeforeSave);
                    if (staled)
                    {
                        _clientRealtimeservice.BroadcastWellChange(well.Id, saveCallerEnum);
                    }
                }
                else if (sourceWellId.HasValue && sourceWellId.Value != Guid.Empty && sourceWellId.Value != well.Id)
                {
                    // Copy Well workflow: after successfully saving the copy, replicate the source well's
                    // IFS data (sessions, inputs, results, calc outputs) onto the newly created well.
                    try
                    {
                        ResultObject<Well> sourceResult = GetWell(sourceWellId.Value);
                        if (sourceResult.Success && sourceResult.Data != null)
                        {
                            CopyIfsDataForCopiedWell(sourceResult.Data, well);
                        }
                        else
                        {
                            _logger.LogWarning("SaveWell(sourceWellId={SourceWellId}): source well not found, skipping IFS copy for new well {NewWellId}", sourceWellId, well.Id);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "SaveWell(sourceWellId={SourceWellId}): failed to copy IFS data to new well {NewWellId}", sourceWellId, well.Id);
                    }
                }
                // TODO: Swaroop - moved signalr notify code to repository 
                //if (broadcastWellChange)
                //{
                //    _clientRealtimeservice.BroadcastWellChange(well.Id, saveCallerEnum);
                //}
                //_clientRealtimeservice.BroadcastWellState(well.Id, MxSUpdateActionType.Save);
                // TODO: Sandeep: Need to ask Kiran Sir
                //_auditService.Value.LogAuditData(well);
                //}

            }
            else
            {
                string message = "Error updating the well, the well object was null";
                result.AddError(message);
            }

            return result;
        }

        public ResultObject<bool> SaveWellFromTransfer(Well well)
        {
            ResultObject<bool> result = new ResultObject<bool>();

            if (well != null)
            {
                result.Data = _wellRepository.SaveWellFromTransfer(well);

                if (!result.Data)
                {
                    result.AddError($"Error on transfering the well with well id : {well.Id} and name: {well.Name}");
                }
            }
            else
            {
                string message = "Error transfering the well, the well object was null";
                result.AddError(message);
            }

            return result;
        }

        public ResultObject<bool> UpdateWell(UpdateWellPayload updateWellPayload)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            if (updateWellPayload != null && updateWellPayload.Payload != null)
            {

                ResultObject canSaveResult = CanSaveWell(updateWellPayload);
                if (canSaveResult.Success)
                {
                    WellUpdates wellUpdates = GZipCompression.DecompressAndDeserialize<WellUpdates>(updateWellPayload.Payload);

                    // Only a genuine user edit (SaveFrom == "Client") invalidates an approved IFS session.
                    // Automatic/relayed saves (Processor survey recalc, Agent/RTBoss survey sync, Server) must
                    // keep the approval so the run auto-updates instead of going Stale.
                    bool isClientEdit = updateWellPayload.SaveFrom == "Client";
                    bool hasApprovedIfs = isClientEdit && _ifsStaleDetector.HasApprovedSessions(updateWellPayload.WellId);

                    // Capture the current run BEFORE the save; a run deletion must not shift "current" onto a surviving run.
                    Guid? currentRunIdBeforeSave = hasApprovedIfs ? _ifsStaleDetector.GetCurrentRunId(updateWellPayload.WellId) : null;

                    result.Data = _wellRepository.UpdateWell(wellUpdates);

                    if (!result.Data)
                    {
                        result.AddError($"Error on saving the well with well id : {updateWellPayload.WellId}");
                    }
                    else
                    {
                        bool staled = hasApprovedIfs && _ifsStaleDetector.StaleCurrentRunIfUnchanged(updateWellPayload.WellId, currentRunIdBeforeSave);

                        // A new Run (e.g. InSite/Agent survey relay creating Run 200) must refresh any open
                        // client's cached well/Runs list live, even when there's no approved IFS session to stale.
                        bool runAdded = wellUpdates.EntitiesToAdd?.Any(e => string.Equals(e.Path, "Runs", StringComparison.OrdinalIgnoreCase)) == true;

                        if (staled || runAdded)
                        {
                            _clientRealtimeservice.BroadcastWellChange(updateWellPayload.WellId, MxSSaveCallerEnum.Client);
                        }
                    }
                }
                else
                {
                    result.AddResult(canSaveResult);
                }
            }
            else
            {
                string message = "Error updating the well, the well object was null";
                result.AddError(message);
            }
            return result;
        }

        public ResultObject<ThirdPartyWell> GetThirdPartyWell(MxSUser loggedInUser, Guid wellId)
        {
            ResultObject<ThirdPartyWell> result = new ResultObject<ThirdPartyWell>();
            AppUser currentAppUser = _appUserService.GetAppUser(loggedInUser).Data;
            if (currentAppUser != null)
            {
                if (wellId != null && wellId != Guid.Empty)
                {
                    ResultObject<Well> wellResult = GetWell(wellId);
                    if (wellResult.Success && wellResult.Data != null)
                    {
                        if (wellResult.Data.ExportTemplateId != Guid.Empty && wellResult.Data.ImportTemplateId != Guid.Empty)
                        {
                            ThirdPartyWell thirdPartyWell = GetThirdPartyWell(wellResult);
                            result.Data = thirdPartyWell;
                        }
                        else
                        {
                            string message = "There are currently no templates assigned to the well: " + wellResult.Data.Name;
                            result.AddError(message);
                            result.Data = new ThirdPartyWell(wellResult.Data, new ExportTemplateConfiguration(), new ImportTemplateConfiguration());
                        }
                    }
                    else
                    {
                        string message = "There are currently no wells assigned to your account";
                        result.AddError(message);
                    }
                }
                else
                {
                    string message = "There are currently no wells assigned to your account";
                    result.AddError(message);
                }
            }
            else
            {
                string message = "No User";
                result.AddError(message);
            }
            return result;
        }

        public ResultObject<List<ThirdPartyWell>> GetThirdPartyAllWells(MxSUser loggedInUser)
        {
            lock (_lock)
            {
                ResultObject<List<ThirdPartyWell>> result = new ResultObject<List<ThirdPartyWell>>() { Data = new List<ThirdPartyWell>() };
                string oktaId = string.Empty;
                AppUser currentAppUser = _appUserService.GetAppUser(loggedInUser).Data;
                if (currentAppUser == null)
                {
                    AppUser user = GetCurrentUser(loggedInUser.Email, ref oktaId);
                    AddUserToOktaGroup(oktaId);
                    if (user == null)
                    {
                        user = new AppUser()
                        {
                            Email = loggedInUser.Email,
                            NetworkId = loggedInUser.Email,
                            FirstName = loggedInUser.FirstName,
                            LastName = loggedInUser.LastName,
                            LastLoginDate = DateTime.UtcNow,
                            Status = MxSResourceStatus.Active,
                            UserType = loggedInUser.Email.EndsWith("@halliburton.com", StringComparison.OrdinalIgnoreCase) ? MxSUserType.Internal : MxSUserType.External
                        };
                    }
                    _appUserService.AddAppUser(user);
                    currentAppUser = _appUserService.GetAppUser(loggedInUser).Data;
                }
                if (currentAppUser != null)
                {
                    ResultObject<List<Guid>> wellIdListResult = _appUserService.GetAllWellsMappedFor3MWDUser(currentAppUser.Id);
                    if (wellIdListResult.Success && wellIdListResult.Data.Count > 0)
                    {
                        bool missingWellErrorAdded = false;
                        foreach (Guid wellId in wellIdListResult.Data)
                        {
                            ResultObject<Well> wellResult = GetWell(wellId);
                            if (wellResult.Success && wellResult.Data != null)
                            {
                                if (wellResult.Data.ExportTemplateId != Guid.Empty && wellResult.Data.ImportTemplateId != Guid.Empty)
                                {
                                    ThirdPartyWell thirdPartyWell = GetThirdPartyWell(wellResult);
                                    result.Data.Add(thirdPartyWell);
                                }
                                else
                                {
                                    result.AddMessage("There are currently no templates assigned to the well: " + wellResult.Data.Name);
                                    result.Data.Add(new ThirdPartyWell(wellResult.Data, new ExportTemplateConfiguration(), new ImportTemplateConfiguration()));
                                }
                            }
                            else
                            {
                                if (!missingWellErrorAdded)
                                {
                                    result.AddError("There are currently no wells assigned to your account");
                                    missingWellErrorAdded = true;
                                }
                            }
                        }
                    }
                    else
                    {
                        string message = "There are currently no wells assigned to your account";
                        result.AddError(message);
                    }
                }
                else
                {
                    string message = "No User";
                    result.AddError(message);
                }
                return result;
            }
        }

        public ResultObject<ThirdPartyIfsResult> GetThirdPartyIfsResult(MxSUser loggedInUser, Guid wellId, Guid? runId)
        {
            ResultObject<ThirdPartyIfsResult> result = new ResultObject<ThirdPartyIfsResult>();
            AppUser currentAppUser = _appUserService.GetAppUser(loggedInUser).Data;
            if (currentAppUser == null)
            {
                result.AddError("No User");
                return result;
            }
            if (wellId == Guid.Empty)
            {
                result.AddError("There are currently no wells assigned to your account");
                return result;
            }

            ResultObject<Well> wellResult = GetWell(wellId);
            if (!wellResult.Success || wellResult.Data == null)
            {
                result.AddError("There are currently no wells assigned to your account");
                return result;
            }
            Well well = wellResult.Data;

            if (well.IFSImportTemplateId == Guid.Empty || well.IFSExportTemplateId == Guid.Empty)
            {
                result.AddMessage("There are currently no templates assigned to the well: " + well.Name);
            }

            ThirdPartyIfsResult ifsResult = new ThirdPartyIfsResult
            {
                Id = well.Id,
                WellName = well.Name,
                InsiteWellId = well.InsiteWellId,
                UnitSystem = well.UnitSystem.ToString(),
                DepthUnit = FormatHelper.GetPrecision(MxSFormatType.MeasuredDepthDistance, well.UnitSystem).UnitName
            };

            // IFS sessions for the well, one per run. Realtime sessions stay Status=1 (Accumulating)
            // but still hold computed results, so we do NOT filter on Processed status here; we keep
            // the best session per run (prefer Processed, then most recently processed/created).
            ResultObject<List<IfsSession>> sessionsResult = _ifsRepository.GetSessionsByWell(wellId);
            List<IfsSession> sessionsPerRun = sessionsResult.Success && sessionsResult.Data != null
                ? sessionsResult.Data
                    .Where(s => s.RunId.HasValue)
                    .GroupBy(s => s.RunId.Value)
                    .Select(g => g
                        .OrderByDescending(s => s.Status == 2)
                        .ThenByDescending(s => s.LastProcessedDate ?? s.CreatedDate)
                        .First())
                    .ToList()
                : new List<IfsSession>();

            // One option per run (no duplicates). Attach the best session when the run has one;
            // runs without a session keep SessionId = Guid.Empty and will show no IFS data.
            Dictionary<Guid, IfsSession> sessionByRun = sessionsPerRun.ToDictionary(s => s.RunId.Value);
            if (well.Runs != null)
            {
                foreach (Sperry.MxS.Core.Common.Models.Run wellRun in well.Runs)
                {
                    sessionByRun.TryGetValue(wellRun.Id, out IfsSession session);
                    ifsResult.Runs.Add(new ThirdPartyIfsRunOption
                    {
                        RunId = wellRun.Id,
                        RunNumber = wellRun.RunNumber,
                        SerialNumber = wellRun.SerialNumber,
                        SessionId = session?.Id ?? Guid.Empty
                    });
                }
            }

            // Pick the requested run (or the first available).
            ThirdPartyIfsRunOption selectedRun = runId.HasValue && runId.Value != Guid.Empty
                ? ifsResult.Runs.FirstOrDefault(r => r.RunId == runId.Value)
                : null;
            if (selectedRun == null)
            {
                selectedRun = ifsResult.Runs.FirstOrDefault();
            }
            if (selectedRun == null)
            {
                result.AddMessage("There are currently no IFS results available for the well: " + well.Name);
                result.Data = ifsResult;
                return result;
            }
            ifsResult.SelectedRunId = selectedRun.RunId;
            ifsResult.SelectedRunNumber = selectedRun.RunNumber;
            ifsResult.SelectedSerialNumber = selectedRun.SerialNumber;

            bool hasSession = selectedRun.SessionId != Guid.Empty;

            IfsSession selectedSession = hasSession && sessionByRun.ContainsKey(selectedRun.RunId) ? sessionByRun[selectedRun.RunId] : null;
            bool isApproved = selectedSession?.IsApproved ?? false;

            List<IfsFinalSurvey> finalSurvey = hasSession && isApproved ? _ifsRepository.GetFinalSurveyBySession(selectedRun.SessionId).Data ?? new List<IfsFinalSurvey>() : new List<IfsFinalSurvey>();
            List<IfsMwdSurvey> mwdSurvey = hasSession && isApproved ? _ifsRepository.GetMwdSurveyBySession(selectedRun.SessionId).Data ?? new List<IfsMwdSurvey>() : new List<IfsMwdSurvey>();
            List<IfsInput> inputs = hasSession ? _ifsRepository.GetInputsBySession(selectedRun.SessionId).Data ?? new List<IfsInput>() : new List<IfsInput>();

            // The assigned IFS Export template (when present) drives which result columns are shown.
            ExportTemplateConfiguration exportTemplate = new ExportTemplateConfiguration();
            if (well.IFSExportTemplateId != Guid.Empty)
            {
                ExportImportTemplateInformation exportTemplateInformation = _exportImportRepository.GetExportImportTemplateInformation(well.IFSExportTemplateId);
                exportTemplate = GetExportTemplateConfiguration(exportTemplateInformation);
            }

            // The assigned IFS Import template (when present) drives which input columns are shown,
            // mirroring the Raw Surveys grid in Well Details.
            ImportTemplateConfiguration importTemplate = new ImportTemplateConfiguration();
            if (well.IFSImportTemplateId != Guid.Empty)
            {
                ExportImportTemplateInformation importTemplateInformation = _exportImportRepository.GetExportImportTemplateInformation(well.IFSImportTemplateId);
                importTemplate = GetImportTemplateConfiguration(importTemplateInformation);
            }

            ifsResult.IfsInputs = IfsInputGridBuilder.Build(inputs, importTemplate, well.UnitSystem);
            ifsResult.IfsResults = IfsResultGridBuilder.Build(finalSurvey, mwdSurvey, well.UnitSystem, exportTemplate);
            ifsResult.IsApproved = isApproved;
            result.Data = ifsResult;
            return result;
        }

        private ThirdPartyWell GetThirdPartyWell(ResultObject<Well> wellResult)
        {
            //Todo: Check if user has access to the well

            ExportImportTemplateInformation exportTemplateInformation = _exportImportRepository.GetExportImportTemplateInformation(wellResult.Data.ExportTemplateId);
            ExportTemplateConfiguration exportTemplate = GetExportTemplateConfiguration(exportTemplateInformation);

            ExportImportTemplateInformation importTemplateInformation = _exportImportRepository.GetExportImportTemplateInformation(wellResult.Data.ImportTemplateId);
            ImportTemplateConfiguration importTemplate = GetImportTemplateConfiguration(importTemplateInformation);

            ThirdPartyWell thirdPartyWell = new ThirdPartyWell(wellResult.Data, exportTemplate, importTemplate);
            return thirdPartyWell;
        }

        private ExportTemplateConfiguration GetExportTemplateConfiguration(ExportImportTemplateInformation templateInformation)
        {
            if (templateInformation == null)
            {
                return new ExportTemplateConfiguration();
            }

            // Try new format first (JsonData)
            if (templateInformation.JsonData != null)
            {
                try
                {
                    return GZipCompression.DecompressAndDeserialize<ExportTemplateConfiguration>(templateInformation.JsonData);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to deserialize export template from JsonData, falling back to legacy format");
                }
            }

            // Fall back to legacy format (Data)
            if (templateInformation.Data != null)
            {
                try
                {
                    var oldTemplate = templateInformation.Data.ConvertToObject<MaxSurvey.Core.Infrastructure.Models.Template.ExportTemplateConfiguration>();
                    return JsonConvert.DeserializeObject<ExportTemplateConfiguration>(JsonConvert.SerializeObject(oldTemplate));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to deserialize export template from legacy Data format");
                }
            }

            return new ExportTemplateConfiguration();
        }

        private ImportTemplateConfiguration GetImportTemplateConfiguration(ExportImportTemplateInformation templateInformation)
        {
            if (templateInformation == null)
            {
                return new ImportTemplateConfiguration();
            }

            // Try new format first (JsonData)
            if (templateInformation.JsonData != null)
            {
                try
                {
                    return GZipCompression.DecompressAndDeserialize<ImportTemplateConfiguration>(templateInformation.JsonData);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to deserialize import template from JsonData, falling back to legacy format");
                }
            }

            // Fall back to legacy format (Data)
            if (templateInformation.Data != null)
            {
                try
                {
                    var oldTemplate = templateInformation.Data.ConvertToObject<MaxSurvey.Core.Infrastructure.Models.Template.ImportTemplateConfiguration>();
                    return JsonConvert.DeserializeObject<ImportTemplateConfiguration>(JsonConvert.SerializeObject(oldTemplate));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to deserialize import template from legacy Data format");
                }
            }

            return new ImportTemplateConfiguration();
        }

        public ResultObject<LinkInsiteWellResponse> ActivateLinkToInsiteWell(LinkInsiteWellRequest request)
        {
            ResultObject<LinkInsiteWellResponse> returnValue = new ResultObject<LinkInsiteWellResponse>();
            returnValue.Data = new LinkInsiteWellResponse();
            Well currentWell = GetWellInfo(request.WellId).Data;
            if (currentWell != null)
            {
                string nameToLock = currentWell.OriginalInsiteWellId;
                NamedLockHelper namedLock = NamedLockHelper.GetOrAddLocker(nameToLock);
                lock (namedLock)
                {
                    LinkInsiteWell(request, returnValue, currentWell);
                }
                NamedLockHelper.ReleaseLocker(nameToLock, namedLock);
            }
            else
            {
                returnValue.Data.Message = "Failed to assign to the originating INSITE well.";
            }
            return returnValue;
        }

        public ResultObject<int> GetWellCount()
        {
            ResultObject<int> result = new ResultObject<int>();
            int totalCount = _wellRepository.GetWellCount();
            if (totalCount != 0)
            {
                result.Data = totalCount;
                result.Success = true;

            }
            else
            {
                string message = "Count of well count is not found";
                result.AddError(message);
            }
            return result;
        }

        public ResultObject<int> GetActiveWellCount()
        {
            ResultObject<int> result = new ResultObject<int>();
            result.Data = _wellRepository.GetWell(x => x.Status == MxSWellStatus.Active).Count();
            return result;
        }

        public ResultObject ForceDeleteWell(Guid wellId)
        {
            var result = new ResultObject();
            ResultObject<Well> wellResultObject = GetWell(wellId);

            if (wellResultObject.Success)
            {
                bool res = _wellRepository.DeleteWell(wellResultObject.Data);
                result.AddMessage($"Well with id {wellId} deleted successfully");
            }
            else
            {
                string message = $"Well with id {wellId} was not found";
                result.AddError(message);

            }

            return result;
        }

        public ResultObject DeleteWellAssociationFor3MWDUser(Guid wellId, List<Guid> userIds, MxSUser loggedInUser)
        {
            ResultObject result = new ResultObject();
            Well well = _wellRepository.GetWell(id => id.Id == wellId).FirstOrDefault();
            if (well != null)
            {
                result = _appUserService.DeleteWellAssociationFor3MWDUser(wellId, well.Name, userIds, loggedInUser);
            }
            else
            {
                string message = $"{nameof(wellId)} is not valid";
                result.AddError(message);
            }
            return result;
        }

        public ResultObject<Well> CopyWell(Guid wellId, string username)
        {
            ResultObject<Well> result = new ResultObject<Well>();
            ResultObject<Well> well = GetWell(wellId);
            if (well.Success)
            {

                Well newWell = new Well(well.Data);

                newWell.Name = BuildNameForCopiedWell(well.Data.Name);
                newWell.Locked = true;
                newWell.LockedBy = username.ToLower();
                newWell.CreatedBy = username.ToLower();
                newWell.LastEditedBy = username.ToLower();
                result.AddResult(SaveWell(newWell, sourceWellId: wellId));
                result.Data = newWell;

            }
            else
            {
                result.AddError(well.Message);
            }
            return result;
        }

        private void CopyIfsDataForCopiedWell(Well sourceWell, Well newWell)
        {
            _logger.LogCritical($"CopyIfsDataForCopiedWell entry - sourceWellId={sourceWell?.Id}, newWellId={newWell?.Id}, sourceRuns={sourceWell?.Runs?.Count ?? 0}, newRuns={newWell?.Runs?.Count ?? 0}");

            ResultObject<List<IfsSession>> sessionsResult = _ifsRepository.GetSessionsByWell(sourceWell.Id);
            List<IfsSession> sourceSessions = sessionsResult.Success ? (sessionsResult.Data ?? new List<IfsSession>()) : new List<IfsSession>();
            _logger.LogCritical($"CopyIfsDataForCopiedWell source sessions found={sourceSessions.Count} for sourceWellId={sourceWell.Id}");
            if (sourceSessions.Count == 0)
            {
                return;
            }

            // Map source RunId -> new Run (matched by RunNumber+SerialNumber, fallback RunNumber only).
            // Runs get fresh Guid.NewGuid() Ids via the Run copy constructor's base ctor call, so we
            // cannot preserve RunId across the copy.
            Dictionary<Guid, Sperry.MxS.Core.Common.Models.Run> sourceRunById = (sourceWell.Runs ?? new List<Sperry.MxS.Core.Common.Models.Run>())
                .Where(r => r != null)
                .GroupBy(r => r.Id)
                .ToDictionary(g => g.Key, g => g.First());

            List<Sperry.MxS.Core.Common.Models.Run> newRuns = newWell.Runs ?? new List<Sperry.MxS.Core.Common.Models.Run>();

            foreach (IfsSession srcSession in sourceSessions)
            {
                Guid? newRunId = null;
                if (srcSession.RunId.HasValue && sourceRunById.TryGetValue(srcSession.RunId.Value, out Sperry.MxS.Core.Common.Models.Run srcRun))
                {
                    Sperry.MxS.Core.Common.Models.Run mappedRun = newRuns.FirstOrDefault(r =>
                        string.Equals(r.RunNumber ?? string.Empty, srcRun.RunNumber ?? string.Empty, StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(r.SerialNumber ?? string.Empty, srcRun.SerialNumber ?? string.Empty, StringComparison.OrdinalIgnoreCase));

                    if (mappedRun == null)
                    {
                        mappedRun = newRuns.FirstOrDefault(r =>
                            string.Equals(r.RunNumber ?? string.Empty, srcRun.RunNumber ?? string.Empty, StringComparison.OrdinalIgnoreCase));
                    }

                    if (mappedRun == null)
                    {
                        _logger.LogWarning("CopyIfsDataForCopiedWell: could not map source RunId {SrcRunId} (RunNumber={RunNumber}, SerialNumber={SerialNumber}) on well {SrcWellId} to a run on new well {NewWellId}. Skipping session {SessionId}.",
                            srcSession.RunId, srcRun.RunNumber, srcRun.SerialNumber, sourceWell.Id, newWell.Id, srcSession.Id);
                        continue;
                    }

                    newRunId = mappedRun.Id;
                }

                IfsSession newSession = new IfsSession
                {
                    Id = Guid.NewGuid(),
                    WellId = newWell.Id,
                    RunId = newRunId,
                    RecordName = srcSession.RecordName,
                    Description = srcSession.Description,
                    RecordDescriptionKey = srcSession.RecordDescriptionKey,
                    IncDiffLimit = srcSession.IncDiffLimit,
                    DepthIncrement = srcSession.DepthIncrement,
                    MinNMeas = srcSession.MinNMeas,
                    StartDepth = srcSession.StartDepth,
                    TieMWD = srcSession.TieMWD,
                    UseAngDiffFilter = srcSession.UseAngDiffFilter,
                    Status = srcSession.Status,
                    CreatedDate = DateTime.UtcNow,
                    LastProcessedDate = srcSession.LastProcessedDate,
                    IsApproved = srcSession.IsApproved,
                    ApprovedDate = srcSession.ApprovedDate,
                    ApprovedBy = srcSession.ApprovedBy
                };

                List<IfsInput> srcInputs = _ifsRepository.GetInputsBySession(srcSession.Id).Data ?? new List<IfsInput>();
                List<IfsInput> newInputs = srcInputs.Select(i => new IfsInput
                {
                    Id = Guid.NewGuid(),
                    SessionId = newSession.Id,
                    Depth = i.Depth,
                    Inc = i.Inc,
                    Az = i.Az,
                    DateTime = i.DateTime,
                    Enabled = i.Enabled
                }).ToList();

                ResultObject<IfsSession> saveSessionResult = _ifsRepository.SaveSession(newSession, newInputs);
                if (!saveSessionResult.Success)
                {
                    _logger.LogWarning("CopyIfsDataForCopiedWell: SaveSession failed for source session {SrcSessionId} on new well {NewWellId}: {Msg}",
                        srcSession.Id, newWell.Id, saveSessionResult.Message);
                    continue;
                }
                _logger.LogCritical($"CopyIfsDataForCopiedWell session copied - src={srcSession.Id} new={newSession.Id} inputs={newInputs.Count} newRunId={newRunId}");

                List<IfsFinalSurvey> srcFinal = _ifsRepository.GetFinalSurveyBySession(srcSession.Id).Data ?? new List<IfsFinalSurvey>();
                List<IfsMwdSurvey> srcMwd = _ifsRepository.GetMwdSurveyBySession(srcSession.Id).Data ?? new List<IfsMwdSurvey>();
                if (srcFinal.Count > 0 || srcMwd.Count > 0)
                {
                    List<IfsFinalSurvey> newFinal = srcFinal.Select(f => new IfsFinalSurvey
                    {
                        Id = Guid.NewGuid(),
                        SessionId = newSession.Id,
                        Depth = f.Depth,
                        IncFinal = f.IncFinal,
                        AzFinal = f.AzFinal,
                        North = f.North,
                        East = f.East,
                        TVD = f.TVD,
                        DL = f.DL,
                        IsMwdStation = f.IsMwdStation
                    }).ToList();

                    List<IfsMwdSurvey> newMwd = srcMwd.Select(m => new IfsMwdSurvey
                    {
                        Id = Guid.NewGuid(),
                        SessionId = newSession.Id,
                        Depth = m.Depth,
                        Inc = m.Inc,
                        Az = m.Az,
                        North = m.North,
                        East = m.East,
                        TVD = m.TVD,
                        DL = m.DL
                    }).ToList();

                    _ifsRepository.SaveResults(newSession.Id, newFinal, newMwd);
                }

                List<IfsCalcFilteredCi> srcFiltered = _ifsRepository.GetCalcFilteredCiBySession(srcSession.Id).Data ?? new List<IfsCalcFilteredCi>();
                List<IfsCalcSmoothedCi> srcSmoothed = _ifsRepository.GetCalcSmoothedCiBySession(srcSession.Id).Data ?? new List<IfsCalcSmoothedCi>();
                List<IfsCalcInterpolatedMwd> srcInterp = _ifsRepository.GetCalcInterpolatedMwdBySession(srcSession.Id).Data ?? new List<IfsCalcInterpolatedMwd>();
                List<IfsCalcTiedInc> srcTied = _ifsRepository.GetCalcTiedIncBySession(srcSession.Id).Data ?? new List<IfsCalcTiedInc>();
                if (srcFiltered.Count > 0 || srcSmoothed.Count > 0 || srcInterp.Count > 0 || srcTied.Count > 0)
                {
                    List<IfsCalcFilteredCi> newFiltered = srcFiltered.Select(x => new IfsCalcFilteredCi
                    {
                        Id = Guid.NewGuid(),
                        SessionId = newSession.Id,
                        Depth = x.Depth,
                        Inc = x.Inc,
                        Az = x.Az
                    }).ToList();

                    List<IfsCalcSmoothedCi> newSmoothed = srcSmoothed.Select(x => new IfsCalcSmoothedCi
                    {
                        Id = Guid.NewGuid(),
                        SessionId = newSession.Id,
                        Depth = x.Depth,
                        IncSm = x.IncSm,
                        NMeas = x.NMeas,
                        AzSm = x.AzSm,
                        NMeasAz = x.NMeasAz
                    }).ToList();

                    List<IfsCalcInterpolatedMwd> newInterp = srcInterp.Select(x => new IfsCalcInterpolatedMwd
                    {
                        Id = Guid.NewGuid(),
                        SessionId = newSession.Id,
                        Depth = x.Depth,
                        IncInterp = x.IncInterp,
                        AzInterp = x.AzInterp
                    }).ToList();

                    List<IfsCalcTiedInc> newTied = srcTied.Select(x => new IfsCalcTiedInc
                    {
                        Id = Guid.NewGuid(),
                        SessionId = newSession.Id,
                        Depth = x.Depth,
                        IncSmTie = x.IncSmTie,
                        AzSmTie = x.AzSmTie
                    }).ToList();

                    _ifsRepository.SaveCalcOutputs(newSession.Id, newFiltered, newSmoothed, newInterp, newTied);
                }
            }
        }

        public ResultObject AssociateWellFor3MWDUser(Guid wellId, List<Guid> userIds, MxSUser loggedInUser)
        {
            var result = new ResultObject();
            var well = _wellRepository.GetWellInfo(wellId);
            if (well != null)
            {
                result = _appUserService.AssociateWellFor3MWDUser(wellId, well.Name, userIds, loggedInUser);

            }
            else
            {
                string message = $"{wellId} is not valid";
                result.AddError(message);
            }
            return result;
        }

        public ResultObject CanSaveWell(Guid wellId, string insiteWellId, string lockedBy)
        {
            ResultObject result = new ResultObject();
            //besides checking the insite well id, should also prob check if the user has it locked or not.
            ResultObject insiteWellIdCheck = CheckForValidInsiteWellId(wellId, insiteWellId);
            result.AddResult(insiteWellIdCheck);
            result.AddResult(CheckForLockedByUser(wellId, lockedBy));
            return result;
        }

        // TODO: Suhail - Added for UpdateWell
        public ResultObject CanSaveWell(UpdateWellPayload updateWellPayload)
        {
            ResultObject result = new ResultObject();
            ResultObject insiteWellIdCheck = CheckForValidInsiteWellId(updateWellPayload);
            result.AddResult(insiteWellIdCheck);
            result.AddResult(CheckForLockedByUser(updateWellPayload));
            return result;
        }

        public ResultObject<List<WaitObservatoryCorrectedSurvey>> GetSurveysWaitingToBeProcessed()
        {
            var result = new ResultObject<List<WaitObservatoryCorrectedSurvey>>();

            var waitingSurveys = _waitObservatoryCorrectedSurveyRepository.GetAllWaitObservatoryCorrectedSurveys();

            //TODO: Commented by Sandeep Related to State
            //foreach (var waitObservatoryCorrectedSurvey in waitingSurveys)
            //{
            //    waitObservatoryCorrectedSurvey.ResetState();
            //}
            result.Data = waitingSurveys;
            return result;
        }

        public ResultObject SaveSurveysWaitingToBeProcessed(List<WaitObservatoryCorrectedSurvey> surveysWaitingToProcess)
        {
            var result = new ResultObject();

            foreach (var surveyWaitingToProcess in surveysWaitingToProcess)
            {
                _waitObservatoryCorrectedSurveyRepository.AddWaitObservatory(surveyWaitingToProcess);
            }
            return result;
        }

        public ResultObject<Guid> UploadWell(Well offlineWell)
        {
            string email = RequestInfoHelper.GetEmailFromContextAccessor(_httpContextAccessor);
            ResultObject<Guid> result = new ResultObject<Guid>();
            if (offlineWell != null)
            {
                offlineWell.CreatedBy = email;
                offlineWell.Locked = false;
                offlineWell.LockedBy = string.Empty;
                if (!string.IsNullOrEmpty(offlineWell.InsiteWellId))
                {
                    ResultObject<Well> wellResult = GetWellWithInsiteId(offlineWell.InsiteWellId);
                    if (wellResult != null && wellResult.Success && wellResult.Data != null)
                    {
                        string message = "Well with same Well Id exist on the server. Please delete the existing well and then upload the new well.";
                        result.AddError(message);
                    }
                    else
                    {
                        Well newWell = new Well(offlineWell);
                        PreserveUserDetailsFromSource(offlineWell, newWell);
                        SaveUploadedWell(newWell);
                        result.Data = newWell.Id;
                    }
                }
                else
                {
                    Well newWell = new Well(offlineWell);
                    PreserveUserDetailsFromSource(offlineWell, newWell);
                    SaveUploadedWell(newWell);
                    result.Data = newWell.Id;
                }
            }
            return result;
        }

        private void PreserveUserDetailsFromSource(Well sourceWell, Well targetWell)
        {
            targetWell.CreatedBy = sourceWell.CreatedBy;
            targetWell.LastEditedBy = sourceWell.LastEditedBy;
            targetWell.CreatedTime = sourceWell.CreatedTime;
            targetWell.LastEditedTime = sourceWell.LastEditedTime;

            for (int i = 0; i < targetWell.Runs.Count && i < sourceWell.Runs.Count; i++)
            {
                var targetRun = targetWell.Runs[i];
                var sourceRun = sourceWell.Runs[i];

                targetRun.CreatedBy = sourceRun.CreatedBy;
                targetRun.LastEditedBy = sourceRun.LastEditedBy;
                targetRun.CreatedTime = sourceRun.CreatedTime;
                targetRun.LastEditedTime = sourceRun.LastEditedTime;

                for (int j = 0; j < targetRun.Solutions.Count && j < sourceRun.Solutions.Count; j++)
                {
                    var targetSolution = targetRun.Solutions[j];
                    var sourceSolution = sourceRun.Solutions[j];

                    targetSolution.CreatedBy = sourceSolution.CreatedBy;
                    targetSolution.LastEditedBy = sourceSolution.LastEditedBy;
                    targetSolution.CreatedTime = sourceSolution.CreatedTime;
                    targetSolution.LastEditedTime = sourceSolution.LastEditedTime;
                }

                for (int k = 0; k < targetRun.RawSurveys.Count && k < sourceRun.RawSurveys.Count; k++)
                {
                    var targetRawSurvey = targetRun.RawSurveys[k];
                    var sourceRawSurvey = sourceRun.RawSurveys[k];

                    targetRawSurvey.CreatedBy = sourceRawSurvey.CreatedBy;
                    targetRawSurvey.LastEditedBy = sourceRawSurvey.LastEditedBy;
                    targetRawSurvey.CreatedTime = sourceRawSurvey.CreatedTime;
                    targetRawSurvey.LastEditedTime = sourceRawSurvey.LastEditedTime;

                    if (targetRawSurvey.CorrectedSurvey != null && sourceRawSurvey.CorrectedSurvey != null)
                    {
                        targetRawSurvey.CorrectedSurvey.CreatedBy = sourceRawSurvey.CorrectedSurvey.CreatedBy;
                        targetRawSurvey.CorrectedSurvey.LastEditedBy = sourceRawSurvey.CorrectedSurvey.LastEditedBy;
                        targetRawSurvey.CorrectedSurvey.CreatedTime = sourceRawSurvey.CorrectedSurvey.CreatedTime;
                        targetRawSurvey.CorrectedSurvey.LastEditedTime = sourceRawSurvey.CorrectedSurvey.LastEditedTime;
                    }
                }
            }
        }

        #region Private

        private void SaveUploadedWell(Well offlineWell)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            ResultObject<Well> wellData = GetWell(offlineWell.Id);
            ResultObject<List<ObservatoryStation>> observatoryStations = _observatoryService.GetObservatoryStations();
            offlineWell.UpdateStationIdsForSolutions(observatoryStations.Data);
            result.Data = _wellRepository.SaveWell(offlineWell, MxSSaveCallerEnum.Client, true);
            if (!result.Data)
            {
                result.AddError($"Error on Uploading the well with well id : {offlineWell.Id}");
            }
        }

        private string CommunicateWithOkta(HttpMethod httpMethod, string userQuery)
        {
            HttpClient client = new HttpClient();
            HttpRequestMessage request = new HttpRequestMessage(httpMethod, $"{_oktaGroupConfig.BaseUrl}{userQuery}");
            request.Headers.Add("Authorization", $"SSWS {_oktaGroupConfig.StaticToken}");
            HttpResponseMessage response = client.SendAsync(request).Result;
            if (response.IsSuccessStatusCode)
            {
                string data = response.Content.ReadAsStringAsync().Result;
                if (data != null)
                {
                    return data;
                }
            }
            else
            {
                return response.ReasonPhrase ?? "Failed to talk to okta and reason pharse is missing";
            }
            return null;
        }

        private AppUser GetCurrentUser(string email, ref string oktaId)
        {
            string response = CommunicateWithOkta(HttpMethod.Get, $"users?search=profile.email eq \"{email.ToLower()}\"");

            List<OktaUser> oktaUsers = JsonConvert.DeserializeObject<List<OktaUser>>(response);
            if (oktaUsers.Any())
            {
                OktaUser oktaUser = oktaUsers.First();
                oktaId = oktaUser.Id;
                AppUser appUser = new AppUser()
                {
                    Email = oktaUser.Profile.Email,
                    NetworkId = oktaUser.Profile.Email,
                    FirstName = oktaUser.Profile.FirstName,
                    LastName = oktaUser.Profile.LastName,
                    LastLoginDate = oktaUser.LastLogin,
                    Status = MxSResourceStatus.Active,
                    UserType = email.EndsWith("@halliburton.com", StringComparison.OrdinalIgnoreCase) ? MxSUserType.Internal : MxSUserType.External
                };
                return appUser;
            }
            return default;
        }

        private void AddUserToOktaGroup(string oktaId)
        {
            CommunicateWithOkta(HttpMethod.Put, $"groups/00g1mlnv2s17tCwM40h8/users/{oktaId}");
        }

        private List<AppUser> GetAppUsersMappedToWell(Guid wellId)
        {
            return _appUserService.GetAppUsersMappedToWell(wellId).Data;
        }

        private string BuildNameForCopiedWell(string originalName)
        {
            const string wellNameFormatterWithoutNumber = @"{0} - Copy";
            const string wellNameFormatter = @"{0} - Copy ({1})";
            string wellName = string.Format(wellNameFormatterWithoutNumber, originalName);
            List<string> names = GetWellNames(wellName);
            if (names.Count == 0)
            {
                return wellName;
            }

            int count = 0;
            while (names.Contains(wellName))
            {
                count++;
                wellName = string.Format(wellNameFormatter, originalName, count);
            }
            return wellName;
        }

        private List<string> GetWellNames(string matchPattern)
        {
            //this will get all the wells, need to limit it by the name, the getwells checks to see if the well.name contains the string passed in the well search request.
            ResultObject<List<Well>> wells = GetWells(new WellSearchRequest { WellName = matchPattern });
            List<string> names = (from item in wells.Data where !string.IsNullOrEmpty(item.Name) && item.Name.StartsWith(matchPattern) select item.Name).ToList();
            return names;
        }

        private Expression<Func<Well, bool>> BuildSearchExpression(WellSearchRequest wellSearchRequest)
        {
            var predicate = PredicateBuilder.New<Well>(true);

            predicate = predicate.And(well => !well.Deleted);

            //if (wellSearchRequest.WellName.IsNotNullOrEmpty())
            if (!string.IsNullOrEmpty(wellSearchRequest.WellName))
            {
                predicate = predicate.And(well => well.Name.Contains(wellSearchRequest.WellName));
            }

            if (Enum.TryParse(wellSearchRequest.Roc, true, out MxSROCOptions rocResult))
            {
                predicate = predicate.And(well => well.ROC == rocResult);
            }

            if (bool.TryParse(wellSearchRequest.LockStatus, out var lockStatus))
            {
                predicate = predicate.And(well => well.Locked == lockStatus);
            }

            //if (wellSearchRequest.LockedBy.IsNotNullOrEmpty())
            if (!string.IsNullOrEmpty(wellSearchRequest.LockedBy))
            {
                predicate = predicate.And(well => well.LockedBy.Contains(wellSearchRequest.LockedBy));
            }
            if (wellSearchRequest.GetArchived.HasValue)
            {
                predicate = predicate.And(well => well.Archived == wellSearchRequest.GetArchived.Value);
            }

            return predicate;
        }

        private ResultObject SetArchiveState(Guid wellId, string userName, bool state, bool isBroadcast = false)
        {
            ResultObject result = new ResultObject();
            try
            {
                //TODO: Suhail -  Loading complete well here bcz of cache.
                //Well well = _wellRepository.GetWellInfo(wellId);
                Well well = _wellRepository.GetWellWithIncludes(well => well.Id == wellId);
                if (well != null)
                {
                    if (well.Locked && !well.LockedBy.Equals(userName, StringComparison.InvariantCultureIgnoreCase))
                    {
                        string displayName = well.LockedBy;  // private static string GetDisplayNameFromNetworkId(string emailid)    is used
                        result.AddError($"Well {well.Name} is locked by other user {displayName}.");
                    }
                    else
                    {
                        well.Archived = state;
                        well.LastEditedBy = userName.ToLower();
                        well.LastEditedTime = DateTime.UtcNow;
                        result.AddResult(SaveWell(well, isOnlyWellUpdate: true, isBroadcast: isBroadcast));
                    }
                }
                else
                {
                    result.AddError($"Unable to retrieve Well from database.");
                }
            }
            catch (Exception ex)
            {
                string errorMsg = $"exception archiving well with id {wellId}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return result;
        }

        private ResultObject SetLockState(Guid wellId, string userName, bool state, bool isBroadcast = false)
        {
            ResultObject result = new ResultObject();
            try
            {
                Well well = _wellRepository.GetWellInfo(wellId);
                if (well != null)
                {
                    if (well.Locked && !well.LockedBy.Equals(userName, StringComparison.InvariantCultureIgnoreCase))
                    {
                        string displayName = well.LockedBy;
                        result.AddError($"Well '{well.Name}' is locked by other user {displayName}.");
                    }
                    else
                    {
                        well.Locked = state;
                        if (state)
                        {
                            well.LockedBy = userName.ToLower();
                        }
                        else
                        {
                            well.LockedBy = string.Empty;
                        }
                        well.LastEditedBy = userName.ToLower();
                        well.LastEditedTime = DateTime.UtcNow;
                        result.AddResult(SaveWell(well, isOnlyWellUpdate: true, isBroadcast: isBroadcast));
                    }
                }
                else
                {
                    result.AddError($"Unable to retrieve Well from database.");
                }
            }
            catch (Exception ex)
            {
                string errorMsg = $"exception archiving well with id {wellId}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return result;
        }

        private void LinkInsiteWell(LinkInsiteWellRequest request, ResultObject<LinkInsiteWellResponse> returnValue, Well currentWell)
        {
            returnValue.Data.Message = string.Format(MxSServerWellServiceConstants.LinkToInsiteWellFailedMessage, currentWell.Name);
            returnValue.Data.Well = currentWell;
            TackleConflictInsiteWell(request, returnValue, currentWell);
            LinkInsiteWellId(returnValue, currentWell);
        }

        private void TackleConflictInsiteWell(LinkInsiteWellRequest request, ResultObject<LinkInsiteWellResponse> returnValue, Well currentWell)
        {
            Well wellLinkToSameInsiteWell = FindWellsThatMatchesOriginalInsiteWellId(currentWell);

            if (wellLinkToSameInsiteWell != null)
            {
                if (CanRelinkInsiteWell(request, wellLinkToSameInsiteWell))
                {
                    TackleConflictInsiteWellIfNoLockingProblem(request.ForceRelink, returnValue, currentWell, wellLinkToSameInsiteWell);
                }
                else
                {
                    returnValue.Data.Message = string.Format(MxSServerWellServiceConstants.LockedByOthersMessage, wellLinkToSameInsiteWell.InsiteWellId, wellLinkToSameInsiteWell.Name, wellLinkToSameInsiteWell.LockedBy);
                    returnValue.Data.ValidToContinue = false;
                }
            }
        }

        private Well FindWellsThatMatchesOriginalInsiteWellId(Well currentWell)
        {
            ResultObject<List<Well>> wells = GetWells(new WellSearchRequest());
            IEnumerable<Well> wellLinkToSameInsiteWells = wells.Data.Where(item =>
                                           !item.Deleted &&
                                           item.InsiteWellId == currentWell.OriginalInsiteWellId &&
                                           item.Id != currentWell.Id);
            if (wellLinkToSameInsiteWells != null && wellLinkToSameInsiteWells.Count() > 0)
            {
                if (wellLinkToSameInsiteWells.Count() > 1)
                    throw new Exception("MoreThanOneWellLinkToInsiteWellErrorMessage");
                return wellLinkToSameInsiteWells.FirstOrDefault();
            }
            return null;
        }

        private bool CanRelinkInsiteWell(LinkInsiteWellRequest request, Well wellLinkToSameInsiteWell)
        {
            return !(wellLinkToSameInsiteWell.Locked && wellLinkToSameInsiteWell.LockedBy != request.UserName);
        }

        private void TackleConflictInsiteWellIfNoLockingProblem(bool forceTheAction, ResultObject<LinkInsiteWellResponse> returnValue, Well currentWell, Well wellLinkToSameInsiteWell)
        {
            if (forceTheAction)
            {
                returnValue.Data.Message += UnlinkOtherWellFromTheInsiteWell(currentWell, wellLinkToSameInsiteWell);
                returnValue.Data.UnlinkedWellId = wellLinkToSameInsiteWell.Id;
                returnValue.Data.UnlinkedWell = wellLinkToSameInsiteWell;
            }
            else
            {
                returnValue.Data.Message = string.Format(MxSServerWellServiceConstants.ConflictInsiteWellMessage, currentWell.OriginalInsiteWellId, wellLinkToSameInsiteWell.Name);
                returnValue.Data.ConflictInsiteWell = true;
                returnValue.Data.ValidToContinue = false;
            }
        }

        private string UnlinkOtherWellFromTheInsiteWell(Well currentWell, Well wellLinkToSameInsiteWell)
        {
            string returnValue = "";
            wellLinkToSameInsiteWell.InsiteWellId = null;
            wellLinkToSameInsiteWell.OriginalInsiteWellId = currentWell.OriginalInsiteWellId;
            SaveInsiteWell(wellLinkToSameInsiteWell);
            returnValue += string.Format(MxSServerWellServiceConstants.UnlinkToInsiteWellMessage, wellLinkToSameInsiteWell.Name);
            return returnValue;
        }

        private void LinkInsiteWellId(ResultObject<LinkInsiteWellResponse> returnValue, Well currentWell)
        {
            if (returnValue.Data.ValidToContinue)
            {
                currentWell.InsiteWellId = currentWell.OriginalInsiteWellId;
                SaveInsiteWell(currentWell);
                returnValue.Data.Well = currentWell;
                returnValue.Data.Succeeded = true;
            }
        }

        private void SaveInsiteWell(Well well)
        {
            //well?.PreProcessWellBeforeSave();
            _wellRepository.SaveWellOnly(well);
            _clientRealtimeservice.BroadcastWellOnlyUpdate(well, MxSSaveCallerEnum.Client);
            //_clientRealtimeservice.BroadcastWellChange(well.Id, MxSSaveCallerEnum.Client);
        }

        // TODO: Suhail - This method is updated for cache implementation
        private ResultObject CheckForValidInsiteWellId(Guid wellId, string insiteWellId)
        {
            var sw = Stopwatch.StartNew();
            ResultObject result = new ResultObject();

            //not calling the GetWellWithInsiteId here because that method will process all the includes which is a very slow process, instead we just want to see if the well exist.
            int insiteWellCount = _wellRepository.GetWell(x => (!string.IsNullOrEmpty(x.InsiteWellId)) && x.InsiteWellId == insiteWellId && !x.Deleted && x.Id != wellId).Count();

            if (insiteWellCount != 0)
            {
                result.AddError($"A well with Insite Well ID \"{insiteWellId}\" already exists.");
            }
            sw.Stop();
            //_log.LogInformation($"Total time to CheckForValidInsiteWellId is {sw.ElapsedMilliseconds} ms");
            return result;
        }

        // TODO: Suhail - Added for UpdateWell
        private ResultObject CheckForValidInsiteWellId(UpdateWellPayload updateWellPayload)
        {
            var result = new ResultObject();
            var insiteWellCount = _wellRepository.GetWell(x => (!string.IsNullOrEmpty(x.InsiteWellId)) && x.InsiteWellId == updateWellPayload.InsiteWellId && !x.Deleted && x.Id != updateWellPayload.WellId).Count();

            if (insiteWellCount != 0)
            {
                result.AddError($"A well with Insite Well ID \"{updateWellPayload.InsiteWellId}\" already exists.");
            }
            return result;
        }

        private ResultObject CheckForLockedByUser(Guid wellId, string lockedBy)
        {
            var sw = Stopwatch.StartNew();
            ResultObject result = new ResultObject();
            //not calling the GetWell here because that method will process all the includes which is a very slow process, instead we just want to see if the well exist.
            var wellFound = _wellRepository.GetWell(x => x.Id == wellId).FirstOrDefault();
            if (wellFound != null
                && wellFound.LockedBy != null
                && (wellFound.LockedBy != lockedBy)
                && string.IsNullOrWhiteSpace(wellFound.LockedBy)
                && string.IsNullOrWhiteSpace(lockedBy))
            {
                result.AddError($"A well is locked with other user {wellFound.LockedBy}");
            }

            sw.Stop();
            //_log.LogInformation($"Total time to CheckForLockedByUser is {sw.ElapsedMilliseconds} ms");
            return result;
        }

        // TODO: Suhail - Added for UpdateWell
        private ResultObject CheckForLockedByUser(UpdateWellPayload updateWellPayload)
        {
            var result = new ResultObject();
            var wellFound = _wellRepository.GetWell(x => x.Id == updateWellPayload.WellId).FirstOrDefault();
            if (wellFound != null
               && wellFound.LockedBy != null
               && (wellFound.LockedBy != updateWellPayload.LockedBy)
               && string.IsNullOrWhiteSpace(wellFound.LockedBy)
               && string.IsNullOrWhiteSpace(updateWellPayload.LockedBy))
            {
                result.AddError($"A well is locked with other user {wellFound.LockedBy}");
            }
            return result;
        }

        #endregion
    }
}
