using Sperry.MxS.Core.Common.Models.ASA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Infrastructure.ModelsCompare
{
    public class MaxSurveyPreConditionRuleObjectsEqual
    {
        public static bool IsEqual(MaxSurveyPreConditionRule newRule, MaxSurveyPreConditionRule oldRule)
        {
            if (newRule.Id.Equals(oldRule.Id)
                && (newRule.RuleName ?? "").Equals(oldRule.RuleName ?? "")
                && newRule.SolutionId.Equals(oldRule.SolutionId)
                && (newRule.LHS ?? "").Equals(oldRule.LHS ?? "")
                && (newRule.RHS ?? "").Equals(oldRule.RHS ?? "")
                && (newRule.UnitSystem ?? "").Equals(oldRule.UnitSystem ?? "")
                && newRule.IsMandatory == oldRule.IsMandatory
                && ((newRule.Operator) == (oldRule.Operator))
                && ((newRule.LogicalCondition) == (oldRule.LogicalCondition))
                && newRule.PreConditionMapId.Equals(oldRule.PreConditionMapId)
                && newRule.Deleted == oldRule.Deleted
                && newRule.IsEnabled == oldRule.IsEnabled
                && ((newRule.IsValidRule ?? true) == (oldRule.IsValidRule ?? true))
                //&& (newRule.LastEditedBy ?? "").Equals(oldRule.LastEditedBy ?? "")
                //&& (newRule.CreatedBy ?? "").Equals(oldRule.CreatedBy ?? "")
                //&& DateTime.Equals(newRule.LastEditedTime, oldRule.LastEditedTime)
                //&& DateTime.Equals(newRule.CreatedTime, oldRule.CreatedTime)
                )
            {
                return true;
            }
            return false;
        }
    }
}
