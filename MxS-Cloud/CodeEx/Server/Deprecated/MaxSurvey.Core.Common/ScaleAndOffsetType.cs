using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Core.Common.Enums
{
    public enum ScaleAndOffsetType
    {
        [Description("None")]
        None = 0,
        [Description("Reverse Polarity")]
        ReversePolarity = 1,
        [Description("Scale")]
        Scale = 2,
        [Description("Offset")]
        Offset = 3,
        [Description("Scale and Offset")]
        ScaleandOffset = 4,
    }
}
