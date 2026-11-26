using Halliburton.INSITE.ClassAdi;

namespace Sperry.SurveyCombiner.ADI.Processor.Common.Interfaces
{
    public interface IAdiUnitStateManager
    {
        AdiUnitClass GetUnitClass(string variableName);
    }
}
