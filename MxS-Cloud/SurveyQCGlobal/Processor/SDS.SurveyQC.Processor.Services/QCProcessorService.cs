using Microsoft.Extensions.Logging;
using SDS.SurveyQC.Common.Enums;
using SDS.SurveyQC.Common.Models.Data;
using SDS.SurveyQC.Processor.Common.Interfaces;
using SDS.SurveyQC.Processor.Common.Models;
using System.Diagnostics;

namespace SDS.SurveyQC.Processor.Services;

/// <summary>
/// Service for processing survey QC data using the agentic AI architecture.
/// </summary>
public class QCProcessorService : IQCProcessorService
{
    private readonly IAgentOrchestrator _orchestrator;
    private readonly QCRulesConfiguration _configuration;
    private readonly ILogger<QCProcessorService> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="QCProcessorService"/> class.
    /// </summary>
    /// <param name="orchestrator">The agent orchestrator.</param>
    /// <param name="configuration">The QC rules configuration.</param>
    /// <param name="logger">The logger instance.</param>
    public QCProcessorService(
        IAgentOrchestrator orchestrator,
        QCRulesConfiguration configuration,
        ILogger<QCProcessorService> logger)
    {
        _orchestrator = orchestrator;
        _configuration = configuration;
        _logger = logger;
    }

    /// <inheritdoc/>
    public async Task<SurveyQCResultDataset> ProcessAsync(
        SurveyQCProcessPacket processPacket,
        CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();

        _logger.LogInformation("Starting QC processing for {DataPointCount} survey points",
            processPacket.SurveyDataPoints.Count);

        if (processPacket.SurveyDataPoints.Count == 0)
        {
            _logger.LogWarning("No survey data points to process");
            return new SurveyQCResultDataset();
        }

        var dataset = await ProcessDataPointsAsync(
            processPacket.SurveyDataPoints,
            cancellationToken);

        stopwatch.Stop();
        _logger.LogInformation("QC processing completed in {ElapsedMs}ms",
            stopwatch.Elapsed.TotalMilliseconds);

        return dataset;
    }

    private async Task<SurveyQCResultDataset> ProcessDataPointsAsync(
        List<SurveyDataPoint> dataPoints,
        CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        var dataset = new SurveyQCResultDataset();

        // Process all data points through the agent orchestrator
        var orchestratorResults = await _orchestrator.ProcessDataPointsAsync(
            dataPoints,
            _configuration,
            cancellationToken);

        // Convert orchestrator results to result data points
        dataset.ResultDataPoints = orchestratorResults
            .Select(r => r.ResultDataPoint)
            .ToList();

        // Determine overall status
        dataset.OverallStatus = DetermineOverallStatus(dataset.ResultDataPoints);

        // Create agent execution summary
        dataset.AgentSummary = CreateAgentSummary(orchestratorResults);

        stopwatch.Stop();
        dataset.ProcessedAt = DateTime.UtcNow;

        _logger.LogDebug("Processed {DataPointCount} points: Overall status = {Status}",
            dataPoints.Count,
            dataset.OverallStatus);

        return dataset;
    }

    private static QCStatus DetermineOverallStatus(List<SurveyQCResultDataPoint> dataPoints)
    {
        if (dataPoints.Count == 0)
            return QCStatus.Unknown;

        if (dataPoints.Any(dp => dp.QCStatus == QCStatus.Failed))
            return QCStatus.Failed;

        if (dataPoints.Any(dp => dp.QCStatus == QCStatus.Warning))
            return QCStatus.Warning;

        if (dataPoints.All(dp => dp.QCStatus == QCStatus.Passed))
            return QCStatus.Passed;

        return QCStatus.Unknown;
    }

    private AgentExecutionSummary CreateAgentSummary(List<OrchestratorResult> orchestratorResults)
    {
        var allAgentResults = orchestratorResults
            .SelectMany(r => r.AgentResults)
            .ToList();

        var summary = new AgentExecutionSummary
        {
            TotalAgentsExecuted = allAgentResults.Count,
            SuccessfulExecutions = allAgentResults.Count(r => r.Success),
            FailedExecutions = allAgentResults.Count(r => !r.Success),
            TotalExecutionTimeMs = orchestratorResults.Sum(r => r.TotalExecutionTimeMs)
        };

        // Group by agent name and summarize
        var agentGroups = allAgentResults.GroupBy(r => r.AgentName);
        foreach (var group in agentGroups)
        {
            summary.AgentDetails.Add(new AgentExecutionDetail
            {
                AgentName = group.Key,
                RuleName = group.First().AgentName.Replace("Agent", " Check"),
                Success = group.All(r => r.Success),
                ExecutionTimeMs = group.Sum(r => r.ExecutionTimeMs),
                ViolationsFound = group.Sum(r => r.Violations.Count),
                ErrorMessage = group.FirstOrDefault(r => !r.Success)?.ErrorMessage
            });
        }

        return summary;
    }
}
