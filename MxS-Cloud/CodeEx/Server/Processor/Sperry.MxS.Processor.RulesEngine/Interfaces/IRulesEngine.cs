using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NCalc;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Models.RulesEngine;

namespace Sperry.MxS.Processor.RulesEngine.Interfaces
{
    public interface IRulesEngine
    {
        List<Rule> GetEngineRules();

        List<IMxSEngineAction> GetEnginePassActions();

        List<IMxSEngineAction> GetEngineFailActions();

        bool AddRule(Rule rule, Rule preconditionRule = null);

        bool RemoveRule(Guid ruleId);

        bool ClearRules();

        bool IsRuleValid(Rule rule);

        RuleSetResponse RunRulesEngine(bool isSimulation, Dictionary<string, object> prarmeterValues, ref List<object> inputsForAction);

        List<string> GetParameters();

        List<string> GetParameters(Expression expression);

        bool AddPassAction(IMxSEngineAction action);

        bool RemovePassAction(IMxSEngineAction action);

        bool ClearPassActions();

        bool AddFailAction(IMxSEngineAction action);

        bool RemoveFailAction(IMxSEngineAction action);

        bool ClearFailActions();
    }
}
