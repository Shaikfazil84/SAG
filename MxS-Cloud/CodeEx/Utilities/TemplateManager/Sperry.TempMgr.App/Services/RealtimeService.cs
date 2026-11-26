using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Threading;
using System.Threading.Tasks;

using Sperry.TempMgr.App.Events;
using MaxSurvey.Core.Common.Enums;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Practices.Prism.MefExtensions.Modularity;
using Microsoft.Practices.Prism.Modularity;

using Microsoft.Practices.Prism.Events;
using Sperry.TempMgr.App.Logging;

using MaxSurvey.Core.Infrastructure.Configuration;
using MaxSurvey.Core.Infrastructure.Interfaces.Services;
using MaxSurvey.Core.Infrastructure.Models;
using Sperry.TempMgr.App.Interfaces.Services;



namespace Sperry.TempMgr.App.Services
{
    [ModuleExport(typeof(RealtimeService))]
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export(typeof(IRealtimeService))]
    public class RealtimeService : IModule, IRealtimeService
    {
        private const double ReconnectTime = 3;
        private readonly IEventAggregator _eventAggregator;
        private readonly IApiSettingsService _apiSettingsService;
        private HubConnection _connection;
        //private IHubProxy _proxy;
        private static object _lock = new object();

        [Import]
        //public Lazy<IMxLogger> Logger { get; set; }
        public Lazy<ITemplateLogger> Logger { get; set; }

        [ImportingConstructor]
        public RealtimeService( IEventAggregator eventAggregator, 
                                IApiSettingsService apiSettingsService  )
        {
            _eventAggregator = eventAggregator;
            _apiSettingsService = apiSettingsService;
            NetworkChange.NetworkAvailabilityChanged += NetworkChange_NetworkAvailabilityChanged;
            TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;
        }


        public void Initialize()
        {
            try
            {
                lock (_lock)
                {
                    Connect();
                }
            }
            catch
            {
                Reconnect().Wait();
            }
        }

        //added connect method because the intial implementation of reconnect called Initialize again, 
        //and if it excepted out, initialize would call reconnect, and eventually cause a stackoverflow exception.
        private void Connect()
        {
            if (_apiSettingsService.CurrentMode != ApiMode.OfflineMode && _apiSettingsService.EnableRealTime)
            {
                CreateDefaultProxy();
                RegisterProxyWithEvents();
            }
        }

        //Rick: was being called by the TaskScheduler_UnobservedTaskException which may not have anything to do with the signalr, thus check to see if we are still connected and if not then reconnect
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
                            Thread.Sleep(TimeSpan.FromSeconds(ReconnectTime));
                            Connect();
                        }
                    }
                    catch { }
                }
            });
        }

        public string Status { get; private set; }

        public void Pin( string wellId )
        {
            Pin(new List<string> {wellId});
        }


        public void Pin( List<string> wells )
        {
            Task.Factory.StartNew(() => InvokeMethod("PinWell", wells));
        }


        public void Unpin( string wellId )
        {
            Task.Factory.StartNew(() => InvokeMethod("UnpinWell", wellId));
        }


        //At present.I do not know what the specific sender is while signalR come across a interal task exception,
        //Should start out to reconnect only relate to get the exception from signalR after know exactly what sender possibe is.
        private void TaskScheduler_UnobservedTaskException( object sender, UnobservedTaskExceptionEventArgs e )
        {
            Logger.Value.Error($"{e.Exception.InnerException.ToString()}");
            e.SetObserved();
            Reconnect();
        }


        //Sometimes SignalR can not get state changed event or catch a error when off the network or unplugin the cable.
        //Subscrib this event to make sure reconnect can work in such case.
        // -Xin LIU 20150311
        private void NetworkChange_NetworkAvailabilityChanged( object sender, NetworkAvailabilityEventArgs e )
        {
            if (e.IsAvailable)
            {
                Reconnect();
            }
            else
            {
                _eventAggregator.GetEvent<RealtimeConnectionStatusEvent>().Publish(RealTimeConnectionState.Disconnected);
            }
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
            _connection.On<Guid, SaveCallerEnum>("OnSimpleReceive",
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
            _connection.On<Guid>("OnCustomerReportGenerated",
                wellId =>
                {
                    if (wellId == Guid.Empty)
                    {
                        return;
                    }
                    HandleOnCustomerReportGenerated(wellId);
                });
            _connection.On<Guid, string>("OnSaveWellFailed",
               (wellId, error) =>
               {
                   if (wellId == null)
                   {
                       return;
                   }
                   HandleSaveWellFailed(wellId, error);
               });
        }

        private void HandleSaveWellFailed(Guid wellId, string errorMessage)
        {
            Task.Factory.StartNew(() => { _eventAggregator.GetEvent<BroadcastSaveWellFailEvent>().Publish(new BroadcastSaveWellFailPayload() { WellId = wellId, ErrorMessage = errorMessage }); },
                CancellationToken.None,
                TaskCreationOptions.None,
                TaskScheduler.Default);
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

        private void HandleOnCustomerReportGenerated(Guid wellId)
        {
            Task.Factory.StartNew(() => { _eventAggregator.GetEvent<CustomerReportGeneratedEvent>().Publish(wellId); },
                CancellationToken.None,
                TaskCreationOptions.None,
                TaskScheduler.Default);
        }


        private void HandleNewSurveyReceived(Guid wellId, SaveCallerEnum saveCallerEnum)
        {
            Task.Factory.StartNew(() => { _eventAggregator.GetEvent<ReceiveBroadcastWellIDEvent>().Publish(new BroadcastWellPayload() { WellId = wellId, SaveCallerEnum = saveCallerEnum }); },
                CancellationToken.None,
                TaskCreationOptions.None,
                TaskScheduler.Default);
        }


        private void CreateDefaultProxy()
        {
            CleanupConnection();
            InitConnection();
            //We need to kick off connection start in a Task else start async never finishes
            Task.Run(async () =>
            {
                _connection.StartAsync().ContinueWith(t =>
                {
                    RealTimeConnectionState state;
                    if (t.Exception == null)
                    {
                       
                        if (_connection.State == HubConnectionState.Connected)
                            state = RealTimeConnectionState.Connected;
                        else
                        {
                            state = RealTimeConnectionState.Disconnected;
                            Reconnect().Wait();
                        }
                    }
                    else
                    {
                        state = RealTimeConnectionState.Disconnected;
                        HandleExceptions(t.Exception);
                    }
                    _eventAggregator.GetEvent<RealtimeConnectionStatusEvent>().Publish(state);
                }).Wait();
            }).Wait();
        }


        private void InitConnection()
        {
            Console.WriteLine("Creating the connection.");
           var settings = _apiSettingsService.SelectedApiServerSettings;
            _connection = new HubConnectionBuilder()
                .WithUrl(settings.SignalRUrl + "ServerRealtimeService")
             //   .WithUrl("https://dev.maxsurvey-api.ienergy.halliburton.com/ServerRealtimeService")
                .Build();
            UpdateConnectionCredentials(settings);
            _connection.Closed += conn_Closed;
        }

        public void CleanupConnection()
        {
            try
            {
                //Sometimes dispose action throw exception. 
                if (_connection != null)
                {
                    _connection.Closed -= conn_Closed;
                    _connection.DisposeAsync();
                    _connection = null;
                }
            }
            catch { }
        }


        //TODO: Please refactor this to get NetWork Credentials of the logged in user
        // nathan - 2015.3.3 - use logged-in user info. handle the cases of Non-COE box related issues,
        // add server info inputs in Login window so that user could provide valid username/password.
        private void UpdateConnectionCredentials(ApiServerSettings settings )
        {
            if (_connection != null || settings != null)
            {
                var credential = string.IsNullOrEmpty(settings.Password) ? CredentialCache.DefaultNetworkCredentials : new NetworkCredential(settings.Username, settings.Password);
                //_connection.Credentials = credential;
            }
        }

#pragma warning disable CS4014
        private async Task conn_Closed(Exception error)
        {
            await Reconnect();
        }
#pragma warning restore  CS4014

        private void HandleExceptions( AggregateException exception )
        {
            Reconnect();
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

        private bool IsConnected()
        {
            return (_connection != null && _connection.State == HubConnectionState.Connected);
        }
    }
}
