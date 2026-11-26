
using Sperry.MxS.Core.Common.Models.ASA;

namespace FindMissingObjectsInWell
{
    public class WellMaxSurveyRuleSetResponse
    {
        public List<MaxSurveyRuleSetResponse> GetNewMaxSurveyRuleSetResponseToAdd(List<MaxSurveyRuleSetResponse> sourceMaxSurveyRuleSetResponse, List<MaxSurveyRuleSetResponse> targetMaxSurveyRuleSetResponse)
        {
            return targetMaxSurveyRuleSetResponse.Where(target => !sourceMaxSurveyRuleSetResponse.Any(source => source.Id == target.Id)).ToList();
        }
        public List<MaxSurveyRuleSetResponse> GetMaxSurveyRuleSetResponseToDelete(List<MaxSurveyRuleSetResponse> sourceMaxSurveyRuleSetResponse, List<MaxSurveyRuleSetResponse> targetMaxSurveyRuleSetResponse)
        {
            return sourceMaxSurveyRuleSetResponse.Where(source => !targetMaxSurveyRuleSetResponse.Any(target => target.Id == source.Id)).ToList();
        }
    }
}
