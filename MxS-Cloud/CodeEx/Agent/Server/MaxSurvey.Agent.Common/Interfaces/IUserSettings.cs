using MaxSurvey.Agent.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Interfaces
{
    public interface IUserSettings
    {
        string AudioFilePath { get; set; }
        bool EnableAudio { get; set; }
        bool EnableSend { get; set; }
        bool EnableReceive { get; set; }
        bool EnableIfs { get; set; }
        string IfsRecordName { get; set; }
        string IfsDescription { get; set; }
        string IfsDepthVariable { get; set; }
        string IfsInclinationVariable { get; set; }
        string IfsAzimuthVariable { get; set; }
        bool EnableSagMonitoring { get; set; }
        string SagDescription { get; set; }
        NotificationOption NotifyOption { get; set; }
        
    }
}
