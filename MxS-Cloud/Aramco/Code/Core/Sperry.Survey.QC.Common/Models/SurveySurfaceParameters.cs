using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Common.Models
{
    public class SurveySurfaceParameters
    {
        public double? GravityFieldStrength = 1.0;

        public double? MagneticFieldStrength;

        public double? MagneticDip;

        public double? AzimuthSeed;

        public double? AzimuthTotalCorrection;

        public double? InclinationSeed;

        public double? GtotalLowLimit = -1.1;

        public double? GtotalHighLimit = 1.1;

        public double? BtotalLowLimit = 0.0;

        public double? BtotalHighLimit = 120000.0;

        public double? BtotalDeltaLimit = 60000.0;

        public double? BtotalCalculatedLowLimit = 0.0;

        public double? BtotalCalculatedHighLimit = 200000.0;

        public double? BtotalCalculatedDeltaLimit = 100000.0;

        public double? InclinationLowLimit = -180.0;

        public double? InclinationHighLimit = 180.0;

        public double? DipLowLimit = -200.0;

        public double? DipHighLimit = 200.0;

        public double? DipDeltaLimit = 200.0;

        public double? DipCalculatedLowLimit = -100.0;

        public double? DipCalculatedHighLimit = 100.0;

        public double? DipCalculatedDeltaLimit = 100.0;
    }
}
