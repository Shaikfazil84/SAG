using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Common.Models.ShortCollar
{
    public class ShortCollarOutput
    {
        public SurveyValue Iterations = new SurveyValue(null, string.Empty);

        public SurveyValue BzCalc = new SurveyValue(null, string.Empty);

        public SurveyValue AbsoluteAzimuth = new SurveyValue(null, string.Empty);

        public bool AzimuthConverged;

        public SurveyValue AzimuthSeed = new SurveyValue(null, string.Empty);
    }
}
