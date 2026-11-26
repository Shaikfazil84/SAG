using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.CoordSys.Common.Enums;
using Sperry.MxS.CoordSys.Common.Models;
using Sperry.MxS.CoordSys.Common.Models.Results;
using Sperry.MxS.CoordSys.Common.Models.Surveys;
using Sperry.MxS.QueryInsite.Server.Domain.Interfaces;
using Sperry.MxS.QueryInsite.Server.Domain.Routes;
using Sperry.MxS.QueryInsite.Server.Domain.Utilities;
using Sperry.MxS.QueryInsite.Server.Domain.Models;
using Sperry.MxS.QueryInsite.Server.Domain.Models.DTOs;
using Sperry.MxS.QueryInsite.Server.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using Sperry.MxS.CoordSys.Common.Helpers;

namespace Sperry.MxS.QueryInsite.Server.Controllers
{
    
    [Route(QueryInsiteRouteConstants.BaseRoute)]
    public class QueryInsiteController : ControllerBase
    {
        private readonly IQueryInsiteService _queryInsiteService;
        private readonly IInsiteRunImporter _runImporter;
        private readonly IInsiteUtil _insiteUtil;

        public QueryInsiteController(IQueryInsiteService queryInsiteService, IInsiteRunImporter runImporter, IInsiteUtil insiteUtil)
        {
            _queryInsiteService = queryInsiteService;
            _runImporter = runImporter;
            _insiteUtil = insiteUtil;
        }

        [HttpGet(QueryInsiteRouteConstants.GetWellListRoute)]
       
        public IActionResult GetWellList([FromQuery] string ipAddress)
        {
            ResultObject<List<string>> result = new ResultObject<List<string>>();
            try
            {
                // Use default server if not provided
                if (string.IsNullOrWhiteSpace(ipAddress))
                {
                    ipAddress = InsiteServerCache.GetTopFrequentlyServer();
                }

                // Get credentials from cache
                var (username, password) = InsiteServerCache.GetCredentials(ipAddress);

                result.Data = _insiteUtil.GetWellListAsync(ipAddress, username, password);
                if (result.Data != null && result.Data.Count > 0)
                {
                    result.Success = true;
                    result.Message = $"Successfully retrieved {result.Data.Count} wells from server {ipAddress}";

                    // Add server to history on successful connection
                    InsiteServerCache.AddNewServer(ipAddress, username, password);

                    return Ok(result);
                }

                result.Success = false;
                result.Message = $"No wells found or unable to connect to INSITE server at {ipAddress}";
                result.Data = new List<string>();
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.AddMessageWithException("Error retrieving well list", ex);
                return BadRequest(result);
            }
        }


        [HttpGet(QueryInsiteRouteConstants.GetWellSummaryRoute)]
       
        public IActionResult GetWellSummary([FromQuery] string wellName, [FromQuery] string ipAddress = null)
        {
            ResultObject<Well> result = new ResultObject<Well>();
            try
            {
                if (string.IsNullOrWhiteSpace(wellName))
                {
                    result.Success = false;
                    result.Message = "Well name is required";
                    return BadRequest(result);
                }

                // Use default server if not provided
                if (string.IsNullOrWhiteSpace(ipAddress))
                {
                    ipAddress = InsiteServerCache.GetTopFrequentlyServer();
                }

                // Use empty Well object as placeholder
                Well well = new Well();

                result.Data = _queryInsiteService.GetWellSummary(wellName, ipAddress, well, ipAddress);

                if (result.Data != null)
                {
                    result.Success = true;
                    result.Message = $"Successfully retrieved well information for '{wellName}'";

                    // Add server to history on successful connection
                    InsiteServerCache.AddNewServer(ipAddress);

                    return Ok(result);
                }

                result.Success = false;
                result.Message = $"Well '{wellName}' not found on INSITE server";
                return NotFound(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.AddMessageWithException($"Error retrieving well summary for '{wellName}'", ex);
                return BadRequest(result);
            }
        }

     
        [HttpGet(QueryInsiteRouteConstants.GetRunsRoute)]
       
        public IActionResult GetRuns(
            [FromQuery] string wellId,
            [FromQuery] string ipAddress = null,
            [FromQuery] bool includeSurveys = true)
        {
            ResultObject<List<Run>> result = new ResultObject<List<Run>>();

            try
            {
                if (string.IsNullOrWhiteSpace(wellId))
                {
                    result.Success = false;
                    result.Message = "Well ID is required";
                    return BadRequest(result);
                }

                // Use default server if not provided
                if (string.IsNullOrWhiteSpace(ipAddress))
                {
                    ipAddress = InsiteServerCache.GetTopFrequentlyServer();
                    if (string.IsNullOrWhiteSpace(ipAddress))
                    {
                        result.Success = false;
                        result.Message = "No default INSITE server configured. Please provide ipAddress parameter.";
                        return BadRequest(result);
                    }
                }

                // Initialize connection
                _runImporter.InitializeAdiDB(ipAddress);

                if (_runImporter.Db == null)
                {
                    result.Success = false;
                    result.Message = $"Failed to connect to INSITE server: {ipAddress}";
                    return BadRequest(result);
                }

                var runs = _runImporter.GetRuns(wellId);

                if (runs == null || runs.Count == 0)
                {
                    result.Success = false;
                    result.Message = $"No runs found for well '{wellId}'";
                    result.Data = new List<Run>();
                    return Ok(result);
                }

                result.Data = runs;
                result.Success = true;
                InsiteServerCache.AddNewServer(ipAddress);

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.AddMessageWithException($"Error retrieving runs: {ex.Message}", ex);
                return BadRequest(result);
            }
        }

       
        [HttpGet(QueryInsiteRouteConstants.GetRunByNumberRoute)]
      
        public IActionResult GetRun(
            string runNumber,
            [FromQuery] string wellId,
            [FromQuery] string toolType = null,
            [FromQuery] string ipAddress = null)
        {
            ResultObject<Run> result = new ResultObject<Run>();

            try
            {
                if (string.IsNullOrWhiteSpace(wellId) || string.IsNullOrWhiteSpace(runNumber))
                {
                    result.Success = false;
                    result.Message = "Well ID and Run number are required";
                    return BadRequest(result);
                }

               
                if (string.IsNullOrWhiteSpace(ipAddress))
                {
                    ipAddress = InsiteServerCache.GetTopFrequentlyServer();
                    if (string.IsNullOrWhiteSpace(ipAddress))
                    {
                        result.Success = false;
                        result.Message = "No default INSITE server configured";
                        return BadRequest(result);
                    }
                }

                
                _runImporter.InitializeAdiDB(ipAddress);

                if (_runImporter.Db == null)
                {
                    result.Success = false;
                    result.Message = $"Failed to connect to INSITE server: {ipAddress}";
                    return BadRequest(result);
                }

                
                MxSToolTypeOptions tool = MxSToolTypeOptions.DM;
                if (!string.IsNullOrWhiteSpace(toolType))
                {
                    if (!Enum.TryParse(toolType, true, out tool))
                    {
                        tool = MxSToolTypeOptions.DM;
                    }
                }

              
                var run = _runImporter.GetRun(ipAddress, wellId, runNumber, tool, showDialog: false);

                if (run == null)
                {
                    result.Success = false;
                    result.Message = $"Run '{runNumber}' not found";
                    return NotFound(result);
                }

                result.Data = run;
                result.Success = true;
                result.Message = $"Successfully retrieved run '{runNumber}' with {run.RawSurveys.Count} survey(s)";

              
                InsiteServerCache.AddNewServer(ipAddress);

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.AddMessageWithException($"Error retrieving run: {ex.Message}", ex);
                return BadRequest(result);
            }
        }


        [HttpGet(QueryInsiteRouteConstants.GetRunTimeRangeRoute)]
        public IActionResult GetRunTimeRange(
            [FromQuery] string wellId,
            [FromQuery] string runNumber,
            [FromQuery] string ipAddress = null)
        {
            ResultObject<object> result = new ResultObject<object>();

            try
            {
                if (string.IsNullOrWhiteSpace(wellId))
                {
                    result.Success = false;
                    result.Message = "Well ID is required";
                    return BadRequest(result);
                }

                if (string.IsNullOrWhiteSpace(runNumber))
                {
                    result.Success = false;
                    result.Message = "Run number is required";
                    return BadRequest(result);
                }
             
                if (string.IsNullOrWhiteSpace(ipAddress))
                {
                    ipAddress = InsiteServerCache.GetTopFrequentlyServer();
                    if (string.IsNullOrWhiteSpace(ipAddress))
                    {
                        result.Success = false;
                        result.Message = "No default INSITE server configured";
                        return BadRequest(result);
                    }
                }

               
                _runImporter.InitializeAdiDB(ipAddress);

                if (_runImporter.Db == null)
                {
                    result.Success = false;
                    result.Message = $"Failed to connect to INSITE server: {ipAddress}";
                    return BadRequest(result);
                }

                DateTime startDate, endDate;
                bool success = _runImporter.TryGetTimeRange(_runImporter.Db, wellId, runNumber, out startDate, out endDate);

                if (!success)
                {
                    result.Success = false;
                    result.Message = $"Time range not found for run '{runNumber}' in well '{wellId}'";
                    return NotFound(result);
                }

                var timeRangeData = new
                {
                    StartTime = startDate,
                    EndTime = endDate,
                    Duration = endDate - startDate
                };

                result.Data = timeRangeData;
                result.Success = true;
                result.Message = "Time range retrieved successfully";

          
                InsiteServerCache.AddNewServer(ipAddress);

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.AddMessageWithException($"Error retrieving time range: {ex.Message}", ex);
                return BadRequest(result);
            }
        }

       
        [HttpGet(QueryInsiteRouteConstants.CurrentServerRoute)]
        
        public IActionResult GetCurrentRunServer()
        {
            ResultObject<string> result = new ResultObject<string>();

            try
            {
                var server = _runImporter.GetADIServer();

                result.Data = server;
                result.Success = !string.IsNullOrEmpty(server);
                result.Message = string.IsNullOrEmpty(server)
                    ? "No server currently connected"
                    : $"Current server: {server}";

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.AddMessageWithException("Error retrieving current server information", ex);
                return Ok(result);
            }
        }
    
        [HttpGet(QueryInsiteRouteConstants.ValidateRoute)]
       
        public IActionResult ValidateRunConnection([FromQuery] string ipAddress)
        {
            ResultObject<bool> result = new ResultObject<bool>();

            try
            {
                if (string.IsNullOrWhiteSpace(ipAddress))
                {
                    result.Success = false;
                    result.Message = "IP address is required for connection validation";
                    return BadRequest(result);
                }

                _runImporter.InitializeAdiDB(ipAddress);
                var isValid = _runImporter.Db != null;

                result.Data = isValid;
                result.Success = isValid;
                result.Message = isValid
                    ? $"Connection successful to INSITE server at {ipAddress}"
                    : $"Connection failed to INSITE server at {ipAddress}";

                if (isValid)
                {
                    // Add server to history on success
                    InsiteServerCache.AddNewServer(ipAddress);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Data = false;
                result.Success = false;
                result.AddMessageWithException($"Error validating connection to {ipAddress}", ex);
                return Ok(result);
            }
        }

        
      

        /// <summary>
        /// Get complete surveys using EXACT WPF Pattern
        /// Uses SurveyImporterService.GetSurveys() method
        /// </summary>
        [HttpGet(QueryInsiteRouteConstants.GetSurveysRoute)]
     
        public IActionResult GetCompleteSurveys(
            [FromQuery] string ipAddress,
            [FromQuery] string wellId,
            [FromQuery] string runNumber,
            [FromQuery] string record = "Survey",
            [FromQuery] string description = "Realtime")
        {
            ResultObject<byte[]> result = new ResultObject<byte[]>();

            try
            {
                
                if (string.IsNullOrWhiteSpace(ipAddress))
                {
                    ipAddress = InsiteServerCache.GetTopFrequentlyServer();
                    if (string.IsNullOrWhiteSpace(ipAddress))
                    {
                        result.Success = false;
                        result.Message = "No default INSITE server configured. Please provide ipAddress parameter.";
                        return BadRequest(result);
                    }
                }

               
                if (string.IsNullOrWhiteSpace(wellId))
                {
                    result.Success = false;
                    result.Message = "Well ID is required";
                    return BadRequest(result);
                }

             
                if (string.IsNullOrWhiteSpace(runNumber))
                {
                    result.Success = false;
                    result.Message = "Run number is required";
                    return BadRequest(result);
                }

                // Get credentials from cache
                var (username, password) = InsiteServerCache.GetCredentials(ipAddress);

                // Create SurveyImporterService with credentials support
                var surveyImporter = new SurveyImporterService(
                    _runImporter as InsiteRunImporter, 
                    _insiteUtil);

                surveyImporter.WellSavedto = new Well 
                { 
                    InsiteWellId = wellId 
                };
                surveyImporter.InsiteServer = ipAddress;
                surveyImporter.SelectedWell = wellId;

              
                surveyImporter.SelectedDescription = new InsiteHierarchy
                {
                    Well = wellId,
                    Run = runNumber,
                    Record = record,
                    Description = description
                };

                result.Data = GZipCompression.SerializeAndCompress(surveyImporter.Surveys);
                result.Success = surveyImporter.Surveys != null && surveyImporter.Surveys.Count > 0;
                
                // Update cache with credentials
                InsiteServerCache.AddNewServer(ipAddress, username, password);

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = $"Error retrieving surveys: {ex.Message}";
                result.Data = new byte[] { };
                return BadRequest(result);
            }
        }


        /// <summary>
        /// Get survey hierarchy for a well
        /// </summary>
        [HttpGet(QueryInsiteRouteConstants.GetSurveyHierarchyRoute)]
       
        public IActionResult GetSurveyHierarchy(
            [FromQuery] string wellId,
            [FromQuery] string ipAddress)
        {
            var result = new ResultObject<List<InsiteHierarchy>>();

            try
            {
                // Validate wellId
                if (string.IsNullOrWhiteSpace(wellId))
                {
                    result.Success = false;
                    result.Message = "Well ID is required";
                    return BadRequest(result);
                }

                // Use default server if not provided
                if (string.IsNullOrWhiteSpace(ipAddress))
                {
                    ipAddress = InsiteServerCache.GetTopFrequentlyServer();
                    if (string.IsNullOrWhiteSpace(ipAddress))
                    {
                        result.Success = false;
                        result.Message = "No default INSITE server configured. Please provide ipAddress parameter.";
                        return BadRequest(result);
                    }
                }

                // Get credentials from cache
                var (username, password) = InsiteServerCache.GetCredentials(ipAddress);

                // Get the complete hierarchy using credentials
                var hierarchy = _insiteUtil.GetInsiteSurveyDescriptionOfWellAsync(ipAddress, wellId, username, password);

                if (hierarchy == null || hierarchy.Count == 0)
                {
                    result.Success = false;
                    result.Message = $"No survey hierarchy found for well '{wellId}'";
                    result.Data = new List<InsiteHierarchy>();
                    return Ok(result);
                }

                result.Data = hierarchy;
                result.Success = true;
                result.Message = $"Successfully retrieved {hierarchy.Count} survey description(s) for well '{wellId}'";

                // Add server to history on success
                InsiteServerCache.AddNewServer(ipAddress, username, password);

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = $"Error retrieving survey hierarchy: {ex.Message}";
                result.Data = new List<InsiteHierarchy>();
                return BadRequest(result);
            }
        }

      
      
        [HttpPost(QueryInsiteRouteConstants.ConnectServerRoute)]
       
        public IActionResult ConnectToServer(
            [FromQuery] string ipAddress,
            [FromQuery] string username = "",
            [FromQuery] string password = "")
        {
            ResultObject<ServerConnection> result = new ResultObject<ServerConnection>();

            try
            {
                if (string.IsNullOrWhiteSpace(ipAddress))
                {
                    result.Success = false;
                    result.Message = "IP address is required";
                    return BadRequest(result);
                }

                // Validate connection with credentials
                bool isValid = _insiteUtil.ValidateConnection(
                    ipAddress, 
                    username ?? "", 
                    password ?? "");

                if (!isValid)
                {
                    result.Success = false;
                    result.Message = $"Failed to connect to INSITE server '{ipAddress}'. Please check IP address and credentials.";
                    return BadRequest(result);
                }

                // Connection successful - add to cache
                InsiteServerCache.AddNewServer(ipAddress, username ?? "", password ?? "");

                var connection = InsiteServerCache.GetServerConnection(ipAddress);

                result.Data = connection;
                result.Success = true;
             

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = $"Error connecting to server: {ex.Message}";
                return BadRequest(result);
            }
        }

       
        /// <summary>
        /// Get list of all cached server connections
        /// </summary>
        /// <returns>List of server connections with their details</returns>
        /// <response code="200">Successfully retrieved server list</response>
        [HttpGet(QueryInsiteRouteConstants.ServerListRoute)]
        
        public IActionResult GetServerList()
        {
            ResultObject<List<ServerConnectionDto>> result = new ResultObject<List<ServerConnectionDto>>();

            try
            {
                var connections = InsiteServerCache.GetAllConnections();
                
                var dtos = connections.Select(c => new ServerConnectionDto
                {
                    IpAddress = c.IpAddress,
                    Username = c.Username,
                    DisplayName = c.DisplayName,
                    IsLocal = c.IsLocal,
                    LastUsed = c.LastUsed
                }).ToList();

                result.Data = dtos;
                result.Success = true;
                result.Message = $"Retrieved {dtos.Count} server connection(s)";

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = $"Error retrieving server list: {ex.Message}";
                return Ok(result);
            }
        }

       
        [HttpPost(QueryInsiteRouteConstants.SelectServerRoute)]
      
        public IActionResult SelectServer([FromQuery] string ipAddress)
        {
            ResultObject<ServerConnectionDto> result = new ResultObject<ServerConnectionDto>();

            try
            {
                if (string.IsNullOrWhiteSpace(ipAddress))
                {
                    result.Success = false;
                    result.Message = "IP address is required";
                    return BadRequest(result);
                }

                var connection = InsiteServerCache.GetServerConnection(ipAddress);

                if (connection == null)
                {
                    result.Success = false;
                    result.Message = $"Server '{ipAddress}' not found in cache. Please connect to it first.";
                    return NotFound(result);
                }

                // Get credentials and validate connection
                var (username, password) = InsiteServerCache.GetCredentials(ipAddress);
                
                bool isValid = _insiteUtil.ValidateConnection(ipAddress, username, password);

                if (!isValid)
                {
                    result.Success = false;
                    result.Message = $"Failed to connect to server '{ipAddress}'. Please check if server is available.";
                    return BadRequest(result);
                }

                // Update last used
                InsiteServerCache.AddNewServer(ipAddress, username, password);

                var dto = new ServerConnectionDto
                {
                    IpAddress = connection.IpAddress,
                    Username = connection.Username,
                    DisplayName = connection.DisplayName,
                    IsLocal = connection.IsLocal,
                    LastUsed = DateTime.Now
                };

                result.Data = dto;
                result.Success = true;
                result.Message = $"Successfully selected server '{ipAddress}'";

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = $"Error selecting server: {ex.Message}";
                return BadRequest(result);
            }
        }

      
        [HttpDelete(QueryInsiteRouteConstants.RemoveServerRoute)]
       
        public IActionResult RemoveServer(string ipAddress)
        {
            ResultObject<bool> result = new ResultObject<bool>();

            try
            {
                if (string.IsNullOrWhiteSpace(ipAddress))
                {
                    result.Success = false;
                    result.Message = "IP address is required";
                    return BadRequest(result);
                }

                bool removed = InsiteServerCache.RemoveServer(ipAddress);

                result.Data = removed;
                result.Success = removed;
                result.Message = removed 
                    ? $"Server '{ipAddress}' removed from cache" 
                    : $"Server '{ipAddress}' not found in cache";

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = $"Error removing server: {ex.Message}";
                return Ok(result);
            }
        }

        [HttpPost(QueryInsiteRouteConstants.BrowseServerWithDomainRoute)]
        public IActionResult BrowseServerWithDomain()
        {
            ResultObject<ServerBrowseResult> result = new ResultObject<ServerBrowseResult>();

            try
            {
                // Call the browse method which opens dialogs
                var browseResult = _insiteUtil.BrowseInsiteServerWithDomain();

                if (browseResult == null || browseResult.Cancelled)
                {
                    result.Success = false;
                    result.Message = "Server browse was cancelled or no server selected";
                    result.Data = browseResult;
                    return Ok(result);
                }

                // Validate the connection
                bool isValid = _insiteUtil.ValidateServerConnection(browseResult.ServerAddress);

                if (!isValid)
                {
                    result.Success = false;
                    result.Message = $"Failed to connect to server '{browseResult.ServerAddress}'";
                    result.Data = browseResult;
                    return Ok(result);
                }

                // Add to server cache with domain name
                InsiteServerCache.AddNewServer(
                    browseResult.ServerAddress, 
                    "", 
                    "", 
                    browseResult.DomainName);

                // Also update domain mapping cache
                InsiteDomainCache.AddOrUpdateMapping(
                    browseResult.ServerAddress, 
                    browseResult.DomainName);

                result.Success = true;
                result.Data = browseResult;
                result.Message = $"Successfully connected to server '{browseResult.ServerAddress}' in domain '{browseResult.DomainName}'";

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = $"Error browsing for server: {ex.Message}";
                result.Data = new ServerBrowseResult { Cancelled = true };
                return BadRequest(result);
            }
        }
    }
}
