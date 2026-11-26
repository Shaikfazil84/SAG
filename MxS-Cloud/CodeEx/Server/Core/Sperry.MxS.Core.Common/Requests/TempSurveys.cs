using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Requests
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]

    public class TempSurveys
    {
        [JsonProperty]
        public int? AzimuthType { get; set; }
        [JsonProperty]
        public double? Bx { get; set; }
        [JsonProperty]
        public double? By { get; set; }
        [JsonProperty]
        public double? Bz { get; set; }
        [JsonProperty]
        public DateTime DateTime { get; set; }
        [JsonProperty]
        public double Depth { get; set; }
        [JsonProperty]
        public double? Gx { get; set; }
        [JsonProperty]
        public double? Gy { get; set; }
        [JsonProperty]
        public double? Gz { get; set; }
        [JsonProperty]
        public double? MWDInclination { get; set; }
        [JsonProperty]
        public double? MWDShortCollar { get; set; }
        [JsonProperty]
        public double? MWDLongCollar { get; set; }
        [JsonProperty]
        public double? Temperature { get; set; }
        [JsonProperty]
        public int? PumpStatus { get; set; }
        [JsonProperty]
        public double? BvMeasured { get; set; }
        [JsonProperty]
        public double? BhMeasured { get; set; }
        [JsonProperty]
        public string? SurveyStatus { get; set; }
        [JsonProperty]
        public int?  ImportSource { get; set; }
        [JsonProperty]
        public bool? isSurveyinsite { get; set; }

        [JsonProperty]
        public double? SagInclination { get; set; }
        [JsonProperty]
        public int? Serialnumber { get; set; }
        [JsonProperty]
        public bool? Enabled { get; set; }
        [JsonProperty]
        public double? GTotal { get; set; }
        [JsonProperty]
        public double? BTotal { get; set; }
        [JsonProperty]
        public double? Azimuth { get; set; }
        [JsonProperty]
        public double? Inclination { get; set; }

        [JsonProperty]
        public double? ToolfaceOffset { get; set; }
        [JsonProperty]
        public DateTime StartTime { get; set; }
        [JsonProperty]
        public DateTime EndTime { get; set; }
        [JsonProperty]
        public int? Type { get; set; }
        [JsonProperty]
        public double? DistanceToBit { get; set; }




    }
}

