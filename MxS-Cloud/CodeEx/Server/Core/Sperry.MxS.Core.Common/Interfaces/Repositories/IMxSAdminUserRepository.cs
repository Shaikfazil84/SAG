using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Security;
using Sperry.MxS.Core.Common.Models.Results;

namespace Sperry.MxS.Core.Common.Interfaces.Repositories
{
    public interface IMxSAdminUserRepository
    {
        List<AdminUser> GetAllAdminUsers();

        bool AddAdminUser(AdminUser adminUser);

        bool RemoveAdminUser(AdminUser adminUser, ref bool isAdmin);

        List<AdminUser> GetAdminUser(string emailid);

        DataTable ExecuteSQLQuery(string sqlQuery, string databaseSource, ref ResultObject<DataTable> result);
    }

}
