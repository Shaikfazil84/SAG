import { Well } from "../Well";

export class IFR1BackCalculatorWell{
    well: Well;
    distance: number = 20.0;
    public checked: boolean = false;
    public disabled: boolean = false;
    public updatedLatitude: string = '';
    public updatedLongitude: string = '';
}
