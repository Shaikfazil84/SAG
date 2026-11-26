using Sperry.MxS.Core.Common.Models.ASA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Cloud.WebApp.ProcessingTests.ModelsComparer
{
    public class MaxSurveyRuleResponseObjectsEqual
    {
        public static bool IsEqual(MaxSurveyRuleResponse newResponse, MaxSurveyRuleResponse oldResponse)
        {
            if (newResponse.Id.Equals(oldResponse.Id)
                && newResponse.MaxSurveyRuleSetResponseId.Equals(oldResponse.MaxSurveyRuleSetResponseId)
                && (newResponse.RuleName ?? "").Equals(oldResponse.RuleName ?? "")
                && (newResponse.RuleExpression ?? "").Equals(oldResponse.RuleExpression ?? "")
                && (newResponse.EvaluatedRuleExpression ?? "").Equals(oldResponse.EvaluatedRuleExpression ?? "")
                && newResponse.Result == oldResponse.Result
                && (newResponse.Unit ?? "").Equals(oldResponse.Unit ?? "")
                && (newResponse.Message ?? "").Equals(oldResponse.Message ?? "")
                && newResponse.Deleted == oldResponse.Deleted
                && (newResponse.PreConditionExpression ?? "").Equals(oldResponse.PreConditionExpression ?? "")
                && (newResponse.EvaluatedPreConditionExpression ?? "").Equals(oldResponse.EvaluatedPreConditionExpression ?? "")
                && ((newResponse.PreConditionResult) == (oldResponse.PreConditionResult))
                && (newResponse.PreConditionUnit ?? "").Equals(oldResponse.PreConditionUnit ?? "")
                && (newResponse.RuleResultObject ?? "").Equals(oldResponse.RuleResultObject ?? "")
                )
            {
                return true;
            }
            return false;
        }
    }
}
