using Microsoft.AspNetCore.Mvc;
using Serilog;
using Sperry.Survey.QC.Common.Constants;
using Sperry.Survey.QC.Common.Interfaces;
using System;

namespace Sperry.Survey.QC.Witsml.Server.Controllers
{
    [Route(SurveyQCConstants.JobManagerControllerRoute)]
    [ApiController]
    public class JobManagerController : ControllerBase
    {
        private IJobManagerService _jobManagerService;

        public JobManagerController(IJobManagerService jobManagerService) 
        { 
            _jobManagerService = jobManagerService;
        }

        [HttpGet]
        [Route(SurveyQCConstants.StartProcessingRoute)]
        public IActionResult StartProcessing()
        {
            Log.Information("StartProcessing Called ");
            try
            {
                return Ok(_jobManagerService.StartProcessing());
            }
            catch(Exception ex)
            {
                Log.Error(ex, "An error occurred in StartProcessing. Exception: {Message}", ex.Message);

            }
            return BadRequest();
        }

        [HttpGet]
        [Route(SurveyQCConstants.StopProcessingRoute)]
        public IActionResult StopProcessing()
        {
            Log.Information("StopProcessing Called ");
            try
            {
                return Ok(_jobManagerService.StopProcessing());
            }
            catch (Exception ex)
            {
                Log.Error(ex, "An error occurred in StopProcessing. Exception: {Message}", ex.Message);

            }
            return BadRequest();
        }

        [HttpGet]
        [Route(SurveyQCConstants.IsSimulationModeRoute)]
        public IActionResult IsSimulationMode()
        {
            Log.Information("IsSimulationMode Called ");
            try
            {
                return Ok(_jobManagerService.IsSimulationMode());
            }
            catch (Exception ex)
            {
                Log.Error(ex, "An error occurred in IsSimulationMode. Exception: {Message}", ex.Message);
            }
            return BadRequest();
        }
    }
}
