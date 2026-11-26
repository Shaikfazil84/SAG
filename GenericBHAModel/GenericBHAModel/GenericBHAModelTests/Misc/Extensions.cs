using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericBHAModel.Tests
{
    internal static class Extensions
    {
        public static bool ContainsAny(this string s, List<string> list)
        {
            foreach (string filter in list)
                if (s.Contains(filter))
                    return true;

            return false;
        }

        public static string FormatWith(this string s, params object[] args)
        {
            return string.Format(s, args);
        }
    }
}
