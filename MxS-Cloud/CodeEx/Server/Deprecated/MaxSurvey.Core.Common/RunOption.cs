using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Core.Common.Enums
{
    public enum RunOption
    {
        [Description("Static")]
        Static = 0,
        [Description("Start/End Depth")]
        Depth = 1,
        [Description("Start/End Time")]
        Time = 2,
        [Description("Last Run")]
        LastRun = 3
    }
}