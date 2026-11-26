using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Comms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Repository
{
    public class MxSWellBackupRepository : IMxSWellBackupRepository
    {
        private readonly ILogger _logger;
        private readonly MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo;

        public MxSWellBackupRepository(ILoggerFactory loggerFactory, MxSDatabaseConnectionInfo mxSDatabaseConnectionInfo)
        {
            _logger = loggerFactory.CreateLogger<MxSWellBackupRepository>();
            _mxSDatabaseConnectionInfo = mxSDatabaseConnectionInfo;
        }

        public bool SaveWellToBackupDB(SaveUndoPayload undoPayload)
        {
            try
            {
                using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                {
                    bool wellExists = context.WellBackup.Any(w => w.WellId == undoPayload.WellId);
                    if (!wellExists)
                    {
                        WellBackup newWell = new WellBackup
                        {
                            WellId = undoPayload.WellId,
                            WellName = undoPayload.WellName,
                            InsiteWellId = undoPayload.InsiteWellId,
                            Wells = new List<WellDetailsBackup>
                            {
                                CreateWellDetailsBackup(undoPayload)
                            }
                        };
                        context.WellBackup.Add(newWell);
                    }
                    else
                    {
                        var newWellDetails = CreateWellDetailsBackup(undoPayload);
                        context.WellDetailsBackup.Add(newWellDetails);
                    }
                    return context.SaveChanges() > 0;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        private WellDetailsBackup CreateWellDetailsBackup(SaveUndoPayload undoPayload)
        {
            return new WellDetailsBackup
            {
                DetailId = Guid.NewGuid(),
                WellId = undoPayload.WellId,
                LastUpdated = undoPayload.LastUpdated,
                LastUpdatedBy = undoPayload.LoggedInUser,
                WellData = undoPayload.WellData
            };
        }

        public List<WellBackup> GetAllWellBackups()
        {
            List<WellBackup> wellBackups = new List<WellBackup>();
            try
            {
                using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                {
                    wellBackups = context.WellBackup.ToList();
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical(0, ex, "Error on getting the WellBackups");
            }
            return wellBackups;
        }

        public List<WellDetailsBackup> GetWellDetailsBackups(Guid wellId)
        {
            List<WellDetailsBackup> wellDetailsBackups = new List<WellDetailsBackup>();
            try
            {
                using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                {
                    wellDetailsBackups = context.WellDetailsBackup.Where(well => well.WellId == wellId).ToList();
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical(0, ex, "Error on getting the wellDetailsBackups ");
            }
            return wellDetailsBackups;
        }

        public bool SaveBackupWellToMain(Guid detailId)
        {
            try
            {
                using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                {
                    WellDetailsBackup wellDetailsBackup = context.WellDetailsBackup.Where(well => well.DetailId == detailId).FirstOrDefault();
                    if (wellDetailsBackup != null)
                    {
                        Well well = GZipCompression.DecompressAndDeserialize<Well>(wellDetailsBackup.WellData);
                        context.Well.Add(well);
                        int rowsAffected = context.SaveChanges();
                        if (rowsAffected > 0)
                        {
                            return true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical(0, ex, "Error on Saving the well to Main Table");
            }
            return false;
        }

        private List<WellDetailsBackup> GetWellDetailsBackupsID(Guid wellBackupId)
        {
            List<WellDetailsBackup> wellDetailsBackups = new List<WellDetailsBackup>();
            try
            {
                using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                {
                    wellDetailsBackups = context.WellDetailsBackup.Where(w => w.WellId == wellBackupId).ToList();
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"Error while retrieving the  wells: {ex.Message}", ex);
            }
            return wellDetailsBackups;
        }


        private List<WellDetailsBackup> GetWellDetailsBackups()
        {
            List<WellDetailsBackup> wellDetailsBackups = new List<WellDetailsBackup>();
            try
            {
                using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                {
                    wellDetailsBackups = context.WellDetailsBackup.ToList();
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical($"Error while retrieving the  wells: {ex.Message}", ex);
            }
            return wellDetailsBackups;
        }
    }
}
