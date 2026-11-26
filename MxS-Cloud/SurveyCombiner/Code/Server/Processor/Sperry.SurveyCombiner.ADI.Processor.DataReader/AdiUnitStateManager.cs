using System.Collections.Generic;
using Halliburton.INSITE.ClassAdi;
using Sperry.SurveyCombiner.ADI.Processor.Common.Interfaces;

namespace Sperry.SurveyCombiner.ADI.Processor.DataReader
{
    public class AdiUnitStateManager : IAdiUnitStateManager
    {
        private readonly IAdiDBConnection _adiDBConnection;
        private Dictionary<string, AdiUnitClass> _variableNameToUnitClasses = new Dictionary<string, AdiUnitClass>();

        public AdiUnitStateManager(IAdiDBConnection adiDBConnection)
        {
            _adiDBConnection = adiDBConnection;
            _adiDBConnection.Intialize();
        }         

        public AdiUnitClass GetUnitClass(string variableName)
        {
            if (_adiDBConnection == null || !_adiDBConnection.IsConnected())
            {
                _variableNameToUnitClasses.Clear();
            }

            if (_variableNameToUnitClasses.ContainsKey(variableName))
            {
                return _variableNameToUnitClasses[variableName];
            }
            else
            {
                AdiVariable adiVar = new AdiVariable();
                if (_adiDBConnection.QueryVarInfo(variableName, adiVar))
                {
                    AdiUnitManager unitManager = _adiDBConnection.ADIConnection.UnitManager;
                    AdiUnitClass unitClass = unitManager.GetUnitClass(adiVar.UnitTypeName);
                    _variableNameToUnitClasses.Add(variableName, unitClass);
                    return unitClass;
                }
            }

            return null;
        }
    }
}
