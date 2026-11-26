namespace SDS.SurveyQC.Common.Models.Data;

/// <summary>
/// Details of a single agent execution.
/// </summary>
public class AgentExecutionDetail
{
    /// <summary>
    /// Gets or sets the agent name.
    /// </summary>
    public string AgentName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the rule name this agent executed.
    /// </summary>
    public string RuleName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets whether the execution was successful.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Gets or sets the execution time in milliseconds.
    /// </summary>
    public double ExecutionTimeMs { get; set; }

    /// <summary>
    /// Gets or sets the number of violations found.
    /// </summary>
    public int ViolationsFound { get; set; }

    /// <summary>
    /// Gets or sets any error message if execution failed.
    /// </summary>
    public string? ErrorMessage { get; set; }
}
