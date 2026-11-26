using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.Core.Common.Results;

namespace Sperry.MxS.WebApp.Common.Interfaces
{
    public interface IMxSSurveyProcessorService
    {
        ResultObject<byte[]> ProcessRawSurveys(string accessToken, ProcessingPayload processingPayload);

        ResultObject<byte[]> ProcessCorrectedSurveys(string accessToken, ProcessingPayload processingPayload);

        ResultObject<ProcessRawSurveyResponse> ImportRawSurveys(string accessToken, ImportRawSurveyProcessRequest importRawSurveyProcessRequest);

        ResultObject<ProcessRawSurveyResponse> ImportRawSurveysSkipPreview(string accessToken, ImportRawSurveySkipPreviewRequest importRawSurveySkipPreviewRequest);

        ResultObject<byte[]> ProcessSurveyTypeChange(string accessToken, ProcessSurveyTypeChangeRequest surveyTypeChangeRequest);

        ResultObject<byte[]> RestoreCorrectedSurveys(string accessToken, ProcessingPayload processingPayload);

        ResultObject<ProcessRawSurveyResponse> ImportSurveysFromGrid(string accessToken, ImportSurveysPayload surveysPayload);

        ResultObject<RawSurveyIsEnableResponse> EnableOrDisableRawSurvey(RawSurveyIsEnableRequest rawSurveyIsEnableRequest);
    }
}
