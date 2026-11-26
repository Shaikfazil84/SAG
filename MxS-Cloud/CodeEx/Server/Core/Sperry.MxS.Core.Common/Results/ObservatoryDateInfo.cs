using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Sperry.MxS.Core.Common.Results
{
    [JsonObject(MemberSerialization = MemberSerialization.OptIn)]
    [Serializable]
    public class ObservatoryDateInfo
    {
        [JsonProperty]
        public DateTime StartDate { get; set; }

        [JsonProperty]
        public DateTime StartTime { get; set; }

        [JsonProperty]
        public DateTime EndDate { get; set; }

        [JsonProperty]
        public DateTime EndTime { get; set; }

    }
}
