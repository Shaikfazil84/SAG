using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.ObservatoryService.Common.Interface.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Enums;

namespace Sperry.MxS.ObservatoryService.Services
{
    public class Observatoryservice : IMxSServerObservatoryService
    {
        private readonly IMxSObservatoryRepository _observatoryRepository;
        public Observatoryservice(IMxSObservatoryRepository mxSObservatoryRepository)
        {
            _observatoryRepository = mxSObservatoryRepository;
        }
        public ResultObject<ObservatoryStation> SaveObservatoryStation(ObservatoryStation station)
        {
            var result = new ResultObject<ObservatoryStation>();
            try
            {
                if (station != null)
                {
                    var searchResult = GetObservatoryStationByNameWithoutReading(station.Name);
                    if (searchResult.Success)
                    {
                        ObservatoryStation newObsStationsData = searchResult.Data;

                        if (station.LastUpdateTime > newObsStationsData.LastUpdateTime && station.LastUpdateTime <= DateTime.UtcNow)
                        {

                            newObsStationsData.UpdateFrom(station);
                            ResultObject<List<ObservatoryReading>> existingReadingsInDatabase = GetBgsObservatoryReadings(searchResult.Data.Id, station.Data.First().DateTime, station.Data.Last().DateTime);
                            // _repository.PurgeContext();

                            foreach (ObservatoryReading newReading in station.Data)
                            {
                                var readingInDatabase = existingReadingsInDatabase.Data.FirstOrDefault(e => e.DateTime == newReading.DateTime);
                                if (readingInDatabase != null)
                                {
                                    if (readingInDatabase.Declination != newReading.Declination ||
                                       readingInDatabase.Dip != newReading.Dip ||
                                       readingInDatabase.BTotal != newReading.BTotal)
                                    {
                                        var addedReading = newObsStationsData.Data.FirstOrDefault(d => d.DateTime == newReading.DateTime);
                                        if (addedReading != null)
                                        {
                                            newObsStationsData.Data.Remove(addedReading);
                                        }
                                        readingInDatabase.Declination = newReading.Declination;
                                        readingInDatabase.Dip = newReading.Dip;
                                        readingInDatabase.BTotal = newReading.BTotal;
                                        readingInDatabase.BgsWebSiteName = newReading.BgsWebSiteName;
                                        // ToDo - Added and commented by Naveen Kumar
                                        // newObsStationsData.Data.Add(readingInDatabase);

                                       newObsStationsData.ReadingsToUpdate.Add(readingInDatabase);
                                    }
                                }
                            }
                            _observatoryRepository.AddObservatoryStationData(newObsStationsData);
                            result.Data = newObsStationsData;

                            // result.Data.ResetState();
                        }
                    }
                    else
                    {
                        _observatoryRepository.AddObservatoryStationData(station);
                        result.Data = station;

                        // result.Data.ResetState();
                    }
                }
                else
                {
                    result.AddError("Error saving the ObservatoryStation, the ObservatoryStation object was null");
                }
            }

            catch (Exception ex)
            {
                var errorMsg = $"Error saving ObservatoryStation with name {station.Name}";
                result.AddMessageWithException(errorMsg, ex);
                // _log.LogCritical(0, ex, errorMsg);
            }
            return result;
        }
        public ResultObject<ObservatoryStation> GetObservatoryStationByNameWithoutReading(string stationName)
        {
            var result = new ResultObject<ObservatoryStation>();
            try
            {
                var obsStationsData = _observatoryRepository.GetObservatoryStationByNameWithoutReading(stationName);

                if (obsStationsData != null)
                {
                    //obsStationsData.ResetState();
                    result.Data = obsStationsData;
                }
                else
                {
                    var message = $"No Observatory Station were found with name {stationName} ";
                    result.Data = null;
                    result.AddError(message);
                    //_log.LogWarning(0, message);
                }
                return result;
            }
            catch (Exception ex)
            {
                var errorMsg = $"exception getting ObservatoryStation with name {stationName}";
                result.AddMessageWithException(errorMsg, ex);
                //_log.LogCritical(0, ex, errorMsg);
            }
            return result;
        }
        public ResultObject<List<ObservatoryReading>> GetBgsObservatoryReadings(Guid stationId, DateTime startTime, DateTime endTime)
        {
            var result = new ResultObject<List<ObservatoryReading>>();
            try
            {
                var obsReadingData = _observatoryRepository.GetObservatoryReadings(stationId, startTime, endTime);

                if (obsReadingData.Count == 0 && obsReadingData == null)
                {
                    var message = $"No Observatory readings were found with stationId {stationId}, startTime {startTime}, endTime {endTime}";
                    result.AddError(message);
                    //_log.LogWarning(0, message);
                }
                result.Data = obsReadingData;
            }
            catch (Exception ex)
            {
                var errorMsg = $"exception getting Observatory readings with stationId {stationId}, startTime {startTime}, endTime {endTime}";
                result.AddMessageWithException(errorMsg, ex);
                //_log.LogCritical(0, ex, errorMsg);
            }
            return result;
        }
    }
}
