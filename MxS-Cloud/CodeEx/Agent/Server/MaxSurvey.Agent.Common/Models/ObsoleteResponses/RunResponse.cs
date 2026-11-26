using MaxSurvey.Agent.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Models.ObsoleteResponses
{
    public class RunResponse : ResponseBase<MxSSurveySubmissionErrorCodes>
    {
        public Run[] Runs { get; set; }
    }
    public class ResponseBase<T> where T : struct
    {
        public bool Succeeded { get; set; }

        T _errorCode;
        public T ErrorCode
        {
            get
            {
                return _errorCode;
            }
            set
            {
                _errorCode = value;
                SetErrorMesage();
            }
        }

        private void SetErrorMesage()
        {
            Succeeded = false;
            ErrorMessage = ErrorCode.ToString();
        }

        public string ErrorMessage { get; set; }

    }
}
