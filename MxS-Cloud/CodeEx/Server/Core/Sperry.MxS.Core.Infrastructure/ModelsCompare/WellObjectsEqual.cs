using Sperry.MxS.Core.Common.Models;

namespace Sperry.MxS.Core.Infrastructure.ModelsCompare
{
    public class WellObjectsEqual
    {
        public static bool IsEqual(Well MxsWell, Well MxsCloudWell)
        {
            if (MxsWell.Id.Equals(MxsCloudWell.Id)
                && (MxsWell.InsiteWellId ?? "").Equals(MxsCloudWell.InsiteWellId ?? "")
                && (MxsWell.OriginalInsiteWellId ?? "").Equals(MxsCloudWell.OriginalInsiteWellId ?? "")
                && (MxsWell.Name ?? "").Equals(MxsCloudWell.Name ?? "")
                && (MxsWell.Rig ?? "").Equals(MxsCloudWell.Rig ?? "")
                && (MxsWell.JobNumber ?? "").Equals(MxsCloudWell.JobNumber ?? "")
                && (MxsWell.Country ?? "").Equals(MxsCloudWell.Country ?? "")
                && (MxsWell.District ?? "").Equals(MxsCloudWell.District ?? "")
                && (MxsWell.IpAddress ?? "").Equals(MxsCloudWell.IpAddress ?? "")
                && (MxsWell.ProjectionDescription ?? "").Equals(MxsCloudWell.ProjectionDescription ?? "")
                && MxsWell.UnitSystem == MxsCloudWell.UnitSystem
                && MxsWell.CartesianCordsUnitOption == MxsCloudWell.CartesianCordsUnitOption
                && MxsWell.Status == MxsCloudWell.Status
                && MxsWell.WellType == MxsCloudWell.WellType
                && (MxsWell.ProjectionReference ?? "").Equals(MxsCloudWell.ProjectionReference ?? "")
                && (MxsWell.ProjectionGridSystem ?? "").Equals(MxsCloudWell.ProjectionGridSystem ?? "")
                && (MxsWell.ProjectionGroup ?? "").Equals(MxsCloudWell.ProjectionGroup ?? "")
                && MxsWell.ProjectionCentralMeridian == MxsCloudWell.ProjectionCentralMeridian
                && (MxsWell.ProjectionMethod ?? "").Equals(MxsCloudWell.ProjectionMethod ?? "")
                && (MxsWell.MagneticModel ?? "").Equals(MxsCloudWell.MagneticModel ?? "")
                && (MxsWell.MagDataSource ?? "").Equals(MxsCloudWell.MagDataSource ?? "")
                && MxsWell.BTotal == MxsCloudWell.BTotal
                && MxsWell.Dip == MxsCloudWell.Dip
                && MxsWell.Declination == MxsCloudWell.Declination
                && MxsWell.GridConvergence == MxsCloudWell.GridConvergence
                && MxsWell.NorthReference == MxsCloudWell.NorthReference
                && (MxsWell.UOM ?? "").Equals(MxsCloudWell.UOM ?? "")
                && MxsWell.Elevation == MxsCloudWell.Elevation
                && MxsWell.Latitude == MxsCloudWell.Latitude
                && MxsWell.Longitude == MxsCloudWell.Longitude
                && MxsWell.Northing == MxsCloudWell.Northing
                && MxsWell.Easting == MxsCloudWell.Easting
                && MxsWell.MeasuredDepth == MxsCloudWell.MeasuredDepth
                && (MxsWell.Inclination ?? "").Equals(MxsCloudWell.Inclination ?? "")
                && (MxsWell.Azimuth ?? "").Equals(MxsCloudWell.Azimuth ?? "")
                && MxsWell.TVD == MxsCloudWell.TVD
                && MxsWell.EWDeparture == MxsCloudWell.EWDeparture
                && MxsWell.NSDeparture == MxsCloudWell.NSDeparture
                && (MxsWell.LockedBy ?? "").Equals(MxsCloudWell.LockedBy ?? "")
                && (MxsWell.CoordinateSystem ?? "").Equals(MxsCloudWell.CoordinateSystem ?? "")
                && (MxsWell.FieldName ?? "").Equals(MxsCloudWell.FieldName ?? "")
                && (MxsWell.APINumber ?? "").Equals(MxsCloudWell.APINumber ?? "")
                && (MxsWell.Company ?? "").Equals(MxsCloudWell.Company ?? "")
                && (MxsWell.LastEditedBy ?? "").Equals(MxsCloudWell.LastEditedBy ?? "")
                && (MxsWell.CreatedBy ?? "").Equals(MxsCloudWell.CreatedBy ?? "")
                && MxsWell.GtQcLimit == MxsCloudWell.GtQcLimit
                && MxsWell.BtQcLimit == MxsCloudWell.BtQcLimit
                && MxsWell.DipQcLimit == MxsCloudWell.DipQcLimit
                && MxsWell.BtDipQcLimit == MxsCloudWell.BtDipQcLimit
                && MxsWell.LowAzimuthQcLimit == MxsCloudWell.LowAzimuthQcLimit
                && MxsWell.HighAzimuthQcLimit == MxsCloudWell.HighAzimuthQcLimit
                && MxsWell.ROC == MxsCloudWell.ROC
                && MxsWell.ASAMode == MxsCloudWell.ASAMode
                && MxsWell.ASASessionCount == MxsCloudWell.ASASessionCount
                && MxsWell.ASAPendingSessionCount == MxsCloudWell.ASAPendingSessionCount
                && MxsWell.ASAStatusEnum == MxsCloudWell.ASAStatusEnum
                && MxsWell.RigType == MxsCloudWell.RigType
                && MxsWell.Toolface == MxsCloudWell.Toolface
                && MxsWell.SigmaValue == MxsCloudWell.SigmaValue
                && MxsWell.GTotal == MxsCloudWell.GTotal
                && (MxsWell.ImportADIServer ?? "").Equals(MxsCloudWell.ImportADIServer ?? "")
                && MxsWell.GeodeticScaleFactorValue == MxsCloudWell.GeodeticScaleFactorValue
                && MxsWell.GeodeticScaleFactorEnum == MxsCloudWell.GeodeticScaleFactorEnum
                && MxsWell.WgsLatitude == MxsCloudWell.WgsLatitude
                && MxsWell.WgsLatitude == MxsCloudWell.WgsLatitude
                && MxsWell.Deleted == MxsCloudWell.Deleted
                && MxsWell.SkipPreview == MxsCloudWell.SkipPreview
                && MxsWell.MergeRequired == MxsCloudWell.MergeRequired
                && MxsWell.StateChanged == MxsCloudWell.StateChanged
                && MxsWell.ExportTemplateId.Equals(MxsCloudWell.ExportTemplateId)
                && MxsWell.IFSImportTemplateId.Equals(MxsCloudWell.IFSImportTemplateId)
                && MxsWell.IFSExportTemplateId.Equals(MxsCloudWell.IFSExportTemplateId)
                && MxsWell.IsForceUpdateHypercubeBGS == MxsCloudWell.IsForceUpdateHypercubeBGS
                && MxsWell.AutoCalcPosition == MxsCloudWell.AutoCalcPosition
                && MxsWell.Archived == MxsCloudWell.Archived
                && MxsWell.OverrideGeodeticScaleFactor == MxsCloudWell.OverrideGeodeticScaleFactor
                && MxsWell.IsMFMIFR1ValidationFailed == MxsCloudWell.IsMFMIFR1ValidationFailed
                && (MxsWell.Comments ?? "").Equals(MxsCloudWell.Comments ?? "")
                && (MxsWell.TimeZone ?? "").Equals(MxsCloudWell.TimeZone ?? "")
                && (MxsWell.Region ?? "").Equals(MxsCloudWell.Region ?? "")
                && (MxsWell.UnitSet ?? "").Equals(MxsCloudWell.UnitSet ?? "")
                && Math.Abs((MxsWell.TimeOffsetInterval ) - (MxsCloudWell.TimeOffsetInterval)) <= 0.00001
                && Math.Abs((MxsWell.MagFieldStrength) - (MxsCloudWell.MagFieldStrength)) <= 0.00001
                && Math.Abs((MxsWell.MagDip) - (MxsCloudWell.MagDip)) <= 0.00001
                && Math.Abs((MxsWell.WgsLongitude ?? 0) - (MxsCloudWell.WgsLongitude ?? 0)) <= 0.00001

                && (MxsWell.SelectedRunFilter ?? "").Equals(MxsCloudWell.SelectedRunFilter ?? "")
                && (MxsWell.NewSurveysCount ?? "").Equals(MxsCloudWell.NewSurveysCount ?? "")
                && (MxsWell.SelectedLocalImportTemplate ?? "").Equals(MxsCloudWell.SelectedLocalImportTemplate ?? "")
                && (MxsWell.SelectedLocalExportTemplate ?? "").Equals(MxsCloudWell.SelectedLocalExportTemplate ?? "")
                && (MxsWell.CartesianCordUnitSet ?? "").Equals(MxsCloudWell.CartesianCordUnitSet ?? "")
                && (MxsWell.ProcessingStatus ?? "").Equals(MxsCloudWell.ProcessingStatus ?? "")
                && (MxsWell.SinceLastSurveyTime ?? "").Equals(MxsCloudWell.SinceLastSurveyTime ?? "")
                && (MxsWell.PendingRunNotification ?? "").Equals(MxsCloudWell.PendingRunNotification ?? "")
                && (MxsWell.LastSurveyDepth ?? "").Equals(MxsCloudWell.LastSurveyDepth ?? "")
                && (MxsWell.WaitingObservatoryNotification ?? "").Equals(MxsCloudWell.WaitingObservatoryNotification ?? "")
                && (MxsWell.RigStaleNotification ?? "").Equals(MxsCloudWell.RigStaleNotification ?? "")
                && (MxsWell.MFMIFR1ValidationFailedErrorMessage ?? "").Equals(MxsCloudWell.MFMIFR1ValidationFailedErrorMessage ?? "")
                
                //&& DateTime.Equals(MxsWell.MagneticCalcDate, MxsCloudWell.MagneticCalcDate)
                //&& DateTime.Equals(MxsWell.ResetTime, MxsCloudWell.ResetTime)
                && MxsWell.Locked == MxsCloudWell.Locked
                && MxsWell.FilterIndex == MxsCloudWell.FilterIndex
                && MxsWell.IsEnableStaticQc == MxsCloudWell.IsEnableStaticQc
                && DateTime.Equals(MxsWell.CalculatedTimeOffset, MxsCloudWell.CalculatedTimeOffset)
                && DateTime.Equals(MxsWell.LastSurveyTaken, MxsCloudWell.LastSurveyTaken)
                && (MxsWell.Customer ?? "").Equals(MxsCloudWell.Customer ?? "")
                && (MxsWell.Errors ?? "").Equals(MxsCloudWell.Errors ?? "")
                //&& (MxsWell.CreatedBy ?? "").Equals(MxsCloudWell.CreatedBy ?? "")
                // && (MxsWell.LastEditedBy ?? "").Equals(MxsCloudWell.LastEditedBy ?? "")
                //&& DateTime.Equals(MxsWell.LastEditedTime, MxsCloudWell.LastEditedTime)
                //&& DateTime.Equals(MxsWell.CreatedTime, MxsCloudWell.CreatedTime)
                )
            {
                return true;
            }

            return false;
        }
    }
}
