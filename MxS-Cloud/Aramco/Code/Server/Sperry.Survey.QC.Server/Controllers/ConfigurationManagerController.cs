using Microsoft.AspNetCore.Mvc;
using Serilog;
using Sperry.Survey.QC.Common.Constants;
using Sperry.Survey.QC.Common.Interfaces;
using Sperry.Survey.QC.Common.Models.Mails;
using Sperry.Survey.QC.Common.Models;

namespace Sperry.Survey.QC.Server.Controllers
{
    [Route(SurveyQCConstants.ConfigurationManagerControllerRoute)]
    [ApiController]
    public class ConfigurationManagerController : ControllerBase
    {
        private readonly ISurveyQCStateManager _surveyQCStateManager;

        public ConfigurationManagerController(ISurveyQCStateManager surveyQCStateManager)
        {
            _surveyQCStateManager = surveyQCStateManager;
        }

        [HttpGet]
        [Route(SurveyQCConstants.GetFACLimitsRoute)]
        public IActionResult GetFACLimits()
        {
            try
            {
                return Ok(_surveyQCStateManager.GetFACLimits());
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error retrieving FAC limits. Exception: {Message}", ex.Message);
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route(SurveyQCConstants.UpdateFACLimitsRoute)]
        public IActionResult UpdateFACLimits([FromBody] FACLimits facLimits)
        {
            try
            {
                return Ok(_surveyQCStateManager.UpdateFACLimits(facLimits));
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to update FAC limits. Exception: {Message}", ex.Message);
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route(SurveyQCConstants.GetProcessConfigurationRoute)]
        public IActionResult GetProcessConfiguration()
        {
            try
            {
                return Ok(_surveyQCStateManager.GetProcessConfiguration());
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error retrieving process configuration. Exception: {Message}", ex.Message);
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route(SurveyQCConstants.UpdateProcessConfigurationRoute)]
        public IActionResult UpdateProcessConfiguration([FromBody] ProcessConfiguration processConfiguration)
        {
            try
            {
                return Ok(_surveyQCStateManager.UpdateProcessConfiguration(processConfiguration));
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to update process configuration. Exception: {Message}", ex.Message);
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route(SurveyQCConstants.GetEmailConfigurationRoute)]
        public IActionResult GetEmailConfiguration()
        {
            try
            {
                return Ok(_surveyQCStateManager.GetEmailConfiguration());
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error retrieving email configuration. Exception: {Message}", ex.Message);
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route(SurveyQCConstants.UpdateEmailConfigurationRoute)]
        public IActionResult UpdateEmailConfiguration([FromBody] EmailConfiguration emailConfiguration)
        {
            try
            {
                return Ok(_surveyQCStateManager.UpdateEmailConfiguration(emailConfiguration));
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to update email configuration. Exception: {Message}", ex.Message);
                return BadRequest(ex.Message);
            }
        }
    }
}
