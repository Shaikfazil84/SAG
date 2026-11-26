import { MaxSurveyPreConditionRule } from "./MaxSurveyPreConditionRule";
import { RuleBase } from "./RuleBase";
import { Solution } from "./Solutions";

export class MaxSurveyRule extends RuleBase {
    SolutionId: string;
Solution: Solution |null = null;
    IsMandatory: boolean;
    IsEnabled: boolean = true;
    PreConditionRule: MaxSurveyPreConditionRule  | null = null; ;
    PreConditionMapId: string;
    IsValidRule: boolean;
  }