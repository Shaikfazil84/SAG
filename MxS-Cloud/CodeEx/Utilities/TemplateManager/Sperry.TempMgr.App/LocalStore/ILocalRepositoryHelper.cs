using System;
using System.Collections.Generic;

using MaxSurvey.Core.Infrastructure.Models.Odisseus;
using MaxSurvey.Core.Infrastructure.Models;

namespace Sperry.TempMgr.App.LocalStore
{
    public interface ILocalRepositoryHelper
    {
        void DeleteLocalWell(string wellName);
        string PersistWellToLocalFile(Well dataToPersist);

        Well ReadWellFromFile(Guid id);
        List<Well> ReadAllWellSummaries();
        List<OdisseusToolCode> ReadAllToolCodeFiles();
        List<OdisseusToolCodeParams> GetAllToolCodeParamsByToolCodeId(Guid toolCodeId);

    }
}
