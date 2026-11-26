using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Infrastructure.ModelsCompare
{
    public class WaypointObjectsEqual
    {
        public static bool IsEqual(Waypoint newWaypoint, Waypoint oldWaypoint)
        {
            if (newWaypoint.Id.Equals(oldWaypoint.Id)
                && newWaypoint.WellId.Equals(oldWaypoint.WellId)
                && ((newWaypoint.Name ?? "").Equals(oldWaypoint.Name ?? ""))
                && Math.Abs((newWaypoint.StartDepth) - (oldWaypoint.StartDepth)) <= 0.00001
                && Math.Abs((newWaypoint.EndDepth) - (oldWaypoint.EndDepth)) <= 0.00001
                && Math.Abs((newWaypoint.Elevation) - (oldWaypoint.Elevation)) <= 0.00001
                && Math.Abs((newWaypoint.MeasuredDepth) - (oldWaypoint.MeasuredDepth)) <= 0.00001
                && Math.Abs((newWaypoint.VerticalDepth) - (oldWaypoint.VerticalDepth)) <= 0.00001
                && Math.Abs((newWaypoint.Latitude) - (oldWaypoint.Latitude)) <= 0.00001
                && Math.Abs((newWaypoint.Longitude) - (oldWaypoint.Longitude)) <= 0.00001
                && Math.Abs((newWaypoint.Gravity) - (oldWaypoint.Gravity)) <= 0.00001
                && newWaypoint.Type == oldWaypoint.Type
                //&& DateTime.Equals(newWaypoint.CalculatedDate, oldWaypoint.CalculatedDate)
                && ((newWaypoint.MagneticModel ?? "").Equals(oldWaypoint.MagneticModel ?? ""))
                && Math.Abs((newWaypoint.BGGMDeclination) - (oldWaypoint.BGGMDeclination)) <= 0.00001
                && Math.Abs((newWaypoint.BGGMDip) - (oldWaypoint.BGGMDip)) <= 0.00001
                && Math.Abs((newWaypoint.BGGMBTotal) - (oldWaypoint.BGGMBTotal)) <= 0.00001
                && Math.Abs((newWaypoint.IFRDeclination) - (oldWaypoint.IFRDeclination)) <= 0.00001
                && Math.Abs((newWaypoint.IFRDip) - (oldWaypoint.IFRDip)) <= 0.00001
                && Math.Abs((newWaypoint.IFRBTotal) - (oldWaypoint.IFRBTotal)) <= 0.00001
                && Math.Abs((newWaypoint.CADecOffset) - (oldWaypoint.CADecOffset)) <= 0.00001
                && Math.Abs((newWaypoint.CADipOffset) - (oldWaypoint.CADipOffset)) <= 0.00001
                && Math.Abs((newWaypoint.CABtOffset) - (oldWaypoint.CABtOffset)) <= 0.00001
                && Math.Abs((newWaypoint.RefDeclination) - (oldWaypoint.RefDeclination)) <= 0.00001
                && Math.Abs((newWaypoint.RefDip) - (oldWaypoint.RefDip)) <= 0.00001
                && Math.Abs((newWaypoint.RefBTotal) - (oldWaypoint.RefBTotal)) <= 0.00001
                && ((newWaypoint.Source ?? "").Equals(oldWaypoint.Source ?? ""))
                && Math.Abs((newWaypoint.GridConvergence) - (oldWaypoint.GridConvergence)) <= 0.00001
                && Math.Abs((newWaypoint.BGGMTotalCorrection) - (oldWaypoint.BGGMTotalCorrection)) <= 0.00001
                && Math.Abs((newWaypoint.IFRTotalCorrection) - (oldWaypoint.IFRTotalCorrection)) <= 0.00001
                && newWaypoint.Deleted == oldWaypoint.Deleted
                && newWaypoint.EndEditable == oldWaypoint.EndEditable
                && newWaypoint.IsEndDepthValid == oldWaypoint.IsEndDepthValid
                && newWaypoint.IsStartDepthValid == oldWaypoint.IsStartDepthValid
                && newWaypoint.ShowEnd == oldWaypoint.ShowEnd
                && newWaypoint.IsForceMagDate == oldWaypoint.IsForceMagDate
                && newWaypoint.WaypointMode == oldWaypoint.WaypointMode
                && Math.Abs((newWaypoint.Btotal) - (oldWaypoint.Btotal)) <= 0.00001
                && Math.Abs((newWaypoint.MagneticDeclination) - (oldWaypoint.MagneticDeclination)) <= 0.00001
                && Math.Abs((newWaypoint.MagneticDipAngle) - (oldWaypoint.MagneticDipAngle)) <= 0.00001
                && Math.Abs((newWaypoint.MagneticFieldStrength) - (oldWaypoint.MagneticFieldStrength)) <= 0.00001
                && newWaypoint.IsGeographicLocationInDecimal == oldWaypoint.IsGeographicLocationInDecimal
                && newWaypoint.IFR1WaypointMode == oldWaypoint.IFR1WaypointMode
                && ((newWaypoint.HyperCube ?? "").Equals(oldWaypoint.HyperCube ?? ""))
                //&& (newWaypoint.LastEditedBy ?? "").Equals(oldWaypoint.LastEditedBy ?? "")
                //&& (newWaypoint.CreatedBy ?? "").Equals(oldWaypoint.CreatedBy ?? "")
                // && DateTime.Equals(newWaypoint.LastEditedTime, oldWaypoint.LastEditedTime)
                // && DateTime.Equals(newWaypoint.CreatedTime, oldWaypoint.CreatedTime)
                )
            {
                return true;
            }
            return false;
        }
    }
}
