using System;
using System.Collections.Generic;
using System.Text;

namespace Sperry.Survey.QC.Common.Models
{
    public class RangeCheckInfo
    {
        public RangeCheckInfo() { }

        public RangeCheckInfo(bool checkRangeLimits, float lowLimit, float highLimit, string unit) 
        { 
            CheckRangeLimits = checkRangeLimits;
            LowLimit = lowLimit;
            HighLimit = highLimit;
            Unit = unit;
        }

        public bool CheckRangeLimits { get; set; } = true;

        public float LowLimit { get; set; }

        public float HighLimit { get; set; }

        public string Unit {  get; set; }
    }
}
