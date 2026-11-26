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

export class MultiIFR1JSONService {

  constructor(private _communicationService: CommunicationService,private _notification:NzNotificationService) {
    this.loadWellSelectorHeaders();
  }

  public wellSelectorsHeaderArr: any = [];
  public wellSelectorsHeaderTempArr: any = [];
  public wellSelectorsHeaderDefaultArr: any = [];
  public wellSelectorHeaders: any = [];
  public availableWellsHeaders: any = [];
  public selectedWellsHeaders: any = [];
  public availableWellsHeadersTemp: any = [];
  public selectedWellsHeadersTemp: any = [];
  public headersList: TransferItem[] = [];
  public usersTempList: TransferItem[] = [];

  loadWellSelectorHeaders() {
    const storedHeaders = JSON.parse(localStorage.getItem('multiWellSelectorHeaders') || '[]');
    const storedAvailableHeaders = JSON.parse(localStorage.getItem('multiWellSelectorAvailableHeaders') || '[]');
    const storedSelectedHeaders = JSON.parse(localStorage.getItem('multiWellSelectorSelectedHeaders') || '[]');
    this._communicationService.getIFR1WellSelector().subscribe((data: any) => {
      if (storedHeaders.length === 0) {
        const initialVisibleHeaders = data
          .filter(header => header.Visible && header.columnKey)
          .map(header => ({ key: header.columnKey }));
        localStorage.setItem('multiWellSelectorHeaders', JSON.stringify(initialVisibleHeaders));
        localStorage.setItem('multiWellSelectorAvailableHeaders', JSON.stringify(initialVisibleHeaders));
        localStorage.setItem('multiWellSelectorSelectedHeaders', JSON.stringify(initialVisibleHeaders));
      }
  
      this.wellSelectorHeaders = data.map(header => {
        const isStoredVisible = storedHeaders.some(storedHeader => storedHeader.key === header.columnKey);
        return {
          ...header,
          Visible: isStoredVisible || header.Visible
        };
      }).sort((a, b) => a.Order - b.Order);

      // Initialize available wells headers
      this.availableWellsHeaders = data.map(header => {
        const isStoredVisible = storedAvailableHeaders.length > 0 
          ? storedAvailableHeaders.some(storedHeader => storedHeader.key === header.columnKey)
          : storedHeaders.some(storedHeader => storedHeader.key === header.columnKey) || header.Visible;
        return {
          ...header,
          Visible: isStoredVisible
        };
      }).sort((a, b) => a.Order - b.Order);

      // Initialize selected wells headers
      this.selectedWellsHeaders = data.map(header => {
        const isStoredVisible = storedSelectedHeaders.length > 0
          ? storedSelectedHeaders.some(storedHeader => storedHeader.key === header.columnKey)
          : storedHeaders.some(storedHeader => storedHeader.key === header.columnKey) || header.Visible;
        return {
          ...header,
          Visible: isStoredVisible
        };
      }).sort((a, b) => a.Order - b.Order);
  
      this.wellSelectorsHeaderTempArr = _.cloneDeep(this.wellSelectorHeaders);
      this.wellSelectorsHeaderDefaultArr = _.cloneDeep(this.wellSelectorHeaders);
      this.availableWellsHeadersTemp = _.cloneDeep(this.availableWellsHeaders);
      this.selectedWellsHeadersTemp = _.cloneDeep(this.selectedWellsHeaders);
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
