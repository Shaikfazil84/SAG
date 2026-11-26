using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models.Surveys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.ObsoleteResponses
{
    public class CorrectedSurveyResponse : ResponseBase<MxSSurveySubmissionErrorCodes>
    {
        public List<CorrectedInsiteSurvey> CorrectedSurveys { get; set; }

        public int TotalDefinitiveCorrectedSurveysInWell { get; set; }
    }
}
