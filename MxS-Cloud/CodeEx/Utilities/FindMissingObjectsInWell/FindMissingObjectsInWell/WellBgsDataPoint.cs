
using Sperry.MxS.Core.Common.Models;

namespace FindMissingObjectsInWell
{
    public class WellBgsDataPoint
    {
        public List<BGSDataPoint> GetNewBgsDataPointToAdd(List<BGSDataPoint> sourceBgsDataPoint, List<BGSDataPoint> targetBgsDataPoint)
        {
            return targetBgsDataPoint.Where(target => !sourceBgsDataPoint.Any(source => source.Id == target.Id)).ToList();
        }
        public List<BGSDataPoint> GetBgsDataPointToDelete(List<BGSDataPoint> sourceBgsDataPoint, List<BGSDataPoint> targetBgsDataPoint)
        {
            return sourceBgsDataPoint.Where(source => !targetBgsDataPoint.Any(target => target.Id == source.Id)).ToList();
        }
    }
}
