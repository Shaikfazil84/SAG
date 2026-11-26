using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Utilities
{
    namespace MaxSurvey.Core.Infrastructure.Utilities
    {
        public class TypeSerializationBinder : SerializationBinder
        {
            public override Type BindToType(string assemblyName, string typeName)
            {
                if (typeName.IndexOf("MaxSurvey.SharedLibraries.", StringComparison.OrdinalIgnoreCase) > -1)
                {
                    string input1 = assemblyName;
                    string input2 = typeName;
                    string pattern = @", Version=\d+(\.\d+)*";
                    string modAssemblyName = Regex.Replace(input1, pattern, "");
                    string modTypeName = Regex.Replace(input2, pattern, "");

                    return Type.GetType(string.Format("{0}, {1}", modTypeName.Replace(".SharedLibraries.", ".Core."), modAssemblyName.Replace(".SharedLibraries.", ".Core.")));
                }

                return Type.GetType($"{typeName}, {assemblyName}");
            }
        }
    }
}
