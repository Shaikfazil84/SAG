using Sperry.Survey.QC.Common.Models;

namespace Sperry.Survey.QC.Witsml.DataProvider.Interfaces
{
    public interface IProcessPayloadStateManager
    {
        bool AddPayload(ProcessRequestPayload processRequestPayload);
        void ClearAll();
        bool ClearPayload(string wellboreId);
    }
}