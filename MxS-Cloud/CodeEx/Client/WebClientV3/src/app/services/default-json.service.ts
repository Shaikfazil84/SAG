import { Injectable } from '@angular/core';
import { CommunicationService } from './communication.service';
import _ from 'lodash';
import { TransferItem } from 'ng-zorro-antd/transfer';
import { NzNotificationService } from 'ng-zorro-antd/notification';


declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);


@Injectable({
  providedIn: 'root'
})

export class JSONService {

  constructor(private _communicationService: CommunicationService,private _notification:NzNotificationService) {
  }

  public wellSelectorsHeaderArr: any = [];
  public wellSelectorsHeaderTempArr: any = [];
  public wellSelectorsHeaderDefaultArr: any = [];
  public wellSelectorHeaders: any = [];
  public headersList: TransferItem[] = [];
  public usersTempList: TransferItem[] = [];
  public regions: string[] = [];
  public regionsList: string[] = [];
  public regionEntireList: any = [];
  public timeZone: any = [];
  public magneticModelInfo: any = [];

  loadWellSelectorHeaders() {
    const storedHeaders = JSON.parse(localStorage.getItem('wellSelectorHeaders') || '[]');
    this._communicationService.getWellSelectorHeaders().subscribe((data: any) => {
      if (storedHeaders.length === 0) {
        const initialVisibleHeaders = data
          .filter(header => header.Visible && header.columnKey)
          .map(header => ({ key: header.columnKey }));
        localStorage.setItem('wellSelectorHeaders', JSON.stringify(initialVisibleHeaders));
      }
  
      this.wellSelectorHeaders = data.map(header => {
        const isStoredVisible = storedHeaders.some(storedHeader => storedHeader.key === header.columnKey);
        return {
          ...header,
          Visible: isStoredVisible || header.Visible
        };
      }).sort((a, b) => a.Order - b.Order);
  
      this.wellSelectorsHeaderTempArr = _.cloneDeep(this.wellSelectorHeaders);
      this.wellSelectorsHeaderDefaultArr = _.cloneDeep(this.wellSelectorHeaders);
      this.getAvailableHeaders(this.wellSelectorHeaders);
    });
  }
  
  getAvailableHeaders(data) {
    this.headersList = data.map(element => ({
      key: element.columnKey ? element.columnKey.toString() : '',
      title: element.FriendlyName || 'Unknown Title',
      direction: element.Visible ? 'right' : 'left'
    }));
  
    this.headersList.sort((a, b) => a.title.localeCompare(b.title));
    this.usersTempList = _.cloneDeep(this.headersList).filter(header => header.direction === 'left');
    this.usersTempList.sort((a, b) => a.title.localeCompare(b.title));
  }
  
  getClientData() {
    this._communicationService.getRegionList().subscribe((list) => {
      if (list) {
        this.regionEntireList = list;
        this.regions = this.regionsList = _.keys(this.regionEntireList);
      }
    })

    this._communicationService.getTimezoneList().subscribe(data => {
      this.timeZone = data;
    })

    this._communicationService.getMagneticModelsInfo().subscribe((data: any) => {
      if (data.Success && data.Data) {
        this.magneticModelInfo = Object.keys(data.Data).map(key => ({ Id: key, value: data.Data[key] }));
        // const defaultValue = 'BGGM2019';
        // const hasDefaultValue = this.magneticModelInfo.some(model => model.Id === defaultValue);
        // if (!hasDefaultValue) {
        //   this.magneticModelInfo.unshift({ Id: defaultValue, value: defaultValue });
        // }
      }
    }, (err => {
      this.errorHandeling(err)
    }));

  }

  errorHandeling(err) {
    loadingServiceHide('addwellbtn');
    if (err.error?._messages?.length > 0) {
      this._notification.error('', err.error._messages[0], {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 5000
      })
    }
    else {
      this._notification.error('', err.message, {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 5000
      })
    }

  }


}
