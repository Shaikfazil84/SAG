
using Sperry.MxS.Core.Common.Models.Odisseus;

namespace FindMissingObjectsInWell
{
    public class WellOdisseusToolCodeSection
    {
        public List<OdisseusToolCodeSection> GetNewOdisseusToolCodeSectionToAdd(List<OdisseusToolCodeSection> sourceOdisseusToolCodeSection, List<OdisseusToolCodeSection> targetOdisseusToolCodeSection)
        {
            return targetOdisseusToolCodeSection.Where(target => !sourceOdisseusToolCodeSection.Any(source => source.Id == target.Id)).ToList();
        }
        public List<OdisseusToolCodeSection> GetOdisseusToolCodeSectionToDelete(List<OdisseusToolCodeSection> sourceOdisseusToolCodeSection, List<OdisseusToolCodeSection> targetOdisseusToolCodeSection)
        {
            return sourceOdisseusToolCodeSection.Where(source => !targetOdisseusToolCodeSection.Any(target => target.Id == source.Id)).ToList();
        }
    }
}
