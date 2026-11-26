using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Models
{
    [Serializable]
    public class ActiveWellRun
    {
        public string ServerName { get; set; } = string.Empty;
        public string ActiveWell { get; set; } = string.Empty;
        public string ActiveRun { get; set; } = string.Empty;
    }
}
