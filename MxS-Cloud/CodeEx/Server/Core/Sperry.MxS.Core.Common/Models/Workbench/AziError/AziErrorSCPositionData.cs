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
    public class AziErrorSCPositionData : AziErrorBase
    {
        public AziErrorSCPositionData()
        {
            DataGridName = "WbAziErrorSCPositionGrid";
        }
        [JsonProperty]
        public double? dDipePlusNE { get; set; }
        [JsonProperty]
        public double? dDipeMinusNE { get; set; }
        [JsonProperty]
        public double? dBePlusNE { get; set; }
        [JsonProperty]
        public double? dBeMinusNE { get; set; }
        [JsonProperty]
        public double? SxyNE { get; set; }
        [JsonProperty]
        public double? BGmNE { get; set; }
        [JsonProperty]
        public double? dDecleNE { get; set; }
        [JsonProperty]
        public double? TotalNEPlus { get; set; }
        [JsonProperty]
        public double? TotalNEMinus { get; set; }
        [JsonProperty]
        public double? dDipePlusEE { get; set; }
        [JsonProperty]
        public double? dDipeMinusEE { get; set; }
        [JsonProperty]
        public double? dBePlusEE { get; set; }
        [JsonProperty]
        public double? dBeMinusEE { get; set; }
        [JsonProperty]
        public double? SxyEE { get; set; }
        [JsonProperty]
        public double? BGmEE { get; set; }
        [JsonProperty]
        public double? dDecleEE { get; set; }
        [JsonProperty]
        public double? TotalEEPlus { get; set; }
        [JsonProperty]
        public double? TotalEEMinus { get; set; }
        [JsonProperty]
        public double? dDipePlusLE { get; set; }
        [JsonProperty]
        public double? dDipeMinusLE { get; set; }
        [JsonProperty]
        public double? dBePlusLE { get; set; }
        [JsonProperty]
        public double? dBeMinusLE { get; set; }
        [JsonProperty]
        public double? SxyLE { get; set; }
        [JsonProperty]
        public double? BGmLE { get; set; }
        [JsonProperty]
        public double? dDecleLE { get; set; }
        [JsonProperty]
        public double? TotalLEPlus { get; set; }
        [JsonProperty]
        public double? TotalLEMinus { get; set; }
        [JsonProperty]
        public double? dDipePlusVE { get; set; }
        [JsonProperty]
        public double? dDipeMinusVE { get; set; }
        [JsonProperty]
        public double? dBePlusVE { get; set; }
        [JsonProperty]
        public double? dBeMinusVE { get; set; }
        [JsonProperty]
        public double? SxyVE { get; set; }
        [JsonProperty]
        public double? BGmVE { get; set; }
        [JsonProperty]
        public double? dDecleVE { get; set; }
        [JsonProperty]
        public double? TotalVEPlus { get; set; }
        [JsonProperty]
        public double? TotalVEMinus { get; set; }

    }

}
