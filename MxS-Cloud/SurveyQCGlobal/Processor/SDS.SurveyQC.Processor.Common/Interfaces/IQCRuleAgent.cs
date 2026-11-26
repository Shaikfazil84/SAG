using SDS.SurveyQC.Common.Models.Data;
using SDS.SurveyQC.Processor.Common.Enums;
using SDS.SurveyQC.Processor.Common.Models;

namespace SDS.SurveyQC.Processor.Common.Interfaces;

/// <summary>
/// Defines a QC rule agent that can execute a specific quality control rule.
/// </summary>
public interface IQCRuleAgent
{
    /// <summary>
    /// Gets the unique name of this agent.
    /// </summary>
    string AgentName { get; }

    /// <summary>
    /// Gets the name of the rule this agent executes.
    /// </summary>
    string RuleName { get; }

    /// <summary>
    /// Gets the category of this agent.
    /// </summary>
    RuleCategory Category { get; }

    /// <summary>
    /// Gets the priority of this agent (lower values execute first).
    /// </summary>
    int Priority { get; }

    /// <summary>
    /// Determines whether this agent can process the given data.
    /// </summary>
    /// <param name="dataPoint">The data point to check.</param>
    /// <param name="previousDataPoint">The previous data point for comparison.</param>
    /// <returns>True if this agent can process the data; otherwise, false.</returns>
    bool CanProcess(SurveyDataPoint dataPoint, SurveyDataPoint? previousDataPoint);

    /// <summary>
    /// Executes the QC rule on the given data point.
    /// </summary>
    /// <param name="dataPoint">The current data point to process.</param>
    /// <param name="previousDataPoint">The previous data point for comparison.</param>
    /// <param name="configuration">The QC rules configuration.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The result of the rule execution.</returns>
    Task<AgentExecutionResult> ExecuteAsync(
        SurveyDataPoint dataPoint,
        SurveyDataPoint? previousDataPoint,
        QCRulesConfiguration configuration,
        CancellationToken cancellationToken = default);
}
