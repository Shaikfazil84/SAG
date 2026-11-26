using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Interfaces.Repositories
{
    public interface IMxSArchivingTargetWellRepository
    {
        bool SaveSourceWellDataToTargetDatabase(Well well);

        Well GetWellFromArchiveDatabase(Guid wellId, DateTime? cutOffDateTime = null, List<Guid> failedWellIds = null);

        bool DeleteWellInTargetDatabse(Well well);

        bool ForceDeleteWellsInArchive(DateTime cutOffDateTime);

        List<Well> GetArchiveWells();

        int GetArchiveWellCount();

        bool WellExistsInArchive(Guid wellId, string insiteWellId = null);
    }
}
