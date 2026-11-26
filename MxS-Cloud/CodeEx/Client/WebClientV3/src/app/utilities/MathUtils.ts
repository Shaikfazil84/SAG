export class MathUtils {
    public static compareDouble(inputA: number, inputB: number, degree: number = 5E-07):boolean{
        return Math.abs(inputA - inputB) < degree;
    }
}