using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;
using System.Text.RegularExpressions;
using Sperry.MxS.Processor.ASA.Interfaces;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Extensions;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Helpers;

namespace MaxSurvey.Core.ASA
{
    public class ASAParameter : IASAParameter
    {
        private const string WELL_PREFIX = "W_";
        private const string Run_PREFIX = "R_";
        private const string Solution_PREFIX = "S_";
        private const string DeverivedValues_PREFIX = "D_";
        private const string CorrectedSurvey_PREFIX = "C_";
        private const string AutoCompleteLeftPattern = "[";
        private const string AutoCompleteRightPattern = "]";
        private const string PARAMETERPREVFORMAT = ":PREV";

        private Dictionary<string, PropertyInfo> _parametersToPropertyInfos = new Dictionary<string, PropertyInfo>();
        private ObservableCollection<AutoCompleteEntry> _autoCompleteEntryList = new ObservableCollection<AutoCompleteEntry>();

        private object _lock = new object();

        public ASAParameter()
        {
            InitParameterCollections();
            InitAuotCompleteEntryList(_parametersToPropertyInfos.Keys.ToList());
        }

        private void InitParameterCollections()
        {
            _parametersToPropertyInfos = new Dictionary<string, PropertyInfo>();
            _parametersToPropertyInfos.AddRange(typeof(Well).GetSimpleTypeProperties(WELL_PREFIX, ""), false);
            _parametersToPropertyInfos.AddRange(typeof(Run).GetSimpleTypeProperties(Run_PREFIX, ""), false);
            _parametersToPropertyInfos.AddRange(typeof(Solution).GetSimpleTypeProperties(Solution_PREFIX, ""), false);
            _parametersToPropertyInfos.AddRange(typeof(CorrectedSurvey).GetSimpleTypeProperties(CorrectedSurvey_PREFIX, ""), false);
            _parametersToPropertyInfos.AddRange(typeof(CorrectedSurvey).GetSimpleTypeProperties(CorrectedSurvey_PREFIX, MxSASAConstants.SCOPE_SEPARATOR + MxSASAConstants.SCOPE_PREVIOUS_KEY), false);
            _parametersToPropertyInfos.AddRange(typeof(DerivedSurveyValues).GetSimpleTypeProperties(DeverivedValues_PREFIX, ""), false);
            _parametersToPropertyInfos.AddRange(typeof(DerivedSurveyValues).GetSimpleTypeProperties(DeverivedValues_PREFIX, MxSASAConstants.SCOPE_SEPARATOR + MxSASAConstants.SCOPE_PREVIOUS_KEY), false);

        }

        private void InitAuotCompleteEntryList(List<string> paramterList)
        {
            paramterList.Sort();
            _autoCompleteEntryList = new ObservableCollection<AutoCompleteEntry>();
            foreach (string parameter in paramterList)
            {
                string parameterValue = string.Format("{0}{1}{2}", AutoCompleteLeftPattern, parameter, AutoCompleteRightPattern);
                _autoCompleteEntryList.Add(new AutoCompleteEntry(parameterValue, parameterValue));
            }
        }

        public PropertyInfo GetParameterPropertyInfo(string key)
        {
            lock (_lock)
            {
                string propertyKey = key;
                if (propertyKey.Contains(MxSASAConstants.SCOPE_SEPARATOR))
                    propertyKey = propertyKey.Split(':')[0];
                if (_parametersToPropertyInfos.ContainsKey(propertyKey))
                    return _parametersToPropertyInfos[propertyKey];
                else
                    return null;
            }
        }

        public Type GetParameterType(string key)
        {
            lock (_lock)
            {
                if (_parametersToPropertyInfos.Keys.Contains(key))
                {
                    if (key.StartsWith(WELL_PREFIX))
                        return typeof(Well);
                    else if (key.StartsWith(Run_PREFIX))
                        return typeof(Run);
                    else if (key.StartsWith(Solution_PREFIX))
                        return typeof(Solution);
                    else if (key.StartsWith(CorrectedSurvey_PREFIX))
                        return typeof(CorrectedSurvey);
                    else if (key.StartsWith(DeverivedValues_PREFIX))
                        return typeof(DerivedSurveyValues);
                }

                return null;
            }
        }

        public MxSFormatType GetParameterFormatType(string key)
        {
            lock (_lock)
            {
                MxSFormatType type = MxSFormatType.Null;
                if (_parametersToPropertyInfos.Keys.Contains(key))
                {
                    string prefix = key.Substring(0, 2);
                    if (key.Contains(PARAMETERPREVFORMAT))
                        key = key.Split(':')[0];
                    key = key.Substring(2); //Remove the prefix
                    switch (prefix)
                    {
                        case WELL_PREFIX:
                            return GetFormatType(MxSSurveyFormatConstant.WellSelectorFormats, key);
                        case Run_PREFIX:
                            return GetFormatType(MxSSurveyFormatConstant.RunFormats, key);
                        case Solution_PREFIX:
                            return GetFormatType(MxSSurveyFormatConstant.SolutionFormats, key);
                        case CorrectedSurvey_PREFIX:
                            return GetFormatType(MxSSurveyFormatConstant.CorrectedSurveyFormats, key);
                        case DeverivedValues_PREFIX:
                            return GetFormatType(MxSSurveyFormatConstant.DerivedSurveyValuesFormats, key);
                        default:
                            throw new Exception("new prefix is added/not found");
                    }
                }

                return type;
            }
        }


        private MxSFormatType GetFormatType(Dictionary<string, MxSFormatType> formats, string key)
        {
            string selectedKey = formats.Keys.FirstOrDefault(x => x.Equals(key) || x.Contains("." + key));
            if (selectedKey != null)
            {
                return formats[selectedKey];
            }
            return MxSFormatType.Null;
        }

        public List<string> GetParametersFromExpression(string expression)
        {
            lock (_lock)
            {
                if (!string.IsNullOrEmpty(expression))
                {
                    return Regex.Matches(expression.Replace(Environment.NewLine, ""), @"\[([^]]*)\]").Cast<Match>().Select(x => x.Groups[1].Value).ToList();
                }

                return new List<string>();
            }
        }

        public ObservableCollection<AutoCompleteEntry> AutoCompleteOptions
        {
            get { return _autoCompleteEntryList; }
        }

        public List<string> GetValidParameters()
        {
            return _parametersToPropertyInfos.Keys.ToList();
        }

        public string GetUnitnameFromExpressionParameter(string expression, MxSUnitSystemEnum unitSystem)
        {
            lock (_lock)
            {
                List<string> expressionParameters = GetParametersFromExpression(expression);
                foreach (string expressionParameter in expressionParameters)
                {
                    MxSFormatType type = GetParameterFormatType(expressionParameter);
                    if (type != MxSFormatType.Null)
                    {
                        return FormatHelper.GetUnitName(type, unitSystem);
                    }
                }

                return MxSConstant.Unitless;
            }
        }

        public MxSFormatType GetFormatTypeFromExpressionParameter(string expression)
        {
            lock (_lock)
            {
                List<string> expressionParameters = GetParametersFromExpression(expression);
                foreach (string expressionParameter in expressionParameters)
                {
                    MxSFormatType type = GetParameterFormatType(expressionParameter);
                    if (type != MxSFormatType.Null)
                    {
                        return type;
                    }
                }
                return MxSFormatType.Null;
            }
        }

        public string EquationToUnitConverter(EquationUnit equationUnit)
        {
            lock (_lock)
            {
                string unit = MxSConstant.Unitless;
                if (equationUnit == null || equationUnit.Expressions == null || equationUnit.Expressions.Length == 0)
                {
                    return unit;
                }
                if (!Enum.TryParse<MxSUnitSystemEnum>(equationUnit.UnitSystem, out MxSUnitSystemEnum unitSystemEnum))
                {
                    return unit;
                }
                foreach (string expression in equationUnit.Expressions)
                {
                    if (string.IsNullOrWhiteSpace(expression))
                        continue;

                    string expressionUnit = GetUnitnameFromExpressionParameter(expression, unitSystemEnum);
                    if (!expressionUnit.Equals(MxSConstant.Unitless))
                    {
                        unit = expressionUnit;
                        break;
                    }
                }
                return unit;
            }
        }
    }
}
