using Sperry.MxS.Core.Common.ImportSurveys;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.Core.Common.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Processor.Common.Interfaces
{
    public interface IMxSSurveyImporterService
    {
        ResultObject<ImportSurveyResult> GetParsedSurveys(string filepath, Guid wellId);

        ResultObject<ImportSurveyResult> GetParsedIfsSurveys(string filepath, Guid wellId, Guid? sessionId = null);

        ResultObject SubmitSurveys(Guid wellId, ImportSurveyResult importSurveyResult);

        ResultObject<ImportSurveyResult> GetParsedImportSurveys(string filepath, ImportSurveysRequest importSurveysRequest);

        ResultObject<ProcessRawSurveyResponse> ImportPlanSurveys(ImportSurveysPayload payload);

        ResultObject<ProcessRawSurveyResponse> ImportSurveysFromGrid(ImportSurveysPayload payload);
    }
}
