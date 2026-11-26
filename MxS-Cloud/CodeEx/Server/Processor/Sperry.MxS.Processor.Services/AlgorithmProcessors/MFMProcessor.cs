using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.CoordSys;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Processor.Services.Helpers;
using Sperry.MxS.Processor.Services.Processing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Processor.Services.AlgorithmProcessors
{
    public class MFMProcessor
    {
        private MFMProcessingService _MFMProcessingService = new MFMProcessingService();
        private AziErrorProcessor _aziErrorProcessor;

        
        public CorrectedSurveyValues ComputeMFM(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            var surveyValue = new CorrectedSurveyValues();
            try
            {
                var waypoint = SurveyProcessingHelper.GetMFMWaypoint(correctedSurvey, processingEssentials);
                var currentWell = waypoint.Well;

                if (waypoint != null)
                {
                    if (waypoint.WaypointMode == MxSWaypointMode.DownwardContinuation)
                    {
                        if (string.IsNullOrWhiteSpace(currentWell.ProjectionGridSystem) || string.IsNullOrWhiteSpace(waypoint.MagneticModel))
                        {
                            return surveyValue;
                        }
                        if (ValidateNorthingEasting(currentWell) && ValidateDateTime(waypoint.CalculatedDate))
                        {
                            DateTime magDateTime = correctedSurvey.DateTime;
                            if (waypoint.IsForceMagDate)
                            {
                                magDateTime = waypoint.CalculatedDate;
                            }

                            var parameter = ProcessingParameterBuilder.BuildMFMParameter(correctedSurvey, processingEssentials, waypoint);
                            var mfmvalues = _MFMProcessingService.Calculate(parameter);
                            CalculatePositionValues(correctedSurvey, mfmvalues, processingEssentials);

                            var clientAci = new AdvancedCoordInput(currentWell.ProjectionGridSystem, waypoint.MagneticModel,
                                                                    magDateTime, correctedSurvey.TVDss.Value * MxSConstant.FEETTOMETRIC, correctedSurvey.Latitude.Value,
                                                                        correctedSurvey.Longitude.Value, correctedSurvey.Northing.Value, correctedSurvey.Easting.Value);

                            correctedSurvey.DCLatitude = correctedSurvey.Latitude;
                            correctedSurvey.DCLongitude = correctedSurvey.Longitude;
                            correctedSurvey.DCTVDss = correctedSurvey.TVDss;

                            //TODO: Suhail - Removed TypeConverter as it is not required here
                            //MagCoordResults magR = TypeConverter.DynamicMap<MagCoordResults>(CoordService.CalculateMagneticParameters(clientAci));
                            MagCoordResults magR = CoordService.CalculateMagneticParameters(clientAci);
                            var MFMNominalWaypoint = new Waypoint(waypoint);
                            MFMNominalWaypoint.BGGMBTotal = magR.MagFieldStrength;
                            MFMNominalWaypoint.BGGMDip = magR.MagDip;
                            MFMNominalWaypoint.BGGMDeclination = magR.MagDeclination;
                            MFMNominalWaypoint.GridConvergence = magR.Convergence;

                            CalculateMFMReferenceValues(surveyValue, correctedSurvey, processingEssentials, MFMNominalWaypoint);
                        }
                    }
                    else
                    {
                        CalculateMFMReferenceValues(surveyValue, correctedSurvey, processingEssentials, waypoint);
                        CorrectedSurveyValues mfmValue = correctedSurvey.Values.FirstOrDefault(item => item.CalculationType == MxSCalculationType.MFM);
                        if (mfmValue != null)
                        {
                            CalculatePositionValues(correctedSurvey, mfmValue, processingEssentials);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Compute MFM error: ", ex);
            }
            return surveyValue;
        }


        private void CalculatePositionValues(CorrectedSurvey correctedSurvey, CorrectedSurveyValues mfmValue, SurveyProcessingEssentials processingEssentials)
        {
            if (mfmValue != null)
            {
                double? tempInc = correctedSurvey.SolInc;
                double? tempAzm = correctedSurvey.SolAzm;
                try
                {
                    correctedSurvey.SolInc = correctedSurvey.GxyzInclination;
                    correctedSurvey.SolAzm = processingEssentials.AssociatedSolution.SolutionType == MxSSolutionType.LongCollar
                        ? mfmValue.LongCollarAzimuth
                        : mfmValue.ShortCollarAzimuth;
                    IList<CorrectedSurvey> clonedCorrectedSurveys = new List<CorrectedSurvey>() { correctedSurvey };
                    _aziErrorProcessor = new AziErrorProcessor();
                    MxSProcessingOptions processingOptions = new MxSProcessingOptions(processingEssentials.ProcessingOptions);
                    processingOptions.UseTieIn = true;

                    _aziErrorProcessor.CalculatePositions(processingOptions, MxSDownwardContinuationOptions.MFM, ref clonedCorrectedSurveys);
                }
                finally
                {
                    correctedSurvey.SolInc = tempInc;
                    correctedSurvey.SolAzm = tempAzm;
                }
                _aziErrorProcessor = null;
            }
        }

        private void CalculateMFMReferenceValues(CorrectedSurveyValues surveyValue, CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials,Waypoint waypoint)
        {
            var parameter = ProcessingParameterBuilder.BuildMFMParameter(correctedSurvey, processingEssentials, waypoint);
            surveyValue = _MFMProcessingService.Calculate(parameter);
            surveyValue.CorrectedSurvey = correctedSurvey;
            correctedSurvey.AddCorrectedSurveyValue(surveyValue);
        }


        private bool ValidateNorthingEasting(Well well)
        {
            return !double.IsNaN(well.Northing) && !double.IsNaN(well.Easting);
        }

        // TODO: Find corresponding in MS3.0
        private bool ValidateDateTime(DateTime toVali)
        {
            return (Math.Abs(toVali.Year - DateTime.Now.Year) < 150);
        }

    }
}
