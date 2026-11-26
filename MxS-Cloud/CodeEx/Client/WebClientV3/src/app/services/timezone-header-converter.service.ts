import { Injectable } from '@angular/core';
import { MxSTimeZoneTypes } from '../enums/MxSTimeZoneTypes';
import { TimeHelperService } from './time-helper.service';

@Injectable({
  providedIn: 'root'
})
export class TimezoneHeaderConverterService {

  constructor(private timeHelper: TimeHelperService) { }

  /**
   * Converts column header based on timezone type (matches WPF TimeZoneHeaderConverter)
   * @param header - Original column header
   * @param timeZoneType - Selected timezone type (MxSTimeZoneTypes)
   * @param rigTimeZone - Rig timezone offset (e.g., "(UTC+05:30) Mumbai")
   * @returns Updated header with timezone suffix
   */
  convert(header: string, timeZoneType: MxSTimeZoneTypes | string, rigTimeZone?: string): string {
    if (!header) {
      return header;
    }

    const timeZoneTypeStr = typeof timeZoneType === 'number' 
      ? MxSTimeZoneTypes[timeZoneType] 
      : timeZoneType;

    return this.timeHelper.getTimeZoneHeader(header, timeZoneTypeStr, rigTimeZone || '');
  }
}
