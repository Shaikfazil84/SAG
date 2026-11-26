using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Interfaces.Repositories
{
    public interface IMxSObservatoryRepository
    {
        List<ObservatoryReading> GetObservatoryReadingDate(Guid stationId);
        
        List<ObservatoryStation> GetAllObservatoryStations();
        
        List<ObservatoryStation> GetObservatoryStationsWithState();
        
        ObservatoryStation GetObservatoryStationWithoutReadings(Guid stationId);
        
        List<ObservatoryReading> GetObservatoryReadings(Guid stationId, DateTime startTime, DateTime endTime);
        
        List<ObservatoryReading> GetFutureObservatoryReadings(Guid stationId);
        
        ObservatoryReading GetObservatoryReadingToDelete(Guid readingId);
        
        bool Delete(ObservatoryReading objectToDelete);
        
        bool UpdateObservatoryStation(ObservatoryStation station);
        
        ObservatoryStation GetObservatoryStationByNameWithoutReading(string stationName);
        
        bool AddObservatoryStationData(ObservatoryStation observatoryStation);

    }
}
