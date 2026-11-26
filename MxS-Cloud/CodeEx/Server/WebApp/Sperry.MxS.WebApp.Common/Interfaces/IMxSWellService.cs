using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Security;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.Core.Common.ObsoleteResponses;
using Sperry.MxS.Core.Common.Results;

namespace Sperry.MxS.WebApp.Common.Interfaces
{
    public interface IMxSWellService
    {
        ResultObject<LinkInsiteWellResponse> ActivateLinkToInsiteWell(string accessToken, LinkInsiteWellRequest request);

        ResultObject ArchiveWell(string accessToken, Guid wellId);

        ResultObject AssociateWellFor3MWDUser(string accessToken, Guid wellId, List<Guid> userIds, MxSUser loggedInUser);

        ResultObject<Well> CopyWell(string accessToken, Guid wellId);

        ResultObject DeleteWellAssociationFor3MWDUser(string accessToken, Guid wellId, List<Guid> userIds, MxSUser loggedInUser);

        ResultObject DeleteWell(string accessToken, Guid id);

        ResultObject ForceDeleteWell(string accessToken, Guid id);

        ResultObject<DateTime?> GetAtomicTime(string accessToken);

        ResultObject<byte[]> GetWell(string accessToken, Guid id);

        ResultObject<Well> GetWellInfo(string accessToken, Guid wellId);

        ResultObject<byte[]> GetWells(string accessToken, WellSearchRequest searchRequest);

        ResultObject<List<Well>> GetWellsBasicInfos(string accessToken, List<Guid> wellIds);

        ResultObject<Well> GetWellWithInsiteId(string accessToken, string insiteWellId);

        ResultObject<int> GetActiveWellCount(string accessToken);

        //ResultObject<List<WaitObservatoryCorrectedSurvey>> GetSurveysWaitingToBeProcessed(string accessToken);

        //TODO Sandeep Implimented in ThirdPArtyWellService

        //ResultObject<ThirdPartyWell> GetThirdPartyWell(string accessToken, MxSUser loggedInUser, Guid wellId);

        //ResultObject<List<ThirdPartyWell>> GetThirdPartyAllWells(string accessToken, MxSUser loggedInUser);

        ResultObject<int> GetWellCount(string accessToken);

        ResultObject LockWell(string accessToken, Guid id);

        ResultObject<CorrectedSurveyResponse> RetrieveCorrectedSurvey(string accessToken, CorrectedSurveyRequest correctedSurveyRequest);

        ResultObject<CorrectedSurveyResponse> RetrieveCorrectedSurveyFromAgent(string accessToken, byte[] correctedSurveyRequest);

        ResultObject<SubmitSurveysResponse> SubmitSurveys(string accessToken, SurveysSubmission submission);

        ResultObject<SubmitSurveysResponse> SubmitSurveysFromAgent(string accessToken, byte[] submission);

        //ResultObject<SubmitSurveysResponse> SubmitSurveysFromThirdParty(string accessToken, ThirdPartySurveysSubmission submission);

        //ResultObject SaveSurveysWaitingToBeProcessed(string accessToken, List<WaitObservatoryCorrectedSurvey> surveysWaitingToProcess);

        ResultObject UpdateWell(string accessToken, UpdateWellPayload updateWellPayload);

        ResultObject UploadWell(string accessToken, JobRequest jobRequest);

        ResultObject<bool> SaveWell(string accessToken, SaveWellPayload saveWellPayload, MxSSaveCallerEnum saveCallerEnum = MxSSaveCallerEnum.Client, bool broadcastWellChange = true);
        
        ResultObject<bool> SaveWellFromTransfer(string accessToken, SaveWellPayload saveWellPayload);

        ResultObject UnArchiveWell(string accessToken, Guid wellId);

        ResultObject UnlockWell(string accessToken, Guid id);

        ResultObject<Well> BuildWell(string accessToken, Guid id);

        ResultObject<bool> SaveWellInfo(string accessToken, Well wellToSave);

        RigTimeResponse RigTimeOffsetForSolution(string timeoffset, bool flag);

        JobRequest ReadFilesFromContext(JobRequest jobRequest);
    }
}
