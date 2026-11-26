using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Helper;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.WebApp.Common.Interfaces;

namespace Sperry.MxS.WebApp.Server.Controllers
{
    [Authorize]
    [Route(HealthRouteConstants.BaseRoute)]
    public class HealthController : ControllerBase
    {
        private IMxSWebAppHealthService _healthService;
        private readonly ILogger _logger;

        public HealthController(IMxSWebAppHealthService healthService, ILoggerFactory logFactory)
        {
            _healthService = healthService;
            _logger = logFactory.CreateLogger<HealthController>();
        }

        [HttpGet]
        [Route(HealthRouteConstants.GetHealthRoute)]
        public IActionResult GetHealth()
        {
            _logger.LogInformation("MxS WebApp Health Check has been called");
            try
            {
                return Ok(_healthService.GetHealthState(GetAccessToken(Request)));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, MethodNameHelper.GetMethodContextName());
            }
            return BadRequest();
        }
    }
}
