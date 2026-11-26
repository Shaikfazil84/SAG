using AutoMapper.Configuration.Annotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Helper;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;

namespace Sperry.MxS.DataProvider.Server.Controllers
{
    [Route(DataProviderRouteConstants.BaseUrl)]
    public class HealthController : Controller
    {
        private IMxSHealthService _healthService;
        private readonly ILogger _logger;

        public HealthController(IMxSHealthService healthService, ILoggerFactory loggerFactory)
        {
            _healthService = healthService;
            _logger = loggerFactory.CreateLogger<HealthController>();
        }

        [HttpGet]
        [Route(HealthRouteConstants.GetHealthRoute)]
        public IActionResult GetHealth()
        {
            _logger.LogCritical("MxS Data Provider Health Check has been called");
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
