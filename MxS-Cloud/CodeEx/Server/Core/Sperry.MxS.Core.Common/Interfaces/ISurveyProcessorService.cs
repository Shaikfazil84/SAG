using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.ImportSurveys;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Security;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Models.Workbench;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.Core.Common.Results;

namespace Sperry.MxS.Core.Common.Interfaces
{
    public interface ISurveyProcessorService
    {
        void ProcessSurveys(IList<CorrectedSurvey> correctedSurveys, IMxSProcessingOptions processingOptions, CancellationTokenSource cancellationTokenSource = null);
        
        void ProcessSurveys(IList<RawSurvey> rawSurveys, IMxSProcessingOptions processingOptions, CancellationTokenSource cancellationTokenSource = null);
        
        WorkBenchCalculationResult ProcessWorkbenchResult(IList<CorrectedSurvey> correctedSurveys, SurveyProcessingEssentials processingEssentials, MxSWorkbenchCalculationType calculationType);
        
        WorkBenchCalculationResult ProcessWorkbenchResultForPlanSurvey(IList<PlanSurvey> planSurveys, SurveyProcessingEssentials processingEssentials, MxSWorkbenchCalculationType calculationType);
        
        CorrectedSurvey RunASAAction(IList<CorrectedSurvey> correctedSurveys, bool isBroadCast = false);

        CorrectedSurvey CalculateUncertaintyValues(IList<CorrectedSurvey> correctedSurveys);

        byte[] ProcessRawSurveys(ProcessingPayload processingPayload);

        byte[] ProcessCorrectedSurveys(ProcessingPayload processingPayload);

        void ProcessPlanSurveys(ProcessingPayload processingPayload);

        ResultObject<ProcessRawSurveyResponse> ImportRawSurveysAndProcess(bool autoProcessSurvey, bool isExcelImport, Well well, ImportSurveyResult importSurvey, bool skipPreview = false);

        ResultObject<ProcessRawSurveyResponse> ImportRawSurveysWithSkipPreview(ImportRawSurveySkipPreviewRequest importRawSurveySkipPreviewRequest);

        byte[] ProcessSurveyTypeChange(ProcessSurveyTypeChangeRequest surveyTypeChangeRequest);

        byte[] RestoreCorrectedSurveys(ProcessingPayload processingPayload);

        ResultObject<ProcessRawSurveyResponse> ImportSurveysFromMRD(MxSUser loggedInUser, ImportSurveysPayload importSurveysPayload);

        ResultObject<ProcessRawSurveyResponse> ImportSurveysFromGrid(ImportSurveysPayload payload);


    }

}
