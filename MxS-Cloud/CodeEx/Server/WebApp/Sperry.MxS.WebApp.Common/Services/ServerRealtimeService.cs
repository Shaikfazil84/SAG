using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.WebApp.Common.Interfaces;
using Sperry.MxS.WebApp.Common.BroadcastHub;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.Core.Common.Utilities;
using Sperry.MxS.Core.Common.Constants.Routes;

namespace Sperry.MxS.WebApp.Common.Services
{
    public class ServerRealtimeService : IServerRealtimeService
    {
        private IHubContext<RealtimeServiceHub> _hubContext;
        private ILogger _logger;

        public ServerRealtimeService(IHubContext<RealtimeServiceHub> hubContext, ILoggerFactory loggerFactory)
        {
            _hubContext = hubContext;
            _logger = loggerFactory.CreateLogger<RealtimeServiceHub>();
        }

        public void BroadcastWellChange(Guid wellId, MxSSaveCallerEnum saveCallerEnum)
        {
            try
            {
                if (wellId == Guid.Empty)
                {
                    return;
                }
                _hubContext.Clients.Group(wellId.ToString()).SendAsync("OnSimpleReceive", wellId, saveCallerEnum).Wait();

                //  _logger.LogWarning($"{nameof(BroadcastWellChange)} called for wellId: {wellId}");
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"HUB - {ex.Message}");
            }

        }

        public void BroadcastWellState(Guid wellId, MxSUpdateActionType wellAction)
        {
            try
            {
                if (wellId == Guid.Empty)
                {
                    return;
                }
                _hubContext.Clients.All.SendAsync("OnWellStateChange", new UpdatePayload(wellId, MxSUpdateType.Well, wellAction)).Wait();
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"HUB - {ex.Message}");
            }
            //_logger.LogWarning($"{nameof(BroadcastWellState)}  called for wellId: {wellId}");
        }

        public void BroadcastCustomerReportGeneratedForWell(Guid wellId, bool isLoadBalancerCall = false)
        {
            if (wellId != Guid.Empty)
            {
                //var hubContext = GlobalHost.ConnectionManager.GetHubContext<ServerRealtimeService>();
                _hubContext.Clients.Group(wellId.ToString()).SendAsync("OnCustomerReportGenerated", wellId).Wait();
            }

            //if (!isLoadBalancerCall)
            //{
            //    string[] servers = AppSettingsHelper.ReadSetting("LoadBalancerServers").Split(';');
            //    foreach (string server in servers)
            //    {
            //        if (!string.IsNullOrEmpty(server))
            //        {
            //            string target = server + RouteMapConstants.BaseRoute + "/loadbalancer/BroadcastCustomerReport/" + wellId;
            //            var webRequest = new ExternalWebRequest { Url = target };
            //            HTTPUtilities.GetWebpageSourceAsync(webRequest);
            //        }
            //    }
            //}
        }

        public void BroadcastSaveWellFailed(Guid wellId, string errorMessage)
        {
            try
            {
                if (wellId == Guid.Empty)
                {
                    return;
                }
                _hubContext.Clients.Group(wellId.ToString()).SendAsync("OnSaveWellFailed", wellId, errorMessage).Wait();

                //  _logger.LogWarning($"{nameof(BroadcastWellChange)} called for wellId: {wellId}");
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"HUB - {ex.Message}");
            }
        }

        public void BroadcastIfsComplete(Guid wellId, Guid sessionId, Guid? runId, int mwdCount, int finalCount)
        {
            try
            {
                if (wellId == Guid.Empty) return;
                _hubContext.Clients.Group(wellId.ToString())
                    .SendAsync("OnIfsComplete", wellId, sessionId, runId, mwdCount, finalCount).Wait();
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"HUB - {ex.Message}");
            }
        }

        public void BroadcastIfsApprovalChanged(Guid wellId, Guid sessionId, bool isApproved)
        {
            try
            {
                if (wellId == Guid.Empty) return;
                _hubContext.Clients.Group(wellId.ToString())
                    .SendAsync("OnIfsApprovalChanged", wellId, sessionId, isApproved).Wait();
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"HUB - {ex.Message}");
            }
        }
    }
}
