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
    public class IcarusSfeAvexData
    {
        [JsonProperty]
        public double dGxAvex { get; set; }
        [JsonProperty]
        public double dGyAvex { get; set; }
        [JsonProperty]
        public double dGzAvex { get; set; }
        [JsonProperty]
        public double sGxAvex { get; set; }
        [JsonProperty]
        public double sGyAvex { get; set; }
    }
}
