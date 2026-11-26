using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models;
using Microsoft.AspNetCore.Authorization;
using Sperry.MxS.WebApp.Common.Interfaces;
using Sperry.MxS.Core.Common.Requests;

namespace Sperry.MxS.WebApp.Server.Controllers
{
    [Authorize]
    [Route(BGSWaypointRouteConstants.BaseRoute)]
    public class BGSWaypointController : ControllerBase
    {
        private readonly ILogger _logger;
        private readonly IMxSBGSWaypointService _bgsService;

        public BGSWaypointController(ILoggerFactory loggerFactory, IMxSBGSWaypointService bgsService)
        {
            _logger = loggerFactory.CreateLogger<BGSWaypointController>();
            _bgsService = bgsService;
        }
        
        [HttpGet]
        [Route(BGSWaypointRouteConstants.GetBGSWaypoints)]
        public IActionResult GetBgsWaypoints(Guid bgssummaryid)
        {
            ResultObject<List<BGSWaypoint>> result = new ResultObject<List<BGSWaypoint>>();
            try
            {
                result = _bgsService.GetBgsWaypoints(GetAccessToken(Request), bgssummaryid);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error in GetBgsWaypoints with bgssummaryid {bgssummaryid}");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(BGSWaypointRouteConstants.GetBgsWaypointsSummaries)]
        public IActionResult GetBgsWaypointsSummaries()
        {
            ResultObject<List<BGSWaypointsSummary>> result = new ResultObject<List<BGSWaypointsSummary>>();
            try
            {
                result = _bgsService.GetBgsWaypointsSummaries(GetAccessToken(Request));
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error in GetBgsWaypointsSummaries ");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(BGSWaypointRouteConstants.AddBgsWaypointsSummary)]
        public IActionResult AddBgsWaypointsSummary([FromBody] BGSWaypointsSummary bgsWaypointsSummary)
        {
            ResultObject<BGSWaypointsSummary> result;
            try
            {
                result = _bgsService.AddBgsWaypointsSummary(GetAccessToken(Request), bgsWaypointsSummary);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<BGSWaypointsSummary>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error adding bgsWaypointsSummary with name {bgsWaypointsSummary.FileName}");

            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(BGSWaypointRouteConstants.GetWaypointsFileNamesFromWebsite)]
        public async Task<IActionResult> GetWaypointsFileNamesFromWebsite([FromBody] BgsWebsiteRequest request)
        {
            ResultObject<List<string>> result;
            Guid websiteId = request?.WebsiteId ?? Guid.Empty;

            try
            {
                result = await _bgsService.GetWaypointsFileNamesFromWebsite(GetAccessToken(Request), websiteId);
                if(result.Success) 
                {
                    return Ok(result);
                }
            }
            catch(Exception ex)
            {
                result =  new ResultObject<List<string>>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error in GetWaypointsFileNamesFromWebsite for the BGS website {websiteId}");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(BGSWaypointRouteConstants.GetWaypointsFromWebsite)]
        public async Task<IActionResult> GetWaypointsFromWebsite([FromBody] BgsWebsiteRequest request, [FromQuery]string fileName)
        {
            ResultObject<string> result;
            Guid websiteId = request?.WebsiteId ?? Guid.Empty;

            try
            {
                result = await _bgsService.GetWaypointsFromWebsite(GetAccessToken(Request), websiteId, fileName);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<string>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error in GetWaypointsFromWebsite for the BGS website {websiteId}");
            }
            return BadRequest(result);
        }
    }
}
