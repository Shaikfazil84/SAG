namespace SDS.SurveyQC.Processor.Domain.Models;

/// <summary>
/// Response containing processor status information.
/// </summary>
public class ProcessorStatusResponse
{
    /// <summary>
    /// Gets or sets the service status.
    /// </summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the number of registered agents.
    /// </summary>
    public int AgentCount { get; set; }

    /// <summary>
    /// Gets or sets the timestamp.
    /// </summary>
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// Gets or sets the service version.
    /// </summary>
    public string Version { get; set; } = string.Empty;
}
