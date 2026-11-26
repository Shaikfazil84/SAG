using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Sperry.MxS.CoordSys.Common.Constants.Routes;
using Sperry.MxS.CoordSys.Common.Interfaces;
using Sperry.MxS.CoordSys.Common.Models;
using Sperry.MxS.CoordSys.Common.Models.Results;
using Sperry.MxS.CoordSys.Infrastructure.Helper;
using System;

namespace Sperry.MxS.CoordSys.Server.Controllers
{
    [Route("api/v1/")]
    [ApiController]
    public class HealthController : ControllerBase
    {
         private IMxSHealthService _healthService;
        private readonly ILogger _logger;

        public HealthController(IMxSHealthService healthService, ILoggerFactory loggerFactory)
        {
            _healthService = healthService;
            _logger = loggerFactory.CreateLogger<HealthController>();
        }

        [HttpGet]
        public string Default()
        {
            return "You have reached the MxSSurvey CoordSys - Health Server !";
        }

        [HttpGet]
        [Route(HealthRouteConstants.GetHealthRoute)]
        public IActionResult GetHealth()
        {
            _logger.LogInformation("MxS CoordSys Health Check has been called");
            ResultObject<HealthState> result = new ResultObject<HealthState>();
            try
            {
                result.Data = _healthService.GetHealthState();
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, MethodNameHelper.GetMethodContextName());
            }
            return BadRequest(result);
        }

    }
}
