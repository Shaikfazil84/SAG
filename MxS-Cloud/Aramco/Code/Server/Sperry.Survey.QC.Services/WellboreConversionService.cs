using DocumentFormat.OpenXml.Office2013.Excel;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.ASA;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.Core.Common.ModelsExtensions.SurveysExtensions;
using Sperry.Survey.QC.Common.Constants;
using Sperry.Survey.QC.Common.Enums;
using Sperry.Survey.QC.Common.Helper;
using Sperry.Survey.QC.Common.Interfaces;
using Sperry.Survey.QC.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Services
{
    public class WellboreConversionService : IWellboreConversionService
    {
        private const string defaultRunNo = "0100";
        private readonly ISurveyQCStateManager _surveyQCStateManager;
        private IServerCommunicator _serverCommunicator;
        private IClientRealtimeService _clientRealtimeService;
        public WellboreConversionService(IServerCommunicator serverCommunicator, ISurveyQCStateManager surveyQCStateManager, IClientRealtimeService clientRealtimeService)
        {
            _serverCommunicator = serverCommunicator;
            _surveyQCStateManager = surveyQCStateManager;
            _clientRealtimeService = clientRealtimeService;
        }

        #region Interface Implementation
        public bool SaveWellboreToMxSServer(string wellBoreId)
        {
            if (wellBoreId == null)
            {
                return false;
            }
            try
            {
                Well well = null;
                WellboreState wellboreState = _surveyQCStateManager.GetWellboreState(wellBoreId);
                List<WellboreSurvey> wellboreSurveys = _surveyQCStateManager.GetWellboreSurveys(wellBoreId);
                double Btotal = wellboreSurveys.Select(s => s.MagTotalFieldReference.Value).FirstOrDefault(v => v.HasValue) ?? 0;
                double Dip = wellboreSurveys.Select(s => s.MagDipAngleReference.Value).FirstOrDefault(v => v.HasValue) ?? 0;

                var wellFromServer = GetWellFromMxSServer(wellboreState.WellboreInfo.Id);
                if (wellFromServer != null)
                {
                    well = GZipCompression.DecompressAndDeserialize<Well>(wellFromServer);
                }
                if (well != null)
                {
                    RemoveDuplicateSurveys(well, wellboreSurveys);
                    well = BuildWell(well, wellboreSurveys, true);
                }
                else
                {
                    well = MapWellboreInfoToWell(wellboreState.WellboreInfo, Btotal, Dip);
                    well = BuildWell(well, wellboreSurveys, false, wellBoreId);
                }
                SaveWellPayload saveWellPayload = new SaveWellPayload
                {
                    WellId = well.Id,
                    SaveFrom = "Client",
                    InsiteWellId = well.InsiteWellId,
                    LockedBy = string.Empty,
                    CompressedWell = GZipCompression.SerializeAndCompress(well)
                };
                var result = _serverCommunicator.PostAsync<ResultObject<bool>>(ServerEnum.MxSServer, $"{SurveyQCConstants.MxSBaseRoute}/{WellRouteConstants.SaveWellFromCompressedRequest}", saveWellPayload).Result;
                if (result.Success)
                {
                    _clientRealtimeService.SendPinWellboreRequest(wellboreState.WellboreInfo.Id);
                }
                return result.Success;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return false;
            }
        }
        public byte[] GetWellFromMxSServer(Guid wellId)
        {
            string route = $"{SurveyQCConstants.MxSBaseRoute}/{WellRouteConstants.GetCompressedWell.Replace("{id}", wellId.ToString())}";
            var well = _serverCommunicator.GetAsync<ResultObject<byte[]>>(ServerEnum.MxSServer, route).Result;
            return well?.Success == true && well.Data != null ? well.Data : null;
        }


        #endregion Interface Implementation

        #region Support Methods 

        private List<WellboreSurvey> RemoveDuplicateSurveys(Well well, List<WellboreSurvey> wellboreSurveys)
        {
            return wellboreSurveys.Where(survey => !well.AllRawSurveys.Any(existing => existing.Id == survey.Id)).ToList();
        }

        private Well BuildWell(Well well, List<WellboreSurvey> wellboreSurveys, bool existingWell = false, string wellBoreId = "")
        {
            bool fileExists = IsIfr1FileExists(wellBoreId);
            if (!existingWell)
            {
                well.CreateEmptyDefaultWaypoint();
                if (fileExists)
                {
                    (List<IFR1DepthData>, Dictionary<string, string>) iFR1DepthData = ExcelReaderHelper.ReadSheetWithHeaders<IFR1DepthData>(GetFilePath(wellBoreId));
                    var iFR1DepthDataList = iFR1DepthData.Item1;

                    var IFR1WaypointSegments = Enumerable.Range(0, iFR1DepthDataList.Count - 1)
                        .Select(i => (Start: iFR1DepthDataList[i], End: iFR1DepthDataList[i + 1]))
                        .ToList();

                    for (int i = 0; i < IFR1WaypointSegments.Count; i++)
                    {
                        var pair = IFR1WaypointSegments[i];
                        bool isLast = (i == IFR1WaypointSegments.Count - 1);

                        Waypoint wayPoint = new Waypoint
                        {
                            Well = well,
                            Source = "Operator",
                            Type = MxSWaypointType.IFR1,
                            StartDepth = pair.Start.MD,
                            EndDepth = pair.End.MD,
                            ShowEnd = isLast,
                            Elevation = well.Elevation,
                            Latitude = well.Latitude,
                            Longitude = well.Longitude,
                            CalculatedDate = pair.Start.Date,
                            MagneticModel = well.MagneticModel,
                            IFRBTotal = pair.Start.Btotal,
                            IFRDip = pair.Start.Dip,
                            IFRDeclination = pair.Start.Dec,
                            CABtOffset = pair.Start.Btotal,
                            CADipOffset = pair.Start.Dip,
                            CADecOffset = pair.Start.Dec,
                            VerticalDepth = pair.Start.TVD,
                            GridConvergence = well.GridConvergence,
                            WaypointMode = MxSWaypointMode.WayPoint,
                            IFR1WaypointMode = MxSIFR1WaypointMode.WayPoint
                        };
                        wayPoint.Name = well.GenerateWayPointName(MxSConstant.NewWaypointPrefix);
                        wayPoint.CalculateTotalCorrection(well.NorthReference);
                        well.Waypoints.Add(wayPoint);
                    }
                }
            }
            Run run = well.CreateRun(defaultRunNo);
            if (!existingWell)
            {
                run.CreateSolution(new List<MaxSurveyRule>());
                if (fileExists)
                {
                    foreach (Solution solution in run.Solutions)
                    {
                        solution.Service = MxSSolutionService.MFMIFR;
                    }
                }
            }
            wellboreSurveys.ForEach(survey =>
            {
                RawSurvey rawSurvey = MapWellboreSurveyToRawSurvey(survey);
                ConvertForSpecialHandlingOfValues(MxSTemplateConstant.Run, defaultRunNo, rawSurvey);
                if (rawSurvey.IsSurveyDataNullOrZero())
                {
                    rawSurvey.ClearDirectionalValues();
                    if (rawSurvey.IsShortSurvey())
                    {
                        ShortSurvey shortSurvey = rawSurvey.GetShortSurvey();
                        run.AddShortSurvey(shortSurvey);
                    }
                }
                else
                {
                    rawSurvey.CreateDefaultCorrectedSurvey();
                    run.AddRawSurvey(rawSurvey);
                }

            });
            return well;
        }

        private Well MapWellboreInfoToWell(WellboreInfo wellboreInfo, double bTotal, double dip)
        {
            WellboreServiceCompanyInfo? validServiceCompanyInfo = wellboreInfo.ServiceCompanyInfos
           .Select(kv => kv.Value)
           .FirstOrDefault(info => info?.GridConvergenceUsed?.Value != null && info?.MagneticDeclinationUsed?.Value != null);
            return new Well
            {
                Name = wellboreInfo.WellboreId.Value,
                Id = wellboreInfo.Id,
                Customer = wellboreInfo.CustomerName?.Value,
                Latitude = (double)(wellboreInfo.Latitude?.Value ?? 0),
                Longitude = (double)(wellboreInfo.Longitude?.Value ?? 0),
                GridConvergence = validServiceCompanyInfo != null ? (double)validServiceCompanyInfo.GridConvergenceUsed.Value : 0.0,
                Declination = validServiceCompanyInfo != null ? (double)validServiceCompanyInfo.MagneticDeclinationUsed.Value : 0.0,
                BTotal = bTotal,
                Dip = dip,
                //   MagneticFieldStrength = bTotal,
                // MagneticDipAngle = dip,
                CreatedBy = "SurveyQC"
            };
        }

        private RawSurvey MapWellboreSurveyToRawSurvey(WellboreSurvey surveydata)
        {
            MxSAzimuthTypeEnum AzimuthType = MxSAzimuthTypeEnum.LongCollar;
            if (surveydata.SurveyType != null)
            {
                if (surveydata.SurveyType.Value.Equals("Long Collar"))
                {
                    AzimuthType = MxSAzimuthTypeEnum.LongCollar;
                }
                else if (surveydata.SurveyType.Value.Equals("Short Collar"))
                {
                    AzimuthType = MxSAzimuthTypeEnum.ShortCollar;
                }
            }
            return new RawSurvey
            {
                Id = surveydata.Id,
                Depth = (double)(surveydata.MeasuredDepth?.Value ?? 0.0),
                // Azimuth = surveydata.Azimuth?.Value ?? 0.0,
                AzimuthType = AzimuthType,
                MWDInclination = surveydata.Inclination?.Value ?? 0.0,
                MWDShortCollar = surveydata.ShortCollarAzimuth?.Value ?? 0.0,
                MWDLongCollar = surveydata.LongCollarAzimuth?.Value ?? 0.0,
                Bz = surveydata.MagAxialRaw?.Value ?? 0.0,
                By = surveydata.MagTran2Raw?.Value ?? 0.0,
                Bx = surveydata.MagTran1Raw?.Value ?? 0.0,
                Gz = surveydata.GravAxialRaw?.Value ?? 0.0,
                Gy = surveydata.GravTran2Raw?.Value ?? 0.0,
                Gx = surveydata.GravTran1Raw?.Value ?? 0.0,
                PumpStatus = MxSSurveyPumpStatus.NA,
                Enabled = true
            };
        }

        private object ConvertForSpecialHandlingOfValues(string columnName, object value, RawSurvey rawSurvey)
        {
            if (columnName.Equals(MxSTemplateConstant.Run))
            {
                Run run = null;
                if (rawSurvey.Run != null)
                {
                    rawSurvey.Run.RunNumber = value.ToString();
                    run = rawSurvey.Run;
                }
                else
                {
                    run = new Run() { RunNumber = value.ToString() };
                    run.CreateSolution(new List<MaxSurveyRule>());
                }

                if (run != null)
                {
                    run.AddRawSurvey(rawSurvey);
                }
            }
            else if (columnName.Equals("Serial Number"))
            {
                string serialNumber = value != null ? value.ToString() : string.Empty;
                if (rawSurvey.Run != null)
                {
                    rawSurvey.Run.SerialNumber = serialNumber;
                }
                else
                {
                    return new Run() { SerialNumber = serialNumber };
                }
            }
            else if (columnName.Equals("Pump Status"))
            {
                rawSurvey.PumpStatus = (MxSSurveyPumpStatus)(Enum.Parse(typeof(MxSSurveyPumpStatus), value.ToString()));
            }
            else if (columnName.Equals("Azimuth Type"))
            {
                rawSurvey.AzimuthType = (MxSAzimuthTypeEnum)(Enum.Parse(typeof(MxSAzimuthTypeEnum), value.ToString()));
            }
            return value;
        }

        private string GetFilePath(string wellboreId)
        {
            return Path.Combine(SurveyQCPaths.Ifr1Directory, $"{wellboreId}.xlsx");
        }
        private bool IsIfr1FileExists(string wellBoreId)
        {
            return File.Exists(GetFilePath(wellBoreId));
        }

        #endregion Support Methods 

    }
}
