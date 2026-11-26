using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.DataProvider.Common.Interfaces
{
    public interface IMxSBGSWaypointService
    {
        ResultObject<List<BGSWaypoint>> GetBgsWaypoints(Guid bgsWaypointSummaryToken);
 
        ResultObject<List<BGSWaypointsSummary>> GetBgsWaypointsSummaries();

        ResultObject<BGSWaypointsSummary> AddBgsWaypointsSummary(BGSWaypointsSummary bgsWaypointsSummary);
    }
}
