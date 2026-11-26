using MaxSurvey.Agent.Common.Enums;
using MaxSurvey.Agent.Common.Helpers;
using MaxSurvey.Agent.Common.Models;
using MaxSurvey.Agent.Common.Models.Surveys;
using System.Collections.Generic;
using System.Threading;

namespace MaxSurvey.Agent.Common.Interfaces
{
    public interface ISurveyProcessorService
    {
        void ProcessSurveys(IList<CorrectedSurvey> correctedSurveys, IMxSProcessingOptions processingOptions, CancellationTokenSource cancellationTokenSource = null);
        
        void ProcessSurveys(IList<RawSurvey> rawSurveys, IMxSProcessingOptions processingOptions, CancellationTokenSource cancellationTokenSource = null);
        
        CorrectedSurvey RunASAAction(IList<CorrectedSurvey> correctedSurveys, bool isBroadCast = false);

        CorrectedSurvey CalculateUncertaintyValues(IList<CorrectedSurvey> correctedSurveys);
    }
}
