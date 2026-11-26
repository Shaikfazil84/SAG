using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using SDS.SurveyQC.Common.Constants;
using SDS.SurveyQC.DataProvider.Domain.Helpers;
using SDS.SurveyQC.DataProvider.Domain.Models;

namespace SDS.SurveyQC.DataProvider.Controllers.v1;

/// <summary>
/// Get service version information
/// </summary>
[ApiController]
[ApiVersion(Versions.Strings._1_0)]
[ApiExplorerSettings(GroupName = "v1")]
[Route(ApiRoutes.BaseRoute)]
public class GetServiceVersionController : ControllerBase
{
    private readonly ILogger<GetServiceVersionController> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetServiceVersionController"/> class
    /// </summary>
    /// <param name="logger">The logger instance</param>
    public GetServiceVersionController(ILogger<GetServiceVersionController> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Get the current service version
    /// </summary>
    /// <returns>Service version information</returns>
    /// <response code="200">Returns the service version</response>
    [HttpGet]
    [ProducesResponseType(typeof(ServiceVersionResponse), StatusCodes.Status200OK)]
    public IActionResult Get()
    {
        _logger.LogInformation("Getting service version");

        var response = new ServiceVersionResponse
        {
            ServiceName = "SurveyQC-DataProvider",
            Version = Versions.CurrentVersion.ToString(),
            ApiVersion = Versions.Strings._1_0,
            Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production",
            MachineName = Environment.MachineName,
            Timestamp = DateTime.UtcNow
        };

        return Ok(response);
    }
}
