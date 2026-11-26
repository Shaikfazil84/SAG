using Sperry.MxS.Core.Common.Models.ASA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Cloud.WebApp.ProcessingTests.ModelsComparer
{
    public class MaxSurveyRuleSetResponseObjectsEqual
    {
        public static bool IsEqual(MaxSurveyRuleSetResponse newResponse, MaxSurveyRuleSetResponse oldResponse)
        {
            if (newResponse.Id.Equals(oldResponse.Id)
                && newResponse.CorrectedSurveyId.Equals(oldResponse.CorrectedSurveyId)
                && (newResponse.Message ?? "").Equals(oldResponse.Message ?? "")
                && newResponse.Result == oldResponse.Result
                && newResponse.Deleted == oldResponse.Deleted
                )
            {
                return true;
            }
            return false;
        }
    }
}
