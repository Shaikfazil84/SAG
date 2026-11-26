using Sperry.MxS.Core.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.ObsoleteResponses
{
    public class SubmitSurveysResponse
    {
        public SubmitSurveysResponse()
        {
            ErrorSubmitSurveyResponses = new List<SubmitSurveyResult>();
            SurveyIds = new Dictionary<DateTime, Guid>();
        }
        public Dictionary<DateTime, Guid> SurveyIds { get; set; }

        public List<SubmitSurveyResult> ErrorSubmitSurveyResponses { get; set; }

        public bool Succeeded { get; set; }

        public MxSSurveySubmissionErrorCodes ErrorCode { get; set; }

        public string ErrorMessage { get; set; }

        public void AddSuccessfulResult(DateTime date, Guid surveyId)
        {
            SurveyIds.Add(date, surveyId);
        }

        public void AddErrorResult(Guid transactionId, MxSSurveySubmissionErrorCodes errorCode, string runNumber)
        {
            var errorResult = new SubmitSurveyResult
            {
                ErrorCode = errorCode,
                RunNumber = runNumber,
                TransactionId = transactionId
            };
            ErrorSubmitSurveyResponses.Add(errorResult);
            ErrorCode = errorCode;
        }

    }
}
