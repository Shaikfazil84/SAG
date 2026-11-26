using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using SDS.SurveyQC.Common.Constants;
using SDS.SurveyQC.Common.Interfaces;
using SDS.SurveyQC.Common.Models.Database;
using SDS.SurveyQC.DataProvider.Domain.Helpers;

namespace SDS.SurveyQC.DataProvider.Controllers.v1;

/// <summary>
/// Controller for data provider operations
/// </summary>
[ApiController]
[ApiVersion(Versions.Strings._1_0)]
[ApiExplorerSettings(GroupName = "v1")]
[Route(ApiRoutes.BaseRoute)]
public class DataProviderController : ControllerBase
{
    private readonly IDataProvider _dataProvider;
    private readonly ILogger<DataProviderController> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="DataProviderController"/> class
    /// </summary>
    /// <param name="dataProvider">The data provider service</param>
    /// <param name="logger">The logger instance</param>
    public DataProviderController(IDataProvider dataProvider, ILogger<DataProviderController> logger)
    {
        _dataProvider = dataProvider;
        _logger = logger;
    }

    /// <summary>
    /// Get the active server name
    /// </summary>
    /// <returns>The active server name</returns>
    /// <response code="200">Returns the active server name</response>
    [HttpGet(ApiRoutes.DataProvider.ActiveServer)]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    public IActionResult GetActiveServer()
    {
        _logger.LogInformation("Getting active server");
        
        try
        {
            var serverName = _dataProvider.GetActiveServer();
            return Ok(new { ServerName = serverName });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting active server");
            return StatusCode(StatusCodes.Status500InternalServerError, 
                new { Error = "Failed to get active server", Details = ex.Message });
        }
    }

    /// <summary>
    /// Get database well list for the specified server
    /// </summary>
    /// <param name="request">The database server information</param>
    /// <returns>A list of wells from the database</returns>
    /// <response code="200">Returns the well list</response>
    /// <response code="400">If the request is invalid</response>
    [HttpPost(ApiRoutes.DataProvider.WellList)]
    [ProducesResponseType(typeof(DatabaseWellList), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult GetDatabaseWellList([FromBody] DatabaseServerInfo request)
    {
        _logger.LogInformation("Getting database well list for server: {ServerName}", request.ServerName);
        
        if (string.IsNullOrEmpty(request.ServerName))
        {
            return BadRequest(new { Error = "ServerName is required" });
        }

        try
        {
            var wellList = _dataProvider.GetDatabaseWellList(request);
            return Ok(wellList);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting database well list for server: {ServerName}", request.ServerName);
            return StatusCode(StatusCodes.Status500InternalServerError, 
                new { Error = "Failed to get database well list", Details = ex.Message });
        }
    }

    /// <summary>
    /// Get the active well identifier for the specified server
    /// </summary>
    /// <param name="request">The database server information</param>
    /// <returns>The active well identifier</returns>
    /// <response code="200">Returns the active well identifier</response>
    /// <response code="400">If the request is invalid</response>
    /// <response code="404">If no active well is found</response>
    [HttpPost(ApiRoutes.DataProvider.ActiveWell)]
    [ProducesResponseType(typeof(Common.Models.WellIdentifier), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetActiveWellIdentifier([FromBody] DatabaseServerInfo request)
    {
        _logger.LogInformation("Getting active well identifier for server: {ServerName}", request.ServerName);
        
        if (string.IsNullOrEmpty(request.ServerName))
        {
            return BadRequest(new { Error = "ServerName is required" });
        }

        try
        {
            var wellIdentifier = _dataProvider.GetActiveWellIdentifier(request);
            
            if (wellIdentifier == null)
            {
                return NotFound(new { Error = "No active well found" });
            }
            
            return Ok(wellIdentifier);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting active well identifier for server: {ServerName}", request.ServerName);
            return StatusCode(StatusCodes.Status500InternalServerError, 
                new { Error = "Failed to get active well identifier", Details = ex.Message });
        }
    }

    /// <summary>
    /// Get well information for the specified well
    /// </summary>
    /// <param name="wellIdentifier">The well identifier</param>
    /// <returns>Detailed well information</returns>
    /// <response code="200">Returns the well information</response>
    /// <response code="400">If the request is invalid</response>
    [HttpPost(ApiRoutes.DataProvider.WellInformation)]
    [ProducesResponseType(typeof(Common.Models.WellInformation), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult GetWellInformation([FromBody] Common.Models.WellIdentifier wellIdentifier)
    {
        _logger.LogInformation("Getting well information for well: {WellId}, run: {RunNumber}", 
            wellIdentifier.WellId, wellIdentifier.RunNumber);
        
        if (string.IsNullOrEmpty(wellIdentifier.WellId))
        {
            return BadRequest(new { Error = "WellId is required" });
        }

        try
        {
            var wellInformation = _dataProvider.GetWellInformation(wellIdentifier);
            return Ok(wellInformation);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting well information for well: {WellId}", wellIdentifier.WellId);
            return StatusCode(StatusCodes.Status500InternalServerError, 
                new { Error = "Failed to get well information", Details = ex.Message });
        }
    }

    /// <summary>
    /// Get description list for the specified request
    /// </summary>
    /// <param name="request">The description list request</param>
    /// <returns>A list of description strings</returns>
    /// <response code="200">Returns the description list</response>
    /// <response code="400">If the request is invalid</response>
    [HttpPost(ApiRoutes.DataProvider.DescriptionList)]
    [ProducesResponseType(typeof(List<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult GetDescriptionList([FromBody] Common.Models.DescriptionListRequest request)
    {
        _logger.LogInformation("Getting description list for record: {RecordName}", request.RecordName);
        
        if (request.WellIdentifier == null || string.IsNullOrEmpty(request.WellIdentifier.WellId))
        {
            return BadRequest(new { Error = "WellIdentifier.WellId is required" });
        }

        try
        {
            var descriptionList = _dataProvider.GetDescriptionList(request);
            return Ok(descriptionList);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting description list for record: {RecordName}", request.RecordName);
            return StatusCode(StatusCodes.Status500InternalServerError, 
                new { Error = "Failed to get description list", Details = ex.Message });
        }
    }

    /// <summary>
    /// Get variable list for the specified request
    /// </summary>
    /// <param name="request">The variable list request</param>
    /// <returns>A list of variable name strings</returns>
    /// <response code="200">Returns the variable list</response>
    /// <response code="400">If the request is invalid</response>
    [HttpPost(ApiRoutes.DataProvider.VariableList)]
    [ProducesResponseType(typeof(List<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult GetVariableList([FromBody] Common.Models.VariableListRequest request)
    {
        _logger.LogInformation("Getting variable list for record: {RecordName}, description: {RecordDescription}", 
            request.RecordName, request.RecordDescription);
        
        if (request.WellIdentifier == null || string.IsNullOrEmpty(request.WellIdentifier.WellId))
        {
            return BadRequest(new { Error = "WellIdentifier.WellId is required" });
        }

        try
        {
            var variableList = _dataProvider.GetVariableList(request);
            return Ok(variableList);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting variable list for record: {RecordName}, description: {RecordDescription}", 
                request.RecordName, request.RecordDescription);
            return StatusCode(StatusCodes.Status500InternalServerError, 
                new { Error = "Failed to get variable list", Details = ex.Message });
        }
    }

    /// <summary>
    /// Get the monitor configuration for the specified well
    /// </summary>
    /// <param name="wellIdentifier">The well identifier containing server, well ID, and run number</param>
    /// <returns>The monitor configuration for the specified well</returns>
    /// <response code="200">Configuration retrieved successfully</response>
    /// <response code="400">If the request is invalid</response>
    /// <response code="404">If no configuration is found for the specified well</response>
    /// <response code="500">If an error occurred while retrieving the configuration</response>
    [HttpPost(ApiRoutes.DataProvider.MonitorConfiguration)]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetMonitorConfiguration([FromBody] Common.Models.WellIdentifier wellIdentifier)
    {
        _logger.LogInformation("Getting monitor configuration for well: {WellId}, run: {RunNumber}", 
            wellIdentifier?.WellId, 
            wellIdentifier?.RunNumber);
        
        if (wellIdentifier == null || 
            string.IsNullOrEmpty(wellIdentifier.WellId) || 
            string.IsNullOrEmpty(wellIdentifier.RunNumber))
        {
            return BadRequest(new { Error = "WellIdentifier with valid WellId and RunNumber is required" });
        }

        try
        {
            var configuration = await Task.Run(() => _dataProvider.ReadMonitorConfiguration(wellIdentifier));

            if (configuration != null)
            {
                return Ok(new 
                { 
                    Success = true, 
                    Message = "Configuration retrieved successfully",
                    Configuration = configuration,
                    WellId = wellIdentifier.WellId,
                    RunNumber = wellIdentifier.RunNumber
                });
            }
            else
            {
                return NotFound(new 
                { 
                    Success = false, 
                    Error = "No monitor configuration found for the specified well",
                    WellId = wellIdentifier.WellId,
                    RunNumber = wellIdentifier.RunNumber
                });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving monitor configuration for well: {WellId}, run: {RunNumber}", 
                wellIdentifier.WellId, 
                wellIdentifier.RunNumber);
            return StatusCode(StatusCodes.Status500InternalServerError, 
                new { Success = false, Error = "Failed to retrieve monitor configuration", Details = ex.Message });
        }
    }

    /// <summary>
    /// Get record list from JSON configuration file
    /// </summary>
    /// <returns>A list of record name strings</returns>
    /// <response code="200">Returns the record list</response>
    [HttpGet(ApiRoutes.DataProvider.RecordList)]
    [ProducesResponseType(typeof(List<string>), StatusCodes.Status200OK)]
    public IActionResult GetRecordList()
    {
        _logger.LogInformation("Getting record list from JSON file");

        try
        {
            var recordList = _dataProvider.GetRecordList();
            return Ok(recordList);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting record list");
            return StatusCode(StatusCodes.Status500InternalServerError, 
                new { Error = "Failed to get record list", Details = ex.Message });
        }
    }
}
