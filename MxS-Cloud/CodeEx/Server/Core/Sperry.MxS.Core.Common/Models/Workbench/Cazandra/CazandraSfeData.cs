using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models.Workbench.Cazandra.Base;

namespace Sperry.MxS.Core.Common.Models.Workbench.Cazandra
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class CazandraSfeData : CazandraTfcTxySfeDataBase
    {
        public CazandraSfeData()
        {
            DataGridName = "WbCazSfeGrid";
        }
        [JsonProperty]
        public double? dBz { get; set; }
        [JsonProperty]
        public double? Sx { get; set; }
        [JsonProperty]
        public double? Sy { get; set; }
        [JsonProperty]
        public double? dBzAcc { get; set; }
        [JsonProperty]
        public double? SxAcc { get; set; }
        [JsonProperty]
        public double? SyAcc { get; set; }
        [JsonProperty]
        public double? SxMax { get; set; }
        [JsonProperty]
        public double? SxMin { get; set; }
        [JsonProperty]
        public double? SyMax { get; set; }
        [JsonProperty]
        public double? SyMin { get; set; }
        [JsonProperty]
        public MxSWorkBenchSpecialDataStatus SxAccStatus { get; set; }
        [JsonProperty]
        public MxSWorkBenchSpecialDataStatus SxStatus { get; set; }
        [JsonProperty]
        public MxSWorkBenchSpecialDataStatus SyAccStatus { get; set; }
        [JsonProperty]
        public MxSWorkBenchSpecialDataStatus SyStatus { get; set; }
    }
}
