using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using SDS.SurveyQC.Common.Constants;
using SDS.SurveyQC.Common.Models.Data;
using SDS.SurveyQC.Processor.Common.Interfaces;
using SDS.SurveyQC.Processor.Domain.Helpers;
using SDS.SurveyQC.Processor.Domain.Models;

namespace SDS.SurveyQC.Processor.Controllers.v1;

/// <summary>
/// Controller for Survey QC processing operations.
/// </summary>
[ApiController]
[ApiVersion(Versions.Strings._1_0)]
[ApiExplorerSettings(GroupName = "v1")]
[Route(ApiRoutes.SurveyQCProcessor.ControllerRoute)]
public class SurveyQCProcessorController : ControllerBase
{
    private readonly IQCProcessorService _processorService;
    private readonly IAgentOrchestrator _orchestrator;
    private readonly ILogger<SurveyQCProcessorController> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="SurveyQCProcessorController"/> class.
    /// </summary>
    /// <param name="processorService">The QC processor service.</param>
    /// <param name="orchestrator">The agent orchestrator.</param>
    /// <param name="logger">The logger instance.</param>
    public SurveyQCProcessorController(
        IQCProcessorService processorService,
        IAgentOrchestrator orchestrator,
        ILogger<SurveyQCProcessorController> logger)
    {
        _processorService = processorService;
        _orchestrator = orchestrator;
        _logger = logger;
    }

    /// <summary>
    /// Processes survey data through the QC rules engine.
    /// </summary>
    /// <param name="processPacket">The survey data packet to process.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The QC result dataset.</returns>
    /// <response code="200">Returns the QC results.</response>
    /// <response code="400">If the request is invalid.</response>
    /// <response code="500">If an error occurred during processing.</response>
    [HttpPost(ApiRoutes.SurveyQCProcessor.Process)]
    [ProducesResponseType(typeof(SurveyQCResultDataset), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Process(
        [FromBody] SurveyQCProcessPacket processPacket,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Received QC process request with {DataPointCount} data points",
            processPacket?.SurveyDataPoints?.Count ?? 0);

        if (processPacket == null)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid Request",
                Detail = "Process packet cannot be null",
                Status = StatusCodes.Status400BadRequest
            });
        }

        if (processPacket.SurveyDataPoints == null || processPacket.SurveyDataPoints.Count == 0)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid Request",
                Detail = "Survey data points cannot be empty",
                Status = StatusCodes.Status400BadRequest
            });
        }

        try
        {
            var result = await _processorService.ProcessAsync(processPacket, cancellationToken);

            _logger.LogInformation("QC processing completed successfully");

            return Ok(result);
        }
        catch (OperationCanceledException)
        {
            _logger.LogWarning("QC processing was cancelled");
            return StatusCode(StatusCodes.Status499ClientClosedRequest, new ProblemDetails
            {
                Title = "Request Cancelled",
                Detail = "The processing request was cancelled",
                Status = 499
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during QC processing");
            return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
            {
                Title = "Processing Error",
                Detail = "An error occurred during QC processing",
                Status = StatusCodes.Status500InternalServerError
            });
        }
    }

    /// <summary>
    /// Gets the list of registered QC rule agents.
    /// </summary>
    /// <returns>List of agent names.</returns>
    /// <response code="200">Returns the list of agents.</response>
    [HttpGet("agents")]
    [ProducesResponseType(typeof(AgentListResponse), StatusCodes.Status200OK)]
    public IActionResult GetAgents()
    {
        var agents = _orchestrator.GetRegisteredAgents();

        return Ok(new AgentListResponse
        {
            Agents = agents.ToList(),
            Count = agents.Count
        });
    }

    /// <summary>
    /// Gets the health status of the processor service.
    /// </summary>
    /// <returns>Health status.</returns>
    /// <response code="200">Service is healthy.</response>
    [HttpGet("status")]
    [ProducesResponseType(typeof(ProcessorStatusResponse), StatusCodes.Status200OK)]
    public IActionResult GetStatus()
    {
        var agents = _orchestrator.GetRegisteredAgents();

        return Ok(new ProcessorStatusResponse
        {
            Status = "Healthy",
            AgentCount = agents.Count,
            Timestamp = DateTime.UtcNow,
            Version = typeof(Program).Assembly.GetName().Version?.ToString() ?? "1.0.0"
        });
    }
}
