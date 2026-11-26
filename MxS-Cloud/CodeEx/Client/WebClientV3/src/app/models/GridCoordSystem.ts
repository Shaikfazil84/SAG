import { MxSUnitSystemEnum } from "../enums/MxSUnitSystemEnum";

export class GridCoordSystem {
    UnitSystem: MxSUnitSystemEnum;
    GridTitle: string;
    GridString: string;
    Customer: any | null;
    LabelLocation: string;
    LocationEnable: boolean;
    ZoneEnable: boolean;
    HemiEnable: boolean;
    CenMeridianEnable: boolean;
    Hemisphere: { [key: string]: number } | null;
    CentralMeridian: number;
    Description: string;
    Source: string;
    Projection: string;
    Datum: string;
    Ellipsoid: string;
    FalseEasting: number;
    FalseNorthing: number;
    LatitudeOrigin: number;
    LongitudeOrigin: number;
    LatitudeOriginString: string | null;
    LongitudeOriginString: string | null;
    ScaleReduction: number;
    EquatorialRadius: number;
    PolarRadius: number;
    InverseFlattening: number;
    EccentricitySquared: number;
    CurrentHemisphere: { Key: string | null; Value: number };
}
