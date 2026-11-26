using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Sag;
using Sperry.MxS.WebApp.Common.Interfaces;

namespace Sperry.MxS.WebApp.Services
{
    public class MxSSagService : IMxSSagService
    {
        private readonly ILogger _logger;
        private readonly IMxSDataProviderCommunicator _dataProviderCommunicator;

        public MxSSagService(ILoggerFactory loggerFactory, IMxSDataProviderCommunicator dataProviderCommunicator)
        {
            _logger = loggerFactory.CreateLogger<MxSSagService>();
            _dataProviderCommunicator = dataProviderCommunicator;
        }

        public ResultObject<SagInputResponse> ProcessSagInputs(string accessToken, SagProcessRequest request)
        {
            return _dataProviderCommunicator.PostToServer<SagInputResponse>(
                DataProviderRouteConstants.SaveSagInputs, request, accessToken);
        }
    }
}
