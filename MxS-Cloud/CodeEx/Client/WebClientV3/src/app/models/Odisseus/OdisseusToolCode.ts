import { DataModelBase } from "../DataModelBase";
import { OdisseusToolCodeParams } from "./OdisseusToolCodeParams";

export interface OdisseusToolCode extends DataModelBase {
    FileName: string;
    Description: string;
    IsEnabled: boolean;
    FilePath: string;
    OdisseusToolCodeParameters: OdisseusToolCodeParams[];
}