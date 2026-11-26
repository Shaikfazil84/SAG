using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using SDS.SurveyQC.Common.Constants;
using SDS.SurveyQC.Common.Models;
using SDS.SurveyQC.DataProvider.Domain.Helpers;
using SDS.SurveyQC.DataProvider.Domain.Models;
using SDS.SurveyQC.DataProvider.Interfaces;

namespace SDS.SurveyQC.DataProvider.Controllers.v1;

/// <summary>
/// Controller for job management operations
/// </summary>
[ApiController]
[ApiVersion(Versions.Strings._1_0)]
[ApiExplorerSettings(GroupName = "v1")]
[Route(ApiRoutes.BaseRoute)]
public class JobManagerController : ControllerBase
{
    private readonly IJobManager _jobManager;
    private readonly ILogger<JobManagerController> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="JobManagerController"/> class
    /// </summary>
    /// <param name="jobManager">The job manager service</param>
    /// <param name="logger">The logger instance</param>
    public JobManagerController(IJobManager jobManager, ILogger<JobManagerController> logger)
    {
        _jobManager = jobManager;
        _logger = logger;
    }

    /// <summary>
    /// Start monitoring for the specified well
    /// </summary>
    /// <param name="surveyQCMonitorRequest">The SurveyQC monitor request containing well identifier and configuration settings</param>
    /// <returns>Result indicating if monitoring started successfully</returns>
    /// <response code="200">Monitoring started successfully</response>
    /// <response code="400">If the request is invalid</response>
    /// <response code="500">If an error occurred while starting monitoring</response>
    [HttpPost(ApiRoutes.JobManager.StartMonitoring)]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> StartMonitoring([FromBody] SurveyQCMonitorRequest surveyQCMonitorRequest)
    {
        _logger.LogInformation("Starting monitoring for well: {WellId}, run: {RunNumber}", surveyQCMonitorRequest?.Configuration?.WellIdentifier?.WellId, surveyQCMonitorRequest?.Configuration?.WellIdentifier?.RunNumber);

        if (surveyQCMonitorRequest == null || 
                string.IsNullOrEmpty(surveyQCMonitorRequest.Configuration?.WellIdentifier?.WellId) || 
                string.IsNullOrEmpty(surveyQCMonitorRequest?.Configuration?.WellIdentifier?.RunNumber))
        {
            return BadRequest(new { Error = "WellIdentifier with valid WellId is required" });
        }

        try
        {
            var result = await _jobManager.StartMonitoring(surveyQCMonitorRequest);

            if (result)
            {
                return Ok(new 
                { 
                    Success = true, 
                    Message = "Monitoring started successfully",
                    WellId = surveyQCMonitorRequest.Configuration?.WellIdentifier.WellId,
                    RunNumber = surveyQCMonitorRequest.Configuration?.WellIdentifier.RunNumber
                });
            }
            else
            {
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    new { Success = false, Error = "Failed to start monitoring" });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error starting monitoring for well: {WellId}", surveyQCMonitorRequest.Configuration?.WellIdentifier.WellId);
            return StatusCode(StatusCodes.Status500InternalServerError, 
                new { Success = false, Error = "Failed to start monitoring", Details = ex.Message });
        }
    }

    /// <summary>
    /// Stop the current monitoring operation
    /// </summary>
    /// <returns>Result indicating if monitoring stopped successfully</returns>
    /// <response code="200">Monitoring stopped successfully</response>
    /// <response code="500">If an error occurred while stopping monitoring</response>
    [HttpPost(ApiRoutes.JobManager.StopMonitoring)]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> StopMonitoring()
    {
        _logger.LogInformation("Stopping monitoring");
        
        try
        {
            var result = await _jobManager.StopMonitoring();
            
            if (result)
            {
                return Ok(new 
                { 
                    Success = true, 
                    Message = "Monitoring stopped successfully"
                });
            }
            else
            {
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    new { Success = false, Error = "Failed to stop monitoring" });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error stopping monitoring");
            return StatusCode(StatusCodes.Status500InternalServerError, 
                new { Success = false, Error = "Failed to stop monitoring", Details = ex.Message });
        }
    }

    /// <summary>
    /// Get the current monitoring status
    /// </summary>
    /// <returns>True if monitoring is enabled, false otherwise</returns>
    /// <response code="200">Status retrieved successfully</response>
    /// <response code="500">If an error occurred while retrieving the status</response>
    [HttpGet(ApiRoutes.JobManager.MonitoringStatus)]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetMonitoringStatus()
    {
        _logger.LogInformation("Getting monitoring status");
        
        try
        {
            var isEnabled = await _jobManager.IsMonitoringEnabled();
            
            return Ok(isEnabled);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting monitoring status");
            return StatusCode(StatusCodes.Status500InternalServerError, 
                new { Success = false, Error = "Failed to get monitoring status", Details = ex.Message });
        }
    }
}
