using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sperry.Survey.QC.Common.Constants;
using Sperry.Survey.QC.Common.Interfaces;
using Sperry.Survey.QC.Common.Models;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Witsml.Server.Controllers
{
    [Route(SurveyQCConstants.BaseRoute)]
    [ApiController]
    public class HealthController : ControllerBase
    {
        private readonly ISurveyQCWitsmlHealthService _surveyQCWitsmlHealthService;
        public HealthController(ISurveyQCWitsmlHealthService surveyQCWitsmlHealthService)
        {
                _surveyQCWitsmlHealthService = surveyQCWitsmlHealthService;
        }
        [HttpGet(nameof(GetHealth))]
        public async Task<IActionResult> GetHealth()
        {
            SurveyQCAPIResult<SurveyQCHelathState> result = await _surveyQCWitsmlHealthService.GetHealthState<SurveyQCAPIResult<SurveyQCHelathState>>();
            if (result.State == true)
            {
                return Ok(result);
            }
             return NotFound(result);
        }
    }
}
