using Sperry.MxS.DataProvider.Common.Interfaces;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;

namespace Sperry.MxS.DataProvider.Services
{
    public class MxSBGSWaypointService : IMxSBGSWaypointService
    {
        private readonly IMxSBGSWaypointRepository _bGSWaypointRepository;
        public MxSBGSWaypointService(IMxSBGSWaypointRepository bGSWaypointRepository)
        {
            _bGSWaypointRepository = bGSWaypointRepository;
        }
        public ResultObject<List<BGSWaypoint>> GetBgsWaypoints(Guid bgsWaypointSummaryId)
        {
            ResultObject<List<BGSWaypoint>> result = new ResultObject<List<BGSWaypoint>>();
            result.Data = _bGSWaypointRepository.GetBGSWaypoint(bgsWaypointSummaryId);
            if (result.Data != null)
            {
                return result;
            }
            else
            {
                string message = $"No BGS Waypoints were found for BGS Waypoint Summary Id {bgsWaypointSummaryId} ";
                result.AddError(message);
            }
            return result;
        }

        public ResultObject<List<BGSWaypointsSummary>> GetBgsWaypointsSummaries()
        {
            ResultObject<List<BGSWaypointsSummary>> result = new ResultObject<List<BGSWaypointsSummary>>();
            List<BGSWaypointsSummary> bgsData = _bGSWaypointRepository.GetAllBGSWaypointSummary();

            // Commented by Sandeep Related to State
            //if (bgsData.Any())
            //{
            //    foreach (var bgsWaypointsSummary in bgsData)
            //    {
            //        bgsWaypointsSummary.ResetState();
            //    }
            //}


            if (bgsData.Count == 0)
            {
                string message = $"BGSWaypointSummaries was not found";
                result.AddError(message);
            }
            else
            {
                result.Data = bgsData;
            }
            return result;
        }

        public ResultObject<BGSWaypointsSummary> AddBgsWaypointsSummary(BGSWaypointsSummary bgsWaypointsSummary)
        {
            ResultObject<BGSWaypointsSummary> result = new ResultObject<BGSWaypointsSummary>();
            _bGSWaypointRepository.AddBgsWaypointsSummary(bgsWaypointsSummary);
            if (bgsWaypointsSummary != null)
            {
                result.Data = bgsWaypointsSummary;

            }
            else
            {
                string message = "BgsWayPoints are not found";
                result.AddError(message);
            }
            return result;
        }
    }
}
