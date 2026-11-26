using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.ObsoleteResponses;
using Sperry.MxS.Processor.Common.Interfaces;

namespace Sperry.MxS.Processor.Server.Controllers
{
   // [Authorize]
    [Route(MxSProcessorEndPointConstants.BaseRoot)]
    public class WellController : ControllerBase
    {
        private readonly ILogger _logger;
        private IMxSWellProcessorService _mxSWellProcessorService;
        private const string CLIENTVERSION = "ClientVersion";
        private static object _lock = new object();

        public WellController(ILoggerFactory loggerFactory, IMxSWellProcessorService mxSWellProcessorService)
        {
            _logger = loggerFactory.CreateLogger<WellController>();
            _mxSWellProcessorService = mxSWellProcessorService;
        }

        [HttpPost]
        [Route(MxSProcessorEndPointConstants.SubmitSurvey)]
        public ResultObject<SubmitSurveysResponse> SubmitSurveys([FromBody] SurveysSubmission submission)
        {
            lock (_lock)
            {
                string? userName = MxSConstants.UserName;
                ResultObject<SubmitSurveysResponse> result;
                try
                {
                    MxSConstants.UserName = submission.CreatedBy;
                    result = _mxSWellProcessorService.SubmitSurveys(submission);
                    if (result.Success && result.Data != null)
                    {
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    result = new ResultObject<SubmitSurveysResponse>();
                    result.AddException(ex);
                    _logger.LogCritical(0, ex, "Error in SubmitSurveys");
                }
                finally
                {
                    MxSConstants.UserName = userName;
                }
                return result;
            }
        }

        [HttpPost]
        [Route(MxSProcessorEndPointConstants.SubmitSurveysFromAgent)]
        public ResultObject<SubmitSurveysResponse> SubmitSurveysFromAgent([FromBody] byte[] submission)
        {
            lock (_lock)
            {
                string? userName = MxSConstants.UserName;
                ResultObject<SubmitSurveysResponse> result;
                try
                {
                    SurveysSubmission surveysSubmission = BsonHelper.DecompressAndDeserialize<SurveysSubmission>(submission);
                    MxSConstants.UserName = surveysSubmission.CreatedBy;
                    result = _mxSWellProcessorService.SubmitSurveys(surveysSubmission);
                    if (result.Success && result.Data != null)
                    {
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    result = new ResultObject<SubmitSurveysResponse>();
                    result.AddException(ex);
                    _logger.LogCritical(0, ex, "Error in SubmitSurveys");
                }
                finally
                {
                    MxSConstants.UserName = userName;
                }
                return result;
            }
        }

        [HttpPost]
        [Route(MxSProcessorEndPointConstants.RetrieveCorrectedSurvey)]
        public ResultObject<CorrectedSurveyResponse> RetrieveCorrectedSurvey([FromBody] CorrectedSurveyRequest correctedSurveyRequest)
        {
            ResultObject<CorrectedSurveyResponse> result;
            try
            {
                result = _mxSWellProcessorService.RetrieveCorrectedSurvey(correctedSurveyRequest.InsiteWellId, correctedSurveyRequest.UniversalTime);
                //ToDo: This is temporary fix to get compatibility with older version 4.2.11.11 Agent,Needs to be revisit
                if (result.Data != null)
                {
                    return result;
                }

            }
            catch (Exception ex)
            {
                result = new ResultObject<CorrectedSurveyResponse>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error in RetrieveSurvey");
            }
            return result;
        }

        [HttpPost]
        [Route(MxSProcessorEndPointConstants.RetrieveCorrectedSurveyFromAgent)]
        public ResultObject<CorrectedSurveyResponse> RetrieveCorrectedSurveyFromAgent([FromBody] byte[] correctedSurvey)
        {
            ResultObject<CorrectedSurveyResponse> result;
            try
            {
                CorrectedSurveyRequest correctedSurveyRequest = BsonHelper.DecompressAndDeserialize<CorrectedSurveyRequest>(correctedSurvey);
                result = _mxSWellProcessorService.RetrieveCorrectedSurvey(correctedSurveyRequest.InsiteWellId, correctedSurveyRequest.UniversalTime);
                //ToDo: This is temporary fix to get compatibility with older version 4.2.11.11 Agent,Needs to be revisit
                if (result.Data != null)
                {
                    return result;
                }

            }
            catch (Exception ex)
            {
                result = new ResultObject<CorrectedSurveyResponse>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error in RetrieveSurvey");
            }
            return result;
        }
        [HttpGet]
        [Route(MxSProcessorEndPointConstants.RetrieveCorrectedSurveyFromAgent)]
        public ResultObject<string> GetUnitsForASARules(object[] values)
        {
            ResultObject<string> result = new ResultObject<string>();
            try
            {
                result.Data =  _mxSWellProcessorService.Convert(values);
            }
            catch (Exception ex)
            {
                result = new ResultObject<string> { };
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error in Getting Units");
            }
            return result;
        }
    }
}
