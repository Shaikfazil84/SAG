using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Interfaces
{
    public  interface ITargetWellService
    {
        bool SaveSourceWellDataToTargetDatabase(Well well);

        bool ForceDeleteWellsFromArchiveDatabase();

        ResultObject<Well> GetArchiveWell(Guid archiveWellId);

        ResultObject<List<Well>> GetArchiveWells();

        ResultObject<int> GetArchiveWellCount();
    }
}
