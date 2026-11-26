using MaxSurvey.Agent.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.ObsoleteResponses
{
    public class SubmitSurveyResult
    {
        public Guid Id { get; set; }
        
        public DateTime Date { get; set; }
        
        public MxSSurveySubmissionErrorCodes ErrorCode { get; set; }
        
        public Guid TransactionId { get; set; }
        
        public string RunNumber { get; set; }

        //rick: for backwards compatability in agent code.
        public string ErrorMessage
        {
            get { return ErrorCode.ToString(); }
        }

    }
}
