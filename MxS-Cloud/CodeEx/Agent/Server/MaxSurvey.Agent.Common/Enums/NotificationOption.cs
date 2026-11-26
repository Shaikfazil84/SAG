using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Enums
{
    public enum NotificationOption
    {
        [Description("Show All")]
        ShowAll = 0,
        [Description("Show Back Corrected only")]
        BackCorrected = 1,
        [Description("Disable All")]
        DisableAll = 2
    }
}
