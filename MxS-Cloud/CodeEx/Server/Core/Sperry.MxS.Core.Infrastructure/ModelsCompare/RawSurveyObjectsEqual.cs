using Sperry.MxS.Core.Common.Models.Surveys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Infrastructure.ModelsCompare
{
    public class RawSurveyObjectsEqual
    {
        public static bool IsEqual(RawSurvey newRawSurvey, RawSurvey oldRawSurvey)
        {
            if ((newRawSurvey.RunNo ?? "").Equals(oldRawSurvey.RunNo ?? "")
                && (newRawSurvey?.Id).Equals(oldRawSurvey?.Id)
                && (newRawSurvey.RigTimeOffset ?? 0) == (oldRawSurvey.RigTimeOffset ?? 0)
                && newRawSurvey.ManualTimeOffsetFlag == oldRawSurvey.ManualTimeOffsetFlag
                && Math.Abs(newRawSurvey.Depth - (oldRawSurvey.Depth)) <= 0.00001
                && (newRawSurvey.Enabled && oldRawSurvey.Enabled)
                && Math.Abs((newRawSurvey.Gx ?? 0) - (oldRawSurvey.Gx ?? 0)) <= 0.00001
                && Math.Abs((newRawSurvey.Gy ?? 0) - (oldRawSurvey.Gy ?? 0)) <= 0.00001
                && Math.Abs((newRawSurvey.Gz ?? 0) - (oldRawSurvey.Gz ?? 0)) <= 0.00001
                && Math.Abs((newRawSurvey.By ?? 0) - (oldRawSurvey.By ?? 0)) <= 0.00001
                && Math.Abs((newRawSurvey.MWDInclination ?? 0) - (oldRawSurvey.MWDInclination ?? 0)) <= 0.00001
                && Math.Abs((newRawSurvey.MWDShortCollar ?? 0) - (oldRawSurvey.MWDShortCollar ?? 0)) <= 0.00001
                && Math.Abs((newRawSurvey.MWDLongCollar ?? 0) - (oldRawSurvey.MWDLongCollar ?? 0)) <= 0.00001
                && Math.Abs((newRawSurvey.SagInclination ?? 0) - (oldRawSurvey.SagInclination ?? 0)) <= 0.00001
                && newRawSurvey.AzimuthType == oldRawSurvey.AzimuthType
                && Math.Abs((newRawSurvey.Temperature ?? 0) - (oldRawSurvey.Temperature ?? 0)) <= 0.00001
                && newRawSurvey.PumpStatus == oldRawSurvey.PumpStatus
                && newRawSurvey.Deleted == oldRawSurvey.Deleted
                && (newRawSurvey.Source ?? "").Equals(oldRawSurvey.Source ?? "")
                && Math.Abs((newRawSurvey.Error1) - oldRawSurvey.Error1) <= 0.00001
                && Math.Abs((newRawSurvey.Error2) - oldRawSurvey.Error2) <= 0.00001
                && Math.Abs((newRawSurvey.Error3) - oldRawSurvey.Error3) <= 0.00001
                && Math.Abs((newRawSurvey.Triac1) - oldRawSurvey.Triac1) <= 0.00001
                && Math.Abs((newRawSurvey.Triac2) - oldRawSurvey.Triac2) <= 0.00001
                && Math.Abs(newRawSurvey.Triac3 - oldRawSurvey.Triac3) <= 0.00001
                && Math.Abs((newRawSurvey.BTotal ?? 0) - (oldRawSurvey.BTotal ?? 0)) <= 0.00001
                && Math.Abs((newRawSurvey.BTotalQcDelta ?? 0) - (oldRawSurvey.BTotalQcDelta ?? 0)) <= 0.00001
                && Math.Abs((newRawSurvey.GTotal ?? 0) - (oldRawSurvey.GTotal ?? 0)) <= 0.00001
                && Math.Abs((newRawSurvey.GTotalQcDelta ?? 0) - (oldRawSurvey.GTotalQcDelta ?? 0)) <= 0.00001
                && Math.Abs((newRawSurvey.Dip ?? 0) - (oldRawSurvey.Dip ?? 0)) <= 0.00001
                && Math.Abs((newRawSurvey.DipQcDelta ?? 0) - (oldRawSurvey.DipQcDelta ?? 0)) <= 0.00001
                && Math.Abs((newRawSurvey.BtMeasured ?? 0) - (oldRawSurvey.BtMeasured ?? 0)) <= 0.00001
                && Math.Abs((newRawSurvey.DipMeasured ?? 0) - (oldRawSurvey.DipMeasured ?? 0)) <= 0.00001
                && Math.Abs((newRawSurvey.BvMeasured ?? 0) - (oldRawSurvey.BvMeasured ?? 0)) <= 0.00001
                && Math.Abs((newRawSurvey.BhMeasured ?? 0) - (oldRawSurvey.BhMeasured ?? 0)) <= 0.00001
                && Math.Abs((newRawSurvey.GxyInclination ?? 0) - (oldRawSurvey.GxyInclination ?? 0)) <= 0.00001
                && Math.Abs((newRawSurvey.GxyzInclination ?? 0) - (oldRawSurvey.GxyzInclination ?? 0)) <= 0.00001
                && Math.Abs((newRawSurvey.GzInclination ?? 0) - (oldRawSurvey.GzInclination ?? 0)) <= 0.00001
                && Math.Abs((newRawSurvey.Azimuth ?? 0) - (oldRawSurvey.Azimuth ?? 0)) <= 0.00001
                && Math.Abs((newRawSurvey.Declination ?? 0) - (oldRawSurvey.Declination ?? 0)) <= 0.00001
                && Math.Abs((newRawSurvey.Inclination ?? 0) - (oldRawSurvey.Inclination ?? 0)) <= 0.00001
                && Math.Abs((newRawSurvey.GridConvergence ?? 0) - (oldRawSurvey.GridConvergence ?? 0)) <= 0.00001
                && Math.Abs((newRawSurvey.Bg ?? 0) - (oldRawSurvey.Bg ?? 0)) <= 0.00001
                && Math.Abs((newRawSurvey.Bx ?? 0) - (oldRawSurvey.Bx ?? 0)) <= 0.00001
                && Math.Abs((newRawSurvey.Bx ?? 0) - (oldRawSurvey.Bx ?? 0)) <= 0.00001
                && Math.Abs((newRawSurvey.InsiteAzimAmb2 ?? 0) - (oldRawSurvey.InsiteAzimAmb2 ?? 0)) <= 0.00001
                && Math.Abs((newRawSurvey.InsiteAzimAmb1 ?? 0) - (oldRawSurvey.InsiteAzimAmb1 ?? 0)) <= 0.00001
                && Math.Abs((newRawSurvey.GtRawQC ?? 0) - (oldRawSurvey.GtRawQC ?? 0)) <= 0.00001
                && newRawSurvey.ImportSource == oldRawSurvey.ImportSource
                && (newRawSurvey.InsiteAzimType ?? "").Equals(oldRawSurvey.InsiteAzimType ?? "")
                && (newRawSurvey.InsiteAzimStat ?? "").Equals(oldRawSurvey.InsiteAzimStat ?? "")
                && (newRawSurvey?.RunId).Equals(oldRawSurvey?.RunId)
                && (newRawSurvey?.SolutionId).Equals(oldRawSurvey?.SolutionId)
                )
            {
                return true;
            }
            return false;
        }
    }
}
