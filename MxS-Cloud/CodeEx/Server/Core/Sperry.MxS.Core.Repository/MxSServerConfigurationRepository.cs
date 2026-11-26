using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Models.Comms;
using Sperry.MxS.Core.Common.Models.Configurations;
using Sperry.MxS.Core.Common.Interfaces.Repositories;

namespace Sperry.MxS.Core.Repository
{
    public class MxSServerConfigurationRepository : IMxSServerConfigurationRepository
    {
        private readonly ILogger _logger;
        private readonly MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo;
        private const int RETRY_COUNT = 3;

        public MxSServerConfigurationRepository(ILoggerFactory loggerFactory, MxSDatabaseConnectionInfo mxSDatabaseConnectionInfo)
        {
            _logger = loggerFactory.CreateLogger<MxSServerConfigurationRepository>();
            _mxSDatabaseConnectionInfo = mxSDatabaseConnectionInfo;
        }

        public Guid AddBackupServer(ApiServerSettings apiServerSettings)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        ApiServerSettings? server = context.ApiServerSettings.FirstOrDefault(server => server.Id.Equals(apiServerSettings.Id));
                        if (server == null)
                        {
                            context.ApiServerSettings.Add(apiServerSettings);
                        }
                        else
                        {
                            context.ApiServerSettings.Update(apiServerSettings);
                        }
                        context.SaveChanges();
                        return apiServerSettings.Id;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical("Error on getting GetBackupServerSettings");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return Guid.Empty;
        }
        public List<ApiServerSettings> GetBackupServers()
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<ApiServerSettings> apiServerSettings = context.ApiServerSettings.ToList();
                        return apiServerSettings;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical("Error on getting GetBackupServerSettings");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public bool DeleteBackupServer(Guid id)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        ApiServerSettings? apiServerSettings = context.ApiServerSettings.FirstOrDefault(a => a.Id == id);

                        if (apiServerSettings != null)
                        {
                            context.ApiServerSettings.Remove(apiServerSettings);
                            int rowsAffected = context.SaveChanges();
                            return rowsAffected > 0;
                        }
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical("Error on DeleteBackupServer");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;
        }
    }
}
