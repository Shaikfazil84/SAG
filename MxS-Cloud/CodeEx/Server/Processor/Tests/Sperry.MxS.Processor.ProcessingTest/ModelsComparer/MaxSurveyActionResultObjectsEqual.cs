using Sperry.MxS.Core.Common.Models.ASA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Processor.ProcessingTests.ModelsComparer
{
    public class MaxSurveyActionResultObjectsEqual
    {
        public static bool IsEqual(MaxSurveyActionResult newResult, MaxSurveyActionResult oldResult)
        {
            if (newResult.Id.Equals(oldResult.Id)
                && newResult.MaxSurveyRuleSetResponseId.Equals(oldResult.MaxSurveyRuleSetResponseId)
                && (newResult.ActionName ?? "").Equals(oldResult.ActionName ?? "")
                && (newResult.Result).Equals(oldResult.Result)
                && (newResult.Message ?? "").Equals(oldResult.Message ?? "")
                && newResult.Deleted == oldResult.Deleted
                )
            {
                return true;
            }
            return false;
        }
    }
}
