using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDS.SurveyQC.Common.Models.Database
{
    /// <summary>
    /// Contains database server connection information
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    [Serializable]
    public class DatabaseServerInfo
    {
        /// <summary>
        /// Gets or sets the server name
        /// </summary>
        [JsonProperty]
        public string ServerName { get; set; } = "";

        /// <summary>
        /// Gets or sets the username for authentication
        /// </summary>
        [JsonProperty]
        public string Username { get; set; } = "";

        /// <summary>
        /// Gets or sets the password for authentication
        /// </summary>
        [JsonProperty]
        public string Password { get; set; } = "";
    }
}
