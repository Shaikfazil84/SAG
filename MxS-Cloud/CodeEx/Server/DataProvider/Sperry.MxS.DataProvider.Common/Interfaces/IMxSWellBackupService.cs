using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.DataProvider.Common.Interfaces
{
    public  interface IMxSWellBackupService
    {
        ResultObject<bool> SaveWellForBackup(SaveUndoPayload payload);

        ResultObject<List<WellDetailsBackup>> GetAllWellDetailsBackups(Guid wellId);

        ResultObject<List<WellBackup>> GetAllWellBackups();
        ResultObject<bool> SaveBackupWellToMain(string userName, Guid DetailId, Guid wellId);
    }
}
