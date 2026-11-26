using Sperry.MxS.Core.Common.Models.Workbench.AziError;
using Sperry.MxS.Processor.Common.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Sperry.MxS.Processor.Services.Processing
{
    public class AziErrorProcessingService
    {
        public List<AziErrorOutput> CalculateAzimuthError(List<AziErrorInput> azimuthErrorInputs, AziErrorParameters azimuthErrorParameters)
        {
            var outputs = new List<AziErrorOutput>();
            if (azimuthErrorInputs.Count > 1)
            {
                PopulateOutputCollectionWithDefaultValues(azimuthErrorInputs, ref outputs);
                CalculatePositions(azimuthErrorInputs, false, ref outputs);
                CalculateLongCollarErrors(azimuthErrorInputs, azimuthErrorParameters, ref outputs);
                CalculateShortCollarErrors(azimuthErrorInputs, azimuthErrorParameters, ref outputs);
                CalculateLongCollarPositionErrors(azimuthErrorInputs, azimuthErrorParameters, ref outputs);
                CalculateShortCollarPositionErrors(azimuthErrorInputs, azimuthErrorParameters, ref outputs);
            }
            return outputs;
        }

        public void PopulateOutputCollectionWithDefaultValues(List<AziErrorInput> azimuthErrorInputs, ref List<AziErrorOutput> outputs)
        {
            for (var i = 0; i < azimuthErrorInputs.Count; i++)
            {
                outputs.Add(new AziErrorOutput());
            }
        }

        #region Positions
        public void CalculatePositions(List<AziErrorInput> azimuthErrorInputs, bool isFirstOutputPopulated, ref List<AziErrorOutput> outputs)
        {
            if (!isFirstOutputPopulated)
            {
                outputs[0].AziErrorPositionData = new AziErrorPositionData()
                {
                    East = 0.0,
                    Lateral = 0.0,
                    North = 0.0,
                    Vertical = 0.0,
                    DateTime = azimuthErrorInputs[0].DateTime,
                    Depth = azimuthErrorInputs[0].Depth,
                    AziErrorAzimuth = azimuthErrorInputs[0].AziErrorAzimuth,
                    AziErrorInclination = azimuthErrorInputs[0].AziErrorInclination
                };
            }
            for (var i = 1; i < azimuthErrorInputs.Count; i++)
            {
                outputs[i].AziErrorPositionData = CalculatePositions(azimuthErrorInputs[i - 1], azimuthErrorInputs[i], outputs[i - 1].AziErrorPositionData);
                outputs[i].AziErrorPositionData.AziErrorAzimuth = azimuthErrorInputs[i].AziErrorAzimuth;
                outputs[i].AziErrorPositionData.AziErrorInclination = azimuthErrorInputs[i].AziErrorInclination;
                outputs[i].AziErrorPositionData.Depth = azimuthErrorInputs[i].Depth;
                outputs[i].AziErrorPositionData.DateTime = azimuthErrorInputs[i].DateTime;
            }
        }

        private AziErrorPositionData CalculatePositions(AziErrorInput previousInput, AziErrorInput currentInput, AziErrorPositionData previousOutput)
        {
            var position = new AziErrorPositionData();
            var north = 0.0;
            var east = 0.0;
            var vertical = 0.0;
            GetPositions(previousInput, currentInput, ref north, ref east, ref vertical);

            position.North = previousOutput.North + north;
            position.East = previousOutput.East + east;
            position.Vertical = previousOutput.Vertical + vertical;
            position.Lateral = Math.Sqrt(position.North.Value * position.North.Value + position.East.Value * position.East.Value);
            return position;
        }

        private void GetPositions(AziErrorInput previousInput, AziErrorInput currentInput, ref double north, ref double east, ref double vertical)
        {
            var diffDepth = currentInput.Depth.Value - previousInput.Depth.Value;
            var currentSinInc = Math.Sin(currentInput.AziErrorInclination.Value * Math.PI / 180.0);
            var currentCosInc = Math.Cos(currentInput.AziErrorInclination.Value * Math.PI / 180.0);
            var currentSinAzi = Math.Sin(currentInput.AziErrorAzimuth.Value * Math.PI / 180.0);
            var currentCosAzi = Math.Cos(currentInput.AziErrorAzimuth.Value * Math.PI / 180.0);

            var previousSinInc = Math.Sin(previousInput.AziErrorInclination.Value * Math.PI / 180.0);
            var previousCosInc = Math.Cos(previousInput.AziErrorInclination.Value * Math.PI / 180.0);
            var previousSinAzi = Math.Sin(previousInput.AziErrorAzimuth.Value * Math.PI / 180.0);
            var previousCosAzi = Math.Cos(previousInput.AziErrorAzimuth.Value * Math.PI / 180.0);

            var dInc = (currentInput.AziErrorInclination.Value - previousInput.AziErrorInclination.Value) * Math.PI / 180.0;
            var dAzi = (currentInput.AziErrorAzimuth.Value - previousInput.AziErrorAzimuth.Value) * Math.PI / 180.0;
            var cosDL = Math.Cos(dInc) - currentSinInc * previousSinInc * (1 - Math.Cos(dAzi));
            var DL = Math.Acos(cosDL);
            var F = 0.0;
            if (DL > 0.001)
                F = Math.Tan(0.5 * DL) / DL;
            else
                F = 0.5;

            north = diffDepth * F * (currentSinInc * currentCosAzi + previousSinInc * previousCosAzi);
            east = diffDepth * F * (currentSinInc * currentSinAzi + previousSinInc * previousSinAzi);
            vertical = diffDepth * F * (currentCosInc + previousCosInc);
        }
        #endregion Positions

        #region LongCollarErrors
        private void CalculateLongCollarErrors(List<AziErrorInput> azimuthErrorInputs, AziErrorParameters azimuthErrorParameters, ref List<AziErrorOutput> outputs)
        {
            for (var i = 0; i < azimuthErrorInputs.Count; i++)
            {
                outputs[i].AziErrorLCData = CalculateLongCollarErrors(azimuthErrorInputs[i], azimuthErrorParameters);
                outputs[i].AziErrorLCData.AziErrorAzimuth = azimuthErrorInputs[i].AziErrorAzimuth;
                outputs[i].AziErrorLCData.AziErrorInclination = azimuthErrorInputs[i].AziErrorInclination;
                outputs[i].AziErrorLCData.Depth = azimuthErrorInputs[i].Depth;
            }
        }

        private AziErrorLCData CalculateLongCollarErrors(AziErrorInput currentInput, AziErrorParameters azimuthErrorParameters)
        {
            var longCollarError = new AziErrorLCData();
            var Ben = currentInput.AziErrorBe * Math.Cos(currentInput.AziErrorDipe * AziErrorCalculationHelper.Radians);
            var Bev = currentInput.AziErrorBe * Math.Sin(currentInput.AziErrorDipe * AziErrorCalculationHelper.Radians);

            longCollarError.AziErrorAzimuthMagnetic = currentInput.AziErrorAzimuthMagnetic;

            var sinI = Math.Sin(currentInput.AziErrorInclination.Value * AziErrorCalculationHelper.Radians);
            var cosI = Math.Cos(currentInput.AziErrorInclination.Value * AziErrorCalculationHelper.Radians);
            var sinA = Math.Sin(longCollarError.AziErrorAzimuthMagnetic.Value * AziErrorCalculationHelper.Radians);
            var cosA = Math.Cos(longCollarError.AziErrorAzimuthMagnetic.Value * AziErrorCalculationHelper.Radians);

            var Gxt = -1 * sinI;
            var Gyt = 0.0;
            var Gzt = cosI;

            var Bxt = Ben * cosI * cosA - Bev * sinI;
            var Byt = -Ben * sinA;
            var Bzt = Ben * sinI * cosA + Bev * cosI;


            CalculateDBzLongCollarError(Gxt, Gyt, Gzt, Bxt, Byt, Bzt, currentInput, longCollarError.AziErrorAzimuthMagnetic.Value, azimuthErrorParameters.AziErrordBz, ref longCollarError);
            CalculateSxyLongCollarError(Gxt, Gyt, Gzt, Bxt, Byt, Bzt, currentInput, longCollarError.AziErrorAzimuthMagnetic.Value, azimuthErrorParameters.AziErrorSxy, ref longCollarError);
            CalculateBGmLongCollarError(Gxt, Gyt, Gzt, Bxt, Byt, Bzt, currentInput, longCollarError.AziErrorAzimuthMagnetic.Value, azimuthErrorParameters.AziErrorBGm, ref longCollarError);
            CalculateLongCollarTotalErrors(ref longCollarError);

            return longCollarError;
        }

        private void CalculateLongCollarTotalErrors(ref AziErrorLCData longCollarError)
        {
            longCollarError.dAzTotal = longCollarError.dAzBGm + longCollarError.dAzdBz + longCollarError.dAzSxy;
            longCollarError.dDipTotal = longCollarError.dDipBGm + longCollarError.dDipdBz + longCollarError.dDipSxy;
            longCollarError.dBtTotal = longCollarError.dBtBGm + longCollarError.dBtdBz + longCollarError.dBtSxy;
        }

        private void CalculateDBzLongCollarError(double Gxt, double Gyt, double Gzt, double Bxt, double Byt, double Bzt, AziErrorInput currentInput, double aziM, double dBz, ref AziErrorLCData longCollarError)
        {
            var Bxm = Bxt;
            var Bym = Byt;
            var Bzm = Bzt + dBz;

            var azimuthLongCollar = AziErrorCalculationHelper.CalculateAzimuthLongCollar(Gxt, Gyt, Gzt, Bxm, Bym, Bzm);
            var dip = AziErrorCalculationHelper.CalculateDipc(Gxt, Gyt, Gzt, Bxm, Bym, Bzm);
            var bt = AziErrorCalculationHelper.CalculateBtc(Bxm, Bym, Bzm);

            longCollarError.dAzdBz = AziErrorCalculationHelper.AdjustAngle(azimuthLongCollar - aziM);
            longCollarError.dDipdBz = AziErrorCalculationHelper.AdjustAngle(dip - currentInput.AziErrorDipe);
            longCollarError.dBtdBz = bt - currentInput.AziErrorBe;
        }

        private void CalculateSxyLongCollarError(double Gxt, double Gyt, double Gzt, double Bxt, double Byt, double Bzt, AziErrorInput currentInput, double aziM, double sxy, ref AziErrorLCData longCollarError)
        {
            var Bxm = Bxt * (1 + sxy / 100.0);
            var Bym = Byt * (1 + sxy / 100.0);
            var Bzm = Bzt;

            var azimuthLongCollar = AziErrorCalculationHelper.CalculateAzimuthLongCollar(Gxt, Gyt, Gzt, Bxm, Bym, Bzm);
            var dip = AziErrorCalculationHelper.CalculateDipc(Gxt, Gyt, Gzt, Bxm, Bym, Bzm);
            var bt = AziErrorCalculationHelper.CalculateBtc(Bxm, Bym, Bzm);

            longCollarError.dAzSxy = AziErrorCalculationHelper.AdjustAngle(azimuthLongCollar - aziM);
            longCollarError.dDipSxy = AziErrorCalculationHelper.AdjustAngle(dip - currentInput.AziErrorDipe);
            longCollarError.dBtSxy = bt - currentInput.AziErrorBe;
        }

        private void CalculateBGmLongCollarError(double Gxt, double Gyt, double Gzt, double Bxt, double Byt, double Bzt, AziErrorInput currentInput, double aziM, double bgm, ref AziErrorLCData longCollarError)
        {
            var alpha = bgm * AziErrorCalculationHelper.Radians;

            var Bxm = Bxt * Math.Cos(alpha) - Byt * Math.Sin(alpha);
            var Bym = Bxt * Math.Sin(alpha) + Byt * Math.Cos(alpha);
            var Bzm = Bzt;

            var azimuthLongCollar = AziErrorCalculationHelper.CalculateAzimuthLongCollar(Gxt, Gyt, Gzt, Bxm, Bym, Bzm);
            var dip = AziErrorCalculationHelper.CalculateDipc(Gxt, Gyt, Gzt, Bxm, Bym, Bzm);
            var bt = AziErrorCalculationHelper.CalculateBtc(Bxm, Bym, Bzm);

            longCollarError.dAzBGm = AziErrorCalculationHelper.AdjustAngle(azimuthLongCollar - aziM);
            longCollarError.dDipBGm = AziErrorCalculationHelper.AdjustAngle(dip - currentInput.AziErrorDipe);
            longCollarError.dBtBGm = bt - currentInput.AziErrorBe;
        }
        #endregion LongCollarErrors

        #region LongCollarPositionError
        private void CalculateLongCollarPositionErrors(List<AziErrorInput> azimuthErrorInputs, AziErrorParameters azimuthErrorParameters, ref List<AziErrorOutput> outputs)
        {
            outputs[0].AziErrorLCPositionData = new AziErrorLCPositionData()
            {
                Depth = azimuthErrorInputs[0].Depth,
                AziErrorAzimuth = azimuthErrorInputs[0].AziErrorAzimuth,
                AziErrorInclination = azimuthErrorInputs[0].AziErrorInclination,
                BGmEE = 0.0,
                BGmNE = 0.0,
                BGmLE = 0.0,
                BGmVE = 0.0,
                dBzEE = 0.0,
                dBzLE = 0.0,
                dBzNE = 0.0,
                dBzVE = 0.0,
                dDecleEE = 0.0,
                dDecleLE = 0.0,
                dDecleNE = 0.0,
                dDecleVE = 0.0,
                SxyEE = 0.0,
                SxyLE = 0.0,
                SxyNE = 0.0,
                SxyVE = 0.0
            };
            for (var i = 1; i < azimuthErrorInputs.Count; i++)
            {
                outputs[i].AziErrorLCPositionData = CalculateLongCollarPositionError(azimuthErrorInputs[i - 1], azimuthErrorInputs[i], outputs[i - 1], outputs[i], azimuthErrorParameters);
                outputs[i].AziErrorLCPositionData.AziErrorAzimuth = azimuthErrorInputs[i].AziErrorAzimuth;
                outputs[i].AziErrorLCPositionData.AziErrorInclination = azimuthErrorInputs[i].AziErrorInclination;
                outputs[i].AziErrorLCPositionData.Depth = azimuthErrorInputs[i].Depth;
            }
        }

        private AziErrorLCPositionData CalculateLongCollarPositionError(AziErrorInput previousInput, AziErrorInput currentInput, AziErrorOutput previousOutput, AziErrorOutput currentOutput, AziErrorParameters azimuthErrorParameters)
        {
            var posError = new AziErrorLCPositionData();

            CalculatedBzPositionErrors(previousInput, currentInput, previousOutput, currentOutput, ref posError);
            CalculateSxyPositionErrors(previousInput, currentInput, previousOutput, currentOutput, ref posError);
            CalculateBGmPositionErrors(previousInput, currentInput, previousOutput, currentOutput, ref posError);
            CalculatedDeclePositionErrors(previousInput, currentInput, previousOutput, currentOutput, azimuthErrorParameters, ref posError);
            CalculateLongCollarPositionTotalErrors(ref posError);
            return posError;
        }

        private void CalculateLongCollarPositionTotalErrors(ref AziErrorLCPositionData posError)
        {
            posError.TotalNE = posError.BGmNE + posError.dBzNE + posError.dDecleNE + posError.SxyNE;
            posError.TotalEE = posError.BGmEE + posError.dBzEE + posError.dDecleEE + posError.SxyEE;
            posError.TotalVE = posError.BGmVE + posError.dBzVE + posError.dDecleVE + posError.SxyVE;
            posError.TotalLE = Math.Sqrt(Math.Pow(posError.TotalEE.Value, 2) + Math.Pow(posError.TotalNE.Value, 2));
        }

        private void CalculatedBzPositionErrors(AziErrorInput previousInput, AziErrorInput currentInput, AziErrorOutput previousOutput, AziErrorOutput currentOutput, ref AziErrorLCPositionData posError)
        {
            var north = 0.0;
            var east = 0.0;
            var vertical = 0.0;
            var current = new AziErrorInput() { AziErrorAzimuth = currentInput.AziErrorAzimuth + currentOutput.AziErrorLCData.dAzdBz, AziErrorInclination = currentInput.AziErrorInclination, Depth = currentInput.Depth };
            var previous = new AziErrorInput() { AziErrorAzimuth = previousInput.AziErrorAzimuth + previousOutput.AziErrorLCData.dAzdBz, AziErrorInclination = previousInput.AziErrorInclination, Depth = previousInput.Depth };
            GetPositions(previous, current, ref north, ref east, ref vertical);
            posError.dBzNE = previousOutput.AziErrorLCPositionData.dBzNE + previousOutput.AziErrorPositionData.North + north - currentOutput.AziErrorPositionData.North;
            posError.dBzEE = previousOutput.AziErrorLCPositionData.dBzEE + previousOutput.AziErrorPositionData.East + east - currentOutput.AziErrorPositionData.East;
            posError.dBzVE = previousOutput.AziErrorLCPositionData.dBzVE + vertical;
            posError.dBzLE = Math.Sqrt(posError.dBzNE.Value * posError.dBzNE.Value + posError.dBzEE.Value * posError.dBzEE.Value);
        }

        private void CalculateSxyPositionErrors(AziErrorInput previousInput, AziErrorInput currentInput, AziErrorOutput previousOutput, AziErrorOutput currentOutput, ref AziErrorLCPositionData posError)
        {
            var north = 0.0;
            var east = 0.0;
            var vertical = 0.0;
            var current = new AziErrorInput() { AziErrorAzimuth = currentInput.AziErrorAzimuth + currentOutput.AziErrorLCData.dAzSxy, AziErrorInclination = currentInput.AziErrorInclination, Depth = currentInput.Depth };
            var previous = new AziErrorInput() { AziErrorAzimuth = previousInput.AziErrorAzimuth + previousOutput.AziErrorLCData.dAzSxy, AziErrorInclination = previousInput.AziErrorInclination, Depth = previousInput.Depth };
            GetPositions(previous, current, ref north, ref east, ref vertical);
            posError.SxyNE = previousOutput.AziErrorLCPositionData.SxyNE + previousOutput.AziErrorPositionData.North + north - currentOutput.AziErrorPositionData.North;
            posError.SxyEE = previousOutput.AziErrorLCPositionData.SxyEE + previousOutput.AziErrorPositionData.East + east - currentOutput.AziErrorPositionData.East;
            posError.SxyVE = previousOutput.AziErrorLCPositionData.SxyVE + vertical;
            posError.SxyLE = Math.Sqrt(posError.SxyNE.Value * posError.SxyNE.Value + posError.SxyEE.Value * posError.SxyEE.Value);
        }

        private void CalculateBGmPositionErrors(AziErrorInput previousInput, AziErrorInput currentInput, AziErrorOutput previousOutput, AziErrorOutput currentOutput, ref AziErrorLCPositionData posError)
        {
            var north = 0.0;
            var east = 0.0;
            var vertical = 0.0;
            var current = new AziErrorInput() { AziErrorAzimuth = currentInput.AziErrorAzimuth + currentOutput.AziErrorLCData.dAzBGm, AziErrorInclination = currentInput.AziErrorInclination, Depth = currentInput.Depth };
            var previous = new AziErrorInput() { AziErrorAzimuth = previousInput.AziErrorAzimuth + previousOutput.AziErrorLCData.dAzBGm, AziErrorInclination = previousInput.AziErrorInclination, Depth = previousInput.Depth };
            GetPositions(previous, current, ref north, ref east, ref vertical);
            posError.BGmNE = previousOutput.AziErrorLCPositionData.BGmNE + previousOutput.AziErrorPositionData.North + north - currentOutput.AziErrorPositionData.North;
            posError.BGmEE = previousOutput.AziErrorLCPositionData.BGmEE + previousOutput.AziErrorPositionData.East + east - currentOutput.AziErrorPositionData.East;
            posError.BGmVE = previousOutput.AziErrorLCPositionData.BGmVE + vertical;
            posError.BGmLE = Math.Sqrt(posError.BGmNE.Value * posError.BGmNE.Value + posError.BGmEE.Value * posError.BGmEE.Value);
        }

        private void CalculatedDeclePositionErrors(AziErrorInput previousInput, AziErrorInput currentInput, AziErrorOutput previousOutput, AziErrorOutput currentOutput, AziErrorParameters azimuthErrorParameters, ref AziErrorLCPositionData posError)
        {
            var north = 0.0;
            var east = 0.0;
            var vertical = 0.0;
            var current = new AziErrorInput() { AziErrorAzimuth = currentInput.AziErrorAzimuth + currentInput.AziErrordDecle, AziErrorInclination = currentInput.AziErrorInclination, Depth = currentInput.Depth };
            var previous = new AziErrorInput() { AziErrorAzimuth = previousInput.AziErrorAzimuth + previousInput.AziErrordDecle, AziErrorInclination = previousInput.AziErrorInclination, Depth = previousInput.Depth };
            GetPositions(previous, current, ref north, ref east, ref vertical);
            posError.dDecleNE = previousOutput.AziErrorLCPositionData.dDecleNE + previousOutput.AziErrorPositionData.North + north - currentOutput.AziErrorPositionData.North;
            posError.dDecleEE = previousOutput.AziErrorLCPositionData.dDecleEE + previousOutput.AziErrorPositionData.East + east - currentOutput.AziErrorPositionData.East;
            posError.dDecleVE = previousOutput.AziErrorLCPositionData.dDecleVE + vertical;
            posError.dDecleLE = Math.Sqrt(posError.dDecleNE.Value * posError.dDecleNE.Value + posError.dDecleEE.Value * posError.dDecleEE.Value);
        }
        #endregion LongCollarPositionError

        #region ShortCollarErrors
        private void CalculateShortCollarErrors(List<AziErrorInput> azimuthErrorInputs, AziErrorParameters azimuthErrorParameters, ref List<AziErrorOutput> outputs)
        {
            for (var i = 0; i < azimuthErrorInputs.Count; i++)
            {
                outputs[i].AziErrorSCData = CalculateShortCollarErrors(azimuthErrorInputs[i], azimuthErrorParameters);

                outputs[i].AziErrorSCData.AziErrorAzimuth = azimuthErrorInputs[i].AziErrorAzimuth;
                outputs[i].AziErrorSCData.AziErrorInclination = azimuthErrorInputs[i].AziErrorInclination;
                outputs[i].AziErrorSCData.Depth = azimuthErrorInputs[i].Depth;
            }
        }

        private AziErrorSCData CalculateShortCollarErrors(AziErrorInput currentInput, AziErrorParameters azimuthErrorParameters)
        {
            var shortCollarError = new AziErrorSCData();

            var Ben = currentInput.AziErrorBe * Math.Cos(currentInput.AziErrorDipe * AziErrorCalculationHelper.Radians);
            var Bev = currentInput.AziErrorBe * Math.Sin(currentInput.AziErrorDipe * AziErrorCalculationHelper.Radians);

            shortCollarError.AziErrorAzimuthMagnetic = currentInput.AziErrorAzimuthMagnetic;

            var sinI = Math.Sin(currentInput.AziErrorInclination.Value * AziErrorCalculationHelper.Radians);
            var cosI = Math.Cos(currentInput.AziErrorInclination.Value * AziErrorCalculationHelper.Radians);
            var sinA = Math.Sin(shortCollarError.AziErrorAzimuthMagnetic.Value * AziErrorCalculationHelper.Radians);
            var cosA = Math.Cos(shortCollarError.AziErrorAzimuthMagnetic.Value * AziErrorCalculationHelper.Radians);
            var Gxt = -1 * sinI;
            var Gyt = 0.0;
            var Gzt = cosI;

            var Bxt = Ben * cosI * cosA - Bev * sinI;
            var Byt = -Ben * sinA;
            var Bzt = Ben * sinI * cosA + Bev * cosI;

            CalculatedDipePlusForShortCollar(Gxt, Gyt, Gzt, Bxt, Byt, Bzt, azimuthErrorParameters, shortCollarError.AziErrorAzimuthMagnetic.Value, currentInput, ref shortCollarError);
            CalculatedDipeMinusForShortCollar(Gxt, Gyt, Gzt, Bxt, Byt, Bzt, azimuthErrorParameters, shortCollarError.AziErrorAzimuthMagnetic.Value, currentInput, ref shortCollarError);
            CalculatedBePlusForShortCollar(Gxt, Gyt, Gzt, Bxt, Byt, Bzt, azimuthErrorParameters, shortCollarError.AziErrorAzimuthMagnetic.Value, currentInput, ref shortCollarError);
            CalculatedBeMinusForShortCollar(Gxt, Gyt, Gzt, Bxt, Byt, Bzt, azimuthErrorParameters, shortCollarError.AziErrorAzimuthMagnetic.Value, currentInput, ref shortCollarError);
            CalculateSxyForShortCollar(Gxt, Gyt, Gzt, Bxt, Byt, Bzt, azimuthErrorParameters, shortCollarError.AziErrorAzimuthMagnetic.Value, currentInput, ref shortCollarError);
            CalculateBGmForShortCollar(Gxt, Gyt, Gzt, Bxt, Byt, Bzt, azimuthErrorParameters, shortCollarError.AziErrorAzimuthMagnetic.Value, currentInput, ref shortCollarError);
            CalculateShortCollarTotalErrors(ref shortCollarError);
            return shortCollarError;
        }

        private void CalculateShortCollarTotalErrors(ref AziErrorSCData shortCollarError)
        {
            shortCollarError.dAzTotalPlus = shortCollarError.dAzdDipePlus + shortCollarError.dAzdBePlus + shortCollarError.dAzBGm + shortCollarError.dAzSxy;
            shortCollarError.dAzTotalMinus = shortCollarError.dAzdDipeMinus + shortCollarError.dAzdBeMinus + shortCollarError.dAzBGm + shortCollarError.dAzSxy;

            shortCollarError.dDipcTotalPlus = shortCollarError.dDipcdDipePlus + shortCollarError.dDipcdBePlus + shortCollarError.dDipcBGm + shortCollarError.dDipcSxy;
            shortCollarError.dDipcTotalMinus = shortCollarError.dDipcdDipeMinus + shortCollarError.dDipcdBeMinus + shortCollarError.dDipcBGm + shortCollarError.dDipcSxy;

            shortCollarError.dBtcTotalPlus = shortCollarError.dBtcdDipePlus + shortCollarError.dBtcdBePlus + shortCollarError.dBtcBGm + shortCollarError.dBtcSxy;
            shortCollarError.dBtcTotalMinus = shortCollarError.dBtcdDipeMinus + shortCollarError.dBtcdBeMinus + shortCollarError.dBtcBGm + shortCollarError.dBtcSxy;

            shortCollarError.dBzcTotalPlus = shortCollarError.dBzcdDipePlus + shortCollarError.dBzcdBePlus + shortCollarError.dBzcBGm + shortCollarError.dBzcSxy;
            shortCollarError.dBzcTotalMinus = shortCollarError.dBzcdDipeMinus + shortCollarError.dBzcdBeMinus + shortCollarError.dBzcBGm + shortCollarError.dBzcSxy;
        }

        private static void CalculatedDipePlusForShortCollar(double Gxt, double Gyt, double Gzt, double Bxt, double Byt, double Bzt, AziErrorParameters azimuthErrorParameters, double aziM, AziErrorInput currentInput, ref AziErrorSCData shortCollarError)
        {
            var Bxm = Bxt;
            var Bym = Byt;
            var Bzm = Bzt;

            var shortCollarAz = 0.0;
            var Bzc = 0.0;
            AziErrorCalculationHelper.CalculateAzimuthShortCollar(Gxt, Gyt, Gzt, Bxm, Bym, Bzm, currentInput.AziErrorBe, currentInput.AziErrorDipe + azimuthErrorParameters.AziErrordDipe, ref shortCollarAz, ref Bzc);
            var dip = AziErrorCalculationHelper.CalculateDipc(Gxt, Gyt, Gzt, Bxm, Bym, Bzc);
            var bt = AziErrorCalculationHelper.CalculateBtc(Bxm, Bym, Bzc);

            shortCollarError.dAzdDipePlus = AziErrorCalculationHelper.AdjustAngle(shortCollarAz - aziM);
            shortCollarError.dDipcdDipePlus = AziErrorCalculationHelper.AdjustAngle(dip - (currentInput.AziErrorDipe + azimuthErrorParameters.AziErrordDipe));
            shortCollarError.dBtcdDipePlus = bt - currentInput.AziErrorBe;
            shortCollarError.dBzcdDipePlus = Bzc - Bzt;
        }

        private static void CalculatedDipeMinusForShortCollar(double Gxt, double Gyt, double Gzt, double Bxt, double Byt, double Bzt, AziErrorParameters azimuthErrorParameters, double aziM, AziErrorInput currentInput, ref AziErrorSCData shortCollarError)
        {
            var Bxm = Bxt;
            var Bym = Byt;
            var Bzm = Bzt;

            var shortCollarAz = 0.0;
            var Bzc = 0.0;
            AziErrorCalculationHelper.CalculateAzimuthShortCollar(Gxt, Gyt, Gzt, Bxm, Bym, Bzm, currentInput.AziErrorBe, currentInput.AziErrorDipe - azimuthErrorParameters.AziErrordDipe, ref shortCollarAz, ref Bzc);
            var dip = AziErrorCalculationHelper.CalculateDipc(Gxt, Gyt, Gzt, Bxm, Bym, Bzc);
            var bt = AziErrorCalculationHelper.CalculateBtc(Bxm, Bym, Bzc);

            shortCollarError.dAzdDipeMinus = AziErrorCalculationHelper.AdjustAngle(shortCollarAz - aziM);
            shortCollarError.dDipcdDipeMinus = AziErrorCalculationHelper.AdjustAngle(dip - (currentInput.AziErrorDipe - azimuthErrorParameters.AziErrordDipe));
            shortCollarError.dBtcdDipeMinus = bt - currentInput.AziErrorBe;
            shortCollarError.dBzcdDipeMinus = Bzc - Bzt;
        }

        private static void CalculatedBePlusForShortCollar(double Gxt, double Gyt, double Gzt, double Bxt, double Byt, double Bzt, AziErrorParameters azimuthErrorParameters, double aziM, AziErrorInput currentInput, ref AziErrorSCData shortCollarError)
        {
            var Bxm = Bxt;
            var Bym = Byt;
            var Bzm = Bzt;

            var shortCollarAz = 0.0;
            var Bzc = 0.0;
            AziErrorCalculationHelper.CalculateAzimuthShortCollar(Gxt, Gyt, Gzt, Bxm, Bym, Bzm, currentInput.AziErrorBe + azimuthErrorParameters.AziErrordBe, currentInput.AziErrorDipe, ref shortCollarAz, ref Bzc);
            var dip = AziErrorCalculationHelper.CalculateDipc(Gxt, Gyt, Gzt, Bxm, Bym, Bzc);
            var bt = AziErrorCalculationHelper.CalculateBtc(Bxm, Bym, Bzc);

            shortCollarError.dAzdBePlus = AziErrorCalculationHelper.AdjustAngle(shortCollarAz - aziM);
            shortCollarError.dDipcdBePlus = AziErrorCalculationHelper.AdjustAngle(dip - currentInput.AziErrorDipe);
            shortCollarError.dBtcdBePlus = bt - (currentInput.AziErrorBe + azimuthErrorParameters.AziErrordBe);
            shortCollarError.dBzcdBePlus = Bzc - Bzt;
        }

        private static void CalculatedBeMinusForShortCollar(double Gxt, double Gyt, double Gzt, double Bxt, double Byt, double Bzt, AziErrorParameters azimuthErrorParameters, double aziM, AziErrorInput currentInput, ref AziErrorSCData shortCollarError)
        {
            var Bxm = Bxt;
            var Bym = Byt;
            var Bzm = Bzt;

            var shortCollarAz = 0.0;
            var Bzc = 0.0;
            AziErrorCalculationHelper.CalculateAzimuthShortCollar(Gxt, Gyt, Gzt, Bxm, Bym, Bzm, currentInput.AziErrorBe - azimuthErrorParameters.AziErrordBe, currentInput.AziErrorDipe, ref shortCollarAz, ref Bzc);
            var dip = AziErrorCalculationHelper.CalculateDipc(Gxt, Gyt, Gzt, Bxm, Bym, Bzc);
            var bt = AziErrorCalculationHelper.CalculateBtc(Bxm, Bym, Bzc);

            shortCollarError.dAzdBeMinus = AziErrorCalculationHelper.AdjustAngle(shortCollarAz - aziM);
            shortCollarError.dDipcdBeMinus = AziErrorCalculationHelper.AdjustAngle(dip - currentInput.AziErrorDipe);
            shortCollarError.dBtcdBeMinus = bt - (currentInput.AziErrorBe - azimuthErrorParameters.AziErrordBe);
            shortCollarError.dBzcdBeMinus = Bzc - Bzt;
        }

        private static void CalculateSxyForShortCollar(double Gxt, double Gyt, double Gzt, double Bxt, double Byt, double Bzt, AziErrorParameters azimuthErrorParameters, double aziM, AziErrorInput currentInput, ref AziErrorSCData shortCollarError)
        {
            var Bxm = Bxt * (1 + azimuthErrorParameters.AziErrorSxy / 100.0);
            var Bym = Byt * (1 + azimuthErrorParameters.AziErrorSxy / 100.0);
            var Bzm = Bzt;

            var shortCollarAz = 0.0;
            var Bzc = 0.0;
            AziErrorCalculationHelper.CalculateAzimuthShortCollar(Gxt, Gyt, Gzt, Bxm, Bym, Bzm, currentInput.AziErrorBe, currentInput.AziErrorDipe, ref shortCollarAz, ref Bzc);
            var dip = AziErrorCalculationHelper.CalculateDipc(Gxt, Gyt, Gzt, Bxm, Bym, Bzc);
            var bt = AziErrorCalculationHelper.CalculateBtc(Bxm, Bym, Bzc);

            shortCollarError.dAzSxy = AziErrorCalculationHelper.AdjustAngle(shortCollarAz - aziM);
            shortCollarError.dDipcSxy = AziErrorCalculationHelper.AdjustAngle(dip - currentInput.AziErrorDipe);
            shortCollarError.dBtcSxy = bt - currentInput.AziErrorBe;
            shortCollarError.dBzcSxy = Bzc - Bzt;
        }

        private static void CalculateBGmForShortCollar(double Gxt, double Gyt, double Gzt, double Bxt, double Byt, double Bzt, AziErrorParameters azimuthErrorParameters, double aziM, AziErrorInput currentInput, ref AziErrorSCData shortCollarError)
        {
            var alpha = azimuthErrorParameters.AziErrorBGm * AziErrorCalculationHelper.Radians;
            var Bxm = Bxt * Math.Cos(alpha) - Byt * Math.Sin(alpha);
            var Bym = Bxt * Math.Sin(alpha) + Byt * Math.Cos(alpha);
            var Bzm = Bzt;

            var shortCollarAz = 0.0;
            var Bzc = 0.0;
            AziErrorCalculationHelper.CalculateAzimuthShortCollar(Gxt, Gyt, Gzt, Bxm, Bym, Bzm, currentInput.AziErrorBe, currentInput.AziErrorDipe, ref shortCollarAz, ref Bzc);
            var dip = AziErrorCalculationHelper.CalculateDipc(Gxt, Gyt, Gzt, Bxm, Bym, Bzc);
            var bt = AziErrorCalculationHelper.CalculateBtc(Bxm, Bym, Bzc);

            shortCollarError.dAzBGm = AziErrorCalculationHelper.AdjustAngle(shortCollarAz - aziM);
            shortCollarError.dDipcBGm = AziErrorCalculationHelper.AdjustAngle(dip - currentInput.AziErrorDipe);
            shortCollarError.dBtcBGm = bt - currentInput.AziErrorBe;
            shortCollarError.dBzcBGm = Bzc - Bzt;
        }
        #endregion ShortCollarErrors

        #region ShortCollarPositionErrors
        private void CalculateShortCollarPositionErrors(List<AziErrorInput> azimuthErrorInputs, AziErrorParameters azimuthErrorParameters, ref List<AziErrorOutput> outputs)
        {
            outputs[0].AziErrorSCPositionData = new AziErrorSCPositionData()
            {
                Depth = azimuthErrorInputs[0].Depth,
                AziErrorAzimuth = azimuthErrorInputs[0].AziErrorAzimuth,
                AziErrorInclination = azimuthErrorInputs[0].AziErrorInclination,
                BGmEE = 0.0,
                BGmNE = 0.0,
                BGmLE = 0.0,
                dBeMinusEE = 0.0,
                dBeMinusLE = 0.0,
                dBeMinusNE = 0.0,
                dBePlusEE = 0.0,
                dBePlusLE = 0.0,
                dBePlusNE = 0.0,
                dDecleEE = 0.0,
                dDecleLE = 0.0,
                dDecleNE = 0.0,
                dDipeMinusEE = 0.0,
                dDipeMinusLE = 0.0,
                dDipeMinusNE = 0.0,
                dDipePlusEE = 0.0,
                dDipePlusLE = 0.0,
                dDipePlusNE = 0.0,
                SxyEE = 0.0,
                SxyLE = 0.0,
                SxyNE = 0.0,
                TotalEEMinus = 0.0,
                TotalEEPlus = 0.0,
                TotalLEMinus = 0.0,
                TotalLEPlus = 0.0,
                TotalNEMinus = 0.0,
                TotalNEPlus = 0.0,
                TotalVEMinus = 0.0,
                TotalVEPlus = 0.0
            };
            for (var i = 1; i < azimuthErrorInputs.Count; i++)
            {
                outputs[i].AziErrorSCPositionData = CalculateShortCollarPositionError(azimuthErrorInputs[i - 1], azimuthErrorInputs[i], outputs[i - 1], outputs[i], azimuthErrorParameters);
                outputs[i].AziErrorSCPositionData.AziErrorAzimuth = azimuthErrorInputs[i].AziErrorAzimuth;
                outputs[i].AziErrorSCPositionData.AziErrorInclination = azimuthErrorInputs[i].AziErrorInclination;
                outputs[i].AziErrorSCPositionData.Depth = azimuthErrorInputs[i].Depth;
            }
        }

        private AziErrorSCPositionData CalculateShortCollarPositionError(AziErrorInput previousInput, AziErrorInput currentInput, AziErrorOutput previousOutput, AziErrorOutput currentOutput, AziErrorParameters azimuthErrorParameters)
        {
            var posError = new AziErrorSCPositionData();

            CalculatedDipePlusErrors(previousInput, currentInput, previousOutput, currentOutput, ref posError);
            CalculatedDipeMinusErrors(previousInput, currentInput, previousOutput, currentOutput, ref posError);
            CalculatedBePlusErrors(previousInput, currentInput, previousOutput, currentOutput, ref posError);
            CalculatedBeMinusErrors(previousInput, currentInput, previousOutput, currentOutput, ref posError);
            CalculateSxyErrors(previousInput, currentInput, previousOutput, currentOutput, ref posError);
            CalculateBGmErrors(previousInput, currentInput, previousOutput, currentOutput, ref posError);
            CalculatedDecleErrors(previousInput, currentInput, previousOutput, currentOutput, azimuthErrorParameters, ref posError);
            CalculateShortCollarPositionTotalErrors(ref posError);
            return posError;
        }

        private void CalculateShortCollarPositionTotalErrors(ref AziErrorSCPositionData posError)
        {
            posError.TotalNEPlus = posError.dBePlusNE + posError.dDipePlusNE + posError.BGmNE + posError.dDecleNE + posError.SxyNE;
            posError.TotalNEMinus = posError.dBeMinusNE + posError.dDipeMinusNE + posError.BGmNE + posError.dDecleNE + posError.SxyNE;

            posError.TotalEEPlus = posError.dBePlusEE + posError.dDipePlusEE + posError.BGmEE + posError.dDecleEE + posError.SxyEE;
            posError.TotalEEMinus = posError.dBeMinusEE + posError.dDipeMinusEE + posError.BGmEE + posError.dDecleEE + posError.SxyEE;

            posError.TotalVEPlus = posError.dBePlusVE + posError.dDipePlusVE + posError.BGmVE + posError.dDecleVE + posError.SxyVE;
            posError.TotalVEMinus = posError.dBeMinusVE + posError.dDipeMinusVE + posError.BGmVE + posError.dDecleVE + posError.SxyVE;

            posError.TotalLEPlus = Math.Sqrt(Math.Pow(posError.TotalEEPlus.Value, 2) + Math.Pow(posError.TotalNEPlus.Value, 2));
            posError.TotalLEMinus = Math.Sqrt(Math.Pow(posError.TotalEEMinus.Value, 2) + Math.Pow(posError.TotalNEMinus.Value, 2));
        }

        private void CalculatedDipePlusErrors(AziErrorInput previousInput, AziErrorInput currentInput, AziErrorOutput previousOutput, AziErrorOutput currentOutput, ref AziErrorSCPositionData posError)
        {
            var north = 0.0;
            var east = 0.0;
            var vertical = 0.0;
            var current = new AziErrorInput() { AziErrorAzimuth = currentInput.AziErrorAzimuth + currentOutput.AziErrorSCData.dAzdDipePlus, AziErrorInclination = currentInput.AziErrorInclination, Depth = currentInput.Depth };
            var previous = new AziErrorInput() { AziErrorAzimuth = previousInput.AziErrorAzimuth + previousOutput.AziErrorSCData.dAzdDipePlus, AziErrorInclination = previousInput.AziErrorInclination, Depth = previousInput.Depth };
            GetPositions(previous, current, ref north, ref east, ref vertical);
            posError.dDipePlusNE = previousOutput.AziErrorSCPositionData.dDipePlusNE + previousOutput.AziErrorPositionData.North + north - currentOutput.AziErrorPositionData.North;
            posError.dDipePlusEE = previousOutput.AziErrorSCPositionData.dDipePlusEE + previousOutput.AziErrorPositionData.East + east - currentOutput.AziErrorPositionData.East;
            posError.dDipePlusVE = previousOutput.AziErrorSCPositionData.dDipePlusVE + vertical;
            posError.dDipePlusLE = Math.Sqrt(posError.dDipePlusNE.Value * posError.dDipePlusNE.Value + posError.dDipePlusEE.Value * posError.dDipePlusEE.Value);
        }

        private void CalculatedDipeMinusErrors(AziErrorInput previousInput, AziErrorInput currentInput, AziErrorOutput previousOutput, AziErrorOutput currentOutput, ref AziErrorSCPositionData posError)
        {
            var north = 0.0;
            var east = 0.0;
            var vertical = 0.0;
            var current = new AziErrorInput() { AziErrorAzimuth = currentInput.AziErrorAzimuth + currentOutput.AziErrorSCData.dAzdDipeMinus, AziErrorInclination = currentInput.AziErrorInclination, Depth = currentInput.Depth };
            var previous = new AziErrorInput() { AziErrorAzimuth = previousInput.AziErrorAzimuth + previousOutput.AziErrorSCData.dAzdDipeMinus, AziErrorInclination = previousInput.AziErrorInclination, Depth = previousInput.Depth };
            GetPositions(previous, current, ref north, ref east, ref vertical);
            posError.dDipeMinusNE = previousOutput.AziErrorSCPositionData.dDipeMinusNE + previousOutput.AziErrorPositionData.North + north - currentOutput.AziErrorPositionData.North;
            posError.dDipeMinusEE = previousOutput.AziErrorSCPositionData.dDipeMinusEE + previousOutput.AziErrorPositionData.East + east - currentOutput.AziErrorPositionData.East;
            posError.dDipeMinusVE = previousOutput.AziErrorSCPositionData.dDipeMinusVE + vertical;
            posError.dDipeMinusLE = Math.Sqrt(posError.dDipeMinusNE.Value * posError.dDipeMinusNE.Value + posError.dDipeMinusEE.Value * posError.dDipeMinusEE.Value);
        }

        private void CalculatedBePlusErrors(AziErrorInput previousInput, AziErrorInput currentInput, AziErrorOutput previousOutput, AziErrorOutput currentOutput, ref AziErrorSCPositionData posError)
        {
            var north = 0.0;
            var east = 0.0;
            var vertical = 0.0;
            var current = new AziErrorInput() { AziErrorAzimuth = currentInput.AziErrorAzimuth + currentOutput.AziErrorSCData.dAzdBePlus, AziErrorInclination = currentInput.AziErrorInclination, Depth = currentInput.Depth };
            var previous = new AziErrorInput() { AziErrorAzimuth = previousInput.AziErrorAzimuth + previousOutput.AziErrorSCData.dAzdBePlus, AziErrorInclination = previousInput.AziErrorInclination, Depth = previousInput.Depth };
            GetPositions(previous, current, ref north, ref east, ref vertical);
            posError.dBePlusNE = previousOutput.AziErrorSCPositionData.dBePlusNE + previousOutput.AziErrorPositionData.North + north - currentOutput.AziErrorPositionData.North;
            posError.dBePlusEE = previousOutput.AziErrorSCPositionData.dBePlusEE + previousOutput.AziErrorPositionData.East + east - currentOutput.AziErrorPositionData.East;
            posError.dBePlusVE = previousOutput.AziErrorSCPositionData.dBePlusVE + vertical;
            posError.dBePlusLE = Math.Sqrt(posError.dBePlusNE.Value * posError.dBePlusNE.Value + posError.dBePlusEE.Value * posError.dBePlusEE.Value);
        }

        private void CalculatedBeMinusErrors(AziErrorInput previousInput, AziErrorInput currentInput, AziErrorOutput previousOutput, AziErrorOutput currentOutput, ref AziErrorSCPositionData posError)
        {
            var north = 0.0;
            var east = 0.0;
            var vertical = 0.0;
            var current = new AziErrorInput() { AziErrorAzimuth = currentInput.AziErrorAzimuth + currentOutput.AziErrorSCData.dAzdBeMinus, AziErrorInclination = currentInput.AziErrorInclination, Depth = currentInput.Depth };
            var previous = new AziErrorInput() { AziErrorAzimuth = previousInput.AziErrorAzimuth + previousOutput.AziErrorSCData.dAzdBeMinus, AziErrorInclination = previousInput.AziErrorInclination, Depth = previousInput.Depth };
            GetPositions(previous, current, ref north, ref east, ref vertical);
            posError.dBeMinusNE = previousOutput.AziErrorSCPositionData.dBeMinusNE + previousOutput.AziErrorPositionData.North + north - currentOutput.AziErrorPositionData.North;
            posError.dBeMinusEE = previousOutput.AziErrorSCPositionData.dBeMinusEE + previousOutput.AziErrorPositionData.East + east - currentOutput.AziErrorPositionData.East;
            posError.dBeMinusVE = previousOutput.AziErrorSCPositionData.dBeMinusVE + vertical;
            posError.dBeMinusLE = Math.Sqrt(posError.dBeMinusNE.Value * posError.dBeMinusNE.Value + posError.dBeMinusEE.Value * posError.dBeMinusEE.Value);
        }

        private void CalculateSxyErrors(AziErrorInput previousInput, AziErrorInput currentInput, AziErrorOutput previousOutput, AziErrorOutput currentOutput, ref AziErrorSCPositionData posError)
        {
            var north = 0.0;
            var east = 0.0;
            var vertical = 0.0;
            var current = new AziErrorInput() { AziErrorAzimuth = currentInput.AziErrorAzimuth + currentOutput.AziErrorSCData.dAzSxy, AziErrorInclination = currentInput.AziErrorInclination, Depth = currentInput.Depth };
            var previous = new AziErrorInput() { AziErrorAzimuth = previousInput.AziErrorAzimuth + previousOutput.AziErrorSCData.dAzSxy, AziErrorInclination = previousInput.AziErrorInclination, Depth = previousInput.Depth };
            GetPositions(previous, current, ref north, ref east, ref vertical);
            posError.SxyNE = previousOutput.AziErrorSCPositionData.SxyNE + previousOutput.AziErrorPositionData.North + north - currentOutput.AziErrorPositionData.North;
            posError.SxyEE = previousOutput.AziErrorSCPositionData.SxyEE + previousOutput.AziErrorPositionData.East + east - currentOutput.AziErrorPositionData.East;
            posError.SxyVE = previousOutput.AziErrorSCPositionData.SxyVE + vertical;
            posError.SxyLE = Math.Sqrt(posError.SxyNE.Value * posError.SxyNE.Value + posError.SxyEE.Value * posError.SxyEE.Value);
        }

        private void CalculateBGmErrors(AziErrorInput previousInput, AziErrorInput currentInput, AziErrorOutput previousOutput, AziErrorOutput currentOutput, ref AziErrorSCPositionData posError)
        {
            var north = 0.0;
            var east = 0.0;
            var vertical = 0.0;
            var current = new AziErrorInput() { AziErrorAzimuth = currentInput.AziErrorAzimuth + currentOutput.AziErrorSCData.dAzBGm, AziErrorInclination = currentInput.AziErrorInclination, Depth = currentInput.Depth };
            var previous = new AziErrorInput() { AziErrorAzimuth = previousInput.AziErrorAzimuth + previousOutput.AziErrorSCData.dAzBGm, AziErrorInclination = previousInput.AziErrorInclination, Depth = previousInput.Depth };
            GetPositions(previous, current, ref north, ref east, ref vertical);
            posError.BGmNE = previousOutput.AziErrorSCPositionData.BGmNE + previousOutput.AziErrorPositionData.North + north - currentOutput.AziErrorPositionData.North;
            posError.BGmEE = previousOutput.AziErrorSCPositionData.BGmEE + previousOutput.AziErrorPositionData.East + east - currentOutput.AziErrorPositionData.East;
            posError.BGmVE = previousOutput.AziErrorSCPositionData.BGmVE + vertical;
            posError.BGmLE = Math.Sqrt(posError.BGmNE.Value * posError.BGmNE.Value + posError.BGmEE.Value * posError.BGmEE.Value);
        }

        private void CalculatedDecleErrors(AziErrorInput previousInput, AziErrorInput currentInput, AziErrorOutput previousOutput, AziErrorOutput currentOutput, AziErrorParameters azimuthErrorParameters, ref AziErrorSCPositionData posError)
        {
            var north = 0.0;
            var east = 0.0;
            var vertical = 0.0;
            var current = new AziErrorInput() { AziErrorAzimuth = currentInput.AziErrorAzimuth + currentInput.AziErrordDecle, AziErrorInclination = currentInput.AziErrorInclination, Depth = currentInput.Depth };
            var previous = new AziErrorInput() { AziErrorAzimuth = previousInput.AziErrorAzimuth + previousInput.AziErrordDecle, AziErrorInclination = previousInput.AziErrorInclination, Depth = previousInput.Depth };
            GetPositions(previous, current, ref north, ref east, ref vertical);
            posError.dDecleNE = previousOutput.AziErrorSCPositionData.dDecleNE + previousOutput.AziErrorPositionData.North + north - currentOutput.AziErrorPositionData.North;
            posError.dDecleEE = previousOutput.AziErrorSCPositionData.dDecleEE + previousOutput.AziErrorPositionData.East + east - currentOutput.AziErrorPositionData.East;
            posError.dDecleVE = previousOutput.AziErrorSCPositionData.dDecleVE + vertical;
            posError.dDecleLE = Math.Sqrt(posError.dDecleNE.Value * posError.dDecleNE.Value + posError.dDecleEE.Value * posError.dDecleEE.Value);
        }
        #endregion ShortCollarPositionErrors
    }
}
