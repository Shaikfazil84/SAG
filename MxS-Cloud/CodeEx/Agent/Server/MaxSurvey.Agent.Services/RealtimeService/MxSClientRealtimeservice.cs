using MaxSurvey.Agent.Common.Enums;
using MaxSurvey.Agent.Common.Interfaces;
using MaxSurvey.Agent.Common.Models;
using MaxSurvey.Agent.Common.Models.Comms;
using MaxSurvey.Agent.Infrastructure.Events;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Logging;
using Microsoft.Practices.Prism.Commands;
using Microsoft.Practices.Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Services.RealtimeService
{
    public class MxSClientRealtimeservice : IMxSClientRealtimeservice
    {
        private HubConnection _connection;
        private readonly ILogger<MxSClientRealtimeservice> _logger;
        private static object _lock = new object();
        private Common.Models.MxSServerInfo _serverInfo;
        private SemaphoreSlim _semaphoreSlim = new SemaphoreSlim(1, 1);
        private readonly IEventAggregator _eventAggregator;
        private readonly IApiSettingsService _apiSettingsService;
        private List<ServerDetails> _serverDeatils;

        public MxSClientRealtimeservice(ILoggerFactory loggerFactory, Common.Models.MxSServerInfo serverInfo, IEventAggregator eventAggregator, IApiSettingsService apiSettingsService, List<ServerDetails> serverDeatils)
        {
            _eventAggregator = eventAggregator;
            _apiSettingsService = apiSettingsService;
            _logger = loggerFactory.CreateLogger<MxSClientRealtimeservice>();
            _serverDeatils = serverDeatils;
            _serverInfo = GetServerInfo(_serverDeatils.First().Name);
            Connect();
        }

        public void Connect()
        {
            CreateDefaultProxy();
            RegisterProxyWithEvents();
        }
        private void CreateDefaultProxy()
        {
            CleanupConnection();
            InitConnection();
            if (_connection != null)
            {
                Task.Run(async () =>
                {
                    _connection.ServerTimeout = new TimeSpan(0, 5, 0);
                    await _connection.StartAsync().ContinueWith(continuationAction =>
                    {
                        if (continuationAction.Exception == null)
                        {
                            if (IsConnected())
                            {
                                Console.WriteLine("Connected Successfully");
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
        private void HandleException(Exception ex)
        {
            Console.WriteLine("Exception occured while connecting. Exception : " + ex.Message);
            Reconnect();
        }
        private void CleanupConnection()
        {
            try
            {
                if (_connection != null)
                {
                    _connection.Closed -= connection_Closed;
                    _connection.DisposeAsync();
                    _connection = null;
                }
            }
            catch { }
        }
        private void InitConnection()
        {
            var handler = new HttpClientHandler();

            // Disable the use of proxies
            handler.Proxy = null;
            handler.UseProxy = false;

            // Configure the HubConnectionBuilder with the custom HttpClientHandler
            _connection = new HubConnectionBuilder()
                          .WithUrl($"{_serverInfo.NetworkInfo.Address}:{_serverInfo.NetworkInfo.Port}/{_serverInfo.HubName}", options =>
                          {
                              options.HttpMessageHandlerFactory = _ => handler;
                          })
                          .Build();
            _connection.Closed += connection_Closed;

            Console.WriteLine("Connection is Initialized");
        }
        private async Task connection_Closed(Exception ex)
        {
            await Reconnect();
        }
        public bool IsConnected()
        {
            return _connection != null && _connection.State == HubConnectionState.Connected;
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
                            if (IsConnected())
                            {
                                _eventAggregator.GetEvent<IfsResultsReadyEvent>().Publish(string.Empty);
                            }
                        }
                    }
                    catch { }
                }
            });
        }
        public void Pin(string wellId)
        {
            Pin(new List<string> { wellId });
        }
        public void Pin(List<string> wells)
        {
            Task.Factory.StartNew(delegate
            {
                InvokeMethod("PinWell", wells);
            });
        }

        public void Unpin(string wellId)
        {
            Task.Factory.StartNew(delegate
            {
                InvokeMethod("UnpinWell", wellId);
            });
        }
        private void RegisterProxyWithEvents()
        {
            //_proxy.On<Well>("OnReceive",
            //    data =>
            //    {
            //        if (data == null)
            //        {
            //            return;
            //        }
            //        _eventAggregator.GetEvent<ReceiveBroadcastWellEvent>().Publish(data);
            //    });
            _connection.On<Guid, MxSSaveCallerEnum>("OnSimpleReceive",
                (wellId, SaveCallerEnum) =>
                {
                    if (wellId == null)
                    {
                        return;
                    }
                    HandleNewSurveyReceived(wellId, SaveCallerEnum);
                });
            _connection.On<UpdatePayload>("OnWellStateChange",
                (wellStatePayload) =>
                {
                    if (wellStatePayload != null)
                    {
                        HandleWellStateChange(wellStatePayload);
                    }

                });
            _connection.On<UpdatePayload>("OnAdminSettingsChange",
               (payload) =>
               {
                   if (payload != null)
                   {
                       HandleAdminSettingChange(payload);
                   }
               });
            _connection.On<string, string, string, int, int>("OnIfsComplete",
                (wellId, sessionId, runId, mwdCount, finalCount) =>
                {
                        Task.Factory.StartNew(() => { _eventAggregator.GetEvent<IfsResultsReadyEvent>().Publish(wellId ?? string.Empty); },
                            CancellationToken.None,
                            TaskCreationOptions.None,
                            TaskScheduler.Default);
                });
            //_connection.On<Guid>("OnCustomerReportGenerated",
            //    wellId =>
            //    {
            //        if (wellId == Guid.Empty)
            //        {
            //            return;
            //        }
            //        HandleOnCustomerReportGenerated(wellId);
            //    });
        }
        private void HandleWellStateChange(UpdatePayload payload)
        {
            Task.Factory.StartNew(() => { _eventAggregator.GetEvent<BroadcastWellStatusEvent>().Publish(payload); },
                CancellationToken.None,
                TaskCreationOptions.None,
                TaskScheduler.Default);
        }
        private void HandleAdminSettingChange(UpdatePayload payload)
        {
            Task.Factory.StartNew(() => { _eventAggregator.GetEvent<BradcastAdminSettingsUpdateEvent>().Publish(payload); },
                CancellationToken.None,
                TaskCreationOptions.None,
                TaskScheduler.Default);
        }

        //ToDo - I need to ask kiran sir.

        //private void HandleOnCustomerReportGenerated(Guid wellId)
        //{
        //    Task.Factory.StartNew(() => { _eventAggregator.GetEvent<CustomerReportGeneratedEvent>().Publish(wellId); },
        //        CancellationToken.None,
        //        TaskCreationOptions.None,
        //        TaskScheduler.Default);
        //}

        private void HandleNewSurveyReceived(Guid wellId, MxSSaveCallerEnum saveCallerEnum)
        {
            Task.Factory.StartNew(() => { _eventAggregator.GetEvent<ReceiveBroadcastWellIDEvent>().Publish(new BroadcastWellPayload() { WellId = wellId, SaveCallerEnum = saveCallerEnum }); },
                CancellationToken.None,
                TaskCreationOptions.None,
                TaskScheduler.Default);
        }
        private void InvokeMethod(string methodName, object parameter)
        {
            if (IsConnected() && parameter != null)
            {
                if ((methodName.Equals("UnpinWell")) || (methodName.Equals("PinWell") && (parameter as List<string>).Any()))
                {
                    _connection.SendAsync(methodName, parameter);
                }
            }
        }

        public SignalRConnectionInfo CheckSignalRConnection(string serverName)
        {
            _serverInfo = GetServerInfo(serverName);
            if (_serverInfo != null)
            {
                if (!IsConnected())
                {
                    Connect();
                }
                if (IsConnected())
                {
                    return new SignalRConnectionInfo()
                    {
                        SignalRConnection = ($"{_serverInfo.NetworkInfo.Address}:{_serverInfo.NetworkInfo.Port}/{_serverInfo.HubName}"),
                        IsConnected = true
                    };
                }
            }
            return null;
        }

        private MxSServerInfo GetServerInfo(string serverName)
        {
            ServerDetails server = _serverDeatils?.FirstOrDefault(s => s.Name == serverName);
            if (server != null)
            {
                return _serverInfo = server.MxSServerInfo;
            }
            return null;
        }
    }
}
