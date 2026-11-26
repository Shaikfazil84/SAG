using Sperry.MxS.Core.Common.Extensions;
using Sperry.MxS.Core.Common.Models.ASA;
using Sperry.MxS.Core.Common.Models.RulesEngine;
using Sperry.MxS.Core.Common.Models.Surveys;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.MappingTest
{
    public static class ObjectComparer
    {
        private static readonly double _doublePrecision = 0.0000001;

        public static bool AreEqual<T>(T response, T expected)
        {
            return AreEqual(response, expected, new List<object>());
        }

        public static bool AreEqual<T>(T response, T expected, List<object> comparedObjects)
        {
            if (response == null || expected == null)
            {
                return false;
            }

            if (response.GetType() != expected.GetType())
            {
                return false;
            }

            if (comparedObjects.Contains(response) && comparedObjects.Contains(expected))
            {
                return true;
            }

            comparedObjects.Add(response);
            comparedObjects.Add(expected);

            if (response.GetType().IsGenericType && (response.GetType().GetGenericTypeDefinition() == typeof(IList<>) || response.GetType().GetGenericTypeDefinition() == typeof(List<>)))
            {
                var list1 = (IEnumerable)response;
                var list2 = (IEnumerable)expected;

                if (list1 == null || list2 == null)
                {
                    if (list1 != list2)
                    {
                        return false;
                    }
                }

                if (list1.Cast<object>().Count() != list2.Cast<object>().Count())
                {
                    return false;
                }

                for (var i = 0; i < list1.Cast<object>().Count(); i++)
                {
                    if (!AreEqual(list1.Cast<object>().ElementAt(i), list2.Cast<object>().ElementAt(i), comparedObjects))
                    {
                        return false;
                    }
                }
            }
            else
            {
                var properties = response.GetType().GetProperties().ToList();

                if (response.GetType() == typeof(CorrectedSurvey))
                {
                    properties.Remove(properties.FirstOrDefault(prop => prop.Name == "ReceiveTime"));
                }
                if (response.GetType() == typeof(Rule))
                {
                    properties.Remove(properties.FirstOrDefault(prop => prop.Name == "RuleId"));
                }
                if(expected.GetType() == typeof(MaxSurveyRuleSetResponse) || expected.GetType() == typeof(MaxSurveyRuleResponse) || expected.GetType() == typeof(MaxSurveyActionResult))
                {
                    properties.Remove(properties.FirstOrDefault(prop => prop.Name == "Id"));
                    properties.Remove(properties.FirstOrDefault(prop => prop.Name == "CreatedTime"));
                }

                foreach (var property in properties)
                {
                    if (property.Name == "LastEditedTime" || property.Name == "CreatedTime" || property.Name == "State")
                    {
                        continue;
                    }

                    var value1 = property.GetValue(response);
                    var value2 = property.GetValue(expected);

                    if (value1 == null || value2 == null)
                    {
                        if (value1 == value2)
                        {
                            continue;
                        }
                        else
                        {
                            return false;
                        }
                    }

                    if (property.PropertyType == typeof(double) || property.PropertyType == typeof(double?))
                    {
                        var double1 = (double)value1;
                        var double2 = (double)value2;

                        if (Math.Abs(double1 - double2) < _doublePrecision)
                        {
                            continue;
                        }
                        else if (double.IsNaN(double1) && double.IsNaN(double2))
                        {
                            continue;
                        }
                        else
                        {
                            return false;
                        }
                    }

                    if (property.PropertyType.IsGenericType && (property.PropertyType.GetGenericTypeDefinition() == typeof(List<>) || property.PropertyType.GetGenericTypeDefinition() == typeof(IList<>)))
                    {
                        var list1 = (IEnumerable)value1;
                        var list2 = (IEnumerable)value2;

                        if (list1 == null || list2 == null)
                        {
                            if (list1 == list2)
                            {
                                continue;
                            }
                            else
                            {
                                return false;
                            }
                        }

                        if (list1.Cast<object>().Count() != list2.Cast<object>().Count())
                        {
                            return false;
                        }

                        for (var i = 0; i < list1.Cast<object>().Count(); i++)
                        {
                            if (!AreEqual(list1.Cast<object>().ElementAt(i), list2.Cast<object>().ElementAt(i), comparedObjects))
                            {
                                return false;
                            }
                        }
                        continue;
                    }
                    if (property.PropertyType.IsClass && !property.PropertyType.IsString() && property.PropertyType != typeof(object))
                    {
                        if (!AreEqual(value1, value2, comparedObjects))
                        {
                            return false;
                        }
                        continue;
                    }

                    if (!value1.Equals(value2))
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }
}
