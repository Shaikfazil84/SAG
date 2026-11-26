using Sperry.MxS.DataProvider.Common.Interfaces;
using Sperry.MxS.Core.Common.Models.Security;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Enums;

namespace Sperry.MxS.DataProvider.Services
{
    public class MxSAuditService : IMxSAuditService
    {
        private IMxSAuditLogRepository _auditLogRepository;

        public MxSAuditService(IMxSAuditLogRepository auditLogRepository)
        {
            _auditLogRepository = auditLogRepository;
        }

        public ResultObject<AuditLog> LogAuditData(Guid id)
        {
            ResultObject<AuditLog> result = new ResultObject<AuditLog>();
            AuditLog? auditLog = new AuditLog();
            auditLog.AuditType = 0;
            auditLog.EntityId = id;
            auditLog.Data = "test";
            auditLog.EntityType = "Well";
            _auditLogRepository.AddAuditLog(auditLog);
            return result;
        }
        public ResultObject<AuditLog> LogAuditData(DataModelBase entity, MxSAuditType auditType = MxSAuditType.Normal, string data = "")
        {
            ResultObject<AuditLog> result = new ResultObject<AuditLog>();
            AuditLog auditLog = new AuditLog();
            auditLog.AuditType = auditType;
            auditLog.EntityId = entity.Id;
            auditLog.Data = data;
            auditLog.EntityType = entity.GetType().Name;
            auditLog.LastEditedBy = entity.LastEditedBy;
            return result;
        }
    }
}
