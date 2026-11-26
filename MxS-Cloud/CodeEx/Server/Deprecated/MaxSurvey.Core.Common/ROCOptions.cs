using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Core.Common.Enums
{
    [DataContract]
    public enum ROCOptions
    {
        [EnumMember]
        Other,
        [EnumMember]
        Aberdeen,
        [EnumMember]
        Alaska,
        [EnumMember]
        Brazil,
        [EnumMember]
        Nisku,
        [EnumMember]
        Houston,
        [EnumMember]
        Norway,
        [EnumMember]
        PMR,
        [EnumMember]
        Russia,
        [EnumMember]
        UAE
    }
}
