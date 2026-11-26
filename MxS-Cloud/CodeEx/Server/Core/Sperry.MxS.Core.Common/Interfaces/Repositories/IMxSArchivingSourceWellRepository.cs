using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Interfaces.Repositories
{
    public interface IMxSArchivingSourceWellRepository
    {
        Well GetWellWithIncludes(DateTime cutOffDateTime, List<Guid> failedWellIds = null);
        Well GetWellById(Guid wellId);
        bool DeleteWellInSourceDatabse(Well well);
        bool ForceDeleteWellsInSourceDB(DateTime cutOffDateTime);
        bool SaveArchiveWellToMainDB(Well well);
        int GetWellCountForArchiving(DateTime cutOffDateTime);
    }
}
