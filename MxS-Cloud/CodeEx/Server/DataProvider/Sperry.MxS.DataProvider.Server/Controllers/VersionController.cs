using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Models.Results;

namespace Sperry.MxS.DataProvider.Server.Controllers
{
    [Route(VersionRouteConstants.BaseUrl)]
    public class VersionController : Controller
    {
        private static Version _version = null;
        private readonly ILogger _logger;

        public VersionController(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<VersionController>();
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
