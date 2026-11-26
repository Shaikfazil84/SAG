using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Models.Workbench.AziError.Base;

namespace Sperry.MxS.Core.Common.Models.Workbench.AziError
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class AziErrorLCData : AziErrorBase
    {
        public AziErrorLCData()
        {
            DataGridName = "WbAziErrorLCGrid";
        }
        [JsonProperty]
        public double? dAzdBz { get; set; }
        [JsonProperty]
        public double? dAzSxy { get; set; }
        [JsonProperty]
        public double? dAzBGm { get; set; }
        [JsonProperty]
        public double? dAzTotal { get; set; }
        [JsonProperty]
        public double? dDipdBz { get; set; }
        [JsonProperty]
        public double? dDipSxy { get; set; }
        [JsonProperty]
        public double? dDipBGm { get; set; }
        [JsonProperty]
        public double? dDipTotal { get; set; }
        [JsonProperty]
        public double? dBtdBz { get; set; }
        [JsonProperty]
        public double? dBtSxy { get; set; }
        [JsonProperty]
        public double? dBtBGm { get; set; }
        [JsonProperty]
        public double? dBtTotal { get; set; }
    }
}
