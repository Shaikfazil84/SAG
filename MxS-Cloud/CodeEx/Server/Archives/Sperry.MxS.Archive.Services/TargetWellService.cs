using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Archive.Services
{
    public class TargetWellService : ITargetWellService
    {
        private ILogger _logger;
        private IMxSArchivingTargetWellRepository _mxSArchivingTargetWellRepository;
        
        public TargetWellService(IMxSArchivingTargetWellRepository mxSArchivingTargetWellRepository, ILoggerFactory loggerFactory)
        {
            _mxSArchivingTargetWellRepository = mxSArchivingTargetWellRepository;
            _logger = loggerFactory.CreateLogger<TargetWellService>();
        }

        public bool SaveSourceWellDataToTargetDatabase(Well originalWell)
        {
            bool isSaved = false;
            try
            {
                isSaved = _mxSArchivingTargetWellRepository.SaveSourceWellDataToTargetDatabase(originalWell);
                _logger.LogCritical($"[TargetWellService] SaveSourceWellDataToTargetDatabase - WellId: {originalWell?.Id}, WellName: '{originalWell?.Name}', Success: {isSaved}");
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, $"[TargetWellService] SaveSourceWellDataToTargetDatabase ERROR - WellId: {originalWell?.Id}, WellName: '{originalWell?.Name}', Error: {ex.Message}");
            }
            return isSaved;
        }

        public ResultObject<List<Well>> GetArchiveWells()
        {
            ResultObject<List<Well>> result = new ResultObject<List<Well>>();

            List<Well> archiveWellList =  _mxSArchivingTargetWellRepository.GetArchiveWells();

            if (archiveWellList != null && archiveWellList.Count > 0)
            {
                result.Data = archiveWellList;
            }
            else
            {
                result.AddError($"No Wells found in ArchiveDatabase");
            }
            return result;
        }

        public ResultObject<int> GetArchiveWellCount()
        {
            ResultObject<int> result = new ResultObject<int>();

            try
            {
                int count = _mxSArchivingTargetWellRepository.GetArchiveWellCount();
                result.Data = count;
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Exception occurred in GetArchiveWellCount");
                result.AddException(ex);
            }

            return result;
        }

        public ResultObject<Well> GetArchiveWell(Guid archiveWellId)
        {
            ResultObject<Well> result = new ResultObject<Well>();

            Well archiveWell = _mxSArchivingTargetWellRepository.GetWellFromArchiveDatabase(archiveWellId);

            if (archiveWell != null)
            {
                result.Data = archiveWell;
            }
            else
            {
                result.AddError($"The Well with Id {archiveWellId} is not found");
            }
            return result;

        }

        public bool ForceDeleteWellsFromArchiveDatabase()
        {
            bool deleteSuccessFul =  false;
            try
            {
                DateTime cutOffDateTime = new DateTime(2023, 01, 01);
                deleteSuccessFul =  _mxSArchivingTargetWellRepository.ForceDeleteWellsInArchive(cutOffDateTime);
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"TargetWellService - { ex.Message}");
            }
            return deleteSuccessFul;
        }
    }
}
