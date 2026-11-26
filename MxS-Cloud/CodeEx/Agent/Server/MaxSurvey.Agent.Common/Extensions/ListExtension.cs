using System;
using System.Collections.Generic;
using System.Linq;

namespace MaxSurvey.Agent.Common.Extensions
{
    public static class ListExtension
    {
        public static bool IsAllNull(this IEnumerable<double?> values)
        {
            foreach (double? value in values)
            {
                if (value.HasValue)
                {
                    return false;
                }
            }

            return true;
        }

        public static int Replace<T>(this IList<T> source, T oldValue, T newValue)
        {
            if (source == null)
                throw new ArgumentNullException(nameof(source));

            var index = source.IndexOf(oldValue);
            if (index != -1)
                source[index] = newValue;
            return index;
        }
    }
}
