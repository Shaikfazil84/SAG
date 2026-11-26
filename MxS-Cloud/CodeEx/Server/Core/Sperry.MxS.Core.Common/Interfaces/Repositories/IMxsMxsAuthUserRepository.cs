using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Security;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Enums;

namespace Sperry.MxS.Core.Common.Interfaces.Repositories
{
    public interface IMxsMxSAuthUserRepository
    {
        List<MxSAuthUser> GetAllMxSAuthUsers();

        bool AddMxSAuthUser(MxSAuthUser mxsAuthUser);

        bool RemoveMxSAuthUser(MxSAuthUser mxsAuthUser, ref bool isAuthUser);

        bool UpdateMxSAuthUser(MxSAuthUser mxsAuthUser);

        List<MxSAuthUser> GetMxSAuthUser(string emailid);

        List<MxSAuthUser> GetMxSAuthUsersByRole(MxSAuthRole role);
    }
}