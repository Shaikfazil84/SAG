using System;
using System.Collections.Generic;
using GenericBHAModel;
using SagCorrection.Algorithm.Models;

namespace SagCorrection.Algorithm.Calc
{
    /// <summary>
    /// Pure sag-correction math ported from the old app's <c>SurveyCorrectionCalc</c>, with all
    /// database, UI, threading and TVD lookups removed. Operates on a fully-configured
    /// <see cref="ComplexModel"/> plus an in-memory survey list. Inclinations on
    /// <see cref="SurveyPoint"/> are in radians (as in the original algorithm); the mapped results
    /// are converted to degrees.
    /// </summary>
    internal sealed class SagCorrectionCalculator
    {
        private readonly ComplexModel bhaModel;
        private readonly EngineArg arg;
        private readonly List<SurveyPoint> surveyList;

        private readonly List<BaseItem> origComponents;
        private readonly List<HoleConfigData> origHoleSizes;

        private int calcFailCount = 1;
        private bool adjustTangent;
        private CalculationResult st = CalculationResult.NoSolution;
        private SurveyPoint surveyData;

        public SagCorrectionCalculator(ComplexModel model, EngineArg engineArg, List<SurveyPoint> points)
        {
            bhaModel = model;
            arg = engineArg;
            surveyList = points;

            origComponents = bhaModel.BHAComponents;            // getter returns a deep copy
            origHoleSizes = new List<HoleConfigData>(bhaModel.HoleSizes);
        }

        public void Run(IReadOnlyList<SagSurveyStation> stations)
        {
            for (int index = 0; index < surveyList.Count; index++)
            {
                if (stations[index].Calculate)
                    CalculateSurveyPoint(index);
            }
        }

        private void CalculateSurveyPoint(int i)
        {
            ResetModelToOriginal();

            surveyData = surveyList[i];

            DoCalculation(i);

            if (st != CalculationResult.Success)
            {
                surveyData.CorrectedInclination = surveyData.RawInclination * UnitConv.CONV_RD;
                surveyData.DeltaInclination = InvalidValue.Invalid;
            }

            surveyList[i] = surveyData;
        }

        /// <summary>
        /// Re-applies the pristine BHA configuration before each station (replacement for the
        /// original <c>getOriginalBHA</c> callback that rebuilt the model from the drill string).
        /// </summary>
        private void ResetModelToOriginal()
        {
            bhaModel.BHAComponents = origComponents;            // setter deep-copies
            bhaModel.HoleSizes = new List<HoleConfigData>(origHoleSizes);
            bhaModel.GetStablizer(0).gauge = bhaModel.GetHoleSize(0);
            bhaModel.SaveBHAConfig();
        }

        private void DoCalculation(int index)
        {
            try
            {
                bool calcFlag = false;
                calcFailCount = 1;
                arg.MUtg = true;

                HoleConfigData holeConfig = bhaModel.HoleSizes[0];
                if (arg.CalcHoleSize)
                {
                    if (surveyData.HoleSize != InvalidValue.Invalid)
                    {
                        holeConfig.gauge = surveyData.HoleSize * UnitConv.CONV_IF;
                        bhaModel.HoleSizes[0] = holeConfig;
                    }
                    else
                    {
                        surveyData.HoleSize = holeConfig.gauge / UnitConv.CONV_IF;
                    }
                }

                adjustTangent = false;

                st = CalculationResult.Error;
                while (st == CalculationResult.Error)
                    st = CalcCorrIncl(bhaModel.UsePseudoStab, arg.MUtg, arg.SurveyToBit, index, ref calcFlag);

                calcFlag = true;
                st = CalculationResult.Error;
                while (st == CalculationResult.Error)
                    st = CalcCorrIncl(bhaModel.UsePseudoStab, arg.MUtg, arg.SurveyToBit, index, ref calcFlag);
            }
            catch (Exception)
            {
                surveyData.CorrectedInclination = surveyData.RawInclination * UnitConv.CONV_RD;
                surveyData.DeltaInclination = InvalidValue.Invalid;
                surveyData.SagResult = 0;
                st = CalculationResult.Error;
            }
        }

        private CalculationResult CalcCorrIncl(bool psuedo, bool utg, double sTob, int index, ref bool InclCalcFlag)
        {
            List<BaseItem> origComps = bhaModel.OrigBHAComponents;
            var padForce = bhaModel.Regulus.ModelConfig.Actuator;
            try
            {
                double newStabPos = sTob;

                SurveyDlsInfo SurveyClacInfo = new SurveyDlsInfo();
                SurveyDlsInfo Empty = new SurveyDlsInfo();
                double Dls = 0.0;
                bool badCalcFlag = false;

                CalculationResult st = CalculationResult.Success;  // status of Force Analysis calculation
                bhaModel.UsePseudoStab = psuedo;

                bhaModel.RestoreBHAConfig();
                bhaModel.Regulus.ModelConfig.Actuator = padForce;
                SurveyClacInfo = GatherSurveyDlsInfo(index, sTob);
                if (InclCalcFlag == false)
                {
                    bhaModel.Regulus.ModelConfig.Actuator = padForce;
                    SurveyClacInfo = GatherSurveyDlsInfo(index, sTob);
                    Dls = CalcSurveyDls(SurveyClacInfo);

                    SetCalcVariables(SurveyClacInfo.DistBitSS, Dls, SurveyClacInfo.SSIncl, 500.0 * calcFailCount);
                    surveyData.DLS = bhaModel.DoglegSeverity * arg.UtDls;
                }

                if (bhaModel.NumBend > 0)
                {
                    if (utg)
                    {
                        bhaModel.RestoreBHAConfig();

                        if (adjustTangent)
                        {
                            double gauge = bhaModel.GetDrillCollarAt(newStabPos / arg.UtDepth).OD + 0.002 / 12;
                            bhaModel.AddStablizer(newStabPos / arg.UtDepth, gauge, 0, StbType.STAB_Stabilizer);
                            bhaModel.SaveBHAConfig();
                        }

                        st = bhaModel.CalcForce();

                        if (st != CalculationResult.Success)
                        {
                            badCalcFlag = true;
                            calcFailCount += 2;
                            if (calcFailCount < 4) return CalculationResult.Error;
                        }
                        else
                        {
                            calcFailCount = 1;

                            if (adjustTangent == false && bhaModel.WellboreTangentDistance < sTob / arg.UtDepth)
                            {
                                adjustTangent = true;
                                return CalculationResult.Error;
                            }
                        }

                        if (st == CalculationResult.Success)
                        {
                            if (InclCalcFlag == false)
                            {
                                surveyData.CorrectedInclination = surveyData.RawInclination;
                            }
                            else
                            {
                                surveyData.CorrectedInclination = CorrectedInclination(surveyData.RawInclination, sTob);
                            }
                        }
                    }
                    else
                    {
                        double misalignmentHS = 0.0;
                        double misalignmentLS = 0.0;
                        bhaModel.RestoreBHAConfig();

                        if (adjustTangent)
                        {
                            double gauge = bhaModel.GetDrillCollarAt(newStabPos / arg.UtDepth).OD + 0.002 / 12;
                            bhaModel.AddStablizer(newStabPos / arg.UtDepth, gauge, 0, StbType.STAB_Stabilizer);
                            bhaModel.SaveBHAConfig();
                        }

                        st = bhaModel.CalcForce();

                        if (st != CalculationResult.Success)
                        {
                            badCalcFlag = true;
                            calcFailCount += 2;
                            if (calcFailCount < 4) return CalculationResult.Error;
                        }
                        else
                        {
                            calcFailCount = 1;
                        }

                        if (st == CalculationResult.Success)
                            misalignmentHS = bhaModel.GetSlope(sTob / arg.UtDepth);

                        bhaModel.RestoreBHAConfig();

                        st = bhaModel.CalcForce();

                        if (st != CalculationResult.Success)
                        {
                            badCalcFlag = true;
                            calcFailCount += 2;
                            if (calcFailCount < 4) return CalculationResult.Error;
                        }
                        else
                        {
                            calcFailCount = 1;

                            if (adjustTangent == false && bhaModel.WellboreTangentDistance < sTob / arg.UtDepth)
                            {
                                adjustTangent = true;
                                return CalculationResult.Error;
                            }
                        }

                        if (st == CalculationResult.Success)
                        {
                            if (InclCalcFlag == false)
                            {
                                surveyData.CorrectedInclination = surveyData.RawInclination;
                            }
                            else
                            {
                                misalignmentLS = bhaModel.GetSlope(sTob / arg.UtDepth);
                                surveyData.CorrectedInclination = surveyData.RawInclination - ((misalignmentHS + misalignmentLS) / 2.0);
                            }
                        }
                    }
                }
                else if (bhaModel.NumBend == 0)
                {
                    bhaModel.RestoreBHAConfig();

                    if (adjustTangent)
                    {
                        double gauge = bhaModel.GetDrillCollarAt(newStabPos / arg.UtDepth).OD + 0.002 / 12;
                        bhaModel.AddStablizer(newStabPos / arg.UtDepth, gauge, 0, StbType.STAB_Stabilizer);
                        bhaModel.SaveBHAConfig();
                    }

                    st = bhaModel.CalcForce();

                    if (st != CalculationResult.Success)
                    {
                        badCalcFlag = true;
                        calcFailCount += 2;
                        if (calcFailCount < 4) return CalculationResult.Error;
                    }
                    else
                    {
                        calcFailCount = 1;

                        if (adjustTangent == false && bhaModel.WellboreTangentDistance < sTob / arg.UtDepth)
                        {
                            adjustTangent = true;
                            return CalculationResult.Error;
                        }
                    }
                    if (st == CalculationResult.Success)
                    {
                        if (InclCalcFlag == false)
                        {
                            surveyData.CorrectedInclination = surveyData.RawInclination;
                        }
                        else
                        {
                            surveyData.CorrectedInclination = CorrectedInclination(surveyData.RawInclination, sTob);
                        }
                    }
                }

                SurveyClacInfo = Empty;

                if (!badCalcFlag)
                {
                    surveyData.CorrectedInclination = surveyData.CorrectedInclination * UnitConv.CONV_RD;
                    if (InclCalcFlag == false)
                    {
                        surveyData.DeltaInclination = 0;
                    }
                    else
                    {
                        surveyData.DeltaInclination = (-1) * bhaModel.GetSlope(sTob / arg.UtDepth);
                    }
                    surveyData.SagResult = 4;

                    return CalculationResult.Success;
                }
                else
                {
                    surveyData.CorrectedInclination = surveyData.RawInclination * UnitConv.CONV_RD;
                    surveyData.DeltaInclination = InvalidValue.Invalid;
                    surveyData.SagResult = 0;

                    return CalculationResult.NoSolution;
                }
            }
            finally
            {
                bhaModel.BHAComponents = origComps;
                bhaModel.Regulus.ModelConfig.Actuator = padForce;
                bhaModel.SaveBHAConfig();
            }
        }

        private SurveyDlsInfo GatherSurveyDlsInfo(int index, double distBitSS)
        {
            SurveyDlsInfo SurveyCalcInfo = new SurveyDlsInfo();
            int i = 0;
            int UpperBound = 0;
            int StbFarIndex = 0;
            int BitFarIndex = 0;
            if (arg.RSS)
            {
                if (bhaModel.ToolType == BHAToolType.GeoPilot)
                {
                    if (surveyData.GPToolface == InvalidValue.Invalid)
                        SurveyCalcInfo.TF = bhaModel.Toolface = 0;
                    else
                        SurveyCalcInfo.TF = bhaModel.Toolface = surveyData.GPToolface;

                    if (bhaModel.GeoPilot.IsEDL)
                        bhaModel.Toolface = Math.Abs(bhaModel.Toolface % 360) < 90 || Math.Abs(bhaModel.Toolface % 360) > 270 ? 0 : 180;

                    if (surveyData.GPDeflection == InvalidValue.Invalid)
                        SurveyCalcInfo.DF = bhaModel.GeoPilot.Deflection = 0;
                    else
                        bhaModel.GeoPilot.Deflection = SurveyCalcInfo.DF = surveyData.GPDeflection;
                }
                else if (bhaModel.ToolType == BHAToolType.Regulus)
                {
                    if (surveyData.GPToolface == InvalidValue.Invalid)
                        SurveyCalcInfo.TF = bhaModel.Toolface = 0;
                    else
                        SurveyCalcInfo.TF = bhaModel.Toolface = surveyData.GPToolface;

                    var df = surveyData.GPDeflection == InvalidValue.Invalid ? 0 : surveyData.GPDeflection;
                    SurveyCalcInfo.DF = df;

                    var padforce = bhaModel.Regulus.ModelConfig.Actuator;
                    bhaModel.Regulus.ModelConfig.Actuator = padforce * Math.Cos(bhaModel.Toolface * Math.PI / 180) * SurveyCalcInfo.DF / 100.0;
                }
            }
            else if (arg.MaxBhaToolType != SagToolType.MOTOR_ROT)
            {
                SurveyCalcInfo.TF = surveyData.Toolface;

                if (arg.MaxBhaToolType == SagToolType.VPILOT)
                    bhaModel.Toolface = 0;
                else
                    bhaModel.Toolface = surveyData.Toolface;

                bhaModel.GeoPilot.Deflection = 100;
            }
            SurveyCalcInfo.SSIncl = surveyData.RawInclination;
            SurveyCalcInfo.SSMD = surveyData.Depth;
            SurveyCalcInfo.DistBitSS = distBitSS;
            SurveyCalcInfo.BitMD = surveyData.Depth + SurveyCalcInfo.DistBitSS;
            SurveyCalcInfo.StbMD = GetFirstStbDepth(surveyData.Depth, SurveyCalcInfo.BitMD);

            // find far stablizer survey stations
            if (SurveyCalcInfo.StbMD < surveyList[0].Depth)
            {
                SurveyCalcInfo.StbMD1 = surveyList[1].Depth;
                SurveyCalcInfo.StbIncl1 = surveyList[1].RawInclination;
            }
            else
            {
                for (i = index; i >= 0; i--)
                {
                    if (SurveyCalcInfo.StbMD >= surveyList[i].Depth)
                    {
                        StbFarIndex = i;
                        SurveyCalcInfo.StbIncl2 = surveyList[i].RawInclination;
                        SurveyCalcInfo.StbMD2 = surveyList[i].Depth;
                        break;
                    }
                }
            }

            // find close stablizer survey stations
            if (SurveyCalcInfo.StbMD < surveyList[0].Depth)
            {
                SurveyCalcInfo.StbMD2 = surveyList[0].Depth;
                SurveyCalcInfo.StbIncl2 = surveyList[0].RawInclination;
            }
            else
            {
                for (i = StbFarIndex; i <= index; i++)
                {
                    if (surveyList[i].Depth > SurveyCalcInfo.StbMD)
                    {
                        SurveyCalcInfo.StbMD1 = surveyList[i].Depth;
                        SurveyCalcInfo.StbIncl1 = surveyList[i].RawInclination;
                        break;
                    }
                }
            }

            // find far bit Survey Stations
            UpperBound = surveyList.Count - 1;

            if (SurveyCalcInfo.BitMD > surveyList[UpperBound].Depth)
            {
                if (UpperBound - 1 > 0)
                {
                    SurveyCalcInfo.BitMD1 = surveyList[UpperBound - 1].Depth;
                    SurveyCalcInfo.BitIncl1 = surveyList[UpperBound - 1].RawInclination;
                }
                else
                {
                    SurveyCalcInfo.BitMD1 = surveyList[UpperBound].Depth;
                    SurveyCalcInfo.BitIncl1 = surveyList[UpperBound].RawInclination;
                }
            }
            else
            {
                for (i = index; i <= UpperBound; i++)
                {
                    if (SurveyCalcInfo.BitMD <= surveyList[i].Depth)
                    {
                        SurveyCalcInfo.BitIncl2 = surveyList[i].RawInclination;
                        SurveyCalcInfo.BitMD2 = surveyList[i].Depth;
                        BitFarIndex = i;
                        break;
                    }
                }
            }

            // find close bit Survey Stations
            if (SurveyCalcInfo.BitMD > surveyList[UpperBound].Depth)
            {
                SurveyCalcInfo.BitMD2 = surveyList[UpperBound].Depth;
                SurveyCalcInfo.BitIncl2 = surveyList[UpperBound].RawInclination;
            }
            else
            {
                for (i = BitFarIndex; i >= index; i--)
                {
                    if (SurveyCalcInfo.BitMD > surveyList[i].Depth)
                    {
                        SurveyCalcInfo.BitIncl1 = surveyList[i].RawInclination;
                        SurveyCalcInfo.BitMD1 = surveyList[i].Depth;
                        break;
                    }
                }
            }
            return SurveyCalcInfo;
        }

        private double GetFirstStbDepth(double SurveySensorDepth, double BitDepth)
        {
            int i = 0;
            int UBound = bhaModel.NumStab - 1;
            try
            {
                for (i = 1; i <= UBound; i++)
                {
                    if ((BitDepth - bhaModel.GetStablizer(i).bitDistance * arg.UtDepth) < SurveySensorDepth)
                    {
                        return (BitDepth - bhaModel.GetStablizer(i).bitDistance * arg.UtDepth);
                    }
                }
            }
            catch
            {
                // No stabilizer below the sensor; fall through to the default.
            }

            // default if there is no stabilizer below the sensor
            return SurveySensorDepth - 50 * arg.UtDepth;
        }

        private double CalcSurveyDls(SurveyDlsInfo SurveyCalcInfo)
        {
            double StbInterpIncl = CalculateInclination(SurveyCalcInfo.StbIncl1, SurveyCalcInfo.StbIncl2, SurveyCalcInfo.StbMD1, SurveyCalcInfo.StbMD2, SurveyCalcInfo.StbMD);
            double BitInterpIncl = CalculateInclination(SurveyCalcInfo.BitIncl1, SurveyCalcInfo.BitIncl2, SurveyCalcInfo.BitMD1, SurveyCalcInfo.BitMD2, SurveyCalcInfo.BitMD);

            double DLS = ((BitInterpIncl - StbInterpIncl) / ((SurveyCalcInfo.BitMD - SurveyCalcInfo.StbMD) / arg.UtDepth)) * 100; // radians per 100 ft
            return DLS;
        }

        private double CalculateInclination(double Iclose, double Ifar, double Dclose, double Dfar, double Dnot)
        {
            double depthInterp = (Dfar - Dnot) / (Dfar - Dclose);
            if (double.IsInfinity(depthInterp))
                depthInterp = 0;

            return (Ifar + (depthInterp) * (Iclose - Ifar));
        }

        private void SetCalcVariables(double DistBitSS, double DLS, double SSIncl, double wob)
        {
            bhaModel.DoglegSeverity = DLS * UnitConv.CONV_RD;
            if (SSIncl == 0) SSIncl = 0.001;  // specify a small value
            bhaModel.Inclination = SSIncl * UnitConv.CONV_RD;
            HoleConfigData hd = bhaModel.HoleSizes[0];
            hd.wob = wob;
            bhaModel.HoleSizes[0] = hd;
        }

        private double CorrectedInclination(double inclination, double distSS)
        {
            return inclination - (bhaModel.GetSlope(distSS / arg.UtDepth) * UnitConv.CONV_DR);
        }
    }
}
