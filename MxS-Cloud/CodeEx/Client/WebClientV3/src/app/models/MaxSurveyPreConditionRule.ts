import { RuleBase } from "./RuleBase";
import { Solution } from "./Solutions";
import { v4 as uuidv4 } from 'uuid';

export class MaxSurveyPreConditionRule extends RuleBase {
    SolutionId: string;
   Solution: Solution | null;
    IsMandatory: boolean = false;
    PreConditionMapId: string = uuidv4();
    IsEnabled: boolean =true;
    IsValidRule: boolean | null;
  }