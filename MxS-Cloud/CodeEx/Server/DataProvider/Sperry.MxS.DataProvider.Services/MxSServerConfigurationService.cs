using Sperry.MxS.DataProvider.Common.Interfaces;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models.Configurations;
using Sperry.MxS.Core.Common.Models.Results;

namespace Sperry.MxS.DataProvider.Services
{
    public class MxSServerConfigurationService : IMxSServerConfigurationService
    {
        private readonly IMxSServerConfigurationRepository _serverConfigurationRepository;

        public MxSServerConfigurationService(IMxSServerConfigurationRepository serverConfigurationRepository)
        {
            _serverConfigurationRepository = serverConfigurationRepository;
        }

        public ResultObject<Guid> AddBackupServer(ApiServerSettings apiServerSettings)
        {
            ResultObject<Guid> result = new ResultObject<Guid>();
            Guid Id = _serverConfigurationRepository.AddBackupServer(apiServerSettings);
            if (Id == apiServerSettings.Id)
            {
                result.Data = apiServerSettings.Id;
                result.Success = true;
            }
            else
            {
                string message = "The user does not exist";
                result.AddError(message);
            }
            return result;
        }

        public ResultObject<List<ApiServerSettings>> GetBackupServers()
        {
            ResultObject<List<ApiServerSettings>> result = new ResultObject<List<ApiServerSettings>>();

            List<ApiServerSettings> apiServerSettings = _serverConfigurationRepository.GetBackupServers();
            if (apiServerSettings != null || apiServerSettings.Any())
            {
                result.Data = apiServerSettings;
                result.Success = true;

            }
            else
            {
                string message = "No servers found";
                result.AddError(message);
            }
            return result;
        }

        public ResultObject DeleteBackupServer(Guid id)
        {
            ResultObject result = new ResultObject();

            bool resultObject = _serverConfigurationRepository.DeleteBackupServer(id);
            if (resultObject == true)
            {
                result.Success = true;
            }
            else
            {
                string message = $"Id does not exist";
                result.AddMessage(message);
            }
            return result;
        }
    }
}
