import { UntypedFormGroup } from "@angular/forms";
import { Run } from "../models/Runs";
import { Well } from "../models/Well";
import { GridCoordSystem } from "../models/GridCoordSystem";

export class FormMapper {

    public static MapWell(well: Well, form: UntypedFormGroup, email:string): void{
        
    }

    public static MapRun(run: Run, form: UntypedFormGroup, email: string): void{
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

    public static MapGridCoordSystemToForm(grid: GridCoordSystem, form: UntypedFormGroup): void{
        form.controls['coordSysCentralMeridian'].setValue(grid.CentralMeridian)
        form.controls['coordSysHemisphere'].setValue(grid.Hemisphere)
        form.controls['coordSysDescription'].setValue(grid.Description)
        form.controls['coordSysSource'].setValue(grid.Source)
        form.controls['coordSysProjection'].setValue(grid.Projection)
        form.controls['coordSysDatum'].setValue(grid.Datum)
        form.controls['coordSysEllipsoid'].setValue(grid.Ellipsoid)
        form.controls['coordSysCentralMeridian2'].setValue(grid.CentralMeridian)
        form.controls['coordSysFalseEasting'].setValue(grid.FalseEasting)
        form.controls['coordSysFalseNorthing'].setValue(grid.FalseNorthing)
        form.controls['coordSysLatitude'].setValue(grid.LatitudeOriginString == null ? "0° 0' 0.0000\" N": grid.LatitudeOriginString)
        form.controls['coordSysLongitude'].setValue(grid.LongitudeOriginString == null ? "0° 0' 0.0000\" E": grid.LongitudeOriginString)
        form.controls['coordSysScaleReduction'].setValue(grid.ScaleReduction)
        form.controls['coordSysEquatorialRadius'].setValue(grid.EquatorialRadius)
        form.controls['coordSysPolarRadius'].setValue(grid.PolarRadius)
        form.controls['coordSysInverse'].setValue(grid.InverseFlattening)
        form.controls['coordSysEccentricity'].setValue(grid.EccentricitySquared)
    }
}
