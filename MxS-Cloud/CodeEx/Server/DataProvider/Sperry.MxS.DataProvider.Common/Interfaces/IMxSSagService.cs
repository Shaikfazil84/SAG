using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Sag;

namespace Sperry.MxS.DataProvider.Common.Interfaces
{
    public interface IMxSSagService
    {
        /// <summary>
        /// Resolves the well/run for the request, maps the DTO to entities, and persists the sag
        /// input set (replacing any existing set for the run).
        /// </summary>
        ResultObject<SagInputResponse> SaveSagInputs(SagProcessRequest request);
    }
}
