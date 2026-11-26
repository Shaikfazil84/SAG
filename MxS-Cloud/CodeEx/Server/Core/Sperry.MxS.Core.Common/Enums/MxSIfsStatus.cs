using System.ComponentModel;

namespace Sperry.MxS.Core.Common.Enums
{
    public enum MxSIfsStatus
    {
        [Description("NA")]
        NA = 0,

        [Description("Unapproved")]
        Unapproved = 1,

        [Description("Approved")]
        Approved = 2,

        [Description("Stale")]
        Stale = 3
    }
}
