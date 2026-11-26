using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Models.Workbench.Cazandra.Base
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public abstract class CazandraTfcTxySfeDataBase : CazandraDataBase
    {
        [JsonProperty]
        public double? BGm { get; set; }
        [JsonProperty]
        public double? BGmMav { get; set; }
        [JsonProperty]
        public double? dBx { get; set; }
        [JsonProperty]
        public double? dBxAcc { get; set; }
        [JsonProperty]
        public MxSWorkBenchSpecialDataStatus dBxAccStatus { get; set; }
        [JsonProperty]
        public double? dBxMax { get; set; }
        [JsonProperty]
        public double? dBxMin { get; set; }
        [JsonProperty]
        public MxSWorkBenchSpecialDataStatus dBxStatus { get; set; }
        [JsonProperty]
        public double? dBy { get; set; }
        [JsonProperty]
        public double? dByAcc { get; set; }
        [JsonProperty]
        public MxSWorkBenchSpecialDataStatus dByAccStatus { get; set; }
        [JsonProperty]
        public double? dByMax { get; set; }
        [JsonProperty]
        public double? dByMin { get; set; }
        [JsonProperty]
        public MxSWorkBenchSpecialDataStatus dByStatus { get; set; }
        [JsonProperty]
        public double? dBzMAv { get; set; }
        [JsonProperty]
        public double? dBzSc { get; set; }
    }
}
