import { MxSObservatoryType } from "../enums/MxSObservatoryType";
import { DataModelBase } from "./DataModelBase";

export class ObservatoryStation extends DataModelBase {
    // ReadingsToUpdate: ObservatoryReading[] = [];
    // Data: ObservatoryReading[] = [];
    Date: string;
    Description: string | null;
    LastUpdateTime: Date;
    Latitude: number;
    Longitude: number;
    Name: string;
    OffsetTime: number;
    Type: MxSObservatoryType;
  }
  