using Sperry.SurveyCombiner.Core.Common.Models;

namespace Sperry.SurveyCombiner.WebApp.Services.Interfaces
{
    public interface IJobManagerService
    {
        Task<SurveyCombinerResult<DatabaseWellsInformation>> DatabaseWells(string databaseServerInfo);
        Task<SurveyCombinerResult<MemoryProcessResponse>> Process(MemoryProcessPayload memoryProcessPayload);
    }
}
