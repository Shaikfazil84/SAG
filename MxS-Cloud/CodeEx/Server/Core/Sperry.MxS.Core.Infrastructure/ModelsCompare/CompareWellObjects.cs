using Microsoft.AspNetCore.Http;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.ASA;
using Sperry.MxS.Core.Common.Models.Odisseus;
using Sperry.MxS.Core.Common.Models.Surveys;

namespace Sperry.MxS.Core.Infrastructure.ModelsCompare
{
    public static class CompareWellObjects
    {
        public static void CompareAndUpdateBaseProperties(this Well newWell, Well existingWell, string email)
        {
            if (existingWell == null)
            {
                newWell.UpdateBaseProperties(email, true);
            }
            else
            {
                newWell.UpdateBaseProperties(email);
                //Run
                foreach (Run newRun in newWell.Runs)
                {
                    Run existingRun = existingWell.Runs.FirstOrDefault(r => r.Id == newRun.Id);
                    if (existingRun != null)
                    {
                        if (!RunObjectsEqual.IsEqual(newRun, existingRun))
                        {
                            newRun.UpdateBaseProperties(email);
                        }

                        // Solution
                        foreach (Solution newSolution in newRun.Solutions)
                        {
                            Solution existingSolution = existingRun?.Solutions.FirstOrDefault(s => s.Id == newSolution.Id);
                            if (existingSolution != null)
                            {
                                if (!SolutionObjectsEqual.IsEqual(newSolution, existingSolution))
                                {
                                    newSolution.UpdateBaseProperties(email);
                                }

                                //MaxSurveyRule
                                foreach (MaxSurveyRule newMxSRule in newSolution.ASARules)
                                {
                                    MaxSurveyRule existingMxSRule = existingSolution.ASARules.FirstOrDefault(r => r.Id == newMxSRule.Id);
                                    if (existingMxSRule != null)
                                    {
                                        if (!MaxSurveyRuleObjectsEqual.IsEqual(newMxSRule, existingMxSRule))
                                        {
                                            newMxSRule.UpdateBaseProperties(email);
                                        }

                                        //MaxSurveyPreConditionRule
                                        if (newMxSRule.PreConditionRule != null && existingMxSRule.PreConditionRule != null)
                                        {
                                            if (MaxSurveyPreConditionRuleObjectsEqual.IsEqual(newMxSRule.PreConditionRule, existingMxSRule.PreConditionRule))
                                            {
                                                newMxSRule.PreConditionRule.UpdateBaseProperties(email);
                                            }
                                        }
                                        else { newMxSRule.PreConditionRule?.UpdateBaseProperties(email, true); }
                                    }
                                    else { newMxSRule.UpdateBaseProperties(email, true); }
                                }

                                //MaxSurveyPreConditionRule
                                foreach (MaxSurveyPreConditionRule newMxSPreConditionRule in newSolution.ASAPreconditionRules)
                                {
                                    MaxSurveyPreConditionRule existingMxSPreConditionRule = existingSolution.ASAPreconditionRules.FirstOrDefault(p => p.Id == newMxSPreConditionRule.Id);
                                    if (existingMxSPreConditionRule != null)
                                    {
                                        if (MaxSurveyPreConditionRuleObjectsEqual.IsEqual(newMxSPreConditionRule, existingMxSPreConditionRule))
                                        {
                                            newMxSPreConditionRule.UpdateBaseProperties(email);
                                        }
                                    }
                                    else { newMxSPreConditionRule.UpdateBaseProperties(email, true); }
                                }

                                // PlanSurvey
                                foreach (PlanSurvey newPlanSurvey in newSolution.PlanSurveys)
                                {
                                    PlanSurvey existingPlanSurvey = existingSolution.PlanSurveys.FirstOrDefault(p => p.Id == newPlanSurvey.Id);
                                    if (existingPlanSurvey != null)
                                    {
                                        if (!PlanSurveyObjectsEqual.IsEqual(newPlanSurvey, existingPlanSurvey))
                                        {
                                            newPlanSurvey.UpdateBaseProperties(email);
                                        }
                                    }
                                    else { newPlanSurvey.UpdateBaseProperties(email, true); }
                                }

                                // ObservatoryStation
                                if (existingSolution.ObservatoryStation != null && existingSolution.ObservatoryStation != null)
                                {
                                    if (!ObservatoryStationObjectsEqual.IsEqual(newSolution.ObservatoryStation, existingSolution.ObservatoryStation))
                                    {
                                        newSolution.ObservatoryStation.UpdateBaseProperties(email);
                                    }
                                }
                                else { newSolution.ObservatoryStation?.UpdateBaseProperties(email, true); }
                            }
                            else { newRun.UpdateBaseProperties(email, true); }
                        }

                        //RawSurvey
                        foreach (RawSurvey newRawSurvey in newRun.RawSurveys)
                        {
                            RawSurvey existingRawSurvey = existingRun.RawSurveys.FirstOrDefault(r => r.Id == newRawSurvey.Id);
                            if (existingRawSurvey != null)
                            {
                                if (!RawSurveyObjectsEqual.IsEqual(newRawSurvey, existingRawSurvey))
                                {
                                    newRawSurvey.UpdateBaseProperties(email);
                                }

                                //CorrectedSurvey
                                CorrectedSurvey existingCorrectedSurvey = existingRawSurvey.CorrectedSurvey;
                                if(existingCorrectedSurvey != null)
                                {
                                    if (newRawSurvey.CorrectedSurvey != null && existingCorrectedSurvey != null)
                                    {
                                        if (!CorrectedSurveyObjectsEqual.IsEqual(newRawSurvey.CorrectedSurvey, existingCorrectedSurvey))
                                        {
                                            newRawSurvey.CorrectedSurvey.UpdateBaseProperties(email);
                                        }
                                    }
                                    else { newRawSurvey.CorrectedSurvey?.UpdateBaseProperties(email, true); }

                                    //BGSDataPoint
                                    foreach (BGSDataPoint newBGS in existingCorrectedSurvey.BgsDataPoints)
                                    {
                                        BGSDataPoint existingBGS = existingCorrectedSurvey.BgsDataPoints.FirstOrDefault(b => b.Id == newBGS.Id);
                                        if (existingBGS != null)
                                        {
                                            if (!BGSDataPointObjectsEqual.IsEqual(newBGS, existingBGS))
                                            {
                                                newBGS.UpdateBaseProperties(email);
                                            }
                                        }
                                        else { newBGS.UpdateBaseProperties(email, true); }
                                    }

                                    //MaxSurveyRuleSetResponse
                                    if (newRawSurvey.CorrectedSurvey?.RuleSetResponse != null && existingCorrectedSurvey.RuleSetResponse != null)
                                    {
                                        if (!MaxSurveyRuleSetResponseObjectsEqual.IsEqual(newRawSurvey.CorrectedSurvey?.RuleSetResponse, existingCorrectedSurvey.RuleSetResponse))
                                        {
                                            newRawSurvey.CorrectedSurvey.RuleSetResponse.UpdateBaseProperties(email);
                                        }
                                    }
                                    else { newRawSurvey.CorrectedSurvey?.RuleSetResponse?.UpdateBaseProperties(email, true); }

                                    foreach (MaxSurveyRuleSetResponse newMxSRuleSetResponse in newRawSurvey?.CorrectedSurvey?.MaxSurveyRuleSetResponse)
                                    {
                                        MaxSurveyRuleSetResponse existingMxSRuleSetResponse = existingCorrectedSurvey.MaxSurveyRuleSetResponse.FirstOrDefault(r => r.Id == newMxSRuleSetResponse.Id);
                                        if (existingMxSRuleSetResponse != null)
                                        {
                                            if (!MaxSurveyRuleSetResponseObjectsEqual.IsEqual(newMxSRuleSetResponse, existingMxSRuleSetResponse))
                                            {
                                                newMxSRuleSetResponse.UpdateBaseProperties(email);
                                            }
                                        }
                                        else { newMxSRuleSetResponse.UpdateBaseProperties(email, true); }

                                        //MaxSurveyRuleResponse
                                        foreach (MaxSurveyRuleResponse newMxSRuleResponse in newMxSRuleSetResponse.RulesResponse)
                                        {
                                            MaxSurveyRuleResponse existingMxSRuleResponse = existingMxSRuleSetResponse.RulesResponse.FirstOrDefault(r => r.Id == newMxSRuleResponse.Id);
                                            if (existingMxSRuleResponse != null)
                                            {
                                                if (!MaxSurveyRuleResponseObjectsEqual.IsEqual(newMxSRuleResponse, existingMxSRuleResponse))
                                                {
                                                    newMxSRuleResponse.UpdateBaseProperties(email);
                                                }
                                            }
                                            else { newMxSRuleResponse.UpdateBaseProperties(email, true); }
                                        }

                                        //MaxSurveyActionResult
                                        foreach (MaxSurveyActionResult newMxSActionResult in newMxSRuleSetResponse.ActionResults)
                                        {
                                            MaxSurveyActionResult existingMxSActionResult = existingMxSRuleSetResponse.ActionResults.FirstOrDefault(r => r.Id == newMxSActionResult.Id);
                                            if (existingMxSActionResult != null)
                                            {
                                                if (!MaxSurveyActionResultObjectsEqual.IsEqual(newMxSActionResult, existingMxSActionResult))
                                                {
                                                    newMxSActionResult.UpdateBaseProperties(email);
                                                }
                                            }
                                            else { newMxSActionResult.UpdateBaseProperties(email, true); }
                                        }
                                    }

                                    //CorrectedSurveyValues 
                                    foreach (CorrectedSurveyValues newValue in newRawSurvey.CorrectedSurvey?.Values)
                                    {
                                        CorrectedSurveyValues existingValue = existingCorrectedSurvey.Values.FirstOrDefault(r => r.CalculationType == newValue.CalculationType);
                                        if (existingValue != null)
                                        {
                                            if (!CorrectedSurveyValuesObjectsEqual.IsEqual(newValue, existingValue))
                                            {
                                                newValue.UpdateBaseProperties(email);
                                            }
                                        }
                                        else { newValue.UpdateBaseProperties(email, true); }
                                    }

                                    //Uncertainty
                                    foreach (Uncertainty newUncertainty in newRawSurvey.CorrectedSurvey?.UncertaintyValues)
                                    {
                                        Uncertainty existingUncertainty = existingCorrectedSurvey.UncertaintyValues.FirstOrDefault(u => u.Id == newUncertainty.Id);
                                        if (existingUncertainty != null)
                                        {
                                            if (!UncertaintyObjectsEqual.IsEqual(newUncertainty, existingUncertainty))
                                            {
                                                newUncertainty.UpdateBaseProperties(email);
                                            }
                                        }
                                        else { newUncertainty.UpdateBaseProperties(email, true); }
                                    }
                                }
                            }
                            else { newRawSurvey.UpdateBaseProperties(email, true); }

                        }

                        //ShortSurvey
                        foreach (ShortSurvey newShortSurvey in newRun.ShortSurveys)
                        {
                            ShortSurvey existingShortSurvey = existingRun.ShortSurveys.FirstOrDefault(s => s.Id == existingRun.Id);
                            if (existingShortSurvey != null)
                            {
                                if (!ShortSurveyObjectsEqual.IsEqual(newShortSurvey, existingShortSurvey))
                                {
                                    newShortSurvey.UpdateBaseProperties(email);
                                }
                            }
                            else { newShortSurvey.UpdateBaseProperties(email, true); }
                        }
                    }
                    else { newRun.UpdateBaseProperties(email, true); }

                }

                //Waypoint
                foreach (Waypoint newWaypoint in newWell.Waypoints)
                {
                    Waypoint existingWaypoint = existingWell.Waypoints.FirstOrDefault(w => w.Id == newWaypoint.Id);
                    if (existingWaypoint != null)
                    {
                        if (!WaypointObjectsEqual.IsEqual(newWaypoint, existingWaypoint))
                        {
                            newWaypoint.UpdateBaseProperties(email);
                        }
                    }
                    else
                    {
                        newWaypoint.UpdateBaseProperties(email, true);
                    }
                }

                //OdisseusToolCodeSection
                foreach (OdisseusToolCodeSection newToolCodeSection in newWell.OdisseusToolCodeSections)
                {
                    OdisseusToolCodeSection existingToolCodeSection = existingWell.OdisseusToolCodeSections.FirstOrDefault(o => o.Id == newToolCodeSection.Id);
                    if (existingToolCodeSection != null)
                    {
                        if (!OdisseusToolCodeSectionObjectsEqual.IsEqual(newToolCodeSection, existingToolCodeSection))
                        {
                            newToolCodeSection.UpdateBaseProperties(email);
                        }
                    }
                    else
                    {
                        newToolCodeSection.UpdateBaseProperties(email, true);
                    }
                }
            }
        }
    }

}
