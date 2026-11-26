using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.MathematicalFunctions;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Processor.Services.AlgorithmProcessors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Processor.Services.Helpers
{
    public class SolutionValuesPicker
    {
        public static void PickingSolution(CorrectedSurvey processedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            try
            {
                if (processedSurvey.SurveyStatus != MxSSurveyStatus.Error)
                {
                    processedSurvey.NomGt = GetNominalGtotal(processedSurvey, processingEssentials);
                    processedSurvey.SolGt = GetSolutionGtotal(processedSurvey, processingEssentials);
                }
                if (processedSurvey.SurveyStatus == MxSSurveyStatus.Error ||
                    processedSurvey.SurveyStatus == MxSSurveyStatus.WaitObs)
                {
                    InitializeSolValues(processedSurvey);
                    return;
                }

                AssignSolutionVariables(processedSurvey, processingEssentials);
                CalculateStaticQcNominalVarialbes(processedSurvey, processingEssentials);
                CalculateStaticQcSolutionVarialbes(processedSurvey, processingEssentials);

                CalculateSolutionBvBhVarialbes(processedSurvey, processingEssentials);
                CalculateNominalBvBhVarialbes(processedSurvey, processingEssentials);

                PopulateSISA(processedSurvey);
                var dynamicQCProcessor = new DynamicQCProcessor();
                dynamicQCProcessor.CalculateQCLimits(processedSurvey, processingEssentials);
            }
            catch (Exception ex)
            {
                processedSurvey.SurveyStatus = MxSSurveyStatus.Error;
                throw new Exception("PickingSolution", ex);
            }
        }

        private const double DefaultTheoreticGravity = 1;
        private static double GetNominalGtotal(CorrectedSurvey survey, SurveyProcessingEssentials processingEssentials)
        {
            if (processingEssentials.AssociatedSolution != null)
            {
                return processingEssentials.AssociatedSolution.TheoreticGravity;
            }
            return DefaultTheoreticGravity;
        }

        private static double? GetSolutionGtotal(CorrectedSurvey survey, SurveyProcessingEssentials processingEssentials)
        {
            if (processingEssentials.AssociatedSolution.InclinationSolution == MxSInclinationSolutionType.Icarus)
                return SurveyProcessingHelper.FindCorrectedSurveyValues(survey, MxSCalculationType.Ica).GTotal;
            return survey.GTotal;
        }

        private static void InitializeSolValues(CorrectedSurvey survey)
        {
            survey.SolAzm = null;
            survey.SolAzmLc = null;
            survey.SolAzmSc = null;
            survey.SolBt = null;
            survey.SolBtDip = null;
            survey.SolBz = null;
            survey.SolDec = null;
            survey.SolDip = null;
            survey.SolGridConv = null;
            //survey.SolGt = null;
            survey.SolInc = null;
            survey.NomDeclination = null;
            survey.NomBt = null;
            survey.NomDip = null;
            survey.NomBtDip = null;
            survey.NomGrid = null;

            survey.SolBv = null;
            survey.SolBh = null;
            survey.NomBv = null;
            survey.NomBh = null;

            //survey.ObservatoryBTRaw = null;
            //survey.ObservatoryDecRaw = null;
            //survey.ObservatoryDipRaw = null;
            //survey.ObservatoryDateTimeRaw = null;
        }

        private static double? GetSolInclination(CorrectedSurvey survey, SurveyProcessingEssentials processingEssentials)
        {
            var icaValues = SurveyProcessingHelper.FindCorrectedSurveyValues(survey, MxSCalculationType.Ica);
            return processingEssentials.AssociatedSolution.InclinationSolution == MxSInclinationSolutionType.Raw ?
                survey.GxyzInclination : icaValues.GxyzInclination;
        }

        private static void AssignSolutionVariables(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            // picking  a service
            var service = processingEssentials.AssociatedSolution.Service;
            CorrectedSurveyValues values = null;
            correctedSurvey.SolInc = GetSolInclination(correctedSurvey, processingEssentials);
            if (processingEssentials.AssociatedSolution.SolutionType == MxSSolutionType.Cazandra)
            {
                var cazValues = SurveyProcessingHelper.FindCorrectedSurveyValues(correctedSurvey, MxSCalculationType.Caz);
                if (cazValues != null)
                {
                    correctedSurvey.SolAzm = cazValues.Azimuth;
                    correctedSurvey.SolDec = cazValues.Declination;
                    correctedSurvey.SolBz = cazValues.Bz;
                    correctedSurvey.SolDip = cazValues.DipCalc;
                }
                var ifr1Values = SurveyProcessingHelper.FindCorrectedSurveyValues(correctedSurvey, MxSCalculationType.IFR);
                if (ifr1Values != null)
                    correctedSurvey.SolGridConv = ifr1Values.GridConvergence;
                //var icaValues = correctedSurvey.FindCorrectedSurveyValues(CalculationType.Ica);
                //if (icaValues != null)
                //    correctedSurvey.SolInc = icaValues.GxyzInclination;
            }
            else
            {
                if (WellPropertyFinder.CheckFlag(service, MxSConstants.IFR2Flag))
                {
                    values = SurveyProcessingHelper.FindCorrectedSurveyValues(correctedSurvey, MxSCalculationType.IIFR);
                }
                else if (WellPropertyFinder.CheckFlag(service, MxSConstants.IFR1Flag) || WellPropertyFinder.CheckFlag(service, MxSConstants.CazFlag))
                {
                    values = SurveyProcessingHelper.FindCorrectedSurveyValues(correctedSurvey, MxSCalculationType.IFR);
                }
                else if (WellPropertyFinder.CheckFlag(service, MxSConstants.MFMFlag))
                {
                    values = SurveyProcessingHelper.FindCorrectedSurveyValues(correctedSurvey, MxSCalculationType.MFM);
                }

                correctedSurvey.SolAzm = processingEssentials.AssociatedSolution.SolutionType == MxSSolutionType.LongCollar
                    ? values.LongCollarAzimuth
                    : values.ShortCollarAzimuth;
                correctedSurvey.SolAzmSc = values.ShortCollarAzimuth;
                correctedSurvey.SolAzmLc = values.LongCollarAzimuth;
                correctedSurvey.SolDec = values.Declination;
                correctedSurvey.SolGridConv = values.GridConvergence;
                correctedSurvey.SolBz = processingEssentials.AssociatedSolution.SolutionType == MxSSolutionType.LongCollar
                    ? correctedSurvey.Bz
                    : values.BzCalc;
                correctedSurvey.SolDip = values.DipCalc;
            }
        }

        private static void PopulateSISA(CorrectedSurvey correctedSurvey)
        {
            if (correctedSurvey.NomDeclination.HasValue && correctedSurvey.NomGrid.HasValue)
            {
                var totalCorrection = CommonCalculation.GetTotalCorrection(correctedSurvey.Run.Well.NorthReference, correctedSurvey.NomDeclination.Value, correctedSurvey.NomGrid.Value);
                double sinincSinAz = Math.Sin(correctedSurvey.SolInc.Value * (Math.PI / 180)) * Math.Sin((correctedSurvey.SolAzm.Value - totalCorrection) * (Math.PI / 180));
                correctedSurvey.SISA = Math.Abs(sinincSinAz);
            }
        }

        private static int GetIcaUsed(CorrectedSurvey survey, SurveyProcessingEssentials processingEssentials)
        {
            if (WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IcaFlag) && processingEssentials.AssociatedSolution.InclinationSolution == MxSInclinationSolutionType.Icarus)
                return MxSConstants.ServiceUsedFlagValue;
            return MxSConstants.ServiceNotUsedFlagValue;
        }

        private static int GetCazUsed(CorrectedSurvey survey, SurveyProcessingEssentials processingEssentials)
        {
            if (WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.CazFlag) && processingEssentials.AssociatedSolution.SolutionType == MxSSolutionType.Cazandra)
                return MxSConstants.ServiceUsedFlagValue;
            return MxSConstants.ServiceNotUsedFlagValue;
        }

        private static CorrectedSurveyValues GetCorrectedSurveyValues(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            if (WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IFR2Flag))
            {
                return SurveyProcessingHelper.FindCorrectedSurveyValues(correctedSurvey, MxSCalculationType.IIFR);
            }
            if (WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IFR1Flag))
            {
                return SurveyProcessingHelper.FindCorrectedSurveyValues(correctedSurvey, MxSCalculationType.IFR);
            }
            return SurveyProcessingHelper.FindCorrectedSurveyValues(correctedSurvey, MxSCalculationType.MFM);
        }

        private static void CalculateStaticQcNominalVarialbes(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            var surveyValues = GetCorrectedSurveyValues(correctedSurvey, processingEssentials);
            //correctedSurvey.NomGt = GetNominalGtotal(correctedSurvey);
            correctedSurvey.NomBt = surveyValues.BTotal;
            correctedSurvey.NomDip = surveyValues.Dip;
            correctedSurvey.NomBtDip = surveyValues.BTotalDip;
            correctedSurvey.NomDeclination = surveyValues.Declination;
            correctedSurvey.NomGrid = surveyValues.GridConvergence;
            correctedSurvey.IcaUsed = GetIcaUsed(correctedSurvey, processingEssentials);
            correctedSurvey.CazUsed = GetCazUsed(correctedSurvey, processingEssentials);
        }

        private static double? GetSolutionValueForLongCollar(CorrectedSurvey survey, SurveyProcessingEssentials processingEssentials, Func<CorrectedSurveyValues, double> selector)
        {
            double? returnValue = null;
            if (WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IFR2Flag))
            {
                returnValue = selector(SurveyProcessingHelper.FindCorrectedSurveyValues(survey, MxSCalculationType.IIFR));
            }
            else
                if (WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IFR1Flag))
                {
                    returnValue = selector(SurveyProcessingHelper.FindCorrectedSurveyValues(survey, MxSCalculationType.IFR));
                }
                else
                {
                    returnValue = selector(SurveyProcessingHelper.FindCorrectedSurveyValues(survey, MxSCalculationType.MFM));
                }
            return returnValue;
        }

        private static double? GetSolutionValueForShortCollar(CorrectedSurvey survey, SurveyProcessingEssentials processingEssentials, Func<CorrectedSurveyValues, double> selector)
        {
            double? returnValue = null;
            if (WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IFR2Flag))
            {
                returnValue = selector(SurveyProcessingHelper.FindCorrectedSurveyValues(survey, MxSCalculationType.IIFR));
            }
            else
                if (WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IFR1Flag))
                {
                    returnValue = selector(SurveyProcessingHelper.FindCorrectedSurveyValues(survey, MxSCalculationType.IFR));
                }
                else
                    returnValue = selector(SurveyProcessingHelper.FindCorrectedSurveyValues(survey, MxSCalculationType.MFM));
            return returnValue;
        }

        private static double? GetSolutionBtDip(CorrectedSurvey survey, SurveyProcessingEssentials processingEssentials)
        {
            double? returnValue = null;
            if (WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.CazFlag))
            {
                returnValue = SurveyProcessingHelper.FindCorrectedSurveyValues(survey, MxSCalculationType.Caz).BTotalDip;
            }
            else
            {
                if (processingEssentials.AssociatedSolution.SolutionType == MxSSolutionType.ShortCollar)
                {
                    returnValue = GetSolutionValueForShortCollar(survey, processingEssentials, sv => sv.BTotalDipBzCalc);
                }
                else
                {
                    returnValue = GetSolutionValueForLongCollar(survey, processingEssentials, sv => sv.BTotalDipBzMeasured);
                }
            }

            return returnValue;
        }

        public static double? GetSolutionDip(CorrectedSurvey survey, SurveyProcessingEssentials processingEssentials)
        {
            if (WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.CazFlag))
            {
                return SurveyProcessingHelper.FindCorrectedSurveyValues(survey, MxSCalculationType.Caz).Dip;
            }
            if (WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IFR2Flag) && processingEssentials.AssociatedSolution.SolutionType == MxSSolutionType.ShortCollar)
            {
                return SurveyProcessingHelper.FindCorrectedSurveyValues(survey, MxSCalculationType.IIFR).DipBzCalc;
            }
            if (WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IFR1Flag) && processingEssentials.AssociatedSolution.SolutionType == MxSSolutionType.ShortCollar)
            {
                return SurveyProcessingHelper.FindCorrectedSurveyValues(survey, MxSCalculationType.IFR).DipBzCalc;
            }
            if (processingEssentials.AssociatedSolution.SolutionType == MxSSolutionType.ShortCollar)
            {
                return SurveyProcessingHelper.FindCorrectedSurveyValues(survey, MxSCalculationType.MFM).DipBzCalc;
            }
            return survey.DipMeasured;
        }

        public static double? GetSolutionBtotal(CorrectedSurvey survey, SurveyProcessingEssentials processingEssentials)
        {
            if (WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.CazFlag))
            {
                return SurveyProcessingHelper.FindCorrectedSurveyValues(survey, MxSCalculationType.Caz).BTotal;
            }
            if (WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IFR2Flag) && processingEssentials.AssociatedSolution.SolutionType == MxSSolutionType.ShortCollar)
            {
                return SurveyProcessingHelper.FindCorrectedSurveyValues(survey, MxSCalculationType.IIFR).BTotalBzCalc;
            }
            if (WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IFR1Flag) && processingEssentials.AssociatedSolution.SolutionType == MxSSolutionType.ShortCollar)
            {
                return SurveyProcessingHelper.FindCorrectedSurveyValues(survey, MxSCalculationType.IFR).BTotalBzCalc;
            }
            if (processingEssentials.AssociatedSolution.SolutionType == MxSSolutionType.ShortCollar)
            {
                return SurveyProcessingHelper.FindCorrectedSurveyValues(survey, MxSCalculationType.MFM).BTotalBzCalc;
            }
            return survey.BtMeasured;
        }
        public static double? GetSolutionDipForQCDelta(CorrectedSurvey survey, SurveyProcessingEssentials processingEssentials)
        {
            if (WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IFR2Flag))
            {
                return SurveyProcessingHelper.FindCorrectedSurveyValues(survey, MxSCalculationType.IIFR).DipBzCalc;
            }
            if (WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IFR1Flag))
            {
                return SurveyProcessingHelper.FindCorrectedSurveyValues(survey, MxSCalculationType.IFR).DipBzCalc;
            }
            return SurveyProcessingHelper.FindCorrectedSurveyValues(survey, MxSCalculationType.MFM).DipBzCalc;
        }

        public static double? GetSolutionBtotalForQCDelta(CorrectedSurvey survey, SurveyProcessingEssentials processingEssentials)
        {
            if (WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IFR2Flag))
            {
                return SurveyProcessingHelper.FindCorrectedSurveyValues(survey, MxSCalculationType.IIFR).BTotalBzCalc;
            }
            if (WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IFR1Flag)) 
            
            {
                return SurveyProcessingHelper.FindCorrectedSurveyValues(survey, MxSCalculationType.IFR).BTotalBzCalc;
            }
            return SurveyProcessingHelper.FindCorrectedSurveyValues(survey, MxSCalculationType.MFM).BTotalBzCalc;
        }

        private static void CalculateStaticQcSolutionVarialbes(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            //correctedSurvey.SolGt = GetSolutionGtotal(correctedSurvey);
            correctedSurvey.SolBt = GetSolutionBtotal(correctedSurvey, processingEssentials);
            correctedSurvey.SolDip = GetSolutionDip(correctedSurvey, processingEssentials);
            correctedSurvey.SolBtDip = GetSolutionBtDip(correctedSurvey, processingEssentials);
        }
        private static void CalculateSolutionBvBhVarialbes(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {

            if (WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.CazFlag))
            {
                var surveyValues = SurveyProcessingHelper.FindCorrectedSurveyValues(correctedSurvey, MxSCalculationType.Caz);
                correctedSurvey.SolBv = surveyValues.Bv;
                correctedSurvey.SolBh = surveyValues.Bh;
            }
            else if (WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IFR2Flag) && processingEssentials.AssociatedSolution.SolutionType == MxSSolutionType.ShortCollar)
            {
                var surveyValues = SurveyProcessingHelper.FindCorrectedSurveyValues(correctedSurvey, MxSCalculationType.IIFR);
                correctedSurvey.SolBv = surveyValues.BvBzCalc;
                correctedSurvey.SolBh = surveyValues.BhBzCalc;
            }
            else if (WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IFR1Flag) && processingEssentials.AssociatedSolution.SolutionType == MxSSolutionType.ShortCollar)
            {
                var surveyValues = SurveyProcessingHelper.FindCorrectedSurveyValues(correctedSurvey, MxSCalculationType.IFR);
                correctedSurvey.SolBv = surveyValues.BvBzCalc;
                correctedSurvey.SolBh = surveyValues.BhBzCalc;
            }
           else if (processingEssentials.AssociatedSolution.SolutionType == MxSSolutionType.ShortCollar)
            {
                var surveyValues = SurveyProcessingHelper.FindCorrectedSurveyValues(correctedSurvey, MxSCalculationType.MFM);
                correctedSurvey.SolBv = surveyValues.BvBzCalc;
                correctedSurvey.SolBh = surveyValues.BhBzCalc;
            }

           else if (processingEssentials.AssociatedSolution.SolutionType == MxSSolutionType.LongCollar)
            {
                var surveyValues = SurveyProcessingHelper.FindCorrectedSurveyValues(correctedSurvey, MxSCalculationType.MFM);
                correctedSurvey.SolBv = correctedSurvey.BvMeasured;
                correctedSurvey.SolBh = correctedSurvey.BhMeasured;
            }
        }
        private static void CalculateNominalBvBhVarialbes(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            if (processingEssentials.AssociatedSolution.SolutionType == MxSSolutionType.LongCollar)
            {
                var surveyValues = SurveyProcessingHelper.FindCorrectedSurveyValues(correctedSurvey, MxSCalculationType.MFM);
                correctedSurvey.NomBv = surveyValues.Bv;
                correctedSurvey.NomBh = surveyValues.Bh;

            }
            else if (WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IFR2Flag))
            {
                var surveyValues = SurveyProcessingHelper.FindCorrectedSurveyValues(correctedSurvey, MxSCalculationType.IIFR);
                correctedSurvey.NomBv = surveyValues.Bv;
                correctedSurvey.NomBh = surveyValues.Bh;

            }
            else if (WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IFR1Flag))
            {
                var surveyValues = SurveyProcessingHelper.FindCorrectedSurveyValues(correctedSurvey, MxSCalculationType.IFR);
                correctedSurvey.NomBv = surveyValues.Bv;
                correctedSurvey.NomBh = surveyValues.Bh;

            }
            else if (WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.MFMFlag))
            {
                var surveyValues = SurveyProcessingHelper.FindCorrectedSurveyValues(correctedSurvey, MxSCalculationType.MFM);
                correctedSurvey.NomBv = surveyValues.Bv;
                correctedSurvey.NomBh = surveyValues.Bh;

            }

        }

    }
}
