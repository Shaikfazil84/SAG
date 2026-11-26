using System.ComponentModel;
using System.Runtime.Serialization;

namespace Sperry.MxS.Core.Common.Enums
{
    public enum MxSToolTypeOptions
    {
        DM,

        PCD,

        PCDC,

        [Description("PCD-P4M")]
        PCD_P4M = 3,

        [Description("PM-III")]
        PM_III = 4,

        [Description("Not Available")]
        NotAvailable = 5,

        [Description("BaseStar")]
        BaseStar = 6,

        [Description("ICruise")]
        iCruise = 7
    }
}
