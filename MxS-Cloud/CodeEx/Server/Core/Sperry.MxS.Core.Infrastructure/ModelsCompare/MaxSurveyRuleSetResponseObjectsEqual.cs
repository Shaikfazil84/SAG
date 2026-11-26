using Sperry.MxS.Core.Common.Models.ASA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Infrastructure.ModelsCompare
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
                //&& (newResponse.CreatedBy ?? "").Equals(oldResponse.CreatedBy ?? "")
               // && (newResponse.LastEditedBy ?? "").Equals(oldResponse.LastEditedBy ?? "")
               // && DateTime.Equals(newResponse.CreatedTime, oldResponse.CreatedTime)
              //  && DateTime.Equals(newResponse.LastEditedTime, oldResponse.LastEditedTime)

                )
            {
                return true;
            }
            return false;
        }
    }
}
