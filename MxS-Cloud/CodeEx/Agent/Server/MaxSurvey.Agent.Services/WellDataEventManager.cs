using MaxSurvey.Agent.Common.Constants;
using MaxSurvey.Agent.Common.Interfaces;
using MaxSurvey.Agent.Infrastructure.Events;
using Microsoft.Practices.Prism.Events;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MaxSurvey.Agent.Infrastructure.Extensions;
using Microsoft.Practices.Prism.Logging;
using MaxSurvey.Agent.Common.Enums;
using MaxSurvey.Agent.Common.Models;
using MaxSurvey.Agent.Infrastructure.Helpers;
using Microsoft.Extensions.Logging;
using Serilog.Core;
using Serilog;

namespace MaxSurvey.Agent.Services
{
    public class WellDataEventManager : IEventChangehandlers
    {
        private readonly IEventAggregator _eventAggregator;
        private IWellMonitor _wellMonitor;
        private readonly ISendService _sendService;
        private readonly IReceiveService _receiveService;
        private readonly ISurveyDataSchemaProvider _surveyDataSchemaProvider;
        private readonly IServerRealtimeService _clientRealtimeservice;
        private readonly IDatabaseServerMonitor _databaseServerMonitor;
        private readonly ILogger<WellDataEventManager> _logger;
        private readonly IUserSettings _userSettings;
        private readonly IIfsService _ifsService;
        private readonly IIfsReceiveService _ifsReceiveService;
        private string DEFAULT_SERVER_NAME = "";

        public string ServerWellRun { get; set; }

        public ConnectionState DatabaseServerStatus { get; set; } = ConnectionState.Broken;

        public ConnectionState ServerStatus { get; set; } = ConnectionState.Broken;

        public bool IsSendReceiveEnabled { get; set; } = true;

        public ActiveWellRun _activeWellRunserver;

        public WellDataEventManager(ILoggerFactory loggerFactory, IEventAggregator eventAggregator, IWellMonitor wellMonitor, ISendService sendService,
            ISurveyDataSchemaProvider surveyDataSchemaProvider, IUserSettings userSettings, IDatabaseServerMonitor databaseServerMonitor,
            IServerRealtimeService mxSClientRealtimeservice, IReceiveService receiveService, ActiveWellRun activeWellRun,
            IIfsService ifsService, IIfsReceiveService ifsReceiveService)
        {
            _logger = loggerFactory.CreateLogger<WellDataEventManager>();
            _databaseServerMonitor = databaseServerMonitor;
            _eventAggregator = eventAggregator;
            _wellMonitor = wellMonitor;
            _sendService = sendService;
            _receiveService = receiveService;
            _userSettings = userSettings;
            _clientRealtimeservice = mxSClientRealtimeservice;
            _surveyDataSchemaProvider = surveyDataSchemaProvider;
            _activeWellRunserver = activeWellRun;
            _ifsService = ifsService;
            _ifsReceiveService = ifsReceiveService;
            Initialize();
        }

        #region PublicMethods

        public GetDefaultServerSettings GetActiveServerWellRun()
        {
            //return await Task.Run(() =>
            {
                try
                {
                    string[] insiteWellRun = _databaseServerMonitor?.ServerWellRun.Split('|');
                    if (insiteWellRun.Length == 3)
                    {
                        _activeWellRunserver.ServerName = String.IsNullOrEmpty(insiteWellRun[0]) ? null : insiteWellRun[0];
                        _activeWellRunserver.ActiveWell = String.IsNullOrEmpty(insiteWellRun[1]) ? null : insiteWellRun[1];
                        _activeWellRunserver.ActiveRun = String.IsNullOrEmpty(insiteWellRun[2]) ? null : insiteWellRun[2];

                        GetDefaultServerSettings getDefaultServerSettings = new GetDefaultServerSettings()
                        {
                            ActiveWellRun = _activeWellRunserver,
                            IsEnableRecive = _userSettings.EnableReceive,
                            IsEnableSend = _userSettings.EnableSend,
                            IsEnableIfs = _userSettings.EnableIfs,
                            IfsRecordName = _userSettings.IfsRecordName,
                            IfsDescription = _userSettings.IfsDescription,
                            IsEnableSagMonitoring = _userSettings.EnableSagMonitoring,
                            SagDescription = _userSettings.SagDescription
                        };

                        return getDefaultServerSettings;
                    }
                    else
                    {
                        GetDefaultServerSettings getDefaultServerSettings = new GetDefaultServerSettings()
                        {
                            ActiveWellRun = null,
                            IsEnableRecive = _userSettings.EnableReceive,
                            IsEnableSend = _userSettings.EnableSend,
                            IsEnableIfs = _userSettings.EnableIfs,
                            IfsRecordName = _userSettings.IfsRecordName,
                            IfsDescription = _userSettings.IfsDescription,
                            IsEnableSagMonitoring = _userSettings.EnableSagMonitoring,
                            SagDescription = _userSettings.SagDescription,
                            ErrorMessage = "No Database Connection"
                        };

                        return getDefaultServerSettings;
                    }
                }
                catch (Exception ex)
                { }
                return null;
            };
        }

        #endregion PublicMethods

        #region PrivateMethods

        private void RegisterForEvents()
        {
            _eventAggregator.GetEvent<ActiveWellRunChangedEvent>().SubscribeAfterUnsubscribe(WellRunChangeHandler);
            _eventAggregator.GetEvent<DatabaseConnectionChangedEvent>().SubscribeAfterUnsubscribe(DatabaseConnectionChangeHandler);
            _eventAggregator.GetEvent<ServerConnectionChangedEvent>().SubscribeAfterUnsubscribe(ServerConnectionChangeHandler);
            _eventAggregator.GetEvent<SendReceiveBusyChangedEvent>().SubscribeAfterUnsubscribe(SendReceiveBusyChangedEventHandler);
            _eventAggregator.GetEvent<DatabaseServerChangeEvent>().SubscribeAfterUnsubscribe(DatabaseServerChangeEventHandler);
        }

        private void Initialize()
        {
            _databaseServerMonitor.StartMonitor(DEFAULT_SERVER_NAME);
            _userSettings.NotifyOption = NotificationOption.BackCorrected;
            InitWellMonitor();
            RegisterForEvents();

        }

        private void SendReceiveBusyChangedEventHandler(bool state)
        {
            IsSendReceiveEnabled = !(_sendService.IsBusy || _receiveService.IsBusy);
        }

        private void DatabaseServerChangeEventHandler(string newServerName)
        {
            Log.Information($"Database server is changed to {newServerName}");
            _clientRealtimeservice.BroadcastAgentMessage($"Database server is changed to {newServerName}", MxSSaveCallerEnum.Agent);
            DatabaseServerStatus = _databaseServerMonitor.ServerState;
            ServerWellRun = _databaseServerMonitor.ServerWellRun;
            GetDefaultServerSettings activeWellRun = GetActiveServerWellRun();
            _clientRealtimeservice.BroadcastactiveWellRun(activeWellRun, MxSSaveCallerEnum.Agent);
            ReInitServices();
        }

        private void ServerConnectionChangeHandler(ConnectionState state)
        {
            if (ServerStatus != state)
            {
                ServerStatus = state;
                if (state == ConnectionState.Broken)
                {
                    Log.Information("MaxSurvey server is down");
                    _clientRealtimeservice.BroadcastAgentMessage("MaxSurvey server is down", MxSSaveCallerEnum.Agent);
                    StopAllServices();
                }
                else
                {
                    Log.Information("MaxSurvey server is up");
                    _clientRealtimeservice.BroadcastAgentMessage("MaxSurvey server is up", MxSSaveCallerEnum.Agent);
                    ReInitServices();
                }
            }
        }

        private void WellRunChangeHandler(string serverWellRun)
        {
            ServerWellRun = serverWellRun;
            Log.Information("The services being initialized to monitor for " + serverWellRun);
            _clientRealtimeservice.BroadcastAgentMessage("The services being initialized to monitor for " + serverWellRun, MxSSaveCallerEnum.Agent);

            ClearIfsSelectionOnWellChange();

            GetDefaultServerSettings activeWellRun = GetActiveServerWellRun();
            _clientRealtimeservice.BroadcastactiveWellRun(activeWellRun, MxSSaveCallerEnum.Agent);
            ReInitServices();
        }

        private void ClearIfsSelectionOnWellChange()
        {
            _ifsService.StopAutoProcessing();
            _userSettings.IfsRecordName = "";
            _userSettings.IfsDescription = "";
            _userSettings.IfsDepthVariable = "";
            _userSettings.IfsInclinationVariable = "";
            _userSettings.IfsAzimuthVariable = "";
        }

        private void DatabaseConnectionChangeHandler(ConnectionState state)
        {
            DatabaseServerStatus = state;
            ServerWellRun = _databaseServerMonitor.ServerWellRun;
            GetDefaultServerSettings activeWellRun = GetActiveServerWellRun();
            if (state == ConnectionState.Broken)
            {
                Log.Information("Database server is down");
                _clientRealtimeservice.BroadcastAgentMessage("Database server is down", MxSSaveCallerEnum.Agent);
                _clientRealtimeservice.BroadcastactiveWellRun(activeWellRun, MxSSaveCallerEnum.Agent);
                StopAllServices();
            }
            else
            {
                Log.Error("Database server is up");
                _clientRealtimeservice.BroadcastAgentMessage("Database server is up", MxSSaveCallerEnum.Agent);
                _clientRealtimeservice.BroadcastactiveWellRun(activeWellRun, MxSSaveCallerEnum.Agent);
                ReInitServices();
            }
        }

        private void ReInitServices()
        {
            StopAllServices();
            System.Threading.Thread.Sleep(5000); //Allow the database to release all the resources and connections.
            InitAllServices();

        }

        private void StopAllServices()
        {
            StopWellMonitoring();
            StopSendService();
            StopReceiveService();
            _ifsService.StopAutoProcessing();
            _ifsReceiveService.StopReceiveService();
        }

        private void StopWellMonitoring()
        {
            if (_wellMonitor != null)
            {
                _wellMonitor.StopMonitoring();
                //_wellMonitor = null;
            }
        }

        private void StopSendService()
        {
            _sendService.StopSendService();
        }

        private void StopReceiveService()
        {
            _receiveService.StopReceiveService();
        }

        private void InitAllServices()
        {
            InitWellMonitor();
            InitSend();
            InitReceive();
            InitIfsAutoProcessing();
            InitIfsReceive();
            InitSagMonitoring();
        }

        private void InitIfsAutoProcessing()
        {
            if (_userSettings.EnableSend && _userSettings.EnableIfs
                && !string.IsNullOrWhiteSpace(_userSettings.IfsRecordName)
                && !string.IsNullOrWhiteSpace(_userSettings.IfsDescription))
                _ifsService.StartAutoProcessing(_userSettings.IfsRecordName, _userSettings.IfsDescription,
                    _userSettings.IfsDepthVariable, _userSettings.IfsInclinationVariable, _userSettings.IfsAzimuthVariable);
            else
                _ifsService.StopAutoProcessing();
        }

        private void InitIfsReceive()
        {
            // IFS Results Receive requires Receive AND IFS enabled — same pattern as MaxSurvey survey write-back.
            // Processing happens via Send+IFS; write-back to InSite only when Receive is also enabled.
            if (_userSettings.EnableReceive && _userSettings.EnableIfs)
                _ifsReceiveService.StartReceiveService();
            else
                _ifsReceiveService.StopReceiveService();
        }

        private void InitSagMonitoring()
        {
            // Register the user-configured sag description for ADI notifications.
            // This runs on every ReInit (well change, server reconnect) to ensure the custom key is re-registered.
            if (_userSettings.EnableSend && _userSettings.EnableSagMonitoring && !string.IsNullOrWhiteSpace(_userSettings.SagDescription))
            {
                string sagKey = MxSConstants.SurveyRecordName + "|" + _userSettings.SagDescription.Trim();
                _wellMonitor.AddNewRecordsForMonitoring(new List<string> { sagKey });
            }
        }

        private void InitSend()
        {
            if (_userSettings.EnableSend)
            {
                _sendService.StartSendService();
            }
            else
            {
                _sendService.StopSendService();
            }
        }

        private void InitReceive()
        {
            if (_userSettings.EnableReceive)
            {
                _receiveService.StartReceiveService();
            }
            else
            {
                _receiveService.StopReceiveService();
            }
        }

        private void InitWellMonitor()
        {
            if (_wellMonitor != null)
            {
                _wellMonitor.StopMonitoring();
            }
            //_wellMonitor = ContainerProvider.Container.GetExportedValue<IWellMonitor>();
            string errorMessage = "";
            if (!_wellMonitor.StartMonitor(GetWellConnectionInfo(), _surveyDataSchemaProvider.GetSurveyKeysToMonitor(), ref errorMessage))
            {
                Log.Information(String.Format("Failed to initialize database monitoring\n{0}", errorMessage));
                //_clientRealtimeservice.BroadcastAgentMessage(String.Format("Failed to initialize database monitoring\n{0}", errorMessage), MxSSaveCallerEnum.Agent);
            }
        }

        private WellConnectionInfo GetWellConnectionInfo()
        {
            return new WellConnectionInfo() { ServerName = _databaseServerMonitor.ServerName, WellID = _databaseServerMonitor.CurrentWell };
        }


        #endregion PrivateMethods
    }
}
