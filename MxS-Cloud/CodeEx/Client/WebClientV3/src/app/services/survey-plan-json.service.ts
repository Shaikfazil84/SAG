import { Injectable } from '@angular/core';
import * as _ from 'lodash';
import { CommunicationService } from './communication.service';

@Injectable({
  providedIn: 'root'
})

export class SurveyPlanJsonService {

  public planHeadersArr: any;
  public planHeadersTempArr: any;
  public rulesetModalHeadersArr: any = [];

  constructor(private _communicationService: CommunicationService) { }

  //plan Tab
  public getPlanHeaders(): void {
    this._communicationService.getPlanHeaders().subscribe((data: any) => {
      this.planHeadersArr = data.sort((a, b) => a.Order - b.Order);
      this.planHeadersTempArr = _.cloneDeep(data);
    });
  }

  //Survey Tab
  getRulesetModalHeaders() {
    this._communicationService.getRuleSetModalHeaders().subscribe(data => {
      this.rulesetModalHeadersArr = data;
    })
  }

}
