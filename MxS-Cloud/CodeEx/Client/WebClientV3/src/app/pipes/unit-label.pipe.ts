import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'unitLabel',
  standalone: true
})
export class UnitLabelPipe implements PipeTransform {
  transform(unitSystem: number): string {
    return unitSystem === 1 ? 'm' : 'ft';
  }
}
