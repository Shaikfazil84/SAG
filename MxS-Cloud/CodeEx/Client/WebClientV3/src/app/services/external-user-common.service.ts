import { AfterViewInit, EventEmitter, Injectable, OnInit } from '@angular/core';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { NzUploadChangeParam, NzUploadFile } from 'ng-zorro-antd/upload';
import { ImportSurveyResult } from '../models/importSurveyResult';
import { ResultObject } from '../models/ResultObject';
import { ThirdPartyWell } from '../models/thirdpartywell';
import { Well } from '../models/Well';
import { CommunicationService } from './communication.service';
import { SignalRService } from './signalr.service';
import { Router } from '@angular/router';
import { pairwise } from 'rxjs/operators';


declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

@Injectable({
  providedIn: 'root'
})
export class ExternalUserCommonService implements OnInit, AfterViewInit {

  // 3MWD Variable //
  public getThirdpartywellsResponse: ResultObject = new ResultObject();
  public externalWellList: Array<ThirdPartyWell> = new Array<ThirdPartyWell>;
  public wellNameArr: Array<string> = [];
  public selectedWellName: string;
  public selectedWellDataForExternalUser: ThirdPartyWell = new ThirdPartyWell();
  // public dashboardContentArr: Array<ThirdPartyWell> = new Array<ThirdPartyWell>;
  public disableAddToDashboardBtn: boolean = false;
  public uploadedResultData: ImportSurveyResult;
  public isUploadedModalDataVisible: boolean = false;
  public selectedAllUploadedSurveys: boolean = false;
  private previouslySelFile: string = '';
  public internalDashboardContentArr: Array<Well> = new Array<Well>;
  public selectedIndex: number = 0;
  public templateErrorMessage: string;
  public errorMessage: string;
  public externalUserdashboardCardCount: number = 0;
  public selectedRunNumberForUploadSurveys: string = 'All';
  public selectedRunNumberForCorrectionSurveys: string = 'All';
  private _pendingAutoNavigateWellId: string | null = null; // Track if we need to auto-navigate after API
  private _hasInitializedReconnectHandler = false; // Ensure only one reconnect subscription
  // 3MWD Variable //
  // Max Survey Client //

  public currentWellDataForWellDetails: EventEmitter<any> = new EventEmitter();
  public selectedExternalUserDashboardLayout: string = 'Dashboard';
  public uploadSurveysHeaders: any = [];

  // Max Survey Client //

  constructor(private _communicationService: CommunicationService,
    private _signalRService: SignalRService,
    private _notification: NzNotificationService,
    private _router: Router) {

  }

  async ngOnInit() {
    const data = await this._signalRService.isServerConnected$.toPromise();
      if (data === true) {
        this.thirdPartyInit();
      }
  }

  ngAfterViewInit(): void {

  }





  // 3MWD User //
  public thirdPartyInit() {
    loadingServiceShow(1, 'addwellbtn', true, 'Fetching Wells');
    this._communicationService.getExternalUserWellList().subscribe(data => {
      loadingServiceHide('addwellbtn');
      this.externalWellList = data.Data
      if (this.externalWellList !== undefined) {
        this.externalWellList.forEach(element => {
          this.wellNameArr.push(element.WellName);
          let errorMessage = 'There are currently no templates assigned to the well: ' + element.WellName;
          let a = data._messages.findIndex(x => x == errorMessage)
          // this.getthirdpartyallwellsData[a].isErrorMessageAvailable = false
          if (a > -1) {
            element.isErrorMessageAvailable = true;
            element.errorMessage = 'There are currently no templates assigned to the well: ' + element.WellName
          }
        });
      }

      if (this.externalWellList.length == 1) {
        this.selectedWellDataForExternalUser = this.externalWellList[0]
        // Wait for GetUserWell to complete before navigating
        this.addWellToDashboard(this.selectedWellDataForExternalUser, true);
      }

      if (this.externalWellList.length > 1) {
        this.externalWellList.forEach(element => {
          if (element.Status == 'Active' ||
            element.Status == 'PendingReview' ||
            element.Status == 'PreSpud') {
            this.addWellToDashboard(element)

          }
          this._router.navigate(['dashboard']);
        });
      }


    }, (err) => {
      loadingServiceHide('addwellbtn');
      console.log('err', err)
      if (err.statusText !== 'Unknown Error') {
        this.errorMessage = err.error._messages[0];
        this.getThirdpartywellsResponse = err
      }

    });

    this._signalRService.WellStateChanged.subscribe(wellId => {
      this._signalRService.unPinWell(wellId)
      let index = this.externalWellList.findIndex((x) => x.Id == wellId)
      if (index > -1) {
        this.externalWellList.splice(index, 1);
        if (this.isCurrentWellRoute(wellId)) {
          this.externalUserdashboardCardCount = this.externalUserdashboardCardCount - 1
          this._router.navigate(['/home']);
        }
      }

    });

    this._signalRService.On3MWDResourecUpdate.subscribe(payload => {
      let index = this.externalWellList.findIndex((x) => x.Id == payload[0])
      if (payload[1] == 1) {
        if (index > -1) {
          this._signalRService.unPinWell(payload[0])
          this.externalWellList.splice(index, 1);

          this.externalUserdashboardCardCount = this.externalUserdashboardCardCount - 1
          if (this.isCurrentWellRoute(payload[0])) {
            this._router.navigate(['/home']);
          }
        }
      }
      else if (payload[1] == 0) {
        this._communicationService.getThirdPartyWell(payload[0]).subscribe(userWell => {
          let response: ThirdPartyWell = userWell.Data;
          if (response) {
            let index = this.externalWellList.findIndex(x => x.Id == response.Id)
            //  console.log(userWell.Data)
            if (index == -1) {
              this.externalUserdashboardCardCount = this.externalUserdashboardCardCount + 1
              this.externalWellList.push(response)
              this._notification.success('', 'New Well Available', {
                nzClass: 'notification-class',
                nzPlacement: 'topRight',
                nzDuration: 2000,
              });
            }


            let errorMessage = 'There are currently no templates assigned to the well: ' + response.WellName;
            let a = userWell._messages.findIndex(x => x == errorMessage)
            if (a > -1) {
              response.isErrorMessageAvailable = true;
              response.errorMessage = 'There are currently no templates assigned to the well: ' + response.WellName
            }

          }

        })
      }

    })

    this._signalRService.SimpleReceived.subscribe(wellId => {
      let index = this.externalWellList.findIndex(a => a?.Id === wellId);
      if (index > -1) {
        this.externalWellList[index].isSignalrDataUpdated = true;
        this.GetUserWell(wellId);
        this._notification.success('', 'Well Updated', {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 3000,
          nzKey : wellId,
        });
      }
    });

    // Re-pin dashboard wells when SignalR reconnects after a drop (e.g. background tab).
    // Uses in-memory externalWellList — no localStorage, no shared-service changes.
    // pairwise gives us [previous, current] so we only act on false→true transitions.
    if (!this._hasInitializedReconnectHandler) {
      this._hasInitializedReconnectHandler = true;
      this._signalRService.isServerConnected$.pipe(pairwise()).subscribe(
        ([wasConnected, isConnected]) => {
          if (!wasConnected && isConnected) {
            const pinnedWellIds = this.externalWellList
              .filter(w => w.isAddToDashboardBtnDisable === true)
              .map(w => w.Id);
            if (pinnedWellIds.length > 0) {
              console.log('Re-pinning external wells after reconnect:', pinnedWellIds);
              this._signalRService.pinWell(pinnedWellIds);
            }
          }
        }
      );
    }

  }

  public selecteWellDetails(wellId) {
    let index = this.externalWellList.findIndex(a => a.Id === wellId);
    if (index > -1) {
      this.selectedWellDataForExternalUser = this.externalWellList[index];
      this.currentWellDataForWellDetails.emit(this.selectedWellDataForExternalUser);
      this.selectedIndex = 0;
    }
  }

  public addWellToDashboard(wellData, autoNavigate: boolean = false) {
    // Store the wellId for navigation after API completes
    if (autoNavigate) {
      this._pendingAutoNavigateWellId = wellData.Id;
    }
    
    this.GetUserWell(wellData.Id);
    this.externalUserdashboardCardCount = this.externalUserdashboardCardCount + 1
    let index = this.externalWellList.findIndex((x) => x.Id == wellData.Id)
    if (index > -1) {
      this.externalWellList[index].isAddToDashboardBtnDisable = true
    }
    this._signalRService.pinWell([wellData.Id]);
    this._notification.success('', `'${wellData.WellName}'`  + '&nbsp;' + 'Well Added To Dashboard Successfully	', {
      nzClass: 'notification-class',
      nzPlacement: 'topRight',
      nzDuration: 2000,
    });

  }

  public removeWellFromDashboard(wellData) {
    this._signalRService.unPinWell(wellData.Id);
    let i = this.externalWellList.findIndex((x) => x.Id == wellData.Id)
    if (i > -1) {
      this.externalWellList[i].isAddToDashboardBtnDisable = false
      this.externalUserdashboardCardCount = this.externalUserdashboardCardCount - 1
    }
    this._notification.success('', `'${wellData.WellName}'`  + '&nbsp;' + 'Well Removed From Dashboard Successfully', {
      nzClass: 'notification-class',
      nzPlacement: 'topRight',
      nzDuration: 2000,
    });
  }

  private isCurrentWellRoute(wellId: string): boolean {
    const segments = this._router.url.split(/[?#]/, 1)[0].split('/').filter(Boolean);
    return (segments[0] === 'well-details' || segments[0] === 'ifs') &&
      segments[1]?.toLowerCase() === wellId?.toLowerCase();
  }

  public GetUserWell(wellId: string): any {
    this._communicationService.getThirdPartyWell(wellId).subscribe(
      (userWell: ResultObject) => {
        if(userWell._messages && userWell._messages.length > 0){
          let findWellIndex =  this.externalWellList.findIndex(x => x.Id == userWell.Data.Id)
          if(findWellIndex > -1){ 
            this.externalWellList[findWellIndex].isErrorMessageAvailable = true;
            this.externalWellList[findWellIndex].errorMessage = userWell._messages[0]
          }
        }
      
        else{
          if (userWell.Data) {
            const dashboardCardIndex = this.externalWellList.findIndex(e => e.Id === userWell.Data.Id);
            
            if (dashboardCardIndex > -1) {
              this.updateWellData(dashboardCardIndex, userWell.Data);
    
              if (userWell.Data.Id === this.selectedWellDataForExternalUser.Id) {
                this.updateSelectedWellData(userWell.Data);
                this.currentWellDataForWellDetails.emit(userWell.Data);
                
                // If this is an auto-navigate scenario, navigate now that data is ready
                if (this._pendingAutoNavigateWellId === userWell.Data.Id) {
                  this._router.navigate(['/well-details/' + userWell.Data.Id]);
                  this._pendingAutoNavigateWellId = null; // Clear the flag
                }
              }
              
              const errorMessage = 'There are currently no templates assigned to the well: ' + this.selectedWellDataForExternalUser.WellName;
              const errorMessageIndex = userWell._messages.findIndex(x => x === errorMessage);
              
              if (errorMessageIndex > -1) {
                this.setErrorMessage(userWell.Data, errorMessage);
              }
            }
            
            if (this.selectedWellDataForExternalUser) {
              const errorMessage = 'There are currently no templates assigned to the well: ' + this.selectedWellDataForExternalUser.WellName;
              const errorMessageIndex = userWell._messages.findIndex(x => x === errorMessage);
              
              if (errorMessageIndex > -1) {
                this.setErrorMessage(this.selectedWellDataForExternalUser, errorMessage);
              }
            }
          }
        }
   
        if(userWell.Success && userWell._messages.length > 0){
          // The "no templates assigned to the well" message is already surfaced
          // inline via isErrorMessageAvailable/errorMessage on the well card, and
          // it refers to the regular Export/Import templates — not the IFS ones.
          // Showing it as a toast on top of the IFS page (where IFS templates ARE
          // assigned) is misleading, so skip it here.
          const templateMissingPrefix = 'There are currently no templates assigned to the well:';
          userWell._messages
            .filter(element => typeof element !== 'string' || !element.startsWith(templateMissingPrefix))
            .forEach(element => {
              this._notification.error('', element, {
                nzClass: 'notification-class',
                nzPlacement: 'topRight',
                nzDuration: 5000
              })
            });
        }
      },
      (err) => {
        this.errorHandeling(err);
      }
    );
  }
  
  private updateWellData(index: number, newData: any): void {
    this.externalWellList[index] = newData;
    this.externalWellList[index].isAddToDashboardBtnDisable = true;
  
    const correctedDefinitiveSurveys = newData.CorrectedDefinitiveSurveys;
  
    if (correctedDefinitiveSurveys.Rows.length > 0) {
      const dateTimeColumnPattern = /Time\s*(&|\s)*\s*Date/i;
      const dateTimeColumIndex = correctedDefinitiveSurveys?.Columns.findIndex(column => dateTimeColumnPattern.test(column));
  
      if (dateTimeColumIndex !== -1) {
        const lastCorrectedSurveysValue = correctedDefinitiveSurveys.Rows[correctedDefinitiveSurveys.Rows.length - 1].Values;
        const startDate = new Date(lastCorrectedSurveysValue[dateTimeColumIndex]?.Value);
        const endDate = new Date();
        const timeDiff = endDate.getTime() - startDate.getTime();
        const daysDiff = Math.floor(timeDiff / (1000 * 60 * 60 * 24));
        this.externalWellList[index].sinceLastSurvey = daysDiff;
  
        const depthColumIndex = correctedDefinitiveSurveys?.Columns.findIndex(column => column.includes('Depth'));
        if(correctedDefinitiveSurveys.Columns.includes('Depth (m)') || correctedDefinitiveSurveys.Columns.includes('Depth(m)')){
          this.externalWellList[index].depthUnit = '(m)'
        }
        else{
          this.externalWellList[index].depthUnit = '(ft)'
        }
        if (depthColumIndex !== -1) {
          const sortedCorrectedSurveys = correctedDefinitiveSurveys.Rows.slice();
          sortedCorrectedSurveys.sort((a, b) => {
            const aValue = new Date(a.Values[depthColumIndex]?.Value).getTime();
            const bValue = new Date(b.Values[depthColumIndex]?.Value).getTime();
            return aValue - bValue;
          });
  
          this.externalWellList[index].depth = sortedCorrectedSurveys[sortedCorrectedSurveys.length - 1].Values[depthColumIndex]?.Value;
        } else {
          console.log(`Column 'Depth(ft)' not found in CorrectedDefinitiveSurveys.`);
        }
  
        this.externalWellList[index].totalCorrectedSurveys = correctedDefinitiveSurveys.Rows.length;
      } else {
        console.log(`Column 'Time&Date [UTC ]' not found in CorrectedDefinitiveSurveys.`);
      }
    }
  
    const rawSurveys = newData.RawSurveys;
  
    if (rawSurveys.Rows.length > 0) {
      const depthColumIndex = rawSurveys.Columns.findIndex(column => column.includes('Depth'));
      if(rawSurveys.Columns.includes('Depth (m)') || rawSurveys.Columns.includes('Depth(m)')){
        this.externalWellList[index].depthUnit = '(m)'
      }
      else{
        this.externalWellList[index].depthUnit = '(ft)'
      }
  
      if (depthColumIndex !== -1) {
        const sortedRawSurveys = rawSurveys.Rows.slice();
        sortedRawSurveys.sort((a, b) => {
          const aValue = new Date(a.Values[depthColumIndex]?.Value).getTime();
          const bValue = new Date(b.Values[depthColumIndex]?.Value).getTime();
          return aValue - bValue;
        });
  
        this.externalWellList[index].rawSurveyDepth = sortedRawSurveys[sortedRawSurveys.length - 1].Values[depthColumIndex]?.Value;
      } else {
        console.log(`Column 'Depth(ft)' not found in RawSurveys.`);
      }
  
      this.externalWellList[index].totalSurveys = rawSurveys?.Rows?.length;
    }
  }
  
  
  private updateSelectedWellData(newData: any): void {
    this.selectedWellDataForExternalUser = newData;
  }
  
  private setErrorMessage(data: any, errorMessage: string): void {
    data.isErrorMessageAvailable = true;
    data.errorMessage = errorMessage;
  }
  
  // private errorHandeling(error: any): void {
  //   // Handle error here
  // }
  

  public uploadedModalDataCancel(): void {
    this.isUploadedModalDataVisible = false;
  }

  public submitUploadedModalData(wellId, uploadedData) {
    this.selectedIndex = 0;
    this.isUploadedModalDataVisible = false;
    uploadedData.ImportGridData.Rows = uploadedData.ImportGridData.Rows.filter(obj => obj.Values[0].Value);
    // loadingServiceShow(1, 'addwellbtn', true, 'Fetching surveys');
    loadingServiceShow(1, 'addwellbtn', true, 'Submitting Surveys');
    this._communicationService.submitSurveys(wellId, uploadedData).subscribe(data => {
      loadingServiceHide('addwellbtn');
      if (data.Success) {
        this.GetUserWell(wellId);
      }
      else {
        this._notification.error('', data._messages[0], {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });

      }
    }, (err) => {
      this.errorHandeling(err)
    })
  }

  public selectAllRows(rows: any[], value: boolean) {
    rows.forEach(row => {
      row.Values[0].Value = value;
    });
    
  }

  public onChangeCheckuploadedSurveyEnableStatus() {
    const { ImportGridData } = this.uploadedResultData;
    const allSelected = ImportGridData?.Rows.every(
      element => element.Values[0].Value
    );
    this.selectedAllUploadedSurveys = allSelected;
  }


  public checkFileExist(e) {
    if (e.target.value == '' && this.previouslySelFile != '') {
      e.target.setAttribute('title', this.previouslySelFile);
    }
    else {
      this.reset(e);
      var indexVal = (e.target.value).lastIndexOf('\\');
      this.previouslySelFile = (e.target.value).slice(indexVal - 1);
    }
  }
 
  public uploadSurvey(event, id) {
    if (event.target.value == '') {
      return false;
    }
    if (id === undefined) {
      id = this.selectedWellDataForExternalUser.Id
    }

    let validExts = new Array('.xlsx', '.xls', '.xlsm', '.XLSX', '.XLS', '.XLSM');
    let fileExt = event.target.value;
    fileExt = fileExt.substring(fileExt.lastIndexOf('.'));
    if (validExts.indexOf(fileExt) < 0) {
      this._notification.error('', 'Invalid file selected, valid files are of ' +
        validExts.toString() + ' types.', {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 2000,
      });
      event.target.value = '';
      return false;
    }
    else {
      var files = event.target.files;
      var dataBody = new FormData();
      for (var i = 0; i < files.length; i++) {
        dataBody.append(files[i].name, files[i]);
      }
      loadingServiceShow(1, 'addwellbtn', true, 'Uploading Surveys');
      this._communicationService.processSurveys(id, dataBody).subscribe((surveyData => {
        loadingServiceHide('addwellbtn');
        if (surveyData.error) {
          this._notification.error('', surveyData.error, {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 2000,
          });
          return;
        }
        else if (!surveyData.Success) {
          this._notification.error('', surveyData._messages, {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 2000,
          });
          return;
        }

        this.isUploadedModalDataVisible = true;
        this.uploadedResultData = surveyData.Data
        let allSelected = true;
        this.uploadedResultData.ImportGridData.Columns.unshift('#')
        this.uploadedResultData.ImportGridData.Rows.forEach(element => {
          if (element.Values[0].Value == 'No') {
            element.Values.unshift({ Value: false, ToolTip: '', State: 0 })
            this.selectedAllUploadedSurveys = !allSelected;
          }
          else {
            this.onChangeCheckuploadedSurveyEnableStatus()
            element.Values.unshift({ Value: true, ToolTip: '', State: 0 })
            //this.selectedAllUploadedSurveys = allSelected;
          }
        })

        // Find the index of the RowSelectionColumn, if present
        const selectionColumnIndex = this.uploadedResultData.ImportGridData.Columns.findIndex(column => column === 'RowSelectionColumn');
        if (selectionColumnIndex !== -1) {
          this.uploadedResultData.ImportGridData.Columns.splice(selectionColumnIndex, 1);
          this.uploadedResultData.ImportGridData.Rows.forEach(row => {
            row.Values.splice(selectionColumnIndex, 1);
          });
        }
        
        this.uploadSurveysHeaders = [];
        surveyData.Data.ImportGridData.Columns.forEach(element => {
          let width = 120; // Default width
          if (element === '#') {
            width = 80;
          }
          else if (element === 'New') {
            width = 80;
          }
          else if (element === 'Date&Time') {
            width = 200;
          }
          else if (element === 'Depth (ft)') {
            width = 120;
          }
          this.uploadSurveysHeaders.push({
            title: element,
            width: width,
            isTimeDateColumn : false,
            isDepth: false
          });
        });

        var indexVal = (event.target.value).lastIndexOf('\\');
        this.previouslySelFile = (event.target.value).slice(indexVal + 1);
        return true;
      }), error => {
        loadingServiceHide('addwellbtn');
        if (error.status < 200 || error.status >= 300) {
          this._notification.error('', "Server Error. Please Contact MaxSurvey Support. \n\n Message : " + error.message, {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 2000,
          });
        }
      });
    }
  }

  public reset(event) {
    event.target.value = ''
  }

  // 3MWD User //

  // Internal User
  errorHandeling(err) {
    loadingServiceHide('addwellbtn');
    if (err.error?._messages && err.error?._messages?.length > 0) {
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

