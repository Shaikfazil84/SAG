namespace SDS.SurveyQC.Processor.Domain.Models;

/// <summary>
/// Response containing list of registered agents.
/// </summary>
public class AgentListResponse
{
    /// <summary>
    /// Gets or sets the list of agent names.
    /// </summary>
    public List<string> Agents { get; set; } = [];

    /// <summary>
    /// Gets or sets the total count of agents.
    /// </summary>
    public int Count { get; set; }
}
