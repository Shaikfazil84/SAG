import { inject, Pipe, PipeTransform } from '@angular/core';
import { FormatHelper } from '../utilities/formatHelper';
import { MxSROCOptions } from '../enums/MxSROCOptions';
import { MxSAzimuthTypeEnum } from '../enums/MxSAzimuthTypeEnum';
import { MxSFormatType } from '../enums/MxSFormatTypeEnum';
import { MxSIcarusSolution } from '../enums/MxSIcarusSolution';
import { MxSInclinationSolutionType } from '../enums/MxSInclinationSolutionType';
import { MxSLogicalConditionEnum } from '../enums/MxSLogicalConditionEnum';
import { MxSOperatorsEnum } from '../enums/MxSOperatorsEnum';
import { MxSPrimaryOrSecondary } from '../enums/MxSPrimaryOrSecondary';
import { MxSPumpStatusFilter } from '../enums/MxSPumpStatusFilter';
import { MxSSagCorrectionLevel } from '../enums/MxSSagCorrectionLevel';
import { MxSSolutionService } from '../enums/MxSSolutionService';
import { MxSSolutionType } from '../enums/MxSSolutionType';
import { MxSToolTypeOptions } from '../enums/MxSToolTypeOptions';
import { MxSUnitSystemEnum } from '../enums/MxSUnitSystemEnum';
import { SurveyProcessingService } from '../services/survey-processing.service';
import { InternalUserCommonService } from '../services/internal-user-common.service';
import { LockOptionsEnum } from '../enums/MxSLockEnum';
import { MxSLocationUnitEnum } from '../enums/MxSLOCUnit';
import { MxSNorthReference } from '../enums/MxSNorthReference';
import { MxSWellStatus } from '../enums/MxSWellStatus';
import { MxSWellType } from '../enums/MxSWellType';
import { MxSSurveyPumpStatus } from '../enums/MxSSurveyPumpStatus';
import { MxSASAModeEnum } from '../enums/MxSASAModeEnum';
import { MxSASAStatusEnum } from '../enums/MxSASAStatusEnum';
import { MxSRuleResultEnum } from '../enums/MxSRuleResultEnum';
import { MxSSurveyType } from '../enums/MxSSurveyType';
import { MxSImportFileType } from '../enums/MxSImportFileType';
import { MxSSurveyCategoryEnum } from '../enums/MxSSurveyCategoryEnum';
import { MxSSurveyStatus } from '../enums/MxSSurveyStatus';
import { MxSTimeZoneTypes } from '../enums/MxSTimeZoneTypes';
import { MxSCategory } from '../enums/MxSCategory';
import { MxSWaypointModeEnum } from '../enums/MxSWaypointModeEnum';
import { MxSIFR1WaypointModeEnum } from '../enums/MxSIFR1WaypointModeEnum';
import { MxSWaypointTypeEnum } from '../enums/MxSWaypointTypeEnum';
import { TimeFormatService } from '../services/time-format.service';

@Pipe({
  name: 'variableValue',
  pure: true,
  standalone: true,
})


export class VariableValuePipe implements PipeTransform {
  public rocOptionList = MxSROCOptions;
  public solutionTypeList = MxSSolutionType;
  public pumpsStatusList = MxSPumpStatusFilter;
  public toolTypeOptions = MxSToolTypeOptions;
  public primaryOrSecondaryOptions = MxSPrimaryOrSecondary;
  public sagCorrectionLevelOptions = MxSSagCorrectionLevel;
  public serviceOptions = MxSSolutionService;
  public inclinationSolutionType = MxSInclinationSolutionType;
  public azimuthType = MxSAzimuthTypeEnum;
  public icarusSolution = MxSIcarusSolution;
  public operatorsEnum = MxSOperatorsEnum;
  public logicalConditionEnum = MxSLogicalConditionEnum;
  public unitSystemEnum = MxSUnitSystemEnum;
  public formatTypeEnum = MxSFormatType;
  public unitSetEnum = MxSUnitSystemEnum;
  public lockOptionsList = LockOptionsEnum;
  public wellTypeList = MxSWellType;
  public wellStatusList = MxSWellStatus;
  public unitsSystem = MxSUnitSystemEnum;
  public locationUnit = MxSLocationUnitEnum;
  //public magNorthReferenceEnum = MxSNorthReference;

  //Sruvey
  public ASAModeEnum = MxSASAModeEnum;
  public surveyTypeEnum = MxSSurveyType;
  public pumpsEnum = MxSSurveyPumpStatus;
  public aziTypeEnum = MxSAzimuthTypeEnum;
  public ASAStatusEnum = MxSASAStatusEnum;
  public SurveyStatusEnum = MxSSurveyStatus;
  public RuleResultEnum = MxSRuleResultEnum;
  public northReferenceEnum = MxSNorthReference;
  public SurveyCategoryEnum = MxSSurveyCategoryEnum;
  public ASAResultEnum = MxSRuleResultEnum;
  public importsource = MxSImportFileType;
  public timezoneList = MxSTimeZoneTypes;

  public categoryOptions = MxSCategory;
  public selectedCategory = MxSCategory.All
  public wayPointMode = MxSWaypointModeEnum
  public wayPointIFR1Mode = MxSIFR1WaypointModeEnum


  constructor(private surveyProcessingService: SurveyProcessingService,
    private _internalUserCommonService: InternalUserCommonService,
    private timeHelper: TimeFormatService
  ) {

  }

  transform(well: any, variable: string, enumType: any, isDate: boolean, decimalPlace: number, convertProcessTIme, isRigTimeOffset: any, columnKey?: string ): any {

    // Handle MWD mapping for ShortSurveys
    if (variable === 'MWDInclination' || variable === 'MWDShortCollar') {
      // First check if the well object directly has these MWD properties (for file preview)
      if (well && (well.MWDInclination !== undefined || well.MWDShortCollar !== undefined)) {
        // Use the values directly from the well object for file preview
        // Don't perform any mapping - these are the actual MWD values
      } else {
        // Check if this is a ShortSurvey (no magnetic values) - for main table display
        const isShortSurvey = well && [well.Bx, well.By, well.Bz, well.Gx, well.Gy, well.Gz].every(val => val === null || val === undefined);

        if (isShortSurvey) {
          // For ShortSurveys, map MWD columns to the correct properties
          if (variable === 'MWDInclination') {
            variable = 'Inclination';
          }
          //  else if (variable === 'MWDShortCollar') {
          //   variable = 'Azimuth';
          // }
        }
      }
    }

    const keys = variable.split('.');
    let value = well;

    if(value !== undefined && value !== null){

      for (const key of keys) {
        // if (key == 'NorthReference') {
        //         let northReference = this._internalUserCommonService.selectedWellDataForInternalUser.NorthReference
        //         value = northReference
        //         break;
        //       }
        // Add null check to prevent errors when accessing nested properties
        if (value === null || value === undefined) {
          return '';
        }
        value = value[key];
      }



      if (enumType) {
        return this[enumType][value];
      }

      if (variable === "DipQcLimit") {
        if (value === null || value === undefined) return '';
        return Number(value).toFixed(3);
      }

      if (variable === "Locked") {
        return value ? 'Yes' : 'No';
      }

      // if (variable === "ExportTemplateId" || variable === "ImportTemplateId") {
      //   return value === '00000000-0000-0000-0000-000000000000' ? 'None' : value;
      // }
      if (variable === "ExportTemplateName" || variable === "ImportTemplateName") {
        return value ? value : 'None';
      }

      if (variable === "NorthReference") {
        return value === '0' ? 'Grid' : value === '1' ? 'True' : 'Magnetic';
      }

      if (variable === "CorrectedSurvey.Latitude") {
        return FormatHelper.ParseGeoLatitudeToString(value, true);
      }

      if (variable === "CorrectedSurvey.Longitude") {
        return FormatHelper.ParseGeoLongitudeToString(value, true);
      }

      if (variable === "Latitude") {
        return FormatHelper.ParseGeoLatitudeToString(value);
      }

      if (variable === "Longitude") {
        return FormatHelper.ParseGeoLongitudeToString(value);
      }

      if (variable === "Inclination" && value) {
        const numberValue = Number(value);
        value = isNaN(numberValue) ? "0.00" : numberValue.toFixed(2);
      }

      if (variable === "Azimuth" && value) {
        const numberValue = Number(value);
        value = !isNaN(numberValue) ? numberValue.toFixed(2) : value;
      }

      if (isDate) {
        // Check if value is null, undefined, or empty before processing
        if (value === null || value === undefined || value === '') {
          return '';
        }

        // Special handling for UTC fields that need ToLocalTime conversion (matching WPF)
        const utcToLocalFields = [
          'CorrectedSurvey.ObservatoryDateTimeRaw',
          'CorrectedSurvey.AtomicRigTime',
          'CorrectedSurvey.ReceiveTime',
          'CorrectedSurvey.ProcessedTime',
          'CorrectedSurvey.SetDefinitiveTime'
        ];

        if (utcToLocalFields.includes(variable)) {
          // Parse as UTC and convert to local (matching WPF ToLocalTime behavior)
          // Ensure the string is treated as UTC by adding 'Z' if not present
          const dateStr = typeof value === 'string'
            ? (value.endsWith('Z') ? value : value + 'Z')
            : value;
          const utcDate = new Date(dateStr);

          if (isNaN(utcDate.getTime())) {
            return '';
          }
          // JavaScript Date methods automatically return local time values
          // when created from a UTC string (with 'Z' suffix)
          value = this._internalUserCommonService.formatDateToDDMMMYY(utcDate);
        } else {
          // For non-local fields, dates should always display as UTC.
          // The server stores dates as UTC and may serialize with or without 'Z'.
          // formatDateToDDMMMYY uses local getters, so if 'Z' is present or value is
          // a Date object, local getters would return local system time (incorrect).
          // Strip 'Z' from strings so new Date() treats the digits as local (displaying
          // the UTC digits as-is). For Date objects, use formatDateToDDMMMYY_UTC which
          // uses UTC getters.
          if (value instanceof Date) {
            if (isNaN(value.getTime())) {
              return '';
            }
            value = this._internalUserCommonService.formatDateToDDMMMYY_UTC(value);
          } else {
            let dateValue = value;
            if (typeof dateValue === 'string' && dateValue.endsWith('Z')) {
              dateValue = dateValue.slice(0, -1);
            }
            const testDate = new Date(dateValue);
            if (isNaN(testDate.getTime())) {
              return '';
            }
            value = this._internalUserCommonService.formatDateToDDMMMYY(dateValue);
          }
        }
      }

      if (decimalPlace !== undefined && value !== null && typeof value === 'number') {
        const formatted = value.toFixed(decimalPlace);
        // JavaScript toFixed() can produce "-0.0000" from small negative numbers
        // Replace any "-0.0..." pattern with "0.0..." to match WPF behavior
        return formatted.replace(/^-0(?=\.0*$)/, '0');
      }

      if (convertProcessTIme) {
        // Use TimeHelper's getTimeSpanStringFromObject method
        const source = value as { days?: number; hours?: number; minutes?: number; seconds?: number; milliseconds?: number } | null;
        value = this.timeHelper.getTimeSpanStringFromObject(source);
      }

      if (isRigTimeOffset) {
        // Validate value before formatting
        if (value === null || value === undefined || (typeof value === 'number' && isNaN(value))) {
          return '';
        }
        value = this.timeHelper.getTimeSpanString2(value);
        // If formatting returns null, return empty string
        if (value === null) {
          return '';
        }
      }

      // Only use selectedWellDataForInternalUser.LastEditedBy for the specific selected well
      if (variable === 'LastEditedBy' &&
        this._internalUserCommonService.selectedWellDataForInternalUser &&
        well.Id === this._internalUserCommonService.selectedWellDataForInternalUser.Id) {
        value = this._internalUserCommonService.selectedWellDataForInternalUser?.LastEditedBy;
      }

      if (variable == 'GridConvergence') {
        value = this._internalUserCommonService.selectedWellDataForInternalUser?.GridConvergence?.toFixed(3);
      }

      if (variable == 'MagneticDipAngle') {
        value = this._internalUserCommonService.selectedWellDataForInternalUser?.Dip?.toFixed(3);
      }

      if (variable == 'MagneticDeclination') {
        value = this._internalUserCommonService.selectedWellDataForInternalUser?.Declination?.toFixed(3);
      }

      if (variable == 'TotalCorrection') {
        value = this._internalUserCommonService.selectedWellDataForInternalUser?.TotalCorrection?.toFixed(3);
      }

      if (variable == 'MagneticFieldStrength') {
        value = this._internalUserCommonService.selectedWellDataForInternalUser?.MagFieldStrength?.toFixed(3);
      }

    if(variable == "NorthReference"){
        value = this._internalUserCommonService.selectedWellDataForInternalUser?.NorthReference;
      }

      if (variable === 'IsEnableStaticQc') {
        return value ? 'Yes' : 'No';
      }

      if (variable == 'CalculatedDate') {
        value = this._internalUserCommonService.formatDateToDDMMMYYForMag(value)
      }

      if (variable === "WaypointMode") {
        const waypointType = well?.Waypoints[0]?.Type;
        switch (waypointType) {
          case MxSWaypointTypeEnum.MFM:
            value = MxSWaypointModeEnum['MFM Static'];
            break;
          case MxSWaypointTypeEnum.IFR1:
            value = MxSIFR1WaypointModeEnum['MFM Static + IFR1 Static'];
            break;
          default:
            value = null;
            break;
        }
      }

      if (variable === "PreConditionResult") {
        this._internalUserCommonService.selectedWellDataForInternalUser.AllCorrectedSurveys.forEach(element => {
          const ele = element.PreConditionResult;
          element.PreConditionResultText = ele ? 'True' : 'False';
        });
        return value ? 'True' : 'False';
      }

      if (variable === "CorrectedSurvey.ManualTimeOffsetFlag") {
        return value ? 'True' : 'False';
      }

      // Handle ToolfaceOffset: show empty for null, but format numbers (including 0) with 2 decimals
      if (variable === "CorrectedSurvey.ToolfaceOffset") {
        if (value === null || value === undefined) {
          return '';
        }
        const numValue = Number(value);
        return !isNaN(numValue) ? numValue.toFixed(2) : value;
      }

      return value;
    }

  }



  // formatDateToDDMMMYY(inputDate): string {
  //   const dateObj = new Date(inputDate);
  //   const day = String(dateObj.getDate()).padStart(2, '0');
  //   const month = dateObj.toLocaleString('en-us', { month: 'short' });
  //   const year = String(dateObj.getFullYear() % 100).padStart(2, '0');
  //   const hours = String(dateObj.getHours()).padStart(2, '0');
  //   const minutes = String(dateObj.getMinutes()).padStart(2, '0');
  //   const seconds = String(dateObj.getSeconds()).padStart(2, '0');
  //   const meridian = dateObj.getHours() < 12 ? 'AM' : 'PM';
  //   // const formattedTime = `${hours}:${minutes}:${seconds} ${meridian}`;
  //   const formattedTime = `${hours}:${minutes}:${seconds}`;
  //   const formattedDate = `${day}-${month}-${year} ${formattedTime}`;
  //   return formattedDate;
  // }
}
