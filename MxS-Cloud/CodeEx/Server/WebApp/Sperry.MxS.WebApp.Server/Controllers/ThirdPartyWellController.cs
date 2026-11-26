using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Models;
using Microsoft.AspNetCore.Authorization;
using Sperry.MxS.WebApp.Common.Extensions;
using System.Security.Claims;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.WebApp.Common.Interfaces;
using Sperry.MxS.Core.Common.Results;
using Sperry.MxS.Core.Common.Models.Results;

namespace Sperry.MxS.WebApp.Server.Controllers
{
    [Authorize]
    [Route(ThirdPartyWellRouteConstants.BaseRoute)]
    public class ThirdPartyWellController : ControllerBase
    {
        private readonly ILogger _logger;
        private readonly IThirdPartyWellService _thirdPartyWellService;
        public ThirdPartyWellController(ILoggerFactory loggerFactory, IThirdPartyWellService thirdPartyWellService)
        {
            _logger = loggerFactory.CreateLogger<ThirdPartyWellController>();
            _thirdPartyWellService = thirdPartyWellService;
        }

        [HttpGet]
        [Route(ThirdPartyWellRouteConstants.GetThirdPartyWellForUser)]
        public IActionResult GetThirdPartyWell(Guid wellId)
        {
            ResultObject<ThirdPartyWell> result = new ResultObject<ThirdPartyWell>();
            try
            {
                result = _thirdPartyWellService.GetThirdPartyWell(Request.HttpContext.GetMxSUser(),GetAccessToken(Request), wellId);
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
        [Route(ThirdPartyWellRouteConstants.GetThirdPartyAllWellsForUser)]
        public IActionResult GetThirdPartyAllWells()
        {
            ResultObject<List<ThirdPartyWell>> result = new ResultObject<List<ThirdPartyWell>>();
            try
            {
                result = _thirdPartyWellService.GetThirdPartyAllWells(GetAccessToken(Request));
                if (result.Data != null)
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
        [Route(ThirdPartyWellRouteConstants.GetThirdPartyIfsResultForUser)]
        public IActionResult GetThirdPartyIfsResult(Guid wellId, Guid? runId)
        {
            ResultObject<Sperry.MxS.Core.Common.Models.Ifs.ThirdPartyIfsResult> result = new ResultObject<Sperry.MxS.Core.Common.Models.Ifs.ThirdPartyIfsResult>();
            try
            {
                result = _thirdPartyWellService.GetThirdPartyIfsResult(GetAccessToken(Request), wellId, runId);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<Sperry.MxS.Core.Common.Models.Ifs.ThirdPartyIfsResult>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting GetThirdPartyIfsResult");
            }
            return BadRequest(result);
        }
    }
}
