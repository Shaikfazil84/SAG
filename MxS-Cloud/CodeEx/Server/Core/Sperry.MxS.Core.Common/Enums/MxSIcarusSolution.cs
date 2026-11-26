using System.ComponentModel;
using System.Runtime.Serialization;

namespace Sperry.MxS.Core.Common.Enums
{
    public enum MxSIcarusSolution
    {
        [Description("(TFC)")]
        TFC = 0,
        [Description("(Trans)")]
        Trans = 1,
        [Description("(SFE)")]
        SFE = 2,
        [Description("(OSS)")]
        OSS = 3,
        [Description("(RAW)")]
        RAW = 4
    }
}
