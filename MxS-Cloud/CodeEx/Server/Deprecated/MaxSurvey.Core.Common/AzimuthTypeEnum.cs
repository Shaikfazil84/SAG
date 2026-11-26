using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Core.Common.Enums
{
    [DataContract]
    public enum AzimuthTypeEnum
    {
        [EnumMember]
        [Description("Short Collar")]
        ShortCollar = 0,
        [EnumMember]
        [Description("Long Collar")]
        LongCollar = 1,
        [EnumMember]
        [Description("NA")]
        NA = 2
    }
}