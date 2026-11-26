using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Models.Workbench;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.Processor.WorkBench.Interfaces;

namespace Sperry.MxS.Processor.Server.Controllers
{
    [Route(MxSProcessorEndPointConstants.BaseRoot)]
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
        [Route(MxSProcessorEndPointConstants.ProcessWorkBenchView)]
        public IActionResult ProcessWorkBenchView([FromBody] WorkBenchPayload workBenchPayload)
        {
            ResultObject<WorkBenchResult> result = new ResultObject<WorkBenchResult>();
            try
            {
                result = _mxSWorkBenchService.ProcessWorkBenchView(workBenchPayload);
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
        [Route(MxSProcessorEndPointConstants.OpenWorkBenchViewForPlanSurvey)]
        public IActionResult OpenWorkBenchViewForPlanSurvey([FromBody] WorkBenchPayload workBenchPayload)
        {
            ResultObject<WorkBenchResult> result = new ResultObject<WorkBenchResult>();
            try
            {
                result = _mxSWorkBenchService.OpenWorkBenchViewForPlanSurvey(workBenchPayload);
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
        [Route(MxSProcessorEndPointConstants.ProcessSurveysFromWorkBench)]
        public IActionResult ProcessSurveysFromWorkBench([FromBody] WorkBenchPayload workBenchPayload)
        {
            ResultObject<WorkBenchResult> result = new ResultObject<WorkBenchResult>();
            try
            {
                result = _mxSWorkBenchService.ProcessSurveysFromWorkBench(workBenchPayload);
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
