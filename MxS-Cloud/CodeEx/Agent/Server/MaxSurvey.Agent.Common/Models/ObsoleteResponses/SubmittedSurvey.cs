using MaxSurvey.Agent.Common.Models.Surveys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.ObsoleteResponses
{
    public class SubmittedSurvey
    {
        public Guid TransactionId { get; set; }
        
        public RawSurvey Survey { get; set; }
    }
}
