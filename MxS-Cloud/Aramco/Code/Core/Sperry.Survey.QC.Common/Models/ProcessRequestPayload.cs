using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Common.Models
{
    public class ProcessRequestPayload
    {
        public WellboreInfo WellboreInfo { get; set; }

        public List<WellboreSurvey> WellboreSurveys { get; set; }

        public bool ClearOldResults { get; set; } = false;
    }
}
