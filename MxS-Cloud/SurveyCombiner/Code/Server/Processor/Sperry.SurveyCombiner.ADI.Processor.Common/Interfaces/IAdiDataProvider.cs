using Sperry.SurveyCombiner.Core.Common.Models;

namespace Sperry.SurveyCombiner.ADI.Processor.Common.Interfaces
{
    public interface IAdiDataProvider
    {
        DatabaseWellsInformation GetDatabaseWellList(DatabaseServerInfo databaseServerInfo);

        MemoryProcessResponse GetMemoryProcessInputs(MemoryProcessPayload processPayload);
    }
}
