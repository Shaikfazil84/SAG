import { Component } from '@angular/core';
import { environment } from '../../../environments/environment';
import { CommonService } from '../../services/common.services';
import { CommunicationService } from '../../services/communication.services';
import { SignalRService } from '../../services/signalr.service';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NgZorroAntdModule } from '../../shared/shared-module/ng-zorro-antd.module';
import { SystemSummaryInfo } from '../../models/WellBore/SystemSummaryInfo';

@Component({
  selector: 'app-sidebar',
  imports: [CommonModule, FormsModule, ReactiveFormsModule, NgZorroAntdModule],
  templateUrl: './sidebar.component.html',
  styleUrl: './sidebar.component.less'
})
export class SidebarComponent {

  public serverConnectionLight: boolean = false;
  public environment = environment
  public applicationVersion:string;
  public simulationStatus : boolean = false;
  public surveyCounts : SystemSummaryInfo = new SystemSummaryInfo()


  constructor(public _commonService: CommonService,
    private signalRService:SignalRService,
    private _communicationService:CommunicationService) {

      this.getVersion()
          this.subscribeToConnectionStatus();
          if (localStorage.getItem('isServerConnected') == 'true') {
            this.serverConnectionLight = true;
          }
          if (localStorage.getItem('isServerConnected') == 'false') {
            this.serverConnectionLight = false;
          }

          this.simulationModeStatus()

          this._commonService.emitWitsmlStatus.subscribe(data=>{
            if(data){
              this.getSurveysSummary()
              this.getAllSurveysCounts()
            }
            
          })
    
  }
  
  getVersion() {
    this._communicationService.getVersion().subscribe((data: any) => {
      this.applicationVersion = data;
    })
  }

  public subscribeToConnectionStatus(): void {
    this.signalRService.isServerConnected$.subscribe((data: any) => {
      if (data === true) {
        this.serverConnectionLight = true;
      }
      if (data === false) {
        this.serverConnectionLight = false;
      }
    });
  }
  

  resetFilters() {
    this._commonService.selectedVendor = 'All Vendors';
    this._commonService.selectedSurveyType = -1;
    this._commonService.startDate = null;
    this._commonService.endDate = null;
    this._commonService.searchText = '';
    this._commonService.minFilterByAutoRejectedSurveys = null;
  
    // Reset filtered array to default
    this._commonService.filteredWellBoreArr = [...this._commonService.wellBoreArr];
    // this._commonService.reinitializeMap()
  }


  
  getSurveysSummary() {
    this._communicationService.getSummaryInformation().subscribe((data:SystemSummaryInfo) => {
      if (data) {
       this.updateSurveyCounts(data)
      }
    });
  }
  
  getAllSurveysCounts(): void {
    this.signalRService.wellboreSurveysCounts.subscribe((data: any) => {
      if (data && data.value) {
        this.updateSurveyCounts(data.value);
      }
    });
  }
  
  updateSurveyCounts(data: SystemSummaryInfo): void {
    this.surveyCounts.totalAutoApprovedSurveys = data?.totalAutoApprovedSurveys || 0;
    this.surveyCounts.totalUserApprovedSurveys = data?.totalUserApprovedSurveys || 0;
    this.surveyCounts.totalAutoRejectedSurveys =  data?.totalAutoRejectedSurveys || 0;
    this.surveyCounts.totalUserRejectedSurveys = data?.totalUserRejectedSurveys || 0;
    this.surveyCounts.totalUnknownSurveys = data?.totalUnknownSurveys || 0;
    this.surveyCounts.totalSurveys = data.totalSurveys
  }

  simulationModeStatus(){
    this._communicationService.getSimulationModeStatus().subscribe(data=>{
          this.simulationStatus = data
    })
  }
}