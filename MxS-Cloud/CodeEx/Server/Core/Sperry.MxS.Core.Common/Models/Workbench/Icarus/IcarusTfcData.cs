using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models.Workbench.Icarus.Base;

namespace Sperry.MxS.Core.Common.Models.Workbench.Icarus
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class IcarusTfcData : IcarusDataBase
    {
        public IcarusTfcData()
        {
            DataGridName = "WbIcaTfcGrid";
        }
        [JsonProperty]
        public double? dGx { get; set; }
        [JsonProperty]
        public double? dGxAcc { get; set; }
        [JsonProperty]
        public double? dGxMax { get; set; }
        [JsonProperty]
        public double? dGxMin { get; set; }
        [JsonProperty]
        public double? dGy { get; set; }
        [JsonProperty]
        public double? dGyAcc { get; set; }
        [JsonProperty]
        public double? dGyMax { get; set; }
        [JsonProperty]
        public double? dGyMin { get; set; }
        [JsonProperty]
        public double? dGz { get; set; }
        [JsonProperty]
        public double? dGzAcc { get; set; }
        [JsonProperty]
        public double? Gt { get; set; }
        [JsonProperty]
        public double? Inc { get; set; }
        [JsonProperty]
        public MxSWorkBenchSpecialDataStatus dGxStatus { get; set; }
        [JsonProperty]
        public MxSWorkBenchSpecialDataStatus dGxAccStatus { get; set; }
        [JsonProperty]
        public MxSWorkBenchSpecialDataStatus dGyStatus { get; set; }
        [JsonProperty]
        public MxSWorkBenchSpecialDataStatus dGyAccStatus { get; set; }
        [JsonProperty]
        public MxSWorkBenchSpecialDataStatus dGzStatus { get; set; }
        [JsonProperty]
        public MxSWorkBenchSpecialDataStatus dGzAccStatus { get; set; }
        [JsonProperty]
        public MxSWorkBenchSpecialDataStatus GtStatus { get; set; }
    }
}
