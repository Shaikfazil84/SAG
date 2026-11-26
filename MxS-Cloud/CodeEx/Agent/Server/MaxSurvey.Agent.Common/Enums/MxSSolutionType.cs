using System.ComponentModel;
using System.Runtime.Serialization;

namespace MaxSurvey.Agent.Common.Enums
{
    public enum MxSSolutionType
    {
        
        [Description("SC")]
        ShortCollar = 0,
        
        [Description("LC")]
        LongCollar = 1,
        
        Cazandra = 2
    }
}
