using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Models.Results;

namespace Sperry.MxS.ObservatoryService.Server.Controllers
{
    [Route(VersionRouteConstants.BaseRoute)]
    public class VersionController : Controller
    {
        private static Version _version = null;
        private readonly ILogger<VersionController> _logger;

        public VersionController(ILogger<VersionController> logger)
        {
            _logger = logger;
            if (_version == null)
            {
                _version = GetType().Assembly.GetName().Version;
            }
        }

        [HttpGet]
        [Route(VersionRouteConstants.GetVersion)]
        public IActionResult GetVersion()
        {
            return Ok(new ResultObject<string>() { Data = _version.ToString() });
        }
    }
}
