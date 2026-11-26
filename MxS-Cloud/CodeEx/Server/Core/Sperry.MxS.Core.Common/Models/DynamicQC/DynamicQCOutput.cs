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
    public class DynamicQCOutput
    {
        [JsonProperty]
        public double BtDipRssDynamicLimit { get; set; }
        [JsonProperty]
        public double BtRssDynamicLimit { get; set; }
        [JsonProperty]
        public double DipRssDynamicLimit { get; set; }
        [JsonProperty]
        public double AzRssDynamicLimit { get; set; }
    }

}
