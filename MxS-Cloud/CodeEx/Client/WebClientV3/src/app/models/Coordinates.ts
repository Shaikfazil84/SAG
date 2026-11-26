import { MxSCoordinateType } from "../enums/MxSCoordinateType";

export class Coordinates {
    CoordinateType: MxSCoordinateType;
    ProjectionGridSystem: string = '';
    Northing: number = 0.0;
    Easting: number = 0.0;
    Latitude: number = 0.0;
    Longitude: number = 0.0;
    WgsLongitude: number | null = null;
    WgsLatitude: number | null = null;
}
