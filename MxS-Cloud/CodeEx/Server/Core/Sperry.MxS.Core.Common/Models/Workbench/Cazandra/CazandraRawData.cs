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
    public class CazandraRawData : CazandraDataBase
    {
        public CazandraRawData()
        {
            DataGridName = "WbCazRawDatasGrid";
        }
        [JsonProperty]
        public double? Gx { get; set; }
        [JsonProperty]
        public double? Gy { get; set; }
        [JsonProperty]
        public double? Gz { get; set; }
        [JsonProperty]
        public double? Bx { get; set; }
        [JsonProperty]
        public double? By { get; set; }
        [JsonProperty]
        public double? Bz { get; set; }
        [JsonProperty]
        public double? dBzSc { get; set; }
        [JsonProperty]
        public double? dBzMAv { get; set; }
        [JsonProperty]
        public double? Inclination { get; set; }
        [JsonProperty]
        public double? HsSpread { get; set; }
        [JsonProperty]
        public double? Gt { get; set; }
        [JsonProperty]
        public double? BGmMav { get; set; }
        [JsonProperty]
        public double? Sxy { get; set; }
        [JsonProperty]
        public double? SxyMav { get; set; }
        [JsonProperty]
        public MxSWorkBenchSpecialDataStatus GtStatus { get; set; }
        [JsonProperty]
        public MxSWorkBenchSpecialDataStatus HsSpreadStatus { get; set; }
    }

}
