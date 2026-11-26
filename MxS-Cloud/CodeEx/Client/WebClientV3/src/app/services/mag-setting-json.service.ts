import { Injectable } from '@angular/core';
import _ from 'lodash';
import { CommunicationService } from './communication.service';
import { TransferItem } from 'ng-zorro-antd/transfer';

@Injectable({
  providedIn: 'root'
})

export class MagSettingJsonService {

  public MFMWaypointsarr: any = [];
  public MFMWaypointsTemparr: any = [];
  public mfmUserList: TransferItem[] = [];
  public mfmDefaultArray: TransferItem[] = [];
  public mfmUserTemmpList: TransferItem[] = [];

  public IFR1Waypointarr: any = [];
  public IFR1WaypointTemparr: any = [];
  public IFR1UserList: TransferItem[] = [];
  public IFR1DefaultArray: TransferItem[] = [];
  public IFR1UserTemmpList: TransferItem[] = [];

  public ImportWaypointarr: any = [];
  public ImportWaypointTemparr: any = [];
  public ImportUserList: TransferItem[] = [];
  public ImportTempList: TransferItem[] = [];
  public ImportDefaultArray: TransferItem[] = [];
  public bgsQueryWebList: any = [];

  constructor(private _communicationService: CommunicationService) { }

  public loadWellMFMWaypointHeaders(){
    this._communicationService.getMFMWaypoints().subscribe(data => {
      this.MFMWaypointsarr = data;
      this.MFMWaypointsTemparr = _.cloneDeep(data);
      this.mfmDefaultArray = _.cloneDeep(data);
      this.getAvailableMFMWaypointHeaders(data);
    })
  }

  public getAvailableMFMWaypointHeaders(data) {
    this.mfmUserList = [];
    this.mfmUserTemmpList = [];
    data.forEach(element => {
      this.mfmUserList.push({
        key: element.FriendlyName,
        title: element.FriendlyName,
        direction: element.Visible ? 'right' : 'left'
      });
      this.mfmUserTemmpList.push({
        key: element.FriendlyName,
        title: element.FriendlyName,
        direction: element.Visible ? 'right' : 'left'
      });
    })
    this.mfmUserList.sort((a, b) => a.title.localeCompare(b.title));
  }

  public loadWellIFR1WaypointHeaders(){
    this._communicationService.getIFR1Waypoints().subscribe(data => {
      this.IFR1Waypointarr = data;
      this.IFR1WaypointTemparr = _.cloneDeep(data);
      this.IFR1DefaultArray = _.cloneDeep(data);
      this.getAvailableIFR1WaypointHeaders(data);
    })
  }

  public getAvailableIFR1WaypointHeaders(data) {
    this.IFR1UserList = [];
    this.IFR1UserTemmpList = [];
    data.forEach(element => {
      this.IFR1UserList.push({
        key: element.FriendlyName,
        title: element.FriendlyName,
        direction: element.Visible ? 'right' : 'left'
      });
      this.IFR1UserTemmpList.push({
        key: element.FriendlyName,
        title: element.FriendlyName,
        direction: element.Visible ? 'right' : 'left'
      })
    })
    this.IFR1UserList.sort((a, b) => a.title.localeCompare(b.title));
  }

  public loadWellImportWaypointHeaders(){
    this._communicationService.getImportWaypoints().subscribe(data => {
      this.ImportWaypointarr = data;
      this.ImportWaypointTemparr = _.cloneDeep(data);
      this.ImportDefaultArray = _.cloneDeep(data);
      this.getAvailableImportWaypointHeaders(data);
    })
  }

  public getAvailableImportWaypointHeaders(data) {
    this.ImportUserList = [];
    this.ImportTempList = [];
    data.forEach(element => {
      this.ImportUserList.push({
        key: element.FriendlyName,
        title: element.FriendlyName,
        direction: element.Visible ? 'right' : 'left'
      });
      this.ImportTempList.push({
        key: element.FriendlyName,
        title: element.FriendlyName,
        direction: element.Visible ? 'right' : 'left'
      })
    })
    this.ImportUserList.sort((a, b) => a.title.localeCompare(b.title));
  }

  public loadBGSQueryWebsiteHeaders() {
    this._communicationService.getBGSQueryWebsite().subscribe(data => {
      this.bgsQueryWebList = data;
    });
  }

}
