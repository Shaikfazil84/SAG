using Sperry.Survey.QC.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Common.Models.ShortCollar
{
    public class ArcSinOutput
    {
        public SurveyValue Azimuth1 = new SurveyValue(null, string.Empty);

        public SurveyValue Azimuth2 = new SurveyValue(null, string.Empty);

        public SurveyDisplayStatus DisplayStatus = SurveyDisplayStatus.TotallyUnknown;
    }
}
