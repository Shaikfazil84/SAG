namespace SDS.SurveyQC.Common.Models.Data;

/// <summary>
/// Summary of agent execution for a processing request.
/// </summary>
public class AgentExecutionSummary
{
    /// <summary>
    /// Gets or sets the total number of agents executed.
    /// </summary>
    public int TotalAgentsExecuted { get; set; }

    /// <summary>
    /// Gets or sets the number of successful agent executions.
    /// </summary>
    public int SuccessfulExecutions { get; set; }

    /// <summary>
    /// Gets or sets the number of failed agent executions.
    /// </summary>
    public int FailedExecutions { get; set; }

    /// <summary>
    /// Gets or sets the total execution time in milliseconds.
    /// </summary>
    public double TotalExecutionTimeMs { get; set; }

    /// <summary>
    /// Gets or sets details of individual agent executions.
    /// </summary>
    public List<AgentExecutionDetail> AgentDetails { get; set; } = [];
}
