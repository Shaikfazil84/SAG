using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Models.Workbench.Cazandra.Base;

namespace Sperry.MxS.Core.Common.Models.Workbench.Cazandra
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class CazandraSfeAveData : CazandraAveBase
    {
        [JsonProperty]
        public double dBxAve { get; set; }
        [JsonProperty]
        public double dByAve { get; set; }
        [JsonProperty]
        public double dBzAve { get; set; }
        [JsonProperty]
        public double SxAve { get; set; }
        [JsonProperty]
        public double SyAve { get; set; }
    }
}
