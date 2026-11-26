import { MxSLogicalConditionEnum } from "../enums/MxSLogicalConditionEnum";
import { MxSOperatorsEnum } from "../enums/MxSOperatorsEnum";
import { DataModelBase } from "./DataModelBase";

export abstract class RuleBase extends DataModelBase {
    LHS: string = '';
    RHS: string = '';
    LogicalCondition: MxSLogicalConditionEnum = MxSLogicalConditionEnum.And;
    Operator: MxSOperatorsEnum = MxSOperatorsEnum.Equals;
    RuleName: string = '';
    UnitSystem: string = '';
    Deleted: boolean;
  }