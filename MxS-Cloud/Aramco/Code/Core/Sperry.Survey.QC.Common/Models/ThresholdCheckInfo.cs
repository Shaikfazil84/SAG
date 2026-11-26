using System;
using System.Collections.Generic;
using System.Text;

namespace Sperry.Survey.QC.Common.Models
{
    public class ThresholdCheckInfo
    {
        public ThresholdCheckInfo() { }

        public ThresholdCheckInfo(bool checkRangeLimits, float threshold, string unit)
        {
            CheckThreshold = checkRangeLimits;
            Threshold = threshold;
            Unit = unit;
        }

        public bool CheckThreshold { get; set; } = true;

        public float Threshold { get; set; }

        public string Unit { get; set; }
    }
}
