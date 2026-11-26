using Sperry.MxS.Core.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Processor.WorkBench.Utilities
{
    public static class TotalCorrectionHelper
    {
        public static double CalculateTotalCorrection(double declination, double gridConvergence,
            MxSNorthReference referenceTo)
        {
            double totalCorrection = declination;
            switch (referenceTo)
            {
                case MxSNorthReference.Magnetic:
                    totalCorrection = 0;
                    break;
                case MxSNorthReference.Grid:
                    totalCorrection = (declination - gridConvergence);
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
