using System;
using Newtonsoft.Json;

namespace Sperry.SurveyCombiner.Core.Common.Models
{
    [JsonObject(MemberSerialization.OptIn)]
    [Serializable]
    public class DatabaseServerInfo
    {
        [JsonProperty]
        public string ServerName { get; set; } = "-LOCAL-";

        [JsonProperty]
        public string UserName { get; set; } = string.Empty;

        [JsonProperty]
        public string Password { get; set; } = string.Empty ;
    }
}
