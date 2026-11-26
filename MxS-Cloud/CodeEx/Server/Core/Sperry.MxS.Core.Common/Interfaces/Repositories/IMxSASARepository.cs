using Sperry.MxS.Core.Common.Models.ASA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Interfaces.Repositories
{
    public interface IMxSASARepository
    {
        List<ASAGlobalRule> GetAllASAGlobalRules();

        List<ASAGlobalPreConditionRule> GetAllASAGlobalPreConditionRules();

        ASAGlobalRule GetASAGlobalRule(Guid id);

        ASAGlobalRule GetASAGlobalRuleByPreConditionId(Guid id);

        ASAGlobalPreConditionRule GetASAGlobalPreConditionRule(Guid id);

        bool AddASAGlobalRule(ASAGlobalRule globalRule, bool updateASA = false);

        bool AddASAGlobalPreConditionRule(ASAGlobalPreConditionRule globalPreConditionRule, bool updateASA = false);

        bool DeleteASAGlobalRule(ASAGlobalRule globalRule);

        bool DeleteASAGlobalPreConditionRule(ASAGlobalPreConditionRule globalPreConditionRule);

    }

}
