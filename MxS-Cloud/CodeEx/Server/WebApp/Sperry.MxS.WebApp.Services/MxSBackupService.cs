using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Models.Configurations;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.WebApp.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Services
{
    public class MxSBackupService : IMxSBackupService
    {
        private readonly IMxSDataProviderCommunicator _dataProviderCommunicator;

        public MxSBackupService(IMxSDataProviderCommunicator dataProviderCommunicator)
        {
            _dataProviderCommunicator = dataProviderCommunicator;
        }

        public ResultObject<Guid> AddBackupServer(string accessToken, ApiServerSettings apiServerSettings)
        {
            return _dataProviderCommunicator.PostToServer<Guid>($"{DataProviderRouteConstants.AddBackupServer}", apiServerSettings, accessToken);
        }

        public ResultObject DeleteBackupServer(string accessToken, Guid id)
        {
            ResultObject<bool> resultData = _dataProviderCommunicator.PostToServer<bool>($"{DataProviderRouteConstants.DeleteBackupServer}", id, accessToken);
            return new ResultObject
            {
                Message = resultData.Message,
                Success = resultData.Success,
            };
        }

        public ResultObject<List<ApiServerSettings>> GetBackupServers(string accessToken)
        {
            return _dataProviderCommunicator.GetServerResponse<List<ApiServerSettings>>($"{DataProviderRouteConstants.GetBackupServers}", accessToken);
        }
    }
}
