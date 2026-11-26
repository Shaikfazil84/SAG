using System;
using System.Collections.Generic;
using System.Text;

namespace Sperry.Survey.QC.Witsml.Common.Models
{
    public class ProcessRequestPayload
    {
        public WellboreInfo WellboreInfo { get; set; }

        public List<WellboreSurvey> WellboreSurveys { get; set; }

        public bool ClearOldResults { get; set; } = false;
    }
}