using Halliburton.INSITE.ClassAdi;
using Sperry.SurveyCombiner.ADI.Processor.Common.Interfaces;

namespace Sperry.SurveyCombiner.ADI.Processor.DataReader
{
    public class AdiUnitConverter : IAdiUnitConverter
    {
        private object _lock = new object();
        private readonly IAdiUnitStateManager _unitStateManager;

        public AdiUnitConverter(IAdiUnitStateManager unitStateManager) 
        {
            _unitStateManager = unitStateManager;
        }

        public string GetDisplayUnit(string variableName)
        {
            lock (_lock)
            {
                AdiUnitClass unitClass = _unitStateManager.GetUnitClass(variableName);
                if(unitClass != null)
                {
                    return unitClass.ShortName;
                }
                return "";
            }
        }
    }
}
