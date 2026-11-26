using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using Sperry.Survey.QC.Common.Constants;
using Sperry.Survey.QC.Common.Interfaces;
using Sperry.Survey.QC.Common.Models;

namespace Sperry.Survey.QC.Server.Controllers
{
    [Route(SurveyQCConstants.MSAProcessingControllerRoute)]
    [ApiController]
    public class MSAProcessingController : ControllerBase
    {
        private readonly IWellboreConversionService _wellboreConversionService;
        public MSAProcessingController(IWellboreConversionService wellboreConversionService)
        {
            _wellboreConversionService = wellboreConversionService;
        }

        [HttpPost]
        [Route(SurveyQCConstants.ProcessWellboreForMSARoute)]
        public IActionResult ProcessWellboreForMSA([FromBody]string wellBoreId)
        {
            try
            {
                return Ok(_wellboreConversionService.SaveWellboreToMxSServer(wellBoreId));
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex);    
            }
            return BadRequest();
        }
    }
}
