using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Models
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn)]
    public class UpdateWellPayload
    {
        [JsonProperty]
        public Guid WellId { get; set; }

        [JsonProperty]
        public string SaveFrom { get; set; } = string.Empty;

        [JsonProperty]
        public string? InsiteWellId { get; set; }

        [JsonProperty]
        public string? LockedBy { get; set; }

        [JsonProperty]
        public byte[] Payload { get; set; }
    }
}
