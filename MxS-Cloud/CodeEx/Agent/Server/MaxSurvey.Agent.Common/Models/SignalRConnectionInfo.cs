using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Models
{
    [JsonObject(MemberSerialization = MemberSerialization.OptIn)]
    [Serializable]
    public class SignalRConnectionInfo
    {
        [JsonProperty]
        public string SignalRConnection { get; set; }

        [JsonProperty]
        public bool IsConnected { get; set; }
    }
}
