import { MxSConstant } from "../constants/MxSConstant";
import { CartCordsUnitSets, CartCordsUnitSetsDescriptions } from "../enums/MxSCartCordsUnitSets";
import { MxSCartesianCordsUnitOptions } from "../enums/MxSCartesianCordsUnitOptions";
import { MxSLocationUnitEnum } from "../enums/MxSLOCUnit";
import { MxSUnitSystemEnum } from "../enums/MxSUnitSystemEnum";
import { RawSurvey } from "../models/RawSurvey ";

export function getUTCNow(): Date {
  // Create a Date where local time components match UTC time components
  // This ensures the date displays as UTC in the UI (not local time)
  return new Date();
}

export class FormatHelper {

  public static sortRawSurveys(rawSurveys: RawSurvey[]) {
    rawSurveys.sort(s => s.Depth);
  }

  public static ToGeoLatitudeString(latitude: string, isGeoDecimal: boolean): string {
    let processedValue = this.PreprocessGeographicString(latitude, isGeoDecimal);
    let latitudeNum = this.ParseGeographicLatitude(processedValue);
    //return this.ParseGeoLatitudeToString(latitudeNum, isGeoDecimal);
    if (!Number.isFinite(latitudeNum) || isNaN(latitudeNum)) {
      return '';
    }

    if (Math.abs(latitudeNum) > 90) {
      latitudeNum = 0;
    }

    return (isGeoDecimal ? Math.abs(latitudeNum).toFixed(8) + ' ' : this.ToDegMinSec(latitudeNum, 4)) + (Math.sign(latitudeNum) < 0 ? ' S' : ' N');
    // return this.(latitudeNum, 4) + (Math.sign(latitudeNum) < 0 ? ' S' : ' N');
  }

  public static GetTheoreticalGravity(latitude: string, isGeoDecimal: boolean): number {

    let processedValue = this.PreprocessGeographicString(latitude, isGeoDecimal);
    let latitudeNum = this.ParseGeographicLatitude(processedValue);
    return latitudeNum;
  }

  public static ToGeoLongitudeString(longitude: string, isGeoDecimal: boolean): string {
    let processedValue = this.PreprocessGeographicString(longitude, isGeoDecimal);
    let longitudeNum = this.ParseGeographicLongitude(processedValue);
    // return this.ParseGeoLongitudeToString(longitudeNum, isGeoDecimal);
    if (!Number.isFinite(longitudeNum) || isNaN(longitudeNum) || longitudeNum < -180 || longitudeNum > 360) {
      return '';
    }

    if (longitudeNum > 180) {
      longitudeNum -= 360;
    }

    return (isGeoDecimal ? Math.abs(longitudeNum).toFixed(8) + ' ' : this.ToDegMinSec(longitudeNum, 4)) + (Math.sign(longitudeNum) < 0 ? ' W' : ' E');
  }

  public static ParseGeoLatitudeToDouble(latitude: string): number {
    let processedValue = this.PreprocessGeographicString(latitude, false);
    return this.ParseGeographicLatitude(processedValue);
  }

  public static ParseGeoLongitudeToDouble(longitude: string): number {
    let processedValue = this.PreprocessGeographicString(longitude, false);
    return this.ParseGeographicLongitude(processedValue);
  }

  public static ParseGeoMagSettingLongitudeToString(longitude: number, isGeoDecimal: boolean = true): string {
    if (longitude === null || !Number.isFinite(longitude) || isNaN(longitude)) {
      return '0° 0\' 0.0000" E';
    }

    if (longitude === 0) {
      return '0° 0\' 0.0000" E';
    }

    if (longitude > 180) {
      longitude -= 360;
    }

    return this.ToDegMinSec(longitude, 4) + (Math.sign(longitude) < 0 ? ' W' : ' E');
  }

  public static ParseGeoLongitudeToString(longitude: number, isGeoDecimal: boolean = false): string {
    // Condition 3: Null/undefined/invalid - return empty
    if (longitude === null || longitude === undefined || !Number.isFinite(longitude) || isNaN(longitude) || longitude < -180 || longitude > 360) {
      return '';
    }

    if (longitude > 180) {
      longitude -= 360;
    }

    // Condition 2: Zero or very small values - show 0.00000000 E/W
    if (Math.abs(longitude) < 1e-6) {
      return isGeoDecimal ? '0.00000000 E' : '0° 0\' 0.0000" E';
    }

    // Condition 1: Valid data - show formatted value
    return (isGeoDecimal ? Math.abs(longitude).toFixed(8) + ' ' : this.ToDegMinSec(longitude, 4)) + (Math.sign(longitude) < 0 ? ' W' : ' E');
  }


  public static ParseGeoLatitudeToString(latitude: number, isGeoDecimal: boolean = false): string {
    // Condition 3: Null/undefined/invalid/out of range - return empty
    if (latitude === null || latitude === undefined || !Number.isFinite(latitude) || isNaN(latitude) || Math.abs(latitude) > 90) {
      return '';
    }

    // Condition 2: Zero or very small values - show 0.00000000 N/S
    if (Math.abs(latitude) < 1e-6) {
      return isGeoDecimal ? '0.00000000 N' : '0° 0\' 0.0000" N';
    }

    // Condition 1: Valid data - show formatted value
    return (isGeoDecimal ? Math.abs(latitude).toFixed(8) + ' ' : this.ToDegMinSec(latitude, 4)) + (Math.sign(latitude) < 0 ? ' S' : ' N');
  }

  public static ParseGeoMagSettingLatitudeToString(latitude: number, isGeoDecimal: boolean = true): string {
    if (latitude === null || !Number.isFinite(latitude) || isNaN(latitude)) {
      return '0° 0\' 0.0000" N';
    }

    if (Math.abs(latitude) > 90) {
      latitude = 0;
    }

    if (Math.abs(latitude) < 1e-6) {
      return '0° 0\' 0.0000" N';
    }
    return this.ToDegMinSec(latitude, 4) + (Math.sign(latitude) < 0 ? ' S' : ' N');
  }
  //PRIVATE
  private static ToDegMinSec(value: number, digits: number): string {
    const s = value * 3600;
    const abs = Math.abs(s);
    const ns = Math.round(abs * Math.pow(10, digits)) / Math.pow(10, digits);
    const totalWholeSeconds = Math.floor(ns);
    const fr = ns - totalWholeSeconds;
    const d = Math.floor(totalWholeSeconds / 3600);
    const m = Math.floor((totalWholeSeconds % 3600) / 60);
    const se = totalWholeSeconds % 60;
    return `${d}° ${m}' ${se + fr.toFixed(digits).substring(1)}" `;
  }
  // public static ToDegMinSec(decimalDegrees: number, decimalPlaces: number): string {
  //   const absolute = Math.abs(decimalDegrees);
  //   const degrees = Math.floor(absolute);
  //   const minutes = Math.floor((absolute - degrees) * 60);
  //   const seconds = ((absolute - degrees - minutes / 60) * 3600).toFixed(decimalPlaces);

  //   return `${degrees}° ${minutes}' ${seconds}"`;
  // }

  public static ParseGeographicLatitude(latitude: string): number {

    if(!latitude){
      return
    }

    if (latitude.trim() === "") {
      return NaN;
    }

    let nHemisphere: number = 1;
    latitude = latitude.toUpperCase().trim();

    // Detect hemisphere by the last ALPHABETIC character (skip trailing
    // punctuation like the quote mark added by PreprocessGeographicString,
    // and match case-insensitively after the toUpperCase above).
    // PreprocessGeographicString strips spaces before the tag, so the previous
    // ' N' / ' S' checks (with leading space) silently failed and southern
    // latitudes were parsed as positive, breaking coordinate conversions.
    const hemMatch = latitude.match(/([NS])[^A-Z]*$/);
    if (hemMatch) {
      const tagIdx = latitude.lastIndexOf(hemMatch[1]);
      nHemisphere = hemMatch[1] === 'S' ? -1 : 1;
      latitude = (latitude.substring(0, tagIdx) + latitude.substring(tagIdx + 1)).trim();
    }

    if (latitude.startsWith("-")) {
      nHemisphere = -1;
      latitude = latitude.substring(1).trim();
    }

    const par: number = this.ParseDegMinSec(latitude);
    return isNaN(par) ? NaN : nHemisphere * Math.abs(par);
  }

  private static ParseDegMinSec(value: string): number {
    let dValue: number = NaN;
    const sSearch: string = " °'\"";

    let containsAnySearchChar = false;
    for (let i = 0; i < sSearch.length; i++) {
      if (value.includes(sSearch[i])) {
        containsAnySearchChar = true;
        break;
      }
    }

    if (!containsAnySearchChar) {
      if (!isNaN(parseFloat(value))) {
        dValue = parseFloat(value);
      } else {
        return NaN;
      }
    } else {
      let d, m, s;
      const ss: string[] = value.split(new RegExp(`[${sSearch}]`)).filter(part => part !== "");

      if (ss.length >= 3 && !isNaN(parseFloat(ss[0])) && !isNaN(parseFloat(ss[1])) && !isNaN(parseFloat(ss[2]))) {
        d = parseFloat(ss[0]);
        m = parseFloat(ss[1]);
        s = parseFloat(ss[2]);
        dValue = d + m / 60.0 + s / 3600.0;
      } else {
        return NaN;
      }
    }

    return dValue;
  }

  public static PreprocessGeographicString(geographicCoordinate: string, isGeoDecimal: boolean): string {

    if(!geographicCoordinate){
      return
    }

    if (typeof geographicCoordinate !== 'string') {
      geographicCoordinate = String(geographicCoordinate);
    }

    // Handle scientific notation (e.g., "8.839e-8") which breaks DMS parsing.
    // Convert to fixed-point decimal string so downstream parsers handle it correctly.
    if (/^-?\d+(\.\d+)?e[+-]?\d+$/i.test(geographicCoordinate.trim())) {
      const num = Number(geographicCoordinate);
      if (Number.isFinite(num)) {
        geographicCoordinate = num.toFixed(10);
      }
    }

    if ( geographicCoordinate.trim() === "") {
      return geographicCoordinate;
    }

    if (isGeoDecimal) {
      return this.RemoveIllegalInNumeralString(geographicCoordinate);
    }
    else {
      const nsew: string = "NSEW";
      let tag: string = "";
      geographicCoordinate = geographicCoordinate.trim();

      let indexOfNSEW = -1;
      for (let i = 0; i < nsew.length; i++) {
        if (geographicCoordinate.includes(nsew[i])) {
          indexOfNSEW = geographicCoordinate.indexOf(nsew[i]);
          break;
        }
      }

      if (indexOfNSEW === geographicCoordinate.length - 1) {
        tag = geographicCoordinate.substring(geographicCoordinate.length - 1);
        geographicCoordinate = geographicCoordinate.substring(0, geographicCoordinate.length - 1);
      }

      const sa: string[] = geographicCoordinate.split(" ").filter(part => part !== "");
      let d: string = "00";
      let m: string = "00";
      let s: string = "00.0000";

      for (let i = 0; i < sa.length; i++) {
        if (i === 0) {
          d = sa[i];
        }
        if (i === 1) {
          m = sa[i];
        }
        if (i === 2) {
          s = sa[i];
        }
        if (i > 2) {
          s += sa[i];
        }
      }

      geographicCoordinate = `${d}°${m}'${s}"${tag}`;
    }

    return geographicCoordinate;
  }

  private static RemoveIllegalInNumeralString(numeralString: string): string {
    if (numeralString.trim() === "") {
      return numeralString;
    }

    const illegal: string[] = [' '];
    return numeralString.trim().split(illegal.join("")).join("");
  }

  public static ParseGeographicLongitude(longitude: string): number {
    if(!longitude){
      return
    }

    if (longitude.trim() === "") {
      return NaN;
    }

    let nHemisphere: number = 1;
    longitude = longitude.toUpperCase().trim();

    // Detect hemisphere by the last ALPHABETIC character (skip trailing
    // punctuation like the quote mark added by PreprocessGeographicString,
    // and match case-insensitively after the toUpperCase above). Restricted
    // to E/W to avoid matching unrelated letters elsewhere in the string.
    const hemMatch = longitude.match(/([EW])[^A-Z]*$/);
    if (hemMatch) {
      const tagIdx = longitude.lastIndexOf(hemMatch[1]);
      nHemisphere = hemMatch[1] === 'W' ? -1 : 1;
      longitude = (longitude.substring(0, tagIdx) + longitude.substring(tagIdx + 1)).trim();
    }

    if (longitude.startsWith("-")) {
      nHemisphere = -1;
      longitude = longitude.substring(1).trim();
    }

    const dValue: number = this.ParseDegMinSec(longitude);
    if (isNaN(dValue)) {
      return NaN;
    }

    return nHemisphere === 1 ? Math.abs(dValue) : 360 - Math.abs(dValue);
  }

  // public static getUnitName(formatType: MxSFormatType, unitSystem: MxSUnitSystemEnum): string {
  //   const unitSetNode = UnitSetsXml.querySelector(`/UnitSets/UnitSet[@type='${formatType}']`);
  //  const unitSet = this._internalUserCommonService.getUnitNamesJsonData().UnitSets.UnitSet.find((set: any) => set.type === formatType);

  //   if (unitSetNode === null) {
  //     return unitSystem.toString();
  //   }

  //   if (unitSetNode.childElementCount > 1) {
  //     const unitNode = unitSetNode.querySelector(`Unit[@unitSystem='${unitSystem}']`);

  //     if (unitNode === null) {
  //       return unitSystem.toString();
  //     }

  //     return unitNode.getAttribute('name')!;
  //   }

  //   if (unitSetNode.childElementCount === 1) {
  //     return unitSetNode.children[0].getAttribute('name')!;
  //   }

  //   return unitSystem.toString();
  // }

  public static GetCartCordsValue(
    coordinateMap: number,
    currentOption: MxSCartesianCordsUnitOptions,
    projectionDescription: string,
    unitSystem: MxSUnitSystemEnum
  ): number {
    const option = this.getCoordinateMapUnitOption(currentOption, projectionDescription, unitSystem);
    return this.convertCoordinateMapByUnit(option, coordinateMap);
  }

  public static getCartCordsUnitSet(
    currentOption: MxSCartesianCordsUnitOptions,
    projectionDescription: string,
    unitSystem: MxSUnitSystemEnum
): CartCordsUnitSets {
    const option = this.getCoordinateMapUnitOption(currentOption, projectionDescription, unitSystem);

    if (option === MxSCartesianCordsUnitOptions.English) {
        return CartCordsUnitSets.English;
    }
    if (option === MxSCartesianCordsUnitOptions.Metric) {
        return CartCordsUnitSets.Metric;
    }

    return CartCordsUnitSets.USFeet;
}

  public static getCoordinateMapUnitOption(
    currentOption: MxSCartesianCordsUnitOptions,
    projectionDescription: string,
    unitSystem: MxSUnitSystemEnum
  ): MxSCartesianCordsUnitOptions {
    // Treat null/undefined as Auto (0) to prevent incorrect conversions during form reset
    if (currentOption == null || currentOption === MxSCartesianCordsUnitOptions.Auto) {
      return this.getCoordinateMapUnitOptionByGridSystem(projectionDescription, unitSystem);
    }

    return currentOption;
  }

  public static convertCoordinateMapByUnit(option: MxSCartesianCordsUnitOptions, coordinateMap: number): number {
    if (option === MxSCartesianCordsUnitOptions.Metric) {
      return Number(Number(coordinateMap)?.toFixed(4));
    }

    if (option === MxSCartesianCordsUnitOptions.English) {
      return Number((coordinateMap * MxSConstant.METRICTOFEET).toFixed(3));
    }

    return Number((coordinateMap * MxSConstant.METRICTOUSFEET).toFixed(3));
  }

  public static getCoordinateMapUnitOptionByGridSystem(projectionDescription: string, unitSystem: MxSUnitSystemEnum): MxSCartesianCordsUnitOptions {
    let option: MxSCartesianCordsUnitOptions;

    const parseResult = this.tryParseDescription(projectionDescription);
    if (parseResult.success) {
      return parseResult.option as MxSCartesianCordsUnitOptions;
    }

    return this.getCoordinateMapUnitOptionByWellUnitSystem(unitSystem);
  }


  public static tryParseDescription(projectionDescription: string): { success: boolean, option?: MxSCartesianCordsUnitOptions } {
    let option = MxSCartesianCordsUnitOptions.Metric;

    if (!projectionDescription) {
      return { success: false };
    }

    const separator = ',';
    if (!projectionDescription.includes(separator)) {
      return { success: false };
    }

    const index = projectionDescription.lastIndexOf(separator);
    if (index === 0 || index === projectionDescription.length - 1) {
      return { success: false };
    }

    const unitSet = projectionDescription.substring(index + 1, projectionDescription.length);
    if (!unitSet) {
      return { success: false };
    }

    return this.mapCartCordUnit(unitSet);
  }


  public static mapCartCordUnit(unitSet: string): { success: boolean, option?: MxSCartesianCordsUnitOptions } {
    let option = MxSCartesianCordsUnitOptions.Metric;
    if (unitSet.includes(MxSConstant.MetersDescriptionMappingUnit) || unitSet === CartCordsUnitSetsDescriptions.find(i => i.value === CartCordsUnitSets.Metric).name) {
      option = MxSCartesianCordsUnitOptions.Metric;
      return { success: true, option };
    }
    if (unitSet.includes(MxSConstant.FeetDescriptionMappingUnit) || unitSet === CartCordsUnitSetsDescriptions.find(i => i.value === CartCordsUnitSets.English).name) {
      option = MxSCartesianCordsUnitOptions.English;
      return { success: true, option };
    }
    if (unitSet.includes(MxSConstant.USFeetDescriptionMappingUnit) || unitSet === CartCordsUnitSetsDescriptions.find(i => i.value === CartCordsUnitSets.USFeet).name) {
      option = MxSCartesianCordsUnitOptions.USFeet;
      return { success: true, option };
    }

    return { success: false };
  }

  public static getCoordinateMapUnitOptionByWellUnitSystem(unitSystem: MxSUnitSystemEnum): MxSCartesianCordsUnitOptions {
    if (unitSystem === MxSUnitSystemEnum.English) {
      return MxSCartesianCordsUnitOptions.English;
    }

    return MxSCartesianCordsUnitOptions.Metric;
  }

  public static convertCoordinateMapToMetric(cartesianCordUnitSet: string, coordinateMap: number): number {
    const result = this.mapCartCordUnit(cartesianCordUnitSet);

    if (!result.success) {
      return coordinateMap;
    }

    if (result.option === MxSCartesianCordsUnitOptions.Metric) {
      return coordinateMap;
    }

    if (result.option === MxSCartesianCordsUnitOptions.English) {
      return coordinateMap * MxSConstant.FEETTOMETRIC;
    }

    return coordinateMap * MxSConstant.USFEETTOMETRIC;
  }

  public static parseNorthing(ns: string): { success: boolean, northing?: number } {
    let northing: number = NaN;

    if (!ns || ns.trim() === '') {
      return { success: false };
    }

    ns = this.RemoveIllegalInNumeralString(ns);

    if (ns.toUpperCase().endsWith("S")) {
      ns = ns.toUpperCase().replace("S", "");
      northing = parseFloat(ns);
      if (!isNaN(northing)){
        northing *= -1;
        return { success: true, northing: northing };
      }
    }

    if (ns.toUpperCase().endsWith("N")) {
      ns = ns.toUpperCase().replace("N", "");
    }

    return this.parseValue(ns);
  }

  public static parseValue(ns: string): { success: boolean, northing?: number } {
    const parsedValue = parseFloat(ns);
    if (!isNaN(parsedValue)){
      return { success: true, northing:parsedValue };
    }
    return { success: false };
  }

  public static tryParseValue(ns: string, value: number): boolean {
    const parsedValue = parseFloat(ns);
    if (!isNaN(parsedValue)) {
      value = parsedValue;
      return true;
    }
    return false;
  }


}
