using MaxSurvey.Agent.Common.Constants.Routes;
using MaxSurvey.Agent.Common.Models.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading;

namespace Sperry.MxS.Agent.Server.Controllers
{
    [Route(VersionRouteConstants.BaseUrl)]
    [ApiController]
    public class VersionController : ControllerBase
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
        public string Default()
        {
            return "You have reached the Version Controller";
        }

        [HttpGet]
        [Route(nameof(GetVersion))]
        public IActionResult GetVersion()
        {
            return Ok(new ResultObject<string>() { Data = _version.ToString() });
        }

        [HttpGet]
        [Route(nameof(GetThreadPools))]
        public IActionResult GetThreadPools()
        {
            ThreadPool.GetAvailableThreads(out int workerThreads, out int completionThreads);

            var usedThreads = System.Diagnostics.Process.GetCurrentProcess().Threads.Count;

            return Ok(new List<int>() {workerThreads,completionThreads,usedThreads });
        }
    }
}
 