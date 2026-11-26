using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Sperry.Survey.QC.Common.Constants;
using Sperry.Survey.QC.Common.Interfaces;
using Sperry.Survey.QC.Common.Models;

namespace Sperry.Survey.QC.Server.Controllers
{
    [Route(SurveyQCConstants.HealthControllerRoute)]
    [ApiController]
    public class HealthController : ControllerBase
    {
        private ISurveyQCHealthService _healthService;
        private readonly ILogger<HealthController> _logger;

        public HealthController(ISurveyQCHealthService healthService, ILogger<HealthController> logger)
        {
            _healthService = healthService;
            _logger = logger;
        }

        [HttpGet]
        public string Default()
        {
            return "You have reached the Survey QC Server - Health Server#";
        }

        [HttpGet]
        [Route(SurveyQCConstants.GetHealthRoute)]
        public async Task<IActionResult> GetHealth()
        {
            try
            {
                var result = await _healthService.GetHealthState();
                if (result != null && result.Result.Any())
                {
                    return Ok(result);
                }
                else
                {
                    return NotFound(result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,$"{ex.Message}");
            }
            return BadRequest();
        }
    }
}
