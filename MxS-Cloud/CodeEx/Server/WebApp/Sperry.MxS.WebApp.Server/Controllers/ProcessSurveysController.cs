using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.WebApp.Common.Interfaces;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.Core.Common.Constants.Routes;
using Microsoft.AspNetCore.Authorization;
using Sperry.MxS.Core.Common.Results;
using Sperry.MxS.Core.Common.ImportSurveys;

namespace Sperry.MxS.WebApp.Server.Controllers
{
    [Authorize]
    [Route(ProcessSurveyRouteConstant.BaseRoute)]
    public class ProcessSurveysController : ControllerBase
    {
        private readonly ILogger _logger;
        private IMxSSurveyProcessorService _surveyProcessorService;

        public ProcessSurveysController(IMxSSurveyProcessorService surveyProcessorService, ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<ProcessSurveysController>();
            _surveyProcessorService = surveyProcessorService;
        }

        [HttpPost]
        [Route(ProcessSurveyRouteConstant.ProcessRawSurveys)]
        public IActionResult ProcessRawSurveys([FromBody] ProcessingPayload processingPayload)
        {
            ResultObject<byte[]> result = new ResultObject<byte[]>();
            try
            {
                result = _surveyProcessorService.ProcessRawSurveys(GetAccessToken(Request), processingPayload);
                if (result.Success && result.Data != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error in ProcessRawSurveys");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(ProcessSurveyRouteConstant.ProcessCorrectedSurveys)]
        public IActionResult ProcessCorrectedSurveys([FromBody] ProcessingPayload ProcessingPayload)
        {
            ResultObject<byte[]> result = new ResultObject<byte[]>();
            try
            {
                result = _surveyProcessorService.ProcessCorrectedSurveys(GetAccessToken(Request), ProcessingPayload);
                if (result.Success && result.Data != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error in ProcessCorrectedSurveys");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(ProcessSurveyRouteConstant.ImportAndProcessRawSurveys)]
        public IActionResult ImportRawSurveysAndProcess([FromBody] ImportRawSurveyProcessRequest importRawSurveyProcessRequest)
        {
            ResultObject<ProcessRawSurveyResponse> processResponse = new ResultObject<ProcessRawSurveyResponse>();

            try
            {
                processResponse = _surveyProcessorService.ImportRawSurveys(GetAccessToken(Request), importRawSurveyProcessRequest);
                if (processResponse != null)
                {
                    return Ok(processResponse);
                }
            }
            catch (Exception ex)
            {
                processResponse.AddException(ex);
                _logger.LogCritical(0, ex, $"Exception in ImportRawSurvey and Process");
            }
            return BadRequest(processResponse);
        }

        [HttpPost]
        [Route(ProcessSurveyRouteConstant.ImportRawSurveysSkipPreview)]
        public IActionResult ImportRawSurveysSkipPreview([FromBody] ImportRawSurveySkipPreviewRequest importRawSurveySkipPreviewRequest)
        {
            ResultObject<ProcessRawSurveyResponse> processResponse = new ResultObject<ProcessRawSurveyResponse>();

            try
            {
                processResponse = _surveyProcessorService.ImportRawSurveysSkipPreview(GetAccessToken(Request), importRawSurveySkipPreviewRequest);
                if (processResponse != null)
                {
                    return Ok(processResponse);
                }
            }
            catch (Exception ex)
            {
                processResponse.AddException(ex);
                _logger.LogCritical(0, ex, $"Exception in ImportRawSurvey and Process");
            }
            return BadRequest(processResponse);
        }

        [HttpPost]
        [Route(ProcessSurveyRouteConstant.ProcessSurveyTypeChange)]
        public IActionResult ProcessSurveyTypeChange([FromBody] ProcessSurveyTypeChangeRequest surveyTypeChangeRequest)
        {

            ResultObject<byte[]> result = new ResultObject<byte[]>();
            try
            {
                result = _surveyProcessorService.ProcessSurveyTypeChange(GetAccessToken(Request), surveyTypeChangeRequest);
                if (result.Success && result.Data != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error in ProcessCorrectedSurveys");
            }
            return BadRequest(result);
          
        }


        [HttpPost]
        [Route(ProcessSurveyRouteConstant.RestoreCorrectedSurveys)]
        public IActionResult RestoreCorrectedSurveys([FromBody] ProcessingPayload ProcessingPayload)
        {
            ResultObject<byte[]> result = new ResultObject<byte[]>();
            try
            {
                result = _surveyProcessorService.RestoreCorrectedSurveys(GetAccessToken(Request), ProcessingPayload);
                if (result.Success && result.Data != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error in ProcessCorrectedSurveys");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(ProcessSurveyRouteConstant.ImportSurveysFromGrid)]
        public ResultObject<ProcessRawSurveyResponse> ImportSurveysFromGrid([FromBody] ImportSurveysPayload importSurveysPayload)
        {
            ResultObject<ProcessRawSurveyResponse> result = new ResultObject<ProcessRawSurveyResponse>();

            try
            {
                result = _surveyProcessorService.ImportSurveysFromGrid(GetAccessToken(Request),importSurveysPayload);

            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error While Import Surveys From Grid ");
            }
            return result;
        }

        [HttpPost]
        [Route(ProcessSurveyRouteConstant.EnableOrDisableRawSurvey)]
        public IActionResult EnableOrDisableRawSurvey([FromBody] RawSurveyIsEnableRequest rawSurveyIsEnableRequest)
        {
            ResultObject<RawSurveyIsEnableResponse> processResponse = new ResultObject<RawSurveyIsEnableResponse>();

            try
            {
                processResponse = _surveyProcessorService.EnableOrDisableRawSurvey(rawSurveyIsEnableRequest);
                if (processResponse != null)
                {
                    return Ok(processResponse);
                }
            }
            catch (Exception ex)
            {
                processResponse.AddException(ex);
                _logger.LogCritical(0, ex, $"Exception in ImportRawSurvey and Process");
            }
            return BadRequest(processResponse);
        }
    }
}
