using Sperry.MxS.DataProvider.Common.Interfaces;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.Core.Common.Utilities;
using Sperry.MxS.Core.Infrastructure.BGSWebsiteUtilities;
using Sperry.MxS.Core.Common.Models.Observatory;

namespace Sperry.MxS.DataProvider.Services
{
    public class MxSObservatoryService : IMxSObservatoryService
    {
        private readonly IMxSObservatoryRepository _observatoryRepository;
        private readonly IMxSBgsWebsiteRepository _BgsWebsiteRepository;
        private readonly IMxSBgsWebsiteService _bgsWebsiteService;
        private readonly ProxyInfo _proxyInfo;
        private const double DoubleTolerance = 0.000001;
        public MxSObservatoryService(IMxSObservatoryRepository observatoryRepository, IMxSBgsWebsiteRepository BgsWebsiteRepository, IMxSBgsWebsiteService bgsWebsiteService, ProxyInfo proxyInfo)
        {
            _observatoryRepository = observatoryRepository;
            _BgsWebsiteRepository = BgsWebsiteRepository;
            _bgsWebsiteService = bgsWebsiteService;
            _proxyInfo = proxyInfo;
            _proxyInfo = proxyInfo;
        }
        public ResultObject<DateTime?> GetBgsFirstObservatoryReadingDate(Guid stationId)
        {
            ResultObject<DateTime?> result = new ResultObject<DateTime?>();
            List<ObservatoryReading> obsStationsData = _observatoryRepository.GetObservatoryReadingDate(stationId);
            if (obsStationsData != null && obsStationsData.Count() > 0)
            {
                result.Data = obsStationsData.Min(item => item.DateTime);
            }
            else
            {
                string message = $"No Observatory Station were found with stationId {stationId} ";
                result.AddError(message);
            }
            return result;
        }
        public ResultObject<List<ObservatoryStation>> GetObservatoryStations()
        {
            ResultObject<List<ObservatoryStation>> result = new ResultObject<List<ObservatoryStation>>();
            result.Data = _observatoryRepository.GetAllObservatoryStations();
            if (result.Data.Count != 0)
            {
                return result;
            }
            else
            {
                string message = $"ObservatoryStations was not found";
                result.AddError(message);
            }
            return result;
        }
        public ResultObject<ObservatoryStation> GetBgsObservatoryStationWithoutReadings(Guid stationId)
        {
            ResultObject<ObservatoryStation> result = new ResultObject<ObservatoryStation>();
            result.Data = _observatoryRepository.GetObservatoryStationWithoutReadings(stationId);

            if (result.Data != null)
            {
                return result;
            }
            else
            {
                string message = $"No Observatory Station were found with Id {stationId} ";
                result.AddError(message);
            }

            return result;
        }
        public ResultObject<List<ObservatoryReading>> GetBgsObservatoryReadings(Guid stationId, DateTime startTime, DateTime endTime)
        {
            ResultObject<List<ObservatoryReading>> result = new ResultObject<List<ObservatoryReading>>();

            result.Data = _observatoryRepository.GetObservatoryReadings(stationId, startTime, endTime);

            if (result.Data.Count != 0)
            {
                return result;
            }
            else
            {
                string message = $"No Observatory readings were found with stationId {stationId}, startTime {startTime}, endTime {endTime}";
                result.AddError(message);
            }

            return result;
        }
        public ResultObject<List<ObservatoryReading>> GetFutureObservatoryReadings(Guid stationId)
        {
            ResultObject<List<ObservatoryReading>> result = new ResultObject<List<ObservatoryReading>>();

            result.Data = _observatoryRepository.GetFutureObservatoryReadings(stationId);

            if (result.Data != null && result.Data.Count() > 0)
            {
                result.Data = result.Data.ToList().FindAll(n => n.DateTime > DateTime.UtcNow).ToList();
            }
            else
            {
                string message = $"No Observatory Readings were found with stationId {stationId} ";
                result.Data = null;
                result.AddError(message);

            }
            return result;
        }
        public ResultObject<List<ObservatoryStation>> GetObservatoryStationsWithState(bool isActive)
        {
            ResultObject<List<ObservatoryStation>> result = new ResultObject<List<ObservatoryStation>>();
            List<ObservatoryStation> stations;
            if (isActive)
            {
                DateTime time = DateTime.UtcNow.AddDays(-1);
                stations = _observatoryRepository.GetAllObservatoryStations().Where(item => item.LastUpdateTime >= time).ToList();
            }
            else
            {
                stations = _observatoryRepository.GetAllObservatoryStations().ToList();
            }
            stations = stations.OrderBy(item => item.Description).ToList();
            result.Data = stations;

            return result;
        }
        public ResultObject DeleteObservatoryReadings(List<Guid> futureReadingIds)
        {
            ResultObject result = new ResultObject();

            Guid currentObsStationId = Guid.Empty;
            foreach (Guid readingId in futureReadingIds)
            {
                ObservatoryReading reading = _observatoryRepository.GetObservatoryReadingToDelete(readingId);
                if (reading != null)
                {
                    _observatoryRepository.Delete(reading);
                    currentObsStationId = reading.ObservatoryStationId;
                }
            }

            result.AddMessage(string.Format("Total of {0} Observatory reading(s) found with future date are deleted Successfully", futureReadingIds.Count));

            // To Reset the LastUpdateTime of observatory station
            List<ObservatoryReading> obsStationData = _observatoryRepository.GetFutureObservatoryReadings(currentObsStationId);

            if (obsStationData != null && obsStationData.Count() > 0)
            {
                ResultObject<ObservatoryStation> station = GetBgsObservatoryStationWithoutReadings(currentObsStationId);
                if (station.Success)
                {
                    station.Data.LastUpdateTime = obsStationData.ToList().Max(item => item.DateTime);
                    _observatoryRepository.UpdateObservatoryStation(station.Data);

                }
            }
            else
            {
                string message = $"No Observatory Readings were found with stationId {currentObsStationId} ";
                result.AddError(message);

            }

            return result;
        }



        public ResultObject<List<ObservatoryStation>> GetObservatoryStations(bool isActive)
        {
            ResultObject<List<ObservatoryStation>> result = new ResultObject<List<ObservatoryStation>>();

            List<ObservatoryStation> stations;
            if (isActive)
            {
                DateTime time = DateTime.UtcNow.AddDays(-1);
                stations = _observatoryRepository.GetAllObservatoryStations().Where(item => item.LastUpdateTime >= time).ToList();
            }
            else
            {
                stations = _observatoryRepository.GetAllObservatoryStations().ToList();
            }
            stations = stations.OrderBy(item => item.Description).ToList();
            result.Data = stations;

            return result;
        }

        public ResultObject UpdateObservatoryGap(ObservatoryUpdateInformation updateInformation)
        {
            ResultObject result = new ResultObject();

            string errorMessage = "";
            if (!CheckObservatoryUpdateInformationParameters(updateInformation, ref errorMessage))
            {
                result.AddError(errorMessage);
                return result;
            }
            ResultObject<BGSWebsiteInfo> website = GetBgsWebsite(updateInformation.BgsWebsiteId);
            if (!website.Success)
            {
                result.AddError(website.Message);
                return result;
            }
            DateTime started = updateInformation.StartDate.Value;
            DateTime ended = updateInformation.EndDate.Value;
            while (started < ended)
            {
                DateTime endDay = started.Date.AddDays(1);
                if (endDay >= ended) endDay = ended.AddSeconds(1);
                UpdateGapForOneStation(updateInformation.ObservatoryId, website.Data, started, endDay, ref result);
                started = endDay;
            }
            return result;
        }

        public ResultObject<ObservatoryResponse> GetBgsStartAndEndObservatoryReadingDate(Guid stationId)
        {
            ResultObject<ObservatoryResponse> result = new ResultObject<ObservatoryResponse>();

            ObservatoryResponse observatoryResponse = new ObservatoryResponse();

            List<ObservatoryReading> obsStationsData = _observatoryRepository.GetObservatoryReadingDate(stationId);
            if (obsStationsData != null && obsStationsData.Count() > 0)
            {
                observatoryResponse.StartTime = obsStationsData.Min(item => item.DateTime).ToLocalTime();
            }

            ObservatoryStation obsStation = _observatoryRepository.GetObservatoryStationWithoutReadings(stationId);
            if (obsStation != null)
            {
                observatoryResponse.EndTime = obsStation.LastUpdateTime.ToLocalTime();
            }

            result.Data = observatoryResponse;
            return result;
        }


        private bool CheckObservatoryUpdateInformationParameters(ObservatoryUpdateInformation updateInformation, ref string errorMessage)
        {
            if (updateInformation.ObservatoryId == Guid.Empty)
            {
                errorMessage = "The observatory Id is empty";
                return false;
            }
            if (updateInformation.StartDate > updateInformation.EndDate)
            {
                errorMessage = "end date must be greater than start date.";
                return false;
            }
            return true;
        }

        private ResultObject<BGSWebsiteInfo> GetBgsWebsite(Guid bgsWebsiteId)
        {
            ResultObject<BGSWebsiteInfo> result = new ResultObject<BGSWebsiteInfo>();
            ResultObject<List<BGSWebsiteInfo>> list = _bgsWebsiteService.GetAll();
            if (!list.Success)
            {
                result.AddError(list.Message);
                return result;
            }
            BGSWebsiteInfo bgsWebsite = list.Data.FirstOrDefault(item => item.Id == bgsWebsiteId);
            if (bgsWebsite == null)
            {
                result.AddError($"No {MxSObservatoryConstant.ActiveWebsiteStatus} website.");
                return result;
            }
            result.Data = bgsWebsite;
            return result;
        }

        private void UpdateGapForOneStation(Guid observatoryId, BGSWebsiteInfo websiteInfo, DateTime started, DateTime endDay, ref ResultObject result)
        {
            ResultObject<ObservatoryStation> station = GetBgsObservatoryStationWithoutReadings(observatoryId);
            if (!station.Success)
            {
                result.AddMessage(station.Message);
            }
            if (station.Data == null)
            {
                result.AddMessage($"station does not exist.");
            }

            ObservatoryStation observatoryStation = GetObservatoryStationFromWebContent(websiteInfo, started, station.Data);
            List<ObservatoryReading> removed = observatoryStation.Data.Where(item => item.DateTime < started || item.DateTime > endDay).ToList();
            removed.ForEach(item => observatoryStation.Data.Remove(item));

            ResultObject<List<ObservatoryReading>> observatoryReadings = GetBgsObservatoryReadingsIncludeEmpty(station.Data.Id, started, endDay);
            if (!observatoryReadings.Success)
            {
                result.AddMessage(observatoryReadings.Message);
            }

            RemoveDuplicatedOrUpdateObservatoryData(observatoryStation, observatoryReadings.Data, out List<ObservatoryReading> newObservatoryReading);

            //TODO: Suhail - remove. getting data from out parameter from the above method
            //List<ObservatoryReading> newObservatoryReading = new List<ObservatoryReading>();
            //newObservatoryReading.AddRange(observatoryStation.Data.Where(x => x.State == State.Added));

            List<ObservatoryReading> modifiedObservatoryReading = new List<ObservatoryReading>();
            modifiedObservatoryReading.AddRange(observatoryStation.ReadingsToUpdate);

            ResultObject updated = UpdateObservatoryStation(observatoryStation);
            if (!updated.Success)
            {
                result.AddMessage(updated.Message);
            }
            else
            {
                if (!modifiedObservatoryReading.Any() && !newObservatoryReading.Any())
                {
                    ResultObject readings = result.AddMessage(string.Format("\nNo updates between {0} and {1}",
                    started.ToString(), endDay.ToString()));
                }
                else
                {
                    if (newObservatoryReading.Count != 0)
                    {
                        ResultObject readings =
                        result.AddMessage(string.Format("\nTotal of {0} points have been inserted between {1} and {2}",
                           newObservatoryReading.Count, started.ToString(), endDay.ToString()));
                    }
                    if (modifiedObservatoryReading.Count != 0)
                    {
                        ResultObject readings =
                     result.AddMessage(string.Format("\nTotal of {0} points have been updated between {1} and {2}",
                        modifiedObservatoryReading.Count, started.ToString(), endDay.ToString()));
                    }
                }
            }
        }

        private ObservatoryStation GetObservatoryStationFromWebContent(BGSWebsiteInfo websiteInfo, DateTime started, ObservatoryStation station)
        {
            ExternalWebRequest webRequestInfo = GetBgsServerRequestInformation(websiteInfo);
            string url = webRequestInfo.Url.Substring(0, webRequestInfo.Url.LastIndexOf('/') + 1);
            webRequestInfo.Url = url;
            ExternalWebRequest parameters = new ExternalWebRequest(webRequestInfo)
            {
                Url = string.Format("{0}{1}_{2}.dat", websiteInfo.Websiteurl, station.Name,
                started.Date.ToString("yyyyMMdd"))
            };
            string content = HTTPUtilities.GetWebpageSourceAsync(parameters).Result;
            ObservatoryStationParser parser = new ObservatoryStationParser();
            ObservatoryStation obsertoryStation = parser.ParseRawObservatoryStationData(content, station.Name, websiteInfo.Websitename);
            station.Data = new List<ObservatoryReading>(obsertoryStation.Data);
            station.Data.ToList().ForEach(item => item.SetObservatoryStation(station));
            return station;
        }

        private ResultObject<List<ObservatoryReading>> GetBgsObservatoryReadingsIncludeEmpty(Guid stationId, DateTime startTime, DateTime endTime)
        {
            ResultObject<List<ObservatoryReading>> result = new ResultObject<List<ObservatoryReading>>();
            List<ObservatoryReading> obsReadingData = _observatoryRepository.GetObservatoryReadings(stationId, startTime, endTime);
            result.Data = obsReadingData;
            return result;
        }

        private void RemoveDuplicatedOrUpdateObservatoryData(ObservatoryStation observatoryStation, List<ObservatoryReading> loadedData, out List<ObservatoryReading> newObservatoryReading)
        {
            newObservatoryReading = new List<ObservatoryReading>();

            if (observatoryStation.Data == null || !observatoryStation.Data.Any())
            {
                return;
            }

            if (!loadedData.Any() && observatoryStation.Data.Any())
            {
                newObservatoryReading.AddRange(observatoryStation.Data);
                return;
            }
            List<ObservatoryReading> observatories = observatoryStation.Data.OrderBy(item => item.DateTime).ToList();

            foreach (ObservatoryReading data in observatories)
            {
                ObservatoryReading found = loadedData.FirstOrDefault(x => data.DateTime == x.DateTime);

                if (found == null)
                {
                    newObservatoryReading.Add(data);
                    continue;
                }

                //remove the same data and update changed data
                if (CompareObservatoryData(found, data))
                {
                    observatoryStation.Data.Remove(data);
                }
                else
                {
                    data.Id = found.Id;
                    observatoryStation.ReadingsToUpdate.Add(data);
                }
            }
        }

        private ResultObject UpdateObservatoryStation(ObservatoryStation obsertoryStation)
        {
            ResultObject result = new ResultObject();
            _observatoryRepository.AddObservatoryStationData(obsertoryStation);
            return result;
        }

        private ExternalWebRequest GetBgsServerRequestInformation(BGSWebsiteInfo websiteInfo)
        {
            ExternalWebRequest result = new ExternalWebRequest();
            result.Url = websiteInfo.Websiteurl;
            result.UserName = websiteInfo.Username;
            result.Password = websiteInfo.Password;

            result.ProxyUrl = _proxyInfo.ProxyUrl;
            result.ProxyUserName = _proxyInfo.CredentialUserName;
            result.ProxyPassword = _proxyInfo.CredentialPassword;
            return result;
        }

        private bool CompareObservatoryData(ObservatoryReading first, ObservatoryReading second)
        {
            return ReferenceEquals(first, second) ||
                (CompareDouble(first.BTotal, second.BTotal) && CompareDouble(first.Declination, second.Declination) &&
                CompareDouble(first.Dip, second.Dip));
        }

        private bool CompareDouble(double first, double second)
        {
            return (Math.Abs(first - second) < DoubleTolerance);
        }
    }
}
