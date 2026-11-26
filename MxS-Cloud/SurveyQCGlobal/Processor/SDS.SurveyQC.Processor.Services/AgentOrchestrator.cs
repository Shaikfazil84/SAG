using Microsoft.Extensions.Logging;
using SDS.SurveyQC.Common.Enums;
using SDS.SurveyQC.Common.Models.Data;
using SDS.SurveyQC.Processor.Common.Interfaces;
using SDS.SurveyQC.Processor.Common.Models;
using System.Diagnostics;

namespace SDS.SurveyQC.Processor.Services;

/// <summary>
/// Orchestrates the execution of multiple QC rule agents.
/// </summary>
public class AgentOrchestrator : IAgentOrchestrator
{
    private readonly IEnumerable<IQCRuleAgent> _agents;
    private readonly ILogger<AgentOrchestrator> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="AgentOrchestrator"/> class.
    /// </summary>
    /// <param name="agents">The collection of registered agents.</param>
    /// <param name="logger">The logger instance.</param>
    public AgentOrchestrator(IEnumerable<IQCRuleAgent> agents, ILogger<AgentOrchestrator> logger)
    {
        _agents = agents.OrderBy(a => a.Priority).ToList();
        _logger = logger;

        _logger.LogInformation("AgentOrchestrator initialized with {AgentCount} agents: {Agents}",
            _agents.Count(),
            string.Join(", ", _agents.Select(a => a.AgentName)));
    }

    /// <inheritdoc/>
    public async Task<OrchestratorResult> ProcessDataPointAsync(
        SurveyDataPoint dataPoint,
        SurveyDataPoint? previousDataPoint,
        QCRulesConfiguration configuration,
        CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();
        var result = new OrchestratorResult
        {
            DataPoint = dataPoint,
            PreviousDataPoint = previousDataPoint,
            ResultDataPoint = CreateResultDataPoint(dataPoint, previousDataPoint)
        };

        _logger.LogDebug("Processing data point at depth {Depth} with {AgentCount} agents",
            dataPoint.Depth, _agents.Count());

        var allViolations = new List<QCViolation>();

        if (configuration.EnableParallelExecution)
        {
            result.AgentResults = await ExecuteAgentsInParallelAsync(
                dataPoint, previousDataPoint, configuration, cancellationToken);
        }
        else
        {
            result.AgentResults = await ExecuteAgentsSequentiallyAsync(
                dataPoint, previousDataPoint, configuration, cancellationToken);
        }

        // Aggregate results
        foreach (var agentResult in result.AgentResults)
        {
            allViolations.AddRange(agentResult.Violations);

            // Update calculated values in result data point
            UpdateResultDataPoint(result.ResultDataPoint, agentResult);
        }

        result.ResultDataPoint.Violations = allViolations;
        result.AllAgentsSucceeded = result.AgentResults.All(r => r.Success);
        result.OverallStatus = DetermineOverallStatus(allViolations);
        result.ResultDataPoint.QCStatus = result.OverallStatus;

        stopwatch.Stop();
        result.TotalExecutionTimeMs = stopwatch.Elapsed.TotalMilliseconds;

        _logger.LogInformation("Processed data point at depth {Depth}: Status={Status}, Violations={ViolationCount}, Time={ExecutionTime}ms",
            dataPoint.Depth,
            result.OverallStatus,
            allViolations.Count,
            result.TotalExecutionTimeMs);

        return result;
    }

    /// <inheritdoc/>
    public async Task<List<OrchestratorResult>> ProcessDataPointsAsync(
        List<SurveyDataPoint> dataPoints,
        QCRulesConfiguration configuration,
        CancellationToken cancellationToken = default)
    {
        var results = new List<OrchestratorResult>();

        _logger.LogInformation("Processing {DataPointCount} data points", dataPoints.Count);

        for (int i = 0; i < dataPoints.Count; i++)
        {
            var dataPoint = dataPoints[i];
            var previousDataPoint = i > 0 ? dataPoints[i - 1] : null;

            var result = await ProcessDataPointAsync(
                dataPoint, previousDataPoint, configuration, cancellationToken);

            results.Add(result);

            if (cancellationToken.IsCancellationRequested)
            {
                _logger.LogWarning("Processing cancelled after {ProcessedCount} of {TotalCount} data points",
                    i + 1, dataPoints.Count);
                break;
            }
        }

        return results;
    }

    /// <inheritdoc/>
    public IReadOnlyList<string> GetRegisteredAgents()
    {
        return _agents.Select(a => a.AgentName).ToList().AsReadOnly();
    }

    private async Task<List<AgentExecutionResult>> ExecuteAgentsInParallelAsync(
        SurveyDataPoint dataPoint,
        SurveyDataPoint? previousDataPoint,
        QCRulesConfiguration configuration,
        CancellationToken cancellationToken)
    {
        var tasks = _agents
            .Where(a => a.CanProcess(dataPoint, previousDataPoint))
            .Select(agent => agent.ExecuteAsync(dataPoint, previousDataPoint, configuration, cancellationToken));

        var results = await Task.WhenAll(tasks);
        return results.ToList();
    }

    private async Task<List<AgentExecutionResult>> ExecuteAgentsSequentiallyAsync(
        SurveyDataPoint dataPoint,
        SurveyDataPoint? previousDataPoint,
        QCRulesConfiguration configuration,
        CancellationToken cancellationToken)
    {
        var results = new List<AgentExecutionResult>();

        foreach (var agent in _agents.Where(a => a.CanProcess(dataPoint, previousDataPoint)))
        {
            var result = await agent.ExecuteAsync(dataPoint, previousDataPoint, configuration, cancellationToken);
            results.Add(result);

            if (cancellationToken.IsCancellationRequested)
                break;
        }

        return results;
    }

    private static SurveyQCResultDataPoint CreateResultDataPoint(SurveyDataPoint dataPoint, SurveyDataPoint? previousDataPoint)
    {
        return new SurveyQCResultDataPoint
        {
            DateTime = dataPoint.DateTime,
            Depth = dataPoint.Depth,
            Inclination = dataPoint.Inclination,
            Azimuth = dataPoint.Azimuth,
            GTotal = dataPoint.GTotal,
            PreviousDepth = previousDataPoint?.Depth ?? 0,
            PreviousInclination = previousDataPoint?.Inclination ?? 0,
            PreviousAzimuth = previousDataPoint?.Azimuth ?? 0,
            CourseLength = previousDataPoint != null ? Math.Abs(dataPoint.Depth - previousDataPoint.Depth) : 0
        };
    }

    private static void UpdateResultDataPoint(SurveyQCResultDataPoint resultDataPoint, AgentExecutionResult agentResult)
    {
        if (!agentResult.Success || !agentResult.CalculatedValue.HasValue)
            return;

        // Map calculated values from agents to result data point
        switch (agentResult.AgentName)
        {
            case "DoglegSeverityAgent":
                resultDataPoint.DoglegSeverity = agentResult.CalculatedValue.Value;
                break;
            case "BuildRateAgent":
                resultDataPoint.BuildRate = agentResult.CalculatedValue.Value;
                break;
            case "WalkRateAgent":
                resultDataPoint.WalkRate = agentResult.CalculatedValue.Value;
                break;
        }
    }

    private static QCStatus DetermineOverallStatus(List<QCViolation> violations)
    {
        if (violations.Count == 0)
            return QCStatus.Passed;

        if (violations.Any(v => v.Severity == ViolationSeverity.Critical || v.Severity == ViolationSeverity.Error))
            return QCStatus.Failed;

        if (violations.Any(v => v.Severity == ViolationSeverity.Warning))
            return QCStatus.Warning;

        return QCStatus.Passed;
    }
}
