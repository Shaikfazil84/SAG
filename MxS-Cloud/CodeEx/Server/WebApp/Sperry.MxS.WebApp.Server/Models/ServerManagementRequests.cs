using Newtonsoft.Json;

namespace Sperry.MxS.WebApp.Server.Models
{
    /// <summary>
    /// Request model for selecting a server from cache
    /// </summary>
    public class SelectServerRequest
    {
        [JsonProperty("ipAddress")]
        public string IpAddress { get; set; }
    }

    /// <summary>
    /// Request model for connecting to INSITE server with credentials
    /// </summary>
    public class ConnectServerRequest
    {
        [JsonProperty("ipAddress")]
        public string IpAddress { get; set; }

        [JsonProperty("username")]
        public string Username { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }
    }
}
