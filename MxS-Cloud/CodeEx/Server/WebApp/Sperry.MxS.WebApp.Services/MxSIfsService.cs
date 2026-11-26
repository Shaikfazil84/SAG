using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Models.Ifs;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Utilities;
using Sperry.MxS.WebApp.Common.Interfaces;

namespace Sperry.MxS.WebApp.Services
{
    public class MxSIfsService : IMxSIfsService
    {
        private readonly ILogger _logger;
        private readonly IMxSDataProviderCommunicator _dataProviderCommunicator;
        private readonly IMxSProcessorCommunicator _processorCommunicator;
        private readonly IServerRealtimeService _serverRealtimeService;
        // Resolved lazily: IWebhookService depends on IMxSIfsService, so injecting it here would be circular.
        private readonly IServiceProvider _serviceProvider;

        public MxSIfsService(
            ILoggerFactory loggerFactory,
            IMxSDataProviderCommunicator dataProviderCommunicator,
            IMxSProcessorCommunicator processorCommunicator,
            IServerRealtimeService serverRealtimeService,
            IServiceProvider serviceProvider)
        {
            _logger = loggerFactory.CreateLogger<MxSIfsService>();
            _dataProviderCommunicator = dataProviderCommunicator;
            _processorCommunicator = processorCommunicator;
            _serverRealtimeService = serverRealtimeService;
            _serviceProvider = serviceProvider;
        }

        /// <summary>
        /// Orchestrates the full IFS workflow:
        /// 1. Upload Excel → DataProvider (parse + persist + return calculation request)
        /// 2. Send to Processor for calculation
        /// 3. Save results back to DataProvider
        /// </summary>
        public ResultObject<IfsUploadAndProcessResponse> UploadAndProcessIfs(string accessToken, IFormFile file, Guid? sessionId, Guid? runId, Guid? wellId)
        {
            ResultObject<IfsUploadAndProcessResponse> result = new ();

            try
            {
                // Step 1: Upload Excel to DataProvider — returns merged/deduped data
                using var memoryStream = new MemoryStream();
                file.CopyTo(memoryStream);
                byte[] fileBytes = memoryStream.ToArray();

                using var content = new MultipartFormDataContent();
                ByteArrayContent fileContent = new ByteArrayContent(fileBytes);
                content.Add(fileContent, "file", file.FileName);

                if (sessionId.HasValue)
                    content.Add(new StringContent(sessionId.Value.ToString()), "sessionId");
                if (runId.HasValue)
                    content.Add(new StringContent(runId.Value.ToString()), "runId");
                if (wellId.HasValue)
                    content.Add(new StringContent(wellId.Value.ToString()), "wellId");

                string uploadUrl = $"{DataProviderRouteConstants.UploadIfsExcel}";

                ResultObject<IfsUploadAndProcessResponse> uploadResult = _dataProviderCommunicator.PostToServer<IfsUploadAndProcessResponse>(
                    uploadUrl, content, accessToken);

                if (!uploadResult.Success || uploadResult.Data == null)
                {
                    result.AddError($"Failed to upload IFS Excel: {uploadResult.Message}");
                    return result;
                }

                result.Data = uploadResult.Data;
            }
            catch (Exception ex)
            {
                string errorMsg = "Error in IFS upload and process workflow";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogError(ex, errorMsg);
            }

            return result;
        }

        /// <summary>
        /// Retrieves both IFS final survey and MWD reference survey combined for a session.
        /// </summary>
        public ResultObject<IfsResultsResponse> GetIfsResults(string accessToken, Guid sessionId)
        {
            return _dataProviderCommunicator.GetServerResponse<IfsResultsResponse>(
                $"{DataProviderRouteConstants.GetIfsResults}?sessionId={sessionId}", accessToken);
        }

        public ResultObject<IfsResultsResponse> GetIfsResultsByWell(string accessToken, string insiteWellId, string runNumber)
        {
            return _dataProviderCommunicator.GetServerResponse<IfsResultsResponse>(
                $"{DataProviderRouteConstants.GetIfsResultsByWell}?insiteWellId={Uri.EscapeDataString(insiteWellId)}&runNumber={Uri.EscapeDataString(runNumber)}", accessToken);
        }

        public ResultObject<List<IfsSession>> GetIfsSessionsByWell(string accessToken, Guid wellId, Guid? runId)
        {
            string url = $"{DataProviderRouteConstants.GetIfsSessionsByWell}?wellId={wellId}";
            if (runId.HasValue)
                url += $"&runId={runId.Value}";
            return _dataProviderCommunicator.GetServerResponse<List<IfsSession>>(url, accessToken);
        }

        public ResultObject<List<IfsWellStatus>> GetIfsStatusByWells(string accessToken, List<Guid> wellIds)
        {
            return _dataProviderCommunicator.PostToServer<List<IfsWellStatus>>(
                DataProviderRouteConstants.GetIfsStatusByWells, wellIds, accessToken);
        }

        public ResultObject<IfsCalculationResponse> SubmitIfsSurveys(string accessToken, IfsSubmitSurveysRequest request)
        {
            ResultObject<IfsCalculationResponse> result = new ResultObject<IfsCalculationResponse>();

            try
            {
                List<IfsImportRow> selectedRows = request?.ImportGridData?.Rows ?? new List<IfsImportRow>();
                if (selectedRows.Count == 0)
                {
                    result.AddError("No rows selected to import.");
                    return result;
                }

                List<string> columns = request.ImportGridData.Columns ?? new List<string>();

                // Only new surveys are importable; ignore rows flagged as not-new (New = "No").
                int newIdx = columns.FindIndex(c => string.Equals(c, MxSTemplateConstant.IsNewColumn, StringComparison.OrdinalIgnoreCase));
                if (newIdx >= 0)
                {
                    selectedRows = selectedRows
                        .Where(r => !string.Equals(GetCellValue(r, newIdx)?.ToString(), MxSTemplateConstant.No, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }
                if (selectedRows.Count == 0)
                {
                    result.AddError("No new rows to import.");
                    return result;
                }

                // A cell in Error state (3) is a hard validation failure.
                if (selectedRows.Any(r => r.Values != null && r.Values.Any(v => v.State == 3)))
                {
                    result.AddError("Some selected rows have validation errors. Please fix the file or de-select those rows.");
                    return result;
                }

                int depthIdx = FindColumnIndex(columns, "depth");
                int incIdx = FindColumnIndex(columns, "inc");
                int azIdx = FindColumnIndex(columns, "azimuth", "az");
                if (azIdx < 0) azIdx = FindColumnIndex(columns, "mwd lc");
                int dateIdx = FindColumnIndex(columns, "time", "date");

                if (depthIdx < 0 || incIdx < 0)
                {
                    result.AddError("The assigned IFS template must contain Depth and Inclination columns.");
                    return result;
                }

                // Per workflow: skip rows where Inc is blank AND Azi is also blank; -999.25 sentinel treated as null.
                List<IfsImportRow> validRows = selectedRows
                    .Where(r =>
                    {
                        if (IsCellEmpty(GetCellValue(r, depthIdx))) return false;
                        bool incBlank = IsCellEmpty(GetCellValue(r, incIdx)) || IsNullSentinel(GetCellValue(r, incIdx));
                        bool azBlank = azIdx < 0 || IsCellEmpty(GetCellValue(r, azIdx)) || IsNullSentinel(GetCellValue(r, azIdx));
                        // Skip only when BOTH Inc AND Azi are blank (workflow rule 3).
                        if (incBlank && azBlank) return false;
                        // Rows still need Inc for IFS processing (Inc is mandatory).
                        if (incBlank) return false;
                        return true;
                    })
                    .ToList();

                if (validRows.Count == 0)
                {
                    string message = "Depth or Inc is empty for all selected rows.";
                    if (selectedRows.All(r => IsCellEmpty(GetCellValue(r, depthIdx))))
                        message = "Depth is empty";
                    else if (selectedRows.All(r => IsCellEmpty(GetCellValue(r, incIdx))))
                        message = "Inc is empty";
                    result.AddError(message);
                    return result;
                }

                // Resolve well/run details server-side from WellId + RunId (not trusted from the client).
                IfsWellRunInfo wellInfo = GetIfsWellRunInfo(accessToken, request.WellId, request.RunId);
                if (wellInfo == null)
                {
                    result.AddError("Unable to retrieve well information for the IFS submission.");
                    return result;
                }
                bool isMetric = wellInfo.UnitSystem == MxSUnitSystemEnum.Metric;
                List<IfsCiReading> ciData = new List<IfsCiReading>();
                foreach (IfsImportRow row in validRows)
                {
                    double? depth = ToNullableDouble(GetCellValue(row, depthIdx));
                    if (isMetric && depth.HasValue)
                        depth = UnitConverter.Convert(MxSUnitSystemEnum.Metric, MxSUnitSystemEnum.English, depth.Value, MxSFormatType.MeasuredDepthDistance);

                    double? inc = ToNullableDouble(GetCellValue(row, incIdx));
                    double? az = azIdx > -1 ? ToNullableDouble(GetCellValue(row, azIdx)) : null;
                    // Treat -999.25 sentinel as null (workflow rule 4).
                    if (inc.HasValue && Math.Abs(inc.Value - (-999.25)) < 0.001) inc = null;
                    if (az.HasValue && Math.Abs(az.Value - (-999.25)) < 0.001) az = null;
                    if (!inc.HasValue) continue;

                    ciData.Add(new IfsCiReading
                    {
                        Depth = depth ?? 0,
                        Inc = inc.Value,
                        Az = az,
                        DateTime = dateIdx > -1 ? ToNullableDateTime(GetCellValue(row, dateIdx)) : null
                    });
                }

                // Fetch limit config (falls back to defaults when no session config exists).
                IfsSession config = null;
                if (request.WellId.HasValue && request.RunId.HasValue)
                {
                    ResultObject<IfsSession> configResult = GetIfsSessionConfig(accessToken, request.WellId.Value, request.RunId.Value);
                    if (configResult.Success && configResult.Data != null)
                        config = configResult.Data;
                }

                int computedStartDepth = (int)Math.Round((ciData[0].Depth + ciData[ciData.Count - 1].Depth) / 2, MidpointRounding.AwayFromZero);

                IfsProcessRequest payload = new IfsProcessRequest
                {
                    Inputs = new IfsProcessInputs { CiData = ciData },
                    WellInfo = new IfsWellInfo
                    {
                        WellId = request.WellId,
                        InsiteWellId = wellInfo.InsiteWellId,
                        RunNumber = wellInfo.RunNumber,
                        SerialNumber = wellInfo.SerialNumber,
                        RecordName = config?.RecordName ?? "excel",
                        Description = config?.Description ?? "excel-description"
                    },
                    LimitConfig = new IfsLimitConfig
                    {
                        IncDiffLimit = config?.IncDiffLimit ?? 5,
                        DepthIncrement = config?.DepthIncrement ?? 30,
                        MinNMeas = config?.MinNMeas ?? 5,
                        StartDepth = config?.StartDepth ?? computedStartDepth,
                        TieMWD = config?.TieMWD ?? true,
                        UseAngDiffFilter = config?.UseAngDiffFilter ?? false
                    },
                    StoreInputData = true,
                    InputMode = MxSIfsInputMode.Append
                };

                result = ProcessIfs(accessToken, payload);
            }
            catch (Exception ex)
            {
                string errorMsg = "Error in IFS SubmitIfsSurveys workflow";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogError(ex, errorMsg);
            }

            return result;
        }

        public ResultObject<IfsCalculationResponse> SubmitIfsUploadRows(string accessToken, IfsSubmitUploadRowsRequest request)
        {
            ResultObject<IfsCalculationResponse> result = new ResultObject<IfsCalculationResponse>();

            try
            {
                List<IfsUploadRow> selectedRows = request?.Rows ?? new List<IfsUploadRow>();
                if (selectedRows.Count == 0)
                {
                    result.AddError("No rows selected to import.");
                    return result;
                }

                // Only new surveys are importable; ignore rows flagged as not-new.
                List<IfsUploadRow> newRows = selectedRows.Where(r => r.IsNew).ToList();
                if (newRows.Count == 0)
                {
                    result.AddError("No new rows to import.");
                    return result;
                }

                // Treat the -999.25 null-sentinel as null before validating (workflow rule 4).
                foreach (IfsUploadRow row in newRows)
                {
                    if (IsSentinelValue(row.Depth)) row.Depth = null;
                    if (IsSentinelValue(row.Inc)) row.Inc = null;
                    if (IsSentinelValue(row.Az)) row.Az = null;
                }

                // Depth and Inclination are mandatory; a blank-Inc row (which covers the blank-Inc + blank-Az
                // skip, workflow rule 3) is dropped. Warn only when nothing valid remains.
                List<IfsUploadRow> validRows = newRows.Where(r => r.Depth.HasValue && r.Inc.HasValue).ToList();
                if (validRows.Count == 0)
                {
                    string message = "Depth or Inclination is null for all selected rows.";
                    if (newRows.All(r => !r.Depth.HasValue))
                        message = "Depth is null for all selected rows.";
                    else if (newRows.All(r => !r.Inc.HasValue))
                        message = "Inclination is null for all selected rows.";
                    result.AddError(message);
                    return result;
                }

                // Resolve well/run details server-side from WellId + RunId (not trusted from the client).
                IfsWellRunInfo wellInfo = GetIfsWellRunInfo(accessToken, request.WellId, request.RunId);
                if (wellInfo == null)
                {
                    result.AddError("Unable to retrieve well information for the IFS submission.");
                    return result;
                }
                bool isMetric = wellInfo.UnitSystem == MxSUnitSystemEnum.Metric;

                List<IfsCiReading> ciData = new List<IfsCiReading>();
                foreach (IfsUploadRow row in validRows)
                {
                    double depth = row.Depth.Value;
                    if (isMetric)
                        depth = UnitConverter.Convert(MxSUnitSystemEnum.Metric, MxSUnitSystemEnum.English, depth, MxSFormatType.MeasuredDepthDistance);

                    ciData.Add(new IfsCiReading
                    {
                        Depth = depth,
                        Inc = row.Inc.Value,
                        Az = row.Az,
                        DateTime = row.DateTime
                    });
                }

                // Fetch limit config (falls back to defaults when no session config exists).
                IfsSession config = null;
                if (request.WellId.HasValue && request.RunId.HasValue)
                {
                    ResultObject<IfsSession> configResult = GetIfsSessionConfig(accessToken, request.WellId.Value, request.RunId.Value);
                    if (configResult.Success && configResult.Data != null)
                        config = configResult.Data;
                }

                int computedStartDepth = (int)Math.Round((ciData[0].Depth + ciData[ciData.Count - 1].Depth) / 2, MidpointRounding.AwayFromZero);

                IfsProcessRequest payload = new IfsProcessRequest
                {
                    Inputs = new IfsProcessInputs { CiData = ciData },
                    WellInfo = new IfsWellInfo
                    {
                        WellId = request.WellId,
                        InsiteWellId = wellInfo.InsiteWellId,
                        RunNumber = wellInfo.RunNumber,
                        SerialNumber = wellInfo.SerialNumber,
                        RecordName = config?.RecordName ?? "excel",
                        Description = config?.Description ?? "excel-description"
                    },
                    LimitConfig = new IfsLimitConfig
                    {
                        IncDiffLimit = config?.IncDiffLimit ?? 5,
                        DepthIncrement = config?.DepthIncrement ?? 30,
                        MinNMeas = config?.MinNMeas ?? 5,
                        StartDepth = config?.StartDepth ?? computedStartDepth,
                        TieMWD = config?.TieMWD ?? false,
                        UseAngDiffFilter = config?.UseAngDiffFilter ?? false
                    },
                    StoreInputData = true,
                    InputMode = MxSIfsInputMode.Append
                };

                result = ProcessIfs(accessToken, payload);
            }
            catch (Exception ex)
            {
                string errorMsg = "Error in IFS SubmitIfsUploadRows workflow";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogError(ex, errorMsg);
            }

            return result;
        }

        private IfsWellRunInfo GetIfsWellRunInfo(string accessToken, Guid? wellId, Guid? runId)
        {
            if (!wellId.HasValue || !runId.HasValue)
                return null;
            string route = $"{DataProviderRouteConstants.GetIfsWellRunInfo}?wellId={wellId.Value}&runId={runId.Value}";
            ResultObject<IfsWellRunInfo> infoResult = _dataProviderCommunicator.GetServerResponse<IfsWellRunInfo>(route, accessToken);
            return infoResult != null && infoResult.Success ? infoResult.Data : null;
        }

        private static int FindColumnIndex(List<string> columns, params string[] keywords)
        {
            for (int i = 0; i < columns.Count; i++)
            {
                string lc = (columns[i] ?? string.Empty).ToLowerInvariant();
                if (keywords.Any(k => lc.Contains(k)))
                    return i;
            }
            return -1;
        }

        private static object GetCellValue(IfsImportRow row, int index)
        {
            if (row?.Values == null || index < 0 || index >= row.Values.Count)
                return null;
            return row.Values[index]?.Value;
        }

        private static bool IsCellEmpty(object value)
        {
            return value == null || string.IsNullOrWhiteSpace(value.ToString());
        }

        // Recognizes the -999.25 null-sentinel that InSite/MWD systems use for missing readings.
        private static bool IsNullSentinel(object value)
        {
            double? d = ToNullableDouble(value);
            return d.HasValue && Math.Abs(d.Value - (-999.25)) < 0.001;
        }

        // Recognizes the -999.25 null-sentinel on an already-parsed numeric value.
        private static bool IsSentinelValue(double? value)
        {
            return value.HasValue && Math.Abs(value.Value - (-999.25)) < 0.001;
        }

        private static double? ToNullableDouble(object value)
        {
            if (value == null) return null;
            if (value is double d) return d;
            if (double.TryParse(value.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out double parsed))
                return parsed;
            return null;
        }

        private static DateTime? ToNullableDateTime(object value)
        {
            if (value == null) return null;
            if (value is DateTime dt) return dt;
            if (DateTime.TryParse(value.ToString(), CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsed))
                return parsed;
            return null;
        }

        /// <summary>
        /// Orchestrates the new IFS workflow (JSON inputs, no Excel):
        /// 1. Validate well/run and create session via DataProvider
        /// 2. Send MWD/CI data to Processor for calculation
        /// 3. Save results (and optionally input data) back to DataProvider
        /// </summary>
        public ResultObject<IfsCalculationResponse> ProcessIfs(string accessToken, IfsProcessRequest request)
        {
            ResultObject<IfsCalculationResponse> result = new ResultObject<IfsCalculationResponse>();

            try
            {
                // Skip rows with invalid Depth/Inc/Az before storing or processing.
                if (request.Inputs?.CiData != null)
                {
                    request.Inputs.CiData = request.Inputs.CiData
                        .Where(ci => ci.Depth > 0 && ci.Inc >= 0 && ci.Inc <= 180
                                     && (!ci.Az.HasValue || (ci.Az.Value >= 0 && ci.Az.Value <= 360)))
                        .ToList();
                }

                // Step 1: Create session via DataProvider (validates well/run, persists session)
                ResultObject<IfsSessionResponse> sessionResult = _dataProviderCommunicator.PostToServer<IfsSessionResponse>(
                    DataProviderRouteConstants.CreateIfsSession, request, accessToken);

                if (!sessionResult.Success || sessionResult.Data == null)
                {
                    result.AddError($"Failed to create IFS session: {sessionResult.Message}");
                    return result;
                }

                IfsSessionResponse sessionResponse = sessionResult.Data;

                // Workflow 7: capture approval state before any save so a pre-approved session stays
                // approved through this upload when the new data processes without errors.
                bool wasApproved = WasSessionApproved(accessToken, sessionResponse.SessionId);

                // Step 1b: Store input data regardless of whether calculation is possible
                if (request.StoreInputData)
                {
                    List<IfsInput> inputRows = new List<IfsInput>();
                    if (request.Inputs.CiData != null)
                    {
                        foreach (IfsCiReading ci in request.Inputs.CiData)
                        {
                            inputRows.Add(new IfsInput
                            {
                                SessionId = sessionResponse.SessionId,
                                Depth = ci.Depth,
                                Inc = ci.Inc,
                                Az = ci.Az,
                                DateTime = ci.DateTime
                            });
                        }
                    }

                    if (inputRows.Count > 0)
                    {
                        SaveIfsResultsRequest storeInputRequest = new SaveIfsResultsRequest
                        {
                            SessionId = sessionResponse.SessionId,
                            FinalSurveyResults = new List<IfsFinalSurvey>(),
                            MwdSurveyResults = new List<IfsMwdSurvey>(),
                            StoreInputData = true,
                            InputData = inputRows,
                            InputMode = request.InputMode,
                            SkipApprovalReset = wasApproved
                        };
                        _dataProviderCommunicator.PostToServer<bool>(
                            DataProviderRouteConstants.SaveIfsResults, storeInputRequest, accessToken);
                    }
                }

                // Step 2: Check if we have enough CI data for calculation
                int ciCount = request.Inputs?.CiData?.Count ?? 0;

                if (ciCount == 0)
                {
                    _serverRealtimeService.BroadcastIfsComplete(
                        sessionResponse.WellId, sessionResponse.SessionId, sessionResponse.RunId, 0, 0);

                    string waitMessage = "No CI data available. Session stored — waiting for CI data."; 
                    result.AddMessage(waitMessage);
                    return result;
                }

                // Step 3: Fetch full calculation request from DataProvider (reads CI from IfsInput + MWD from RawSurvey)
                ResultObject<IfsCalculationRequest> calcRequestResult = _dataProviderCommunicator.GetServerResponse<IfsCalculationRequest>(
                    $"{DataProviderRouteConstants.GetIfsInputsForCalculation}?sessionId={sessionResponse.SessionId}", accessToken);

                if (!calcRequestResult.Success || calcRequestResult.Data == null)
                {
                    _serverRealtimeService.BroadcastIfsComplete(
                        sessionResponse.WellId, sessionResponse.SessionId, sessionResponse.RunId, 0, 0);

                    result.AddError($"Failed to build IFS calculation request: {calcRequestResult.Message}");
                    return result;
                }

                IfsCalculationRequest calcRequest = calcRequestResult.Data;

                ResultObject<IfsCalculationResponse> processorResult = _processorCommunicator.PostToServer<IfsCalculationResponse>(
                    MxSProcessorEndPointConstants.ProcessIfsCalculation, calcRequest, accessToken);

                if (!processorResult.Success || processorResult.Data == null)
                {
                    _serverRealtimeService.BroadcastIfsComplete(
                        sessionResponse.WellId, sessionResponse.SessionId, sessionResponse.RunId, 0, 0);

                    result.AddError($"IFS calculation failed: {processorResult.Message}");
                    return result;
                }

                // Step 4: Save results back to DataProvider
                List<IfsFinalSurvey> finalSurveyResults = processorResult.Data.Results.FinalSurvey
                    .Select(row => new IfsFinalSurvey
                    {
                        SessionId = sessionResponse.SessionId,
                        Depth = row.Depth,
                        IncFinal = row.IncFinal,
                        AzFinal = row.AzFinal,
                        North = row.North,
                        East = row.East,
                        TVD = row.TVD,
                        DL = row.DL,
                        IsMwdStation = row.IsMwdStation
                    })
                    .ToList();

                List<IfsMwdSurvey> mwdSurveyResults = processorResult.Data.Results.MwdReferenceSurvey
                    .Select(row => new IfsMwdSurvey
                    {
                        SessionId = sessionResponse.SessionId,
                        Depth = row.Depth,
                        Inc = row.Inc,
                        Az = row.Az,
                        North = row.North,
                        East = row.East,
                        TVD = row.TVD,
                        DL = row.DL
                    })
                    .ToList();

                SaveIfsResultsRequest saveRequest = new SaveIfsResultsRequest
                {
                    SessionId = sessionResponse.SessionId,
                    FinalSurveyResults = finalSurveyResults,
                    MwdSurveyResults = mwdSurveyResults,
                    StoreInputData = false, // Input data already stored in Step 1b
                    StoreCalcOutput = true,
                    CalcFilteredCi = MapCalcFilteredCi(sessionResponse.SessionId, processorResult.Data.CalcOutput),
                    CalcSmoothedCi = MapCalcSmoothedCi(sessionResponse.SessionId, processorResult.Data.CalcOutput),
                    CalcInterpolatedMwd = MapCalcInterpolatedMwd(sessionResponse.SessionId, processorResult.Data.CalcOutput),
                    CalcTiedInc = MapCalcTiedInc(sessionResponse.SessionId, processorResult.Data.CalcOutput),
                    SkipApprovalReset = wasApproved
                };

                ResultObject<bool> saveResult = _dataProviderCommunicator.PostToServer<bool>(
                    DataProviderRouteConstants.SaveIfsResults, saveRequest, accessToken);

                if (!saveResult.Success)
                {
                    _logger.LogWarning("IFS ProcessIfs Step 4: Failed to persist results: {Message}", saveResult.Message);
                }

                // Broadcast to all MaxSurvey clients watching this well so the IFS tab refreshes.
                int finalCount = processorResult.Data.Results.FinalSurvey.Count;
                int refMwdCount = processorResult.Data.Results.MwdReferenceSurvey.Count;
                _serverRealtimeService.BroadcastIfsComplete(sessionResponse.WellId, sessionResponse.SessionId, sessionResponse.RunId, refMwdCount, finalCount);

                result.Data = processorResult.Data;
            }
            catch (Exception ex)
            {
                string errorMsg = "Error in IFS ProcessIfs workflow";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogError(ex, errorMsg);
            }

            return result;
        }

        public ResultObject<IfsSession> GetIfsSessionConfig(string accessToken, Guid wellId, Guid runId)
        {
            string url = $"{DataProviderRouteConstants.GetIfsSessionConfig}?wellId={wellId}&runId={runId}";
            return _dataProviderCommunicator.GetServerResponse<IfsSession>(url, accessToken);
        }

        // Cheap approval check: fetches the session via GetIfsResults (which returns Configuration.IsApproved).
        // Used by realtime flow to decide whether to preserve approval on save.
        private bool WasSessionApproved(string accessToken, Guid sessionId)
        {
            try
            {
                string url = $"{DataProviderRouteConstants.GetIfsResults}?sessionId={sessionId}";
                var response = _dataProviderCommunicator.GetServerResponse<IfsResultsResponse>(url, accessToken);
                return response?.Success == true && response.Data?.Configuration?.IsApproved == true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Updates IFS session configuration in MS-SQL via DataProvider,
        /// then re-processes the IFS calculation with updated parameters.
        /// </summary>
        public ResultObject<IfsCalculationResponse> UpdateIfsSessionConfig(string accessToken, IfsUpdateConfigRequest request)
        {
            ResultObject<IfsCalculationResponse> result = new ResultObject<IfsCalculationResponse>();

            try
            {
                // Step 1: Update config in DataProvider (MS-SQL)
                ResultObject<IfsSession> updateResult = _dataProviderCommunicator.PostToServer<IfsSession>(
                    DataProviderRouteConstants.UpdateIfsSessionConfig, request, accessToken);

                if (!updateResult.Success || updateResult.Data == null)
                {
                    result.AddError($"Failed to update IFS config: {updateResult.Message}");
                    return result;
                }

                IfsSession updatedSession = updateResult.Data;

                // Step 2: Fetch full calculation request with updated params (CI from IfsInput + MWD from RawSurvey)
                ResultObject<IfsCalculationRequest> calcRequestResult = _dataProviderCommunicator.GetServerResponse<IfsCalculationRequest>(
                    $"{DataProviderRouteConstants.GetIfsInputsForCalculation}?sessionId={request.SessionId}", accessToken);

                if (!calcRequestResult.Success || calcRequestResult.Data == null)
                {
                    result.AddError($"Failed to build IFS calculation request: {calcRequestResult.Message}");
                    return result;
                }

                IfsCalculationRequest calcRequest = calcRequestResult.Data;

                // Step 3: Send to Processor for re-calculation
                ResultObject<IfsCalculationResponse> processorResult = _processorCommunicator.PostToServer<IfsCalculationResponse>(
                    MxSProcessorEndPointConstants.ProcessIfsCalculation, calcRequest, accessToken);

                if (!processorResult.Success || processorResult.Data == null)
                {
                    string processorError = processorResult.Message ?? string.Empty;
                    bool isDataEmptyError = processorError.Contains("CI data is empty") ||
                                           processorError.Contains("At least 2 MWD stations are required");

                    if (isDataEmptyError)
                    {
                        _dataProviderCommunicator.PostToServer<bool>(
                            DataProviderRouteConstants.SaveIfsResults,
                            new SaveIfsResultsRequest
                            {
                                SessionId          = request.SessionId,
                                FinalSurveyResults = new List<IfsFinalSurvey>(),
                                MwdSurveyResults   = new List<IfsMwdSurvey>(),
                                StoreInputData     = false,
                                StoreCalcOutput    = true,
                                CalcFilteredCi     = new List<IfsCalcFilteredCi>(),
                                CalcSmoothedCi     = new List<IfsCalcSmoothedCi>(),
                                CalcInterpolatedMwd = new List<IfsCalcInterpolatedMwd>(),
                                CalcTiedInc        = new List<IfsCalcTiedInc>(),
                                // config change already staled approval in DataProvider; don't let this reset wipe IsStale
                                SkipApprovalReset  = true
                            }, accessToken);

                        _serverRealtimeService.BroadcastIfsComplete(
                            updatedSession.WellId, request.SessionId, updatedSession.RunId, 0, 0);
                    }

                    result.AddError($"IFS re-calculation failed: {processorResult.Message}");
                    return result;
                }

                // Step 4: Save results back to DataProvider
                List<IfsFinalSurvey> finalSurveyResults = processorResult.Data.Results.FinalSurvey
                    .Select(row => new IfsFinalSurvey
                    {
                        SessionId = request.SessionId,
                        Depth = row.Depth,
                        IncFinal = row.IncFinal,
                        AzFinal = row.AzFinal,
                        North = row.North,
                        East = row.East,
                        TVD = row.TVD,
                        DL = row.DL,
                        IsMwdStation = row.IsMwdStation
                    })
                    .ToList();

                List<IfsMwdSurvey> mwdSurveyResults = processorResult.Data.Results.MwdReferenceSurvey
                    .Select(row => new IfsMwdSurvey
                    {
                        SessionId = request.SessionId,
                        Depth = row.Depth,
                        Inc = row.Inc,
                        Az = row.Az,
                        North = row.North,
                        East = row.East,
                        TVD = row.TVD,
                        DL = row.DL
                    })
                    .ToList();

                SaveIfsResultsRequest saveRequest = new SaveIfsResultsRequest
                {
                    SessionId = request.SessionId,
                    FinalSurveyResults = finalSurveyResults,
                    MwdSurveyResults = mwdSurveyResults,
                    StoreInputData = false,
                    StoreCalcOutput = true,
                    CalcFilteredCi = MapCalcFilteredCi(request.SessionId, processorResult.Data.CalcOutput),
                    CalcSmoothedCi = MapCalcSmoothedCi(request.SessionId, processorResult.Data.CalcOutput),
                    CalcInterpolatedMwd = MapCalcInterpolatedMwd(request.SessionId, processorResult.Data.CalcOutput),
                    CalcTiedInc = MapCalcTiedInc(request.SessionId, processorResult.Data.CalcOutput),
                    // config change already staled approval in DataProvider; don't let this reset wipe IsStale
                    SkipApprovalReset = true
                };

                ResultObject<bool> saveResult = _dataProviderCommunicator.PostToServer<bool>(
                    DataProviderRouteConstants.SaveIfsResults, saveRequest, accessToken);

                if (!saveResult.Success)
                {
                    _logger.LogWarning("IFS UpdateConfig: Failed to persist results: {Message}", saveResult.Message);
                }

                // Step 5: Broadcast to all clients
                int finalCount = processorResult.Data.Results.FinalSurvey.Count;
                int refMwdCount = processorResult.Data.Results.MwdReferenceSurvey.Count;
                _serverRealtimeService.BroadcastIfsComplete(updatedSession.WellId, request.SessionId, updatedSession.RunId, refMwdCount, finalCount);

                result.Data = processorResult.Data;
            }
            catch (Exception ex)
            {
                string errorMsg = "Error in IFS UpdateIfsSessionConfig workflow";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogError(ex, errorMsg);
            }

            return result;
        }

        /// <summary>
        /// Re-processes IFS for the given session using current raw surveys from DB.
        /// Called after raw survey edit/delete to update IFS results tables and UI.
        /// Does not modify raw survey data — only re-runs IFS calculation and updates IFS results.
        /// </summary>
        public ResultObject<IfsCalculationResponse> ReprocessIfs(string accessToken, Guid sessionId)
        {
            ResultObject<IfsCalculationResponse> result = new ResultObject<IfsCalculationResponse>();

            try
            {
                // Step 1: Fetch full calculation request (CI from IfsInput + MWD from current RawSurvey)
                ResultObject<IfsCalculationRequest> calcRequestResult = _dataProviderCommunicator.GetServerResponse<IfsCalculationRequest>(
                    $"{DataProviderRouteConstants.GetIfsInputsForCalculation}?sessionId={sessionId}", accessToken);

                if (!calcRequestResult.Success || calcRequestResult.Data == null)
                {
                    // Insufficient definitives — clear stale results so old data doesn't persist.
                    ClearIfsResults(sessionId, accessToken);
                    _serverRealtimeService.BroadcastIfsComplete(Guid.Empty, sessionId, null, 0, 0);
                    result.AddError($"Failed to build IFS calculation request: {calcRequestResult.Message}");
                    return result;
                }

                IfsCalculationRequest calcRequest = calcRequestResult.Data;

                // Step 2: Send to Processor for re-calculation
                ResultObject<IfsCalculationResponse> processorResult = _processorCommunicator.PostToServer<IfsCalculationResponse>(
                    MxSProcessorEndPointConstants.ProcessIfsCalculation, calcRequest, accessToken);

                if (!processorResult.Success || processorResult.Data == null)
                {
                    ClearIfsResults(sessionId, accessToken);
                    _serverRealtimeService.BroadcastIfsComplete(calcRequest.WellId, sessionId, calcRequest.RunId, 0, 0);
                    result.AddError($"IFS re-calculation failed: {processorResult.Message}");
                    return result;
                }

                // Step 3: Save results back to DataProvider
                List<IfsFinalSurvey> finalSurveyResults = processorResult.Data.Results.FinalSurvey
                    .Select(row => new IfsFinalSurvey
                    {
                        SessionId = sessionId,
                        Depth = row.Depth,
                        IncFinal = row.IncFinal,
                        AzFinal = row.AzFinal,
                        North = row.North,
                        East = row.East,
                        TVD = row.TVD,
                        DL = row.DL,
                        IsMwdStation = row.IsMwdStation
                    })
                    .ToList();

                List<IfsMwdSurvey> mwdSurveyResults = processorResult.Data.Results.MwdReferenceSurvey
                    .Select(row => new IfsMwdSurvey
                    {
                        SessionId = sessionId,
                        Depth = row.Depth,
                        Inc = row.Inc,
                        Az = row.Az,
                        North = row.North,
                        East = row.East,
                        TVD = row.TVD,
                        DL = row.DL
                    })
                    .ToList();

                SaveIfsResultsRequest saveRequest = new SaveIfsResultsRequest
                {
                    SessionId = sessionId,
                    FinalSurveyResults = finalSurveyResults,
                    MwdSurveyResults = mwdSurveyResults,
                    StoreInputData = false,
                    StoreCalcOutput = true,
                    CalcFilteredCi = MapCalcFilteredCi(sessionId, processorResult.Data.CalcOutput),
                    CalcSmoothedCi = MapCalcSmoothedCi(sessionId, processorResult.Data.CalcOutput),
                    CalcInterpolatedMwd = MapCalcInterpolatedMwd(sessionId, processorResult.Data.CalcOutput),
                    CalcTiedInc = MapCalcTiedInc(sessionId, processorResult.Data.CalcOutput),
                    // ReprocessIfs is only ever auto-triggered by a well edit (survey type change/delete),
                    // which already unapproved+staled the session on save - don't clobber that Stale flag here.
                    SkipApprovalReset = true
                };

                ResultObject<bool> saveResult = _dataProviderCommunicator.PostToServer<bool>(
                    DataProviderRouteConstants.SaveIfsResults, saveRequest, accessToken);

                if (!saveResult.Success)
                {
                    _logger.LogWarning("IFS ReprocessIfs: Failed to persist results: {Message}", saveResult.Message);
                }

                // Step 4: Broadcast to all clients
                Guid wellId = calcRequest.WellId;
                int finalCount = processorResult.Data.Results.FinalSurvey.Count;
                int refMwdCount = processorResult.Data.Results.MwdReferenceSurvey.Count;
                _serverRealtimeService.BroadcastIfsComplete(wellId, sessionId, calcRequest.RunId, refMwdCount, finalCount);

                result.Data = processorResult.Data;
            }
            catch (Exception ex)
            {
                string errorMsg = $"Error in IFS ReprocessIfs workflow for session {sessionId}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogError(ex, errorMsg);
            }

            return result;
        }

        /// <summary>
        /// Realtime IFS processing: receives a single new row from the Agent,
        /// stores it in DataProvider (which aggregates all existing rows),
        /// sends the full dataset to Processor for calculation,
        /// saves results, and broadcasts completion via SignalR.
        /// </summary>
        public ResultObject<IfsCalculationResponse> ProcessRealtimeIfsRow(string accessToken, IfsRealtimeRowRequest request, bool resolveByWellId = false)
        {
            ResultObject<IfsCalculationResponse> result = new ResultObject<IfsCalculationResponse>();

            try
            {
                // Skip row with invalid Depth/Inc/Az.
                if (request.Depth <= 0 || request.Inc < 0 || request.Inc > 180
                    || (request.Az.HasValue && (request.Az.Value < 0 || request.Az.Value > 360)))
                {
                    result.AddError("Row skipped: Depth must be > 0, Inc must be 0–180, Az must be 0–360.");
                    return result;
                }

                // Step 1: Store the new CI row in DataProvider and get back the full calculation request
                ResultObject<IfsCalculationRequest> storeResult = _dataProviderCommunicator.PostToServer<IfsCalculationRequest>(
                    $"{DataProviderRouteConstants.StoreIfsRealtimeRow}?resolveByWellId={resolveByWellId}", request, accessToken);

                if (!storeResult.Success || storeResult.Data == null)
                {
                    string message = storeResult.Message ?? "Failed to store IFS row";
                    if (message.Contains("Insufficient") || message.Contains("waiting for"))
                    {
                        result.AddError(message);
                        return result;
                    }

                    result.AddError($"Failed to store IFS realtime row: {message}");
                    return result;
                }

                IfsCalculationRequest calcRequest = storeResult.Data;

                // Step 2: Send full aggregated data to Processor for calculation
                ResultObject<IfsCalculationResponse> processorResult = _processorCommunicator.PostToServer<IfsCalculationResponse>(
                    MxSProcessorEndPointConstants.ProcessIfsCalculation, calcRequest, accessToken);

                if (!processorResult.Success || processorResult.Data == null)
                {
                    result.AddError($"IFS realtime calculation failed: {processorResult.Message}");
                    return result;
                }

                // Step 3: Save results back to DataProvider
                List<IfsFinalSurvey> finalSurveyResults = processorResult.Data.Results.FinalSurvey
                    .Select(row => new IfsFinalSurvey
                    {
                        SessionId = calcRequest.SessionId,
                        Depth = row.Depth,
                        IncFinal = row.IncFinal,
                        AzFinal = row.AzFinal,
                        North = row.North,
                        East = row.East,
                        TVD = row.TVD,
                        DL = row.DL,
                        IsMwdStation = row.IsMwdStation
                    })
                    .ToList();

                List<IfsMwdSurvey> mwdSurveyResults = processorResult.Data.Results.MwdReferenceSurvey
                    .Select(row => new IfsMwdSurvey
                    {
                        SessionId = calcRequest.SessionId,
                        Depth = row.Depth,
                        Inc = row.Inc,
                        Az = row.Az,
                        North = row.North,
                        East = row.East,
                        TVD = row.TVD,
                        DL = row.DL
                    })
                    .ToList();

                SaveIfsResultsRequest saveRequest = new SaveIfsResultsRequest
                {
                    SessionId = calcRequest.SessionId,
                    FinalSurveyResults = finalSurveyResults,
                    MwdSurveyResults = mwdSurveyResults,
                    StoreInputData = false, // Input data already stored in Step 1
                    StoreCalcOutput = true,
                    CalcFilteredCi = MapCalcFilteredCi(calcRequest.SessionId, processorResult.Data.CalcOutput),
                    CalcSmoothedCi = MapCalcSmoothedCi(calcRequest.SessionId, processorResult.Data.CalcOutput),
                    CalcInterpolatedMwd = MapCalcInterpolatedMwd(calcRequest.SessionId, processorResult.Data.CalcOutput),
                    CalcTiedInc = MapCalcTiedInc(calcRequest.SessionId, processorResult.Data.CalcOutput),
                    // Workflow 7: if session was already approved and processing succeeded, keep approval so sync-back continues without manual re-approve.
                    SkipApprovalReset = WasSessionApproved(accessToken, calcRequest.SessionId)
                };

                ResultObject<bool> saveResult = _dataProviderCommunicator.PostToServer<bool>(
                    DataProviderRouteConstants.SaveIfsResults, saveRequest, accessToken);

                if (!saveResult.Success)
                {
                    _logger.LogWarning("IFS Realtime Step 3: Failed to persist results: {Message}", saveResult.Message);
                }

                // Step 4: Broadcast IFS completion to clients watching this well
                int finalCount = processorResult.Data.Results.FinalSurvey.Count;
                int mwdCount = processorResult.Data.Results.MwdReferenceSurvey.Count;
                _serverRealtimeService.BroadcastIfsComplete(calcRequest.WellId, calcRequest.SessionId, calcRequest.RunId, mwdCount, finalCount);

                result.Data = processorResult.Data;
            }
            catch (Exception ex)
            {
                string errorMsg = "Error in IFS ProcessRealtimeIfsRow workflow";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogError(ex, errorMsg);
            }

            return result;
        }

        private void ClearIfsResults(Guid sessionId, string accessToken)
        {
            _dataProviderCommunicator.PostToServer<bool>(
                DataProviderRouteConstants.SaveIfsResults,
                new SaveIfsResultsRequest
                {
                    SessionId = sessionId,
                    FinalSurveyResults = new List<IfsFinalSurvey>(),
                    MwdSurveyResults = new List<IfsMwdSurvey>(),
                    StoreInputData = false,
                    StoreCalcOutput = true,
                    CalcFilteredCi = new List<IfsCalcFilteredCi>(),
                    CalcSmoothedCi = new List<IfsCalcSmoothedCi>(),
                    CalcInterpolatedMwd = new List<IfsCalcInterpolatedMwd>(),
                    CalcTiedInc = new List<IfsCalcTiedInc>(),
                    // Only ever called from ReprocessIfs, which is auto-triggered by a well edit that already
                    // unapproved+staled the session on save. Clearing results must not reset that Stale flag.
                    SkipApprovalReset = true
                }, accessToken);
        }

        private static List<IfsCalcFilteredCi> MapCalcFilteredCi(Guid sessionId, IfsCalcOutput calcOutput)
        {
            if (calcOutput == null || calcOutput.FilteredCi == null)
                return new List<IfsCalcFilteredCi>();

            return calcOutput.FilteredCi
                .Select(row => new IfsCalcFilteredCi
                {
                    SessionId = sessionId,
                    Depth = row.Depth,
                    Inc = row.Inc,
                    Az = row.Az
                })
                .ToList();
        }

        private static List<IfsCalcSmoothedCi> MapCalcSmoothedCi(Guid sessionId, IfsCalcOutput calcOutput)
        {
            if (calcOutput == null || calcOutput.SmoothedCi == null)
                return new List<IfsCalcSmoothedCi>();

            return calcOutput.SmoothedCi
                .Select(row => new IfsCalcSmoothedCi
                {
                    SessionId = sessionId,
                    Depth = row.Depth,
                    IncSm = row.IncSm,
                    NMeas = row.NMeas,
                    AzSm = row.AzSm,
                    NMeasAz = row.NMeasAz
                })
                .ToList();
        }

        private static List<IfsCalcInterpolatedMwd> MapCalcInterpolatedMwd(Guid sessionId, IfsCalcOutput calcOutput)
        {
            if (calcOutput == null || calcOutput.InterpolatedMwd == null)
                return new List<IfsCalcInterpolatedMwd>();

            return calcOutput.InterpolatedMwd
                .Select(row => new IfsCalcInterpolatedMwd
                {
                    SessionId = sessionId,
                    Depth = row.Depth,
                    IncInterp = row.IncInterp,
                    AzInterp = row.AzInterp
                })
                .ToList();
        }

        private static List<IfsCalcTiedInc> MapCalcTiedInc(Guid sessionId, IfsCalcOutput calcOutput)
        {
            if (calcOutput == null || calcOutput.TiedInc == null)
                return new List<IfsCalcTiedInc>();

            return calcOutput.TiedInc
                .Select(row => new IfsCalcTiedInc
                {
                    SessionId = sessionId,
                    Depth = row.Depth,
                    IncSmTie = row.IncSmTie,
                    AzSmTie = row.AzSmTie
                })
                .ToList();
        }

        /// <summary>
        /// Toggles the Enabled flag on a single IFS CI input row.
        /// Disabled rows are excluded from the next IFS processing run
        /// but remain visible in the Inputs grid.
        /// </summary>
        public ResultObject<bool> SetIfsInputEnabled(string accessToken, List<IfsInputEnabledUpdate> updates)
        {
            string url = $"{DataProviderRouteConstants.SetIfsInputEnabled}";
            ResultObject<List<IfsStaleInfo>> response = _dataProviderCommunicator.PostToServer<List<IfsStaleInfo>>(url, updates, accessToken);

            var result = new ResultObject<bool> { Success = response.Success, Data = response.Success };
            if (!response.Success)
            {
                result.AddMessage(response.Message);
                return result;
            }

            // Disabling a previous IFS survey auto-unapproves + stales the session: notify clients so the
            // dashboard indicator updates and the Stale toaster fires.
            if (response.Data != null)
            {
                foreach (IfsStaleInfo staled in response.Data)
                {
                    _serverRealtimeService.BroadcastIfsApprovalChanged(staled.WellId, staled.SessionId, false);
                }
            }

            return result;
        }
        public ResultObject<bool> DeleteIfsInputs(string accessToken, List<Guid> inputIds)
        {
            string url = $"{DataProviderRouteConstants.DeleteIfsInput}";
            ResultObject<List<IfsStaleInfo>> response = _dataProviderCommunicator.PostToServer<List<IfsStaleInfo>>(url, inputIds, accessToken);

            var result = new ResultObject<bool> { Success = response.Success, Data = response.Success };
            if (!response.Success)
            {
                result.AddMessage(response.Message);
                return result;
            }

            // Deleting an approved session's IFS input auto-unapproves + stales it: notify clients so the
            // dashboard indicator updates and the Stale toaster fires.
            if (response.Data != null)
            {
                foreach (IfsStaleInfo staled in response.Data)
                {
                    _serverRealtimeService.BroadcastIfsApprovalChanged(staled.WellId, staled.SessionId, false);
                }
            }

            return result;
        }

        public ResultObject<bool> ApproveIfsSession(string accessToken, Guid sessionId, bool isApproved, string approvedBy, Guid wellId)
        {
            string url = $"{DataProviderRouteConstants.ApproveIfsSession}?sessionId={sessionId}&isApproved={isApproved}&approvedBy={Uri.EscapeDataString(approvedBy ?? "")}";
            var result = _dataProviderCommunicator.PostToServer<bool>(url, null, accessToken);
            if (result.Success)
            {
                _serverRealtimeService.BroadcastIfsApprovalChanged(wellId, sessionId, isApproved);
                if (isApproved)
                    TryPushTrajectoryPoints(wellId, accessToken);
            }
            return result;
        }

        /// <summary>
        /// Approving releases IFS results to external users, so a mapped well publishes its computed
        /// stations to the provider. Unapproving leaves published points alone; withdrawing them would
        /// delete surveys that have already synced to the rig.
        /// </summary>
        private void TryPushTrajectoryPoints(Guid wellId, string accessToken)
        {
            try
            {
                if (_serviceProvider.GetService(typeof(IWebhookService)) is not IWebhookService webhookService)
                {
                    _logger.LogWarning("[TrajectoryPush] STEP T1 ABORT: IWebhookService could not be resolved for well {WellId}", wellId);
                    return;
                }

                _logger.LogWarning("[TrajectoryPush] STEP T1: IFS approval hook invoking push for well {WellId}", wellId);
                webhookService.PushTrajectoryPointsForWell(wellId, accessToken);
            }
            catch (Exception ex)
            {
                // Never let the push fail the approval the user just made.
                _logger.LogError(ex, "[TrajectoryPush] EXCEPTION in the IFS approval hook for well {WellId}", wellId);
            }
        }
    }
}
