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
    public class IcarusRawData : IcarusDataBase
    {
        public IcarusRawData()
        {
            DataGridName = "WbIcaRawGrid";
        }
        [JsonProperty]
        public double? Gte { get; set; }
        [JsonProperty]
        public double? Gtm { get; set; }
        [JsonProperty]
        public double? GxyInc { get; set; }
        [JsonProperty]
        public double? GzInc { get; set; }
        [JsonProperty]
        public double? HsdSpread { get; set; }
        [JsonProperty]
        public double? Inc { get; set; }
        [JsonProperty]
        public MxSWorkBenchSpecialDataStatus GtStatus { get; set; }
        [JsonProperty]
        public MxSWorkBenchSpecialDataStatus HsdSpreadStatus { get; set; }
    }
}
