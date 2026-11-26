using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.CoordSys.Common.Requests
{
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    [Serializable]
    public class JobRequest
    {

        [JsonProperty]
        public byte[] Payload { get; set; }

        [JsonProperty]
        public Dictionary<string, byte[]> Files { get; set; } = new Dictionary<string, byte[]>();
    }
}
