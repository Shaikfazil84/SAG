using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Models.Workbench.AziError
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public abstract class AziErrorOutputBase
    {
        [JsonProperty]
        public double? Depth { get; set; }
        [JsonProperty]
        public double? AziErrorInclination { get; set; }
        [JsonProperty]
        public double? AziErrorAzimuth { get; set; }
        [JsonProperty]
        public double? AziErrorAzimuthMagnetic { get; set; }
    }
}
