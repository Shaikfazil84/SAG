using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.ImportSurveys;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.Core.Common.Results;
using Sperry.MxS.WebApp.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Services
{
    public class MxSSurveyImporterService : IMxSSurveyImporterService
    {
        private IMxSProcessorCommunicator _mxSProcessorCommunicator;

        public MxSSurveyImporterService(IMxSProcessorCommunicator mxSProcessorCommunicator)
        {
            _mxSProcessorCommunicator = mxSProcessorCommunicator;
        }

        public ResultObject<ImportSurveyResult> GetParsedSurveys(IFormFile formFile, Guid wellId, string token)
        {
            using (MemoryStream memoryStream = new MemoryStream())
            {
                formFile.OpenReadStream();
                formFile.CopyTo(memoryStream);
                byte[] streamArray = memoryStream.ToArray();

                using (HttpClient client = new HttpClient())
                {
                    using (MultipartFormDataContent content = new MultipartFormDataContent())
                    {
                        ByteArrayContent fileContent = new ByteArrayContent(streamArray);
                        content.Add(fileContent, formFile.Name, formFile.FileName);
                        string methodName = MxSProcessorEndPointConstants.ParseSurveysFromExcel.Replace("{wellId}", wellId.ToString());
                        return _mxSProcessorCommunicator.PostToServer<ImportSurveyResult>(methodName, content, token);
                    }
                }
            }
        }

        public ResultObject<ImportSurveyResult> GetParsedIfsSurveys(IFormFile formFile, Guid wellId, string token, Guid? sessionId = null)
        {
            using (MemoryStream memoryStream = new MemoryStream())
            {
                formFile.OpenReadStream();
                formFile.CopyTo(memoryStream);
                byte[] streamArray = memoryStream.ToArray();

                using (HttpClient client = new HttpClient())
                {
                    using (MultipartFormDataContent content = new MultipartFormDataContent())
                    {
                        ByteArrayContent fileContent = new ByteArrayContent(streamArray);
                        content.Add(fileContent, formFile.Name, formFile.FileName);
                        string methodName = MxSProcessorEndPointConstants.ParseIfsSurveysFromExcel.Replace("{wellId}", wellId.ToString());
                        if (sessionId.HasValue && sessionId.Value != Guid.Empty)
                        {
                            methodName += $"?sessionId={sessionId.Value}";
                        }
                        return _mxSProcessorCommunicator.PostToServer<ImportSurveyResult>(methodName, content, token);
                    }
                }
            }
        }

        public ResultObject<ImportSurveyResult> GetParsedImportSurveys(IFormFile formFile, ImportSurveysRequest importSurveysRequest, string token)
        {
            using (MultipartFormDataContent content = new MultipartFormDataContent())
            {
                content.Add(new StringContent(JsonConvert.SerializeObject(importSurveysRequest)), "importSurveys");

                using (MemoryStream memoryStream = new MemoryStream())
                {
                    formFile.OpenReadStream();
                    formFile.CopyTo(memoryStream);
                    byte[] streamArray = memoryStream.ToArray();
                    ByteArrayContent fileContent = new ByteArrayContent(streamArray);
                    content.Add(fileContent, formFile.Name, formFile.FileName);
                }

                return _mxSProcessorCommunicator.PostToServer<ImportSurveyResult>(MxSProcessorEndPointConstants.ParseImportSurveys, content, token);
            }
        }

        public ResultObject SubmitSurveys(Guid wellId, ImportSurveyResult importSurveyResult, string token)
        {
            ResultObject result = new ResultObject();
            string methodName = MxSProcessorEndPointConstants.ThirdPartySubmitSurveys.Replace("{wellId}", wellId.ToString());
            var response = _mxSProcessorCommunicator.PostToServer<bool>(string.Format(methodName, wellId), importSurveyResult, token);
            if (response != null)
            {
                result.Message = response.Message;
                result.Success = response.Success;
            }
            return result;
        }

        public ResultObject<ProcessRawSurveyResponse> ImportSurvyesFromFile(ImportSurveysPayload importSurveysPayload,string accesstoken)
        {
            return _mxSProcessorCommunicator.PostToServer<ProcessRawSurveyResponse> (MxSProcessorEndPointConstants.ReadDataFromMRDFile, importSurveysPayload, accesstoken);
        }

        public ResultObject<ProcessRawSurveyResponse> ImportPlanSurveys(ImportSurveysPayload surveysPayload)
        {
            return _mxSProcessorCommunicator.PostToServer<ProcessRawSurveyResponse>(MxSProcessorEndPointConstants.ReadPlanSurveys, surveysPayload, "");
        }
        
    }
}
