using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Constants.Routes
{
    public static class WellRouteConstants
    {
        public const string BaseRoute = RouteMapConstants.BaseRoute;
        public const string GetWell = "wells/{id}";
        public const string GetWellInfo = "wells/wellinfo/{id}";
        public const string GetWellsBasicInfos = "wells/wellsBasicInfos";
        public const string GetCompressedWell = "wells/compressed/{id}/";
        public const string GetWellWithInsiteId = "wells/insite/{insitewellid}";
        public const string GetWells = "wells";
        public const string Wellsforclient = "wellsforclient";
        public const string GetAtomicTime = "time";
        public const string DeleteWell = "wells/delete/{id}";
        public const string ArchiveWell = "wells/archive/{id}";
        public const string UnArchiveWell = "wells/unarchive/{id}";
        public const string SaveWell = "wells/save";
        public const string SaveWellFromCompressedRequest = "wells/save/compress";
        public const string SaveWellFromWellTransfer = "wells/save/transfer";
        public const string UploadWell = "wells/uploadWell";
        public const string LockWell = "wells/lock/{id}";
        public const string UnlockWell = "wells/unlock/{id}";
        public const string CopyWell = "wells/copy/{id}";
        public const string SubmitSurveys = "receiver/surveys";
        public const string RetrieveSurvey = "receiver";
        public const string AssociateWellFor3MWDUser = "wells/associatewellFor3mwduser/users/{wellId}";
        public const string DeleteWellAssociationFor3MWDUser = "wells/DeleteWellAssociationFor3MWDUser/deleteusers/{wellId}";
        public const string ActivateLinkToInsiteWell = "wells/activatelinktoinsitewell/{id}";
        public const string UpdateWell = "wells/UpdateWell";
        public const string SubmitSurveysFromAgent = "receiverfromagent/surveys";
        public const string RetrieveCorrectedSurveyFromAgent = "RetrieveCorrectedSurveyFromAgent";
        public const string RigTimeOffsetForSolution = "wells/RigTimeOffsetForSolution/{timeOffset}/{flag}";
    }
}
