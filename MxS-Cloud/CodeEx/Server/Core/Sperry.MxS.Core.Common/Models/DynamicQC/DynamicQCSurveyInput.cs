using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Models.DynamicQC
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class DynamicQCSurveyInput
    {
        [JsonProperty]
        public double? Depth { get; set; }
        [JsonProperty]
        public double? SolAzm { get; set; }
        [JsonProperty]
        public double? SolInc { get; set; }
        [JsonProperty]
        public double NomDip { get; set; }
        [JsonProperty]
        public double NomBt { get; set; }
        [JsonProperty]
        public double NomGrid { get; set; }
        [JsonProperty]
        public double NomDeclination { get; set; }
    }
}
