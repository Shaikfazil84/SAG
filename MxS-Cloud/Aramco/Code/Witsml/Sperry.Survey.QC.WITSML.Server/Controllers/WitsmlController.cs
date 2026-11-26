using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using Sperry.Survey.QC.Common.Constants;
using Sperry.Survey.QC.Witsml.DataProvider.Interfaces;
using Sperry.Witsml.Service.Models;
using System;

namespace Sperry.Survey.QC.Witsml.Server.Controllers
{
    [Route(SurveyQCConstants.WitsmlControllerRoute)]
    [ApiController]
    public class WitsmlController : ControllerBase
    {
        private IWitsmlConnectionInfoManager _witsmlConnectionInfoManager;

        public WitsmlController(IWitsmlConnectionInfoManager witsmlConnectionInfoManager)
        {
            _witsmlConnectionInfoManager = witsmlConnectionInfoManager;
        }

        [HttpGet]
        [Route(SurveyQCConstants.GetWitsmlConnectionRoute)]
        public IActionResult GetWitsmlConnection()
        {
            try
            {
                return Ok(_witsmlConnectionInfoManager.GetWitsmlConnectionInfo());
            }
            catch (Exception ex)
            {
                Log.Error(ex, "An error occurred in GetWitsmlConnection. Exception: {Message}", ex.Message);
            }
            return BadRequest();
        }

        [HttpGet]
        [Route(SurveyQCConstants.IsActiveWitsmlConnectionValidRoute)]
        public IActionResult IsActiveWitsmlConnectionValid()
        {
            try
            {
                return Ok(_witsmlConnectionInfoManager.IsActiveWitsmlConnectionValid());
            }
            catch
            { }
            return BadRequest(false);
        }

        [HttpPost]
        [Route(SurveyQCConstants.UpdateWitsmlConnectionRoute)]
        public IActionResult UpdateWitsmlConnection([FromBody] WitsmlConnectionInfo witsmlConnectionInfo)
        {
            try
            {
                return Ok(_witsmlConnectionInfoManager.UpdateWitsmlConnectionInfo(witsmlConnectionInfo));
            }
            catch (Exception ex)
            {
                Log.Error(ex, "An error occurred in IsActiveWitsmlConnectionValid. Exception: {Message}", ex.Message);
            }
            return BadRequest();
        }

        [HttpPost]
        [Route(SurveyQCConstants.TestWitsmlConnectionRoute)]
        public IActionResult TestWitsmlConnection([FromBody] WitsmlConnectionInfo witsmlConnectionInfo)
        {
            try
            {
                return Ok(_witsmlConnectionInfoManager.TestWitsmlConnectionInfo(witsmlConnectionInfo));
            }
            catch (Exception ex)
            {
                Log.Error(ex, "An error occurred in TestWitsmlConnection while testing the Witsml connection. Exception: {Message}", ex.Message);
            }
            return BadRequest();
        }
    }
}
