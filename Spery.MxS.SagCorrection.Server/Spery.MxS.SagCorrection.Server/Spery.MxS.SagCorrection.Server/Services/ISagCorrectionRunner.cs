using SagCorrection.Algorithm.Models;

namespace Spery.MxS.SagCorrection.Server.Services
{
    /// <summary>Runs a sag-correction calculation, isolating callers from thread-safety concerns.</summary>
    public interface ISagCorrectionRunner
    {
        /// <summary>Runs the calculation. Regulus/MATLAB runs are serialized internally.</summary>
        SagCorrectionResult Run(SagCorrectionRequest request);
    }
}
