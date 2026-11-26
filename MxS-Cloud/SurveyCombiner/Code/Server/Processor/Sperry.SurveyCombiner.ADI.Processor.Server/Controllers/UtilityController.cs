using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Sperry.SurveyCombiner.ADI.Processor.Common.Interfaces;
using Sperry.SurveyCombiner.Core.Common.Constants;
using Sperry.SurveyCombiner.Core.Common.Models;
using Sperry.SurveyCombiner.Core.Common.Models.Health;

namespace Sperry.SurveyCombiner.ADI.Processor.Server.Controllers
{
    [ApiExplorerSettings(IgnoreApi = true)]
    [ApiController]
    public class UtilityController : ControllerBase
    {
        private readonly Version _version = null;
        private readonly ILogger _logger;
        private readonly IHealthService _healthService;

        public UtilityController(ILoggerFactory loggerFactory, IHealthService healthService)
        {
            if (_version == null)
            {
                _version = GetType().Assembly.GetName().Version;
            }
            _logger = loggerFactory.CreateLogger<UtilityController>();
            _healthService = healthService;
        }

        [HttpGet(RouteMapConstants.VersionControllerRoute)]
        public IActionResult Version()
        {
            SurveyCombinerResult<string> result = new SurveyCombinerResult<string>();
            result.Result = _version.ToString();
            return Ok(result);
        }

        [HttpGet(RouteMapConstants.HealthControllerRoute)]
        public async Task<IActionResult> GetHealth()
        {
            SurveyCombinerResult<List<HealthState>> result = await _healthService.GetHealthState();
            return result.Result != null ? Ok(result) : BadRequest(result);
        }

        [Route(RouteMapConstants.ErrorControllerRoute)]
        [AllowAnonymous]
        public IActionResult HandleError()
        {
            ProblemDetails problemDetails = new ProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.6.1",
                Title = "An error occurred while processing your request.",
            };
            if (HttpContext != null)
            {
                IExceptionHandlerPathFeature feature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
                if (feature != null)
                {
                    _logger.LogError(feature.Error, "An error occured while handling the request.");
                    problemDetails.Detail = feature.Error.Message;
                }
            }
            return StatusCode(500, problemDetails);
        }
    }
}
