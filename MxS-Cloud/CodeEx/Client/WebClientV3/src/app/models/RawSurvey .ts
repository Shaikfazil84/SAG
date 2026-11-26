import { MxSAzimuthTypeEnum } from "../enums/MxSAzimuthTypeEnum";
import { MxSImportFileType } from "../enums/MxSImportFileType";
import { MxSSurveyPumpStatus } from "../enums/MxSSurveyPumpStatus";
import { CorrectedSurvey } from "./CorrectedSurvey";
import { DataModelBase } from "./DataModelBase";
import { Run } from "./Runs";

  
  export class RawSurvey extends DataModelBase{
    Azimuth?: number;
    AzimuthType: MxSAzimuthTypeEnum;
    Bg?: number;
    Bh?: number;
    BhMeasured?: number;
    BtMeasured?: number;
    BTotal?: number;
    BTotalQcDelta?: number;
    BvMeasured?: number;
    Bx?: number;
    By?: number;
    Bz?: number;
    CorrectedSurvey?: CorrectedSurvey;
    Declination?: number;
    Dip?: number;
    DipMeasured?: number;
    DipQcDelta?: number;
    Enabled: boolean;
    Error1: number;
    Error2: number;
    Error3: number;
    GridConvergence?: number;
    GTotal?: number;
    GTotalQcDelta?: number;
    GtRawQC?: number;
    Gx?: number;
    Gy?: number;
    Gz?: number;
    HighSide: number 
    ImportSource: MxSImportFileType;
    Inclination?: number;
    ManualTimeOffsetFlag: boolean;
    MWDInclination?: number;
    MWDLongCollar?: number;
    MWDShortCollar?: number;
    PumpStatus: MxSSurveyPumpStatus;
    SagInclination?: number;
    Source?: string;
    Temperature?: number;
    Triac1: number;
    Triac2: number;
    Triac3: number;
    Depth: number;
    Deleted: boolean;
    DateTime: Date;
    RigTimeOffset?: number;
    InsiteAzimType?: string;
    InsiteAzimStat?: string;
    InsiteAzimAmb1?: number;
    InsiteAzimAmb2?: number;
    GxyzInclination?: number;
    GxyInclination?: number;
    GzInclination?: number;
    RunNo: string
    Run: Run;
    RunId: any;
    SolutionId: any;
    Solution:any;
    IsNew?: boolean;
  }
