using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Xml.Serialization;
using Sperry.MxS.Processor.RulesEngine.Helpers;
using Sperry.MxS.Processor.RulesEngine.Interfaces;
using Sperry.MxS.Processor.RulesEngine.Extensions;
using NCalc;
using Sperry.MxS.Core.Common.Models.RulesEngine;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Enums;

namespace Sperry.MxS.Processor.RulesEngine.Engine
{
    public class RulesEngine : IRulesEngine
    {
        private RuleSet _ruleSet = new RuleSet();

        public List<Rule> GetEngineRules()
        {
            var rules = new List<Rule>();
            if (_ruleSet != null)
            {
                _ruleSet.Rules.ToList().ForEach(rule =>
                {
                    rules.Add(new Rule(rule));
                });
            }
            return rules;
        }

        public List<IMxSEngineAction> GetEnginePassActions()
        {
            if (_ruleSet != null)
            {
                return _ruleSet.PassActions.ToList();
            }
            else
            {
                return new List<IMxSEngineAction>();
            }
        }

        public List<IMxSEngineAction> GetEngineFailActions()
        {
            if (_ruleSet != null)
            {
                return _ruleSet.FailActions.ToList();
            }
            else
            {
                return new List<IMxSEngineAction>();
            }
        }

        public bool AddRule(Rule rule, Rule preconditionRule = null)
        {
            if (IsRuleValid(rule))
            {
                if (IsRuleValid(preconditionRule))
                {
                    rule.PreConditionRule = preconditionRule;
                }
                else
                {
                    rule.PreConditionRule = null;
                }
                _ruleSet.Rules.Add(rule);
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool ClearRules()
        {
            if (_ruleSet != null)
            {
                _ruleSet.Rules.Clear();
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool IsRuleValid(Rule rule)
        {
            if (rule != null)
            {
                string errorMessage = "";
                if (ExpressionValidator.IsExpressionValid(rule.LHS, ref errorMessage) && ExpressionValidator.IsExpressionValid(rule.RHS, ref errorMessage))
                {
                    if (rule.Operator != MxSOperatorsEnum.Contains && rule.Operator != MxSOperatorsEnum.NotContains)
                    {
                        Expression expression = GetExpression(rule);
                        if (expression.HasErrors())
                            return false;
                        else
                            return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else
                {
                    return false;
                }
            }
            return false;
        }



        public bool RemoveRule(Guid ruleId)
        {
            if (_ruleSet != null)
            {
                int count = _ruleSet.Rules.RemoveAll(rule => rule.RuleId == ruleId);
                if (count > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        public RuleSetResponse RunRulesEngine(bool isSimulation, Dictionary<string, object> prarmeterValues, ref List<object> inputsForAction)
        {
            RuleSetResponse rulesetResponse = new RuleSetResponse();

            if (_ruleSet.Rules != null && _ruleSet.Rules.Count > 0)
            {
                if (inputsForAction == null)
                    inputsForAction = new List<object>();

                rulesetResponse.RulesResponse = ExecuteRules(_ruleSet, prarmeterValues);

                string errorMessage = "";
                rulesetResponse.Result = GetRulesetResponse(_ruleSet, rulesetResponse.RulesResponse.ToList(), ref errorMessage);
                rulesetResponse.Message = errorMessage;

                rulesetResponse.ActionResults.AddRange(ExecuteActions(_ruleSet, isSimulation, rulesetResponse, ref inputsForAction));
            }
            return rulesetResponse;
        }

        public List<string> GetParameters()
        {
            List<string> parameters = new List<string>();
            foreach (Rule rule in _ruleSet.Rules)
            {
                parameters.AddRange(GetParameters(rule));

                if (rule.PreConditionRule != null)
                {
                    parameters.AddRange(GetParameters(rule.PreConditionRule));
                }
            }
            return parameters.Distinct().ToList();
        }

        public List<string> GetParameters(Rule rule)
        {
            if (rule.Operator != MxSOperatorsEnum.Contains && rule.Operator != MxSOperatorsEnum.NotContains)
            {
                Expression exp = GetExpression(rule);
                return GetParameters(exp);
            }
            else
            {
                List<string> parameters = new List<string>();
                Expression lhsExpression = GetExpression(rule.LHS);
                parameters.AddRange(GetParameters(lhsExpression));
                Expression rhsExpression = GetExpression(rule.RHS);
                parameters.AddRange(GetParameters(rhsExpression));
                return parameters;
            }
        }

        public List<string> GetParameters(Expression expression)
        {
            List<string> parameters = new List<string>();
            expression.EvaluateFunction += delegate (string name, FunctionArgs args)
            {
                args.EvaluateParameters();
            };
            expression.EvaluateParameter += delegate (string name, ParameterArgs args)
            {
                parameters.Add(name);
                args.Result = 0;
            };
            try
            {
                expression.Evaluate();
            }
            catch
            { }
            return parameters;
        }

        public bool AddPassAction(IMxSEngineAction action)
        {
            if (_ruleSet != null)
            {
                _ruleSet.PassActions.Add(action);
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool RemovePassAction(IMxSEngineAction action)
        {
            if (_ruleSet != null)
            {
                return _ruleSet.PassActions.Remove(action);
            }
            else
            {
                return false;
            }
        }

        public bool ClearPassActions()
        {
            if (_ruleSet != null)
            {
                _ruleSet.PassActions.Clear();
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool AddFailAction(IMxSEngineAction action)
        {
            if (_ruleSet != null)
            {
                _ruleSet.FailActions.Add(action);
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool RemoveFailAction(IMxSEngineAction action)
        {
            if (_ruleSet != null)
            {
                return _ruleSet.FailActions.Remove(action);
            }
            else
            {
                return false;
            }
        }

        public bool ClearFailActions()
        {
            if (_ruleSet != null)
            {
                _ruleSet.FailActions.Clear();
                return true;
            }
            else
            {
                return false;
            }
        }

        #region PrivateMethods

        private MxSRuleResultEnum GetRulesetResponse(RuleSet ruleSet, List<RuleResponse> rulesResponse,
            ref string errorMessage)
        {
            errorMessage = "";
            try
            {
                Expression overallExpression = GetExpressionFromRuleResponses(ruleSet, rulesResponse);
                if (overallExpression.EvaluateToBool())
                {
                    return MxSRuleResultEnum.Pass;
                }
                else
                {
                    return MxSRuleResultEnum.Fail;
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }
            return MxSRuleResultEnum.NotExecuted;
        }

        private List<IMxSEngineAction> GetActionsToExecute(RuleSet ruleSet, RuleSetResponse ruleSetResponse)
        {
            if (ruleSetResponse.Result == MxSRuleResultEnum.Pass)
                return ruleSet.PassActions.ToList();
            else if (ruleSetResponse.Result == MxSRuleResultEnum.Fail)
                return ruleSet.FailActions.ToList();
            else
                return new List<IMxSEngineAction>();
        }

        private List<ActionResult> ExecuteActions(RuleSet ruleSet, bool isSimulation, RuleSetResponse ruleSetResponse, ref List<object> inputsForAction)
        {
            List<ActionResult> actionResults = new List<ActionResult>();
            List<IMxSEngineAction> actionCollection = GetActionsToExecute(ruleSet, ruleSetResponse);
            if (actionCollection != null && actionCollection.Count > 0)
            {
                foreach (IMxSEngineAction action in actionCollection)
                {
                    ActionResult result = new ActionResult();
                    result.ActionName = action.Name;
                    result.Result = MxSRuleResultEnum.NotExecuted;
                    if (isSimulation)
                    {
                        if (action.RunInSimulation)
                        {
                            RunAction(ruleSet, ruleSetResponse, action, ref inputsForAction, ref result);
                        }
                    }
                    else
                    {
                        RunAction(ruleSet, ruleSetResponse, action, ref inputsForAction, ref result);
                    }

                    actionResults.Add(result);
                }
            }
            return actionResults;
        }

        private void RunAction(RuleSet ruleSet, RuleSetResponse ruleSetResponse, IMxSEngineAction action,
            ref List<object> inputsForAction, ref ActionResult result)
        {
            if (action.Execute(ruleSet, ruleSetResponse, ref inputsForAction))
            {
                result.Result = MxSRuleResultEnum.Pass;
            }
            else
            {
                result.Result = MxSRuleResultEnum.Fail;
            }
        }

        private Expression GetExpression(Rule rule)
        {
            string condition = rule.Operator.GetEnumDescription();
            Expression expression = new Expression("(" + rule.LHS + ")" + condition + "(" + rule.RHS + ")");
            return expression;
        }

        private Expression GetExpression(string rule)
        {
            Expression expression = new Expression(rule);
            return expression;
        }

        private void RegisterParameterHandling(Expression expression, Dictionary<string, object> prarmeterValues)
        {
            expression.EvaluateParameter += delegate (string name, ParameterArgs args)
            {
                if (prarmeterValues != null && prarmeterValues.ContainsKey(name) && prarmeterValues[name] != null)
                {
                    args.Result = prarmeterValues[name];
                }
                else
                {
                    double value = double.MinValue;
                    if (double.TryParse(name, out value))
                    {
                        args.Result = value;
                    }
                    else
                    {
                        args.Result = name; // Handle the constant strings. TODO: Review the potential issues with the same.
                    }
                }
            };
        }

        private bool? EvaluateRule(Rule rule, Dictionary<string, object> prarmeterValues)
        {
            //The NCalc library doen't handle contains. So needs to be handled separately.
            if (rule.Operator != MxSOperatorsEnum.Contains && rule.Operator != MxSOperatorsEnum.NotContains)
            {
                Expression expression = GetExpression(rule);
                RegisterParameterHandling(expression, prarmeterValues);
                if (!expression.HasErrors())
                {
                    return expression.EvaluateToBool();
                }
            }
            else
            {
                Expression lhsExpression = GetExpression(rule.LHS);
                RegisterParameterHandling(lhsExpression, prarmeterValues);

                Expression rhsExpression = GetExpression(rule.RHS);
                RegisterParameterHandling(rhsExpression, prarmeterValues);

                if (!lhsExpression.HasErrors() && !rhsExpression.HasErrors())
                {
                    string lhsResult = rule.LHS;
                    try
                    {
                        lhsResult = Convert.ToString(lhsExpression.Evaluate());
                    }
                    catch { }


                    string rhsResult = rule.RHS;
                    try
                    {
                        rhsResult = Convert.ToString(rhsExpression.Evaluate());
                    }
                    catch { }
                    if (!string.IsNullOrEmpty(lhsResult) && !string.IsNullOrEmpty(rhsResult))
                    {
                        if (rule.Operator == MxSOperatorsEnum.Contains)
                            return ((string)lhsResult).Contains((string)rhsResult);
                        else if (rule.Operator == MxSOperatorsEnum.NotContains)
                            return !((string)lhsResult).Contains((string)rhsResult);
                    }
                }
            }

            return null;
        }

        private RuleResponse GetDefaultResponse(Rule rule)
        {
            RuleResponse response = new RuleResponse() { RuleId = rule.RuleId, RuleName = rule.RuleName };
            response.Result = MxSRuleResultEnum.NotExecuted;
            response.RuleExpression = "(" + rule.LHS + ")" + " " + rule.Operator.GetEnumDescription() + " " + "(" + rule.RHS + ")";
            if (rule.PreConditionRule != null)
            {
                response.PreConditionExpression = "(" + rule.PreConditionRule.LHS + ")" + " " + rule.PreConditionRule.Operator.GetEnumDescription() + " " + "(" + rule.PreConditionRule.RHS + ")";
            }
            return response;
        }

        private Expression GetExpressionFromRuleResponses(RuleSet ruleSet, List<RuleResponse> engineResponse)
        {
            string expression = "";
            foreach (RuleResponse response in engineResponse)
            {
                if (!string.IsNullOrEmpty(expression))
                {
                    var rule = ruleSet.Rules.FirstOrDefault(r => r.RuleId == response.RuleId);
                    if (rule != null && response.RuleResultObject!=null)
                        expression += " " + rule.LogicalCondition.ToString();
                }
                expression += " " + response.RuleResultObject;
            }
            Expression overallExpression = new Expression(expression.Trim().ToLower());
            return overallExpression;
        }

        private List<RuleResponse> ExecuteRules(RuleSet ruleSet, Dictionary<string, object> parameterValues)
        {
            List<RuleResponse> responses = new List<RuleResponse>();
            foreach (Rule rule in ruleSet.Rules)
            {
                if (rule.IsEnabled)
                {
                    var response = GetDefaultResponse(rule);
                    try
                    {
                        response.PreConditionResult = true;
                        if (rule.PreConditionRule != null)
                        {
                            bool? expResult = EvaluateRule(rule.PreConditionRule, parameterValues);
                            if (expResult.HasValue && !expResult.Value)
                            {
                                response.PreConditionResult = false;
                                response.RuleResultObject = true;
                                response.Result = MxSRuleResultEnum.PreConditionFalse; // If the precondition fails then the rule is passed.
                                response.Message = "The rule was not executed as the PreCondition returned false.";
                            }

                        }

                        if (response.PreConditionResult)
                        {
                            bool? expResult = EvaluateRule(rule, parameterValues);
                            if (expResult.HasValue && expResult.Value)
                            {
                                response.Result = MxSRuleResultEnum.Pass;
                                response.RuleResultObject = true;
                            }
                            else if (expResult.HasValue)
                            {
                                response.Result = MxSRuleResultEnum.Fail;
                                response.RuleResultObject = false;
                            }
                            else if (!expResult.HasValue)
                            {
                                response.Result = MxSRuleResultEnum.NotExecuted;
                                response.RuleResultObject = false;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        response.Message = "Input value is missing, unable to execute the rule.";
                        response.RuleResultObject = false;
                    }
                    responses.Add(response);
                }
            }
            return responses;
        }

        #endregion PrivateMethods
    }
}
