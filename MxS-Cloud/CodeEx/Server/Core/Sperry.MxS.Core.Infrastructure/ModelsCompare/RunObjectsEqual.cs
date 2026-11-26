using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Infrastructure.ModelsCompare
{
    public class RunObjectsEqual
    {
        public static bool IsEqual(Run newRun, Run oldRun)
        {
            if (newRun.WellId.Equals(oldRun.WellId)
                && newRun.Id.Equals(oldRun.Id)
                && Math.Abs((newRun.StartDepth) - (oldRun.StartDepth)) <= 0.00001
                && Math.Abs((newRun.EndDepth) - (oldRun.EndDepth)) <= 0.00001
                && (newRun.RunNumber ?? "").Equals(oldRun.RunNumber ?? "")
                && newRun.ToolType == oldRun.ToolType
                && (newRun.SerialNumber ?? "").Equals(oldRun.SerialNumber ?? "")
                && Math.Abs((newRun.NonMagAboveSensor) - (oldRun.NonMagAboveSensor)) <= 0.00001
                && Math.Abs((newRun.NonMagBelowSensor) - (oldRun.NonMagBelowSensor)) <= 0.00001
                && Math.Abs((newRun.DistanceToBit) - (oldRun.DistanceToBit)) <= 0.00001
                && (newRun.SurveyDescription ?? "").Equals(oldRun.SurveyDescription ?? "")
                && newRun.PrimaryOrSecondary == oldRun.PrimaryOrSecondary
                && newRun.ShowEnd == oldRun.ShowEnd
                && newRun.Deleted == oldRun.Deleted
                && newRun.IsPending == oldRun.IsPending
                && Math.Abs((newRun.InclinationTolerance) - (oldRun.InclinationTolerance)) <= 0.00001
                && Math.Abs((newRun.AzimuthLongCollarTolerance) - (oldRun.AzimuthLongCollarTolerance)) <= 0.00001
                && newRun.SagCorrectionLevel == oldRun.SagCorrectionLevel
                && (newRun.Comments ?? "").Equals(oldRun.Comments ?? "")
                && DateTime.Equals(newRun.StartTime, oldRun.StartTime)
                && Math.Abs((newRun.ToolfaceOffset ?? 0) - (oldRun.ToolfaceOffset ?? 0)) <= 0.00001
                )
                
            {
                return true;
            }
            return false;
        }
    }
}
