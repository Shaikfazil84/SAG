import { Pipe, PipeTransform } from '@angular/core';
import { UnitsHandlingService } from '../services/units-handling.service';
import { Observable, of } from 'rxjs';
import { map } from 'rxjs/operators';
import { InternalUserCommonService } from '../services/internal-user-common.service';

@Pipe({
  name: 'unitFromat',
  standalone: true
})
export class UnitFromatPipe implements PipeTransform {

  constructor(private unitService: UnitsHandlingService, private _internalUserCOmmonService: InternalUserCommonService) { }

  transform(value: any, variableName: string, toUnitSystem: 'Metric' | 'English', waypoint?: any): Observable<number | null> {
    if (value == null) return of(null);

    // Check if waypoint has _isImportedData flag - if so, skip conversion
    // User pasted this data knowing what units it's in, don't convert
    if (waypoint && waypoint._isImportedData === true) {
      return of(typeof value === 'string' ? parseFloat(value) : value);
    }

    if (toUnitSystem === 'Metric') {
      return this.unitService.getVariableInfo(value, variableName, 'English', 'Metric');
    }
    return of(typeof value === 'string' ? parseFloat(value) : value);
  }
}
