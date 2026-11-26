using Microsoft.AspNetCore.Http;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.WebApp.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models.DTOModel;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Security;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.Core.Common.ObsoleteResponses;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.WebApp.Common.Models;
using Sperry.MxS.Core.Common.Models.Odisseus;
using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Extensions;
using System.Collections.Concurrent;
using System.Diagnostics;
using DocumentFormat.OpenXml.Drawing.Charts;
using Sperry.MxS.Core.Common.Results;
using DocumentFormat.OpenXml.Office2016.Excel;
using Sperry.MxS.WebApp.Common.Extensions;

namespace Sperry.MxS.WebApp.Services
{
    public class MxSWellService : IMxSWellService
    {
        private readonly ILogger _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IMxSDataProviderCommunicator _dataProviderCommunicator;
        private IMxSProcessorCommunicator _mxSProcessorCommunicator;
        private ILocalCacheService _localCacheService;
        private readonly IServerRealtimeService _serverRealtimeService;
        private readonly IMxSJobManagerService _jobManagerService;
        private readonly IMxSWellBackupService _mxSWellBackupService;
        private readonly IServiceProvider _serviceProvider;
        public MxSWellService(IMxSDataProviderCommunicator dataProviderCommunicator,
                                IHttpContextAccessor httpContextAccessor,
                                IMxSProcessorCommunicator mxSProcessorCommunicator,
                                ILocalCacheService localCacheService,
                                IServerRealtimeService serverRealtimeService,
                                IMxSJobManagerService jobManagerService,
                                ILoggerFactory loggerFactory,
                                IMxSWellBackupService mxSWellBackupService,
                                IServiceProvider serviceProvider)
        {
            _httpContextAccessor = httpContextAccessor;
            _dataProviderCommunicator = dataProviderCommunicator;
            _mxSProcessorCommunicator = mxSProcessorCommunicator;
            _localCacheService = localCacheService;
            _serverRealtimeService = serverRealtimeService;
            _jobManagerService = jobManagerService;
            _logger = loggerFactory.CreateLogger<MxSWellService>();
            _mxSWellBackupService = mxSWellBackupService;
            // Resolved lazily (not via constructor injection) to avoid a circular dependency with IWebhookService, which depends on IMxSWellService
            _serviceProvider = serviceProvider;
        }

        public ResultObject<LinkInsiteWellResponse> ActivateLinkToInsiteWell(string accessToken, LinkInsiteWellRequest request)
        {
            return _dataProviderCommunicator.PostToServer<LinkInsiteWellResponse>($"{DataProviderRouteConstants.ActivateLinkToInsiteWell}", request, accessToken);
        }

        public ResultObject ArchiveWell(string accessToken, Guid wellId)
        {
            ResultObject result = new ResultObject();
            CacheData existingCache = _localCacheService.GetItem<CacheData>(wellId.ToString());
            if (existingCache != null && existingCache.CompressedWell != null)
            {
                Well cacheWell = GetWellFromCache(wellId.ToString());
                if (cacheWell != null)
                {
                    SetArchiveState(cacheWell, result, accessToken, true);
                    CacheData newCache = new CacheData(cacheWell);

                    _localCacheService.AddItem(wellId.ToString(), newCache);
                    // SignalR
                    _serverRealtimeService.BroadcastWellState(wellId, MxSUpdateActionType.Save);
                    _serverRealtimeService.BroadcastWellChange(wellId, MxSSaveCallerEnum.Client);

                    Task.Run(() =>
                    {
                        ResultObject<bool> dataProviderResult = _dataProviderCommunicator.GetServerResponse<bool>($"{DataProviderRouteConstants.ArchiveWell}?Id={wellId}&username={RequestInfoHelper.GetEmailFromToken(accessToken)}&isBroadcast={false}", accessToken);
                        if (!dataProviderResult.Success)
                        {
                            string errorMessage = "Error on Archive Well to Database.";
                            _logger.LogCritical(0, dataProviderResult.Message, errorMessage);

                            _localCacheService.RemoveItem(wellId.ToString());
                            _serverRealtimeService.BroadcastSaveWellFailed(wellId, UpdateErrorMessage(errorMessage) + dataProviderResult.Message);
                        }
                    });
                    result.AddMessage("Success");
                }
            }
            else
            {
                return _dataProviderCommunicator.GetServerResponse<bool>($"{DataProviderRouteConstants.ArchiveWell}?Id={wellId}&username={RequestInfoHelper.GetEmailFromToken(accessToken)}&isBroadcast={true}", accessToken);
            }
            return result;
        }

        public ResultObject UnArchiveWell(string accessToken, Guid wellId)
        {
            ResultObject result = new ResultObject();
            CacheData existingCache = _localCacheService.GetItem<CacheData>(wellId.ToString());

            if (existingCache != null && existingCache.CompressedWell != null)
            {
                Well cacheWell = GetWellFromCache(wellId.ToString());
                if (cacheWell != null)
                {
                    SetArchiveState(cacheWell, result, accessToken, false);

                    CacheData newCache = new CacheData(cacheWell);
                    _localCacheService.AddItem(wellId.ToString(), newCache);

                    // SignalR
                    _serverRealtimeService.BroadcastWellState(wellId, MxSUpdateActionType.Save);
                    _serverRealtimeService.BroadcastWellChange(wellId, MxSSaveCallerEnum.Client);
                    Task.Run(() =>
                    {
                        ResultObject<bool> dataProviderResult = _dataProviderCommunicator.GetServerResponse<bool>($"{DataProviderRouteConstants.UnArchiveWell}?Id={wellId}&username={RequestInfoHelper.GetEmailFromToken(accessToken)}&isBroadcast={false}", accessToken);
                        if (!dataProviderResult.Success)
                        {
                            string errorMessage = "Error on UnArchive Well to Database.";
                            _logger.LogCritical(0, dataProviderResult.Message, errorMessage);

                            _localCacheService.RemoveItem(wellId.ToString());
                            _serverRealtimeService.BroadcastSaveWellFailed(wellId, UpdateErrorMessage(errorMessage) + dataProviderResult.Message);
                        }
                    });
                    result.AddMessage("Success");
                }
            }
            else
            {
                return _dataProviderCommunicator.GetServerResponse<bool>($"{DataProviderRouteConstants.UnArchiveWell}?Id={wellId}&username={RequestInfoHelper.GetEmailFromToken(accessToken)}&isBroadcast={true}", accessToken);
            }
            return result;
        }

        public ResultObject AssociateWellFor3MWDUser(string accessToken, Guid wellId, List<Guid> userIds, MxSUser loggedInUser)
        {
            return _dataProviderCommunicator.PostToServer<bool>($"{DataProviderRouteConstants.AssociateWellFor3MwdUser}?wellId={wellId}", new AssociationFor3MWDUser() { loggedInUser = loggedInUser, userIds = userIds }, accessToken);
        }

        public ResultObject<Well> CopyWell(string accessToken, Guid wellId)
        {
            ResultObject<Well> result = new ResultObject<Well>();
            CacheData existingCache = _localCacheService.GetItem<CacheData>(wellId.ToString());
            if (existingCache != null && existingCache.CompressedWell != null)
            {
                Well cacheWell = GetWellFromCache(wellId.ToString());

                Well newWell = new Well(cacheWell);
                string username = RequestInfoHelper.GetEmailFromToken(accessToken);
                newWell.Name = BuildNameForCopiedWell(cacheWell.Name);
                newWell.Locked = true;
                newWell.LockedBy = username;
                newWell.CreatedBy = username;
                newWell.LastEditedBy = username;

                CacheData newCache = new CacheData(newWell);

                _localCacheService.AddItem(newWell.Id.ToString(), newCache);

                // SignalR
                _serverRealtimeService.BroadcastWellState(wellId, MxSUpdateActionType.Save);
                _serverRealtimeService.BroadcastWellChange(wellId, MxSSaveCallerEnum.Client);

                Task.Run(() =>
                {
                    JobRequest request = new JobRequest
                    {
                        Payload = GZipCompression.SerializeAndCompress(newWell)
                    };
                    var dataProviderResult = _dataProviderCommunicator.PostToServerAsync<bool>($"{DataProviderRouteConstants.SaveWell}?saveCaller={MxSSaveCallerEnum.Client}&broadcastWellChange={true}&sourceWellId={wellId}", request, accessToken).Result;
                    if (!dataProviderResult.Success)
                    {
                        string errorMessage = "Error on Copy Well to Database.";
                        _logger.LogCritical(0, dataProviderResult.Message, errorMessage);

                        _localCacheService.RemoveItem(wellId.ToString());
                        _serverRealtimeService.BroadcastSaveWellFailed(wellId, UpdateErrorMessage(errorMessage) + dataProviderResult.Message);
                    }
                });

                result.AddMessage("Success");
                result.Data = newWell;

                return result;
            }
            else
            {
                var response = _dataProviderCommunicator.GetServerResponse<Well>($"{DataProviderRouteConstants.CopyWell}?Id={wellId}&username={RequestInfoHelper.GetEmailFromToken(accessToken)}", accessToken);
                if (response.Success && response.Data != null)
                {
                    CacheData newCache = new CacheData(response.Data);
                    _localCacheService.AddItem(response.Data.Id.ToString(), newCache);
                }
                return response;
            }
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
            var data = GetWells("", new WellSearchRequest { WellName = matchPattern });
            ResultObject<List<Well>> wells = new ResultObject<List<Well>>();
            wells.Data = GZipCompression.DecompressAndDeserialize<List<Well>>(data.Data);
            List<string> names = (from item in wells.Data where !string.IsNullOrEmpty(item.Name) && item.Name.StartsWith(matchPattern) select item.Name).ToList();
            return names;
        }

        public ResultObject DeleteWell(string accessToken, Guid id)
        {
            string loggedInUserEmail = EnvironmentHelper.IsRigSite() ? _httpContextAccessor.HttpContext.GetMxSUser().Email : RequestInfoHelper.GetEmailFromToken(accessToken);
            var result = _dataProviderCommunicator.GetServerResponse<bool>($"{DataProviderRouteConstants.DeleteWell}?Id={id}&username={loggedInUserEmail}", accessToken);
            if (result.Success)
            {
                _jobManagerService.DeletedWells(id);
                _localCacheService.RemoveItem(id.ToString());
            }
            return result;
        }

        public ResultObject DeleteWellAssociationFor3MWDUser(string accessToken, Guid wellId, List<Guid> userIds, MxSUser loggedInUser)
        {
            return _dataProviderCommunicator.PostToServer<bool>($"{DataProviderRouteConstants.DeleteWellAssociationFor3MWDUser}?wellId={wellId}", new AssociationFor3MWDUser() { loggedInUser = loggedInUser, userIds = userIds }, accessToken);
        }

        // Admin controller
        public ResultObject ForceDeleteWell(string accessToken, Guid id)
        {
            var result = _dataProviderCommunicator.GetServerResponse<bool>($"{DataProviderRouteConstants.ForceDeleteWell}?Id={id}", accessToken);
            if (result.Success)
            {
                _localCacheService.RemoveItem(id.ToString());
                _jobManagerService.DeletedWells(id);
            }
            return result;
        }

        // Admin controller
        public ResultObject<int> GetActiveWellCount(string accessToken)
        {
            return _dataProviderCommunicator.GetServerResponse<int>($"{DataProviderRouteConstants.GetActiveWellCount}", accessToken);
        }

        public ResultObject<byte[]> GetWell(string accessToken, Guid wellId)
        {
            ResultObject<byte[]> resultObject = new ResultObject<byte[]>();
            Well existingWell = GetWellFromCache(wellId.ToString());
            //TODO: Suhail - Need to Update LastAccessTime.
            if (existingWell == null)
            {
                resultObject = _dataProviderCommunicator.GetServerResponseWell<byte[]>($"{DataProviderRouteConstants.GetWell}?wellId={wellId}", accessToken);
                if (resultObject != null && resultObject.Success && resultObject.Data != null)
                {
                    Task.Run(() =>
                    {
                        CacheData newCache = new CacheData
                        {
                            CompressedWell = resultObject.Data,
                            LastAccessTime = DateTime.UtcNow,
                            WellData = GZipCompression.DecompressAndDeserialize<Well>(resultObject.Data),
                            WellDataUpdated = true
                        };
                        _localCacheService.AddItem(wellId.ToString(), newCache);
                    });
                }
            }
            else
            {
                if (UpdateToolCode(existingWell))
                {
                    CacheData newCache = new CacheData(existingWell);
                    resultObject.Data = newCache.CompressedWell;
                    _localCacheService.AddItem(wellId.ToString(), newCache);
                }
                else
                {
                    CacheData cacheData = _localCacheService.GetItem<CacheData>(wellId.ToString());
                    if (cacheData != null && cacheData.CompressedWell != null)
                    {
                        resultObject.Data = cacheData.CompressedWell;
                        //Updating LastAccessTime
                        cacheData.LastAccessTime = DateTime.UtcNow;
                        _localCacheService.AddItem(wellId.ToString(), cacheData);
                    }
                    else
                    {
                        resultObject.AddError("Well Not Found");
                    }
                }
            }
            return resultObject;
        }

        private bool UpdateToolCode(Well well)
        {
            List<Guid> paramsIds = well.OdisseusToolCodeSections
                .Where(section => section.OdisseusToolCodeParams != null)
                .Select(section => section.OdisseusToolCodeParams.Id)
                .Where(id => id != Guid.Empty)
                .ToList();

            if (paramsIds.Count == 0)
            {
                return false;
            }

            List<Guid> missingParamsIds = _dataProviderCommunicator.PostToServer<List<Guid>>($"{DataProviderRouteConstants.GetMissingToolCodeParamsIds}", paramsIds).Data;

            if (missingParamsIds != null)
            {
                List<OdisseusToolCodeSection> sectionsToRemove = well.OdisseusToolCodeSections
                    .Where(section => section.OdisseusToolCodeParams != null && missingParamsIds.Contains(section.OdisseusToolCodeParams.Id))
                    .ToList();

                foreach (var section in sectionsToRemove)
                {
                    well.OdisseusToolCodeSections.Remove(section);
                }

                return sectionsToRemove.Any();
            }

            return false;
        }

        // Admin controller
        public ResultObject<int> GetWellCount(string accessToken)
        {
            return _dataProviderCommunicator.GetServerResponse<int>($"{DataProviderRouteConstants.GetWellCount}", accessToken);
        }

        public ResultObject<Well> GetWellInfo(string accessToken, Guid wellId)
        {
            return _dataProviderCommunicator.GetServerResponse<Well>($"{DataProviderRouteConstants.GetWellInfo}?wellId={wellId}", accessToken);
        }

        public ResultObject<byte[]> GetWells(string accessToken, WellSearchRequest searchRequest)
        {
            return _dataProviderCommunicator.PostToServer<byte[]>($"{DataProviderRouteConstants.GetWells}", searchRequest, accessToken);
        }

        public ResultObject<List<Well>> GetWellsBasicInfos(string accessToken, List<Guid> wellIds)
        {
            return _dataProviderCommunicator.PostToServer<List<Well>>($"{DataProviderRouteConstants.GetWellsBasicInfos}", wellIds, accessToken);
        }

        public ResultObject<Well> GetWellWithInsiteId(string accessToken, string insiteWellId)
        {
            ResultObject<Well> result = new ResultObject<Well>();
            string wellId = _localCacheService.GetWellIdFromInSiteWellID(insiteWellId);
            if (wellId == null)
            {
                result = _dataProviderCommunicator.GetServerResponse<Well>($"{DataProviderRouteConstants.GetWellWithInsiteId}?insiteWellId={Uri.EscapeDataString(insiteWellId)}", accessToken);
                if (result != null && result.Success && result.Data != null)
                {
                    Task.Run(() =>
                    {
                        CacheData newCache = new CacheData
                        {
                            CompressedWell = GZipCompression.SerializeAndCompress(result.Data),
                            LastAccessTime = DateTime.UtcNow,
                            WellData = result.Data,
                            WellDataUpdated = true
                        };
                        _localCacheService.AddItem(result.Data.Id.ToString(), newCache);
                    });
                }
            }
            else
            {
                CacheData existingCache = _localCacheService.GetItem<CacheData>(wellId);
                if (existingCache != null && existingCache.WellData != null)
                {
                    result.Data = existingCache.WellData;
                }
                else
                {
                    result.AddError("Well Not Found");
                }
            }
            return result;
        }

        public ResultObject LockWell(string accessToken, Guid id)
        {
            //TODO: Suhail - remove once lock and unlock works good.
            //ResultObject result = new ResultObject();
            //CacheData existingCache = _localCacheService.GetItem<CacheData>(id.ToString());
            //if (existingCache != null && existingCache.CompressedWell != null)
            //{
            //    Well cacheWell = GetWellFromCache(id.ToString());
            //    if (cacheWell != null)
            //    {
            //        SetLockState(cacheWell, result, accessToken, true);
            //        CacheData newCache = new CacheData(cacheWell);

            //        _localCacheService.AddItem(id.ToString(), newCache);
            //        // SignalR
            //        _serverRealtimeService.BroadcastWellState(id, MxSUpdateActionType.Save);
            //        _serverRealtimeService.BroadcastWellChange(id, MxSSaveCallerEnum.Client);
            //        Task.Run(() =>
            //        {

            //            ResultObject<bool> dataProviderResult = _dataProviderCommunicator.GetServerResponse<bool>($"{DataProviderRouteConstants.LockWell}?Id={id}&username={RequestInfoHelper.GetEmailFromToken(accessToken)}&isBroadcast={false}", accessToken);
            //            if (!dataProviderResult.Success)
            //            {
            //                string errorMessage = "Error on Lock Well to Database.";
            //                _logger.LogCritical(0, dataProviderResult.Message, errorMessage);

            //                _localCacheService.RemoveItem(id.ToString());
            //                _serverRealtimeService.BroadcastSaveWellFailed(id, UpdateErrorMessage(errorMessage) + dataProviderResult.Message);
            //            }
            //        });
            //        result.AddMessage("Success");
            //    }
            //}
            //else
            //{
            //    return _dataProviderCommunicator.GetServerResponse<bool>($"{DataProviderRouteConstants.LockWell}?Id={id}&username={RequestInfoHelper.GetEmailFromToken(accessToken)}&isBroadcast={true}", accessToken);
            //}
            string loggedInUserEmail = EnvironmentHelper.IsRigSite()? _httpContextAccessor.HttpContext.GetMxSUser().Email: RequestInfoHelper.GetEmailFromToken(accessToken);
            return _dataProviderCommunicator.GetServerResponse<bool>($"{DataProviderRouteConstants.LockWell}?Id={id}&username={loggedInUserEmail}&isBroadcast={true}", accessToken);
        }

        public ResultObject UnlockWell(string accessToken, Guid id)
        {
            //TODO: Suhail - remove once lock and unlock works good.
            //ResultObject result = new ResultObject();
            //CacheData existingCache = _localCacheService.GetItem<CacheData>(id.ToString());
            //if (existingCache != null && existingCache.CompressedWell != null)
            //{
            //    Well cacheWell = GetWellFromCache(id.ToString());
            //    if (cacheWell != null)
            //    {
            //        string userName = RequestInfoHelper.GetEmailFromToken(accessToken);
            //        if (cacheWell.Locked && !cacheWell.LockedBy.Equals(userName, StringComparison.InvariantCultureIgnoreCase))
            //        {
            //            string displayName = cacheWell.LockedBy;
            //            result.AddError($"Well {cacheWell.Name} is locked by other user {displayName}.");
            //        }
            //        else
            //        {
            //            SetLockState(cacheWell, result, accessToken, false);
            //        }
            //        CacheData newCache = new CacheData(cacheWell);

            //        _localCacheService.AddItem(id.ToString(), newCache);
            //        // SignalR
            //        _serverRealtimeService.BroadcastWellState(id, MxSUpdateActionType.Save);
            //        _serverRealtimeService.BroadcastWellChange(id, MxSSaveCallerEnum.Client);

            //        Task.Run(() =>
            //        {
            //            ResultObject<bool> dataProviderResult = _dataProviderCommunicator.GetServerResponse<bool>($"{DataProviderRouteConstants.UnlockWell}?Id={id}&username={RequestInfoHelper.GetEmailFromToken(accessToken)}&isBroadcast={false}", accessToken);
            //            if (!dataProviderResult.Success)
            //            {
            //                string errorMessage = "Error on UnLock Well to Database.";
            //                _logger.LogCritical(0, dataProviderResult.Message, errorMessage);

            //                _localCacheService.RemoveItem(id.ToString());
            //                _serverRealtimeService.BroadcastSaveWellFailed(id, UpdateErrorMessage(errorMessage) + dataProviderResult.Message);
            //            }
            //        });
            //        result.AddMessage("Success");
            //    }
            //}
            //else
            //{
            //    return _dataProviderCommunicator.GetServerResponse<bool>($"{DataProviderRouteConstants.UnlockWell}?Id={id}&username={RequestInfoHelper.GetEmailFromToken(accessToken)}&isBroadcast={true}", accessToken);
            //}
            //return result;
            string loggedInUserEmail = EnvironmentHelper.IsRigSite() ? _httpContextAccessor.HttpContext.GetMxSUser().Email : RequestInfoHelper.GetEmailFromToken(accessToken);
            return _dataProviderCommunicator.GetServerResponse<bool>($"{DataProviderRouteConstants.UnlockWell}?Id={id}&username={loggedInUserEmail}&isBroadcast={true}", accessToken);
        }

        public ResultObject<CorrectedSurveyResponse> RetrieveCorrectedSurvey(string accessToken, CorrectedSurveyRequest correctedSurveyRequest)
        {
            return _mxSProcessorCommunicator.PostToServer<CorrectedSurveyResponse>($"{MxSProcessorEndPointConstants.RetrieveCorrectedSurvey}", correctedSurveyRequest, accessToken);
        }

        public ResultObject<CorrectedSurveyResponse> RetrieveCorrectedSurveyFromAgent(string accessToken, byte[] correctedSurveyRequest)
        {
            return _mxSProcessorCommunicator.PostToServer<CorrectedSurveyResponse>($"{MxSProcessorEndPointConstants.RetrieveCorrectedSurveyFromAgent}", correctedSurveyRequest, accessToken);
        }

        public ResultObject UpdateWell(string accessToken, UpdateWellPayload updateWellPayload)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            if (updateWellPayload != null)
            {
                Task.Run(() =>
                {
                    var wellData = GetWell("", updateWellPayload.WellId).Data;
                    var wellName = GZipCompression.DecompressAndDeserialize<Well>(wellData);

                    var saveUndoPayload = new SaveUndoPayload
                    {
                        WellId = updateWellPayload.WellId,
                        InsiteWellId = updateWellPayload.InsiteWellId,
                        LoggedInUser = updateWellPayload.LockedBy,
                        LastUpdated = DateTime.Now,
                        WellName = wellName.Name,
                        WellData = wellData
                    };

                    _mxSWellBackupService.SaveWellForBackup(saveUndoPayload);
                });

                result = _dataProviderCommunicator.PostToServer<bool>($"{DataProviderRouteConstants.UpdateWell}", updateWellPayload, accessToken);
                if (result != null && result.Success)
                {
                    // Update Cache
                    ResultObject<byte[]> getWellResponse = _dataProviderCommunicator.GetServerResponseWell<byte[]>($"{DataProviderRouteConstants.GetWell}?wellId={updateWellPayload.WellId}", accessToken);
                    if (getWellResponse != null && getWellResponse.Success && getWellResponse.Data != null)
                    {
                            Well updatedWell = GZipCompression.DecompressAndDeserialize<Well>(getWellResponse.Data);
                            CacheData newCache = new CacheData
                            {
                                CompressedWell = getWellResponse.Data,
                                LastAccessTime = DateTime.UtcNow,
                                WellData = updatedWell,
                                WellDataUpdated = true
                            };
                            _localCacheService.AddItem(updateWellPayload.WellId.ToString(), newCache);

                            // UpdateWell is the incremental-save path the client actually calls, so the webhook push must run here too
                            TryPushDefinitiveWebhookCorrections(updatedWell);
                    }

                    // SignalR
                    _serverRealtimeService.BroadcastWellState(updateWellPayload.WellId, MxSUpdateActionType.Save);
                    if (updateWellPayload.SaveFrom == "Client")
                    {
                        _serverRealtimeService.BroadcastWellChange(updateWellPayload.WellId, MxSSaveCallerEnum.Client);


                    }
                }
            }
            else
        {
                result.AddError("Error saving the well, the save payload was null");
            }
            return result;
        }

        private ResultObject CanSaveWell(string accessToken, Guid wellId, string insiteWellId, string lockedBy)
        {
            return _dataProviderCommunicator.GetServerResponse<bool>($"{DataProviderRouteConstants.CanSaveWell}?wellId={wellId}&insiteWellId={Uri.EscapeDataString(insiteWellId ?? string.Empty)}&lockedBy={lockedBy}", accessToken);
        }

        private void WellMerge(Well clientWell, Well cacheWell)
        {
            _logger.LogCritical($" SaveWell WellMerge Called  - User : {clientWell.LastEditedBy} - Time : {DateTime.UtcNow} - Well Id : {clientWell.Id} - Well Name : {clientWell.Name} - InSite WellId : {clientWell.InsiteWellId}");
            //Suhail - These properties can be updated from other microservices
            clientWell.ASAMode = cacheWell.ASAMode;
            clientWell.ASAPendingSessionCount = cacheWell.ASAPendingSessionCount;
            clientWell.ASASessionCount = cacheWell.ASASessionCount;
            clientWell.ASAStatusEnum = cacheWell.ASAStatusEnum;
            clientWell.MappedAppUsers = cacheWell.MappedAppUsers;

            Dictionary<Guid, Run> cacheRunsDict = new Dictionary<Guid, Run>();
            foreach (var cacheRun in cacheWell.Runs)
            {
                cacheRunsDict.TryAdd(cacheRun.Id, cacheRun);
            }

            foreach (var clientRun in clientWell.Runs)
            {
                if (clientRun.State == MxSState.Deleted)
                {
                    cacheRunsDict.Remove(clientRun.Id);
                    continue;
                }
                cacheRunsDict.TryGetValue(clientRun.Id, out Run cacheRun);
                if (cacheRun != null)
                {
                    foreach (var cacheRawSurvey in cacheRun.RawSurveys)
                    {
                        RawSurvey clientRawSurvey = clientRun.FindExistingRawSurvey(cacheRawSurvey.DateTime, cacheRawSurvey.Depth);
                        if (clientRawSurvey != null)
                        {
                            if (clientRawSurvey.State == MxSState.Deleted)
                            {
                                clientRun.RawSurveys.Remove(clientRawSurvey);
                            }
                            else if (clientRawSurvey.CorrectedSurvey != null && cacheRawSurvey.CorrectedSurvey != null)
                            {
                                if (clientRawSurvey.CorrectedSurvey.LastEditedTime < cacheRawSurvey.CorrectedSurvey.LastEditedTime)
                                {
                                    clientRun.RawSurveys.Replace(clientRawSurvey, cacheRawSurvey);
                                }
                            }
                        }
                        else
                        {
                            cacheRawSurvey.Solution = null;
                            cacheRawSurvey.Run = null;
                            cacheRawSurvey.Solution = clientRun.FindSolutionForRawSurvey(cacheRawSurvey);
                            cacheRawSurvey.Run = clientRun;
                            clientRun.RawSurveys.Add(cacheRawSurvey);
                        }
                    }
                    cacheRunsDict.Remove(cacheRun.Id);
                }
            }

            // Remove deleted runs
            clientWell.Runs.Remove(run => run.State == MxSState.Deleted);
            clientWell.Runs.AddRange(cacheRunsDict.Values);
        }

        private Well GetWellFromCacheOrDataBase(string accessToken, Guid wellId)
        {
            Well cacheWell = GetWellFromCache(wellId.ToString());
            if (cacheWell == null)
            {
                var resultObject = _dataProviderCommunicator.GetServerResponseWell<byte[]>($"{DataProviderRouteConstants.GetWell}?wellId={wellId}", accessToken);
                if (resultObject != null && resultObject.Success && resultObject.Data != null)
                {
                    cacheWell = GZipCompression.DecompressAndDeserialize<Well>(resultObject.Data);
                    Task.Run(() =>
                    {
                        CacheData newCache = new CacheData
                        {
                            CompressedWell = resultObject.Data,
                            LastAccessTime = DateTime.UtcNow,
                            WellData = GZipCompression.DecompressAndDeserialize<Well>(resultObject.Data),
                            WellDataUpdated = true
                        };
                        _localCacheService.AddItem(wellId.ToString(), newCache);
                    });
                }
            }
            return cacheWell;
        }

        public ResultObject<bool> SaveWell(string accessToken, SaveWellPayload saveWellPayload, MxSSaveCallerEnum saveCallerEnum = MxSSaveCallerEnum.Client, bool broadcastWellChange = true)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            if (saveWellPayload != null)
            {
                ResultObject canSaveResult = CanSaveWell(accessToken, saveWellPayload.WellId, saveWellPayload.InsiteWellId, saveWellPayload.LockedBy);
                if (canSaveResult.Success)
                {
                    CacheData cacheData = new CacheData();
                    if (saveWellPayload.MergeRequired)
                    {
                        Well cacheWell = GetWellFromCacheOrDataBase(accessToken, saveWellPayload.WellId);
                        Well clientWell = GZipCompression.DecompressAndDeserialize<Well>(saveWellPayload.CompressedWell);
                        if (cacheWell != null && clientWell != null)
                        {
                            WellMerge(clientWell, cacheWell);
                        }
                        cacheData.CompressedWell = GZipCompression.SerializeAndCompress(clientWell);
                        cacheData.LastAccessTime = DateTime.UtcNow;
                        saveWellPayload.CompressedWell = cacheData.CompressedWell;
                    }
                    else
                    {
                        cacheData.CompressedWell = saveWellPayload.CompressedWell;
                        cacheData.LastAccessTime = DateTime.UtcNow;
                    }
                    string callerEnum = saveWellPayload.SaveFrom;

                    _localCacheService.AddItem(saveWellPayload.WellId.ToString(), cacheData);
                    _logger.LogCritical($" SaveWell WebApp add to cache - Payload : {cacheData.CompressedWell?.Length}");
                    // SignalR
                    _serverRealtimeService.BroadcastWellState(saveWellPayload.WellId, MxSUpdateActionType.Save);
                    if (callerEnum != null && callerEnum == "Client")
                    {
                        _serverRealtimeService.BroadcastWellChange(saveWellPayload.WellId, MxSSaveCallerEnum.Client);
                    }

                    Task.Run(() =>
                    {
                        cacheData.WellData = GZipCompression.DecompressAndDeserialize<Well>(cacheData.CompressedWell);
                        cacheData.LastAccessTime = DateTime.UtcNow;
                        cacheData.WellDataUpdated = true;
                        _localCacheService.AddItem(saveWellPayload.WellId.ToString(), cacheData);

                        _jobManagerService.SaveWellJobManager(saveWellPayload, callerEnum, broadcastWellChange, accessToken, SaveWellAction);
                    });
                }
                else
                {
                    result.AddResult(canSaveResult);
                }
            }
            else
            {
                result.AddError("Error saving the well, the well object was null");
            }
            return result;
        }

        private void SaveWellAction(SaveWellPayload saveWellPayload, string saveCallerEnum, bool broadcastWellChange, string accessToken)
        {
            try
            {
                JobRequest request = new JobRequest { Payload = saveWellPayload.CompressedWell };
                var dataProviderResult = _dataProviderCommunicator.PostToServerAsync<bool>($"{DataProviderRouteConstants.SaveWell}?saveCaller={saveCallerEnum}&broadcastWellChange={broadcastWellChange}", request, accessToken).Result;
                if (!dataProviderResult.Success)
                {
                    string errorMessage = "Error on Saving Well to Database.";
                    _logger.LogCritical(0, dataProviderResult.Message, errorMessage);

                    _localCacheService.RemoveItem(saveWellPayload.WellId.ToString());
                    _serverRealtimeService.BroadcastSaveWellFailed(saveWellPayload.WellId, UpdateErrorMessage(errorMessage) + dataProviderResult.Message);
                }
                else
                {
                    TryPushDefinitiveWebhookCorrections(saveWellPayload);
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical(0, ex, $"Error saving well: Exception in SaveWellAction");
            }
        }

        private void TryPushDefinitiveWebhookCorrections(SaveWellPayload saveWellPayload)
        {
            try
            {
                if (saveWellPayload.CompressedWell == null)
                {
                    _logger.LogWarning("[WebhookPush] STEP 0 ABORT: SaveWell payload has no CompressedWell. WellId={WellId}", saveWellPayload.WellId);
                    return;
                }
                Well savedWell = GZipCompression.DecompressAndDeserialize<Well>(saveWellPayload.CompressedWell);
                TryPushDefinitiveWebhookCorrections(savedWell);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error pushing definitive webhook corrections for well {WellId}", saveWellPayload.WellId);
            }
        }

        private void TryPushDefinitiveWebhookCorrections(Well well)
        {
            try
            {
                var webhookService = _serviceProvider.GetService(typeof(IWebhookService)) as IWebhookService;
                if (webhookService == null || well == null)
                {
                    _logger.LogWarning("[WebhookPush] STEP 0 ABORT: webhookServiceResolved={Resolved}, hasWell={HasWell}, WellId={WellId}",
                        webhookService != null, well != null, well?.Id);
                    return;
                }

                _logger.LogDebug("[WebhookPush] STEP 0: UpdateWell hook invoking PushDefinitiveCorrections for well {WellId}", well.Id);
                webhookService.PushDefinitiveCorrections(well);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[WebhookPush] STEP 0 EXCEPTION resolving or invoking the webhook push for well {WellId}", well?.Id);
            }
        }


        public ResultObject UploadWell(string accessToken, JobRequest jobRequest)
        {
            return _dataProviderCommunicator.PostToServer<Guid>($"{DataProviderRouteConstants.UploadWell}", jobRequest, accessToken);
        }

        public ResultObject<SubmitSurveysResponse> SubmitSurveys(string accessToken, SurveysSubmission submission)
        {
            return _mxSProcessorCommunicator.PostToServer<SubmitSurveysResponse>($"{MxSProcessorEndPointConstants.SubmitSurvey}", submission, accessToken);
        }

        public ResultObject<SubmitSurveysResponse> SubmitSurveysFromAgent(string accessToken, byte[] submission)
        {
            return _mxSProcessorCommunicator.PostToServer<SubmitSurveysResponse>($"{MxSProcessorEndPointConstants.SubmitSurveysFromAgent}", submission, accessToken);

        }

        public ResultObject<Well> BuildWell(string accessToken, Guid id)
        {
            var well = GetWellInfo(accessToken, id);
            return well;
        }

        public ResultObject<bool> SaveWellInfo(string accessToken, Well wellToSave)
        {
            return _dataProviderCommunicator.PostToServer<bool>(DataProviderRouteConstants.SaveWellInfo, wellToSave, accessToken);
        }

        public ResultObject<bool> SaveWellFromTransfer(string accessToken, SaveWellPayload saveWellPayload)
        {
            if(saveWellPayload != null)
            {
                Well Well = GetWellFromCache(saveWellPayload.WellId.ToString());
                if (Well != null)
                {
                    CacheData newCache = new CacheData
                    {
                        CompressedWell = saveWellPayload.CompressedWell,
                        LastAccessTime = DateTime.UtcNow,
                        WellData = GZipCompression.DecompressAndDeserialize<Well>(saveWellPayload.CompressedWell),
                        WellDataUpdated = true
                    };
                    _localCacheService.AddItem(saveWellPayload.WellId.ToString(), newCache);
                }
            }
            ResultObject<bool> response = _dataProviderCommunicator.PostToServer<bool>(DataProviderRouteConstants.SaveWellFromTransfer, saveWellPayload, accessToken);
            if(response != null && !response.Success)
            {
                _localCacheService.RemoveItem(saveWellPayload.WellId.ToString());
            }
            return response;
        }

        public JobRequest ReadFilesFromContext(JobRequest jobRequest)
        {
            if (_httpContextAccessor.HttpContext.Request.Form.Files.Count > 0)
            {
                foreach (IFormFile streamFile in _httpContextAccessor.HttpContext.Request.Form.Files)
                {
                    if (streamFile != null)
                    {
                        using (MemoryStream memoryStream = new MemoryStream())
                        {
                            streamFile.OpenReadStream();
                            streamFile.CopyTo(memoryStream);
                            jobRequest?.Files.Add(streamFile.Name, memoryStream.ToArray());
                        }
                    }
                }
            }

            return jobRequest;
        }

        public ResultObject<DateTime?> GetAtomicTime(string accessToken)
        {
            ResultObject<DateTime?> result = new ResultObject<DateTime?>();
            result.Data = DateTime.UtcNow;
            return result;
        }


        public RigTimeResponse RigTimeOffsetForSolution(string timeOffset, bool isInverse)
        {
            var result = new RigTimeResponse();
            var timeParts = timeOffset.Split(':');

            if (timeParts.Length != 3 ||
                !int.TryParse(timeParts[0], out int hours) ||
                !int.TryParse(timeParts[1], out int minutes) ||
                !int.TryParse(timeParts[2], out int seconds))
            {
                throw new ArgumentException("Invalid time offset format. Expected format is 'hh:mm:ss'.");
            }

            var timeSpan = new TimeSpan(hours, minutes, seconds);
            var ticks = timeSpan.Ticks;
            timeSpan = TimeSpan.FromMilliseconds(Math.Abs(timeSpan.TotalMilliseconds));
            result.Hours = timeSpan.Hours;
            result.Minutes = timeSpan.Minutes;
            result.Seconds = timeSpan.Seconds;
            result.RigTimeOffsetForBinding = timeSpan.ToString();
            if (isInverse)
            {
                result.RigTimeOffset = -ticks;  // POSITIVE
            }
            else
            {
                result.RigTimeOffset = ticks;   // NEGATIVE
            }
            return result;
        }


        private void SetArchiveState(Well well, ResultObject result, string accessToken, bool state)
        {
            string userName = RequestInfoHelper.GetEmailFromToken(accessToken);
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
            }
        }

        private void SetLockState(Well well, ResultObject result, string accessToken, bool state)
        {
            string userName = RequestInfoHelper.GetEmailFromToken(accessToken);
            if (well.Locked && !well.LockedBy.Equals(userName, StringComparison.InvariantCultureIgnoreCase))
            {
                string displayName = well.LockedBy;
                result.AddError($"Well {well.Name} is locked by other user {displayName}.");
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
                result.AddMessage("Success");
            }
        }

        private Well GetWellFromCache(string wellId)
        {
            CacheData cacheData = _localCacheService.GetItem<CacheData>(wellId);
            if (cacheData == null)
            {
                return null;
            }
            for (int i = 0; i < 10; i++)
            {
                cacheData = _localCacheService.GetItem<CacheData>(wellId);

                if (cacheData.WellDataUpdated && cacheData.WellData != null)
                {
                    return cacheData.WellData;
                }
                else
                {
                    Thread.Sleep(300);
                }
            }
            return GZipCompression.DecompressAndDeserialize<Well>(cacheData?.CompressedWell);
        }

        private static string UpdateErrorMessage(string message)
        {
            return message + $"{Environment.NewLine}Error: ";
        }

    }
}
