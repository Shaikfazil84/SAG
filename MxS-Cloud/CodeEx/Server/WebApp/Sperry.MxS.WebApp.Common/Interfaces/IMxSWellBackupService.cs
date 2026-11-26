using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Common.Interfaces
{
    public interface IMxSWellBackupService
    {
        ResultObject<bool> SaveWellForBackup(SaveUndoPayload saveUndoPayload);
        ResultObject<List<WellDetailsBackup>> GetWellBackupDetails(Guid id);
        ResultObject<List<WellBackup>> GetAllWellBackups();
        ResultObject<bool> SaveBackupWellToMain(string accessToken, Guid detailId, Guid wellId);
    }
}
