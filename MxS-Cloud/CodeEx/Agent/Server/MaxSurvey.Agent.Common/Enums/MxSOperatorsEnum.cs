using System.ComponentModel;

namespace MaxSurvey.Agent.Common.Enums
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
