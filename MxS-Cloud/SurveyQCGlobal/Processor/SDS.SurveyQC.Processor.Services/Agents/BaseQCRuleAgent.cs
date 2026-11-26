using Microsoft.Extensions.Logging;
using SDS.SurveyQC.Common.Enums;
using SDS.SurveyQC.Common.Models.Data;
using SDS.SurveyQC.Processor.Common.Enums;
using SDS.SurveyQC.Processor.Common.Interfaces;
using SDS.SurveyQC.Processor.Common.Models;
using System.Diagnostics;

namespace SDS.SurveyQC.Processor.Services.Agents;

/// <summary>
/// Base class for QC rule agents providing common functionality.
/// </summary>
public abstract class BaseQCRuleAgent : IQCRuleAgent
{
    /// <summary>
    /// Logger instance for the agent.
    /// </summary>
    protected readonly ILogger _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="BaseQCRuleAgent"/> class.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    protected BaseQCRuleAgent(ILogger logger)
    {
        _logger = logger;
    }

    /// <inheritdoc/>
    public abstract string AgentName { get; }

    /// <inheritdoc/>
    public abstract string RuleName { get; }

    /// <inheritdoc/>
    public abstract RuleCategory Category { get; }

    /// <inheritdoc/>
    public virtual int Priority => 100;

    /// <inheritdoc/>
    public virtual bool CanProcess(SurveyDataPoint dataPoint, SurveyDataPoint? previousDataPoint)
    {
        return dataPoint != null;
    }

    /// <inheritdoc/>
    public async Task<AgentExecutionResult> ExecuteAsync(
        SurveyDataPoint dataPoint,
        SurveyDataPoint? previousDataPoint,
        QCRulesConfiguration configuration,
        CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();
        var result = new AgentExecutionResult
        {
            AgentName = AgentName
        };

        try
        {
            _logger.LogDebug("Agent {AgentName} starting execution for depth {Depth}",
                AgentName, dataPoint.Depth);

            var violations = await ExecuteRuleAsync(dataPoint, previousDataPoint, configuration, cancellationToken);

            result.Success = true;
            result.Violations = violations;
            result.CalculatedValue = GetCalculatedValue(dataPoint, previousDataPoint);

            _logger.LogDebug("Agent {AgentName} completed with {ViolationCount} violations",
                AgentName, violations.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Agent {AgentName} failed to execute", AgentName);
            result.Success = false;
            result.ErrorMessage = ex.Message;
        }
        finally
        {
            stopwatch.Stop();
            result.ExecutionTimeMs = stopwatch.Elapsed.TotalMilliseconds;
        }

        return result;
    }

    /// <summary>
    /// Executes the specific rule logic.
    /// </summary>
    /// <param name="dataPoint">The current data point.</param>
    /// <param name="previousDataPoint">The previous data point.</param>
    /// <param name="configuration">The QC configuration.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of violations found.</returns>
    protected abstract Task<List<QCViolation>> ExecuteRuleAsync(
        SurveyDataPoint dataPoint,
        SurveyDataPoint? previousDataPoint,
        QCRulesConfiguration configuration,
        CancellationToken cancellationToken);

    /// <summary>
    /// Gets the calculated value for this agent's rule.
    /// </summary>
    /// <param name="dataPoint">The current data point.</param>
    /// <param name="previousDataPoint">The previous data point.</param>
    /// <returns>The calculated value, or null if not applicable.</returns>
    protected virtual double? GetCalculatedValue(SurveyDataPoint dataPoint, SurveyDataPoint? previousDataPoint)
    {
        return null;
    }

    /// <summary>
    /// Creates a QC violation.
    /// </summary>
    /// <param name="message">The violation message.</param>
    /// <param name="severity">The violation severity.</param>
    /// <param name="expectedValue">The expected value.</param>
    /// <param name="actualValue">The actual value.</param>
    /// <returns>A new QC violation.</returns>
    protected QCViolation CreateViolation(
        string message,
        ViolationSeverity severity,
        double? expectedValue = null,
        double? actualValue = null)
    {
        return new QCViolation
        {
            RuleName = RuleName,
            Message = message,
            Severity = severity,
            ExpectedValue = expectedValue,
            ActualValue = actualValue
        };
    }
}
