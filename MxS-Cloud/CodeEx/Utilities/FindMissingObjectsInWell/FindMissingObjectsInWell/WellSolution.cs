
using Sperry.MxS.Core.Common.Models;

namespace FindMissingObjectsInWell
{
    public class WellSolution
    {
        public List<Solution> GetNewSolutionsToAdd(List<Solution> sourceSolutions, List<Solution> targetSolutions)
        {
            return targetSolutions.Where(target => !sourceSolutions.Any(source => source.Id == target.Id)).ToList();
        }
        public List<Solution> GetSolutionsToDelete(List<Solution> sourceSolutions, List<Solution> targetSolutions)
        {
            return sourceSolutions.Where(source => !targetSolutions.Any(target => target.Id == source.Id)).ToList();
        }
    }
}
