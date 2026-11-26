using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Security;
using Sperry.MxS.Core.Common.Enums;

namespace Sperry.MxS.DataProvider.Common.Interfaces
{
    public interface IMxSAppUserService
    {
        ResultObject<AppUser> GetAppUser(Guid userId);

        ResultObject<AppUser> GetAppUser(MxSUser loggedInUser);

        ResultObject AddAppUser(AppUser appUser);

        ResultObject<List<AppUser>> GetAll3MWDUsers();

        ResultObject<List<AppUser>> GetAppUsersMappedToWell(Guid wellId);

        ResultObject<Guid> GetWellMappedFor3MWDUser(Guid userId);

        ResultObject<List<Guid>> GetAllWellsMappedFor3MWDUser(Guid userId);

        ResultObject<bool> UpdateUsersStatus(List<Guid> userIds, bool isActive);

        ResultObject<List<AppUser>> GetUsersByActiveStatus(bool isActive, Guid wellId);
        
        ResultObject<List<AdminUser>> GetAllAdminUsers();
        
        ResultObject<bool> AddAdminUser(AdminUser adminUser);
        
        ResultObject<bool> RemoveAdminUser(AdminUser adminUser);
        
        ResultObject<bool> IsAdmin(string email);
        
        ResultObject<List<MxSAuthUser>> GetAllMxSAuthUsers();
        
        ResultObject<bool> AddMxSAuthUser(MxSAuthUser mxsAuthUser);
        
        ResultObject<bool> RemoveMxSAuthUser(MxSAuthUser mxsAuthUser);
        
        ResultObject<bool> UpdateMxSAuthUser(MxSAuthUser mxsAuthUser);
        
        ResultObject<MxSAuthUser> IsMxSAuthUser(string email);
        
        ResultObject<List<MxSAuthUser>> GetMxSAuthUsersByRole(MxSAuthRole role);
        
        ResultObject AssociateWellFor3MWDUser(Guid wellId, string wellName, List<Guid> userIds, MxSUser loggedInUser);

        ResultObject DeleteWellAssociationFor3MWDUser(Guid wellId, string wellName, List<Guid> userIds, MxSUser loggedInUser, bool isBroadcast = true);

    }
}
