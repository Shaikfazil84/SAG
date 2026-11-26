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
    public class AziErrorSCData : AziErrorBase
    {
        public AziErrorSCData()
        {
            DataGridName = "WbAziErrorSCGrid";
        }
        [JsonProperty]
        public double? dAzdDipePlus { get; set; }
        [JsonProperty]
        public double? dAzdDipeMinus { get; set; }
        [JsonProperty]
        public double? dAzdBePlus { get; set; }
        [JsonProperty]
        public double? dAzdBeMinus { get; set; }
        [JsonProperty]
        public double? dAzSxy { get; set; }
        [JsonProperty]
        public double? dAzBGm { get; set; }
        [JsonProperty]
        public double? dAzTotalPlus { get; set; }
        [JsonProperty]
        public double? dAzTotalMinus { get; set; }
        [JsonProperty]
        public double? dDipcdDipePlus { get; set; }
        [JsonProperty]
        public double? dDipcdDipeMinus { get; set; }
        [JsonProperty]
        public double? dDipcdBePlus { get; set; }
        [JsonProperty]
        public double? dDipcdBeMinus { get; set; }
        [JsonProperty]
        public double? dDipcSxy { get; set; }
        [JsonProperty]
        public double? dDipcBGm { get; set; }
        [JsonProperty]
        public double? dDipcTotalPlus { get; set; }
        [JsonProperty]
        public double? dDipcTotalMinus { get; set; }
        [JsonProperty]
        public double? dBtcdDipePlus { get; set; }
        [JsonProperty]
        public double? dBtcdDipeMinus { get; set; }
        [JsonProperty]
        public double? dBtcdBePlus { get; set; }
        [JsonProperty]
        public double? dBtcdBeMinus { get; set; }
        [JsonProperty]
        public double? dBtcSxy { get; set; }
        [JsonProperty]
        public double? dBtcBGm { get; set; }
        [JsonProperty]
        public double? dBtcTotalPlus { get; set; }
        [JsonProperty]
        public double? dBtcTotalMinus { get; set; }
        [JsonProperty]
        public double? dBzcdDipePlus { get; set; }
        [JsonProperty]
        public double? dBzcdDipeMinus { get; set; }
        [JsonProperty]
        public double? dBzcdBePlus { get; set; }
        [JsonProperty]
        public double? dBzcdBeMinus { get; set; }
        [JsonProperty]
        public double? dBzcSxy { get; set; }
        [JsonProperty]
        public double? dBzcBGm { get; set; }
        [JsonProperty]
        public double? dBzcTotalPlus { get; set; }
        [JsonProperty]
        public double? dBzcTotalMinus { get; set; }
    }
}
