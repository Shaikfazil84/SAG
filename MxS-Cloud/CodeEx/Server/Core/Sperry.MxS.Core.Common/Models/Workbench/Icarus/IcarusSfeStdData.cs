using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Models.Workbench.Icarus
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class IcarusSfeStdData
    {
        [JsonProperty]
        public double dGxStd { get; set; }
        [JsonProperty]
        public double dGyStd { get; set; }
        [JsonProperty]
        public double dGzStd { get; set; }
        [JsonProperty]
        public double sGxStd { get; set; }
        [JsonProperty]
        public double sGyStd { get; set; }
        [JsonProperty]
        public double GtStd { get; set; }
    }
}
