using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Observatory;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Common.Interfaces
{
    public interface IMxSObservatoryService
    {
        ResultObject<DateTime?> GetBgsFirstObservatoryReadingDate(string accessToken, Guid stationId);

        ResultObject<List<ObservatoryStation>> GetObservatoryStations(string accessToken);

        ResultObject<ObservatoryStation> GetBgsObservatoryStationWithoutReadings(string accessToken, Guid stationId);

        ResultObject<List<ObservatoryReading>> GetBgsObservatoryReadings(string accessToken, ObservatoryReadingsRequest observatoryReadingsRequest);

        ResultObject<List<ObservatoryReading>> GetFutureObservatoryReadings(string accessToken, Guid stationId);

        ResultObject DeleteObservatoryReadings(string accessToken,List<Guid> readingIds);

        ResultObject<List<ObservatoryStation>> GetObservatoryStations(string accessToken,bool isActive);

        ResultObject UpdateObservatoryGap(string accessToken,ObservatoryUpdateInformation updateInformation);

        ResultObject<ObservatoryStation> SaveObservatoryStation(string accessToken, ObservatoryStation station);

        ResultObject<ObservatoryStation> GetObservatoryStationByName(string accessToken, string stationName);

        ResultObject<ObservatoryResponse> GetBgsStartAndEndObservatoryReadingDate(string accessToken,Guid stationId);

        ResultObject<ObservatoryDateInfo> GetFirstAndLastValue(string accessToken, Guid stationId);

        ResultObject<ObservatoryDateInfo> GetFirstObservatoryReadingDate(string accessToken, Guid stationId);

        ResultObject<ObservatoryDateInfo> GetCurrentObservatoryStationDate(string accessToken, Guid stationId);

        ResultObject<List<ObservatoryReading>> GetObservatoryReadings(string accessToken, ObservatoryReadingsRequest observatoryReadingsRequest);
    }
}
