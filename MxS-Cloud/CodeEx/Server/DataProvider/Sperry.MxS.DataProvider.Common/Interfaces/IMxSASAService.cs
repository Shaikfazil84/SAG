using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.ASA;

namespace Sperry.MxS.DataProvider.Common.Interfaces
{
    public interface IMxSASAService
    {
        ResultObject<List<ASAGlobalRule>> GetASAGlobalRules();
        
        ResultObject<List<MaxSurveyRule>> GetASAGlobalMandatoryRules();
        
        ResultObject<List<ASAGlobalPreConditionRule>> GetASAPreConditonRules();
        
        ResultObject<ASAGlobalPreConditionRule> GetASAPreConditonRule(Guid id);
        
        ResultObject<Guid> AddASAGlobalRule(ASAGlobalRule globalRule);
        
        ResultObject<Guid> AddASAGlobalPreConditionRule(ASAGlobalPreConditionRule globalPreConditonRule);
        
        ResultObject DeleteASAGlobalRule(Guid id);
        
        ResultObject DeleteASAGlobalPreConditionRule(Guid id);
        
        ResultObject<ASAGlobalRule> GetASAGlobalRule(Guid id);
        
        ResultObject<List<ASAGlobalRule>> GetAsaGlobalRulesWithId();

        ResultObject<bool> ResetASASession(ASAReset resetData);
    }
}
