using MaxSurvey.Agent.Common.Enums;
using MaxSurvey.Agent.Common.Models;
using MaxSurvey.Agent.Common.Models.Surveys;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.BroadcastHub
{
    public class RealtimeServiceHub : Hub
    {
        private ILogger _logger;
        public RealtimeServiceHub( ILoggerFactory loggerFactory)
        {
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

        public async Task KeepAlive()
        { 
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

        public void BroadcastWellChange(Guid wellId, MxSSaveCallerEnum saveCallerEnum)
        {
            try
            {
                if (wellId == Guid.Empty)
                {
                    return;
                }
                Clients.Group(wellId.ToString()).SendAsync("OnSimpleReceive", wellId, saveCallerEnum).Wait();

                //  _logger.LogWarning($"{nameof(BroadcastWellChange)} called for wellId: {wellId}");
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"HUB - {ex.Message}");
            }

        }

        public override Task OnDisconnectedAsync(Exception exception)
        {
            _logger.LogCritical($"OnDisconnectedAsync - {exception?.Message}");
            return base.OnDisconnectedAsync(exception);
        }

        public void BroadcastWellState(Guid wellId, MxSUpdateActionType wellAction)
        {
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
            //_logger.LogWarning($"{nameof(BroadcastWellState)}  called for wellId: {wellId}");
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

                    // _logger.LogWarning($"{nameof(BroadcastCustomerReportGeneratedForWell)} called for wellId: {wellId}");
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

                    // _logger.LogWarning($"{nameof(BroadcastWell3MWDResourecUpdate)} called for wellId: {wellId}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"HUB - {ex.Message}");
            } 
        }



    }
}
