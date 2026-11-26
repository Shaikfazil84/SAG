using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Models.Workbench.Cazandra.Base
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public abstract class CazandraAveBase
    {
        [JsonProperty]
        public double BcAve { get; set; }
        [JsonProperty]
        public double DipcAve { get; set; }
        [JsonProperty]
        public double BcMavAve { get; set; }
        [JsonProperty]
        public double DipcMavAve { get; set; }
        [JsonProperty]
        public double dBAve { get; set; }
        [JsonProperty]
        public double dDipAve { get; set; }
        [JsonProperty]
        public double BtDipAve { get; set; }
        [JsonProperty]
        public double dBMavAve { get; set; }
        [JsonProperty]
        public double dDipMavAve { get; set; }
        [JsonProperty]
        public double BtDipMavAve { get; set; }
        [JsonProperty]
        public double BGmAve { get; set; }
        [JsonProperty]
        public double BGmMavAve { get; set; }
        [JsonProperty]
        public double dBzSCAve { get; set; }
        [JsonProperty]
        public double dBzMavAve { get; set; }
    }
}
