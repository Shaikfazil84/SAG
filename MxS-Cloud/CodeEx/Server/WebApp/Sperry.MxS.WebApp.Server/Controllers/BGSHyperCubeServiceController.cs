using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.WebApp.Common.Interfaces;

namespace Sperry.MxS.WebApp.Server.Controllers
{
    [Authorize]
    [Route(BGSHyperCubeServiceRouteConstants.BaseRoute)]
    public class BGSHyperCubeServiceController : ControllerBase
    {
        private readonly ILogger _logger;
        private readonly IMxSBGSHyperCubeService _bgsHyperCubeService;
        public BGSHyperCubeServiceController(ILoggerFactory loggerFactory, IMxSBGSHyperCubeService bgsHyperCubeService)
        {
            _logger = loggerFactory.CreateLogger<BGSHyperCubeServiceController>();
            _bgsHyperCubeService = bgsHyperCubeService;
        }

        [HttpGet]
        [Route(BGSHyperCubeServiceRouteConstants.GetHyperCubeWebSites)]
        public IActionResult GetHypercubeWebSites(bool showActiveOnly)
        {
            ResultObject<List<HypercubeWebsiteInfo>> result;
            try
            {
                result = _bgsHyperCubeService.GetHypercubeWebSites(GetAccessToken(Request),showActiveOnly);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<HypercubeWebsiteInfo>>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting GetHypercubeWebSites");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(BGSHyperCubeServiceRouteConstants.AddHyperCubeWebSite)]
        public IActionResult AddHypercubeWebSite([FromBody] HypercubeWebsiteInfo hypercubeWebsite)
        {
            ResultObject result;
            try
            {
                result = _bgsHyperCubeService.AddHypercubeWebSite(GetAccessToken(Request), hypercubeWebsite);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting AddHypercubeWebSite");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(BGSHyperCubeServiceRouteConstants.GetHyperCubePoints)]
        public IActionResult GetHyperCubeDataForSurveys(string hyperCubeId, [FromBody] IEnumerable<BGSDataPoint> surveys)
        {
            ResultObject<List<ResultObject<BGSDataPoint>>> result;
            try
            {
                result = _bgsHyperCubeService.GetBgsDataForSurveys(GetAccessToken(Request), hyperCubeId, surveys);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<ResultObject<BGSDataPoint>>>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting GetHyperCubeDataForSurveys");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(BGSHyperCubeServiceRouteConstants.GetHyperCubePoint)]
        public IActionResult GetHyperCubePoint(string hyperCubeId, [FromBody] BGSDataPoint requestedBgsDataPoint)
        {
            ResultObject<BGSDataPoint> result;
            try
            {
                result = _bgsHyperCubeService.GetHyperCubePoint(GetAccessToken(Request), hyperCubeId, requestedBgsDataPoint);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<BGSDataPoint>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting GetHyperCubePoint");
            }
            return BadRequest(result);
        }

        [HttpDelete]
        [Route(BGSHyperCubeServiceRouteConstants.DeleteHyperCubeWebSite)]
        public IActionResult DeleteHypercubeWebSite(Guid hyperCubeId)
        {
            ResultObject result;
            try
            {
                result = _bgsHyperCubeService.DeleteHypercubeWebSite(GetAccessToken(Request), hyperCubeId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting DeleteHypercubeWebSite");
            }
            return BadRequest(result);
        }
    }
}

