using MaxSurvey.Agent.Common.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Extensions
{
    public static class EnumExtensions
    {
        private static readonly Dictionary<Guid, Dictionary<string, string>> _cache = new Dictionary<Guid, Dictionary<string, string>>();

        public static string GetDescription(this Enum value)
        {
            Type type = value.GetType();
            string name = Enum.GetName(type, value);
            string text = string.Empty;
            if (name != null)
            {
                text = GetExistingDescription(type.GUID, name);
                if (!string.IsNullOrEmpty(text))
                {
                    return text;
                }

                text = name;
                FieldInfo field = type.GetField(name);
                if (field != null)
                {
                    DescriptionAttribute descriptionAttribute = Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute)) as DescriptionAttribute;
                    if (descriptionAttribute != null)
                    {
                        text = descriptionAttribute.Description;
                    }

                    return text;
                }

                AddEnumDescription(type.GUID, name, text);
            }

            return text;
        }

        private static string GetExistingDescription(Guid enumId, string enumName)
        {
            string value = string.Empty;
            lock (_cache)
            {
                if (_cache.TryGetValue(enumId, out var value2) && value2.TryGetValue(enumName, out value))
                {
                    return value;
                }
            }

            return value;
        }

        private static void AddEnumDescription(Guid enumId, string enumName, string enumDescription)
        {
            lock (_cache)
            {
                if (!_cache.TryGetValue(enumId, out var value))
                {
                    value = new Dictionary<string, string>();
                    _cache.Add(enumId, value);
                }

                if (!value.TryGetValue(enumName, out var _))
                {
                    value.Add(enumName, enumDescription);
                }
            }
        }

        public static bool IsIncludeDynamic(this MxSQCType qcType)
        {
            return qcType >= MxSQCType.Dynamic;
        }

    }
}
