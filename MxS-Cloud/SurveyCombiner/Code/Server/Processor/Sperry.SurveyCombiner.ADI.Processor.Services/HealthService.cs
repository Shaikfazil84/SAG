using System.Collections.Generic;
using System.Threading.Tasks;
using Sperry.SurveyCombiner.ADI.Processor.Common.Interfaces;
using Sperry.SurveyCombiner.Core.Common.Interfaces;
using Sperry.SurveyCombiner.Core.Common.Models;
using Sperry.SurveyCombiner.Core.Common.Models.Configuration;
using Sperry.SurveyCombiner.Core.Common.Models.Health;
using Sperry.SurveyCombiner.Core.Common.Services;

namespace Sperry.SurveyCombiner.ADI.Processor.Services
{
    public class HealthService : HealthServiceBase, IHealthService
    {
        public HealthService(IServerCommunicator serverCommunicator, ApplicationConfiguration applicationConfiguration): base(serverCommunicator, applicationConfiguration) 
        {   }

        public async Task<SurveyCombinerResult<List<HealthState>>> GetHealthState()
        {
            return await Task.Run(() =>
            {
                SurveyCombinerResult<List<HealthState>> result = new SurveyCombinerResult<List<HealthState>> { Result = new List<HealthState>() };
                HealthState healthState = GetDefaultHealthState("ADIProcessor");
                result.Result.Add(healthState);
                return result;
            });
        }
    }
}
