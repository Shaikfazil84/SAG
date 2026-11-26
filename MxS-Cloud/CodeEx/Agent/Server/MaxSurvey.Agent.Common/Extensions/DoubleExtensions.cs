using MaxSurvey.Agent.Common.Enums;
using MaxSurvey.Agent.Common.Helpers;
using MaxSurvey.Agent.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Extensions
{
    public static class DoubleExtensions
    {
        public static double Limit360(this double value)
        {
            const double limit = 360;
            var remind = value % limit;
            if (remind < 0)
                remind += limit;
            return remind;
        }

        public static double? Limit360(this double? value)
        {
            if (value.HasValue)
                return value.Value.Limit360();
            return value;
        }

        public static bool IsNaN(this double? value)
        {
            if (value.HasValue)
                return double.IsNaN(value.Value);
            return false;
        }

        public static bool CompareDouble(this double inputA, double inputB, double degree = DoubleFactor)
        {
            return Math.Abs(inputA - inputB) < degree;
        }

        private const double DoubleFactor = 0.000001 * 0.5;
        public static bool CompareDouble(this double? inputA, double? inputB, double degree = DoubleFactor)
        {
            if (!inputA.HasValue && !inputB.HasValue) return true;
            if (!inputA.HasValue || !inputB.HasValue) return false;
            return inputA.Value.CompareDouble(inputB.Value, degree);
        }

        public static bool CompareDoubleByFormat(this double? inputA, double? inputB, MxSFormatType formatType, MxSUnitSystemEnum unitSystem)
        {
            if (!inputA.HasValue && !inputB.HasValue)
            {
                return true;
            }

            if (!inputA.HasValue || !inputB.HasValue)
            {
                return false;
            }

            return inputA.Value.CompareDoubleByFormat(inputB.Value, formatType, unitSystem);
        }

        public static bool CompareDoubleByFormat(this double inputA, double inputB, MxSFormatType formatType, MxSUnitSystemEnum unitSystem)
        {
            Format precision = FormatHelper.GetPrecision(formatType, unitSystem);
            if (precision == null)
            {
                return inputA.CompareDouble(inputB);
            }

            return FormatHelper.GetRoundValueByPrecision(inputA, precision.Precision).CompareDouble(FormatHelper.GetRoundValueByPrecision(inputB, precision.Precision));
        }

    }
}
