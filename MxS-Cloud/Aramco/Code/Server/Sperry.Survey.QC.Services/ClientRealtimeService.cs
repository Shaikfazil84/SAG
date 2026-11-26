using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.SignalR.Client;
using Serilog;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models;
using Sperry.Survey.QC.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Services
{
    public class ClientRealtimeService : IClientRealtimeService
    {
        private HubConnection _hubConnection;
        private static object _lock = new object();
        private MxSServerInfo _serverInfo;
        private SemaphoreSlim _semaphoreSlim = new SemaphoreSlim(1, 1);
        private IWellUpdateHandlerService _wellUpdateHandlerService;
        public ClientRealtimeService(MxSServerInfo mxSServerInfo, IWellUpdateHandlerService wellUpdateHandlerService)
        {
            _serverInfo = mxSServerInfo;
            _wellUpdateHandlerService = wellUpdateHandlerService;
            Connect();
           
        }

        #region Interface Implementation
        public void SendPinWellboreRequest(Guid wellboreId)
        {
            _semaphoreSlim.Wait();
            try
            {
                List<string> wells = new List<string>();
                wells.Add(wellboreId.ToString());
                _hubConnection?.SendAsync("PinWell", wells).Wait();
            }
            catch (Exception e)
            {
                Log.Error(e, "Error in invoking the PinWellboreInMxS event");
            }
            finally
            {
                _semaphoreSlim.Release();
            }
        }
        #endregion InterfaceImplementation

        #region Support Methods 
        private void InitConnection()
        {
            _hubConnection = new HubConnectionBuilder()
                .WithUrl($"{_serverInfo.NetworkInfo.Address}:{_serverInfo.NetworkInfo.Port}/{_serverInfo.HubName}")
                .Build();
            _hubConnection.Closed += connection_Closed;
        }

        private void RegisterProxyWithEvents()
        {
            _hubConnection.On<Guid, MxSSaveCallerEnum>("OnSimpleReceive",
                (wellId, SaveCallerEnum) =>
                {
                    if (wellId == null)
                    {
                        return;
                    }
                    HandleWellUpdateNotificationRecieved(wellId, SaveCallerEnum);
                });
        }

        private void HandleWellUpdateNotificationRecieved(Guid wellId, MxSSaveCallerEnum saveCallerEnum)
        {
            _wellUpdateHandlerService.HandleWellUpdated(wellId);
        }

        private void CreateDefaultProxy()
        {
            CleanupConnection();
            InitConnection();
            if (_hubConnection != null)
            {
                Task.Run(async () =>
                {
                    _hubConnection.ServerTimeout = new TimeSpan(0, 5, 0);
                    await _hubConnection.StartAsync().ContinueWith(continuationAction =>
                    {
                        if (continuationAction.Exception == null)
                        {
                            if (IsConnected())
                            {
                                Console.WriteLine("Connected Successfully");
                                Log.Error(($"{_serverInfo.NetworkInfo.Address}:{_serverInfo.NetworkInfo.Port}/{_serverInfo.HubName}"));
                            }
                            else
                            {
                                Reconnect().Wait();
                            }
                        }
                        else
                        {
                            HandleException(continuationAction.Exception);
                        }
                    });
                }).Wait();
            }
        }

        private async Task connection_Closed(Exception? ex)
        {
            await Reconnect();
        }

        private void Connect()
        {
            CreateDefaultProxy();
            RegisterProxyWithEvents();
        }

        private void HandleException(Exception ex)
        {
            Console.WriteLine("Exception occurred while connecting. Attempting reconnect...");
            Reconnect();
        }

        private void CleanupConnection()
        {
            try
            {
                if (_hubConnection != null)
                {
                    _hubConnection.Closed -= connection_Closed;
                    _hubConnection.DisposeAsync();
                    _hubConnection = null;
                }
            }
            catch { }
        }

        private Task Reconnect()
        {
            return Task.Run(() =>
            {
                lock (_lock)
                {
                    try
                    {
                        if (!IsConnected())
                        {
                            Console.WriteLine("Reconnecting...");
                            Thread.Sleep(TimeSpan.FromSeconds(3));
                            Connect();
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Error($"Survey QC - ReconnectFailed{ex.Message}");
                    }
                }
            });
        }

        private bool IsConnected()
        {
            return _hubConnection != null && _hubConnection.State == HubConnectionState.Connected;
        }

        #endregion  Support Methods 
    }
}
