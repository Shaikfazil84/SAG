using System;
using System.Collections.Generic;
using System.Text;

namespace Sperry.Survey.QC.Common.Models
{
    public class SurveyStatusSummary
    {
        public int TotalSurveys { get; set; } = 0;

        public int TotalAutoRejectedSurveys { get; set; } = 0;

        public int TotalAutoApprovedSurveys { get; set; } = 0;

        public int TotalUserApprovedSurveys { get; set; } = 0;

        public int TotalUserRejectedSurveys { get; set; } = 0;

        public int TotalUnknownSurveys { get; set; } = 0;
    }
}
