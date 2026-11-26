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
    public abstract class CazandraStdBase
    {
        [JsonProperty]
        public double BcStd { get; set; }
        [JsonProperty]
        public double DipcStd { get; set; }
        [JsonProperty]
        public double BcMavStd { get; set; }
        [JsonProperty]
        public double DipcMavStd { get; set; }
        [JsonProperty]
        public double dBStd { get; set; }
        [JsonProperty]
        public double dDipStd { get; set; }
        [JsonProperty]
        public double BtDipStd { get; set; }
        [JsonProperty]
        public double dBMavStd { get; set; }
        [JsonProperty]
        public double dDipMavStd { get; set; }
        [JsonProperty]
        public double BtDipMavStd { get; set; }
        [JsonProperty]
        public double BGmStd { get; set; }
        [JsonProperty]
        public double BGmMavStd { get; set; }
        [JsonProperty]
        public double dBzSCStd { get; set; }
        [JsonProperty]
        public double dBzMavStd { get; set; }
    }
}
