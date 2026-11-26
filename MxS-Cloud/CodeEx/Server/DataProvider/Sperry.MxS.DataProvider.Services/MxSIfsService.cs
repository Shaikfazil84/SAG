using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Ifs;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Utilities;
using Sperry.MxS.DataProvider.Common.Interfaces;

namespace Sperry.MxS.DataProvider.Services
{
    public class MxSIfsService : IMxSIfsService
    {
        private readonly ILogger _logger;
        private readonly IMxSIfsRepository _ifsRepository;

        private const int DataStartRow = 2;

        private const int ColCiDateTime = 1; //ColumnA 
        private const int ColCiDepth = 2; // Column B
        private const int ColCiInc = 3;   // Column C
        private const int ColCiAz = 4;    // Column D


        public MxSIfsService(ILoggerFactory loggerFactory, IMxSIfsRepository ifsRepository)
        {
            _logger = loggerFactory.CreateLogger<MxSIfsService>();
            _ifsRepository = ifsRepository;
        }

        public ResultObject<IfsUploadAndProcessResponse> UploadIfsExcel(IFormFile file, Guid? sessionId, Guid? runId, Guid? wellId)
        {
            ResultObject<IfsUploadAndProcessResponse> result = new();

            try
            {
                if (file == null || file.Length == 0)
                {
                    result.AddError("No file uploaded or file is empty");
                    return result;
                }

                string[] allowedExtensions = new[] { ".xlsx", ".xlsm", ".xlam" };
                string extension = Path.GetExtension(file.FileName)?.ToLowerInvariant();
                if (string.IsNullOrEmpty(extension) || Array.IndexOf(allowedExtensions, extension) < 0)
                {
                    result.AddError("Invalid file type. Only .xlsx, .xlsm, and .xlam files are supported");
                    return result;
                }

                // Step 1: Parse Excel data. Rows are preserved in file order; only fully empty
                // rows are skipped. Rows with a null Depth, Inclination or DateTime are kept
                // (they are only skipped later, on save).
                var response = new IfsUploadAndProcessResponse();
                List<IfsUploadRow> excelData = new List<IfsUploadRow>();

                using (MemoryStream stream = new MemoryStream())
                {
                    file.CopyTo(stream);
                    stream.Position = 0;

                    using (XLWorkbook workbook = new XLWorkbook(stream))
                    {
                        IXLWorksheet inputSheet = workbook.Worksheet(1);
                        if (inputSheet == null)
                        {
                            result.AddError("No worksheet found in the uploaded file");
                            return result;
                        }

                        int lastUsedRow = inputSheet.LastRowUsed()?.RowNumber() ?? 0;

                        for (int row = DataStartRow; row <= lastUsedRow; row++)
                        {
                            double? ciDepth = ReadDouble(inputSheet, row, ColCiDepth);
                            double? ciInc = ReadDouble(inputSheet, row, ColCiInc);
                            double? ciAz = ReadDouble(inputSheet, row, ColCiAz);
                            DateTime? ciDateTime = ReadDateTime(inputSheet, row, ColCiDateTime);

                            // Skip a completely empty row.
                            if (ciDepth == null && ciInc == null && ciAz == null && ciDateTime == null)
                                continue;

                            excelData.Add(new IfsUploadRow
                            {
                                Depth = ciDepth,
                                Inc = ciInc,
                                Az = ciAz,
                                DateTime = ciDateTime
                            });
                        }
                    }
                }

                if (excelData.Count == 0)
                {
                    result.AddError("The uploaded file does not contain any valid IFS survey data. Ensure the file matches the expected format (DateTime, Depth, Inclination, Azimuth) with data starting at row 2.");
                    return result;
                }

                if (!excelData.Any(r => r.Depth.HasValue && r.Inc.HasValue))
                {
                    result.AddError("The uploaded file is missing mandatory survey values. Each survey must have a Depth and an Inclination. Please check the file and try again.");
                    return result;
                }

                Dictionary<(double Depth, double Inc), List<double?>> existingByDepthInc =
                    new Dictionary<(double Depth, double Inc), List<double?>>();
                if (sessionId.HasValue && runId.HasValue && wellId.HasValue)
                {
                    // Determine the well's unit system to decide whether depth conversion is needed
                    // (DB stores English; the uploaded file is in the well's display units).
                    MxSUnitSystemEnum unitSystem = MxSUnitSystemEnum.English;
                    ResultObject<Well> wellResult = _ifsRepository.GetWellById(wellId.Value);
                    if (wellResult.Success && wellResult.Data != null)
                    {
                        unitSystem = wellResult.Data.UnitSystem;
                    }

                    ResultObject<List<IfsInput>> inputsResult = _ifsRepository.GetInputsBySession(sessionId.Value);
                    if (inputsResult.Success && inputsResult.Data != null)
                    {
                        foreach (IfsInput input in inputsResult.Data)
                        {
                            double depth = unitSystem == MxSUnitSystemEnum.Metric
                                ? UnitConverter.Convert(MxSUnitSystemEnum.English, MxSUnitSystemEnum.Metric, input.Depth, MxSFormatType.MeasuredDepthDistance)
                                : input.Depth;
                            (double Depth, double Inc) existingKey = (depth, input.Inc);
                            if (!existingByDepthInc.TryGetValue(existingKey, out List<double?> azList))
                            {
                                azList = new List<double?>();
                                existingByDepthInc[existingKey] = azList;
                            }
                            azList.Add(input.Az);
                        }
                    }
                }

                foreach (IfsUploadRow uploadRow in excelData)
                {
                    if (uploadRow.Depth.HasValue && uploadRow.Inc.HasValue)
                    {
                        (double Depth, double Inc) key = (uploadRow.Depth.Value, uploadRow.Inc.Value);
                        if (!existingByDepthInc.TryGetValue(key, out List<double?> azList))
                        {
                            uploadRow.IsNew = true;
                            existingByDepthInc[key] = new List<double?> { uploadRow.Az };
                        }
                        else if (uploadRow.Az.HasValue)
                        {
                            if (azList.Any(a => a.HasValue && a.Value == uploadRow.Az.Value))
                            {
                                uploadRow.IsNew = false;
                            }
                            else
                            {
                                int nullIndex = azList.FindIndex(a => !a.HasValue);
                                if (nullIndex >= 0)
                                {
                                    uploadRow.IsNew = true;
                                    azList[nullIndex] = uploadRow.Az;
                                }
                                else
                                {
                                    uploadRow.IsNew = true;
                                    azList.Add(uploadRow.Az);
                                }
                            }
                        }
                        else
                        {
                            uploadRow.IsNew = false;
                        }
                    }
                    else
                    {
                        uploadRow.IsNew = false;
                    }

                    if (uploadRow.Depth.HasValue && uploadRow.Depth.Value < 0)
                    {
                        uploadRow.IsNew = false;
                    }

                    response.MergedData.Add(uploadRow);
                }

                result.Data = response;
            }
            catch (Exception ex)
            {
                string errorMsg = "Error processing IFS Excel upload";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogError(ex, errorMsg);
            }

            return result;
        }

        private DateTime? ReadDateTime(IXLWorksheet sheet, int row, int col)
        {
            IXLCell cell = sheet.Cell(row, col);
            if (cell.IsEmpty())
                return null;

            if (cell.DataType == XLDataType.DateTime)
                return cell.GetDateTime();

            if (DateTime.TryParse(cell.GetString(), out DateTime parsed))
                return parsed;

            return null;
        }

        private static double? ReadDouble(IXLWorksheet sheet, int row, int col)
        {
            IXLCell cell = sheet.Cell(row, col);
            if (cell.IsEmpty()) return null;
            if (cell.DataType == XLDataType.Number)
                return cell.GetDouble();
            if (double.TryParse(cell.GetString(), out double val))
                return val;
            return null;
        }

        private static int? ReadInt(IXLWorksheet sheet, int row, int col)
        {
            double? d = ReadDouble(sheet, row, col);
            if (d.HasValue)
                return (int)d.Value;
            return null;
        }

        private static string SanitizeFileName(string fileName)
        {
            if (string.IsNullOrEmpty(fileName)) return "unknown.xlsx";
            // Strip path components and keep only the file name
            string name = Path.GetFileName(fileName);
            // Remove any characters that aren't safe
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                name = name.Replace(c, '_');
            }
            return name.Length > 255 ? name.Substring(0, 255) : name;
        }

        private static List<IfsMwdStation> DeduplicateMwdStations(List<IfsMwdStation> stations)
        {
            List<IfsMwdStation> deduped = new List<IfsMwdStation>();
            HashSet<(double Depth, DateTime DateTime)> seen = new HashSet<(double, DateTime)>();

            foreach (IfsMwdStation station in stations)
            {
                bool hasTimestamp = station.DateTime.HasValue && station.DateTime.Value != default;
                if (!hasTimestamp || seen.Add((station.Depth, station.DateTime.Value)))
                {
                    deduped.Add(station);
                }
            }

            return deduped.OrderBy(m => m.Depth).ToList();
        }

        public ResultObject<IfsCalculationRequest> GetIfsInputsForCalculation(Guid sessionId)
        {
            ResultObject<IfsCalculationRequest> result = new ResultObject<IfsCalculationRequest>();

            try
            {
                ResultObject<IfsSession> sessionResult = _ifsRepository.GetSession(sessionId);
                if (!sessionResult.Success || sessionResult.Data == null)
                {
                    result.AddError($"IFS session {sessionId} not found");
                    return result;
                }

                ResultObject<List<IfsInput>> inputsResult = _ifsRepository.GetInputsBySession(sessionId);
                if (!inputsResult.Success || inputsResult.Data == null)
                {
                    result.AddError($"Failed to retrieve inputs for session {sessionId}");
                    return result;
                }

                IfsSession session = sessionResult.Data;
                List<IfsInput> inputs = inputsResult.Data;

                // Fetch MWD data from RawSurvey table using the session's RunId
                List<IfsMwdStation> mwdData = new List<IfsMwdStation>();
                if (session.RunId.HasValue)
                {
                    ResultObject<List<RawSurvey>> rawSurveyResult = _ifsRepository.GetRawSurveysByRunId(session.RunId.Value);
                    if (rawSurveyResult.Success && rawSurveyResult.Data != null)
                    {
                        mwdData = rawSurveyResult.Data
                            .Where(rs => rs.CorrectedSurvey != null
                                         && rs.CorrectedSurvey.SolInc.HasValue
                                         && rs.CorrectedSurvey.SolAzm.HasValue)
                            .OrderBy(rs => rs.Depth)
                            .Select(rs => new IfsMwdStation
                            {
                                Depth = rs.Depth,
                                Inc = rs.CorrectedSurvey.SolInc.Value,
                                Az = rs.CorrectedSurvey.SolAzm.Value,
                                IsDefinitive = rs.CorrectedSurvey.SurveyType == MxSSurveyType.Definitive,
                                DateTime = rs.DateTime
                            })
                            .ToList();
                    }

                    // Also fetch ShortSurveys and merge — these have Depth/Inc/Az but no B/G sensor values
                    ResultObject<List<ShortSurvey>> shortSurveyResult = _ifsRepository.GetShortSurveysByRunId(session.RunId.Value);
                    if (shortSurveyResult.Success && shortSurveyResult.Data != null)
                    {
                        var shortMwdStations = shortSurveyResult.Data
                            .Where(ss => ss.Azimuth.HasValue && ss.Inclination.HasValue)
                            .Select(ss => new IfsMwdStation
                            {
                                Depth = ss.Depth,
                                Inc = ss.Inclination.Value,
                                Az = ss.Azimuth.Value,
                                IsDefinitive = ss.SurveyType == MxSSurveyType.Definitive,
                                DateTime = ss.DateTime
                            })
                            .ToList();

                        mwdData.AddRange(shortMwdStations);
                        mwdData = DeduplicateMwdStations(mwdData);
                    }
                }

                // Only Definitive MWD surveys are used for IFS processing.
                mwdData = mwdData.Where(m => m.IsDefinitive).ToList();

                if (mwdData.Count < 2)
                {
                    result.AddError($"At least 2 Definitive MWD stations are required for IFS processing. Currently have {mwdData.Count}.");
                    return result;
                }

                IfsCalculationRequest request = new IfsCalculationRequest
                {
                    SessionId = sessionId,
                    WellId = session.WellId,
                    IncDiffLimit = session.IncDiffLimit,
                    DepthIncrement = session.DepthIncrement,
                    MinNMeas = session.MinNMeas,
                    StartDepth = session.StartDepth,
                    TieMWD = session.TieMWD && mwdData.Any(),
                    UseAngDiffFilter = session.UseAngDiffFilter,
                    MwdData = mwdData,
                    CiData = inputs
                        .Where(i => i.Enabled)
                        .OrderBy(i => i.Depth)
                        .Select(i => new IfsCiReading { Depth = i.Depth, Inc = i.Inc, Az = i.Az, DateTime = i.DateTime })
                        .ToList()
                };

                result.Data = request;
            }
            catch (Exception ex)
            {
                string errorMsg = $"Error building IFS calculation request for session {sessionId}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogError(ex, errorMsg);
            }

            return result;
        }

        public ResultObject<bool> SaveIfsResults(SaveIfsResultsRequest request)
        {
            ResultObject<bool> saveResult = _ifsRepository.SaveResults(request.SessionId, request.FinalSurveyResults, request.MwdSurveyResults);

            if (saveResult.Success && request.StoreCalcOutput)
            {
                _ifsRepository.SaveCalcOutputs(request.SessionId, request.CalcFilteredCi, request.CalcSmoothedCi, request.CalcInterpolatedMwd, request.CalcTiedInc);
            }

            // Per workflow: new imports move session to Unapproved state; MS Analyst must re-review.
            if (saveResult.Success && !request.SkipApprovalReset)
            {
                ResetApproval(request.SessionId);
            }

            return saveResult;
        }

        public ResultObject<List<IfsSession>> GetIfsSessionsByWell(Guid wellId, Guid? runId)
        {
            if (runId.HasValue)
                return _ifsRepository.GetSessionsByWellAndRun(wellId, runId.Value);
            return _ifsRepository.GetSessionsByWell(wellId);
        }

        public ResultObject<List<IfsWellStatus>> GetIfsStatusByWells(List<Guid> wellIds)
        {
            var result = new ResultObject<List<IfsWellStatus>>();

            ResultObject<List<IfsSession>> sessionsResult = _ifsRepository.GetSessionsByWells(wellIds);
            if (!sessionsResult.Success)
            {
                result.AddMessage(sessionsResult.Message);
                return result;
            }

            List<IfsSession> sessions = sessionsResult.Data ?? new List<IfsSession>();

            // Only sessions that actually have IFS results count as "IFS surveys present".
            // Empty / never-processed sessions leave the well as NA.
            var withResultsResult = _ifsRepository.GetSessionIdsWithResults(sessions.Select(s => s.Id).ToList());
            var withResults = new HashSet<Guid>(withResultsResult?.Data ?? new List<Guid>());
            List<IfsSession> sessionsWithData = sessions.Where(s => withResults.Contains(s.Id)).ToList();

            // The card reflects the current (latest) run only. If that run has no IFS data yet, show NA
            // rather than falling back to an older run's status.
            var latestRunResult = _ifsRepository.GetLatestRunIdByWells(wellIds);
            var latestRunByWell = latestRunResult?.Data ?? new Dictionary<Guid, Guid>();

            var statuses = sessionsWithData
                .GroupBy(s => s.WellId)
                .Select(wellGroup =>
                {
                    Guid wellId = wellGroup.Key;

                    List<IfsSession> current;
                    if (latestRunByWell.TryGetValue(wellId, out Guid currentRunId))
                    {
                        // Scope to the well's current (latest) run.
                        current = wellGroup.Where(s => s.RunId == currentRunId).ToList();
                    }
                    else
                    {
                        // No run row resolved (e.g. run lookup failed) - fall back to the newest run with data.
                        Guid? newestDataRunId = wellGroup.OrderByDescending(s => s.CreatedDate).First().RunId;
                        current = wellGroup.Where(s => s.RunId == newestDataRunId).ToList();
                    }

                    MxSIfsStatus status;
                    if (current.Count == 0)
                        status = MxSIfsStatus.NA;               // latest run has no IFS data yet
                    else if (current.Any(s => s.IsStale))
                        status = MxSIfsStatus.Stale;
                    else if (current.Any(s => !s.IsApproved))
                        status = MxSIfsStatus.Unapproved;
                    else
                        status = MxSIfsStatus.Approved;

                    return new IfsWellStatus { WellId = wellId, Status = (int)status };
                })
                .ToList();

            result.Data = statuses;
            return result;
        }

        public ResultObject<IfsResultsResponse> GetIfsResultsByWell(string insiteWellId, string runNumber)
        {
            ResultObject<IfsResultsResponse> result = new ResultObject<IfsResultsResponse>();

            try
            {
                // Resolve InsiteWellId → Well
                ResultObject<Well> wellResult = _ifsRepository.GetWellByInsiteId(insiteWellId);
                if (!wellResult.Success || wellResult.Data == null)
                {
                    result.AddError($"Well with InsiteWellId '{insiteWellId}' not found");
                    return result;
                }

                Well well = wellResult.Data;

                // Resolve RunNumber → Run
                ResultObject<Run> runResult = _ifsRepository.GetRunByWellAndNumber(well.Id, runNumber);
                if (!runResult.Success || runResult.Data == null)
                {
                    result.AddError($"Run number '{runNumber}' not found for well '{insiteWellId}'");
                    return result;
                }

                Run run = runResult.Data;

                // Find the session for this well+run (one session per well+run)
                ResultObject<List<IfsSession>> sessionsResult = _ifsRepository.GetSessionsByWellAndRun(well.Id, run.Id);
                if (!sessionsResult.Success || sessionsResult.Data == null || !sessionsResult.Data.Any())
                {
                    result.AddError($"No IFS session found for well '{insiteWellId}', run '{runNumber}'");
                    return result;
                }

                Guid sessionId = sessionsResult.Data.First().Id;
                return GetIfsResults(sessionId);
            }
            catch (Exception ex)
            {
                string errorMsg = $"Error retrieving IFS results for well '{insiteWellId}', run '{runNumber}'";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogError(ex, errorMsg);
            }

            return result;
        }

        public ResultObject<IfsResultsResponse> GetIfsResults(Guid sessionId)
        {
            ResultObject<IfsResultsResponse> result = new ResultObject<IfsResultsResponse>();

            try
            {
                ResultObject<IfsSession> sessionResult = _ifsRepository.GetSession(sessionId);
                if (!sessionResult.Success || sessionResult.Data == null)
                {
                    result.AddError($"IFS session {sessionId} not found");
                    return result;
                }

                IfsSession session = sessionResult.Data;

                // Fetch MWD data from RawSurvey and ShortSurvey tables using the session's RunId
                List<IfsMwdStation> mwdData = new List<IfsMwdStation>();
                if (session.RunId.HasValue)
                {
                    ResultObject<List<RawSurvey>> rawSurveyResult = _ifsRepository.GetRawSurveysByRunId(session.RunId.Value);
                    if (rawSurveyResult.Success && rawSurveyResult.Data != null)
                    {
                        mwdData = rawSurveyResult.Data
                            .Where(rs => rs.CorrectedSurvey != null
                                         && rs.CorrectedSurvey.SolInc.HasValue
                                         && rs.CorrectedSurvey.SolAzm.HasValue)
                            .OrderBy(rs => rs.Depth)
                            .Select(rs => new IfsMwdStation
                            {
                                Depth = rs.Depth,
                                Inc = rs.CorrectedSurvey.SolInc.Value,
                                Az = rs.CorrectedSurvey.SolAzm.Value,
                                IsDefinitive = rs.CorrectedSurvey.SurveyType == MxSSurveyType.Definitive,
                                DateTime = rs.DateTime
                            })
                            .ToList();
                    }

                    // Also fetch ShortSurveys and merge — these have Depth/Inc/Az but no B/G sensor values
                    ResultObject<List<ShortSurvey>> shortSurveyResult = _ifsRepository.GetShortSurveysByRunId(session.RunId.Value);
                    if (shortSurveyResult.Success && shortSurveyResult.Data != null)
                    {
                        var shortMwdStations = shortSurveyResult.Data
                            .Where(ss => ss.Inclination.HasValue && ss.Azimuth.HasValue)
                            .Select(ss => new IfsMwdStation
                            {
                                Depth = ss.Depth,
                                Inc = ss.Inclination.Value,
                                Az = ss.Azimuth.Value,
                                IsDefinitive = ss.SurveyType == MxSSurveyType.Definitive,
                                DateTime = ss.DateTime
                            })
                            .ToList();

                        mwdData.AddRange(shortMwdStations);
                        mwdData = DeduplicateMwdStations(mwdData);
                    }
                }

                mwdData = mwdData.Where(m => m.IsDefinitive).ToList();

                ResultObject<List<IfsFinalSurvey>> finalResult = _ifsRepository.GetFinalSurveyBySession(sessionId);
                if (!finalResult.Success)
                {
                    result.AddError($"Failed to retrieve final survey for session {sessionId}: {finalResult.Message}");
                    return result;
                }

                ResultObject<List<IfsMwdSurvey>> mwdResult = _ifsRepository.GetMwdSurveyBySession(sessionId);
                if (!mwdResult.Success)
                {
                    result.AddError($"Failed to retrieve MWD survey for session {sessionId}: {mwdResult.Message}");
                    return result;
                }

                ResultObject<List<IfsInput>> inputsResult = _ifsRepository.GetInputsBySession(sessionId);
                ResultObject<List<IfsCalcFilteredCi>> filteredCiResult = _ifsRepository.GetCalcFilteredCiBySession(sessionId);
                ResultObject<List<IfsCalcSmoothedCi>> smoothedCiResult = _ifsRepository.GetCalcSmoothedCiBySession(sessionId);
                ResultObject<List<IfsCalcInterpolatedMwd>> interpolatedMwdResult = _ifsRepository.GetCalcInterpolatedMwdBySession(sessionId);
                ResultObject<List<IfsCalcTiedInc>> tiedIncResult = _ifsRepository.GetCalcTiedIncBySession(sessionId);

                result.Data = new IfsResultsResponse
                {
                    Inputs = inputsResult.Success ? inputsResult.Data ?? new List<IfsInput>() : new List<IfsInput>(),
                    Results = new IfsResultsData
                    {
                        FinalSurvey = finalResult.Data ?? new List<IfsFinalSurvey>(),
                        MwdSurvey = mwdResult.Data ?? new List<IfsMwdSurvey>()
                    },
                    CalcOutput = new IfsCalcOutputData
                    {
                        FilteredCi = filteredCiResult.Success ? filteredCiResult.Data ?? new List<IfsCalcFilteredCi>() : new List<IfsCalcFilteredCi>(),
                        SmoothedCi = smoothedCiResult.Success ? smoothedCiResult.Data ?? new List<IfsCalcSmoothedCi>() : new List<IfsCalcSmoothedCi>(),
                        InterpolatedMwd = interpolatedMwdResult.Success ? interpolatedMwdResult.Data ?? new List<IfsCalcInterpolatedMwd>() : new List<IfsCalcInterpolatedMwd>(),
                        TiedInc = tiedIncResult.Success ? tiedIncResult.Data ?? new List<IfsCalcTiedInc>() : new List<IfsCalcTiedInc>()
                    },
                    Configuration = session,
                    MwdData = mwdData
                };


                result.Data.Configuration.UseAngDiffFilter = result.Data.Inputs.Any(i => i.Az.HasValue);

                //if (!session.UseAngDiffFilter && result.Data.Inputs.Any(i => i.Az.HasValue))
                //{
                //    session.UseAngDiffFilter = true;
                //    _ifsRepository.UpdateSession(session);
                //}
            }
            catch (Exception ex)
            {
                string errorMsg = $"Error retrieving IFS results for session {sessionId}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogError(ex, errorMsg);
            }

            return result;
        }

        public ResultObject<IfsSessionResponse> CreateIfsSession(IfsProcessRequest request)
        {
            ResultObject<IfsSessionResponse> result = new ResultObject<IfsSessionResponse>();

            try
            {
                // Resolve Well by GUID PK when provided; otherwise fall back to InsiteWellId (ADI identifier).
                ResultObject<Well> wellResult = request.WellInfo.WellId.HasValue
                    ? _ifsRepository.GetWellById(request.WellInfo.WellId.Value)
                    : _ifsRepository.GetWellByInsiteId(request.WellInfo.InsiteWellId);
                if (!wellResult.Success || wellResult.Data == null)
                {
                    string wellIdentifier = request.WellInfo.WellId.HasValue
                        ? $"PK '{request.WellInfo.WellId.Value}'"
                        : $"InsiteWellId '{request.WellInfo.InsiteWellId}'";
                    result.AddError($"Well with {wellIdentifier} not found in MaxSurvey. " +
                        "IFS requires the well to already exist — ensure the Send service has run and synced the well first.");
                    return result;
                }

                Well well = wellResult.Data;

                // Validate Run by well and run number (+ serial number if provided)
                ResultObject<Run> runResult;
                if (!string.IsNullOrWhiteSpace(request.WellInfo.SerialNumber))
                {
                    // Both RunNumber and SerialNumber provided — check using both
                    runResult = _ifsRepository.GetRunByWellNumberAndSerial(well.Id, request.WellInfo.RunNumber, request.WellInfo.SerialNumber);
                    if (!runResult.Success || runResult.Data == null)
                    {
                        result.AddError($"Run number '{request.WellInfo.RunNumber}' with serial number '{request.WellInfo.SerialNumber}' not found for well with InsiteWellId '{request.WellInfo.InsiteWellId}'. " +
                            "IFS requires the run to already exist — ensure the Send service has run and synced the run first.");
                        return result;
                    }
                }
                else
                {
                    // Only RunNumber provided — check using RunNumber only
                    runResult = _ifsRepository.GetRunByWellAndNumber(well.Id, request.WellInfo.RunNumber);
                    if (!runResult.Success || runResult.Data == null)
                    {
                        result.AddError($"Run number '{request.WellInfo.RunNumber}' not found for well with InsiteWellId '{request.WellInfo.InsiteWellId}'. " +
                            "IFS requires the run to already exist — ensure the Send service has run and synced the run first.");
                        return result;
                    }
                }

                Run run = runResult.Data;
                string recordName = request.WellInfo.RecordName;
                string description = !string.IsNullOrWhiteSpace(request.WellInfo.Description)
                    ? request.WellInfo.Description
                    : request.WellInfo.RecordName;

                // Find-or-create: check if a session already exists for this well/run (most recent)
                ResultObject<List<IfsSession>> existingResult = _ifsRepository.GetSessionsByWellAndRun(well.Id, run.Id);
                IfsSession existingSession = existingResult.Success ? existingResult.Data?.FirstOrDefault() : null;

                IfsSession session;
                if (existingSession != null)
                {
                    // Reuse existing session — update config if changed
                    session = existingSession;
                    session.IncDiffLimit = request.LimitConfig.IncDiffLimit;
                    session.DepthIncrement = request.LimitConfig.DepthIncrement;
                    session.MinNMeas = request.LimitConfig.MinNMeas;
                    session.StartDepth = request.LimitConfig.StartDepth;
                    session.TieMWD = request.LimitConfig.TieMWD;
                    session.UseAngDiffFilter = request.LimitConfig.UseAngDiffFilter;

                    // Update RecordName/Description only when the existing session is the "excel"
                    // placeholder AND the requested values differ from the existing ones.
                    bool existingIsExcelPlaceholder = session.RecordName == "excel" && session.Description == "excel-description";
                    bool requestedValuesDiffer = session.RecordName != recordName || session.Description != description;
                    if (existingIsExcelPlaceholder && requestedValuesDiffer)
                    {
                        session.RecordName = recordName;
                        session.Description = description;
                    }

                    _ifsRepository.UpdateSession(session);

                }
                else
                {
                    // Create new session
                    session = new IfsSession
                    {
                        WellId = well.Id,
                        RunId = run.Id,
                        RecordName = recordName,
                        Description = description,
                        IncDiffLimit = request.LimitConfig.IncDiffLimit,
                        DepthIncrement = request.LimitConfig.DepthIncrement,
                        MinNMeas = request.LimitConfig.MinNMeas,
                        StartDepth = request.LimitConfig.StartDepth,
                        TieMWD = request.LimitConfig.TieMWD,
                        UseAngDiffFilter = request.LimitConfig.UseAngDiffFilter,
                        Status = 1 // Accumulating
                    };

                    ResultObject<IfsSession> saveResult = _ifsRepository.SaveSessionOnly(session);
                    if (!saveResult.Success)
                    {
                        // Handle race condition: another request may have inserted the same session concurrently.
                        // Retry the lookup — if found, reuse it; otherwise propagate the original error.
                        ResultObject<List<IfsSession>> retryLookup = _ifsRepository.GetSessionsByWellAndRun(well.Id, run.Id);
                        IfsSession retrySession = retryLookup.Success ? retryLookup.Data?.FirstOrDefault() : null;
                        if (retrySession != null)
                        {
                            session = retrySession;

                        }
                        else
                        {
                            result.AddError($"Failed to create IFS session: {saveResult.Message}");
                            return result;
                        }
                    }
                    else
                    {

                    }
                }

                result.Data = new IfsSessionResponse
                {
                    SessionId = session.Id,
                    WellId = well.Id,
                    RunId = run.Id
                };

            }
            catch (Exception ex)
            {
                string errorMsg = "Error creating IFS session";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogError(ex, errorMsg);
            }

            return result;
        }

        public ResultObject<bool> SaveIfsResultsWithInputs(SaveIfsResultsRequest request)
        {
            ResultObject<bool> saveResult;

            if (request.StoreInputData && request.InputData != null && request.InputData.Count > 0)
            {
                if (request.InputMode == MxSIfsInputMode.Append)
                {
                    ResultObject<List<IfsInput>> existingResult = _ifsRepository.GetInputsBySession(request.SessionId);
                    List<IfsInput> existingInputs = existingResult.Success && existingResult.Data != null
                        ? existingResult.Data
                        : new List<IfsInput>();

                    Dictionary<(double Depth, double Inc), List<IfsInput>> existingByDepthInc =
                        new Dictionary<(double Depth, double Inc), List<IfsInput>>();
                    foreach (IfsInput existing in existingInputs)
                    {
                        (double Depth, double Inc) existingKey = (existing.Depth, existing.Inc);
                        if (!existingByDepthInc.TryGetValue(existingKey, out List<IfsInput> existingGroup))
                        {
                            existingGroup = new List<IfsInput>();
                            existingByDepthInc[existingKey] = existingGroup;
                        }
                        existingGroup.Add(existing);
                    }

                    List<IfsInput> uniqueNewInputs = new List<IfsInput>();
                    List<IfsInput> inputsToUpdate = new List<IfsInput>();

                    foreach (IfsInput input in request.InputData)
                    {
                        (double Depth, double Inc) key = (input.Depth, input.Inc);
                        if (!existingByDepthInc.TryGetValue(key, out List<IfsInput> group))
                        {
                            uniqueNewInputs.Add(input);
                            existingByDepthInc[key] = new List<IfsInput> { input };
                            continue;
                        }

                        if (input.Az.HasValue)
                        {
                            if (group.Any(r => r.Az.HasValue && r.Az.Value == input.Az.Value))
                            {
                                continue;
                            }

                            IfsInput nullRow = group.FirstOrDefault(r => !r.Az.HasValue);
                            if (nullRow != null)
                            {
                                nullRow.Az = input.Az;
                                inputsToUpdate.Add(nullRow);
                                continue;
                            }
                            uniqueNewInputs.Add(input);
                            group.Add(input);
                        }
                        else
                        {

                            continue;
                        }
                    }

                    saveResult = _ifsRepository.AppendResultsWithInputs(
                        request.SessionId, request.FinalSurveyResults, request.MwdSurveyResults, uniqueNewInputs, inputsToUpdate);
                }
                else
                {
                    // Replace mode: overwrite the existing CI Data for the session with the new CI Data.
                    saveResult = _ifsRepository.SaveResultsWithInputs(
                        request.SessionId, request.FinalSurveyResults, request.MwdSurveyResults, request.InputData);
                }
            }
            else
            {
                saveResult = _ifsRepository.SaveResults(request.SessionId, request.FinalSurveyResults, request.MwdSurveyResults);
            }

            if (saveResult.Success && request.StoreCalcOutput)
            {
                _ifsRepository.SaveCalcOutputs(request.SessionId, request.CalcFilteredCi, request.CalcSmoothedCi, request.CalcInterpolatedMwd, request.CalcTiedInc);
            }

            // Per workflow: new imports/reprocess move session to Unapproved state (unless auto-approve requested).
            if (saveResult.Success && !request.SkipApprovalReset)
            {
                ResetApproval(request.SessionId);
            }

            return saveResult;
        }

        public ResultObject<IfsSession> GetIfsSessionConfig(Guid wellId, Guid runId)
        {
            ResultObject<IfsSession> result = new ResultObject<IfsSession>();
            ResultObject<List<IfsSession>> sessionsResult = _ifsRepository.GetSessionsByWellAndRun(wellId, runId);
            if (!sessionsResult.Success)
            {
                result.AddError(sessionsResult.Message);
                return result;
            }
            result.Data = sessionsResult.Data?.FirstOrDefault();

            if (result.Data != null && result.Data.RunId.HasValue)
            {
                bool hasDefinitive = false;

                ResultObject<List<RawSurvey>> rawSurveyResult = _ifsRepository.GetRawSurveysByRunId(result.Data.RunId.Value);
                if (rawSurveyResult.Success && rawSurveyResult.Data != null)
                {
                    hasDefinitive = rawSurveyResult.Data.Any(rs => rs.CorrectedSurvey != null
                        && rs.CorrectedSurvey.SurveyType == MxSSurveyType.Definitive);
                }

                if (!hasDefinitive)
                {
                    ResultObject<List<ShortSurvey>> shortSurveyResult = _ifsRepository.GetShortSurveysByRunId(result.Data.RunId.Value);
                    if (shortSurveyResult.Success && shortSurveyResult.Data != null)
                    {
                        hasDefinitive = shortSurveyResult.Data.Any(ss => ss.SurveyType == MxSSurveyType.Definitive);
                    }
                }

                result.Data.HasDefinitive = hasDefinitive;
            }

            return result;
        }

        public ResultObject<IfsWellRunInfo> GetWellRunInfo(Guid wellId, Guid runId)
        {
            return _ifsRepository.GetWellRunInfo(wellId, runId);
        }

        public ResultObject<IfsSession> UpdateIfsSessionConfig(IfsUpdateConfigRequest request)
        {
            ResultObject<IfsSession> result = new ResultObject<IfsSession>();
            try
            {
                // Fetch the existing session
                ResultObject<IfsSession> sessionResult = _ifsRepository.GetSession(request.SessionId);
                if (!sessionResult.Success || sessionResult.Data == null)
                {
                    result.AddError($"IFS session '{request.SessionId}' not found");
                    return result;
                }

                IfsSession session = sessionResult.Data;
                bool wasApproved = session.IsApproved;

                // Update config fields
                session.IncDiffLimit = request.IncDiffLimit;
                session.DepthIncrement = request.DepthIncrement;
                session.MinNMeas = request.MinNMeas;
                session.StartDepth = request.StartDepth;
                session.TieMWD = request.TieMWD;
                session.UseAngDiffFilter = request.UseAngDiffFilter;
                session.LastProcessedDate = DateTime.UtcNow;

                // Config change invalidates an already-approved session, same as any other edit
                if (wasApproved)
                {
                    session.IsApproved = false;
                    session.ApprovedDate = null;
                    session.ApprovedBy = null;
                    session.IsStale = true;
                }

                // Persist to MS-SQL
                ResultObject<IfsSession> updateResult = _ifsRepository.UpdateSession(session);
                if (!updateResult.Success)
                {
                    result.AddError($"Failed to update IFS session config: {updateResult.Message}");
                    return result;
                }

                result.Data = updateResult.Data;
            }
            catch (Exception ex)
            {
                string errorMsg = $"Error updating IFS session config for session {request.SessionId}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogError(ex, errorMsg);
            }
            return result;
        }

        public ResultObject<IfsCalculationRequest> StoreIfsRealtimeRow(IfsRealtimeRowRequest request, bool resolveByWellId = false)
        {
            ResultObject<IfsCalculationRequest> result = new ResultObject<IfsCalculationRequest>();

            try
            {
                // Step 1: Resolve well and run from InsiteWellId / RunNumber, or by WellId when the caller opted in
                // (third-party webhook wells never receive an ADI InsiteWellId).
                ResultObject<Well> wellResult = resolveByWellId && request.WellInfo.WellId.HasValue
                    ? _ifsRepository.GetWellById(request.WellInfo.WellId.Value)
                    : _ifsRepository.GetWellByInsiteId(request.WellInfo.InsiteWellId);
                if (!wellResult.Success || wellResult.Data == null)
                {
                    string wellIdentifier = resolveByWellId && request.WellInfo.WellId.HasValue
                        ? $"Id '{request.WellInfo.WellId.Value}'"
                        : $"InsiteWellId '{request.WellInfo.InsiteWellId}'";
                    result.AddError($"Well with {wellIdentifier} not found. " +
                        "Ensure the Send service has synced the well first.");
                    return result;
                }
                Well well = wellResult.Data;

                ResultObject<Run> runResult = _ifsRepository.GetRunByWellAndNumber(well.Id, request.WellInfo.RunNumber);
                if (!runResult.Success || runResult.Data == null)
                {
                    result.AddError($"Run number '{request.WellInfo.RunNumber}' not found for well '{request.WellInfo.InsiteWellId}'. " +
                        "Ensure the Send service has synced the run first.");
                    return result;
                }
                Run run = runResult.Data;

                // Step 2: Get or create the active IFS session for this well/run/record
                string recordName = request.WellInfo.RecordName ?? "IFS";
                string description = !string.IsNullOrWhiteSpace(request.WellInfo.Description)
                    ? request.WellInfo.Description
                    : (request.WellInfo.RecordName ?? "Realtime");

                ResultObject<List<IfsSession>> sessionResult = _ifsRepository.GetSessionsByWellAndRun(well.Id, run.Id);
                IfsSession existingSession = sessionResult.Success ? sessionResult.Data?.FirstOrDefault() : null;
                IfsSession session;

                if (existingSession != null)
                {
                    session = existingSession;

                    // Update session config if it changed (agent may send updated config)
                    if (Math.Abs(session.IncDiffLimit - request.LimitConfig.IncDiffLimit) > 0.0001
                        || Math.Abs(session.DepthIncrement - request.LimitConfig.DepthIncrement) > 0.0001
                        || session.MinNMeas != request.LimitConfig.MinNMeas
                        || Math.Abs(session.StartDepth - request.LimitConfig.StartDepth) > 0.0001
                        || session.TieMWD != request.LimitConfig.TieMWD
                        || session.UseAngDiffFilter != request.LimitConfig.UseAngDiffFilter)
                    {
                        session.IncDiffLimit = request.LimitConfig.IncDiffLimit;
                        session.DepthIncrement = request.LimitConfig.DepthIncrement;
                        session.MinNMeas = request.LimitConfig.MinNMeas;
                        session.StartDepth = request.LimitConfig.StartDepth;
                        session.TieMWD = request.LimitConfig.TieMWD;
                        session.UseAngDiffFilter = request.LimitConfig.UseAngDiffFilter;
                        _ifsRepository.UpdateSession(session);
                    }
                }
                else
                {
                    // Create a new session
                    session = new IfsSession
                    {
                        WellId = well.Id,
                        RunId = run.Id,
                        RecordName = recordName,
                        Description = description,
                        IncDiffLimit = request.LimitConfig.IncDiffLimit,
                        DepthIncrement = request.LimitConfig.DepthIncrement,
                        MinNMeas = request.LimitConfig.MinNMeas,
                        StartDepth = request.LimitConfig.StartDepth,
                        TieMWD = request.LimitConfig.TieMWD,
                        UseAngDiffFilter = request.LimitConfig.UseAngDiffFilter,
                        Status = 1 // Accumulating
                    };

                    ResultObject<IfsSession> saveSessionResult = _ifsRepository.SaveSessionOnly(session);
                    if (!saveSessionResult.Success)
                    {
                        result.AddError($"Failed to create IFS session: {saveSessionResult.Message}");
                        return result;
                    }
                    session = saveSessionResult.Data;

                }

                ResultObject<List<IfsInput>> stationResult = _ifsRepository.GetInputRowsByDepthInc(session.Id, request.Depth, request.Inc);
                List<IfsInput> station = stationResult.Success && stationResult.Data != null
                    ? stationResult.Data
                    : new List<IfsInput>();

                bool rowHandled = false;
                if (station.Count > 0)
                {
                    if (request.Az.HasValue)
                    {
                        if (station.Any(r => r.Az.HasValue && r.Az.Value == request.Az.Value))
                        {
                            _logger.LogWarning(
                                "IFS realtime row already exists: session {SessionId}, depth {Depth}, inc {Inc}, az {Az}. Skipping insert, returning existing data.",
                                session.Id, request.Depth, request.Inc, request.Az);
                            rowHandled = true;
                        }
                        else
                        {
                            IfsInput nullRow = station.FirstOrDefault(r => !r.Az.HasValue);
                            if (nullRow != null)
                            {
                                ResultObject<bool> backfillResult = _ifsRepository.UpdateInputRowAz(nullRow.Id, request.Az);
                                if (!backfillResult.Success)
                                {
                                    result.AddError($"Failed to backfill IFS row azimuth: {backfillResult.Message}");
                                    return result;
                                }
                                _logger.LogInformation(
                                    "IFS realtime row azimuth backfilled: session {SessionId}, depth {Depth}, inc {Inc}, az {Az}.",
                                    session.Id, request.Depth, request.Inc, request.Az);
                                rowHandled = true;
                            }
                        }
                    }
                    else
                    {
                        _logger.LogWarning(
                            "IFS realtime row already exists (no new azimuth): session {SessionId}, depth {Depth}, inc {Inc}. Skipping insert, returning existing data.",
                            session.Id, request.Depth, request.Inc);
                        rowHandled = true;
                    }
                }

                if (!rowHandled)
                {
                    // Step 4: Store the new CI row
                    IfsInput newInput = new IfsInput
                    {
                        SessionId = session.Id,
                        Depth = request.Depth,
                        Inc = request.Inc,
                        Az = request.Az,
                        DateTime = request.DateTime
                    };

                    ResultObject<IfsInput> addResult = _ifsRepository.AddInputRow(newInput);
                    if (!addResult.Success)
                    {
                        result.AddError($"Failed to store IFS row: {addResult.Message}");
                        return result;
                    }
                }

                // Step 5: Load all CI inputs and fetch MWD data from RawSurvey table
                ResultObject<List<IfsInput>> inputsResult = _ifsRepository.GetInputsBySession(session.Id);
                if (!inputsResult.Success || inputsResult.Data == null)
                {
                    result.AddError($"Failed to retrieve IFS inputs for session {session.Id}");
                    return result;
                }

                List<IfsInput> inputs = inputsResult.Data;

                // Fetch MWD data from RawSurvey table using the run
                List<IfsMwdStation> mwdStations = new List<IfsMwdStation>();
                ResultObject<List<RawSurvey>> rawSurveyResult = _ifsRepository.GetRawSurveysByRunId(run.Id);
                if (rawSurveyResult.Success && rawSurveyResult.Data != null)
                {
                    mwdStations = rawSurveyResult.Data
                        .Where(rs => rs.CorrectedSurvey != null
                                     && rs.CorrectedSurvey.SolInc.HasValue
                                     && rs.CorrectedSurvey.SolAzm.HasValue)
                        .OrderBy(rs => rs.Depth)
                        .Select(rs => new IfsMwdStation
                        {
                            Depth = rs.Depth,
                            Inc = rs.CorrectedSurvey.SolInc.Value,
                            Az = rs.CorrectedSurvey.SolAzm.Value,
                            IsDefinitive = rs.CorrectedSurvey.SurveyType == MxSSurveyType.Definitive,
                            DateTime = rs.DateTime
                        })
                        .ToList();
                }

                // Also fetch ShortSurveys and merge — these have Depth/Inc/Az but no B/G sensor values
                ResultObject<List<ShortSurvey>> shortSurveyResult = _ifsRepository.GetShortSurveysByRunId(run.Id);
                if (shortSurveyResult.Success && shortSurveyResult.Data != null)
                {
                    var shortMwdStations = shortSurveyResult.Data
                        .Where(ss => ss.Inclination.HasValue && ss.Azimuth.HasValue)
                        .Select(ss => new IfsMwdStation
                        {
                            Depth = ss.Depth,
                            Inc = ss.Inclination.Value,
                            Az = ss.Azimuth.Value,
                            IsDefinitive = ss.SurveyType == MxSSurveyType.Definitive,
                            DateTime = ss.DateTime
                        })
                        .ToList();

                    mwdStations.AddRange(shortMwdStations);
                    mwdStations = DeduplicateMwdStations(mwdStations);
                }

                // Only Definitive MWD surveys are used for IFS processing.
                mwdStations = mwdStations.Where(m => m.IsDefinitive).ToList();

                List<IfsCiReading> ciReadings = inputs
                    .OrderBy(i => i.Depth)
                    .Select(i => new IfsCiReading { Depth = i.Depth, Inc = i.Inc, Az = i.Az, DateTime = i.DateTime })
                    .ToList();

                // Need minimum data to process
                if (mwdStations.Count < 2)
                {
                    result.AddError($"At least 2 Definitive MWD stations are required for IFS processing. Currently have {mwdStations.Count}. " +
                        "Row stored successfully — waiting for more Definitive surveys.");
                    return result;
                }
                if (ciReadings.Count == 0)
                {
                    result.AddError("No CI data available for IFS calculation. " +
                        "Row stored successfully — waiting for CI data.");
                    return result;
                }

                result.Data = new IfsCalculationRequest
                {
                    SessionId = session.Id,
                    WellId = well.Id,
                    RunId = run.Id,
                    IncDiffLimit = request.LimitConfig.IncDiffLimit,
                    DepthIncrement = request.LimitConfig.DepthIncrement,
                    MinNMeas = request.LimitConfig.MinNMeas,
                    StartDepth = request.LimitConfig.StartDepth,
                    TieMWD = request.LimitConfig.TieMWD,
                    UseAngDiffFilter = request.LimitConfig.UseAngDiffFilter,
                    MwdData = mwdStations,
                    CiData = ciReadings
                };
            }
            catch (Exception ex)
            {
                string errorMsg = "Error in StoreIfsRealtimeRow";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogError(ex, errorMsg);
            }

            return result;
        }

        public ResultObject<List<IfsStaleInfo>> SetIfsInputEnabled(List<IfsInputEnabledUpdate> updates)
        {
            var result = new ResultObject<List<IfsStaleInfo>>();
            result.Data = new List<IfsStaleInfo>();

            ResultObject<bool> updateResult = _ifsRepository.UpdateInputEnabled(updates);
            result.AddResult(updateResult);
            if (!updateResult.Success)
            {
                return result;
            }

            // Toggling an IFS input's enabled state either direction is a manual analyst change to
            // the active dataset (workflow step 5): it invalidates any existing approval -> Stale.
            if (updates != null && updates.Count > 0)
            {
                List<Guid> toggledInputIds = updates.Select(u => u.Id).ToList();
                ResultObject<List<IfsStaleInfo>> staleResult = _ifsRepository.MarkApprovedSessionsStaleByInputIds(toggledInputIds, markStale: true);
                if (staleResult.Success && staleResult.Data != null)
                {
                    result.Data.AddRange(staleResult.Data);
                }
            }

            return result;
        }
        public ResultObject<List<IfsStaleInfo>> DeleteIfsInput(List<Guid> inputId)
        {
            var result = new ResultObject<List<IfsStaleInfo>>();
            result.Data = new List<IfsStaleInfo>();

            // Capture the affected sessions BEFORE the rows are removed (while the input→session link exists),
            // so any session left with no inputs can have its orphaned results cleared afterwards.
            List<Guid> affectedSessionIds = new List<Guid>();

            // Deleting an IFS input removes data an approval was based on: stale any approved sessions
            // BEFORE the rows are removed (while the input→session link still exists) — workflow step 5/8.
            if (inputId != null && inputId.Count > 0)
            {
                affectedSessionIds = _ifsRepository.GetSessionIdsByInputIds(inputId).Data ?? new List<Guid>();

                ResultObject<List<IfsStaleInfo>> staleResult = _ifsRepository.MarkApprovedSessionsStaleByInputIds(inputId);
                if (staleResult.Success && staleResult.Data != null)
                {
                    result.Data = staleResult.Data;
                }
            }

            ResultObject<bool> deleteResult = _ifsRepository.DeleteInput(inputId);
            result.AddResult(deleteResult);

            // Once all of a session's inputs are gone, its previously computed results would otherwise
            // linger and keep the run showing Unapproved/Stale. Clear them so the run reads NA (no data).
            if (deleteResult.Success && affectedSessionIds.Count > 0)
            {
                _ifsRepository.ClearResultsForEmptySessions(affectedSessionIds);
            }

            return result;
        }

        public ResultObject<bool> ApproveIfsSession(Guid sessionId, bool isApproved, string approvedBy)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            try
            {
                ResultObject<IfsSession> sessionResult = _ifsRepository.GetSession(sessionId);
                if (!sessionResult.Success || sessionResult.Data == null)
                {
                    result.AddError($"IFS session '{sessionId}' not found");
                    return result;
                }

                IfsSession session = sessionResult.Data;
                session.IsApproved = isApproved;
                session.ApprovedDate = isApproved ? DateTime.UtcNow : null;
                session.ApprovedBy = isApproved ? approvedBy : null;
                // Clear stale flag on approve; keep as-is when unchecking manually.
                if (isApproved) session.IsStale = false;

                ResultObject<IfsSession> updateResult = _ifsRepository.UpdateSession(session);
                result.Success = updateResult.Success;
                result.Data = updateResult.Success;
                if (!updateResult.Success)
                    result.AddError(updateResult.Message);
            }
            catch (Exception ex)
            {
                result.AddMessageWithException($"Error approving IFS session {sessionId}", ex);
                _logger.LogError(ex, $"Error approving IFS session {sessionId}");
            }
            return result;
        }

        private void ResetApproval(Guid sessionId)
        {
            try
            {
                ResultObject<IfsSession> sessionResult = _ifsRepository.GetSession(sessionId);
                if (sessionResult.Success && sessionResult.Data != null)
                {
                    IfsSession session = sessionResult.Data;
                    // Clear approval and any prior stale flag (new import replaces both).
                    session.IsApproved = false;
                    session.ApprovedDate = null;
                    session.ApprovedBy = null;
                    session.IsStale = false;
                    _ifsRepository.UpdateSession(session);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, $"Failed to reset IFS approval for session {sessionId}");
            }
        }
    }
}
