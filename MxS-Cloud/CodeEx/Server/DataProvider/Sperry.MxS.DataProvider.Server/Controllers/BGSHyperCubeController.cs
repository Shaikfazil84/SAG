using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models;
using Microsoft.AspNetCore.Authorization;

namespace Sperry.MxS.DataProvider.Server.Controllers
{
    //[Authorize]
    [Route(DataProviderRouteConstants.BaseUrl)]
    public class BGSHyperCubeController : Controller
    {
        private readonly ILogger _logger;
        private readonly IMxSBgsHyperCubeService _BgsHyperCubeService;

        public BGSHyperCubeController(ILoggerFactory loggerFactory, IMxSBgsHyperCubeService BgsHyperCubeService)
        {
            _logger = loggerFactory.CreateLogger<BGSHyperCubeController>();
            _BgsHyperCubeService = BgsHyperCubeService;
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.GetHypercubeWebSites)]
        public IActionResult GetHypercubeWebSites(bool Active)
        {
            ResultObject<List<HypercubeWebsiteInfo>> result = new ResultObject<List<HypercubeWebsiteInfo>>();
            try
            {
                result = _BgsHyperCubeService.GetHypercubeWebSites(Active);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<HypercubeWebsiteInfo>>();
                string errorMsg = "Error on getting GetHypercubeWebSites";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.AddHypercubeWebSite)]
        public IActionResult AddHypercubeWebSite([FromBody]HypercubeWebsiteInfo hypercubeWebsite)
        {
            ResultObject result = new ResultObject();
            try
            {
                result = _BgsHyperCubeService.AddHypercubeWebSite(hypercubeWebsite);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                string errorMsg = $"Error on adding a HypercubeWebsite   {hypercubeWebsite.HypercubeSiteName}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.DeleteHypercubeWebSite)]
        public IActionResult DeleteHypercubeWebSite(Guid hyperCubeId)
        {
            ResultObject result = new ResultObject();
            try
            {
                result = _BgsHyperCubeService.DeleteHypercubeWebSite(hyperCubeId);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                string errorMsg = $"Error deleting GetHypercubeWebSites";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }
    }
}
