using System.ComponentModel;

namespace Sperry.MxS.CoordSys.Common.Enums
{
    public enum MxSOperatorsEnum
    {
        [Description("==")]
        Equals,
        [Description("<>")]
        NotEquals,
        [Description("<=")]
        LessThanEqual,
        [Description(">=")]
        GreaterThanEqual,
        [Description("<")]
        Lesser,
        [Description(">")]
        Greater,
        [Description("Contains")]
        Contains,
        [Description("NotContains")]
        NotContains,
    }
}
