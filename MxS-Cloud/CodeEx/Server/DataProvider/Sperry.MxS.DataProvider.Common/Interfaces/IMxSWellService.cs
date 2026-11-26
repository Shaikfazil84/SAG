using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Ifs;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Security;
using Sperry.MxS.Core.Common.Requests;
using System.Collections.Generic;

namespace Sperry.MxS.DataProvider.Common.Interfaces
{
    public interface IMxSWellService
    {
        ResultObject<List<Well>> GetWells(WellSearchRequest searchRequest);

        ResultObject<Well> GetWellInfo(Guid wellId);

        ResultObject<Well> GetWell(Guid wellId);

        ResultObject<List<Well>> GetWellsInfo(List<Guid> wellIds);

        ResultObject<Well> GetWellWithInsiteId(string insiteWellId);

        ResultObject ArchiveWell(Guid wellId, string username, bool isBroadcast = false);

        ResultObject UnArchiveWell(Guid wellId, string username, bool isBroadcast = false);

        ResultObject LockWell(Guid id, string username, bool isBroadcast = false);

        ResultObject UnlockWell(Guid id, string username, bool isBroadcast = false);

        ResultObject DeleteWell(Guid wellId, string username);

        ResultObject<bool> SaveWell(Well well, MxSSaveCallerEnum saveCallerEnum = MxSSaveCallerEnum.Client, bool broadcastWellChange = true, bool isOnlyWellUpdate = false, bool isBroadcast = false, Guid? sourceWellId = null);
        
        ResultObject<bool> SaveWellFromTransfer(Well well);

        ResultObject CanSaveWell(Guid wellId, string insiteWellId, string lockedBy);

        ResultObject<Guid> UploadWell(Well well);

        ResultObject<bool> UpdateWell(UpdateWellPayload updateWellPayload);

        ResultObject<ThirdPartyWell> GetThirdPartyWell(MxSUser loggedInUser, Guid wellId);

        ResultObject<ThirdPartyIfsResult> GetThirdPartyIfsResult(MxSUser loggedInUser, Guid wellId, Guid? runId);

        ResultObject<List<ThirdPartyWell>> GetThirdPartyAllWells(MxSUser loggedInUser);

        ResultObject<LinkInsiteWellResponse> ActivateLinkToInsiteWell(LinkInsiteWellRequest request);

        ResultObject<int> GetWellCount();

        ResultObject<Well> CopyWell(Guid wellId, string username);

        ResultObject<int> GetActiveWellCount();

        ResultObject ForceDeleteWell(Guid wellId);

        ResultObject DeleteWellAssociationFor3MWDUser(Guid wellId, List<Guid> userIds, MxSUser loggedInUser);

        ResultObject AssociateWellFor3MWDUser(Guid wellId, List<Guid> userIds, MxSUser loggedInUser);
    }
}
