using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.WebApp.Common.Extensions;
using System.Net.Http.Headers;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.WebApp.Common.Interfaces;
using Sperry.MxS.Core.Common.Results;
using Sperry.MxS.Core.Common.ImportSurveys;
using Sperry.MxS.Core.Common.Models.Results;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Requests;

namespace Sperry.MxS.WebApp.Server.Controllers
{
    [Authorize]
    [Route(MxSApiEndPointConstants.BaseRoot)]
    public class SurveyImporterController : ControllerBase
    {
        private readonly ILogger _logger;
        private IMxSSurveyImporterService _mxsSurveyImporterService;

        public SurveyImporterController(IMxSSurveyImporterService mxsSurveyImporterService, ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<SurveyImporterController>();
            _mxsSurveyImporterService = mxsSurveyImporterService;
        }

        [HttpPost]
        [Route(MxSApiEndPointConstants.ParseSurveysFromExcel)]
        public ResultObject<ImportSurveyResult> ParseSurveysFromExcel(Guid wellId)
        {
            ResultObject<ImportSurveyResult> result = new ResultObject<ImportSurveyResult>();
            try
            {
                if (Request.ContentType == null || !Request.ContentType.Contains("multipart/form-data"))
                {
                    result.AddError("No file uploaded");
                    result.Success = false;
                }
                else
                {
                    IFormFile formFile = GetFormFile(Request.Form.Files);
                    if(formFile != null)
                    {
                        result = _mxsSurveyImporterService.GetParsedSurveys(formFile, wellId, GetAccessToken(Request));
                    }
                    else
                    {
                        result.AddError("No excel file was uploaded");
                        result.Success = false;
                    }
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
        [Route(MxSApiEndPointConstants.ParseImportSurveysFromExcel)]
        public ResultObject<ImportSurveyResult> ParseImportSurveysFromExcel()
        {
            ResultObject<ImportSurveyResult> result = new ResultObject<ImportSurveyResult>();
            try
            {
                if (Request.ContentType == null || !Request.ContentType.Contains("multipart/form-data"))
                {
                    result.AddError("No file uploaded");
                    result.Success = false;
                }
                else
                {
                    IFormFile formFile = GetFormFile(Request.Form.Files);
                    if (formFile != null)
                    {
                        var importSurveyStr = Request.Form["saveWellPayload"].ToString();
                        ImportSurveysRequest importSurveysRequest = JsonConvert.DeserializeObject<ImportSurveysRequest>(importSurveyStr);
                        result = _mxsSurveyImporterService.GetParsedImportSurveys(formFile, importSurveysRequest,  GetAccessToken(Request));
                    }
                    else
                    {
                        result.AddError("No excel file was uploaded");
                        result.Success = false;
                    }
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
        [Route(MxSApiEndPointConstants.ParseIfsSurveysFromExcel)]
        public ResultObject<ImportSurveyResult> ParseIfsSurveysFromExcel(Guid wellId, [FromQuery] Guid? sessionId = null)
        {
            ResultObject<ImportSurveyResult> result = new ResultObject<ImportSurveyResult>();
            try
            {
                if (Request.ContentType == null || !Request.ContentType.Contains("multipart/form-data"))
                {
                    result.AddError("No file uploaded");
                    result.Success = false;
                }
                else
                {
                    IFormFile formFile = GetFormFile(Request.Form.Files);
                    if (formFile != null)
                    {
                        result = _mxsSurveyImporterService.GetParsedIfsSurveys(formFile, wellId, GetAccessToken(Request), sessionId);
                    }
                    else
                    {
                        result.AddError("No excel file was uploaded");
                        result.Success = false;
                    }
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                result.Success = false;
                _logger.LogCritical(0, ex, $"Error in ParseIfsSurveysFromExcel" + ex.ToString());
            }
            return result;
        }

        [HttpPost]
        [Route(MxSApiEndPointConstants.ThirdPartySubmitSurveys)]
        public ResultObject SubmitSurveys(Guid wellId, [FromBody] ImportSurveyResult importSurveyResult)
        {
            ResultObject result = new ResultObject();
            try
            {
                result = _mxsSurveyImporterService.SubmitSurveys(wellId, importSurveyResult, GetAccessToken(Request));
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error in SubmitSurveys");
            }

            return result;
        }

        [HttpGet]
        [Route(MxSApiEndPointConstants.GetCellColors)]
        public ResultObject<List<CellColor>> GetCellColors()
        {
            ResultObject<List<CellColor>> result = new ResultObject<List<CellColor>>();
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
        [Route(MxSApiEndPointConstants.ImportSurveysFromMRDFile)]
        public ResultObject<ProcessRawSurveyResponse> ImportSurveysFromMRDFile([FromBody]ImportSurveysPayload importSurveysPayload)
        {
            ResultObject <ProcessRawSurveyResponse> result = new ResultObject<ProcessRawSurveyResponse>();
            try
            {
                result = _mxsSurveyImporterService.ImportSurvyesFromFile(importSurveysPayload,GetAccessToken(Request));
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error While Importing Surveys From File");
            }
            return result;
        }

        [HttpPost]
        [Route(MxSApiEndPointConstants.ImportPlanSurveys)]
        public ResultObject<ProcessRawSurveyResponse> ImportPlanSurveys([FromBody] ImportSurveysPayload importSurveysPayload)
        {
            ResultObject<ProcessRawSurveyResponse> result = new ResultObject<ProcessRawSurveyResponse>();
            try
            {
               result =  _mxsSurveyImporterService.ImportPlanSurveys(importSurveysPayload);
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logger.LogCritical(0, ex, $"Error While Importing Plan Survyes ");
            }
            return result;
        }

        private IFormFile GetFormFile(IFormFileCollection files)
        {
            foreach (var file in files)
            {
                var fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.ToString().Trim('"');
                if (fileName.EndsWith(".xls", StringComparison.CurrentCultureIgnoreCase) ||
                                        fileName.EndsWith(".xlsx", StringComparison.CurrentCultureIgnoreCase) ||
                                        fileName.EndsWith(".xlsm", StringComparison.CurrentCultureIgnoreCase))
                {
                    return file;
                }
            }
            return null;
        }
    }
}