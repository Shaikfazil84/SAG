using System;
using System.Collections.Generic;
using System.Text;

namespace Sperry.Survey.QC.Common.Models
{
    public class WellboreSurveyResponsePayload
    {
        public WellboreState WellboreState { get; set; }

        public List<WellboreSurvey> WellboreSurveys { get; set; }
    }
}
