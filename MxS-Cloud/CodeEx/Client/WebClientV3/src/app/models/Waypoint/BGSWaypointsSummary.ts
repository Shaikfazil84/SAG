import { BGSWaypoint } from 'src/app/models/Waypoint/BGSWaypoint';
import { DataModelBase } from "../DataModelBase";

export class BGSWaypointsSummary extends DataModelBase{
    Field: string = '';
    PadRigInstallation: string = '';
    Well: string = '';
    Depths: string = '';
    TvdReferenceTo: string = '';
    ReferenceToMsl: string = '';
    Datum: string = '';
    Position: string = '';
    Date: string = '';
    MagneticFieldModel: string = '';
    FileName: string = '';
    RefLatitude: number = 0;
    RefLongitude: number = 0;
    waypoints: BGSWaypoint[] = [];
}