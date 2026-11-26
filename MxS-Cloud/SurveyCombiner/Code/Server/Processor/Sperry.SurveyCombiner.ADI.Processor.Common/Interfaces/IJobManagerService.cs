using System.Threading.Tasks;
using Sperry.SurveyCombiner.Core.Common.Models;

namespace Sperry.SurveyCombiner.ADI.Processor.Common.Interfaces
{
    public interface IJobManagerService
    {
        Task<SurveyCombinerResult<DatabaseWellsInformation>> DatabaseWells(string databaseServerInfo);
        Task<SurveyCombinerResult<MemoryProcessResponse>> Process(MemoryProcessPayload memoryProcessPayload);
    }
}
