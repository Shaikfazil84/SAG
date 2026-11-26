import { Injectable } from "@angular/core";
import { Solution } from "../models/Solutions";
import { CommunicationService } from "./communication.service";
import { InternalUserCommonService } from "./internal-user-common.service";

@Injectable({
    providedIn: 'root'
})
export class SolutionService {

    constructor(private _communicationService: CommunicationService, public _internalUserCommonService: InternalUserCommonService) {
    }
    private BGGMMODEL: string = "BGGM";
    private magneticModels: any;

    public getMaxBGGMMagneticModel(): string {
        // Use magneticModelInfo from InternalUserCommonService as it's already loaded
        const magneticModels = this._internalUserCommonService.magneticModelInfo || this.magneticModels;
        if (magneticModels && magneticModels.length > 0) {
            const orderedMagneticModels = magneticModels.map(m => m.Id).sort();
            const maxBggmNumber = orderedMagneticModels
                .filter(id => id.includes(this.BGGMMODEL))
                .map(id => {
                    const numPart = id.substring(4);
                    return !isNaN(Number(numPart)) ? Number(numPart) : 0;
                })
                .reduce((max, current) => Math.max(max, current), 0);

            const index = orderedMagneticModels.findIndex(item => item === this.BGGMMODEL + maxBggmNumber);
            return index > -1 ? orderedMagneticModels[index] : orderedMagneticModels[0];
        }
        return '';
    }

    public async  getDefaultMagneticModel(selectedSolution: Solution): Promise<Solution> {
        this.magneticModels = this._internalUserCommonService.magneticModelInfo;
        if (this.magneticModels.length > 0 && selectedSolution) {
            if (!selectedSolution.MagneticModel) {
                selectedSolution.MagneticModel = this.getMaxBGGMMagneticModel();
            }
            return selectedSolution;
        }
        return selectedSolution;
    }

}  