
using Sperry.MxS.Core.Common.Models.ASA;

namespace FindMissingObjectsInWell
{
    public class WellMaxSurveyPreconditionrule
    {
        public List<MaxSurveyPreConditionRule> GetNewMaxSurveyPreconditionruleToAdd(List<MaxSurveyPreConditionRule> sourceMaxSurveyPreconditionrule, List<MaxSurveyPreConditionRule> targetMaxSurveyPreconditionrule)
        {
            return targetMaxSurveyPreconditionrule.Where(target => !sourceMaxSurveyPreconditionrule.Any(source => source.Id == target.Id)).ToList();
        }
        public List<MaxSurveyPreConditionRule> GetMaxSurveyPreconditionruleToDelete(List<MaxSurveyPreConditionRule> sourceMaxSurveyPreconditionrule, List<MaxSurveyPreConditionRule> targetMaxSurveyPreconditionrule)
        {
            return sourceMaxSurveyPreconditionrule.Where(source => !targetMaxSurveyPreconditionrule.Any(target => target.Id == source.Id)).ToList();
        }
    }
}
