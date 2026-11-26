using SDS.SurveyQC.Common.Enums;
using SDS.SurveyQC.Common.Models.Data;

namespace SDS.SurveyQC.Processor.Common.Models;

/// <summary>
/// Represents the aggregated result from the orchestrator.
/// </summary>
public class OrchestratorResult
{
    /// <summary>
    /// Gets or sets the data point that was processed.
    /// </summary>
    public SurveyDataPoint DataPoint { get; set; } = new();

    /// <summary>
    /// Gets or sets the previous data point used for comparison.
    /// </summary>
    public SurveyDataPoint? PreviousDataPoint { get; set; }

    /// <summary>
    /// Gets or sets the result data point with calculated values.
    /// </summary>
    public SurveyQCResultDataPoint ResultDataPoint { get; set; } = new();

    /// <summary>
    /// Gets or sets individual agent execution results.
    /// </summary>
    public List<AgentExecutionResult> AgentResults { get; set; } = [];

    /// <summary>
    /// Gets or sets the overall QC status.
    /// </summary>
    public QCStatus OverallStatus { get; set; } = QCStatus.Unknown;

    /// <summary>
    /// Gets or sets the total execution time in milliseconds.
    /// </summary>
    public double TotalExecutionTimeMs { get; set; }

    /// <summary>
    /// Gets or sets whether all agents executed successfully.
    /// </summary>
    public bool AllAgentsSucceeded { get; set; }
}
