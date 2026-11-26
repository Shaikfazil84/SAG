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
    public abstract  class CazandraDataBase : WorkBenchDataModel
    {
        [JsonProperty]
        public double? Bc { get; set; }
        [JsonProperty]
        public double? BcMav { get; set; }
        [JsonProperty]
        public MxSWorkBenchSpecialDataStatus BcMavStatus { get; set; }
        [JsonProperty]
        public MxSWorkBenchSpecialDataStatus BcStatus { get; set; }
        [JsonProperty]
        public double? BtDip { get; set; }
        [JsonProperty]
        public double? BtDipMav { get; set; }
        [JsonProperty]
        public MxSWorkBenchSpecialDataStatus BtDipMavStatus { get; set; }
        [JsonProperty]
        public MxSWorkBenchSpecialDataStatus BtDipStatus { get; set; }
        [JsonProperty]
        public double? dB { get; set; }
        [JsonProperty]
        public double? dBMav { get; set; }
        [JsonProperty]
        public MxSWorkBenchSpecialDataStatus dBMavStatus { get; set; }
        [JsonProperty]
        public MxSWorkBenchSpecialDataStatus dBStatus { get; set; }
        [JsonProperty]
        public double? dDip { get; set; }
        [JsonProperty]
        public double? dDipMav { get; set; }
        [JsonProperty]
        public MxSWorkBenchSpecialDataStatus dDipMavStatus { get; set; }
        [JsonProperty]
        public MxSWorkBenchSpecialDataStatus dDipStatus { get; set; }
        [JsonProperty]
        public double? Dipc { get; set; }
        [JsonProperty]
        public double? DipcMav { get; set; }
        [JsonProperty]
        public MxSWorkBenchSpecialDataStatus DipcMavStatus { get; set; }
        [JsonProperty]
        public MxSWorkBenchSpecialDataStatus DipcStatus { get; set; }
    }
}
