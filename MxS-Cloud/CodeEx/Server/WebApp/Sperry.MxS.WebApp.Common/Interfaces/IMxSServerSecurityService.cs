using DocumentFormat.OpenXml.Spreadsheet;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Security;
using Sperry.MxS.Core.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Common.Interfaces
{
    public interface IMxSServerSecurityService
    {
        ResultObject<bool> AddAdminUser(string accessToken, AdminUser adminUser);

        ResultObject<List<AppUser>> GetAll3MWDUsers(string accessToken);

        ResultObject<List<AdminUser>> GetAllAdminUsers(string accessToken);

        ResultObject<List<AppUser>> GetUsersByActiveStatus(string accessToken, bool isActive, Guid wellId);

        ResultObject<Guid> GetWellMappedFor3MWDUser(string accessToken, Guid userId);

        ResultObject<bool> RemoveAdminUser(string accessToken, AdminUser adminUser);

        ResultObject<bool> UpdateUsersStatus(string accessToken, List<Guid> userIds, bool isActive);

        ResultObject<bool> IsAdmin(string accessToken);

        ResultObject<bool> AddMxSAuthUser(string accessToken, MxSAuthUser mxsAuthUser);

        ResultObject<List<MxSAuthUser>> GetAllMxSAuthUsers(string accessToken);

        ResultObject<bool> RemoveMxSAuthUser(string accessToken, MxSAuthUser mxsAuthUser);

        ResultObject<bool> UpdateMxSAuthUser(string accessToken, MxSAuthUser mxsAuthUser);

        ResultObject<MxSAuthUser> IsMxSAuthUser(string accessToken);

        ResultObject<List<MxSAuthUser>> GetMxSAuthUsersByRole(string accessToken, MxSAuthRole role);

        //TODO Sandeep
        //ResultObject AssociateWellFor3MWDUser(Guid wellId, string wellName, List<Guid> userIds, MxSUser loggedInUser);
        //ResultObject DeleteWellAssociationFor3MWDUser(Guid wellId, string wellName, List<Guid> userIds, MxSUser loggedInUser);
        //ResultObject<List<Guid>> GetAllWellsMappedFor3MWDUser(Guid userId);
        //AppUser GetAppUser(MxSUser user);
        //ResultObject<List<AppUser>> GetAppUsersMappedToWell(Guid wellId);
        //ResultObject RegisterUser(MxSUser user);
    }
}
