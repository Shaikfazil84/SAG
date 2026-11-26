using SDS.SurveyQC.Common.Models;
using SDS.SurveyQC.Common.Models.Configuration;

namespace SDS.SurveyQC.DataProvider.Domain.Models
{
    /// <summary>
    /// Represents a request to start SurveyQC monitoring for a well.
    /// </summary>
    public class SurveyQCMonitorRequest
    {
        /// <summary>
        /// Gets or sets the SurveyQC configuration settings for the monitoring operation.
        /// </summary>
        public SurveyQCConfiguration? Configuration { get; set; }
    }
}
