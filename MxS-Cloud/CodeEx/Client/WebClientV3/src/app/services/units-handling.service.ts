import { Injectable } from '@angular/core';
import { UnitmangerUserService } from '@hal-sperry-rts/user-unitmanager'
import { UnitmanagerCoreService, UomConvertRequest } from '@hal-sperry-rts/core-unitmanager'
import { map, Observable, of, tap } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class UnitsHandlingService {

  // Variables that require special unit conversion (use convertBetweenViewOptionsByVariable)
  private readonly specialUnitConversionVariables = ['Temperature'];

  private readonly specialUnitConversionForUncertainity = ['UncertaintyCovEE','UncertaintyCovNN','UncertaintyCovNE','UncertaintyCovNV','UncertaintyCovEV','UncertaintyCovVV','',];

  // Variables that should maintain their original format type regardless of unit system
  public readonly specialFormatVariables = ['Temperature', 'sigmaN', 'sigmaE', 'sigmaV', 'sigmaH', 'sigmaL', 'sigmaA', 'biasN', 'biasE', 'biasV', 'biasH', 'biasL', 'biasA', 'CovNN', 'CovNE', 'CovNV', 'CovEV', 'CovVV', 'CovEE', 'HMajSA', 'HMinSA', 'SemiAx1', 'SemiAx2', 'SemiAx3', 'RotAng'];

  constructor(public _unitManagerService: UnitmangerUserService, public _coreUnitManagerService: UnitmanagerCoreService) {

  }

  getVariableInfo(inputValue: any, variableName: any, from: any, to: any): Observable<any> {
    const baseVariable = variableName.split('.').pop();
    // Handle special variables with custom unit conversion............
    if (this.specialUnitConversionVariables.includes(baseVariable)) {
      return this._unitManagerService.convertBetweenViewOptionsByVariable(inputValue, baseVariable, from, to).pipe(
        map(result => {
          // Handle the ViewOptionValue type properly
          const value = result?.value ?? result;
          const num = typeof value === 'string' ? parseFloat(value) : Number(value);
          return isNaN(num) ? null : num;
        })
      );
    }
    if (this.specialUnitConversionForUncertainity.includes(baseVariable)) {
      // Skip conversion if units are the same
      if (from === to) {
        return of(inputValue);
      }

      const request: UomConvertRequest = {
        value: [inputValue],
        from: from === 'Metric' ? 'm2' : 'ft2',
        to: to === 'Metric' ? 'm2' : 'ft2',
        isshortunit: true
      };

      const result = this._coreUnitManagerService.uomConvert(request);

      return of(result).pipe(
        map(res => {
          // Handle conversion errors
          if (res?.error) {
            console.error('Area conversion error:', res.error);
            return null;
          }

          const raw = res?.value?.[0];
          const num = typeof raw === 'string' ? parseFloat(raw) : raw;
          return isNaN(num) ? null : num;
        })
      );
    }

    const request: UomConvertRequest = {
      value: [inputValue],
      from: from === 'Metric' ? 'm' : 'ft',
      to: to === 'Metric' ? 'm' : 'ft',
      isshortunit: true
    };

    const result = this._coreUnitManagerService.uomConvert(request);

    return of(result).pipe(
      map(res => {
        const raw = res?.value?.[0];
        const num = typeof raw === 'string' ? parseFloat(raw) : raw;
        return isNaN(num) ? null : num;
      })
    );
  }

  getDecimalFormat(unitSystem: number, headerFormatType?: number, variableName?: string): string {

    // Special handling for variables that should keep original format type
    if (variableName && this.specialFormatVariables.includes(variableName) &&
      headerFormatType !== undefined && headerFormatType !== null) {
      const decimalPlaces = Math.max(headerFormatType, 0);
      return `1.${decimalPlaces}-${decimalPlaces}`;
    }

    if (unitSystem === 1) {
      return '1.3-3';  // German locale prevents comma separators
    }
    const minFractionDigits = 2;
    const maxFractionDigits = Math.max(headerFormatType || 2, minFractionDigits);
    return `1.${minFractionDigits}-${maxFractionDigits}`;  // German locale prevents comma separators
  }
  getDecimalFormatNoCommas(unitSystem: number, headerFormatType?: number): string {
    if (unitSystem === 1) {
      return '1.3-3';
    }
    const minFractionDigits = 2;
    const maxFractionDigits = Math.max(headerFormatType || 2, minFractionDigits);
    return `1.${minFractionDigits}-${maxFractionDigits}`;
  }

  // Matches WPF FormatHelper.GetRoundValueByPrecision
  private getRoundValueByPrecision(value: number, precision: number): number {
    return Math.sign(value) * Math.round(Math.abs(value) * Math.pow(10, precision)) / Math.pow(10, precision);
  }

  formatNumberNoCommas(value: number | string, unitSystem: number, headerFormatType?: number, variableName?: string): string {
    if (value == null || value == undefined || value === '') return '';

    const numValue = typeof value === 'string' ? Number(value) : value;
    if (isNaN(numValue)) return '';

    const precision = (variableName && this.specialFormatVariables.includes(variableName)) &&
      headerFormatType !== undefined && headerFormatType !== null
      ? Math.max(headerFormatType, 0)
      : (unitSystem === 1 ? 3 : Math.max(headerFormatType || 2, 2));

    const resultValue = this.getRoundValueByPrecision(numValue, precision);
    const formatted = resultValue.toFixed(precision);
    // Prevent negative zero display (matching WPF ToString("F") behavior)
    return formatted.replace(/^-0(?=\.0*$)/, '0');
  }

}
