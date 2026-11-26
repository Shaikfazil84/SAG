using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Observatory;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Results;
using Sperry.MxS.WebApp.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Services
{
    public class MxSObservatoryService : IMxSObservatoryService
    {
        private readonly IMxSDataProviderCommunicator _dataProviderCommunicator;

        public MxSObservatoryService(IMxSDataProviderCommunicator dataProviderServiceBase)
        {
            _dataProviderCommunicator = dataProviderServiceBase;
        }

        public ResultObject<DateTime?> GetBgsFirstObservatoryReadingDate(string accessToken, Guid stationId)
        {
            return _dataProviderCommunicator.PostToServer<DateTime?>($"{DataProviderRouteConstants.GetObservatoryReadingDate}", stationId, accessToken);
        }

        public ResultObject<List<ObservatoryStation>> GetObservatoryStations(string accessToken)
        {
            return _dataProviderCommunicator.GetServerResponse<List<ObservatoryStation>>($"{DataProviderRouteConstants.GetObservatoryStations}", accessToken);
        }

        public ResultObject DeleteObservatoryReadings(string accessToken, List<Guid> futureReadingIds)
        {
            return _dataProviderCommunicator.PostToServer<bool>($"{DataProviderRouteConstants.DeleteObservatoryReadings}", futureReadingIds, accessToken);
        }

        public ResultObject<List<ObservatoryReading>> GetBgsObservatoryReadings(string accessToken, ObservatoryReadingsRequest observatoryReadingsRequest)
        {
            return _dataProviderCommunicator.PostToServer<List<ObservatoryReading>>($"{DataProviderRouteConstants.GetBgsObservatoryReadings}", observatoryReadingsRequest, accessToken);
        }

        public ResultObject<List<ObservatoryReading>> GetFutureObservatoryReadings(string accessToken, Guid stationId)
        {
            return _dataProviderCommunicator.PostToServer<List<ObservatoryReading>>($"{DataProviderRouteConstants.GetFutureObservatoryReadings}", stationId, accessToken);
        }

        public ResultObject<List<ObservatoryStation>> GetObservatoryStations(string accessToken, bool isActive)
        {
            return _dataProviderCommunicator.PostToServer<List<ObservatoryStation>>($"{DataProviderRouteConstants.GetObservatoryStationsWithState}", isActive, accessToken);
        }

        public ResultObject UpdateObservatoryGap(string accessToken, ObservatoryUpdateInformation updateInformation)
        {
            ResultObject<bool> result = _dataProviderCommunicator.PostToServer<bool>($"{DataProviderRouteConstants.UpdateObservatoryGap}", updateInformation, accessToken);
            return new ResultObject
            {
                Message = result.Message,
                Success = result.Success
            };
        }

        public ResultObject<ObservatoryStation> GetBgsObservatoryStationWithoutReadings(string accessToken, Guid stationId)
        {
            return _dataProviderCommunicator.PostToServer<ObservatoryStation>($"{DataProviderRouteConstants.GetBgsObservatoryStationWithoutReadings}", stationId, accessToken);
        }

        public ResultObject<ObservatoryStation> SaveObservatoryStation(string accessToken, ObservatoryStation station)
        {
            return _dataProviderCommunicator.PostToServer<ObservatoryStation>($"{DataProviderRouteConstants.GetBgsObservatoryStationWithoutReadings}", station, accessToken);
        }

        public ResultObject<ObservatoryStation> GetObservatoryStationByName(string accessToken, string stationName)
        {
            return _dataProviderCommunicator.PostToServer<ObservatoryStation>($"{DataProviderRouteConstants.GetBgsObservatoryStationWithoutReadings}", stationName, accessToken);
        }

        public ResultObject<ObservatoryResponse> GetBgsStartAndEndObservatoryReadingDate(string accessToken, Guid stationId)
        {
            return _dataProviderCommunicator.PostToServer<ObservatoryResponse>($"{DataProviderRouteConstants.GetBgsStartAndEndObservatoryReadingDate}", stationId, accessToken);
        }

        public ResultObject<ObservatoryDateInfo> GetFirstAndLastValue(string accessToken, Guid stationId) 
        {
            var obsInfo = new ResultObject<ObservatoryDateInfo> { Data = new ObservatoryDateInfo() };
           
            var currentObservatoryStation = GetBgsObservatoryStationWithoutReadings(accessToken, stationId);
            if (currentObservatoryStation != null)
            {
                obsInfo.Data.EndDate = obsInfo.Data.EndTime = currentObservatoryStation.Data.LastUpdateTime.ToLocalTime();
            }

            obsInfo.Data.StartDate = obsInfo.Data.EndDate.AddDays(-1).ToLocalTime();
            obsInfo.Data.StartTime = obsInfo.Data.EndTime.AddDays(-1);

            return obsInfo;
        }

        public ResultObject<ObservatoryDateInfo> GetFirstObservatoryReadingDate(string accessToken, Guid stationId)
        {
            var obsInfo = new ResultObject<ObservatoryDateInfo> { Data = new ObservatoryDateInfo() };
            var firstReadingResult = GetBgsFirstObservatoryReadingDate(accessToken, stationId);
            if (firstReadingResult != null && firstReadingResult.Data.HasValue)
            {
                obsInfo.Data.StartDate = obsInfo.Data.StartTime = firstReadingResult.Data.Value.ToLocalTime();
            }
            return obsInfo;
        }

        public ResultObject<ObservatoryDateInfo> GetCurrentObservatoryStationDate(string accessToken, Guid stationId)
        {
            var obsInfo = new ResultObject<ObservatoryDateInfo> { Data = new ObservatoryDateInfo() };
            var currentObservatoryStation = GetBgsObservatoryStationWithoutReadings(accessToken, stationId);
            if (currentObservatoryStation != null)
            {
                obsInfo.Data.EndDate = obsInfo.Data.EndTime = currentObservatoryStation.Data.LastUpdateTime.ToLocalTime();
            }

            return obsInfo;
        }

        public ResultObject<List<ObservatoryReading>> GetObservatoryReadings(string accessToken, ObservatoryReadingsRequest observatoryReadingsRequest)
        {
            var result = _dataProviderCommunicator.PostToServer<List<ObservatoryReading>>($"{DataProviderRouteConstants.GetBgsObservatoryReadings}", observatoryReadingsRequest, accessToken);

            if(result != null && result.Success) 
            {
                result.Data = result.Data.OrderBy(i => i.DateTime).ToList();
                //result.Data.ForEach(observatoryReading =>
                //{
                //    observatoryReading.DateTime.ToLocalTime();
                //});
                if(observatoryReadingsRequest.IsProcessorCall != true)
                {
                    foreach (var item in result.Data)
                    {
                        item.DateTime = item.DateTime.ToLocalTime();
                    }
                }
            }
            return result;
        }

    }
}
