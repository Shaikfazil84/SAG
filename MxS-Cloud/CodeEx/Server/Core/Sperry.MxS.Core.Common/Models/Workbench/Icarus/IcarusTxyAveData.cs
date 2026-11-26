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
    public class IcarusTxyAveData
    {
        [JsonProperty]
        public double dGxAve { get; set; }
        [JsonProperty]
        public double dGyAve { get; set; }
        [JsonProperty]
        public double KAve { get; set; }
        [JsonProperty]
        public double GtAve { get; set; }
    }
}
