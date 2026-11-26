using Halliburton.Core.Units.Models;

namespace Halliburton.Core.Units.Interfaces
{
    public interface IUnitManager
    {
        MeasurementClassInformation? GetMeasurementClass(string measurementClassName);
        
        MeasurementClassInformation? GetMeasurementClassByUnitType(string unitType);
        
        List<MeasurementClassInformation>? GetMeasurementClasses();
        
        string GetMeasurementClassNameByUnitType(string unitType);
        
        List<string> GetMeasurementClassNames();
        
        List<string> GetMeasurementClassNamesByUnitOption(string unitOption);
        
        UnitInformation? GetUnitByShortName(string unitTypeName, string unitShortName);
        
        List<UnitInformation>? GetUnitInformationListByClassName(string measurementClassName);
        
        List<UnitInformation>? GetUnitInformationListByUnitType(string unitTypeName);
        
        UnitTypeInformation? GetUnitType(string unitTypeName);
        
        List<string> GetUnitTypeNames();
        
        List<string> GetUnitTypeNamesByClass(string measurementClassName);
        
        object? UomConvert(UomConvertRequest request, out string errorMessage);
    }
}