import { Injectable } from "@angular/core";
import { MultiWellIFR1BackCalculatorInput } from "../models/MIB/MultiWellIFR1BackCalculatorInput";
import { MultiWellIFR1BackCalculatorOutput } from "../models/MIB/MultiWellIFR1BackCalculatorOutput";
import { MagFieldErrorsResult } from "../models/MIB/MagFieldErrorsResult";

@Injectable({
    providedIn: 'root'
})
export class MultiWellIFR1BackCalculatorService {
    private LIMIT: number = 0.000001;
    private Rad: any = 3.141592654 / 180;
    private Deg: any = 180.0 / 3.141592654;
    private MaxIteration: any = 20;
    private earthRadius = 6378.137;
    
    public CalculateAcc(inputs: MultiWellIFR1BackCalculatorInput[]): MultiWellIFR1BackCalculatorOutput {
        let wellAccuracyCalcsOutput: MultiWellIFR1BackCalculatorOutput | null = null;
        try {
        let magFieldErrorsResult = new MagFieldErrorsResult();
       
        const bError = this.CalcuateMagFieldErrorsB(inputs, magFieldErrorsResult.BErrors, magFieldErrorsResult.BAcc);

        const dError = this.CalcuateMagFieldErrorsD(inputs, magFieldErrorsResult.DErrors, magFieldErrorsResult.DAcc);

        wellAccuracyCalcsOutput = new MultiWellIFR1BackCalculatorOutput();
        wellAccuracyCalcsOutput.inputs = [...inputs];
        if (bError && dError) {
            wellAccuracyCalcsOutput.dipeErrorEstimate = (magFieldErrorsResult.DAcc[1] * magFieldErrorsResult.BErrors[1] + magFieldErrorsResult.BAcc[1] * magFieldErrorsResult.DErrors[1]) / (magFieldErrorsResult.BAcc[1] + magFieldErrorsResult.DAcc[1]);
            wellAccuracyCalcsOutput.dipeAccuracy = (magFieldErrorsResult.BAcc[1] * magFieldErrorsResult.DAcc[1]) / (magFieldErrorsResult.BAcc[1] + magFieldErrorsResult.DAcc[1]);
            wellAccuracyCalcsOutput.dBeErrorEstimate = (magFieldErrorsResult.DAcc[0] * magFieldErrorsResult.BErrors[0] + magFieldErrorsResult.BAcc[0] * magFieldErrorsResult.DErrors[0]) / (magFieldErrorsResult.BAcc[0] + magFieldErrorsResult.DAcc[0]);
            wellAccuracyCalcsOutput.dBeAccuracy = (magFieldErrorsResult.BAcc[0] * magFieldErrorsResult.DAcc[0]) / (magFieldErrorsResult.BAcc[0] + magFieldErrorsResult.DAcc[0]);
        } else {
            if (bError && !dError) {
            wellAccuracyCalcsOutput.errorMessage = "Failed to converge on D Error";
            } else if (!bError && dError) {
            wellAccuracyCalcsOutput.errorMessage = "Failed to converge on B Error";
            } else {
            wellAccuracyCalcsOutput.errorMessage = "Failed to converge on B & D Error";
            }
        }
        } catch (error) {
        wellAccuracyCalcsOutput = new MultiWellIFR1BackCalculatorOutput();
        wellAccuracyCalcsOutput.inputs = [...inputs];
        wellAccuracyCalcsOutput.errorMessage = `Error: ${error.message}`;
        }
        return wellAccuracyCalcsOutput;
    }

    public calculateDistance(lat1: number, lng1: number, lat2: number, lng2: number): number {
        const radLat1 = this.rad(lat1);
        const radLat2 = this.rad(lat2);
        const a = radLat1 - radLat2;
        const b = this.rad(lng1) - this.rad(lng2);
        const s = 2 * Math.asin(Math.sqrt(Math.pow(Math.sin(a / 2), 2) +
            Math.cos(radLat1) * Math.cos(radLat2) * Math.pow(Math.sin(b / 2), 2)));
        const distance = s * this.earthRadius;
        return Math.round(distance * 10000) / 10000;
    }
   

    private CalcuateMagFieldErrorsB(inputs: MultiWellIFR1BackCalculatorInput[], BErrors: number[], BAcc: number[]): boolean {
        let converged = false;
        BErrors[0] = 0.0;
        BErrors[1] = 0.0;
        BAcc[0] = 0.0;
        BAcc[1] = 0.0;

        const dBtA = 100.0;
        const precision = 1.0;
        const dDipA = 0.1;

        let iteration = 0;
        let ePrev = 0.0;
        do {
            try {
                let SumT2 = 0.0, SumVT = 0.0, SumV2 = 0.0, SumTBtD = 0.0, SumVBtD = 0.0, SumBtD2 = 0.0;
                let Be = 0.0;
                for (const input of inputs) {
                    if (input.isValid) {
                        Be = input.nomBt - BErrors[0];
                        const Dipe = input.nomDip - BErrors[1];
                        const Theta = this.atanc(input.gz, Math.sqrt(Math.pow(input.gx, 2) + Math.pow(input.gy, 2)));
                        const SCaz = this.calcAZsc(input.gx, input.gy, input.gz, input.correctedBx, input.correctedBy, input.correctedBz, Be, Dipe);

                        const bzc = Be * Math.cos(Dipe * this.Rad) * Math.sin(Theta) * Math.cos(SCaz * this.Rad) + Be * Math.sin(Dipe * this.Rad) * Math.cos(Theta);
                        const Btc = Math.sqrt(input.correctedBx * input.correctedBx + input.correctedBy * input.correctedBy + bzc * bzc);
                        const bvc = this.bvCalc(input.gx, input.gy, input.gz, input.correctedBx, input.correctedBy, bzc);
                        const Bnc = Math.sqrt(Math.pow(Btc, 2) - Math.pow(bvc, 2));
                        const Dipc = this.atanc(Bnc, bvc);
                        const BtDiff = Btc - Be;
                        const DipDiff = Dipc * this.Deg - Dipe;
                        const SCazR = SCaz * this.Rad;
                        let Q = 1.0 - Math.pow((Math.sin(Theta) * Math.sin(SCazR)), 2);
                        if (Q === 0.0) Q = 0.001;
                        const R = Math.cos(Dipe * this.Rad) * Math.sin(Theta) * Math.cos(SCazR) + Math.sin(Dipe * this.Rad) * Math.cos(Theta);
                        const S = Math.cos(Dipe * this.Rad) * Math.cos(Theta) - Math.sin(Dipe * this.Rad) * Math.sin(Theta) * Math.cos(SCazR);
                        const Qinv = Math.min(1000.0, 1 / Q);
                        const T = Math.pow(R, 2) * Qinv * dBtA - dBtA;
                        const V = R * S * Be * Qinv * dDipA * this.Rad;
                        SumT2 += T * T;
                        SumVT += V * T;
                        SumV2 += V * V;
                        SumTBtD += T * BtDiff;
                        SumVBtD += V * BtDiff;
                        SumBtD2 += Math.pow(BtDiff, 2);
                    }
                }

                const G = [SumTBtD, SumVBtD];
                const H = [
                    [SumT2, SumVT],
                    [SumVT, SumV2]
                ];

                const HInv = this.matrixInverse(H);
                const ErrVec = this.multiplyMatrix(G, HInv);

                BErrors[0] += ErrVec[0] * dBtA; 
                BErrors[1] += ErrVec[1] * dDipA;

                const E = Math.sqrt(Math.pow(BErrors[0], 2) + Math.pow((BErrors[1] * this.Rad * Be), 2));
                if (Math.abs(E - ePrev) < precision) {
                    converged = true;
                    let StdErr = Math.abs(SumBtD2 - (ErrVec[0] * SumTBtD + ErrVec[1] * SumVBtD));
                    StdErr = StdErr / (inputs.length - 2);
                    BAcc[0] = HInv[0][0] * StdErr * dBtA;
                    BAcc[1] = HInv[1][1] * StdErr * dDipA;
                } else {
                    iteration++;
                    ePrev = E;
                }
            } catch (error) {
                BErrors[0] = 0.0;
                BErrors[1] = 0.0;
                iteration = this.MaxIteration;
            }
        } while (!converged && iteration < this.MaxIteration);

        return converged;
    }

    private CalcuateMagFieldErrorsD(inputs: MultiWellIFR1BackCalculatorInput[], DErrors: number[], DAcc: number[]): boolean {
        let converged = false;
        DErrors[0] = 0.0;
        DErrors[1] = 0.0;
        DAcc[0] = 0.0;
        DAcc[1] = 0.0;

        const dBtA = 100.0;
        const precision = 1.0;
        const dDipA = 0.1;

        let iteration = 0;
        let ePrev = 0.0;
        do {
            try {
                let SumU2 = 0.0, SumUW = 0.0, SumW2 = 0.0, SumUdipD = 0.0, SumWDipD = 0.0, SumDipD2 = 0.0;
                let Be = 0.0;
                for (const input of inputs) {
                    if (input.isValid) {
                        Be = input.nomBt - DErrors[0];
                        const Dipe = input.nomDip - DErrors[1];
                        const Theta = this.atanc(input.gz, Math.sqrt(Math.pow(input.gx, 2) + Math.pow(input.gy, 2)));
                        const SCaz = this.calcAZsc(input.gx, input.gy, input.gz, input.correctedBx, input.correctedBy, input.correctedBz, Be, Dipe);

                        const bzc = Be * Math.cos(Dipe * this.Rad) * Math.sin(Theta) * Math.cos(SCaz * this.Rad) + Be * Math.sin(Dipe * this.Rad) * Math.cos(Theta);
                        const Btc = Math.sqrt(input.correctedBx * input.correctedBx + input.correctedBy * input.correctedBy + bzc * bzc);
                        const bvc = this.bvCalc(input.gx, input.gy, input.gz, input.correctedBx, input.correctedBy, bzc);
                        const Bnc = Math.sqrt(Math.pow(Btc, 2) - Math.pow(bvc, 2));
                        const Dipc = this.atanc(Bnc, bvc);
                        const BtDiff = Btc - Be;
                        const DipDiff = Dipc * this.Deg - Dipe;
                        const SCazR = SCaz * this.Rad;
                        let Q = 1.0 - Math.pow((Math.sin(Theta) * Math.sin(SCazR)), 2);
                        if (Q === 0.0) Q = 0.001;
                        const R = Math.cos(Dipe * this.Rad) * Math.sin(Theta) * Math.cos(SCazR) + Math.sin(Dipe * this.Rad) * Math.cos(Theta);
                        const S = Math.cos(Dipe * this.Rad) * Math.cos(Theta) - Math.sin(Dipe * this.Rad) * Math.sin(Theta) * Math.cos(SCazR);
                        const Qinv = Math.min(1000.0, 1 / Q);
                        const U = S * R * Qinv / Be * dBtA * this.Deg;
                        const W = S * S * Qinv * dDipA - dDipA;
                        SumU2 += U * U;
                        SumUW += W * U;
                        SumW2 += W * W;
                        SumUdipD += U * DipDiff;
                        SumWDipD += W * DipDiff;
                        SumDipD2 += Math.pow(DipDiff, 2);
                    }
                }

                const G = [SumUdipD, SumWDipD];
                const H = [
                    [SumU2, SumUW],
                    [SumUW, SumW2]
                ];

                const HInv = this.matrixInverse(H);
                const ErrVec = this.multiplyMatrix(G, HInv);

                DErrors[0] += ErrVec[0] * dBtA;
                DErrors[1] += ErrVec[1] * dDipA;

                const E = Math.sqrt(Math.pow(DErrors[0], 2) + Math.pow((DErrors[1] * this.Rad * Be), 2));
                if (Math.abs(E - ePrev) < precision) {
                    converged = true;
                    let StdErr = Math.abs(SumDipD2 - (ErrVec[0] * SumUdipD + ErrVec[1] * SumWDipD));
                    StdErr = StdErr / (inputs.length - 2);
                    DAcc[0] = HInv[0][0] * StdErr * dBtA;
                    DAcc[1] = HInv[1][1] * StdErr * dDipA;
                } else {
                    iteration++;
                    ePrev = E;
                }
            } catch (error) {
                DErrors[0] = 0.0;
                DErrors[1] = 0.0;
                iteration = this.MaxIteration;
            }
        } while (!converged && iteration < this.MaxIteration);

        return converged;
    }

    private bvCalc(gx: number, gy: number, gz: number, bx: number, by: number, bz: number): number {
        const hsg = this.atanc(-gx, gy);
        const inc = this.atanc(gz, Math.sqrt(Math.pow(gx, 2) + Math.pow(gy, 2)));
        return -(bx * Math.cos(hsg) - by * Math.sin(hsg)) * Math.sin(inc) + bz * Math.cos(inc);
    }

    private calcAZsc(gx: number, gy: number, gz: number, bx: number, by: number, bz: number, Be: number, diped: number): number {
        const Phi = this.atanc(-gx, gy);
        const Theta = this.atanc(gz, Math.sqrt(Math.pow(gx, 2) + Math.pow(gy, 2)));
        const Bxp = bx * Math.cos(Phi) - by * Math.sin(Phi);
        const byp = bx * Math.sin(Phi) + by * Math.cos(Phi);

        const Rad = Math.PI / 180;
        const Dipe = diped * Rad;
        const Ben = Be * Math.cos(Dipe);
        const Bev = Be * Math.sin(Dipe);
        const st = Math.sin(Theta);
        const ct = Math.cos(Theta);
        let azseed = 0.0;
        let psin = 0.0;
        let psin2 = 0.0;
        let psin3 = 0.0;

        if (Theta > 1.66 || Theta < 1.5) {
            azseed = this.atanc((Bxp + Bev * st) / ct, -byp);
        } else {
            azseed = this.atanc(Bxp * ct + bz * st, -byp);
        }

        if (azseed < -90 * Rad) {
            psin = -135 * Rad;
            psin2 = -45 * Rad;
            psin3 = -90 * Rad;
        } else if (azseed < 0 * Rad) {
            psin = -45 * Rad;
            psin2 = -135 * Rad;
            psin3 = -90 * Rad;
        } else if (azseed >= 90 * Rad) {
            psin = 135 * Rad;
            psin2 = 45 * Rad;
            psin3 = 90 * Rad;
        } else {
            psin = 45 * Rad;
            psin2 = 135 * Rad;
            psin3 = 90 * Rad;
        }

        let start = 1;
        let converge = false;
        let psiprev = 0.0;
        let psinew = 0.0;

        while (start <= 3 && !converge) {
            switch (start) {
                case 1:
                    psiprev = psin;
                    break;
                case 2:
                    psiprev = psin2;
                    break;
                case 3:
                    psiprev = psin3;
                    break;
            }

            let numberOfIterations = 0;
            do {
                const bzc = Ben * Math.cos(psiprev) * st + Bev * ct;
                const denom = Bxp * ct + bzc * st;
                const psout = this.atanc(denom, -byp);
                const delp = psout - psiprev;

                if (denom === 0.0) {
                    psinew = psout;
                } else {
                    const grad = Ben * st * st * Math.sin(psiprev) * Math.sin(psout) * Math.cos(psout) / denom - 1.0;
                    psinew = psiprev - delp / grad;
                }

                if (Math.abs(psinew - psiprev) > this.LIMIT) {
                    converge = false;
                    psiprev = psinew;
                    numberOfIterations += 1;
                } else {
                    converge = true;
                }
            } while (!converge && numberOfIterations < 20);

            if (!converge) {
                start += 1;
            }
        }

        let SCaz = 0.0;
        if (converge) {
            SCaz = psinew * 180.0 / Math.PI;
        }

        while (SCaz < 0) {
            SCaz += 360.0;
        }

        return SCaz;
    }

    private matrixInverse(matrix: number[][]): number[][] | null {
        const numberOfRows = matrix.length;
        const numberOfColumns = matrix[0].length;
        if (numberOfRows === 2 && numberOfColumns === 2) {
            const result: number[][] = [
                [0, 0],
                [0, 0]
            ];
            const determinant = matrix[0][0] * matrix[1][1] - matrix[0][1] * matrix[1][0];

            result[0][0] = matrix[1][1] / determinant;
            result[0][1] = -matrix[0][1] / determinant;
            result[1][0] = -matrix[1][0] / determinant;
            result[1][1] = matrix[0][0] / determinant;

            return result;
        } else {
            return null;
        }
    }

    private multiplyMatrix(matrix1: number[], matrix2: number[][]): number[] | null {
        const matrix1ColumnNumber = matrix1.length;
        const matrix2RowNumber = matrix2.length;

        if (matrix1ColumnNumber === matrix2RowNumber) {
            const result: number[] = new Array(matrix2RowNumber).fill(0);
            for (let i = 0; i < matrix1ColumnNumber; i++) {
                result[i] = 0.0;
                for (let j = 0; j < matrix2RowNumber; j++) {
                    result[i] += matrix1[j] * matrix2[j][i];
                }
            }
            return result;
        } else {
            return null;
        }
    }

    private rad(d: number): number {
        return d * Math.PI / 180.0;
    }

    private atanc(den: number, num: number): number {
        if (den === 0.0) {
            if (num > 0) {
                return 0.5 * Math.PI;
            } else if (num < 0) {
                return -0.5 * Math.PI
            } else {
                return 0;
            }
        } else {
            return Math.atan2(num, den);
        }
    }
}