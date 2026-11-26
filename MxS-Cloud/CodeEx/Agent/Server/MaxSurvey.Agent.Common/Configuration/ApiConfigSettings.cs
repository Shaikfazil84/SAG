using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Configuration
{
    [Serializable]
    public class ApiConfigSettings
    {

        private List<ApiServerSettings> _servers;

        private ApiServerSettings _selectedApiServerSettings;

        public ApiConfigSettings()
        {
            _servers = new List<ApiServerSettings>();
            _selectedApiServerSettings = null;
            DefaultServerName = "local";
            ProxyUrl = string.Empty;
            EmailSettings = null;
            EnableRealTime = true;
            Heartbeat = 240;
            CleanupInterval = -1;
            DisableAutomationPeer = true;
        }

        public string DefaultServerName { get; set; }
        public string ProxyUrl { get; set; }

        public EmailSettings EmailSettings { get; set; }
        public bool EnableRealTime { get; set; }
        public bool DisableAutomationPeer { get; set; }
        public Int16 Heartbeat { get; set; }

        public Int16 CleanupInterval { get; set; }

        public List<ApiServerSettings> Servers
        {
            get { return _servers; }
            set { _servers = value; }
        }


        public ApiServerSettings SelectServerSettingsByName(string name)
        {
            SelectedServerSettings = Servers.FirstOrDefault(x => string.Compare(x.Name, name, StringComparison.CurrentCultureIgnoreCase) == 0);
            return SelectedServerSettings;
        }


        public ApiServerSettings SelectServerSettingsByHost(string host)
        {
            SelectedServerSettings = Servers.FirstOrDefault(x => string.Compare(x.HostUrl, host, StringComparison.CurrentCultureIgnoreCase) == 0);
            return SelectedServerSettings;
        }

        public ApiServerSettings SelectedServerSettings
        {
            get
            {
                return _selectedApiServerSettings;
            }
            private set { _selectedApiServerSettings = value; }
        }

        public ApiServerSettings GetDefaultServerSettings()
        {
            var result = SelectServerSettingsByName(this.DefaultServerName);
            if (result == null)
            {
                result = Servers[0];
            }
            return result;
        }

    }
}
