using System.Collections.Generic;

namespace SDS.SurveyQC.Common.Models.Configuration
{
    /// <summary>
    /// Configuration settings for SurveyQC processing.
    /// </summary>
    public class SurveyQCConfiguration
    {
        /// <summary>
        /// Gets or sets the well identifier.
        /// </summary>
        public WellIdentifier? WellIdentifier { get; set; } = null;
    }
}
