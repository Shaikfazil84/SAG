using System;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Interfaces;
using Microsoft.AspNetCore.SignalR.Client;
using Newtonsoft.Json;

namespace Sperry.MxS.Core.Infrastructure.RealtimeService
{
    public class MxSClientRealtimeservice : IMxSClientRealtimeservice
    {
        private HubConnection? _connection;
        private readonly ILogger _logger;
        private readonly SemaphoreSlim _reconnectSemaphore = new SemaphoreSlim(1, 1);
        private readonly SemaphoreSlim _broadcastSemaphore = new SemaphoreSlim(1, 1);
        private readonly MxSServerInfo _serverInfo;
        private bool _isManuallyReconnecting = false;
        private DateTime _lastConnectionAttempt = DateTime.MinValue;
        private DateTime _lastSuccessfulConnection = DateTime.MinValue;
        private int _consecutiveFailures = 0;
        private const int MAX_CONSECUTIVE_FAILURES_BEFORE_ALERT = 10;
        
        public MxSClientRealtimeservice(ILoggerFactory loggerFactory, MxSServerInfo serverInfo)
        {
            _logger = loggerFactory.CreateLogger<MxSClientRealtimeservice>();
            _serverInfo = serverInfo;
            _logger.LogInformation($"[SignalR-Init] Initializing SignalR client for hub: {_serverInfo.HubName}");
            
            // Don't block constructor - start connection asynchronously
            _ = ConnectAsync();
        }
        
        private async Task ConnectAsync()
        {
            try
            {
                await CreateDefaultProxyAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[SignalR-Init-Failed] Initial connection attempt failed");
            }
        }
        
        private async Task CreateDefaultProxyAsync()
        {
            await CleanupConnectionAsync();
            InitConnection();
            
            if (_connection != null)
            {
                _connection.ServerTimeout = new TimeSpan(0, 5, 0);
                _connection.HandshakeTimeout = TimeSpan.FromSeconds(30);
                _connection.KeepAliveInterval = TimeSpan.FromSeconds(15);
                
                var hubUrl = $"{_serverInfo.NetworkInfo.Address}:{_serverInfo.NetworkInfo.Port}/{_serverInfo.HubName}";
                _logger.LogInformation($"[SignalR-Connect-Attempt] Attempting to connect to: {hubUrl}");
                
                try
                {
                    _lastConnectionAttempt = DateTime.UtcNow;
                    await _connection.StartAsync();
                    
                    if (IsConnected())
                    {
                        _lastSuccessfulConnection = DateTime.UtcNow;
                        _logger.LogInformation($"[SignalR-Connect-Success] Connected to SignalR hub successfully. URL: {hubUrl}, ConnectionId: {_connection.ConnectionId}, State: {_connection.State}");
                        _isManuallyReconnecting = false;
                        _consecutiveFailures = 0;
                    }
                    else
                    {
                        _consecutiveFailures++;
                        _logger.LogWarning($"[SignalR-Connect-Failed] Connection not active after StartAsync. State: {_connection?.State}, ConsecutiveFailures: {_consecutiveFailures}");
                        
                        // Alert if consistently failing
                        if (_consecutiveFailures >= MAX_CONSECUTIVE_FAILURES_BEFORE_ALERT)
                        {
                            _logger.LogCritical($"[SignalR-Connect-CRITICAL] SignalR has failed {_consecutiveFailures} consecutive times. Real-time updates NOT functioning. LastSuccess: {_lastSuccessfulConnection}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    _consecutiveFailures++;
                    
                    // Use appropriate log level based on failure count
                    var logLevel = _consecutiveFailures >= MAX_CONSECUTIVE_FAILURES_BEFORE_ALERT ? LogLevel.Critical : LogLevel.Error;
                    _logger.Log(logLevel, ex, $"[SignalR-Connect-Exception] Exception connecting to SignalR hub: {hubUrl}, Type: {ex.GetType().Name}, Message: {ex.Message}, InnerException: {ex.InnerException?.Message ?? "None"}, ConsecutiveFailures: {_consecutiveFailures}");
                    
                    // Log full details at Error level
                    _logger.LogError(ex, "[SignalR-Connect-FullException] Full exception details");
                    
                    // Alert if consistently failing
                    if (_consecutiveFailures >= MAX_CONSECUTIVE_FAILURES_BEFORE_ALERT)
                    {
                        _logger.LogCritical($"[SignalR-Connect-CRITICAL] SignalR has failed {_consecutiveFailures} consecutive times. Real-time updates NOT functioning. Check network connectivity to WebApp service.");
                    }
                }
            }
        }
        
        private async Task CleanupConnectionAsync()
        {
            try
            {
                if (_connection != null)
                {
                    var currentState = _connection.State;
                    _logger.LogDebug($"[SignalR-Cleanup] Cleaning up existing connection. State: {currentState}");
                    
                    // Unsubscribe from events
                    _connection.Closed -= connection_Closed;
                    _connection.Reconnecting -= connection_Reconnecting;
                    _connection.Reconnected -= connection_ReConnected;
                    
                    // Stop if running or reconnecting
                    if (currentState == HubConnectionState.Connected || currentState == HubConnectionState.Reconnecting)
                    {
                        try
                        {
                            await _connection.StopAsync();
                            _logger.LogDebug("[SignalR-Cleanup-Stopped] Connection stopped successfully");
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning(ex, "[SignalR-Cleanup-StopFailed] Failed to stop connection gracefully");
                        }
                    }
                    
                    // Dispose connection
                    await _connection.DisposeAsync();
                    _connection = null;
                    _logger.LogDebug("[SignalR-Cleanup-Complete] Connection cleaned up and disposed");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[SignalR-Cleanup-Error] Error during connection cleanup");
            }
        }
        
        private void InitConnection()
        {
            var hubUrl = $"{_serverInfo.NetworkInfo.Address}:{_serverInfo.NetworkInfo.Port}/{_serverInfo.HubName}";
            _logger.LogDebug($"[SignalR-Init-Connection] Initializing connection to: {hubUrl}");
            
            try
            {
                _connection = new HubConnectionBuilder()
                              .WithUrl(hubUrl, options =>
                              {
                                  options.HttpMessageHandlerFactory = (handler) =>
                                  {
                                      if (handler is System.Net.Http.HttpClientHandler clientHandler)
                                      {
                                          // Allow self-signed certificates for internal communication
                                          clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true;
                                      }
                                      return handler;
                                  };
                              })
                              .WithAutomaticReconnect(new CustomRetryPolicy(_logger))
                              .Build();
                
                // Subscribe to events
                _connection.Closed += connection_Closed;
                _connection.Reconnecting += connection_Reconnecting;
                _connection.Reconnected += connection_ReConnected;

                _logger.LogDebug($"[SignalR-Init-Complete] Connection initialized successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"[SignalR-Init-Error] Failed to initialize connection: {ex.Message}");
                throw;
            }
        }

        private Task connection_Reconnecting(Exception? ex)
        {
            _logger.LogWarning(ex, $"[SignalR-Reconnecting-Auto] SignalR automatic reconnection starting. Exception: {ex?.Message ?? "None"}");
            return Task.CompletedTask;
        }

        private Task connection_ReConnected(string? connectionId)
        {
            _isManuallyReconnecting = false;
            _consecutiveFailures = 0;
            _lastSuccessfulConnection = DateTime.UtcNow;
            _logger.LogInformation($"[SignalR-Reconnected-Success] SignalR reconnected successfully. ConnectionId: {connectionId}, URL: {_serverInfo.NetworkInfo.Address}:{_serverInfo.NetworkInfo.Port}/{_serverInfo.HubName}");
            return Task.CompletedTask;
        }

        private async Task connection_Closed(Exception? ex)
        {
            _logger.LogWarning(ex, $"[SignalR-Connection-Closed] SignalR connection closed. URL: {_serverInfo.NetworkInfo.Address}:{_serverInfo.NetworkInfo.Port}/{_serverInfo.HubName}, Exception: {ex?.Message ?? "None"}, Type: {ex?.GetType().Name ?? "None"}");
            
            if (ex != null)
            {
                _logger.LogError(ex, "[SignalR-Connection-Closed-Details] Connection closed with exception details");
            }
            
            // Automatic reconnection has given up - trigger manual reconnection in background
            _logger.LogInformation("[SignalR-Connection-Closed-TriggerManual] Automatic reconnection exhausted, triggering manual reconnection");
            _ = Task.Run(async () => await ReconnectAsync());
        }
        
        public bool IsConnected()
        {
            return _connection != null && _connection.State == HubConnectionState.Connected;
        }

        private async Task<bool> EnsureConnectedAsync()
        {
            if (IsConnected())
            {
                return true;
            }

            var currentState = _connection?.State.ToString() ?? "Null";
            _logger.LogDebug($"[SignalR-EnsureConnection] Connection not active. State: {currentState}, IsManuallyReconnecting: {_isManuallyReconnecting}, ConsecutiveFailures: {_consecutiveFailures}");

            // If automatic reconnection is in progress, wait briefly
            if (_connection?.State == HubConnectionState.Reconnecting)
            {
                _logger.LogDebug("[SignalR-EnsureConnection-Waiting] Waiting briefly for automatic reconnection...");
                
                // Wait max 3 seconds for automatic reconnection
                for (int i = 0; i < 6; i++)
                {
                    await Task.Delay(500);
                    if (IsConnected())
                    {
                        _logger.LogInformation($"[SignalR-EnsureConnection-Success] Connection restored. State: {_connection.State}");
                        return true;
                    }
                    
                    // If state changed from Reconnecting, break
                    if (_connection?.State != HubConnectionState.Reconnecting)
                    {
                        _logger.LogDebug($"[SignalR-EnsureConnection-StateChanged] State changed from Reconnecting to {_connection?.State}");
                        break;
                    }
                }
                
                _logger.LogWarning($"[SignalR-EnsureConnection-AutoFailed] Automatic reconnection did not succeed. State: {_connection?.State}");
            }

            // If still not connected, trigger manual reconnection with throttling
            if (!IsConnected())
            {
                var timeSinceLastAttempt = DateTime.UtcNow - _lastConnectionAttempt;
                
                // Throttle aggressive reconnection attempts
                if (timeSinceLastAttempt.TotalSeconds < 10 && _consecutiveFailures > 3)
                {
                    _logger.LogWarning($"[SignalR-EnsureConnection-Throttled] Throttling reconnection. TimeSinceLastAttempt: {timeSinceLastAttempt.TotalSeconds:F1}s, ConsecutiveFailures: {_consecutiveFailures}");
                    return false;
                }
                
                _logger.LogInformation("[SignalR-EnsureConnection-ManualReconnect] Triggering manual reconnection");
                await ReconnectAsync();
            }
            
            var isConnected = IsConnected();
            _logger.LogDebug($"[SignalR-EnsureConnection-Result] Connection result: {isConnected}, State: {_connection?.State}");
            return isConnected;
        }

        public async void BroadcastWellChange(Guid wellID, MxSSaveCallerEnum saveCallerEnum)
        {
            await _broadcastSemaphore.WaitAsync();
            try
            {
                _logger.LogDebug($"[SignalR-Broadcast-WellChange-Start] WellID: {wellID}, Caller: {saveCallerEnum}");
                
                if (!await EnsureConnectedAsync())
                {
                    _logger.LogWarning($"[SignalR-Broadcast-WellChange-NotConnected] Cannot broadcast - not connected. WellID: {wellID}, State: {_connection?.State}. Real-time update will not be sent.");
                    return;
                }

                await _connection.SendAsync("BroadcastWellChange", wellID, saveCallerEnum);
                _logger.LogDebug($"[SignalR-Broadcast-WellChange-Success] WellID: {wellID}, Caller: {saveCallerEnum}");
            }
            catch (Exception e)
            {
                _logger.LogError(e, $"[SignalR-Broadcast-WellChange-Error] WellID: {wellID}, Caller: {saveCallerEnum}, Error: {e.Message}");
            }
            finally
            {
                _broadcastSemaphore.Release();
            }
        }

        public async void BroadcastWellOnlyUpdate(Well well, MxSSaveCallerEnum saveCallerEnum)
        {
            await _broadcastSemaphore.WaitAsync();
            try
            {
                _logger.LogDebug($"[SignalR-Broadcast-WellOnlyUpdate-Start] WellID: {well?.Id}, WellName: {well?.Name}, Caller: {saveCallerEnum}");
                
                if (!await EnsureConnectedAsync())
                {
                    _logger.LogWarning($"[SignalR-Broadcast-WellOnlyUpdate-NotConnected] Cannot broadcast - not connected. WellID: {well?.Id}, State: {_connection?.State}");
                    return;
                }

                await _connection.SendAsync("BroadcastWellOnlyUpdate", well, well.Id, saveCallerEnum);
                _logger.LogDebug($"[SignalR-Broadcast-WellOnlyUpdate-Success] WellID: {well.Id}, WellName: {well?.Name}, Caller: {saveCallerEnum}");
            }
            catch (Exception e)
            {
                _logger.LogError(e, $"[SignalR-Broadcast-WellOnlyUpdate-Error] WellID: {well?.Id}, WellName: {well?.Name}, Error: {e.Message}");
            }
            finally
            {
                _broadcastSemaphore.Release();
            }
        }

        public async void BroadcastWellState(Guid wellId, MxSUpdateActionType wellAction)
        {
            await _broadcastSemaphore.WaitAsync();
            try
            {
                _logger.LogDebug($"[SignalR-Broadcast-WellState-Start] WellID: {wellId}, Action: {wellAction}");
                
                if (!await EnsureConnectedAsync())
                {
                    _logger.LogWarning($"[SignalR-Broadcast-WellState-NotConnected] Cannot broadcast - not connected. WellID: {wellId}, State: {_connection?.State}");
                    return;
                }

                await _connection.SendAsync("BroadcastWellState", wellId, wellAction);
                _logger.LogDebug($"[SignalR-Broadcast-WellState-Success] WellID: {wellId}, Action: {wellAction}");
            }
            catch (Exception e)
            {
                _logger.LogError(e, $"[SignalR-Broadcast-WellState-Error] WellID: {wellId}, Action: {wellAction}, Error: {e.Message}");
            }
            finally
            {
                _broadcastSemaphore.Release();
            }
        }
        
        public async void BroadcastAdminUpdate(Guid id, MxSUpdateType updateType, MxSUpdateActionType updateTypeAction)
        {
            await _broadcastSemaphore.WaitAsync();
            try
            {
                _logger.LogDebug($"[SignalR-Broadcast-AdminUpdate-Start] ID: {id}, UpdateType: {updateType}, Action: {updateTypeAction}");
                
                if (!await EnsureConnectedAsync())
                {
                    _logger.LogWarning($"[SignalR-Broadcast-AdminUpdate-NotConnected] Cannot broadcast - not connected. ID: {id}, State: {_connection?.State}");
                    return;
                }

                await _connection.SendAsync("BroadcastAdminUpdate", id, updateType, updateTypeAction);
                _logger.LogDebug($"[SignalR-Broadcast-AdminUpdate-Success] ID: {id}, UpdateType: {updateType}, Action: {updateTypeAction}");
            }
            catch (Exception e)
            {
                _logger.LogError(e, $"[SignalR-Broadcast-AdminUpdate-Error] ID: {id}, UpdateType: {updateType}, Action: {updateTypeAction}, Error: {e.Message}");
            }
            finally
            {
                _broadcastSemaphore.Release();
            }
        }
        
        public async void BroadcastWell3MWDResourecUpdate(Guid id, MxS3MWDActionType updateActionType)
        {
            await _broadcastSemaphore.WaitAsync();
            try
            {
                _logger.LogDebug($"[SignalR-Broadcast-3MWDResourceUpdate-Start] ID: {id}, ActionType: {updateActionType}");
                
                if (!await EnsureConnectedAsync())
                {
                    _logger.LogWarning($"[SignalR-Broadcast-3MWDResourceUpdate-NotConnected] Cannot broadcast - not connected. ID: {id}, State: {_connection?.State}");
                    return;
                }

                await _connection.SendAsync("BroadcastWell3MWDResourecUpdate", id, updateActionType);
                _logger.LogDebug($"[SignalR-Broadcast-3MWDResourceUpdate-Success] ID: {id}, ActionType: {updateActionType}");
            }
            catch (Exception e)
            {
                _logger.LogError(e, $"[SignalR-Broadcast-3MWDResourceUpdate-Error] ID: {id}, ActionType: {updateActionType}, Error: {e.Message}");
            }
            finally
            {
                _broadcastSemaphore.Release();
            }
        }

        public async void BroadcastNewWellStatus(string wellName)
        {
            await _broadcastSemaphore.WaitAsync();
            try
            {
                _logger.LogDebug($"[SignalR-Broadcast-NewWellStatus-Start] WellName: {wellName}");
                
                if (!await EnsureConnectedAsync())
                {
                    _logger.LogWarning($"[SignalR-Broadcast-NewWellStatus-NotConnected] Cannot broadcast - not connected. WellName: {wellName}, State: {_connection?.State}");
                    return;
                }

                await _connection.SendAsync("BroadcastNewWellStatus", wellName);
                _logger.LogDebug($"[SignalR-Broadcast-NewWellStatus-Success] WellName: {wellName}");
            }
            catch (Exception e)
            {
                _logger.LogError(e, $"[SignalR-Broadcast-NewWellStatus-Error] WellName: {wellName}, Error: {e.Message}");
            }
            finally
            {
                _broadcastSemaphore.Release();
            }
        }
        
        private async Task ReconnectAsync()
        {
            // Use semaphore to prevent multiple simultaneous manual reconnect attempts
            if (!await _reconnectSemaphore.WaitAsync(0))
            {
                _logger.LogDebug("[SignalR-Reconnect-Skip] Manual reconnection already in progress");
                return;
            }

            try
            {
                _isManuallyReconnecting = true;
                
                var currentState = _connection?.State;
                var hubUrl = $"{_serverInfo.NetworkInfo.Address}:{_serverInfo.NetworkInfo.Port}/{_serverInfo.HubName}";
                
                _logger.LogInformation($"[SignalR-Reconnect-Start] Starting manual reconnection. URL: {hubUrl}, Current State: {currentState}, ConsecutiveFailures: {_consecutiveFailures}");
                
                // If connection is in Reconnecting state, force cleanup
                if (currentState == HubConnectionState.Reconnecting)
                {
                    _logger.LogWarning("[SignalR-Reconnect-ForceCleanup] Connection stuck in Reconnecting state, forcing cleanup");
                }
                
                // Wait before reconnecting (backoff)
                var delaySeconds = Math.Min(2 + (_consecutiveFailures * 2), 30); // 2s to 30s max
                _logger.LogDebug($"[SignalR-Reconnect-Delay] Waiting {delaySeconds}s before reconnection attempt");
                await Task.Delay(TimeSpan.FromSeconds(delaySeconds));
                
                // Recreate connection
                await CreateDefaultProxyAsync();
                
                _logger.LogInformation($"[SignalR-Reconnect-Complete] Manual reconnect completed. IsConnected: {IsConnected()}, State: {_connection?.State}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"[SignalR-Reconnect-Failed] Manual reconnect failed. URL: {_serverInfo.NetworkInfo.Address}:{_serverInfo.NetworkInfo.Port}/{_serverInfo.HubName}, Error: {ex.Message}");
            }
            finally
            {
                _isManuallyReconnecting = false;
                _reconnectSemaphore.Release();
            }
        }
        
        public SignalRResult CheckSignalRConnection()
        {
            var isConnected = IsConnected();
            var url = $"{_serverInfo.NetworkInfo.Address}:{_serverInfo.NetworkInfo.Port}/{_serverInfo.HubName}";
            var state = _connection?.State.ToString() ?? "Null";
            var connectionId = _connection?.ConnectionId ?? "None";
            var timeSinceSuccess = _lastSuccessfulConnection == DateTime.MinValue 
                ? "Never" 
                : $"{(DateTime.UtcNow - _lastSuccessfulConnection).TotalMinutes:F1} minutes ago";
            
            _logger.LogInformation($"[SignalR-Check-Connection] Connection check. IsConnected: {isConnected}, URL: {url}, State: {state}, ConnectionId: {connectionId}, ConsecutiveFailures: {_consecutiveFailures}, LastSuccess: {timeSinceSuccess}");
            
            if (isConnected)
            {
                return new SignalRResult()
                {
                    IsConnected = true,
                    ConnectedUrl = url
                };
            }
            
            _logger.LogWarning($"[SignalR-Check-Connection-Failed] Not connected. State: {state}, ConsecutiveFailures: {_consecutiveFailures}, LastSuccess: {timeSinceSuccess}");
            return null;
        }
    }
    
    // Custom retry policy with progressive backoff
    internal class CustomRetryPolicy : IRetryPolicy
    {
        private readonly ILogger _logger;
        
        public CustomRetryPolicy(ILogger logger)
        {
            _logger = logger;
        }
        
        public TimeSpan? NextRetryDelay(RetryContext retryContext)
        {
            _logger.LogDebug($"[SignalR-RetryPolicy] Retry attempt {retryContext.PreviousRetryCount + 1}, ElapsedTime: {retryContext.ElapsedTime}");
            
            // Give up after 5 attempts (will trigger Closed event for manual reconnection)
            if (retryContext.PreviousRetryCount >= 5)
            {
                _logger.LogWarning($"[SignalR-RetryPolicy-GiveUp] Automatic reconnection giving up after {retryContext.PreviousRetryCount} attempts. Manual reconnection will be triggered.");
                return null; // Give up - this triggers Closed event
            }
            
            // Progressive backoff: 0s, 2s, 5s, 10s, 20s
            var delays = new[] 
            { 
                TimeSpan.Zero,              
                TimeSpan.FromSeconds(2),    
                TimeSpan.FromSeconds(5),    
                TimeSpan.FromSeconds(10),   
                TimeSpan.FromSeconds(20)    
            };
            
            var delay = delays[Math.Min(retryContext.PreviousRetryCount, delays.Length - 1)];
            _logger.LogDebug($"[SignalR-RetryPolicy-Delay] Next retry in {delay.TotalSeconds}s");
            
            return delay;
        }
    }
}
