
using Sperry.MxS.Core.Common.Models.Surveys;

namespace FindMissingObjectsInWell
{
    public class WellCorrectedSurveyValues
    {
        public List<CorrectedSurveyValues> GetNewCorrectedSurveyValuesToAdd(List<CorrectedSurveyValues> sourceCorrectedSurveyValues, List<CorrectedSurveyValues> targetCorrectedSurveyValues)
        {
            return targetCorrectedSurveyValues.Where(target => !sourceCorrectedSurveyValues.Any(source => source.Id == target.Id)).ToList();
        }
        public List<CorrectedSurveyValues> GetCorrectedSurveyValuesToDelete(List<CorrectedSurveyValues> sourceCorrectedSurveyValues, List<CorrectedSurveyValues> targetCorrectedSurveyValues)
        {
            return sourceCorrectedSurveyValues.Where(source => !targetCorrectedSurveyValues.Any(target => target.Id == source.Id)).ToList();
        }
    }
}
