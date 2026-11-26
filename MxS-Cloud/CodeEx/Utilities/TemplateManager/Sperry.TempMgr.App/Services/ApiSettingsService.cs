using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.TempMgr.App.Events;
using MaxSurvey.Core.Common.Enums;
using System.IO;
using Microsoft.Practices.Prism.Events;
using MaxSurvey.Core.Common.Constants;
using MaxSurvey.Core.Common.Helpers;
using MaxSurvey.Core.Infrastructure.Interfaces.Services;
using MaxSurvey.Core.Infrastructure.Configuration;
using MaxSurvey.Client.Common.Interfaces;
//using Sperry.TempMgr.App.Configuration;



namespace Sperry.TempMgr.App.Services
{
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export("TempApiSettingsService", typeof(IApiSettingsService))]
    
    public class ApiSettingsService : IApiSettingsService
    {
        private readonly IEventAggregator _eventAggregator;
        private ApiConfigSettings _settings;
        private const string Filename = "ServerConfigSettings.json";
        private ApiServerSettings _selectedServerSettings;
        private List<ApiServerSettings> _backApiServerSettings;

        [ImportingConstructor]
        public ApiSettingsService(IConfigurationProvider configProvider,
                                  IEventAggregator eventAggregator)
        {
            _eventAggregator = eventAggregator;
            CurrentMode = ApiMode.OnlineMode;
            _settings = configProvider.GetConfiguration<ApiConfigSettings>();
            _selectedServerSettings = _settings.GetDefaultServerSettings();
        }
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
            if (CurrentMode != mode)            {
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
        private ApiServerSettings selectedApiServerSettings = null;
        public ApiServerSettings SelectServer(string serverName)
        {
           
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
