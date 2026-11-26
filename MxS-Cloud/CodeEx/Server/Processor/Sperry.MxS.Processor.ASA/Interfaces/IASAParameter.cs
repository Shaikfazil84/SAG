using System;
using System.Collections.ObjectModel;
using System.Reflection;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Enums;

namespace Sperry.MxS.Processor.ASA.Interfaces
{
    public interface IASAParameter
    {
        PropertyInfo GetParameterPropertyInfo(string key);
        
        Type GetParameterType(string key);
        
        ObservableCollection<AutoCompleteEntry> AutoCompleteOptions { get; }
        
        List<string> GetValidParameters();
        
        List<string> GetParametersFromExpression(string expression);
        
        MxSFormatType GetParameterFormatType(string key);
        
        string GetUnitnameFromExpressionParameter(string expression, MxSUnitSystemEnum unitSystem);
        
        MxSFormatType GetFormatTypeFromExpressionParameter(string expression);
        
        string EquationToUnitConverter(EquationUnit equationUnit);
    }
}
