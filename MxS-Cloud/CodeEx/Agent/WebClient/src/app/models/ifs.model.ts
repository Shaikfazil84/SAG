export interface IfsRecordInfo {
  recordName: string;
  description: string;
}

export interface IfsProcessResult {
  success: boolean;
  message: string;
  data: IfsCalculationResponse;
}

export interface IfsCalculationResponse {
  results: IfsResultsOutput;
}

export interface IfsResultsOutput {
  tieMWD: boolean;
  finalSurvey: IfsFinalSurveyRow[];
  mwdReferenceSurvey: IfsMwdReferenceRow[];
}

export interface IfsFinalSurveyRow {
  depth: number;
  incFinal: number;
  azFinal: number | null;
  north: number | null;
  east: number | null;
  tvd: number | null;
  isMwdStation: boolean;
}

export interface IfsMwdReferenceRow {
  depth: number;
  inc: number;
  az: number;
  north: number | null;
  east: number | null;
  tvd: number | null;
}

export type IfsStatus = 'idle' | 'loading' | 'processing' | 'success' | 'error' | 'monitoring';

export interface IfsRealtimeStats {
  totalRowsProcessed: number;
  mwdCount: number;
  finalCount: number;
  lastProcessedTime: Date | null;
  lastDepth: number | null;
  pendingMessage: string | null;
}
