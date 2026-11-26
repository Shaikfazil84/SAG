using SDS.SurveyQC.Common.Enums;

namespace SDS.SurveyQC.Common.Models.Data;

/// <summary>
/// Represents a dataset of QC results.
/// </summary>
public class SurveyQCResultDataset
{
    /// <summary>
    /// Gets or sets the list of result data points.
    /// </summary>
    public List<SurveyQCResultDataPoint> ResultDataPoints { get; set; } = [];

    /// <summary>
    /// Gets or sets the timestamp when processing completed.
    /// </summary>
    public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Gets or sets the overall QC status for this dataset.
    /// </summary>
    public QCStatus OverallStatus { get; set; } = QCStatus.Unknown;

    /// <summary>
    /// Gets or sets the agent execution summary.
    /// </summary>
    public AgentExecutionSummary? AgentSummary { get; set; }
}
