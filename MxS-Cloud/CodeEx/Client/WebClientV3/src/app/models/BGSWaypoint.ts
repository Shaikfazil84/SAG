import { BGSWaypointsSummary } from "./BGSWaypointSummary";
import { DataModelBase } from "./DataModelBase";

export interface BGSWaypoint extends DataModelBase {
    Summary: BGSWaypointsSummary;
    Summary_Id: string;
    Name: string;
    StartDepth: number;
    EndDepth: number;
    Elevation: number;
    MeasuredDepth: number;
    VerticalDepth: number;
    Latitude: number;
    Longitude: number;
    Gravity: number;
    CalculatedDate: string;
    MagneticModel: string;
    BGGMDeclination: number;
    BGGMDip: number;
    BGGMBTotal: number;
    IFRDeclination: number;
    IFRDip: number;
    IFRBTotal: number;
    CADecOffset: number;
    CADipOffset: number;
    CABtOffset: number;
    RefDeclination: number;
    RefDip: number;
    RefBTotal: number;
    Type:number;
}