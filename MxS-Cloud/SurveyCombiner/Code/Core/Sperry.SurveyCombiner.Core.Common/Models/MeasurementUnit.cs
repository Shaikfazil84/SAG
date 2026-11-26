using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace Sperry.SurveyCombiner.Core.Common.Models
{
    [JsonObject(MemberSerialization = MemberSerialization.OptIn)]
    [Serializable]
    public class MeasurementUnit
    {
        [JsonProperty]
        public string DepthUnit {  get; set; }

        [JsonProperty]
        public string AzimuthUnit {  get; set; }

        [JsonProperty]
        public string InclinationUnit {  get; set; }
    }
}
