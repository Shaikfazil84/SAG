namespace SDS.SurveyQC.DataProvider.Domain.Models;

/// <summary>
/// Service version response
/// </summary>
public class ServiceVersionResponse
{
    /// <summary>
    /// Service name
    /// </summary>
    public required string ServiceName { get; set; }

    /// <summary>
    /// Service version
/// </summary>
    public required string Version { get; set; }

    /// <summary>
 /// API version
    /// </summary>
    public required string ApiVersion { get; set; }

 /// <summary>
    /// Environment name
    /// </summary>
    public required string Environment { get; set; }

    /// <summary>
    /// Machine name
    /// </summary>
    public required string MachineName { get; set; }

    /// <summary>
  /// Response timestamp
    /// </summary>
    public DateTime Timestamp { get; set; }
}