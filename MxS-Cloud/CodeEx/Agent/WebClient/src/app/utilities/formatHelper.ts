import { RawSurvey } from "../models/RawSurvey ";

export class FormatHelper {

    public static convertDoubleToCoordinateString(coordinate: number, isLatitude: boolean): string {
        if (Number.isNaN(coordinate) || !Number.isFinite(coordinate)) {
          return '';
        }
      
        const maxDegrees = isLatitude ? 90 : 180;
        const absCoordinate = Math.abs(coordinate);
        const degrees = Math.floor(absCoordinate);
        const minutesDecimal = Number((absCoordinate - degrees).toFixed(8)) * 60;
        const minutes = Math.floor(minutesDecimal);
        const secondsDecimal = (minutesDecimal - minutes) * 60;
        const seconds = secondsDecimal.toFixed(4);
      
        const direction = isLatitude ? (coordinate >= 0 ? 'N' : 'S') : (coordinate >= 0 ? 'E' : 'W');
      
        return `${degrees}° ${minutes}' ${seconds}" ${direction}`;
    }

    public static convertCoordinateStringToDouble(latLongString: string): number | null {
        const regex = /^(\d+)° (\d+)' (\d+(\.\d+)?)" ([NSWE])$/;
        const matches = latLongString.trim().match(regex);
      
        if (!matches || matches.length !== 6) {
          return null;
        }
      
        const degrees = Number(matches[1]);
        const minutes = Number(matches[2]);
        const seconds = Number(matches[3]);
        const direction = matches[5];
      
        if (isNaN(degrees) || isNaN(minutes) || isNaN(seconds) || minutes >= 60 || seconds >= 60) {
          return null;
        }
      
        const sign = direction === 'N' || direction === 'E' ? 1 : -1;
        const decimalLatLong = Number((sign * (degrees + minutes / 60 + seconds / 3600)).toFixed(8));
        return decimalLatLong;
      }

      public static sortRawSurveys(rawSurveys: RawSurvey[]){
        rawSurveys.sort(s => s.Depth);
      }
}
