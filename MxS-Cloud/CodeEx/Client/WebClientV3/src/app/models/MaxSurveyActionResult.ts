import { MxSRuleResultEnum } from "../enums/MxSRuleResultEnum";
import { DataModelBase } from "./DataModelBase";
import { MaxSurveyRuleSetResponse } from "./MaxSurveyRuleSetResponse";

export class MaxSurveyActionResult extends DataModelBase{
    Deleted: boolean;
    MaxSurveyRuleSetResponseId: string;
    MaxSurveyRuleSetResponse: MaxSurveyRuleSetResponse | null; 
    ActionName: string = "";
    Result: MxSRuleResultEnum = MxSRuleResultEnum.NotExecuted;
    Message: string = "";
}
