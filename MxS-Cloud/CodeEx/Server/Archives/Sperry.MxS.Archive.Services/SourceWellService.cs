using DocumentFormat.OpenXml.Drawing;
using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Repository;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Archive.Services
{
    public class SourceWellService : ISourceWellService
    {
        private IMxSArchivingSourceWellRepository _mxSArchivingSourceWellRepository;
        private IMxSArchivingTargetWellRepository _mxSArchivingTargetWellRepository;
        private ILogger _logger;
        
        public SourceWellService(IMxSArchivingSourceWellRepository mxSArchivingSourceObsRepository, ILoggerFactory loggerFactory, IMxSArchivingTargetWellRepository mxSArchivingTargetWellRepository)
        {
            _mxSArchivingSourceWellRepository = mxSArchivingSourceObsRepository;
            _logger = loggerFactory.CreateLogger<SourceWellService>();
            _mxSArchivingTargetWellRepository = mxSArchivingTargetWellRepository;
        }
        
        public Well GetSourceWell(DateTime cutoffDate, List<Guid> failedWellIds)
        {
            try
            {
                _logger.LogCritical($"[GetSourceWell] Using cutoff date: {cutoffDate:yyyy-MM-dd HH:mm:ss} UTC");
                return _mxSArchivingSourceWellRepository.GetWellWithIncludes(cutoffDate, failedWellIds);
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, $"Exception While getting the well from source database");
            }
            return null;
        }
        
        public int GetWellCountForArchiving(DateTime cutoffDate)
        {
            try
            {
                int count = _mxSArchivingSourceWellRepository.GetWellCountForArchiving(cutoffDate);
                _logger.LogCritical($"[GetWellCountForArchiving] CutoffDate: {cutoffDate:yyyy-MM-dd HH:mm:ss} UTC, WellCount: {count}");
                return count;
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Exception while getting well count for archiving");
            }
            return 0;
        }
        
        public Well GetSourceWellMainDBToArchive(Guid wellId)
        {
            try
            {
                _logger.LogInformation($"Getting well from source database - WellId: {wellId}");
                return _mxSArchivingSourceWellRepository.GetWellById(wellId);
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, $"Exception while getting well {wellId} from source database");
            }
            return null;
        }
        public bool DeleteWellAfterComparedInSourceDB(Well well)
        {
            bool isDeleted = false;
            try
            {
                isDeleted = _mxSArchivingSourceWellRepository.DeleteWellInSourceDatabse(well);
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"Exception While Deleting  the well in source database");
            }
            return isDeleted;
        }

        public bool ForceDeleteWellsInSourecDB(DateTime cutoffDate)
        {
            bool result = false;
            try
            {
                _logger.LogCritical($"[ForceDeleteWells] Starting force delete with cutoff: {cutoffDate:yyyy-MM-dd HH:mm:ss} UTC");
                result = _mxSArchivingSourceWellRepository.ForceDeleteWellsInSourceDB(cutoffDate);
                _logger.LogCritical($"[ForceDeleteWells] Completed - Success: {result}");
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, $"Exception while deleting wells older than {cutoffDate:yyyy-MM-dd HH:mm:ss} UTC in source database");
                throw;
            }
            return result;
        }

        public ResultObject<bool> MoveWellFromArchiveDbToMainDb(Guid wellId)
        {
            _logger.LogCritical($"[MoveWell] START - WellId: {wellId}");
            Stopwatch sw = Stopwatch.StartNew();
            
            ResultObject<bool> result = new ResultObject<bool>();
            try
            {
                Well archiveWell = _mxSArchivingTargetWellRepository.GetWellFromArchiveDatabase(wellId);
                if (archiveWell != null)
                {
                    bool saveResult = _mxSArchivingSourceWellRepository.SaveArchiveWellToMainDB(archiveWell);
                    if (!saveResult)
                    {
                        result.Success = false;
                        _logger.LogCritical($"[MoveWell] SAVE FAILED - WellId: {wellId}");
                    }
                    else
                    {
                        if (_mxSArchivingTargetWellRepository.DeleteWellInTargetDatabse(archiveWell)) ;
                        {
                            result.Success = true;
                        sw.Stop();
                        _logger.LogCritical($"[MoveWell] END - WellId: {wellId}, Time: {sw.ElapsedMilliseconds}ms");
                        }
                    }
                }
                else
                {
                    result.Success = false;
                    _logger.LogCritical($"[MoveWell] NOT FOUND - WellId: {wellId}");
                }
            }
            catch (Exception ex)
            {
                sw.Stop();
                _logger.LogCritical(ex, $"[MoveWell] ERROR - WellId: {wellId}, Time: {sw.ElapsedMilliseconds}ms, Exception: {ex.Message}");
            }
            return result;
        }
    }
}
