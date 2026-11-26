using Sperry.SurveyCombiner.Core.Common.Constants;
using Sperry.SurveyCombiner.Core.Common.Enums;
using Sperry.SurveyCombiner.Core.Common.Interfaces;
using Sperry.SurveyCombiner.Core.Common.Models;
using Sperry.SurveyCombiner.WebApp.Services.Interfaces;

namespace Sperry.SurveyCombiner.WebApp.Services
{
    public class JobManagerService : IJobManagerService
    {
        private readonly IServerCommunicator _serverCommunicator;

        public JobManagerService(IServerCommunicator serverCommunicator)
        {
            _serverCommunicator = serverCommunicator;
        }

        public async Task<SurveyCombinerResult<DatabaseWellsInformation>> DatabaseWells(string databaseServerInfo)
        {
            return await Task.Run(() =>
            {
                return _serverCommunicator.GetAsync<SurveyCombinerResult<DatabaseWellsInformation>>(ServerEnum.ADIProcessor, $"{RouteMapConstants.JobManagerControllerRoute}/{RouteMapConstants.DatabaseWellsRoute}", new Dictionary<string, string>() { { "databaseServerInfo", databaseServerInfo } }).Result;
            });
        }

        public async Task<SurveyCombinerResult<MemoryProcessResponse>> Process(MemoryProcessPayload memoryProcessPayload)
        {
            return await Task.Run(() =>
            {
                return _serverCommunicator.PostAsync<SurveyCombinerResult<MemoryProcessResponse>>(ServerEnum.ADIProcessor, $"{RouteMapConstants.JobManagerControllerRoute}/{RouteMapConstants.ProcessRoute}", memoryProcessPayload).Result;
            });
        }
    }
}
