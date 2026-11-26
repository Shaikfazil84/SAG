using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Archive.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Archive.Services
{
    public class DataMigrationProcessor : IMxSDataMigrationProcessor
    {
        private readonly TimeSpan CheckInterval = TimeSpan.FromMinutes(1);
        private CancellationTokenSource _tokenSource;
        private DateTime _lastRun = DateTime.Now;
        private readonly IMxSSourceObservatoryService _sourceObservatoryService;
        private readonly IMxSTargetObservatoryService _targetObservatoryService;
        private readonly ILogger<DataMigrationProcessor> _dataMigrationLogger;

        public DataMigrationProcessor(ILogger<DataMigrationProcessor> dataMigrationLogger, IMxSTargetObservatoryService targetObservatoryService, IMxSSourceObservatoryService sourceObservatoryService)
        {
            _sourceObservatoryService = sourceObservatoryService;
            _targetObservatoryService = targetObservatoryService;
            _dataMigrationLogger = dataMigrationLogger;
        }
        public void Run()
        {
            _dataMigrationLogger.LogInformation("starting data migration");
            _tokenSource = new CancellationTokenSource();
            var cancellationToken = _tokenSource.Token;
            cancellationToken.ThrowIfCancellationRequested();
            
            // Use a default cutoff date for data migration processor (1 year ago)
            DateTime cutoffDate = DateTime.UtcNow.AddYears(-1);
            _dataMigrationLogger.LogInformation($"Data migration using cutoff date: {cutoffDate:yyyy-MM-dd HH:mm:ss} UTC");
            
            while (!_tokenSource.IsCancellationRequested)
            {
                SyncObservatoryStations();
                var result = _sourceObservatoryService.GetSourceObservatoryReadings(cutoffDate);
                if (result.Success && result.Data != null && result.Data.Any())
                {
                    var observatoryReadingList = result.Data;
                    if (observatoryReadingList.Count > 0)
                    {
                        var response = _targetObservatoryService.ArchiveObservatoryReadings(observatoryReadingList);
                        List<ObservatoryReading> SavedObservatoryReadings = _targetObservatoryService.GetArchiveObservatoryReadings(GetSavedIds(observatoryReadingList));
                        if (response.Success && CompareData(observatoryReadingList, SavedObservatoryReadings))
                        {
                            _sourceObservatoryService.DeleteArchivedSourceObsReadings(observatoryReadingList);
                        }
                    }
                }
                if (cancellationToken.WaitHandle.WaitOne(CheckInterval)) break;
            }
        }
        internal void SyncObservatoryStations()
        {
            var sourceResult = _sourceObservatoryService.GetSourceObservatoryStations();
            if (sourceResult.Success && sourceResult.Data != null && sourceResult.Data.Any())
            {
                List<ObservatoryStation> sourceObservatoryStations = sourceResult.Data;
                List<ObservatoryStation> targetObservatoryStations = new List<ObservatoryStation>();
                List<ObservatoryStation> unSyncedObservatoryStations = new List<ObservatoryStation>();
                var targetResult = _targetObservatoryService.GetTargetObservatoryStations();
                if (targetResult.Success && targetResult.Data != null && targetResult.Data.Any())
                {
                    targetObservatoryStations = targetResult.Data;
                }
                if (sourceObservatoryStations.Count > targetObservatoryStations?.Count)
                {
                    if (targetObservatoryStations != null && targetObservatoryStations.Count > 0)
                    {
                        List<Guid> targetStationIds = targetObservatoryStations.Select(t => t.Id).ToList();
                        unSyncedObservatoryStations = sourceObservatoryStations.Where(i => !targetStationIds.Contains(i.Id)).ToList();
                    }
                    else
                    {
                        unSyncedObservatoryStations = sourceObservatoryStations;
                    }
                    if (unSyncedObservatoryStations != null && unSyncedObservatoryStations.Count > 0)
                    {
                        var response = _targetObservatoryService.ArchiveObservatoryStation(unSyncedObservatoryStations);
                    }
                }
            }

        }
        public void Dispose()
        {
            if (_tokenSource != null)
            {
                _tokenSource.Cancel();
            }
        }
        public void Stop()
        {

            if (_tokenSource != null)
            {
                _tokenSource.Cancel();
            }

        }
        private List<Guid> GetSavedIds(List<ObservatoryReading> observatoryReadings)
        {
            return observatoryReadings.Select(reading => reading.Id).ToList();
        }

        private bool CompareData(List<ObservatoryReading> originalReadings, List<ObservatoryReading> archiveReadings)
        {
       
            HashSet<Guid> archiveIds = new HashSet<Guid>(archiveReadings.Select(a => a.Id));
            int count = 0;
            bool isMatched = true;
            isMatched = originalReadings.AsParallel().All(original =>
            {
                if (archiveIds.TryGetValue(original.Id, out var archiveId))
                {
                    var archive = archiveReadings.FirstOrDefault(a => a.Id == archiveId);
                    if (!(archive != null
                        && original.Id.Equals(archive.Id)
                        && original.BTotal.Equals(archive.BTotal)
                        && original.DateTime.Equals(archive.DateTime)
                        && original.Declination.Equals(archive.Declination)
                        && original.Dip.Equals(archive.Dip)
                        && (original.BgsWebSiteName ?? "").Equals(archive.BgsWebSiteName ?? "")
                        && original.ObservatoryStationId.Equals(archive.ObservatoryStationId)))
                    {
                        isMatched = false;
                        return false; 
                    }
                    count++;
                }
                else
                {
                    isMatched = false;
                    return false; 
                }
                return true; 
            });

            return isMatched;
        }

    }
}
