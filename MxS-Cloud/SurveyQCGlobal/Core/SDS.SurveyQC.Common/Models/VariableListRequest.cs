using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDS.SurveyQC.Common.Models
{
    /// <summary>
    /// Request model for retrieving variable list
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    [Serializable]
    public class VariableListRequest
    {
        /// <summary>
        /// Gets or sets the well identifier
        /// </summary>
        [JsonProperty]
        public WellIdentifier WellIdentifier { get; set; } = null!;

        /// <summary>
        /// Gets or sets the record name
        /// </summary>
        [JsonProperty]
        public string RecordName { get; set; } = "";

        /// <summary>
        /// Gets or sets the record description
        /// </summary>
        [JsonProperty]
        public string RecordDescription { get; set; } = "";

        /// <summary>
        /// Gets or sets the filter unit types
        /// </summary>
        [JsonProperty]
        public List<string> FilterUnitTypes { get; set; } = new List<string>() { "Hole Angle", "Angle" };
    }
}
