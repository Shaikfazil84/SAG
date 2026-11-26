using System;
using Newtonsoft.Json;

namespace Sperry.SurveyCombiner.Core.Common.Models
{
    [JsonObject(MemberSerialization.OptIn)]
    [Serializable]
    public class WellRunIdentifier
    {
        [JsonProperty]
        public string WellId {  get; set; }

        [JsonProperty]
        public string RunNumber { get; set; }
    }
}
