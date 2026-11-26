using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using DocumentFormat.OpenXml.Office2016.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.ImportSurveys;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.Core.Common.Results;
using Sperry.MxS.Processor.Common.Extensions;
using Sperry.MxS.Processor.Common.Interfaces;
using System.Net.Http.Headers;

namespace Sperry.MxS.Processor.Server.Controllers
{
  //  [Authorize]
    [Route(MxSProcessorEndPointConstants.BaseRoot)]
    public class SurveyImporterController : Controller
    {
        private readonly ILogger _logger;
        private IMxSSurveyImporterService _mxsSurveyImporterService;
        private ISurveyProcessorService _surveyProcessorService;

        public SurveyImporterController(IMxSSurveyImporterService mxsSurveyImporterService, ILoggerFactory loggerFactory,ISurveyProcessorService surveyProcessorService)
        {
            _logger = loggerFactory.CreateLogger<SurveyImporterController>();
            _mxsSurveyImporterService = mxsSurveyImporterService;
            _surveyProcessorService = surveyProcessorService;
        }

        [HttpPost]
        [Route(MxSProcessorEndPointConstants.ParseSurveysFromExcel)]
        public ResultObject<ImportSurveyResult> ParseSurveysFromExcel(Guid wellId)
        {
            ResultObject<ImportSurveyResult> result = new ResultObject<ImportSurveyResult>();
            try
            {
                if (Request.ContentType == null || !Request.ContentType.Contains("multipart/form-data"))
                {
                    result.AddMessage("No file uploaded");
                    result.Success = false;
                }
                else
                {
                    var files = Request.Form.Files;
                    string tempFilePath = GetDataFile(files);
                    if (!string.IsNullOrEmpty(tempFilePath))
                    {
                        result = _mxsSurveyImporterService.GetParsedSurveys(tempFilePath, wellId);
                    }
                    else
                    {   
                        result.AddMessage("No excel file uploaded");
                        result.Success = false;
                    }
                    try
                    {
                        System.IO.File.Delete(tempFilePath);
                    }
                    catch { }
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                result.Success = false;
                _logger.LogCritical(0, ex, $"Error in ParseSurveysFromExcel" + ex.ToString());
            }
            return result;
        }

        [HttpPost]
        [Route(MxSProcessorEndPointConstants.ParseIfsSurveysFromExcel)]
        public ResultObject<ImportSurveyResult> ParseIfsSurveys(Guid wellId, [FromQuery] Guid? sessionId = null)
        {
            ResultObject<ImportSurveyResult> result = new ResultObject<ImportSurveyResult>();
            try
            {
                if (Request.ContentType == null || !Request.ContentType.Contains("multipart/form-data"))
                {
                    result.AddMessage("No file uploaded");
                    result.Success = false;
                }
                else
                {
                    var files = Request.Form.Files;
                    string tempFilePath = GetDataFile(files);
                    if (!string.IsNullOrEmpty(tempFilePath))
                    {
                        result = _mxsSurveyImporterService.GetParsedIfsSurveys(tempFilePath, wellId, sessionId);
                    }
                    else
                    {
                        result.AddMessage("No excel file uploaded");
                        result.Success = false;
                    }
                    try
                    {
                        System.IO.File.Delete(tempFilePath);
                    }
                    catch { }
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                result.Success = false;
                _logger.LogCritical(0, ex, $"Error in ParseIfsSurveys" + ex.ToString());
            }
            return result;
        }

        [HttpPost]
        [Route(MxSProcessorEndPointConstants.ThirdPartySubmitSurveys)]
        public ResultObject SubmitSurveys(Guid wellId, [FromBody] ImportSurveyResult importSurveyResult)
        {
            _logger.LogCritical("[Webhook-Processor] ThirdPartySubmitSurveys called. WellId={WellId}, ImportId={ImportId}, Columns={Cols}, Rows={Rows}",
                wellId, importSurveyResult?.ImportId,
                importSurveyResult?.ImportGridData?.Columns?.Count,
                importSurveyResult?.ImportGridData?.Rows?.Count);

            ResultObject result = new ResultObject();
            try
            {
                result = _mxsSurveyImporterService.SubmitSurveys(wellId, importSurveyResult);
                _logger.LogCritical("[Webhook-Processor] SubmitSurveys completed. Success={Success}, Message={Message}", result?.Success, result?.Message);
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                result.AddException(ex);
                _logger.LogCritical(ex, "[Webhook-Processor] EXCEPTION in SubmitSurveys: {Message}, StackTrace={StackTrace}", ex.Message, ex.StackTrace);
            }

            return result;
        }

        [HttpGet]
        [Route(MxSProcessorEndPointConstants.GetCellColors)]
        public ResultObject<List<CellColor>> GetCellColors()
        {
            var result = new ResultObject<List<CellColor>>();
            try
            {
                result.Data = new List<CellColor>(4);
                result.Data.Add(new CellColor() { HexColor = "#FFFFFF", State = MxSImportState.None });
                result.Data.Add(new CellColor() { HexColor = "#008000", State = MxSImportState.Pass });
                result.Data.Add(new CellColor() { HexColor = "#FFFF00", State = MxSImportState.Warning });
                result.Data.Add(new CellColor() { HexColor = "#FF0000", State = MxSImportState.Error });
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error in GetCellColors");
            }
            return result;
        }

        [HttpPost]
        [Route(MxSProcessorEndPointConstants.ParseImportSurveys)]
        public ResultObject<ImportSurveyResult> ParseImportSurveys()
        {
            ResultObject<ImportSurveyResult> result = new ResultObject<ImportSurveyResult>();
            try
            {
                if (Request.ContentType == null || !Request.ContentType.Contains("multipart/form-data"))
                {
                    result.AddMessage("No file uploaded");
                    result.Success = false;
                }
                else
                {
                    var str = Request.Form["importSurveys"].ToString();

                    ImportSurveysRequest? importSurveysRequest = JsonConvert.DeserializeObject<ImportSurveysRequest>(str);

                    var files = Request.Form.Files;
                    string tempFilePath = GetDataFile(files);
                    if (!string.IsNullOrEmpty(tempFilePath))
                    {
                        result = _mxsSurveyImporterService.GetParsedImportSurveys(tempFilePath, importSurveysRequest);
                    }
                    else
                    {
                        result.AddMessage("No excel file uploaded");
                        result.Success = false;
                    }
                    try
                    {
                        System.IO.File.Delete(tempFilePath);
                    }
                    catch { }
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                result.Success = false;
                _logger.LogCritical(0, ex, $"Error in ParseSurveysFromExcel" + ex.ToString());
            }
            return result;
        }

        [HttpPost]
        [Route(MxSProcessorEndPointConstants.ReadDataFromMRDFile)]
        public ResultObject<ProcessRawSurveyResponse> ReadDataFromMRDFile([FromBody]ImportSurveysPayload importSurveysPayload)
        {
            ResultObject<ProcessRawSurveyResponse> result = new ResultObject<ProcessRawSurveyResponse>();
            try
            {
                result = _surveyProcessorService.ImportSurveysFromMRD(Request.HttpContext.GetMxSUser(), importSurveysPayload);

            }
            catch (Exception ex)
            {
                result.AddException(ex);
                result.Success = false;
                _logger.LogCritical(0, ex, $"Error in ParseSurveysFromExcel" + ex.ToString());
            }
            return result;
        }
        [HttpPost]
        [Route(MxSProcessorEndPointConstants.ReadPlanSurveys)]
        public ResultObject<ProcessRawSurveyResponse> ReadPlanSurveys([FromBody] ImportSurveysPayload payload)
        {
            ResultObject<ProcessRawSurveyResponse> result = new ResultObject<ProcessRawSurveyResponse>();
            try
            {
                result = _mxsSurveyImporterService.ImportPlanSurveys(payload);
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                result.Success = false;
                _logger.LogCritical(0, ex, $"Error While Importing Plan Surveys" + ex.ToString());
            }
            return result;
        }
        private string GetDataFile(IFormFileCollection files)
        {
            string tempFilePath = "";
            foreach (var file in files)
            {
                var fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.ToString().Trim('"');
                if (fileName.EndsWith(".xls", StringComparison.CurrentCultureIgnoreCase) ||
                                        fileName.EndsWith(".xlsx", StringComparison.CurrentCultureIgnoreCase) ||
                                        fileName.EndsWith(".xlsm", StringComparison.CurrentCultureIgnoreCase) ||
                                        fileName.EndsWith(".mrd",StringComparison.CurrentCultureIgnoreCase))
                {
                    var filename = new FileInfo(Path.GetTempFileName());
                    var fileExtension = Path.GetExtension(file.Name);
                    tempFilePath = Path.Combine(filename.DirectoryName, filename.Name.Substring(0, filename.Name.IndexOf(filename.Extension)) + fileExtension);
                    using (FileStream fs = System.IO.File.Create(tempFilePath))
                    {
                        file.CopyTo(fs);
                        fs.Flush();
                    }
                    break;//We handle only one file per request
                }
            }

            return tempFilePath;
        }
    }
}
