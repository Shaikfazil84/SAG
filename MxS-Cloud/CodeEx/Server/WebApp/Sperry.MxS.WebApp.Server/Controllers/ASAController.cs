using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.ASA;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Utilities;
using Sperry.MxS.WebApp.Common.Interfaces;

namespace Sperry.MxS.WebApp.Server.Controllers
{
    [Authorize]
    [Route(ASARouteConstants.BaseRoute)]
    public class ASAController : ControllerBase
    {
        private readonly ILogger _logger;
        private readonly IMxSASAService _aSAService;

        public ASAController(ILoggerFactory loggerFactory, IMxSASAService aSAService)
        {
            _logger = loggerFactory.CreateLogger<ASAController>();
            _aSAService = aSAService;
        }

        [HttpGet]
        [Route(ASARouteConstants.GetASAGlobalRules)]
        public IActionResult GetGlobalRules()
        {
            ResultObject<List<ASAGlobalRule>> result;
            try
            {
                result = _aSAService.GetASAGlobalRules(GetAccessToken(Request));
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<ASAGlobalRule>>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting GloablRules");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(ASARouteConstants.GetASAGlobalMandatoryRules)]
        public IActionResult GetGlobalMandatoryRules()
        {
            ResultObject<List<MaxSurveyRule>> result;
            try
            {
                result = _aSAService.GetASAGlobalMandatoryRules(GetAccessToken(Request));
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<MaxSurveyRule>>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting Mandatory GloablRules");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(ASARouteConstants.ResetASASession)]
        public IActionResult ResetASASession()
        {
            ResultObject<bool> result;
            try
            {
                ASAReset? resetData = RequestToObjectConverter.GetObjectFromRequest<ASAReset>(Request);
                result = _aSAService.ResetASASession(GetAccessToken(Request), resetData);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<bool>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on ResetSessionCount");
            }
            return BadRequest(result);
        }
        [HttpPost]
        [Route(ASARouteConstants.GetSimulatedSurveys)]
        public IActionResult SimulateASARules([FromBody] SimulateSurveysPayload surveysPayload)
        {
            ResultObject<List<CorrectedSurvey>> result = new ResultObject<List<CorrectedSurvey>>();
            try
            {
                ResultObject<List<CorrectedSurvey>> data = _aSAService.GetASASimulatedSurveys(surveysPayload);
                if (data != null)
                {
                    result.Data = data.Data;
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddMessage(ex.Message);
            }
            return BadRequest(result);
        }


        [HttpPost]
        [Route(MxSProcessorEndPointConstants.EquationToUnitConverter)]
        public IActionResult EquationToUnitConverter([FromBody] EquationUnit equationUnit)
        {
            ResultObject<string> result;
            try
            {
                result = _aSAService.EquationToUnitConverter(equationUnit);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<string>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on EquationToUnitConverter");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(ASARouteConstants.ConvertRulesForUnitSystem)]
        public IActionResult ConvertRulesForUnitSystem([FromBody] BulkEquationUnit bulkEquationUnit)
        {
            ResultObject<List<RuleConversionResult>> result;
            try
            {
                result = _aSAService.ConvertRulesForUnitSystem(bulkEquationUnit);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<RuleConversionResult>>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on ConvertRulesForUnitSystem");
            }
            return BadRequest(result);
        }

    }
}
