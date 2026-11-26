
using Sperry.MxS.Core.Common.Models.ASA;

namespace FindMissingObjectsInWell
{
    public class WellMaxSurveyActionResult
    {
        public List<MaxSurveyActionResult> GetNewMaxSurveyActionResultToAdd(List<MaxSurveyActionResult> sourceMaxSurveyActionResult, List<MaxSurveyActionResult> targetMaxSurveyActionResult)
        {
            return targetMaxSurveyActionResult.Where(target => !sourceMaxSurveyActionResult.Any(source => source.Id == target.Id)).ToList();
        }
        public List<MaxSurveyActionResult> GetMaxSurveyActionResultToDelete(List<MaxSurveyActionResult> sourceMaxSurveyActionResult, List<MaxSurveyActionResult> targetMaxSurveyActionResult)
        {
            return sourceMaxSurveyActionResult.Where(source => !targetMaxSurveyActionResult.Any(target => target.Id == source.Id)).ToList();
        }
    }
}
