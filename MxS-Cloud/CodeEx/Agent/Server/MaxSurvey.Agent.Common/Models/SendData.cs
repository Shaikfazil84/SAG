using MaxSurvey.Agent.Common.Models.Surveys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Models
{
    public class SendData
    {
        public string WellID { get; set; }

        public string RunNumber { get; set; }

        public List<RawSurvey> RawSurveys { get; set; }
    }
}
