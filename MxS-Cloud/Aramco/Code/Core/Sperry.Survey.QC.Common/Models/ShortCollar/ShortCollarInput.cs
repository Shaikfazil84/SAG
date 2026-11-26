using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Common.Models.ShortCollar
{
    public class ShortCollarInput
    {
        public SurveyValue Bx;

        public SurveyValue By;

        public SurveyValue Inclination;

        public SurveyValue HighSideToolface;

        public SurveyValue MagneticFieldStrength;

        public SurveyValue MagneticDip;

        public SurveyValue AzimuthSeed;

        public SurveyValue TotalAzCorrection;

        public ShortCollarInput(double? bx, double? by, double? inclination, double? highSideToolface, double? magneticFieldStrength, double? magneticDip, double? azimuthSeed, double? totalAzCorrection)
        {
            Bx = new SurveyValue(bx, "");
            By = new SurveyValue(by, "");
            Inclination = new SurveyValue(inclination, "");
            HighSideToolface = new SurveyValue(highSideToolface, "");
            MagneticFieldStrength = new SurveyValue(magneticFieldStrength, "");
            MagneticDip = new SurveyValue(magneticDip, "");
            AzimuthSeed = new SurveyValue(azimuthSeed, "");
            TotalAzCorrection = new SurveyValue(totalAzCorrection, "");
        }
    }
}
