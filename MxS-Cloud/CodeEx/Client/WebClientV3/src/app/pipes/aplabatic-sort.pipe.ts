import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'alphabeticalSort',
  standalone:true
})
export class AlphabeticalSortPipe implements PipeTransform {
  transform(value: any[], key: string): any[] {
    if (!Array.isArray(value) || !key) {
      return value;
    }
    return value.sort((a, b) => {
      const textA = a && a[key] ? a[key].toString() : '';
      const textB = b && b[key] ? b[key].toString() : '';
      return textA.localeCompare(textB);
    });
  }
}
