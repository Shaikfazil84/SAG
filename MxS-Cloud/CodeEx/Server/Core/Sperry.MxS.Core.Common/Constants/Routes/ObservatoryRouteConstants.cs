using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Constants.Routes
{
    public static class ObservatoryRouteConstants
    {
        public const string BaseRoute = RouteMapConstants.BaseRoute;
        public const string GetBgsFirstObservatoryReadingDate = "observatorystation/{stationId}";
        public const string GetObservatoryStations = "observatorystations";
        public const string GetBgsObservatoryStationWithoutReadings = "observatorystations/station/{stationId}";
        public const string GetBgsObservatoryReadings = "observatorystations";
        public const string GetFutureObservatoryReadings = "futureobeservatoryreadings/{stationId}";
        public const string DeleteObservatoryReadings = "deleteobeservatoryreadings";
        public const string GetBgsStartAndEndObservatoryReadingDate = "GetBgsStartAndEndObservatoryReadingDate/{stationId}";
        public const string GetFirstObservatoryReadingDate = "observatorystation/GetFirstObservatoryReadingDate/{stationId}";
        public const string GetFirstAndLastValue = "observatorystation/GetFirstAndLastValue/{stationId}";
        public const string GetCurrentObservatoryStationDate = "observatorystation/GetCurrentObservatoryStationDate/{stationId}";
        public const string GetObservatoryReadings = "observatorystations/GetObservatoryReadings";
    }
}
