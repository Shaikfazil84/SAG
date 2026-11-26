import { BGSWaypoint } from "./BGSWaypoint";
import { DataModelBase } from "./DataModelBase";

export interface BGSWaypointsSummary extends DataModelBase {
    Field: string;
    PadRigInstallation: string;
    Well: string;
    Depths: string;
    TvdReferenceTo: string;
    ReferenceToMsl: string;
    Datum: string;
    Position: string;
    Date: string;
    MagneticFieldModel: string;
    FileName: string;
    RefLatitude: number;
    RefLongitude: number;
    waypoints: BGSWaypoint[];
}