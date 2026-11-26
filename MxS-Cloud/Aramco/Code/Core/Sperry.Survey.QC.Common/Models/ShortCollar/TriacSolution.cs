using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Common.Models.ShortCollar
{
    public class TriacSolution
    {
        public SurveyValue Azimuth;

        public double ErrorMeasure;

        public double XcomponentErrorMeasure;

        public double YcomponentErrorMeasure;

        public TriacSolution(TriacSolution solution)
        {
            ErrorMeasure = solution.ErrorMeasure;
            XcomponentErrorMeasure = solution.XcomponentErrorMeasure;
            YcomponentErrorMeasure = solution.YcomponentErrorMeasure;
            Azimuth = new SurveyValue(solution.Azimuth.Value, solution.Azimuth.Error);
        }

        public TriacSolution()
        {
            Azimuth = new SurveyValue(null, string.Empty);
            ErrorMeasure = 0.0;
            XcomponentErrorMeasure = 0.0;
            YcomponentErrorMeasure = 0.0;
        }
    }
}
