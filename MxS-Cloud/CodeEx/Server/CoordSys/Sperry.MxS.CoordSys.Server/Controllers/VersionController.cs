using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Sperry.MxS.CoordSys.Common.Constants.Routes;
using Sperry.MxS.CoordSys.Common.Models.Results;
using System;

namespace Sperry.MxS.CoordSys.Server.Controllers
{
    [Route(VersionRouteConstants.BaseUrl)]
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
