using System;

namespace Sperry.SurveyCombiner.Core.Common.Models.Configuration
{
    [Serializable]
    public class Keys
    {
        public string ApplicationInsightsAPIKey { get; set; }
        public string SQLKey { get; set; }
        public string AzureSignalRKey { get; set; }
        public string ApplicationInsightsKey { get; set; }

    }
}
