using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.DataProvider.Common.Interfaces.ASA
{
    public interface IMxSASAParameter
    {
        List<AutoCompleteEntry> AutoCompleteOptions { get; }

        PropertyInfo GetParameterPropertyInfo(string key);

        Type GetParameterType(string key);

        List<string> GetValidParameters();

        List<string> GetParametersFromExpression(string expression);

        MxSFormatType GetParameterFormatType(string key);

        string GetUnitnameFromExpressionParameter(string expression, MxSUnitSystemEnum unitSystem);

        MxSFormatType GetFormatTypeFromExpressionParameter(string expression);

    }
}
