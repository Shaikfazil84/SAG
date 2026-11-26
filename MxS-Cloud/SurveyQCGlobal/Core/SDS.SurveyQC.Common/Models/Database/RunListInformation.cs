using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDS.SurveyQC.Common.Models.Database
{
    /// <summary>
    /// Contains information about a run
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    [Serializable]
    public class RunListInformation
    {
        /// <summary>
        /// Gets or sets the run number
        /// </summary>
        [JsonProperty]
        public string RunNumber { get; set; } = "";
    }
}

