
using Sperry.MxS.Core.Common.Models.Surveys;

namespace FindMissingObjectsInWell
{
    public class WellCorrectedSurveys
    {
        public List<CorrectedSurvey> GetNewCorrectedSurveysToAdd(List<CorrectedSurvey> sourceCorrectedSurveys, List<CorrectedSurvey> targetCorrectedSurveys)
        {
            return targetCorrectedSurveys.Where(target => !sourceCorrectedSurveys.Any(source => source.Id == target.Id)).ToList();
        }
        public List<CorrectedSurvey> GetCorrectedSurveysToDelete(List<CorrectedSurvey> sourceCorrectedSurveys, List<CorrectedSurvey> targetCorrectedSurveys)
        {
            return sourceCorrectedSurveys.Where(source => !targetCorrectedSurveys.Any(target => target.Id == source.Id)).ToList();
        }
    }
}
