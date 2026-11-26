using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Observatory;
using Sperry.MxS.Core.Common.Models.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.DataProvider.Common.Interfaces
{
    public interface IMxSObservatoryService
    {
        ResultObject<DateTime?> GetBgsFirstObservatoryReadingDate(Guid stationId);
        
        ResultObject<List<ObservatoryStation>> GetObservatoryStations();
        
        ResultObject<ObservatoryStation> GetBgsObservatoryStationWithoutReadings(Guid stationId);
        
        ResultObject<List<ObservatoryReading>> GetBgsObservatoryReadings(Guid stationId, DateTime startTime, DateTime endTime);
        
        ResultObject<List<ObservatoryReading>> GetFutureObservatoryReadings(Guid stationId);
        
        ResultObject DeleteObservatoryReadings(List<Guid> readingIds);
        
        ResultObject<List<ObservatoryStation>> GetObservatoryStationsWithState(bool isActive);

        ResultObject UpdateObservatoryGap(ObservatoryUpdateInformation updateInformation);

        ResultObject<ObservatoryResponse> GetBgsStartAndEndObservatoryReadingDate(Guid stationId);
    }
}
