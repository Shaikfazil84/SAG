using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Helper;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models.Comms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Repository
{
    public class MxSHealthRepository : IMxSHealthRepository
    {
        private readonly ILogger _logger;
        private MxSDatabaseConnectionInfo _databaseConnectionInfo;
        private MxSArchiveDBConnectionInfo _archiveDBConnectionInfo;

        public MxSHealthRepository(ILoggerFactory loggerFactory, MxSDatabaseConnectionInfo databaseConnectionInfo, MxSArchiveDBConnectionInfo archiveDBConnectionInfo)
        {
            _databaseConnectionInfo = databaseConnectionInfo;
            _archiveDBConnectionInfo = archiveDBConnectionInfo;
            _logger = loggerFactory.CreateLogger<MxSHealthRepository>();
        }

        public bool IsConnected(ref string errorMessage)
        {
            try
            {
                using (MxSDBContext context = new MxSDBContext(_databaseConnectionInfo))
                {
                    return context.Database.CanConnect();
                }
            }
            catch (Exception ex)
            {
                errorMessage = $"{ex.Message}\n{ex.StackTrace}";
                _logger.LogError(ex, MethodNameHelper.GetMethodContextName());
            }
            return false;
        }

        public bool IsConnectedToArchive(ref string errorMessage)
        {
            try
            {
                MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo = new MxSDatabaseConnectionInfo
                {
                    ConnectionString = _archiveDBConnectionInfo.ConnectionString
                };
                using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                {
                    return context.Database.CanConnect();
                }
            }
            catch (Exception ex)
            {
                errorMessage = $"{ex.Message}\n{ex.StackTrace}";
                _logger.LogError(ex, MethodNameHelper.GetMethodContextName());
            }
            return false;
        }
    }
}
