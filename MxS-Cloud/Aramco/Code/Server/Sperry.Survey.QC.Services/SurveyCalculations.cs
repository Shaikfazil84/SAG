using Sperry.Survey.QC.Common.Constants;
using Sperry.Survey.QC.Common.Enums;
using Sperry.Survey.QC.Common.Interfaces;
using Sperry.Survey.QC.Common.Models;
using Sperry.Survey.QC.Common.Models.ShortCollar;

namespace Sperry.Survey.QC.Common
{
    public class SurveyCalculations : ISurveyCalculations
    {
        #region InterfaceImplementation

        public SurveyValue CalculateInclination(GravityInputs gravityInputs, SurveySurfaceParameters surveySurfaceParameters)
        {
            SurveyValue surveyValue = new SurveyValue(null, string.Empty);
            if (gravityInputs.Gx.HasValue && gravityInputs.Gy.HasValue && gravityInputs.Gz.HasValue)
            {
                SurveyValue surveyValue2 = CalculateGtotal(gravityInputs.Gx, gravityInputs.Gy, gravityInputs.Gz, -100.0, 100.0);
                if (surveyValue2.Value == 0.0)
                {
                    surveyValue.Error = SurveyError.Div0;
                }
                else
                {
                    if (Math.Abs(gravityInputs.Gz.Value) <= Math.Abs(surveyValue2.Value.Value))
                    {
                        surveyValue.Value = Math.Acos(gravityInputs.Gz.Value / surveyValue2.Value.Value);
                    }
                    else
                    {
                        surveyValue.Value = Math.PI / 2.0;
                    }

                    surveyValue.Value *= SurveyConstants.RadiansToDegrees;
                    surveyValue.Value = Limit360(surveyValue.Value.Value);
                }
            }
            else if (gravityInputs.Gx.HasValue && gravityInputs.Gy.HasValue)
            {
                surveyValue = CalculateIncFromGoxy(gravityInputs.Gx.Value, gravityInputs.Gy.Value, surveySurfaceParameters.GravityFieldStrength);
            }
            else if (gravityInputs.Gz.HasValue)
            {
                surveyValue = CalculateIncFromGz(gravityInputs.Gz.Value, surveySurfaceParameters.GravityFieldStrength);
            }
            else
            {
                surveyValue.Error = SurveyError.DataNotAvailable;
            }

            if (surveyValue.Error == string.Empty)
            {
                if (surveyValue.Value < surveySurfaceParameters.InclinationLowLimit.Value)
                {
                    surveyValue.Error = SurveyError.LowLimit;
                }

                if (surveyValue.Value > surveySurfaceParameters.InclinationHighLimit.Value)
                {
                    surveyValue.Error = SurveyError.HighLimit;
                }
            }

            return surveyValue;
        }

        public SurveyValue CalculateHighSideToolface(GravityInputs gravityInputs, SurveySurfaceParameters surveySurfaceParameters)
        {
            SurveyValue surveyValue = new SurveyValue(null, string.Empty);
            if (gravityInputs.Gx.HasValue && gravityInputs.Gy.HasValue)
            {
                surveyValue.Value = Math.Atan2(gravityInputs.Gy.Value, gravityInputs.Gx.Value);
            }
            else if (gravityInputs.Gx.HasValue && gravityInputs.Gz.HasValue)
            {
                double num = surveySurfaceParameters.GravityFieldStrength.Value * surveySurfaceParameters.GravityFieldStrength.Value - gravityInputs.Gx.Value * gravityInputs.Gx.Value - gravityInputs.Gz.Value * gravityInputs.Gz.Value;
                if (num < 0.0)
                {
                    surveyValue.Error = SurveyError.SquareRootOfNeg;
                }
                else
                {
                    double y = Math.Pow(num, 0.5);
                    surveyValue.Value = Math.Atan2(y, gravityInputs.Gx.Value);
                }
            }
            else if (gravityInputs.Gy.HasValue && gravityInputs.Gz.HasValue)
            {
                double num2 = surveySurfaceParameters.GravityFieldStrength.Value * surveySurfaceParameters.GravityFieldStrength.Value - gravityInputs.Gy.Value * gravityInputs.Gy.Value - gravityInputs.Gz.Value * gravityInputs.Gz.Value;
                if (num2 < 0.0)
                {
                    surveyValue.Error = SurveyError.SquareRootOfNeg;
                }
                else
                {
                    double x = Math.Pow(num2, 0.5);
                    surveyValue.Value = Math.Atan2(gravityInputs.Gy.Value, x);
                }
            }
            else
            {
                surveyValue.Error = SurveyError.DataNotAvailable;
            }

            if (surveyValue.Value.HasValue)
            {
                surveyValue.Value *= SurveyConstants.RadiansToDegrees;
                surveyValue.Value = 180.0 - surveyValue.Value;
                surveyValue.Value = Limit360(surveyValue.Value.Value);
            }
            else
            {
                surveyValue.Error = SurveyError.DataNotAvailable;
            }

            return surveyValue;
        }

        public SurveyValue CalculateRawAzimuth(MagneticInputs magneticInput, GravityInputs gravityInputs, SurveySurfaceParameters surveySurfaceParameters, double? inclination, double? highSideToolface)
        {
            SurveyValue surveyValue = new SurveyValue(null, string.Empty);
            if (!magneticInput.Bx.HasValue || !magneticInput.By.HasValue || !magneticInput.Bz.HasValue || !highSideToolface.HasValue || !inclination.HasValue)
            {
                surveyValue.Error = SurveyError.DataNotAvailable;
            }
            else
            {
                highSideToolface *= SurveyConstants.DegreesToRadians;
                inclination *= SurveyConstants.DegreesToRadians;
                double num = magneticInput.Bx.Value * Math.Sin(highSideToolface.Value) + magneticInput.By.Value * Math.Cos(highSideToolface.Value);
                double x = (magneticInput.Bx.Value * Math.Cos(highSideToolface.Value) - magneticInput.By.Value * Math.Sin(highSideToolface.Value)) * Math.Cos(inclination.Value) + magneticInput.Bz.Value * Math.Sin(inclination.Value);
                surveyValue.Value = Math.Atan2(0.0 - num, x);
                if (!surveyValue.Value.HasValue)
                {
                    surveyValue.Error = SurveyError.DataNotAvailable;
                }

                surveyValue.Value *= SurveyConstants.RadiansToDegrees;
                if (surveySurfaceParameters.AzimuthTotalCorrection.HasValue)
                {
                    surveyValue.Value = Limit360(surveyValue.Value.Value + surveySurfaceParameters.AzimuthTotalCorrection.Value);
                }
                else
                {
                    surveyValue.Value = Limit360(surveyValue.Value.Value);
                }
            }

            return surveyValue;
        }

        public SurveyValue CalculateAzimuthSeedForShortCollar(MagneticInputs magneticInput, SurveySurfaceParameters surveySurfaceParameters, double? azimuthGuess, double? inclination, double? highSideToolface)
        {
            SurveyValue surveyValue = new SurveyValue(double.MinValue, string.Empty);
            if (!inclination.HasValue)
            {
                surveyValue.Error = SurveyError.DataNotAvailable;
            }
            else if (inclination.Value > 85.0 && inclination.Value < 95.0)
            {
                surveyValue.Value = azimuthGuess;
            }
            else if (!magneticInput.Bx.HasValue || !magneticInput.By.HasValue || !highSideToolface.HasValue || !inclination.HasValue)
            {
                surveyValue.Value = azimuthGuess;
            }
            else
            {
                highSideToolface *= SurveyConstants.DegreesToRadians;
                inclination *= SurveyConstants.DegreesToRadians;
                double magneticDip = surveySurfaceParameters.MagneticDip.Value * SurveyConstants.DegreesToRadians;
                double num = magneticInput.Bx.Value * Math.Cos(highSideToolface.Value) - magneticInput.By.Value * Math.Sin(highSideToolface.Value);
                double y = magneticInput.Bx.Value * Math.Sin(highSideToolface.Value) + magneticInput.By.Value * Math.Cos(highSideToolface.Value);
                double num2 = surveySurfaceParameters.MagneticFieldStrength.Value * Math.Sin(magneticDip);
                surveyValue.Value = Math.Atan2(y, (num + num2 * Math.Sin(inclination.Value)) / Math.Cos(inclination.Value));
                surveyValue.Value *= SurveyConstants.RadiansToDegrees;
            }

            return surveyValue;
        }

        public ArcSinOutput CalculateArcSin(ShortCollarInput scIn)
        {
            ArcSinOutput arcSinOutput = new ArcSinOutput();
            if (!scIn.Bx.Value.HasValue || !scIn.By.Value.HasValue || !scIn.Inclination.Value.HasValue || !scIn.HighSideToolface.Value.HasValue || !scIn.MagneticFieldStrength.Value.HasValue || !scIn.MagneticDip.Value.HasValue)
            {
                arcSinOutput.DisplayStatus = SurveyDisplayStatus.TotallyUnknown;
                return arcSinOutput;
            }

            double num = scIn.Inclination.Value.Value * SurveyConstants.DegreesToRadians;
            if (num <= 1.553343 || num >= 1.5882496)
            {
                arcSinOutput.DisplayStatus = SurveyDisplayStatus.TotallyUnknown;
                return arcSinOutput;
            }

            double num2 = scIn.HighSideToolface.Value.Value * SurveyConstants.DegreesToRadians;
            double num3 = scIn.MagneticDip.Value.Value * SurveyConstants.DegreesToRadians;
            double num4 = scIn.MagneticFieldStrength.Value.Value * Math.Cos(num3);
            _ = scIn.MagneticFieldStrength.Value.Value;
            Math.Sin(num3);
            double num5 = (-1.0 * Math.Sin(num2) * scIn.Bx.Value.Value - Math.Cos(num2) * scIn.By.Value.Value) / num4;
            if (num5 < -1.0 || num5 > 1.0)
            {
                arcSinOutput.Azimuth1.Value = 90.0 + scIn.TotalAzCorrection.Value.Value;
                arcSinOutput.Azimuth2.Value = 270.0 + scIn.TotalAzCorrection.Value.Value;
                arcSinOutput.DisplayStatus = SurveyDisplayStatus.NearDueEastOrNearDueWest;
            }
            else
            {
                arcSinOutput.Azimuth1.Value = Math.Asin(num5);
                if (arcSinOutput.Azimuth1.Value >= 0.0)
                {
                    arcSinOutput.Azimuth2.Value = Math.PI - arcSinOutput.Azimuth1.Value;
                }
                else
                {
                    arcSinOutput.Azimuth2.Value = -Math.PI - arcSinOutput.Azimuth1.Value;
                }

                arcSinOutput.Azimuth1.Value = arcSinOutput.Azimuth1.Value * SurveyConstants.RadiansToDegrees;
                arcSinOutput.Azimuth1.Value = Limit360(arcSinOutput.Azimuth1.Value.Value + scIn.TotalAzCorrection.Value.Value);
                arcSinOutput.Azimuth2.Value = arcSinOutput.Azimuth2.Value * SurveyConstants.RadiansToDegrees;
                arcSinOutput.Azimuth2.Value = Limit360(arcSinOutput.Azimuth2.Value.Value + scIn.TotalAzCorrection.Value.Value);
                arcSinOutput.DisplayStatus = SurveyDisplayStatus.ArcSinAmbiguous;
            }

            return arcSinOutput;
        }

        public TriacOutput CalculateTriac(ShortCollarInput scIn)
        {
            TriacOutput triacOutput = new TriacOutput();
            if (!scIn.Bx.Value.HasValue || !scIn.By.Value.HasValue || !scIn.Inclination.Value.HasValue || !scIn.HighSideToolface.Value.HasValue || !scIn.MagneticFieldStrength.Value.HasValue || !scIn.MagneticDip.Value.HasValue)
            {
                triacOutput.DisplayStatus = SurveyDisplayStatus.TotallyUnknown;
                return triacOutput;
            }

            double num = scIn.Inclination.Value.Value * SurveyConstants.DegreesToRadians;
            if (num > 1.553343 && num < 1.5882496)
            {
                triacOutput.DisplayStatus = SurveyDisplayStatus.TotallyUnknown;
                return triacOutput;
            }

            double num2 = scIn.HighSideToolface.Value.Value * SurveyConstants.DegreesToRadians;
            double num3 = scIn.MagneticDip.Value.Value * SurveyConstants.DegreesToRadians;
            double[] array = new double[3];
            double num4 = scIn.Bx.Value.Value * Math.Cos(num2) - scIn.By.Value.Value * Math.Sin(num2);
            double num5 = scIn.Bx.Value.Value * Math.Sin(num2) + scIn.By.Value.Value * Math.Cos(num2);
            double num6 = scIn.MagneticFieldStrength.Value.Value * Math.Cos(num3);
            double num7 = scIn.MagneticFieldStrength.Value.Value * Math.Sin(num3);
            double y = -1.0 * num5;
            double x = (num4 + num7 * Math.Sin(num)) / Math.Cos(num);
            double num8 = Math.Atan2(y, x);
            if (num8 < 0.0)
            {
                num8 += Math.PI * 2.0;
            }

            if (num8 >= 0.0 && num8 < Math.PI / 2.0)
            {
                array[0] = Math.PI / 4.0;
                array[1] = Math.PI * 3.0 / 4.0;
                array[2] = Math.PI / 2.0;
            }
            else if (num8 >= Math.PI / 2.0 && num8 < Math.PI)
            {
                array[0] = Math.PI * 3.0 / 4.0;
                array[1] = Math.PI / 4.0;
                array[2] = Math.PI / 2.0;
            }
            else if (num8 >= Math.PI && num8 < 4.71238898038469)
            {
                array[0] = 3.9269908169872414;
                array[1] = 5.497787143782138;
                array[2] = 4.71238898038469;
            }
            else
            {
                array[0] = 5.497787143782138;
                array[1] = 3.9269908169872414;
                array[2] = 4.71238898038469;
            }

            for (int i = 0; i < 3; i++)
            {
                bool flag = false;
                int num9 = 0;
                double num10 = 1.0;
                while (num9 < 21 && num10 > (double)SurveyConstants.Epsilon)
                {
                    double num11 = num6 * Math.Cos(array[i]) * Math.Sin(num) + num7 * Math.Cos(num);
                    y = -1.0 * num5;
                    x = num4 * Math.Cos(num) + num11 * Math.Sin(num);
                    triacOutput.Solution[i].Azimuth.Value = Math.Atan2(y, x);
                    if (triacOutput.Solution[i].Azimuth.Value < 0.0)
                    {
                        triacOutput.Solution[i].Azimuth.Value += Math.PI * 2.0;
                    }

                    double num12 = triacOutput.Solution[i].Azimuth.Value.Value - array[i];
                    y = num6 * Math.Pow(Math.Sin(num), 2.0) * Math.Sin(array[i]) * Math.Sin(triacOutput.Solution[i].Azimuth.Value.Value) * Math.Cos(triacOutput.Solution[i].Azimuth.Value.Value);
                    x = num4 * Math.Cos(num) + num11 * Math.Sin(num);
                    if (x == 0.0)
                    {
                        flag = true;
                        break;
                    }

                    double num13 = y / x - 1.0;
                    double num14 = array[i];
                    array[i] = num14 - num12 / num13;
                    num10 = Math.Abs(array[i] - num14);
                    num9++;
                    flag = !(num10 > 1E-06);
                }

                if (flag)
                {
                    double num15 = num6 * Math.Cos(num2) * Math.Cos(num) * Math.Cos(triacOutput.Solution[i].Azimuth.Value.Value) - num6 * Math.Sin(num2) * Math.Sin(triacOutput.Solution[i].Azimuth.Value.Value) - Math.Cos(num2) * Math.Sin(num) * num7;
                    double num16 = -1.0 * num6 * Math.Sin(num2) * Math.Cos(num) * Math.Cos(triacOutput.Solution[i].Azimuth.Value.Value) - num6 * Math.Cos(num2) * Math.Sin(triacOutput.Solution[i].Azimuth.Value.Value) + Math.Sin(num2) * Math.Sin(num) * num7;
                    triacOutput.Solution[i].ErrorMeasure = Math.Pow(scIn.Bx.Value.Value - num15, 2.0) + Math.Pow(scIn.By.Value.Value - num16, 2.0);
                    triacOutput.Solution[i].XcomponentErrorMeasure = Math.Pow(scIn.Bx.Value.Value - num15, 2.0);
                    triacOutput.Solution[i].YcomponentErrorMeasure = Math.Pow(scIn.By.Value.Value - num16, 2.0);
                }
                else
                {
                    triacOutput.Solution[i].Azimuth.Value = null;
                    triacOutput.Solution[i].ErrorMeasure = 3.4E+38;
                    triacOutput.Solution[i].XcomponentErrorMeasure = 3.4E+38;
                    triacOutput.Solution[i].YcomponentErrorMeasure = 3.4E+38;
                }
            }

            int[] array2 = OrderTheseErrorMeasuresSmallToLarge(triacOutput.Solution);
            bool flag2 = false;
            if ((num < 1.553343077 && num >= 1.483529905) || (num > 1.588249663 && num <= 1.658062835))
            {
                flag2 = true;
            }

            if (!triacOutput.Solution[0].Azimuth.Value.HasValue && !triacOutput.Solution[1].Azimuth.Value.HasValue && !triacOutput.Solution[2].Azimuth.Value.HasValue)
            {
                triacOutput.DisplayStatus = SurveyDisplayStatus.TotallyUnknown;
            }
            else if (ThereIsOnlyOneSolution(triacOutput.Solution))
            {
                for (int j = 0; j < triacOutput.Solution.Length; j++)
                {
                    if (triacOutput.Solution[j].Azimuth.Value.HasValue)
                    {
                        triacOutput.Ambiguous1 = new TriacSolution(triacOutput.Solution[j]);
                        triacOutput.Ambiguous1.ErrorMeasure = Math.Sqrt(triacOutput.Ambiguous1.ErrorMeasure);
                        if (triacOutput.Ambiguous1.XcomponentErrorMeasure > 0.5 || triacOutput.Ambiguous1.YcomponentErrorMeasure > 0.5)
                        {
                            triacOutput.DisplayStatus = SurveyDisplayStatus.TriacOneSolutionAbnormalCondition;
                        }
                        else
                        {
                            triacOutput.DisplayStatus = SurveyDisplayStatus.TriacOneSolution;
                        }
                    }
                }
            }
            else if (AreTheseThreeValuesAboutEqual(triacOutput.Solution[0].Azimuth.Value, triacOutput.Solution[1].Azimuth.Value, triacOutput.Solution[2].Azimuth.Value))
            {
                triacOutput.Ambiguous1 = new TriacSolution(triacOutput.Solution[array2[0]]);
                triacOutput.Ambiguous1.ErrorMeasure = Math.Sqrt(triacOutput.Ambiguous1.ErrorMeasure);
                if (triacOutput.Ambiguous1.XcomponentErrorMeasure > 0.5 || triacOutput.Ambiguous1.YcomponentErrorMeasure > 0.5)
                {
                    triacOutput.DisplayStatus = SurveyDisplayStatus.TriacOneSolutionAbnormalCondition;
                }
                else
                {
                    triacOutput.DisplayStatus = SurveyDisplayStatus.TriacOneSolution;
                }
            }
            else if (!AreTheseTwoValuesSignificantlyDifferent(triacOutput.Solution[array2[0]].Azimuth.Value, triacOutput.Solution[array2[1]].Azimuth.Value))
            {
                if (DoesThisNumberLieInTheDangerZone(triacOutput.Solution[array2[0]].Azimuth.Value.Value) && flag2 && triacOutput.Solution[array2[2]].Azimuth.Value.HasValue && triacOutput.Solution[array2[2]].Azimuth.Value != triacOutput.Solution[array2[0]].Azimuth.Value)
                {
                    triacOutput.Ambiguous1 = new TriacSolution(triacOutput.Solution[array2[0]]);
                    triacOutput.Ambiguous1.ErrorMeasure = Math.Sqrt(triacOutput.Ambiguous1.ErrorMeasure);
                    triacOutput.Ambiguous2 = new TriacSolution(triacOutput.Solution[array2[2]]);
                    triacOutput.Ambiguous2.ErrorMeasure = Math.Sqrt(triacOutput.Ambiguous2.ErrorMeasure);
                    if (triacOutput.Ambiguous1.XcomponentErrorMeasure > 0.5 || triacOutput.Ambiguous1.YcomponentErrorMeasure > 0.5)
                    {
                        triacOutput.DisplayStatus = SurveyDisplayStatus.TriacOneSolutionAbnormalCondition;
                    }
                    else
                    {
                        triacOutput.DisplayStatus = SurveyDisplayStatus.TriacOneSolution;
                    }
                }
                else
                {
                    triacOutput.Ambiguous1 = new TriacSolution(triacOutput.Solution[array2[0]]);
                    triacOutput.Ambiguous1.ErrorMeasure = Math.Sqrt(triacOutput.Ambiguous1.ErrorMeasure);
                    if (triacOutput.Ambiguous1.XcomponentErrorMeasure > 0.5 || triacOutput.Ambiguous1.YcomponentErrorMeasure > 0.5)
                    {
                        triacOutput.DisplayStatus = SurveyDisplayStatus.TriacOneSolutionAbnormalCondition;
                    }
                    else
                    {
                        triacOutput.DisplayStatus = SurveyDisplayStatus.TriacOneSolution;
                    }
                }
            }
            else if (AreTheTwoSmallestOfTheseThreeNumbersAboutEqual(triacOutput.Solution[0].ErrorMeasure, triacOutput.Solution[1].ErrorMeasure, triacOutput.Solution[2].ErrorMeasure))
            {
                triacOutput.Ambiguous1 = new TriacSolution(triacOutput.Solution[array2[0]]);
                triacOutput.Ambiguous1.ErrorMeasure = Math.Sqrt(triacOutput.Ambiguous1.ErrorMeasure);
                triacOutput.Ambiguous2 = new TriacSolution(triacOutput.Solution[array2[1]]);
                triacOutput.Ambiguous2.ErrorMeasure = Math.Sqrt(triacOutput.Ambiguous2.ErrorMeasure);
                if (triacOutput.Ambiguous1.XcomponentErrorMeasure > 0.5 || triacOutput.Ambiguous1.YcomponentErrorMeasure > 0.5)
                {
                    triacOutput.DisplayStatus = SurveyDisplayStatus.TriacOneSolutionAbnormalCondition;
                }
                else
                {
                    triacOutput.DisplayStatus = SurveyDisplayStatus.TriacOneSolution;
                }
            }
            else if (triacOutput.Solution[array2[0]].XcomponentErrorMeasure > 0.5 || triacOutput.Solution[array2[0]].YcomponentErrorMeasure > 0.5 || triacOutput.Solution[array2[0]].ErrorMeasure * 2.0 > triacOutput.Solution[array2[1]].ErrorMeasure)
            {
                triacOutput.Ambiguous1 = new TriacSolution(triacOutput.Solution[array2[0]]);
                triacOutput.Ambiguous1.ErrorMeasure = Math.Sqrt(triacOutput.Ambiguous1.ErrorMeasure);
                triacOutput.Ambiguous2 = new TriacSolution(triacOutput.Solution[array2[1]]);
                triacOutput.Ambiguous2.ErrorMeasure = Math.Sqrt(triacOutput.Ambiguous2.ErrorMeasure);
                triacOutput.DisplayStatus = SurveyDisplayStatus.TriacAmbiguousAbnormalCondition;
            }
            else if (!DoesThisNumberLieInTheDangerZone(triacOutput.Solution[array2[0]].Azimuth.Value.Value) && !flag2)
            {
                triacOutput.Ambiguous1 = new TriacSolution(triacOutput.Solution[array2[0]]);
                triacOutput.Ambiguous1.ErrorMeasure = Math.Sqrt(triacOutput.Ambiguous1.ErrorMeasure);
                triacOutput.DisplayStatus = SurveyDisplayStatus.TriacOneSolution;
            }
            else if (!DoesThisNumberLieInTheDangerZone(triacOutput.Solution[array2[0]].Azimuth.Value.Value) && triacOutput.Solution[array2[0]].ErrorMeasure * 5.0 < triacOutput.Solution[array2[1]].ErrorMeasure)
            {
                triacOutput.Ambiguous1 = new TriacSolution(triacOutput.Solution[array2[0]]);
                triacOutput.Ambiguous1.ErrorMeasure = Math.Sqrt(triacOutput.Ambiguous1.ErrorMeasure);
                triacOutput.DisplayStatus = SurveyDisplayStatus.TriacOneSolution;
            }
            else
            {
                triacOutput.Ambiguous1 = new TriacSolution(triacOutput.Solution[array2[0]]);
                triacOutput.Ambiguous1.ErrorMeasure = Math.Sqrt(triacOutput.Ambiguous1.ErrorMeasure);
                triacOutput.Ambiguous2 = new TriacSolution(triacOutput.Solution[array2[1]]);
                triacOutput.Ambiguous2.ErrorMeasure = Math.Sqrt(triacOutput.Ambiguous2.ErrorMeasure);
                triacOutput.DisplayStatus = SurveyDisplayStatus.TriacAmbiguous;
            }

            for (int k = 0; k < 3; k++)
            {
                if (triacOutput.Solution[k].Azimuth.Value.HasValue)
                {
                    triacOutput.Solution[k].Azimuth.Value = Limit360(triacOutput.Solution[k].Azimuth.Value.Value * SurveyConstants.RadiansToDegrees + scIn.TotalAzCorrection.Value.Value);
                    triacOutput.Solution[k].ErrorMeasure = Math.Pow(triacOutput.Solution[k].ErrorMeasure, 0.5);
                }
            }

            if (triacOutput.Ambiguous1.Azimuth.Value.HasValue)
            {
                triacOutput.Ambiguous1.Azimuth.Value = Limit360(triacOutput.Ambiguous1.Azimuth.Value.Value * SurveyConstants.RadiansToDegrees + scIn.TotalAzCorrection.Value.Value);
            }

            if (triacOutput.Ambiguous2.Azimuth.Value.HasValue)
            {
                triacOutput.Ambiguous2.Azimuth.Value = Limit360(triacOutput.Ambiguous2.Azimuth.Value.Value * SurveyConstants.RadiansToDegrees + scIn.TotalAzCorrection.Value.Value);
            }

            return triacOutput;
        }

        public SurveyDisplayStatus CalculateDisplayStatus(SurveyDisplayStatus arcsinStat, SurveyDisplayStatus triacStat)
        {
            SurveyDisplayStatus result = SurveyDisplayStatus.TotallyUnknown;
            if (arcsinStat != SurveyDisplayStatus.TotallyUnknown)
            {
                result = arcsinStat;
            }
            else if (triacStat != SurveyDisplayStatus.TotallyUnknown)
            {
                result = triacStat;
            }

            return result;
        }

        public string CalculateAmbiguityStatus(SurveyDisplayStatus status)
        {
            string text = null;
            if (status == SurveyDisplayStatus.TriacOneSolution || status == SurveyDisplayStatus.TriacOneSolutionAbnormalCondition)
            {
                return "First";
            }

            return "";
        }

        public SurveyValue CalculateBzCalc(double? azimuth, double? inclination, double? magFieldStrength, double? magFieldDip)
        {
            SurveyValue surveyValue = new SurveyValue(null, string.Empty);
            if (!azimuth.HasValue || !inclination.HasValue || !magFieldStrength.HasValue || !magFieldDip.HasValue || !azimuth.HasValue || !inclination.HasValue || !magFieldStrength.HasValue || !magFieldDip.HasValue)
            {
                surveyValue.Error = SurveyError.DataNotAvailable;
            }

            double num = magFieldDip.Value * SurveyConstants.DegreesToRadians;
            double num2 = magFieldStrength.Value * Math.Cos(num);
            double num3 = magFieldStrength.Value * Math.Sin(num);
            double num4 = inclination.Value * SurveyConstants.DegreesToRadians;
            double num5 = Math.Cos(num4);
            double num6 = Math.Sin(num4);
            double d = azimuth.Value * SurveyConstants.DegreesToRadians;
            surveyValue.Value = num2 * Math.Cos(d) * num6 + num3 * num5;
            return surveyValue;
        }

        public SurveyValue CalculateBtotalCalc(double? Bx, double? By, double? BzCalc, double? lowLimit, double? highLimit)
        {
            SurveyValue surveyValue = new SurveyValue(null, string.Empty);
            if (!Bx.HasValue || !By.HasValue || !BzCalc.HasValue)
            {
                surveyValue.Error = SurveyError.DataNotAvailable;
            }
            else
            {
                SurveyValue surveyValue2 = CalculateBoxy(Bx, By);
                surveyValue.Value = Math.Pow(surveyValue2.Value.Value * surveyValue2.Value.Value + BzCalc.Value * BzCalc.Value, 0.5);
                if (surveyValue.Value < lowLimit.Value)
                {
                    surveyValue.Error = SurveyError.LowLimit;
                }

                if (surveyValue.Value > highLimit.Value)
                {
                    surveyValue.Error = SurveyError.HighLimit;
                }
            }

            return surveyValue;
        }

        public SurveyValue CalculateDipCalc(double? Bx, double? By, double? BzCalc, double? highSideToolface, double? inclination, double? lowLimit, double? highLimit)
        {
            SurveyValue surveyValue = new SurveyValue(null, string.Empty);
            if (!Bx.HasValue || !By.HasValue || !BzCalc.HasValue || !highSideToolface.HasValue || !inclination.HasValue)
            {
                surveyValue.Error = SurveyError.DataNotAvailable;
            }
            else
            {
                double num = highSideToolface.Value * SurveyConstants.DegreesToRadians;
                double num2 = inclination.Value * SurveyConstants.DegreesToRadians;
                double num3 = Math.Sqrt(Bx.Value * Bx.Value + By.Value * By.Value);
                double num4 = Math.Sqrt(num3 * num3 + BzCalc.Value * BzCalc.Value);
                double num5 = (0.0 - (Bx.Value * Math.Cos(num) - By.Value * Math.Sin(num))) * Math.Sin(num2) + BzCalc.Value * Math.Cos(num2);
                double x = Math.Sqrt(num4 * num4 - num5 * num5);
                surveyValue.Value = Math.Atan2(num5, x);
                if (double.IsNaN(surveyValue.Value.Value))
                {
                    surveyValue.Value = null;
                    surveyValue.Error = SurveyError.DataNotAvailable;
                }
                else
                {
                    surveyValue.Value = surveyValue.Value.Value * SurveyConstants.RadiansToDegrees;
                    if (surveyValue.Value < lowLimit.Value)
                    {
                        surveyValue.Error = SurveyError.LowLimit;
                    }

                    if (surveyValue.Value > highLimit.Value)
                    {
                        surveyValue.Error = SurveyError.HighLimit;
                    }
                }
            }

            return surveyValue;
        }

        #endregion InterfaceImplementation

        #region SupportMethods

        private SurveyValue CalculateBoxy(double? Bx, double? By)
        {
            SurveyValue surveyValue = new SurveyValue(null, string.Empty);
            if (!Bx.HasValue || !By.HasValue)
            {
                surveyValue.Error = SurveyError.DataNotAvailable;
            }
            else
            {
                surveyValue.Value = Math.Pow(Bx.Value * Bx.Value + By.Value * By.Value, 0.5);
            }

            return surveyValue;
        }

        private int[] OrderTheseErrorMeasuresSmallToLarge(TriacSolution[] triacSolution)
        {
            if (triacSolution.Length != 3)
            {
                throw new Exception("Error! Your Triac solution array must have three elements.");
            }

            int[] array = new int[3];
            if (triacSolution[0].ErrorMeasure <= triacSolution[1].ErrorMeasure)
            {
                if (triacSolution[0].ErrorMeasure <= triacSolution[2].ErrorMeasure)
                {
                    if (triacSolution[1].ErrorMeasure <= triacSolution[2].ErrorMeasure)
                    {
                        array[0] = 0;
                        array[1] = 1;
                        array[2] = 2;
                    }
                    else
                    {
                        array[0] = 0;
                        array[1] = 2;
                        array[2] = 1;
                    }
                }
                else
                {
                    array[0] = 2;
                    array[1] = 0;
                    array[2] = 1;
                }
            }
            else if (triacSolution[1].ErrorMeasure <= triacSolution[2].ErrorMeasure)
            {
                if (triacSolution[0].ErrorMeasure <= triacSolution[2].ErrorMeasure)
                {
                    array[0] = 1;
                    array[1] = 0;
                    array[2] = 2;
                }
                else
                {
                    array[0] = 1;
                    array[1] = 2;
                    array[2] = 0;
                }
            }
            else
            {
                array[0] = 2;
                array[1] = 1;
                array[2] = 0;
            }

            return array;
        }

        private bool DoesThisNumberLieInTheDangerZone(double azimuthInRadians)
        {
            double num = Limit360(azimuthInRadians * SurveyConstants.RadiansToDegrees);
            if (num <= 135.0 && num >= 45.0)
            {
                return true;
            }

            if (num <= 315.0 && num >= 225.0)
            {
                return true;
            }

            return false;
        }

        private bool AreTheTwoSmallestOfTheseThreeNumbersAboutEqual(double Val1, double Val2, double Val3)
        {
            double num = 0.0;
            double num2 = 0.0;
            if (Val1 <= Val2)
            {
                num = Val1;
                num2 = ((!(Val2 <= Val3)) ? Val3 : Val2);
            }
            else
            {
                Val2 = num;
                num2 = ((!(Val1 <= Val3)) ? Val3 : Val1);
            }

            if (Math.Abs(num - num2) < 0.01)
            {
                return true;
            }

            return false;
        }

        private bool ThereIsOnlyOneSolution(TriacSolution[] triacSolution)
        {
            int num = 0;
            for (int i = 0; i < triacSolution.Length; i++)
            {
                if (triacSolution[i].Azimuth.Value.HasValue)
                {
                    num++;
                }
            }

            if (num == 1)
            {
                return true;
            }

            return false;
        }

        private bool AreTheseTwoValuesSignificantlyDifferent(double? Val1, double? Val2)
        {
            if (!Val1.HasValue || !Val2.HasValue)
            {
                return false;
            }

            if (Math.Abs(Val1.Value - Val2.Value) > 0.01)
            {
                return true;
            }

            return false;
        }

        private bool AreTheseThreeValuesAboutEqual(double? Val1, double? Val2, double? Val3)
        {
            if (!Val1.HasValue || !Val2.HasValue || !Val3.HasValue)
            {
                return false;
            }

            if (Math.Abs(Val1.Value - Val2.Value) > 0.0099999997764825821)
            {
                return false;
            }

            if (Math.Abs(Val2.Value - Val3.Value) > 0.0099999997764825821)
            {
                return false;
            }

            if (Math.Abs(Val3.Value - Val1.Value) > 0.0099999997764825821)
            {
                return false;
            }

            return true;
        }

        private SurveyValue CalculateGoxy(double? Gx, double? Gy)
        {
            SurveyValue surveyValue = new SurveyValue(null, string.Empty);
            if (!Gx.HasValue || !Gy.HasValue)
            {
                surveyValue.Error = SurveyError.DataNotAvailable;
            }
            else
            {
                surveyValue.Value = Math.Pow(Gx.Value * Gx.Value + Gy.Value * Gy.Value, 0.5);
            }

            return surveyValue;
        }

        private SurveyValue CalculateIncFromGoxy(double? Gx, double? Gy, double? gravityFieldStrength)
        {
            SurveyValue surveyValue = new SurveyValue(null, string.Empty);
            if (!Gx.HasValue || !Gy.HasValue)
            {
                surveyValue.Error = SurveyError.DataNotAvailable;
            }
            else
            {
                SurveyValue surveyValue2 = CalculateGoxy(Gx, Gy);
                if (gravityFieldStrength == 0.0)
                {
                    surveyValue.Error = SurveyError.Div0;
                }
                else
                {
                    if (Math.Abs(surveyValue2.Value.Value) <= Math.Abs(gravityFieldStrength.Value))
                    {
                        surveyValue.Value = Math.Asin(surveyValue2.Value.Value / gravityFieldStrength.Value);
                    }
                    else
                    {
                        surveyValue.Value = Math.PI / 2.0;
                    }

                    surveyValue.Value *= SurveyConstants.RadiansToDegrees;
                    surveyValue.Value = Limit360(surveyValue.Value.Value);
                }
            }

            return surveyValue;
        }

        private SurveyValue CalculateIncFromGz(double? Gz, double? gravityFieldStrength)
        {
            SurveyValue surveyValue = new SurveyValue(null, string.Empty);
            if (!Gz.HasValue)
            {
                surveyValue.Error = SurveyError.DataNotAvailable;
            }
            else if (gravityFieldStrength.Value == 0.0)
            {
                gravityFieldStrength = null;
                surveyValue.Error = SurveyError.Div0;
            }
            else
            {
                if (Math.Abs(Gz.Value) <= Math.Abs(gravityFieldStrength.Value))
                {
                    surveyValue.Value = Math.Acos(Gz.Value / gravityFieldStrength.Value);
                }
                else
                {
                    surveyValue.Value = Math.PI / 2.0;
                }

                surveyValue.Value *= SurveyConstants.RadiansToDegrees;
            }

            return surveyValue;
        }

        private SurveyValue CalculateGtotal(double? Gx, double? Gy, double? Gz, double? lowLimit, double? HighLimit)
        {
            SurveyValue surveyValue = new SurveyValue(null, string.Empty);
            if (!Gx.HasValue || !Gy.HasValue || !Gz.HasValue)
            {
                surveyValue.Error = SurveyError.DataNotAvailable;
            }
            else
            {
                double num = Math.Pow(Gx.Value * Gx.Value + Gy.Value * Gy.Value, 0.5);
                surveyValue.Value = Math.Pow(num * num + Gz.Value * Gz.Value, 0.5);
                if (surveyValue.Value < lowLimit.Value)
                {
                    surveyValue.Error = SurveyError.LowLimit;
                }
                else if (surveyValue.Value > HighLimit.Value)
                {
                    surveyValue.Error = SurveyError.HighLimit;
                }
            }

            return surveyValue;
        }

        private double Limit360(double? Angle)
        {
            if (Angle.Value != double.MinValue && Angle.Value != double.MaxValue)
            {
                while (Angle.Value < 0.0)
                {
                    Angle += 360.0;
                }

                while (Angle.Value >= 360.0)
                {
                    Angle -= 360.0;
                }
            }

            return Angle.Value;
        }

        private double Limit180(double? Angle)
        {
            if (Angle.Value != double.MinValue && Angle.Value != double.MaxValue)
            {
                while (Angle.Value <= -180.0)
                {
                    Angle += 360.0;
                }

                while (Angle.Value > 180.0)
                {
                    Angle -= 360.0;
                }
            }

            return Angle.Value;
        }

        #endregion SupportMethods
    }
}
