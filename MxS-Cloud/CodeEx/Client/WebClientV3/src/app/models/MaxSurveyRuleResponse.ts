import { MxSRuleResultEnum } from "../enums/MxSRuleResultEnum";
import { DataModelBase } from "./DataModelBase";
import { MaxSurveyRuleSetResponse } from "./MaxSurveyRuleSetResponse";

export class MaxSurveyRuleResponse extends DataModelBase{
    Deleted: boolean;
    MaxSurveyRuleSetResponseId: string;
    MaxSurveyRuleSetResponse: MaxSurveyRuleSetResponse | null; 
    RuleName: string = "";
    RuleExpression: string = "";
    EvaluatedRuleExpression: string = "";
    RuleResultObject: any = null;
    PreConditionExpression: string = "";
    EvaluatedPreConditionExpression: string = "";
    PreConditionResult: boolean = false;
    PreConditionUnit: string = "";
    Result: MxSRuleResultEnum = MxSRuleResultEnum.NotExecuted;
    Message: string = "";
    Unit: string = "";
}
