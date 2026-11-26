using Sperry.SurveyCombiner.Core.Common.Enums;
using Sperry.SurveyCombiner.Core.Common.Models.Health;

namespace Sperry.SurveyCombiner.WebApp.Services.Models
{
    public class HealthStatus
    {
        public HealthStatusEnum Status { get; set; } = HealthStatusEnum.Pass;
        public List<string> Message { get; set; } = new List<string>();
        public List<HealthState> HealthStates { get; set; } = new List<HealthState>();
    }
}
