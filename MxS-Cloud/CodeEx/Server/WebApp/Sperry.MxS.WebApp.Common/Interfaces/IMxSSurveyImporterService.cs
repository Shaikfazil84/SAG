using Microsoft.AspNetCore.Http;
using Sperry.MxS.Core.Common.ImportSurveys;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.Core.Common.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Common.Interfaces
{
    public interface IMxSSurveyImporterService
    {
        ResultObject<ImportSurveyResult> GetParsedSurveys(IFormFile formFile, Guid wellId, string token);

        ResultObject<ImportSurveyResult> GetParsedIfsSurveys(IFormFile formFile, Guid wellId, string token, Guid? sessionId = null);

        ResultObject<ImportSurveyResult> GetParsedImportSurveys(IFormFile formFile, ImportSurveysRequest importSurveysRequest, string token);

        ResultObject SubmitSurveys(Guid wellId, ImportSurveyResult importSurveyResult, string token);

        ResultObject<ProcessRawSurveyResponse> ImportSurvyesFromFile(ImportSurveysPayload importSurveysPayload,string accesstoken);

        ResultObject<ProcessRawSurveyResponse> ImportPlanSurveys(ImportSurveysPayload surveysPayload);

    }
}
