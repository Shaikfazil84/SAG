using System;
using Newtonsoft.Json;

namespace Sperry.SurveyCombiner.Core.Common.Models
{
    [JsonObject(MemberSerialization = MemberSerialization.OptIn)]
    [Serializable]
    public class Survey
    {
        [JsonProperty]
        public DateTime DateTime { get; set; } = DateTime.MinValue;

        [JsonProperty]
        public double? Azimuth { get; set; }

        [JsonProperty]
        public double? Inclination { get; set; }

        [JsonProperty]
        public double Depth { get; set; }
    }
}
