import { AfterViewInit, Component, ElementRef, Inject, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { CommonService } from 'src/app/services/common.service';
import { CommunicationService } from 'src/app/services/communication.service';
import { SignalRService } from 'src/app/services/signalr.service';
import { SidebarService } from './sidebar.service';
import { Payload } from 'src/app/models/payload';
import { IfsRecordInfo, IfsRealtimeStats, IfsStatus } from 'src/app/models/ifs.model';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { OktaAuthService } from 'src/app/services/oktaAuth.service';
import { OKTA_AUTH, OktaAuthStateService } from '@okta/okta-angular';
import OktaAuth from '@okta/okta-auth-js';
import { interval, Subject, Subscription, takeUntil } from 'rxjs';

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);


@Component({
  selector: 'app-sidebar',
  templateUrl: './sidebar.component.html',
  styleUrls: ['./sidebar.component.less']
})


export class SidebarComponent implements OnInit, AfterViewInit, OnDestroy {

  // @ViewChild('audioElement') audioElement: ElementRef;
  @ViewChild('audioElement', { static: true }) audioElement!: ElementRef<HTMLAudioElement>;

  private subscription: Subscription;
  
  isCollapsed = false;
  public applicationVersion: string;
  public serverConnectionLight: boolean = false;
  public selectedAudioForNotification: string = 'assets/audio/NotifyAgentUser.mp3';
  private previouslySelFile: string = '';
  private destroy$ = new Subject<boolean>();
  public selectedServerUrl : string;
  public serverListArr: Array<any> = [
    {
      "label": "AzureStage",
      "value": "AzureStage",

    },
    {
      "label": "AzureProduction",
      "value": "AzureProduction"
    }
  ];
  public selectedServerAddress: any



  public audioListArr = [
    {
      "label": "Notify User",
      "value": "assets/audio/MaxineNew.mp3"
    },
    {
      "label": "Sound",
      "value": "assets/audio/NotifyAgentUser.mp3"
    }
  ]


  public isSendSurveyEnable: boolean = false;
  public isRecieveSurveyEnable: boolean = false;
  public isNotificationEnable: boolean = false;
  public currentWellDetailsData: any;
  getAllBtnStatus: boolean = false;
  sendAllBtnStatus: boolean = false;
  applyBtnStatus: boolean = false; 
  private payload: Payload = new Payload();

  // IFS State
  public isIfsEnabled: boolean = false;
  public ifsRecords: IfsRecordInfo[] = [];
  public selectedIfsRecord: IfsRecordInfo | null = null;
  public ifsStatus: IfsStatus = 'idle';
  public ifsStatusMessage: string = 'Select a Record and Description for IFS Processing';
  public ifsLoading: boolean = false;
  public ifsRealtimeStats: IfsRealtimeStats = {
    totalRowsProcessed: 0,
    mwdCount: 0,
    finalCount: 0,
    lastProcessedTime: null,
    lastDepth: null,
    pendingMessage: null
  };
  // Dynamic Record/Description selection
  public recordNames: string[] = [];
  public selectedRecordName: string | null = null;
  public descriptions: string[] = [];
  public selectedDescription: string | null = null;
  public descriptionInput: string = '';
  public descriptionValid: boolean | null = null;
  public recordNamesLoading: boolean = false;
  public descriptionsLoading: boolean = false;
  // Record Name selected before a run/well change, so it can be auto-reselected once
  // the new run's records arrive (via the empty-list poll below).
  private pendingIfsRecordName: string | null = null;

  // Variable mapping
  public variableNames: string[] = [];
  public variableNamesLoading: boolean = false;
  public selectedDepthVar: string | null = null;
  public selectedIncVar: string | null = null;
  public selectedAzVar: string | null = null;

  // SAG Correction Monitoring
  public isSagMonitoringEnabled: boolean = false;
  public sagDescriptions: string[] = [];
  public selectedSagDescription: string | null = null;
  public sagDescriptionsLoading: boolean = false;

  // IFS validation: Apply is only allowed when IFS fields are filled (if IFS is enabled)
  get isApplyAllowed(): boolean {
    if (this.isIfsEnabled) {
      // Record/Description/Variable mapping only required when Send is enabled
      if (this.currentWellDetailsData?.isEnableSend) {
        if (!this.selectedRecordName || this.descriptionValid !== true || !this.selectedDepthVar || !this.selectedIncVar) {
          return false;
        }
      }
    }
    // SAG validation: if Sag Monitoring is enabled, a description must be selected
    if (this.isSagMonitoringEnabled) {
      if (!this.selectedSagDescription) {
        return false;
      }
    }
    return true;
  }

  constructor(public _commonService: CommonService,
    public _communicationService: CommunicationService,
    public signalRService: SignalRService,
    public sidebarservice: SidebarService,
    public _signalRService: SignalRService,
    private _notification: NzNotificationService,
    private oktaAuth:OktaAuthService
  ) {
    this.getMXSServerDetails()

    if (localStorage.getItem('serverName')) {
      this.selectedServerAddress = localStorage.getItem('serverName')
    }
    else {
      /*this.selectedServerAddress = 'MxSLocal'*/
      this.selectedServerAddress = 'AzureProduction'
      localStorage.setItem('serverName', this.selectedServerAddress)
    }

    this.signalRService.currentWellInfoEvnt.subscribe((data: any) => {
      console.log('data', data)
      const prevWell = this.currentWellDetailsData?.activeWellRun?.activeWell;
      const prevRun = this.currentWellDetailsData?.activeWellRun?.activeRun;
      this.currentWellDetailsData = data;
      this.payload.enableSend = this.currentWellDetailsData.isEnableSend;
      this.payload.enableReceive = this.currentWellDetailsData.isEnableRecive;
      this.sendAllBtnStatus = this.currentWellDetailsData.isEnableSend;
      this.getAllBtnStatus = this.currentWellDetailsData.isEnableRecive;
      if (this.currentWellDetailsData.isEnableSend) {
        this.applyBtnStatus = true
      }

      if (this.currentWellDetailsData.isEnableRecive) {
        this.applyBtnStatus = true
      }

      // Restore IFS state from server after UI refresh
      if (data.isEnableIfs && !this.isIfsEnabled) {
        this.isIfsEnabled = true;
        this.payload.enableIfs = true;
        if (data.ifsRecordName) {
          this.selectedRecordName = data.ifsRecordName;
          this.payload.ifsRecordName = data.ifsRecordName;
          // Load record names so the dropdown is populated
          this.loadIfsRecords();
        }
        if (data.ifsDescription) {
          this.descriptionInput = data.ifsDescription;
          this.descriptionValid = true;
          this.selectedDescription = data.ifsDescription;
          this.selectedIfsRecord = { recordName: data.ifsRecordName, description: data.ifsDescription };
          this.payload.ifsDescription = data.ifsDescription;
          this.ifsStatus = 'monitoring';
          this.ifsStatusMessage = 'IFS active — monitoring for new data';
          // Restore variable mappings
          if (data.ifsDepthVariable) this.selectedDepthVar = data.ifsDepthVariable;
          if (data.ifsInclinationVariable) this.selectedIncVar = data.ifsInclinationVariable;
          if (data.ifsAzimuthVariable) this.selectedAzVar = data.ifsAzimuthVariable;
          this.loadVariableNames();
        }
      }
      // IFS already active — reload records on any well broadcast (well change or data update)
      else if (this.isIfsEnabled && data.activeWellRun) {
        const wellChanged = prevWell && (prevWell !== data.activeWellRun.activeWell || prevRun !== data.activeWellRun.activeRun);
        if (wellChanged) {
          // Remember the previously selected Record Name so we can try to auto-reselect it
          // (or the sole match) once the new well's records load. Description is always
          // re-picked manually since a record can expose several valid descriptions.
          const priorRecordName = this.selectedRecordName;
          this.pendingIfsRecordName = priorRecordName;
          this.selectedRecordName = null;
          this.selectedDescription = null;
          this.descriptionInput = '';
          this.descriptionValid = null;
          this.descriptions = [];
          this.selectedIfsRecord = null;
          this.variableNames = [];
          this.selectedDepthVar = null;
          this.selectedIncVar = null;
          this.selectedAzVar = null;
          this.recordNames = [];
          this.applyBtnStatus = false;
          if (this.currentWellDetailsData.isEnableSend) {
            // Refresh the Record Name list from the new well/run automatically —
            // no need to uncheck/recheck the IFS checkbox to see the current InSite records.
            this.loadIfsRecords(() => this.autoAdvanceIfsSelection(priorRecordName));
          } else {
            this.ifsStatus = 'idle';
            this.ifsStatusMessage = 'Well changed — select a Record and Description, then click Apply';
          }
        } else if (this.currentWellDetailsData.isEnableSend && this.recordNames.length === 0) {
          this.ifsStatus = 'loading';
          this.ifsStatusMessage = 'Waiting for server to reinitialize...';
        }
      }

      // Restore SAG Monitoring state from server after UI refresh
      if (data.isEnableSagMonitoring && !this.isSagMonitoringEnabled) {
        this.isSagMonitoringEnabled = true;
        this.payload.enableSagMonitoring = true;
        if (data.sagDescription) {
          this.selectedSagDescription = data.sagDescription;
          this.payload.sagDescription = data.sagDescription;
          // Pre-populate dropdown so the selection is visible without reopening
          if (!this.sagDescriptions.includes(data.sagDescription)) {
            this.sagDescriptions = [data.sagDescription];
          }
          this.loadSagDescriptions();
        }
      }

    });

    this._commonService.sideBarCollapsedEvnt.subscribe((data: boolean) => {
      this.isCollapsed = data;
    });

    this.signalRService.ifsProcessingCompleteEvnt.subscribe((data: any) => {
      if (!this.isIfsEnabled) return;
      // Only update if the completed record matches the currently selected one (skip check if no record selected)
      if (this.selectedIfsRecord && data.description && data.description !== this.selectedIfsRecord.description) return;
      if (data.success) {
        this.ifsRealtimeStats.mwdCount = data.mwdCount || 0;
        this.ifsRealtimeStats.finalCount = data.finalCount || 0;
        this.ifsRealtimeStats.totalRowsProcessed++;
        this.ifsRealtimeStats.lastProcessedTime = new Date();
        this.ifsRealtimeStats.lastDepth = data.lastDepth || null;
        this.ifsRealtimeStats.pendingMessage = null;
        this.ifsStatus = 'monitoring';
        this.ifsStatusMessage = `IFS data read: ${data.mwdCount} MWD stations, ${data.finalCount} CI readings`;
      } else if (data.message && (data.message.includes('waiting') || data.message.includes('Insufficient'))) {
        // Row was stored but not enough data yet
        this.ifsRealtimeStats.pendingMessage = data.message;
        this.ifsStatus = 'monitoring';
        this.ifsStatusMessage = `Monitoring — ${data.message}`;
      } else {
        this.ifsStatus = 'error';
        this.ifsStatusMessage = data.message || 'Processing failed';
      }
    });

    // Listen for IFS-related log messages to update status panel in real time
    this._signalRService.logMessagesSubject$.subscribe((message: any) => {
      if (!message?.message) return;
      const msg: string = message.message;
      // Reload IFS records after server reinitializes (well change or reconnect)
      if (msg.includes('Send service enabled') && this.isIfsEnabled && this.recordNames.length === 0 && this.currentWellDetailsData?.isEnableSend) {
        this.loadIfsRecords();
        return;
      }
      if (!this.isIfsEnabled) return;
      if (msg.includes('IFS data read:')) {
        // Parse "IFS data read: X MWD stations, Y CI readings"
        const match = msg.match(/IFS data read:\s*(\d+)\s*MWD stations?,\s*(\d+)\s*CI readings?/);
        if (match) {
          this.ifsRealtimeStats.mwdCount = parseInt(match[1], 10);
          this.ifsRealtimeStats.finalCount = parseInt(match[2], 10);
          this.ifsStatus = 'monitoring';
          this.ifsStatusMessage = msg;
        }
      } else if (msg.includes('IFS data processed successfully')) {
        this.ifsRealtimeStats.lastProcessedTime = new Date();
        this.ifsRealtimeStats.totalRowsProcessed++;
        this.ifsStatus = 'monitoring';
        this.ifsStatusMessage = `IFS data read: ${this.ifsRealtimeStats.mwdCount} MWD stations, ${this.ifsRealtimeStats.finalCount} CI readings`;
      } else if (msg.includes('IFS realtime row processed')) {
        this.ifsRealtimeStats.lastProcessedTime = new Date();
        this.ifsStatus = 'monitoring';
      } else if (msg.includes('IFS realtime') && msg.includes('new row(s) detected')) {
        this.ifsStatus = 'monitoring';
        this.ifsStatusMessage = msg;
      }
    });


  }

  ngOnInit(): void {
    this.getVersion();
    this.getServerUrl()
    this.checkAutoEnableOption()
    this.getSelectedAudioFile()
    this.applyBtnStatus = true;
    this.subscription = interval(1 * 60 * 1000).subscribe(() => {
      this.checkWebAppVersion();
    });

    // Auto-populate the IFS Record Name dropdown when a record first appears in InSite
    // for the active well/run (e.g. RTBoss writes the first IFS row on a brand-new run).
    // InSite exposes no push signal for a newly-created record, so poll while Send + IFS
    // are on and the dropdown is still empty — no need to uncheck/recheck the IFS checkbox.
    interval(15000)
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => this.refreshIfsRecordsIfEmpty());

  }

  ngAfterViewInit() {
    this.getWellDetatails()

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


  public getMXSServerDetails() {
    let serverName = localStorage.getItem('serverName')
    this._communicationService.GetServerDetails(serverName).subscribe((data: any) => {
      let serverData = data.data;
      if (serverData && serverData.version && serverData.signalInfo && serverData.signalInfo.isConnected) {
        this.subscribeToConnectionStatus();
        if (localStorage.getItem('isServerConnected') == 'true') {
          this.serverConnectionLight = true;
        }
        if (localStorage.getItem('isServerConnected') == 'false') {
          this.serverConnectionLight = false;
        }
        this.getLogsFromSignalR()
      }
    })
  }

  getVersion() {
    this._communicationService.getVersion().subscribe((data: any) => {
      this.applicationVersion = data.data;
    })
  }

  // getServersList() {
  //   this._communicationService.getAvailableServers().subscribe((data: any) => {
  //     this.serverListArr = data;
  //     this.selectedServerAddress = data[0]
  //   })
  // }

  getAllNotification() {
    let payload: Payload = new Payload()
    payload.enableSend = this.currentWellDetailsData.isEnableSend;
    payload.enableReceive = this.currentWellDetailsData.isEnableRecive;
    payload.audioFilePath = '';

    // if(this.isSendSurveyEnable){
    //   this.sendAllBtnStatus = false;
    // }

    // if(this.isRecieveSurveyEnable){
    //       this.getAllBtnStatus = false;
    //     }

    this._communicationService.getAll(payload).subscribe((data: any) => {

    });
  }
 
  checkSendStatus() {
    // Stop IFS monitoring and disable if both Send and Receive are unchecked
    if (!this.currentWellDetailsData.isEnableSend && !this.currentWellDetailsData.isEnableRecive && this.isIfsEnabled) {
      this.isIfsEnabled = false;
      this.stopIfsMonitoring();
      this.ifsRecords = [];
      this.recordNames = [];
      this.descriptions = [];
      this.selectedRecordName = null;
      this.selectedDescription = null;
      this.descriptionInput = '';
      this.descriptionValid = null;
      this.selectedIfsRecord = null;
      this.variableNames = [];
      this.selectedDepthVar = null;
      this.selectedIncVar = null;
      this.selectedAzVar = null;
      this.ifsStatus = 'idle';
      this.ifsStatusMessage = 'Select a Record and a Description IFS Processing';
    }

    // Disable SAG monitoring when Send is unchecked
    if (!this.currentWellDetailsData.isEnableSend && this.isSagMonitoringEnabled) {
      this.isSagMonitoringEnabled = false;
      this.selectedSagDescription = null;
      this.sagDescriptions = [];
    }

    // Handle IFS transitions when Send/Receive change while IFS is enabled
    if (this.isIfsEnabled) {
      if (this.currentWellDetailsData.isEnableSend && this.recordNames.length === 0) {
        // Send was just checked while IFS was in receive-only mode — load records
        this.loadIfsRecords();
      } else if (!this.currentWellDetailsData.isEnableSend && this.currentWellDetailsData.isEnableRecive) {
        // Send unchecked but Receive still active — clear record data, keep IFS enabled
        this.stopIfsMonitoring();
        this.ifsRecords = [];
        this.recordNames = [];
        this.descriptions = [];
        this.selectedRecordName = null;
        this.selectedDescription = null;
        this.descriptionInput = '';
        this.descriptionValid = null;
        this.selectedIfsRecord = null;
        this.variableNames = [];
        this.selectedDepthVar = null;
        this.selectedIncVar = null;
        this.selectedAzVar = null;
        this.ifsStatus = 'idle';
        this.ifsStatusMessage = 'IFS Receive enabled — click Apply to start polling results';
      }
    }

    if (this.currentWellDetailsData.isEnableSend || this.currentWellDetailsData.isEnableRecive) {
      this.applyBtnStatus = false
      if(this.payload.enableSend == this.currentWellDetailsData.isEnableSend && this.payload.enableReceive == this.currentWellDetailsData.isEnableRecive){
        this.applyBtnStatus = true
      }
      
    }
    else {
      this.applyBtnStatus = false
      if(this.payload.enableSend == this.currentWellDetailsData.isEnableSend && this.payload.enableReceive == this.currentWellDetailsData.isEnableRecive){
        this.applyBtnStatus = true
      }
    }
  }
  sendAllNotification() {
    let payload: Payload = new Payload()
    payload.enableSend = this.currentWellDetailsData.isEnableSend;
    payload.enableReceive = this.currentWellDetailsData.isEnableRecive;
    payload.audioFilePath = '';

    this._communicationService.sendAll(payload).subscribe((data: any) => {
      // Start IFS realtime monitoring when Send All is triggered and IFS is enabled
      if (this.isIfsEnabled) {
        this.startIfsMonitoring();
      }
    });
  }





  applyNotification(checkStatus: boolean) {
    // this.applyBtnStatus = checkStatus;
    //let payload: Payload = new Payload();
    this.payload.enableSend = this.currentWellDetailsData.isEnableSend;
    this.payload.enableReceive = this.currentWellDetailsData.isEnableRecive;
    this.payload.enableIfs = this.isIfsEnabled;
    this.payload.ifsRecordName = this.selectedIfsRecord?.recordName || '';
    this.payload.ifsDescription = this.selectedIfsRecord?.description || '';
    this.payload.ifsDepthVariable = this.selectedDepthVar || '';
    this.payload.ifsInclinationVariable = this.selectedIncVar || '';
    this.payload.ifsAzimuthVariable = this.selectedAzVar || '';
    this.payload.enableSagMonitoring = this.isSagMonitoringEnabled;
    this.payload.sagDescription = this.selectedSagDescription?.trim() || '';
    this.payload.audioFilePath = '';


    // if (this.isSendSurveyEnable) {
    //   this.sendAllBtnStatus = false;
    // }

    // if (this.isRecieveSurveyEnable) {
    //   this.getAllBtnStatus = false;
    // }

    this._communicationService.apply(this.payload).subscribe((data: any) => {
      this.sendAllBtnStatus = data.enableSend;
      this.getAllBtnStatus = data.enableReceive;
      this.applyBtnStatus = true;

      // Start IFS realtime monitoring when Send is enabled
      if (data.enableSend && this.isIfsEnabled) {
        this.startIfsMonitoring();
      }
    });
  }







  // if(this.isSendSurveyEnable || this.isRecieveSurveyEnable){
  //   this.applyBtnStatus = false
  // }


  playAudio() {
    if (this.selectedAudioForNotification) {
      const audio = this.audioElement.nativeElement as HTMLAudioElement;
      
      audio.src = this.selectedAudioForNotification;
      audio.load();
      
      // Ensure the audio is stopped before playing again
      if (!audio.paused) {
        audio.pause();
        audio.currentTime = 0; // Reset playback position
      }
  
      audio.play()
        .then(() => {
          // console.log('Audio played successfully');
        })
        .catch((error) => {
          // console.error('Error playing audio:', error);
          console.log('Playback failed. Please interact with the page to enable audio playback.');
        });
    } else {
      // console.error('No audio file selected.');
    }
  }
  

  // upload file //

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


  uploadSurvey(event) {
    if (event.target.files.length === 0) {
      return false;
    }

    const validExts = ['.mp3', '.wav'];
    const uploadedFile = event.target.files[0];
    const fileName = uploadedFile.name;
    const fileExt = fileName.substring(fileName.lastIndexOf('.')).toLowerCase();

    // Check if the file with the same name already exists in audioListArr
    if (this.audioListArr.some(audio => audio.label === fileName)) {
      this._notification.error('', 'File with the same name already exists.', {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 2000,
      });
      return false;
    }

    if (validExts.indexOf(fileExt) < 0) {
      this._notification.error('', 'Invalid file selected, valid files are of ' +
        validExts.toString() + ' types.', {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 2000,
      });
      return false;
    } else {
      // Assuming you have a temporary URL for the uploaded file
      const tempPath = URL.createObjectURL(uploadedFile);

      // Set the selectedAudioForNotification to the tempPath
      this.selectedAudioForNotification = tempPath;

      // Add the uploaded file information to the audioListArr
      this.audioListArr.push({
        "label": fileName, // You can change this label as needed
        "value": tempPath
      });

      // Optionally, clear the input to allow for more uploads
      // event.target.value = '';

      // You can perform additional actions here, such as saving the file on a server.

      return true;
    }
  }

  switchServer() {
    localStorage.setItem('serverName', this.selectedServerAddress)
    this.getServerUrl()
    this.oktaAuth.logout();
  }

  getLogsFromSignalR() {
    this._signalRService.logMessagesSubject$.subscribe((data: any) => {
      if (data) {
        if (this.selectedAudioForNotification && this.isNotificationEnable) {
          this._signalRService.AudioStatusSubject$.subscribe(data=>{
            if(data){
              this.playAudio()
            }
          })
        }
      }
    });
  }


  public reset(event) {
    event.target.value = ''
  }


  resetToDefault() {
    this.audioListArr = [
      {
        "label": "Notify User",
        "value": "assets/audio/NotifyAgentUser.mp3"
      },
      {
        "label": "Sound",
        "value": "assets/audio/MaxineNew.mp3"
      }
    ];
    this.selectedAudioForNotification = this.audioListArr[0].value
  }

  getWellDetatails() {
    loadingServiceShow(1, 'addwellbtn', true, 'Fetching Data');
    this._communicationService.getDefaultConfiguration().subscribe((data: any) => {
      loadingServiceHide('addwellbtn');
      this._signalRService.currentWellInfoEvnt.emit(data)

    }, (err) => {
      loadingServiceHide('addwellbtn');
    })
  }


  getServerUrl(){
    if(this.selectedServerAddress  == 'AzureStage'){
      this.selectedServerUrl = 'https://stg.maxsurvey-api.ienergy.halliburton.com/api/v3/'
    }
    else if(this.selectedServerAddress  == 'AzureProduction'){
        this.selectedServerUrl = 'https://maxsurvey-api.ienergy.halliburton.com/api/v3/'
    }
    else{
      this.selectedServerUrl = 'http://localhost:52335/api/v1/'
    }
  }

  playAudioStatus(event:any){
    localStorage.setItem('isNotificationEnable', JSON.stringify(event));
    this._communicationService.playAudio(event).subscribe();
  }

  checkAutoEnableOption(){
    const storedValue = localStorage.getItem('isNotificationEnable');
    if (storedValue !== null) {
      this.isNotificationEnable = JSON.parse(storedValue);
    } else {
      // If not found in local storage, set a default value and save it
      this.isNotificationEnable = false;
      localStorage.setItem('isNotificationEnable', JSON.stringify(this.isNotificationEnable));
    }
  }

  getSelectedAudioFile(){
    const storedAudioPath = localStorage.getItem('selectedAudioForNotification');
    if (storedAudioPath !== null) {
      this.selectedAudioForNotification = storedAudioPath;
    } else {
      localStorage.setItem('selectedAudioForNotification', this.selectedAudioForNotification);
    }
  }

  updateAudioPath(newPath: string): void {
    this.selectedAudioForNotification = newPath;
    localStorage.setItem('selectedAudioForNotification', newPath);
  }

  checkWebAppVersion(){
    this._communicationService.checkWebAppVersion().subscribe((data:any)=>{{
      this.signalRService.isServerConnectedSubject.next(data.success)
    }
    },(err)=>{
      console.log(err)
    })
  }

  // IFS Methods
  onIfsToggle(): void {
    this.applyBtnStatus = false;
    if (this.isIfsEnabled) {
      if (this.currentWellDetailsData?.isEnableSend) {
      this.loadIfsRecords();
    } else {
        // Receive-only: no record selection needed
        this.ifsStatus = 'idle';
        this.ifsStatusMessage = 'IFS Receive enabled';
      }
    } else {
      this.stopIfsMonitoring();
      this.ifsRecords = [];
      this.recordNames = [];
      this.descriptions = [];
      this.selectedRecordName = null;
      this.selectedDescription = null;
      this.descriptionInput = '';
      this.descriptionValid = null;
      this.selectedIfsRecord = null;
      this.variableNames = [];
      this.selectedDepthVar = null;
      this.selectedIncVar = null;
      this.selectedAzVar = null;
      this.ifsStatus = 'idle';
      this.ifsStatusMessage = 'Ready — Select a record and click Apply';
    }
  }

  startIfsMonitoring(): void {
    this.ifsStatus = 'monitoring';
    this.ifsStatusMessage = 'Monitoring — Waiting for IFS data...';
    this.ifsRealtimeStats.mwdCount = 0;
    this.ifsRealtimeStats.finalCount = 0;
    this.ifsRealtimeStats.lastDepth = null;
    this.ifsRealtimeStats.pendingMessage = null;
  }

  stopIfsMonitoring(): void {
    if (this.ifsStatus === 'monitoring') {
      this.ifsStatus = 'idle';
      this.ifsStatusMessage = 'Monitoring stopped';
    }
    this.ifsRealtimeStats = {
      totalRowsProcessed: 0,
      mwdCount: 0,
      finalCount: 0,
      lastProcessedTime: null,
      lastDepth: null,
      pendingMessage: null
    };
  }

  // Silently refresh the Record Name dropdown when it is still empty while Send + IFS are
  // enabled (e.g. a run was just created and RTBoss has now written the first IFS record).
  // Runs on a poll so the record appears automatically, without the user having to
  // uncheck/recheck the IFS checkbox. No status/spinner changes so it stays invisible until
  // records actually arrive.
  private refreshIfsRecordsIfEmpty(): void {
    if (!this.isIfsEnabled) return;
    if (!this.currentWellDetailsData?.isEnableSend) return;
    if (this.recordNames.length > 0) return;
    if (this.recordNamesLoading) return;

    const well = this.currentWellDetailsData?.activeWellRun?.activeWell?.trim();
    const run = this.currentWellDetailsData?.activeWellRun?.activeRun?.trim();
    if (!well || !run) return;

    this._communicationService.getRecordNames(well, run).subscribe(
      (response: any) => {
        if (response?.success && response.data?.length && this.recordNames.length === 0) {
          this.recordNames = response.data;
          this.ifsStatus = 'idle';
          this.ifsStatusMessage = 'Select a Record and Description, then click Apply';
          this.autoAdvanceIfsSelection(this.pendingIfsRecordName ?? this.selectedRecordName);
        }
      },
      () => { /* silent — keep polling until records appear */ }
    );
  }

  loadIfsRecords(onLoaded?: () => void): void {
    if (!this.currentWellDetailsData?.activeWellRun?.activeWell || 
        !this.currentWellDetailsData?.activeWellRun?.activeRun) {
      this._notification.warning('', 'No active well/run available', {
        nzPlacement: 'topRight',
        nzDuration: 3000,
      });
      return;
    }

    const well = this.currentWellDetailsData.activeWellRun.activeWell?.trim();
    const run = this.currentWellDetailsData.activeWellRun.activeRun?.trim();

    this.recordNamesLoading = true;
    this.ifsLoading = true;
    this.ifsStatus = 'loading';
    this.ifsStatusMessage = 'Loading record names...';

    this._communicationService.getRecordNames(well, run).subscribe(
      (response: any) => {
        this.recordNamesLoading = false;
        this.ifsLoading = false;
        if (response.success && response.data) {
          this.recordNames = response.data;
          this.ifsStatus = 'idle';
          this.ifsStatusMessage = this.recordNames.length > 0 
            ? 'Select a Record and Description, then click Apply' 
            : 'No records found for this well/run';
          if (onLoaded) onLoaded();
        } else {
          this.recordNames = [];
          this.ifsStatus = 'error';
          this.ifsStatusMessage = response.message || 'Failed to load record names';
        }
      },
      (err) => {
        this.recordNamesLoading = false;
        this.ifsLoading = false;
        this.recordNames = [];
        this.ifsStatus = 'error';
        this.ifsStatusMessage = 'Failed to load record names';
        this._notification.error('', 'Failed to load record names', {
          nzPlacement: 'topRight',
          nzDuration: 3000,
        });
      }
    );
  }

  // After a well change, re-select the previously used Record Name automatically (or the
  // sole option, if InSite now only exposes one) instead of requiring the user to reselect
  // it manually. Description is NOT auto-picked — a record can have several valid
  // descriptions (see multi-description records like "RG GP RT"), so that stays manual.
  autoAdvanceIfsSelection(priorRecordName: string | null): void {
    if (!this.recordNames || this.recordNames.length === 0) return;

    const recordToSelect = (priorRecordName && this.recordNames.some(r => r.toLowerCase() === priorRecordName.toLowerCase()))
      ? this.recordNames.find(r => r.toLowerCase() === priorRecordName.toLowerCase())!
      : (this.recordNames.length === 1 ? this.recordNames[0] : null);

    if (!recordToSelect) return;

    this.onRecordNameChange(recordToSelect);
  }

  onRecordNameChange(recordName: string): void {
    this.selectedRecordName = recordName;
    this.selectedDescription = null;
    this.descriptionInput = '';
    this.descriptionValid = null;
    this.descriptions = [];
    this.selectedIfsRecord = null;
    this.variableNames = [];
    this.selectedDepthVar = null;
    this.selectedIncVar = null;
    this.selectedAzVar = null;
    this.applyBtnStatus = false;

    if (!recordName) return;

    const well = this.currentWellDetailsData.activeWellRun.activeWell?.trim();
    const run = this.currentWellDetailsData.activeWellRun.activeRun?.trim();

    this.descriptionsLoading = true;
    this._communicationService.getDescriptions(well, run, recordName).subscribe(
      (response: any) => {
        this.descriptionsLoading = false;
        if (response.success && response.data) {
          this.descriptions = response.data;
        } else {
          this.descriptions = [];
        }
      },
      (err) => {
        this.descriptionsLoading = false;
        this.descriptions = [];
      }
    );
  }

  onDescriptionInput(value: string): void {
    this.descriptionInput = value;
    if (!value || !value.trim()) {
      this.descriptionValid = null;
      this.selectedDescription = null;
      this.selectedIfsRecord = null;
      this.variableNames = [];
      this.selectedDepthVar = null;
      this.selectedIncVar = null;
      this.selectedAzVar = null;
      return;
    }

    const trimmed = value.trim();
    const exists = this.descriptions.some(d => d.toLowerCase() === trimmed.toLowerCase());
    this.descriptionValid = exists;

    if (exists) {
      this.selectedDescription = this.descriptions.find(d => d.toLowerCase() === trimmed.toLowerCase()) || trimmed;
      this.selectedIfsRecord = { recordName: this.selectedRecordName!, description: this.selectedDescription };
      this.applyBtnStatus = false;
      this.loadVariableNames();
    } else {
      this.selectedDescription = null;
      this.selectedIfsRecord = null;
      this.variableNames = [];
      this.selectedDepthVar = null;
      this.selectedIncVar = null;
      this.selectedAzVar = null;
    }
  }

  loadVariableNames(): void {
    if (!this.selectedRecordName || !this.selectedDescription) return;

    const well = this.currentWellDetailsData.activeWellRun.activeWell?.trim();
    const run = this.currentWellDetailsData.activeWellRun.activeRun?.trim();

    this.variableNamesLoading = true;
    this._communicationService.getVariableNames(well, run, this.selectedRecordName, this.selectedDescription).subscribe(
      (response: any) => {
        this.variableNamesLoading = false;
        if (response.success && response.data) {
          this.variableNames = response.data;
          this.autoDetectVariables();
        } else {
          this.variableNames = [];
        }
      },
      (err) => {
        this.variableNamesLoading = false;
        this.variableNames = [];
      }
    );
  }

  autoDetectVariables(): void {
    // Auto-detect Depth: exact match first, then partial
    this.selectedDepthVar = this.variableNames.find(v => v.toLowerCase() === 'depth') ||
                            this.variableNames.find(v => v.toLowerCase().includes('depth')) || null;

    // Auto-detect Inclination: exact match first, then partial
    this.selectedIncVar = this.variableNames.find(v => v.toLowerCase() === 'inclination') ||
                          this.variableNames.find(v => v.toLowerCase().includes('inclination')) ||
                          this.variableNames.find(v => v.toLowerCase().includes('inc')) || null;

    // Auto-detect Azimuth: exact match first, then partial (leave null if not found — it's optional)
    this.selectedAzVar = this.variableNames.find(v => v.toLowerCase() === 'azimuth') ||
                         this.variableNames.find(v => v.toLowerCase().includes('azimuth')) ||
                         this.variableNames.find(v => v.toLowerCase().includes('azi')) || null;
  }

  // ---- Variable-mapping dropdown filters (InSite drilling domain) ----
  // A survey record exposes many channels; each dropdown should only offer the
  // channels relevant to it so the operator maps the right variable.

  // iCruise AZM warning: azimuth from iCruise tools is less reliable.
  private static readonly ICRUISE_AZM_RECORDS = ['rg cont rt', 'rg gp rt', 'rg azi rt'];
  get isICruiseAzmWarning(): boolean {
    if (!this.selectedRecordName || !this.selectedAzVar) return false;
    return SidebarComponent.ICRUISE_AZM_RECORDS.includes(this.selectedRecordName.toLowerCase().trim());
  }

  // ABI record warning: ABI Inclination RT is only valid for 4.75" ABI tools.
  get isAbiRecord(): boolean {
    return (this.selectedRecordName || '').toLowerCase().trim() === 'abi inclination';
  }

  // Depth channels: Depth / Measured Depth / TVD / Vertical Section.
  get depthVariables(): string[] {
    return this.filterVariablesByKeywords(['depth', 'tvd', 'vertical section', 'vert sec', 'vsec']);
  }

  // Inclination channels: Inclination / Inc / Continuous / Corrected / Gravity Inc.
  get inclinationVariables(): string[] {
    return this.filterVariablesByKeywords(['inclination', 'inc']);
  }

  // Azimuth channels: Azimuth / Azi / Azm (Magnetic / Gyro / Grid / True / Corrected).
  get azimuthVariables(): string[] {
    return this.filterVariablesByKeywords(['azimuth', 'azi', 'azm']);
  }

  private filterVariablesByKeywords(keywords: string[]): string[] {
    return (this.variableNames || []).filter(v => {
      const name = (v || '').toLowerCase();
      return keywords.some(k => name.includes(k));
    });
  }

  processIfs(): void {
    if (!this.selectedIfsRecord) {
      this._notification.warning('', 'Please select an IFS record first', {
        nzPlacement: 'topRight',
        nzDuration: 3000,
      });
      return;
    }

    const well = this.currentWellDetailsData.activeWellRun.activeWell?.trim();
    const run = this.currentWellDetailsData.activeWellRun.activeRun?.trim();
    const recordName = this.selectedIfsRecord.recordName;
    const description = this.selectedIfsRecord.description;

    this.ifsStatus = 'processing';
    this.ifsStatusMessage = 'Processing IFS data...';

    this._communicationService.submitIfs(well, run, recordName, description).subscribe(
      (response: any) => {
        if (response.success) {
          const results = response.data?.results;
          const finalCount = results?.finalSurvey?.length || 0;
          const mwdCount = results?.mwdReferenceSurvey?.length || 0;
          // Transition to monitoring first (clears prior stats), then apply this run's real counts.
          this.startIfsMonitoring();
          this.ifsRealtimeStats.mwdCount = mwdCount;
          this.ifsRealtimeStats.finalCount = finalCount;
          this.ifsRealtimeStats.lastProcessedTime = new Date();
          this.ifsRealtimeStats.totalRowsProcessed++;
          this.ifsStatusMessage = `Monitoring — ${mwdCount} MWD + ${finalCount} final rows`;
          this._notification.success('IFS', 'IFS data processed — now monitoring for new data', {
            nzPlacement: 'topRight',
            nzDuration: 4000,
          });
        } else {
          this.ifsStatus = 'error';
          this.ifsStatusMessage = response.message || 'Processing failed';
          this._notification.error('IFS', response.message || 'Processing failed', {
            nzPlacement: 'topRight',
            nzDuration: 4000,
          });
        }
      },
      (err) => {
        this.ifsStatus = 'error';
        this.ifsStatusMessage = 'Processing failed — server error';
        this._notification.error('IFS', 'Failed to process IFS data', {
          nzPlacement: 'topRight',
          nzDuration: 4000,
        });
      }
    );
  }


  // SAG Monitoring Methods
  onSagToggle(): void {
    if (this.isSagMonitoringEnabled) {
      this.loadSagDescriptions();
    } else {
      this.selectedSagDescription = null;
      this.sagDescriptions = [];
    }
    this.applyBtnStatus = false;
  }

  loadSagDescriptions(): void {
    if (!this.currentWellDetailsData?.activeWellRun?.activeWell ||
        !this.currentWellDetailsData?.activeWellRun?.activeRun) {
      return;
    }

    const well = this.currentWellDetailsData.activeWellRun.activeWell?.trim();
    const run = this.currentWellDetailsData.activeWellRun.activeRun?.trim();

    this.sagDescriptionsLoading = true;
    this._communicationService.getSagDescriptions(well, run).subscribe(
      (response: any) => {
        this.sagDescriptionsLoading = false;
        if (response.success && response.data) {
          this.sagDescriptions = response.data;
          // Re-validate the previously selected description against fresh list
          if (this.selectedSagDescription &&
              !this.sagDescriptions.some(d => d.toLowerCase() === this.selectedSagDescription.toLowerCase())) {
            this.selectedSagDescription = null;
          }
        } else {
          this.sagDescriptions = [];
        }
        this.applyBtnStatus = false;
      },
      (err) => {
        this.sagDescriptionsLoading = false;
        this.sagDescriptions = [];
      }
    );
  }

  onSagDescriptionChange(value: string): void {
    this.selectedSagDescription = value || null;
    this.applyBtnStatus = false;
  }

  ngOnDestroy(): void {
    if (this.subscription) {
      this.subscription.unsubscribe();
    }
    this.destroy$.next(true);
    this.destroy$.complete();    
  }

}
