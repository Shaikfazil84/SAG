export class UpdateWellPayload {
    WellId: string; 
    SaveFrom: string;
    InsiteWellId : string;
    LockedBy: string;
    Payload : any;

    constructor(wellId: string, insiteWellId: string, lockedBy: string, payload: any){
      this.WellId = wellId,
      this.InsiteWellId = insiteWellId,
      this.LockedBy = lockedBy,
      this.Payload = payload,
      this.SaveFrom = "Client"
    }
  }
