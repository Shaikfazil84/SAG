using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Constants.Routes
{
    public static class ArchiveRouteConstants
    {
        public const string BaseUrl = "api/v1";

        public const string SyncObservatoryDataFromOriginalToarchive = "archive/SyncObservatoryDataFromOriginalToarchive";

        public const string VersionUrl = "serverversion";

        public const string DeleteArchiveData = "DeleteArchiveData";

        public const string SyncWellsDataToArchive = "SyncWellsDataToArchive";

        public const string MoveWellFromOriginalToArchive = "archive/MoveWellFromOriginalToArchive";

        public const string DeleteWellsInArchiveDB = "ForceDeleteWellsFromArchiveDatabase";

        public const string DeleteObsReadingsInArchive = "ForceDeleteObsReadingsInArchiveDatabase";

        public const string GetArchiveWell = "GetArchiveWell";

        public const string GetArchiveWellList = "GetArchiveWellList";

        public const string GetArchiveWellCount = "GetArchiveWellCount";

        public const string SaveArchiveWell = "MoveWellFromArchiveDbToMainDb";

        public const string ForceDeleteWellsFromSourceDatabase = "ForceDeleteWellsFromSourceDatabase";

        public const string ForceDeleteWellsFromArchiveDatabase = "ForceDeleteWellsFromArchiveDatabase";

        public const string ForceDeleteObsReadingsInArchiveDatabase = "ForceDeleteObsReadingsInArchiveDatabase";

        public const string MoveWellFromArchiveDbToMainDb = "MoveWellFromArchiveDbToMainDb";
    }
}
