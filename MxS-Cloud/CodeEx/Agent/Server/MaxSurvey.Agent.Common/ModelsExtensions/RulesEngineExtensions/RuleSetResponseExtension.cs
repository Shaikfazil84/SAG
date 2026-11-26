using MaxSurvey.Agent.Common.Enums;
using MaxSurvey.Agent.Common.Models.ASA;
using MaxSurvey.Agent.Common.Models.Surveys;
using System.Collections.Generic;
using System.Linq;

namespace MaxSurvey.Agent.Common.Models.RulesEngine
{
    public static class RuleSetResponseExtension
    {
        public static void AddForeignKey(this MaxSurveyRuleSetResponse maxSurvey, CorrectedSurvey survey)
        {
            maxSurvey.CorrectedSurveyId = survey.Id;
            foreach (var maxSurveyAction in maxSurvey.ActionResults)
            {
                maxSurveyAction.AddForeignKey(maxSurvey);
            }
            foreach (var maxSurveyRule in maxSurvey.RulesResponse)
            {
                maxSurveyRule.AddForeignKey(maxSurvey);
            }
        }
    }
}
