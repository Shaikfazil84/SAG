using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.ObservatoryService.Common.Interface.Services
{
    public interface IMxSBGSWaypointServerService
    {
        ResultObject<List<BGSWebsiteInfo>> GetBgsWebsiteInfo();
    }
}
