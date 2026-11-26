
using Sperry.MxS.Core.Common.ASAActions;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.ASA;
using Sperry.MxS.Core.Common.Models.RulesEngine;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Utilities;
using Sperry.MxS.DataProvider.Common.Interfaces.ASA;
using Sperry.MxS.DataProvider.Common.Interfaces.IRulesEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.DataProvider.Services.ASAService
{
    public class MxSASAEngine : IMxSASAEngine
    {
        private IMxSRulesEngineSessionManager? _sessionManager = null;

        private readonly IMxSRulesEngineSessionManagerProvider _sessionManagerProvider = null;

        private readonly IMxSASAParameter? _asaParameter = null;

        private Dictionary<Guid, IMxSRulesEngine> _solutionToRulesEngine = new Dictionary<Guid, IMxSRulesEngine>();

        private Dictionary<Guid, Dictionary<string, PropertyInfo>> _solutionToParameterProperties = new Dictionary<Guid, Dictionary<string, PropertyInfo>>();

        private const string PARAMETERPREVFORMAT = ":PREV";

        private const string ExpressionFormat = "[{0}]";

        public IMxSRulesEngineSessionManager? SessionManager => _sessionManager;

        public MxSASAEngine(IMxSRulesEngineSessionManagerProvider sessionManagerProvider, IMxSASAParameter asaParameter)
        {
            _sessionManagerProvider = sessionManagerProvider;
            _asaParameter = asaParameter;
        }

        public void CreateSessionManager(Guid wellId, SessionExpiredEvent expiredEventHandler, SessionNotValidEvent notValidEventHandler)
        {
            lock (_sessionManagerProvider)
            {
                _sessionManagerProvider.CreateSessionManager(wellId, expiredEventHandler, notValidEventHandler);
                _sessionManager = _sessionManagerProvider.GetSessionManager(wellId);
            }
        }

        public bool StartSessionManager(int sessionCount)
        {
            if (_sessionManager != null)
            {
                _sessionManager.StartSession(sessionCount);
                return true;
            }

            return false;
        }

        public bool SetupRulesEngine(Solution solution, bool overwrite = true)
        {
            if (_solutionToRulesEngine.ContainsKey(solution.Id))
            {
                if (!overwrite)
                {
                    return true;
                }

                _solutionToRulesEngine.Remove(solution.Id);
            }

            _solutionToRulesEngine.Add(solution.Id, GetRulesEngine(solution));
            if (_solutionToParameterProperties.ContainsKey(solution.Id))
            {
                _solutionToParameterProperties.Remove(solution.Id);
            }

            _solutionToParameterProperties.Add(solution.Id, GetParameterMetaData(_solutionToRulesEngine[solution.Id]));
            return true;
        }

        public MaxSurveyRuleSetResponse RunRulesEngine(CorrectedSurvey previousSurvey, ref CorrectedSurvey correctedSurvey, ref Well well)
        {
            //IL_0181: Unknown result type (might be due to invalid IL or missing references)
            //IL_0186: Unknown result type (might be due to invalid IL or missing references)
            if (correctedSurvey != null && previousSurvey != null && correctedSurvey.Solution != null && correctedSurvey.Run.Well.ASAMode != 0)
            {
                if (_solutionToRulesEngine.ContainsKey(correctedSurvey.Solution.Id))
                {
                    List<object> inputsForAction = new List<object>
                            {
                                correctedSurvey,
                                correctedSurvey.Run,
                                correctedSurvey.Solution,
                                correctedSurvey.Run.Well,
                                new DerivedSurveyValues(correctedSurvey)
                            };
                    List<object> prevObjectsForAction = null;
                    if (previousSurvey != null)
                    {
                        prevObjectsForAction = new List<object>
                                {
                                    previousSurvey,
                                    previousSurvey.Run,
                                    previousSurvey.Solution,
                                    previousSurvey.Run.Well,
                                    new DerivedSurveyValues(previousSurvey)
                                };
                    }

                    Dictionary<string, object> parametersForRules = GetParametersForRules(correctedSurvey.Solution.Id, inputsForAction, prevObjectsForAction);
                    bool flag = IsRunASASimulationMode(well);
                    RuleSetResponse val = null;
                    if (flag)
                    {
                        val = _solutionToRulesEngine[correctedSurvey.Solution.Id].RunRulesEngine(flag, parametersForRules, ref inputsForAction);
                        MaxSurveyRuleSetResponse maxSurveyRuleSetResponse = UpdateEvaluatedExpression(val, parametersForRules, correctedSurvey.Run.Well.UnitSystem);
                        well.ASAPendingSessionCount = 0;
                        CorrectedSurvey obj = correctedSurvey;
                        int aSAStatusEnum;
                        if (well.ASAStatusEnum == MxSASAStatusEnum.NA)
                        {
                            Type typeFromHandle = typeof(MxSASAStatusEnum);
                            MxSRuleResultEnum? result = maxSurveyRuleSetResponse.Result;
                            //aSAStatusEnum = (int)(ASAStatusEnum)Enum.Parse(typeFromHandle, ((object)(RuleResultEnum)(ref result)).ToString());
                            // Changed by Suhail
                            aSAStatusEnum = (int)(MxSASAStatusEnum)Enum.Parse(typeFromHandle, ((MxSRuleResultEnum)result).ToString());
                        }
                        else
                        {
                            aSAStatusEnum = (int)well.ASAStatusEnum;
                        }

                        obj.ASAStatusEnum = (MxSASAStatusEnum)aSAStatusEnum;
                        correctedSurvey.ASAMode = well.ASAMode;
                        if (well.ASAMode == MxSASAModeEnum.Simulation)
                        {
                            UpdateASAStatus(maxSurveyRuleSetResponse, isSessionExpired: false, ref well);
                        }

                        return maxSurveyRuleSetResponse;
                    }

                    if (_sessionManager != null)
                    {
                        val = _sessionManager.RunActionInSession(_solutionToRulesEngine[correctedSurvey.Solution.Id], flag, parametersForRules, ref inputsForAction);
                        MaxSurveyRuleSetResponse maxSurveyRuleSetResponse2 = UpdateEvaluatedExpression(val, parametersForRules, correctedSurvey.Run.Well.UnitSystem);
                        well.ASAPendingSessionCount = _sessionManager.ASAPendingSessionCount;
                        correctedSurvey.ASAMode = well.ASAMode;
                        UpdateASAStatus(maxSurveyRuleSetResponse2, _sessionManager.IsSessionExpired, ref well);
                        correctedSurvey.ASAStatusEnum = well.ASAStatusEnum;
                        return maxSurveyRuleSetResponse2;
                    }
                }
            }
            else if (well.ASAMode == MxSASAModeEnum.OFF)
            {
                UpdateASAStatus(null, isSessionExpired: false, ref well);
            }

            return new MaxSurveyRuleSetResponse
            {
                //Result = (RuleResultEnum)0,
                Result = 0,
                Message = ""
            };
        }

        private IMxSRulesEngine GetRulesEngine(Solution solution)
        {
            //TODO: Use service locator to get the rules engine.
            IMxSRulesEngine rulesEngine = new MxSRulesEngine();

            if (solution.ASARules != null)
            {
                List<MaxSurveyRule> maxsurveyRules = solution.ASARules;//.Where(rule => rule.State != State.Deleted);
                foreach (MaxSurveyRule rule in maxsurveyRules)
                {
                    //TODO: Suhail - Removed TypeConverter
                    //Rule mappedRule = TypeConverter.DynamicMap<Rule>(rule);
                    Rule mappedRule = rule.MapMxSRuleToRule();
                    rulesEngine.AddRule(mappedRule, rule.PreConditionRule != null && !rule.PreConditionRule.RuleName.Equals("None") ? mappedRule.PreConditionRule : null); //The argument needs to be separate as ASA using MaxSurveyRule class and Rules Engine uses Rule class.
                }
            }
            if (solution.AsaPassActions != null)
            {
                foreach (IMxSEngineAction action in solution.AsaPassActions)
                {
                    rulesEngine.AddPassAction(action);
                }
            }

            if (solution.AsaFailActions != null)
            {
                foreach (IMxSEngineAction action in solution.AsaFailActions)
                {
                    rulesEngine.AddPassAction(action);
                }
            }

            //TODO: Once the UI is provided to add actions this list needs to be retrieved at run time using MEF.

            rulesEngine.AddPassAction(new ASAResultAction());
            rulesEngine.AddPassAction(new ASASurveyTypeAction());

            rulesEngine.AddFailAction(new ASAResultAction());

            return rulesEngine;
        }

        private Dictionary<string, PropertyInfo> GetParameterMetaData(IMxSRulesEngine rulesEngine)
        {
            Dictionary<string, PropertyInfo> propertyMetaData = new Dictionary<string, PropertyInfo>();
            List<string> parameterNames = rulesEngine.GetParameters();
            foreach (string parameterName in parameterNames)
            {
                PropertyInfo pinfo = _asaParameter.GetParameterPropertyInfo(parameterName);
                if (pinfo != null)
                {
                    propertyMetaData.Add(parameterName, pinfo);
                }
            }
            return propertyMetaData;
        }

        public bool RemoveRulesEngine(Guid solutionId)
        {
            if (_solutionToParameterProperties.ContainsKey(solutionId))
            {
                _solutionToParameterProperties.Remove(solutionId);
            }

            if (_solutionToRulesEngine.ContainsKey(solutionId))
            {
                _solutionToRulesEngine.Remove(solutionId);
                return true;
            }
            return false;
        }

        public bool StopSessionManager()
        {
            if (_sessionManager != null)
            {
                _sessionManager.StopSession();
                return true;
            }
            return false;
        }

        private bool IsRunASASimulationMode(Well well)
        {
            if (well.ASAMode == MxSASAModeEnum.Simulation)
            {
                return true;
            }

            if (well.ASAMode == MxSASAModeEnum.Live)
            {
                if (well.ASAStatusEnum == MxSASAStatusEnum.SuspendedASAFailed || well.ASAStatusEnum == MxSASAStatusEnum.SuspendedSessionExpired || well.ASAStatusEnum == MxSASAStatusEnum.SuspendedWellNotPinned || well.ASAStatusEnum == MxSASAStatusEnum.Fail)
                {
                    return true;
                }
                return false;
            }
            return true;
        }

        private void UpdateASAStatus(MaxSurveyRuleSetResponse rulesetResponse, bool isSessionExpired, ref Well currentwell)
        {
            //IL_001d: Unknown result type (might be due to invalid IL or missing references)
            //IL_0022: Unknown result type (might be due to invalid IL or missing references)
            //IL_006c: Unknown result type (might be due to invalid IL or missing references)
            //IL_0072: Invalid comparison between Unknown and I4
            //IL_0088: Unknown result type (might be due to invalid IL or missing references)
            //IL_008e: Invalid comparison between Unknown and I4
            //IL_00a4: Unknown result type (might be due to invalid IL or missing references)
            //IL_00aa: Invalid comparison between Unknown and I4
            //IL_00c0: Unknown result type (might be due to invalid IL or missing references)
            //IL_00c6: Invalid comparison between Unknown and I4
            if (currentwell.ASAMode == MxSASAModeEnum.Simulation)
            {
                Well obj = currentwell;
                Type typeFromHandle = typeof(MxSASAStatusEnum);
                MxSRuleResultEnum? result = rulesetResponse.Result;
                //obj.ASAStatusEnum = (ASAStatusEnum)Enum.Parse(typeFromHandle, ((object)(RuleResultEnum)(ref result)).ToString());
                // Changed by Suhail
                obj.ASAStatusEnum = (MxSASAStatusEnum)Enum.Parse(typeFromHandle, ((MxSRuleResultEnum)result).ToString());
            }
            else if (currentwell.ASAMode == MxSASAModeEnum.Live)
            {
                if (isSessionExpired)
                {
                    currentwell.ASAStatusEnum = MxSASAStatusEnum.SuspendedSessionExpired;
                }
                else if ((int)rulesetResponse.Result == 1)
                {
                    currentwell.ASAStatusEnum = MxSASAStatusEnum.Pass;
                }
                else if ((int)rulesetResponse.Result == 2)
                {
                    currentwell.ASAStatusEnum = MxSASAStatusEnum.SuspendedASAFailed;
                }
                else if ((int)rulesetResponse.Result == 0)
                {
                    currentwell.ASAStatusEnum = MxSASAStatusEnum.NotExecuted;
                }
                else if ((int)rulesetResponse.Result == 3)
                {
                    currentwell.ASAStatusEnum = MxSASAStatusEnum.PreConditionFalse;
                }
            }
            else if (currentwell.ASAMode == MxSASAModeEnum.OFF)
            {
                currentwell.ASAStatusEnum = MxSASAStatusEnum.NA;
            }
        }

        private MaxSurveyRuleSetResponse UpdateEvaluatedExpression(RuleSetResponse rulesetResponse, Dictionary<string, object> parameters, MxSUnitSystemEnum unitSystem)
        {
            MaxSurveyRuleSetResponse maxSurveyRuleSetResponse = null;
            if (rulesetResponse != null)
            {
                maxSurveyRuleSetResponse = rulesetResponse.MapRuleSetToMxSRuleSetResponse();
                Dictionary<string, object> displayParameterValues = GetDisplayParameterValues(parameters, unitSystem);
                foreach (MaxSurveyRuleResponse item in maxSurveyRuleSetResponse.RulesResponse)
                {
                    item.EvaluatedRuleExpression = GetEvaluatedExpression(item.RuleExpression, displayParameterValues);
                    item.EvaluatedRuleExpression = ConvertConstantsToDisplayUnits(item.RuleExpression, item.EvaluatedRuleExpression, MxSUnitSystemEnum.English, unitSystem);
                    item.Unit = GetUnitNameFromExpressionParameter(item.RuleExpression, unitSystem);
                    if (!string.IsNullOrEmpty(item.PreConditionExpression))
                    {
                        item.EvaluatedPreConditionExpression = GetEvaluatedExpression(item.PreConditionExpression, displayParameterValues);
                        item.EvaluatedPreConditionExpression = ConvertConstantsToDisplayUnits(item.PreConditionExpression, item.EvaluatedPreConditionExpression, MxSUnitSystemEnum.English, unitSystem);
                        item.PreConditionUnit = GetUnitNameFromExpressionParameter(item.PreConditionExpression, unitSystem);
                    }
                }
            }
            return maxSurveyRuleSetResponse;
        }

        private string ConvertConstantsToDisplayUnits(string originalExpression, string evaluatedExpression, MxSUnitSystemEnum sourceUnitSystem, MxSUnitSystemEnum targetUnitSystem)
        {
            if (string.IsNullOrEmpty(evaluatedExpression))
            {
                return string.Empty;
            }

            if (targetUnitSystem == sourceUnitSystem)
            {
                return evaluatedExpression;
            }

            MxSFormatType formatType = GetFormatType(evaluatedExpression, originalExpression);
            if (formatType != 0)
            {
                List<string> parametersFromExpression = _asaParameter.GetParametersFromExpression(evaluatedExpression);
                foreach (string item in parametersFromExpression)
                {
                    double result = double.MinValue;
                    if (double.TryParse(item, out result))
                    {
                        result = UnitConverter.Convert(sourceUnitSystem, targetUnitSystem, result, formatType);
                        int precision = FormatHelper.GetPrecision(formatType, targetUnitSystem).Precision;
                        evaluatedExpression = evaluatedExpression.Replace("[" + item + "]", "[" + FormatHelper.GetRoundValueByPrecision(result, precision).ToString("0.".PadRight(precision + 2, '0')) + "]");
                    }
                }
            }
            return evaluatedExpression;
        }

        private MxSFormatType GetFormatType(string expression, string otherExpression)
        {
            MxSFormatType formatTypeFromExpressionParameter = _asaParameter.GetFormatTypeFromExpressionParameter(expression);
            if (formatTypeFromExpressionParameter == MxSFormatType.Null)
            {
                return _asaParameter.GetFormatTypeFromExpressionParameter(otherExpression);
            }
            return formatTypeFromExpressionParameter;
        }

        private string GetEvaluatedExpression(string ruleExpression, Dictionary<string, object> parameterValues)
        {
            string text = ruleExpression;
            if (parameterValues != null)
            {
                foreach (string key in parameterValues.Keys)
                {
                    if (ruleExpression.Contains(key) && parameterValues[key] != null)
                    {
                        text = text.Replace("[" + key + "]", parameterValues[key].ToString());
                    }
                }
            }
            return text;
        }

        private Dictionary<string, object> GetParametersForRules(Guid solutionId, List<object> objectsForAction, List<object> prevObjectsForAction)
        {
            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            if (_solutionToParameterProperties.ContainsKey(solutionId))
            {
                foreach (string key in _solutionToParameterProperties[solutionId].Keys)
                {
                    Type parameterType = _asaParameter.GetParameterType(key);
                    if (!(parameterType != null))
                    {
                        continue;
                    }
                    object? obj2 = null;
                    if (key.Contains(":"))
                    {
                        string[] array = key.Trim().Split(":".ToCharArray()[0]);
                        if (array[1].Equals("PREV") && prevObjectsForAction != null)
                        {
                            obj2 = prevObjectsForAction.Find((object obj) => obj.GetType() == parameterType);
                        }
                    }
                    else
                    {
                        obj2 = objectsForAction.Find((object obj) => obj.GetType() == parameterType);
                    }

                    if (obj2 != null)
                    {
                        dictionary.Add(key, _solutionToParameterProperties[solutionId][key].GetValue(obj2));
                    }
                }
            }
            return dictionary;
        }

        private Dictionary<string, object> GetDisplayParameterValues(Dictionary<string, object> baseValues, MxSUnitSystemEnum unitSystem)
        {
            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            foreach (string key2 in baseValues.Keys)
            {
                string key = key2;
                if (key2.Contains(PARAMETERPREVFORMAT))
                {
                    key = key2.Split(':')[0];
                }

                MxSFormatType parameterFormatType = _asaParameter.GetParameterFormatType(key);
                if (parameterFormatType != 0)
                {
                    int precision = FormatHelper.GetPrecision(parameterFormatType, unitSystem).Precision;
                    double value = Convert.ToDouble(baseValues[key2]);
                    if (unitSystem == MxSUnitSystemEnum.Metric)
                    {
                        value = UnitConverter.Convert(MxSUnitSystemEnum.English, MxSUnitSystemEnum.Metric, value, parameterFormatType);
                    }

                    dictionary.Add(key2, FormatHelper.GetRoundValueByPrecision(value, precision).ToString("0.".PadRight(precision + 2, '0')));
                }
                else
                {
                    dictionary.Add(key2, baseValues[key2]);
                }
            }
            return dictionary;
        }

        private string GetUnitNameFromExpressionParameter(string ruleExpression, MxSUnitSystemEnum unitSystem)
        {
            string empty = string.Empty;
            string empty2 = string.Empty;
            List<string> parametersFromExpression = _asaParameter.GetParametersFromExpression(ruleExpression);
            empty = ((parametersFromExpression.Count > 0) ? $"[{parametersFromExpression[0]}]" : string.Empty);
            empty2 = ((parametersFromExpression.Count > 1) ? $"[{parametersFromExpression[1]}]" : string.Empty);
            string unitnameFromExpressionParameter = _asaParameter.GetUnitnameFromExpressionParameter(empty, unitSystem);
            if (unitnameFromExpressionParameter.Equals("unitless"))
            {
                return _asaParameter.GetUnitnameFromExpressionParameter(empty2, unitSystem);
            }
            return unitnameFromExpressionParameter;
        }
    }
}
