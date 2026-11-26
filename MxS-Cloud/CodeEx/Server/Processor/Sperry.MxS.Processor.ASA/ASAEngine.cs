using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.ASA;
using Sperry.MxS.Core.Common.Models.RulesEngine;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Utilities;
using Sperry.MxS.Processor.ASA.ASAActions;
using Sperry.MxS.Processor.ASA.Interfaces;
using Sperry.MxS.Processor.RulesEngine.Interfaces;
using Sperry.MxS.Processor.RulesEngine.SessionManager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Processor.ASA
{
    public class ASAEngine : IASAEngine
    {
        private IRulesEngineSessionManager _sessionManager = null;
        private const string PARAMETERPREVFORMAT = ":PREV";
        private const string ExpressionFormat = "[{0}]";

        private IRulesEngineSessionManagerProvider _sessionManagerProvider = null;
        private IASAParameter _asaParameter = null;

        private Dictionary<Guid, IRulesEngine> _solutionToRulesEngine = new Dictionary<Guid, IRulesEngine>();
        private Dictionary<Guid, Dictionary<string, PropertyInfo>> _solutionToParameterProperties = new Dictionary<Guid, Dictionary<string, PropertyInfo>>();

        public ASAEngine(IRulesEngineSessionManagerProvider sessionManagerProvider, IASAParameter asaParameter)
        {
            _sessionManagerProvider = sessionManagerProvider;
            _asaParameter = asaParameter;
        }

        public IRulesEngineSessionManager SessionManager
        {
            get
            {
                return _sessionManager;
            }
        }

        public bool SetupRulesEngine(Solution solution, bool overwrite = true)
        {
            if (_solutionToRulesEngine.ContainsKey(solution.Id))
            {
                if (overwrite)
                    _solutionToRulesEngine.Remove(solution.Id);
                else
                    return true;
            }

            _solutionToRulesEngine.Add(solution.Id, GetRulesEngine(solution));

            if (_solutionToParameterProperties.ContainsKey(solution.Id))
                _solutionToParameterProperties.Remove(solution.Id);
            _solutionToParameterProperties.Add(solution.Id, GetParameterMetaData(_solutionToRulesEngine[solution.Id]));

            return true;
        }

        public MaxSurveyRuleSetResponse RunRulesEngine(CorrectedSurvey previousSurvey, ref CorrectedSurvey correctedSurvey, ref Well well, bool isBroadCast = false)
      {
            if (correctedSurvey != null && previousSurvey != null && correctedSurvey.Solution != null && correctedSurvey.Run.Well.ASAMode != MxSASAModeEnum.OFF)
            {
                if (_solutionToRulesEngine.ContainsKey(correctedSurvey.Solution.Id))
                {                   
                    //Pass all the objects so that we dont have to add exception code in other methods
                    List<object> objectsForAction = new List<object>()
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
                        prevObjectsForAction = new List<object>()
                        {
                            previousSurvey,
                            previousSurvey.Run,
                            previousSurvey.Solution,
                            previousSurvey.Run.Well,
                            new DerivedSurveyValues(previousSurvey)
                        };
                    }

                    Dictionary<string, object> parametersInBaseUnits =
                        GetParametersForRules(correctedSurvey.Solution.Id, objectsForAction, prevObjectsForAction);
                    bool isSimulation = IsRunASASimulationMode(well);
                    RuleSetResponse rulesetResponse = null;
                    if (isSimulation)
                    {
                        rulesetResponse = _solutionToRulesEngine[correctedSurvey.Solution.Id].RunRulesEngine(isSimulation, parametersInBaseUnits, ref objectsForAction);
                        MaxSurveyRuleSetResponse response = UpdateEvaluatedExpression(rulesetResponse, parametersInBaseUnits, correctedSurvey.Run.Well.UnitSystem);
                        well.ASAPendingSessionCount = 0;
                        well.LastEditedTime = DateTime.UtcNow;
                        if (!(isBroadCast && correctedSurvey.ASAStatusEnum == MxSASAStatusEnum.Pass))
                            correctedSurvey.ASAStatusEnum = well.ASAStatusEnum != MxSASAStatusEnum.NA ? well.ASAStatusEnum : (MxSASAStatusEnum)Enum.Parse(typeof(MxSASAStatusEnum), response.Result.ToString());
                        correctedSurvey.ASAMode = well.ASAMode;
                        if (well.ASAMode == MxSASAModeEnum.Simulation)
                            UpdateASAStatus(response, false, ref well);
                        return response;
                    }
                    else if (_sessionManager != null)
                    {                       
                        rulesetResponse = _sessionManager.RunActionInSession(_solutionToRulesEngine[correctedSurvey.Solution.Id], isSimulation, parametersInBaseUnits, ref objectsForAction, isBroadCast);
                        MaxSurveyRuleSetResponse response = UpdateEvaluatedExpression(rulesetResponse, parametersInBaseUnits, correctedSurvey.Run.Well.UnitSystem);
                        well.ASAPendingSessionCount = _sessionManager.ASAPendingSessionCount;
                        well.LastEditedTime = DateTime.UtcNow;
                        correctedSurvey.ASAMode = well.ASAMode;
                        UpdateASAStatus(response, _sessionManager.IsSessionExpired, ref well);
                        correctedSurvey.ASAStatusEnum = well.ASAStatusEnum;
                        return response;
                    }
                }
            }
            else
            {
                if (well.ASAMode == MxSASAModeEnum.OFF)
                {
                    UpdateASAStatus(null, false, ref well);
                }
            }
            return new MaxSurveyRuleSetResponse() { Result = MxSRuleResultEnum.NotExecuted, Message = "" };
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
            else
            {
                return false;
            }
        }

        public void CreateSessionManager(Guid wellId, SessionExpiredEvent expiredEventHandler, SessionNotValidEvent notValidEventHandler)
        {
            lock (_sessionManagerProvider)
            {
                if (_sessionManager != null)
                    _sessionManager.Dispose();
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
            else
            {
                return false;
            }
        }

        public bool StopSessionManager()
        {
            if (_sessionManager != null)
            {
                _sessionManager.StopSession();
                return true;
            }
            else
            {
                return false;
            }
        }

        #region PrivateMethods

        private bool IsRunASASimulationMode(Well well)
        {
            if (well.ASAMode == MxSASAModeEnum.Simulation)
            {
                return true;
            }
            else if (well.ASAMode == MxSASAModeEnum.Live)
            {
                if (well.ASAStatusEnum == MxSASAStatusEnum.SuspendedASAFailed ||
                   well.ASAStatusEnum == MxSASAStatusEnum.SuspendedSessionExpired ||
                   well.ASAStatusEnum == MxSASAStatusEnum.SuspendedWellNotPinned ||
                   well.ASAStatusEnum == MxSASAStatusEnum.Fail)
                {
                    return true;
                }
                return false;
            }
            return true;
        }

        private void UpdateASAStatus(MaxSurveyRuleSetResponse rulesetResponse, bool isSessionExpired, ref Well currentwell)
        {
            if (currentwell.ASAMode == MxSASAModeEnum.Simulation)
            {
                currentwell.ASAStatusEnum = (MxSASAStatusEnum)Enum.Parse(typeof(MxSASAStatusEnum), rulesetResponse.Result.ToString());
            }
            else if (currentwell.ASAMode == MxSASAModeEnum.Live)
            {
                if (isSessionExpired)
                {
                    currentwell.ASAStatusEnum = MxSASAStatusEnum.SuspendedSessionExpired;
                }
                else
                {
                    if (rulesetResponse.Result == MxSRuleResultEnum.Pass)
                    {
                        currentwell.ASAStatusEnum = MxSASAStatusEnum.Pass;
                    }
                    else if (rulesetResponse.Result == MxSRuleResultEnum.Fail)
                    {
                        currentwell.ASAStatusEnum = MxSASAStatusEnum.SuspendedASAFailed;
                    }
                    else if (rulesetResponse.Result == MxSRuleResultEnum.NotExecuted)
                    {
                        currentwell.ASAStatusEnum = MxSASAStatusEnum.NotExecuted;
                    }
                    else if (rulesetResponse.Result == MxSRuleResultEnum.PreConditionFalse)
                    {
                        currentwell.ASAStatusEnum = MxSASAStatusEnum.PreConditionFalse;
                    }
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
                //TODO: Suhail - Removed TypeConverter
                //maxSurveyRuleSetResponse = TypeConverter.DynamicMap<MaxSurveyRuleSetResponse>(rulesetResponse);
                maxSurveyRuleSetResponse = rulesetResponse.MapRuleSetToMxSRuleSetResponse();
                Dictionary<string, object> displayParameters = GetDisplayParameterValues(parameters, unitSystem);
                foreach (MaxSurveyRuleResponse response in maxSurveyRuleSetResponse.RulesResponse)
                {
                    response.EvaluatedRuleExpression = GetEvaluatedExpression(response.RuleExpression, displayParameters);
                    response.EvaluatedRuleExpression = ConvertConstantsToDisplayUnits(response.RuleExpression, response.EvaluatedRuleExpression, MxSUnitSystemEnum.English, unitSystem);
                    response.Unit = GetUnitNameFromExpressionParameter(response.RuleExpression, unitSystem);
                    if (!string.IsNullOrEmpty(response.PreConditionExpression))
                    {
                        response.EvaluatedPreConditionExpression = GetEvaluatedExpression(response.PreConditionExpression, displayParameters);
                        response.EvaluatedPreConditionExpression = ConvertConstantsToDisplayUnits(response.PreConditionExpression, response.EvaluatedPreConditionExpression, MxSUnitSystemEnum.English, unitSystem);
                        response.PreConditionUnit = GetUnitNameFromExpressionParameter(response.PreConditionExpression, unitSystem);
                    }
                }
            }
            return maxSurveyRuleSetResponse;
        }

        private string ConvertConstantsToDisplayUnits(string originalExpression, string evaluatedExpression, MxSUnitSystemEnum sourceUnitSystem, MxSUnitSystemEnum targetUnitSystem)
        {
            if (string.IsNullOrEmpty(evaluatedExpression))
                return string.Empty;
            if (targetUnitSystem == sourceUnitSystem)
            {
                return evaluatedExpression;
            }
            else
            {
                MxSFormatType type = GetFormatType(evaluatedExpression, originalExpression);
                if (type != MxSFormatType.Null)
                {
                    List<string> expressionparameters = _asaParameter.GetParametersFromExpression(evaluatedExpression);
                    foreach (string expressionparameter in expressionparameters)
                    {
                        double parameterValue = double.MinValue;
                        if (double.TryParse(expressionparameter, out parameterValue))
                        {
                            parameterValue = UnitConverter.Convert(sourceUnitSystem, targetUnitSystem, parameterValue, type);
                            int precision = FormatHelper.GetPrecision(type, targetUnitSystem).Precision;
                            evaluatedExpression = evaluatedExpression.Replace("[" + expressionparameter + "]", "[" + FormatHelper.GetRoundValueByPrecision(parameterValue, precision).ToString("0.".PadRight(precision + 2, '0')) + "]");
                        }
                    }
                }
                return evaluatedExpression;
            }
        }

        private MxSFormatType GetFormatType(string expression, string otherExpression)
        {
            MxSFormatType type = _asaParameter.GetFormatTypeFromExpressionParameter(expression);
            if (type == MxSFormatType.Null)
            {
                return _asaParameter.GetFormatTypeFromExpressionParameter(otherExpression);
            }
            return type;
        }


        private string GetEvaluatedExpression(string ruleExpression, Dictionary<string, object> parameterValues)
        {
            string evaluatedExpression = ruleExpression;
            if (parameterValues != null)
            {
                foreach (string parameter in parameterValues.Keys)
                {
                    if (ruleExpression.Contains(parameter))
                    {
                        if (parameterValues[parameter] != null)
                            evaluatedExpression =
                                evaluatedExpression.Replace("[" + parameter + "]",
                                    parameterValues[parameter].ToString());
                    }
                }
            }
            return evaluatedExpression;
        }

        private Dictionary<string, object> GetParametersForRules(Guid solutionId, List<object> objectsForAction, List<object> prevObjectsForAction)
        {
            Dictionary<string, object> parameterValues = new Dictionary<string, object>();
            if (_solutionToParameterProperties.ContainsKey(solutionId))
            {
                foreach (string key in _solutionToParameterProperties[solutionId].Keys)
                {
                    Type parameterType = _asaParameter.GetParameterType(key);
                    if (parameterType != null)
                    {
                        object parameterObj = null;
                        if (key.Contains(MxSASAConstants.SCOPE_SEPARATOR))
                        {
                            string[] splitKeys = key.Trim().Split(MxSASAConstants.SCOPE_SEPARATOR.ToCharArray()[0]);
                            if (splitKeys[1].Equals(MxSASAConstants.SCOPE_PREVIOUS_KEY) && prevObjectsForAction != null)
                            {
                                parameterObj = prevObjectsForAction.Find(obj => obj.GetType() == parameterType);
                            }
                        }
                        else
                        {
                            parameterObj = objectsForAction.Find(obj => obj.GetType() == parameterType);
                        }

                        if (parameterObj != null)
                        {
                            parameterValues.Add(key,
                                _solutionToParameterProperties[solutionId][key].GetValue(parameterObj));
                        }
                    }
                }
            }
            return parameterValues;
        }

        private Dictionary<string, object> GetDisplayParameterValues(Dictionary<string, object> baseValues, MxSUnitSystemEnum unitSystem)
        {
            Dictionary<string, object> parameterValues = new Dictionary<string, object>();

            foreach (string key in baseValues.Keys)
            {
                string parameterKey = key;
                if (key.Contains(PARAMETERPREVFORMAT))
                    parameterKey = key.Split(':')[0];
                MxSFormatType type = _asaParameter.GetParameterFormatType(parameterKey);
                if (type != MxSFormatType.Null)
                {
                    int precision = FormatHelper.GetPrecision(type, unitSystem).Precision;
                    double convertedValue = Convert.ToDouble(baseValues[key]);
                    if (unitSystem == MxSUnitSystemEnum.Metric)
                    {
                        convertedValue =
                            UnitConverter.Convert(MxSUnitSystemEnum.English, MxSUnitSystemEnum.Metric, convertedValue, type);
                    }
                    parameterValues.Add(key,
                        FormatHelper.GetRoundValueByPrecision(convertedValue, precision)
                            .ToString("0.".PadRight(precision + 2, '0')));
                }
                else
                {
                    parameterValues.Add(key, baseValues[key]);
                }
            }

            return parameterValues;
        }

        private Dictionary<string, PropertyInfo> GetParameterMetaData(IRulesEngine rulesEngine)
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

        private IRulesEngine GetRulesEngine(Solution solution)
        {
            //TODO: Use service locator to get the rules engine.
            IRulesEngine rulesEngine = new RulesEngine.Engine.RulesEngine();

            if (solution.ASARules != null)
            {
                var maxsurveyRules = solution.ASARules.Where(rule => rule.State != MxSState.Deleted);
                foreach (MaxSurveyRule rule in maxsurveyRules)
                {
                    //TODO: Suhail - Removed TypeConverter
                    //var mappedRule = TypeConverter.DynamicMap<Rule>(rule);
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


        private string GetUnitNameFromExpressionParameter(string ruleExpression, MxSUnitSystemEnum unitSystem)
        {
            string expression1 = string.Empty;
            string expression2 = string.Empty;
            var parameterlist = _asaParameter.GetParametersFromExpression(ruleExpression);
            expression1 = parameterlist.Count > 0 ? string.Format(ExpressionFormat, parameterlist[0]) : string.Empty;
            expression2 = parameterlist.Count > 1 ? string.Format(ExpressionFormat, parameterlist[1]) : string.Empty;
            string unit = _asaParameter.GetUnitnameFromExpressionParameter(expression1, unitSystem);
            if (unit.Equals(MxSConstant.Unitless))
            {
                return _asaParameter.GetUnitnameFromExpressionParameter(expression2, unitSystem);
            }
            return unit;
        }


        #endregion PrivateMethods
    }
}
