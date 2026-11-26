using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Models.Workbench.AziError
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class AziErrorParameters
    {
        [JsonProperty]
        public double AziErrordDipe { get; set; }
        [JsonProperty]
        public double AziErrordBe { get; set; }
        [JsonProperty]
        public double AziErrordBz { get; set; }
        [JsonProperty]
        public double AziErrorSxy { get; set; }
        [JsonProperty]
        public double AziErrorBGm { get; set; }
    }

}
