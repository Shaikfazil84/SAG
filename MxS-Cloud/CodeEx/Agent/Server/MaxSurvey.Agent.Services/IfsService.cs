using MaxSurvey.Agent.Common.Constants;
using MaxSurvey.Agent.Common.Constants.Routes;
using MaxSurvey.Agent.Common.Enums;
using MaxSurvey.Agent.Common.Helpers;
using MaxSurvey.Agent.Common.Interfaces;
using MaxSurvey.Agent.Common.Interfaces.IServiceManager;
using MaxSurvey.Agent.Common.Models;
using MaxSurvey.Agent.Common.Models.Ifs;
using MaxSurvey.Agent.Common.Models.Results;
using MaxSurvey.Agent.Infrastructure.Events;
using MaxSurvey.Agent.Infrastructure.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Practices.Prism.Events;
using Newtonsoft.Json;
using RestSharp;
using Serilog;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Services
{
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export(typeof(IIfsService))]
    public class IfsService : IIfsService
    {
        private readonly IWellMonitor _wellMonitor;
        private readonly IMxSWebAppCommunicator _mxSWebAppCommunicator;
        private readonly IServerRealtimeService _clientRealtimeservice;
        private readonly IEventAggregator _eventAggregator;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<IfsService> _logger;
        private readonly IIfsReceiveService _ifsReceiveService;

        private string _token = string.Empty;

        // The selected record/description that IFS auto-processing is scoped to.
        private string _selectedRecordName = string.Empty;
        private string _selectedDescription = string.Empty;

        // User-selected variable name mappings for IFS data extraction.
        private string _depthVarName = IfsConstants.DepthVarName;
        private string _inclinationVarName = IfsConstants.InclinationVarName;
        private string _azimuthVarName = IfsConstants.AzimuthVarName;

        // Prevents concurrent IFS auto-processing runs for the same record.
        private readonly SemaphoreSlim _autoProcessSemaphore = new SemaphoreSlim(1, 1);

        [ImportingConstructor]
        public IfsService(
            ILoggerFactory loggerFactory,
            IWellMonitor wellMonitor,
            IMxSWebAppCommunicator mxSWebAppCommunicator,
            IServerRealtimeService clientRealtimeservice,
            IEventAggregator eventAggregator,
            IHttpContextAccessor httpContextAccessor,
            IIfsReceiveService ifsReceiveService)
        {
            _logger = loggerFactory.CreateLogger<IfsService>();
            _wellMonitor = wellMonitor;
            _mxSWebAppCommunicator = mxSWebAppCommunicator;
            _clientRealtimeservice = clientRealtimeservice;
            _eventAggregator = eventAggregator;
            _httpContextAccessor = httpContextAccessor;
            _ifsReceiveService = ifsReceiveService;
        }

        public ResultObject<List<string>> GetRecordNames(string well, string run)
        {
            var result = new ResultObject<List<string>>();
            try
            {
                List<string> recordNames = _wellMonitor.GetRecordNames(well, run);

                // Filter to the known Sperry INC datasets ("Sperry RT INC Datasets List"):
                // show only records that BOTH exist in this well/run AND are whitelisted INC records.
                result.Data = (recordNames ?? new List<string>())
                    .Where(r => !string.IsNullOrWhiteSpace(r) && IfsConstants.KnownIncRecordNames.Contains(r.Trim()))
                    .ToList();
                result.Success = true;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to get record names from InSite");
                result.Success = false;
                result.Message = $"Failed to get record names: {ex.Message}";
            }
            return result;
        }

        public List<string> GetDescriptionsForRecord(string well, string run, string recordName)
        {
            List<string> descriptions = _wellMonitor.GetRecordDescriptions(recordName, well, run);

            // Filter to the whitelisted (RecordName|Description) INC datasets that exist in this well.
            return (descriptions ?? new List<string>())
                .Where(d => IfsConstants.KnownIncDatasetKeys.Contains((recordName ?? string.Empty).Trim() + "|" + (d ?? string.Empty).Trim()))
                .ToList();
        }

        public ResultObject<List<string>> GetVariableNames(string well, string run, string recordName, string description)
        {
            var result = new ResultObject<List<string>>();
            try
            {
                List<string> variableNames = _wellMonitor.GetVariableNames(well, run, recordName, description);
                result.Data = variableNames;
                result.Success = true;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to get variable names from InSite");
                result.Success = false;
                result.Message = $"Failed to get variable names: {ex.Message}";
            }
            return result;
        }

        public ResultObject<List<IfsRecordInfo>> GetAvailableIfsRecords(string well, string run)
        {
            var result = new ResultObject<List<IfsRecordInfo>>();
            try
            {
                List<string> recordNames = _wellMonitor.GetRecordNames(well, run);

                List<IfsRecordInfo> records = new List<IfsRecordInfo>();
                foreach (string recName in recordNames)
                {
                    // Only known Sperry INC records ("Sperry RT INC Datasets List").
                    if (string.IsNullOrWhiteSpace(recName) || !IfsConstants.KnownIncRecordNames.Contains(recName.Trim()))
                        continue;

                    List<string> descriptions = _wellMonitor.GetRecordDescriptions(recName, well, run);
                    foreach (string desc in descriptions)
                    {
                        // Only whitelisted (RecordName|Description) pairs present in this well.
                        if (!IfsConstants.KnownIncDatasetKeys.Contains(recName.Trim() + "|" + (desc ?? string.Empty).Trim()))
                            continue;

                        records.Add(new IfsRecordInfo
                        {
                            RecordName = recName,
                            Description = desc
                        });
                    }
                }

                result.Data = records;
                result.Success = true;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to get available IFS records");
                result.Success = false;
                result.Message = $"Failed to get IFS records: {ex.Message}";
            }

            return result;
        }

        public ResultObject<IfsProcessRequest> GetIfsDataFromInsite(string well, string run, string recordName, string description)
        {
            var result = new ResultObject<IfsProcessRequest>();
            try
            {
                IfsLimitConfig limitConfig = ReadIfsConfig(well, run, description);

                // Read IFS data record — all rows are CI (Depth + Inclination only)
                string ifsDataKey = well + "|" + run + "|" + recordName + "|" + description;
                List<DataPacket> ifsRows = _wellMonitor.GetRows(ifsDataKey);

                if (IfsConstants.SurveyRecordName.Equals(recordName, StringComparison.OrdinalIgnoreCase))
                {
                    string disabledKey = well + "|" + run + "|" + MxSConstants.SurveyDisabledRecordName + "|" + description;
                    List<DataPacket> disabledRows = _wellMonitor.GetRows(disabledKey);
                    if (disabledRows != null && disabledRows.Any())
                    {
                        if (ifsRows == null) ifsRows = new List<DataPacket>();
                        ifsRows.AddRange(disabledRows);
                    }
                }

                if (ifsRows == null || !ifsRows.Any())
                {
                    result.Success = false;
                    result.Message = $"No IFS data found for description '{description}'";
                    return result;
                }

                // Validate that the selected record contains the required IFS columns (Depth, Inclination).
                // ADI only includes keys in DataRow for variables with non-null values in that row,
                bool hasDepthCol = ifsRows.Any(p => p.DataRow != null && p.DataRow.ContainsKey(_depthVarName));
                bool hasIncCol = ifsRows.Any(p => p.DataRow != null && p.DataRow.ContainsKey(_inclinationVarName));
                if (!hasDepthCol || !hasIncCol)
                {
                    result.Success = false;
                    result.Message = $"Selected record '{recordName}/{description}' does not contain required IFS columns ({_depthVarName}, {_inclinationVarName}). Please select a valid IFS record.";
                    return result;
                }

                List<IfsCiReading> ciData = new List<IfsCiReading>();

                // Dynamically find the Activity column — header varies per record
                string activityColumnName = FindActivityColumn(ifsRows);

                // Survey record: find "Short of Full Survey" and "Primary or Steering" columns
                // for the additional filter (only rows where both are blank).
                bool isSurveyRecord = IfsConstants.SurveyRecordName.Equals(recordName, StringComparison.OrdinalIgnoreCase);
                string shortOfFullCol = null;
                string primaryOrSteeringCol = null;
                string surveySourceCol = null;
                if (isSurveyRecord)
                {
                    shortOfFullCol = FindColumnByPartialName(ifsRows, IfsConstants.ShortOfFullSurveyVarName);
                    primaryOrSteeringCol = FindColumnByPartialName(ifsRows, IfsConstants.PrimaryOrSteeringVarName);
                    surveySourceCol = FindColumnByPartialName(ifsRows, IfsConstants.SurveySourceVarName);
                }

                int skippedActivity = 0;
                int skippedSurveyFilter = 0;
                int skippedDepth = 0;

                foreach (DataPacket packet in ifsRows)
                {
                    // Always filter: skip non-drilling rows based on Activity column
                    if (activityColumnName != null && packet.DataRow != null && packet.DataRow.ContainsKey(activityColumnName))
                    {
                        object activityObj = packet.DataRow[activityColumnName];
                        if (activityObj != null && !IsDrillingActivity(activityObj))
                        {
                            skippedActivity++;
                            continue;
                        }
                    }

                    // Survey record: skip rows where "Survey S/F" is non-blank, "Survey P/S" is non-blank,
                    // or the row isn't sourced from the PCDC continuous-inclination tool.
                    if (isSurveyRecord)
                    {
                        if (IsColumnNonBlank(packet, shortOfFullCol) || IsColumnNonBlank(packet, primaryOrSteeringCol) || !IsPcdcSource(packet, surveySourceCol))
                        {
                            skippedSurveyFilter++;
                            continue;
                        }
                    }

                    double depth = GetDoubleValue(packet, _depthVarName);

                    // Skip rows with invalid depth (0 or negative)
                    if (depth <= 0) { skippedDepth++; continue; }

                    if (!HasNumericValue(packet, _inclinationVarName)) continue;

                    double inclination = GetDoubleValue(packet, _inclinationVarName);

                    // Workflow rule 4: -999.25 sentinel treated as null (skip when Inc is sentinel).
                    if (System.Math.Abs(inclination - (-999.25)) < 0.001) { continue; }

                    // Read Azimuth once so we can apply the blank-Inc-AND-blank-Azi skip (workflow rule 3).
                    bool hasAzInPacket = !string.IsNullOrEmpty(_azimuthVarName) && packet.DataRow != null && packet.DataRow.ContainsKey(_azimuthVarName);
                    double? azValue = null;
                    if (hasAzInPacket && HasNumericValue(packet, _azimuthVarName))
                    {
                        double azRaw = GetDoubleValue(packet, _azimuthVarName);
                        if (System.Math.Abs(azRaw - (-999.25)) >= 0.001) azValue = azRaw;
                    }

                    var reading = new IfsCiReading
                    {
                        Depth = depth,
                        Inc = inclination
                    };

                    // Read Time & Date for duplicate detection (same as MaxSurvey survey handling)
                    if (packet.DataRow != null && packet.DataRow.ContainsKey(IfsConstants.TimeDateVarName))
                    {
                        object timeObj = packet.DataRow[IfsConstants.TimeDateVarName];
                        if (timeObj != null && !(timeObj is System.DBNull))
                        {
                            if (timeObj is System.DateTime dt)
                                reading.DateTime = dt;
                            else if (System.DateTime.TryParse(timeObj.ToString(), out System.DateTime parsed))
                                reading.DateTime = parsed;
                        }
                    }

                    if (azValue.HasValue)
                    {
                        reading.Az = azValue.Value;
                    }

                    ciData.Add(reading);
                }

                // Agent-side duplicate removal — same as Survey Realtime's RemoveSkippedSurveys.
                // InSite records can contain duplicate rows (same DateTime + Depth). Remove them
                // before sending to the server to avoid redundant processing.
                int beforeDedup = ciData.Count;
                ciData = RemoveDuplicateCiReadings(ciData);
                if (ciData.Count < beforeDedup)
                {
                    Log.Information("IFS: Removed {Removed} duplicate CI row(s) (same Time & Date + Depth). {Remaining} rows remain.",
                        beforeDedup - ciData.Count, ciData.Count);
                }

                if (ciData.Count == 0)
                {
                    result.Success = false;

                    // Build a meaningful message explaining which filter removed all rows.
                    var reasons = new System.Text.StringBuilder();
                    reasons.Append($"No valid CI readings found in '{recordName}/{description}'.");
                    if (skippedSurveyFilter > 0)
                        reasons.Append($" {skippedSurveyFilter} row(s) excluded by Survey S/F, Survey P/S, or Survey Source filter (only blank S/F, blank P/S, Source=PCDC rows are accepted).");
                    if (skippedActivity > 0)
                        reasons.Append($" {skippedActivity} row(s) excluded by Activity filter (non-Drilling).");
                    if (skippedDepth > 0)
                        reasons.Append($" {skippedDepth} row(s) excluded due to zero or negative depth.");

                    result.Message = reasons.ToString();
                    return result;
                }

                if (limitConfig.StartDepth <= 0 && ciData.Count > 0)
                {
                    List<IfsCiReading> sortedByDepth = ciData.OrderBy(c => c.Depth).ToList();
                    double firstDepth = sortedByDepth[0].Depth;
                    double lastDepth = sortedByDepth[sortedByDepth.Count - 1].Depth;
                    limitConfig.StartDepth = (firstDepth + lastDepth) / 2.0;
                }

                //var runData = _wellMonitor.GetRunData(run);
                IfsProcessRequest payload = new IfsProcessRequest
                {
                    Inputs = new IfsProcessInputs
                    {
                        CiData = ciData
                    },
                    WellInfo = new IfsWellInfo
                    {
                        InsiteWellId = _wellMonitor.WellID,
                        RunNumber = run,
                        SerialNumber = null,
                        RecordName = recordName,
                        Description = description
                    },
                    LimitConfig = limitConfig,
                    StoreInputData = true,
                    InputMode = MxSIfsInputMode.Append
                };

                result.Data = payload;
                result.Success = true;

                _clientRealtimeservice.BroadcastAgentMessage(
                    $"IFS data read: {ciData.Count} CI readings",
                    MxSSaveCallerEnum.Agent);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to read IFS data from InSite");
                result.Success = false;
                result.Message = $"Failed to read IFS data: {ex.Message}";
            }

            return result;
        }

        public ResultObject<IfsCalculationResponse> SubmitIfsToWebApp(string well, string run, string recordName, string description, string token)
        {
            var result = new ResultObject<IfsCalculationResponse>();
            try
            {
                ResultObject<IfsProcessRequest> readResult = GetIfsDataFromInsite(well, run, recordName, description);
                if (!readResult.Success)
                {
                    result.Success = false;
                    result.Message = readResult.Message;
                    return result;
                }

                _clientRealtimeservice.BroadcastAgentMessage(
                    "Submitting IFS data to MaxSurvey server...", MxSSaveCallerEnum.Agent);

                var request = _mxSWebAppCommunicator.CreateRequest(Method.POST, MxSWebAppEndPointConstants.ProcessIfs);
                var json = JsonConvert.SerializeObject(readResult.Data);
                request.AddParameter("application/json; charset=utf-8", json, ParameterType.RequestBody);
                request.RequestFormat = DataFormat.Json;

                var response = _mxSWebAppCommunicator.Execute<ResultObject<IfsCalculationResponse>>(request, token);

                if (response != null && response.Success)
                {
                    result.Success = true;
                    result.Data = response.Data;

                    int finalCount = response.Data?.Results?.FinalSurvey?.Count ?? 0;
                    int mwdCount = response.Data?.Results?.MwdReferenceSurvey?.Count ?? 0;
                    _clientRealtimeservice.BroadcastAgentMessage(
                        "IFS data processed successfully", MxSSaveCallerEnum.Agent);
                    _clientRealtimeservice.BroadcastIfsProcessingComplete(
                        description, true, mwdCount, finalCount, "Processed successfully");
                }
                else
                {
                    result.Success = false;
                    result.Message = response?.Message ?? "Failed to submit IFS data to WebApp";
                    Log.Warning($"IFS submission failed: {result.Message}");
                    _clientRealtimeservice.BroadcastAgentMessage(
                        $"IFS processing failed: {result.Message}", MxSSaveCallerEnum.Agent);
                    _clientRealtimeservice.BroadcastIfsProcessingComplete(
                        description, false, 0, 0, result.Message);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to submit IFS data to WebApp");
                result.Success = false;
                result.Message = $"Failed to submit IFS data: {ex.Message}";
            }

            return result;
        }

        /// <summary>
        /// Reads the latest row from ADI for the given IFS description and determines
        /// the new row by comparing with a tracked depth set. Sends only the new row
        /// to the WebApp for realtime processing.
        /// </summary>
        public ResultObject<IfsCalculationResponse> SubmitRealtimeIfsRow(IfsRealtimeRowRequest request, string token)
        {
            var result = new ResultObject<IfsCalculationResponse>();
            try
            {
                _clientRealtimeservice.BroadcastAgentMessage(
                    $"Submitting IFS CI row (depth={request.Depth:F2}) to server...",
                    MxSSaveCallerEnum.Agent);

                var restRequest = _mxSWebAppCommunicator.CreateRequest(Method.POST, MxSWebAppEndPointConstants.ProcessRealtimeIfsRow);
                var json = JsonConvert.SerializeObject(request);
                restRequest.AddParameter("application/json; charset=utf-8", json, ParameterType.RequestBody);
                restRequest.RequestFormat = DataFormat.Json;

                var response = _mxSWebAppCommunicator.Execute<ResultObject<IfsCalculationResponse>>(restRequest, token);

                if (response != null && response.Success)
                {
                    result.Success = true;
                    result.Data = response.Data;
                    _clientRealtimeservice.BroadcastAgentMessage(
                        $"IFS realtime row processed (depth={request.Depth:F2})", MxSSaveCallerEnum.Agent);

                    // Broadcast to web client for live monitoring UI update
                    int finalCount = response.Data?.Results?.FinalSurvey?.Count ?? 0;
                    int mwdCount = response.Data?.Results?.MwdReferenceSurvey?.Count ?? 0;
                    _clientRealtimeservice.BroadcastIfsProcessingComplete(
                        request.WellInfo?.RecordName ?? string.Empty,
                        true, mwdCount, finalCount, $"Processed depth {request.Depth:F2}");
                }
                else
                {
                    result.Success = false;
                    result.Message = response?.Message ?? "Failed to submit IFS realtime row";

                    // "Insufficient" / "waiting for" are not errors — row was stored, just not enough data yet
                    if (result.Message.Contains("Insufficient") || result.Message.Contains("waiting for"))
                    {
                        _clientRealtimeservice.BroadcastAgentMessage(
                            $"IFS row stored (depth={request.Depth:F2}), awaiting more data", MxSSaveCallerEnum.Agent);

                        // Notify web client — row stored but waiting for sufficient data
                        _clientRealtimeservice.BroadcastIfsProcessingComplete(
                            request.WellInfo?.RecordName ?? string.Empty,
                            false, 0, 0, result.Message);
                    }
                    else
                    {
                        Log.Warning("IFS realtime row submission failed: {Message}", result.Message);
                        _clientRealtimeservice.BroadcastAgentMessage(
                            $"IFS realtime processing failed: {result.Message}", MxSSaveCallerEnum.Agent);

                        // Notify web client of failure
                        _clientRealtimeservice.BroadcastIfsProcessingComplete(
                            request.WellInfo?.RecordName ?? string.Empty,
                            false, 0, 0, result.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to submit IFS realtime row");
                result.Success = false;
                result.Message = $"Failed to submit IFS realtime row: {ex.Message}";
            }

            return result;
        }

        private IfsLimitConfig ReadIfsConfig(string well, string run, string description)
        {
            try
            {
                string configKey = well + "|" + run + "|" + IfsConstants.IfsConfigRecordName + "|" + description;
                List<DataPacket> rows = _wellMonitor.GetRows(configKey);

                if (rows == null || !rows.Any())
                {
                    return GetDefaultLimitConfig();
                }

                DataPacket configRow = rows.First();

                double incDiffLimit = GetDoubleValue(configRow, IfsConstants.IfsIncDiffLimitVarName);
                double depthIncrement = GetDoubleValue(configRow, IfsConstants.IfsDepthIncVarName);
                double minNMeas = GetDoubleValue(configRow, IfsConstants.IfsMinNMeasVarName);
                double startDepth = GetDoubleValue(configRow, IfsConstants.IfsStartDepthVarName);

                var config = new IfsLimitConfig
                {
                    IncDiffLimit = incDiffLimit > 0 ? incDiffLimit : IfsConstants.DefaultIncDiffLimit,
                    DepthIncrement = depthIncrement > 0 ? depthIncrement : IfsConstants.DefaultDepthIncrement,
                    MinNMeas = (int)(minNMeas > 0 ? minNMeas : IfsConstants.DefaultMinNMeas),
                    StartDepth = startDepth,  // 0 is handled after CI data is read
                    TieMWD = GetDoubleValue(configRow, IfsConstants.IfsTieMwdVarName) >= 1.0,
                    UseAngDiffFilter = GetDoubleValue(configRow, IfsConstants.IfsUseAngDiffFilterVarName) >= 1.0
                };

                return config;
            }
            catch (Exception ex)
            {
                return GetDefaultLimitConfig();
            }
        }

        private static IfsLimitConfig GetDefaultLimitConfig()
        {
            return new IfsLimitConfig
            {
                IncDiffLimit = IfsConstants.DefaultIncDiffLimit,
                DepthIncrement = IfsConstants.DefaultDepthIncrement,
                MinNMeas = IfsConstants.DefaultMinNMeas,
                StartDepth = 0,  // will be set from 4th CI row depth
                TieMWD = true,
                UseAngDiffFilter = false
            };
        }

        private double GetDoubleValue(DataPacket packet, string variableName)
        {
            if (packet.DataRow != null && packet.DataRow.ContainsKey(variableName))
            {
                object value = packet.DataRow[variableName];
                if (value == null || value is DBNull)
                    return 0.0;
                if (value is double d)
                    return d;
                if (value is float f)
                    return f;
                if (value is int i)
                    return i;
                if (double.TryParse(value.ToString(), out double parsed))
                    return parsed;
            }
            return 0.0;
        }

        /// <summary>
        /// Checks whether the packet contains a non-null numeric value for the given variable.
        /// Used to skip CI rows where Inc is null/DBNull — matching VBA behaviour where only
        /// cells with actual values are processed (blank cells are never part of the CI range).
        /// </summary>
        private bool HasNumericValue(DataPacket packet, string variableName)
        {
            if (packet.DataRow == null || !packet.DataRow.ContainsKey(variableName))
                return false;
            object value = packet.DataRow[variableName];
            if (value == null || value is DBNull)
                return false;
            if (value is double || value is float || value is int)
                return true;
            return double.TryParse(value.ToString(), out _);
        }

        /// <summary>
        /// Finds the Activity column name by scanning DataRow keys for any header containing "Activity".
        /// Handles varying names across records (e.g., "T/D Activity", "Continuous Activity").
        /// Returns null if no Activity column is found (filtering is skipped).
        /// </summary>
        private string FindActivityColumn(List<DataPacket> rows)
        {
            foreach (DataPacket packet in rows)
            {
                if (packet.DataRow == null) continue;
                foreach (string key in packet.DataRow.Keys)
                {
                    if (key.IndexOf("Activity", StringComparison.OrdinalIgnoreCase) >= 0)
                        return key;
                }
            }
            return null;
        }

        /// <summary>
        /// Finds a column by partial name match (case-insensitive contains).
        /// Used for Survey-specific columns like "Short of Full Survey" and "Primary or Steering".
        /// </summary>
        private string FindColumnByPartialName(List<DataPacket> rows, string partialName)
        {
            foreach (DataPacket packet in rows)
            {
                if (packet.DataRow == null) continue;
                foreach (string key in packet.DataRow.Keys)
                {
                    if (key.IndexOf(partialName, StringComparison.OrdinalIgnoreCase) >= 0)
                        return key;
                }
            }
            return null;
        }

        /// <summary>
        /// Returns true if the specified column exists in the packet and has a non-blank value.
        /// A value is considered "blank" if it is null, DBNull, or a whitespace-only string.
        /// </summary>
        private bool IsColumnNonBlank(DataPacket packet, string columnName)
        {
            if (string.IsNullOrEmpty(columnName) || packet.DataRow == null || !packet.DataRow.ContainsKey(columnName))
                return false;

            object val = packet.DataRow[columnName];
            if (val == null || val is System.DBNull)
                return false;

            string strVal = val.ToString();
            return !string.IsNullOrWhiteSpace(strVal);
        }

        /// <summary>
        /// Returns true only if the given column holds the PCDC tool source value.
        /// Missing column or blank/other source values are treated as NOT PCDC (row excluded).
        /// </summary>
        private bool IsPcdcSource(DataPacket packet, string columnName)
        {
            if (string.IsNullOrEmpty(columnName) || packet.DataRow == null || !packet.DataRow.ContainsKey(columnName))
                return false;

            object val = packet.DataRow[columnName];
            if (val == null || val is System.DBNull)
                return false;

            return val.ToString().IndexOf(IfsConstants.PcdcSourceValue, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        /// <summary>
        /// Determines if the Activity value represents "Drilling".
        /// Handles both numeric (1 = Drilling) and string ("Drilling") representations.
        /// </summary>
        private bool IsDrillingActivity(object activityValue)
        {
            if (activityValue is string strVal)
                return strVal.IndexOf("Drilling", StringComparison.OrdinalIgnoreCase) >= 0;
            if (activityValue is ushort usVal)
                return usVal == IfsConstants.DrillingActivityValue;
            if (activityValue is int iVal)
                return iVal == IfsConstants.DrillingActivityValue;
            if (activityValue is double dVal)
                return (int)dVal == IfsConstants.DrillingActivityValue;
            if (ushort.TryParse(activityValue.ToString(), out ushort parsed))
                return parsed == IfsConstants.DrillingActivityValue;
            return true; // If we can't determine the activity type, include the row
        }

        /// <summary>
        /// Removes duplicate CI readings from the list. A duplicate is a row with the same
        /// Depth (compared with floating-point tolerance). Keeps the first occurrence,
        /// skips subsequent duplicates.
        /// </summary>
        private List<IfsCiReading> RemoveDuplicateCiReadings(List<IfsCiReading> ciData)
        {
            var unique = new List<IfsCiReading>();
            var seen = new HashSet<(double Depth, double Inc, double? Az)>();
            foreach (var reading in ciData)
            {

                if (!seen.Add(IfsRowIdentity.Build(reading.Depth, reading.Inc, reading.Az)))
                {
                    Log.Information("IFS: Skipping duplicate CI row with same Depth ({Depth}), Inc ({Inc}), Az ({Az})",
                        reading.Depth, reading.Inc, reading.Az);
                    _clientRealtimeservice.BroadcastAgentMessage(
                        string.Format("IFS: Skipping duplicate CI row with same Depth ({0}), Inc ({1}), Az ({2})", reading.Depth, reading.Inc, reading.Az),
                        MxSSaveCallerEnum.Agent);
                }
                else
                {
                    unique.Add(reading);
                }
            }
            return unique;
        }

        #region Auto-Processing (Realtime IFS)

        /// <summary>
        /// Subscribe to IfsRecordChangeEvent. From this point on, any IFS record
        /// change detected by AdiWellMonitor triggers a full IFS process automatically.
        /// Called by WellDataEventManager when Send is enabled and by MxSAgentController.Apply.
        /// Does NOT process existing data — use SendAll to send all existing IFS data.
        /// </summary>
        public void StartAutoProcessing(string recordName, string description, string depthVar = null, string incVar = null, string azVar = null)
        {
            _selectedRecordName = recordName ?? string.Empty;
            _selectedDescription = description ?? string.Empty;
            _depthVarName = !string.IsNullOrWhiteSpace(depthVar) ? depthVar : IfsConstants.DepthVarName;
            _inclinationVarName = !string.IsNullOrWhiteSpace(incVar) ? incVar : IfsConstants.InclinationVarName;
            _azimuthVarName = !string.IsNullOrWhiteSpace(azVar) ? azVar : IfsConstants.AzimuthVarName;
            UpdateToken();

            // Register the selected IFS record for ADI monitoring so change/realtime events fire
            _wellMonitor.SetIfsRecordKey(_selectedRecordName, _selectedDescription);
            _wellMonitor.AddNewRecordsForMonitoring(new List<string> { _selectedRecordName + "|" + _selectedDescription });

            _eventAggregator.GetEvent<IfsRealtimeDataEvent>().SubscribeAfterUnsubscribe(IfsRealtimeDataHandler);
            _eventAggregator.GetEvent<IfsRecordChangeEvent>().SubscribeAfterUnsubscribe(OnIfsRecordChanged);
            //_eventAggregator.GetEvent<ReceiveBroadcastWellIDEvent>().SubscribeAfterUnsubscribe(OnSurveyDataChanged);

            // Pin the well to the WebApp SignalR group so the Agent receives
            // group-scoped broadcasts like OnSimpleReceive (survey changes).
            _ifsReceiveService.PinWellToWebAppHub();

            _clientRealtimeservice.BroadcastAgentMessage("IFS auto-processing enabled", MxSSaveCallerEnum.Agent);
        }

        /// <summary>
        /// Unsubscribe from IFS events. Auto-processing stops immediately.
        /// </summary>
        public void StopAutoProcessing()
        {
            _eventAggregator.GetEvent<IfsRealtimeDataEvent>().Unsubscribe(IfsRealtimeDataHandler);
            _eventAggregator.GetEvent<IfsRecordChangeEvent>().Unsubscribe(OnIfsRecordChanged);
            //_eventAggregator.GetEvent<ReceiveBroadcastWellIDEvent>().Unsubscribe(OnSurveyDataChanged);
            _clientRealtimeservice.BroadcastAgentMessage("IFS auto-processing disabled", MxSSaveCallerEnum.Agent);
        }

        /// <summary>
        /// Handler for ReceiveBroadcastWellIDEvent — triggered when the WebApp saves new
        /// survey data (MWD stations). IFS uses MWD as reference stations, so when MWD
        /// data changes, IFS must re-process to incorporate the updated references.
        /// </summary>
        private void OnSurveyDataChanged(BroadcastWellPayload payload)
        {
            if (string.IsNullOrWhiteSpace(_selectedRecordName) || string.IsNullOrWhiteSpace(_selectedDescription))
                return;

            Task.Run(() =>
            {
                try
                {
                    string well = _wellMonitor.WellID;
                    string run = _wellMonitor.RunNumber;

                    if (string.IsNullOrWhiteSpace(well) || string.IsNullOrWhiteSpace(run))
                        return;

                    Log.Information("IFS: New survey data detected — re-processing with updated MWD references");
                    _clientRealtimeservice.BroadcastAgentMessage(
                        "IFS: New MWD survey received — re-processing IFS", MxSSaveCallerEnum.Agent);

                    ResultObject<IfsCalculationResponse> result = SubmitIfsToWebApp(
                        well, run, _selectedRecordName, _selectedDescription, _token);

                    if (!result.Success)
                    {
                        Log.Warning("IFS re-processing on survey change failed: {Message}", result.Message);
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "IFS re-processing on survey change exception");
                }
            });
        }

        /// <summary>
        /// Handler for IfsRealtimeDataEvent — receives a single new DataPacket from ADI's
        /// realtime buffer (same pattern as Survey's RealtimeDataHandler).
        /// ADI only delivers genuinely new rows, so no count tracking is needed.
        /// Validates the row and sends it to MaxSurvey via SubmitRealtimeIfsRow.
        /// </summary>
        private void IfsRealtimeDataHandler(DataPacket data)
        {
            if (string.IsNullOrWhiteSpace(_selectedRecordName) || string.IsNullOrWhiteSpace(_selectedDescription))
                return;

            // Only process the selected record + description - when the selection is "Survey", also accept
            // realtime changes from the paired "Survey Disabled" record (PCDC continuous rows) with the same description.
            string recordDescKey = GetRecordDescriptionFromKey(data.Key);
            bool isSelectedRecord = string.Equals(recordDescKey, _selectedRecordName + "|" + _selectedDescription, StringComparison.OrdinalIgnoreCase);
            bool isPairedDisabledRecord = IfsConstants.SurveyRecordName.Equals(_selectedRecordName, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(recordDescKey, MxSConstants.SurveyDisabledRecordName + "|" + _selectedDescription, StringComparison.OrdinalIgnoreCase);
            if (!isSelectedRecord && !isPairedDisabledRecord)
                return;

            Task.Run(async () =>
            {
                await _autoProcessSemaphore.WaitAsync();
                try
                {
                    if (data.DataRow == null) return;

                    // Activity filter — skip non-drilling rows
                    string activityCol = null;
                    foreach (string key in data.DataRow.Keys)
                    {
                        if (key.IndexOf("Activity", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            activityCol = key;
                            break;
                        }
                    }
                    if (activityCol != null && data.DataRow.ContainsKey(activityCol))
                    {
                        object activityObj = data.DataRow[activityCol];
                        if (activityObj != null && !IsDrillingActivity(activityObj))
                            return;
                    }

                    //Survey Record Validation in Realtime for IFS Processing
                    if (IfsConstants.SurveyRecordName.Equals(_selectedRecordName, StringComparison.OrdinalIgnoreCase))
                    {
                        string sfCol = null, psCol = null, sourceCol = null;
                        foreach (string k in data.DataRow.Keys)
                        {
                            if (sfCol == null && k.IndexOf(IfsConstants.ShortOfFullSurveyVarName, StringComparison.OrdinalIgnoreCase) >= 0)
                                sfCol = k;
                            if (psCol == null && k.IndexOf(IfsConstants.PrimaryOrSteeringVarName, StringComparison.OrdinalIgnoreCase) >= 0)
                                psCol = k;
                            if (sourceCol == null && k.IndexOf(IfsConstants.SurveySourceVarName, StringComparison.OrdinalIgnoreCase) >= 0)
                                sourceCol = k;
                        }
                        if (IsColumnNonBlank(data, sfCol) || IsColumnNonBlank(data, psCol) || !IsPcdcSource(data, sourceCol))
                            return;
                    }

                    double depth = GetDoubleValue(data, _depthVarName);
                    if (depth <= 0) return;

                    if (!HasNumericValue(data, _inclinationVarName)) return;

                    double inclination = GetDoubleValue(data, _inclinationVarName);

                    string run = GetRunFromKey(data.Key);
                    string recordName = GetRecordNameFromKey(data.Key);
                    string description = GetDescriptionFromKey(data.Key);

                    IfsLimitConfig limitConfig = ReadIfsConfig(_wellMonitor.WellID, run, description);

                    if (limitConfig.StartDepth <= 0)
                    {
                        string ifsDataKey = _wellMonitor.WellID + "|" + run + "|" + recordName + "|" + description;
                        List<DataPacket> existingRows = _wellMonitor.GetRows(ifsDataKey);
                        List<double> depths = (existingRows ?? new List<DataPacket>())
                            .Where(p => p.DataRow != null && p.DataRow.ContainsKey(_depthVarName))
                            .Select(p => GetDoubleValue(p, _depthVarName))
                            .Where(d => d > 0)
                            .ToList();
                        if (!depths.Contains(depth)) depths.Add(depth);

                        if (depths.Count < 2)
                        {
                            limitConfig.StartDepth = depth;
                        }
                        else
                        {
                            limitConfig.StartDepth = (depths.Min() + depths.Max()) / 2.0;
                        }
                    }

                    IfsRealtimeRowRequest rowRequest = new IfsRealtimeRowRequest
                    {
                        WellInfo = new IfsWellInfo
                        {
                            InsiteWellId = _wellMonitor.WellID,
                            RunNumber = run,
                            RecordName = recordName,
                            Description = description
                        },
                        LimitConfig = limitConfig,
                        Depth = depth,
                        Inc = inclination
                    };

                    // Read Time & Date for duplicate detection
                    if (data.DataRow.ContainsKey(IfsConstants.TimeDateVarName))
                    {
                        object timeObj = data.DataRow[IfsConstants.TimeDateVarName];
                        if (timeObj != null && !(timeObj is System.DBNull))
                        {
                            if (timeObj is System.DateTime dt)
                                rowRequest.DateTime = dt;
                            else if (System.DateTime.TryParse(timeObj.ToString(), out System.DateTime parsed))
                                rowRequest.DateTime = parsed;
                        }
                    }

                    // Azimuth is optional
                    if (!string.IsNullOrEmpty(_azimuthVarName) && data.DataRow.ContainsKey(_azimuthVarName))
                    {
                        rowRequest.Az = GetDoubleValue(data, _azimuthVarName);
                    }

                    ResultObject<IfsCalculationResponse> rowResult = SubmitRealtimeIfsRow(rowRequest, _token);

                    if (!rowResult.Success && rowResult.Message != null
                        && !rowResult.Message.Contains("Insufficient")
                        && !rowResult.Message.Contains("waiting for"))
                    {
                        Log.Warning("IFS realtime row failed at depth {Depth}: {Message}", depth, rowResult.Message);
                        _clientRealtimeservice.BroadcastAgentMessage(
                            $"IFS realtime row failed at depth {depth:F2}: {rowResult.Message}", MxSSaveCallerEnum.Agent);
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "IFS realtime data handler exception");
                    _clientRealtimeservice.BroadcastAgentMessage(
                        $"IFS realtime error: {ex.Message}", MxSSaveCallerEnum.Agent);
                }
                finally
                {
                    _autoProcessSemaphore.Release();
                }
            });
        }

        /// <summary>
        /// Handler for IfsRecordChangeEvent — fires when an existing IFS record is modified
        /// in InSite (same pattern as Survey's RecordDataChangeHandler).
        /// Reads all rows and submits the full dataset via SubmitIfsToWebApp.
        /// Server handles duplicates.
        /// </summary>
        private void OnIfsRecordChanged(string ifsKey)
        {
            string[] parts = ifsKey.Split('|');
            if (parts.Length != 4)
            {
                Log.Warning($"IFS auto-processing skipped: unexpected key format '{ifsKey}'");
                return;
            }

            string recordName = parts[2];
            string description = parts[3];

            // Only react to changes on the selected record and description
            if (!string.Equals(recordName, _selectedRecordName, StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(description, _selectedDescription, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            Task.Run(async () =>
            {
                await _autoProcessSemaphore.WaitAsync();
                try
                {
                    string well = _wellMonitor.WellID;
                    string run = _wellMonitor.RunNumber;

                    Log.Information("IFS: Record change detected — reprocessing all data for '{Description}'", description);
                    _clientRealtimeservice.BroadcastAgentMessage(
                        $"IFS: Record change detected — reprocessing for '{description}'", MxSSaveCallerEnum.Agent);

                    ResultObject<IfsCalculationResponse> result = SubmitIfsToWebApp(well, run, recordName, description, _token);
                    if (!result.Success)
                    {
                        Log.Warning("IFS reprocess failed: {Message}", result.Message);
                        _clientRealtimeservice.BroadcastAgentMessage(
                            $"IFS reprocess failed: {result.Message}", MxSSaveCallerEnum.Agent);
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(ex, $"IFS change handler exception for key '{ifsKey}'");
                    _clientRealtimeservice.BroadcastAgentMessage(
                        $"IFS change error: {ex.Message}", MxSSaveCallerEnum.Agent);
                }
                finally
                {
                    _autoProcessSemaphore.Release();
                }
            });
        }

        /// <summary>
        /// Stores the JWT token from the current HTTP context for use during
        /// background auto-processing (same pattern as SendService.UpdateToken).
        /// If called outside an HTTP request context the stored token is preserved.
        /// </summary>
        private void UpdateToken()
        {
            if (_httpContextAccessor?.HttpContext != null)
            {
                string token = RequestInfoHelper.GetToken(_httpContextAccessor.HttpContext);
                if (!string.IsNullOrEmpty(token))
                    _token = token;
            }
        }

        private string GetRunFromKey(string key)
        {
            string[] parts = key.Split('|');
            return parts.Length >= 2 ? parts[1] : string.Empty;
        }

        private string GetRecordNameFromKey(string key)
        {
            string[] parts = key.Split('|');
            return parts.Length >= 3 ? parts[2] : string.Empty;
        }

        private string GetDescriptionFromKey(string key)
        {
            string[] parts = key.Split('|');
            return parts.Length >= 4 ? parts[3] : string.Empty;
        }

        private string GetRecordDescriptionFromKey(string key)
        {
            string[] parts = key.Split('|');
            return parts.Length >= 4 ? parts[2] + "|" + parts[3] : key;
        }

        #endregion Auto-Processing (Realtime IFS)
    }
}
