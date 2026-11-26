using Sperry.MxS.Core.Common.Models.Ifs;

namespace Sperry.MxS.Processor.Common.Interfaces
{
    /// <summary>
    /// IFS calculator for Depth + Inclination + Azimuth CI data.
    /// Mirrors the NoPwd_IFSIncAzCalcs workbook (FiltInc + TieToMWD variants).
    /// </summary>
    public interface IIfsIncAziProcessor
    {
        IfsCalculationResponse Process(IfsCalculationRequest request);
    }
}
