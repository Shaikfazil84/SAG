using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Sag;

namespace Sperry.MxS.WebApp.Common.Interfaces
{
    public interface IMxSSagService
    {
        /// <summary>
        /// Forwards the sag correction input set to DataProvider for persistence.
        /// </summary>
        ResultObject<SagInputResponse> ProcessSagInputs(string accessToken, SagProcessRequest request);
    }
}
