import { MxSRuleResultEnum } from "../enums/MxSRuleResultEnum";
import { CorrectedSurvey } from "./CorrectedSurvey";
import { DataModelBase } from "./DataModelBase";
import { MaxSurveyActionResult } from "./MaxSurveyActionResult";
import { MaxSurveyRuleResponse } from "./MaxSurveyRuleResponse";

export class MaxSurveyRuleSetResponse extends DataModelBase{
    Deleted: boolean;
    CorrectedSurveyId: string;
    CorrectedSurvey: CorrectedSurvey | null; // Assuming CorrectedSurvey class is defined elsewhere
    RulesResponse: MaxSurveyRuleResponse[] = [];
    ActionResults: MaxSurveyActionResult[] = [];
    Message: string = "";
    Result: MxSRuleResultEnum = MxSRuleResultEnum.NotExecuted;
}
