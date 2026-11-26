using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Models
{
    [Serializable]
    public class UpdateWellPayload
    {
        [JsonProperty]
        public Guid WellId { get; set; }

        [JsonProperty]
        public string SaveFrom { get; set; } = string.Empty;

        [JsonProperty]
        public string InsiteWellId { get; set; }

        [JsonProperty]
        public string LockedBy { get; set; }

        [JsonProperty]
        public byte[] Payload { get; set; }
    }
}
