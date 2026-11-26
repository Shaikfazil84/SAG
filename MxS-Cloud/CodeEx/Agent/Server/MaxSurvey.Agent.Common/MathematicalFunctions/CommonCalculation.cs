using Microsoft.VisualBasic;
using MaxSurvey.Agent.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MaxSurvey.Agent.Common.Models;

namespace MaxSurvey.Agent.Common.MathematicalFunctions
{
    public class CommonCalculation
    {
        private const double gcPi = 3.14159265358979;
        private const double gcPiOver2 = gcPi / 2;

        public static double CalculateTotalCorrection(double declination, double gridConvergence, MxSNorthReference referenceTo)
        {
            var totalCorrection = declination;
            switch (referenceTo)
            {
                case MxSNorthReference.Magnetic:
                    totalCorrection = 0;
                    break;
                case MxSNorthReference.Grid:
                    totalCorrection = declination - gridConvergence;
                    break;
                case MxSNorthReference.True:
                    totalCorrection = declination;
                    break;
                default:
                    break;
            }
            return totalCorrection;
        }
    }
}
