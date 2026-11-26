using Sperry.MxS.Core.Common.Models.Ifs;
using Sperry.MxS.Core.Common.Models.Results;

namespace Sperry.MxS.Processor.Common.Interfaces
{
    public interface IMxSIfsProcessorService
    {
        ResultObject<IfsCalculationResponse> ProcessIfsCalculation(IfsCalculationRequest request);
    }
}
