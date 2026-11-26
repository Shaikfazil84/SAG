using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Sperry.SurveyCombiner.Core.Common.Constants;
using Sperry.SurveyCombiner.Core.Common.Models;
using Sperry.SurveyCombiner.WebApp.Services.Interfaces;
using Sperry.SurveyCombiner.WebApp.Services.Models;

namespace Sperry.SurveyCombiner.WebApp.Server.Controllers
{
    [ApiExplorerSettings(IgnoreApi = true)]
    [ApiController]
    public class UtilityController : ControllerBase
    {
        private readonly Version _version = null;
        private readonly ILogger _logger;
        private readonly IHealthServiceStatus _healthServiceStatus;

        public UtilityController(ILoggerFactory loggerFactory, IHealthServiceStatus healthServiceStatus)
        {
            if (_version == null)
            {
                _version = GetType().Assembly.GetName().Version;
            }

            _logger = loggerFactory.CreateLogger<UtilityController>();
            _healthServiceStatus = healthServiceStatus;

        }

        [HttpGet(RouteMapConstants.VersionControllerRoute)]
        public IActionResult GetVersion()
        {
            SurveyCombinerResult<string> result = new SurveyCombinerResult<string>();
            result.Result = _version.ToString();
            return Ok(result);
        }

        [HttpGet(RouteMapConstants.HealthControllerRoute)]
        public async Task<IActionResult> GetHealth()
        {
            SurveyCombinerResult<HealthStatus> result = await _healthServiceStatus.GetHealthStatus();
            return result.Result != null ? Ok(result) : NotFound(result);
        }

        [Route(RouteMapConstants.ErrorControllerRoute)]
        [AllowAnonymous]
        public IActionResult HandleError()
        {
            if (HttpContext != null)
            {
                IExceptionHandlerPathFeature feature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
                if (feature != null)
                {
                    _logger.LogError(feature.Error, "An error occured while handling the request.");
                    return Problem(detail: feature.Error.Message);
                }
            }
            return Problem();
        }
    }
}
