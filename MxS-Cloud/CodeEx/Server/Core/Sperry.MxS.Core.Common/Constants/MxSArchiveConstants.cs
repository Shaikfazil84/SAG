using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Constants
{
    public  class MxSArchiveConstants
    {
        public const string SyncObservatoryDataFromOriginalToarchive = "archive/SyncObservatoryDataFromOriginalToarchive";
        public const string MoveWellFromOriginalToArchive = "archive/MoveWellFromOriginalToArchive";
        public const string SyncWellsFromMainDBToArchive = "archive/SyncWellsFromMainDBToArchive";
        public const string CheckArchiveServerVersion = "archive/CheckArchiveServerVersion";
        public const string DeleteOBSReadingsDataInOriginal = "archive/DeleteOBSReadingsDataInOriginal";
        public const string DeleteWellsInActiveDatabase = "archive/DeleteWellsInActiveDatabase";
        public const string DeleteWellsInArchiveDatabase = "archive/DeleteWellsInArchiveDatabase";
        public const string DeleteObsReadingsInArchive = "archive/DeleteObsReadingsInArchive";
        public const string GetArchiveWell = "archive/GetArchiveWell";
        public const string GetArchiveWellList = "archive/GetArchiveWellList";
        public const string GetArchiveWellCount = "archive/GetArchiveWellCount";
        public const string SaveArchiveWell = "archive/SaveArchiveWellToMainDB";
    }
}
