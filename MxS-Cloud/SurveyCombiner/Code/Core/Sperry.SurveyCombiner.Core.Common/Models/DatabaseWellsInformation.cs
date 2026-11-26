using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Sperry.SurveyCombiner.Core.Common.Models
{
    [JsonObject(MemberSerialization = MemberSerialization.OptIn)]
    [Serializable]
    public class DatabaseWellsInformation
    {
        [JsonProperty]
        public string ActiveWell {  get; set; }

        [JsonProperty]
        public string ActiveRun {  get; set; }

        [JsonProperty]
        public List<WellInformation> Wells { get; set; } = new List<WellInformation>();
    }
}
