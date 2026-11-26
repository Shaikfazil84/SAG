
using Sperry.MxS.Core.Common.Models.ASA;

namespace FindMissingObjectsInWell
{
    public class WellMaxSurveyRule
    {
        public List<MaxSurveyRule> GetNewMaxSurveyRuleToAdd(List<MaxSurveyRule> sourceMaxSurveyRule, List<MaxSurveyRule> targetMaxSurveyRule)
        {
            return targetMaxSurveyRule.Where(target => !sourceMaxSurveyRule.Any(source => source.Id == target.Id)).ToList();
        }
        public List<MaxSurveyRule> GetMaxSurveyRuleToDelete(List<MaxSurveyRule> sourceMaxSurveyRule, List<MaxSurveyRule> targetMaxSurveyRule)
        {
            return sourceMaxSurveyRule.Where(source => !targetMaxSurveyRule.Any(target => target.Id == source.Id)).ToList();
        }
    }
}
