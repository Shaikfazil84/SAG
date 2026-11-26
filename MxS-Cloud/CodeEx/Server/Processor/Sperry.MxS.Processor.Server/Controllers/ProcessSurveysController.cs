using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.ImportSurveys;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.Core.Common.Results;
using Sperry.MxS.Processor.Common.Interfaces;
using Sperry.MxS.Processor.Services;
using System.Collections.Generic;

namespace Sperry.MxS.Processor.Server.Controllers
{
    [Route(MxSProcessorEndPointConstants.BaseRoot)]
    public class ProcessSurveysController : ControllerBase
    {
        private readonly ILogger _logger;
        private ISurveyProcessorService _surveyProcessorService;
        private IHttpContextAccessor _httpContextAccessor;

        public ProcessSurveysController(ISurveyProcessorService surveyProcessorService, IHttpContextAccessor httpContextAccessor, ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<ProcessSurveysController>();
            _httpContextAccessor = httpContextAccessor;
            _surveyProcessorService = surveyProcessorService;
        }

        [HttpPost]
        [Route(MxSProcessorEndPointConstants.ProcessRawSurveys)]
        public IActionResult ProcessRawSurveys([FromBody] ProcessingPayload processingPayload)
        {
            ResultObject<byte[]> result = new ResultObject<byte[]>();
            try
            {
                byte[] updatedWell = _surveyProcessorService.ProcessRawSurveys(processingPayload);
                if(updatedWell != null)
                {
                    result.Data = updatedWell;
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
        [Route(MxSProcessorEndPointConstants.ProcessCorrectedSurveys)]
        public IActionResult ProcessCorrectedSurveys([FromBody] ProcessingPayload processingPayload)
        {
            ResultObject<byte[]> result = new ResultObject<byte[]>();
            try
            {
                byte[] updatedWell = _surveyProcessorService.ProcessCorrectedSurveys(processingPayload);
                if(updatedWell != null)
                {
                    result.Data = updatedWell;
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
        [Route(MxSProcessorEndPointConstants.ProcessPlanSurveys)]
        public IActionResult ProcessPlanSurvey([FromBody] ProcessingPayload processingPayload)
        {
            ResultObject<IList<PlanSurvey>> result = new ResultObject<IList<PlanSurvey>>();
            try
            {
                _surveyProcessorService.ProcessPlanSurveys(processingPayload);
                result.Data = processingPayload.PlanSurveys;
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error in ProcessPlanSurveys");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(MxSProcessorEndPointConstants.ImportRawSurveys)]
        public IActionResult ImportRawSurveysAndProcess([FromBody] ImportRawSurveyProcessRequest importRawSurveyProcessRequest)
        {
            ResultObject<ProcessRawSurveyResponse> processResponse = new ResultObject<ProcessRawSurveyResponse>();

            try
            {
                Well wellResult = null;
                if (importRawSurveyProcessRequest != null && importRawSurveyProcessRequest.CompressedWell != null)
                {

                    wellResult = GZipCompression.DecompressAndDeserialize<Well>(importRawSurveyProcessRequest.CompressedWell);
                }

                processResponse = _surveyProcessorService.ImportRawSurveysAndProcess(importRawSurveyProcessRequest.AutoProcessSurvey, importRawSurveyProcessRequest.IsExcelImport, wellResult, importRawSurveyProcessRequest.ImportSurveyResult);

                if(processResponse != null)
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
        [Route(MxSProcessorEndPointConstants.ImportRawSurveysSkipPreview)]
        public IActionResult ImportRawSurveysSkipPreview([FromBody] ImportRawSurveySkipPreviewRequest importRawSurveySkipPreviewRequest)
        {
            ResultObject<ProcessRawSurveyResponse> processResponse = new ResultObject<ProcessRawSurveyResponse>();

            try
            {
                processResponse = _surveyProcessorService.ImportRawSurveysWithSkipPreview(importRawSurveySkipPreviewRequest);

                if (processResponse != null)
                {
                    return Ok(processResponse);
                }
            }
            catch (Exception ex)
            {
                processResponse.AddException(ex);
                _logger.LogCritical(0, ex, $"Exception in ImportRawSurveysSkipPreview");
            }
            return BadRequest(processResponse);
        }

        [HttpPost]
        [Route(MxSProcessorEndPointConstants.ProcessSurveyTypeChange)]
        public IActionResult ProcessSurveyTypeChange([FromBody] ProcessSurveyTypeChangeRequest surveyTypeChangeRequest)
        {
            ResultObject<byte[]> result = new ResultObject<byte[]>();
            try
            {
                byte[] updatedWell = _surveyProcessorService.ProcessSurveyTypeChange(surveyTypeChangeRequest);
                if (updatedWell != null)
                {
                    result.Data = updatedWell;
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
        [Route(MxSProcessorEndPointConstants.RestoreCorrectedSurveys)]
        public IActionResult RestoreCorrectedSurveys([FromBody] ProcessingPayload processingPayload)
        {
            ResultObject<byte[]> result = new ResultObject<byte[]>();
            try
            {
                byte[] updatedWell = _surveyProcessorService.RestoreCorrectedSurveys(processingPayload);
                if (updatedWell != null)
                {
                    result.Data = updatedWell;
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
        [Route(MxSProcessorEndPointConstants.ImportSurveysFromGrid)]
        public ResultObject<ProcessRawSurveyResponse> ImportSurveysFromGrid([FromBody] ImportSurveysPayload payload)
        {
            ResultObject<ProcessRawSurveyResponse> result = new ResultObject<ProcessRawSurveyResponse>();

            try
            {
                result = _surveyProcessorService.ImportSurveysFromGrid(payload);
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                result.Success = false;
                _logger.LogCritical(0, ex, $"Error While Importing Surveys From Grid" + ex.ToString());
            }
            return result;
        }

    }
}
