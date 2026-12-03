using System.Collections.Generic;
using SagCorrection.Algorithm.Models;
using Spery.MxS.SagCorrection.Server.Models;

namespace Spery.MxS.SagCorrection.Server.Validation
{
    /// <summary>Request-level validation performed before the calculation runs.</summary>
    public static class SagCorrectionRequestValidator
    {
        public static IList<string> Validate(SagCorrectionRequestDto request)
        {
            var errors = new List<string>();

            if (request == null)
            {
                errors.Add("Request body is required.");
                return errors;
            }

            if (request.Stations == null || request.Stations.Count == 0)
                errors.Add("At least one survey station is required.");

            if (request.Components == null || request.Components.Count == 0)
                errors.Add("At least one BHA component is required.");

            if (!System.Enum.IsDefined(typeof(SagToolType), request.ToolType))
                errors.Add($"ToolType '{request.ToolType}' is not a valid tool type.");

            if (request.Stations != null)
            {
                double previous = double.NegativeInfinity;
                for (int i = 0; i < request.Stations.Count; i++)
                {
                    double depth = request.Stations[i].Depth;
                    if (depth < previous)
                    {
                        errors.Add($"Survey stations must be ordered by increasing depth; station {i} (depth {depth}) is shallower than the previous one.");
                        break;
                    }
                    previous = depth;
                }
            }

            if (request.ToolType == SagToolType.REGULUS && request.RegulusActuatorPos <= 0)
                errors.Add("RegulusActuatorPos must be greater than zero for Regulus (RSS) tools.");

            return errors;
        }
    }
}
