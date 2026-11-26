using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Sag;

namespace Sperry.MxS.Core.Common.Interfaces.Repositories
{
    public interface IMxSSagRepository
    {
        /// <summary>
        /// Saves the sag input set for a run. Any existing input set for the run is replaced
        /// (delete + insert) inside a transaction so each run keeps a single active set.
        /// </summary>
        ResultObject<SagInput> SaveSagInputs(SagInput input);

        ResultObject<Well> GetWellByInsiteId(string insiteWellId);
        ResultObject<Well> GetWellById(Guid wellId);
        ResultObject<Run> GetRunByWellAndNumber(Guid wellId, string runNumber);
        ResultObject<Run> GetRunByWellNumberAndSerial(Guid wellId, string runNumber, string serialNumber);
    }
}
