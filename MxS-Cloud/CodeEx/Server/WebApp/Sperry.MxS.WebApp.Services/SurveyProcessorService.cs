using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Extensions;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Models.Workbench;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.Core.Common.Results;
using Sperry.MxS.WebApp.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Services
{
    public class MxSSurveyProcessorService : IMxSSurveyProcessorService
    {
        private IMxSWellService _mxSWellService;
        private IMxSProcessorCommunicator _mxSProcessorCommunicator;

        public MxSSurveyProcessorService(IMxSProcessorCommunicator mxSProcessorCommunicator, IMxSWellService mxSWellService)
        {
            _mxSProcessorCommunicator = mxSProcessorCommunicator;
            _mxSWellService = mxSWellService;
        }

        public ResultObject<byte[]> ProcessRawSurveys(string accessToken, ProcessingPayload processingPayload)
        {
            return _mxSProcessorCommunicator.PostToServer<byte[]>($"{MxSProcessorEndPointConstants.ProcessRawSurveys}", processingPayload);
        }

        public ResultObject<byte[]> ProcessCorrectedSurveys(string accessToken, ProcessingPayload processingPayload)
        {
            return _mxSProcessorCommunicator.PostToServer<byte[]>($"{MxSProcessorEndPointConstants.ProcessCorrectedSurveys}", processingPayload);
        }

        public ResultObject<ProcessRawSurveyResponse> ImportRawSurveys(string accessToken, ImportRawSurveyProcessRequest importRawSurveyProcessRequest)
        {
            return _mxSProcessorCommunicator.PostToServer<ProcessRawSurveyResponse>($"{MxSProcessorEndPointConstants.ImportRawSurveys}", importRawSurveyProcessRequest,accessToken);
        }

        public ResultObject<ProcessRawSurveyResponse> ImportRawSurveysSkipPreview(string accessToken, ImportRawSurveySkipPreviewRequest importRawSurveySkipPreviewRequest)
        {
            return _mxSProcessorCommunicator.PostToServer<ProcessRawSurveyResponse>($"{MxSProcessorEndPointConstants.ImportRawSurveysSkipPreview}", importRawSurveySkipPreviewRequest, accessToken);
        }

        public ResultObject<byte[]> ProcessSurveyTypeChange(string accessToken, ProcessSurveyTypeChangeRequest surveyTypeChangeRequest)
        {
            return _mxSProcessorCommunicator.PostToServer<byte[]>($"{MxSProcessorEndPointConstants.ProcessSurveyTypeChange}", surveyTypeChangeRequest, accessToken);
        }

        public ResultObject<byte[]> RestoreCorrectedSurveys(string accessToken, ProcessingPayload processingPayload)
        {
            return _mxSProcessorCommunicator.PostToServer<byte[]>($"{MxSProcessorEndPointConstants.RestoreCorrectedSurveys}", processingPayload);
        }

        public ResultObject<ProcessRawSurveyResponse> ImportSurveysFromGrid(string accessToken, ImportSurveysPayload surveysPayload)
        {
            return _mxSProcessorCommunicator.PostToServer<ProcessRawSurveyResponse>(MxSProcessorEndPointConstants.ImportSurveysFromGrid, surveysPayload, accessToken);
        }

        public ResultObject<RawSurveyIsEnableResponse> EnableOrDisableRawSurvey(RawSurveyIsEnableRequest rawSurveyIsEnableRequest)
        {
            ResultObject<RawSurveyIsEnableResponse> result = new ResultObject<RawSurveyIsEnableResponse>();
            Well well = GZipCompression.DecompressAndDeserialize<Well>(rawSurveyIsEnableRequest?.CompressedWell);
            if(well != null)
            {
                // Support both single and batch operations (backward compatible)
                var surveyIds = rawSurveyIsEnableRequest.RawSurveyIds != null && rawSurveyIsEnableRequest.RawSurveyIds.Any()
                    ? rawSurveyIsEnableRequest.RawSurveyIds
                    : new List<Guid> { rawSurveyIsEnableRequest.RawSurveyId };

                foreach (var surveyId in surveyIds)
                {
                    var rawSurvey = well.AllRawSurveys.FirstOrDefault(r => r.Id == surveyId);
                    if(rawSurvey != null)
                    {
                        if (rawSurvey.IsShortSurvey())
                        {
                            ShortSurvey? shortSurvey = well.AllShortSurveys.FirstOrDefault(s => s.Depth.CompareDouble(rawSurvey.Depth) && s.DateTime == rawSurvey.DateTime);
                            if (shortSurvey != null)
                            {
                                shortSurvey.Enabled = rawSurvey.Enabled;
                            }
                        }
                        else
                        {
                            if (rawSurvey.Enabled)
                            {
                                rawSurvey.CreateDefaultCorrectedSurvey();
                            }
                        }
                    }
                }

                well.AddForeignKey();
                byte[] updatedWelldata = GZipCompression.SerializeAndCompress(well);

                result.Data = new RawSurveyIsEnableResponse
                {
                    Well = updatedWelldata
                };
            }

            return result;
        }
    }
}
