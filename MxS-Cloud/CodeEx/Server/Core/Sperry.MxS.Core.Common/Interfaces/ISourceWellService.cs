using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Interfaces
{
    public interface ISourceWellService
    {
        Well GetSourceWellMainDBToArchive(Guid wellId);
        Well GetSourceWell(DateTime cutoffDate, List<Guid> failedWellIds);
        bool DeleteWellAfterComparedInSourceDB(Well well);
        bool ForceDeleteWellsInSourecDB(DateTime cutoffDate);
        ResultObject<bool> MoveWellFromArchiveDbToMainDb(Guid wellId);
        int GetWellCountForArchiving(DateTime cutoffDate);
    }

}
