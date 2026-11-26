using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.ObservatoryService.Common.Interface.Repositories
{
    public interface IMxSBGSWaypointServerServiceRepository
    {
        List<BGSWebsiteInfo> GetAllBgsWebsiteInfo();
    }
}
