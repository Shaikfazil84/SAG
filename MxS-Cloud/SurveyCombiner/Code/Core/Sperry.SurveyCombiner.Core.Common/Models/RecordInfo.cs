using System;
using Newtonsoft.Json;

namespace Sperry.SurveyCombiner.Core.Common.Models
{
    [JsonObject(MemberSerialization = MemberSerialization.OptIn)]
    [Serializable]
    public class RecordInfo
    {
        [JsonProperty]
        public string Record {  get; set; }

        [JsonProperty]
        public string Description { get; set; }
    }
}
