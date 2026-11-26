using Halliburton.INSITE.ClassAdi;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.WebApp.Common.Interfaces;
using Sperry.MxS.WebApp.Common.Models;

namespace Sperry.MxS.WebApp.Server.Controllers
{
    [Authorize]
    [Route(HealthRouteConstants.BaseRoute)]
    public class InsiteQueryController : ControllerBase
    {
        private readonly ILogger _logger;
        private  readonly IMXSInsiteQueryService _insiteQueryService;

        public InsiteQueryController(IMXSInsiteQueryService mXSInsiteQueryService, ILoggerFactory loggerFactory)
        {
            _insiteQueryService = mXSInsiteQueryService;
            _logger =  loggerFactory.CreateLogger<InsiteQueryController>();
        }

        [HttpGet]
        [Route(nameof(GetWellListFromInsite))]
        public IActionResult GetWellListFromInsite()
        {
            ResultObject<IEnumerable<string>> result = new ResultObject<IEnumerable<string>>();
            try
            {
                result = _insiteQueryService.QueryADI();
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"Error while getting the welllist from Insite {ex.Message}");
                result.AddError(ex.Message);
            }
            return BadRequest(result);
        }

    }
}
