import { Waypoint } from 'src/app/models/Waypoint';
import { MxSWaypointTypeEnum } from "../enums/MxSWaypointTypeEnum";
import { Well } from "src/app/models/Well";

export class ParamStatus {
  constructor(
    public message: string = '',
    public highlight: boolean = false
  ) {}
}

