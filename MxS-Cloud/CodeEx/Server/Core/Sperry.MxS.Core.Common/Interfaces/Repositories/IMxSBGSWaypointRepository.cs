using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Interfaces.Repositories
{
    public interface IMxSBGSWaypointRepository
    {
        List<BGSWaypoint> GetAllBGSWaypoint();

        List<BGSWaypoint> GetBGSWaypoint(Guid bgsWaypointSummaryId);

        bool AddBgsWaypointsSummary(BGSWaypointsSummary bgsWaypointsSummary);

        List<BGSWaypointsSummary> GetAllBGSWaypointSummary();
    }

}
