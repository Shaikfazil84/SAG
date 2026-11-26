using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Sperry.SurveyCombiner.Core.Common.Models
{
    [JsonObject(MemberSerialization = MemberSerialization.OptIn)]
    [Serializable]
    public class RunInformation
    {
        [JsonProperty]
        public string Run {  get; set; }

        [JsonProperty]
        public List<RecordInformation> PrimaryRecordInformation { get; set; } = new List<RecordInformation>();

        [JsonProperty]
        public List<RecordInformation> SecondaryRecordInformation { get; set; } = new List<RecordInformation>();

        [JsonProperty]
        public List<RecordInformation> ResultRecordInformation { get; set; } = new List<RecordInformation>();
       
    }
}
