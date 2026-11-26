using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Interfaces.Repositories
{
    public interface IMxSAppUserRepository
    {
        AppUser GetAppUser(MxSUser user);

        bool AddAppUser(AppUser appUser);

        List<AppUser> GetAppUser(MxSUserType userType);

        List<AppUser> GetAll3MWDUsers();

        List<AppUser> GetAppUserDetails(bool isActive);

        AppUser GetAppUser(Guid userId);

        bool UpdateUsersStatus(Guid userIds, bool isActive);

        List<AppUser>? GetAllWellsMappedFor3MWDUser(Guid userId);
    }
}
