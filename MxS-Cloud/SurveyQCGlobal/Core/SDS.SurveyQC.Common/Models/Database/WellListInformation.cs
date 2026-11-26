using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDS.SurveyQC.Common.Models.Database
{
    /// <summary>
    /// Contains information about a well and its runs
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    [Serializable]
    public class WellListInformation
    {
        /// <summary>
        /// Gets or sets the well identifier
        /// </summary>
        [JsonProperty]
        public string WellId { get; set; } = "";

        /// <summary>
        /// Gets or sets the list of run information
        /// </summary>
        [JsonProperty]
        public List<RunListInformation> RunListInformation { get; set; } = new List<RunListInformation>();
    }
}
