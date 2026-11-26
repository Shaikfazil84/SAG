using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.ObsoleteResponses;

namespace Sperry.MxS.Processor.Common.Interfaces
{
    public interface IMxSWellProcessorService
    {
        ResultObject<SubmitSurveysResponse> SubmitSurveysFromThirdParty(Well well, ThirdPartySurveysSubmission submission);

        ResultObject<SubmitSurveysResponse> SubmitSurveys(SurveysSubmission submission);

        ResultObject<CorrectedSurveyResponse> RetrieveCorrectedSurvey(string insiteWellId, DateTime universalTime);

        string Convert(object[] values);
    }
}