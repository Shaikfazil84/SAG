using Sperry.SurveyCombiner.Core.Common.Enums;
using Sperry.SurveyCombiner.Core.Common.Interfaces;
using Sperry.SurveyCombiner.Core.Common.Models;
using Sperry.SurveyCombiner.Core.Common.Models.Configuration;
using Sperry.SurveyCombiner.Core.Common.Services;
using Sperry.SurveyCombiner.WebApp.Services.Interfaces;
using Sperry.SurveyCombiner.WebApp.Services.Models;

namespace Sperry.SurveyCombiner.WebApp.Services
{
    public class HealthService : HealthServiceBase, IHealthServiceStatus
    {
        private readonly IServerCommunicator _serverCommunicator;
        private readonly ApplicationConfiguration _applicationConfiguration;

        public HealthService(IServerCommunicator serverCommunicator, ApplicationConfiguration applicationConfiguration) : base(serverCommunicator, applicationConfiguration)
        {  }   

        public async Task<SurveyCombinerResult<HealthStatus>> GetHealthStatus()
        {
            return await Task.Run(() =>
            {
                SurveyCombinerResult<HealthStatus> result = new SurveyCombinerResult<HealthStatus>()
                {
                    Result = new HealthStatus()
                };

                result.Result.Message.Add($"Successfully connected to WebApp. Version: {GetServerVersion()}");
                var serverHealthTask = new[] { GetServerHealth(ServerEnum.ADIProcessor) };
                var serverHealthResults = Task.WhenAll(serverHealthTask).Result.ToList();
                serverHealthResults.ForEach(res =>
                {
                    result.Result.HealthStates.AddRange(res);
                });

                return result;
            });
        }
    }
}
