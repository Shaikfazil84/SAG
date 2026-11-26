using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.WebApp.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Common.Interfaces
{
    public interface IMxSJobManagerService
    {
        void SaveWellJobManager(SaveWellPayload saveWellPayload, string saveCallerEnum, bool broadcastWellChange, string accessToken, Action<SaveWellPayload, string, bool, string> saveWellAction);

        void DeletedWells(Guid wellId);

        List<SaveWellInProgressData> GetSaveWellInProgressData();
    }
}
