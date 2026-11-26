export class SaveWellPayload {
  CompressedWell : any
  WellId: string; 
  SaveFrom: string = "Client";
  InsiteWellId : string;
  LockedBy: string;
  MergeRequired: boolean;
}
