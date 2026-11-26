//import * as config from 'config';
import { AppConstants } from './AppConstants'
import { Waypoint } from 'src/app/models/Waypoint';
import { MxSWaypointTypeEnum } from "../enums/MxSWaypointTypeEnum";
import { Well } from "src/app/models/Well";
import { Injectable } from '@angular/core'; 
import { ParamStatus } from './ParamStatus';

export enum ParamKey {
  GRID = 'Grid',
  DECL = 'Decl'
}

@Injectable({
    providedIn: 'root'
  })

export class MFMIFRValidatorService {

    private _ifr1MagDecTolerance: number = 10.0;
    private _ifr1GridConvTolerance: number = 10.0;
    private _mfmMagDecTolerance: number = 10.0;
    private _mfmGridConvTolerance: number = 10.0;
    toleranceMap:Map<string,Map<string,ParamStatus>> = new Map();

    public populateWPParam(selectedWell: Well,currentWaypoint: Waypoint,key: string): ParamStatus {
        let ps:ParamStatus = new ParamStatus();
        switch (key) {
            case ParamKey.GRID:
                ps = this.getGridConvergenceStatus(currentWaypoint, selectedWell);
                break;

            case ParamKey.DECL:
                ps = this.getDeclinationStatus(currentWaypoint, selectedWell);
                break;

            default:
                console.warn(`populateParamStatus()::Unknown key provided: ${key}`);
                break;
        }
       return ps;
    }


    public populateParamStatus(selectedWell:Well,currentWayPoint:Waypoint,key:string):ParamStatus{
        let ps:ParamStatus = new ParamStatus();
        if(key === "Grid"){
              this.populateGCStatus(currentWayPoint,selectedWell,ps);
        }
        else if(key === "Decl"){
             this.populateDecStatus(currentWayPoint,selectedWell,ps);
        }       
        return ps;
    }

    constructor() {
    //this._ifr1MagDecTolerance = config.get<number>(AppConstants.IFR1MagDecTolerance);
    //this._ifr1GridConvTolerance = config.get<number>(AppConstants.IFR1GridConvTolerance);
    //this._mfmMagDecTolerance = config.get<number>(AppConstants.MFMMagDecTolerance);
     //this._mfmGridConvTolerance = config.get<number>(AppConstants.MFMGridConvTolerance);
    }

    public showNotificationIcon(selectedWell: Well, notifyMessages: string[]): boolean {
        let displayIcon = false;
        notifyMessages.push("Please double check the values entered in Mag Setting are accurate and there are no gross errors.\n");
        for (let waypoint of selectedWell.Waypoints) {
            const gridMsg = this.getGridConvergenceWarning(waypoint, selectedWell);
            const declMsg = this.getDeclinationWarning(waypoint, selectedWell);
            if (gridMsg) {
                notifyMessages.push(gridMsg);
            }
            if (declMsg) {
                notifyMessages.push(declMsg);
            }
        }
        if (notifyMessages.length > 1) {
            displayIcon = true;
        }
        return displayIcon;
    }

     public getGridConvergenceWarning(waypoint: Waypoint, well: Well): string | null {
        let warnMsg:string = null;
        if (well.GridConvergence === 0) {
            return warnMsg;
        }
        const tolerance = waypoint.Type === MxSWaypointTypeEnum.MFM ? this._mfmGridConvTolerance : this._ifr1GridConvTolerance;
        const percentageDiff = this.calculatePercentageDifference(well.GridConvergence, waypoint.GridConvergence);
        if (percentageDiff >= tolerance) {
           warnMsg = `The Grid Convergence on well info is ${well.GridConvergence} degs, the value in ${MxSWaypointTypeEnum[waypoint.Type]} waypoint ${waypoint.Name} is ${waypoint.GridConvergence} degs, a difference of ${percentageDiff}% exceeds a normal tolerance of ${tolerance}%.`;
           warnMsg = warnMsg.concat('\n').concat(AppConstants.CheckMsg);
        }
        return warnMsg;
    }

    public getDeclinationWarning(waypoint: Waypoint, well: Well): string | null {
        let warnMsg:string = null;
        if (well.Declination === 0) {
             return warnMsg;
        }
        let waypointDeclination: number;
        let tolerance: number;
        if (waypoint.Type === MxSWaypointTypeEnum.IFR1) {
            waypointDeclination = waypoint.IFRDeclination;
            tolerance = this._ifr1MagDecTolerance;
        } else {
            waypointDeclination = waypoint.BGGMDeclination;
            tolerance = this._mfmMagDecTolerance;
        }
        const percentageDiff = this.calculatePercentageDifference(well.Declination, waypointDeclination);
        if (percentageDiff >= tolerance) {
             warnMsg = `The Magnetic Declination on well info is ${well.Declination} degs, the value in ${MxSWaypointTypeEnum[waypoint.Type]} waypoint ${waypoint.Name} is ${waypointDeclination} degs, a difference of ${percentageDiff}% exceeds a normal tolerance of ${tolerance}%.`;
             warnMsg = warnMsg.concat('\n').concat(AppConstants.CheckMsg);        
        }
        return warnMsg;
    }

     private calculatePercentageDifference(actual: number, value: number): number {
        return actual === 0 ? 0 : Math.abs((actual - value) / actual * 100);
    }
    /*public showNotificationIcon(selectedWell:Well, notifyMessages:string[]):boolean{
           let displayIcon:boolean = false;
           let wayPointArray = selectedWell.Waypoints;

           notifyMessages.push("Please double check the values entered in Mag Setting are accurate and there are no gross errors.\n");
           for(let waypoint of wayPointArray){           
            const isGridConvergenceValid = this.IsGridConvergencePercentageValid(waypoint, selectedWell, notifyMessages);
            const isDeclinationValid = this.IsDeclinationPercentageValid(waypoint, selectedWell, notifyMessages);         
           }           
           if(notifyMessages.length > 1){
               displayIcon = true;  
               const warnMessage: string = notifyMessages.join('. ');    
            } 
            return displayIcon;
    }
      private IsGridConvergencePercentageValid(waypoint: Waypoint, selectedWell:Well, warningMsgs:string[]): boolean {
        let validGridPercent:boolean = true;
        if (selectedWell.GridConvergence === 0.0) {
            return validGridPercent;
        }
        let configPercentage = waypoint.Type === MxSWaypointTypeEnum.MFM ? this._mfmGridConvTolerance : this._ifr1GridConvTolerance;
        let wpType =  MxSWaypointTypeEnum[waypoint.Type];
        let wpName = waypoint.Name;
       
        let calculatedPercentage = Math.abs(((selectedWell.GridConvergence - waypoint.GridConvergence) / selectedWell.GridConvergence) * 100);
        
        if (calculatedPercentage >= configPercentage) {
            let message = `The Grid Convergence on well info is ${selectedWell.GridConvergence} degs, the value in ${wpType} waypoint ${wpName} is ${waypoint.GridConvergence} degs, A difference of ${calculatedPercentage} % exceeds a normal tolerance of ${configPercentage} %. \n`;
            warningMsgs.push(message);
            validGridPercent = false;
        }            
        return validGridPercent;
    }
    public IsDeclinationPercentageValid(waypoint: Waypoint, selectedWell:Well, warningMsgs:string[]): boolean {
        let validDeclinePercent:boolean = true;
        if (selectedWell.Declination === 0.0) {
            return validDeclinePercent;
        }
        let configPercentage = 0.0;
        let calculatedPercentage = 0.0;
        let wellDeclination = selectedWell.Declination;
        let waypointDeclination = 0.0;
        let wpType =  MxSWaypointTypeEnum[waypoint.Type];
        let wpName = waypoint.Name;
       
        if (waypoint.Type === MxSWaypointTypeEnum.IFR1) {
            configPercentage = this._ifr1MagDecTolerance;
            waypointDeclination = waypoint.IFRDeclination;
            calculatedPercentage = Math.abs(((wellDeclination - waypoint.IFRDeclination) / wellDeclination) * 100);
        } else {
            configPercentage = this._mfmMagDecTolerance;
            calculatedPercentage = Math.abs(((wellDeclination - waypoint.BGGMDeclination) / wellDeclination) * 100);
            waypointDeclination = waypoint.BGGMDeclination;
        }
        if (calculatedPercentage >= configPercentage) {
            let message = `The Magnetic Declination on well info is ${wellDeclination} degs, the value in ${wpType} waypoint ${wpName} is ${waypointDeclination} degs, a difference of ${calculatedPercentage} % exceeds a normal tolerance of ${configPercentage} %. \n`;
             warningMsgs.push(message);   
            validDeclinePercent = false;       
        }
        return validDeclinePercent;
    } */

    private getGridConvergenceStatus(waypoint: Waypoint, well: Well): ParamStatus {
        let ps: ParamStatus = new ParamStatus('', false);
        const warning = this.getGridConvergenceWarning(waypoint, well);
        if (warning) {
            //ps = new ParamStatus(`${warning}\n${AppConstants.CheckMsg}`, true);
            ps = new ParamStatus(`${warning}`, true);
        }
        return ps;
    }

    private getDeclinationStatus(waypoint: Waypoint, well: Well): ParamStatus {
        let ps:ParamStatus = new ParamStatus('', false);
        const warning = this.getDeclinationWarning(waypoint, well);
        if (warning){
            //ps = new ParamStatus(`${warning}\n${AppConstants.CheckMsg}`, true);
            ps = new ParamStatus(`${warning}`, true);
        }
        return ps;
    }
    
    private populateGCStatus(waypoint: Waypoint, selectedWell:Well,ps:ParamStatus): void {
        let validGridPercent:boolean = true;
        if (selectedWell.GridConvergence === 0.0) {
            return;
        }
        let configPercentage = waypoint.Type === MxSWaypointTypeEnum.MFM ? this._mfmGridConvTolerance : this._ifr1GridConvTolerance;
        let wpType =  MxSWaypointTypeEnum[waypoint.Type];
        let wpName = waypoint.Name;
        let calculatedPercentage = Math.abs(((selectedWell.GridConvergence - waypoint.GridConvergence) / selectedWell.GridConvergence) * 100);        
        if (calculatedPercentage >= configPercentage) {
            let statusMsg = `The Grid Convergence on well info is ${selectedWell.GridConvergence} degs, the value in ${wpType} waypoint ${wpName} is ${waypoint.GridConvergence} degs, A difference of ${calculatedPercentage} % exceeds a normal tolerance of ${configPercentage} %. \n`;
            statusMsg  = statusMsg.concat(AppConstants.CheckMsg);
            validGridPercent = false;      
            ps.highlight = true;
            ps.message = statusMsg;
        }            
        //return validGridPercent;
    }

    public populateDecStatus(waypoint: Waypoint, selectedWell:Well, ps:ParamStatus): void {
        let validDeclinePercent:boolean = true;
        if (selectedWell.Declination === 0.0) {
            return; //validDeclinePercent;
        }
        let configPercentage = 0.0;
        let calculatedPercentage = 0.0;
        let wellDeclination = selectedWell.Declination;
        let waypointDeclination = 0.0;
        let wpType =  MxSWaypointTypeEnum[waypoint.Type];
        let wpName = waypoint.Name;       
        if (waypoint.Type === MxSWaypointTypeEnum.IFR1) {
            configPercentage = this._ifr1MagDecTolerance;
            waypointDeclination = waypoint.IFRDeclination;
            calculatedPercentage = Math.abs(((wellDeclination - waypoint.IFRDeclination) / wellDeclination) * 100);
        } else {
            configPercentage = this._mfmMagDecTolerance;
            calculatedPercentage = Math.abs(((wellDeclination - waypoint.BGGMDeclination) / wellDeclination) * 100);
            waypointDeclination = waypoint.BGGMDeclination;
        }
        if (calculatedPercentage >= configPercentage) {
            let statusMsg = `The Magnetic Declination on well info is ${wellDeclination} degs, the value in ${wpType} waypoint ${wpName} is ${waypointDeclination} degs, a difference of ${calculatedPercentage} % exceeds a normal tolerance of ${configPercentage} %. \n`;
            statusMsg  = statusMsg.concat(AppConstants.CheckMsg);
            validDeclinePercent = false;   
            ps.highlight = true;
            ps.message = statusMsg;               
        }
        //return validDeclinePercent;
    }

   
    private populateParamMap(wpName: string, key: string, msg: string, paramMap: Map<string, ParamStatus>): void {
        const ps = new ParamStatus(`${msg}${AppConstants.CheckMsg}`, true);
        paramMap.set(key, ps);
        this.toleranceMap.set(wpName, paramMap);
    }

    private appendCheckMessage(msg: string): string {
        return `${msg}\n${AppConstants.CheckMsg}`;
    }

}