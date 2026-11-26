using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Models
{
    [Serializable]
    public class GetDefaultServerSettings
    {
        public ActiveWellRun ActiveWellRun { get; set; } = null;
        public bool IsEnableSend { get;set; } = false;
        public bool IsEnableRecive { get; set; } = false;
        public bool IsEnableIfs { get; set; } = false;
        public string IfsRecordName { get; set; } = string.Empty;
        public string IfsDescription { get; set; } = string.Empty;
        public bool IsEnableSagMonitoring { get; set; } = false;
        public string SagDescription { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;
    }
}
