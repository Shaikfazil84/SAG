using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.CoordSys.Common.Extensions
{
    public static  class StringExtensions
    {
        public static DateTime ConvertStringToDateTime(this string strDateTime, string strFormat)
        {
            DateTimeFormatInfo dateTimeFormatInfo = new DateTimeFormatInfo();
            dateTimeFormatInfo.ShortDatePattern = strFormat;
            DateTime result = DateTime.MinValue;
            DateTime.TryParse(strDateTime, dateTimeFormatInfo, DateTimeStyles.None, out result);
            return result;
        }
        public static bool IsEmpty(this string value)
        {
            return ((value == null) || (value.Length == 0));
        }
        public static T ParseEnum<T>(this string value)
        {
            return (T)Enum.Parse(typeof(T), value, ignoreCase: true);
        }
        public static bool IsNumeric(this string value)
        {
            float output;
            return float.TryParse(value, out output);
        }
        public static string Right(this string value, string findChar)
        {
            if (value == null)
            {
                throw new ArgumentNullException("value");
            }

            if (value.IndexOf(findChar) == -1)
            {
                return value;
            }

            return value.Substring(value.IndexOf(findChar) + 1);
        }
        public static string Left(this string value, string findChar)
        {
            if (value == null)
            {
                throw new ArgumentNullException("value");
            }

            if (value.IndexOf(findChar, System.StringComparison.Ordinal) == -1)
            {
                return value;
            }

            return value.Left(value.IndexOf(findChar, System.StringComparison.Ordinal).ToString());
        }

        public static string Reverse(this string value)
        {
            if (value.IsEmpty() || (value.Length == 1))
            {
                return value;
            }

            var chars = value.ToCharArray();
            Array.Reverse(chars);

            return new string(chars);
        }

        public static string StripFileExtension(this string target)
        {
            return (target.LastIndexOf('.') >= 0) ? target.Substring(0, target.LastIndexOf('.')) : target;
        }
    }
}
