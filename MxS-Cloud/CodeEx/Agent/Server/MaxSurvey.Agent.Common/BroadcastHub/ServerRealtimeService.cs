using MaxSurvey.Agent.Common.Enums;
using MaxSurvey.Agent.Common.Interfaces;
using MaxSurvey.Agent.Common.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.BroadcastHub
{
    public  class ServerRealtimeService: IServerRealtimeService
    {
        private IHubContext<RealtimeServiceHub> _hubContext;
        private ILogger _logger;
        private readonly SemaphoreSlim _semaphoreSlim = new SemaphoreSlim(1, 1);
        private readonly object _realtimeLock = new object();
        public IList<LogMessage> _logs;

        public ServerRealtimeService(IHubContext<RealtimeServiceHub> hubContext, ILoggerFactory loggerFactory, IList<LogMessage> logs)
        {
            _hubContext = hubContext;
            if(logs == null ) logs = new List<LogMessage>();
            _logs = logs;
            _logger = loggerFactory.CreateLogger<ServerRealtimeService>();
        }

        public void BroadcastAgentMessage(string message, MxSSaveCallerEnum saveCallerEnum)
        {
            _semaphoreSlim.Wait();
            lock (_realtimeLock)
            {
                try
                {
                    if (!String.IsNullOrEmpty(message))
                    {
                        LogMessage logMessage = new LogMessage()
                        {
                            DateTime = DateTime.Now,
                            Message = message
                        };
                        _hubContext.Clients.All.SendAsync("BroadcastAgentMessageData", logMessage, saveCallerEnum).Wait();
                        if(_logs.Count > 5000)
                        {
                            _logs.RemoveAt(0);
                        }
                        _logs.Add(logMessage);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogCritical($"HUB - {ex.Message}");
                }
                finally
                {
                    _semaphoreSlim.Release();
                }
            }
        }

        public void BroadcastactiveWellRun(GetDefaultServerSettings activeWellRun, MxSSaveCallerEnum saveCallerEnum)
        {
            try
            {
                if (activeWellRun != null)
                {
                    _hubContext.Clients.All.SendAsync("BroadcastactiveWellRunData", activeWellRun, saveCallerEnum).Wait();
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"HUB - {ex.Message}");
            }
            finally
            {
            }
        }

        public void BroadcastPlayAudioStatus(bool playStatus, MxSSaveCallerEnum saveCallerEnum)
        {
            try
            {
                if (playStatus)
                {
                    _hubContext.Clients.All.SendAsync("playAudioStatus", playStatus, saveCallerEnum).Wait();
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"HUB - {ex.Message}");
            }
            finally
            {
            }
        }

        public void BroadcastIfsProcessingComplete(string description, bool success, int mwdCount, int finalCount, string message)
        {
            try
            {
                _hubContext.Clients.All.SendAsync("IfsProcessingComplete", description, success, mwdCount, finalCount, message ?? string.Empty).Wait();
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"HUB - {ex.Message}");
            }
        }
    }
}
