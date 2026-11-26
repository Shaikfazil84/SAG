
using Sperry.MxS.Core.Common.Models.ASA;

namespace FindMissingObjectsInWell
{
    public class WellMaxSurveyRuleResponse
    {
        public List<MaxSurveyRuleResponse> GetNewMaxSurveyRuleResponseToAdd(List<MaxSurveyRuleResponse> sourceMaxSurveyRuleResponse, List<MaxSurveyRuleResponse> targetMaxSurveyRuleResponse)
        {
            return targetMaxSurveyRuleResponse.Where(target => !sourceMaxSurveyRuleResponse.Any(source => source.Id == target.Id)).ToList();
        }
        public List<MaxSurveyRuleResponse> GetMaxSurveyRuleResponseToDelete(List<MaxSurveyRuleResponse> sourceMaxSurveyRuleResponse, List<MaxSurveyRuleResponse> targetMaxSurveyRuleResponse)
        {
            return sourceMaxSurveyRuleResponse.Where(source => !targetMaxSurveyRuleResponse.Any(target => target.Id == source.Id)).ToList();
        }
    }
}
