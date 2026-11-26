using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.ASA;
using Sperry.MxS.Core.Common.Models.Odisseus;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Infrastructure.ModelsCompare;

namespace CompareWells
{
    public class CompareWellObjects
    {
        public static void WellsAreEqual(Well MxsWell,Well MxsCloudWell)
        {
            if (WellObjectsEqual.IsEqual(MxsWell, MxsCloudWell))
            {
                if (MxsCloudWell.Runs.Count > 0 && MxsCloudWell.Runs.Count == MxsWell.Runs.Count)
                {
                    for (int i = 0; i < MxsWell.Runs.Count; i++)
                    {
                        Run run1 = MxsWell.Runs[i];
                        Run run2 = MxsCloudWell.Runs.FirstOrDefault(r => r.Id == run1.Id);

                        if (RunObjectsEqual.IsEqual(run1, run2))
                        {
                            Console.WriteLine("Runs are Matched");
                            if (run1.Solutions.Count > 0 && run1.Solutions.Count == run2.Solutions.Count)
                            {
                                for (int j = 0; j < run1.Solutions.Count; j++)
                                {
                                    Solution solution1 = run1.Solutions[j];
                                    Solution solution2 = run2.Solutions.FirstOrDefault(s => s.Id == solution1.Id);

                                    if (SolutionObjectsEqual.IsEqual(solution1, solution2))
                                    {
                                        Console.WriteLine("Solutions are Matched");
                                        if (solution1.ASAPreconditionRules.Count > 0 && solution1.ASAPreconditionRules.Count == solution2.ASAPreconditionRules.Count)
                                        {
                                            for (int k = 0; k < solution1.ASAPreconditionRules.Count; k++)
                                            {
                                                MaxSurveyPreConditionRule asaRule1 = solution1.ASAPreconditionRules[k];
                                                MaxSurveyPreConditionRule asaRule2 = solution2.ASAPreconditionRules.FirstOrDefault(a => a.Id == asaRule1.Id);

                                                if (asaRule1 != null && asaRule2 != null)
                                                {
                                                    if (MaxSurveyPreConditionRuleObjectsEqual.IsEqual(asaRule1, asaRule2))
                                                    {
                                                        Console.WriteLine("MaxSurveyPreConditionRules are Matched");
                                                    }
                                                    else
                                                    {
                                                        Console.WriteLine("MaxSurveyPreConditionRules are not Matched for the {0}", asaRule1.Id);
                                                    }
                                                }
                                            }
                                        }
                                        else
                                        {
                                            Console.WriteLine("MaxSurveyPreConditionRules are not Present");
                                        }
                                        if (solution1.ASARules.Count > 0 && solution1.ASARules.Count == solution2.ASARules.Count)
                                        {
                                            for (int l = 0; l < solution1.ASARules.Count; l++)
                                            {
                                                MaxSurveyRule rule1 = solution1.ASARules[l];
                                                MaxSurveyRule rule2 = solution2.ASARules.FirstOrDefault(r => r.Id == rule1.Id);

                                                if (rule1 != null && rule2 != null)
                                                {
                                                    if (MaxSurveyRuleObjectsEqual.IsEqual(rule1, rule2))
                                                    {
                                                        Console.WriteLine("MaxSurveyRules are Matched");
                                                    }
                                                    else
                                                    {
                                                        Console.WriteLine("MaxSurveyRules are not Matched for the {0}", rule1.Id);
                                                    }
                                                }
                                            }
                                        }
                                        else
                                        {
                                            Console.WriteLine("MaxSurveyRules are not Present");
                                        }
                                        if (solution1.PlanSurveys.Count > 0 && solution1.PlanSurveys.Count == solution2.PlanSurveys.Count)
                                        {
                                            for (int m = 0; m < solution1.PlanSurveys.Count; m++)
                                            {
                                                PlanSurvey plan1 = solution1.PlanSurveys[m];
                                                PlanSurvey plan2 = solution2.PlanSurveys.FirstOrDefault(p => p.Id == plan1.Id);

                                                if (plan1 != null && plan2 != null)
                                                {
                                                    if (PlanSurveyObjectsEqual.IsEqual(plan1, plan2))
                                                    {
                                                        Console.WriteLine("PlanSurveys are Matched");
                                                    }
                                                    else
                                                    {
                                                        Console.WriteLine("PlanSurveys are not Matched for the {0}", plan1.Id);
                                                    }
                                                }
                                            }
                                        }
                                        else
                                        {
                                            Console.WriteLine("PlanSurveys are not Present");
                                        }
                                        if (solution1.ObservatoryStation != null && solution2.ObservatoryStation != null)
                                        {
                                            if (ObservatoryStationObjectsEqual.IsEqual(solution1.ObservatoryStation, solution2.ObservatoryStation))
                                            {
                                                Console.WriteLine("ObservatoryStations are Matched");
                                            }
                                            else
                                            {
                                                Console.WriteLine("ObservatoryStations are not Matched");
                                            }
                                        }
                                        else
                                        {
                                            Console.WriteLine("ObservatoryStations are not present");
                                        }
                                    }
                                    else
                                    {
                                        Console.WriteLine("Solutions are not Matched for the {0}", solution1.Id);
                                    }
                                }
                            }
                            else
                            {
                                Console.WriteLine("Solutions are not Present");
                            }

                            if (run1.ShortSurveys.Count > 0 && run1.ShortSurveys.Count == run2.ShortSurveys.Count)
                            {
                                for (int s = 0; s < run1.ShortSurveys.Count; s++)
                                {
                                    ShortSurvey survey1 = run1.ShortSurveys[i];
                                    ShortSurvey survey2 = run2.ShortSurveys.FirstOrDefault(s => s.Id == survey1.Id);

                                    if (survey1 != null && survey2 != null)
                                    {
                                        if (ShortSurveyObjectsEqual.IsEqual(survey1, survey2))
                                        {
                                            Console.WriteLine("ShortSurveys are Matched");
                                        }
                                        else
                                        {
                                            Console.WriteLine("ShortSurveys are not Matched for the {0}", survey1.Id);
                                        }
                                    }

                                }
                            }
                            else
                            {
                                Console.WriteLine("ShortSurveys are not Present");
                            }
                            if (run1.RawSurveys.Count > 0 && run1.RawSurveys.Count > 0 == run2.RawSurveys.Count > 0)
                            {
                                for (int t = 0; t < run1.RawSurveys.Count; t++)
                                {
                                    RawSurvey rawsurvey1 = run1.RawSurveys[t];
                                    RawSurvey rawsurvey2 = run2.RawSurveys.FirstOrDefault(t => t.Id == rawsurvey1.Id);

                                    if (rawsurvey1 != null && rawsurvey2 != null)
                                    {
                                        if (RawSurveyObjectsEqual.IsEqual(rawsurvey1, rawsurvey2))
                                        {
                                            Console.WriteLine("RawSurveys are Matched");

                                            if (rawsurvey1.CorrectedSurvey != null && rawsurvey2.CorrectedSurvey != null)
                                            {
                                                if (CorrectedSurveyObjectsEqual.IsEqual(rawsurvey1.CorrectedSurvey, rawsurvey2.CorrectedSurvey))
                                                {
                                                    Console.WriteLine("CorrectedSurvey are Matched");
                                                    if (rawsurvey1.CorrectedSurvey.BgsDataPoints.Count > 0 && rawsurvey1.CorrectedSurvey.BgsDataPoints.Count == rawsurvey2.CorrectedSurvey.BgsDataPoints.Count)
                                                    {
                                                        for (int u = 0; u < rawsurvey1.CorrectedSurvey.BgsDataPoints.Count; u++)
                                                        {
                                                            BGSDataPoint bgs1 = rawsurvey1.CorrectedSurvey.BgsDataPoints[u];
                                                            BGSDataPoint bgs2 = rawsurvey2.CorrectedSurvey.BgsDataPoints.FirstOrDefault(b => b.Id == bgs1.Id);

                                                            if (bgs1 != null && bgs2 != null)
                                                            {
                                                                if (BGSDataPointObjectsEqual.IsEqual(bgs1, bgs2))
                                                                {
                                                                    Console.WriteLine("BgsDataPoints are Matched");
                                                                }
                                                                else
                                                                {
                                                                    Console.WriteLine("BgsDataPoints are Not Matched");
                                                                }
                                                            }
                                                        }
                                                    }

                                                    if (rawsurvey1.CorrectedSurvey.Values.Count > 0 && rawsurvey1.CorrectedSurvey.Values.Count == rawsurvey2.CorrectedSurvey.Values.Count)
                                                    {
                                                        for (int v = 0; v < rawsurvey1.CorrectedSurvey.Values.Count; v++)
                                                        {
                                                            CorrectedSurveyValues value1 = rawsurvey1.CorrectedSurvey.Values[v];
                                                            CorrectedSurveyValues value2 = rawsurvey2.CorrectedSurvey.Values.FirstOrDefault(v => v.Id == value1.Id || v.CalculationType == value1.CalculationType);

                                                            if (value1 != null && value2 != null)
                                                            {
                                                                if (CorrectedSurveyValuesObjectsEqual.IsEqual(value1, value2))
                                                                {
                                                                    Console.WriteLine("CorrectedSurveyValues are Matched");
                                                                }
                                                                else
                                                                {
                                                                    Console.WriteLine("CorrectedSurveyValues are not Matched");
                                                                }
                                                            }
                                                        }
                                                    }

                                                    if (rawsurvey1.CorrectedSurvey.UncertaintyValues.Count > 0 && rawsurvey1.CorrectedSurvey.UncertaintyValues.Count == rawsurvey2.CorrectedSurvey.UncertaintyValues.Count)
                                                    {
                                                        for (int w = 0; w < rawsurvey1.CorrectedSurvey.UncertaintyValues.Count; w++)
                                                        {
                                                            Uncertainty uncertainity1 = rawsurvey1.CorrectedSurvey.UncertaintyValues[w];
                                                            Uncertainty uncertainity2 = rawsurvey2.CorrectedSurvey.UncertaintyValues.FirstOrDefault(w => w.Id == uncertainity1.Id);

                                                            if (uncertainity1 != null && uncertainity2 != null)
                                                            {
                                                                if (UncertaintyObjectsEqual.IsEqual(uncertainity1, uncertainity2))
                                                                {
                                                                    Console.WriteLine("uncertainity are Matched");
                                                                }
                                                                else
                                                                {
                                                                    Console.WriteLine("uncertainity are not Matched");
                                                                }
                                                            }

                                                        }
                                                    }

                                                    if (rawsurvey1.CorrectedSurvey.MaxSurveyRuleSetResponse.Count > 0 && rawsurvey1.CorrectedSurvey.MaxSurveyRuleSetResponse.Count == rawsurvey2.CorrectedSurvey.MaxSurveyRuleSetResponse.Count)
                                                    {
                                                        for (int x = 0; x < rawsurvey1.CorrectedSurvey.MaxSurveyRuleSetResponse.Count; x++)
                                                        {
                                                            MaxSurveyRuleSetResponse res1 = rawsurvey1.CorrectedSurvey.MaxSurveyRuleSetResponse[x];
                                                            MaxSurveyRuleSetResponse res2 = rawsurvey2.CorrectedSurvey.MaxSurveyRuleSetResponse.FirstOrDefault(x => x.Id == res1.Id);

                                                            if (res1 != null && res2 != null)
                                                            {
                                                                if (MaxSurveyRuleSetResponseObjectsEqual.IsEqual(res1, res2))
                                                                {
                                                                    Console.WriteLine("MaxSurveyRuleSetResponse are Matched");

                                                                    if (res1.ActionResults.Count > 0 && res1.ActionResults.Count == res2.ActionResults.Count)
                                                                    {
                                                                        for (int y = 0; y < res1.ActionResults.Count; y++)
                                                                        {
                                                                            MaxSurveyActionResult result1 = res1.ActionResults[y];
                                                                            MaxSurveyActionResult result2 = res2.ActionResults.FirstOrDefault(y => y.Id == result1.Id);

                                                                            if (result1 != null && result2 != null)
                                                                            {
                                                                                if (MaxSurveyActionResultObjectsEqual.IsEqual(result1, result2))
                                                                                {
                                                                                    Console.WriteLine("MaxSurveyActionResult are Matched");
                                                                                }
                                                                                else
                                                                                {
                                                                                    Console.WriteLine("MaxSurveyActionResult are not Matched");
                                                                                }
                                                                            }
                                                                        }
                                                                    }

                                                                    if (res1.RulesResponse.Count > 0 && res1.RulesResponse.Count == res2.RulesResponse.Count)
                                                                    {
                                                                        for (int z = 0; z < res1.RulesResponse.Count; z++)
                                                                        {
                                                                            MaxSurveyRuleResponse response1 = res1.RulesResponse[z];
                                                                            MaxSurveyRuleResponse response2 = res2.RulesResponse.FirstOrDefault(z => z.Id == response1.Id);

                                                                            if (response1 != null && response2 != null)
                                                                            {
                                                                                if (MaxSurveyRuleResponseObjectsEqual.IsEqual(response1, response2))
                                                                                {
                                                                                    Console.WriteLine("MaxSurveyRuleResponse are Matched");
                                                                                }
                                                                                else
                                                                                {
                                                                                    Console.WriteLine("MaxSurveyRuleResponse are Matched");
                                                                                }
                                                                            }
                                                                        }
                                                                    }

                                                                }
                                                                else
                                                                {
                                                                    Console.WriteLine("MaxSurveyRuleSetResponse are not Matched");
                                                                }
                                                            }
                                                        }
                                                    }

                                                }
                                                else
                                                {
                                                    Console.WriteLine("CorrectedSurveys are not Matched");
                                                }

                                            }
                                        }
                                        else
                                        {
                                            Console.WriteLine("RawSurveys are not Matched for the {0}", rawsurvey1.Id);
                                        }
                                    }
                                }
                            }
                            else
                            {
                                Console.WriteLine("RawSurveys are not Present");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Runs are not matched for the {0}", run1.Id);
                        }

                    }
                }
                else
                {
                    Console.WriteLine("Runs are not Present");
                }
                if (MxsCloudWell.Waypoints.Count > 0 && MxsCloudWell.Waypoints.Count == MxsWell.Waypoints.Count)
                {
                    for (int a = 0; a < MxsCloudWell.Waypoints.Count; a++)
                    {
                        Waypoint waypoint1 = MxsCloudWell.Waypoints[a];
                        Waypoint waypoint2 = MxsWell.Waypoints.FirstOrDefault(a => a.Id == waypoint1.Id);

                        if (waypoint1 != null && waypoint2 != null)
                        {
                            if (WaypointObjectsEqual.IsEqual(waypoint1, waypoint2))
                            {
                                Console.WriteLine("Waypoints are Matched");
                            }
                            else
                            {
                                Console.WriteLine("Waypoints are not Matched");
                            }
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Waypoints are not Present");
                }
                if (MxsCloudWell.OdisseusToolCodeSections.Count > 0 && MxsCloudWell.OdisseusToolCodeSections.Count == MxsWell.OdisseusToolCodeSections.Count)
                {
                    for (int b = 0; b < MxsCloudWell.OdisseusToolCodeSections.Count; b++)
                    {
                        OdisseusToolCodeSection odisseus1 = MxsCloudWell.OdisseusToolCodeSections[b];
                        OdisseusToolCodeSection odisseus2 = MxsWell.OdisseusToolCodeSections.FirstOrDefault(b => b.Id == odisseus1.Id);

                        if (odisseus1 != null && odisseus2 != null)
                        {
                            if (OdisseusToolCodeSectionObjectsEqual.IsEqual(odisseus1, odisseus2))
                            {
                                Console.WriteLine("OdisseusToolCodeSection are Matched");
                            }
                            else
                            {
                                Console.WriteLine("OdisseusToolCodeSection are not Matched");
                            }
                        }
                    }
                }
                else
                {
                    Console.WriteLine("OdisseusToolCodeSections are not Present");
                }

            }
            else
            {
                Console.WriteLine("Well properties values are not matched");
            }
        }
    }
        
}
