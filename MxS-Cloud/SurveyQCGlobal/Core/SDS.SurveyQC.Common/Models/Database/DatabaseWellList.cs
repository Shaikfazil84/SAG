using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace SDS.SurveyQC.Common.Models.Database
{
    /// <summary>
    /// Represents a list of wells from the database
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    [Serializable]
    public class DatabaseWellList
    {
        /// <summary>
        /// Gets or sets the active well identifier
        /// </summary>
        [JsonProperty]
        public string ActiveWell { get; set; } = "";

        /// <summary>
        /// Gets or sets the active run identifier
        /// </summary>
        [JsonProperty]
        public string ActiveRun { get; set; } = "";

        /// <summary>
        /// Gets or sets the list of wells
        /// </summary>
        [JsonProperty]
        public List<WellListInformation> WellList { get; set; } = new List<WellListInformation>();
    }
}