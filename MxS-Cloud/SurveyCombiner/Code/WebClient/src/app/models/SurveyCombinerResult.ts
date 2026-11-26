import { SurveyCombinerActionMessage } from "./SurveyCombinerActionMessage";

export class SurveyCombinerResult<T>{
    state:boolean;
    message: SurveyCombinerActionMessage;
    result: T;
}