using Sperry.SurveyCombiner.Core.Common.Models;
using Sperry.SurveyCombiner.WebApp.Services.Models;

namespace Sperry.SurveyCombiner.WebApp.Services.Interfaces
{
    public interface IHealthServiceStatus
    {
        Task<SurveyCombinerResult<HealthStatus>> GetHealthStatus();
    }
}
