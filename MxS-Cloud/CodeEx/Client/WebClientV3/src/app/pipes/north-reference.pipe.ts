import { Pipe, PipeTransform } from '@angular/core';
import { MxSNorthReference } from '../enums/MxSNorthReference';

@Pipe({
  name: 'northReference',
  standalone: true
})
export class NorthReferencePipe implements PipeTransform {
  private readonly DEG_TO_RAD = Math.PI / 180;
  private readonly RAD_TO_DEG = 180 / Math.PI;

  /**
   * Transform azimuth value based on north reference system
   * @param value - The source azimuth value in degrees
   * @param northReference - The north reference system (Grid, True, Magnetic)
   * @param gridConvergence - Grid convergence value in degrees
   * @param declination - Magnetic declination value in degrees
   * @param nomGridConvergence - Optional nominal grid convergence (used when northReference is Grid)
   * @param precision - Number of decimal places (default: 2)
   * @returns Formatted string with the converted azimuth value
   */
  transform(
    value: number | null | undefined,
    northReference: MxSNorthReference,
    gridConvergence: number,
    declination: number,
    nomGridConvergence?: number,
    precision: number = 2
  ): string {
    if (value == null || value === undefined) {
      return '';
    }

    try {
      // Use nomGridConvergence if northReference is Grid and it's provided
      const effectiveGridConvergence = northReference === MxSNorthReference.Grid && nomGridConvergence !== undefined
        ? nomGridConvergence
        : gridConvergence;

      // Calculate total correction
      const correction = this.calculateTotalCorrection(declination, effectiveGridConvergence, northReference);
      const limitedCorrection = this.limit360(correction);

      // Convert to radians, apply correction, and back to degrees
      const radCorrection = limitedCorrection * this.DEG_TO_RAD;
      const radSrc = value * this.DEG_TO_RAD;
      const radResult = radSrc + radCorrection;
      const degResult = this.limit360(radResult * this.RAD_TO_DEG);

      // Round and format
      const roundedResult = this.roundByPrecision(degResult, precision);
      return roundedResult.toFixed(precision);
    } catch (error) {
      console.error('Error in NorthReferencePipe:', error);
      return '';
    }
  }

  /**
   * Calculate total correction based on north reference system
   */
  private calculateTotalCorrection(
    declination: number,
    gridConvergence: number,
    referenceTo: MxSNorthReference
  ): number {
    switch (referenceTo) {
      case MxSNorthReference.Magnetic:
        return 0;
      case MxSNorthReference.Grid:
        return declination - gridConvergence;
      case MxSNorthReference.True:
        return declination;
      default:
        return declination;
    }
  }

  /**
   * Limit angle to 0-360 degree range
   */
  private limit360(value: number): number {
    let result = value % 360;
    if (result < 0) {
      result += 360;
    }
    return result;
  }

  /**
   * Round value to specified precision (away from zero)
   */
  private roundByPrecision(value: number, precision: number): number {
    const multiplier = Math.pow(10, precision);
    return Math.round(value * multiplier) / multiplier;
  }
}
