import { ChangeInfo } from "./ChangeInfo";

export class WellUpdates {
    //wellId: string;
    //insiteWellId: string = null;
    //lockedBy: string = '';
    entitiesToAdd: ChangeInfo[] = [];
    entitiesToDelete: ChangeInfo[] = [];
    updateQuerys: string[] = [];

    constructor() {
        
    }
}
