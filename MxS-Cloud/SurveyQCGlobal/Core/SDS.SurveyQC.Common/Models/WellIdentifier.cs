using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDS.SurveyQC.Common.Models
{
    /// <summary>
    /// Represents a well identifier with connection and location information
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    [Serializable]
    public class WellIdentifier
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

        /// <summary>
        /// Gets or sets the well identifier
        /// </summary>
        [JsonProperty]
        public string WellId { get; set; } = "";

        /// <summary>
        /// Gets or sets the run number
        /// </summary>
        [JsonProperty]
        public string RunNumber { get; set; } = "";

        /// <summary>
        /// Gets or sets the unit of measurement used for depth values.
        /// </summary>
        [JsonProperty]
        public string DepthUnit { get; set; } = "ft";

        /// <summary>
        /// Gets or sets the unit of measurement used for GTotal values.
        /// </summary>
        [JsonProperty]
        public string GTotalUnit { get; set; } = "g";
    }
}
