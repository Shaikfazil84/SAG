import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'dateFormat',
  standalone: true,
})
export class DateFormatPipe implements PipeTransform {
  transform(inputDate: any): string {
    const dateObj = new Date(inputDate);
    const day = String(dateObj.getDate()).padStart(2, '0');
    // const month = String(dateObj.getMonth() + 1).padStart(2, '0');
    // const year = String(dateObj.getFullYear()).padStart(4, '0'); // Ensure year has 4 digits
    const month = dateObj.toLocaleString('en-us', { month: 'short' });
    const year = String(dateObj.getFullYear() % 100).padStart(2, '0');
    const hours = String(dateObj.getHours()).padStart(2, '0');
    const minutes = String(dateObj.getMinutes()).padStart(2, '0');
    const seconds = String(dateObj.getSeconds()).padStart(2, '0');
    const meridian = dateObj.getHours() < 12 ? 'AM' : 'PM';
    // const formattedTime = `${hours}:${minutes}:${seconds} ${meridian}`;
    const formattedTime = `${hours}:${minutes}:${seconds}`;
    const formattedDate = `${day}-${month}-${year} ${formattedTime}`;
    return formattedDate;
  }

  // Static method for converting UTC to local time with format: dd-mmm-yy HH:mm:ss
  static formatUtcToLocal(utcDate: Date | string): string {
    if (!utcDate) return '';
    
    // Parse as UTC and convert to local time
    let dateStr = typeof utcDate === 'string' ? utcDate : utcDate.toString();
    
    // Force UTC interpretation by appending 'Z' if not present
    if (!dateStr.endsWith('Z') && !dateStr.includes('+')) {
      dateStr = dateStr.replace(' ', 'T');
      if (!dateStr.endsWith('Z')) {
        dateStr += 'Z';
      }
    }
    
    const d = new Date(dateStr); // This converts UTC to local timezone
    const day = String(d.getDate()).padStart(2, '0');
    const month = d.toLocaleString('en-us', { month: 'short' }).toLowerCase();
    const year = String(d.getFullYear()).slice(-2);
    const hours = String(d.getHours()).padStart(2, '0');
    const minutes = String(d.getMinutes()).padStart(2, '0');
    const seconds = String(d.getSeconds()).padStart(2, '0');
    return `${day}-${month}-${year} ${hours}:${minutes}:${seconds}`;
  }
}
