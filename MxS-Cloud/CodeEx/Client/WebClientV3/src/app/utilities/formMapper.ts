import { UntypedFormGroup } from "@angular/forms";
import { Run } from "../models/Runs";
import { Well } from "../models/Well";
import { Solution } from "../models/Solutions";
import { MaxSurveyRule } from "../models/MaxSurveyRule";
import { MaxSurveyPreConditionRule } from "../models/MaxSurveyPreConditionRule";
import { GridCoordSystem } from "../models/GridCoordSystem";

export class FormMapper {

    public static MapWell(well: Well, form: UntypedFormGroup, email: string): void {
            well.Id = form.controls['Id'].value,
            well.Name = form.controls['Name'].value,
            well.InsiteWellId = form.controls['InsiteWellId'].value,
            well.WellType = form.controls['WellType'].value,
            well.ROC = form.controls['ROC'].value,
            well.Status = form.controls['Status'].value,
            well.JobNumber = form.controls['JobNumber'].value,
            well.APINumber = form.controls['APINumber'].value,
            well.Region = form.controls['Region'].value,
            well.Country = form.controls['Country'].value,
            well.District = form.controls['District'].value,
            well.UnitSystem = form.controls['UnitSystem'].value,
            well.Customer = form.controls['Customer'].value,
            well.TimeZone = form.controls['TimeZone'].value,
            well.Company = form.controls['Company'].value,
            well.FieldName = form.controls['FieldName'].value,
            well.Rig = form.controls['Rig'].value,
            well.Elevation = form.controls['Elevation'].value,
            well.CartesianCordsUnitOption = form.controls['CartesianCordsUnitOption'].value,
            well.Northing = form.controls['Northing'].value,
            well.Latitude = form.controls['Latitude'].value,
            well.Easting = form.controls['Easting'].value,
            well.Longitude = form.controls['Longitude'].value,
            well.ProjectionGridSystem = form.controls['ProjectionGridSystem'].value,
            well.ProjectionMethod = form.controls['ProjectionMethod'].value,
            well.ProjectionReference = form.controls['ProjectionReference'].value,
            well.ProjectionDescription = form.controls['ProjectionDescription'].value,
            well.ProjectionGroup = form.controls['ProjectionGroup'].value,
            // Ensure ProjectionCentralMeridian is never null (database constraint)
            well.ProjectionCentralMeridian = form.controls['ProjectionCentralMeridian'].value || 0,
            well.MagneticModel = form.controls['MagneticModel'].value,
            well.MagneticCalcDate = form.controls['MagneticCalcDate'].value,
            well.MagDataSource = form.controls['MagDataSource'].value,
            well.MagFieldStrength = form.controls['BTotal'].value,
            well.MagDip = form.controls['Dip'].value,
           
            well.NorthReference = form.controls['NorthReference'].value,
            // well.BTotal = form.controls['BTotal'].value,
            // well.Dip = form.controls['Dip'].value,
            well.MagneticDeclination = form.controls['MagneticDeclination'].value,
            well.TotalCorrection = form.controls['TotalCorrection'].value,
            well.GridConvergence = form.controls['GridConvergence'].value,
            well.Declination = form.controls['Declination'].value,
            well.MeasuredDepth = form.controls['MeasuredDepth'].value,
            well.Inclination = form.controls['Inclination'].value,
            well.Azimuth = form.controls['Azimuth'].value,
            well.TVD = form.controls['TVD'].value,
            well.NSDeparture = form.controls['NSDeparture'].value,
            well.EWDeparture = form.controls['EWDeparture'].value,
           // well. = form.controls['tieInDescription'].value,
            well.GtQcLimit = form.controls['GtQcLimit'].value,
            well.BtDipQcLimit = form.controls['BtDipQcLimit'].value,
            well.BtQcLimit = form.controls['BtQcLimit'].value,
            well.LowAzimuthQcLimit = form.controls['LowAzimuthQcLimit'].value,
            well.DipQcLimit = form.controls['DipQcLimit'].value,
            well.HighAzimuthQcLimit = form.controls['HighAzimuthQcLimit'].value,
            well.IsEnableStaticQc = form.controls['IsEnableStaticQc'].value,
            // Manually Added properties for creating well 
            //well.CreatedBy = form.controls['CreatedBy'].value,
            //well.LastEditedBy = email,
            well.WgsLatitude = form.controls['WgsLatitude']?.value ?? null,
            well.WgsLongitude = form.controls['WgsLongitude']?.value ?? null,
            well.Locked = form.controls['Locked'].value,
            well.LockedBy = form.controls['LockedBy'].value
            //well.LastEditedTime = new Date(),
            //well.CreatedTime = form.controls['CreatedTime'].value
        }

    public static MapRun(run: Run, form: UntypedFormGroup, email: string): void {
            run.RunNumber = form.controls['RunNumber'].value,
            run.SerialNumber = form.controls['SerialNumber'].value,
            run.ToolType = form.controls['ToolType'].value,
            run.PrimaryOrSecondary = form.controls['PrimaryOrSecondary'].value,
            run.SagCorrectionLevel = form.controls['SagCorrectionLevel'].value,
            run.StartTime = form.controls['StartTime'].value,
            run.EndTime = form.controls['EndTime'].value,
            run.StartDepth = form.controls['StartDepth'].value,
            run.EndDepth = form.controls['EndDepth'].value,
            run.NonMagAboveSensor = form.controls['NonMagAboveSensor'].value,
            run.NonMagBelowSensor = form.controls['NonMagBelowSensor'].value,
            run.DistanceToBit = form.controls['DistanceToBit'].value,
            run.ToolfaceOffset = form.controls['ToolfaceOffset'].value,
            run.InclinationTolerance = form.controls['InclinationTolerance'].value,
            run.AzimuthLongCollarTolerance = form.controls['AzimuthLongCollarTolerance'].value,
            run.Comments = form.controls['Comments'].value,
            run.IsPending = form.controls['IsPending'].value,
            run.ShowEnd = form.controls['ShowEnd'].value,
            run.LastEditedBy = email,
            run.LastEditedTime = new Date();
    }
    
    public static MapSolutionToForm(solution: Solution, form:UntypedFormGroup, email:string): void {
         form.controls['ObservatoryStation'].setValue(solution.ObservatoryStation)
         form.controls['DistanceUnit'].setValue(solution.DistanceUnit)
         //form.controls['ObsDataType'].setValue(solution.ObsDataType)
         form.controls['CalculationDate'].setValue(solution.CalculationDate)
         form.controls['MagneticModel'].setValue(solution.MagneticModel)
         form.controls['ObsSiteBTotal'].setValue(solution.ObsSiteBTotal)
         form.controls['ObsSiteDip'].setValue(solution.ObsSiteDip.toFixed(3))
         form.controls['ObsSiteDeclination'].setValue(solution.ObsSiteDeclination.toFixed(3))
         form.controls['RigToObsOffsetDeclination'].setValue(solution.RigToObsOffsetDeclination)
         form.controls['IfrMagneticDipAngle'].setValue(solution.IfrMagneticDipAngle)
         form.controls['IfrDeclination'].setValue(solution.IfrDeclination)
         form.controls['CazandraSolution'].setValue(solution.CazandraSolution)
         form.controls['CazandraVersion'].setValue(solution.CazandraVersion)  
         form.controls['ConsecutiveStation'].setValue(solution.ConsecutiveStation)
         form.controls['BGMisalignments'].setValue(solution.ApplyBGMisalignment) 
         form.controls['ApplyBzOffset'].setValue(solution.ApplyBzOffset) 
         form.controls['DBx'].setValue(solution.DBx) 
         form.controls['DBy'].setValue(solution.DBy) 
         form.controls['DBz'].setValue(solution.DBz) 
         form.controls['SFBx'].setValue(solution.SFBx) 
         form.controls['SFBy'].setValue(solution.SFBy) 
         form.controls['RawdataQuadrant'].setValue(solution.RawdataQuadrant) 
         form.controls['TFCQuadrant'].setValue(solution.TFCQuadrant) 
         form.controls['TransXYQuadrant'].setValue(solution.TransXYQuadrant) 
         form.controls['SFEQuadrant'].setValue(solution.SFEQuadrant) 
         form.controls['DIYQuadrant'].setValue(solution.DIYQuadrant) 
         form.controls['IcarusSolution'].setValue(solution.IcarusSolution) 
         form.controls['IcarusVersion'].setValue(solution.IcarusVersion) 
         form.controls['IcarusLatitudeType'].setValue(solution.IcarusLatitudeType) 
         form.controls['IcarusCalibrationLatitude'].setValue(solution.IcarusCalibrationLatitude) 
         form.controls['IcarusWellLatitude'].setValue(solution.IcarusWellLatitude) 
         form.controls['IcarusDGx'].setValue(solution.IcarusDGx) 
         form.controls['IcarusDGy'].setValue(solution.IcarusDGy) 
         form.controls['IcarusDGz'].setValue(solution.IcarusDGz) 
         form.controls['IcarusSFGx'].setValue(solution.IcarusSFGx) 
         form.controls['IcarusSFGy'].setValue(solution.IcarusSFGy) 
         form.controls['ActualGravity'].setValue(solution.ActualGravity) 
         form.controls['Mode'].setValue(solution.Mode) 
         form.controls['MagneticReference'].setValue(solution.MagneticReference) 
         form.controls['AziErrorSelectedAziType'].setValue(solution.AziErrorSelectedAziType) 
         form.controls['MSA'].setValue(solution.MSA) 
         form.controls['IPMToolCode'].setValue(solution.IPMToolCode) 
         form.controls['Sigma'].setValue(solution.Sigma) 
         form.controls['DGxyz'].setValue(solution.DGxyz) 
         form.controls['DBxyz'].setValue(solution.DBxyz) 
         form.controls['DBzMod'].setValue(solution.DBzMod) 
         form.controls['DDipe'].setValue(solution.DDipe) 
         form.controls['DBe'].setValue(solution.DBe) 
         form.controls['DEC'].setValue(solution.DEC) 
         form.controls['DBH'].setValue(solution.DBH) 
         form.controls['DBNoise'].setValue(solution.DBNoise) 
         form.controls['DDipNoise'].setValue(solution.DDipNoise) 
         form.controls['Sxy'].setValue(solution.Sxy) 
         
    }

    public static MapASARulesToForm(asaRules: MaxSurveyRule, form:UntypedFormGroup, email:string): void{
      
        form.controls['Operator'].setValue(asaRules.Operator)
        form.controls['PreConditionRule'].setValue(asaRules.PreConditionRule)
        form.controls['LHS'].setValue(asaRules.LHS)
        form.controls['RHS'].setValue(asaRules.RHS)
    }

    public static MapPreconditionRulesToForm(preconditionRules: MaxSurveyPreConditionRule, form:UntypedFormGroup, email:string): void{
        //  form.controls['RuleName'].setValue(asaRules.RuleName)
          form.controls['Operator'].setValue(preconditionRules.Operator)
         
      }

    public static MapGridCoordSystemToForm(grid: GridCoordSystem, form: UntypedFormGroup): void {
        const safeFixed = (val: any, digits: number): string => {
            const num = Number(val);
            return (val != null && isFinite(num)) ? num.toFixed(digits) : (0).toFixed(digits);
        };

        const region = form.get('coordSysGroupOrRegion').value
        if(!(region == 'Standard UTM' || region == 'UTM-NAD83' || region == 'UTM-NAD27')){
            form.controls['coordSysCentralMeridian'].setValue(safeFixed(grid.CentralMeridian, 3))
        }
        form.controls['coordSysHemisphere'].setValue(grid.Hemisphere)
        form.controls['coordSysDescription'].setValue(grid.Description)
        form.controls['coordSysSource'].setValue(grid.Source)
        form.controls['coordSysProjection'].setValue(grid.Projection)
        form.controls['coordSysDatum'].setValue(grid.Datum)
        form.controls['coordSysEllipsoid'].setValue(grid.Ellipsoid)
        form.controls['coordSysCentralMeridian2'].setValue(safeFixed(grid.CentralMeridian, 2))
        form.controls['coordSysFalseEasting'].setValue(safeFixed(grid.FalseEasting, 2))
        form.controls['coordSysFalseNorthing'].setValue(safeFixed(grid.FalseNorthing, 2))
        form.controls['coordSysLatitude'].setValue(grid.LatitudeOriginString == null ? "0° 0' 0.0000\" N" : grid.LatitudeOriginString)
        form.controls['coordSysLongitude'].setValue(grid.LongitudeOriginString == null ? "0° 0' 0.0000\" E" : grid.LongitudeOriginString)
        form.controls['coordSysScaleReduction'].setValue(safeFixed(grid.ScaleReduction, 8))
        form.controls['coordSysEquatorialRadius'].setValue(safeFixed(grid.EquatorialRadius, 2))
        form.controls['coordSysPolarRadius'].setValue(safeFixed(grid.PolarRadius, 2))
        form.controls['coordSysInverse'].setValue(safeFixed(grid.InverseFlattening, 2))
        form.controls['coordSysEccentricity'].setValue(safeFixed(grid.EccentricitySquared, 8))
    }
}
