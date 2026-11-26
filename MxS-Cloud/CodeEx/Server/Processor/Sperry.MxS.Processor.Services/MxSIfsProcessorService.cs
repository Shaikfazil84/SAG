using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Models.Ifs;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Processor.Common.Interfaces;

namespace Sperry.MxS.Processor.Services
{
    /// <summary>
    /// IFS (In-Fill Survey) calculation entry point. Mirrors the validated
    /// IFSIncCalcs / IFSIncAzCalcs console app pipeline. Dispatches to one of
    /// two internal calculators based on whether the CI data carries Azimuth:
    ///
    ///   • <see cref="IIfsIncOnlyProcessor"/> — Depth + Inc only
    ///   • <see cref="IIfsIncAziProcessor"/>  — Depth + Inc + Az
    ///
    /// Both calculators share the mode-agnostic math in
    /// <see cref="Helpers.IfsCalcShared"/>. The public contract
    /// (<see cref="IMxSIfsProcessorService.ProcessIfsCalculation"/>) is unchanged.
    /// </summary>
    public class MxSIfsProcessorService : IMxSIfsProcessorService
    {
        private readonly ILogger<MxSIfsProcessorService> _logger;
        private readonly IIfsIncOnlyProcessor _incOnlyProcessor;
        private readonly IIfsIncAziProcessor _incAziProcessor;

        public MxSIfsProcessorService(
            ILoggerFactory loggerFactory,
            IIfsIncOnlyProcessor incOnlyProcessor,
            IIfsIncAziProcessor incAziProcessor)
        {
            _logger = loggerFactory.CreateLogger<MxSIfsProcessorService>();
            _incOnlyProcessor = incOnlyProcessor;
            _incAziProcessor = incAziProcessor;
        }

        public ResultObject<IfsCalculationResponse> ProcessIfsCalculation(IfsCalculationRequest request)
        {
            var result = new ResultObject<IfsCalculationResponse>();

            try
            {
                if (request.MwdData == null || request.MwdData.Count < 2)
                {
                    result.AddError("At least 2 MWD stations are required");
                    return result;
                }
                if (request.CiData == null || request.CiData.Count == 0)
                {
                    result.AddError("CI data is empty");
                    return result;
                }

                bool useIncAzi = ResolveIncAziMode(request);
                request.UseAngDiffFilter = useIncAzi;

                result.Data = useIncAzi
                    ? _incAziProcessor.Process(request)
                    : _incOnlyProcessor.Process(request);
            }
            catch (Exception ex)
            {
                var errorMsg = "Error processing IFS calculation";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogError(ex, errorMsg);
            }

            return result;
        }

        /// <summary>
        /// Resolves the processing mode from the CI data shape. Matches the console
        /// app's <c>ResolveMode</c>: IncAzi only when EVERY CI row carries an
        /// azimuth; otherwise IncOnly.
        /// </summary>
        private static bool ResolveIncAziMode(IfsCalculationRequest request)
            => request.CiData.Count > 0 && request.CiData.Any(c => c.Az.HasValue);
    }
}
