using MaxSurvey.Agent.Common.Enums;
using MaxSurvey.Agent.Common.Models.Surveys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Models.ObsoleteResponses
{
    public class CorrectedSurveyResponse : ResponseBase<MxSSurveySubmissionErrorCodes>
    {
        public List<CorrectedInsiteSurvey> CorrectedSurveys { get; set; }

        public int TotalDefinitiveCorrectedSurveysInWell { get; set; }
    }
}
