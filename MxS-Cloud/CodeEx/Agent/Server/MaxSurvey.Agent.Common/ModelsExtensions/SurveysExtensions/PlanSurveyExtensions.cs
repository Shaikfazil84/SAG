using MaxSurvey.Agent.Common.Enums;
using MaxSurvey.Agent.Common.Models.ASA;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MaxSurvey.Agent.Common.Models.Surveys
{
    public static class PlanSurveyExtensions
    {
        public static CorrectedSurvey MapPlanSurveyToCorrectedSurvey(this PlanSurvey planSurvey)
        {
            return new CorrectedSurvey()
            {
                DateTime = planSurvey.DateTime,
                Depth = planSurvey.Depth,
                MWDInclination = planSurvey.MWDInclination,
                MWDShortCollar = planSurvey.MWDShortCollar,
                AziErrorAzimuth = planSurvey.AziErrorAzimuth,
                AziErrorInclination = planSurvey.AziErrorInclination,
                NomBt = planSurvey.NomBt,
                NomDeclination = planSurvey.NomDeclination,
                NomDip = planSurvey.NomDip,
                NomGrid = planSurvey.NomGrid,
                AziErrorBe = planSurvey.AziErrorBe,
                AziErrorDecle = planSurvey.AziErrorDecle,
                AziErrorConve = planSurvey.AziErrorConve,
                AziErrordDecle = planSurvey.AziErrordDecle,
                AziErrorDipe = planSurvey.AziErrorDipe,
                AziErrorAzimuthMagnetic = planSurvey.AziErrorAzimuthMagnetic,
                SolInc = planSurvey.SolInc,
                SolAzm = planSurvey.SolAzm,
                Deleted = planSurvey.Deleted,
                CreatedBy = planSurvey.CreatedBy,
                CreatedTime = planSurvey.CreatedTime,
                Id = planSurvey.Id,
            };
        }
        public static void AddForeignKey(this PlanSurvey planSurvey, Solution solution)
        {
            planSurvey.SolutionId = solution.Id;
        }
    }
}
