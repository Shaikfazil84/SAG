using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using MaxSurvey.ThirdPartyIFS.Enums;
using MaxSurvey.ThirdPartyIFS.Models;
using System.ComponentModel.Composition;
using MaxSurvey.ThirdPartyIFS.Interfaces;
using Microsoft.AspNetCore.SignalR.Client;
using static MaxSurvey.ThirdPartyIFS.MaxSurveyIfsServices;

namespace MaxSurvey.ThirdPartyIFS.Services
{
    [Export(typeof(IMxARealtimeService)), PartCreationPolicy(CreationPolicy.NonShared)]
    public class MxARealtimeService : IMxARealtimeService
    {
        #region MemberVariables

        public HubConnection _connection;
        private const double ReconnectTime = 3;
        private string _pinnedWell = string.Empty;
        private static object _lock = new object();
        private NotificationHandlerDelegate _notificationHandlerDelegate;
        private ServerConnectionParameters _connectionParameters = null;

        #endregion MemberVariables

        #region Constructor

        [ImportingConstructor]
        public MxARealtimeService()
        {
            NetworkChange.NetworkAvailabilityChanged += NetworkChange_NetworkAvailabilityChanged;
            TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;
        }

        #endregion Constructor

        #region PublicMethods

        public bool IsConnected()
        {
            return (_connection != null && _connection.State == HubConnectionState.Connected);
        }

        public async Task Initialize(ServerConnectionParameters connectionParameters, NotificationHandlerDelegate notificationHandlerDelegate)
        {
            try
            {
                _connectionParameters = connectionParameters;
                if (notificationHandlerDelegate == null)
                {
                    throw new ArgumentNullException("Notification Handler Delegate cannot be NULL");
                }
                _notificationHandlerDelegate = notificationHandlerDelegate;

                await Connect();
            }
            catch
            {
                await Reconnect();
            }
        }

        public void Pin(string wellId)
        {
            _pinnedWell = wellId;
            Pin(new List<string> { wellId });
        }

        public void Unpin(string wellId)
        {
            Task.Factory.StartNew(() => InvokeMethod("UnpinWell", wellId));
        }

        #endregion PublicMethods

        #region SupportMethods

        private async Task Connect()
        {
            await CreateDefaultProxy();
            RegisterProxyWithEvents();
        }

        private async Task CreateDefaultProxy()
        {
            CleanupConnection(null);
            InitConnection();

            await _connection.StartAsync().ContinueWith(async t =>
                                                        {
                                                            if (t.Exception == null)
                                                            {
                                                                if (_connection.State != HubConnectionState.Connected)
                                                                {
                                                                    await Reconnect();
                                                                }
                                                            }
                                                            else
                                                            {
                                                                HandleExceptions(t.Exception);
                                                            }
                                                        });
        }

        private void InitConnection()
        {
            _connection = new HubConnectionBuilder()
                .WithUrl($"{_connectionParameters.SignalrUri}/{_connectionParameters.HubName}")
                .Build();
            _connection.Closed += conn_Closed;
        }

        private void RegisterProxyWithEvents()
        {
            _connection.On<Guid, SaveCallerEnum>("OnSimpleReceive",
                (wellId, SaveCallerEnum) =>
                {
                    if (wellId == null)
                    {
                        return;
                    }
                    HandleNewSurveyReceived(wellId, SaveCallerEnum);
                });

            _connection.On<Guid>("OnIFSComplete",
                (wellId) =>
                {
                    if (wellId == null)
                    {
                        return;
                    }
                    HandleNewSurveyReceived(wellId, SaveCallerEnum.ThirdPartyIFS);
                });
        }

        private void HandleNewSurveyReceived(Guid wellId, SaveCallerEnum saveCallerEnum)
        {
            Task.Factory.StartNew(() =>
            {
                if (_notificationHandlerDelegate != null)
                {
                    _notificationHandlerDelegate(wellId);
                }
            }, CancellationToken.None, TaskCreationOptions.None, TaskScheduler.Default);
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
                            Thread.Sleep(TimeSpan.FromSeconds(ReconnectTime));
                            Connect();
                        }
                    }
                    catch { }
                }
            });
        }

        private void Pin(List<string> wells)
        {
            Task.Factory.StartNew(() => InvokeMethod("PinWell", wells));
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

        #region NetworkHandler

        private void TaskScheduler_UnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
        {
            e.SetObserved();
            Reconnect();
        }

        private void NetworkChange_NetworkAvailabilityChanged(object sender, NetworkAvailabilityEventArgs e)
        {
            if (e.IsAvailable)
            {
                Reconnect();
            }
        }

#pragma warning disable CS4014
        private async Task conn_Closed(Exception error)
        {
            await Reconnect();
        }
#pragma warning restore CS4014

        private void HandleExceptions(AggregateException exception)
        {
            Reconnect();
        }

        #endregion NetworkHandler

        private void CleanupConnection(string pinnedWellId)
        {
            try
            {
                if (_connection != null)
                {
                    if (!string.IsNullOrEmpty(pinnedWellId))
                    {
                        Unpin(pinnedWellId);
                    }

                    _connection.Closed -= conn_Closed;
                    _connection.DisposeAsync();
                    _connection = null;
                }
            }
            catch { }
        }

        #endregion SupportMethods

        #region Cleanup

        public void Dispose()
        {
            CleanupConnection(_pinnedWell);
            NetworkChange.NetworkAvailabilityChanged -= NetworkChange_NetworkAvailabilityChanged;
            TaskScheduler.UnobservedTaskException -= TaskScheduler_UnobservedTaskException;
        }

        #endregion Cleanup
    }
}
