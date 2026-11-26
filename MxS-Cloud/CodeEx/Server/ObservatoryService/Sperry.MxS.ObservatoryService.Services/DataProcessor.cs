using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.Core.Common.Utilities;
using Sperry.MxS.ObservatoryService.Common.BGSWebsiteUtilities;
using Sperry.MxS.ObservatoryService.Common.Extensions;
using Sperry.MxS.ObservatoryService.Common.Interface.Services;
using Sperry.MxS.ObservatoryService.Common.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Sperry.MxS.ObservatoryService.Services
{
    public class DataProcessor : IMxSDataProcessor
    {
        private readonly TimeSpan CheckInterval = TimeSpan.FromSeconds(20);
        private DateTime _lastRun = DateTime.Now;
        private int _timeDifference;

        private readonly IMxSBGSWaypointServerService _bgsWaypointServerService;

        private readonly IMxSServerObservatoryService _serverObservatoryService;

        private readonly ILogger<DataProcessor> _maxSurveyLogger;

        private readonly IMxSBgsWebsiteService _bgsWebsitetService;

        private readonly AppSettings _appSettings;

        private int _otherAggregateExceptionCounter;

        private CancellationTokenSource _tokenSource;

        private Type HttpRequestExceptionType = typeof(System.Net.Http.HttpRequestException);

        public DataProcessor(ILogger<DataProcessor> maxSurveyLogger, IMxSBGSWaypointServerService bgsWaypointServerService, IMxSServerObservatoryService serverObservatoryService, IMxSBgsWebsiteService bgsWebsitetService, AppSettings appSettings)
        {
            _lastRun = DateTime.UtcNow.AddHours(-36);
            _maxSurveyLogger = maxSurveyLogger;
            _bgsWaypointServerService = bgsWaypointServerService;
            _serverObservatoryService = serverObservatoryService;
            _bgsWebsitetService = bgsWebsitetService;
            _appSettings = appSettings;
            ReadDefaultTimeDifference();
        }

        private void ReadDefaultTimeDifference()
        {
            int timeoutValue = _appSettings.timeDifference;

            _timeDifference = timeoutValue;
        }

        public void Run()
        {
            _maxSurveyLogger.LogInformation("starting dataprocessor");
            _tokenSource = new CancellationTokenSource();
            var cancellationToken = _tokenSource.Token;
            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();
                try
                {
                    var bgsServerRequestInfo = GetBgsServerRequestInformation();
                    if (bgsServerRequestInfo == null)
                    {
                        if (cancellationToken.WaitHandle.WaitOne(CheckInterval))
                        {
                            break;
                        }
                        continue;
                    }

                    RetrieveObservatoryDataAndUpdate(bgsServerRequestInfo);
                }
                catch (OperationCanceledException)
                {
                    break; //terminate when cancel 
                }
                catch (Exception ex)
                {
                    LogException(ex, "data processing exception."); //continue to ignore exception
                }
                if (cancellationToken.WaitHandle.WaitOne(CheckInterval))
                {
                    break;
                }
            }
            _tokenSource = null;
        }
        private BgsExternalWebRequest GetBgsServerRequestInformation()
        {
            BgsExternalWebRequest result = null;
            var bgsWebsiteInfoResult = _bgsWaypointServerService.GetBgsWebsiteInfo();
            if (bgsWebsiteInfoResult.Success)
            {
                result = new BgsExternalWebRequest();

                var bgsServerList = bgsWebsiteInfoResult.Data;
                var bgsServerInfo = bgsServerList.FirstOrDefault(x => x.SiteStatus == "Active");

                if (bgsServerInfo != null)
                {
                    result.Url = bgsServerInfo.Websiteurl;
                    result.UserName = bgsServerInfo.Username;
                    result.Password = bgsServerInfo.Password;
                    result.BgsWebSiteName = bgsServerInfo.Websitename;
                }
            }
            return result;
        }

        private void RetrieveObservatoryDataAndUpdate(BgsExternalWebRequest bgsServerRequestInfo)
        {
            try
            {
                var directoryListingRetriever = new DirectoryListingRetriever();

                //Rick; manual merge of changes done in 4.1 to incorporate into 4.2; Initialize last run to 36 hrs in the past.
                var prevRunTime = _lastRun;
                _lastRun = DateTime.UtcNow;
                var availableDataFiles = directoryListingRetriever.GetAvailableTargets(bgsServerRequestInfo, prevRunTime, _timeDifference, _maxSurveyLogger).Result;

                if (availableDataFiles.Count > 0)
                {
                    ProcessDataFiles(availableDataFiles, bgsServerRequestInfo);
                }
                else
                {
                    Log("No updates from BGS found ");
                }
                //Rick; end of manual merge of changes done in 4.1 to incorporate into 4.2;.

                _otherAggregateExceptionCounter = 0; //reset counter when retrieve operation ok
            }
            catch (AggregateException aex)
            {
                if (IsWebException(aex))
                {
                    _otherAggregateExceptionCounter = 0; //reset counter when retrieve web exception
                    // set new active server
                    Log(bgsServerRequestInfo.Url + " has failed. Setting new active BGGS server....");
                    _bgsWebsitetService.SwitchBgsWebsite();
                    LogException(aex);

                }
                else
                {
                    LogException(aex);
                    _otherAggregateExceptionCounter++;
                    if (_otherAggregateExceptionCounter > 5) //try to set new active website 
                    {
                        Log(bgsServerRequestInfo.Url + " has failed. Setting new active BGGS server....");
                        _bgsWebsitetService.SwitchBgsWebsite();
                        _otherAggregateExceptionCounter = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("General exception caught while calling BGGS server for active observatory list, looping...");
                LogException(ex);
            }
        }
        private bool IsWebException(AggregateException aex)
        {
            return CheckExceptionIncludeHttpRequestException(aex);
        }

        private bool CheckExceptionIncludeHttpRequestException(Exception exception)
        {
            if (exception == null)
            {
                return false;
            }
            if (exception.GetType() == HttpRequestExceptionType)
            {
                return true;
            }
            if (exception.InnerException == null)
            {
                return false;
            }
            return CheckExceptionIncludeHttpRequestException(exception.InnerException);
        }
        private void ProcessDataFiles(List<string> targets, BgsExternalWebRequest webRequestParameters)
        {
            try
            {
                targets = targets.Where(item => item.ToLower().EndsWith(DirectoryListingRetriever.DefaultObservatoryExtension)).ToList(); //Lijun-only query data file
                var url = webRequestParameters.Url.Substring(0, webRequestParameters.Url.LastIndexOf('/') + 1);
                webRequestParameters.Url = url;
                var sw = new Stopwatch();
                sw.Start();

                var obsStationLoadingTasks = new List<Task<ObservatoryStation>>();
                HTTPUtilities.ReleaseConnections();
                foreach (string bgsServerRequestInfo in targets)
                {
                    var parameters = new ExternalWebRequest(webRequestParameters);
                    parameters.Url = string.Format("{0}{1}", parameters.Url, bgsServerRequestInfo);
                    Log(string.Format("Try to get observatory data: {0}", parameters.Url), MxSCategory.Debug);
                    ObservatoryStationParser parser = new ObservatoryStationParser();
                    HTTPUtilities webDataRetriever = new HTTPUtilities(parameters);
                    _maxSurveyLogger.LogError($"Retrieve OBS station data  start - {DateTime.UtcNow}");
                    obsStationLoadingTasks.Add(webDataRetriever.GetWebpageSourceAsyncEx(parameters, _maxSurveyLogger)
                        .ContinueWith(task => parser.ParseRawObservatoryStationData(task.Result, bgsServerRequestInfo, webRequestParameters.BgsWebSiteName),
                            TaskContinuationOptions.OnlyOnRanToCompletion));
                    _maxSurveyLogger.LogError($"Retrieve OBS station data  end - {DateTime.UtcNow}");
                }

                Task.WaitAll(obsStationLoadingTasks.ToArray());

                Log(string.Format("Total file retrieved count: {0}", targets.Count), MxSCategory.Debug);

                var obsLoadingCompletedTask = obsStationLoadingTasks.Where(t => t.IsCompleted).ToList();
                if (obsLoadingCompletedTask.Any())
                {
                    var obsStations = obsLoadingCompletedTask.Select(t => t.Result);
                    var stationToUpdate = GetStationsToUpdate(obsStations);

                    Log(string.Format("Total file to update is : {0}", stationToUpdate.Count), MxSCategory.Debug);

                    SaveObservatoryStations(stationToUpdate);
                }

                sw.Stop();
                Log("All .dat files downloaded, parsed, and submitted in " + sw.Elapsed.TotalSeconds + " seconds");
            }
            catch (Exception ex)
            {
                LogException(ex, "Process data files");
            }
        }
        private static Dictionary<string, ObservatoryStation> GetStationsToUpdate(IEnumerable<ObservatoryStation> observatoryStations)
        {
            // This method will remove duplicate station and only station with latest updated one will be processed further
            Dictionary<String, ObservatoryStation> stationsToUpdate = new Dictionary<string, ObservatoryStation>();
            foreach (var station in observatoryStations)
            {
                if (stationsToUpdate.ContainsKey(station.Name))
                {
                    var lastUpdatedOn = stationsToUpdate[station.Name].LastUpdateTime;
                    if (lastUpdatedOn < station.LastUpdateTime)
                    {
                        stationsToUpdate[station.Name] = station;
                    }
                }
                else
                {
                    stationsToUpdate[station.Name] = station;
                }
            }
            return stationsToUpdate;
        }

        private void SaveObservatoryStations(Dictionary<string, ObservatoryStation> stations)
        {
            foreach (var stationItem in stations)
            {
                var station = stationItem.Value;
                Log(string.Format("Try to update observatory station: {0} for {1}", station.Name, station.LastUpdateTime), MxSCategory.Debug);


                var saveObservatoryResponse = _serverObservatoryService.SaveObservatoryStation(station);
                //_serverObservatoryService.PurgeContext();
                if (saveObservatoryResponse.Success)
                {
                    Log(string.Format("Station : {0} is update successfully on : {1}",
                        station.Name,
                        station.LastUpdateTime));

                    if (station.Data != null && station.Data.Any())
                    {
                        var timeDifference = DateTime.UtcNow.TimeOfDay - station.Data.LastOrDefault()?.DateTime.TimeOfDay;
                        Log(string.Format("TimeDifference for Station : {0} is : {1} , BgsTime:{2} Upadted Time:{3} ",
                            station.Name,
                            timeDifference, station.Data.LastOrDefault()?.DateTime.TimeOfDay,
                            station.LastUpdateTime
                            ));
                    }
                }
                else
                {
                    Log(string.Format("update Fail for observatory station: {0} for {1} Error message from server {2}",
                            station.Name,
                            station.LastUpdateTime,
                            saveObservatoryResponse.Message),
                        MxSCategory.Error);
                }
            }
        }

        private void Log(string message, MxSCategory category = MxSCategory.Info)
        {
            _maxSurveyLogger.LogInformation(message);
        }

        private void LogException(Exception ex, string message = null)
        {
            if (string.IsNullOrEmpty(message))
            {
                message = ex.FormatException();
            }
            else
            {
                message = string.Format("{0}\n    {1}", message, ex.FormatException());
            }

            _maxSurveyLogger.LogCritical(message);
        }

        public void Stop()
        {
            if (_tokenSource != null)
            {
                _tokenSource.Cancel();
            }
        }


        public void Dispose()
        {
            if (_tokenSource != null)
            {
                _tokenSource.Cancel();
            }
        }
    }
}
