using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using Serilog;
using Sperry.Survey.QC.Common.Constants;
using Sperry.Survey.QC.Common.Interfaces;
using Sperry.Survey.QC.Common.Models;
using Sperry.Survey.QC.Common.Models.Mails;

namespace Sperry.Survey.QC.Server.Controllers
{
    [Route(SurveyQCConstants.ProcessManagerControllerRoute)]
    [ApiController]
    public class ProcessManagerController : ControllerBase
    {
        private readonly ISurveyQCProcessor _surveyQCProcessor;
        private readonly ISurveyQCStateManager _surveyQCStateManager;

        public ProcessManagerController(ISurveyQCProcessor surveyQCProcessor, ISurveyQCStateManager surveyQCStateManager)
        {
            _surveyQCProcessor = surveyQCProcessor;
            _surveyQCStateManager = surveyQCStateManager;
        }

        [HttpPost]
        [Route(SurveyQCConstants.ProcessRequestRoute)]
        public IActionResult ProcessRequest([FromBody]ProcessRequestPayload processRequestPayload)
        {
            try
            {
                return Ok(_surveyQCProcessor.ProcessRequest(processRequestPayload));
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error processing request. Exception: {Message}", ex.Message);
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route(SurveyQCConstants.GetSurveyQueueCountRoute)]
        public IActionResult GetSurveyQueueCount()
        {
            try
            {
                return Ok(_surveyQCProcessor.GetSurveyQueueCount());
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error retrieving survey queue count. Exception: {Message}", ex.Message);
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route(SurveyQCConstants.GetErrorSummaryRoute)]
        public IActionResult GetErrorSummary()
        {
            try
            {
                return Ok(_surveyQCProcessor.GetQCErrorSummary());
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error retrieving error summary. Exception: {Message}", ex.Message);
                return BadRequest(ex.Message);
            }
        }
    }
}
