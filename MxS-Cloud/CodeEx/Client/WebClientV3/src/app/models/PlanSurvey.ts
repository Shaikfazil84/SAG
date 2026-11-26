import { DataModelBase } from './DataModelBase';
import { Solution } from './Solutions';

 

export class PlanSurvey extends DataModelBase {
  
  DateTime: Date;
  Depth: number;
  MWDInclination: number | null;
  MWDShortCollar: number | null;
  AziErrorAzimuth: number;
  AziErrorInclination: number;
  NomBt: number | null;
  NomDeclination: number | null;
  NomDip: number | null;
  NomGrid: number | null;
  SolutionId: string;
  Solution: Solution | null;
  AziErrorBe: number;
  AziErrorDecle: number;
  AziErrorConve: number;
  AziErrordDecle: number;
  AziErrorDipe: number;
  AziErrorAzimuthMagnetic: number;
  SolInc: number | null;
  SolAzm: number | null;
  Deleted: boolean;
  RunNo: string;
}

