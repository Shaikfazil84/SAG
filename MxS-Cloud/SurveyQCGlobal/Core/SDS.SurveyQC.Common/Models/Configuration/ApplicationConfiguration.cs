using SDS.SurveyQC.Common.Enums;

namespace SDS.SurveyQC.Common.Models.Configuration
{
    /// <summary>
    /// Configuration settings for the application, including microservice addresses.
    /// </summary>
    public class ApplicationConfiguration
    {
        /// <summary>
        /// Gets or sets the dictionary mapping microservices to their base URLs.
        /// </summary>
        public Dictionary<ServerEnum, string> ServerAddresses { get; set; } = new Dictionary<ServerEnum, string>();
    }
}
