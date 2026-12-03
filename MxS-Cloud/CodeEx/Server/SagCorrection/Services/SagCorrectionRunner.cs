using System.Threading;
using SagCorrection.Algorithm;
using SagCorrection.Algorithm.Models;

namespace Spery.MxS.SagCorrection.Server.Services
{
    /// <summary>
    /// Singleton runner around <see cref="SagCorrectionService"/>.
    /// <para>
    /// Mechanical tools (Motor / Rotary / Geo-Pilot / V-Pilot / EZ-Pilot) are self-contained and
    /// run concurrently. The Regulus path drives the in-process MATLAB force solver, which wraps a
    /// non-thread-safe static MATLAB model (<c>DDECalcService.Instance</c>); those runs are
    /// serialized with a semaphore so concurrent HTTP requests cannot corrupt the native engine.
    /// </para>
    /// </summary>
    public sealed class SagCorrectionRunner : ISagCorrectionRunner
    {
        private static readonly SemaphoreSlim MatlabGate = new SemaphoreSlim(1, 1);
        private readonly SagCorrectionService _service = new SagCorrectionService();

        public SagCorrectionResult Run(SagCorrectionRequest request)
        {
            if (request != null && request.ToolType == SagToolType.REGULUS)
            {
                MatlabGate.Wait();
                try
                {
                    return _service.Correct(request);
                }
                finally
                {
                    MatlabGate.Release();
                }
            }

            return _service.Correct(request);
        }
    }
}
