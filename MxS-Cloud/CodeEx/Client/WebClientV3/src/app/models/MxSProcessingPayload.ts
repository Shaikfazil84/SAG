import { CorrectedSurvey } from "./CorrectedSurvey";
import { CorrectedSurveyClone } from "./CorrectedSurveyClone";
import { RawSurvey } from "./RawSurvey ";
import { RawSurveyClone } from "./RawSurveyClone";

export class ProcessingPayload {
    processingOptions: MxSProcessingOptions;
    rawSurveys: RawSurveyClone[];
    WellId: string; // Assuming Guid will be converted to string
    compressedwell: any;
    CorrectedSurveys: CorrectedSurveyClone[];
    IsAutoProcessEnabled: boolean;
    PlanSurveys: any[];
}

export class MxSProcessingOptions{
    isProcessMSA?:boolean;
    runASA?:boolean;
    processingCaller?:1;
    isProcessPositionOnly?:boolean;
    isProcessUncertainityOnly?:boolean
}