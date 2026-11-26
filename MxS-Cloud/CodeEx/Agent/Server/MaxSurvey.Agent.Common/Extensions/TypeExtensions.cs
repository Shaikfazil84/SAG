using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Extensions
{
    public static class TypeExtensions
    {

        public static bool IsSimple(this Type type)
        {
            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
            {
                return IsSimple(type.GetGenericArguments()[0]);
            }
            return type.IsPrimitive
                   || type.IsEnum
                   || type.Equals(typeof(string))
                   || type.Equals(typeof(decimal))
                   || type.Equals(typeof(DateTime))
                   || type.Equals(typeof(TimeSpan));
        }

        public static Type FindInterfaceThatCloses(this Type type, Type openType)
        {
            if (type == typeof(object)) return null;

            if (type.IsInterface && type.IsGenericType && type.GetGenericTypeDefinition() == openType) return type;


            foreach (Type interfaceType in type.GetInterfaces())
            {
                if (interfaceType.IsGenericType && interfaceType.GetGenericTypeDefinition() == openType)
                {
                    return interfaceType;
                }
            }

            if (!type.IsConcrete()) return null;


            return type.BaseType == typeof(object)
                       ? null
                       : type.BaseType.FindInterfaceThatCloses(openType);
        }

        public static bool Closes(this Type type, Type openType)
        {
            if (type == null) return false;

            if (type.IsGenericType && type.GetGenericTypeDefinition() == openType) return true;

            foreach (var @interface in type.GetInterfaces())
            {
                if (@interface.Closes(openType)) return true;
            }

            Type baseType = type.BaseType;
            if (baseType == null) return false;

            bool closes = baseType.IsGenericType && baseType.GetGenericTypeDefinition() == openType;
            if (closes) return true;

            return type.BaseType != null && type.BaseType.Closes(openType);
        }

        public static string GetName(this Type type)
        {
            if (type.IsGenericType)
            {
                string[] parameters = Array.ConvertAll(type.GetGenericArguments(), t => t.GetName());
                string parameterList = String.Join(", ", parameters);
                return $"{type.Name}<{parameterList}>";
            }

            return type.Name;
        }

        public static bool IsConcrete(this Type type)
        {
            if (type == null) return false;

            return !type.IsAbstract && !type.IsInterface;
        }

        private static readonly IList<Type> _integerTypes = new List<Type>
                                                            {
                                                                typeof (byte),
                                                                typeof (short),
                                                                typeof (int),
                                                                typeof (long),
                                                                typeof (sbyte),
                                                                typeof (ushort),
                                                                typeof (uint),
                                                                typeof (ulong),
                                                                typeof (byte?),
                                                                typeof (short?),
                                                                typeof (int?),
                                                                typeof (long?),
                                                                typeof (sbyte?),
                                                                typeof (ushort?),
                                                                typeof (uint?),
                                                                typeof (ulong?)
                                                            };

    }

}
