using SDS.SurveyQC.Common.Models.Configuration;

namespace SDS.SurveyQC.Common.Interfaces
{
    /// <summary>
    /// Provides unit conversion functionality for SurveyQC configuration objects.
    /// Converts configuration values between base units and display units based on user preferences.
    /// </summary>
    public interface IConfigurationUnitsHelper
    {
        /// <summary>
        /// Converts the configuration values from their current units to the user's preferred display units.
        /// This includes converting depth-related properties such as AziDepthThreshold and CourseLengths.
        /// </summary>
        /// <param name="configuration">The configuration object containing values to convert.</param>
        /// <returns>The configuration object with values converted to display units.</returns>
        SurveyQCConfiguration ConvertConfigurationToDisplayUnit(SurveyQCConfiguration configuration);
        
        /// <summary>
        /// Converts the configuration values from their current units to the system's base units.
        /// This includes converting depth-related properties such as AziDepthThreshold and CourseLengths.
        /// </summary>
        /// <param name="configuration">The configuration object containing values to convert.</param>
        /// <returns>The configuration object with values converted to base units.</returns>
        SurveyQCConfiguration ConvertConfigurationToBaseUnit(SurveyQCConfiguration configuration);
    }
}
