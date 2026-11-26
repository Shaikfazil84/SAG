using MaxSurvey.Agent.Common.Configuration;
using MaxSurvey.Agent.Common.Constants;
using MaxSurvey.Agent.Common.Enums;
using MaxSurvey.Agent.Common.Helpers;
using MaxSurvey.Agent.Common.Interfaces;
using MaxSurvey.Agent.Infrastructure.Events;
using Microsoft.Practices.Prism.Events;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Services
{
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export(typeof(IApiSettingsService))]
    public class ApiSettingsService : IApiSettingsService
    {
        private readonly IEventAggregator _eventAggregator;
        private ApiConfigSettings _settings;
        private const string Filename = "ServerConfigSettings.json";

        private ApiServerSettings _selectedServerSettings;

        [ImportingConstructor]
        public ApiSettingsService( IEventAggregator eventAggregator, IConfigurationProvider configProvider)
        {
            _eventAggregator = eventAggregator;
            CurrentMode = ApiMode.OnlineMode;
            _settings = configProvider.GetConfiguration<ApiConfigSettings>();
            _selectedServerSettings = _settings.GetDefaultServerSettings();
            _backApiServerSettings = new List<ApiServerSettings>();
        }

        private List<ApiServerSettings> _backApiServerSettings;
        public ApiMode CurrentMode { get; private set; }

        public bool EnableRealTime
        {
            get { return _settings.EnableRealTime; }
        }

        public Int16 Heartbeat
        {
            get { return _settings.Heartbeat; }
        }

        public string ProxyUrl
        {
            get { return _settings.ProxyUrl; }
        }

        public void UseApiMode(ApiMode mode)
        {
            if (CurrentMode != mode)
            {
                CurrentMode = mode;
                _eventAggregator.GetEvent<ApiModeChangedEvent>().Publish(CurrentMode);
                //raise event.
            }
        }

        public List<string> GetAvailableServers(bool onlyProduction = false)
        {
            if (onlyProduction)
            {
                return new List<string>(_settings.Servers.Where(x => x.IsProductionServer).Select(x => x.Name));
            }
            return new List<string>(_settings.Servers.Select(x => x.Name));
        }

        public List<string> GetServers()
        {
            var apiServerSettingses = JSonFileHelper.ReadFromFile<ApiConfigSettings>(GetBackupServerConfigFilePath());
            if (apiServerSettingses != null)
            {
                _backApiServerSettings = apiServerSettingses.Servers;
                return new List<string>(apiServerSettingses.Servers.Select(x => x.Name));
            }
            return new List<string>();
        }


        private string GetBackupServerConfigFilePath()
        {

            return Path.Combine(MaxSurveyConstants.ServerSettingsFolder, Filename);
        }

        public ApiServerSettings SelectServer(string serverName)
        {
            var selectedApiServerSettings = _backApiServerSettings.FirstOrDefault(x => x.Name.Equals(serverName));
            if (selectedApiServerSettings == null)
            {
                SelectedApiServerSettings = _settings.SelectServerSettingsByName(serverName);
            }
            else
            {
                SelectedApiServerSettings = selectedApiServerSettings;
            }
            return SelectedApiServerSettings;
        }

        public ApiServerSettings SelectedApiServerSettings
        {
            get { return _selectedServerSettings; }
            private set
            {
                _selectedServerSettings = value;
                _eventAggregator.GetEvent<ApiServerSettingsChangedEvent>().Publish(_selectedServerSettings);
            }
        }

        public Int16 CleanupInterval
        {
            get { return _settings.CleanupInterval; }
        }

        public bool DisableAutomationPeer
        {
            get { return _settings.DisableAutomationPeer; }
        }

        public EmailSettings EmailSettings
        {
            get
            {
                return _settings.EmailSettings;
            }
        }
    }
}
