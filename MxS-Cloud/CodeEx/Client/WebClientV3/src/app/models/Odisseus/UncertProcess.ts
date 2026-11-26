import { CorrectedSurvey } from "../CorrectedSurvey";
import { OdisseusToolCodeParams } from "./OdisseusToolCodeParams";
import { Uncert } from "./Uncert";
import { UncertCalc } from "./UncertCalc";

export interface UncertProcessor {
    params: OdisseusToolCodeParams[];
    toolCodeSectionsEndDepth: number[];
    toolCodeSectionsStartDepth: number[];
    toolCodeSectionsToolCodeName: string[];
    surveys: CorrectedSurvey[];
    lstUncert: Uncert[];
    uncertCalcModel: UncertCalc;
}