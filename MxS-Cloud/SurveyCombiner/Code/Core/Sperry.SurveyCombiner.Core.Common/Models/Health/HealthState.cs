using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Sperry.SurveyCombiner.Core.Common.Enums;

namespace Sperry.SurveyCombiner.Core.Common.Models.Health
{
    [JsonObject(MemberSerialization = MemberSerialization.OptIn)]
    [Serializable]
    public class HealthState
    {
        [JsonProperty]
        public string Name { get; set; } = string.Empty;

        [JsonProperty]
        public HealthStatusEnum Status { get; set; } = HealthStatusEnum.Pass;

        [JsonProperty]
        public List<string> Message { get; set; } = new List<string>();

    }
}
