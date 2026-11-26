
using Sperry.MxS.Core.Common.Models;

namespace FindMissingObjectsInWell
{
    public class WellUncertainty
    {
        public List<Uncertainty> GetNewUncertaintyToAdd(List<Uncertainty> sourceUncertainty, List<Uncertainty> targetUncertainty)
        {
            return targetUncertainty.Where(target => !sourceUncertainty.Any(source => source.Id == target.Id)).ToList();
        }
        public List<Uncertainty> GetUncertaintyToDelete(List<Uncertainty> sourceUncertainty, List<Uncertainty> targetUncertainty)
        {
            return sourceUncertainty.Where(source => !targetUncertainty.Any(target => target.Id == source.Id)).ToList();
        }
    }
}
