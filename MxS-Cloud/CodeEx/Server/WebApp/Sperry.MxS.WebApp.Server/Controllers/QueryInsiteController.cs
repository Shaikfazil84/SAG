using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Constants.Routes.QueryInsite;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.WebApp.Common.Interfaces;
using Sperry.MxS.WebApp.Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Sperry.MxS.WebApp.Server.Controllers
{
    /// <summary>
    /// Controller for QueryInsite operations
    /// Calls QueryInsite microservice at port 5001
    /// </summary>
    [Authorize]
    [Route(AdminRouteConstants.BaseRoute)]
    public class QueryInsiteController : ControllerBase
    {
        private readonly ILogger _logger;
        private readonly IMxSQueryInsiteService _queryInsiteService;

        public QueryInsiteController(ILoggerFactory loggerFactory, IMxSQueryInsiteService queryInsiteService)
        {
            _logger = loggerFactory.CreateLogger<QueryInsiteController>();
            _queryInsiteService = queryInsiteService;
            _logger.LogInformation("QueryInsiteController initialized successfully");
        }

        /// <summary>
        /// Test endpoint to verify controller is loaded
        /// GET /api/queryinsite/ping
        /// </summary>
        

        /// <summary>
        /// Gets list of wells from INSITE server
        /// GET /api/queryinsite/welllist?ipAddress=-LOCAL-
        /// </summary>
        [HttpGet(QueryInsiteRouteConstants.WellListRoute)]
       
        public IActionResult GetWellList([FromQuery] string ipAddress = null)
        {
            _logger.LogInformation($"GetWellList called with ipAddress: {ipAddress ?? "null"}");
            
            ResultObject<List<string>> result;
            try
            {
                string accessToken = GetAccessToken(Request);
                _logger.LogInformation($"Access token extracted: {(string.IsNullOrEmpty(accessToken) ? "EMPTY" : "Present")}");
                
                result = _queryInsiteService.GetWellList(accessToken, ipAddress);
                
                if (result.Success)
                {
                    _logger.LogInformation($"GetWellList succeeded with {result.Data?.Count ?? 0} wells");
                    return Ok(result);
                }
                else
                {
                    _logger.LogWarning($"GetWellList failed: {result.Message}");
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<string>>();
                result.AddMessageWithException("Error getting well list", ex);
                _logger.LogCritical(0, ex, "Error in GetWellList");
            }
            return BadRequest(result);
        }

        /// <summary>
        /// Gets complete surveys for a specific run from INSITE server
        /// GET /api/queryinsite/GetSurveys?ipAddress=-LOCAL-&wellId=Realtime2&runNumber=0100&record=Survey&description=Realtime
        /// </summary>
        [HttpGet(QueryInsiteRouteConstants.GetSurveysRoute)]
       
        public IActionResult GetCompleteSurveys(
            [FromQuery] string ipAddress,
            [FromQuery] string wellId, 
            [FromQuery] string runNumber, 
            [FromQuery] string record = "Survey",
            [FromQuery] string description = "Realtime")
        {
            _logger.LogInformation($"GetCompleteSurveys called with wellId: {wellId}, runNumber: {runNumber}");
            
            ResultObject<byte[]> result;
            try
            {
                string accessToken = GetAccessToken(Request);
                
                result = _queryInsiteService.GetCompleteSurveys(accessToken, ipAddress, wellId, runNumber, record, description);
                
                if (result.Success)
                {
                    _logger.LogInformation($"GetCompleteSurveys succeeded");
                    return Ok(result);
                }
                else
                {
                    _logger.LogWarning($"GetCompleteSurveys failed: {result.Message}");
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<byte[]>();
                result.AddMessageWithException($"Error getting surveys for run {runNumber}", ex);
                
            }
            return BadRequest(result);
        }

        /// <summary>
        /// Gets survey hierarchy for a specific well from INSITE server
        /// GET /api/queryinsite/survey-hierarchy?wellId=Realtime2&ipAddress=-LOCAL-
        /// </summary>
        [HttpGet(QueryInsiteRouteConstants.SurveyHierarchyRoute)]
        
        public IActionResult GetSurveyHierarchy(
            [FromQuery] string wellId,
            [FromQuery] string ipAddress = null)
        {
           
            ResultObject<List<InsiteHierarchy>> result;
            try
            {
                string accessToken = GetAccessToken(Request);

                result = _queryInsiteService.GetSurveyHierarchy(accessToken, wellId, ipAddress);

                if (result.Success)
                {
                    int hierarchyCount = result.Data?.Count ?? 0;
                  
                    return Ok(result);
                }
                else
                {
                    
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<InsiteHierarchy>>();
                result.AddMessageWithException($"Error getting survey hierarchy for well {wellId}", ex);
               
            }
            return BadRequest(result);
        }

        
        [HttpGet(QueryInsiteRouteConstants.WellSummaryRoute)]
   
        public IActionResult GetWellSummary([FromQuery] string wellName, [FromQuery] string ipAddress = null)
        {
            ResultObject<Well> result;
            try
            {
                result = _queryInsiteService.GetWellSummary(GetAccessToken(Request), wellName, ipAddress);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<Well>();
                result.AddMessageWithException($"Error getting well summary for {wellName}", ex);
               
            }
            return BadRequest(result);
        }

      
        [HttpGet(QueryInsiteRouteConstants.RunsRoute)]
   
        public IActionResult GetRuns([FromQuery] string wellId, [FromQuery] string ipAddress = null)
        {
            ResultObject<List<Run>> result;
            try
            {
                result = _queryInsiteService.GetRuns(GetAccessToken(Request), wellId, ipAddress);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<Run>>();
                result.AddMessageWithException($"Error getting runs for well {wellId}", ex);
              
            }
            return BadRequest(result);
        }

        
        [HttpGet(QueryInsiteRouteConstants.GetRunByNumber)]
     
        public IActionResult GetRun(string runNumber, [FromQuery] string wellId, [FromQuery] string toolType = null, [FromQuery] string ipAddress = null)
        {
            ResultObject<Run> result;
            try
            {
                result = _queryInsiteService.GetRun(GetAccessToken(Request), wellId, runNumber, toolType, ipAddress);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<Run>();
                result.AddMessageWithException($"Error getting run {runNumber}", ex);
              
            }
            return BadRequest(result);
        }

       
        [HttpGet(QueryInsiteRouteConstants.RunsTimeRangeRoute)]
     
        public IActionResult GetRunTimeRange([FromQuery] string wellId, [FromQuery] string runNumber, [FromQuery] string ipAddress = null)
        {
            ResultObject<object> result;
            try
            {
                result = _queryInsiteService.GetRunTimeRange(GetAccessToken(Request), wellId, runNumber, ipAddress);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<object>();
                result.AddMessageWithException($"Error getting time range for run {runNumber}", ex);
              
            }
            return BadRequest(result);
        }

        [HttpGet(QueryInsiteRouteConstants.ValidateRoute)]
     
        public IActionResult ValidateConnection([FromQuery] string ipAddress)
        {
            ResultObject<bool> result;
            try
            {
                result = _queryInsiteService.ValidateConnection(GetAccessToken(Request), ipAddress);
                return Ok(result);
            }
            catch (Exception ex)
            {
                result = new ResultObject<bool>();
                result.AddMessageWithException($"Error validating connection to {ipAddress}", ex);
              
                return Ok(result);
            }
        }

      
        [HttpGet(QueryInsiteRouteConstants.DefaultServerRoute)]
    
        public IActionResult GetDefaultServer()
        {
            ResultObject<string> result;
            try
            {
                result = _queryInsiteService.GetDefaultServer(GetAccessToken(Request));
                return Ok(result);
            }
            catch (Exception ex)
            {
                result = new ResultObject<string>();
                result.AddMessageWithException("Error getting default server", ex);
              
                return Ok(result);
            }
        }

       
        [HttpGet(QueryInsiteRouteConstants.ServerHistoryRoute)]
      
        public IActionResult GetServerHistory()
        {
            ResultObject<IList<string>> result;
            try
            {
                result = _queryInsiteService.GetServerHistory(GetAccessToken(Request));
                return Ok(result);
            }
            catch (Exception ex)
            {
                result = new ResultObject<IList<string>>();
                result.AddMessageWithException("Error getting server history", ex);
              
                return Ok(result);
            }
        }

     
        [HttpPost(QueryInsiteRouteConstants.ServerHistoryRoute)]
      
        public IActionResult AddServerToHistory([FromBody] string ipAddress)
        {
            ResultObject<string> result;
            try
            {
                result = _queryInsiteService.AddServerToHistory(GetAccessToken(Request), ipAddress);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<string>();
                result.AddMessageWithException($"Error adding server {ipAddress} to history", ex);
               
            }
            return BadRequest(result);
        }

        /// <summary>
        /// Gets the current ADI server being used
        /// GET /api/queryinsite/current-server
        /// </summary>
        [HttpGet(QueryInsiteRouteConstants.CurrentServerRoute)]    
     
        public IActionResult GetCurrentServer()
        {
            ResultObject<string> result;
            try
            {
                result = _queryInsiteService.GetCurrentServer(GetAccessToken(Request));
                return Ok(result);
            }
            catch (Exception ex)
            {
                result = new ResultObject<string>();
                result.AddMessageWithException("Error getting current server", ex);
              
                return Ok(result);
            }
        }
        
        /// <summary>
        /// Connect to INSITE server with credentials
        /// POST /api/queryinsite/servers/connect
        /// </summary>
        [HttpPost(QueryInsiteRouteConstants.ConnectServerRoute)]
        public IActionResult ConnectToServer([FromBody] ConnectServerRequest request)
        {
            ResultObject<object> result;
            try
            {
                if (string.IsNullOrWhiteSpace(request?.IpAddress))
                {
                    result = new ResultObject<object>();
                    result.Success = false;
                    result.Message = "IP address is required";
                    return BadRequest(result);
                }

                _logger.LogInformation($"ConnectToServer called with IP: {request.IpAddress}");

                result = _queryInsiteService.ConnectToServer(
                    GetAccessToken(Request), 
                    request.IpAddress, 
                    request.Username ?? "", 
                    request.Password ?? "");
                    
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<object>();
                result.AddMessageWithException($"Error connecting to server {request?.IpAddress}", ex);
                _logger.LogError(ex, "Error connecting to server");
            }
            return BadRequest(result);
        }
        
        /// <summary>
        /// Get list of all cached server connections
        /// GET /api/queryinsite/servers/list
        /// </summary>
        [HttpGet(QueryInsiteRouteConstants.ServerListRoute)]
        public IActionResult GetServerList()
        {
            ResultObject<object> result;
            try
            {
                result = _queryInsiteService.GetServerList(GetAccessToken(Request));
                return Ok(result);
            }
            catch (Exception ex)
            {
                result = new ResultObject<object>();
                result.AddMessageWithException("Error retrieving server list", ex);
                return Ok(result);
            }
        }
        
        /// <summary>
        /// Select a server from cache
        /// POST /api/queryinsite/servers/select
        /// </summary>
        [HttpPost(QueryInsiteRouteConstants.SelectServerRoute)]
        public IActionResult SelectServer([FromBody] SelectServerRequest request)
        {
            ResultObject<object> result;
            try
            {
                if (string.IsNullOrWhiteSpace(request?.IpAddress))
                {
                    result = new ResultObject<object>();
                    result.Success = false;
                    result.Message = "IP address is required";
                    return BadRequest(result);
                }

                _logger.LogInformation($"SelectServer called with IP: {request.IpAddress}");

                result = _queryInsiteService.SelectServer(GetAccessToken(Request), request.IpAddress);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<object>();
                result.AddMessageWithException($"Error selecting server {request?.IpAddress}", ex);
                _logger.LogError(ex, "Error selecting server");
            }
            return BadRequest(result);
        }
        
        /// <summary>
        /// Remove server from cache
        /// DELETE /api/queryinsite/servers/{ipAddress}
        /// </summary>
        [HttpDelete(QueryInsiteRouteConstants.RemoveServerRoute)]
        public IActionResult RemoveServer(string ipAddress)
        {
            ResultObject<bool> result;
            try
            {
                result = _queryInsiteService.RemoveServer(GetAccessToken(Request), ipAddress);
                return Ok(result);
            }
            catch (Exception ex)
            {
                result = new ResultObject<bool>();
                result.AddMessageWithException($"Error removing server {ipAddress}", ex);
                return Ok(result);
            }
        }

        [HttpPost(QueryInsiteRouteConstants.BrowseServerWithDomainRoute)]
        public IActionResult BrowseServerWithDomain()
        {
            string accessToken = GetAccessToken(Request);
            var result = _queryInsiteService.BrowseServerWithDomain(accessToken);
            return Ok(result);
        }
    }
}
