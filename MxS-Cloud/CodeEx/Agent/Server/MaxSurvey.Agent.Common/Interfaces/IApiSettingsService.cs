using MaxSurvey.Agent.Common.Configuration;
using MaxSurvey.Agent.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Interfaces
{
    public interface IApiSettingsService
    {
        ApiMode CurrentMode { get; }

        void UseApiMode(ApiMode mode);

        string ProxyUrl { get; }

        bool EnableRealTime { get; }

        bool DisableAutomationPeer { get; }

        Int16 Heartbeat { get; }

        EmailSettings EmailSettings { get; }

        /// <summary>
        /// This will be used for calling garbage collection value will in Min
        /// </summary>
        Int16 CleanupInterval { get; }

        ApiServerSettings SelectedApiServerSettings { get; }

        ApiServerSettings SelectServer(string serverName);

        List<string> GetAvailableServers(bool OnlyProduction = false);

        List<string> GetServers();


    }
}
