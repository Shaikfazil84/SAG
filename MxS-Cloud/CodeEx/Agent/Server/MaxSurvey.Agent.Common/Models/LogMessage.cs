using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Models
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn)]
    public class LogMessage
    {
        [JsonProperty]
        public DateTime DateTime { get; set; }

        [JsonProperty]
        public string Message { get; set; }
    }
}
