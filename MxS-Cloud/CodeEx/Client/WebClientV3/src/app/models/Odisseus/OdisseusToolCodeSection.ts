import { DataModelBase } from "../DataModelBase";
import { Well } from "../Well";
import { OdisseusToolCodeParams } from "./OdisseusToolCodeParams";

export interface OdisseusToolCodeSection extends DataModelBase {
    WellId: string;
    OdisseusToolCodeParams: OdisseusToolCodeParams;
    IsStartDepthValid: boolean;
    IsEndDepthValid: boolean;
    ToolCodeName: string;
    OdisseusToolCodeParamsId: string;
    Well: Well;
    StartDepth: number;
    EndDepth: number;
    ShowEnd: boolean;
    Customer: string;
    IsEndDepthEnabled: boolean;
}