using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.MxS.Core.Common.Requests;

namespace Sperry.MxS.WebApp.Common.Interfaces
{
    public interface IMxSBGSWaypointService
    {
        ResultObject<List<BGSWaypointsSummary>> GetBgsWaypointsSummaries(string accessToken);

        ResultObject<BGSWaypointsSummary> AddBgsWaypointsSummary(string accessToken, BGSWaypointsSummary bgsWaypointsSummary);

        ResultObject<List<BGSWaypoint>> GetBgsWaypoints(string accessToken, Guid bgsWaypointSummaryToken);

        Task<ResultObject<List<string>>> GetWaypointsFileNamesFromWebsite(string accessToken, Guid websiteId);

        Task<ResultObject<string>> GetWaypointsFromWebsite(string accessToken, Guid websiteId, string filename);
    }
}
