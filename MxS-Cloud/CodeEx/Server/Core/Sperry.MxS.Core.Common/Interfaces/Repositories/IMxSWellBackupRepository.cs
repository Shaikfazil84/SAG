using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Interfaces.Repositories
{
    public  interface IMxSWellBackupRepository
    {
        bool SaveWellToBackupDB(SaveUndoPayload undoPayload);

        List<WellDetailsBackup> GetWellDetailsBackups(Guid wellId);

        List<WellBackup> GetAllWellBackups();
        bool SaveBackupWellToMain(Guid detailId);
    }
}
