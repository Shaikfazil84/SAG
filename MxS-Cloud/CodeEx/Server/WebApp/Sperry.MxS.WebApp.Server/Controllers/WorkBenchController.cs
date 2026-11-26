using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Models.Workbench;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.WebApp.Common.Interfaces;

namespace Sperry.MxS.WebApp.Server.Controllers
{
    [Authorize]
    [Route(WorkBenchRouteConstants.BaseRoute)]
    public class WorkBenchController : ControllerBase
    {
        private readonly ILogger _logger;
        private IMxSWorkBenchService _mxSWorkBenchService;

        public WorkBenchController(IMxSWorkBenchService mxSWorkBenchService, ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<WorkBenchController>();
            _mxSWorkBenchService = mxSWorkBenchService;
        }

        [HttpPost]
        [Route(WorkBenchRouteConstants.ProcessWorkBenchView)]
        public IActionResult ProcessWorkBenchView([FromBody] WorkBenchPayload workBenchPayload)
        {
            ResultObject<WorkBenchResult> result = new ResultObject<WorkBenchResult>();
            try
            {
                result = _mxSWorkBenchService.ProcessWorkBenchView(GetAccessToken(Request), workBenchPayload);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting WorkBench Data");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(WorkBenchRouteConstants.OpenWorkBenchViewForPlanSurvey)]
        public IActionResult OpenWorkBenchViewForPlanSurvey([FromBody] WorkBenchPayload workBenchPayload)
        {
            ResultObject<WorkBenchResult> result = new ResultObject<WorkBenchResult>();

            try
            {
                result = _mxSWorkBenchService.OpenWorkBenchViewForPlanSurvey(GetAccessToken(Request), workBenchPayload);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting WorkBench Data");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(WorkBenchRouteConstants.ProcessSurveysFromWorkBench)]
        public IActionResult ProcessSurveysFromWorkBench([FromBody] WorkBenchPayload workBenchPayload)
        {
            ResultObject<WorkBenchResult> result = new ResultObject<WorkBenchResult>();

            try
            {
                result = _mxSWorkBenchService.ProcessSurveysFromWorkBench(GetAccessToken(Request),workBenchPayload);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting WorkBench Data");
            }
            return BadRequest(result);
        }

    }
}
