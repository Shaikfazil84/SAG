using Newtonsoft.Json;
using System;

namespace MaxSurvey.Agent.Common.Models
{
    [JsonObject(MemberSerialization.OptIn)]
    [Serializable]
    public class DatabaseServerInfo
    {
        [JsonProperty]
        public string ServerName { get; set; } = "";

        [JsonProperty]
        public string Username { get; set; } = "";

        [JsonProperty]
        public string Password { get; set; } = "";
    }
}
