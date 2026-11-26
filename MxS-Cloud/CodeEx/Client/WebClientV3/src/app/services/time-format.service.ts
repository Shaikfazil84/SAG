import { Injectable } from '@angular/core';

/**
 * TimeHelper Service - Centralized time formatting utilities
 * Replicates WPF TimeHelper functionality for converting .NET ticks to readable time formats
 * Consolidates all time-related methods from survey-processing.service, internal-user-common.service, etc.
 * 
 * Key concepts:
 * - .NET ticks: 1 tick = 100 nanoseconds, 10,000,000 ticks = 1 second
 * - TimeSpan formatting: Days.HH:MM:SS or HH:MM:SS
 * - Negative timespans: Each component (hours, minutes, seconds) shows negative sign
 */
@Injectable({
  providedIn: 'root'
})
export class TimeFormatService {

  constructor() { }

  /**
   * Main method for formatting RigTimeOffset from .NET ticks
   * Matches WPF TimeHelper.GetTimeSpanString(long? ticks) behavior
   * @param value RigTimeOffset value (number or string), can be .NET ticks or seconds
   * @returns Formatted time offset string like "+12:34:56" or "-1.12:34:56", or empty for null/0
   */
  getTimeSpanString(value: any): string {
    if (value == null || value === '') return '';

    // Handle string inputs
    if (typeof value === 'string') {
      if (value.startsWith('_')) {
        // Handle underscore prefix for negative values
        value = -parseFloat(value.substring(1));
      } else if (!isNaN(parseFloat(value))) {
        // Convert string number to actual number
        value = parseFloat(value);
      } else if (value.includes(':')) {
        // Already formatted time string, return as-is
        return value;
      } else {
        // Unknown string format, return as string
        return value.toString();
      }
    }
    
    if (typeof value === 'number' && value === 0) {
      return '';
    }

    // Handle .NET ticks (large numbers > 10 million)
    if (typeof value === 'number' && Math.abs(value) > 10000000) {
      // Convert .NET ticks to seconds (10^7 ticks per second)
      const seconds = (-value) / 10000000;
      return this.formatSecondsToTimeString(seconds);
    }

    // Handle regular numbers (already in seconds)
    if (typeof value === 'number') {
      return this.formatSecondsToTimeString(-value);
    }

    // Fallback for unknown types
    return value.toString();
  }

  /**
   * Formats RigTimeOffset values - alias for getTimeSpanString
   * Used in surveys and originals components
   * @param value RigTimeOffset value (number or string)
   * @returns Formatted time offset string
   */
  formatRigTimeOffset(value: any): string {
    return this.getTimeSpanString(value);
  }

  /**
   * Formats .NET ticks to time string with Days.HH:MM:SS or HH:MM:SS format
   * Matches WPF behavior exactly
   * @param ticks .NET ticks value (can be null)
   * @returns Formatted string like "+1.12:34:56" or "-05:29:07", or null for null input
   */
  getTimeSpanString2(ticks: number | null): string | null {
    // Handle null, undefined, or NaN values
    if (ticks === null || ticks === undefined || isNaN(ticks)) {
      return null;
    }

    const isNegative = ticks > 0;
    const sign = isNegative ? '-' : '+';

    // Convert ticks to milliseconds (1 tick = 100 nanoseconds = 0.0001 milliseconds)
    const totalMilliseconds = Math.abs(ticks) / 10000;

    // Validate the result after calculation
    if (!isFinite(totalMilliseconds) || isNaN(totalMilliseconds)) {
      return null;
    }

    // Calculate days, hours, minutes, seconds
    const days = Math.floor(totalMilliseconds / (24 * 60 * 60 * 1000));
    const hours = Math.floor((totalMilliseconds % (24 * 60 * 60 * 1000)) / (60 * 60 * 1000));
    const minutes = Math.floor((totalMilliseconds % (60 * 60 * 1000)) / (60 * 1000));
    const seconds = Math.floor((totalMilliseconds % (60 * 1000)) / 1000);

    let timeString = `${hours.toString().padStart(2, '0')}:${minutes.toString().padStart(2, '0')}:${seconds.toString().padStart(2, '0')}`;

    if (days >= 1) {
      timeString = `${days}.` + timeString;
    }

    return sign + timeString;
  }

  /**
   * Formats TimeSpan object (with days, hours, minutes, seconds, milliseconds) to readable string
   * Example: { days: 1, hours: 2, minutes: 30 } -> "1d 2h 30m"
   * @param timeSpan TimeSpan object with optional components
   * @returns Formatted string like "1d 2h 30m 15s" or null if no timeSpan
   */
  getTimeSpanStringFromObject(timeSpan?: { 
    days?: number; 
    hours?: number; 
    minutes?: number; 
    seconds?: number; 
    milliseconds?: number 
  }): string | null {
    if (!timeSpan) {
      return null;
    }

    let text = "";

    if (timeSpan.days && timeSpan.days >= 1) {
      text += ` ${timeSpan.days}d`;
    }

    if (timeSpan.hours && timeSpan.hours >= 1) {
      text += ` ${timeSpan.hours}h`;
    }

    if (timeSpan.minutes && timeSpan.minutes >= 1) {
      text += ` ${timeSpan.minutes}m`;
    }

    if (timeSpan.seconds && timeSpan.seconds >= 1) {
      text += ` ${timeSpan.seconds}s`;
    }

    if (timeSpan.milliseconds && timeSpan.milliseconds >= 1) {
      text += ` ${timeSpan.milliseconds}ms`;
    }

    return text.trim();
  }

  /**
   * Calculates "Since Last Survey Time" - time difference between now and survey time
   * Matches WPF behavior: shows days if >= 1 day, otherwise HH:MM:SS with proper negative sign handling
   * @param surveyDateTime Survey date/time
   * @param atomicTime Optional atomic rig time (overrides surveyDateTime if provided)
   * @returns Formatted string like "5 Days" or "02:03:18"
   */
  getSinceLastSurveyTime(surveyDateTime: Date, atomicTime?: Date | null): string {
    const utcNow = Date.now();
    const surveyTimeInput = atomicTime || surveyDateTime;
    const timeSpan = utcNow - surveyTimeInput.getTime();
    
    let result: string;
    
    // Convert milliseconds to total days
    const totalDays = timeSpan / (1000 * 60 * 60 * 24);
    
    if (Math.abs(totalDays) >= 1) {
      // If the difference is more than or equal to 1 day, format to 0 decimal places
      result = `${Math.round(totalDays)} Days`;
    } else {
      // Calculate hours, minutes, and seconds for less than a day
      // For negative timespans: Math.floor rounds toward more negative
      // -297 minutes: hours = -297/60 = -4.95 → Math.floor = -5 ❌
      // We want: hours = -4, minutes = -57
      
      const isNegative = timeSpan < 0;
      const absTimeSpan = Math.abs(timeSpan);
      
      const totalSeconds = Math.floor(absTimeSpan / 1000);
      const totalMinutes = Math.floor(totalSeconds / 60);
      const hours = Math.floor(totalMinutes / 60);
      const minutes = totalMinutes % 60;
      const seconds = totalSeconds % 60;

      // Apply negative sign to each component (matching C# behavior)
      const signedHours = isNegative ? -hours : hours;
      const signedMinutes = isNegative ? -minutes : minutes;
      const signedSeconds = isNegative ? -seconds : seconds;

      // Format with zero-padding (matching C# string.Format("{0:00}:{1:00}:{2:00}"))
      const formatComponent = (value: number) => {
        const absValue = Math.abs(value);
        const paddedValue = absValue.toString().padStart(2, '0');
        return value < 0 ? `-${paddedValue}` : paddedValue;
      };

      result = `${formatComponent(signedHours)}:${formatComponent(signedMinutes)}:${formatComponent(signedSeconds)}`;
    }
    
    return result;
  }

  /**
   * Converts seconds to a readable time format string
   * @param seconds Number of seconds (positive or negative)
   * @returns Formatted string like "+12:34:56" or "-1.12:34:56" for days
   */
  private formatSecondsToTimeString(seconds: number): string {
    const sign = seconds < 0 ? '-' : '+';
    seconds = Math.abs(seconds);

    const days = Math.floor(seconds / 86400);
    const hours = Math.floor((seconds % 86400) / 3600);
    const minutes = Math.floor((seconds % 3600) / 60);
    const secs = Math.floor(seconds % 60);

    const pad = (n: number) => n.toString().padStart(2, '0');

    if (days > 0) {
      return `${sign}${days}.${pad(hours)}:${pad(minutes)}:${pad(secs)}`;
    }
    return `${sign}${pad(hours)}:${pad(minutes)}:${pad(secs)}`;
  }

  /**
   * Converts .NET ticks to milliseconds
   * 1 tick = 100 nanoseconds = 0.0001 milliseconds
   * @param ticks .NET ticks value
   * @returns Number of milliseconds
   */
  getTimeSpanFromTicks(ticks: number): number {
    return ticks * 0.0001;
  }

  /**
   * Converts .NET ticks to seconds
   * @param ticks .NET ticks value
   * @returns Number of seconds
   */
  convertTicksToSeconds(ticks: number): number {
    return ticks / 10000000; // 10^7 ticks per second in .NET
  }

  /**
   * Converts seconds to .NET ticks
   * @param seconds Number of seconds
   * @returns .NET ticks value
   */
  convertSecondsToTicks(seconds: number): number {
    return seconds * 10000000; // 10^7 ticks per second in .NET
  }

  /**
   * Pads a number with leading zero if less than 10
   * @param value Number to pad
   * @returns Padded string like "05" or "15"
   */
  pad(value: number): string {
    return value < 10 ? `0${value}` : `${value}`;
  }

  /**
   * Validates if a value represents a valid time span
   * @param value Value to validate
   * @returns True if the value can be converted to a time span
   */
  isValidTimeSpan(value: any): boolean {
    if (value == null || value === '') return false;
    
    if (typeof value === 'number') return !isNaN(value);
    
    if (typeof value === 'string') {
      if (value.includes(':')) return true; // Already formatted
      if (value.startsWith('_')) return !isNaN(parseFloat(value.substring(1)));
      return !isNaN(parseFloat(value));
    }
    
    return false;
  }
}