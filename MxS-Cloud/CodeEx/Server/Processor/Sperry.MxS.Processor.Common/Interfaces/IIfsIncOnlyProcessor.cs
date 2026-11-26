using Sperry.MxS.Core.Common.Models.Ifs;

namespace Sperry.MxS.Processor.Common.Interfaces
{
    /// <summary>
    /// IFS calculator for Depth + Inclination CI data.
    /// Mirrors the NoPwd_IFSIncCalcs workbook (FiltInc + TieToMWD2 variants).
    /// </summary>
    public interface IIfsIncOnlyProcessor
    {
        IfsCalculationResponse Process(IfsCalculationRequest request);
    }
}
