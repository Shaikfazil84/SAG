using Microsoft.Extensions.Logging;
using Sperry.MxS.Archive.Common.Interfaces;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Archive.Services
{
    public class MxSArchiveService : IMxSArchiveService
    {
        private readonly IMxSSourceObservatoryService _sourceObservatoryService;
        private readonly IMxSTargetObservatoryService _targetObservatoryService;
        private readonly ILogger _logger;

        public MxSArchiveService(IMxSSourceObservatoryService sourceObservatoryService, IMxSTargetObservatoryService targetObservatoryService, ILoggerFactory loggerFactory)
        {
            _sourceObservatoryService = sourceObservatoryService;
            _targetObservatoryService = targetObservatoryService;
            _logger = loggerFactory.CreateLogger<MxSArchiveService>();
        }

        public ResultObject SyncObservatoryStations()
        {
            ResultObject result = new ResultObject();
            Stopwatch sw = Stopwatch.StartNew();
            
            _logger.LogCritical($"[OBSERVATORY-STATIONS] START - Fetching source observatory stations");
            
            ResultObject<List<ObservatoryStation>> sourceResult = _sourceObservatoryService.GetSourceObservatoryStations();
            if (sourceResult.Success && sourceResult.Data != null && sourceResult.Data.Any())
            {
                List<ObservatoryStation> sourceObservatoryStations = sourceResult.Data;
                _logger.LogCritical($"[OBSERVATORY-STATIONS] SOURCE COUNT - SourceStations: {sourceObservatoryStations.Count}");
                
                List<ObservatoryStation> targetObservatoryStations = new List<ObservatoryStation>();
                List<ObservatoryStation> unSyncedObservatoryStations = new List<ObservatoryStation>();
                
                ResultObject<List<ObservatoryStation>> targetResult = _targetObservatoryService.GetTargetObservatoryStations();
                if (targetResult.Success && targetResult.Data != null && targetResult.Data.Any())
                {
                    targetObservatoryStations = targetResult.Data;
                    _logger.LogCritical($"[OBSERVATORY-STATIONS] TARGET COUNT - TargetStations: {targetObservatoryStations.Count}");
                }
                else
                {
                    _logger.LogCritical($"[OBSERVATORY-STATIONS] TARGET EMPTY - No stations in archive DB, Message: {targetResult.Message}");
                    result.AddError(targetResult.Message);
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
                    
                    _logger.LogCritical($"[OBSERVATORY-STATIONS] UNSYNCED COUNT - StationsToSync: {unSyncedObservatoryStations.Count}");
                    
                    if (unSyncedObservatoryStations != null && unSyncedObservatoryStations.Count > 0)
                    {
                        ResultObject response = _targetObservatoryService.ArchiveObservatoryStation(unSyncedObservatoryStations);
                        if (!response.Success)
                        {
                            _logger.LogCritical($"[OBSERVATORY-STATIONS] ARCHIVE FAILED - Message: {response.Message}");
                            result.AddError(response.Message);
                        }
                        else
                        {
                            _logger.LogCritical($"[OBSERVATORY-STATIONS] ARCHIVED SUCCESSFULLY - StationsArchived: {unSyncedObservatoryStations.Count}");
                        }
                    }
                }
                else
                {
                    _logger.LogCritical($"[OBSERVATORY-STATIONS] NO SYNC NEEDED - Source and target stations are in sync");
                }
            }
            else 
            {
                _logger.LogCritical($"[OBSERVATORY-STATIONS] SOURCE EMPTY OR ERROR - Message: {sourceResult.Message}");
                result.AddError(sourceResult.Message);
            }
            
            sw.Stop();
            _logger.LogCritical($"[OBSERVATORY-STATIONS] END - Time: {sw.ElapsedMilliseconds}ms, Success: {result.Success}");

            return result;
        }

        public ResultObject SyncObservatoryReadings(DateTime cutoffDate)
        {
            ResultObject result = new ResultObject();
            Stopwatch sw = Stopwatch.StartNew();
            
            _logger.LogCritical($"[OBSERVATORY-READINGS] START - Fetching source observatory readings with cutoff: {cutoffDate:yyyy-MM-dd HH:mm:ss} UTC");
            
            ResultObject<List<ObservatoryReading>> sourceResult = _sourceObservatoryService.GetSourceObservatoryReadings(cutoffDate);
            if (sourceResult.Success && sourceResult.Data != null && sourceResult.Data.Any())
            {
                List<ObservatoryReading> observatoryReadingList = sourceResult.Data;
                _logger.LogCritical($"[OBSERVATORY-READINGS] SOURCE COUNT - ReadingsToArchive: {observatoryReadingList.Count}");
                
                if (observatoryReadingList.Count > 0)
                {
                    // Step 1: Archive readings to target database
                    Stopwatch archiveSw = Stopwatch.StartNew();
                    _logger.LogCritical($"[OBSERVATORY-READINGS] ARCHIVING - Saving {observatoryReadingList.Count} readings to archive DB");
                    
                    ResultObject response = _targetObservatoryService.ArchiveObservatoryReadings(observatoryReadingList);
                    archiveSw.Stop();
                    
                    _logger.LogCritical($"[OBSERVATORY-READINGS] ARCHIVE RESULT - Success: {response.Success}, Time: {archiveSw.ElapsedMilliseconds}ms");
                    
                    // Step 2: Verify archived readings
                    Stopwatch verifySw = Stopwatch.StartNew();
                    _logger.LogCritical($"[OBSERVATORY-READINGS] VERIFYING - Fetching archived readings for comparison");
                    
                    List<ObservatoryReading> SavedObservatoryReadings = _targetObservatoryService.GetArchiveObservatoryReadings(GetSavedIds(observatoryReadingList));
                    verifySw.Stop();
                    
                    _logger.LogCritical($"[OBSERVATORY-READINGS] VERIFY RESULT - SavedReadings: {SavedObservatoryReadings?.Count ?? 0}, Time: {verifySw.ElapsedMilliseconds}ms");
                    
                    bool dataMatches = CompareData(observatoryReadingList, SavedObservatoryReadings);
                    _logger.LogCritical($"[OBSERVATORY-READINGS] COMPARISON - DataMatches: {dataMatches}, SourceCount: {observatoryReadingList.Count}, ArchiveCount: {SavedObservatoryReadings?.Count ?? 0}");
                    
                    if (response.Success && dataMatches)
                    {
                        // Step 3: Delete from source database
                        Stopwatch deleteSw = Stopwatch.StartNew();
                        _logger.LogCritical($"[OBSERVATORY-READINGS] DELETING FROM SOURCE - Removing {observatoryReadingList.Count} readings from main DB");
                        
                        ResultObject deleteResponse = _sourceObservatoryService.DeleteArchivedSourceObsReadings(observatoryReadingList);
                        deleteSw.Stop();
                        
                        if (deleteResponse.Success)
                        {
                            _logger.LogCritical($"[OBSERVATORY-READINGS] DELETE SUCCESS - ReadingsDeleted: {observatoryReadingList.Count}, Time: {deleteSw.ElapsedMilliseconds}ms");
                            result.AddMessage($"Successfully archived and deleted {observatoryReadingList.Count} observatory readings");
                        }
                        else
                        {
                            _logger.LogCritical($"[OBSERVATORY-READINGS] DELETE FAILED - Message: {deleteResponse.Message}, Time: {deleteSw.ElapsedMilliseconds}ms");
                            result.AddError(deleteResponse.Message);
                        }
                    }
                    else
                    {
                        _logger.LogCritical($"[OBSERVATORY-READINGS] ARCHIVE OR VERIFY FAILED - ArchiveSuccess: {response.Success}, DataMatches: {dataMatches}, Message: {response.Message}");
                        result.AddError(response.Message);
                    }
                }
            }
            else
            {
                _logger.LogCritical($"[OBSERVATORY-READINGS] SOURCE EMPTY OR ERROR - Message: {sourceResult.Message}");
                result.AddError(sourceResult.Message);
            }
            
            sw.Stop();
            _logger.LogCritical($"[OBSERVATORY-READINGS] END - CutoffDate: {cutoffDate:yyyy-MM-dd HH:mm:ss} UTC, TotalTime: {sw.Elapsed.TotalMinutes:F2} minutes ({sw.ElapsedMilliseconds}ms), Success: {result.Success}");
            
            return result;
        }

        private bool CompareData(List<ObservatoryReading> originalReadings, List<ObservatoryReading> archiveReadings)
        {
            if (archiveReadings == null || archiveReadings.Count == 0)
            {
                _logger.LogCritical($"[OBSERVATORY-COMPARE] FAILED - Archive readings is null or empty");
                return false;
            }
            
            HashSet<Guid> archiveIds = new HashSet<Guid>(archiveReadings.Select(a => a.Id));
            int matchedCount = 0;
            int mismatchedCount = 0;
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
                        Interlocked.Increment(ref mismatchedCount);
                        return false;
                    }
                    Interlocked.Increment(ref matchedCount);
                }
                else
                {
                    Interlocked.Increment(ref mismatchedCount);
                    return false;
                }
                return true;
            });

            _logger.LogCritical($"[OBSERVATORY-COMPARE] RESULT - IsMatched: {isMatched}, Matched: {matchedCount}, Mismatched: {mismatchedCount}, Total: {originalReadings.Count}");
            
            return isMatched;
        }

        private List<Guid> GetSavedIds(List<ObservatoryReading> observatoryReadings)
        {
            return observatoryReadings.Select(reading => reading.Id).ToList();
        }

    }
}
