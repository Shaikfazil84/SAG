using Sperry.MxS.Core.Common.Models.Surveys;

namespace FindMissingObjectsInWell
{
    public class WellRawSurveys
    {
        public List<RawSurvey> GetNewRawSurveysToAdd(List<RawSurvey> sourceRawSurveys, List<RawSurvey> targetRawSurveys)
        {
            return targetRawSurveys.Where(target => !sourceRawSurveys.Any(source => source.Id == target.Id)).ToList();
        }
        public List<RawSurvey> GetRawSurveysToDelete(List<RawSurvey> sourceRawSurveys, List<RawSurvey> targetRawSurveys)
        {
            return sourceRawSurveys.Where(source => !targetRawSurveys.Any(target => target.Id == source.Id)).ToList();
        }
    }
}
