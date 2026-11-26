import { DataModelBase } from "../DataModelBase";

export interface Uncert extends DataModelBase {
    depth: number;
    sigmaN: number;
    sigmaE: number;
    sigmaV: number;
    biasN: number;
    biasE: number;
    biasV: number;
    sigmaH: number;
    sigmaL: number;
    sigmaA: number;
    biasH: number;
    biasL: number;
    biasA: number;
    corrHL: number;
    corrHA: number;
    corrLA: number;
    hMajSA: number;
    hMinSA: number;
    rotAng: number;
    semiAx1: number;
    semiAx2: number;
    semiAx3: number;
    covNN: number;
    covNE: number;
    covNV: number;
    covEE: number;
    covEV: number;
    covVV: number;
}