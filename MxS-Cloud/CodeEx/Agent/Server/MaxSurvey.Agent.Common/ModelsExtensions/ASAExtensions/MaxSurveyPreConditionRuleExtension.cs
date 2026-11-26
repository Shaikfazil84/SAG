using MaxSurvey.Agent.Common.Models.RulesEngine;

namespace MaxSurvey.Agent.Common.Models.ASA
{
    public static class MaxSurveyPreConditionRuleExtension
    {
        public static Rule MapMxSPreConditionRuleToRule(this MaxSurveyPreConditionRule preConditionRule)
        {
            return new Rule()
            {
                LHS = preConditionRule.LHS,
                RHS = preConditionRule.RHS,
                LogicalCondition = preConditionRule.LogicalCondition,
                Operator = preConditionRule.Operator,
                RuleName = preConditionRule.RuleName,
                IsEnabled = preConditionRule.IsEnabled
            };
        }
    }
}
