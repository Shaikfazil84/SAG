using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Models.ASA;
using Sperry.MxS.Core.Common.Models.DTOModel;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Utilities;
using Sperry.MxS.DataProvider.Common.Interfaces;

namespace Sperry.MxS.DataProvider.Server.Controllers
{
    //[Authorize]
    [Route(DataProviderRouteConstants.BaseUrl)]
    public class ASAController : Controller
    {
        private readonly ILogger _logger;
        private readonly IMxSASAService _ASAService;

        public ASAController(ILoggerFactory loggerFactory, IMxSASAService ASAService)
        {
            _logger = loggerFactory.CreateLogger<ASAController>();
            _ASAService = ASAService;
        }
        [HttpGet]
        [Route(DataProviderRouteConstants.GetASAGlobalRules)]
        public IActionResult GetASAGlobalRules()
        {
            ResultObject<List<ASAGlobalRule>> result = new ResultObject<List<ASAGlobalRule>>();
            try
            {
                result = _ASAService.GetASAGlobalRules();
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                string errorMsg = "Error on getting GetAsaGlobalRules";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0,errorMsg, ex);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.GetASAGlobalMandatoryRules)]
        public IActionResult GetASAGlobalMandatoryRules()
        {
            ResultObject<List<MaxSurveyRule>> result = new ResultObject<List<MaxSurveyRule>>();
            try
            {
                result = _ASAService.GetASAGlobalMandatoryRules();
                if(result != null)
                {
                    return Ok(result);
                }
            }
            catch(Exception ex)
            {
                string errorMsg = "Error on getting GetAsaGlobalMandatoryRules";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0,errorMsg, ex);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.GetASAPreConditonRules)]
        public IActionResult GetASAPreConditonRules()
        {
            ResultObject<List<ASAGlobalPreConditionRule>> result = new ResultObject<List<ASAGlobalPreConditionRule>>();
            try
            {
                result = _ASAService.GetASAPreConditonRules();
                if(result != null) 
                {
                    return Ok(result);
                }
            }
            catch(Exception ex) 
            {
                result = new ResultObject<List<ASAGlobalPreConditionRule>>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting GetASAPreConditonRules");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.GetASAPreConditonRule)]
        public IActionResult GetASAPreConditonRule([FromBody] Guid id)
        {
            ResultObject<ASAGlobalPreConditionRule> result = new ResultObject<ASAGlobalPreConditionRule>();
            try
            {
                result = _ASAService.GetASAPreConditonRule(id);
                if(result != null) 
                {
                    return Ok(result);
                }
            }
            catch(Exception ex)
            {
                result = new ResultObject<ASAGlobalPreConditionRule>();
                string errorMsg = "Error on getting GetAsaPreConditonRule";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.AddASAGlobalRule)]
        public IActionResult AddASAGlobalRule([FromBody] ASAGlobalRule globalRule)
        {
            ResultObject<Guid> result = new ResultObject<Guid>();
            try
            {
                result = _ASAService.AddASAGlobalRule(globalRule);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch(Exception ex)
            {
                result = new ResultObject<Guid>();
                string errorMsg = $"Error on adding a global rule {globalRule.RuleName}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.AddASAGlobalPreConditionRule)]
        public IActionResult AddASAGlobalPreConditionRule([FromBody] ASAGlobalPreConditionRule globalPreConditonRule)
        {
            ResultObject<Guid> result = new ResultObject<Guid>();
            try
            {
                result = _ASAService.AddASAGlobalPreConditionRule(globalPreConditonRule);
                if(result != null) 
                {
                    return Ok(result);
                }
            }
            catch(Exception ex) 
            {
                result = new ResultObject<Guid>();
                var errorMsg = $"Error on adding a global preconditoin rule {globalPreConditonRule.RuleName}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.GetASAGlobalRule)]
        public IActionResult GetASAGlobalRule([FromBody] Guid id)
        {
            ResultObject<ASAGlobalRule> result = new ResultObject<ASAGlobalRule>();
            try
            {
                result = _ASAService.GetASAGlobalRule(id);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch(Exception ex)
            {
                result = new ResultObject<ASAGlobalRule>();
                var errorMsg = "Error on getting GetAsaGlobalRule";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.DeleteASAGlobalRule)]
        public IActionResult DeleteASAGlobalRule([FromBody] Guid id)
        {
            ResultObject result = new ResultObject();
            try
            {
                result = _ASAService.DeleteASAGlobalRule(id);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch(Exception ex) 
            {
                result = new ResultObject();
                var errorMsg = $"Error on deleting GlobalRule";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.DeleteASAGlobalPreConditionRule)]
        public IActionResult DeleteASAGlobalPreConditionRule([FromBody] Guid id)
        {
            ResultObject result = new ResultObject();
            try
            {
                result = _ASAService.DeleteASAGlobalPreConditionRule(id);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch(Exception ex)
            {
                result = new ResultObject();
                var errorMsg = $"Error on deleting GlobalPreConditionRule";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.GetASAGlobalRulesWithId)]
        public IActionResult GetASAGlobalRulesWithId()
        {
            ResultObject result = new ResultObject();
            try
            {
                result = _ASAService.GetAsaGlobalRulesWithId();
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch(Exception ex) 
            {
                string errorMsg = "Error on getting GetASAGlobalRulesWithId";
                result.AddMessageWithException(errorMsg,ex);
                _logger.LogCritical(0, errorMsg, ex);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.ResetASASession)]
        public IActionResult ResetASASession([FromBody] ASAReset resetData)
        {
            ResultObject result = new ResultObject();
            try
            {
                result = _ASAService.ResetASASession(resetData);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch(Exception ex) 
            {
                string errorMsg = "Error on getting ResetASASession";
                result.AddMessageWithException(errorMsg,ex);
                _logger.LogCritical(0, errorMsg, ex);
            }
            return BadRequest(result);
        }
    }
}
