
using Sperry.MxS.Core.Common.Models;

namespace FindMissingObjectsInWell
{
    public class WellWaypoints
    {
        public List<Waypoint> GetNewWaypointsToAdd(List<Waypoint> sourceWaypoints, List<Waypoint> targetWaypoints)
        {
            return targetWaypoints.Where(target => !sourceWaypoints.Any(source => source.Id == target.Id)).ToList();
        }
        public List<Waypoint> GetWaypointsToDelete(List<Waypoint> sourceWaypoints, List<Waypoint> targetWaypoints)
        {
            return sourceWaypoints.Where(source => !targetWaypoints.Any(target => target.Id == source.Id)).ToList();
        }
    }
}
