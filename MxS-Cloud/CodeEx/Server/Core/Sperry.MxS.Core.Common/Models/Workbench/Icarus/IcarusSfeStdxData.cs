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
    public class IcarusSfeStdxData
    {
        [JsonProperty]
        public double dGxStdx { get; set; }
        [JsonProperty]
        public double dGyStdx { get; set; }
        [JsonProperty]
        public double dGzStdx { get; set; }
        [JsonProperty]
        public double sGxStdx { get; set; }
        [JsonProperty]
        public double sGyStdx { get; set; }
    }
}
