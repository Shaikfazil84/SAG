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

    public class TempPlanSurveys
    {
        [JsonProperty]
        public double? Azimuth { get; set; }

        [JsonProperty]
        public double? Inclination { get; set; }
        [JsonProperty]
        public double Depth { get; set; }

    }
}
