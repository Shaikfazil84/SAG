export enum MxWorkBenchMSAState {
  Normal = 0,
  Excluded = 1,
  Ignored = 2
}



export enum MxWorkBenchIcarusSol {
  TFC = 0,
  Trans = 1,
  SFE = 2,
  OSS = 3,
  Raw = 4,
}

export enum MxCazandraSol {
  Raw = 0,
  TFC = 1,
  TransXY = 2,
  SFE = 3,
  OSS = 4,
}



export enum MxSModes {
  Basic_Mode = 0,
  Advanced_Mode = 1,
  User_Defined_Mode=2
}

export enum MxSMagneticRef {
  BGGM = 0,
  IGRF = 1,
  HDGM = 2,
  IFR1 = 3,
  IFR2 = 4
}



export enum MxSMultiStation {
  Yes = 0,
  No=1,
}

export enum MxSTickMark {
  Outside = 0,
  Inside = 1,
  Across = 2,
}

export enum AziSurveySource {
  Surveys = 0,
  Caz1 = 1,
  Caz2 = 2,
  Plan = 3,
  SurveysPlan = 4
}
