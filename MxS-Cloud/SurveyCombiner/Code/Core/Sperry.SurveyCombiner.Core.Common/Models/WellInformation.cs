using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Sperry.SurveyCombiner.Core.Common.Models
{
    [JsonObject(MemberSerialization = MemberSerialization.OptIn)]
    [Serializable]
    public class WellInformation
    {
        [JsonProperty]
        public string WellId { get; set; }

        [JsonProperty]
        public List<RunInformation> RunInformation { get; set; } = new List<RunInformation>();
    }
}
