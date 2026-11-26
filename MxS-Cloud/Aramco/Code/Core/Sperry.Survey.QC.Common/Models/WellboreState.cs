using System;
using System.Collections.Generic;

namespace Sperry.Survey.QC.Common.Models
{
    public class WellboreState
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid WellboreInfoId { get; set; }

        public WellboreInfo WellboreInfo { get; set; }

        public int TotalSurveys { get; set; } = 0;

        public Dictionary<string, SurveyStatusSummary> ProcessSummary { get; set; } = new Dictionary<string, SurveyStatusSummary>();

        public DateTime? LastSurveyReceivedTime { get; set; }
    }
}
