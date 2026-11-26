using MaxSurvey.Agent.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Models
{
    public class UserSettings
    {
        public bool EnableSend { get; set; }
        public bool IsEnableSendAll { get; set; }
        public bool EnableReceive { get; set; }
        public bool IsEnableReceiveAll { get; set; }
        public bool EnableAudio { get; set; } = false;
        public NotificationOption NotifyOption { get; set; } = NotificationOption.BackCorrected;
    }
}
