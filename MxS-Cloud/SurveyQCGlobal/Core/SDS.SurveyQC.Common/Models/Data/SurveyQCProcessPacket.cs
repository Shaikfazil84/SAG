using SDS.SurveyQC.Common.Models.Configuration;

namespace SDS.SurveyQC.Common.Models.Data;

/// <summary>
/// Represents a packet of survey data to be processed by the QC engine.
/// </summary>
public class SurveyQCProcessPacket
{
    /// <summary>
    /// Gets or sets the configuration for this processing request.
    /// </summary>
    public SurveyQCConfiguration? Configuration { get; set; }

    /// <summary>
    /// Gets or sets the list of survey data points to process.
    /// </summary>
    public List<SurveyDataPoint> SurveyDataPoints { get; set; } = [];

    /// <summary>
    /// Gets or sets optional metadata for the processing request.
    /// </summary>
    public Dictionary<string, object> Metadata { get; set; } = [];
}
