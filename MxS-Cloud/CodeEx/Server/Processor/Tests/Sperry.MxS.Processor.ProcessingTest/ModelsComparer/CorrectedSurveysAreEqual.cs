using Sperry.MxS.Core.Common.Models.ASA;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Processor.ProcessingTests.ModelsComparer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Cloud.WebApp.ProcessingTests.ModelsComparer
{
    public class CorrectedSurveysAreEqual
    {
       
        public static bool IsEqual(List<CorrectedSurvey> actual, List<CorrectedSurvey> expected)
        {
            if (actual.Count != expected.Count)
            {
                return false;
            }

            for (int i = 0; i < actual.Count; i++)
            {
                //CorrectedSurvey expectedSurvey = expected[i];
                //List<CorrectedSurvey> actualSurvey = actual.Where(i => i.Depth.Equals(expectedSurvey.Depth)).ToList();
                
                bool flag = IsCorrectedSurveyEqual(actual[i], expected[i]);
                if (!flag)
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsCorrectedSurveyEqual(CorrectedSurvey actual, CorrectedSurvey expected)
        {
            //if (actual.Id != expected.Id)
            //{
            //    return false;
            //}
            if(actual == null || expected== null)
            {
                return false;
            }
            if (!CorrectedSurveyObjectsEqual.IsEqual(actual, expected))
            {
                return false;
            }

            if (actual.Values.Count != expected.Values.Count)
            {
                return false;
            }

            for (int i = 0; i < actual.Values.Count; i++)
            {
                CorrectedSurveyValues t = actual.Values[i];
                CorrectedSurveyValues y = expected.Values.FirstOrDefault(x => x.CalculationType == t.CalculationType);

                if(t !=null && y!=null)
                {
                    if (!IsCorrectedSurveyValuesEqual(t, y))
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }

            if (actual.UncertaintyValues.Count != expected.UncertaintyValues.Count)
            {
                return false;
            }

            for (int i = 0; i < actual.UncertaintyValues.Count; i++)
            {
                if (!UncertaintyObjectsEqual.IsEqual(actual.UncertaintyValues[i], expected.UncertaintyValues[i]))
                {
                    return false;
                }
            }

            if (actual.MaxSurveyRuleSetResponse.Count != expected.MaxSurveyRuleSetResponse.Count)
            {
                return false;
            }

            for (int i = 0; i < actual.MaxSurveyRuleSetResponse.Count; i++)
            {
                if (!IsMaxSurveyRuleSetResponseEqual(actual.MaxSurveyRuleSetResponse[i], expected.MaxSurveyRuleSetResponse[i]))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsCorrectedSurveyValuesEqual(CorrectedSurveyValues actual, CorrectedSurveyValues expected)
        {
            if (actual.Id == expected.Id ||  !actual.Depth.Equals(expected.Depth))
            {
                return false;
            }

            return CorrectedSurveyValuesObjectsEqual.IsEqual(actual, expected);
        }

        private static bool IsMaxSurveyRuleSetResponseEqual(MaxSurveyRuleSetResponse actual, MaxSurveyRuleSetResponse expected)
        {
            if (actual.Id != expected.Id)
            {
                return false;
            }

            if (!MaxSurveyRuleSetResponseObjectsEqual.IsEqual(actual, expected))
            {
                return false;
            }

            if (actual.ActionResults.Count != expected.ActionResults.Count)
            {
                return false;
            }

            for (int i = 0; i < actual.ActionResults.Count; i++)
            {
                if (!MaxSurveyActionResultObjectsEqual.IsEqual(actual.ActionResults[i], expected.ActionResults[i]))
                {
                    return false;
                }
            }

            if (actual.RulesResponse.Count != expected.RulesResponse.Count)
            {
                return false;
            }

            for (int i = 0; i < actual.RulesResponse.Count; i++)
            {
                if (!MaxSurveyRuleResponseObjectsEqual.IsEqual(actual.RulesResponse[i], expected.RulesResponse[i]))
                {
                    return false;
                }
            }

            return true;
        }

    }
}
