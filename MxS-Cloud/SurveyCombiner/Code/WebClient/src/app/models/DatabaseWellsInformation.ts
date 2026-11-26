import { WellInformation } from "./WellInformation";

export class DatabaseWellsInformation{
    activeWell: string;
    activeRun: string;
    wells: WellInformation[] = [];
}