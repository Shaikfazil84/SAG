export interface BulkEquationUnit {
  UnitSystem: string;
  RuleEquations: RuleEquation[];
}

export interface RuleEquation {
  RuleId: string;
  Expressions: string[];
}

export interface RuleConversionResult {
  RuleId: string;
  UnitSystem: string;
  PrimaryUnit: string;
}