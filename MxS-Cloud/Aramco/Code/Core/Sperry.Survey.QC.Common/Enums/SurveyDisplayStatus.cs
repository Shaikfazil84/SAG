using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Common.Enums
{
    public enum SurveyDisplayStatus : ushort
    {
        ArcSinAmbiguous,
        TriacOneSolution,
        TriacAmbiguous,
        TriacOneSolutionAbnormalCondition,
        TriacAmbiguousAbnormalCondition,
        TotallyUnknown,
        NearDueEastOrNearDueWest,
        FullSurveyDataNotDifferentFromLastFullSurveyData
    }
}
