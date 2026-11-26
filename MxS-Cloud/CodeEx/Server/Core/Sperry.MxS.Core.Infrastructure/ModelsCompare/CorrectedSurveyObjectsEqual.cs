using Sperry.MxS.Core.Common.Models.Surveys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Infrastructure.ModelsCompare
{
    public class CorrectedSurveyObjectsEqual
    {
        public static bool IsEqual(CorrectedSurvey newCorrectedSurvey, CorrectedSurvey OldCorrectedSurvey)
        {

            if (newCorrectedSurvey.Id.Equals(OldCorrectedSurvey.Id)
                && Math.Abs((newCorrectedSurvey.Gx ?? 0) - (OldCorrectedSurvey.Gx ?? 0)) <= 0.00001
                && (newCorrectedSurvey.RawSurveyId ).Equals(OldCorrectedSurvey.RawSurveyId)
                && Math.Abs((newCorrectedSurvey.Bx ?? 0) - (OldCorrectedSurvey.Bx ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.AziErrorAzimuthMagnetic) - (OldCorrectedSurvey.AziErrorAzimuthMagnetic)) <= 0.00001
                && Math.Abs(newCorrectedSurvey.AziErrorAzimuth - (OldCorrectedSurvey.AziErrorAzimuth)) <= 0.00001
                && Math.Abs(newCorrectedSurvey.AziErrorInclination - (OldCorrectedSurvey.AziErrorInclination)) <= 0.00001
                && Math.Abs(newCorrectedSurvey.AziErrorDipe - (OldCorrectedSurvey.AziErrorDipe)) <= 0.00001
                && Math.Abs(newCorrectedSurvey.AziErrorBe - (OldCorrectedSurvey.AziErrorBe)) <= 0.00001
                && Math.Abs(newCorrectedSurvey.AziErrorConve - (OldCorrectedSurvey.AziErrorConve)) <= 0.00001
                && Math.Abs(newCorrectedSurvey.AziErrordDecle - (OldCorrectedSurvey.AziErrordDecle)) <= 0.00001
                && newCorrectedSurvey.MsaState == OldCorrectedSurvey.MsaState 
                && DateTime.Equals(newCorrectedSurvey.SetDefinitiveTime ?? DateTime.UtcNow, OldCorrectedSurvey.SetDefinitiveTime ?? DateTime.UtcNow)
                && DateTime.Equals(newCorrectedSurvey.SurveyRecorded, OldCorrectedSurvey.SurveyRecorded)
                && (newCorrectedSurvey.AzimuthSolution ?? "").Equals(OldCorrectedSurvey.AzimuthSolution ?? "")
                && (newCorrectedSurvey.RigTimeOffset ?? 0) == (OldCorrectedSurvey.RigTimeOffset ?? 0)
                && newCorrectedSurvey.ManualTimeOffsetFlag == OldCorrectedSurvey.ManualTimeOffsetFlag
                && Math.Abs(newCorrectedSurvey.Depth - (OldCorrectedSurvey.Depth)) <= 0.00001
                && newCorrectedSurvey.Enabled == OldCorrectedSurvey.Enabled
                && newCorrectedSurvey.PumpStatus == OldCorrectedSurvey.PumpStatus
                && Math.Abs((newCorrectedSurvey.Gx ?? 0) - (OldCorrectedSurvey.Gx ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.Gy ?? 0) - (OldCorrectedSurvey.Gy ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.Gz ?? 0) - (OldCorrectedSurvey.Gz ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.By ?? 0) - (OldCorrectedSurvey.By ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.Bz ?? 0) - (OldCorrectedSurvey.Bz ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.MWDInclination ?? 0) - (OldCorrectedSurvey.MWDInclination ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.MWDShortCollar ?? 0) - (OldCorrectedSurvey.MWDShortCollar ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.MWDLongCollar ?? 0) - (OldCorrectedSurvey.MWDLongCollar ?? 0)) <= 0.00001
                && newCorrectedSurvey.AzimuthType == OldCorrectedSurvey.AzimuthType
                && Math.Abs((newCorrectedSurvey.SagInclination ?? 0) - (OldCorrectedSurvey.SagInclination ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.GravityToolFace ?? 0) - (OldCorrectedSurvey.GravityToolFace ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.GxyzInclination ?? 0) - (OldCorrectedSurvey.GxyzInclination ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.GxyInclination ?? 0) - (OldCorrectedSurvey.GxyInclination ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.GzInclination ?? 0) - (OldCorrectedSurvey.GzInclination ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.ReferenceInclination ?? 0) - (OldCorrectedSurvey.ReferenceInclination ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.GTotal ?? 0) - (OldCorrectedSurvey.GTotal ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.Goxy ?? 0) - (OldCorrectedSurvey.Goxy ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.RigInclination ?? 0) - (OldCorrectedSurvey.RigInclination ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.RigAzimuthSC ?? 0) - (OldCorrectedSurvey.RigAzimuthSC ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.RigAzimuthLC ?? 0) - (OldCorrectedSurvey.RigAzimuthLC ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.BtMeasured ?? 0) - (OldCorrectedSurvey.BtMeasured ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.DipMeasured ?? 0) - (OldCorrectedSurvey.DipMeasured ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.BvMeasured ?? 0) - (OldCorrectedSurvey.BvMeasured ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.BhMeasured ?? 0) - (OldCorrectedSurvey.BhMeasured ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.SolAzm ?? 0) - (OldCorrectedSurvey.SolAzm ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.SolAzmLc ?? 0) - (OldCorrectedSurvey.SolAzmLc ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.SolAzmSc ?? 0) - (OldCorrectedSurvey.SolAzmSc ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.SolDec ?? 0) - (OldCorrectedSurvey.SolDec ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.SolGridConv ?? 0) - (OldCorrectedSurvey.SolGridConv ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.SolInc ?? 0) - (OldCorrectedSurvey.SolInc ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.SolBz ?? 0) - (OldCorrectedSurvey.SolBz ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.SolGt ?? 0) - (OldCorrectedSurvey.SolGt ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.SolBt ?? 0) - (OldCorrectedSurvey.SolBt ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.SolDip ?? 0) - (OldCorrectedSurvey.SolDip ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.SolBtDip ?? 0) - (OldCorrectedSurvey.SolBtDip ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.NomGt ?? 0) - (OldCorrectedSurvey.NomGt ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.NomBt ?? 0) - (OldCorrectedSurvey.NomBt ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.NomDip ?? 0) - (OldCorrectedSurvey.NomDip ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.NomBtDip ?? 0) - (OldCorrectedSurvey.NomBtDip ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.ObservatoryDipRaw ?? 0) - (OldCorrectedSurvey.ObservatoryDipRaw ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.ObservatoryBTRaw ?? 0) - (OldCorrectedSurvey.ObservatoryBTRaw ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.ObservatoryDecRaw ?? 0) - (OldCorrectedSurvey.ObservatoryDecRaw ?? 0)) <= 0.00001
                && (newCorrectedSurvey.ObservatoryTimeOffset ?? 0) == (OldCorrectedSurvey.ObservatoryTimeOffset ?? 0)
                && Math.Abs((newCorrectedSurvey.ObservatoryDipRaw ?? 0) - (OldCorrectedSurvey.ObservatoryDipRaw ?? 0)) <= 0.00001
                && (newCorrectedSurvey.AppliedIcarusSolution ?? "").Equals(OldCorrectedSurvey.AppliedIcarusSolution ?? "")
                && (newCorrectedSurvey.AppliedCazandraSolution ?? "").Equals(OldCorrectedSurvey.AppliedCazandraSolution ?? "")
                && (newCorrectedSurvey.AppliedService ?? "").Equals(OldCorrectedSurvey.AppliedService ?? "")
                && newCorrectedSurvey.SurveyStatus == OldCorrectedSurvey.SurveyStatus
                && newCorrectedSurvey.SurveyType == OldCorrectedSurvey.SurveyType
                && newCorrectedSurvey.Deleted == OldCorrectedSurvey.Deleted
                && newCorrectedSurvey.Expired == OldCorrectedSurvey.Expired
                && (newCorrectedSurvey.ErrorMessage ?? "").Equals(OldCorrectedSurvey.ErrorMessage ?? "")
                && (newCorrectedSurvey.ErrorMessage ?? "").Equals(OldCorrectedSurvey.ErrorMessage ?? "")
                && Math.Abs((newCorrectedSurvey.NomDeclination ?? 0) - (OldCorrectedSurvey.NomDeclination ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.NomGrid ?? 0) - (OldCorrectedSurvey.NomGrid ?? 0)) <= 0.00001
                && newCorrectedSurvey.IcaUsed == OldCorrectedSurvey.IcaUsed
                && newCorrectedSurvey.CazUsed == OldCorrectedSurvey.CazUsed
                && Math.Abs((newCorrectedSurvey.BtLimit ?? 0) - (OldCorrectedSurvey.BtLimit ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.BtRssDynamicLimit ?? 0) - (OldCorrectedSurvey.BtRssDynamicLimit ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.BtRssDynamicLimit ?? 0) - (OldCorrectedSurvey.BtRssDynamicLimit ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.DipLimit ?? 0) - (OldCorrectedSurvey.DipLimit ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.DipRssDynamicLimit ?? 0) - (OldCorrectedSurvey.DipRssDynamicLimit ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.BtDipLimit ?? 0) - (OldCorrectedSurvey.BtDipLimit ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.BtDipRssDynamicLimit ?? 0) - (OldCorrectedSurvey.BtDipRssDynamicLimit ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.AzRssDynamicLimit ?? 0) - (OldCorrectedSurvey.AzRssDynamicLimit ?? 0)) <= 0.00001
                && (newCorrectedSurvey.Comment ?? "").Equals(OldCorrectedSurvey.Comment ?? "")
                && newCorrectedSurvey.ASAResult == OldCorrectedSurvey.ASAResult
                && Math.Abs((newCorrectedSurvey.SISA ?? 0) - (OldCorrectedSurvey.SISA ?? 0)) <= 0.00001
                && (newCorrectedSurvey.TypeEditedBy ?? "").Equals(OldCorrectedSurvey.TypeEditedBy ?? "")
                && newCorrectedSurvey.ASAStatusEnum == OldCorrectedSurvey.ASAStatusEnum
                && newCorrectedSurvey.ASAMode == OldCorrectedSurvey.ASAMode
                && Math.Abs((newCorrectedSurvey.IcadGx ?? 0) - (OldCorrectedSurvey.IcadGx ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.IcadGy ?? 0) - (OldCorrectedSurvey.IcadGy ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.IcadGz ?? 0) - (OldCorrectedSurvey.IcadGz ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.IcaSFGx ?? 0) - (OldCorrectedSurvey.IcaSFGx ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.IcaSFGy ?? 0) - (OldCorrectedSurvey.IcaSFGy ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.CazdBx ?? 0) - (OldCorrectedSurvey.CazdBx ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.CazdBy ?? 0) - (OldCorrectedSurvey.CazdBy ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.CazdBz ?? 0) - (OldCorrectedSurvey.CazdBz ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.CazSFBx ?? 0) - (OldCorrectedSurvey.CazSFBx ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.CazSFBy ?? 0) - (OldCorrectedSurvey.CazSFBy ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.CourseLength ?? 0) - (OldCorrectedSurvey.CourseLength ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.LCBtQCDelta ?? 0) - (OldCorrectedSurvey.LCBtQCDelta ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.SCBtQCDelta ?? 0) - (OldCorrectedSurvey.SCBtQCDelta ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.CazBtQCDelta ?? 0) - (OldCorrectedSurvey.CazBtQCDelta ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.LCDipQCDelta ?? 0) - (OldCorrectedSurvey.LCDipQCDelta ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.SCDipQCDelta ?? 0) - (OldCorrectedSurvey.SCDipQCDelta ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.CazDipQCDelta ?? 0) - (OldCorrectedSurvey.CazDipQCDelta ?? 0)) <= 0.00001
                && newCorrectedSurvey.NorthReference == OldCorrectedSurvey.NorthReference
                && Math.Abs((newCorrectedSurvey.NorthSouth ?? 0) - (OldCorrectedSurvey.NorthSouth ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.EastWest ?? 0) - (OldCorrectedSurvey.EastWest ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.Easting ?? 0) - (OldCorrectedSurvey.Easting ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.Northing ?? 0) - (OldCorrectedSurvey.Northing ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.Latitude ?? 0) - (OldCorrectedSurvey.Latitude ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.Longitude ?? 0) - (OldCorrectedSurvey.Longitude ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.TVD ?? 0) - (OldCorrectedSurvey.TVD ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.TVDss ?? 0) - (OldCorrectedSurvey.TVDss ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.SolBv ?? 0) - (OldCorrectedSurvey.SolBv ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.SolBh ?? 0) - (OldCorrectedSurvey.SolBh ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.NomBv ?? 0) - (OldCorrectedSurvey.NomBv ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.NomBh ?? 0) - (OldCorrectedSurvey.NomBh ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.SoldBx ?? 0) - (OldCorrectedSurvey.SoldBx ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.SoldBy ?? 0) - (OldCorrectedSurvey.SoldBy ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.SoldBz ?? 0) - (OldCorrectedSurvey.SoldBz ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.DCLatitude ?? 0) - (OldCorrectedSurvey.DCLatitude ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.DCLongitude ?? 0) - (OldCorrectedSurvey.DCLongitude ?? 0)) <= 0.00001
                && Math.Abs((newCorrectedSurvey.DCTVDss ?? 0) - (OldCorrectedSurvey.DCTVDss ?? 0)) <= 0.00001
             )
            {
                return true;
            }
            return false;
        }
    }
}
