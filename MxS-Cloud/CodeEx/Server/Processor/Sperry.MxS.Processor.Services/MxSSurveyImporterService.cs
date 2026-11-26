using System.Data;
using System.Globalization;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.MxS.Processor.Common.Interfaces;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Interfaces.ISurveyImporter;
using Sperry.MxS.Core.Common.ImportSurveys;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Ifs;
using Sperry.MxS.Core.Common.Models.Template;
using Sperry.MxS.Core.Common.ObsoleteResponses;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Utilities;
using Sperry.MxS.Core.Common.Extensions;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Helpers;
using Microsoft.AspNetCore.Http;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.Core.Common.Results;
using Org.BouncyCastle.Asn1.Ocsp;
using Sperry.MxS.Core.Common.Models.ASA;
using System.Reflection;
using NPOI.SS.Formula.Functions;
using Sperry.MxS.Processor.Common.Helper;
using Sperry.MxS.Core.Common.Interfaces;
using MaxSurvey.Core.SurveyProcessor;
//using DocumentFormat.OpenXml.Spreadsheet;

namespace Sperry.MxS.Processor.Services
{
    public class MxSSurveyImporterService : IMxSSurveyImporterService
    {
        private ILogger _log;
        private IMxSExportImportRepository _mxSExportImportRepository;
        private IMxSServerExcelImportService _serverExcelImportService;
        private IMxSWellProcessorService _mxSWellProcessorService;
        private IMxSWebAppCommunicator _webAppCommunicator;
        private IHttpContextAccessor _httpContextAccessor;
        private ISurveyProcessorService _surveyProcessorService;
        private readonly IMxSProcessorTokenService _tokenService;

        public MxSSurveyImporterService(ILoggerFactory loggerFactory,
                                            IMxSExportImportRepository mxSExportImportRepository,
                                            IMxSServerExcelImportService serverExcelImportService,
                                            IMxSWellProcessorService mxSWellProcessorService,
                                            IMxSWebAppCommunicator webAppCommunicator,
                                            IHttpContextAccessor httpContextAccessor,
                                            ISurveyProcessorService surveyProcessorService,
                                            IMxSProcessorTokenService tokenService)
        {
            _log = loggerFactory.CreateLogger<MxSSurveyImporterService>();
            _mxSExportImportRepository = mxSExportImportRepository;
            _serverExcelImportService = serverExcelImportService;
            _mxSWellProcessorService = mxSWellProcessorService;
            _webAppCommunicator = webAppCommunicator;
            _httpContextAccessor = httpContextAccessor;
            _surveyProcessorService = surveyProcessorService;
            _tokenService = tokenService;
        }

        public ResultObject<ImportSurveyResult> GetParsedSurveys(string filepath, Guid wellId)
        {
            ResultObject<ImportSurveyResult> result = new ResultObject<ImportSurveyResult>();
            result.Data = new ImportSurveyResult();
            result.Data.ImportId = Guid.NewGuid();
            result.Data.ShowPreview = true;

            ResultObject<byte[]> zippedContent = _webAppCommunicator.GetServerResponse<byte[]>($"{WellRouteConstants.GetCompressedWell.Replace("{id}", wellId.ToString())}", _tokenService.GetAccessToken());
            Well wellResult = null;
            if (zippedContent != null && zippedContent.Data != null)
            {
                wellResult = GZipCompression.DecompressAndDeserialize<Well>(zippedContent?.Data);
            }
            if (wellResult != null)
            {
                if (wellResult.ImportTemplateId == Guid.Empty)
                {
                    result.AddError($"Import template is not mapped for well {wellResult.Name}. Please contact Administrator.");
                }
                else
                {
                    ExportImportTemplateInformation configurtionInformation = _mxSExportImportRepository.GetExportImportTemplateInformation(wellResult.ImportTemplateId);
                    if (configurtionInformation != null)
                    {
                        MaxSurvey.Core.Infrastructure.Models.Template.ImportTemplateConfiguration? oldTemplate = configurtionInformation.Data?.ConvertToObject<MaxSurvey.Core.Infrastructure.Models.Template.ImportTemplateConfiguration>();
                        string errorMessage = "";
                        ImportTemplateConfiguration template = JsonConvert.DeserializeObject<ImportTemplateConfiguration>(JsonConvert.SerializeObject(oldTemplate));
                        DataTable table = _serverExcelImportService.ImportSurveysToDataTable(filepath, wellResult, template, ref errorMessage);
                        if (!string.IsNullOrEmpty(errorMessage))
                        {
                            result.AddError(errorMessage);
                        }
                        if (table != null)
                        {
                            result.Data.ImportGridData.Columns = _serverExcelImportService.GetColumns(table);
                            result.Data.ImportGridData.Rows = _serverExcelImportService.GetRows(table).ToList();
                        }
                    }
                    else
                    {
                        result.AddError("Failed to retrieve import template mapped to the well");
                    }
                }
            }
            else
            {
                result.AddError("Failed to retrieve assigned well.");
            }
            return result;
        }


        public ResultObject<ImportSurveyResult> GetParsedIfsSurveys(string filepath, Guid wellId, Guid? sessionId = null)
        {
            ResultObject<ImportSurveyResult> result = new ResultObject<ImportSurveyResult>();
            result.Data = new ImportSurveyResult();
            result.Data.ImportId = Guid.NewGuid();
            result.Data.ShowPreview = true;
            result.Data.WellId = wellId;

            ResultObject<byte[]> zippedContent = _webAppCommunicator.GetServerResponse<byte[]>($"{WellRouteConstants.GetCompressedWell.Replace("{id}", wellId.ToString())}", _tokenService.GetAccessToken());
            Well wellResult = null;
            if (zippedContent != null && zippedContent.Data != null)
            {
                wellResult = GZipCompression.DecompressAndDeserialize<Well>(zippedContent?.Data);
            }
            if (wellResult != null)
            {
                if (wellResult.IFSImportTemplateId == Guid.Empty)
                {
                    result.AddError($"IFS Import template is not mapped for well {wellResult.Name}. Please contact Administrator.");
                }
                else
                {
                    ExportImportTemplateInformation configurtionInformation = _mxSExportImportRepository.GetExportImportTemplateInformation(wellResult.IFSImportTemplateId);
                    if (configurtionInformation != null)
                    {
                        MaxSurvey.Core.Infrastructure.Models.Template.ImportTemplateConfiguration? oldTemplate = configurtionInformation.Data?.ConvertToObject<MaxSurvey.Core.Infrastructure.Models.Template.ImportTemplateConfiguration>();
                        string errorMessage = "";
                        ImportTemplateConfiguration template = JsonConvert.DeserializeObject<ImportTemplateConfiguration>(JsonConvert.SerializeObject(oldTemplate));
                        DataTable table = _serverExcelImportService.ImportIfsSurveysToDataTable(filepath, wellResult, template, ref errorMessage);
                        if (!string.IsNullOrEmpty(errorMessage))
                        {
                            result.AddError(errorMessage);
                        }
                        if (table != null)
                        {
                            result.Data.ImportGridData.Columns = _serverExcelImportService.GetColumns(table);
                            result.Data.ImportGridData.Rows = _serverExcelImportService.GetRows(table).ToList();


                            ClearSentinelDateTimeValues(result.Data.ImportGridData);

                            TagNewIfsRows(result.Data.ImportGridData, wellResult, sessionId, out Guid? sessionRunId);

                            result.Data.RunId = sessionRunId ?? wellResult.Runs?.FirstOrDefault()?.Id;
                        }
                    }
                    else
                    {
                        result.AddError("Failed to retrieve IFS import template mapped to the well");
                    }
                }
            }
            else
            {
                result.AddError("Failed to retrieve assigned well.");
            }
            return result;
        }

        

        private void TagNewIfsRows(SurveyGrid<ResultSurveyValue> grid, Well well, Guid? sessionId, out Guid? resolvedRunId)
        {
            resolvedRunId = null;

            if (grid?.Rows == null || grid.Columns == null)
            {
                return;
            }

            int depthIndex = FindGridColumnIndex(grid.Columns, MxSTemplateConstant.Depth, "depth");
            int incIndex = FindGridColumnIndex(grid.Columns, MxSTemplateConstant.MWDInc, "inc");

            int azIndex = FindGridColumnIndex(grid.Columns, "Azimuth", "azimuth", "az");
            if (azIndex < 0)
            {
                azIndex = FindGridColumnIndex(grid.Columns, MxSTemplateConstant.MWDLC, "mwd lc");
            }

            Dictionary<(double Depth, double Inc), List<double?>> existingByDepthInc =
                new Dictionary<(double, double), List<double?>>();

            if (sessionId.HasValue && sessionId.Value != Guid.Empty)
            {
                ResultObject<IfsResultsResponse> existingResults = _webAppCommunicator.GetServerResponse<IfsResultsResponse>(
                    $"{IfsRouteConstants.GetIfsResults}?sessionId={sessionId.Value}", _tokenService.GetAccessToken());

                resolvedRunId = existingResults?.Data?.Configuration?.RunId;

                List<IfsInput> existingInputs = depthIndex >= 0 && incIndex >= 0 ? existingResults?.Data?.Inputs : null;
                if (existingInputs != null)
                {
                    bool isMetric = well != null && well.UnitSystem == MxSUnitSystemEnum.Metric;
                    foreach (IfsInput input in existingInputs)
                    {
                        double depth = isMetric
                            ? UnitConverter.Convert(MxSUnitSystemEnum.English, MxSUnitSystemEnum.Metric, input.Depth, MxSFormatType.MeasuredDepthDistance)
                            : input.Depth;
                        (double Depth, double Inc) key = (depth, input.Inc);
                        if (!existingByDepthInc.TryGetValue(key, out List<double?> azList))
                        {
                            azList = new List<double?>();
                            existingByDepthInc[key] = azList;
                        }
                        azList.Add(input.Az);
                    }
                }
            }

            foreach (SurveyRow<ResultSurveyValue> row in grid.Rows)
            {
                bool isNew = EvaluateIfsRowIsNew(row, depthIndex, incIndex, azIndex, existingByDepthInc);
                row.Values.Insert(0, new ResultSurveyValue
                {
                    Value = isNew ? MxSTemplateConstant.Yes : MxSTemplateConstant.No,
                    ToolTip = string.Empty,
                    State = MxSImportState.None
                });
            }
            grid.Columns.Insert(0, MxSTemplateConstant.IsNewColumn);
        }

        private static bool EvaluateIfsRowIsNew(
            SurveyRow<ResultSurveyValue> row,
            int depthIndex, int incIndex, int azIndex,
            Dictionary<(double Depth, double Inc), List<double?>> existingByDepthInc)
        {
            if (row?.Values == null)
            {
                return true;
            }

            double? depth = depthIndex >= 0 && depthIndex < row.Values.Count ? TryParseDouble(row.Values[depthIndex]?.Value) : null;
            double? inc = incIndex >= 0 && incIndex < row.Values.Count ? TryParseDouble(row.Values[incIndex]?.Value) : null;

            if (depth == null || inc == null)
            {
                return false;
            }

            if (depth.Value < 0)
            {
                return false;
            }

            double? az = azIndex >= 0 && azIndex < row.Values.Count ? TryParseDouble(row.Values[azIndex]?.Value) : null;

            (double Depth, double Inc) key = (depth.Value, inc.Value);
            if (!existingByDepthInc.TryGetValue(key, out List<double?> azList))
            {
          
                existingByDepthInc[key] = new List<double?> { az };
                return true;
            }

            if (!az.HasValue)
            {
                
                return false;
            }

            if (azList.Any(a => a.HasValue && a.Value == az.Value))
            {
                
                return false;
            }

            
            int nullIndex = azList.FindIndex(a => !a.HasValue);
            if (nullIndex >= 0)
            {
                azList[nullIndex] = az.Value;
            }
            else
            {
                azList.Add(az.Value);
            }
            return true;
        }

        private void ClearSentinelDateTimeValues(SurveyGrid<ResultSurveyValue> grid)
        {
            if (grid?.Rows == null)
            {
                return;
            }

            foreach (SurveyRow<ResultSurveyValue> row in grid.Rows)
            {
                if (row?.Values == null)
                {
                    continue;
                }
                foreach (ResultSurveyValue cell in row.Values)
                {
                    if (cell?.Value != null &&
                        string.Equals(cell.Value.ToString(), MxSConstant.minDateTime, StringComparison.OrdinalIgnoreCase))
                    {
                        cell.Value = string.Empty;
                    }
                }
            }
        }

        private static int FindGridColumnIndex(List<string> columns, string exactColumnName, params string[] keywords)
        {
            int index = columns.FindIndex(c => string.Equals(c, exactColumnName, StringComparison.OrdinalIgnoreCase));
            if (index >= 0)
            {
                return index;
            }
            return columns.FindIndex(c => !string.IsNullOrEmpty(c) && keywords.Any(k => c.ToLowerInvariant().Contains(k)));
        }

        private static double? TryParseDouble(object value)
        {
            if (value == null)
            {
                return null;
            }
            return double.TryParse(value.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out double parsed)
                ? parsed
                : (double?)null;
        }


        public ResultObject<ImportSurveyResult> GetParsedImportSurveys(string filepath, ImportSurveysRequest importSurveysRequest)
        {
            ResultObject<ImportSurveyResult> result = new ResultObject<ImportSurveyResult>();
            result.Data = new ImportSurveyResult();
            result.Data.ImportId = Guid.NewGuid();
            result.Data.ShowPreview = true;

            Well wellResult = null;
            if (importSurveysRequest != null && importSurveysRequest.CompressedWell != null)
            {
                wellResult = GZipCompression.DecompressAndDeserialize<Well>(importSurveysRequest.CompressedWell);
            }
            if (wellResult != null)
            {
                Guid.TryParse(importSurveysRequest.ImportTemplateId, out Guid templateId);

                ExportImportTemplateInformation configurtionInformation = _mxSExportImportRepository.GetExportImportTemplateInformation(templateId);
                if (configurtionInformation != null)
                {
                    MaxSurvey.Core.Infrastructure.Models.Template.ImportTemplateConfiguration? oldTemplate = configurtionInformation.Data?.ConvertToObject<MaxSurvey.Core.Infrastructure.Models.Template.ImportTemplateConfiguration>();
                    string errorMessage = "";
                    ImportTemplateConfiguration? template = JsonConvert.DeserializeObject<ImportTemplateConfiguration>(JsonConvert.SerializeObject(oldTemplate));
                    DataTable table = _serverExcelImportService.ImportSurveysToDataTable(filepath, wellResult, template, ref errorMessage);
                    if (!string.IsNullOrEmpty(errorMessage))
                    {
                        result.AddError(errorMessage);
                    }
                    if (table != null)
                    {
                        result.Data.ImportGridData.Columns = _serverExcelImportService.GetColumns(table);
                        result.Data.ImportGridData.Rows = _serverExcelImportService.GetRows(table).ToList();
                    }
                }
                else
                {
                    result.AddError("Failed to retrieve import template mapped to the well");
                }
            }
            else
            {
                result.AddError("Failed to retrieve assigned well.");
            }
            return result;
        }

        public ResultObject SubmitSurveys(Guid wellId, ImportSurveyResult importSurveyResult)
        {
            _log.LogCritical("[Webhook-Processor] SubmitSurveys started. WellId={WellId}", wellId);
            ResultObject result = new ResultObject();
            ResultObject<byte[]> zippedContent = _webAppCommunicator.GetServerResponse<byte[]>($"{WellRouteConstants.GetCompressedWell.Replace("{id}", wellId.ToString())}", _tokenService.GetAccessToken()); //_mxSWellRepository.GetWellWithIncludes(w => w.Id == wellId);
            Well wellResult = null;
            if (zippedContent != null && zippedContent.Data != null)
            {
                wellResult = GZipCompression.DecompressAndDeserialize<Well>(zippedContent.Data);
            }

            if (wellResult != null)
            {
                _log.LogCritical("[Webhook-Processor] Well loaded: {WellName}, Runs={RunCount}", wellResult.Name, wellResult.Runs?.Count);
                bool runExists = true;
                var surveysSubmission = GetSurveySubmission(importSurveyResult, wellResult, ref runExists);
                _log.LogCritical("[Webhook-Processor] SurveySubmission built. RunExists={RunExists}, RunSetCount={RunSetCount}",
                    runExists, surveysSubmission?.RunSet?.Count);

                if (runExists)
                {
                    ResultObject<SubmitSurveysResponse> submitSurveyResponse = _mxSWellProcessorService.SubmitSurveysFromThirdParty(wellResult, surveysSubmission);
                    result.Success = submitSurveyResponse.Success;
                    _log.LogCritical("[Webhook-Processor] SubmitSurveysFromThirdParty completed. Success={Success}, Message={Message}",
                        submitSurveyResponse.Success, submitSurveyResponse.Message);
                    if (!submitSurveyResponse.Success)
                    {
                        result.AddError(submitSurveyResponse.Message);
                    }
                    else
                    {
                        if (!submitSurveyResponse.Data.Succeeded)
                        {
                            _log.LogCritical("[Webhook-Processor] Survey submission data error: {Error}", submitSurveyResponse.Data.ErrorMessage);
                            result.AddError(submitSurveyResponse.Data.ErrorMessage);
                        }
                    }
                }
                else
                {
                    _log.LogCritical("[Webhook-Processor] Run does NOT exist for the submitted surveys.");
                    result.AddError("The run doesn't exist for the surveys to be selected for import. Please contact system administrator");
                }
            }
            else
            {
                _log.LogCritical("[Webhook-Processor] Unable to load well {WellId}. ZippedContent null={IsNull}", wellId, zippedContent?.Data == null);
                result.AddError("Unable to open well. Please contact system administrator");
            }
            _log.LogCritical("[Webhook-Processor] SubmitSurveys finished. Success={Success}", result.Success);
            return result;
        }

        private ThirdPartySurveysSubmission GetSurveySubmission(ImportSurveyResult importSurveyResult, Well well, ref bool runExists)
        {
            ThirdPartySurveysSubmission surveysSubmission = new ThirdPartySurveysSubmission();
            surveysSubmission.WellId = well.Id;
            surveysSubmission.RunSet = new List<SubmittedRun>();
            surveysSubmission.InsiteWellId = well.InsiteWellId;

            int runIndex = importSurveyResult.ImportGridData.Columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.Run));
            runExists = true;
            foreach (SurveyRow<ResultSurveyValue> row in importSurveyResult.ImportGridData.Rows)
            {
                string rowRunNumber = FormatRunNumber(row.Values[runIndex].Value.ToString());
                SubmittedRun submittedRun = surveysSubmission.RunSet.FirstOrDefault(r => r.RunNumber.Equals(rowRunNumber));
                if (submittedRun == null)
                {
                    submittedRun = new SubmittedRun() { RunNumber = rowRunNumber, SurveySet = new List<SubmittedSurvey>() };
                    surveysSubmission.RunSet.Add(submittedRun);
                }

                Run runFromDb = well.Runs.Where(r => r.RunNumber.Equals(submittedRun.RunNumber)).FirstOrDefault();
                if (runFromDb != null)
                {
                    RawSurvey rawSurvey = GetRawSurvey(importSurveyResult.ImportGridData.Columns, row, well);
                    submittedRun.SurveySet.Add(new SubmittedSurvey() { TransactionId = Guid.NewGuid(), Survey = rawSurvey });
                }
                else
                {
                    runExists = false;
                    break;
                }
            }
            return surveysSubmission;
        }

        private string FormatRunNumber(string runNumber)
        {
            string result = runNumber;
            if (string.IsNullOrWhiteSpace(runNumber) || runNumber.Length >= 4)
            {
                return result;
            }
            int realRunNumber;
            if (int.TryParse(runNumber, out realRunNumber))
            {
                result = string.Format("{0:D4}", realRunNumber);
            }
            return result;
        }

        private RawSurvey GetRawSurvey(List<string> columns, SurveyRow<ResultSurveyValue> row, Well well)
        {
            RawSurvey rawSurvey = new RawSurvey() { ImportSource = MxSImportFileType.ThirdParty };

            int dateTimeIndex = columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.DateTimeVariableName));
            if (dateTimeIndex > -1)
                rawSurvey.DateTime = Convert.ToDateTime(row.Values[dateTimeIndex].Value.ToString());

            int enabledIndex = columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.Enabled));
            if (enabledIndex > -1)
                rawSurvey.Enabled = Convert.ToBoolean(row.Values[enabledIndex].Value.ToString());

            int depthIndex = columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.Depth));
            if (depthIndex > -1)
            {
                double depth = Convert.ToDouble(row.Values[depthIndex].Value.ToString());
                if (well.UnitSystem == MxSUnitSystemEnum.Metric)
                {
                    depth = UnitConverter.Convert(well.UnitSystem, MxSUnitSystemEnum.English, depth, MxSFormatType.MeasuredDepthDistance);
                }
                rawSurvey.Depth = depth;
            }

            int gxRawIndex = columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.GxRaw));
            if (gxRawIndex > -1)
                rawSurvey.Gx = Convert.ToDouble(row.Values[gxRawIndex].Value.ToString());

            int gyRawIndex = columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.GyRaw));
            if (gyRawIndex > -1)
                rawSurvey.Gy = Convert.ToDouble(row.Values[gyRawIndex].Value.ToString());

            int gzRawIndex = columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.GzRaw));
            if (gzRawIndex > -1)
                rawSurvey.Gz = Convert.ToDouble(row.Values[gzRawIndex].Value.ToString());


            int bxRawIndex = columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.BxRaw));
            if (bxRawIndex > -1)
                rawSurvey.Bx = Convert.ToDouble(row.Values[bxRawIndex].Value.ToString());

            int byRawIndex = columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.ByRaw));
            if (byRawIndex > -1)
                rawSurvey.By = Convert.ToDouble(row.Values[byRawIndex].Value.ToString());

            int bzRawIndex = columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.BzRaw));
            if (bzRawIndex > -1)
                rawSurvey.Bz = Convert.ToDouble(row.Values[bzRawIndex].Value.ToString());

            int mwdIncIndex = columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.MWDInc));
            if (mwdIncIndex > -1)
            {
                string mwdIncValue = row.Values[mwdIncIndex].Value?.ToString();
                if (string.IsNullOrWhiteSpace(mwdIncValue))
                {
                    rawSurvey.MWDInclination = null;
                    rawSurvey.Enabled = false;
                }
                else
                {
                    rawSurvey.MWDInclination = Convert.ToDouble(mwdIncValue);
                }
            }

            int mwdLCIndex = columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.MWDLC));
            if (mwdLCIndex > -1)
                rawSurvey.MWDLongCollar = Convert.ToDouble(row.Values[mwdLCIndex].Value.ToString());

            MxSSurveyPumpStatus pumpStatus = MxSSurveyPumpStatus.NA;
            int pumpStatusIndex = columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.PumpStatus));
            if (pumpStatusIndex > -1 && Enum.TryParse(Convert.ToString(row.Values[pumpStatusIndex].Value.ToString()), true, out pumpStatus))
            {
                rawSurvey.PumpStatus = pumpStatus;
            }

            MxSAzimuthTypeEnum azimuthType = MxSAzimuthTypeEnum.NA;
            int azimuthTypeIndex = columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.AzimuthType));
            if (azimuthTypeIndex > -1)
            {
                if (Enum.TryParse(Convert.ToString(row.Values[azimuthTypeIndex].Value.ToString()), true, out azimuthType))
                {
                    rawSurvey.AzimuthType = azimuthType;
                }
            }

            int mwdSCIndex = columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.MWDSC));
            if (mwdSCIndex > -1)
                rawSurvey.MWDShortCollar = Convert.ToDouble(row.Values[mwdSCIndex].Value.ToString());

            int sagIncIndex = columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.SagInc));
            if (sagIncIndex > -1)
                rawSurvey.SagInclination = Convert.ToDouble(row.Values[sagIncIndex].Value.ToString());

            int temperatureIndex = columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.Temperature));
            if (temperatureIndex > -1)
            {
                double temperature = Convert.ToDouble(row.Values[temperatureIndex].Value.ToString());
                if (well.UnitSystem == MxSUnitSystemEnum.Metric)
                {
                    temperature = UnitConverter.Convert(well.UnitSystem, MxSUnitSystemEnum.English, temperature, MxSFormatType.Temperature);
                }
                rawSurvey.Temperature = temperature;
            }

            return rawSurvey;
        }

        public ResultObject<ProcessRawSurveyResponse> ImportPlanSurveys(ImportSurveysPayload payload)
        {
            ResultObject<ProcessRawSurveyResponse> processResponse = new ResultObject<ProcessRawSurveyResponse>();
            Well well = GZipCompression.DecompressAndDeserialize<Well>(payload?.CompressedWell);
            List<RawSurvey> rawSurveys = new List<RawSurvey>();
            string msg = "";

            foreach (var tempSurvey in payload.SelectedPlanSurveys)
            {
                var survey = new RawSurvey
                {
                    MWDShortCollar = tempSurvey.Azimuth,
                    Depth = tempSurvey.Depth,
                    MWDInclination = tempSurvey.Inclination,
                    ImportSource = MxSImportFileType.DataGrid,
                };
                survey.Enabled = true;
                rawSurveys.Add(survey);
            }

            Run planRun = well.GetRun("0000");
            if (planRun == null)
            {
                planRun = well.CreateRun("0000");
            }
            List<Guid> duplicateGuidsToRemove = new List<Guid>();
            List<Guid> newGuidsToAdd = new List<Guid>();
            AddSurveysToRun(planRun, rawSurveys, ref duplicateGuidsToRemove, ref newGuidsToAdd,well);
            rawSurveys.RemoveAll(s => duplicateGuidsToRemove.Contains(s.Id));
            rawSurveys.AddRange(planRun.GetAllRawSurveys().Where(r => newGuidsToAdd.Contains(r.Id)).ToList());
            well.AddForeignKey();
            _surveyProcessorService.ProcessPlanSurveys(new ProcessingPayload
            {
                PlanSurveys = well.AllPlanSurveys
            });
            processResponse.Data = new ProcessRawSurveyResponse
            {
                Well = GZipCompression.SerializeAndCompress(well),
                ImportLogs = msg
            };
            return processResponse;
        }

        public ResultObject<ProcessRawSurveyResponse> ImportSurveysFromGrid(ImportSurveysPayload payload)
        {
            ResultObject<ProcessRawSurveyResponse> processResponse = new ResultObject<ProcessRawSurveyResponse>();
            Well well = GZipCompression.DecompressAndDeserialize<Well>(payload?.CompressedWell);

            foreach (var gridData in payload.ImportGridData)
            {
                
            }

            return processResponse;
        }

        protected void AddSurveysToRun(Run run, List<RawSurvey> importSurveywithRun, ref List<Guid> duplicateGuidsToRemove, ref List<Guid> newGuidsToAdd,Well well)
        {
            foreach (var rawSurvey in importSurveywithRun)
            {
                Solution planSolution = run.FindSolution(rawSurvey.Depth);
                if (planSolution == null)
                {
                    planSolution = run.CreateSolution(new List<MaxSurveyRule>());
                }

                double comparisonDepth = rawSurvey.Depth;
                if (well.UnitSystem == MxSUnitSystemEnum.Metric)
                {
                    comparisonDepth = UnitConverter.Convert(well.UnitSystem, MxSUnitSystemEnum.English, comparisonDepth, MxSFormatType.MeasuredDepthDistance);
                }

                var survey =
                    planSolution.PlanSurveys.FirstOrDefault(
                        item => item.Depth.CompareDoubleWithAccumulatedError(comparisonDepth));

                if (survey != null)
                {
                    duplicateGuidsToRemove.Add(rawSurvey.Id);
                    newGuidsToAdd.Add(survey.Id);
                    survey.MWDInclination = rawSurvey.MWDInclination;
                    survey.MWDShortCollar = rawSurvey.MWDShortCollar;
                }
                else
                {
                    var newPlanSurvey  = new  PlanSurvey(rawSurvey);
                    if (well.UnitSystem == MxSUnitSystemEnum.Metric)
                    {
                        newPlanSurvey.Depth = UnitConverter.Convert(well.UnitSystem, MxSUnitSystemEnum.English, newPlanSurvey.Depth, MxSFormatType.MeasuredDepthDistance);
                    }
                    planSolution.AddPlanSurvey(newPlanSurvey);
                }

                if (planSolution != null && planSolution.PlanSurveys != null && planSolution.PlanSurveys.Count() > 0)
                    planSolution.PlanSurveys.Sort();
            }

        }

    }
}
