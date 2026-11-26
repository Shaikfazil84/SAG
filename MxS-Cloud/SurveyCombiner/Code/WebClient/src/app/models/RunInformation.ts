import { RecordInformation } from "./RecordInformation";

export class RunInformation{
    run: string;
    primaryRecordInformation: RecordInformation[] = [];
    secondaryRecordInformation: RecordInformation[] = [];
    resultRecordInformation: RecordInformation[] = [];
}