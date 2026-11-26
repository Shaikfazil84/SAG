using Microsoft.AspNetCore.SignalR;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.WebApp.Common.Interfaces;
using Sperry.MxS.Core.Common.Helpers;
using Microsoft.Extensions.Logging;
using Sperry.MxS.WebApp.Common.Models;
using System;

namespace Sperry.MxS.WebApp.Common.BroadcastHub
{
    public class RealtimeServiceHub : Hub
    {
        private ILocalCacheService _localCacheService;
        private ILogger _logger;
        int i = 0;
        public RealtimeServiceHub(ILocalCacheService localCacheService, ILoggerFactory loggerFactory)
        {
            _localCacheService = localCacheService;
            _logger = loggerFactory.CreateLogger<RealtimeServiceHub>();
        }

        #region group
        public async Task PinWell(List<string> wells)
        {
            if (wells == null)
                return;
            foreach (string id in wells)
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, id);
                await Clients.All.SendAsync("OnWellStateChange", new UpdatePayload(new Guid(id), MxSUpdateType.Well, MxSUpdateActionType.Get));
                _logger.LogWarning($"{nameof(PinWell)} called for wellId: {id}");
            }
        }

        public async Task UnpinWell(string wellId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, wellId);

            _logger.LogWarning($"{nameof(UnpinWell)} called for wellId: {wellId}");
        }
        #endregion

        public void BroadcastData(RawSurvey surveydata)
        {
            surveydata.DateTime = DateTime.Now;
            Clients.All.SendAsync("OnReceive", surveydata).Wait();
        }

        public void BroadcastWellStatus(Well well)
        {
            try
            {
                Clients.All.SendAsync("OnWellStatus", well).Wait();
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"HUB - {ex.Message}");
            }
        }

        public void CallMeToSayPong(string name)
        {

            Clients.All.SendAsync("SendThis", "Hello " + name + ". Am " + System.Environment.MachineName + ". Thanks for pinging me, here is your pong").Wait();
        }

        public void BroadcastTraceLog(TraceLog log)
        {
            Clients.All.SendAsync("OnReceiveLog", log).Wait();
        }

        public void BroadcastWellChange(Guid wellId, MxSSaveCallerEnum saveCallerEnum)
        {
            try
            {
                if (wellId == Guid.Empty)
                {
                    return;
                }
                Clients.Group(wellId.ToString()).SendAsync("OnSimpleReceive", wellId, saveCallerEnum).Wait();
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"HUB - {ex.Message}");
            }

        }

        public void BroadcastWellOnlyUpdate(Well well, Guid wellId, MxSSaveCallerEnum saveCallerEnum)
        {
            _logger.LogCritical($"HUB-BroadcastWellOnlyUpdate Called ---{wellId}----- {well?.Id}-----{well?.Name}");
            try
            {
                if (wellId == Guid.Empty)
                {
                    return;
                }
                if (well != null)
                {
                    CacheData cache = _localCacheService.GetItem<CacheData>(wellId.ToString());
                    if (cache != null)
                    {
                        Well cacheWell;
                        if (cache.WellDataUpdated && cache.WellData != null)
                        {
                            cacheWell = cache.WellData;
                        }
                        else
                        {
                            cacheWell = GZipCompression.DecompressAndDeserialize<Well>(cache.CompressedWell);
                        }
                        _logger.LogCritical($"WebappHub- Well Lock Status {cacheWell.Locked}");
                        cacheWell.Locked = well.Locked;
                        cacheWell.LockedBy = well.LockedBy;
                        cacheWell.Archived = well.Archived;
                        cacheWell.LastEditedBy = well.LastEditedBy;
                        cacheWell.LastEditedTime = well.LastEditedTime;
                        cacheWell.MappedAppUsers = well.MappedAppUsers;
                        cacheWell.ASAMode = well.ASAMode;
                        cacheWell.ASAPendingSessionCount = well.ASAPendingSessionCount;
                        cacheWell.ASASessionCount = well.ASASessionCount;
                        cacheWell.ASAStatusEnum = well.ASAStatusEnum;
                        cacheWell.InsiteWellId = well.InsiteWellId;
                        cacheWell.OriginalInsiteWellId = well.OriginalInsiteWellId;
                        CacheData cacheData = new CacheData
                        {
                            WellData = cacheWell,
                            CompressedWell = GZipCompression.SerializeAndCompress(cacheWell),
                            LastAccessTime = DateTime.UtcNow,
                            WellDataUpdated = true
                        };
                        _localCacheService.AddItem(wellId.ToString(), cacheData);
                    }
                    else
                    {
                        _logger.LogCritical($"HUB - well is not available in cache");
                    }
                    _logger.LogCritical($"HUB-BroadcastWellOnlyUpdate Completed {wellId}");
                }
                Clients.Group(wellId.ToString()).SendAsync("OnSimpleReceive", wellId, saveCallerEnum).Wait();
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"HUB - {ex.Message}");
            }
        }

        public override Task OnDisconnectedAsync(Exception? exception)
        {
            return base.OnDisconnectedAsync(exception);
        }

        public void BroadcastWellState(Guid wellId, MxSUpdateActionType wellAction)
        {
            _logger.LogCritical($"HUB-BroadcastWellState Called  ----- {wellId}");
            try
            {
                if (wellId == Guid.Empty)
                {
                    return;
                }
                Clients.All.SendAsync("OnWellStateChange", new UpdatePayload(wellId, MxSUpdateType.Well, wellAction)).Wait();
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"HUB - {ex.Message}");
            }
        }

        public void BroadcastAdminUpdate(Guid wellId, MxSUpdateType updateType, MxSUpdateActionType updateTypeAction)
        {
            try
            {
                Clients.All.SendAsync("OnAdminSettingsChange", new UpdatePayload(wellId, updateType, updateTypeAction));

                _logger.LogWarning($"{nameof(BroadcastAdminUpdate)} called for wellId: {wellId}");
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"HUB - {ex.Message}");
            }
        }

        public void BroadcastCustomerReportGeneratedForWell(Guid wellId)
        {
            try
            {
                if (wellId != Guid.Empty)
                {
                    Clients.Group(wellId.ToString()).SendAsync("OnCustomerReportGenerated", wellId).Wait();
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"HUB - {ex.Message}");
            }
        }
        public void BroadcastWell3MWDResourecUpdate(Guid wellId, MxS3MWDActionType updateActionType)
        {
            try
            {
                if (wellId != Guid.Empty)
                {
                    Clients.All.SendAsync("On3MWDResourecUpdate", wellId, updateActionType).Wait();
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"HUB - {ex.Message}");
            }
        }

        public void BroadcastAgentMessage(string message, MxSSaveCallerEnum saveCallerEnum)
        {
            try
            {
                if (message != null)
                {
                    Clients.All.SendAsync("BroadcastAgentMessageData", message, saveCallerEnum).Wait();
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"HUB - {ex.Message}");
            }
        }


        public void BroadcastNewWellStatus(string wellName)
        {
            try
            {
                if (wellName != null)
                {
                    Clients.All.SendAsync("OnNewWellUpdate",wellName).Wait();
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"HUB - {ex.Message}");
            }
        }
        public async Task TestHubMethod(string groupId)
        {
            _logger.LogCritical($"TestHubMethod{groupId}");
        }

    }
}
