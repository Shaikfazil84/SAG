using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.DataProvider.Common.Extensions;
using Sperry.MxS.DataProvider.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Ifs;
using Sperry.MxS.Core.Common.Models.Results;

namespace Sperry.MxS.DataProvider.Server.Controllers
{
    //[Authorize]
    [Route(DataProviderRouteConstants.BaseUrl)]
    public class ThirdPartyWellController : Controller
    {
        private readonly ILogger _logger;
        private readonly IMxSWellService _mxsWellService;

        public ThirdPartyWellController(ILoggerFactory loggerFactory, IMxSWellService mxsWellService)
        {
            _logger = loggerFactory.CreateLogger<ThirdPartyWellController>();
            _mxsWellService = mxsWellService;
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.GetThirdPartyWell)]
        public IActionResult GetThirdPartyWell(Guid wellId)
        {
            ResultObject<ThirdPartyWell> result = new ResultObject<ThirdPartyWell>();
            try
            {
                result = _mxsWellService.GetThirdPartyWell(Request.HttpContext.GetMxSUser(), wellId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<ThirdPartyWell>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting GetThirdPartyWell");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.GetThirdPartyAllWells)]
        public IActionResult GetThirdPartyAllWells()
        {
            ResultObject<List<ThirdPartyWell>> result = new ResultObject<List<ThirdPartyWell>>();
            try
            {
                result = _mxsWellService.GetThirdPartyAllWells(Request.HttpContext.GetMxSUser());
                if (result.Data != null && result.Data.Count > 0)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<ThirdPartyWell>>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting GetThirdPartyWells");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.GetThirdPartyIfsResult)]
        public IActionResult GetThirdPartyIfsResult(Guid wellId, Guid? runId)
        {
            ResultObject<ThirdPartyIfsResult> result = new ResultObject<ThirdPartyIfsResult>();
            try
            {
                result = _mxsWellService.GetThirdPartyIfsResult(Request.HttpContext.GetMxSUser(), wellId, runId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<ThirdPartyIfsResult>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting GetThirdPartyIfsResult");
            }
            return BadRequest(result);
        }
    }
}
