using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Sperry.MxS.Core.Common.Results
{
    [JsonObject(MemberSerialization = MemberSerialization.OptIn)]
    [Serializable]
    public class RigTimeResponse
    {
        [JsonProperty]
        public long? RigTimeOffset { get; set; }
        [JsonProperty]
        public string RigTimeOffsetForBinding { get; set; }

        [JsonProperty]
        public int Hours {  get; set; }

        [JsonProperty]
        public int Minutes { get; set; }

        [JsonProperty]
        public int Seconds { get; set; }
    }
}
