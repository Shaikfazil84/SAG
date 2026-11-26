using Sperry.Survey.QC.Common.Enums;
using Sperry.Survey.QC.Common.Models;
using Sperry.Survey.QC.Common.Models.ShortCollar;

namespace Sperry.Survey.QC.Common.Interfaces
{
    public interface ISurveyCalculations
    {
        SurveyValue CalculateHighSideToolface(GravityInputs gravityInputs, SurveySurfaceParameters surveySurfaceParameters);
        
        SurveyValue CalculateInclination(GravityInputs gravityInputs, SurveySurfaceParameters surveySurfaceParameters);
        
        SurveyValue CalculateRawAzimuth(MagneticInputs magneticInput, GravityInputs gravityInputs, SurveySurfaceParameters surveySurfaceParameters, double? inclination, double? highSideToolface);

        SurveyValue CalculateAzimuthSeedForShortCollar(MagneticInputs magneticInput, SurveySurfaceParameters surveySurfaceParameters, double? azimuthGuess, double? inclination, double? highSideToolface);

        TriacOutput CalculateTriac(ShortCollarInput scIn);

        ArcSinOutput CalculateArcSin(ShortCollarInput scIn);

        SurveyDisplayStatus CalculateDisplayStatus(SurveyDisplayStatus arcsinStat, SurveyDisplayStatus triacStat);

        string CalculateAmbiguityStatus(SurveyDisplayStatus status);

        SurveyValue CalculateBzCalc(double? azimuth, double? inclination, double? magFieldStrength, double? magFieldDip);

        SurveyValue CalculateBtotalCalc(double? Bx, double? By, double? BzCalc, double? lowLimit, double? highLimit);

        SurveyValue CalculateDipCalc(double? Bx, double? By, double? BzCalc, double? highSideToolface, double? inclination, double? lowLimit, double? highLimit);
    }
}