using MaxSurvey.Agent.Common.Enums;
using MaxSurvey.Agent.Common.Helpers;
using MaxSurvey.Agent.Common.Constants;
using MaxSurvey.Agent.Common.Models.ASA;
using MaxSurvey.Agent.Common.Extensions;
using MaxSurvey.Agent.Common.Models.Surveys;
using MaxSurvey.Agent.Common.ModelsExtensions.RulesEngineExtensions;
using System.Collections.Generic;
using System;
using System.Linq;
using MaxSurvey.Agent.Common.Models;

namespace MaxSurvey.Agent.Common.Models
{
    public static class SolutionExtensions
    {
        public static bool SupportsPumpStatus(this Solution solution, MxSSurveyPumpStatus pumpStatus)
        {
            return (solution.AllowedPumpStatus & pumpStatus) == pumpStatus;
        }
        public static void SetUseIcarusGZ(this Solution solution)
        {
            if (!new List<MxSSolutionService> { MxSSolutionService.MFMCazIca, MxSSolutionService.MFMIFRCazIca, MxSSolutionService.MFMIIFRCazIca }.Contains(solution.Service))
            {
                solution.UseIcarusGz = false;
            }
        }
        public static void LoadDynamicQCValuesFromSolutionService(this Solution solution)
        {
            if (solution.Mode == MxSDynamicQCModes.BasicMode || solution.Mode == MxSDynamicQCModes.AdvancedMode)
            {
                LoadDefaultDynamicQCValueFromSolutionProperties(solution);
            }
        }
        public static void LoadDefaultDynamicQCValueFromSolutionProperties(this Solution solution)
        {
            MxSSolutionService service = solution.Service;
            switch (service)
            {
                case MxSSolutionService.MFM:
                    solution.MagneticReference = MxSMagneticModelType.BGGM;
                    if (solution.SolutionType == MxSSolutionType.LongCollar)
                    {
                        solution.AziType = MxSAzimuthTypeEnum.LongCollar;
                    }
                    else if (solution.SolutionType == MxSSolutionType.ShortCollar)
                    {
                        solution.AziType = MxSAzimuthTypeEnum.ShortCollar;
                    }
                    solution.MSA = MxSMSA.No;
                    break;
                case MxSSolutionService.MFMCaz:
                case MxSSolutionService.MFMCazIca:
                    solution.MagneticReference = MxSMagneticModelType.BGGM;
                    if (solution.CazandraSolution.ToString().Contains("L"))
                    {
                        solution.AziType = MxSAzimuthTypeEnum.LongCollar;
                    }
                    else if (solution.CazandraSolution.ToString().Contains("S"))
                    {
                        solution.AziType = MxSAzimuthTypeEnum.ShortCollar;
                    }
                    solution.MSA = MxSMSA.Yes;
                    break;
                case MxSSolutionService.MFMIca:
                    solution.MagneticReference = MxSMagneticModelType.BGGM;
                    if (solution.SolutionType == MxSSolutionType.LongCollar)
                    {
                        solution.AziType = MxSAzimuthTypeEnum.LongCollar;
                    }
                    else if (solution.SolutionType == MxSSolutionType.ShortCollar)
                    {
                        solution.AziType = MxSAzimuthTypeEnum.ShortCollar;
                    }
                    solution.MSA = MxSMSA.Yes;
                    break;
                case MxSSolutionService.MFMIFR:
                    solution.MagneticReference = MxSMagneticModelType.IFR1;
                    if (solution.SolutionType == MxSSolutionType.LongCollar)
                    {
                        solution.AziType = MxSAzimuthTypeEnum.LongCollar;
                    }
                    else if (solution.SolutionType == MxSSolutionType.ShortCollar)
                    {
                        solution.AziType = MxSAzimuthTypeEnum.ShortCollar;
                    }
                    solution.MSA = MxSMSA.No;
                    break;
                case MxSSolutionService.MFMIFRCaz:
                case MxSSolutionService.MFMIFRCazIca:
                    solution.MagneticReference = MxSMagneticModelType.IFR1;
                    if (solution.CazandraSolution.ToString().Contains("L"))
                    {
                        solution.AziType = MxSAzimuthTypeEnum.LongCollar;
                    }
                    else if (solution.CazandraSolution.ToString().Contains("S"))
                    {
                        solution.AziType = MxSAzimuthTypeEnum.ShortCollar;
                    }
                    solution.MSA = MxSMSA.Yes;
                    break;
                case MxSSolutionService.MFMIFRIca:
                    solution.MagneticReference = MxSMagneticModelType.IFR1;
                    if (solution.SolutionType == MxSSolutionType.LongCollar)
                    {
                        solution.AziType = MxSAzimuthTypeEnum.LongCollar;
                    }
                    else if (solution.SolutionType == MxSSolutionType.ShortCollar)
                    {
                        solution.AziType = MxSAzimuthTypeEnum.ShortCollar;
                    }
                    solution.MSA = MxSMSA.Yes;
                    break;
                case MxSSolutionService.MFMIIFR:
                    solution.MagneticReference = MxSMagneticModelType.IFR2;
                    if (solution.SolutionType == MxSSolutionType.LongCollar)
                    {
                        solution.AziType = MxSAzimuthTypeEnum.LongCollar;
                    }
                    else if (solution.SolutionType == MxSSolutionType.ShortCollar)
                    {
                        solution.AziType = MxSAzimuthTypeEnum.ShortCollar;
                    }
                    solution.MSA = MxSMSA.No;
                    break;
                case MxSSolutionService.MFMIIFRCaz:
                case MxSSolutionService.MFMIIFRCazIca:
                    solution.MagneticReference = MxSMagneticModelType.IFR2;
                    if (solution.CazandraSolution.ToString().Contains("L"))
                    {
                        solution.AziType = MxSAzimuthTypeEnum.LongCollar;
                    }
                    else if (solution.CazandraSolution.ToString().Contains("S"))
                    {
                        solution.AziType = MxSAzimuthTypeEnum.ShortCollar;
                    }
                    solution.MSA = MxSMSA.Yes;
                    break;
                case MxSSolutionService.MFMIIFRIca:
                    solution.MagneticReference = MxSMagneticModelType.IFR2;
                    if (solution.SolutionType == MxSSolutionType.LongCollar)
                    {
                        solution.AziType = MxSAzimuthTypeEnum.LongCollar;
                    }
                    else if (solution.SolutionType == MxSSolutionType.ShortCollar)
                    {
                        solution.AziType = MxSAzimuthTypeEnum.ShortCollar;
                    }
                    solution.MSA = MxSMSA.Yes;
                    break;
                default:
                    return;
            }
        }
        public static void ReadDynamicQCValuesFromXML(this Solution solution)
        {
            //TODO - Kiran - Need to be in a different class
            //todo: from Lijun why not use automapper for the below logic
            DynamicQCInputParameters dynamicQCParameters = DynamicQCParameterHelper.GetDynamicQCParamters(solution.MagneticReference, solution.AziType, solution.MSA);
            solution.IPMToolCode = dynamicQCParameters.IPMToolCode;
            solution.DGxyz = dynamicQCParameters.DGxyz;
            solution.DBxyz = dynamicQCParameters.DBxyz;
            solution.DBzMod = dynamicQCParameters.DBzMod;
            solution.DEC = dynamicQCParameters.DEC;
            solution.DBH = dynamicQCParameters.DBH;
            solution.DDipe = dynamicQCParameters.DDipe;
            solution.DBe = dynamicQCParameters.DBe;
            solution.Sxy = dynamicQCParameters.Sxy;
            solution.DBNoise = dynamicQCParameters.DBNoise;
            solution.DDipNoise = dynamicQCParameters.DDipNoise;
        }
        public static void FillDefaultDynamicQCParameter(this Solution solution)
        {
            solution.MagneticReference = MxSMagneticModelType.BGGM;
            solution.Mode = MxSDynamicQCModes.BasicMode;
            solution.Sigma = 2;
            solution.AziType = MxSAzimuthTypeEnum.LongCollar;
            solution.MSA = MxSMSA.No;
            solution.RunDynamicQC = false;
            //rick; values taken from the client RunSolutionPropertiesViewModel method AddSolution.
            solution.SolutionType = MxSSolutionType.ShortCollar;
            solution.QCType = MxSQCType.Static;
            solution.IsQCTypeEnabled = true;
            solution.InclinationSolution = MxSInclinationSolutionType.Raw;
            solution.StartTime = DateTime.Now;
            solution.EndTime = DateTime.Now;
            solution.IcarusStationsCount = 9;
            solution.ConsecutiveStation = 9;
            solution.Service = MxSSolutionService.MFM;
            solution.CazandraSolution = MxSCazandraSolution.AzimuthLongCollarMavRaw;
            solution.IcarusSolution = MxSIcarusSolution.RAW;
            solution.TheoreticGravity = 1;
        }
        public static void AddMaxSurveyRule(this Solution solution, MaxSurveyRule rule)
        {
            rule.Solution = solution;
            MaxSurveyPreConditionRule nonePreConditionRule = solution.ASAPreconditionRules.FirstOrDefault(p => p.RuleName.Equals("None"));
            if (nonePreConditionRule == null)
            {
                AddMaxSurveyPreConditionRule(solution, new MaxSurveyPreConditionRule() { RuleName = "None", LHS = "1", Operator = MxSOperatorsEnum.Equals, RHS = "1", IsValidRule = true });
            }
            if (rule.PreConditionRule == null)
            {
                rule.PreConditionRule = solution.ASAPreconditionRules.FirstOrDefault(p => p.RuleName.Equals("None"));
            }
            solution.ASARules.Add(rule);
        }
        public static void AddMaxSurveyPreConditionRule(this Solution solution, MaxSurveyPreConditionRule rule)
        {
            rule.Solution = solution;
            solution.ASAPreconditionRules.Add(rule);
        }
        public static bool IsDepthInRange(this Solution solution, double depth)
        {
            return depth >= solution.StartDepth && depth < solution.EndDepth;
        }
        public static void CopyRules(this Solution solution, Solution solutionToCopy)
        {
            Dictionary<Guid, Guid> preConditionIds = new Dictionary<Guid, Guid>();
            foreach (var asaRule in solutionToCopy.ASAPreconditionRules)
            {
                var asaRuleToCopy = new MaxSurveyPreConditionRule(asaRule);
                asaRuleToCopy.Solution = solution;
                solution.ASAPreconditionRules.Add(asaRuleToCopy);
                preConditionIds.Add(asaRule.PreConditionMapId, asaRuleToCopy.Id);
            }

            foreach (var asaRule in solutionToCopy.ASARules)
            {
                var asaRuleToCopy = new MaxSurveyRule(asaRule) { Solution = solution };
                if (preConditionIds.ContainsKey(asaRule.PreConditionMapId))
                {
                    asaRuleToCopy.PreConditionRule = solution.ASAPreconditionRules.FirstOrDefault(p => p.Id == preConditionIds[asaRule.PreConditionMapId]);
                }
                else
                {
                    asaRuleToCopy.PreConditionRule = null;
                }

                solution.ASARules.Add(asaRuleToCopy);
            }
        }
        public static void AddForeignKey(this Solution solut, Run run)
        {          
            if (run.Solutions.Any() && run.Solutions.Count > 0)
            {
                foreach (var solution in run.Solutions)
                {
                    solution.RunId = run.Id;
                    if (solution.ASAPreconditionRules.Any() && solution.ASAPreconditionRules.Count > 0)
                    {
                        foreach (var rule in solution.ASAPreconditionRules)
                        {
                            rule.AddForeignKey(solution);
                        }
                    }
                    if (solution.ASARules.Any() && solution.ASARules.Count > 0)
                    {
                        foreach (var asarule in solution.ASARules)
                        {
                            asarule.AddForeignKey(solution);
                        }
                    }
                    if (solution.ObservatoryStation != null)
                    {
                        solution.ObservatoryStationId = solution.ObservatoryStation.Id;
                    }
                    if (solution.PlanSurveys.Any() && solution.PlanSurveys.Count > 0)
                    {
                        foreach (var plansurvey in solution.PlanSurveys)
                        {
                            plansurvey.AddForeignKey(solution);
                        }
                    }
                }
            }
        }
    }
}
