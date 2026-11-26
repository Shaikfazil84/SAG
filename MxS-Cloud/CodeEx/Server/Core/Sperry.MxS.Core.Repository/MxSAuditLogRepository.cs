using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Sperry.MxS.Core.Common.Models.Security;
using Sperry.MxS.Core.Common.Models.Comms;
using Sperry.MxS.Core.Common.Interfaces.Repositories;

namespace Sperry.MxS.Core.Repository
{
    public class MxSAuditLogRepository : IMxSAuditLogRepository
    {
        private readonly ILogger _logger;
        private readonly MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo;
        private const int RETRY_COUNT = 3;
        public MxSAuditLogRepository(ILoggerFactory loggerFactory, MxSDatabaseConnectionInfo mxSDatabaseConnectionInfo)
        {
            _logger = loggerFactory.CreateLogger<MxSAuditLogRepository>();
            _mxSDatabaseConnectionInfo = mxSDatabaseConnectionInfo;
        }
        public void AddAuditLog(AuditLog auditLog)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        EntityEntry<AuditLog> summary = context.Add(auditLog);
                        context.SaveChanges();
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting AddAuditLog"); ;
                }
            }
            if (exception != null)
            {
                throw exception;
            }
        }
    }
}
