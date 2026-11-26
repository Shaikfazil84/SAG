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
    public class IcarusSfeData : IcarusDataBase
    {
        public IcarusSfeData()
        {
            DataGridName = "WbIcaSfeGrid";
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
        public double? sGx { get; set; }
        [JsonProperty]
        public double? sGxAcc { get; set; }
        [JsonProperty]
        public double? sGxMax { get; set; }
        [JsonProperty]
        public double? sGxMin { get; set; }
        [JsonProperty]
        public double? sGy { get; set; }
        [JsonProperty]
        public double? sGyAcc { get; set; }
        [JsonProperty]
        public double? sGyMax { get; set; }
        [JsonProperty]
        public double? sGyMin { get; set; }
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
        [JsonProperty]
        public MxSWorkBenchSpecialDataStatus sGxStatus { get; set; }
        [JsonProperty]
        public MxSWorkBenchSpecialDataStatus sGxAccStatus { get; set; }
        [JsonProperty]
        public MxSWorkBenchSpecialDataStatus sGyStatus { get; set; }
        [JsonProperty]
        public MxSWorkBenchSpecialDataStatus sGyAccStatus { get; set; }
    }
}
