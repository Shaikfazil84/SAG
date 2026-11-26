import { Injectable } from '@angular/core';
import { MxSTimeZoneTypes } from '../enums/MxSTimeZoneTypes';
import { TimeConstants } from './time-constants.service';

@Injectable({
  providedIn: 'root'
})
export class TimeHelperService {
  private static readonly UtcDisplayName = 'UTC';

  constructor() { }

  /**
   * Gets the local browser timezone offset in format +/-HH:mm
   * @returns Timezone offset string (e.g., "+05:30", "-08:00")
   */
  getLocalTimeZone(): string {
    const offset = -new Date().getTimezoneOffset(); // Minutes from UTC
    const hours = Math.floor(Math.abs(offset) / 60);
    const minutes = Math.abs(offset) % 60;
    const sign = offset >= 0 ? TimeConstants.POSITIVE_SIGN : TimeConstants.NEGATIVE_SIGN;
    
    return `${sign}${hours.toString().padStart(2, '0')}:${minutes.toString().padStart(2, '0')}`;
  }

  /**
   * Gets the timezone header based on the selected timezone type
   * @param header - Original column header
   * @param timeZoneType - Selected timezone type
   * @param rigTimeZone - Rig timezone offset
   * @returns Updated header with timezone suffix
   */
  getTimeZoneHeader(header: string, timeZoneType: string, rigTimeZone: string): string {
    if (!header || (!header.includes(TimeConstants.UTC_PREFIX) && 
        !header.startsWith(TimeConstants.DATE_TIME_COL) && 
        !header.startsWith('Atomic Survey Time'))) {
      return header;
    }

    // If it's a basic Time&Date column without timezone info, add local timezone
    if (header === TimeConstants.DATE_TIME_COL || header === 'Atomic Survey Time') {
      header += ` ${TimeConstants.UTC_PREFIX} ${this.getLocalTimeZone()}]`;
    }

    // Convert to UTC timezone
    if (timeZoneType === MxSTimeZoneTypes.UTCTimeZone.toString() || 
        timeZoneType === MxSTimeZoneTypes[MxSTimeZoneTypes.UTCTimeZone]) {
      return this.changeTimeZoneInfo(header, '');
    }

    // Convert to Rig timezone
    if (timeZoneType === MxSTimeZoneTypes.RigTimeZone.toString() || 
        timeZoneType === MxSTimeZoneTypes[MxSTimeZoneTypes.RigTimeZone]) {
      return this.changeTimeZoneInfo(header, ` ${this.getRigTimeZoneOffset(rigTimeZone)}`);
    }

    // Convert to Client timezone (use browser's local timezone)
    if (timeZoneType === MxSTimeZoneTypes.ClientTimeZone.toString() || 
        timeZoneType === MxSTimeZoneTypes[MxSTimeZoneTypes.ClientTimeZone]) {
      return this.changeTimeZoneInfo(header, ` ${this.getLocalTimeZone()}`);
    }

    // Default: return as-is
    return header;
  }

  /**
   * Changes the timezone info in the header
   * @param header - Header with timezone info
   * @param offset - New offset to apply
   * @returns Updated header
   */
  changeTimeZoneInfo(header: string, offset: string): string {
    const utcIndex = header.indexOf(TimeConstants.UTC_PREFIX);
    if (utcIndex === -1) {
      return header;
    }

    const endIndex = header.indexOf(']', utcIndex);
    if (endIndex === -1) {
      return header;
    }

    // Extract the base header before [UTC
    const baseHeader = header.substring(0, utcIndex).trim();
    
    // Build new header with updated timezone
    const trimmedOffset = offset.trim();
    if (trimmedOffset === '' || trimmedOffset === TimeHelperService.UtcDisplayName) {
      return `${baseHeader} ${TimeConstants.UTC_PREFIX}]`;
    }
    
    return `${baseHeader} ${TimeConstants.UTC_PREFIX}${offset}]`;
  }

  /**
   * Gets the rig timezone offset from the rig timezone string
   * @param rigTimeZone - Rig timezone string (e.g., "(UTC+05:30) Mumbai, Kolkata")
   * @returns Offset string (e.g., "+05:30")
   */
  getRigTimeZoneOffset(rigTimeZone: string): string {
    if (rigTimeZone === TimeHelperService.UtcDisplayName) {
      return TimeHelperService.UtcDisplayName;
    }

    if (!rigTimeZone) {
      return '';
    }

    // Find the + or - sign
    let signIndex = rigTimeZone.indexOf('+');
    if (signIndex <= 0) {
      signIndex = rigTimeZone.indexOf('-');
    }

    if (signIndex < 0) {
      return TimeHelperService.UtcDisplayName;
    }

    // Find the closing parenthesis
    const endIndex = rigTimeZone.indexOf(')');
    if (endIndex === -1) {
      return TimeHelperService.UtcDisplayName;
    }

    return rigTimeZone.substring(signIndex, endIndex);
  }

  /**
   * Converts TimeSpan ticks to string format
   * @param ticks - TimeSpan ticks
   * @returns Formatted string
   */
  getTimeSpanString(ticks?: number): string | null {
    if (ticks === null || ticks === undefined) {
      return null;
    }

    const sign = ticks > 0 ? TimeConstants.NEGATIVE_SIGN : TimeConstants.POSITIVE_SIGN;
    const timeSpan = this.ticksToTimeSpan(Math.abs(ticks));
    
    if (timeSpan.days >= 1 || timeSpan.days <= -1) {
      return `${sign}${timeSpan.days}d ${timeSpan.hours}h:${timeSpan.minutes.toString().padStart(2, '0')}:${timeSpan.seconds.toString().padStart(2, '0')}`;
    }
    
    return `${sign}${timeSpan.hours}:${timeSpan.minutes.toString().padStart(2, '0')}:${timeSpan.seconds.toString().padStart(2, '0')}`;
  }

  /**
   * Converts ticks to timespan object
   * @param ticks - Number of ticks (10,000 ticks = 1 millisecond)
   * @returns TimeSpan object
   */
  private ticksToTimeSpan(ticks: number): { days: number; hours: number; minutes: number; seconds: number; milliseconds: number } {
    const milliseconds = ticks / 10000;
    const days = Math.floor(milliseconds / (24 * 60 * 60 * 1000));
    const hours = Math.floor((milliseconds % (24 * 60 * 60 * 1000)) / (60 * 60 * 1000));
    const minutes = Math.floor((milliseconds % (60 * 60 * 1000)) / (60 * 1000));
    const seconds = Math.floor((milliseconds % (60 * 1000)) / 1000);
    const ms = Math.floor(milliseconds % 1000);
    
    return { days, hours, minutes, seconds, milliseconds: ms };
  }
}
