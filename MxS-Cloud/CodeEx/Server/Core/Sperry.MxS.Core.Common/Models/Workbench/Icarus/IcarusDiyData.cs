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
    public class IcarusDiyData : IcarusDataBase
    {
        public IcarusDiyData()
        {
            DataGridName = "WbIcaDiyGrid";
        }
        [JsonProperty]
        public double? dGx { get; set; }
        [JsonProperty]
        public double? dGy { get; set; }
        [JsonProperty]
        public double? dGz { get; set; }
        [JsonProperty]
        public double? Gt { get; set; }
        [JsonProperty]
        public double? Inc { get; set; }
        [JsonProperty]
        public double? sGx { get; set; }
        [JsonProperty]
        public double? sGy { get; set; }
        [JsonProperty]
        public MxSWorkBenchSpecialDataStatus GtStatus { get; set; }
    }
}
