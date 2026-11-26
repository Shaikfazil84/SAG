using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Infrastructure.ModelsCompare
{
    public class SolutionObjectsEqual
    {
        public static bool IsEqual(Solution newSolution, Solution oldSolution)
        {
            if (newSolution.RunId.Equals(oldSolution.RunId)
               && newSolution.Deleted == oldSolution.Deleted
               && Math.Abs((newSolution.StartDepth) - (oldSolution.StartDepth)) <= 0.00001
               && Math.Abs((newSolution.EndDepth) - (oldSolution.EndDepth)) <= 0.00001
               && newSolution.ToolTypeOptions == oldSolution.ToolTypeOptions
               && newSolution.Service == oldSolution.Service
               && newSolution.SolutionType == oldSolution.SolutionType
               && newSolution.InclinationSolution == oldSolution.InclinationSolution
               && newSolution.NorthReference == oldSolution.NorthReference
               && newSolution.PumpStatusFilter == oldSolution.PumpStatusFilter
               && newSolution.RigMagValueType == oldSolution.RigMagValueType
               && (newSolution.SelectedWayPoint ?? "").Equals(oldSolution.SelectedWayPoint ?? "")
               && Math.Abs((newSolution.MfmMagneticFieldStrength) - (oldSolution.MfmMagneticFieldStrength)) <= 0.00001
               && Math.Abs((newSolution.MfmMagneticDipAngle) - (oldSolution.MfmMagneticDipAngle)) <= 0.00001
               && Math.Abs((newSolution.MfmDeclination) - (oldSolution.MfmDeclination)) <= 0.00001
               && Math.Abs((newSolution.MfmGridConvergence) - (oldSolution.MfmGridConvergence)) <= 0.00001
               && Math.Abs((newSolution.MfmTotalCorrection) - (oldSolution.MfmTotalCorrection)) <= 0.00001
               && Math.Abs((newSolution.IfrMagneticFieldStrength) - (oldSolution.IfrMagneticFieldStrength)) <= 0.00001
               && Math.Abs((newSolution.IfrDeclination) - (oldSolution.IfrDeclination)) <= 0.00001
               && Math.Abs((newSolution.IfrGridConvergence) - (oldSolution.IfrGridConvergence)) <= 0.00001
               && Math.Abs((newSolution.IfrTotalCorrection) - (oldSolution.IfrTotalCorrection)) <= 0.00001
               && Math.Abs((newSolution.IfrMagneticDipAngle) - (oldSolution.IfrMagneticDipAngle)) <= 0.00001
               && newSolution.ObsDataType == oldSolution.ObsDataType
               && (newSolution.MagneticModel ?? "").Equals(oldSolution.MagneticModel ?? "")
               && Math.Abs((newSolution.ObsSiteDeclination) - (oldSolution.ObsSiteDeclination)) <= 0.00001
               && Math.Abs((newSolution.ObsSiteDip) - (oldSolution.ObsSiteDip)) <= 0.00001
               && Math.Abs((newSolution.ObsSiteBTotal) - (oldSolution.ObsSiteBTotal)) <= 0.00001
               && newSolution.RigTimeOffset == oldSolution.RigTimeOffset
               && newSolution.ForceManualTimeOffset == oldSolution.ForceManualTimeOffset
               && newSolution.RunCazandra == oldSolution.RunCazandra
               && newSolution.CazandraSolution == oldSolution.CazandraSolution
               && newSolution.CazandraMagneticValsType == oldSolution.CazandraMagneticValsType
               && newSolution.ConsecutiveStation == oldSolution.ConsecutiveStation
               && newSolution.RawdataQuadrant == oldSolution.RawdataQuadrant
               && newSolution.TFCQuadrant == oldSolution.TFCQuadrant
               && newSolution.TransXYQuadrant == oldSolution.TransXYQuadrant
               && newSolution.SFEQuadrant == oldSolution.SFEQuadrant
               && newSolution.DIYQuadrant == oldSolution.DIYQuadrant
               && newSolution.TriacSelectionMode == oldSolution.TriacSelectionMode
               && newSolution.ApplyBGMisalignment == oldSolution.ApplyBGMisalignment
               && newSolution.ApplyBzOffset == oldSolution.ApplyBzOffset
               && newSolution.IFRData == oldSolution.IFRData
               && newSolution.ApplyIcarusCalculations == oldSolution.ApplyIcarusCalculations
               && newSolution.CalculateAndApplyBzMisalignment == oldSolution.CalculateAndApplyBzMisalignment
               && Math.Abs((newSolution.BGMisalignment) - (oldSolution.BGMisalignment)) <= 0.00001
               && Math.Abs((newSolution.BzOffset) - (oldSolution.BzOffset)) <= 0.00001
               && Math.Abs((newSolution.DBx) - (oldSolution.DBx)) <= 0.00001
               && Math.Abs((newSolution.DBy) - (oldSolution.DBy)) <= 0.00001
               && Math.Abs((newSolution.DBz) - (oldSolution.DBz)) <= 0.00001
               && Math.Abs((newSolution.SFBx) - (oldSolution.SFBx)) <= 0.00001
               && Math.Abs((newSolution.SFBy) - (oldSolution.SFBy)) <= 0.00001
               && Math.Abs((newSolution.OffsetAngle) - (oldSolution.OffsetAngle)) <= 0.00001
               && Math.Abs((newSolution.Direction) - (oldSolution.Direction)) <= 0.00001
               && (newSolution.CazandraIngoredSurveys ?? "").Equals(oldSolution.CazandraIngoredSurveys ?? "")
               && (newSolution.CazandraExcludedSurveys ?? "").Equals(oldSolution.CazandraExcludedSurveys ?? "")
                && newSolution.RunIcarus == oldSolution.RunIcarus
               && newSolution.IcarusSolution == oldSolution.IcarusSolution
               && (newSolution.IcarusVersion ?? "").Equals(oldSolution.IcarusVersion ?? "")
               && Math.Abs((newSolution.IcarusStationsCount) - (oldSolution.IcarusStationsCount)) <= 0.00001
               && ((newSolution.IcarusToolType ?? true) == (oldSolution.IcarusToolType ?? true))
               && Math.Abs((newSolution.IcarusCalibrationLatitude) - (oldSolution.IcarusCalibrationLatitude)) <= 0.00001
               && Math.Abs((newSolution.IcarusWellLatitude) - (oldSolution.IcarusWellLatitude)) <= 0.00001
               && Math.Abs((newSolution.IcarusDGx) - (oldSolution.IcarusDGx)) <= 0.00001
               && Math.Abs((newSolution.IcarusDGy) - (oldSolution.IcarusDGy)) <= 0.00001
               && Math.Abs((newSolution.IcarusDGz) - (oldSolution.IcarusDGz)) <= 0.00001
               && Math.Abs((newSolution.IcarusSFGx) - (oldSolution.IcarusSFGx)) <= 0.00001
               && Math.Abs((newSolution.IcarusSFGy) - (oldSolution.IcarusSFGy)) <= 0.00001
               && newSolution.IcarusLatitudeType == oldSolution.IcarusLatitudeType
               && Math.Abs((newSolution.TheoreticGravity) - (oldSolution.TheoreticGravity)) <= 0.00001
               && (newSolution.IcarusIngoredSurveys ?? "").Equals(oldSolution.IcarusIngoredSurveys ?? "")
               && (newSolution.IcarusExcludedSurveys ?? "").Equals(oldSolution.IcarusExcludedSurveys ?? "")
               && newSolution.RunDynamicQC == oldSolution.RunDynamicQC
               && newSolution.QCType == oldSolution.QCType
               && ((newSolution.IsAdvancedMode) == (oldSolution.IsAdvancedMode))
               && newSolution.MagneticReference == oldSolution.MagneticReference
               && newSolution.AziType == oldSolution.AziType
               && newSolution.Mode == oldSolution.Mode
               && newSolution.MSA == oldSolution.MSA
               && newSolution.IsStartDepthValid == oldSolution.IsStartDepthValid
               && newSolution.IsSolutionTypeEnabled == oldSolution.IsSolutionTypeEnabled
               && newSolution.IsSolutionActive == oldSolution.IsSolutionActive
               && newSolution.IsQCTypeEnabled == oldSolution.IsQCTypeEnabled
               && newSolution.IsEndDepthValid == oldSolution.IsEndDepthValid
               && (newSolution.IPMToolCode ?? "").Equals(oldSolution.IPMToolCode ?? "")
               && Math.Abs((newSolution.DGxyz ?? 0) - (oldSolution.DGxyz ?? 0)) <= 0.00001
               && Math.Abs((newSolution.DBxyz ?? 0) - (oldSolution.DBxyz ?? 0)) <= 0.00001
               && Math.Abs((newSolution.DBzMod ?? 0) - (oldSolution.DBzMod ?? 0)) <= 0.00001
               && Math.Abs((newSolution.DDipe ?? 0) - (oldSolution.DDipe ?? 0)) <= 0.00001
               && Math.Abs((newSolution.DBe ?? 0) - (oldSolution.DBe ?? 0)) <= 0.00001
               && Math.Abs((newSolution.DEC ?? 0) - (oldSolution.DEC ?? 0)) <= 0.00001
               && Math.Abs((newSolution.DBH ?? 0) - (oldSolution.DBH ?? 0)) <= 0.00001
               && Math.Abs((newSolution.DBNoise ?? 0) - (oldSolution.DBNoise ?? 0)) <= 0.00001
               && Math.Abs((newSolution.DDipNoise ?? 0) - (oldSolution.DDipNoise ?? 0)) <= 0.00001
               && Math.Abs((newSolution.Sxy ?? 0) - (oldSolution.Sxy ?? 0)) <= 0.00001
               && Math.Abs((newSolution.Sigma ?? 0) - (oldSolution.Sigma ?? 0)) <= 0.00001
               && Math.Abs((newSolution.CertainityValue ) - (oldSolution.CertainityValue)) <= 0.00001
               && newSolution.UseIcarusGz == oldSolution.UseIcarusGz
               && newSolution.UseSagInc == oldSolution.UseSagInc
               && newSolution.AziErrorCazandraSolution == oldSolution.AziErrorCazandraSolution
               && newSolution.EndEditable == oldSolution.EndEditable
               && newSolution.UseMFMAsIFR1 == oldSolution.UseMFMAsIFR1
               //&& newSolution.CalculationDateChangedFlag == oldSolution.CalculationDateChangedFlag
               && newSolution.ShowEnd == oldSolution.ShowEnd
               && newSolution.AziErrorSurveySource == oldSolution.AziErrorSurveySource
               && newSolution.UseMovingAverageForAziError == oldSolution.UseMovingAverageForAziError
               && newSolution.UseNominalValuesForAziError == oldSolution.UseNominalValuesForAziError
               //&& newSolution.MagneticModelChangedFlag == oldSolution.MagneticModelChangedFlag
               && newSolution.AllowedPumpStatus == oldSolution.AllowedPumpStatus
               && newSolution.AziErrorSelectedAziType == oldSolution.AziErrorSelectedAziType
               && (newSolution.AziErrorExcludedSurveys ?? "").Equals(oldSolution.AziErrorExcludedSurveys ?? "")
               && (newSolution.AziErrorIgnoredSurveys ?? "").Equals(oldSolution.AziErrorIgnoredSurveys ?? "")
               && Math.Abs((newSolution.AziErrorDipe ?? 0) - (oldSolution.AziErrorDipe ?? 0)) <= 0.00001
               && Math.Abs((newSolution.AziErrorBe ?? 0) - (oldSolution.AziErrorBe ?? 0)) <= 0.00001
               && Math.Abs((newSolution.AziErrorDecle ?? 0) - (oldSolution.AziErrorDecle ?? 0)) <= 0.00001
               && Math.Abs((newSolution.AziErrordDipe ?? 0) - (oldSolution.AziErrordDipe ?? 0)) <= 0.00001
               && (newSolution.MSASummary ?? "").Equals(oldSolution.MSASummary ?? "")
               && (newSolution.ObservatoryStationId ).Equals(oldSolution.ObservatoryStationId )
               && DateTime.Equals(newSolution.EndTime, oldSolution.EndTime)
               && Math.Abs((newSolution.AziErrordBe ?? 0) - (oldSolution.AziErrordBe ?? 0)) <= 0.00001
               && Math.Abs((newSolution.AziErrordDecle ?? 0) - (oldSolution.AziErrordDecle ?? 0)) <= 0.00001
               && Math.Abs((newSolution.AziErrordBz ?? 0) - (oldSolution.AziErrordBz ?? 0)) <= 0.00001
               && DateTime.Equals(newSolution.CalculationDate, oldSolution.CalculationDate)
               && DateTime.Equals(newSolution.StartTime, oldSolution.StartTime)
               && Math.Abs((newSolution.AziErrorSigma ?? 0) - (oldSolution.AziErrorSigma ?? 0)) <= 0.00001
               && Math.Abs((newSolution.AziErrorDBH ?? 0) - (oldSolution.AziErrorDBH ?? 0)) <= 0.00001
               && Math.Abs((newSolution.AziErrorDEC ?? 0) - (oldSolution.AziErrorDEC ?? 0)) <= 0.00001
               && Math.Abs((newSolution.AziErrorSxy ?? 0) - (oldSolution.AziErrorSxy ?? 0)) <= 0.00001
               && Math.Abs((newSolution.AziErrorBGm ?? 0) - (oldSolution.AziErrorBGm ?? 0)) <= 0.00001
               && Math.Abs((newSolution.AziErrorGridConvergence ?? 0) - (oldSolution.AziErrorGridConvergence ?? 0)) <= 0.00001
               //&& (newSolution.LastEditedBy ?? "").Equals(oldSolution.LastEditedBy ?? "")
               //&& (newSolution.CreatedBy ?? "").Equals(oldSolution.CreatedBy ?? "")
               // && DateTime.Equals(newSolution.LastEditedTime, oldSolution.LastEditedTime)
               // && DateTime.Equals(newSolution.CreatedTime, oldSolution.CreatedTime)
                
               )
            {
                return true;
            }
            return false;
        }
    }
}
