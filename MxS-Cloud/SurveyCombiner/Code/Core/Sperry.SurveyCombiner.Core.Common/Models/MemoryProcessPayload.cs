using System;
using Newtonsoft.Json;

namespace Sperry.SurveyCombiner.Core.Common.Models
{
    [JsonObject(MemberSerialization = MemberSerialization.OptIn)]
    [Serializable]
    public class MemoryProcessPayload
    {
        [JsonProperty]
        public DatabaseServerInfo DatabaseServerInfo { get; set; }

        [JsonProperty]
        public WellRunIdentifier WellRunIdentifier { get; set; }

        [JsonProperty]
        public RecordInfo PrimaryRecordInfo { get; set; }

        [JsonProperty]
        public RecordInfo SecondaryRecordInfo { get; set; }

        [JsonProperty]
        public RecordInfo ResultRecordInfo { get; set; }
    }
}
