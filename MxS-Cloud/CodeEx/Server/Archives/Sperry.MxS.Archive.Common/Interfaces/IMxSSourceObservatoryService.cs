using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models;

namespace Sperry.MxS.Archive.Common.Interfaces
{
    public interface IMxSSourceObservatoryService
    {
        ResultObject<List<ObservatoryReading>> GetSourceObservatoryReadings(DateTime cutoffDate);
        ResultObject DeleteArchivedSourceObsReadings(List<ObservatoryReading> observatoryReadings);
        ResultObject<List<ObservatoryStation>> GetSourceObservatoryStations();
        ResultObject ForceDeleteArchivedObservatoryReadings(DateTime cutoffDate);
        int GetObservatoryReadingCountForArchiving(DateTime cutoffDate);
    }
}
