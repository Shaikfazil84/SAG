using Microsoft.AspNetCore.Http;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.ASA;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Surveys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Common.Interfaces
{
    public interface IMxSASAService
    {
        ResultObject<Guid> AddASAGlobalPreConditionRule(string accessToken, ASAGlobalPreConditionRule globalPreConditonRule);

        ResultObject<Guid> AddASAGlobalRule(string accessToken, ASAGlobalRule globalRule);

        ResultObject DeleteASAGlobalPreConditionRule(string accessToken, Guid id);

        ResultObject DeleteASAGlobalRule(string accessToken, Guid id);

        ResultObject<List<MaxSurveyRule>> GetASAGlobalMandatoryRules(string accessToken);

        ResultObject<ASAGlobalRule> GetASAGlobalRule(string accessToken, Guid id);

        ResultObject<List<ASAGlobalRule>> GetASAGlobalRulesWithId(string accessToken);

        ResultObject<List<ASAGlobalRule>> GetASAGlobalRules(string accessToken);

        ResultObject<ASAGlobalPreConditionRule> GetASAPreConditonRule(string accessToken, Guid id);

        ResultObject<List<ASAGlobalPreConditionRule>> GetASAPreConditonRules(string accessToken);

        ResultObject<bool> ResetASASession(string accessToken, ASAReset resetData);

        ResultObject<List<CorrectedSurvey>> GetASASimulatedSurveys(SimulateSurveysPayload surveysPayload);

        ResultObject<string> EquationToUnitConverter(EquationUnit equationUnit);

        ResultObject<List<RuleConversionResult>> ConvertRulesForUnitSystem(BulkEquationUnit bulkEquationUnit);
    }
}
