using Sperry.Survey.QC.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Common.Models
{
    public class WellboreSurveyStatusUpdate
    {
        public string WellboreId { get; set; }

        public Guid WellboreSurveyId { get; set; }

        public SurveyStatusEnum SurveyStatus { get; set; }

        public UserSelectedToolCode toolCode { get; set; }

        public string Comment { get; set; }
    }
}
