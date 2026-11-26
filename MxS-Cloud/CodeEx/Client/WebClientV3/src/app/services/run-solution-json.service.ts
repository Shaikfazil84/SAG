import { Injectable } from '@angular/core';
import _ from 'lodash';
import { CommunicationService } from './communication.service';

@Injectable({
  providedIn: 'root'
})

export class RunSolutionJsonService {
  
  public runsHeaders: Array<any> = [];
  public runsHeadersList: Array<any> = [];
  public runsHeaderTempArr: Array<any> = [];
  public runsHeaderDefaultArr: Array<any> = [];
  public runSelectionTempList: Array<any> = [];

  public solutionsHeaders: Array<any> = [];
  public solutionsHeadersList: Array<any> = [];
  public solutionsHeaderTempArr: Array<any> = [];
  public solutionsHeaderDefaultArr: Array<any> = [];
  public solutionsSelectionTempList: Array<any> = [];

  public defaultRules: Array<any> = new Array<any>()
  public isRunsColumnOptionVissible: boolean = false;
  public isSolutionColumnOptionVissible: boolean = false;

  constructor(public _communicationService: CommunicationService) { }

  public loadWellRunHeaders() {
    this._communicationService.getRunsHeaders().subscribe((data: any) => {
      this.runsHeaders = data.sort((a, b) => a.Order - b.Order);
      // this.runsHeaderTempArr = _.cloneDeep(data);
      // this.runsHeaderDefaultArr = _.cloneDeep(data);
      // this.getAvailableRunHeaders(data);
      this.runsHeaderTempArr = _.cloneDeep(this.runsHeaders);
      this.runsHeaderDefaultArr = _.cloneDeep(this.runsHeaders);
      this.getAvailableRunHeaders(this.runsHeaders);
    })
  }

  public loadWellSolutionHeaders() {
    this._communicationService.getSolutionsHeaders().subscribe((data: any) => {
      this.solutionsHeaders = data.sort((a, b) => a.Order - b.Order);
      // this.solutionsHeaderTempArr = _.cloneDeep(data);
      // this.solutionsHeaderDefaultArr = _.cloneDeep(data);
      // this.getAvailableSolutionHeaders(data);
      this.solutionsHeaderTempArr = _.cloneDeep(this.solutionsHeaders);
      this.solutionsHeaderDefaultArr = _.cloneDeep(this.solutionsHeaders);
      this.getAvailableSolutionHeaders(this.solutionsHeaders);
    })
  }

  public getAvailableRunHeaders(data) {
    data.forEach(element => {
      this.runsHeadersList.push({
        key: element.columnKey ? element.columnKey.toString() : '',
        title: element.FriendlyName || 'Unknown Title',
        direction: element.Visible ? 'right' : 'left'
      });
      this.runSelectionTempList.push({
        key: element.toString(),
        title: element.FriendlyName,
        direction: element.Visible ? 'right' : 'left'
      });
    });
    this.runsHeadersList.sort((a, b) => a.title.localeCompare(b.title));
  }

  public getAvailableSolutionHeaders(data) {
    data.forEach(element => {
      this.solutionsHeadersList.push({
        key: element.ColumnKey ? element.ColumnKey.toString() : '',
        title: element.FriendlyName || 'Unknown Title',
        direction: element.Visible ? 'right' : 'left'
      });
      this.solutionsSelectionTempList.push({
        key: element.toString(),
        title: element.FriendlyName,
        direction: element.Visible ? 'right' : 'left'
      });
    });
    this.solutionsHeadersList.sort((a, b) => a.title.localeCompare(b.title));
  }

  GetMandatoryRules() {
    this._communicationService.GetMandatoryRules().subscribe((data: any) => {
      this.defaultRules = data.Data
    })
  }

}
