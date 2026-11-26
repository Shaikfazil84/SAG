
using Sperry.MxS.Core.Common.Models.Surveys;

namespace FindMissingObjectsInWell
{
    public class WellPlanSurvey
    {
        public List<PlanSurvey> GetNewPlanSurveyToAdd(List<PlanSurvey> sourcePlanSurvey, List<PlanSurvey> targetPlanSurvey)
        {
            return targetPlanSurvey.Where(target => !sourcePlanSurvey.Any(source => source.Id == target.Id)).ToList();
        }
        public List<PlanSurvey> GetPlanSurveyToDelete(List<PlanSurvey> sourcePlanSurvey, List<PlanSurvey> targetPlanSurvey)
        {
            return sourcePlanSurvey.Where(source => !targetPlanSurvey.Any(target => target.Id == source.Id)).ToList();
        }
    }
}
