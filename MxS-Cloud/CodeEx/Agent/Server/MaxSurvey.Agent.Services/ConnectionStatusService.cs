using MaxSurvey.Agent.Common.Constants.Routes;
using MaxSurvey.Agent.Common.Interfaces;
using MaxSurvey.Agent.Common.Interfaces.IServiceManager;
using MaxSurvey.Agent.Common.Models.Results;
using MaxSurvey.Agent.Common.Models;
using MaxSurvey.Agent.Infrastructure.Events;
using Microsoft.Practices.Prism.Events;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Services
{
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export(typeof(IConnectionStatusService))]
    public class ConnectionStatusService : IConnectionStatusService
    {
        private readonly IEventAggregator _eventAggregator;

        private Timer _timer;
        private int _timerInterval;
        private IMxSWebAppCommunicator _mxSWebAppCommunicator;

        [ImportingConstructor]
        public ConnectionStatusService(IEventAggregator eventAggregator , IMxSWebAppCommunicator mxSWebAppCommunicator
            )
        {
            _eventAggregator = eventAggregator;
            _mxSWebAppCommunicator = mxSWebAppCommunicator;
            _timerInterval = Convert.ToInt32(ConfigurationManager.AppSettings["ConnectionStatusCheckPeriodicity"]) * 1000;
        }

        private ConnectionState _serverConnectionState = ConnectionState.Broken;
        public ConnectionState ServerConnectionState
        {
            get
            {
                return _serverConnectionState;
            }
            internal set
            {
                if (_serverConnectionState != value)
                {
                    _serverConnectionState = value;
                    _eventAggregator.GetEvent<ServerConnectionChangedEvent>().Publish(ServerConnectionState);
                }
            }
        }

        //public ResultObject<string> GetServerVersion()
        //{
        //    lock (this)
        //    {
        //        ResultObject<string> serverStatus = new ResultObject<string>();
        //        var serverConnected = false;
        //        try
        //        {
        //            serverStatus = _mxSWebAppCommunicator.GetServerResponse<string>($"{MxSWebAppEndPointConstants.GetVersion}");
        //            if (serverStatus != null && serverStatus.Success)
        //            {
        //                serverConnected = true;
        //            }
        //        }
        //        finally
        //        {
        //            ServerConnectionState = serverConnected ? ConnectionState.Open : ConnectionState.Broken;
        //        }
        //        return serverStatus;
        //    }
        //}

        //public void StartMonitor()
        //{
        //    StopMonitor();
        //    _timer = new Timer(CheckStatus, null, 0, _timerInterval);
        //}

        //public void StopMonitor()
        //{
        //    try
        //    {
        //        if (_timer != null)
        //        {
        //            _timer.Change(int.MaxValue, int.MaxValue);
        //            _timer.Dispose();
        //        }
        //    }
        //    catch { }
        //}
    }
}
