import { CorrectedSurvey } from "./CorrectedSurvey";
import { DataModelBase } from "./DataModelBase";

export class Uncertainty extends DataModelBase{
    CorrectedSurveyId: string;
    SigmaN?: number;
    SigmaE?: number;
    SigmaV?: number;
    SigmaL?: number;
    SigmaH?: number;
    SigmaA?: number;
    BiasN?: number;
    BiasE?: number;
    BiasV?: number;
    BiasH?: number;
    BiasL?: number;
    BiasA?: number;
    CorrHL?: number;
    CorrHA?: number;
    CorrLA?: number;
    HMajSA?: number;
    HMinSA?: number;
    RotAng?: number;
    SemiAx1?: number;
    SemiAx2?: number;
    SemiAx3?: number;
    CovNN?: number;
    CovNE?: number;
    CovNV?: number;
    CovEE?: number;
    CovEV?: number;
    CovVV?: number;
    ToolCode: string;
}
