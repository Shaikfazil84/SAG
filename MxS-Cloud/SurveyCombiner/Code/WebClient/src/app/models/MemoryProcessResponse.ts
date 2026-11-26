import { MeasurementUnit } from "./MeasurementUnit";
import { Survey } from "./Survey";
import { WellRunIdentifier } from "./WellRunIdentifier";

export class MemoryProcessResponse{
    wellRunIdentifier: WellRunIdentifier;
    primarySurveyInputs: Survey[] = [];
    secondarySurveyInputs: Survey[] = [];
    resultSurveyInputs: Survey[] = [];
    measurementUnit: MeasurementUnit;
}