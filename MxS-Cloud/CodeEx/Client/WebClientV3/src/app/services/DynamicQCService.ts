import { Injectable } from '@angular/core';
import { MxSConstant } from '../constants/MxSConstant';
import { MxSAzimuthTypeEnum } from '../enums/MxSAzimuthTypeEnum';
import { MxSMagneticModelType } from '../enums/MxSMagneticModelType';
import { MxSMSA } from '../enums/MxSMSA';
import { DynamicQCInputParameters } from '../models/MxSDynamicQCInputParameters';
import { CommunicationService } from './communication.service';

@Injectable({
    providedIn: 'root'
})
export class DynamicQCService {

    private MWD = "MWD";
    private MWDSC = "MWD+SC";
    private MS = "MS";
    private Plus = "+";

    constructor(private _communicationservice: CommunicationService) {

    }
    public async getDynamicQCParameters(
        magneticReference: MxSMagneticModelType | null,
        aziType: MxSAzimuthTypeEnum | null,
        msa: MxSMSA | null
    ): Promise<DynamicQCInputParameters> {
        const dynamicQCInputParameters = new DynamicQCInputParameters();
        dynamicQCInputParameters.IPMToolCode = this.buildIPMToolCode(magneticReference, aziType, msa);
        const text = dynamicQCInputParameters.IPMToolCode.replace(/\+/g, "");
    
        try {
            const data = await this._communicationservice.getDynamicQCParameters().toPromise();
            const newConfiguration = JSON.parse(JSON.stringify(data));
            const parameters = newConfiguration.DynamicQCParameters[text];
    
            if (parameters) {
                dynamicQCInputParameters.DGxyz = parseFloat(parameters[MxSConstant.AccelorometerBias] || '0');
                dynamicQCInputParameters.DBxyz = parseFloat(parameters[MxSConstant.MagBiases] || '0');
                dynamicQCInputParameters.DBzMod = parseFloat(parameters[MxSConstant.AMIL] || '0');
                dynamicQCInputParameters.DEC = parseFloat(parameters[MxSConstant.DEC] || '0');
                dynamicQCInputParameters.DBH = parseFloat(parameters[MxSConstant.DBH] || '0');
                dynamicQCInputParameters.DDipe = parseFloat(parameters[MxSConstant.MDI] || '0');
                dynamicQCInputParameters.DBe = parseFloat(parameters[MxSConstant.MFI] || '0');
                dynamicQCInputParameters.Sxy = parseFloat(parameters[MxSConstant.Sxy] || '0');
                dynamicQCInputParameters.BGm = parseFloat(parameters[MxSConstant.BGm] || '0');
                dynamicQCInputParameters.DBNoise = parseFloat(parameters[MxSConstant.DeltaBNoise] || '0');
                dynamicQCInputParameters.DDipNoise = parseFloat(parameters[MxSConstant.DeltaDipNoise] || '0');
            }
        } catch (error) {
            console.error("Error fetching Dynamic QC Parameters:", error);
        }
    
        return dynamicQCInputParameters;
    }
    
     buildIPMToolCode(magRef: MxSMagneticModelType, aziType: MxSAzimuthTypeEnum, msa: MxSMSA): string {
        let ipmToolCode = '';
        let ipmAziType = '';
        let ipmMsa = '';
    
        if (aziType === MxSAzimuthTypeEnum.LongCollar) {
            ipmAziType = this.MWD;
        } else {
            ipmAziType = this.MWDSC;
        }
    
        if (msa === MxSMSA.Yes) {
            ipmMsa = this.MS;
            ipmToolCode = `${ipmAziType}${this.Plus}${MxSMagneticModelType[magRef]}${this.Plus}${ipmMsa}`;
        } else {
            ipmToolCode = `${ipmAziType}${this.Plus}${MxSMagneticModelType[magRef]}`;
        }
    
        return ipmToolCode;
    }

}
