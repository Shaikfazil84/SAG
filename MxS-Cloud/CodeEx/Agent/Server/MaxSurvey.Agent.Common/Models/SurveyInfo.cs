using MaxSurvey.Agent.Common.Models.Surveys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Models
{
    public class SurveyInfo
    {
        public Guid SurveyId;

        public string WellId;

        public string RunNumber;

        public RawSurvey RawSurvey;

        public SurveyInfo(string well, string run, RawSurvey rawSurvey)
        {
            WellId = well;
            RunNumber = run;
            RawSurvey = rawSurvey;
            SurveyId = rawSurvey.Id;
        }
    }
}
