using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Processor.Common.Interfaces;
using Sperry.MxS.Processor.ASA.Interfaces;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Helpers;

namespace Sperry.MxS.Processor.Server.Controllers
{
    [Route(MxSProcessorEndPointConstants.BaseRoot)]
    [ApiController]
    public class ASAController : ControllerBase
    {
        private readonly IMxSASAHelperService _mxSASAHelperService;
        private readonly IASAParameter _asaParameter;

        public ASAController(IMxSASAHelperService mxSASAHelperService, IASAParameter asaParameter)
        {
            _mxSASAHelperService = mxSASAHelperService;
            _asaParameter = asaParameter;
        }

        [HttpPost]
        [Route(MxSProcessorEndPointConstants.SimulateRules)]
        public ResultObject<List<CorrectedSurvey>> GetSimulatedSurveys(SimulateSurveysPayload selectedSolution)
        {
            ResultObject<List<CorrectedSurvey>> result = new ResultObject<List<CorrectedSurvey>>();
            try
            {
              result.Data = _mxSASAHelperService.SimulateRules(selectedSolution);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.AddMessage(ex.Message);
            }
            return result;
        }

        [HttpPost]
        [Route(MxSProcessorEndPointConstants.EquationToUnitConverter)]
        public ResultObject<string> EquationToUnitConverter([FromBody] EquationUnit equationUnit)
        {
            var result = new ResultObject<string>();
            try
            {
                result.Data = _asaParameter.EquationToUnitConverter(equationUnit);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.AddMessage(ex.Message);
            }
            return result;
        }

        [HttpPost]
        [Route(MxSProcessorEndPointConstants.ConvertRulesForUnitSystem)]
        public ResultObject<List<RuleConversionResult>> ConvertRulesForUnitSystem([FromBody] BulkEquationUnit bulkEquationUnit)
        {
            var result = new ResultObject<List<RuleConversionResult>>();
            try
            {
                var conversionResults = new List<RuleConversionResult>();
                
                if (!Enum.TryParse<MxSUnitSystemEnum>(bulkEquationUnit?.UnitSystem, out MxSUnitSystemEnum unitSystemEnum))
                {
                    result.Success = false;
                    result.AddMessage($"Invalid unit system: {bulkEquationUnit?.UnitSystem}");
                    return result;
                }

                foreach (var ruleEquation in bulkEquationUnit?.RuleEquations ?? new List<RuleEquation>())
                {
                    var ruleResult = new RuleConversionResult
                    {
                        RuleId = ruleEquation.RuleId,
                        UnitSystem = bulkEquationUnit.UnitSystem,
                        PrimaryUnit = MxSConstant.Unitless
                    };

                    foreach (string expression in ruleEquation.Expressions ?? new string[0])
                    {
                        if (string.IsNullOrWhiteSpace(expression))
                            continue;

                        string expressionUnit = _asaParameter.GetUnitnameFromExpressionParameter(expression, unitSystemEnum);
                        if (!expressionUnit.Equals(MxSConstant.Unitless))
                        {
                            ruleResult.PrimaryUnit = expressionUnit;
                            break;
                        }
                    }

                    conversionResults.Add(ruleResult);
                }

                result.Data = conversionResults;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.AddMessage(ex.Message);
            }
            return result;
        }
    }
}
