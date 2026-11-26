using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.MxS.Processor.Services.Processing;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Models.MFM;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.MathematicalFunctions;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Extensions;

namespace Sperry.MxS.Processor.Services.Helpers
{
    public class ProcessingParameterBuilder
    {
        public static MFMInputParameter BuildRawMFMParameter(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            MFMInputParameter parameter = new MFMInputParameter
            {
                //TODO: Suhail - Removed TypeConverter
                //ReferenceSurvey = TypeConverter.DynamicMap<Survey>(SurveyProcessingHelper.GetReferenceSurvey(correctedSurvey, processingEssentials)),
                //Survey = TypeConverter.DynamicMap<Survey>(SurveyProcessingHelper.CreateRawSurvey(correctedSurvey, processingEssentials)),
                ReferenceSurvey = SurveyProcessingHelper.GetReferenceSurvey(correctedSurvey, processingEssentials).MapRawSurveyToSurvey(),
                Survey = SurveyProcessingHelper.CreateRawSurvey(correctedSurvey, processingEssentials).MapRawSurveyToSurvey(),
                BTotal = processingEssentials.AssociatedWell.BTotal,
                Dip = processingEssentials.AssociatedWell.Dip,
                Declination = processingEssentials.AssociatedWell.Declination,
                Inclination = SurveyProcessingHelper.GetInclination(correctedSurvey),
                ReferenceInclination = SurveyProcessingHelper.GetReferenceInclination(correctedSurvey, processingEssentials.ReferenceSurveys),
                TotalCorrection = CommonCalculation.CalculateTotalCorrection(processingEssentials.AssociatedWell.Declination, processingEssentials.AssociatedWell.GridConvergence, processingEssentials.AssociatedWell.NorthReference)
            };
            return parameter;
        }

        public static MFMInputParameter BuildMFMParameter(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials, Waypoint waypoint)
        {
            CommonCalculation.CalculateTotalCorrectionForWaypoint(ref waypoint, processingEssentials.AssociatedWell.NorthReference);
            MFMInputParameter parameter = new MFMInputParameter
            {
                //TODO: Suhail - Removed TypeConverter
                //ReferenceSurvey = TypeConverter.DynamicMap<Survey>(SurveyProcessingHelper.GetReferenceSurvey(correctedSurvey, processingEssentials)),
                //Survey = TypeConverter.DynamicMap<Survey>(SurveyProcessingHelper.CreateRawSurvey(correctedSurvey, processingEssentials)),
                ReferenceSurvey = SurveyProcessingHelper.GetReferenceSurvey(correctedSurvey, processingEssentials).MapRawSurveyToSurvey(),
                Survey = SurveyProcessingHelper.CreateRawSurvey(correctedSurvey, processingEssentials).MapRawSurveyToSurvey(),
                BTotal = waypoint.BGGMBTotal,
                Dip = waypoint.BGGMDip,
                Declination = waypoint.BGGMDeclination,
                Inclination = SurveyProcessingHelper.GetInclination(correctedSurvey),
                ReferenceInclination = SurveyProcessingHelper.GetReferenceInclination(correctedSurvey, processingEssentials.ReferenceSurveys),
                GridConvergence = waypoint.GridConvergence,
                TotalCorrection = waypoint.BGGMTotalCorrection
            };
            return parameter;
        }

        public static MFMInputParameter BuildIFRParameter(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials, Waypoint waypoint)
        {
            CommonCalculation.CalculateTotalCorrectionForWaypoint(ref waypoint, processingEssentials.AssociatedWell.NorthReference);
            var parameter = new MFMInputParameter
            {
                //TODO: Suhail - Removed TypeConverter
                //ReferenceSurvey = TypeConverter.DynamicMap<Survey>(SurveyProcessingHelper.GetReferenceSurvey(correctedSurvey, processingEssentials)),
                //Survey = TypeConverter.DynamicMap<Survey>(SurveyProcessingHelper.CreateRawSurvey(correctedSurvey, processingEssentials)),
                ReferenceSurvey = SurveyProcessingHelper.GetReferenceSurvey(correctedSurvey, processingEssentials).MapRawSurveyToSurvey(),
                Survey = SurveyProcessingHelper.CreateRawSurvey(correctedSurvey, processingEssentials).MapRawSurveyToSurvey(),
                BTotal = waypoint.IFRBTotal,
                Dip = waypoint.IFRDip,
                Declination = waypoint.IFRDeclination,
                Inclination = SurveyProcessingHelper.GetInclination(correctedSurvey),
                ReferenceInclination = SurveyProcessingHelper.GetReferenceInclination(correctedSurvey, processingEssentials.ReferenceSurveys),
                GridConvergence = waypoint.GridConvergence,
                TotalCorrection = waypoint.IFRTotalCorrection
            };
            return parameter;
        }


        public static MFMInputParameter BuildIFR2Parameter(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials, Waypoint waypoint, ObservatoryReading observatory)
        {
            var declination = CalculateIFR2Offset(processingEssentials.AssociatedSolution.ObsDataType,
                                                  processingEssentials.AssociatedSolution.ObsSiteDeclination,
                                                  waypoint.RefDeclination,
                                                  waypoint.IFRDeclination, //IFRDeclination.Value
                                                  observatory.Declination);
            return new MFMInputParameter
            {
                //TODO: Suhail - Removed TypeConverter
                //ReferenceSurvey = TypeConverter.DynamicMap<Survey>(SurveyProcessingHelper.GetReferenceSurvey(correctedSurvey, processingEssentials)),
                //Survey = TypeConverter.DynamicMap<Survey>(SurveyProcessingHelper.CreateRawSurvey(correctedSurvey, processingEssentials)),
                ReferenceSurvey = SurveyProcessingHelper.GetReferenceSurvey(correctedSurvey, processingEssentials).MapRawSurveyToSurvey(),
                Survey = SurveyProcessingHelper.CreateRawSurvey(correctedSurvey, processingEssentials).MapRawSurveyToSurvey(),
                BTotal = CalculateIFR2Offset(processingEssentials.AssociatedSolution.ObsDataType, processingEssentials.AssociatedSolution.ObsSiteBTotal, waypoint.RefBTotal, waypoint.IFRBTotal, observatory.BTotal), //waypoint.IFRBTotal.Value
                Dip = CalculateIFR2Offset(processingEssentials.AssociatedSolution.ObsDataType, processingEssentials.AssociatedSolution.ObsSiteDip, waypoint.RefDip, waypoint.IFRDip, observatory.Dip), //waypoint.IFRDip.Value
                Declination = declination,
                Inclination = SurveyProcessingHelper.GetInclination(correctedSurvey),
                ReferenceInclination = SurveyProcessingHelper.GetReferenceInclination(correctedSurvey, processingEssentials.ReferenceSurveys),
                TotalCorrection = CommonCalculation.CalculateTotalCorrection(declination,
                waypoint.GridConvergence, //use nom grid converge for IFR2
                processingEssentials.AssociatedWell.NorthReference),
                GridConvergence = waypoint.GridConvergence
            };
        }

        public static Survey BuildIcarusParameter(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            //TODO: Suhail - Removed TypeConverter
            //Survey correctedCalcSurvey = (Survey)TypeConverter.DynamicMap<Survey>(correctedSurvey);
            Survey correctedCalcSurvey = correctedSurvey.MapCorrectedSurveyToSurvey();
            correctedCalcSurvey.IcaCalcStns = (int)processingEssentials.AssociatedSolution.IcarusStationsCount;
            correctedCalcSurvey.IcaGravity = processingEssentials.AssociatedSolution.TheoreticGravity;
            correctedCalcSurvey.IcaDIYdGx = processingEssentials.AssociatedSolution.IcarusDGx;
            correctedCalcSurvey.IcaDIYdGy = processingEssentials.AssociatedSolution.IcarusDGy;
            correctedCalcSurvey.IcaDIYdGz = processingEssentials.AssociatedSolution.IcarusDGz;
            correctedCalcSurvey.IcaDIYsGx = processingEssentials.AssociatedSolution.IcarusSFGx;
            correctedCalcSurvey.IcaDIYsGy = processingEssentials.AssociatedSolution.IcarusSFGy;
            correctedCalcSurvey.IcaExcludedStns = processingEssentials.AssociatedSolution.IcarusExcludedSurveys;
            correctedCalcSurvey.IcaIgnoredStns = processingEssentials.AssociatedSolution.IcarusIngoredSurveys;
            correctedCalcSurvey.IcaSolution = (MxSIcarusSolution)Enum.Parse(typeof(MxSIcarusSolution), processingEssentials.AssociatedSolution.IcarusSolution.ToString());
            return correctedCalcSurvey;
        }

        public static Survey BuildCazandraParameter(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            //TODO: Suhail - Removed TypeConverter
            //var correctedCalcSurvey = (Survey)TypeConverter.DynamicMap<Survey>(correctedSurvey);
            var correctedCalcSurvey = correctedSurvey.MapCorrectedSurveyToSurvey();

            SetUseICarusGz(processingEssentials.AssociatedSolution, correctedCalcSurvey);
            correctedCalcSurvey.CazCalcStns = processingEssentials.AssociatedSolution.ConsecutiveStation;
            correctedCalcSurvey.CazDIYdBx = processingEssentials.AssociatedSolution.DBx;
            correctedCalcSurvey.CazDIYdBy = processingEssentials.AssociatedSolution.DBy;
            correctedCalcSurvey.CazDIYdBz = processingEssentials.AssociatedSolution.DBz;
            correctedCalcSurvey.CazDIYsBx = processingEssentials.AssociatedSolution.SFBx;
            correctedCalcSurvey.CazDIYsBy = processingEssentials.AssociatedSolution.SFBy;

            correctedCalcSurvey.CazDoBzMisCalcs = false;
            correctedCalcSurvey.CazDIYBzMisAng = 0;
            correctedCalcSurvey.CazDIYBzMisDir = 0;

            if (processingEssentials.ProcessingOptions.ProcessingCaller == MxSSurveyProcessCaller.MaxSurveyClientWorkbench && processingEssentials.AssociatedSolution.UseMFMAsIFR1)
            {
                correctedCalcSurvey.CazIFRData = WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IFR1Flag) || WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IFR2Flag) || WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.MFMFlag);
            }
            else
            {
                correctedCalcSurvey.CazIFRData = WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IFR1Flag) || WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IFR2Flag);
            }
            correctedCalcSurvey.CazApplyBGMisCalcs = processingEssentials.AssociatedSolution.ApplyBGMisalignment;
            correctedCalcSurvey.CazBGMis = processingEssentials.AssociatedSolution.BGMisalignment;

            correctedCalcSurvey.CazBzOffset = processingEssentials.AssociatedSolution.BzOffset;
            correctedCalcSurvey.CazRawQuad = (MxSQuadrant)Enum.Parse(typeof(MxSQuadrant), processingEssentials.AssociatedSolution.RawdataQuadrant.ToString());
            correctedCalcSurvey.CazTfcQuad = (MxSQuadrant)Enum.Parse(typeof(MxSQuadrant), processingEssentials.AssociatedSolution.TFCQuadrant.ToString());
            correctedCalcSurvey.CazTxyQuad = (MxSQuadrant)Enum.Parse(typeof(MxSQuadrant), processingEssentials.AssociatedSolution.TFCQuadrant.ToString());
            correctedCalcSurvey.CazSfeQuad = (MxSQuadrant)Enum.Parse(typeof(MxSQuadrant), processingEssentials.AssociatedSolution.SFEQuadrant.ToString());
            correctedCalcSurvey.CazDiyQuad = (MxSQuadrant)Enum.Parse(typeof(MxSQuadrant), processingEssentials.AssociatedSolution.DIYQuadrant.ToString());

            correctedCalcSurvey.CazExcludedStns = processingEssentials.AssociatedSolution.CazandraExcludedSurveys ?? string.Empty;
            correctedCalcSurvey.CazIgnoredStns = processingEssentials.AssociatedSolution.CazandraIngoredSurveys ?? string.Empty;
            correctedCalcSurvey.CazMagValsType = GetMagneticValsTypeFromService(processingEssentials.AssociatedSolution.Service);// (CazandraMagneticValsType)Enum.Parse(typeof(CazandraMagneticValsType), solution.CazandraMagneticValsType.ToString());
            if (processingEssentials.ProcessingOptions.ProcessingCaller == MxSSurveyProcessCaller.MaxSurveyClientWorkbench)
            {
                if (processingEssentials.AssociatedSolution.IcarusSolution == MxSIcarusSolution.RAW)
                    correctedCalcSurvey.CazApplyIcarus = correctedCalcSurvey.RunIcarus = false;
                else
                    correctedCalcSurvey.CazApplyIcarus = correctedCalcSurvey.RunIcarus = true;
            }
            else
            {
                correctedCalcSurvey.CazApplyIcarus = correctedCalcSurvey.RunIcarus = WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IcaFlag);//solution.Service.ToString().Contains("Ica");
                if (!correctedCalcSurvey.CazApplyIcarus && !WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.CazFlag))
                {
                    correctedCalcSurvey.CazApplyIcarus = correctedCalcSurvey.RunIcarus = true;
                }
            }
            correctedCalcSurvey.CazSolution = (MxSCazandraSolution)Enum.Parse(typeof(MxSCazandraSolution), processingEssentials.AssociatedSolution.CazandraSolution.ToString());
            correctedCalcSurvey.IcaSolution = (MxSIcarusSolution)Enum.Parse(typeof(MxSIcarusSolution), processingEssentials.AssociatedSolution.IcarusSolution.ToString());
            correctedCalcSurvey.NorthRef = (MxSNorthReference)Enum.Parse(typeof(MxSNorthReference), processingEssentials.AssociatedWell.NorthReference.ToString());
            var ifrValue = SurveyProcessingHelper.FindCorrectedSurveyValues(correctedSurvey, MxSCalculationType.IFR, false);
            var mfmValue = SurveyProcessingHelper.FindCorrectedSurveyValues(correctedSurvey, MxSCalculationType.MFM, false);
            if (WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IFR1Flag) ||
                WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IFR2Flag) && ifrValue != null)
            {
                if (ifrValue == null)
                    throw new Exception("IFR1 has not been calculated!");

                correctedCalcSurvey.GridConvergence = ifrValue.GridConvergence; //?????? to make sol grid conv 
            }
            else
            {
                if (mfmValue != null)
                    correctedCalcSurvey.GridConvergence = mfmValue.GridConvergence;
            }

            return correctedCalcSurvey;
        }

        public static List<Survey> BuildCazandraReferenceParameter(CorrectedSurvey correctedSurvey, List<CorrectedSurvey> referenceSurveys, SurveyProcessingEssentials processingEssentials)
        {
            var icarusResult = GetIcarusComputationResult(correctedSurvey, referenceSurveys, processingEssentials);
            //TODO: Suhail - Removed TypeConverter
            //var referenceCalcSurveys = referenceSurveys.Select(TypeConverter.DynamicMap<Survey>).ToList();
            List<Survey> referenceCalcSurveys = referenceSurveys.Select(survey => survey.MapCorrectedSurveyToSurvey()).ToList();
            foreach (var refSurvey in referenceSurveys)
            {
                var referenceCalcSurvey = referenceCalcSurveys.FirstOrDefault(data => data.Depth.CompareDouble(refSurvey.Depth) && data.DateTime == refSurvey.DateTime);
                //only find the depth if no matched datetime
                if (referenceCalcSurvey == null)
                {
                    referenceCalcSurvey = referenceCalcSurveys.FirstOrDefault(data => data.Depth.CompareDouble(refSurvey.Depth));
                }
                if (referenceCalcSurvey != null)
                    BulidRelatedCalculationSurveys(refSurvey, referenceCalcSurvey, icarusResult, processingEssentials);
            }

            return referenceCalcSurveys;
        }

        private static void BulidRelatedCalculationSurveys(CorrectedSurvey correctedSurvey, Survey correctedCalcSurvey, IList<CorrectedSurveyValues> icarusResult, SurveyProcessingEssentials processingEssentials)
        {
            if (processingEssentials.AssociatedSolution == null) 
                return; //Bug 320351: - Karthik
            UpdateIcarusGValues(correctedCalcSurvey, icarusResult);
            BuildRelatedCalculationSurveysWithoutIcaGravity(correctedSurvey, correctedCalcSurvey);
            UpdateCazMagValsType(correctedSurvey, correctedCalcSurvey, processingEssentials);
        }

        private static void UpdateCazMagValsType(CorrectedSurvey correctedSurvey, Survey correctedCalcSurvey, SurveyProcessingEssentials processingEssentials)
        {
            if (processingEssentials.AssociatedSolution == null) 
                return;
            correctedCalcSurvey.CazMagValsType = GetMagneticValsTypeFromService(processingEssentials.AssociatedSolution.Service);
        }

        private static void BuildRelatedCalculationSurveysWithoutIcaGravity(CorrectedSurvey correctedSurvey, Survey correctedCalcSurvey)
        {
            correctedCalcSurvey.Gx = correctedSurvey.Gx ?? 0;
            correctedCalcSurvey.Gy = correctedSurvey.Gy ?? 0;
            correctedCalcSurvey.Gz = correctedSurvey.Gz ?? 0;
            var iifrValue = SurveyProcessingHelper.FindCorrectedSurveyValues(correctedSurvey, MxSCalculationType.IIFR, false);
            if (iifrValue != null)
            {
                correctedCalcSurvey.IIFRDip = iifrValue.Dip;
                correctedCalcSurvey.IIFRDec = iifrValue.Declination;
                correctedCalcSurvey.IIFRBt = iifrValue.BTotal;
            }
            var ifrValue = SurveyProcessingHelper.FindCorrectedSurveyValues(correctedSurvey, MxSCalculationType.IFR, false);
            if (ifrValue != null)
            {
                correctedCalcSurvey.IFRDip = ifrValue.Dip;
                correctedCalcSurvey.IFRDec = ifrValue.Declination;
                correctedCalcSurvey.IFRBt = ifrValue.BTotal;
            }
            var mfmValue = SurveyProcessingHelper.FindCorrectedSurveyValues(correctedSurvey, MxSCalculationType.MFM, false);
            if (mfmValue != null)
            {
                correctedCalcSurvey.MFMDip = mfmValue.Dip;
                correctedCalcSurvey.MFMDec = mfmValue.Declination;
                correctedCalcSurvey.MFMBt = mfmValue.BTotal;
            }
        }

        private static void UpdateIcarusGValues(Survey correctedCalcSurvey, IList<CorrectedSurveyValues> icarusResult)
        {
            CorrectedSurveyValues found = null;
            if (icarusResult.Count(data => data.Depth.CompareDouble(correctedCalcSurvey.Depth)) > 0)
            {
                found = icarusResult.FirstOrDefault(data => data.Depth.CompareDouble(correctedCalcSurvey.Depth) && data.DateTime == correctedCalcSurvey.DateTime);
                //only find the depth if no matched datetime
                if (found == null)
                {
                    found = icarusResult.FirstOrDefault(data => data.Depth.CompareDouble(correctedCalcSurvey.Depth));
                }
            }
            else
            {
                found = icarusResult.FirstOrDefault(data => data.Depth.CompareDouble(correctedCalcSurvey.Depth));
            }
            SetRefSurveysFromIcarusValues(correctedCalcSurvey, found);
        }

        private static void SetRefSurveysFromIcarusValues(Survey correctedCalcSurvey, CorrectedSurveyValues icaData)
        {
            if (icaData == null)
            {
                correctedCalcSurvey.IcaGx = 0;
                correctedCalcSurvey.IcaGy = 0;
                correctedCalcSurvey.IcaGz = 0;
            }
            else
            {
                correctedCalcSurvey.IcaGx = icaData.Gx ?? 0;
                correctedCalcSurvey.IcaGy = icaData.Gy ?? 0;
                correctedCalcSurvey.IcaGz = icaData.Gz ?? 0;
            }
        }



        public static IList<CorrectedSurveyValues> GetIcarusComputationResult(CorrectedSurvey correctedSurvey, List<CorrectedSurvey> referenceSurveys, SurveyProcessingEssentials processingEssentials)
        {
            //TODO: Suhail - Removed TypeConverter
            //var refCalcSurveys = referenceSurveys.Select(TypeConverter.DynamicMap<Survey>).Cast<Survey>().ToList();
            var refCalcSurveys = referenceSurveys.Select(i => i.MapCorrectedSurveyToSurvey()).ToList();

            var icarusService = new IcarusProcessingService();
            return icarusService.Calculate(refCalcSurveys, BuildIcarusParameter(correctedSurvey, processingEssentials));
        }

        private static MxSCazandraMagneticValsType GetMagneticValsTypeFromService(MxSSolutionService service)
        {
            if (WellPropertyFinder.CheckFlag(service, MxSConstants.IFR2Flag))
            {
                return MxSCazandraMagneticValsType.IIFR;
            }
            if (WellPropertyFinder.CheckFlag(service, MxSConstants.IFR1Flag))
            {
                return MxSCazandraMagneticValsType.IFR;
            }
            return MxSCazandraMagneticValsType.BGGM;
        }


        private static void SetUseICarusGz(Solution solution, Survey correctedCalcSurvey)
        {
            correctedCalcSurvey.UseIcarusGz = solution.UseIcarusGz;
        }

        private static double CalculateIFR2Offset(MxSObservatoryDataType obsDataType, double siteValue, double refValue, double waypointValue, double observatoryValue)
        {
            if (obsDataType == MxSObservatoryDataType.OffsetNotRequired)
                return observatoryValue;
            return waypointValue - siteValue + observatoryValue;
        }
    }
}
