using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Security;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Enums;

namespace Sperry.MxS.DataProvider.Common.Interfaces
{
    public interface IMxSAuditService
    {
        public ResultObject<AuditLog> LogAuditData(Guid id);

        public ResultObject<AuditLog> LogAuditData(DataModelBase entity, MxSAuditType auditType = MxSAuditType.Normal, string data = "");
    }
}
