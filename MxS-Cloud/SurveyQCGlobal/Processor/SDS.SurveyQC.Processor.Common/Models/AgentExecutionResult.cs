using SDS.SurveyQC.Common.Models.Data;

namespace SDS.SurveyQC.Processor.Common.Models;

/// <summary>
/// Represents the result of an agent execution.
/// </summary>
public class AgentExecutionResult
{
    /// <summary>
    /// Gets or sets the agent name.
    /// </summary>
    public string AgentName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets whether the execution was successful.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Gets or sets the calculated value (if applicable).
    /// </summary>
    public double? CalculatedValue { get; set; }

    /// <summary>
    /// Gets or sets any violations found.
    /// </summary>
    public List<QCViolation> Violations { get; set; } = [];

    /// <summary>
    /// Gets or sets the execution time in milliseconds.
    /// </summary>
    public double ExecutionTimeMs { get; set; }

    /// <summary>
    /// Gets or sets any error message if execution failed.
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// Gets or sets additional metadata from the execution.
    /// </summary>
    public Dictionary<string, object> Metadata { get; set; } = [];
}
