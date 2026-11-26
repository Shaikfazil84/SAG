export interface IfsParameters {
  incDiffLimit: number;
  depthIncrement: number;
  minNMeas: number;
  startDepth: number;
}

export interface IfsMwdStation {
  Depth: number;
  Inc: number;
  Az: number;
  IsDefinitive: boolean;
}

export interface IfsCiReading {
  Depth: number;
  Inc: number;
  Az?: number | null;
  DateTime?: string | null;
}

// ── Upload preview row (parsed from the uploaded Excel file) ──
// Value fields are nullable to preserve the original data as-is; rows with a null
// Inclination or DateTime are kept in the list and only skipped on save.
export interface IfsUploadRow {
  Depth: number | null;
  Inc: number | null;
  Az?: number | null;
  DateTime?: string | null;
  // True when the row is a new survey, false when it duplicates an existing input.
  IsNew: boolean;
}

export interface IfsUploadResponse {
  MergedData: IfsUploadRow[];
}

export interface IfsPreviewData {
  parameters: IfsParameters;
  mwdData: IfsMwdStation[];
  ciData: IfsCiReading[];
  fileName: string;
}

// ── Input row (raw MWD/CI data from uploaded file) ──
export interface IfsInput {
  Id: string;
  Depth: number;
  Inc: number;
  Az?: number | null;
  Enabled: boolean;
  DateTime?: string | null;
}

// ── Results: Final merged survey ──
export interface IfsFinalSurvey {
  Depth: number;
  IncFinal: number;
  AzFinal: number | null;
  North: number | null;
  East: number | null;
  TVD: number | null;
  DL: number | null;
  IsMwdStation?: boolean;
  TVDMwd: number | null;
}

// ── Results: MWD reference survey ──
export interface IfsMwdSurvey {
  Depth: number;
  Inc: number;
  Az: number | null;
  North: number | null;
  East: number | null;
  TVD: number | null;
  DL: number | null;
}

// ── Calc Output models ──
export interface IfsCalcFilteredCi {
  Depth: number;
  Inc: number;
  Az?: number | null;
}

export interface IfsCalcSmoothedCi {
  Depth: number;
  IncSm: number;
  NMeas: number;
  AzSm?: number | null;
  NMeasAz?: number | null;
}

export interface IfsCalcInterpolatedMwd {
  Depth: number;
  IncInterp: number;
  AzInterp?: number | null;
}

export interface IfsCalcTiedInc {
  Depth: number;
  IncSmTie: number;
  AzSmTie?: number | null;
}

// ── Grouped data structures ──
export interface IfsResultsData {
  FinalSurvey: IfsFinalSurvey[];
  MwdSurvey: IfsMwdSurvey[];
}

export interface IfsCalcOutputData {
  FilteredCi: IfsCalcFilteredCi[];
  SmoothedCi: IfsCalcSmoothedCi[];
  InterpolatedMwd: IfsCalcInterpolatedMwd[];
  TiedInc: IfsCalcTiedInc[];
  FilteredAz?: IfsCalcFilteredCi[];
  SmoothedAz?: IfsCalcSmoothedCi[];
  TiedAz?: IfsCalcTiedInc[];
}

// ── Main response from API ──
export interface IfsResultsResponse {
  Inputs: IfsInput[];
  Results: IfsResultsData;
  CalcOutput: IfsCalcOutputData;
  Configuration: IfsSession;
  MwdData: IfsMwdStation[];
}

export interface IfsSession {
  Id: string;
  WellId: string;
  RunId: string | null;
  RecordName: string;
  Description: string;
  RecordDescriptionKey: string;
  IncDiffLimit: number;
  DepthIncrement: number;
  MinNMeas: number;
  StartDepth: number;
  TieMWD: boolean;
  UseAngDiffFilter: boolean;
  Status: number;
  CreatedDate: string;
  LastProcessedDate: string | null;
  HasDefinitive: boolean;
  IsApproved: boolean;
  ApprovedDate: string | null;
  ApprovedBy: string | null;
  IsStale: boolean;
}
// ── IFS Table Column config (used by ifs-results) ──
export interface IfsTableColumn {
  key: string;
  name: string;
  width: string;
  isSortable: boolean;
  conditionalKey?: string;
  unitName?: string;
  requiresUnitConversion?: boolean;
  FormatType?: number;
  sortOrder: import('ng-zorro-antd/table').NzTableSortOrder | null;
  sortDirections: import('ng-zorro-antd/table').NzTableSortOrder[];
  _unitLabel?: string;
}

// ── IFS Chart config (used by ifs-charts) ──
export interface IfsChartConfig {
  name: string;
  value: number;
  showInvertX: boolean;
  showInvertY: boolean;
}

// ── IFS Chart Series JSON config (loaded from IfsChartSeriesConfig.json) ──
export interface IfsChartSeriesJsonConfig {
  seriesKey: string;
  name: string;
  type: string;
  smooth: boolean;
  symbol: string;
  symbolSize: number;
  colorIndex: number;
  lineWidth: number;
  yAxisIndex: number;
}

export interface IfsChartAxisJsonConfig {
  name: string;
  formatType: number;
  variableName: string;
  nameGap?: number;
  integerFormat?: boolean;
}

export interface IfsChartJsonConfig {
  title: string;
  dualAxis?: boolean;
  yAxis: IfsChartAxisJsonConfig;
  rightYAxis?: IfsChartAxisJsonConfig;
  tooltipFormatType: number;
  tooltipVariableName: string;
  tooltipUnit: string;
  tooltipIntegerFormat?: boolean;
  grid?: { left: string; right: string; top: string; bottom: string };
  series: IfsChartSeriesJsonConfig[];
}

// ── IFS Chart List JSON config (loaded from IfsChartList.json) ──
export interface IfsChartListJsonConfig {
  baseCharts: IfsChartConfig[];
  aziCharts: IfsChartConfig[];
}

export interface IfsMatrixColumn {
  key: string;
  name: string;
  rawData: number;
}

export interface IfsMatrixRow {
  seriesName: string;
  values: string[];
  rawValues: number[];
}

export enum MxSIfsInputMode {
  Replace = 'Replace',
  Append = 'Append'
}

export interface IfsProcessRequest {
  Inputs: IfsProcessInputs;
  WellInfo: IfsWellInfo;
  LimitConfig: IfsLimitConfig;
  StoreInputData: boolean;
  InputMode: MxSIfsInputMode;
}

export interface IfsProcessInputs {
  MwdData: IfsMwdStation[];
  CiData: IfsCiReading[];
}

export interface IfsWellInfo {
  WellId: string | null;
  InsiteWellId: string | null;
  RunNumber: string | null;
  SerialNumber: string | null;
  RecordName: string | null;
  Description: string | null;
}

export interface IfsLimitConfig {
  IncDiffLimit: number;
  DepthIncrement: number;
  MinNMeas: number;
  StartDepth: number;
  TieMWD: boolean;
  /**
   * When true, filter checks both Inc and Az differences against IncDiffLimit.
   */
  UseAngDiffFilter: boolean;
}

export interface IfsImportCell {
  Value: any;
  State: number;
}

export interface IfsImportRow {
  Values: IfsImportCell[];
}

export interface IfsImportGridData {
  Columns: string[];
  Rows: IfsImportRow[];
}

export interface IfsSubmitSurveysRequest {
  WellId: string | null;
  RunId: string | null;
  ImportGridData: IfsImportGridData;
}

export interface IfsSubmitUploadRowsRequest {
  WellId: string | null;
  RunId: string | null;
  Rows: IfsUploadRow[];
}

// ── Slim IFS payload embedded in downloaded Well JSON so that Upload can restore IFS sessions ──
export interface DownloadedIfsSessionData {
  RunNumber: string | null;
  SerialNumber: string | null;
  RecordName: string;
  Description: string;
  LimitConfig: IfsLimitConfig;
  CiData: IfsCiReading[];
}
