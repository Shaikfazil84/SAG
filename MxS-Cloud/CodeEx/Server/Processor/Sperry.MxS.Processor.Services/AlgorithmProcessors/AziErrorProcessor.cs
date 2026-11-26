using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Extensions;
using Sperry.MxS.Core.Common.Helper;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.MathematicalFunctions;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.CoordSys;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Models.Workbench;
using Sperry.MxS.Core.Common.Models.Workbench.AziError;
using Sperry.MxS.Processor.Services.Processing;

namespace Sperry.MxS.Processor.Services.AlgorithmProcessors
{
    public class AziErrorProcessor
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IMxSCoordSysCommunicator _mxSCoordSysCommunicator;

        public AziErrorProcessor(IMxSCoordSysCommunicator mxSCoordSysCommunicator)
        {
            _mxSCoordSysCommunicator = mxSCoordSysCommunicator;
        }
        public AziErrorProcessor()
        {
                
        }

        public WorkBenchCalculationResult WorkBenchCalculate(IList<CorrectedSurvey> refSurveys, CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            //Below method throws an exception if the parameters are invalid.
            //TODO: Suhail - Removed TypeConverter
            //ParametersHelper.CheckSurveys(refSurveys.Select(TypeConverter.DynamicMap<Survey>).Cast<Survey>().ToList(), TypeConverter.DynamicMap<Survey>(correctedSurvey));
            //var aziErrorInputs = refSurveys.Select(TypeConverter.DynamicMap<AziErrorInput>).ToList();
            //var aziErrorParameters = TypeConverter.DynamicMap<AziErrorParameters>(processingEssentials.AssociatedSolution);

            ParametersHelper.CheckSurveys(refSurveys.Select(survey => survey.MapCorrectedSurveyToSurvey()).ToList(), correctedSurvey.MapCorrectedSurveyToSurvey());
            var aziErrorInputs = refSurveys.Select(survey => survey.MapCorrectedSurveyToAziErrorInput()).ToList();
            var aziErrorParameters = processingEssentials.AssociatedSolution.MapSolutionToAziErrorParameters();

            ApplySigmaOnInputs(ref aziErrorInputs, processingEssentials.AssociatedSolution);
            ApplySigmaOnParameters(ref aziErrorParameters, processingEssentials.AssociatedSolution);

            var aziProcessingService = new AziErrorProcessingService();
            var outputs = aziProcessingService.CalculateAzimuthError(aziErrorInputs, aziErrorParameters);

            var sandboxCalculationResult = new WorkBenchCalculationResult();



            sandboxCalculationResult.AziErrorLCData = outputs.Select(lcData => lcData.AziErrorLCData).ToList();
            sandboxCalculationResult.AziErrorSCData = outputs.Select(scData => scData.AziErrorSCData).ToList();
            sandboxCalculationResult.AziErrorPositionData = outputs.Select(positionData => positionData.AziErrorPositionData).ToList();
            sandboxCalculationResult.AziErrorLCPositionData = outputs.Select(lcPositionData => lcPositionData.AziErrorLCPositionData).ToList();
            sandboxCalculationResult.AziErrorSCPositionData = outputs.Select(scPositionData => scPositionData.AziErrorSCPositionData).ToList();

            return sandboxCalculationResult;
        }

        public WorkBenchCalculationResult WorkBenchCalculateforPlansurvey(IList<PlanSurvey> refSurveys, PlanSurvey planSurvey, SurveyProcessingEssentials processingEssentials)
        {
            ParametersHelper.CheckSurveys(refSurveys.Select(survey => survey.MapPlanSurveyToSurvey()).ToList(), planSurvey.MapPlanSurveyToSurvey());

            var aziErrorInputs = refSurveys.Select(survey => survey.MapPlanSurveyToAziErrorInput()).ToList();
            var aziErrorParameters = processingEssentials.AssociatedSolution.MapSolutionToAziErrorParameters();

            ApplySigmaOnInputs(ref aziErrorInputs, processingEssentials.AssociatedSolution);
            ApplySigmaOnParameters(ref aziErrorParameters, processingEssentials.AssociatedSolution);

            var aziProcessingService = new AziErrorProcessingService();
            var outputs = aziProcessingService.CalculateAzimuthError(aziErrorInputs, aziErrorParameters);

            var sandboxCalculationResult = new WorkBenchCalculationResult();


            sandboxCalculationResult.AziErrorLCData = outputs.Select(lcData => lcData.AziErrorLCData).ToList();
            sandboxCalculationResult.AziErrorSCData = outputs.Select(scData => scData.AziErrorSCData).ToList();
            sandboxCalculationResult.AziErrorPositionData = outputs.Select(positionData => positionData.AziErrorPositionData).ToList();
            sandboxCalculationResult.AziErrorLCPositionData = outputs.Select(lcPositionData => lcPositionData.AziErrorLCPositionData).ToList();
            sandboxCalculationResult.AziErrorSCPositionData = outputs.Select(scPositionData => scPositionData.AziErrorSCPositionData).ToList();

            return sandboxCalculationResult;
        }


        public bool CalculatePositions(IMxSProcessingOptions processingOptions, MxSDownwardContinuationOptions downwardContinuationOptions, ref IList<CorrectedSurvey> correctedSurveys)
        {
            if (correctedSurveys.Any())
            {
                IList<CorrectedSurvey> correctedSurveysCopy = new List<CorrectedSurvey>();
                try
                {
                    foreach (CorrectedSurvey correctedSurvey in correctedSurveys)
                    {
                        correctedSurveysCopy.Add(new CorrectedSurvey(correctedSurvey));
                    }
                    CalculatePositions(processingOptions, downwardContinuationOptions, correctedSurveysCopy, ref correctedSurveys);
                }
                catch { }

                if (correctedSurveysCopy != null)
                {
                    foreach (CorrectedSurvey correctedSurvey in correctedSurveysCopy)
                    {
                        correctedSurvey.Dispose();
                    }
                    correctedSurveysCopy.Clear();
                }
            }
            return true;
        }

        private void CalculatePositions(IMxSProcessingOptions processingOptions, MxSDownwardContinuationOptions downwardContinuationOptions, IList<CorrectedSurvey> clonedCorrectedSurveys, ref IList<CorrectedSurvey> correctedSurveys)
        {
            Well well = correctedSurveys[0].Run?.Well;
            CorrectedSurvey previousSurvey;
            AziErrorPositionData aziErrorPreviousPositionData;
            UpdatePreviousSurvey(downwardContinuationOptions, correctedSurveys, out previousSurvey, out aziErrorPreviousPositionData);
            if (well != null)
            {
                var aziProcessingService = new AziErrorProcessingService();

                double minDepthValue = clonedCorrectedSurveys.Select(c => c.Depth).Min();
                double maxDepthValue = clonedCorrectedSurveys.Select(c => c.Depth).Max();

                List<ShortSurvey> shortSurveys = well.AllShortSurveys.Where(s => s.Depth >= minDepthValue &&
                                                                                        s.Depth <= maxDepthValue &&
                                                                                            s.Inclination.HasValue &&
                                                                                                s.Azimuth.HasValue &&
                                                                                                    s.Enabled &&
                                                                                                        s.SurveyType == MxSSurveyType.Definitive).ToList();

                if (downwardContinuationOptions != MxSDownwardContinuationOptions.None)
                {
                    foreach (ShortSurvey shortSurvey in shortSurveys)
                    {
                        var matchedCorrectedSurvey = clonedCorrectedSurveys.FirstOrDefault(c => c.Depth.CompareDouble(shortSurvey.Depth));
                        if (matchedCorrectedSurvey == null)
                        {
                            clonedCorrectedSurveys.Add(new CorrectedSurvey(shortSurvey));
                        }
                    }
                }

                clonedCorrectedSurveys = clonedCorrectedSurveys.OrderBy(a => a.Depth).ThenBy(a => a.DateTime).ToList();
                foreach (CorrectedSurvey correctedSurvey in clonedCorrectedSurveys)
                {
                    if (correctedSurvey.SolInc != null && correctedSurvey.SolAzm != null)
                    {
                        AziErrorInput aziErrorInput = new AziErrorInput(correctedSurvey);
                        aziErrorInput.AziErrorAzimuth = correctedSurvey.SolAzm.Value;

                        if (correctedSurvey.SagInclination.HasValue && correctedSurvey.Solution.UseSagInc)
                        {
                            correctedSurvey.AziErrorInclination = correctedSurvey.SagInclination.Value;
                            aziErrorInput.AziErrorInclination = correctedSurvey.SagInclination.Value;
                        }
                        else
                        {
                            correctedSurvey.AziErrorInclination = correctedSurvey.SolInc.Value;
                            aziErrorInput.AziErrorInclination = correctedSurvey.SolInc.Value;
                        }
                        correctedSurvey.AziErrorAzimuth = correctedSurvey.SolAzm.Value;

                        List<AziErrorOutput> wellNorthReferenceOutputs = new List<AziErrorOutput>();
                        wellNorthReferenceOutputs.Add(new AziErrorOutput()); //output for previous survey
                        wellNorthReferenceOutputs.Add(new AziErrorOutput()); //output for current survey

                        List<AziErrorOutput> gridNorthReferenceOutputs = new List<AziErrorOutput>();
                        gridNorthReferenceOutputs.Add(new AziErrorOutput()); //output for previous survey
                        gridNorthReferenceOutputs.Add(new AziErrorOutput()); //output for current survey

                        if (previousSurvey != null)
                        {
                            AziErrorInput previousAziErrorInput = new AziErrorInput(previousSurvey);

                            wellNorthReferenceOutputs[0].AziErrorPositionData = new AziErrorPositionData()
                            {
                                East = previousSurvey.EastWest ?? 0.0,
                                Lateral = 0.0,
                                North = previousSurvey.NorthSouth ?? 0.0,
                                Vertical = previousSurvey.TVD ?? 0.0,
                                DateTime = previousSurvey.DateTime,
                                Depth = previousSurvey.Depth,
                                AziErrorAzimuth = previousSurvey.AziErrorAzimuth,
                                AziErrorInclination = previousSurvey.AziErrorInclination
                            };

                            if (aziErrorPreviousPositionData == null)
                            {
                                gridNorthReferenceOutputs[0].AziErrorPositionData = new AziErrorPositionData()
                                {
                                    East = previousSurvey.EastWest ?? 0.0,
                                    Lateral = 0.0,
                                    North = previousSurvey.NorthSouth ?? 0.0,
                                    Vertical = previousSurvey.TVD ?? 0.0,
                                    DateTime = previousSurvey.DateTime,
                                    Depth = previousSurvey.Depth,
                                    AziErrorAzimuth = previousSurvey.AziErrorAzimuth,
                                    AziErrorInclination = previousSurvey.AziErrorInclination
                                };
                            }
                            else
                            {
                                gridNorthReferenceOutputs[0].AziErrorPositionData = new AziErrorPositionData()
                                {
                                    East = aziErrorPreviousPositionData.East,
                                    Lateral = 0.0,
                                    North = aziErrorPreviousPositionData.North,
                                    Vertical = aziErrorPreviousPositionData.Vertical,
                                    DateTime = previousSurvey.DateTime,
                                    Depth = previousSurvey.Depth,
                                    AziErrorAzimuth = previousSurvey.AziErrorAzimuth,
                                    AziErrorInclination = previousSurvey.AziErrorInclination
                                };
                            }

                            aziProcessingService.CalculatePositions(new List<AziErrorInput>() { previousAziErrorInput, aziErrorInput }, true, ref wellNorthReferenceOutputs);

                            if (well.NorthReference != MxSNorthReference.Grid)
                            {
                                gridNorthReferenceOutputs[0].AziErrorPositionData.AziErrorAzimuth -= well.GridConvergence;
                                previousAziErrorInput.AziErrorAzimuth -= well.GridConvergence;
                                aziErrorInput.AziErrorAzimuth -= well.GridConvergence;
                            }
                            aziProcessingService.CalculatePositions(new List<AziErrorInput>() { previousAziErrorInput, aziErrorInput }, true, ref gridNorthReferenceOutputs);

                            if (gridNorthReferenceOutputs.Count == 2 && gridNorthReferenceOutputs[1].AziErrorPositionData != null)
                            {
                                aziErrorPreviousPositionData = gridNorthReferenceOutputs[1].AziErrorPositionData;
                            }

                            CorrectedSurvey matchedSurvey = correctedSurveys.FirstOrDefault(c => c.DateTime == correctedSurvey.DateTime && c.Depth.CompareDouble(correctedSurvey.Depth));
                            if (matchedSurvey != null)
                            {
                                matchedSurvey.CourseLength = matchedSurvey.Depth - previousSurvey.Depth;
                                UpdatePositionValues(well, wellNorthReferenceOutputs, gridNorthReferenceOutputs, matchedSurvey);
                            }
                            if(matchedSurvey == null || (matchedSurvey.RawSurvey != null && matchedSurvey.RawSurvey.IsShortSurvey()))
                            {
                                ShortSurvey matchedShortSurvey = shortSurveys.FirstOrDefault(c => c.DateTime == correctedSurvey.DateTime && c.Depth.CompareDouble(correctedSurvey.Depth));
                                if (matchedShortSurvey != null)
                                {
                                    matchedShortSurvey.CourseLength = matchedShortSurvey.Depth - previousSurvey.Depth;
                                    UpdatePositionValues(well, wellNorthReferenceOutputs, gridNorthReferenceOutputs, matchedShortSurvey);
                                }
                            }
                            UpdatePositionValues(well, wellNorthReferenceOutputs, gridNorthReferenceOutputs, correctedSurvey);
                        }
                        else
                        {
                            SetPositionsToDefault(well, processingOptions, correctedSurveys, correctedSurvey);
                        }
                        previousSurvey = correctedSurvey;
                    }
                }
            }
        }

        private static void UpdatePreviousSurvey(MxSDownwardContinuationOptions downwardContinuationOptions, IList<CorrectedSurvey> correctedSurveys, out CorrectedSurvey previousSurvey, out AziErrorPositionData aziErrorPreviousPositionData)
        {
            Well well = correctedSurveys[0].Run?.Well;
            if (downwardContinuationOptions != MxSDownwardContinuationOptions.None)
            {
                previousSurvey = well.GetPreviousSurveyIncludingShortSurvey(correctedSurveys[0], false, true, true);
                if (previousSurvey != null)
                {
                    if (!previousSurvey.RawSurvey.IsShortSurvey())
                    {
                        MxSCalculationType calculationType = downwardContinuationOptions == MxSDownwardContinuationOptions.MFM ? MxSCalculationType.MFM : MxSCalculationType.IFR;
                        CorrectedSurveyValues calculatedValue = previousSurvey.Values.FirstOrDefault(item => item.CalculationType == calculationType && item.State != MxSState.Deleted);
                        if (calculatedValue != null)
                        {
                            previousSurvey.SolInc = previousSurvey.AziErrorInclination = calculatedValue.Inclination;
                            previousSurvey.SolAzm = previousSurvey.AziErrorAzimuth = previousSurvey.Solution.SolutionType == MxSSolutionType.LongCollar ? calculatedValue.LongCollarAzimuth : calculatedValue.ShortCollarAzimuth;
                        }
                    }
                }
            }
            else
            {
                previousSurvey = well.GetPreviousDefinitiveSurveyIncludingShortSurvey(correctedSurveys[0]);
            }

            aziErrorPreviousPositionData = null;
            if (previousSurvey == null)
            {
                double inclination = 0.0;
                double.TryParse(well.Inclination, out inclination);
                double azimuth = 0.0;
                double.TryParse(well.Azimuth, out azimuth);
                previousSurvey = new CorrectedSurvey()
                {
                    Depth = well.MeasuredDepth,
                    SolInc = inclination,
                    SolAzm = azimuth,
                    AziErrorAzimuth = azimuth,
                    AziErrorInclination = inclination,
                    TVD = well.TVD,
                    NorthSouth = well.NSDeparture,
                    EastWest = well.EWDeparture
                };
            }
            else
            {
                if (previousSurvey.SolInc.HasValue)
                    previousSurvey.AziErrorInclination = previousSurvey.SolInc.Value;
                if (previousSurvey.SolAzm.HasValue)
                    previousSurvey.AziErrorAzimuth = previousSurvey.SolAzm.Value;
            }
        }

        private static void SetPositionsToDefault(Well well, IMxSProcessingOptions processingOptions, IList<CorrectedSurvey> correctedSurveys, CorrectedSurvey correctedSurvey)
        {
            CorrectedSurvey matchedSurvey = correctedSurveys.FirstOrDefault(c => c.DateTime == correctedSurvey.DateTime && c.Depth.CompareDouble(correctedSurvey.Depth));
            if (processingOptions.UseTieIn)
            {
                if (matchedSurvey != null)
                {
                    matchedSurvey.NorthSouth = well.Northing + well.NSDeparture;
                    matchedSurvey.EastWest = well.Easting + well.EWDeparture;
                    matchedSurvey.TVD = well.TVD;
                    matchedSurvey.TVDss = well.TVD - well.Elevation;
                }
                correctedSurvey.NorthSouth = well.Northing + well.NSDeparture;
                correctedSurvey.EastWest = well.Easting + well.EWDeparture;
                correctedSurvey.TVD = well.TVD;
                correctedSurvey.TVDss = well.TVD - well.Elevation;

            }
            else
            {
                if (matchedSurvey != null)
                {
                    matchedSurvey.NorthSouth = 0.0;
                    matchedSurvey.EastWest = 0.0;
                    matchedSurvey.TVD = 0.0;
                    matchedSurvey.TVDss = 0.0;
                }
                correctedSurvey.NorthSouth = 0.0;
                correctedSurvey.EastWest = 0.0;
                correctedSurvey.TVD = 0.0;
                correctedSurvey.TVDss = 0.0;
            }
        }

        private void UpdatePositionValues(Well well, List<AziErrorOutput> outputs, List<AziErrorOutput> gridOutputs, CorrectedSurvey correctedSurvey)
        {
            if (outputs.Count == 2 && outputs[1].AziErrorPositionData != null &&
                gridOutputs.Count == 2 && gridOutputs[1].AziErrorPositionData != null)
            {
                double scaleFactor = 1.0;
                if(well.GeodeticScaleFactorEnum == MxSGeodeticScaleFactorEnum.Yes &&
                    well.GeodeticScaleFactorValue.HasValue)
                {
                    scaleFactor = well.GeodeticScaleFactorValue.Value;
                }
                correctedSurvey.NorthSouth = outputs[1].AziErrorPositionData.North;
                correctedSurvey.Northing = Conversions.FeetToMeters(gridOutputs[1].AziErrorPositionData.North.Value * scaleFactor) + well.Northing;
                correctedSurvey.EastWest = outputs[1].AziErrorPositionData.East;
                correctedSurvey.Easting = Conversions.FeetToMeters(gridOutputs[1].AziErrorPositionData.East.Value * scaleFactor) + well.Easting;
                correctedSurvey.TVD = outputs[1].AziErrorPositionData.Vertical;
                correctedSurvey.TVDss = correctedSurvey.TVD - well.Elevation;

                if (!string.IsNullOrWhiteSpace(well.ProjectionGridSystem))
                {
                    BasicCoordInput basicCoordInput = new BasicCoordInput(well.ProjectionGridSystem, correctedSurvey.Northing.Value, correctedSurvey.Easting.Value);
                    Coordinate2D coordinate2D = CoordService.CalculateGeographicCoordinates(basicCoordInput, _mxSCoordSysCommunicator);
                    correctedSurvey.Latitude = coordinate2D.Lat;
                    correctedSurvey.Longitude = coordinate2D.Lng;
                }

                if (correctedSurvey.RawSurvey.IsShortSurvey())
                {
                    var matchedShortSurvey = well.AllShortSurveys.FirstOrDefault(s => s.Depth.CompareDouble(correctedSurvey.Depth));
                    if (matchedShortSurvey != null)
                    {
                        matchedShortSurvey.NorthSouth = correctedSurvey.NorthSouth;
                        matchedShortSurvey.Northing = correctedSurvey.Northing;
                        matchedShortSurvey.EastWest = correctedSurvey.EastWest;
                        matchedShortSurvey.Easting = correctedSurvey.Easting;
                        matchedShortSurvey.TVD = correctedSurvey.TVD;
                        matchedShortSurvey.TVDss = correctedSurvey.TVDss;
                        matchedShortSurvey.Latitude = correctedSurvey.Latitude;
                        matchedShortSurvey.Longitude = correctedSurvey.Longitude;

                    }
                }
            }
        }

        private void UpdatePositionValues(Well well, List<AziErrorOutput> outputs, List<AziErrorOutput> gridOutputs, ShortSurvey shortSurvey)
        {
            if (outputs.Count == 2 && outputs[1].AziErrorPositionData != null &&
                gridOutputs.Count == 2 && gridOutputs[1].AziErrorPositionData != null)
            {
                double scaleFactor = 1.0;
                if (well.GeodeticScaleFactorEnum == MxSGeodeticScaleFactorEnum.Yes &&
                    well.GeodeticScaleFactorValue.HasValue)
                {
                    scaleFactor = well.GeodeticScaleFactorValue.Value;
                }
                shortSurvey.NorthSouth = outputs[1].AziErrorPositionData.North;
                shortSurvey.Northing = Conversions.FeetToMeters(gridOutputs[1].AziErrorPositionData.North.Value * scaleFactor) + well.Northing;
                shortSurvey.EastWest = outputs[1].AziErrorPositionData.East;
                shortSurvey.Easting = Conversions.FeetToMeters(gridOutputs[1].AziErrorPositionData.East.Value * scaleFactor) + well.Easting;
                shortSurvey.TVD = outputs[1].AziErrorPositionData.Vertical;
                shortSurvey.TVDss = shortSurvey.TVD - well.Elevation;

                if (!string.IsNullOrWhiteSpace(well.ProjectionGridSystem))
                {
                    BasicCoordInput basicCoordInput = new BasicCoordInput(well.ProjectionGridSystem, shortSurvey.Northing.Value, shortSurvey.Easting.Value);
                    Coordinate2D coordinate2D = CoordService.CalculateGeographicCoordinates(basicCoordInput, _mxSCoordSysCommunicator);
                    shortSurvey.Latitude = coordinate2D.Lat;
                    shortSurvey.Longitude = coordinate2D.Lng;
                }
            }
        }

        private void UpdateSurveyAzIncWithSurveyData(IList<CorrectedSurvey> aziSurveyErrors)
        {
            for (int i = 0; i < aziSurveyErrors.Count; i++)
            {
                aziSurveyErrors[i].AziErrorInclination = aziSurveyErrors[i].SolInc.Value;
                aziSurveyErrors[i].AziErrorAzimuth = aziSurveyErrors[i].SolAzm.Value;
            }
        }

        private void ApplySigmaOnParameters(ref AziErrorParameters aziErrorParameters, Solution solution)
        {
            if (solution.AziErrordBe != null && solution.AziErrordBe.HasValue)
                aziErrorParameters.AziErrordBe = solution.AziErrordBe.Value * solution.AziErrorSigma.Value;
            if (solution.AziErrordBz != null && solution.AziErrordBz.HasValue)
                aziErrorParameters.AziErrordBz = solution.AziErrordBz.Value * solution.AziErrorSigma.Value;
            if (solution.AziErrordDipe != null && solution.AziErrordDipe.HasValue)
                aziErrorParameters.AziErrordDipe = solution.AziErrordDipe.Value * solution.AziErrorSigma.Value;
        }

        private void ApplySigmaOnInputs(ref List<AziErrorInput> aziErrorInputs, Solution associatedSolution)
        {
            aziErrorInputs.ForEach(input => input.AziErrordDecle = input.AziErrordDecle * associatedSolution.Sigma.Value);
        }
    }
}
