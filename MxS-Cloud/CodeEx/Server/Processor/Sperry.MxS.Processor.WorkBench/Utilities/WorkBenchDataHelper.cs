using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Processor.WorkBench.Utilities
{
    public static class WorkBenchDataHelper
    {
        public static string GetValue(double? nullable)
        {
            if (nullable == null)
            {
                return "n/a";
            }
            if (double.IsNaN(nullable.Value))
            {
                return "No IFR1";
            }
            return nullable.Value.ToString();
        }

        public static string GetValue(double value)
        {
            if (double.IsNaN(value))
                return string.Empty;
            return value.ToString();
        }
    }
}
