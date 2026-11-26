using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Security;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Interfaces.Repositories
{
    public interface IMxSWellRepository
    {
        List<Well> GetWell(Expression<Func<Well, bool>> where);

        int GetWellCount();

        bool SaveWell(Well saveWell, MxSSaveCallerEnum saveCallerEnum = MxSSaveCallerEnum.Client, bool broadcastWellChange = true, bool isUpdateSurveys = false, bool isBroadcast = false);
        
        bool SaveWellFromTransfer(Well saveWell);

        bool UpdateWell(WellUpdates wellToUpdate);

        bool SaveWellOnly(Well saveWell, MxSSaveCallerEnum saveCallerEnum = MxSSaveCallerEnum.Client, bool broadcastWellChange = true, bool isBroadcast = false);

        Well GetWellInfo(Guid wellId);

        bool DeleteWell(Well well);
        
        List<Well> GetWells(Expression<Func<Well, bool>> where);
        
        Well? GetWellWithIncludes(Expression<Func<Well, bool>> where);
        ResultObject<List<AppUser>> GetAppUsersMappedToWell(Guid wellId);

        void InitializeDatabase();
    }
}
