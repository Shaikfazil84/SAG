using CsvHelper;
using Halliburton.Core.Units.Interfaces;
using Halliburton.Core.Units.Models;
using Microsoft.AspNetCore.SignalR;
using Newtonsoft.Json;
using Sperry.Survey.QC.Common.Constants;
using Sperry.Survey.QC.Common.Enums;
using Sperry.Survey.QC.Common.Helper;
using Sperry.Survey.QC.Common.Interfaces;
using Sperry.Survey.QC.Common.Models;
using Sperry.Survey.QC.Common.Models.ShortCollar;
using Sperry.Survey.QC.Common.Services;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Formats.Asn1;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Sperry.Survey.QC.Services
{
    public class SurveyQCProcessor : ISurveyQCProcessor
    {
        private readonly IUnitManager _unitManager;
        private readonly ISurveyCalculations _surveyCalcultor;
        private readonly ISurveyQCStateManager _surveyQCStateManager;
        private readonly IRawAxisResolverService _rawAxisResolverService;
        private ConcurrentQueue<ProcessRequestPayload> _surveyPayloads = new ConcurrentQueue<ProcessRequestPayload>();
        private bool _terminateProcessing = true;
        private IHubContext<RealtimeServiceHub> _hubContext;
        private object _lock = new object();
        private BGGMResult bggmResult = new BGGMResult();
        public SurveyQCProcessor(IUnitManager unitManager,
                                    ISurveyCalculations surveyCalculator,
                                    ISurveyQCStateManager surveyQCStateManager,
                                    IRawAxisResolverService rawAxisResolverService,
                                    IHubContext<RealtimeServiceHub> hubContext)

        {
            _unitManager = unitManager;
            _surveyCalcultor = surveyCalculator;
            _surveyQCStateManager = surveyQCStateManager;
            _rawAxisResolverService = rawAxisResolverService;
            _hubContext = hubContext;
        }

        #region InterfaceImplementation

        public bool ProcessRequest(ProcessRequestPayload processRequestPayload)
        {
            if (processRequestPayload != null && !string.IsNullOrEmpty(processRequestPayload?.WellboreInfo?.WellboreId?.Value))
            {
                _surveyPayloads.Enqueue(processRequestPayload);
                _hubContext.Clients.All.SendAsync("OnSurveyCount", GetSurveyQueueCount());
                if (_terminateProcessing)
                {
                    ProcessSurveys();
                }
                return true;
            }
            return false;
        }

        public int GetSurveyQueueCount()
        {
            return _surveyPayloads.Count;
        }

        public QCErrorSummaryInfo GetQCErrorSummary()
        {
            QCErrorSummaryInfo qCErrorSummaryInfo = new QCErrorSummaryInfo();
            try
            {
                qCErrorSummaryInfo.ErrorSummary = GetErrorList();
                qCErrorSummaryInfo.DataMissingErrors = GetDataMissingErrorList();
                List<WellboreState> wellboreStates = _surveyQCStateManager.GetWellboreStates();
                foreach (WellboreState wellboreState in wellboreStates)
                {
                    List<WellboreSurvey> wellboreSurveys = _surveyQCStateManager.GetWellboreSurveys(wellboreState.WellboreInfo.WellboreId.Value);
                    foreach (WellboreSurvey wellboreSurvey in wellboreSurveys)
                    {
                        if (wellboreSurvey.Errors != null)
                        {
                            var serviceProvider = wellboreSurvey.LogName?.Value ?? "Unknown";
                            var approvalSummary = qCErrorSummaryInfo.SurveyApprovalSummaryPerServiceProvider
                                .FirstOrDefault(s => s.ServiceProvider == serviceProvider);
                            if (approvalSummary == null)
                            {
                                approvalSummary = new SurveyApprovalSummaryInfo
                                {
                                    ServiceProvider = serviceProvider,
                                    TotalSurveys = 0,
                                    AutoApprovedSurveys = 0
                                };
                                qCErrorSummaryInfo.SurveyApprovalSummaryPerServiceProvider.Add(approvalSummary);
                            }
                            approvalSummary.TotalSurveys++;
                            if (wellboreSurvey.SurveyStatus == SurveyStatusEnum.AutoApproved)
                            {
                                approvalSummary.AutoApprovedSurveys++;
                            }
                            if (wellboreSurvey.OverrideToolCode == UserSelectedToolCode.Gyro)
                            {
                                approvalSummary.GyroSurveys++;
                            }
                            foreach (SurveyQCError surveyQCError in wellboreSurvey.Errors)
                            {
                                QCErrorInfo? qcErrorInfo = qCErrorSummaryInfo.ErrorSummary.FirstOrDefault(e => e.SurveyErrorEnum == surveyQCError.SurveyErrorEnum);
                                if (qcErrorInfo != null)
                                {
                                    qcErrorInfo.Count++;
                                }
                                if (!qCErrorSummaryInfo.ErrorSummaryPerServiceProvider.Any(e => e.Key.Equals(wellboreSurvey.LogName.Value)))
                                {
                                    qCErrorSummaryInfo.ErrorSummaryPerServiceProvider.Add(wellboreSurvey.LogName.Value, GetErrorList());
                                }
                                QCErrorInfo? serviceProviderQCErrorInfo = qCErrorSummaryInfo.ErrorSummaryPerServiceProvider[wellboreSurvey.LogName.Value].FirstOrDefault(e => e.SurveyErrorEnum == surveyQCError.SurveyErrorEnum);
                                if (serviceProviderQCErrorInfo != null)
                                {
                                    serviceProviderQCErrorInfo.Count++;
                                }
                            }
                        }

                        if (wellboreSurvey.MissingErrors != null)
                        {
                            foreach (DataMissingEnum dataMissingEnum in wellboreSurvey.MissingErrors)
                            {
                                DataMissingErrorInfo? dataMissingErrorInfo = qCErrorSummaryInfo.DataMissingErrors.FirstOrDefault(e => e.DataMissing == dataMissingEnum);
                                if (dataMissingErrorInfo != null)
                                {
                                    dataMissingErrorInfo.Count++;
                                }
                                if (!qCErrorSummaryInfo.DataMissingErrorsPerServiceProvider.Any(e => e.Key.Equals(wellboreSurvey.LogName.Value)))
                                {
                                    qCErrorSummaryInfo.DataMissingErrorsPerServiceProvider.Add(wellboreSurvey.LogName.Value, GetDataMissingErrorList());
                                }
                                DataMissingErrorInfo? serviceProviderQCErrorInfo = qCErrorSummaryInfo.DataMissingErrorsPerServiceProvider[wellboreSurvey.LogName.Value].FirstOrDefault(e => e.DataMissing == dataMissingEnum);
                                if (serviceProviderQCErrorInfo != null)
                                {
                                    serviceProviderQCErrorInfo.Count++;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "Failed to generate summary information");
            }
            return qCErrorSummaryInfo;
        }


        #endregion InterfaceImplementation

        #region SupportMethods

        private List<QCErrorInfo> GetErrorList()
        {
            List<QCErrorInfo> errors = new List<QCErrorInfo>();
            foreach (SurveyErrorEnum surveyErrorEnum in Enum.GetValues(typeof(SurveyErrorEnum)))
            {
                errors.Add(new QCErrorInfo()
                {
                    SurveyErrorEnum = surveyErrorEnum,
                    Count = 0
                });
            }
            return errors;
        }

        private List<DataMissingErrorInfo> GetDataMissingErrorList()
        {
            List<DataMissingErrorInfo> errors = new List<DataMissingErrorInfo>();
            foreach (DataMissingEnum dataMissingEnum in Enum.GetValues(typeof(DataMissingEnum)))
            {
                errors.Add(new DataMissingErrorInfo()
                {
                    DataMissing = dataMissingEnum,
                    Count = 0
                });
            }
            return errors;
        }

        private void ProcessSurveys()
        {
            Task.Run(() =>
            {
                _terminateProcessing = false;
                ProcessRequestPayload processRequestPayload = null;
                while (true)
                {
                    if (_surveyPayloads.Count > 0)
                    {
                        while (_surveyPayloads.TryDequeue(out processRequestPayload))
                        {
                            _hubContext.Clients.All.SendAsync("OnSurveyCount", GetSurveyQueueCount());
                            if (processRequestPayload != null)
                            {
                                Process(processRequestPayload);
                            }
                            if (_terminateProcessing)
                                break;
                        }
                    }
                    if (_terminateProcessing)
                        break;
                    Thread.Sleep(10);
                }
            });
        }

        private bool Process(ProcessRequestPayload processRequestPayload)
        {
            lock (_lock)
            {
                if (processRequestPayload.ClearOldResults)
                {
                    _surveyQCStateManager.RemoveWellboreState(processRequestPayload.WellboreInfo.WellboreId.Value);
                }
                _surveyQCStateManager.AddWellboreState(processRequestPayload.WellboreInfo);
                bool isBroadcast = false;
                ConvertToHalUnits(processRequestPayload);
                bool fileExists = IsIfr1FileExists(processRequestPayload.WellboreInfo.WellboreId.Value);
                // TODO - Swaroop - The following functionality is for exporting the survey to an Excel file
                //if (processRequestPayload.WellboreSurveys.Count > 0)
                //{
                //    List<WellboreSurvey> surveys = processRequestPayload.WellboreSurveys.Where(s => !s.LogName.Value.Equals("Halliburton")).ToList();
                //    var groupedSurveys = surveys.GroupBy(s => new
                //    {
                //        LogName = s.LogName.Value,
                //        WellboreId = processRequestPayload.WellboreInfo.WellboreId
                //    });
                //    string tempDirectory = Path.Combine(Path.GetTempPath(), "SurveyFiles");
                //    if (!Directory.Exists(tempDirectory))
                //    {
                //        Directory.CreateDirectory(tempDirectory);
                //    }
                //    foreach (var group in groupedSurveys)
                //    {
                //        string fileName = $"{group.Key.LogName}-{group.Key.WellboreId.Value}.csv";
                //        string filePath = Path.Combine(tempDirectory, fileName);
                //        using (var writer = new StreamWriter(filePath, append: false))
                //        using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
                //        {
                //            csv.WriteHeader<WellboreSurvey>();
                //            csv.NextRecord();
                //            csv.WriteRecords(group);
                //        }
                //    }
                //}
                ProcessConfiguration processConfiguration = _surveyQCStateManager.GetProcessConfiguration();
                foreach (WellboreSurvey wellboreSurvey in processRequestPayload.WellboreSurveys)
                {
                    Serilog.Log.Error($"Processing survey at depth {wellboreSurvey.MeasuredDepth?.Value} {wellboreSurvey.MeasuredDepth?.ValueUnit}");
                    if (!_surveyQCStateManager.IsWellboreSurveyExist(processRequestPayload.WellboreInfo.WellboreId.Value, wellboreSurvey))
                    {
                        try
                        {
                            if (string.IsNullOrEmpty(wellboreSurvey.TypeTrajStation.Value) || !wellboreSurvey.TypeTrajStation.Value.Equals("tie in point", StringComparison.OrdinalIgnoreCase))
                            {
                                string validErrorMessage = "";
                                if (IsWellboreSurveyValid(wellboreSurvey, ref validErrorMessage))
                                {
                                    string azimuthReference = "";
                                    if (processRequestPayload.WellboreInfo.ServiceCompanyInfos.ContainsKey(wellboreSurvey.LogName.Value))
                                    {
                                        azimuthReference = processRequestPayload.WellboreInfo.ServiceCompanyInfos[wellboreSurvey.LogName.Value].AzimuthReference.Value;
                                    }
                                    GravityInputs gravityInputs = GetGravityInputs(wellboreSurvey);
                                    MagneticInputs magneticInputs = GetMagneticInputs(wellboreSurvey);
                                    SurveySurfaceParameters surveySurfaceParameters = GetSurveySurfaceParameters(azimuthReference, wellboreSurvey);
                                    SurveySurfaceParameters calcSurveySurfaceParameters = GetCalculatedSurveySurfaceParameters(azimuthReference, wellboreSurvey);

                                    //double[] resolvedValues = _rawAxisResolverService.AutoRawFormat(wellboreSurvey.Inclination.Value.Value, wellboreSurvey.Azimuth.Value.Value, wellboreSurvey.GravityToolface.Value.Value, wellboreSurvey.MagTotalFieldCalc.Value.Value, wellboreSurvey.MagDipAngleCalc.Value.Value,
                                    //                    gravityInputs.Gy.Value, gravityInputs.Gx.Value, gravityInputs.Gz.Value, magneticInputs.By.Value, magneticInputs.Bx.Value, magneticInputs.Bz.Value);

                                    //if (resolvedValues.Length == 6)
                                    //{
                                    //    gravityInputs.Gx = resolvedValues[0];
                                    //    gravityInputs.Gy = resolvedValues[1];
                                    //    gravityInputs.Gz = resolvedValues[2];
                                    //    magneticInputs.Bx = resolvedValues[3];
                                    //    magneticInputs.By = resolvedValues[4];
                                    //    magneticInputs.Bz = resolvedValues[5];
                                    //}
                                    wellboreSurvey.SCIZ.Value = Math.Sin(wellboreSurvey.Inclination.Value.Value * SurveyConstants.DegreesToRadians) *
                                                                    Math.Sin(wellboreSurvey.Azimuth.Value.Value * SurveyConstants.DegreesToRadians);
                                    double? highSideToolface = _surveyCalcultor.CalculateHighSideToolface(gravityInputs, surveySurfaceParameters)?.Value;
                                    wellboreSurvey.CalculatedInclination.Value = _surveyCalcultor.CalculateInclination(gravityInputs, surveySurfaceParameters)?.Value;
                                    wellboreSurvey.CalculatedInclination.ValueUnit = "dega";
                                    CalculateAzimuthValues(magneticInputs, gravityInputs, surveySurfaceParameters, highSideToolface, wellboreSurvey.CalculatedInclination.Value.Value, wellboreSurvey);
                                    if (fileExists)
                                    {
                                        (List<IFR1DepthData>, Dictionary<string, string>) iFR1DepthData = ExcelReaderHelper.ReadSheetWithHeaders<IFR1DepthData>(GetFilePath(processRequestPayload.WellboreInfo.WellboreId.Value));
                                        IFR1DepthData? nearestDepthRecord = GetNearestDepthRecord(wellboreSurvey.MeasuredDepth.Value.Value, iFR1DepthData.Item1);
                                        if (nearestDepthRecord != null)
                                        {
                                            SurveySurfaceParameters ifr1calcSurveySurfaceParameters = GetIFR1SurveySurfaceParameters(azimuthReference, wellboreSurvey, nearestDepthRecord);
                                            CalculateAzimuthValues(magneticInputs, gravityInputs, ifr1calcSurveySurfaceParameters, highSideToolface, wellboreSurvey.CalculatedInclination.Value.Value, wellboreSurvey, true);
                                        }
                                    }

                                    wellboreSurvey.SurveyStatus = SurveyStatusEnum.Unknown;
                                    FACLimits facLimits = _surveyQCStateManager.GetFACLimits();
                                    if (processConfiguration.UsedMagneticReference.CheckThreshold || processConfiguration.UsedDipReference.CheckThreshold || processConfiguration.UsedDeclinationReference.CheckThreshold)
                                    {
                                        BGGMInput input = new BGGMInput
                                        {
                                            Latitude = wellboreSurvey.Latitude.Value,
                                            Longitude = wellboreSurvey.Longitude.Value,
                                            Depth = wellboreSurvey.TVD.Value * 0.0003048,
                                            Date = wellboreSurvey.DTimStn.Value.Value,
                                            CoefficientInput = "auto"
                                        };
                                        bggmResult = BGGMService.Calculate(input);
                                        if (!bggmResult.Success)
                                        {
                                            Serilog.Log.Warning($"BGGM calculation failed ({bggmResult.CoefficientFile}): {bggmResult.ErrorMessage}");
                                        }
                                    }

                                    QCInclination(wellboreSurvey, facLimits, processConfiguration.AutoRejectSurveys);

                                    QCAzimuth(wellboreSurvey, facLimits, processConfiguration.AutoRejectSurveys);

                                    QCGtotal(wellboreSurvey, surveySurfaceParameters, calcSurveySurfaceParameters, facLimits, processConfiguration.AutoRejectSurveys);

                                    QCBtotal(wellboreSurvey, surveySurfaceParameters, calcSurveySurfaceParameters, facLimits, processConfiguration.AutoRejectSurveys);

                                    QCDip(wellboreSurvey, surveySurfaceParameters, calcSurveySurfaceParameters, facLimits, processConfiguration.AutoRejectSurveys);

                                    QCGravityRange(wellboreSurvey, processConfiguration);

                                    QCMagneticRange(wellboreSurvey, processConfiguration);

                                    QCGravityReferenceRange(wellboreSurvey, processConfiguration, surveySurfaceParameters, calcSurveySurfaceParameters);

                                    QCMagneticReferenceRange(wellboreSurvey, processConfiguration, surveySurfaceParameters, calcSurveySurfaceParameters);

                                    // A failed BGGM call leaves every model output at zero, which would produce bogus deltas.
                                    if (bggmResult.Success)
                                    {
                                        if (processConfiguration.UsedMagneticReference.CheckThreshold)
                                        {
                                            QCBTotalBGGM(wellboreSurvey, processConfiguration, bggmResult);
                                        }
                                        if (processConfiguration.UsedDipReference.CheckThreshold)
                                        {
                                            QCDipBGGM(wellboreSurvey, processConfiguration, bggmResult);
                                        }
                                        if (processConfiguration.UsedDeclinationReference.CheckThreshold)
                                        {
                                            QCDeclinationBGGM(wellboreSurvey, processConfiguration, bggmResult);
                                        }
                                    }
                                }
                                else
                                {
                                    wellboreSurvey.ToolCode.Value = "";
                                    wellboreSurvey.Errors.Add(new SurveyQCError()
                                    {
                                        SurveyErrorEnum = SurveyErrorEnum.MandatoryValuesMissing,
                                        ErrorMessages = { validErrorMessage }
                                    });
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            wellboreSurvey.ToolCode.Value = "";
                            wellboreSurvey.Errors.Add(new SurveyQCError()
                            {
                                SurveyErrorEnum = SurveyErrorEnum.NA,
                                ErrorMessages = { $"Failed to process survey. {ex.Message}" }
                            });
                        }
                        if(wellboreSurvey.ToolCode.Value.Contains("MWD"))
                        {
                            wellboreSurvey.OverrideToolCode = UserSelectedToolCode.Mwd;
                        }
                        if (wellboreSurvey.Errors != null && wellboreSurvey.Errors.Count > 0)
                        {
                            bool isShortSurvey = wellboreSurvey.Errors.Any(error => error.SurveyErrorEnum == SurveyErrorEnum.MandatoryValuesMissing)
                                && IsShortSurvey(wellboreSurvey.MissingErrors);

                            if (isShortSurvey && !processConfiguration.RejectSurveysMissingRawGB)
                            {
                                // No QC check could run against this survey, so it is left unevaluated rather than marked as failed.
                                wellboreSurvey.SurveyStatus = SurveyStatusEnum.Unknown;
                            }
                            else
                            {
                                wellboreSurvey.SurveyStatus = processConfiguration.AutoRejectSurveys
                                    ? SurveyStatusEnum.AutoRejected
                                    : SurveyStatusEnum.Unknown;
                            }
                        }
                        else
                        {
                            wellboreSurvey.SurveyStatus = SurveyStatusEnum.AutoApproved;
                        }
                        _surveyQCStateManager.AddWellboreSurvey(processRequestPayload.WellboreInfo.WellboreId.Value, wellboreSurvey);
                        isBroadcast = true;
                    }

                    if (wellboreSurvey.Errors != null && wellboreSurvey.Errors.Count > 0)
                    {
                        foreach (SurveyQCError error in wellboreSurvey.Errors)
                        {
                            Serilog.Log.Error($"{error.SurveyErrorEnum}. {string.Join("; ", error.ErrorMessages)}");
                        }
                    }
                }

                if (isBroadcast)
                {
                    WellboreState wellboreState = _surveyQCStateManager.GetWellboreState(processRequestPayload.WellboreInfo.WellboreId.Value);
                    if (wellboreState != null && _hubContext != null)
                    {
                        _hubContext.Clients.All.SendAsync("OnWellboreProcessState", processRequestPayload.WellboreInfo.WellboreId.Value, wellboreState);
                        _hubContext.Clients.All.SendAsync("SystemSummaryInformation", processRequestPayload.WellboreInfo.WellboreId.Value, _surveyQCStateManager.GetSurveyStatusSummary());
                    }
                }

            }
            return true;
        }

        private bool IsWellboreSurveyValid(WellboreSurvey wellboreSurvey, ref string error)
        {
            if (wellboreSurvey != null)
            {
                if (!wellboreSurvey.GravAxialRaw.Value.HasValue || !wellboreSurvey.GravTran1Raw.Value.HasValue || !wellboreSurvey.GravTran2Raw.Value.HasValue ||
                        !wellboreSurvey.MagAxialRaw.Value.HasValue || !wellboreSurvey.MagTran1Raw.Value.HasValue || !wellboreSurvey.MagTran2Raw.Value.HasValue)
                {
                    error += "The gravity and magnetic values are missing";
                    wellboreSurvey.MissingErrors.Add(DataMissingEnum.RawSensorValues);
                }
                if (!wellboreSurvey.MeasuredDepth.Value.HasValue)
                {
                    error += "\nThe measured depth is missing";
                    wellboreSurvey.MissingErrors.Add(DataMissingEnum.MeasuredDepth);
                }
                if (!wellboreSurvey.TVD.Value.HasValue)
                {
                    error += "\nThe tvd is missing";
                    wellboreSurvey.MissingErrors.Add(DataMissingEnum.TVD);
                }
                if (!wellboreSurvey.Inclination.Value.HasValue)
                {
                    error += "\nThe inclination is missing";
                    wellboreSurvey.MissingErrors.Add(DataMissingEnum.Inclination);
                }
                if (!wellboreSurvey.Azimuth.Value.HasValue)
                {
                    error += "\nThe azimuth is missing";
                    wellboreSurvey.MissingErrors.Add(DataMissingEnum.Azimuth);
                }
                if (!wellboreSurvey.GravTotalFieldReference.Value.HasValue)
                {
                    error += "\nThe gravity total field reference is missing";
                    wellboreSurvey.MissingErrors.Add(DataMissingEnum.GravTotalFieldReference);
                }
                if (!wellboreSurvey.MagTotalFieldReference.Value.HasValue)
                {
                    error += "\nThe magnetic total field reference is missing";
                    wellboreSurvey.MissingErrors.Add(DataMissingEnum.MagTotalFieldReference);
                }
                if (!wellboreSurvey.MagDipAngleReference.Value.HasValue)
                {
                    error += "\nThe magnetic dip angle reference is missing";
                    wellboreSurvey.MissingErrors.Add(DataMissingEnum.MagDipAngleReference);
                }
                if (!wellboreSurvey.StnMagDeclUsed.Value.HasValue)
                {
                    error += "\nThe magnetic declination is missing";
                    wellboreSurvey.MissingErrors.Add(DataMissingEnum.Declination);
                }
                if (!wellboreSurvey.StnGridConUsed.Value.HasValue)
                {
                    error += "\nThe grid convergence is missing";
                    wellboreSurvey.MissingErrors.Add(DataMissingEnum.GridConvergence);
                }
                if (!wellboreSurvey.MagTotalFieldCalc.Value.HasValue)
                {
                    error += "\nThe magnetic total field calculated is missing";
                    wellboreSurvey.MissingErrors.Add(DataMissingEnum.MagneticTotalFieldCalc);
                }
                if (!wellboreSurvey.GravTotalFieldCalc.Value.HasValue)
                {
                    error += "\nThe gravity total field calculated is missing";
                    wellboreSurvey.MissingErrors.Add(DataMissingEnum.GravityTotalFieldCalc);
                }
                if (!wellboreSurvey.MagDipAngleCalc.Value.HasValue)
                {
                    error += "\nThe magnetic dip angle calculated is missing";
                    wellboreSurvey.MissingErrors.Add(DataMissingEnum.MagneticDipAngleCalc);
                }
                if (!wellboreSurvey.Latitude.Value.HasValue)
                {
                    error += "\nThe latitude is missing";
                    wellboreSurvey.MissingErrors.Add(DataMissingEnum.Latitude);
                }
                if (!wellboreSurvey.Longitude.Value.HasValue)
                {
                    error += "\nThe longitude is missing";
                    wellboreSurvey.MissingErrors.Add(DataMissingEnum.Longitude);
                }
            }
            else
            {
                error = "Wellbore survey is null";
            }

            return string.IsNullOrEmpty(error) ? true : false;
        }

        private void ConvertToHalUnits(ProcessRequestPayload processRequestPayload)
        {
            foreach (WellboreSurvey wellboreSurvey in processRequestPayload.WellboreSurveys)
            {
                wellboreSurvey.MeasuredDepth.Value = ConvertValue(wellboreSurvey.MeasuredDepth?.Value, wellboreSurvey.MeasuredDepth?.ValueUnit, "ft");
                wellboreSurvey.MeasuredDepth.ValueUnit = "ft";

                wellboreSurvey.TVD.Value = ConvertValue(wellboreSurvey.TVD?.Value, wellboreSurvey.TVD?.ValueUnit, "ft");
                wellboreSurvey.TVD.ValueUnit = "ft";

                wellboreSurvey.Inclination.Value = ConvertValue(wellboreSurvey.Inclination?.Value, wellboreSurvey.Inclination?.ValueUnit, "dega");
                wellboreSurvey.Inclination.ValueUnit = "dega";

                wellboreSurvey.Azimuth.Value = ConvertValue(wellboreSurvey.Azimuth?.Value, wellboreSurvey.Azimuth?.ValueUnit, "dega");
                wellboreSurvey.Azimuth.ValueUnit = "dega";

                wellboreSurvey.MagneticToolface.Value = ConvertValue(wellboreSurvey.MagneticToolface?.Value, wellboreSurvey.MagneticToolface?.ValueUnit, "dega");
                wellboreSurvey.MagneticToolface.ValueUnit = "dega";

                wellboreSurvey.GravityToolface.Value = ConvertValue(wellboreSurvey.GravityToolface?.Value, wellboreSurvey.GravityToolface?.ValueUnit, "dega");
                wellboreSurvey.GravityToolface.ValueUnit = "dega";

                wellboreSurvey.DispNS.Value = ConvertValue(wellboreSurvey.DispNS?.Value, wellboreSurvey.DispNS?.ValueUnit, "ft");
                wellboreSurvey.DispNS.ValueUnit = "ft";

                wellboreSurvey.DispEW.Value = ConvertValue(wellboreSurvey.DispEW?.Value, wellboreSurvey.DispEW?.ValueUnit, "ft");
                wellboreSurvey.DispEW.ValueUnit = "ft";

                wellboreSurvey.VerticalSection.Value = ConvertValue(wellboreSurvey.VerticalSection?.Value, wellboreSurvey.VerticalSection?.ValueUnit, "ft");
                wellboreSurvey.VerticalSection.ValueUnit = "ft";

                wellboreSurvey.GravTotalFieldReference.Value = ConvertValue(wellboreSurvey.GravTotalFieldReference?.Value, wellboreSurvey.GravTotalFieldReference?.ValueUnit, "g");
                wellboreSurvey.GravTotalFieldReference.ValueUnit = "g";

                wellboreSurvey.MagTotalFieldReference.Value = ConvertValue(wellboreSurvey.MagTotalFieldReference?.Value, wellboreSurvey.MagTotalFieldReference?.ValueUnit, "nT");
                wellboreSurvey.MagTotalFieldReference.ValueUnit = "nT";

                wellboreSurvey.MagDipAngleReference.Value = ConvertValue(wellboreSurvey.MagDipAngleReference?.Value, wellboreSurvey.MagDipAngleReference?.ValueUnit, "dega");
                wellboreSurvey.MagDipAngleReference.ValueUnit = "dega";

                wellboreSurvey.GravAxialRaw.Value = ConvertValue(wellboreSurvey.GravAxialRaw?.Value, wellboreSurvey.GravAxialRaw?.ValueUnit, "g");
                wellboreSurvey.GravAxialRaw.ValueUnit = "g";

                wellboreSurvey.GravTran1Raw.Value = ConvertValue(wellboreSurvey.GravTran1Raw?.Value, wellboreSurvey.GravTran1Raw?.ValueUnit, "g");
                wellboreSurvey.GravTran1Raw.ValueUnit = "g";

                wellboreSurvey.GravTran2Raw.Value = ConvertValue(wellboreSurvey.GravTran2Raw?.Value, wellboreSurvey.GravTran2Raw?.ValueUnit, "g");
                wellboreSurvey.GravTran2Raw.ValueUnit = "g";

                wellboreSurvey.MagAxialRaw.Value = ConvertValue(wellboreSurvey.MagAxialRaw?.Value, wellboreSurvey.MagAxialRaw?.ValueUnit, "nT");
                wellboreSurvey.MagAxialRaw.ValueUnit = "nT";

                wellboreSurvey.MagTran1Raw.Value = ConvertValue(wellboreSurvey.MagTran1Raw?.Value, wellboreSurvey.MagTran1Raw?.ValueUnit, "nT");
                wellboreSurvey.MagTran1Raw.ValueUnit = "nT";

                wellboreSurvey.MagTran2Raw.Value = ConvertValue(wellboreSurvey.MagTran2Raw?.Value, wellboreSurvey.MagTran2Raw?.ValueUnit, "nT");
                wellboreSurvey.MagTran2Raw.ValueUnit = "nT";

                wellboreSurvey.StnMagDeclUsed.Value = ConvertValue(wellboreSurvey.StnMagDeclUsed?.Value, wellboreSurvey.StnMagDeclUsed?.ValueUnit, "dega");
                wellboreSurvey.StnMagDeclUsed.ValueUnit = "dega";

                wellboreSurvey.StnGridConUsed.Value = ConvertValue(wellboreSurvey.StnGridConUsed?.Value, wellboreSurvey.StnGridConUsed?.ValueUnit, "dega");
                wellboreSurvey.StnGridConUsed.ValueUnit = "dega";

                wellboreSurvey.MagTotalFieldCalc.Value = ConvertValue(wellboreSurvey.MagTotalFieldCalc?.Value, wellboreSurvey.MagTotalFieldCalc?.ValueUnit, "nT");
                wellboreSurvey.MagTotalFieldCalc.ValueUnit = "nT";

                wellboreSurvey.MagDipAngleCalc.Value = ConvertValue(wellboreSurvey.MagDipAngleCalc?.Value, wellboreSurvey.MagDipAngleCalc?.ValueUnit, "dega");
                wellboreSurvey.MagDipAngleCalc.ValueUnit = "dega";

                wellboreSurvey.GravTotalFieldCalc.Value = ConvertValue(wellboreSurvey.GravTotalFieldCalc?.Value, wellboreSurvey.GravTotalFieldCalc?.ValueUnit, "g");
                wellboreSurvey.GravTotalFieldCalc.ValueUnit = "g";

                wellboreSurvey.LocalX.Value = ConvertValue(wellboreSurvey.LocalX?.Value, wellboreSurvey.LocalX?.ValueUnit, "ft");
                wellboreSurvey.LocalX.ValueUnit = "ft";

                wellboreSurvey.LocalY.Value = ConvertValue(wellboreSurvey.LocalY?.Value, wellboreSurvey.LocalY?.ValueUnit, "ft");
                wellboreSurvey.LocalY.ValueUnit = "ft";
            }
        }

        private void QCDip(WellboreSurvey wellboreSurvey, SurveySurfaceParameters surveySurfaceParameters, SurveySurfaceParameters calcSurveySurfaceParameters, FACLimits facLimits, bool isAutoRejectSurveys)
        {
            if (surveySurfaceParameters.MagneticDip.HasValue && calcSurveySurfaceParameters.MagneticDip.HasValue)
            {
                float delta = (float)Math.Abs(surveySurfaceParameters.MagneticDip.Value - calcSurveySurfaceParameters.MagneticDip.Value);
                wellboreSurvey.DeltaMagDipAngle.Value = delta;
                wellboreSurvey.DeltaMagDipAngle.ValueUnit = "dega";
                if (facLimits.DipQCLimits.CheckThreshold && delta > facLimits.DipQCLimits.Threshold)
                {
                    wellboreSurvey.Errors.Add(new SurveyQCError()
                    {
                        SurveyErrorEnum = SurveyErrorEnum.DipFailure,
                        ErrorMessages = { $"The dip reference is {surveySurfaceParameters.MagneticDip.Value} dega and measured dip is {calcSurveySurfaceParameters.MagneticDip.Value} dega, the delta is {delta} dega where as the limit was {facLimits.DipQCLimits.Threshold} dega" }
                    });
                }
            }
        }

        private void QCBtotal(WellboreSurvey wellboreSurvey, SurveySurfaceParameters surveySurfaceParameters, SurveySurfaceParameters calcSurveySurfaceParameters, FACLimits facLimits, bool isAutoRejectSurveys)
        {
            float? delta = null;
            double btotal = double.MinValue;
            if (wellboreSurvey.ToolCode.Value.Equals("MWD") && surveySurfaceParameters.MagneticFieldStrength.HasValue && calcSurveySurfaceParameters.MagneticFieldStrength.HasValue)
            {
                btotal = calcSurveySurfaceParameters.MagneticFieldStrength.Value;
                delta = (float)Math.Abs(surveySurfaceParameters.MagneticFieldStrength.Value - calcSurveySurfaceParameters.MagneticFieldStrength.Value);
            }
            else if (wellboreSurvey.ToolCode.Value.Equals("MWD+AX") && surveySurfaceParameters.MagneticFieldStrength.HasValue && wellboreSurvey.BtotalCalc.Value.HasValue)
            {
                btotal = wellboreSurvey.BtotalCalc.Value.Value;
                delta = (float)Math.Abs(surveySurfaceParameters.MagneticFieldStrength.Value - wellboreSurvey.BtotalCalc.Value.Value);
            }
            if (delta.HasValue)
            {
                wellboreSurvey.DeltaMagTotalField.Value = delta;
                wellboreSurvey.DeltaMagTotalField.ValueUnit = "nT";
                if (facLimits.BTotalQCLimits.CheckThreshold && delta > facLimits.BTotalQCLimits.Threshold)
                {
                    wellboreSurvey.Errors.Add(new SurveyQCError()
                    {
                        SurveyErrorEnum = SurveyErrorEnum.BtotalFailure,
                        ErrorMessages = { $"The Btotal reference is {surveySurfaceParameters.MagneticFieldStrength.Value} nT and measured Btotal is {btotal} nT, the delta is {delta} nT where as the limit was {facLimits.BTotalQCLimits.Threshold} nT" }
                    });
                }
            }
        }

        private void QCGtotal(WellboreSurvey wellboreSurvey, SurveySurfaceParameters surveySurfaceParameters, SurveySurfaceParameters calcSurveySurfaceParameters, FACLimits facLimits, bool isAutoRejectSurveys)
        {
            if (surveySurfaceParameters.GravityFieldStrength.HasValue && calcSurveySurfaceParameters.GravityFieldStrength.HasValue)
            {
                float delta = (float)Math.Abs(surveySurfaceParameters.GravityFieldStrength.Value - calcSurveySurfaceParameters.GravityFieldStrength.Value);
                wellboreSurvey.DeltaGravTotalField.Value = delta;
                wellboreSurvey.DeltaGravTotalField.ValueUnit = "g";
                if (facLimits.GTotalQCLimits.CheckThreshold && delta > facLimits.GTotalQCLimits.Threshold)
                {
                    wellboreSurvey.Errors.Add(new SurveyQCError()
                    {
                        SurveyErrorEnum = SurveyErrorEnum.GtotalFailure,
                        ErrorMessages = { $"The Gtotal reference is {surveySurfaceParameters.GravityFieldStrength.Value} g and measured Gtotal is {calcSurveySurfaceParameters.GravityFieldStrength.Value} g, the delta is {delta} g where the limit was {facLimits.GTotalQCLimits.Threshold} g" }
                    });
                }
            }
        }

        private void QCAzimuth(WellboreSurvey wellboreSurvey, FACLimits facLimits, bool isAutoRejectSurveys)
        {
            if (wellboreSurvey.CalculatedAzimuth.Value.HasValue && wellboreSurvey.Azimuth.Value.HasValue)
            {
                float delta = (float)Math.Abs(wellboreSurvey.CalculatedAzimuth.Value.Value - wellboreSurvey.Azimuth.Value.Value);
                wellboreSurvey.DeltaAzimuth.Value = delta;
                wellboreSurvey.DeltaAzimuth.ValueUnit = "dega";
                if (facLimits.AzimuthQCLimits.CheckThreshold && delta > facLimits.AzimuthQCLimits.Threshold)
                {
                    wellboreSurvey.Errors.Add(new SurveyQCError()
                    {
                        SurveyErrorEnum = SurveyErrorEnum.AzimuthQCFailure,
                        ErrorMessages = { $"The azimuth is {wellboreSurvey.Azimuth.Value.Value} {wellboreSurvey.Azimuth.ValueUnit} and calculated azimuth is {wellboreSurvey.CalculatedAzimuth.Value.Value} {wellboreSurvey.CalculatedAzimuth.ValueUnit}, the delta is {delta} {facLimits.AzimuthQCLimits.Unit} where the limit was {facLimits.AzimuthQCLimits.Threshold} {facLimits.AzimuthQCLimits.Unit}" }
                    });
                }
            }
        }

        private void QCInclination(WellboreSurvey wellboreSurvey, FACLimits facLimits, bool isAutoRejectSurveys)
        {
            if (wellboreSurvey.CalculatedInclination.Value.HasValue && wellboreSurvey.Inclination.Value.HasValue)
            {
                float delta = (float)Math.Abs(wellboreSurvey.CalculatedInclination.Value.Value - wellboreSurvey.Inclination.Value.Value);
                wellboreSurvey.DeltaInclination.Value = delta;
                wellboreSurvey.DeltaInclination.ValueUnit = "dega";
                if (facLimits.InclinationQCLimits.CheckThreshold && delta > facLimits.InclinationQCLimits.Threshold)
                {
                    wellboreSurvey.Errors.Add(new SurveyQCError()
                    {
                        SurveyErrorEnum = SurveyErrorEnum.InclinationQCFailure,
                        ErrorMessages = { $"The inclination is {wellboreSurvey.Inclination.Value.Value} {wellboreSurvey.Inclination.ValueUnit} and calcualted inclination is {wellboreSurvey.CalculatedInclination.Value.Value} {wellboreSurvey.CalculatedInclination.ValueUnit}, the delta is {delta} {facLimits.InclinationQCLimits.Unit} where the limit was {facLimits.InclinationQCLimits.Threshold} {facLimits.InclinationQCLimits.Unit}" }
                    });
                }
            }
        }

        private void CalculateAzimuthValues(MagneticInputs magneticInputs,
                                            GravityInputs gravityInputs,
                                            SurveySurfaceParameters surveySurfaceParameters,
                                            double? highSideToolface,
                                            double? inclinationValue,
                                            WellboreSurvey wellboreSurvey, bool isIfr1 = false)
        {
            //ToDo: Handle AzimuthSeed calculations

            if (isIfr1)
            {
                wellboreSurvey.IFR1LongCollarAzimuth.Value = _surveyCalcultor.CalculateRawAzimuth(magneticInputs, gravityInputs, surveySurfaceParameters, inclinationValue.Value, highSideToolface)?.Value;
                wellboreSurvey.IFR1LongCollarAzimuth.ValueUnit = "dega";
            }
            else
            {
                wellboreSurvey.LongCollarAzimuth.Value = _surveyCalcultor.CalculateRawAzimuth(magneticInputs, gravityInputs, surveySurfaceParameters, inclinationValue.Value, highSideToolface)?.Value;
                wellboreSurvey.LongCollarAzimuth.ValueUnit = "dega";
            }

            SurveyValue azimuthSeedForShortCollar = _surveyCalcultor.CalculateAzimuthSeedForShortCollar(magneticInputs, surveySurfaceParameters,
                                                                                                                                surveySurfaceParameters.AzimuthSeed - surveySurfaceParameters.AzimuthTotalCorrection,
                                                                                                                                inclinationValue.Value, highSideToolface.Value);
            ShortCollarInput ScIn = new ShortCollarInput(magneticInputs.Bx.Value,
                                                            magneticInputs.By.Value,
                                                            inclinationValue.Value,
                                                            highSideToolface.Value,
                                                            surveySurfaceParameters.MagneticFieldStrength,
                                                            surveySurfaceParameters.MagneticDip,
                                                            azimuthSeedForShortCollar.Value,
                                                            surveySurfaceParameters.AzimuthTotalCorrection);

            ArcSinOutput arcSin = _surveyCalcultor.CalculateArcSin(ScIn);
            TriacOutput triac = _surveyCalcultor.CalculateTriac(ScIn);
            SurveyDisplayStatus displayStatus = _surveyCalcultor.CalculateDisplayStatus(arcSin.DisplayStatus, triac.DisplayStatus);
            string ambiguityStatus = _surveyCalcultor.CalculateAmbiguityStatus(displayStatus);
            if (isIfr1)
            {
                wellboreSurvey.IFR1SurveyAmbStat.Value = ambiguityStatus;
                wellboreSurvey.IFR1SurvDisplayStat.Value = Convert.ToUInt16(displayStatus);

                wellboreSurvey.IFR1ArcSinMethAz1.Value = arcSin.Azimuth1.Value;
                wellboreSurvey.IFR1ArcSinMethAz1.ValueUnit = "dega";
                wellboreSurvey.IFR1ArcSinMethAz2.Value = arcSin.Azimuth2.Value;
                wellboreSurvey.IFR1ArcSinMethAz2.ValueUnit = "dega";
            }
            else
            {
                wellboreSurvey.SurveyAmbStat.Value = ambiguityStatus;
                wellboreSurvey.SurvDisplayStat.Value = Convert.ToUInt16(displayStatus);

                wellboreSurvey.ArcSinMethAz1.Value = arcSin.Azimuth1.Value;
                wellboreSurvey.ArcSinMethAz1.ValueUnit = "dega";
                wellboreSurvey.ArcSinMethAz2.Value = arcSin.Azimuth2.Value;
                wellboreSurvey.ArcSinMethAz2.ValueUnit = "dega";
            }
            if (triac.Solution[0].Azimuth.Value.HasValue)
            {
                if (isIfr1)
                {
                    wellboreSurvey.TriacMethAz1.Value = triac.Solution[0].Azimuth.Value;
                    wellboreSurvey.TriacMethAz1.ValueUnit = "dega";
                    wellboreSurvey.TriacErrMeas1.Value = (float)triac.Solution[0].ErrorMeasure;
                }
                else
                {
                    wellboreSurvey.IFR1TriacMethAz1.Value = triac.Solution[0].Azimuth.Value;
                    wellboreSurvey.IFR1TriacMethAz1.ValueUnit = "dega";
                    wellboreSurvey.IFR1TriacErrMeas1.Value = (float)triac.Solution[0].ErrorMeasure;
                }
            }
            if (triac.Solution[1].Azimuth.Value.HasValue)
            {
                if (isIfr1)
                {
                    wellboreSurvey.IFR1TriacMethAz2.Value = triac.Solution[1].Azimuth.Value;
                    wellboreSurvey.IFR1TriacMethAz2.ValueUnit = "dega";
                    wellboreSurvey.IFR1TriacErrMeas2.Value = (float)triac.Solution[1].ErrorMeasure;
                }
                else
                {
                    wellboreSurvey.TriacMethAz2.Value = triac.Solution[1].Azimuth.Value;
                    wellboreSurvey.TriacMethAz2.ValueUnit = "dega";
                    wellboreSurvey.TriacErrMeas2.Value = (float)triac.Solution[1].ErrorMeasure;
                }
            }
            if (triac.Solution[2].Azimuth.Value.HasValue)
            {
                if (isIfr1)
                {
                    wellboreSurvey.IFR1TriacMethAz3.Value = triac.Solution[2].Azimuth.Value;
                    wellboreSurvey.IFR1TriacMethAz3.ValueUnit = "dega";
                    wellboreSurvey.IFR1TriacErrMeas3.Value = (float)triac.Solution[2].ErrorMeasure;
                }
                else
                {
                    wellboreSurvey.TriacMethAz3.Value = triac.Solution[2].Azimuth.Value;
                    wellboreSurvey.TriacMethAz3.ValueUnit = "dega";
                    wellboreSurvey.TriacErrMeas3.Value = (float)triac.Solution[2].ErrorMeasure;
                }
            }

            if (arcSin.Azimuth1.Value.HasValue)
            {
                if (isIfr1)
                {
                    wellboreSurvey.IFR1AzimuthAmb1.Value = arcSin.Azimuth1.Value;
                    wellboreSurvey.IFR1AzimuthAmb1.ValueUnit = "dega";
                }
                else
                {
                    wellboreSurvey.AzimuthAmb1.Value = arcSin.Azimuth1.Value;
                    wellboreSurvey.AzimuthAmb1.ValueUnit = "dega";
                }
            }
            else if (triac.Ambiguous1.Azimuth.Value.HasValue)
            {
                if (isIfr1)
                {
                    wellboreSurvey.IFR1AzimuthAmb1.Value = triac.Ambiguous1.Azimuth.Value;
                    wellboreSurvey.IFR1AzimuthAmb1.ValueUnit = "dega";
                    wellboreSurvey.IFR1ErrMeasAmb1.Value = (float)triac.Ambiguous1.ErrorMeasure;
                }
                else
                {
                    wellboreSurvey.AzimuthAmb1.Value = triac.Ambiguous1.Azimuth.Value;
                    wellboreSurvey.AzimuthAmb1.ValueUnit = "dega";
                    wellboreSurvey.ErrMeasAmb1.Value = (float)triac.Ambiguous1.ErrorMeasure;
                }
            }

            if (arcSin.Azimuth2.Value.HasValue)
            {
                if (isIfr1)
                {
                    wellboreSurvey.IFR1AzimuthAmb2.Value = arcSin.Azimuth2.Value;
                    wellboreSurvey.IFR1AzimuthAmb2.ValueUnit = "dega";
                }
                else
                {
                    wellboreSurvey.AzimuthAmb2.Value = arcSin.Azimuth2.Value;
                    wellboreSurvey.AzimuthAmb2.ValueUnit = "dega";
                }

            }
            else if (triac.Ambiguous2.Azimuth.Value.HasValue)
            {
                if (isIfr1)
                {
                    wellboreSurvey.IFR1AzimuthAmb2.Value = triac.Ambiguous2.Azimuth.Value;
                    wellboreSurvey.IFR1AzimuthAmb2.ValueUnit = "dega";
                    wellboreSurvey.IFR1ErrMeasAmb2.Value = (float)triac.Ambiguous2.ErrorMeasure;
                }
                else
                {
                    wellboreSurvey.AzimuthAmb2.Value = triac.Ambiguous2.Azimuth.Value;
                    wellboreSurvey.AzimuthAmb2.ValueUnit = "dega";
                    wellboreSurvey.ErrMeasAmb2.Value = (float)triac.Ambiguous2.ErrorMeasure;
                }

            }

            double? primaryAzimuth = null;
            double? secondaryAzimuth = null;

            UserSelectedPrimaryAndSecondary(wellboreSurvey, ref primaryAzimuth, ref secondaryAzimuth, isIfr1);
            if (primaryAzimuth != null && primaryAzimuth.HasValue)
            {
                if (isIfr1)
                {
                    wellboreSurvey.IFR1ShortCollarAzimuth.Value = Convert.ToSingle(primaryAzimuth.Value);
                    wellboreSurvey.IFR1ShortCollarAzimuth.ValueUnit = "dega";
                }
                else
                {
                    wellboreSurvey.ShortCollarAzimuth.Value = Convert.ToSingle(primaryAzimuth.Value);
                    wellboreSurvey.ShortCollarAzimuth.ValueUnit = "dega";
                }
            }

            double longCollarDelta = double.MaxValue;
            if (wellboreSurvey.LongCollarAzimuth.Value.HasValue && wellboreSurvey.Azimuth.Value.HasValue)
            {
                longCollarDelta = Math.Abs(wellboreSurvey.LongCollarAzimuth.Value.Value - wellboreSurvey.Azimuth.Value.Value);
            }

            double shortCollarDelta = double.MaxValue;
            if (wellboreSurvey.ShortCollarAzimuth.Value.HasValue && wellboreSurvey.Azimuth.Value.HasValue)
            {
                shortCollarDelta = Math.Abs(wellboreSurvey.ShortCollarAzimuth.Value.Value - wellboreSurvey.Azimuth.Value.Value);
            }

            if (wellboreSurvey.AzimuthAmb1.Value.HasValue)
            {
                if (isIfr1)
                {
                    wellboreSurvey.IFR1BzCalc.Value = _surveyCalcultor.CalculateBzCalc(wellboreSurvey.AzimuthAmb1.Value - surveySurfaceParameters.AzimuthTotalCorrection, wellboreSurvey.Inclination.Value, surveySurfaceParameters.MagneticFieldStrength, surveySurfaceParameters.MagneticDip)?.Value;
                    if (wellboreSurvey.IFR1BzCalc.Value.HasValue)
                    {
                        wellboreSurvey.IFR1BtotalCalc.Value = _surveyCalcultor.CalculateBtotalCalc(magneticInputs.Bx, magneticInputs.By, wellboreSurvey.BzCalc.Value, surveySurfaceParameters.BtotalCalculatedLowLimit, surveySurfaceParameters.BtotalCalculatedHighLimit)?.Value;
                        wellboreSurvey.IFR1BtotalCalc.ValueUnit = "nT";
                        wellboreSurvey.IFR1DipCalculated.Value = _surveyCalcultor.CalculateDipCalc(magneticInputs.Bx, magneticInputs.By, wellboreSurvey.BzCalc.Value, highSideToolface.Value, inclinationValue.Value, surveySurfaceParameters.DipCalculatedLowLimit, surveySurfaceParameters.DipCalculatedHighLimit)?.Value;
                        wellboreSurvey.IFR1DipCalculated.ValueUnit = "dega";
                        wellboreSurvey.IFR1dBz.Value = Math.Abs(magneticInputs.Bz.Value - wellboreSurvey.BzCalc.Value.Value);
                        wellboreSurvey.IFR1dBz.ValueUnit = "nT";
                    }
                }
                else
                {
                    wellboreSurvey.BzCalc.Value = _surveyCalcultor.CalculateBzCalc(wellboreSurvey.AzimuthAmb1.Value - surveySurfaceParameters.AzimuthTotalCorrection, wellboreSurvey.Inclination.Value, surveySurfaceParameters.MagneticFieldStrength, surveySurfaceParameters.MagneticDip)?.Value;
                    if (wellboreSurvey.BzCalc.Value.HasValue)
                    {
                        wellboreSurvey.BtotalCalc.Value = _surveyCalcultor.CalculateBtotalCalc(magneticInputs.Bx, magneticInputs.By, wellboreSurvey.BzCalc.Value, surveySurfaceParameters.BtotalCalculatedLowLimit, surveySurfaceParameters.BtotalCalculatedHighLimit)?.Value;
                        wellboreSurvey.BtotalCalc.ValueUnit = "nT";
                        wellboreSurvey.DipCalculated.Value = _surveyCalcultor.CalculateDipCalc(magneticInputs.Bx, magneticInputs.By, wellboreSurvey.BzCalc.Value, highSideToolface.Value, inclinationValue.Value, surveySurfaceParameters.DipCalculatedLowLimit, surveySurfaceParameters.DipCalculatedHighLimit)?.Value;
                        wellboreSurvey.DipCalculated.ValueUnit = "dega";
                        wellboreSurvey.dBz.Value = Math.Abs(magneticInputs.Bz.Value - wellboreSurvey.BzCalc.Value.Value);
                        wellboreSurvey.dBz.ValueUnit = "nT";
                    }
                }
            }

            //if (wellboreSurvey.SurveyType.Value == "Short Collar")
            if (shortCollarDelta < longCollarDelta)
            {
                if (wellboreSurvey.ShortCollarAzimuth != null && wellboreSurvey.ShortCollarAzimuth.Value.HasValue)
                {
                    if (isIfr1)
                    {
                        wellboreSurvey.IFR1CalculatedAzimuth.Value = wellboreSurvey.ShortCollarAzimuth.Value;
                        wellboreSurvey.IFR1CalculatedAzimuth.ValueUnit = wellboreSurvey.ShortCollarAzimuth.ValueUnit;
                        wellboreSurvey.IFR1SurveyType.Value = "Short Collar";
                        wellboreSurvey.IFR1ToolCode.Value = "MWD+AX";
                    }
                    else
                    {
                        wellboreSurvey.CalculatedAzimuth.Value = wellboreSurvey.ShortCollarAzimuth.Value;
                        wellboreSurvey.CalculatedAzimuth.ValueUnit = wellboreSurvey.ShortCollarAzimuth.ValueUnit;
                        wellboreSurvey.SurveyType.Value = "Short Collar";
                        wellboreSurvey.ToolCode.Value = "MWD+AX";
                    }

                }
            }
            else
            {
                if (wellboreSurvey.LongCollarAzimuth.Value.HasValue)
                {
                    if (isIfr1)
                    {
                        wellboreSurvey.IFR1CalculatedAzimuth.Value = wellboreSurvey.LongCollarAzimuth.Value;
                        wellboreSurvey.IFR1CalculatedAzimuth.ValueUnit = wellboreSurvey.LongCollarAzimuth.ValueUnit;
                        wellboreSurvey.IFR1SurveyType.Value = "Long Collar";
                        wellboreSurvey.IFR1ToolCode.Value = "MWD";
                    }
                    else
                    {
                        wellboreSurvey.CalculatedAzimuth.Value = wellboreSurvey.LongCollarAzimuth.Value;
                        wellboreSurvey.CalculatedAzimuth.ValueUnit = wellboreSurvey.LongCollarAzimuth.ValueUnit;
                        wellboreSurvey.SurveyType.Value = "Long Collar";
                        wellboreSurvey.ToolCode.Value = "MWD";
                    }
                }
            }
        }


        private void UserSelectedPrimaryAndSecondary(WellboreSurvey wellboreSurvey, ref double? userAzimuthPrimary, ref double? userAzimuthSecondary, bool isIfr1)
        {
            if (isIfr1)
            {
                if (wellboreSurvey.IFR1SurveyAmbStat.Value == "First" || wellboreSurvey.IFR1SurveyAmbStat.Value == "None")
                {
                    if (wellboreSurvey.IFR1AzimuthAmb1.Value.HasValue)
                        userAzimuthPrimary = wellboreSurvey.IFR1AzimuthAmb1.Value;
                    if (wellboreSurvey.IFR1AzimuthAmb2.Value.HasValue)
                        userAzimuthSecondary = wellboreSurvey.IFR1AzimuthAmb2.Value;
                }
                else if (wellboreSurvey.IFR1SurveyAmbStat.Value == "Second")
                {
                    if (wellboreSurvey.IFR1AzimuthAmb2.Value.HasValue)
                        userAzimuthPrimary = wellboreSurvey.IFR1AzimuthAmb2.Value;
                    if (wellboreSurvey.IFR1AzimuthAmb1.Value.HasValue)
                        userAzimuthSecondary = wellboreSurvey.IFR1AzimuthAmb1.Value;
                }
                else
                {
                    if (wellboreSurvey.IFR1AzimuthAmb1.Value.HasValue)
                        userAzimuthPrimary = wellboreSurvey.IFR1AzimuthAmb1.Value;
                    if (wellboreSurvey.IFR1AzimuthAmb2.Value.HasValue)
                        userAzimuthSecondary = wellboreSurvey.IFR1AzimuthAmb2.Value;
                }
            }
            else
            {
                if (wellboreSurvey.SurveyAmbStat.Value == "First" || wellboreSurvey.SurveyAmbStat.Value == "None")
                {
                    if (wellboreSurvey.AzimuthAmb1.Value.HasValue)
                        userAzimuthPrimary = wellboreSurvey.AzimuthAmb1.Value;
                    if (wellboreSurvey.AzimuthAmb2.Value.HasValue)
                        userAzimuthSecondary = wellboreSurvey.AzimuthAmb2.Value;
                }
                else if (wellboreSurvey.SurveyAmbStat.Value == "Second")
                {
                    if (wellboreSurvey.AzimuthAmb2.Value.HasValue)
                        userAzimuthPrimary = wellboreSurvey.AzimuthAmb2.Value;
                    if (wellboreSurvey.AzimuthAmb1.Value.HasValue)
                        userAzimuthSecondary = wellboreSurvey.AzimuthAmb1.Value;
                }
                else
                {
                    if (wellboreSurvey.AzimuthAmb1.Value.HasValue)
                        userAzimuthPrimary = wellboreSurvey.AzimuthAmb1.Value;
                    if (wellboreSurvey.AzimuthAmb2.Value.HasValue)
                        userAzimuthSecondary = wellboreSurvey.AzimuthAmb2.Value;
                }
            }
        }

        private SurveySurfaceParameters GetSurveySurfaceParameters(string azimuthReference, WellboreSurvey wellboreSurvey)
        {
            SurveySurfaceParameters surveySurfaceParameters = new SurveySurfaceParameters()
            {
                GravityFieldStrength = wellboreSurvey.GravTotalFieldReference?.Value,
                MagneticFieldStrength = wellboreSurvey.MagTotalFieldReference?.Value,
                MagneticDip = wellboreSurvey?.MagDipAngleReference?.Value
            };
            //ToDo: Review the possible values with Aramco team.
            if (azimuthReference.Equals("gridnorth", StringComparison.OrdinalIgnoreCase) ||
                    azimuthReference.Equals("grid north", StringComparison.OrdinalIgnoreCase))
            {
                surveySurfaceParameters.AzimuthTotalCorrection = wellboreSurvey.StnMagDeclUsed?.Value - wellboreSurvey.StnGridConUsed?.Value;
            }
            else
            {
                surveySurfaceParameters.AzimuthTotalCorrection = wellboreSurvey.StnMagDeclUsed?.Value;
            }
            return surveySurfaceParameters;
        }

        private SurveySurfaceParameters GetCalculatedSurveySurfaceParameters(string azimuthReference, WellboreSurvey wellboreSurvey)
        {
            SurveySurfaceParameters surveySurfaceParameters = new SurveySurfaceParameters()
            {
                GravityFieldStrength = wellboreSurvey.GravTotalFieldCalc?.Value,
                MagneticFieldStrength = wellboreSurvey.MagTotalFieldCalc?.Value,
                MagneticDip = wellboreSurvey?.MagDipAngleCalc?.Value,
            };
            //ToDo: Review the possible values with Aramco team.
            if (azimuthReference.Equals("gridnorth", StringComparison.OrdinalIgnoreCase) ||
                    azimuthReference.Equals("grid north", StringComparison.OrdinalIgnoreCase))
            {
                surveySurfaceParameters.AzimuthTotalCorrection = wellboreSurvey.StnMagDeclUsed?.Value - wellboreSurvey.StnGridConUsed?.Value;
            }
            else
            {
                surveySurfaceParameters.AzimuthTotalCorrection = wellboreSurvey.StnMagDeclUsed?.Value;
            }
            return surveySurfaceParameters;
        }

        private SurveySurfaceParameters GetIFR1SurveySurfaceParameters(string azimuthReference, WellboreSurvey wellboreSurvey, IFR1DepthData iFR1DepthData)
        {
            SurveySurfaceParameters surveySurfaceParameters = new SurveySurfaceParameters()
            {
                GravityFieldStrength = wellboreSurvey.GravTotalFieldCalc?.Value,
                MagneticFieldStrength = iFR1DepthData?.Btotal, //bTotal
                MagneticDip = iFR1DepthData?.Dip, //dip next dec - grid convergence
            };
            //ToDo: Review the possible values with Aramco team.
            if (azimuthReference.Equals("gridnorth", StringComparison.OrdinalIgnoreCase) ||
                    azimuthReference.Equals("grid north", StringComparison.OrdinalIgnoreCase))
            {
                surveySurfaceParameters.AzimuthTotalCorrection = iFR1DepthData?.Dec - iFR1DepthData?.GridConvergence;
            }
            else
            {
                surveySurfaceParameters.AzimuthTotalCorrection = iFR1DepthData?.Dec;
            }
            return surveySurfaceParameters;
        }

        private GravityInputs GetGravityInputs(WellboreSurvey wellboreSurvey)
        {
            return new GravityInputs()
            {
                Gx = wellboreSurvey.GravTran1Raw?.Value,
                Gy = wellboreSurvey.GravTran2Raw?.Value,
                Gz = wellboreSurvey.GravAxialRaw?.Value,
            };
        }

        private MagneticInputs GetMagneticInputs(WellboreSurvey wellboreSurvey)
        {
            return new MagneticInputs()
            {
                Bx = wellboreSurvey.MagTran1Raw?.Value,
                By = wellboreSurvey.MagTran2Raw?.Value,
                Bz = wellboreSurvey.MagAxialRaw?.Value,
            };
        }

        private double? ConvertValue(double? value, string? sourceUnit, string targetUnit)
        {
            if (value.HasValue && !string.IsNullOrEmpty(sourceUnit) && !string.IsNullOrEmpty(targetUnit))
            {
                sourceUnit = ConvertUomToHalUom(sourceUnit);
                if (!sourceUnit.Equals(targetUnit, StringComparison.OrdinalIgnoreCase) && value.HasValue)
                {
                    string errormessage = "";
                    object? convertedValue = _unitManager.UomConvert(new UomConvertRequest()
                    {
                        From = sourceUnit,
                        To = targetUnit,
                        Value = value.Value,
                        IsShortUnit = true
                    }, out errormessage);
                    if (convertedValue != null)
                    {
                        return (double?)convertedValue;
                    }
                }
            }
            return value;
        }

        private string ConvertUomToHalUom(string uom)
        {
            if (!string.IsNullOrEmpty(uom))
            {
                if (uom.Equals("ft/s2", StringComparison.OrdinalIgnoreCase) ||
                    uom.Equals("fts2", StringComparison.OrdinalIgnoreCase))
                {
                    return "fps2";
                }
                else if (uom.Equals("m/s2", StringComparison.OrdinalIgnoreCase) ||
                            uom.Equals("ms2", StringComparison.OrdinalIgnoreCase))
                {
                    return "mps2";
                }
                else if (uom.Equals("dega", StringComparison.OrdinalIgnoreCase))
                {
                    return "deg";
                }
                else if (uom.Equals("dega/100ft", StringComparison.OrdinalIgnoreCase) ||
                            uom.Equals("dega100ft", StringComparison.OrdinalIgnoreCase))
                {
                    return "°/100'";
                }
                else if (uom.Equals("dega/ft", StringComparison.OrdinalIgnoreCase) ||
                            uom.Equals("degaft", StringComparison.OrdinalIgnoreCase))
                {
                    return "°/ft";
                }
                else if (uom.Equals("dega/m", StringComparison.OrdinalIgnoreCase) ||
                            uom.Equals("degam", StringComparison.OrdinalIgnoreCase))
                {
                    return "°/m";
                }
            }
            return uom;
        }

        private void QCGravityRange(WellboreSurvey wellboreSurvey, ProcessConfiguration processConfiguration)
        {
            if (wellboreSurvey.GravAxialRaw.Value.HasValue && wellboreSurvey.GravTran1Raw.Value.HasValue && wellboreSurvey.GravTran2Raw.Value.HasValue)
            {
                List<string> errorMessages = new List<string>();
                if (processConfiguration.CheckGravityRange.CheckRangeLimits)
                {
                    double? convertValue = wellboreSurvey.GravAxialRaw.Value.Value;
                    if (!IsWithinRange(convertValue.Value, processConfiguration.CheckGravityRange.LowLimit, processConfiguration.CheckGravityRange.HighLimit))
                    {
                        errorMessages.Add($"GravAxialRaw is out of range {convertValue.Value} g. Expected: {processConfiguration.CheckGravityRange.LowLimit} g - {processConfiguration.CheckGravityRange.HighLimit} g.");
                    }

                    convertValue = wellboreSurvey.GravTran1Raw.Value.Value;
                    if (!IsWithinRange(convertValue.Value, processConfiguration.CheckGravityRange.LowLimit, processConfiguration.CheckGravityRange.HighLimit))
                    {
                        errorMessages.Add($"GravTran1Raw is out of range {convertValue.Value} g. Expected: {processConfiguration.CheckGravityRange.LowLimit} g - {processConfiguration.CheckGravityRange.HighLimit} g.");
                    }

                    convertValue = wellboreSurvey.GravTran2Raw.Value.Value;
                    if (!IsWithinRange(convertValue.Value, processConfiguration.CheckGravityRange.LowLimit, processConfiguration.CheckGravityRange.HighLimit))
                    {
                        errorMessages.Add($"GravTran2Raw is out of range {convertValue.Value} g. Expected: {processConfiguration.CheckGravityRange.LowLimit} g - {processConfiguration.CheckGravityRange.HighLimit} g.");
                    }
                }
                if (errorMessages.Any())
                {
                    wellboreSurvey.Errors.Add(new SurveyQCError()
                    {
                        SurveyErrorEnum = SurveyErrorEnum.GravityRangeFailure,
                        ErrorMessages = errorMessages
                    });
                }
            }
        }


        private void QCMagneticRange(WellboreSurvey wellboreSurvey, ProcessConfiguration processConfiguration)
        {
            if (wellboreSurvey.MagAxialRaw.Value.HasValue && wellboreSurvey.MagTran1Raw.Value.HasValue && wellboreSurvey.MagTran2Raw.Value.HasValue)
            {
                List<string> errorMessages = new List<string>();

                if (processConfiguration.CheckMagneticRange.CheckRangeLimits)
                {
                    double? convertValue = wellboreSurvey.MagAxialRaw.Value.Value;
                    if (!IsWithinRange(convertValue.Value, processConfiguration.CheckMagneticRange.LowLimit, processConfiguration.CheckMagneticRange.HighLimit))
                    {
                        errorMessages.Add($"MagAxialRaw is out of range {convertValue.Value} nT. Expected: {processConfiguration.CheckMagneticRange.LowLimit} nT - {processConfiguration.CheckMagneticRange.HighLimit} nT.");
                    }

                    convertValue = wellboreSurvey.MagTran1Raw.Value.Value;
                    if (!IsWithinRange(convertValue.Value, processConfiguration.CheckMagneticRange.LowLimit, processConfiguration.CheckMagneticRange.HighLimit))
                    {
                        errorMessages.Add($"MagTran1Raw is out of range {convertValue.Value} nT. Expected: {processConfiguration.CheckMagneticRange.LowLimit} nT - {processConfiguration.CheckMagneticRange.HighLimit} nT.");
                    }

                    convertValue = wellboreSurvey.MagTran2Raw.Value.Value;
                    if (!IsWithinRange(convertValue.Value, processConfiguration.CheckMagneticRange.LowLimit, processConfiguration.CheckMagneticRange.HighLimit))
                    {
                        errorMessages.Add($"MagTran2Raw is out of range {convertValue.Value} nT. Expected: {processConfiguration.CheckMagneticRange.LowLimit} nT - {processConfiguration.CheckMagneticRange.HighLimit} nT.");
                    }
                }
                if (errorMessages.Any())
                {
                    wellboreSurvey.Errors.Add(new SurveyQCError()
                    {
                        SurveyErrorEnum = SurveyErrorEnum.MagneticRangeFailure,
                        ErrorMessages = errorMessages
                    });
                }
            }
        }


        private void QCGravityReferenceRange(WellboreSurvey wellboreSurvey, ProcessConfiguration processConfiguration, SurveySurfaceParameters surveySurfaceParameters, SurveySurfaceParameters calcSurveySurfaceParameters)
        {
            if (surveySurfaceParameters.GravityFieldStrength.HasValue && calcSurveySurfaceParameters.GravityFieldStrength.HasValue)
            {
                List<string> errorMessages = new List<string>();

                if (processConfiguration.CheckGravityReferenceRange.CheckRangeLimits)
                {
                    if (!IsWithinRange(surveySurfaceParameters.GravityFieldStrength.Value, processConfiguration.CheckGravityReferenceRange.LowLimit, processConfiguration.CheckGravityReferenceRange.HighLimit))
                    {
                        errorMessages.Add($"Survey GravityFieldStrength ({surveySurfaceParameters.GravityFieldStrength.Value}) is out of range. Expected: {processConfiguration.CheckGravityReferenceRange.LowLimit} - {processConfiguration.CheckGravityReferenceRange.HighLimit}.");
                    }
                    if (!IsWithinRange(calcSurveySurfaceParameters.GravityFieldStrength.Value, processConfiguration.CheckGravityReferenceRange.LowLimit, processConfiguration.CheckGravityReferenceRange.HighLimit))
                    {
                        errorMessages.Add($"Calculated GravityFieldStrength ({calcSurveySurfaceParameters.GravityFieldStrength.Value}) is out of range. Expected: {processConfiguration.CheckGravityReferenceRange.LowLimit} - {processConfiguration.CheckGravityReferenceRange.HighLimit}.");
                    }
                }

                if (errorMessages.Any())
                {
                    wellboreSurvey.Errors.Add(new SurveyQCError()
                    {
                        SurveyErrorEnum = SurveyErrorEnum.GravityReferenceRangeFailure,
                        ErrorMessages = errorMessages
                    });
                }
            }
        }

        private void QCMagneticReferenceRange(WellboreSurvey wellboreSurvey, ProcessConfiguration processConfiguration, SurveySurfaceParameters surveySurfaceParameters, SurveySurfaceParameters calcSurveySurfaceParameters)
        {
            if (surveySurfaceParameters.MagneticFieldStrength.HasValue && calcSurveySurfaceParameters.MagneticFieldStrength.HasValue)
            {
                List<string> errorMessages = new List<string>();
                if (processConfiguration.CheckMagneticReferenceRange.CheckRangeLimits)
                {
                    if (!IsWithinRange(surveySurfaceParameters.MagneticFieldStrength.Value, processConfiguration.CheckMagneticReferenceRange.LowLimit, processConfiguration.CheckMagneticReferenceRange.HighLimit))
                    {
                        errorMessages.Add($"Survey MagneticFieldStrength ({surveySurfaceParameters.MagneticFieldStrength.Value}) is out of range. Expected: {processConfiguration.CheckMagneticReferenceRange.LowLimit} - {processConfiguration.CheckMagneticReferenceRange.HighLimit}.");
                    }
                    if (!IsWithinRange(calcSurveySurfaceParameters.MagneticFieldStrength.Value, processConfiguration.CheckMagneticReferenceRange.LowLimit, processConfiguration.CheckMagneticReferenceRange.HighLimit))
                    {
                        errorMessages.Add($"Calculated MagneticFieldStrength ({calcSurveySurfaceParameters.MagneticFieldStrength.Value}) is out of range. Expected: {processConfiguration.CheckMagneticReferenceRange.LowLimit} - {processConfiguration.CheckMagneticReferenceRange.HighLimit}.");
                    }
                }
                if (errorMessages.Any())
                {
                    wellboreSurvey.Errors.Add(new SurveyQCError()
                    {
                        SurveyErrorEnum = SurveyErrorEnum.MagneticReferenceRangeFailure,
                        ErrorMessages = errorMessages
                    });
                }
            }
        }

        private void QCBTotalBGGM(WellboreSurvey wellboreSurvey, ProcessConfiguration processConfiguration, BGGMResult bGGMResult)
        {
            if (wellboreSurvey.MagTotalFieldReference.Value.HasValue)
            {
                float delta = (float)Math.Abs(wellboreSurvey.MagTotalFieldReference.Value.Value - bGGMResult.Mf_f);
                if (delta > processConfiguration.UsedMagneticReference.Threshold)
                {
                    wellboreSurvey.Errors.Add(new SurveyQCError()
                    {
                        SurveyErrorEnum = SurveyErrorEnum.BGGMMagTotalFieldReferenceFailure,
                        ErrorMessages = { $"The magnetic total field reference is {wellboreSurvey.MagTotalFieldReference.Value.Value}  and the measured field is {bGGMResult.Mf_f} , the delta is {delta} nT where the limit was {processConfiguration.UsedMagneticReference.Threshold} ." }
                    });
                }
            }
        }

        private void QCDipBGGM(WellboreSurvey wellboreSurvey, ProcessConfiguration processConfiguration, BGGMResult bGGMResult)
        {
            if (wellboreSurvey.MagDipAngleReference.Value.HasValue)
            {
                float delta = (float)Math.Abs(wellboreSurvey.MagDipAngleReference.Value.Value - bGGMResult.Mf_s);
                if (delta > processConfiguration.UsedDipReference.Threshold)
                {
                    wellboreSurvey.Errors.Add(new SurveyQCError()
                    {
                        SurveyErrorEnum = SurveyErrorEnum.BGGMMagDipAngleReferenceFailure,
                        ErrorMessages = { $"The magnetic dip reference is {wellboreSurvey.MagDipAngleReference.Value.Value} and the measured dip is {bGGMResult.Mf_s}°, the delta is {delta} where the limit was {processConfiguration.UsedDipReference.Threshold}." }
                    });
                }
            }
        }

        private void QCDeclinationBGGM(WellboreSurvey wellboreSurvey, ProcessConfiguration processConfiguration, BGGMResult bGGMResult)
        {
            if (wellboreSurvey.StnMagDeclUsed.Value.HasValue)
            {
                float delta = (float)Math.Abs(wellboreSurvey.StnMagDeclUsed.Value.Value - bGGMResult.Mf_d);
                if (delta > processConfiguration.UsedDeclinationReference.Threshold)
                {
                    wellboreSurvey.Errors.Add(new SurveyQCError()
                    {
                        SurveyErrorEnum = SurveyErrorEnum.BGGMMagDeclFailure,
                        ErrorMessages = { $"The magnetic declination reference is {wellboreSurvey.StnMagDeclUsed.Value.Value} and the measured declination is {bGGMResult.Mf_d}°, the delta is {delta} where the limit was {processConfiguration.UsedDeclinationReference.Threshold}." }
                    });
                }
            }
        }

        private bool IsWithinRange(double value, double low, double high)
        {
            value = Convert.ToDouble(value.ToString("N4"));
            return value >= low && value <= high;
        }

        private bool IsIfr1FileExists(string wellBoreId)
        {
            return File.Exists(GetFilePath(wellBoreId));
        }

        public IFR1DepthData? GetNearestDepthRecord(double inputDepth, List<IFR1DepthData> dataList)
        {
            if (dataList != null)
            {
                return dataList.Zip(dataList.Skip(1), (start, end) => new { start, end })
                               .FirstOrDefault(range => inputDepth >= range.start.MD && inputDepth < range.end.MD)?
                               .start;
            }
            return null;
        }

        private string GetFilePath(string wellboreId)
        {
            return Path.Combine(SurveyQCPaths.Ifr1Directory, $"{wellboreId}.xlsx");
        }
        private bool IsShortSurvey(List<DataMissingEnum> missingErrors)
        {
            return missingErrors.Contains(DataMissingEnum.RawSensorValues);
        }


        #endregion SupportMethods

        #region Cleanup

        public void Dispose()
        {
            _terminateProcessing = true;
            _surveyPayloads?.Clear();
        }

        #endregion Cleanup
    }
}
