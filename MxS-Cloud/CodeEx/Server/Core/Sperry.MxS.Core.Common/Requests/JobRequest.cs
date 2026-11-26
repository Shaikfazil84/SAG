using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Requests
{
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    [Serializable]
    public class JobRequest
    {
        [JsonProperty]
        public Guid WellId { get; set; }

        [JsonProperty]
        public string InsiteWellId { get; set; }

        [JsonProperty]
        public string LockedBy { get;set; }

        [JsonProperty]
        public string Value { get; set; }

        [JsonProperty]
        public byte[] Payload { get; set; }

        [JsonProperty]
        public Dictionary<string, byte[]> Files { get; set; } = new Dictionary<string, byte[]>();
    }
}
