using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Sperry.MxS.Archive.Common.Interfaces;
using Sperry.MxS.Archive.Services;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using System.Diagnostics;

namespace Sperry.MxS.Archive.Server.Controllers
{
    [Route(ArchiveRouteConstants.BaseUrl)]
    [ApiController]
    public class ArchiveController : ControllerBase
    {
        private readonly IMxSArchiveService _archiveService;
        private readonly ILogger _logger;
        private readonly IMxSSourceObservatoryService _mxSSourceObservatoryService;
        private readonly ISourceWellService _sourceWellService;
        private readonly ITargetWellService _targetWellService;
        private readonly IMxSTargetObservatoryService _mxSTargetObservatoryService;
        
        // Static flag to track if archiving is in progress
        private static bool _isArchivingInProgress = false;
        private static readonly object _lockObject = new object();
        
        // Static flag to track if observatory sync is in progress
        private static bool _isObservatorySyncInProgress = false;
        private static readonly object _observatoryLockObject = new object();

        public ArchiveController(ILoggerFactory loggerFactory, IMxSArchiveService archiveService, IMxSSourceObservatoryService mxSSourceObservatoryService, ISourceWellService sourceWellService, ITargetWellService targetWellService,IMxSTargetObservatoryService mxSTargetObservatoryService)
        {
            _archiveService = archiveService;
            _logger = loggerFactory.CreateLogger<ArchiveController>();
            _mxSSourceObservatoryService = mxSSourceObservatoryService;
            _sourceWellService = sourceWellService;
            _targetWellService = targetWellService;
            _mxSTargetObservatoryService = mxSTargetObservatoryService;
        }

        [HttpGet]
        [Route(ArchiveRouteConstants.SyncObservatoryDataFromOriginalToarchive)]
        public IActionResult SyncObservatoryDataFromOriginalToarchive([FromQuery] DateTime? cutoffDate = null)
        {
            ResultObject result = new ResultObject();
            Guid operationId = Guid.NewGuid();
            
            // Use provided cutoff or default to Dec 31, 2024
            DateTime archivingCutoff = cutoffDate ?? new DateTime(2024, 12, 31, 23, 59, 59, DateTimeKind.Utc);
            
            if (!cutoffDate.HasValue)
            {
                _logger.LogCritical($"[OBSERVATORY-SYNC] No cutoff date provided, using default: {archivingCutoff:yyyy-MM-dd HH:mm:ss} UTC");
            }
            
            lock (_observatoryLockObject)
            {
                if (_isObservatorySyncInProgress)
                {
                    _logger.LogCritical($"[OBSERVATORY-SYNC] REJECTED - Operation already in progress, OperationId: {operationId}");
                    result.Success = false;
                    result.AddMessage("Observatory sync operation is already in progress. Please wait for it to complete.");
                    return Ok(result);
                }
                _isObservatorySyncInProgress = true;
            }
            
            try
            {
                int initialReadingCount = _mxSSourceObservatoryService.GetObservatoryReadingCountForArchiving(archivingCutoff);
                _logger.LogCritical($"[OBSERVATORY-SYNC] STARTED - OperationId: {operationId}, CutoffDate: {archivingCutoff:yyyy-MM-dd HH:mm:ss} UTC, InitialReadingCount: {initialReadingCount}, Timestamp: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss.fff} UTC");
                
                Task.Run(() =>
                {
                    Stopwatch totalStopwatch = Stopwatch.StartNew();
                    int totalBatchesProcessed = 0;
                    int totalReadingsMoved = 0;
                    int totalReadingsFailed = 0;
                    
                    try
                    {
                        _logger.LogCritical($"[OBSERVATORY-SYNC] BACKGROUND THREAD STARTED - OperationId: {operationId}, CutoffDate: {archivingCutoff:yyyy-MM-dd HH:mm:ss} UTC, TotalReadingsToProcess: {initialReadingCount}");
                        
                        // Step 1: Sync Observatory Stations (one time)
                        Stopwatch stationsStopwatch = Stopwatch.StartNew();
                        _logger.LogCritical($"[OBSERVATORY-SYNC] SYNCING STATIONS - OperationId: {operationId}");
                        
                        ResultObject stationsResult = _archiveService.SyncObservatoryStations();
                        stationsStopwatch.Stop();
                        
                        if (stationsResult.Success)
                        {
                            _logger.LogCritical($"[OBSERVATORY-SYNC] STATIONS SYNC COMPLETED - OperationId: {operationId}, Time: {stationsStopwatch.ElapsedMilliseconds}ms, Status: Success");
                        }
                        else
                        {
                            _logger.LogCritical($"[OBSERVATORY-SYNC] STATIONS SYNC FAILED - OperationId: {operationId}, Time: {stationsStopwatch.ElapsedMilliseconds}ms, Message: {stationsResult.Message}");
                        }
                        
                        // Step 2: Sync Observatory Readings in a loop until all are moved
                        _logger.LogCritical($"[OBSERVATORY-SYNC] STARTING READINGS SYNC LOOP - OperationId: {operationId}");
                        
                        while (true)
                        {
                            Stopwatch batchStopwatch = Stopwatch.StartNew();
                            
                            try
                            {
                                int remainingCount = _mxSSourceObservatoryService.GetObservatoryReadingCountForArchiving(archivingCutoff);
                                
                                if (remainingCount == 0)
                                {
                                    _logger.LogCritical($"[OBSERVATORY-SYNC] NO MORE READINGS - OperationId: {operationId}, TotalBatches: {totalBatchesProcessed}, TotalMoved: {totalReadingsMoved}");
                                    break;
                                }
                                
                                _logger.LogCritical($"[OBSERVATORY-SYNC] PROCESSING BATCH - OperationId: {operationId}, BatchNumber: {totalBatchesProcessed + 1}, RemainingReadings: {remainingCount}");
                                
                                ResultObject batchResult = _archiveService.SyncObservatoryReadings(archivingCutoff);
                                batchStopwatch.Stop();
                                
                                if (batchResult.Success)
                                {
                                    totalBatchesProcessed++;
                                    totalReadingsMoved += 100000; // Assuming 100k per batch
                                    
                                    _logger.LogCritical($"[OBSERVATORY-SYNC] BATCH COMPLETED - OperationId: {operationId}, BatchNumber: {totalBatchesProcessed}, BatchTime: {batchStopwatch.ElapsedMilliseconds}ms, TotalMoved: {totalReadingsMoved}");
                                    
                                    // Log progress summary every 5 batches
                                    if (totalBatchesProcessed % 5 == 0)
                                    {
                                        double elapsedMinutes = totalStopwatch.Elapsed.TotalMinutes;
                                        double avgTimePerBatch = elapsedMinutes / totalBatchesProcessed;
                                        int estimatedBatchesRemaining = (int)Math.Ceiling(remainingCount / 100000.0);
                                        double estimatedTimeRemaining = avgTimePerBatch * estimatedBatchesRemaining;
                                        
                                        _logger.LogCritical($"[OBSERVATORY-SYNC] PROGRESS SUMMARY - OperationId: {operationId}, BatchesProcessed: {totalBatchesProcessed}, ReadingsMoved: {totalReadingsMoved}, RemainingReadings: {remainingCount}, ElapsedTime: {elapsedMinutes:F2} min, AvgTimePerBatch: {avgTimePerBatch:F2} min, EstimatedTimeRemaining: {estimatedTimeRemaining:F2} min");
                                    }
                                }
                                else
                                {
                                    totalReadingsFailed += 100000;
                                    _logger.LogCritical($"[OBSERVATORY-SYNC] BATCH FAILED - OperationId: {operationId}, BatchNumber: {totalBatchesProcessed + 1}, BatchTime: {batchStopwatch.ElapsedMilliseconds}ms, Message: {batchResult.Message}");
                                    
                                    // Break on failure to avoid infinite loop
                                    break;
                                }
                            }
                            catch (Exception batchEx)
                            {
                                batchStopwatch.Stop();
                                totalReadingsFailed += 100000;
                                
                                string innerMsg = batchEx.InnerException?.Message ?? "No inner exception";
                                _logger.LogCritical(batchEx, $"[OBSERVATORY-SYNC] BATCH ERROR - OperationId: {operationId}, BatchNumber: {totalBatchesProcessed + 1}, Time: {batchStopwatch.ElapsedMilliseconds}ms, Error: {batchEx.Message}, InnerException: {innerMsg}");
                                
                                // Break on exception to avoid infinite loop
                                break;
                            }
                        }
                        
                        totalStopwatch.Stop();
                        _logger.LogCritical($"[OBSERVATORY-SYNC] COMPLETED - OperationId: {operationId}, CutoffDate: {archivingCutoff:yyyy-MM-dd HH:mm:ss} UTC, TotalBatches: {totalBatchesProcessed}, TotalReadingsMoved: {totalReadingsMoved}, TotalReadingsFailed: {totalReadingsFailed}, TotalTime: {totalStopwatch.Elapsed.TotalMinutes:F2} minutes, Timestamp: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss.fff} UTC");
                    }
                    catch (Exception bgEx)
                    {
                        totalStopwatch.Stop();
                        _logger.LogCritical(bgEx, $"[OBSERVATORY-SYNC] BACKGROUND THREAD FATAL ERROR - OperationId: {operationId}, TotalBatches: {totalBatchesProcessed}, TotalMoved: {totalReadingsMoved}, TotalFailed: {totalReadingsFailed}, TotalTime: {totalStopwatch.Elapsed.TotalMinutes:F2} minutes, Error: {bgEx.Message}");
                    }
                    finally
                    {
                        lock (_observatoryLockObject)
                        {
                            _isObservatorySyncInProgress = false;
                        }
                        _logger.LogCritical($"[OBSERVATORY-SYNC] OPERATION ENDED - OperationId: {operationId}, FinalStatus: Batches={totalBatchesProcessed}, ReadingsMoved={totalReadingsMoved}, ReadingsFailed={totalReadingsFailed}");
                    }
                });
                
                result.Success = true;
                result.AddMessage($"Observatory sync operation started successfully. OperationId: {operationId}, CutoffDate: {archivingCutoff:yyyy-MM-dd HH:mm:ss} UTC, Readings to process: {initialReadingCount}. Check logs for progress.");
                return Ok(result);
            }
            catch (Exception ex)
            {
                lock (_observatoryLockObject)
                {
                    _isObservatorySyncInProgress = false;
                }
                _logger.LogCritical(ex, $"[OBSERVATORY-SYNC] STARTUP ERROR - OperationId: {operationId}, Error: {ex.Message}");
                result.Success = false;
                result.AddException(ex);
                return BadRequest(result);
            }
        }
        [HttpGet]
        [Route(ArchiveRouteConstants.DeleteArchiveData)]
        public IActionResult ForceDeleteArchivedObservatoryReadings([FromQuery] DateTime? cutoffDate = null)
        {
            // Use provided cutoff or default to Dec 31, 2024
            DateTime deletionCutoff = cutoffDate ?? new DateTime(2024, 12, 31, 23, 59, 59, DateTimeKind.Utc);
            
            _logger.LogCritical($"[ARCHIVE-DELETE-OBS] Force deleting observatory readings older than: {deletionCutoff:yyyy-MM-dd HH:mm:ss} UTC");
            
            ResultObject result = new ResultObject();
            try
            {
                Task.Run(() =>
                {
                    result = _mxSSourceObservatoryService.ForceDeleteArchivedObservatoryReadings(deletionCutoff);
                });
                result.Success = true;
            }
            catch (Exception ex)
            {
                _logger.LogCritical(0, ex, $"Error encountered while attempting to force delete archive data with cutoff: {deletionCutoff:yyyy-MM-dd HH:mm:ss} UTC");
            }
            return Ok(result);
        }
        [HttpGet]
        [Route(ArchiveRouteConstants.SyncWellsDataToArchive)]
        public IActionResult SyncWellsFromOriginalToArchive([FromQuery] DateTime? cutoffDate = null)
        {
            ResultObject result = new ResultObject();
            Guid operationId = Guid.NewGuid();
            
            // Use provided cutoff or default to Dec 31, 2024
            DateTime archivingCutoff = cutoffDate ?? new DateTime(2024, 12, 31, 23, 59, 59, DateTimeKind.Utc);
            
            if (!cutoffDate.HasValue)
            {
                _logger.LogCritical($"[ARCHIVE-SYNC] No cutoff date provided, using default: {archivingCutoff:yyyy-MM-dd HH:mm:ss} UTC");
            }
            
            lock (_lockObject)
            {
                if (_isArchivingInProgress)
                {
                    _logger.LogCritical($"[ARCHIVE-SYNC] REJECTED - Operation already in progress, OperationId: {operationId}");
                    result.Success = false;
                    result.AddMessage("Archiving operation is already in progress. Please wait for it to complete.");
                    return Ok(result);
                }
                _isArchivingInProgress = true;
            }
            
            try
            {
                int initialCount = _sourceWellService.GetWellCountForArchiving(archivingCutoff);
                _logger.LogCritical($"[ARCHIVE-SYNC] STARTED - OperationId: {operationId}, CutoffDate: {archivingCutoff:yyyy-MM-dd HH:mm:ss} UTC, InitialWellCount: {initialCount}, Timestamp: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss.fff} UTC");

                Task.Run(() =>
                {
                    Stopwatch totalStopwatch = Stopwatch.StartNew();
                    int movedCount = 0;
                    int failedCount = 0;
                    List<Guid> failedWellIds = new List<Guid>();
                    
                    try
                    {
                        _logger.LogCritical($"[ARCHIVE-SYNC] BACKGROUND THREAD STARTED - OperationId: {operationId}, CutoffDate: {archivingCutoff:yyyy-MM-dd HH:mm:ss} UTC, TotalWellsToProcess: {initialCount}");
                        
                        while (true)
                        {
                            Stopwatch wellStopwatch = Stopwatch.StartNew();
                            Well? well = null;
                            
                            try
                            {
                                // Get next well to archive
                                well = _sourceWellService.GetSourceWell(archivingCutoff, failedWellIds);
                                
                                if (well == null)
                                {
                                    // No more wells to archive
                                    totalStopwatch.Stop();
                                    _logger.LogCritical($"[ARCHIVE-SYNC] COMPLETED - OperationId: {operationId}, CutoffDate: {archivingCutoff:yyyy-MM-dd HH:mm:ss} UTC, TotalMoved: {movedCount}, TotalFailed: {failedCount}, TotalTime: {totalStopwatch.Elapsed.TotalMinutes:F2} minutes, Timestamp: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss.fff} UTC");
                                    
                                    if (failedWellIds.Count > 0)
                                    {
                                        _logger.LogCritical($"[ARCHIVE-SYNC] FAILED WELLS - OperationId: {operationId}, FailedWellIds: [{string.Join(", ", failedWellIds)}]");
                                    }
                                    break;
                                }
                                
                                int remainingCount = _sourceWellService.GetWellCountForArchiving(archivingCutoff);
                                _logger.LogCritical($"[ARCHIVE-SYNC] PROCESSING WELL - OperationId: {operationId}, WellId: {well.Id}, WellName: '{well.Name}', Progress: {movedCount + 1}/{initialCount}, Remaining: {remainingCount}");
                                
                                // Save to archive database
                                bool savedToArchive = _targetWellService.SaveSourceWellDataToTargetDatabase(well);
                                
                                if (savedToArchive)
                                {
                                    _logger.LogCritical($"[ARCHIVE-SYNC] SAVED TO ARCHIVE - OperationId: {operationId}, WellId: {well.Id}, WellName: '{well.Name}'");
                                    
                                    // Delete from main database
                                    bool deletedFromMain = false;
                                    try
                                    {
                                        deletedFromMain = _sourceWellService.DeleteWellAfterComparedInSourceDB(well);
                                    }
                                    catch (Exception deleteEx)
                                    {
                                        _logger.LogCritical(deleteEx, $"[ARCHIVE-SYNC] DELETE EXCEPTION - OperationId: {operationId}, WellId: {well.Id}, WellName: '{well.Name}', Error: {deleteEx.Message}");
                                    }
                                    
                                    wellStopwatch.Stop();
                                    
                                    if (deletedFromMain)
                                    {
                                        movedCount++;
                                        _logger.LogCritical($"[ARCHIVE-SYNC] WELL MOVED SUCCESSFULLY - OperationId: {operationId}, WellId: {well.Id}, WellName: '{well.Name}', WellTime: {wellStopwatch.ElapsedMilliseconds}ms, TotalMoved: {movedCount}, TotalFailed: {failedCount}");
                                    }
                                    else
                                    {
                                        failedCount++;
                                        failedWellIds.Add(well.Id);
                                        _logger.LogCritical($"[ARCHIVE-SYNC] DELETE FAILED - OperationId: {operationId}, WellId: {well.Id}, WellName: '{well.Name}', WellTime: {wellStopwatch.ElapsedMilliseconds}ms, Reason: Could not delete from main DB after archiving");
                                    }
                                }
                                else
                                {
                                    wellStopwatch.Stop();
                                    failedCount++;
                                    failedWellIds.Add(well.Id);
                                    _logger.LogCritical($"[ARCHIVE-SYNC] SAVE TO ARCHIVE FAILED - OperationId: {operationId}, WellId: {well.Id}, WellName: '{well.Name}', WellTime: {wellStopwatch.ElapsedMilliseconds}ms");
                                }
                                
                                // Log progress summary every 10 wells
                                if ((movedCount + failedCount) % 10 == 0)
                                {
                                    double elapsedMinutes = totalStopwatch.Elapsed.TotalMinutes;
                                    double avgTimePerWell = elapsedMinutes / (movedCount + failedCount);
                                    int estimatedRemaining = remainingCount;
                                    double estimatedTimeRemaining = avgTimePerWell * estimatedRemaining;
                                    
                                    _logger.LogCritical($"[ARCHIVE-SYNC] PROGRESS SUMMARY - OperationId: {operationId}, Moved: {movedCount}, Failed: {failedCount}, Remaining: {estimatedRemaining}, ElapsedTime: {elapsedMinutes:F2} min, AvgTimePerWell: {avgTimePerWell:F2} min, EstimatedTimeRemaining: {estimatedTimeRemaining:F2} min");
                                }
                            }
                            catch (Exception wellEx)
                            {
                                wellStopwatch.Stop();
                                failedCount++;
                                
                                if (well != null)
                                {
                                    failedWellIds.Add(well.Id);
                                    _logger.LogCritical(wellEx, $"[ARCHIVE-SYNC] WELL PROCESSING ERROR - OperationId: {operationId}, WellId: {well.Id}, WellName: '{well.Name}', Error: {wellEx.Message}");
                                }
                                else
                                {
                                    _logger.LogCritical(wellEx, $"[ARCHIVE-SYNC] ERROR GETTING WELL - OperationId: {operationId}, Error: {wellEx.Message}");
                                    
                                    // If we can't get a well, check if there are still wells remaining
                                    int checkRemaining = _sourceWellService.GetWellCountForArchiving(archivingCutoff);
                                    if (checkRemaining == 0)
                                    {
                                        _logger.LogCritical($"[ARCHIVE-SYNC] NO MORE WELLS - OperationId: {operationId}, Exiting loop");
                                        break;
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception bgEx)
                    {
                        totalStopwatch.Stop();
                        _logger.LogCritical(bgEx, $"[ARCHIVE-SYNC] BACKGROUND THREAD FATAL ERROR - OperationId: {operationId}, TotalMoved: {movedCount}, TotalFailed: {failedCount}, TotalTime: {totalStopwatch.Elapsed.TotalMinutes:F2} minutes, Error: {bgEx.Message}");
                    }
                    finally
                    {
                        lock (_lockObject)
                        {
                            _isArchivingInProgress = false;
                        }
                        _logger.LogCritical($"[ARCHIVE-SYNC] OPERATION ENDED - OperationId: {operationId}, FinalStatus: Moved={movedCount}, Failed={failedCount}, TotalProcessed={movedCount + failedCount}");
                    }
                });
                
                result.Success = true;
                result.AddMessage($"Archiving operation started successfully. OperationId: {operationId}, CutoffDate: {archivingCutoff:yyyy-MM-dd HH:mm:ss} UTC, Wells to process: {initialCount}. Check logs for progress.");
                return Ok(result);
            }
            catch (Exception ex)
            {
                lock (_lockObject)
                {
                    _isArchivingInProgress = false;
                }
                _logger.LogCritical(ex, $"[ARCHIVE-SYNC] STARTUP ERROR - OperationId: {operationId}, Error: {ex.Message}");
                result.Success = false;
                result.AddException(ex);
                return BadRequest(result);
            }
        }
        [HttpGet]
        [Route(ArchiveRouteConstants.MoveWellFromOriginalToArchive)]
        public IActionResult MoveWellFromOriginalToArchive([FromQuery] Guid wellId)
        {
            ResultObject result = new ResultObject();
            try
            {
                if (wellId == Guid.Empty)
                {
                    _logger.LogError("Archive Server - Received empty GUID for wellId");
                    result.Success = false;
                    result.AddMessage("Invalid well ID: Empty GUID received");
                    return BadRequest(result);
                }
                
                Well? well = _sourceWellService.GetSourceWellMainDBToArchive(wellId);
                if (well != null)
                {
                    _targetWellService.SaveSourceWellDataToTargetDatabase(well);
                    
                    bool deleted = false;
                    try
                    {
                        deleted = _sourceWellService.DeleteWellAfterComparedInSourceDB(well);
                    }
                    catch (Exception deleteEx)
                    {
                        _logger.LogError(deleteEx, $"Archive Server - Exception during delete for well '{well.Name}'");
                        deleted = false;
                    }
                    
                    if (deleted)
                    {
                        result.Success = true;
                        result.AddMessage($"Well '{well.Name}' archived successfully: moved to archive database and removed from main database");
                    }
                    else
                    {
                        _logger.LogWarning($"Archive Server - Well '{well.Name}' synced to archive but deletion from main DB returned false");
                        result.Success = false;
                        result.AddMessage($"Well '{well.Name}' synced to archive database but could not be deleted from main database");
                    }
                }
                else
                {
                    _logger.LogWarning($"Archive Server - Well with ID {wellId} not found in main database");
                    result.Success = false;
                    result.AddMessage($"Well with ID {wellId} not found in main database");
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogCritical(0, ex, $"Error encountered while archiving well {wellId}");
                result.Success = false;
                result.AddException(ex);
                return BadRequest(result);
            }
        }
        [HttpGet]
        [Route(ArchiveRouteConstants.ForceDeleteWellsFromSourceDatabase)]
        public IActionResult ForceDeleteWellsFromSourceDatabase([FromQuery] DateTime? cutoffDate = null)
        {
            // Use provided cutoff or default to Dec 31, 2024
            DateTime deletionCutoff = cutoffDate ?? new DateTime(2024, 12, 31, 23, 59, 59, DateTimeKind.Utc);
            
            _logger.LogCritical($"[ARCHIVE-DELETE-WELLS] Force deleting wells older than: {deletionCutoff:yyyy-MM-dd HH:mm:ss} UTC");
            
            ResultObject result = new ResultObject();
            try
            {
                Task.Run(() =>
                {
                    result.Success = _sourceWellService.ForceDeleteWellsInSourecDB(deletionCutoff);
                });
                result.Success = true;
            }
            catch (Exception ex)
            {
                _logger.LogCritical(0, ex, $"Error encountered while attempting to force delete wells in active db with cutoff: {deletionCutoff:yyyy-MM-dd HH:mm:ss} UTC");
            }
            return Ok(result);
        }

        [HttpGet]
        [Route(ArchiveRouteConstants.ForceDeleteWellsFromArchiveDatabase)]
        public IActionResult ForceDeleteWellsFromArchiveDatabase()
        {
            _logger.LogCritical($"Archive -ForceDeleteWellsFromArchiveDatabase Called");
            ResultObject result = new ResultObject();
            try
            {
                Task.Run(() =>
                {
                    _targetWellService.ForceDeleteWellsFromArchiveDatabase();
                });
                result.Success = true;
            }
            catch (Exception ex)
            {
                _logger.LogCritical(0, ex, "Error encountered while attempting to force delete archive data");
            }
            return Ok(result);
        }
        [HttpGet]
        [Route(ArchiveRouteConstants.ForceDeleteObsReadingsInArchiveDatabase)]
        public IActionResult ForceDeleteObsReadingsInArchiveDatabase()
        {
            _logger.LogCritical($"Archive -ForceDeleteObsReadingsInArchiveDatabase Called");
            ResultObject result = new ResultObject();
            try
            {
                Task.Run(() =>
                {
                    _mxSTargetObservatoryService.ForceDeleteObsReadings();
                });
                result.Success = true;
            }
            catch (Exception ex)
            {
                _logger.LogCritical(0, ex, "Error encountered while attempting to force delete archive data");
            }
            return Ok(result);
        }

        [HttpGet]
        [Route(ArchiveRouteConstants.GetArchiveWell)]
        public IActionResult GetArchiveWell([FromQuery] Guid archiveWellId)
        {
            ResultObject<Well> result;

            try
            {
                result  = _targetWellService.GetArchiveWell(archiveWellId);
                if(result != null && result.Success)
                {
                    byte[] data = GZipCompression.SerializeAndCompress(result.Data);
                    return Ok(data);
                }
                _logger.LogCritical($"Archive -Error on GetArchiveWell : {result?.Message}");
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Exception occured in GetArchiveWell");
                return BadRequest(new ResultObject<Well>().AddException(ex));
            }
        }

        [HttpGet]
        [Route(ArchiveRouteConstants.GetArchiveWellList)]
        public IActionResult GetArchiveWellList()
        {
            ResultObject<List<Well>> result;

            try
            {
                result = _targetWellService.GetArchiveWells();
                if (result != null && result.Success)
                {
                    return Ok(result);
                }
                _logger.LogCritical($"Archive -Error on GetArchiveWellList : {result?.Message}");
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Exception occured in GetArchiveWellList");
                return BadRequest(new ResultObject<Well>().AddException(ex));
            }
        }

        [HttpGet]
        [Route(ArchiveRouteConstants.GetArchiveWellCount)]
        public IActionResult GetArchiveWellCount()
        {
            ResultObject<int> result;

            try
            {
                result = _targetWellService.GetArchiveWellCount();
                if (result != null && result.Success)
                {
                    return Ok(result);
                }
                _logger.LogCritical($"Archive - Error on GetArchiveWellCount : {result?.Message}");
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Exception occured in GetArchiveWellCount");
                return BadRequest(new ResultObject<int>().AddException(ex));
            }
        }

        [HttpGet]
        [Route(ArchiveRouteConstants.MoveWellFromArchiveDbToMainDb)]
        public IActionResult MoveWellFromArchiveDbToMainDb(Guid wellId)
        {
            _logger.LogCritical($"[API-MoveWell] REQUEST RECEIVED - WellId: {wellId}, Timestamp: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss.fff} UTC");
            Stopwatch apiStopwatch = Stopwatch.StartNew();
            
            ResultObject<bool> result = new ResultObject<bool>();
            try
            {
                result = _sourceWellService.MoveWellFromArchiveDbToMainDb(wellId);
                
                apiStopwatch.Stop();
                _logger.LogCritical($"[API-MoveWell] RESPONSE - Success: {result.Success}, Data: {result.Data}, Time: {apiStopwatch.ElapsedMilliseconds}ms, WellId: {wellId}");
                
                if (!result.Success && !string.IsNullOrEmpty(result.Message))
                {
                    _logger.LogCritical($"[API-MoveWell] ERROR - WellId: {wellId}, Message: {result.Message}");
                }
                
                return Ok(result);
            }
            catch (Exception ex)
            {
                apiStopwatch.Stop();
                result.AddException(ex);
                _logger.LogCritical(ex, $"[API-MoveWell] EXCEPTION - Time: {apiStopwatch.ElapsedMilliseconds}ms, WellId: {wellId}, ExceptionType: {ex.GetType().Name}, Message: {ex.Message}");
                
                if (ex.InnerException != null)
                {
                    _logger.LogCritical($"[API-MoveWell] INNER EXCEPTION - Type: {ex.InnerException.GetType().Name}, Message: {ex.InnerException.Message}");
                }
            }
            
            return BadRequest(result);
        }
    }
}
