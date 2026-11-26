import { DatabaseServerInfo } from "./DatabaseServerInfo";
import { RecordInfo } from "./RecordInfo";
import { WellRunIdentifier } from "./WellRunIdentifier";

export class MemoryProcessPayload{
    databaseServerInfo: DatabaseServerInfo;
    wellRunIdentifier: WellRunIdentifier;
    primaryRecordInfo: RecordInfo;
    secondaryRecordInfo: RecordInfo;
    resultRecordInfo: RecordInfo;
}