import { Pipe, PipeTransform } from '@angular/core';

@Pipe({name: 'keyValueUnsorted', standalone: true,})
export class KeyValueUnsortedPipe implements PipeTransform {
  transform(value: any): any {
    return Object.keys(value).map(key => ({key: key, value: value[key]}));
  }
}
