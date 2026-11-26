using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Interfaces.Repositories
{
    public interface IMxSAuditLogRepository
    {
        void AddAuditLog(AuditLog auditLog);
    }

}
