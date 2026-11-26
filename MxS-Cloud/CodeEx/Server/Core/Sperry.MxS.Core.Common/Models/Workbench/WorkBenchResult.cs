using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Models.Workbench
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class WorkBenchResult
    {
        [JsonProperty]
        public List<object> InputSurveys { get; set; }
        [JsonProperty]
        public List<object> RawDatas { get; set; }
        [JsonProperty]
        public List<object> SfeDatas { get; set; }
        [JsonProperty]
        public List<object> TfcDatas { get; set; }
        [JsonProperty]
        public List<object> TxyDatas { get; set; }
        [JsonProperty]
        public List<object> DiyDatas { get; set; }
        [JsonProperty]
        public List<object> PositionDatas { get; set; }
        [JsonProperty]
        public List<object> LCDatas { get; set; }
        [JsonProperty]
        public List<object> SCDatas { get; set; }
        [JsonProperty]
        public List<object> LCPositionDatas { get; set; }
        [JsonProperty]
        public List<object> SCPositionDatas { get; set; }
        [JsonProperty]
        public Well CurrentWell { get; set; }
        [JsonProperty]
        public string Service { get; set; }
    }
}
