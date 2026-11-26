using Sperry.MxS.Core.Common.Models.Surveys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Infrastructure.ModelsCompare
{
    public class PlanSurveyObjectsEqual
    {
        public static bool IsEqual(PlanSurvey newPlanSurvey, PlanSurvey oldPlanSurvey)
        {
            if (newPlanSurvey.SolutionId.Equals(oldPlanSurvey.SolutionId)
                && newPlanSurvey.Id.Equals(oldPlanSurvey.Id)
                && Math.Abs((newPlanSurvey.Depth) - (oldPlanSurvey.Depth)) <= 0.00001
                && Math.Abs((newPlanSurvey.MWDInclination ?? 0) - (oldPlanSurvey.MWDInclination ?? 0)) <= 0.00001
                && Math.Abs((newPlanSurvey.MWDShortCollar ?? 0) - (oldPlanSurvey.MWDShortCollar ?? 0)) <= 0.00001
                && ((newPlanSurvey.Deleted) && (oldPlanSurvey.Deleted))
                && Math.Abs((newPlanSurvey.NomBt ?? 0) - (oldPlanSurvey.NomBt ?? 0)) <= 0.00001
                && Math.Abs((newPlanSurvey.NomDeclination ?? 0) - (oldPlanSurvey.NomDeclination ?? 0)) <= 0.00001
                && Math.Abs((newPlanSurvey.NomGrid ?? 0) - (oldPlanSurvey.NomGrid ?? 0)) <= 0.00001
                && Math.Abs((newPlanSurvey.NomDip ?? 0) - (oldPlanSurvey.NomDip ?? 0)) <= 0.00001
                && Math.Abs((newPlanSurvey.AziErrorAzimuth ) - (oldPlanSurvey.AziErrorAzimuth )) <= 0.00001
                && Math.Abs((newPlanSurvey.AziErrorInclination ) - (oldPlanSurvey.AziErrorInclination )) <= 0.00001
                && Math.Abs((newPlanSurvey.AziErrorBe) - (oldPlanSurvey.AziErrorBe)) <= 0.00001
                && Math.Abs((newPlanSurvey.AziErrorDecle) - (oldPlanSurvey.AziErrorDecle)) <= 0.00001
                && Math.Abs((newPlanSurvey.AziErrorConve) - (oldPlanSurvey.AziErrorConve)) <= 0.00001
                && Math.Abs((newPlanSurvey.AziErrordDecle) - (oldPlanSurvey.AziErrordDecle)) <= 0.00001
                && Math.Abs((newPlanSurvey.AziErrorDipe) - (oldPlanSurvey.AziErrorDipe)) <= 0.00001
                && Math.Abs((newPlanSurvey.AziErrorAzimuthMagnetic) - (oldPlanSurvey.AziErrorAzimuthMagnetic)) <= 0.00001
                && Math.Abs((newPlanSurvey.SolInc ?? 0) - (oldPlanSurvey.SolInc ?? 0)) <= 0.00001
                && Math.Abs((newPlanSurvey.SolAzm ?? 0) - (oldPlanSurvey.SolAzm ?? 0)) <= 0.00001
                && (newPlanSurvey.RunNo ?? "").Equals(oldPlanSurvey.RunNo ?? "")
                )
            {
                return true;
            }
            return false;
        }
    }
}
