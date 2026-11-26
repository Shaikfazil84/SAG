using System.Threading.Tasks;
using Newtonsoft.Json;
using Sperry.SurveyCombiner.ADI.Processor.Common.Interfaces;
using Sperry.SurveyCombiner.Core.Common.Models;

namespace Sperry.SurveyCombiner.ADI.Processor.Services
{
    public class JobManagerService : IJobManagerService
    {
        private readonly IAdiDataProvider _adiDataProvider;

        public JobManagerService(IAdiDataProvider adiDataProvider)
        {
            _adiDataProvider = adiDataProvider;
        }

        public async Task<SurveyCombinerResult<DatabaseWellsInformation>> DatabaseWells(string databaseServerInfo)
        {
            return await Task.Run(() =>
            {
                DatabaseServerInfo serverInfo = JsonConvert.DeserializeObject<DatabaseServerInfo>(databaseServerInfo);
                DatabaseWellsInformation wells = _adiDataProvider.GetDatabaseWellList(serverInfo);
                return new SurveyCombinerResult<DatabaseWellsInformation>()
                {
                    Result = wells
                };
            });
        }

        public async Task<SurveyCombinerResult<MemoryProcessResponse>> Process(MemoryProcessPayload memoryProcessPayload)
        {
            return await Task.Run(() =>
            {
                MemoryProcessResponse inputs = _adiDataProvider.GetMemoryProcessInputs(memoryProcessPayload);
                return new SurveyCombinerResult<MemoryProcessResponse>()
                {
                    Result = inputs
                };
            });
        }
    }
}
