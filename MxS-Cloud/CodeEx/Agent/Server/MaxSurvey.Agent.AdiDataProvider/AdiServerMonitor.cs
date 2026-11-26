using Halliburton.INSITE.ClassAdi;
using MaxSurvey.Agent.Common.Interfaces;
using MaxSurvey.Agent.Common.Models;
using MaxSurvey.Agent.Infrastructure.Events;
using MaxSurvey.Agent.Infrastructure.Helpers;
using Microsoft.Practices.Prism.Events;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.AdiDataProvider
{
    [Export(typeof(IDatabaseServerMonitor))]
    [PartCreationPolicy(CreationPolicy.Shared)]
    public class AdiServerMonitor : IDatabaseServerMonitor
    {
        private AdiEventHandler _adiEventHandler = new AdiEventHandler();
        private AdiDB _adiConnection;
        private static object _adiLock = new object();
        private readonly IEventAggregator _eventAggregator;
        private Timer _serverCheckTimer;
        private Timer _serverChangeCheckTimer;

        private const int SERVER_UP_CHECK_PERIODICITY = 5;

        [ImportingConstructor]
        public AdiServerMonitor(IEventAggregator eventAggregator)
        {
            _eventAggregator = eventAggregator;
            _serverCheckTimer = new Timer(CheckForServerStatus, null, int.MaxValue, int.MaxValue);
            _serverChangeCheckTimer = new Timer(CheckForServerChange, null, int.MaxValue, int.MaxValue);
        }

        public bool StartMonitor(string servername)
        {
            bool returnValue = false;
            ServerName = servername;
            if (CreateAdiConnection(servername))
            {
                RegisterAdiEventHandler(servername);
                returnValue = true;
            }
            else
            {
                _serverCheckTimer.Change(SERVER_UP_CHECK_PERIODICITY * 1000, SERVER_UP_CHECK_PERIODICITY * 1000);
                returnValue = false;
            }
            _serverChangeCheckTimer.Change(SERVER_UP_CHECK_PERIODICITY * 1000, SERVER_UP_CHECK_PERIODICITY * 1000);
            return returnValue;
        }
        public string ServerWellRun
        {
            get
            {
                lock (_adiLock)
                {
                    if (_adiConnection.IsConnected())
                    {
                        return _adiConnection.Server + " | " + _adiConnection.Well + " | " + _adiConnection.Run;
                    }
                    else
                    {
                        return "No Database Connection";
                    }
                }
            }
        }
        private string _serverName = "";
        public string ServerName
        {
            get
            {
                return _serverName;
            }
            set
            {
                _serverName = value;
            }
        }
        public string CurrentWell
        {
            get
            {
                lock (_adiLock)
                {
                    if (_adiConnection.IsConnected())
                    {
                        return _adiConnection.CurrentWell;
                    }
                    else
                    {
                        return "";
                    }
                }
            }
        }
        public string CurrentRun
        {
            get
            {
                lock (_adiLock)
                {
                    if (_adiConnection.IsConnected())
                    {
                        return _adiConnection.CurrentRun;
                    }
                    else
                    {
                        return "";
                    }
                }
            }
        }
        public ConnectionState ServerState
        {
            get
            {
                lock (_adiLock)
                {
                    return _adiConnection.IsConnected() ? ConnectionState.Open : ConnectionState.Broken;
                }
            }
        }
        public void StopMonitor()
        {
            Cleanup();
        }

        private bool CreateAdiConnection(string servername)
        {
            if (string.IsNullOrEmpty(servername))
            {
                servername = RegistryHelper.GetDefaultADIServer();
            }
            _adiConnection = new AdiDB(true);
            _adiConnection.SilentMode = true;
            if (!_adiConnection.Initialize(servername))
                return false;
            return true;

        }
        private void RegisterAdiEventHandler(string servername)
        {
            if (_adiEventHandler == null)
                _adiEventHandler = new AdiEventHandler();
            _adiEventHandler.RunChangeEvent +=
                () => RunChangeEvent(servername);
            _adiEventHandler.ServerDownEvent +=
                () => ServerDownEvent(servername);

            _adiConnection.EventHandler = _adiEventHandler;
        }

        #region EventHandlers

        private void RunChangeEvent(string servername)
        {
            lock (_adiLock)
            {
                _eventAggregator.GetEvent<ActiveWellRunChangedEvent>().Publish(ServerWellRun);
            }
        }
        private void ServerDownEvent(string servername)
        {
            lock (_adiLock)
            {
                lock (_serverCheckTimer)
                {
                    _serverCheckTimer.Change(SERVER_UP_CHECK_PERIODICITY * 1000, SERVER_UP_CHECK_PERIODICITY * 1000);
                }
                _eventAggregator.GetEvent<DatabaseConnectionChangedEvent>().Publish(ConnectionState.Broken);
            }
        }
        private void CheckForServerChange(object state)
        {
            lock (_serverCheckTimer)
            {
                string servername = RegistryHelper.GetDefaultADIServer();
                if (!ServerName.Equals(servername))
                {
                    StopMonitor();
                    StartMonitor(servername);
                    _eventAggregator.GetEvent<DatabaseServerChangeEvent>().Publish(servername);
                }
            }
        }
        private void CheckForServerStatus(object state)
        {
            lock (_serverCheckTimer)
            {
                _serverCheckTimer.Change(int.MaxValue, int.MaxValue);
                bool isSuccess = false;
                string servername = ServerName;
                using (AdiDB adi = new AdiDB())
                {
                    if (string.IsNullOrEmpty(servername))
                    {
                        servername = RegistryHelper.GetDefaultADIServer();
                    }
                    adi.SilentMode = true;
                    if (adi.Initialize(servername))
                    {
                        isSuccess = true;
                    }
                }
                if (isSuccess)
                {
                    StopMonitor();
                    StartMonitor(servername);
                    _eventAggregator.GetEvent<DatabaseConnectionChangedEvent>().Publish(ServerState);
                }
                else
                {
                    _serverCheckTimer.Change(SERVER_UP_CHECK_PERIODICITY * 1000, SERVER_UP_CHECK_PERIODICITY * 1000);
                }
            }
        }

        #endregion EventHandlers

        #region Cleanup
        public void Dispose()
        {
            Cleanup();
        }
        private void Cleanup()
        {
            lock (_serverCheckTimer)
            {
                _serverCheckTimer.Change(int.MaxValue, int.MaxValue);
                _serverChangeCheckTimer.Change(int.MaxValue, int.MaxValue);
            }
            CloseAdiConnection();
        }
        private void CloseAdiConnection()
        {
            try
            {
                lock (_adiLock)
                {
                    _adiEventHandler = null;
                    if (_adiConnection != null)
                    {
                        _adiConnection.Dispose();
                    }
                }
            }
            catch { }
        }

        #endregion Cleanup
    }
}
