using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.DataProvider.Common.Interfaces.ASA;
using Sperry.MxS.Core.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Sperry.MxS.DataProvider.Services.ASAService
{
    public class MxSASAParameter : IMxSASAParameter
    {
        private Dictionary<string, PropertyInfo> _parametersToPropertyInfos = new Dictionary<string, PropertyInfo>();

        private List<AutoCompleteEntry> _autoCompleteEntryList = new List<AutoCompleteEntry>();

        public List<AutoCompleteEntry> AutoCompleteOptions => _autoCompleteEntryList;

        private object _lock = new object();

        public MxSASAParameter()
        {
            InitParameterCollections();
            InitAuotCompleteEntryList(_parametersToPropertyInfos.Keys.ToList());
        }

        private void InitParameterCollections()
        {
            _parametersToPropertyInfos = new Dictionary<string, PropertyInfo>();
            _parametersToPropertyInfos.AddRange(typeof(Well).GetSimpleTypeProperties(MxSASAParameterCostants.WELL_PREFIX, ""), false);
            _parametersToPropertyInfos.AddRange(typeof(Run).GetSimpleTypeProperties(MxSASAParameterCostants.Run_PREFIX, ""), false);
            _parametersToPropertyInfos.AddRange(typeof(Solution).GetSimpleTypeProperties(MxSASAParameterCostants.Solution_PREFIX, ""), false);
            _parametersToPropertyInfos.AddRange(typeof(CorrectedSurvey).GetSimpleTypeProperties(MxSASAParameterCostants.CorrectedSurvey_PREFIX, ""), false);
            _parametersToPropertyInfos.AddRange(typeof(CorrectedSurvey).GetSimpleTypeProperties(MxSASAParameterCostants.CorrectedSurvey_PREFIX, MxSASAConstants.SCOPE_SEPARATOR + MxSASAConstants.SCOPE_PREVIOUS_KEY), false);
            _parametersToPropertyInfos.AddRange(typeof(DerivedSurveyValues).GetSimpleTypeProperties(MxSASAParameterCostants.DeverivedValues_PREFIX, ""), false);
            _parametersToPropertyInfos.AddRange(typeof(DerivedSurveyValues).GetSimpleTypeProperties(MxSASAParameterCostants.DeverivedValues_PREFIX, MxSASAConstants.SCOPE_SEPARATOR + MxSASAConstants.SCOPE_PREVIOUS_KEY), false);
        }

        private void InitAuotCompleteEntryList(List<string> paramterList)
        {
            paramterList.Sort();
            _autoCompleteEntryList = new List<AutoCompleteEntry>();
            foreach (string paramter in paramterList)
            {
                string text = string.Format("{0}{1}{2}", MxSASAParameterCostants.AutoCompleteLeftPattern, paramter, MxSASAParameterCostants.AutoCompleteRightPattern);
                _autoCompleteEntryList.Add(new AutoCompleteEntry(text, text));
            }
        }

        public PropertyInfo GetParameterPropertyInfo(string key)
        {
            lock (_lock)
            {
                string text = key;
                if (text.Contains(":"))
                {
                    text = text.Split(':')[0];
                }

                if (_parametersToPropertyInfos.ContainsKey(text))
                {
                    return _parametersToPropertyInfos[text];
                }

                return null;
            }
        }

        public Type GetParameterType(string key)
        {
            lock (_lock)
            {
                if (_parametersToPropertyInfos.Keys.Contains(key))
                {
                    if (key.StartsWith(MxSASAParameterCostants.WELL_PREFIX))
                    {
                        return typeof(Well);
                    }

                    if (key.StartsWith(MxSASAParameterCostants.Run_PREFIX))
                    {
                        return typeof(Run);
                    }

                    if (key.StartsWith(MxSASAParameterCostants.Solution_PREFIX))
                    {
                        return typeof(Solution);
                    }

                    if (key.StartsWith(MxSASAParameterCostants.CorrectedSurvey_PREFIX))
                    {
                        return typeof(CorrectedSurvey);
                    }

                    if (key.StartsWith(MxSASAParameterCostants.DeverivedValues_PREFIX))
                    {
                        return typeof(DerivedSurveyValues);
                    }
                }

                return null;
            }
        }

        public MxSFormatType GetParameterFormatType(string key)
        {
            lock (_lock)
            {
                MxSFormatType result = MxSFormatType.Null;
                if (_parametersToPropertyInfos.Keys.Contains(key))
                {
                    string text = key.Substring(0, 2);
                    if (key.Contains(MxSASAParameterCostants.PARAMETERPREVFORMAT))
                    {
                        key = key.Split(':')[0];
                    }

                    key = key.Substring(2);
                    return text switch
                    {
                        MxSASAParameterCostants.WELL_PREFIX => GetFormatType(MxSSurveyFormatConstant.WellSelectorFormats, key),
                        MxSASAParameterCostants.Run_PREFIX => GetFormatType(MxSSurveyFormatConstant.RunFormats, key),
                        MxSASAParameterCostants.Solution_PREFIX => GetFormatType(MxSSurveyFormatConstant.SolutionFormats, key),
                        MxSASAParameterCostants.CorrectedSurvey_PREFIX => GetFormatType(MxSSurveyFormatConstant.CorrectedSurveyFormats, key),
                        MxSASAParameterCostants.DeverivedValues_PREFIX => GetFormatType(MxSSurveyFormatConstant.DerivedSurveyValuesFormats, key),
                        _ => throw new Exception("new prefix is added/not found"),
                    };
                }
                return result;
            }
        }

        private MxSFormatType GetFormatType(Dictionary<string, MxSFormatType> formats, string key)
        {
            string text = formats.Keys.FirstOrDefault((string x) => x.Equals(key) || x.Contains("." + key));
            if (text != null)
            {
                return formats[text];
            }

            return MxSFormatType.Null;
        }

        public List<string> GetParametersFromExpression(string expression)
        {
            lock (_lock)
            {
                if (!string.IsNullOrEmpty(expression))
                {
                    return (from Match x in Regex.Matches(expression.Replace(Environment.NewLine, ""), "\\[([^]]*)\\]")
                            select x.Groups[1].Value).ToList();
                }
                return new List<string>();
            }
        }

        public List<string> GetValidParameters()
        {
            return _parametersToPropertyInfos.Keys.ToList();
        }

        public string GetUnitnameFromExpressionParameter(string expression, MxSUnitSystemEnum unitSystem)
        {
            lock (_lock)
            {
                List<string> parametersFromExpression = GetParametersFromExpression(expression);
                foreach (string item in parametersFromExpression)
                {
                    MxSFormatType parameterFormatType = GetParameterFormatType(item);
                    if (parameterFormatType != 0)
                    {
                        return FormatHelper.GetUnitName(parameterFormatType, unitSystem);
                    }
                }
                return "unitless";
            }
        }

        public MxSFormatType GetFormatTypeFromExpressionParameter(string expression)
        {
            lock (_lock)
            {
                List<string> parametersFromExpression = GetParametersFromExpression(expression);
                foreach (string item in parametersFromExpression)
                {
                    MxSFormatType parameterFormatType = GetParameterFormatType(item);
                    if (parameterFormatType != 0)
                    {
                        return parameterFormatType;
                    }
                }
                return MxSFormatType.Null;
            }
        }
    }
}
