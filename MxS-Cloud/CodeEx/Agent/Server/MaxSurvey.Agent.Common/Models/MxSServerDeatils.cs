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
    public class MxSServerDeatils
    {
        [JsonProperty]
        public string Version { get; set; }

        [JsonProperty]
        public SignalRConnectionInfo SignalInfo { get; set; }

    }
}
