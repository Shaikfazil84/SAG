using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Sperry.SurveyCombiner.Core.Common.Models
{
    [JsonObject(MemberSerialization = MemberSerialization.OptIn)]
    [Serializable]
    public class RecordInformation
    {
        [JsonProperty]
        public string Record {  get; set; }

        [JsonProperty]
        public List<string> Descriptions {  get; set; } = new List<string>();
    }
}
