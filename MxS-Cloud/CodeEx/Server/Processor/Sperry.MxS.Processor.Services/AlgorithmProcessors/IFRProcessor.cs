using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.CoordSys;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Processor.Services.Helpers;
using Sperry.MxS.Processor.Services.Processing;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Sperry.MxS.Processor.Services.AlgorithmProcessors
{
    public class IFRProcessor
    {
        private MFMProcessingService _MFMProcessingService = new MFMProcessingService();
        private readonly IMxSBgsHyperCubeService _bgsHyperCubeService;
        private readonly IMxSCoordSysCommunicator _mxSCoordSysCommunicator;
        private readonly AziErrorProcessingService _aziProcessingService;
        private AziErrorProcessor _aziErrorProcessor;
        private const int Surveylatlongthreshold = 3; //Default Value is 3ft
        private const int DownwardContinuationLoopThreshold = 10;


        public IFRProcessor(IMxSBgsHyperCubeService bgsHyperCubeService, IMxSCoordSysCommunicator mxSCoordSysCommunicator)
        {
            _bgsHyperCubeService = bgsHyperCubeService;
            _mxSCoordSysCommunicator = mxSCoordSysCommunicator;
            _aziProcessingService = new AziErrorProcessingService();
            _aziErrorProcessor = new AziErrorProcessor(mxSCoordSysCommunicator);
        }

        /// <summary>
        /// please follow the below steps for downward execution.
        /// Step1:Check for ProcessingCaller == SurveyProcessCaller.MaxSurveyServer
        /// Step 2:Assign previous survey lat/long to current survey
        /// Step3:START Loop 
        /// Step4:Get nominal values from BGS server based on Lat/Long
        /// Step5:Process IFR1 Results (CalculateMfmRefrenceValues)
        /// Step6:Calculate new lat/long from IFR1 Azm and Inc and assign to current survey
        /// Step7:Check if new lat/lng is above threhold, if yes repeat Loop max looping 10 
        /// </summary>

        public CorrectedSurveyValues ComputeIFR(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            var surveyValue = new CorrectedSurveyValues();
            surveyValue.CalculationType = MxSCalculationType.IFR;
            try
            {
                Waypoint waypoint;
                if (!WellPropertyFinder.TryGetIFRWaypoint(correctedSurvey, processingEssentials, out waypoint, MxSConstants.IFR1Flag))
                    return null;
                if (waypoint != null)
                {
                    if (waypoint.IFR1WaypointMode == MxSIFR1WaypointMode.DownwardContinuation)
                    {
                        if (processingEssentials.ProcessingOptions.ProcessingCaller == MxSSurveyProcessCaller.MaxSurveyServer)
                        {
                            CalculateIFRDownwardResultsByBgsService(waypoint, correctedSurvey, processingEssentials);
                        }
                        else if (processingEssentials.ProcessingOptions.ProcessingCaller == MxSSurveyProcessCaller.MaxSurveyClientPWA)
                        {
                            if (waypoint.Well.IsForceUpdateHypercubeBGS)
                            {
                                CalculateIFRDownwardResultsByBgsService(waypoint, correctedSurvey, processingEssentials);
                            }
                            else
                            {
                                var bgsDataPoint = correctedSurvey.BgsDataPoints.LastOrDefault(x => x.CorrectedSurveyId == correctedSurvey.Id && x.State != MxSState.Deleted);
                                if (bgsDataPoint != null)
                                {
                                    CalculateIFRDownwardResultsByBGSDataPoint(bgsDataPoint, waypoint, correctedSurvey, processingEssentials);
                                }
                                else
                                {
                                    CalculateIFRDownwardResultsByBgsService(waypoint, correctedSurvey, processingEssentials);
                                }
                            }
                        }
                    }
                    else
                    {
                        surveyValue = ProcessSurveyInWaypointMode(correctedSurvey, processingEssentials, waypoint);
                    }
                }
            }
            catch (Exception ex)
            {
                //TODO: Not the best solution. Need to verify with SMEs if the processing needs to error out if DC fails in IFR1 but the service is MFM.
                if (WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IFR1Flag))
                    throw new Exception("Compute IFR1 error: ", ex);
            }
            return surveyValue;
        }


        private void CalculateIFRDownwardResultsByBgsService(Waypoint waypoint, CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            Tuple<double?, double?, double?> prevSurveyLatLongTvDssValues = GetPrevSurveyLatLongTVDssValues(correctedSurvey, processingEssentials);
            if (prevSurveyLatLongTvDssValues.Item1 != null && prevSurveyLatLongTvDssValues.Item2 != null && prevSurveyLatLongTvDssValues.Item3 != null)
            {
                correctedSurvey.Latitude = prevSurveyLatLongTvDssValues.Item1;
                correctedSurvey.Longitude = prevSurveyLatLongTvDssValues.Item2;
                correctedSurvey.TVDss = prevSurveyLatLongTvDssValues.Item3;
                for (int i = 0; i < DownwardContinuationLoopThreshold; i++)
                {
                    DateTime magDataTime = waypoint.IsForceMagDate || correctedSurvey.DateTime == MxSConstants.MinDateTime ? waypoint.CalculatedDate : correctedSurvey.DateTime;
                    var requestLatitude = correctedSurvey.Latitude;
                    var requestLongitude = correctedSurvey.Longitude;
                    var requestTVDss = correctedSurvey.TVDss;
                    var resultObject = _bgsHyperCubeService.GetHyperCubePoint(waypoint.HyperCube, new BGSDataPoint(correctedSurvey, magDataTime));
                    if (resultObject.Success && resultObject.Data != null)
                    {
                        correctedSurvey.AddBgsDatapoint(resultObject.Data);
                        CalculateIFRDownwardResultsByBGSDataPoint(resultObject.Data, waypoint, correctedSurvey, processingEssentials);
                        if (UpdatePositions(correctedSurvey, processingEssentials))
                        {
                            if (IsSurveyWithInPreviousThreshold(correctedSurvey.Solution, correctedSurvey.Latitude, correctedSurvey.Longitude, requestLatitude, requestLongitude))
                            {
                                if (WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IFR1Flag))
                                {
                                    correctedSurvey.DCLatitude = requestLatitude;
                                    correctedSurvey.DCLongitude = requestLongitude;
                                    correctedSurvey.DCTVDss = requestTVDss;
                                }
                                break;
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                    else
                    {
                        throw new Exception("BGS Response Failure:" + Environment.NewLine + resultObject.Message);
                    }
                }

            }
            else
            {
                throw new Exception("Compute IFR1 error:  Invalid Latitude or Longitude or TVDss \n Please check  the well Latitude , Longitude and Elevation.");
            }
        }

        private void CalculateIFRDownwardResultsByBGSDataPoint(BGSDataPoint bgsDataPoint, Waypoint waypoint, CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            try
            {
                var nominalWaypoint = new Waypoint(waypoint);
                nominalWaypoint.IFRBTotal = bgsDataPoint.TotalIntensity;
                nominalWaypoint.IFRDeclination = bgsDataPoint.Declination;
                nominalWaypoint.IFRDip = bgsDataPoint.Inclination;
                CalculateMFMReferenceValues(correctedSurvey, processingEssentials, nominalWaypoint);
            }
            catch (Exception e)
            {
                throw new Exception("Compute IFR1 error:" + e.Message);
            }
        }

        private bool IsSurveyWithInPreviousThreshold(Solution solution, double? latitude, double? longitude, double? orgLatitude, double? orgLongitude)
        {
            if (latitude.HasValue && longitude.HasValue && orgLatitude.HasValue && orgLongitude.HasValue)
            {
                var distanceBetweenSurveys = solution.CalculateDistance(latitude.Value, longitude.Value, orgLatitude.Value, orgLongitude.Value);
                if (distanceBetweenSurveys > Surveylatlongthreshold)
                {
                    return false;
                }
            }
            return true;
        }

        private Tuple<double?, double?, double?> GetPrevSurveyLatLongTVDssValues(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            if (correctedSurvey != null)
            {
                var currentwell = correctedSurvey.Run.Well;

                List<CorrectedSurvey> allSelectedCorrectedSurveys = processingEssentials.SelectedSurveys.ToList();
                if (allSelectedCorrectedSurveys != null && allSelectedCorrectedSurveys.Count > 0)
                {
                    int correctedSurveyIndex = allSelectedCorrectedSurveys.IndexOf(correctedSurvey);
                    if (correctedSurveyIndex > 0)
                    {
                        var previousCorrectedSurvey = currentwell.GetPreviousSurveyIncludingShortSurvey(correctedSurvey, false, true);
                        if (previousCorrectedSurvey != null &&
                            previousCorrectedSurvey.Latitude.HasValue && previousCorrectedSurvey.Longitude.HasValue && previousCorrectedSurvey.TVDss.HasValue)
                        {
                            return new Tuple<double?, double?, double?>(previousCorrectedSurvey.Latitude, previousCorrectedSurvey.Longitude, previousCorrectedSurvey.TVDss.Value);
                        }
                    }
                    else if (correctedSurveyIndex == 0)
                    {
                        var previousCorrectedSurvey = currentwell.GetPreviousDefinitiveSurveyIncludingShortSurvey(correctedSurvey);
                        if (previousCorrectedSurvey != null &&
                            previousCorrectedSurvey.Latitude.HasValue && previousCorrectedSurvey.Longitude.HasValue && previousCorrectedSurvey.TVDss.HasValue)
                        {
                            return new Tuple<double?, double?, double?>(previousCorrectedSurvey.Latitude, previousCorrectedSurvey.Longitude, previousCorrectedSurvey.TVDss.Value);
                        }
                    }
                }

                double tvdss = correctedSurvey.TVD.Value - currentwell.Elevation;
                BasicCoordInput basicCoordInput = new BasicCoordInput(currentwell.ProjectionGridSystem, currentwell.Northing + currentwell.NSDeparture, currentwell.Easting + currentwell.EWDeparture);
                Coordinate2D coordinate2D = CoordService.CalculateGeographicCoordinates(basicCoordInput, _mxSCoordSysCommunicator);
                return new Tuple<double?, double?, double?>(coordinate2D.Lat, coordinate2D.Lng, tvdss);
            }
            return new Tuple<double?, double?, double?>(null, null, null);
        }

        private CorrectedSurveyValues ProcessSurveyInWaypointMode(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials, Waypoint waypoint)
        {
            return CalculateMFMReferenceValues(correctedSurvey, processingEssentials, waypoint);
        }

        private CorrectedSurveyValues CalculateMFMReferenceValues(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials, Waypoint waypoint)
        {
            var surveyValue = new CorrectedSurveyValues();
            surveyValue.CalculationType = MxSCalculationType.IFR;
            var parameter = ProcessingParameterBuilder.BuildIFRParameter(correctedSurvey, processingEssentials, waypoint);
            surveyValue = _MFMProcessingService.Calculate(parameter);
            surveyValue.CalculationType = MxSCalculationType.IFR;
            surveyValue.CorrectedSurvey = correctedSurvey;
            correctedSurvey.AddCorrectedSurveyValue(surveyValue);

            UpdatePositions(correctedSurvey, processingEssentials);

            return surveyValue;
        }

        private bool UpdatePositions(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            CorrectedSurveyValues ifrValue = correctedSurvey.Values.FirstOrDefault(item => item.CalculationType == MxSCalculationType.IFR && item.State != MxSState.Deleted);
            if (ifrValue != null)
            {
                double? tempInc = correctedSurvey.SolInc;
                double? tempAzm = correctedSurvey.SolAzm;

                correctedSurvey.SolInc = correctedSurvey.GxyzInclination;
                correctedSurvey.SolAzm = processingEssentials.AssociatedSolution.SolutionType == MxSSolutionType.LongCollar ? ifrValue.LongCollarAzimuth : ifrValue.ShortCollarAzimuth;

                IList<CorrectedSurvey> clonedCorrectedSurveys = new List<CorrectedSurvey>() { correctedSurvey };
                MxSProcessingOptions processingOptions = new MxSProcessingOptions(processingEssentials.ProcessingOptions);
                _aziErrorProcessor.CalculatePositions(processingOptions, MxSDownwardContinuationOptions.IFR, ref clonedCorrectedSurveys);


                correctedSurvey.SolInc = tempInc;
                correctedSurvey.SolAzm = tempAzm;

                return true;
            }

            return false;
        }
    }
}
