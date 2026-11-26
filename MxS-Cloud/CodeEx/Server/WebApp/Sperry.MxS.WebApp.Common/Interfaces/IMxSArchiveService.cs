using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Common.Interfaces
{
    public interface IMxSArchiveService
    {
        ResultObject SyncObservatoryDataFromOriginalToarchive(DateTime cutoffDate);

        ResultObject MoveWellFromOriginalToArchive(Guid wellId);

        ResultObject<string> CheckVersion();

        ResultObject DeleteArchiveDataInOriginal(DateTime cutoffDate);

        ResultObject DeleteWellsInActiveDatabase(DateTime cutoffDate);

        ResultObject DeleteWellsInArchiveDatabase();

        ResultObject DeleteObsReadingsInArchive();

        ResultObject<byte[]> GetArchiveWell(Guid archiveWellId);

        ResultObject<List<Well>> GetArchiveWells();

        ResultObject<int> GetArchiveWellCount();

        ResultObject<bool> SaveArchiveWell(Guid wellId);

        ResultObject SyncWellsFromOriginalToArchive(DateTime cutoffDate);

    }
}
