using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using Serilog;
using Sperry.Survey.QC.Common.Constants;
using Sperry.Survey.QC.Common.Interfaces;
using Sperry.Survey.QC.Common.Models;
using System;

namespace Sperry.Survey.QC.Server.Controllers
{
    [Route(SurveyQCConstants.WellsControllerRoute)]
    [ApiController]
    public class WellsController : ControllerBase
    {
        private readonly ISurveyQCStateManager _surveyQCStateManager;
        public WellsController(ISurveyQCStateManager surveyQCStateManager)
        {
            _surveyQCStateManager = surveyQCStateManager;
        }

        [HttpGet]
        [Route(SurveyQCConstants.GetMonitoredWellboresRoute)]
        public IActionResult GetMonitoredWellbores()
        {
            try
            {
                return Ok(_surveyQCStateManager.GetWellboreStates());
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"An error occurred while retrieving monitored wellbores. Exception: {ex.Message}");
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route(SurveyQCConstants.GetWellboreStateRoute)]
        public IActionResult GetWellboreState([FromQuery] string wellboreId)
        {
            try
            {
                return Ok(_surveyQCStateManager.GetWellboreState(wellboreId));
            }
            catch (Exception ex)
            {
                Log.Error(ex, "An error occurred while retrieving the state for wellbore with ID: {WellboreId}. Exception: {Message}", wellboreId, ex.Message);
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route(SurveyQCConstants.GetWellboreSurveysRoute)]
        public IActionResult GetWellboreSurveys([FromQuery] string wellboreId)
        {
            try
            {
                WellboreSurveyResponsePayload wellboreSurveyResponsePayload = new WellboreSurveyResponsePayload();
                wellboreSurveyResponsePayload.WellboreState = _surveyQCStateManager.GetWellboreState(wellboreId);
                wellboreSurveyResponsePayload.WellboreSurveys = _surveyQCStateManager.GetWellboreSurveys(wellboreId);
                return Ok(wellboreSurveyResponsePayload);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "An error occurred while retrieving surveys for wellbore with ID: {WellboreId}. Exception: {Message}", wellboreId, ex.Message);
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route(SurveyQCConstants.UpdateWellboreSurveyStatusRoute)]
        public IActionResult UpdateWellboreSurveyStatus([FromBody] List<WellboreSurveyStatusUpdate> wellboreSurveyStatusUpdates)
        {
            try
            {
                return Ok(_surveyQCStateManager.UpdateWellboreSurveyStatus(wellboreSurveyStatusUpdates));
            }
            catch (Exception ex)
            {
                Log.Error(ex, "An error occurred while updating the survey status for wellbore. Update details: {@WellboreSurveyStatusUpdate}. Exception: {Message}", wellboreSurveyStatusUpdates, ex.Message);
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route(SurveyQCConstants.GetSystemSummaryInformationRoute)]
        public IActionResult GetSystemSummaryInformation()
        {
            try
            {
                return Ok(_surveyQCStateManager.GetSurveyStatusSummary());
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"An error occurred while retrieving system summary information. Exception: {ex.Message}");
                return BadRequest(ex.Message);
            }
        }
    }
}
