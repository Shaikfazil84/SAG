import { MxSAzimuthTypeEnum } from "../enums/MxSAzimuthTypeEnum";
import { MxSMSA } from "../enums/MxSMSA";
import { MxSMagneticModelType } from "../enums/MxSMagneticModelType";
import { MxSNorthReference } from "../enums/MxSNorthReference";

  export class DynamicQCInputParameters {
    Sigma: number;
    AziType: MxSAzimuthTypeEnum;
    MSA: MxSMSA;
    DBxyz: number;
    DGxyz: number;
    DBzMod: number;
    DDipe: number;
    DBe: number;
    DEC: number;
    DBH: number;
    DBNoise: number;
    DDipNoise: number;
    Sxy: number;
    BGm?: number;
    MagneticReference: MxSMagneticModelType;
    IPMToolCode: string;
    NorthReference: MxSNorthReference;
  }
  