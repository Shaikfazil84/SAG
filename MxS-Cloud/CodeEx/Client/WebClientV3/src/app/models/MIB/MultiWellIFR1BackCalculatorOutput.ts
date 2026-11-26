import { MultiWellIFR1BackCalculatorInput } from "./MultiWellIFR1BackCalculatorInput";

export class MultiWellIFR1BackCalculatorOutput {
    dipeErrorEstimate: number = 0.0
    dipeAccuracy: number = 0.0;
    dBeErrorEstimate: number = 0.0;
    dBeAccuracy: number = 0.0;
    inputs: MultiWellIFR1BackCalculatorInput[] = [];
    errorMessage: string = '';
}