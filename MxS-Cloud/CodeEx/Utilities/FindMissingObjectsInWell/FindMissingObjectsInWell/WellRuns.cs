
using Sperry.MxS.Core.Common.Models;

namespace FindMissingObjectsInWell
{
    public class WellRuns
    {
        public List<Run> GetNewRunsToAdd(List<Run> sourceRuns, List<Run> targetRuns)
        {
            return targetRuns.Where(target => !sourceRuns.Any(source => source.Id == target.Id)).ToList();
        }
        public List<Run> GetRunsToDelete(List<Run> sourceRuns, List<Run> targetRuns)
        {
            return sourceRuns.Where(source => !targetRuns.Any(target => target.Id == source.Id)).ToList();
        }
    }
}
