using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.DataProvider.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Sperry.MxS.DataProvider.Services
{
    public class MxSWellBackupService : IMxSWellBackupService
    {
        private readonly IMxSWellBackupRepository _mxSWellBackupRepository;
        private readonly ILogger _logger;
        private readonly IMxSWellService _mxSWellService;
        public MxSWellBackupService(IMxSWellBackupRepository mxSWellBackupRepository,ILoggerFactory loggerFactory, IMxSWellService mxSWellService)
        {
            _logger  = loggerFactory.CreateLogger<MxSWellBackupService>();
            _mxSWellBackupRepository = mxSWellBackupRepository;
            _mxSWellService = mxSWellService;
        }

        public ResultObject<bool> SaveWellForBackup(SaveUndoPayload payload)
        {
            var result = new ResultObject<bool>();
            try
            {
                result.Data = _mxSWellBackupRepository.SaveWellToBackupDB(payload);
                if (!result.Data)
                {
                    result.AddMessage("SaveWell Backup has failed");
                    result.Success = false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "An error occurred while saving the well for backup.");
            }
            return result;
        }


        public ResultObject<List<WellBackup>> GetAllWellBackups()
        {
            var result = new ResultObject<List<WellBackup>>();
            try
            {
                result.Data = _mxSWellBackupRepository.GetAllWellBackups();
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "An error occurred while retrieving all well backups.");
                result.Data = new List<WellBackup>(); 
                result.AddMessage("An error occurred while fetching the well backups.");
            }
            return result;
        }


        public ResultObject<List<WellDetailsBackup>> GetAllWellDetailsBackups(Guid wellId)
        {
            var result = new ResultObject<List<WellDetailsBackup>>();
            try
            {
                result.Data = _mxSWellBackupRepository.GetWellDetailsBackups(wellId);
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "An error occurred while retrieving well details backups for Well ID: {WellId}", wellId);
                result.Data = new List<WellDetailsBackup>(); // Ensure Data is always initialized
                result.AddMessage("An error occurred while fetching well details backups.");
            }
            return result;
        }

        public ResultObject<bool> SaveBackupWellToMain(string userName,Guid Detaild,Guid wellId)
        {
            var result = new ResultObject<bool>();
            try
            {
                if((_mxSWellService.DeleteWell(wellId, userName).Success == true))
                {
                    result.Data = _mxSWellBackupRepository.SaveBackupWellToMain(Detaild);
                    if (!result.Data)
                    {
                        result.Success = false;
                        result.AddMessage("Save Undo Operation Failed");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "An error occurred while performing the save undo operation");
            }
            return result;
        }
    }
}
