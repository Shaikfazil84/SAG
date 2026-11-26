using Sperry.MxS.Core.Common.Models.ASA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Infrastructure.ModelsCompare
{
    public class ASAGlobalPreConditionRuleObjectsEqual
    {
        public static bool IsEqual(ASAGlobalPreConditionRule newASAPreRule, ASAGlobalPreConditionRule oldASAPreRule)
        {
            if (newASAPreRule.Id.Equals(oldASAPreRule.Id)
                && (newASAPreRule.RuleName ?? "").Equals(oldASAPreRule.RuleName ?? "")
                && (newASAPreRule.LHS ?? "").Equals(oldASAPreRule.LHS ?? "")
                && (newASAPreRule.RHS ?? "").Equals(oldASAPreRule.RHS ?? "")
                && (newASAPreRule.UnitSystem ?? "").Equals(oldASAPreRule.UnitSystem ?? "")
                && newASAPreRule.IsEnabled == oldASAPreRule.IsEnabled
                && newASAPreRule.Operator == oldASAPreRule.Operator
                && newASAPreRule.LogicalCondition == oldASAPreRule.LogicalCondition
                && (newASAPreRule.IsMandatory && oldASAPreRule.IsMandatory)
                && newASAPreRule.Deleted == oldASAPreRule.Deleted
                //&& (newASAPreRule.LastEditedBy ?? "").Equals(oldASAPreRule.LastEditedBy ?? "")
                //&& (newASAPreRule.CreatedBy ?? "").Equals(oldASAPreRule.CreatedBy ?? "")
                //&& DateTime.Equals(newASAPreRule.LastEditedTime, oldASAPreRule.LastEditedTime)
                //&& DateTime.Equals(newASAPreRule.CreatedTime, oldASAPreRule.CreatedTime)

                )
            {
                return true;
            }
            return false;
        }
    }
}
