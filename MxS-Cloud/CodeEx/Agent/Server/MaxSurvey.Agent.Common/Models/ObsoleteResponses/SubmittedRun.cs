using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.ObsoleteResponses
{
    public class SubmittedRun
    {
        public SubmittedRun()
        {
            SurveySet = new List<SubmittedSurvey>();
        }
        public string RunNumber { get; set; }
        
        public List<SubmittedSurvey> SurveySet { get; set; }
    }
}
