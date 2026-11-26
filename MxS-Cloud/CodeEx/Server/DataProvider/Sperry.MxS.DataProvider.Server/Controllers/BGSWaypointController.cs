using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.DataProvider.Common.Interfaces;

namespace Sperry.MxS.DataProvider.Server.Controllers
{
    //[Authorize]
    [Route(DataProviderRouteConstants.BaseUrl)]
    public class BGSWaypointController : Controller
    {
        private readonly ILogger _logger;
        private readonly IMxSBGSWaypointService _bGSWaypointService;

        public BGSWaypointController(ILoggerFactory loggerFactory, IMxSBGSWaypointService bGSWaypointService)
        {
            _logger = loggerFactory.CreateLogger<BGSWaypointController>();
            _bGSWaypointService = bGSWaypointService;
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.GetBgsWaypoints)]
        public IActionResult GetBgsWaypoints([FromBody] Guid bgsWaypointSummaryId)
        {
            ResultObject<List<BGSWaypoint>> result = new ResultObject<List<BGSWaypoint>>();
            try
            {
                result = _bGSWaypointService.GetBgsWaypoints(bgsWaypointSummaryId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<BGSWaypoint>>();
                string errorMsg = $"exception getting BGSWaypoint with bgsWaypointSummaryId {bgsWaypointSummaryId}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.GetBgsWaypointsSummaries)]
        public IActionResult GetBgsWaypointsSummaries()
        {
            ResultObject<List<BGSWaypointsSummary>> result = new ResultObject<List<BGSWaypointsSummary>>();
            try
            {
                result = _bGSWaypointService.GetBgsWaypointsSummaries();
                if (result.Success)
                {
                    string serializeResult = JsonConvert.SerializeObject(result, new JsonSerializerSettings { PreserveReferencesHandling = PreserveReferencesHandling.All });
                    if (serializeResult != null)
                    {
                        return Ok(serializeResult);
                    }
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<BGSWaypointsSummary>>();
                string errorMsg = $"exception getting BGSWaypointSummaries";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.AddBgsWaypointsSummary)]
        public IActionResult AddBgsWaypointsSummary([FromBody] BGSWaypointsSummary bgsWaypointsSummary)
        {
            ResultObject<BGSWaypointsSummary> result = new ResultObject<BGSWaypointsSummary>();
            try
            {
                result = _bGSWaypointService.AddBgsWaypointsSummary(bgsWaypointsSummary);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<BGSWaypointsSummary>();
                string errorMsg = $"Error adding bgsWaypointsSummary with name {bgsWaypointsSummary.FileName}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }
    }
}
