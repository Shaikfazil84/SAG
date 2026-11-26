using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Models
{
    [Serializable]
    public class QueryRigTimeInformation
    {
        public DateTime RigTime { get; set; }
        public DateTime QueryTime { get; set; }
        public bool SurveyActive { get; set; }
    }
}
