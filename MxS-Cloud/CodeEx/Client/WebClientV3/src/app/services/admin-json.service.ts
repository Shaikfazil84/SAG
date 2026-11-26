import { Injectable } from '@angular/core';
import { CommunicationService } from './communication.service';
import { MasterTemplate } from '../models/Admin/MasterTemplate';
import { Subject, catchError, of, takeUntil } from 'rxjs';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { ServerStatus } from '../models/Admin/home';
import { Hypercube } from '../models/Admin/Hypercube';
import { BgsWebsite } from '../models/Admin/BgsWebsite';
import { UntypedFormBuilder, UntypedFormGroup, Validators } from '@angular/forms';
import { Precondition } from '../models/Admin/Precondition';
import { GlobalRules } from '../models/Admin/GlobalRules';

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

interface wellCache {
  Name: string;
  Status: boolean;
  WellId: string;
  isEnabled: boolean;
  LockedBy: string;
  LastEditedBy: string;
  LastEditedTime: Date;
}

@Injectable({
  providedIn: 'root'
})

export class AdminJsonService {
  //Home Variable
  private unsubscribed$: Subject<void> = new Subject<void>();
  public serverStatus = new ServerStatus;
  public archiveServerStatus = new ServerStatus;
  public serverHealth: any = null;
  public archiveStatus: boolean = false;
  public coordSysStatus: boolean = false;
  public processorStatus: boolean = false;
  public dataProviderStatus: boolean = false;
  public observatoryServiceStatus: boolean = false;
  public reportingStatus: boolean = false;
  public localServerStatus: boolean = false;
  //Master Variable
  public masterHeaders: any = [];
  public masterTemplateData: MasterTemplate[] = [];
  public masterTemplateRawData: MasterTemplate[] = [];
  //HyperCube WebSite
  public hyperCubeHeaders: any = [];
  public hyperCubeData: Hypercube[] = [];
  public hyperCubeRawData: Hypercube[] = [];
  //toolcodes 
  public toolCodeHeaders: any = [];
  public toolCodesArr: Array<any> = Array<any>();
  public toolCodeRawData: any = [];
  //Well Management
  public managementHeaders: any = [];
  public wellStations: any[] = [];
  //BGS Website
  public bgsTableHeaders: any = [];
  public bgsWebsiteData: BgsWebsite[] = [];
  public bgsWebsiteRawData: BgsWebsite[] = [];
  public observatoryForm: UntypedFormGroup;
  //Observatory Updater
  public observatoryStations: any[] = [];

  //Global Rule
  public displayUnitNames: any;
  public globalRuleHeaders: any = [];
  public precondarr: Array<any> = Array<any>();
  public preconditionRules: Precondition[] = [];
  public preconditionRawRules: Precondition[] = [];
  public globalRulesData: GlobalRules[] = [];
  public globalRulesRawData: GlobalRules[] = [];
  public derivedFormats: any;
  public solutionFormats: any;
  public runFormats: any;
  public wellSelectorFormats: any;
  public CorrectedSurveyFormats: any;
  public ASAEquationsData: any = [];
  public filteredEquations: string[] = [];
  public listOfOption: Array<{ value: string; text: string }> = [];
  //MxS Auth Users
  public mxsAuthUserHeaders: any = [];
  //CacheManager
  public cacheWellList: Array<wellCache> = new Array<wellCache>();

  constructor(private _communicationService: CommunicationService,
    private _notification: NzNotificationService,
    private fb: UntypedFormBuilder,
  ) { 
    this.observatoryForm = this.initObservatoryForm();

    
  }

  public initObservatoryForm() {
    const currentDate = new Date();
    const currentTime = currentDate.toLocaleTimeString();
    const yesterday = new Date(currentDate.getTime() - 86400000);
    const form = this.fb.group({
      BgsWebsiteId: ["", Validators.required],
      ObservatoryId: [""],
      StartDate: [yesterday.toISOString(), Validators.required],
      EndDate: [currentDate.toISOString(), Validators.required],
      UTCStartTime: [currentTime],
      UTCEndTime: [currentTime],
      Name: [""],
      showActiveObservatory: [true]
    })

    return form;
  }
  
  //Home
  public getServerUpTime() {
    this.fetchHomeData("/ServerMonitor/GetWellStatus", data => {
      this.serverStatus = data;
    });
    this.getArchiveWellList()
  }

  public getArchiveWellList() {
    this._communicationService.GetArchiveWellCount().pipe(
      catchError(error => {
        this._notification.error('', error.message, {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
        return of(null);
      })
    ).subscribe((response: any) => {
      if (response && response.Success === true) {
        this.archiveServerStatus.NoOfWells = response.Data.toString();
      }
    });
  }

  private fetchHomeData(endpoint: string, successCallback: (data: any) => void) {
    loadingServiceShow(1, 'addwellbtn', true, 'Fetching Data');
    this._communicationService.getAdminData(endpoint).pipe(
      catchError(error => {
        loadingServiceHide('addwellbtn');
        this._notification.error('', error.message, {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
        return of(null);
      })
    ).subscribe(response => {
      loadingServiceHide('addwellbtn');
      if (response && response.Success === true) {
        successCallback(response.Data);
      } else {
        if (response) {
          this._notification.error('', response._messages, {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 2000,
          });
          return;
        }
      }
    });
  }

  getHealthData() {
    this.serverHealth = null;
    loadingServiceShow(1, 'addwellbtn', true, 'Fetching Data');
    this._communicationService.getServerHealthSatus().pipe(takeUntil(this.unsubscribed$)).subscribe((data) => {
      loadingServiceHide('addwellbtn');
      this.serverHealth = data;
      
      // Use Number() for type coercion to handle string values from backend
      this.processorStatus = Number(this.serverHealth.HealthStates[0]?.Status) === 0;
      this.dataProviderStatus = Number(this.serverHealth.HealthStates[1]?.Status) === 0;
      this.archiveStatus = Number(this.serverHealth.HealthStates[2]?.Status) === 0;
      this.coordSysStatus = Number(this.serverHealth.HealthStates[3]?.Status) === 0;
      this.observatoryServiceStatus = Number(this.serverHealth.HealthStates[4]?.Status) === 0;
      this.reportingStatus = Number(this.serverHealth.HealthStates[5]?.Status) === 0;
    }, (err) => {
      console.error('Health check API error:', err);
      this.errorHandeling(err);
      loadingServiceHide('addwellbtn');
    })
    this.getServerUpTime();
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


  //Master Template
  public getAdminMasterHeaders() {
    this._communicationService.getAdminHeaders("MasterHeaders").subscribe((data => {
      this.masterHeaders = data;
    }))
  }

  public getMasterTemplates() {
    this.fetcMasterhData("/customerreport/mastertemplates", (data: MasterTemplate[]) => {
      this.masterTemplateRawData = data;
      this.masterTemplateData = data;
    });
  }

  private fetcMasterhData(endpoint: string, successCallback: (data: any) => void) {
    loadingServiceShow(1, 'addwellbtn', true, 'Fetching Master Template');
    this._communicationService.getAdminData(endpoint).pipe(
      catchError(error => {
        loadingServiceHide('addwellbtn');
        this._notification.error('', error.message, {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
        return of(null);
      })
    ).subscribe(response => {
      loadingServiceHide('addwellbtn');
      if (response && response.Success === true) {
        successCallback(response.Data);
      } else {
        if (response) {
          this._notification.error('', response._messages, {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 2000,
          });
          return;
        }
      }
    });
  }

  //Hypercube Website
  public getHypercubeHeaders() {
    this._communicationService.getAdminHeaders("HyperCubeHeaders").subscribe((data => {
      this.hyperCubeHeaders = data;
    }))
  }

   public getHyperCubeWebsite() {
    this.fetchData("/BgsHyperCube/GetHyperCubeWebSites/{showActiveOnly}", (data: Hypercube[]) => {
      this.hyperCubeData = data;
      this.hyperCubeRawData = data;
    });
  }

  private fetchData(endpoint: string, successCallback: (data: any) => void) {
    loadingServiceShow(1, 'addwellbtn', true, 'Fetching HyperCube WebSite');
    this._communicationService.getAdminData(endpoint).pipe(
      catchError(error => {
        loadingServiceHide('addwellbtn');
        this._notification.error('', error.message, {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
        return of(null);
      })
    ).subscribe(response => {
      loadingServiceHide('addwellbtn');
      if (response && response.Success === true) {
        successCallback(response.Data);
      } else {
        if (response) {
          this._notification.error('', response._messages, {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 2000,
          });
          return;
        }
      }
    });
  }

  //toolcodes
  public getAdminTollcodeHeaders() {
    this._communicationService.getAdminHeaders("ToolCodeHeaders").subscribe((data => {
      this.toolCodeHeaders = data;
    }))
  }

  public getAllToolCodes() {
    loadingServiceShow(1, 'addwellbtn', true, 'Fetching Tool Code');
    this._communicationService.getAllToolCode().subscribe(data => {
      loadingServiceHide('addwellbtn');
      this.toolCodesArr = data.Data;
      this.toolCodeRawData = data.Data;
    }
      , (err) => {
        loadingServiceHide('addwellbtn');
      }
    )
  }

  //Well Management
  public getAdminManagementHeaders() {
    this._communicationService.getAdminHeaders("ManagementHeaders").subscribe((data => {
      this.managementHeaders = data;
      // this.getwellStation();
    }))
  }
 
  public getwellStation(showActive: boolean = true) {
    this.fetchManagementData(`/wellstations/${showActive}`, data => {
      this.wellStations = data;
    });
  }

  private fetchManagementData(endpoint: string, successCallback: (data: any) => void) {
    loadingServiceShow(1, 'addwellbtn', true, 'Fetching Well Management');
    this._communicationService.getAdminData(endpoint).pipe(
      catchError(error => {
        loadingServiceHide('addwellbtn');
        this._notification.error('', error.message, {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
        return of(null);
      })
    ).subscribe(response => {
      loadingServiceHide('addwellbtn');
      if (response && response.Success === true) {
        successCallback(response.Data);
      } else {
        if (response) {
          this._notification.error('', response._messages, {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 2000,
          });
          return;
        }
      }
    });
  }

  //BGS Website
  public getAdminBGSWebsiteHeaders() {
    this._communicationService.getAdminHeaders("BgsHeaders").subscribe((data => {
      this.bgsTableHeaders = data;
    }))
  }

  public getBgsWebsite() {
    this.fetchBGSWebsiteData("/observatories/websites", (data: BgsWebsite[]) => {
      if(data.length > 0){
        this.bgsWebsiteData = data;
        this.bgsWebsiteRawData = data;
        // this.observatoryForm.controls["BgsWebsiteId"].setValue(this.bgsWebsiteData[0].Websitename)
        this.observatoryForm.controls["BgsWebsiteId"].setValue(this.bgsWebsiteData[0].Id);
      }
    });
  }

  private fetchBGSWebsiteData(endpoint: string, successCallback: (data: any) => void) {
    loadingServiceShow(1, 'addwellbtn', true, 'Fetching BGS WebSite');
    this._communicationService.getAdminData(endpoint).pipe(
      catchError(error => {
        loadingServiceHide('addwellbtn');
        this._notification.error('', error.message, {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
        return of(null);
      })
    ).subscribe(response => {
      loadingServiceHide('addwellbtn');
      if (response && response.Success === true) {
        successCallback(response.Data);
      } else {
        if (response) {
          this._notification.error('', response._messages, {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 2000,
          });
          return;
        }
      }
    });
  }

  //Observatory Updater
  public getObservatoryBgsWebsite() {
    this.fetchObservatoryData("/observatories/websites", (data: BgsWebsite[]) => {
      if(data.length > 0){
        this.bgsWebsiteData = data;
        this.bgsWebsiteRawData = data;
  
        this.observatoryForm.controls["BgsWebsiteId"].setValue(this.bgsWebsiteData[0].Id)     
        const activeWebsite = this.bgsWebsiteData.find(website => website.SiteStatus === 'Active');
        if (activeWebsite) {
          this.observatoryForm.controls["BgsWebsiteId"].setValue(activeWebsite.Id);
        }
      }
    
    });
  }

  private fetchObservatoryData(endpoint: string, successCallback: (data: any) => void) {
    loadingServiceShow(1, 'addwellbtn', true, 'Fetching Observatory Updater');
    this._communicationService.getAdminData(endpoint).pipe(
      catchError(error => {
        loadingServiceHide('addwellbtn');
        this._notification.error('', error.message, {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
        return of(null);
      })
    ).subscribe(response => {
      loadingServiceHide('addwellbtn');
      if (response && response.Success === true) {
        successCallback(response.Data);
      } else {
        if (response) {
          this._notification.error('', response._messages, {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 2000,
          });
          return;
        }
      }
    });
  }

  public getObservatoryStation(showActive: boolean = true) {
    this.observatoryStations = [];
    this.fetchData(`/observatorystations/${showActive}`, data => {
      this.observatoryStations = data;
    });
  }

  //Global Rule
  public getUnitNamesJsonData() {
    this._communicationService.getUnitName().subscribe(data => {
      this.displayUnitNames = data;
    });
  }

  public getAdminGlobalRuleHeaders(){
    this._communicationService.getAdminHeaders("GlobalRuleHeaders").subscribe((data => {
      this.globalRuleHeaders = data;
    }))
  }

  public getAdminMxsAuthUserHeaders(){
    this._communicationService.getAdminHeaders("MxsAuthUserHeaders").subscribe((data => {
      this.mxsAuthUserHeaders = data;
    }))
  }

  public getPreconditionRules() {
    this.fetchGlobalRuleData("/asa/asapreconditonrules", ' ', (data: Precondition[]) => {
      this.precondarr = data;
      this.preconditionRules = data;
      this.preconditionRawRules = data;
    });
  }

  public getGlobalRules() {
    this.fetchGlobalRuleData("/asa/globalrulesid", 'Fetching Global Rule', (data: GlobalRules[]) => {
      this.globalRulesData = data;
      this.globalRulesRawData = data;
    });
  }

  private fetchGlobalRuleData(endpoint: string, msg, successCallback: (data: any) => void) {
    loadingServiceShow(1, 'addwellbtn', true, msg);
    this._communicationService.getAdminData(endpoint).pipe(
      catchError(error => {
        loadingServiceHide('addwellbtn');
        this._notification.error('', error.message, {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
        return of(null);
      })
    ).subscribe(response => {
      loadingServiceHide('addwellbtn');
      if (response && response.Success === true) {
        successCallback(response.Data);
      } else {
        if (response) {
          this._notification.error('', response._messages, {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 2000,
          });
          return;
        }
      }
    });
  }

  public getDerivedSurveyFormats() {
    this._communicationService.getDerivedSurveyFormat().subscribe((data: any) => {
      this.derivedFormats = data;
    })
  }

  public getSolutionFormats() {
    this._communicationService.getSolutionFormats().subscribe((data: any) => {
      this.solutionFormats = data;
    })
  }

  public getRunFormats() {
    this._communicationService.getRunFormats().subscribe((data: any) => {
      this.runFormats = data;
    })
  }
 
  public getWellSelectorFormats() {
    this._communicationService.getWellSelectorFormats().subscribe((data: any) => {
      this.wellSelectorFormats = data;
    });
  }

  public getCorrectedSurveyFormats() {
    this._communicationService.getCorrectedSurveyFormats().subscribe((data: any) => {
      this.CorrectedSurveyFormats = data
    })
  }

  public getASAEquationsData(){
    this._communicationService.getASAEquationsData().subscribe((data => {
      this.ASAEquationsData = data;
      this.filteredEquations = this.ASAEquationsData;
      this.listOfOption = this.ASAEquationsData.map(item => ({ value: item, text: item }));
    }))
  }

  //CacheManager
  public getCacheWells() {
    loadingServiceShow(1, 'addwellbtn', true, `Fetching Wells`);
    this._communicationService.getCacheWellList().subscribe((data: any) => {
      loadingServiceHide('addwellbtn');
      this.cacheWellList = data.Data
    }, (err) => {
      this.errorHandeling(err)
    })
  }
  
}
