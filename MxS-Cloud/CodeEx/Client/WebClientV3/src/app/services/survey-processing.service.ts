import { Injectable } from "@angular/core";
import { MxSState } from "../enums/MxSState";
import { RawSurvey } from "../models/RawSurvey ";
import { MxSAzimuthTypeEnum } from "../enums/MxSAzimuthTypeEnum";
import { MxSQCLevel } from "../enums/MxSQCLevel";
import { MxSSurveyStatus } from "../enums/MxSSurveyStatus";
import { InternalUserCommonService } from "./internal-user-common.service";
import { Solution } from "../models/Solutions";
import { MxSSurveyCategoryEnum } from "../enums/MxSSurveyCategoryEnum";
import { CorrectedSurvey } from "../models/CorrectedSurvey";
import { MxSQCType } from "../enums/MxSQCType";
import { MxSCalculationType } from "../enums/MxSCalculationType";
import * as _ from 'lodash';
import { Waypoint } from "../models/Waypoint";
import { Run } from "../models/Runs";
import { Well } from "../models/Well";
import { SurveyQCLimits } from "../models/SurveyQCLimits";
import { TimeFormatService } from "./time-format.service";

@Injectable({
  providedIn: 'root'
})
export class SurveyProcessingService {

  constructor(private timeHelper: TimeFormatService) { }

  UnsettledSurveyStatuses: MxSSurveyStatus[] = [
    MxSSurveyStatus.New,
    MxSSurveyStatus.WaitObs,
    MxSSurveyStatus.WaitObsOver20Minutes,
    MxSSurveyStatus.WaitObsOver10Minutes,
    MxSSurveyStatus.WaitObsOver5Minutes,
    MxSSurveyStatus.Error
  ];

  processAllSurveys(well: any): any {
    const allRawSurveys: Array<any> = [];
    const allShortSurveys: Array<any> = [];
    const allCorrectedSurveys: Array<any> = [];
    const allRunNumbers: Array<any> = [];
    const allRunNumbersWithSlNoArr: Array<any> = [];
    const allPlanSurveys: Array<any> = [];
    const allSolutions: Array<any> = [];

    // Use a sorted copy so well.Runs retains its original server order for API payloads
    const sortedRuns = [...(well?.Runs || [])].sort((r1, r2) => r1.RunNumber - r2.RunNumber);
    for (const run of sortedRuns) {
      const processedData = this.processCorrectedSurveys(run, well);
      allRawSurveys.push(...processedData.rawSurveys);
      allShortSurveys.push(...processedData.shortSurveys);
      allCorrectedSurveys.push(...processedData.correctedSurveys);
      allRunNumbers.push(...processedData.runNumbers);
      allRunNumbersWithSlNoArr.push(...processedData.runNumbersWithSlNoArr);

      if (run.Solutions && Array.isArray(run.Solutions)) {
        for (const solution of run.Solutions) {
          if (run.Solutions) {
            allSolutions.push(solution)
          }
          if (solution.PlanSurveys) {
            allPlanSurveys.push(...solution.PlanSurveys);
          }
        }
      }
    }

    return {
      allRawSurveys,
      allShortSurveys,
      allCorrectedSurveys,
      allRunNumbers,
      allRunNumbersWithSlNoArr,
      allPlanSurveys,
      allSolutions
    };
  }



  processCorrectedSurveys(run: any, well: Well): any {

    const rawSurveys = run.RawSurveys || [];
    const shortSurveys = run.ShortSurveys || [];
    const correctedSurveysForAnalysis = this.filterAndSortCorrectedSurveys(rawSurveys);

    // Process raw surveys
    rawSurveys.forEach(survey => {
      if (survey.CorrectedSurvey) {
        // Clean up SetDefinitiveTime - treat 0 or invalid dates as null (matching WPF behavior)
        if (survey.CorrectedSurvey.SetDefinitiveTime === 0 || 
            (typeof survey.CorrectedSurvey.SetDefinitiveTime === 'number' && survey.CorrectedSurvey.SetDefinitiveTime < 86400000)) {
          survey.CorrectedSurvey.SetDefinitiveTime = null;
        }
        
        survey.CorrectedSurvey.SurveyCategory = this.isShortSurvey(survey)
          ? MxSSurveyCategoryEnum.Short
          : MxSSurveyCategoryEnum.Full;
        this.getMFMValues(survey.CorrectedSurvey);
        this.getCazValues(survey.CorrectedSurvey);
        this.getIFR1Values(survey.CorrectedSurvey);
        this.getIFR2Values(survey.CorrectedSurvey);
        this.getIcaValues(survey.CorrectedSurvey);
        this.setUncertaintyProperties(survey.CorrectedSurvey);
        this.getSurveyTotalTime(survey.CorrectedSurvey);
        this.getSurveyReturnTime(survey.CorrectedSurvey, 'SetDefinitiveTime', 'ReceiveTime', 'SurveyReturnTime');
        this.getSurveyReturnTime(survey.CorrectedSurvey, 'ProcessedTime', 'ReceiveTime', 'SurveyProcessTime');
        survey.CorrectedSurvey.GtRawQC = this.calculateGtRawQc(survey.CorrectedSurvey);
        survey.CorrectedSurvey.ToolfaceOffset = survey.Run.ToolfaceOffset ?? null;
        survey.CorrectedSurvey.Temperature = survey.Temperature;
        
        // Set IPM code based on Solution QCType
        const solution = survey.Run.Solutions.find(x => x.Id == survey.SolutionId);
        if (solution && solution.QCType >= MxSQCType.Dynamic) {
          survey.CorrectedSurvey.Ipm = solution.IPMToolCode || '';
        } else {
          survey.CorrectedSurvey.Ipm = '';
        }
        
        survey.CorrectedSurvey.Sigma = solution?.Sigma;
        survey.CorrectedSurvey.QCLimits = this.getSurveyQCLimits(well);
        const wayPoint = this.getRelateWaypoint(well.Waypoints, survey.CorrectedSurvey);
        if (wayPoint) {
          survey.CorrectedSurvey.MMBe = wayPoint?.BGGMBTotal;
          survey.CorrectedSurvey.MMDipe = wayPoint?.BGGMDip;
          survey.CorrectedSurvey.MMTotalDec = wayPoint?.BGGMDeclination;
        }
      }

      if (survey.CorrectedSurvey) {
        this.calculateQCDeltas(survey.CorrectedSurvey);
        this.assignQCLevels(survey.CorrectedSurvey, well.LowAzimuthQcLimit, well.HighAzimuthQcLimit, well.GtQcLimit);
      }
    });

    const runNumbers = this.generateRunNumbers(run);
    const runNumbersWithSlNoArr = this.generateRunNumbersWithSlNo(run);

    return {
      rawSurveys,
      shortSurveys,
      correctedSurveys: correctedSurveysForAnalysis,
      runNumbers,
      runNumbersWithSlNoArr
    };
  }

  getSurveyQCLimits(Well: Well): SurveyQCLimits | null {
    if (Well?.IsEnableStaticQc) {
      let qcLimits = new SurveyQCLimits();
      qcLimits.WellId = Well.Id,
        qcLimits.GtLimit = Well.GtQcLimit,
        qcLimits.BtLimit = Well.BtQcLimit,
        qcLimits.BtDipLimit = Well.BtDipQcLimit,
        qcLimits.DipLimit = Well.DipQcLimit,
        qcLimits.AzimLowLimit = Well.LowAzimuthQcLimit,
        qcLimits.AzimHighLimit = Well.HighAzimuthQcLimit
      return qcLimits;
    }
    return null;
  }

  calculateGtRawQc(correctedSurvey: { GTotal: number }): number | null {
    // Match WPF logic: if GTotal is null, return null (C# nullable arithmetic)
    if (correctedSurvey?.GTotal === null || correctedSurvey?.GTotal === undefined) {
      return null;
    }
    return (1 - correctedSurvey.GTotal) * -1;
  }

  getSurveyTotalTime(correctedSurvey: CorrectedSurvey): void {
    const atomicTime = this.getAtomicRigTime(correctedSurvey);
    if (atomicTime && correctedSurvey.SetDefinitiveTime) {
      // Calculate the difference using getSurveyReturnTime
      this.getSurveyReturnTime(correctedSurvey, 'SetDefinitiveTime', 'AtomicRigTime', 'SurveyTotalTime');
    } else {
      correctedSurvey.SurveyTotalTime = null;
    }
  }

  isAtomicTimeCalculationPossible(survey: CorrectedSurvey): boolean {
    return survey?.RigTimeOffset !== undefined && survey?.RigTimeOffset !== null;
  }

  public getAtomicRigTime(survey: CorrectedSurvey): Date | null {
    if (!this.isAtomicTimeCalculationPossible(survey)) {
      return null;
    }

    // Parse DateTime string components directly as UTC (matching C# unspecified DateTime)
    const surveyDateTime = this.parseDateTimeAsUTC(survey.DateTime as any);

    if (survey.RigTimeOffset === undefined || survey.RigTimeOffset === null) {
      // Store AtomicRigTime even when RigTimeOffset is null (matching C# behavior)
      return surveyDateTime;
    }

    // Store AtomicRigTime as a property so it can be used for SurveyTotalTime calculation
    const timeOffsetMilliseconds = this.timeHelper.getTimeSpanFromTicks(survey.RigTimeOffset);
    survey.AtomicRigTime = new Date(surveyDateTime.getTime() + timeOffsetMilliseconds);
    
    return survey.AtomicRigTime;
  }

  /**
   * Parse DateTime string as UTC (matching C# unspecified DateTime behavior)
   * Server sends "2025-12-05T18:21:00.95" - we treat these components as UTC directly
   */
  private parseDateTimeAsUTC(dateTimeInput: string | Date): Date {
    // Convert to string if it's a Date object
    const dateTimeString = typeof dateTimeInput === 'string' ? dateTimeInput : dateTimeInput.toISOString();
    
    // Parse the datetime string to extract components
    const parts = dateTimeString.match(/(\d{4})-(\d{2})-(\d{2})T(\d{2}):(\d{2}):(\d{2})(\.\d+)?/);
    if (!parts) {
      // Fallback to regular parsing if format doesn't match
      return new Date(dateTimeString);
    }

    const [, year, month, day, hour, minute, second, millisecondStr] = parts;
    const millisecond = millisecondStr ? parseFloat('0' + millisecondStr) * 1000 : 0;

    // Create Date using UTC components directly (matching C# unspecified DateTime)
    return new Date(Date.UTC(
      parseInt(year),
      parseInt(month) - 1, // JavaScript months are 0-indexed
      parseInt(day),
      parseInt(hour),
      parseInt(minute),
      parseInt(second),
      Math.round(millisecond)
    ));
  }

  getSurveyReturnTime(correctedSurvey, firstProp, secondProp, updateProp) {


    const TimeSpan = {
      days: 0,
      hours: 0,
      minutes: 0,
      seconds: 0,
      milliseconds: 0
    };
    if (correctedSurvey[firstProp] != null && correctedSurvey[secondProp] != null) {
      // Parse both dates properly - string dates from server are UTC, Date objects are already Date
      let a = typeof correctedSurvey[firstProp] === 'string' 
        ? this.parseDateTimeAsUTC(correctedSurvey[firstProp])
        : new Date(correctedSurvey[firstProp]);
      let b = typeof correctedSurvey[secondProp] === 'string'
        ? this.parseDateTimeAsUTC(correctedSurvey[secondProp])
        : new Date(correctedSurvey[secondProp]);

      let millisecondsDiff = a.getTime() - b.getTime();

      // Calculate each component step-by-step to avoid rounding issues
      TimeSpan.days = Math.trunc(millisecondsDiff / (1000 * 60 * 60 * 24));
      millisecondsDiff %= (1000 * 60 * 60 * 24);

      TimeSpan.hours = Math.trunc(millisecondsDiff / (1000 * 60 * 60));
      millisecondsDiff %= (1000 * 60 * 60);

      TimeSpan.minutes = Math.trunc(millisecondsDiff / (1000 * 60));
      millisecondsDiff %= (1000 * 60);

      TimeSpan.seconds = Math.trunc(millisecondsDiff / 1000);
      TimeSpan.milliseconds = millisecondsDiff % 1000;

      correctedSurvey[updateProp] = { ...TimeSpan }; // Create a copy to avoid mutation

      // return this.convert(correctedSurvey.SurveyReturnTime,'true');
    }

    return null;
  }



  formatDateToDDMMMYY(inputDate: string | Date): string {
    const dateObj = new Date(inputDate);
    const day = String(dateObj.getDate()).padStart(2, '0');
    const month = dateObj.toLocaleString('en-us', { month: 'short' });
    const year = String(dateObj.getFullYear() % 100).padStart(2, '0');
    const hours = String(dateObj.getHours()).padStart(2, '0');
    const minutes = String(dateObj.getMinutes()).padStart(2, '0');
    const seconds = String(dateObj.getSeconds()).padStart(2, '0');
    const milliseconds = String(dateObj.getMilliseconds()).padStart(3, '0');

    // Determine format based on inputDate specificity
    if (dateObj.getDate() > 1) { // Full date with day
      return `${day}-${month}-${year} ${hours}:${minutes}:${seconds}`;
    } else if (dateObj.getHours() > 0) { // Only hours, minutes, and seconds
      return `${hours}:${minutes}:${seconds}`;
    } else if (dateObj.getMinutes() > 0) { // Only minutes and seconds
      return `${minutes}:${seconds}`;
    } else { // Only seconds and milliseconds
      return `${seconds}.${milliseconds}`;
    }
  }



  getMFMValues(correctedSurvey: CorrectedSurvey) {
    if (correctedSurvey.SurveyStatus !== MxSSurveyStatus.New && correctedSurvey.Values) {
      const mfmValues = _.find(correctedSurvey.Values, { CalculationType: MxSCalculationType.MFM });
      correctedSurvey.MFMLC = mfmValues ? mfmValues.LongCollarAzimuth : null;
      correctedSurvey.MFMSC = mfmValues ? mfmValues.ShortCollarAzimuth : null;
      correctedSurvey.MFMNS = mfmValues ? mfmValues.NSDeparture : null;
      correctedSurvey.MFMEW = mfmValues ? mfmValues.EWDeparture : null;
      correctedSurvey.MFMTVD = mfmValues ? mfmValues.TVD : null;
      correctedSurvey.MFMBt = mfmValues ? mfmValues.BTotal : null;
      correctedSurvey.MFMDip = mfmValues ? mfmValues.Dip : null;
      correctedSurvey.MFMBv = mfmValues ? mfmValues.Bv : null;
      correctedSurvey.MFMBh = mfmValues ? mfmValues.Bh : null;
      correctedSurvey.MFMBtBzCalc = mfmValues ? mfmValues.BTotalBzCalc : null;
      correctedSurvey.MFMDipBzCalc = mfmValues ? mfmValues.DipBzCalc : null;
      correctedSurvey.MFMBtDipBzCalc = mfmValues ? mfmValues.BTotalDipBzCalc : null;
      correctedSurvey.MFMBtDipBzMeasured = mfmValues ? mfmValues.BTotalDipBzMeasured : null;
      correctedSurvey.MFMBvBzCalc = mfmValues ? mfmValues.BvBzCalc : null;
      correctedSurvey.MFMBhBzCalc = mfmValues ? mfmValues.BhBzCalc : null;
      correctedSurvey.MFMBzCalc = mfmValues ? mfmValues.BzCalc : null;
      correctedSurvey.MFMDec = mfmValues ? mfmValues.Declination : null;
    } else {
      correctedSurvey.MFMLC = null;
      correctedSurvey.MFMSC = null;
      correctedSurvey.MFMNS = null;
      correctedSurvey.MFMEW = null;
      correctedSurvey.MFMTVD = null;
      correctedSurvey.MFMBt = null;
      correctedSurvey.MFMDip = null;
      correctedSurvey.MFMBv = null;
      correctedSurvey.MFMBh = null;
      correctedSurvey.MFMBtBzCalc = null;
      correctedSurvey.MFMDipBzCalc = null;
      correctedSurvey.MFMBtDipBzCalc = null;
      correctedSurvey.MFMBtDipBzMeasured = null;
      correctedSurvey.MFMBvBzCalc = null;
      correctedSurvey.MFMBhBzCalc = null;
      correctedSurvey.MFMBzCalc = null;
      correctedSurvey.MFMDec = null;
    }
  }

  getCazValues(correctedSurvey: CorrectedSurvey) {
    if (correctedSurvey.SurveyStatus !== MxSSurveyStatus.New && correctedSurvey.Values) {
      const cazValues = _.find(correctedSurvey.Values, { CalculationType: MxSCalculationType.Caz });
      correctedSurvey.CazAz = cazValues ? cazValues.Azimuth : null;
      correctedSurvey.CazNS = cazValues ? cazValues.NSDeparture : null;
      correctedSurvey.CazEW = cazValues ? cazValues.EWDeparture : null;
      correctedSurvey.CazTVD = cazValues ? cazValues.TVD : null;
      correctedSurvey.CazBt = cazValues ? cazValues.BTotal : null;
      correctedSurvey.CazDip = cazValues ? cazValues.Dip : null;
      correctedSurvey.CazBtDip = cazValues ? cazValues.BTotalDip : null;
      correctedSurvey.CazBv = cazValues ? cazValues.Bv : null;
      correctedSurvey.CazBh = cazValues ? cazValues.Bh : null;
      correctedSurvey.CazBx = cazValues ? (cazValues.Bx !== null ? cazValues.Bx : 0) : null;
      correctedSurvey.CazBy = cazValues ? (cazValues.By !== null ? cazValues.By : 0) : null;
      correctedSurvey.CazBz = cazValues ? (cazValues.Bz !== null ? cazValues.Bz : 0) : null;
      correctedSurvey.CazBoxy = cazValues ? cazValues.Boxy : null;
    } else {
      correctedSurvey.CazAz = null;
      correctedSurvey.CazNS = null;
      correctedSurvey.CazEW = null;
      correctedSurvey.CazTVD = null;
      correctedSurvey.CazBt = null;
      correctedSurvey.CazDip = null;
      correctedSurvey.CazBtDip = null;
      correctedSurvey.CazBv = null;
      correctedSurvey.CazBh = null;
      correctedSurvey.CazBx = null;
      correctedSurvey.CazBy = null;
      correctedSurvey.CazBz = null;
      correctedSurvey.CazBoxy = null;
    }
  }

  getIFR1Values(correctedSurvey: CorrectedSurvey) {
    if (correctedSurvey.SurveyStatus !== MxSSurveyStatus.New && correctedSurvey.Values) {
      const ifr1Values = _.find(correctedSurvey.Values, { CalculationType: MxSCalculationType.IFR });
      correctedSurvey.IFR1LC = ifr1Values ? ifr1Values.LongCollarAzimuth : null;
      correctedSurvey.IFR1SC = ifr1Values ? ifr1Values.ShortCollarAzimuth : null;
      correctedSurvey.IFR1NS = ifr1Values ? ifr1Values.NSDeparture : null;
      correctedSurvey.IFR1EW = ifr1Values ? ifr1Values.EWDeparture : null;
      correctedSurvey.IFR1TVD = ifr1Values ? ifr1Values.TVD : null;
      correctedSurvey.IFR1Bt = ifr1Values ? ifr1Values.BTotal : null;
      correctedSurvey.IFR1Dip = ifr1Values ? ifr1Values.Dip : null;
      correctedSurvey.IFR1Bv = ifr1Values ? ifr1Values.Bv : null;
      correctedSurvey.IFR1Bh = ifr1Values ? ifr1Values.Bh : null;
      correctedSurvey.IFR1BtBzCalc = ifr1Values ? ifr1Values.BTotalBzCalc : null;
      correctedSurvey.IFR1DipBzCalc = ifr1Values ? ifr1Values.DipBzCalc : null;
      correctedSurvey.IFR1BtDipBzCalc = ifr1Values ? ifr1Values.BTotalDipBzCalc : null;
      correctedSurvey.IFR1BtDipBzMeasured = ifr1Values ? ifr1Values.BTotalDipBzMeasured : null;
      correctedSurvey.IFR1BvBzCalc = ifr1Values ? ifr1Values.BvBzCalc : null;
      correctedSurvey.IFR1BhBzCalc = ifr1Values ? ifr1Values.BhBzCalc : null;
      correctedSurvey.IFR1BzCalc = ifr1Values ? ifr1Values.BzCalc : null;
      correctedSurvey.IFR1Dec = ifr1Values ? ifr1Values.Declination : null;
    } else {
      correctedSurvey.IFR1LC = null;
      correctedSurvey.IFR1SC = null;
      correctedSurvey.IFR1NS = null;
      correctedSurvey.IFR1EW = null;
      correctedSurvey.IFR1TVD = null;
      correctedSurvey.IFR1Bt = null;
      correctedSurvey.IFR1Dip = null;
      correctedSurvey.IFR1Bv = null;
      correctedSurvey.IFR1Bh = null;
      correctedSurvey.IFR1BtBzCalc = null;
      correctedSurvey.IFR1DipBzCalc = null;
      correctedSurvey.IFR1BtDipBzCalc = null;
      correctedSurvey.IFR1BtDipBzMeasured = null;
      correctedSurvey.IFR1BvBzCalc = null;
      correctedSurvey.IFR1BhBzCalc = null;
      correctedSurvey.IFR1BzCalc = null;
      correctedSurvey.IFR1Dec = null;
    }
  }

  getIFR2Values(correctedSurvey: CorrectedSurvey) {
    if (correctedSurvey.SurveyStatus !== MxSSurveyStatus.New && correctedSurvey.Values) {
      const ifr2Values = _.find(correctedSurvey.Values, { CalculationType: MxSCalculationType.IIFR });
      correctedSurvey.IFR2LC = ifr2Values ? ifr2Values.LongCollarAzimuth : null;
      correctedSurvey.IFR2SC = ifr2Values ? ifr2Values.ShortCollarAzimuth : null;
      correctedSurvey.IFR2NS = ifr2Values ? ifr2Values.NSDeparture : null;
      correctedSurvey.IFR2EW = ifr2Values ? ifr2Values.EWDeparture : null;
      correctedSurvey.IFR2TVD = ifr2Values ? ifr2Values.TVD : null;
      correctedSurvey.IFR2Bt = ifr2Values ? ifr2Values.BTotal : null;
      correctedSurvey.IFR2Dip = ifr2Values ? ifr2Values.Dip : null;
      correctedSurvey.IFR2Bv = ifr2Values ? ifr2Values.Bv : null;
      correctedSurvey.IFR2Bh = ifr2Values ? ifr2Values.Bh : null;
      correctedSurvey.IFR2BtBzCalc = ifr2Values ? ifr2Values.BTotalBzCalc : null;
      correctedSurvey.IFR2DipBzCalc = ifr2Values ? ifr2Values.DipBzCalc : null;
      correctedSurvey.IFR2BtDipBzCalc = ifr2Values ? ifr2Values.BTotalDipBzCalc : null;
      correctedSurvey.IFR2BtDipBzMeasured = ifr2Values ? ifr2Values.BTotalDipBzMeasured : null;
      correctedSurvey.IFR2BvBzCalc = ifr2Values ? ifr2Values.BvBzCalc : null;
      correctedSurvey.IFR2BhBzCalc = ifr2Values ? ifr2Values.BhBzCalc : null;
      correctedSurvey.IFR2BzCalc = ifr2Values ? ifr2Values.BzCalc : null;
      correctedSurvey.IFR2Dec = ifr2Values ? ifr2Values.Declination : null;
    } else {
      correctedSurvey.IFR2LC = null;
      correctedSurvey.IFR2SC = null;
      correctedSurvey.IFR2NS = null;
      correctedSurvey.IFR2EW = null;
      correctedSurvey.IFR2TVD = null;
      correctedSurvey.IFR2Bt = null;
      correctedSurvey.IFR2Dip = null;
      correctedSurvey.IFR2Bv = null;
      correctedSurvey.IFR2Bh = null;
      correctedSurvey.IFR2BtBzCalc = null;
      correctedSurvey.IFR2DipBzCalc = null;
      correctedSurvey.IFR2BtDipBzCalc = null;
      correctedSurvey.IFR2BtDipBzMeasured = null;
      correctedSurvey.IFR2BvBzCalc = null;
      correctedSurvey.IFR2BhBzCalc = null;
      correctedSurvey.IFR2BzCalc = null;
      correctedSurvey.IFR2Dec = null;
    }
  }

  getIcaValues(correctedSurvey: CorrectedSurvey) {
    if (correctedSurvey.SurveyStatus !== MxSSurveyStatus.New && correctedSurvey.Values) {
      const icaValues = _.find(correctedSurvey.Values, { CalculationType: MxSCalculationType.Ica });
      correctedSurvey.IcaGxyzInc = icaValues ? icaValues.GxyzInclination : null;
      correctedSurvey.IcaGx = icaValues ? (icaValues.Gx !== null ? icaValues.Gx : 0) : null;
      correctedSurvey.IcaGy = icaValues ? (icaValues.Gy !== null ? icaValues.Gy : 0) : null;
      correctedSurvey.IcaGz = icaValues ? (icaValues.Gz !== null ? icaValues.Gz : 0) : null;
      correctedSurvey.IcaGt = icaValues ? icaValues.GTotal : null;
      correctedSurvey.IcaGoxy = icaValues ? icaValues.Goxy : null;
    } else {
      correctedSurvey.IcaGxyzInc = null;
      correctedSurvey.IcaGx = null;
      correctedSurvey.IcaGy = null;
      correctedSurvey.IcaGz = null;
      correctedSurvey.IcaGt = null;
      correctedSurvey.IcaGoxy = null;
    }
  }


  getRelateWaypoint(waypoints: Waypoint[], correctedSurvey: CorrectedSurvey): Waypoint | undefined {
    return waypoints?.find(
      (wp: Waypoint) => Number(wp.StartDepth) <= correctedSurvey.RawSurvey.Depth &&
        wp.EndDepth > correctedSurvey.RawSurvey.Depth.toString()
    );
  }



  filterAndSortCorrectedSurveys(rawSurveys: any[]): any[] {
    const correctedSurveys = rawSurveys
      .filter(survey => survey.CorrectedSurvey && !this.isShortSurvey(survey) && survey.CorrectedSurvey.state !== MxSState.Deleted)
      .map(survey => survey.CorrectedSurvey)
      .flat();

    return correctedSurveys.filter(survey => survey != null && survey.State !== MxSState.Deleted)
      .sort((a, b) => a.Depth !== b.Depth ? a.Depth - b.Depth : a.DateTime - b.DateTime);
  }

  calculateQCDeltas(correctedSurvey: any): void {
    const getDelta = (nom: number | null | undefined, sol: number | null | undefined): number | null => {
      if (nom == null || sol == null) return null; // Return null if either is null or undefined
      return nom - sol; // Calculate delta if both are valid numbers
    };

    correctedSurvey.BtQcDelta = getDelta(correctedSurvey.NomBt, correctedSurvey.SolBt) !== null
      ? -1 * getDelta(correctedSurvey.NomBt, correctedSurvey.SolBt)!
      : null;

    correctedSurvey.GtQcDelta = getDelta(correctedSurvey.NomGt, correctedSurvey.SolGt) !== null
      ? -1 * getDelta(correctedSurvey.NomGt, correctedSurvey.SolGt)!
      : null;

    correctedSurvey.DipQcDelta = getDelta(correctedSurvey.NomDip, correctedSurvey.SolDip) !== null
      ? -1 * getDelta(correctedSurvey.NomDip, correctedSurvey.SolDip)!
      : null;

    correctedSurvey.BtDipQcDelta = getDelta(correctedSurvey.NomBtDip, correctedSurvey.SolBtDip) !== null
      ? -1 * getDelta(correctedSurvey.NomBtDip, correctedSurvey.SolBtDip)! : null;

    correctedSurvey.InclinationDelta = getDelta(correctedSurvey.MWDInclination, correctedSurvey.RigInclination);

    correctedSurvey.AzimuthLcQcDelta = getDelta(correctedSurvey.NomAzimLc, correctedSurvey.SolAzmLc);

    correctedSurvey.AzimuthScQcDelta = getDelta(correctedSurvey.NomAzimSc, correctedSurvey.SolAzmSc);
  }



  assignQCLevels(correctedSurvey: any, lowAzimuthQcLimit: any, highAzimuthQcLimit: any, gtQcLimit: any): void {
    this.assignSpecificQCLevels(correctedSurvey, lowAzimuthQcLimit, highAzimuthQcLimit, gtQcLimit);
  }

  setAllQCLevelsToNormal(correctedSurvey: any): void {
    correctedSurvey.BtLevel = MxSQCLevel.Normal;
    correctedSurvey.InclinationLevel = MxSQCLevel.Normal;
    correctedSurvey.AzimScLevel = MxSQCLevel.Normal;
    correctedSurvey.AzimLcLevel = MxSQCLevel.Normal;
    correctedSurvey.GtLevel = MxSQCLevel.Normal;
    correctedSurvey.DipLevel = MxSQCLevel.Normal;
    correctedSurvey.BtDipLevel = MxSQCLevel.Normal;
  }

  assignSpecificQCLevels(correctedSurvey: any, lowAzimuthQcLimit: any, highAzimuthQcLimit: any, gtQcLimit): void {
    if (this.isNoQCLimitsAppliable(correctedSurvey)) {
      this.setAllQCLevelsToNormal(correctedSurvey);
      return;
    }

    const getQCLevelTwoRanks = (sol: number | null, nom: number | null, limit: number | null) => {
      return sol === null || nom === null || limit === null
        ? null
        : this.getTwoRanksQCLevel(sol, nom, limit);
    };

    const getQCLevelThreeRanks = (value: number | null, rigValue: number | null) => {
      return value === null || rigValue === null
        ? null
        : this.getThreeRanksQCLevel(value, rigValue, lowAzimuthQcLimit, highAzimuthQcLimit);
    };

    correctedSurvey.BtLevel = getQCLevelTwoRanks(correctedSurvey.SolBt, correctedSurvey.NomBt, correctedSurvey.BtLimit);
    correctedSurvey.InclinationLevel = getQCLevelThreeRanks(correctedSurvey.MWDInclination ?? 0, correctedSurvey.RigInclination ?? 0);

    if (correctedSurvey.AzimuthType !== MxSAzimuthTypeEnum.ShortCollar) {
      correctedSurvey.AzimScLevel = MxSQCLevel.Normal;
    } else {
      correctedSurvey.AzimScLevel = getQCLevelThreeRanks(correctedSurvey.MWDShortCollar ?? 0, correctedSurvey.RigAzimuthSC ?? 0);
    }

    if (correctedSurvey.AzimuthType !== MxSAzimuthTypeEnum.LongCollar) {
      correctedSurvey.AzimLcLevel = MxSQCLevel.Normal;
    } else {
      correctedSurvey.AzimLcLevel = getQCLevelThreeRanks(correctedSurvey.MWDLongCollar ?? 0, correctedSurvey.RigAzimuthLC ?? 0);
    }

    correctedSurvey.GtLevel = getQCLevelTwoRanks(correctedSurvey.SolGt ?? 0, correctedSurvey.NomGt ?? 0, gtQcLimit ?? 0);

    correctedSurvey.DipLevel = getQCLevelTwoRanks(correctedSurvey.SolDip ?? 0, correctedSurvey.NomDip ?? 0, correctedSurvey.DipLimit ?? 0);

    correctedSurvey.BtDipLevel = getQCLevelTwoRanks(correctedSurvey.SolBtDip ?? 0, correctedSurvey.NomBtDip ?? 0, correctedSurvey.BtDipLimit ?? 0);
  }




  generateRunNumbers(run: any): any[] {
    // Ensure value is always a string for consistent comparison with selectedRunNumber
    return [{ text: `${run.RunNumber}${run.SerialNumber ? ` - ${run.SerialNumber}` : ''}`, value: run.RunNumber?.toString() }];
  }

  generateRunNumbersWithSlNo(run: any): any[] {
    // Ensure value is always a string for consistent comparison with selectedRunNumber
    return [{ text: `${run.RunNumber}${run.SerialNumber ? ` - ${run.SerialNumber}` : ''}`, value: run.RunNumber?.toString() }];
  }





  isShortSurvey(rawSurvey: RawSurvey): boolean {
    const values: (number | null)[] = [rawSurvey.Bx, rawSurvey.By, rawSurvey.Bz, rawSurvey.Gx, rawSurvey.Gy, rawSurvey.Gz];
    return this.isAllNull(values);
  }


  isAllNull(list: (number | null)[]): boolean {
    return list.every(item => item === null);
  }

  getTwoRanksQCLevel(toQC: number, baseQC: number, limitQC: number): MxSQCLevel {
    return Math.abs(toQC - baseQC) < Math.abs(limitQC) ? MxSQCLevel.Normal : MxSQCLevel.Error;
  }

  getThreeRanksQCLevel(toQC: number, baseQC: number, limitQCLow: number, limitQCHigh: number): MxSQCLevel {
    const delta = Math.abs(toQC - baseQC);
    if (delta < Math.abs(limitQCLow)) {
      return MxSQCLevel.Normal;
    }
    if (delta < Math.abs(limitQCHigh)) {
      return MxSQCLevel.Warning;
    }
    return MxSQCLevel.Error;
  }

  isNoQCLimitsAppliable(CorrectedSurvey): boolean {
    const status = CorrectedSurvey?.SurveyStatus as MxSSurveyStatus;
    return this.UnsettledSurveyStatuses.includes(status) || CorrectedSurvey.QCLimits === null;
  }

  // Helper methods to get uncertainty values (replicating backend computed properties)
  private getUncertaintyValue(survey: any): any {
    if (!survey.UncertaintyValues || survey.UncertaintyValues.length === 0) {
      return null;
    }
    // Find the last uncertainty value that is not deleted (replicating backend logic)
    const uncertaintyValues = survey.UncertaintyValues.filter((item: any) => item.State !== MxSState.Deleted);
    return uncertaintyValues.length > 0 ? uncertaintyValues[uncertaintyValues.length - 1] : null;
  }

  getUncertaintySigmaN(survey: any): number | null {
    const uncertaintyValue = this.getUncertaintyValue(survey);
    return uncertaintyValue ? (uncertaintyValue.SigmaN ?? null) : null;
  }

  getUncertaintySigmaH(survey: any): number | null {
    const uncertaintyValue = this.getUncertaintyValue(survey);
    return uncertaintyValue ? (uncertaintyValue.SigmaH ?? null) : null;
  }

  getUncertaintySigmaL(survey: any): number | null {
    const uncertaintyValue = this.getUncertaintyValue(survey);
    return uncertaintyValue ? (uncertaintyValue.SigmaL ?? null) : null;
  }

  getUncertaintySigmaA(survey: any): number | null {
    const uncertaintyValue = this.getUncertaintyValue(survey);
    return uncertaintyValue ? (uncertaintyValue.SigmaA ?? null) : null;
  }

  getUncertaintySigmaE(survey: any): number | null {
    const uncertaintyValue = this.getUncertaintyValue(survey);
    return uncertaintyValue ? (uncertaintyValue.SigmaE ?? null) : null;
  }

  getUncertaintySigmaV(survey: any): number | null {
    const uncertaintyValue = this.getUncertaintyValue(survey);
    return uncertaintyValue ? (uncertaintyValue.SigmaV ?? null) : null;
  }

  getUncertaintyHMajSA(survey: any): number | null {
    const uncertaintyValue = this.getUncertaintyValue(survey);
    return uncertaintyValue ? (uncertaintyValue.HMajSA ?? null) : null;
  }

  getUncertaintyHMinSA(survey: any): number | null {
    const uncertaintyValue = this.getUncertaintyValue(survey);
    return uncertaintyValue ? (uncertaintyValue.HMinSA ?? null) : null;
  }

  getUncertaintySemiAx1(survey: any): number | null {
    const uncertaintyValue = this.getUncertaintyValue(survey);
    return uncertaintyValue ? (uncertaintyValue.SemiAx1 ?? null) : null;
  }

  getUncertaintySemiAx2(survey: any): number | null {
    const uncertaintyValue = this.getUncertaintyValue(survey);
    return uncertaintyValue ? (uncertaintyValue.SemiAx2 ?? null) : null;
  }

  getUncertaintySemiAx3(survey: any): number | null {
    const uncertaintyValue = this.getUncertaintyValue(survey);
    return uncertaintyValue ? (uncertaintyValue.SemiAx3 ?? null) : null;
  }

  getUncertaintyBiasA(survey: any): number | null {
    const uncertaintyValue = this.getUncertaintyValue(survey);
    return uncertaintyValue ? (uncertaintyValue.BiasA ?? null) : null;
  }

  getUncertaintyBiasE(survey: any): number | null {
    const uncertaintyValue = this.getUncertaintyValue(survey);
    return uncertaintyValue ? (uncertaintyValue.BiasE ?? null) : null;
  }

  getUncertaintyBiasH(survey: any): number | null {
    const uncertaintyValue = this.getUncertaintyValue(survey);
    return uncertaintyValue ? (uncertaintyValue.BiasH ?? null) : null;
  }

  getUncertaintyBiasL(survey: any): number | null {
    const uncertaintyValue = this.getUncertaintyValue(survey);
    return uncertaintyValue ? (uncertaintyValue.BiasL ?? null) : null;
  }

  getUncertaintyBiasN(survey: any): number | null {
    const uncertaintyValue = this.getUncertaintyValue(survey);
    return uncertaintyValue ? (uncertaintyValue.BiasN ?? null) : null;
  }

  getUncertaintyBiasV(survey: any): number | null {
    const uncertaintyValue = this.getUncertaintyValue(survey);
    return uncertaintyValue ? (uncertaintyValue.BiasV ?? null) : null;
  }

  getUncertaintyCorrHL(survey: any): number | null {
    const uncertaintyValue = this.getUncertaintyValue(survey);
    return uncertaintyValue ? (uncertaintyValue.CorrHL ?? null) : null;
  }

  getUncertaintyCorrHA(survey: any): number | null {
    const uncertaintyValue = this.getUncertaintyValue(survey);
    return uncertaintyValue ? (uncertaintyValue.CorrHA ?? null) : null;
  }

  getUncertaintyCorrLA(survey: any): number | null {
    const uncertaintyValue = this.getUncertaintyValue(survey);
    return uncertaintyValue ? (uncertaintyValue.CorrLA ?? null) : null;
  }

  getUncertaintyCovEE(survey: any): number | null {
    const uncertaintyValue = this.getUncertaintyValue(survey);
    return uncertaintyValue ? (uncertaintyValue.CovEE ?? null) : null;
  }

  getUncertaintyCovEV(survey: any): number | null {
    const uncertaintyValue = this.getUncertaintyValue(survey);
    return uncertaintyValue ? (uncertaintyValue.CovEV ?? null) : null;
  }

  getUncertaintyCovNE(survey: any): number | null {
    const uncertaintyValue = this.getUncertaintyValue(survey);
    return uncertaintyValue ? (uncertaintyValue.CovNE ?? null) : null;
  }

  getUncertaintyCovNN(survey: any): number | null {
    const uncertaintyValue = this.getUncertaintyValue(survey);
    return uncertaintyValue ? (uncertaintyValue.CovNN ?? null) : null;
  }

  getUncertaintyCovNV(survey: any): number | null {
    const uncertaintyValue = this.getUncertaintyValue(survey);
    return uncertaintyValue ? (uncertaintyValue.CovNV ?? null) : null;
  }

  getUncertaintyCovVV(survey: any): number | null {
    const uncertaintyValue = this.getUncertaintyValue(survey);
    return uncertaintyValue ? (uncertaintyValue.CovVV ?? null) : null;
  }

  getUncertaintyRotAng(survey: any): number | null {
    const uncertaintyValue = this.getUncertaintyValue(survey);
    return uncertaintyValue ? (uncertaintyValue.RotAng ?? null) : null;
  }

  getUncertaintyToolCode(survey: any): string | null {
    const uncertaintyValue = this.getUncertaintyValue(survey);
    return uncertaintyValue ? (uncertaintyValue.ToolCode ?? null) : null;
  }

  // Method to populate all uncertainty properties on the corrected survey
  setUncertaintyProperties(correctedSurvey: any): void {
    correctedSurvey.UncertaintySigmaN = this.getUncertaintySigmaN(correctedSurvey);
    correctedSurvey.UncertaintySigmaH = this.getUncertaintySigmaH(correctedSurvey);
    correctedSurvey.UncertaintySigmaL = this.getUncertaintySigmaL(correctedSurvey);
    correctedSurvey.UncertaintySigmaA = this.getUncertaintySigmaA(correctedSurvey);
    correctedSurvey.UncertaintySigmaE = this.getUncertaintySigmaE(correctedSurvey);
    correctedSurvey.UncertaintySigmaV = this.getUncertaintySigmaV(correctedSurvey);
    correctedSurvey.UncertaintyHMajSA = this.getUncertaintyHMajSA(correctedSurvey);
    correctedSurvey.UncertaintyHMinSA = this.getUncertaintyHMinSA(correctedSurvey);
    correctedSurvey.UncertaintySemiAx1 = this.getUncertaintySemiAx1(correctedSurvey);
    correctedSurvey.UncertaintySemiAx2 = this.getUncertaintySemiAx2(correctedSurvey);
    correctedSurvey.UncertaintySemiAx3 = this.getUncertaintySemiAx3(correctedSurvey);
    correctedSurvey.UncertaintyBiasA = this.getUncertaintyBiasA(correctedSurvey);
    correctedSurvey.UncertaintyBiasE = this.getUncertaintyBiasE(correctedSurvey);
    correctedSurvey.UncertaintyBiasH = this.getUncertaintyBiasH(correctedSurvey);
    correctedSurvey.UncertaintyBiasL = this.getUncertaintyBiasL(correctedSurvey);
    correctedSurvey.UncertaintyBiasN = this.getUncertaintyBiasN(correctedSurvey);
    correctedSurvey.UncertaintyBiasV = this.getUncertaintyBiasV(correctedSurvey);
    correctedSurvey.UncertaintyCorrHL = this.getUncertaintyCorrHL(correctedSurvey);
    correctedSurvey.UncertaintyCorrHA = this.getUncertaintyCorrHA(correctedSurvey);
    correctedSurvey.UncertaintyCorrLA = this.getUncertaintyCorrLA(correctedSurvey);
    correctedSurvey.UncertaintyCovEE = this.getUncertaintyCovEE(correctedSurvey);
    correctedSurvey.UncertaintyCovEV = this.getUncertaintyCovEV(correctedSurvey);
    correctedSurvey.UncertaintyCovNE = this.getUncertaintyCovNE(correctedSurvey);
    correctedSurvey.UncertaintyCovNN = this.getUncertaintyCovNN(correctedSurvey);
    correctedSurvey.UncertaintyCovNV = this.getUncertaintyCovNV(correctedSurvey);
    correctedSurvey.UncertaintyCovVV = this.getUncertaintyCovVV(correctedSurvey);
    correctedSurvey.UncertaintyRotAng = this.getUncertaintyRotAng(correctedSurvey);
    correctedSurvey.UncertaintyToolCode = this.getUncertaintyToolCode(correctedSurvey);
  }
}
