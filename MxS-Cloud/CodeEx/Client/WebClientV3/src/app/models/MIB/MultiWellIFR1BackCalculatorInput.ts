import { CorrectedSurvey } from "../CorrectedSurvey";

export class MultiWellIFR1BackCalculatorInput {
    depth: number | null = null;
    gx: number | null = null;
    gy: number | null = null;
    gz: number | null = null;
    bx: number | null = null;
    by: number | null = null;
    bz: number | null = null;
    nomBt: number | null = null;
    nomDip: number | null = null;
    nomDeclination: number | null = null;
    soldBx: number = 0.0;
    soldBy: number = 0.0;
    soldBz: number = 0.0;
    isValid: boolean = false;

    constructor(correctedSurvey?: CorrectedSurvey) {
        if (correctedSurvey) {
            this.depth = correctedSurvey.Depth;
            this.gx = correctedSurvey.Gx;
            this.gy = correctedSurvey.Gy;
            this.gz = correctedSurvey.Gz;
            this.bx = correctedSurvey.Bx;
            this.by = correctedSurvey.By;
            this.bz = correctedSurvey.Bz;
            this.nomBt = correctedSurvey.NomBt;
            this.nomDip = correctedSurvey.NomDip;
            this.nomDeclination = correctedSurvey.NomDeclination;
            this.soldBx = correctedSurvey.SoldBx ?? 0.0;
            this.soldBy = correctedSurvey.SoldBy ?? 0.0;
            this.soldBz = correctedSurvey.SoldBz ?? 0.0;
        }
    }

    get correctedBx(): number {
        return (this.bx ?? 0) - this.soldBx;
    }

    get correctedBy(): number {
        return (this.by ?? 0) - this.soldBy;
    }

    get correctedBz(): number {
        return (this.bz ?? 0) - this.soldBz;
    }

    // get isValid(): boolean {
    //     return (
    //         this.depth !== null &&
    //         this.gx !== null &&
    //         this.gy !== null &&
    //         this.gz !== null &&
    //         this.bx !== null &&
    //         this.by !== null &&
    //         this.bz !== null &&
    //         this.nomBt !== null &&
    //         this.nomDeclination !== null &&
    //         this.nomDip !== null &&
    //         this.soldBx !== null &&
    //         this.soldBy !== null &&
    //         this.soldBz !== null
    //     );
    // }
}
