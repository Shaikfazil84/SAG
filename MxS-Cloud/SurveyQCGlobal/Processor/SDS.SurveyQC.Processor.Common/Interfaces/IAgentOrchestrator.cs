using SDS.SurveyQC.Common.Models.Data;
using SDS.SurveyQC.Processor.Common.Models;

namespace SDS.SurveyQC.Processor.Common.Interfaces;

/// <summary>
/// Orchestrates the execution of multiple QC rule agents.
/// </summary>
public interface IAgentOrchestrator
{
    /// <summary>
    /// Processes a single data point through all applicable agents.
    /// </summary>
    /// <param name="dataPoint">The current data point to process.</param>
    /// <param name="previousDataPoint">The previous data point for comparison.</param>
    /// <param name="configuration">The QC rules configuration.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The aggregated result from all agents.</returns>
    Task<OrchestratorResult> ProcessDataPointAsync(
        SurveyDataPoint dataPoint,
        SurveyDataPoint? previousDataPoint,
        QCRulesConfiguration configuration,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Processes multiple data points through all applicable agents.
    /// </summary>
    /// <param name="dataPoints">The data points to process.</param>
    /// <param name="configuration">The QC rules configuration.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The aggregated results from all agents for all data points.</returns>
    Task<List<OrchestratorResult>> ProcessDataPointsAsync(
        List<SurveyDataPoint> dataPoints,
        QCRulesConfiguration configuration,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the list of registered agents.
    /// </summary>
    /// <returns>List of agent names.</returns>
    IReadOnlyList<string> GetRegisteredAgents();
}
