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
    public class AziErrorLCPositionData : AziErrorBase
    {
        public AziErrorLCPositionData()
        {
            DataGridName = "WbAziErrorLCPositionGrid";
        }
        [JsonProperty]
        public double? dBzNE { get; set; }
        [JsonProperty]
        public double? SxyNE { get; set; }
        [JsonProperty]
        public double? BGmNE { get; set; }
        [JsonProperty]
        public double? dDecleNE { get; set; }
        [JsonProperty]
        public double? TotalNE { get; set; }
        [JsonProperty]
        public double? dBzEE { get; set; }
        [JsonProperty]
        public double? SxyEE { get; set; }
        [JsonProperty]
        public double? BGmEE { get; set; }
        [JsonProperty]
        public double? dDecleEE { get; set; }
        [JsonProperty]
        public double? TotalEE { get; set; }
        [JsonProperty]
        public double? dBzLE { get; set; }
        [JsonProperty]
        public double? SxyLE { get; set; }
        [JsonProperty]
        public double? BGmLE { get; set; }
        [JsonProperty]
        public double? dDecleLE { get; set; }
        [JsonProperty]
        public double? TotalLE { get; set; }
        [JsonProperty]
        public double? dBzVE { get; set; }
        [JsonProperty]
        public double? SxyVE { get; set; }
        [JsonProperty]
        public double? BGmVE { get; set; }
        [JsonProperty]
        public double? dDecleVE { get; set; }
        [JsonProperty]
        public double? TotalVE { get; set; }
    }
}
