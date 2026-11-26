
using Sperry.MxS.Core.Common.Models.Surveys;

namespace FindMissingObjectsInWell
{
    public class WellShortSurveys
    {
        public List<ShortSurvey> GetNewShortSurveysToAdd(List<ShortSurvey> sourceShortSurveys, List<ShortSurvey> targetShortSurveys)
        {
            return targetShortSurveys.Where(target => !sourceShortSurveys.Any(source => source.Id == target.Id)).ToList();
        }
        public List<ShortSurvey> GetShortSurveysToDelete(List<ShortSurvey> sourceShortSurveys, List<ShortSurvey> targetShortSurveys)
        {
            return sourceShortSurveys.Where(source => !targetShortSurveys.Any(target => target.Id == source.Id)).ToList();
        }
    }
}
