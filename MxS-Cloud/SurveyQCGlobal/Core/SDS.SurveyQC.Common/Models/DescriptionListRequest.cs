using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDS.SurveyQC.Common.Models
{
    /// <summary>
    /// Request model for retrieving description list
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    [Serializable]
    public class DescriptionListRequest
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
    }
}