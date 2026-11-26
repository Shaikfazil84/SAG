using MaxSurvey.Agent.Common.Interfaces;
using MaxSurvey.Agent.Common.Models.Results;
using MaxSurvey.Agent.Common.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using MaxSurvey.Agent.Infrastructure.Helpers;
using MaxSurvey.Agent.Common.Constants.Routes;

namespace Sperry.MxS.Agent.Server.Controllers
{
    [Route(MxSWebAppEndPointConstants.BaseUrl)]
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
            return "You have reached the MxSSurvey Agent - Health Server !";
        }

        [HttpGet]
        [Route(HealthRouteConstants.GetHealthRoute)]
        public IActionResult GetHealth()
        {
            _logger.LogInformation("MxS Agent Health Check has been called");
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
