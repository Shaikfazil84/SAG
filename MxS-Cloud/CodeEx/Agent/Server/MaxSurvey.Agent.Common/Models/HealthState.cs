using MaxSurvey.Agent.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Models
{
    [Serializable]
    public class HealthState
    {
        public string Name { get; set; }

        public MxSHealthStatusEnum Status { get; set; } = MxSHealthStatusEnum.Pass;

        public List<string> Message { get; set; } = new List<string>();
    }
}
