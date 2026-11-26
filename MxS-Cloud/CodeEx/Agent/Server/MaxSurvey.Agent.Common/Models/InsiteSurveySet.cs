using MaxSurvey.Agent.Common.Models.Surveys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Models
{
    public class InsiteSurveySet
    {
        public InsiteSurveySet()
        {
            SurveyId = Guid.NewGuid();
        }
        public Guid TransactionId { get; set; }
        public Guid SurveyId { get; set; }
        public RawSurvey Survey { get; set; }
    }
}
