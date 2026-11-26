import { Pipe, PipeTransform } from '@angular/core';
import { MxSROCOptions } from '../enums/MxSROCOptions';
import { LockOptionsEnum } from '../enums/MxSLockEnum';
import { MxSLocationUnitEnum } from '../enums/MxSLOCUnit';
import { MxSNorthReference } from '../enums/MxSNorthReference';
import { MxSUnitSystemEnum } from '../enums/MxSUnitSystemEnum';
import { MxSWellStatus } from '../enums/MxSWellStatus';
import { MxSWellType } from '../enums/MxSWellType';
import { MxSAzimuthTypeEnum } from '../enums/MxSAzimuthTypeEnum';
import { MxSCategory } from '../enums/MxSCategory';
import { MxSImportFileType } from '../enums/MxSImportFileType';
import { MxSPumpStatusFilter } from '../enums/MxSPumpStatusFilter';

@Pipe({
  name: 'formattedValue',
  standalone: true,
})
export class FormattedValuePipe implements PipeTransform {

    public rocOptionList = MxSROCOptions;
    public lockOptionsList = LockOptionsEnum;
    public wellTypeList = MxSWellType;
    public wellStatusList = MxSWellStatus;
    public unitsSystem = MxSUnitSystemEnum;
    public locationUnit = MxSLocationUnitEnum;
    public magNorthReference = MxSNorthReference;
    public unitSetEnum = MxSUnitSystemEnum;
    public pumpsStatusList = MxSPumpStatusFilter;
    public aziTypeEnum = MxSAzimuthTypeEnum;
    public categoryOptions = MxSCategory;
    public importsource = MxSImportFileType;
    public selectedCategory = MxSCategory.All
    
  transform(well: any, header: any): string {
    if (!well || !header) {
      return '';
    }
    
    const value = well[header.Variable];
    
    if (header.columnKey === 'Locked') {
      return value ? 'Yes' : 'No';
    }
    
    if (header.IsDateFormat) {
      return this.dateFormat(value);
    }
    
    if (header.EnumName) {
      return this.getEnumName(header.EnumName, value);
    }
    
    if (header.FormatType !== undefined && header.FormatType !== null) {
      return typeof value === 'number' ? value.toFixed(header.FormatType) : value;
    }
    
    if (header.columnKey === 'Locked') {
        return well[header.Variable] ? 'Yes' : 'No';
      } 
      
     if (header.Variable === 'Run.RunNumber' || header.Variable === 'CorrectedSurvey.RawSurvey.Run.RunNumber') {
        return well.Run?.RunNumber || well.CorrectedSurvey?.RawSurvey?.Run?.RunNumber || '';
      } 
      
      if (header.Variable === 'Run.SerialNumber' || header.Variable === 'CorrectedSurvey.RawSurvey.Run.SerialNumber') {
        return well.Run?.SerialNumber || well.CorrectedSurvey?.RawSurvey?.Run?.SerialNumber || '';
      }

    return value !== undefined && value !== null ? value : '';
  }

  private dateFormat(value: any): string {
    // Implement your date formatting logic here
    return this.formatDate(value);
  }

  formatDate(inputDate: any): string {
    const dateObj = new Date(inputDate);
    const month = String(dateObj.getMonth() + 1).padStart(2, '0');
    const day = String(dateObj.getDate()).padStart(2, '0');
    const year = String(dateObj.getFullYear()).padStart(4, '0'); // Ensure year has 4 digits
    const hours = String(dateObj.getHours()).padStart(2, '0');
    const minutes = String(dateObj.getMinutes()).padStart(2, '0');
    const seconds = String(dateObj.getSeconds()).padStart(2, '0');
    const meridian = dateObj.getHours() < 12 ? 'AM' : 'PM';
    const formattedTime = `${hours}:${minutes}:${seconds} ${meridian}`;
    const formattedDate = `${day}/${month}/${year} ${formattedTime}`;
    return formattedDate;
  }
  
  private getEnumName(enumName: string, value: any): string {
    for (const key in this[enumName]) {
      if (this[enumName].hasOwnProperty(key)) {
        if (this[enumName][key] === value) {
          return key;
        }
      }
    }
    return '';
  }
}
