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
    public class CazandraDiyData : CazandraDataBase
    {
        public CazandraDiyData()
        {
            DataGridName = "WbCazDiyGrid";
        }
        [JsonProperty]
        public double? BGm { get; set; }
        [JsonProperty]
        public double? BGmMav { get; set; }
        [JsonProperty]
        public double? BzMisAng { get; set; }
        [JsonProperty]
        public double? BzMisDir { get; set; }
        [JsonProperty]
        public double? dBx { get; set; }
        [JsonProperty]
        public double? dBy { get; set; }
        [JsonProperty]
        public double? dBz { get; set; }
        [JsonProperty]
        public double? dBzMAv { get; set; }
        [JsonProperty]
        public double? dBzSc { get; set; }
        [JsonProperty]
        public double? Sx { get; set; }
        [JsonProperty]
        public double? Sxy { get; set; }
        [JsonProperty]
        public double? SxyMav { get; set; }
        [JsonProperty]
        public double? Sy { get; set; }
    }
}
