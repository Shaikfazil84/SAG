using MaxSurvey.Agent.Common.Constants.Routes;
using MaxSurvey.Agent.Common.Helpers;
using MaxSurvey.Agent.Common.Interfaces;
using MaxSurvey.Agent.Common.Models.Ifs;
using MaxSurvey.Agent.Common.Models.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Serilog;
using System;
using System.Collections.Generic;

namespace Sperry.MxS.Agent.Server.Controllers
{
    [ApiController]
    [Route(MxSWebAppEndPointConstants.BaseUrl)]
    public class IfsController : ControllerBase
    {
        private readonly IIfsService _ifsService;
        private readonly ILogger<IfsController> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public IfsController(
            ILoggerFactory loggerFactory,
            IIfsService ifsService,
            IHttpContextAccessor httpContextAccessor)
        {
            _logger = loggerFactory.CreateLogger<IfsController>();
            _ifsService = ifsService;
            _httpContextAccessor = httpContextAccessor;
        }

        [HttpGet]
        [Route(nameof(GetRecordNames))]
        public IActionResult GetRecordNames([FromQuery] string well, [FromQuery] string run)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(well) || string.IsNullOrWhiteSpace(run))
                {
                    return BadRequest("Well and Run are required");
                }

                ResultObject<List<string>> result = _ifsService.GetRecordNames(well, run);
                if (result.Success)
                {
                    return Ok(result);
                }
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to get record names from InSite");
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route(nameof(GetIfsRecords))]
        public IActionResult GetIfsRecords([FromQuery] string well, [FromQuery] string run)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(well) || string.IsNullOrWhiteSpace(run))
                {
                    return BadRequest("Well and Run are required");
                }

                ResultObject<List<IfsRecordInfo>> result = _ifsService.GetAvailableIfsRecords(well, run);
                if (result.Success)
                {
                    return Ok(result);
                }
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to get IFS records from InSite");
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route(nameof(GetDescriptions))]
        public IActionResult GetDescriptions([FromQuery] string well, [FromQuery] string run, [FromQuery] string recordName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(well) || string.IsNullOrWhiteSpace(run))
                {
                    return BadRequest("Well and Run are required");
                }
                if (string.IsNullOrWhiteSpace(recordName))
                {
                    return BadRequest("Record name is required");
                }

                ResultObject<List<string>> result = new ResultObject<List<string>>();
                List<string> descriptions = _ifsService.GetDescriptionsForRecord(well, run, recordName);
                result.Data = descriptions;
                result.Success = true;
                return Ok(result);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to get descriptions from InSite");
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route(nameof(GetVariableNames))]
        public IActionResult GetVariableNames([FromQuery] string well, [FromQuery] string run, [FromQuery] string recordName, [FromQuery] string description)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(well) || string.IsNullOrWhiteSpace(run))
                {
                    return BadRequest("Well and Run are required");
                }
                if (string.IsNullOrWhiteSpace(recordName))
                {
                    return BadRequest("Record name is required");
                }
                if (string.IsNullOrWhiteSpace(description))
                {
                    return BadRequest("Description is required");
                }

                ResultObject<List<string>> result = _ifsService.GetVariableNames(well, run, recordName, description);
                if (result.Success)
                {
                    return Ok(result);
                }
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to get variable names from InSite");
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route(nameof(GetIfsData))]
        public IActionResult GetIfsData([FromQuery] string well, [FromQuery] string run, [FromQuery] string recordName, [FromQuery] string description)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(well) || string.IsNullOrWhiteSpace(run))
                {
                    return BadRequest("Well and Run are required");
                }
                if (string.IsNullOrWhiteSpace(recordName))
                {
                    return BadRequest("Record name is required");
                }
                if (string.IsNullOrWhiteSpace(description))
                {
                    return BadRequest("Description is required");
                }

                ResultObject<IfsProcessRequest> result = _ifsService.GetIfsDataFromInsite(well, run, recordName, description);
                if (result.Success)
                {
                    return Ok(result);
                }
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to get IFS data from InSite");
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route(nameof(SubmitIfs))]
        public IActionResult SubmitIfs([FromQuery] string well, [FromQuery] string run, [FromQuery] string recordName, [FromQuery] string description)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(well) || string.IsNullOrWhiteSpace(run))
                {
                    return BadRequest("Well and Run are required");
                }
                if (string.IsNullOrWhiteSpace(recordName))
                {
                    return BadRequest("Record name is required");
                }
                if (string.IsNullOrWhiteSpace(description))
                {
                    return BadRequest("Description is required");
                }

                string token = RequestInfoHelper.GetToken(_httpContextAccessor.HttpContext);
                ResultObject<IfsCalculationResponse> result = _ifsService.SubmitIfsToWebApp(well, run, recordName, description, token);
                if (result.Success)
                {
                    return Ok(result);
                }
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to submit IFS data to WebApp");
                return BadRequest(ex.Message);
            }
        }
    }
}
