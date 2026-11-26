using System.Collections.Generic;
using System.Threading.Tasks;
using Sperry.SurveyCombiner.Core.Common.Models;
using Sperry.SurveyCombiner.Core.Common.Models.Health;

namespace Sperry.SurveyCombiner.ADI.Processor.Common.Interfaces
{
    public interface IHealthService
    {
        Task<SurveyCombinerResult<List<HealthState>>> GetHealthState();
    }
}
