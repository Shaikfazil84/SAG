import { AfterViewInit, EventEmitter, HostListener, inject, Injectable, OnDestroy, OnInit } from '@angular/core';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { CommunicationService } from './communication.service';
import { map, Subject, BehaviorSubject, of, takeUntil, catchError, EMPTY, take, Observable, first, firstValueFrom, forkJoin } from 'rxjs';
import * as _ from 'lodash';
import { Well } from '../models/Well';
import { TemplateWellInformation } from '../models/TemplateWellInformation';
import { TemplateDisplayInformation } from '../models/TemplateDisplayInformation';
import { Run } from '../models/Runs';
import { Solution } from '../models/Solutions';
import { Waypoint } from '../models/Waypoint';
import { Router } from '@angular/router';
import { ResultObject } from '../models/ResultObject';
import { SignalRService } from './signalr.service';
import * as pako from 'pako';
import { MxSState } from '../enums/MxSState';
import { SaveWellService } from './save-well.service';
import { WellConfigService } from './Well-config.service';
import { MxsAuthorizationService } from './mxs-authorization.service';
import { UpdateWellPayload } from '../models/UpdateWellPayload';
import { RawSurvey } from '../models/RawSurvey ';
import { CorrectedSurvey } from '../models/CorrectedSurvey';
import { SurveyProcessingService } from './survey-processing.service';
import { ChartHelperService } from './chart-helper.service';
import { JSONService } from './default-json.service';
import { RunSolutionJsonService } from './run-solution-json.service';
import { MagSettingJsonService } from './mag-setting-json.service';
import { OriginalsHeaderService } from './originals-header.service';
import { SurveyPlanJsonService } from './survey-plan-json.service';
import { AdminJsonService } from './admin-json.service';
import { authService } from './auth.service';
import { MxSSolutionService, MxSSolutionServiceDescriptions } from '../enums/MxSSolutionService';
import { MxSToolTypeOptions } from '../enums/MxSToolTypeOptions';
import { AsaGlobalRuleService } from './asa-global-rule.service';
import { MxSSurveyStatus } from '../enums/MxSSurveyStatus';
import { GridCoordSystem } from '../models/GridCoordSystem';
import { MxSNorthReference } from '../enums/MxSNorthReference';
import { WellValidationService } from './well-validation-helper.service';
import { PlanSurvey } from '../models/PlanSurvey';
import { OdisseusToolCodeSection } from '../models/Odisseus/OdisseusToolCodeSection';
import { MxSASAModeEnum } from '../enums/MxSASAModeEnum';
import { MFMIFRValidatorService } from 'src/app/utilities/MFMIFRValidator.util';
import { MxSConstant } from '../constants/MxSConstant';
import { MxSTemplateType } from '../enums/MxSTemplateType';
import { environment } from 'src/environments/environment';
import { UnitsHandlingService } from './units-handling.service';
import { Region, Zone } from '../models/CoordSys';
import { TimeFormatService } from './time-format.service';
import { GlobalAudioNotificationService } from './global-audio-notification.service';
import { MxSWaypointTypeEnum } from '../enums/MxSWaypointTypeEnum';
import { UserStateService } from './user-state.service';
import { MxSPumpStatusFilter } from '../enums/MxSPumpStatusFilter';
import { MxSSurveyPumpStatus } from '../enums/MxSSurveyPumpStatus';
import { MxSIfsStatus } from '../enums/MxSIfsStatus';
import { MxSSurveyType } from '../enums/MxSSurveyType';

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

@Injectable({
  providedIn: 'root',
})
export class InternalUserCommonService implements AfterViewInit, OnDestroy {

  public sacredWell: Well;
  public selectedWellDataForInternalUser: Well;
  public currentUnitSystem: number = 0;
  public unitSystemChanged: BehaviorSubject<number> = new BehaviorSubject<number>(this.currentUnitSystem);
  public measuredDepthChanged: Subject<void> = new Subject<void>();
  public isFromHorizontalMenu: boolean = false;
  public sharedSelectedRunNumber: string = 'All';
  public tabChanged: EventEmitter<string> = new EventEmitter<string>();
  public userSelectedWells: Array<any> = new Array<any>();
  public selectedMultiWellDataForInternalUser: Well;
  public serverVersion: string;
  public selectedUsersListForAssignment: Array<any> = new Array<any>();
  public isChartDataUpdated: EventEmitter<boolean> = new EventEmitter<boolean>()
  public internalWellListArr: Array<Well> = new Array<Well>();
  public runsList: { value: string; text: string }[] = [];
  public isWebPageLoader: EventEmitter<boolean> = new EventEmitter();
  public isWellDetailsPageLoaded: EventEmitter<boolean> = new EventEmitter();
  public isWebpageLoaded: boolean = false;
  public selectedUncompressedData: Array<Well> = new Array<Well>();
  public selectedSurveys: any[] = [];
  public activeWorkbenchTab: number;
  public workbenchPumpStatus: any;
  public importTemplateWellInformation: Array<TemplateWellInformation> = new Array<TemplateWellInformation>()
  public exportTemplateWellInformation: Array<TemplateWellInformation> = new Array<TemplateWellInformation>()
  public importTemplateDisplayInformation: Array<TemplateDisplayInformation> = new Array<TemplateDisplayInformation>()
  public exportTemplateDisplayInformation: Array<TemplateDisplayInformation> = new Array<TemplateDisplayInformation>()
  public selectedExportTemplateData: TemplateDisplayInformation = new TemplateDisplayInformation();
  public selectedImportTemplateData: TemplateDisplayInformation = new TemplateDisplayInformation();
  public emitSelectedExportTemplateData: EventEmitter<TemplateDisplayInformation> = new EventEmitter();
  public emitSelectedImportTemplateData: EventEmitter<TemplateDisplayInformation> = new EventEmitter();
  public isSurveyUpdated: EventEmitter<boolean> = new EventEmitter();
  public isWaypointUpdated: EventEmitter<boolean> = new EventEmitter();
  public isUncertaintyUpdated: EventEmitter<boolean> = new EventEmitter();
  public zoneDataLoaded: EventEmitter<string> = new EventEmitter<string>();
  public wellListUpdated: EventEmitter<boolean> = new EventEmitter<boolean>();
  public isWellSaved: EventEmitter<boolean> = new EventEmitter<boolean>();
  public isWellSaveFailed: EventEmitter<any> = new EventEmitter<any>();
  public pendingIfsReprocessRunId: string | null = null;
  public ifsConfigReload: EventEmitter<void> = new EventEmitter<void>();
  // Fires immediately on a local (unsaved or just-saved) survey type mutation, so Tie MWD
  // can enable/disable without waiting for the backend reprocess round trip.
  public ifsConfigLocalRefresh: EventEmitter<void> = new EventEmitter<void>();
  // Runs whose IFS "Start Depth" checkbox is unchecked (default is checked); read by Customer Report generation.
  public ifsStartDepthDisabledRunIds = new Set<string>();
  public chartSelectionChanged: EventEmitter<number> = new EventEmitter<number>();
  public switchToChartsTab: EventEmitter<boolean> = new EventEmitter<boolean>();
  public switchToOriginalsTab: EventEmitter<boolean> = new EventEmitter<boolean>();
  public chartsFullscreenChanged: EventEmitter<boolean> = new EventEmitter<boolean>();
  public currentSelectedChart: number = 0; // Track the currently selected chart value
  public launchWorkbench: EventEmitter<number> = new EventEmitter<number>();
  public surveySelectionChanged: EventEmitter<number> = new EventEmitter<number>();
  public selectedSurveysCount: number = 0; // Track count of selected surveys
  private preSaveCallback: (() => Promise<void>) | null = null;
  public verticalTabVisibilityChanged: EventEmitter<any[]> = new EventEmitter<any[]>();
  public currentVerticalTabsVisibility: boolean[] = [];
  public scrollToBottomEnabled: BehaviorSubject<boolean> = new BehaviorSubject<boolean>(localStorage.getItem('scrollToEnd') !== null ? localStorage.getItem('scrollToEnd') === 'true' : true);
  public highlightRecentWellsChanged: EventEmitter<boolean> = new EventEmitter<boolean>();
  public useBracketsOnDashboardChanged: EventEmitter<boolean> = new EventEmitter<boolean>();
  public showDecimalDegreesChanged: EventEmitter<boolean> = new EventEmitter<boolean>();
  public showDecimalDegrees: boolean = false; // When true, show latitude/longitude in decimal degrees; when false, show in DMS format
  public persistSortOrderChanged: EventEmitter<boolean> = new EventEmitter<boolean>();
  public persistSortOrder: boolean = false; // When true, maintain sort order when grid refreshes; when false, reset to default order (unchecked by default)
  // Initialized directly from localStorage (not via horizontal-menu ngOnInit) so the correct
  // value is available for export even when the ribbon is hidden/not yet rendered after a refresh.
  public mergeAllSpreadsheet: boolean = localStorage.getItem('mergeAllSpreadsheet') !== null ? localStorage.getItem('mergeAllSpreadsheet') === 'true' : false; // When true, export all surveys in one sheet; when false, separate sheets by run
  public reprocessDefinitiveWarning: boolean = true; // When true, show warning when reprocessing definitive surveys; when false, skip warning
  public definitivePositionWarning: boolean = true; // When true, show warning when changing survey type that affects definitive positions; when false, skip warning
  public importTemplateArr: Array<any> = new Array<any>()
  public exportTemplateArr: Array<any> = new Array<any>()
  public isWellAddedOrRemovedFromDashboard: EventEmitter<boolean> = new EventEmitter<boolean>();
  public selectedWaypointSubject: BehaviorSubject<{ selectedWaypoint: Waypoint, selectedProperty: string }> = new BehaviorSubject<{ selectedWaypoint: Waypoint, selectedProperty: string }>({ selectedWaypoint: null, selectedProperty: '' })
  public selectedSectionSubject: BehaviorSubject<{ selectedSection: OdisseusToolCodeSection, selectedProperty: string }> = new BehaviorSubject<{ selectedSection: OdisseusToolCodeSection, selectedProperty: string }>({ selectedSection: null, selectedProperty: '' })
  public editedSelectedWaypointSubject: BehaviorSubject<Waypoint> = new BehaviorSubject<Waypoint>(null)
  public disabledAssignImportTemplateBtn: boolean = false;
  public disabledAssignExportTemplateBtn: boolean = false;
  public internalUserdashboardCardCount: number = 0;
  public originalWellListArray: Array<Well> = new Array<Well>
  public filteredWellList: Array<Well> = new Array<Well>;
  private destroy$ = new Subject<void>();
  public wellSelectorHeaders: any = [];
  public magneticModelData: any = [];
  public asaEquationJsonDataForSurveysAcceptance: any = [];
  public isGridViewEnable: boolean = false;
  public dashboardCollapsePanelStatus: boolean = false;
  public selectedWellAllRawSurveys: Array<RawSurvey> = new Array<RawSurvey>()
  public selectedWellAllPlanSurveys: Array<PlanSurvey> = new Array<PlanSurvey>()
  public selectedWellAllCorrectedSurveys: Array<CorrectedSurvey> = new Array<CorrectedSurvey>()
  public shortSurveysArr: Array<RawSurvey> = new Array<RawSurvey>();
  public rawSurveyWithShortSurveyArr: Array<RawSurvey> = new Array<RawSurvey>()
  private selectedKeys: string = 'all';
  private seriesSelctedParentKeys: Map<string, string[]> = new Map<string, string[]>();
  public xAxisSettingsData: EventEmitter<any> = new EventEmitter();
  public yAxisSettingsData: EventEmitter<any> = new EventEmitter();
  public secondYAxisSettingsData: EventEmitter<any> = new EventEmitter();
  public thirdYAxisSettingsData: EventEmitter<any> = new EventEmitter();
  public fourthYAxisSettingsData: EventEmitter<any> = new EventEmitter();
  public updateContentHeight: EventEmitter<any> = new EventEmitter();
  public isRunNumberUpdated: EventEmitter<boolean> = new EventEmitter();
  public isSolutionUpdated: EventEmitter<boolean> = new EventEmitter();
  public isMagneticModelUpdate: EventEmitter<boolean> = new EventEmitter();
  public isDasboardSettingChanged: EventEmitter<boolean> = new EventEmitter();
  public triggerEventFromHorizontalMenu: EventEmitter<string> = new EventEmitter();
  public isUncertaintySectionUpdated: EventEmitter<boolean> = new EventEmitter();
  public isGlobalRuleUpdatedInAdmin: EventEmitter<boolean> = new EventEmitter();
  public isGlobalPreRuleUpdatedInAdmin: EventEmitter<boolean> = new EventEmitter();
  public selectedWaypointsPreviousDepths: Array<any> = new Array<any>()
  public magneticModelInfo: any = [];
  public serviceOptions = MxSSolutionServiceDescriptions;

  // Cazandra Services List
  private readonly CAZANDRA_SERVICES: MxSSolutionService[] = [
    MxSSolutionService.MFMCaz,
    MxSSolutionService.MFMCazIca,
    MxSSolutionService.MFMIFRCaz,
    MxSSolutionService.MFMIFRCazIca,
    MxSSolutionService.MFMIIFRCaz,
    MxSSolutionService.MFMIIFRCazIca
  ];

  public zoneData: GridCoordSystem;
  public coordSysCountry: any = [];
  public coordSysZone: any = [];
  public coordSysGroup: any = [];
  public isGeoDecimal: boolean = false;

  // Zone variant mappings - resolves zone variants to canonical zone IDs
  // Matches WPF's native CoordSys DLL variant resolution behavior
  private readonly ZONE_VARIANT_MAPPINGS: Record<string, string> = {
    'AZ83-CIF': 'SS:IGN-LSA',  // Central International Foot → Lambert Sud Algeria
    'AZ83-IF': 'SS:IGN-LSA',   // International Foot → Lambert Sud Algeria
    // Add more mappings as discovered from WPF testing
  };
  public selectedRun: Run = new Run();
  public selectedWaypoint: Waypoint = new Waypoint();
  public selectedSolution: Solution = new Solution();
  public workbenchSelectedSolution: Solution = new Solution();
  public readonly NullValue: string = 'N/A';
  private readonly SurveyErrorStatus: string = 'Error';
  private readonly WaitObsOver20Minutes = "Wait Obs 20 mins";
  private readonly WaitObsOver10Minutes = "Wait Obs 10 mins";
  private readonly WaitObsOver5Minutes = "Wait Obs 5 mins";
  private readonly WaitObsLess5Minutes = "Wait Obs";
  private readonly WaitingObservatoryColor = "#FFC0CB"; // Pink color for all waiting observatory notifications
  public tableHeight: any;
  public originalsSurveysTableScroll: any = { x: '1200px', y: '545px' };
  public displayUnitNames: any
  public magModelData: any = [];
  public waypointss: any[] = [];
  public selectedMultiWellCount: number = 0;
  public modelService: any;
  public dashboardViewArr = [
    {
      label: 'Top',
      value: 'Top',
    },
    {
      label: 'Bottom',
      value: 'Bottom',
    },
    {
      label: 'Left',
      value: 'Left',
    },
    {
      label: 'Right',
      value: 'Right',
    }
  ]
  public dashboardLayoutArr = [
    {
      label: 'Grid',
      value: 'Grid',
    },
    {
      label: 'Card',
      value: 'Dashboard',
    }
  ]
  public selectedDashboardLayout: string = 'Dashboard'
  public selectedDashboardView: string = 'Top'
  public selectedCompressedWell: any;
  contentHeight: any;
  public activeWell: boolean = false
  private isDataLoaded = false;
  public isUserIsAdmin: boolean = false;
  public isHorizontalMenuVisible: boolean = false;
  public isPreConditionRuleNameAdded: EventEmitter<any> = new EventEmitter();
  public isObservatoryModalVisible: boolean;
  public isObservatoryFullscreen: boolean = false
  private _isAutoProcessEnabled = true;
  isAutoProcessEnabledChanged = new EventEmitter<boolean>();
  get isAutoProcessEnabled() { return this._isAutoProcessEnabled; }
  set isAutoProcessEnabled(v: boolean) {
    this._isAutoProcessEnabled = v;
    this.isAutoProcessEnabledChanged.emit(v);
  }
  public triggerImportSurveyFromFile: EventEmitter<boolean> = new EventEmitter();
  public triggerImportSurveyFromDatagrid: EventEmitter<boolean> = new EventEmitter();
  public isImportSurveyModalCurrentlyOpening: boolean = false; // Global lock to prevent duplicate modals
  public xAxisObChartsSettingsData: EventEmitter<any> = new EventEmitter();
  public ASAModeEnum = MxSASAModeEnum;
  showWarningIcon: boolean = false;
  warningMessage: string = '';
  public triggerEventFrom3MWDTransfer: EventEmitter<any> = new EventEmitter();
  public isNavigatingFromDashboard: boolean = false; // Flag to track navigation from dashboard
  private _navigationModalPromise: Promise<boolean> | null = null; // Guard against duplicate navigation modals
  public isStandaloneWellWindow: boolean = false; // Flag to track if in standalone well window (open-well route)
  public isImportExportTemplateName: EventEmitter<boolean> = new EventEmitter();
  public verticalTabselectedTabIndex = 3;
  public selectedTabIndex = 3; // Default to Surveys tab
  isPlanSurveyMode: boolean;
  public selectedImportTemplate: string;
  public selectedExportTemplate: string;
  public defaultTemplateColumnsForSurveys: Array<string> = new Array<string>();
  public selectedDisplayTemplateinformation: Array<any> = Array<any>();
  public isTemplateUpdated: EventEmitter<boolean> = new EventEmitter();
  private activeTemplateFetches: Map<string, Promise<any>> = new Map(); // Prevent duplicate concurrent fetches
  public correctedSurveysHeadersArr: any = [];
  public correctedSurveysHeadersArrTempArr: Array<any> = Array<any>()
  public correctedSurveysHeadersArrDefaultArr: Array<any> = Array<any>()
  public correctedSurveysUsersList: Array<any> = Array<any>()
  public correctedSurveysUsersTempList: Array<any> = Array<any>()
  public filteredRawSurveyArr: Array<RawSurvey> = new Array<RawSurvey>()
  public selectedTemplateData: any
  public newWellNotified: EventEmitter<boolean> = new EventEmitter<boolean>()
  private currentSaveCallerEnum: number | null = null;
  public suppressIFRWPCompute: boolean = false;
  private signalRSubscriptionsInitialized: boolean = false;
  private lastSurveyStatusIntervals: Map<string, any> = new Map();

  constructor(private _communicationService: CommunicationService,
    private _surveyProcessingService: SurveyProcessingService,
    private chart_helper: ChartHelperService,
    private router: Router,
    private _jsomService: JSONService,
    private _signalRService: SignalRService,
    private _saveWellService: SaveWellService,
    private _notification: NzNotificationService,
    private _adminJsonService: AdminJsonService,
    private _runSolutionJsonService: RunSolutionJsonService,
    private _originalsHeaderService: OriginalsHeaderService,
    private _surveyPlanJsonService: SurveyPlanJsonService,
    private _magSettingJsonService: MagSettingJsonService,
    private _authService: authService,
    private _wellValidationService: WellValidationService,
    private _asaGlobalRuleService: AsaGlobalRuleService,
    private _mFMIFRService: MFMIFRValidatorService,
    private _unitsHandlingService: UnitsHandlingService,
    private _wellConfigService: WellConfigService,
    private timeHelper: TimeFormatService,
    private _userStateService: UserStateService,
    private _globalAudioNotificationService: GlobalAudioNotificationService,
    private _mxsAuthorizationService: MxsAuthorizationService) {

    this.isWebPageLoader.pipe(takeUntil(this.destroy$)).subscribe(data => {
      this.isWebpageLoaded = true
      this.newWellNotification()
    })
    localStorage.removeItem('exportTemplate');
  }

  /**
   * Loads all internal-user-specific JSON configs and admin data.
   * Called by CommonService only after confirming the user is an internal user.
   * For rigsite (no auth), this is auto-triggered from the constructor.
   */
  public loadInternalUserData(): void {
    if (this.isDataLoaded) return;
    const url = window.location.href;
    if (!url.includes('workbench')) {
          this._communicationService.getAdminData("/adminusermanagement/isadmin").subscribe(response => {
            if (response) {
              const promises: Promise<any>[] = [
                Promise.resolve(this.checkUserIsAdmin()),
                Promise.resolve(this.getMagneticModelsData()),
                Promise.resolve(this._jsomService.loadWellSelectorHeaders()),
                Promise.resolve(this._jsomService.getClientData()),
                Promise.resolve(this._runSolutionJsonService.loadWellRunHeaders()),
                Promise.resolve(this._runSolutionJsonService.loadWellSolutionHeaders()),
                Promise.resolve(this._runSolutionJsonService.GetMandatoryRules()),
                Promise.resolve(this._magSettingJsonService.loadWellMFMWaypointHeaders()),
                Promise.resolve(this._magSettingJsonService.loadWellIFR1WaypointHeaders()),
                Promise.resolve(this._magSettingJsonService.loadWellImportWaypointHeaders()),
                Promise.resolve(this._magSettingJsonService.loadBGSQueryWebsiteHeaders()),
                Promise.resolve(this._originalsHeaderService.templateDisplayInformation()),
                Promise.resolve(this._originalsHeaderService.getHeadersUploadSurveyFromFile()),
                Promise.resolve(this._surveyPlanJsonService.getPlanHeaders()),
                Promise.resolve(this._surveyPlanJsonService.getRulesetModalHeaders()),
                Promise.resolve(this.templateDisplayInformationForCorrectedSurveys()),
                Promise.resolve(this._asaGlobalRuleService.getGlobalRules()),
                Promise.resolve(this._asaGlobalRuleService.getPreconditionRules()),
                Promise.resolve(this._adminJsonService.getASAEquationsData()),


              ];

              if (response.Data) {
                promises.push(
                  Promise.resolve(this._adminJsonService.getAdminMasterHeaders()),
                  Promise.resolve(this._adminJsonService.getMasterTemplates()),
                  // getHealthData() already calls getServerUpTime() internally - no need for duplicate call
                  Promise.resolve(this._adminJsonService.getHealthData()),
                  Promise.resolve(this._adminJsonService.getHypercubeHeaders()),
                  Promise.resolve(this._adminJsonService.getHyperCubeWebsite()),
                  Promise.resolve(this._adminJsonService.getAdminTollcodeHeaders()),
                  Promise.resolve(this._adminJsonService.getAllToolCodes()),
                  Promise.resolve(this._adminJsonService.getAdminManagementHeaders()),
                  Promise.resolve(this._adminJsonService.getAdminBGSWebsiteHeaders()),
                  Promise.resolve(this._adminJsonService.getBgsWebsite()),
                  Promise.resolve(this._adminJsonService.getObservatoryBgsWebsite()),
                  Promise.resolve(this._adminJsonService.getObservatoryStation()),
                  Promise.resolve(this._adminJsonService.getUnitNamesJsonData()),
                  Promise.resolve(this._adminJsonService.getAdminGlobalRuleHeaders()),
                  Promise.resolve(this._adminJsonService.getAdminMxsAuthUserHeaders()),
                  Promise.resolve(this._adminJsonService.getPreconditionRules()),
                  Promise.resolve(this._adminJsonService.getGlobalRules()),
                  Promise.resolve(this._adminJsonService.getDerivedSurveyFormats()),
                  Promise.resolve(this._adminJsonService.getSolutionFormats()),
                  Promise.resolve(this._adminJsonService.getRunFormats()),
                  Promise.resolve(this._adminJsonService.getWellSelectorFormats()),
                  Promise.resolve(this._adminJsonService.getCorrectedSurveyFormats()),
                  Promise.resolve(this._adminJsonService.getCacheWells())
                );
              }

              Promise.all(promises)
                .then(() => {
                  this.isDataLoaded = true;
                  this.isWebPageLoader.emit(true);

                })
                .catch((error) => {
                  console.error('Error during data loading', error);
                  this.isWebPageLoader.emit(true);
                });
            }
          });
    }
  }


  private checkUserIsAdmin() {
    this._communicationService.getAdminData("/adminusermanagement/isadmin").subscribe(response => {
      if (response && response.Success) {
        this.isUserIsAdmin = response.Data;
      }
    })
  }
  private async getMagneticModelsData(): Promise<boolean> {
    const data: any = await this._communicationService.getMagneticModelsInfo().toPromise();
    if (data.Success && data.Data) {
      this.magneticModelInfo = Object.keys(data.Data).map(key => ({ Id: key, value: data.Data[key] }));
      this.isMagneticModelUpdate.emit(true);
      return true;
    }
  }

  ngAfterViewInit(): void { }

  getCompressSelectedWellData() {
    let jsonString: string = this._saveWellService.stringifyWithCircularReferences(this.selectedWellDataForInternalUser, true);
    let zipped = pako.gzip(jsonString);
    return Array.from(zipped);
  }

  public internalUserWellList() {
    const payload = {
      wellName: '',
      roc: '',
      lockStatus: '',
      getArchived: false,
      updateLastSearchResult: true,
      lockedBy: ''
    };

    loadingServiceShow(1, 'addwellbtn', true, 'Fetching Wells');
    this._communicationService.getInternalUsersWellList(payload).pipe(
      take(1),
      catchError(err => {
        loadingServiceHide('addwellbtn');
        this.errorHandeling(err);
        return EMPTY;
      }),
      map((data: ResultObject) => {
        const binData = window.atob(data.Data);
        return JSON.parse(pako.inflate(binData, { to: 'string' }));
      })
    ).subscribe((wellList: Well[]) => {
      this.internalWellListArr = wellList;
      this.filteredWellList = wellList;
      this.markRecentlyUpdatedWells();
      this.sortWellsByLastEditedTime();
      this.initializeSignalRSubscriptions();
      this.loadPinnedWellsFromLocalStorage();
      this.loadIfsStatuses();
      loadingServiceHide('addwellbtn');
      this.wellListUpdated.emit(true);

    }, (err) => {
      this.errorHandeling(err)
      loadingServiceHide('addwellbtn');
    });
  }

  // Tracks last-known IFS status per well so we only toast on a fresh transition to Stale.
  private previousIfsStatusMap: { [wellId: string]: number } = {};

  // Computes Tie MWD eligibility straight from in-memory survey data (no backend round trip),
  // so it reflects a just-applied Definitive<->Undefinitive type change immediately.
  public hasDefinitiveSurveyForRun(runId: string): boolean {
    const well = this.selectedWellDataForInternalUser;
    if (!well || !runId) {
      return false;
    }
    const rawHasDefinitive = well.AllRawSurveys?.some(rs =>
      rs.RunId === runId && rs.CorrectedSurvey?.SurveyType === MxSSurveyType.Definitive) ?? false;
    if (rawHasDefinitive) {
      return true;
    }
    return well.AllShortSurveys?.some(ss =>
      ss.RunId === runId && ss.SurveyType === MxSSurveyType.Definitive) ?? false;
  }

  public loadIfsStatuses(): void {
    const wells = this.internalWellListArr || [];
    const wellIds = wells.map(w => w.Id).filter(id => !!id);
    if (wellIds.length === 0) {
      return;
    }

    this._communicationService.ifsGetStatusByWells(wellIds).pipe(take(1)).subscribe(
      (res: ResultObject) => {
        if (!res || !res.Success || !Array.isArray(res.Data)) {
          return;
        }

        const statusMap: { [wellId: string]: number } = {};
        res.Data.forEach((s: { WellId: string; Status: number }) => {
          statusMap[s.WellId] = s.Status;
        });

        wells.forEach(w => {
          const newStatus = statusMap[w.Id] ?? MxSIfsStatus.NA;
          const prev = this.previousIfsStatusMap[w.Id];
          w.IfsStatus = newStatus;

          if (newStatus === MxSIfsStatus.Stale && prev !== undefined && prev !== MxSIfsStatus.Stale) {
            this._notification.warning(
              'IFS Status',
              `IFS results for '${w.Name ?? 'well'}' are now Stale. Approval was removed because static surveys changed.`,
              { nzDuration: 6000 });
          }

          this.previousIfsStatusMap[w.Id] = newStatus;
        });

        this.wellListUpdated.emit(true);
      },
      () => { /* non-blocking: ignore IFS status fetch errors */ });
  }

  public calculateTotalCorrection(declination: number, gridConvergence: number, referenceTo: MxSNorthReference): number {
    let totalCorrection: number = declination;
    switch (referenceTo) {
      case MxSNorthReference.Magnetic:
        totalCorrection = 0;
        break;
      case MxSNorthReference.Grid:
        totalCorrection = declination - gridConvergence;
        break;
      case MxSNorthReference.True:
        totalCorrection = declination;
        break;
      default:
        break;
    }
    return totalCorrection;
  }

  public markRecentlyUpdatedWells() {
    const currentTime = Date.now();
    const twentyFourHoursInMs = 24 * 60 * 60 * 1000;
    this.internalWellListArr.forEach((well) => {
      well.TotalCorrection = this.calculateTotalCorrection(well.Declination, well.GridConvergence, well.NorthReference);
      well.isWellUpdatedWithin24hours = (currentTime - new Date(well.LastEditedTime).getTime()) < twentyFourHoursInMs;

      well.ImportTemplateName = this.getImportExportTemplateNameById(well.ImportTemplateId, MxSTemplateType.Import);
      well.ExportTemplateName = this.getImportExportTemplateNameById(well.ExportTemplateId, MxSTemplateType.Export);
      well.IFSImportTemplateName = this.getImportExportTemplateNameById(well.IFSImportTemplateId, MxSTemplateType.Import);
      well.IFSExportTemplateName = this.getImportExportTemplateNameById(well.IFSExportTemplateId, MxSTemplateType.Export);

    });
  }

  public sortWellsByLastEditedTime() {
    this.internalWellListArr.sort((a, b) => new Date(b.LastEditedTime).getTime() - new Date(a.LastEditedTime).getTime());
  }

  async getserverWell(wellId): Promise<Well> {
    try {
      const response: any = await this._communicationService.getCompressedWell(wellId)
        .pipe(takeUntil(this.destroy$), catchError(err => {
          this.errorHandeling(err);
          return EMPTY;
        }))
        .toPromise();
      return this.parseCompressedData(response.Data);
    } catch (error) {
      this.errorHandeling(error);
      throw error;
    }
  }

  public initializeSignalRSubscriptions(): void {
    if (this.signalRSubscriptionsInitialized) return;
    this.signalRSubscriptionsInitialized = true;
    this.handleSignalRSubscriptions();
  }

  private handleSignalRSubscriptions() {
    this._signalRService.WellStateChanged.pipe(takeUntil(this.destroy$)).subscribe((modifiedWellId: any) => {
      if (modifiedWellId.updateTypeAction == 1) {
        this.updateWellState(modifiedWellId.id);
      }
    });

    this._signalRService.SimpleReceived.pipe(takeUntil(this.destroy$)).subscribe(async wellId => {
      await this.processSimpleReceivedSignal(wellId);
    });

    this._signalRService.SimpleReceivedWithAudioContext.pipe(takeUntil(this.destroy$)).subscribe(async (data: { wellId: string, saveCallerEnum?: number }) => {
      this.currentSaveCallerEnum = data.saveCallerEnum;
    });

    // Refresh dashboard IFS status when a session is approved/unapproved/stale elsewhere.
    this._signalRService.IfsApprovalChanged.pipe(takeUntil(this.destroy$)).subscribe(() => {
      this.loadIfsStatuses();
    });

    // Refresh dashboard IFS status when IFS finishes processing (NA -> Unapproved).
    this._signalRService.IfsCompleted.pipe(takeUntil(this.destroy$)).subscribe(() => {
      this.loadIfsStatuses();
    });

    // this._signalRService.IfsCompleted.pipe(takeUntil(this.destroy$)).subscribe(event => {
    //   const wellId = event.wellId || this.selectedWellDataForInternalUser?.Id;
    //   if (!wellId) return;

    //   const wellInDashboard = this.internalWellListArr.find(well => well?.Id === wellId);
    //   if (!wellInDashboard || wellInDashboard.isAddToDashboardBtnDisable === false) {
    //     return;
    //   }
    //   const isRealtimeWellSelected = this.selectedWellDataForInternalUser?.Id === wellId;
    //   if (isRealtimeWellSelected) {
    //     this.getSelectedWellData(wellId);
    //   }
    // });
  }

  private updateWellState(modifiedWellId: string) {
    const modifiedWell = this.internalWellListArr.find(well => well.Id === modifiedWellId);
    if (modifiedWell) {
      // loadIfsStatuses must run AFTER the well reload finishes, otherwise updateInternalWellList's
      // preserved-old-IfsStatus can overwrite the freshly fetched status (dashboard stuck on old value).
      this.getSelectedWellData(modifiedWellId, () => this.loadIfsStatuses());
    } else {
      this.loadIfsStatuses();
    }
  }


  private async processSimpleReceivedSignal(wellId: string) {
    try {
      // Check if well is still on dashboard (not recently unpinned)
      const wellInDashboard = this.internalWellListArr.find(well => well?.Id === wellId);
      if (!wellInDashboard || wellInDashboard.isAddToDashboardBtnDisable === false) {
        return;
      }

      // CRITICAL FIX: Only show alert and merge if the realtime well receiving updates
      // is the CURRENTLY SELECTED well AND that well has modifications
      const isRealtimeWellSelected = this.selectedWellDataForInternalUser?.Id === wellId;
      const isSelectedWellModified = this.selectedWellDataForInternalUser?.isWellUpdated;

      if (isRealtimeWellSelected && isSelectedWellModified) {
        // The realtime well receiving updates IS the currently selected well, AND it has unsaved changes
        // We need to merge the server changes with the local modifications and warn the user
        const serverWell = await this.getserverWell(wellId);
        // serverWell.isWellUpdated = true;
        this.updateWellData(serverWell, wellId);
        this.sacredWell = _.cloneDeep(serverWell);


        const removeCircularReferences = (obj) => {
          const seen = new WeakSet();
          return JSON.parse(
            JSON.stringify(obj, (key, value) => {
              if (typeof value === 'object' && value !== null) {
                if (seen.has(value)) return;
                seen.add(value);
              }
              return value;
            })
          );
        };

        const updateOrAddProperties = (source, target) => {
          for (const key in source) {
            if (source.hasOwnProperty(key)) {
              if (Array.isArray(source[key])) {
                target[key] = target[key] || [];
                source[key].forEach(item => {
                  if (item && item.Id) {
                    const existingItemIndex = target[key].findIndex(t => t.Id === item.Id);
                    if (existingItemIndex !== -1) {
                      updateOrAddProperties(item, target[key][existingItemIndex]);
                    } else {
                      target[key].push(item);
                    }
                  }
                });
              } else if (typeof source[key] === 'object' && source[key] !== null) {
                target[key] = target[key] || {};
                updateOrAddProperties(source[key], target[key]);
              } else {
                if (target[key] !== source[key]) {
                  target[key] = source[key];
                }
              }
            }
          }
        };
        const serverWellCopy = removeCircularReferences(serverWell);
        const selectedWellCopy = removeCircularReferences(this.selectedWellDataForInternalUser);
        updateOrAddProperties(serverWellCopy, selectedWellCopy);
        this.wellModifiedStatus(this.selectedWellDataForInternalUser.Id, false)
        // Incoming server changes may have changed the current run's IFS status (e.g. Stale).
        this.loadIfsStatuses();
        alert(this.selectedWellDataForInternalUser.Name + ' well has been updated with incoming changes. The processed survey might revert to its original state as stored in the database. Please process it again.');
      }
      else {
        const modifiedWell = this.internalWellListArr.find(well => well?.Id === wellId);
        // Refresh dashboard IFS status after the well reload (a well edit may have staled the current run).
        this.getSelectedWellData(wellId, () => this.loadIfsStatuses());
        if (modifiedWell) {
          modifiedWell.isSignalrDataUpdated = true;
        }
      }

    } catch (error) {
      console.error('Error retrieving well data:', error);
    }
  }

  public async selecteWellDetails(wellId: string) {
    const currentWellId = await this.getCurrentWellIdFromUrl();
    if (currentWellId !== wellId || !window.location.href.includes('well-details')) {
      return;
    }
    const selectedWell = this.selectedUncompressedData.find(well => well.Id === wellId);
    if (!selectedWell) {
      return;
    }

    // CRITICAL: Reset sharedSelectedRunNumber when switching wells to prevent cross-well filter leaking
    if (this.selectedWellDataForInternalUser?.Id !== wellId) {
      this.sharedSelectedRunNumber = 'All';
    }

    this.internalWellListArr.forEach(well => {
      well.isActiveWell = well.Id === currentWellId;
      well.TotalCorrection = this.calculateTotalCorrection(well.Declination, well.GridConvergence, well.NorthReference);
    });
    this.selectedUncompressedData.forEach(well => {
      well.isActiveWell = well.Id === currentWellId;
      well.TotalCorrection = this.calculateTotalCorrection(well.Declination, well.GridConvergence, well.NorthReference);
    });
    this.selectedWellDataForInternalUser = selectedWell;
    if (this.selectedWellDataForInternalUser != null) {
      this.selectedMultiWellCount = 1;
      this.selectedWellDataForInternalUser.isWellUpdated = false;
    }
    selectedWell.isActiveWell = true

    this.selectedWellDataForInternalUser.isActiveWell = true;

    // Process well data first (surveys, charts, etc.)
    this.updateWellData(selectedWell, wellId);

    // Sync unit system state only if the unit system differs from what subscribers have
    // Compare against BehaviorSubject value (what subscribers actually have), not currentUnitSystem
    // because handleUnitSystemChange emits to BehaviorSubject without updating currentUnitSystem
    if (this.unitSystemChanged.getValue() !== selectedWell.UnitSystem) {
      this.currentUnitSystem = selectedWell.UnitSystem;
      this.unitSystemChanged.next(selectedWell.UnitSystem);
    }

    // CRITICAL: Clone sacredWell AFTER updateWellData so it includes processed surveys and charts
    this.sacredWell = _.cloneDeep(this.selectedWellDataForInternalUser);

    this.fetchZoneDataForWell(selectedWell);
  }

  // Fetch zone data based on well's ProjectionGridSystem
  public fetchZoneDataForWell(well: Well) {
    // Clear zone data if well has no ProjectionGridSystem
    if (!well?.ProjectionGridSystem) {
      well.zoneData = null;
      well.coordSysGroup = [];
      well.coordSysCountry = [];
      well.coordSysZone = [];
      // Also update service properties for backward compatibility
      this.zoneData = null;
      this.coordSysGroup = [];
      this.coordSysCountry = [];
      this.coordSysZone = [];
      return;
    }

    // Resolve zone variant to canonical zone ID (e.g., "AZ83-CIF" → "SS:IGN-LSA")
    const resolvedZoneId = this.resolveZoneVariant(well.ProjectionGridSystem);

    // First get the grid list
    this._communicationService.getGridCoorSysList().subscribe({
      next: (gridList) => {
        // Then get coordinate system data
        this._communicationService.getCoordSysData(resolvedZoneId).subscribe({
          next: (coordSys) => {
            if (coordSys.Success) {
              const gridCoordSystem: GridCoordSystem = coordSys?.Data;
              well.zoneData = gridCoordSystem;
              this.zoneData = gridCoordSystem;
              // Use resolved zone ID for JSON lookup
              this.populateCoordSysArraysFromGridList(resolvedZoneId, gridList, well);
              this.zoneDataLoaded.emit(well.Id);
            }
          },
          error: (err) => {
            console.error('Error fetching coordinate system data:', err);
          }
        });
      },
      error: (err) => {
        console.error('Error fetching grid coordinate system list:', err);
      }
    });
  }

  private setCoordSysArrays(region: Region, location: any, zone: any, well?: Well) {
    const group = [region.RegionName];
    const country = [location.LocationName];
    const zoneArr = [zone.ZoneName];
    if (well) {
      well.coordSysGroup = group;
      well.coordSysCountry = country;
      well.coordSysZone = zoneArr;
    }
    this.coordSysGroup = group;
    this.coordSysCountry = country;
    this.coordSysZone = zoneArr;
  }

  private populateCoordSysArraysFromGridList(projectionGridSystem: string, gridListData: Region[], well?: Well) {
    // User Defined zones are stored with CM suffix (e.g., "UD:AIRY1830:264.000")
    // but the JSON grid list has them without CM (e.g., "UD:AIRY1830"). Strip for lookup.
    let lookupId = projectionGridSystem;
    if (lookupId && lookupId.startsWith('UD:') && lookupId.split(':').length > 2) {
      lookupId = lookupId.split(':').slice(0, 2).join(':');
    }

    // Use preserved country name as a hint to disambiguate duplicate zone IDs
    const preferredLocation = well?.coordSysCountry?.[0] || this.coordSysCountry?.[0];
    let firstMatch: { region: Region, location: any, zone: any } | null = null;

    for (const region of gridListData) {
      for (const location of region.Locations) {
        const matchingZone = location.Zones.find(zone => zone.ID === lookupId);
        if (matchingZone) {
          if (preferredLocation && location.LocationName === preferredLocation) {
            // Exact match for preferred location — use immediately
            this.setCoordSysArrays(region, location, matchingZone, well);
            return;
          }
          if (!firstMatch) {
            firstMatch = { region, location, zone: matchingZone };
          }
        }
      }
    }

    if (firstMatch) {
      this.setCoordSysArrays(firstMatch.region, firstMatch.location, firstMatch.zone, well);
      return;
    }

    // UTM systems have empty Locations in the grid list, so the zone search above won't find them.
    // Match by zone ID pattern to resolve the correct RegionName (same logic as home component).
    const utmNadPattern = /^UTM(27|83)-(\d{1,2})$/i;
    const utmPattern = /^UTM-(\d{1,2})([NS])$/i;
    const utmNadMatch = projectionGridSystem.match(utmNadPattern);
    const utmMatch = projectionGridSystem.match(utmPattern);

    if (utmNadMatch) {
      const regionName = utmNadMatch[1] === '27' ? 'UTM-NAD27' : 'UTM-NAD83';
      const setArrays = (group: string[], country: string[], zoneArr: string[]) => {
        if (well) { well.coordSysGroup = group; well.coordSysCountry = country; well.coordSysZone = zoneArr; }
        this.coordSysGroup = group; this.coordSysCountry = country; this.coordSysZone = zoneArr;
      };
      setArrays([regionName], [], []);
      return;
    } else if (utmMatch) {
      const setArrays = (group: string[], country: string[], zoneArr: string[]) => {
        if (well) { well.coordSysGroup = group; well.coordSysCountry = country; well.coordSysZone = zoneArr; }
        this.coordSysGroup = group; this.coordSysCountry = country; this.coordSysZone = zoneArr;
      };
      setArrays(['Standard UTM'], [], []);
      return;
    }

    const zoneData = well?.zoneData || this.zoneData;
    if (zoneData) {
      const group = zoneData.GridTitle ? [zoneData.GridTitle] : [];
      const country = [];
      const zoneArr = projectionGridSystem ? [projectionGridSystem] : [];

      if (well) {
        well.coordSysGroup = group;
        well.coordSysCountry = country;
        well.coordSysZone = zoneArr;
      }
      this.coordSysGroup = group;
      this.coordSysCountry = country;
      this.coordSysZone = zoneArr;
    }
  }

  /**
   * Resolves zone variant to canonical zone ID.
   * Matches WPF's native CoordSys DLL variant resolution behavior.
   * @param zoneId - Zone ID that may be a variant (e.g., "AZ83-CIF")
   * @returns Canonical zone ID (e.g., "SS:IGN-LSA") or original if no mapping exists
   */
  private resolveZoneVariant(zoneId: string): string {
    const resolved = this.ZONE_VARIANT_MAPPINGS[zoneId];
    if (resolved) {
      return resolved;
    }
    return zoneId;
  }

  public findZoneDetailsInGridList(projectionGridSystem: string, gridListData: Region[], preferredLocationName?: string): { region: any, location: any, zone: any } | null {
    // Resolve zone variant before searching
    let resolvedZoneId = this.resolveZoneVariant(projectionGridSystem);

    // User Defined zones are stored with CM suffix (e.g., "UD:AIRY1830:264.000")
    // but the JSON grid list has them without CM (e.g., "UD:AIRY1830").
    // Strip the CM suffix for lookup.
    if (resolvedZoneId.startsWith('UD:') && resolvedZoneId.split(':').length > 2) {
      resolvedZoneId = resolvedZoneId.split(':').slice(0, 2).join(':');
    }

    let firstMatch: { region: any, location: any, zone: any } | null = null;

    for (const region of gridListData) {
      if (region.Locations.length === 0) {
        if (resolvedZoneId.startsWith('UTM27-') || resolvedZoneId.startsWith('UTM83-') || resolvedZoneId.startsWith('UTM-')) {
          return { region, location: '', zone: new Zone(resolvedZoneId) };
        }
        continue;
      }
      for (const location of region.Locations) {
        const matchingZone = location.Zones.find(zone => zone.ID === resolvedZoneId);
        if (matchingZone) {
          // If this matches the preferred location, return immediately
          if (preferredLocationName && location.LocationName === preferredLocationName) {
            return { region, location, zone: matchingZone };
          }
          // Otherwise store the first match as fallback
          if (!firstMatch) {
            firstMatch = { region, location, zone: matchingZone };
          }
        }
      }
    }
    return firstMatch;
  }

  public getSelectedWellData(wellId: string, onComplete?: () => void) {
    this._communicationService.getCompressedWell(wellId).pipe(
      takeUntil(this.destroy$),
      catchError(err => {
        this.errorHandeling(err);
        return EMPTY;
      })
    ).subscribe((response: ResultObject) => {
      const wellFromServer: Well = this.parseCompressedData(response.Data); // Parse the compressed data
      this.updateWellData(wellFromServer, wellId);
      this.fetchZoneDataForWell(wellFromServer);
      if (this.selectedWellDataForInternalUser?.Id === wellId) {
        this.sacredWell = _.cloneDeep(wellFromServer);
      }
      onComplete?.();
    });
  }

  private getCurrentWellIdFromUrl(): string | undefined {
    const urlParts = window.location.href.split('/').filter(Boolean);
    return urlParts.pop();
  }


  public updateWellData(wellFromServer: Well, wellId: string) {
    // Preserve zone data, coordinate system arrays, and calculated magnetic values if they exist in the current well
    let preservedZoneData = null;
    let preservedCoordSysGroup = null;
    let preservedCoordSysCountry = null;
    let preservedCoordSysZone = null;
    let preservedMagFieldStrength = null;
    let preservedMagDip = null;
    let preservedMagneticDeclination = null;

    if (this.selectedWellDataForInternalUser?.Id === wellId) {
      preservedZoneData = this.selectedWellDataForInternalUser.zoneData;
      preservedCoordSysGroup = this.selectedWellDataForInternalUser.coordSysGroup;
      preservedCoordSysCountry = this.selectedWellDataForInternalUser.coordSysCountry;
      preservedCoordSysZone = this.selectedWellDataForInternalUser.coordSysZone;
      preservedMagFieldStrength = this.selectedWellDataForInternalUser.MagFieldStrength;
      preservedMagDip = this.selectedWellDataForInternalUser.MagDip;
      preservedMagneticDeclination = this.selectedWellDataForInternalUser.MagneticDeclination;
    }

    wellFromServer.AllRawSurveys = [];
    wellFromServer.AllCorrectedSurveys = [];
    wellFromServer.AllShortSurveys = [];
    wellFromServer.AllRunNumbers = [];
    wellFromServer.AllRunNumbersWithSlNoArr = [];
    wellFromServer.AllSolutions = []

    const surveyData = this._surveyProcessingService.processAllSurveys(wellFromServer);

    wellFromServer.AllRawSurveys = surveyData.allRawSurveys;
    wellFromServer.AllCorrectedSurveys = surveyData.allCorrectedSurveys;
    wellFromServer.AllShortSurveys = surveyData.allShortSurveys;
    wellFromServer.AllRunNumbers = surveyData.allRunNumbers;
    wellFromServer.AllRunNumbers = surveyData.allRunNumbers;
    wellFromServer.AllPlanSurveys = surveyData.allPlanSurveys;
    wellFromServer.AllRunNumbersWithSlNoArr = surveyData.allRunNumbersWithSlNoArr;
    wellFromServer.TotalCorrection = this.calculateTotalCorrection(wellFromServer.Declination, wellFromServer.GridConvergence, wellFromServer.NorthReference);
    wellFromServer.AllSolutions = surveyData.allSolutions;

    // Restore preserved zone data, coordinate system arrays, and calculated magnetic values
    if (preservedZoneData) {
      wellFromServer.zoneData = preservedZoneData;
    }
    if (preservedCoordSysGroup) {
      wellFromServer.coordSysGroup = preservedCoordSysGroup;
    }
    if (preservedCoordSysCountry) {
      wellFromServer.coordSysCountry = preservedCoordSysCountry;
    }
    if (preservedCoordSysZone) {
      wellFromServer.coordSysZone = preservedCoordSysZone;
    }
    if (preservedMagFieldStrength !== null && preservedMagFieldStrength !== undefined) {
      wellFromServer.MagFieldStrength = preservedMagFieldStrength;
    }
    if (preservedMagDip !== null && preservedMagDip !== undefined) {
      wellFromServer.MagDip = preservedMagDip;
    }
    if (preservedMagneticDeclination !== null && preservedMagneticDeclination !== undefined) {
      wellFromServer.MagneticDeclination = preservedMagneticDeclination;
    }

    this.chart_helper.addChartsData(wellFromServer, this.selectedKeys, this.seriesSelctedParentKeys);
    wellFromServer.AllChartData = this.chart_helper.getDataSeries();
    // Store series selection data in well object to prevent race conditions
    wellFromServer.AllSeriesSelectionData = this.chart_helper.getSeriesSelectionData();
    this.updateSelectedUncompressedData(wellFromServer);
    this.updateInternalWellList(wellFromServer, wellId);
    if (this.selectedWellDataForInternalUser && this.selectedWellDataForInternalUser.Id == wellId) {
      const runs = wellFromServer.Runs;
      if (runs && runs.length > 0) {
        const matchingRun = runs.find(r => r.Id === this.selectedRun?.Id);
        if (matchingRun) {
          this.selectedRun = matchingRun;
          const matchingSolution = matchingRun.Solutions?.find(s => s.Id === this.selectedSolution?.Id);
          this.selectedSolution = matchingSolution ||
            (matchingRun.Solutions?.length > 0 ? matchingRun.Solutions[matchingRun.Solutions.length - 1] : null);
        } else {
          this.selectedRun = runs[runs.length - 1];
          if (this.selectedRun.Solutions && this.selectedRun.Solutions.length > 0) {
            this.selectedSolution = this.selectedRun.Solutions[this.selectedRun.Solutions.length - 1];
          }
        }
      } else {
        // New well or well with no runs — clear stale selections
        this.selectedRun = null;
        this.selectedSolution = null;
      }
      this.isChartDataUpdated.emit(true)
      this.isSurveyUpdated.emit(true)
      this.isRunNumberUpdated.emit(true)
      this.isSolutionUpdated.emit(true)
      this.isUncertaintySectionUpdated.emit(true)
    }
  }

  private updateSelectedUncompressedData(wellFromServer: Well) {
    const index = this.selectedUncompressedData.findIndex(x => x.Id === wellFromServer.Id);
    if (index > -1) {
      // Preserve the current isActiveWell state, zone data, and calculated magnetic values
      const wasActive = this.selectedUncompressedData[index].isActiveWell;
      const preservedZoneData = this.selectedUncompressedData[index].zoneData;
      const preservedCoordSysGroup = this.selectedUncompressedData[index].coordSysGroup;
      const preservedCoordSysCountry = this.selectedUncompressedData[index].coordSysCountry;
      const preservedCoordSysZone = this.selectedUncompressedData[index].coordSysZone;
      const preservedMagFieldStrength = this.selectedUncompressedData[index].MagFieldStrength;
      const preservedMagDip = this.selectedUncompressedData[index].MagDip;
      const preservedMagneticDeclination = this.selectedUncompressedData[index].MagneticDeclination;
      // Preserve UI filter state to prevent reset during data refresh
      const preservedSelectedRunNumber = this.selectedUncompressedData[index].selectedRunNumber;
      const preservedSelectedSurveyCategory = this.selectedUncompressedData[index].selectedSurveyCategory;
      const preservedSelectedOriginalCategory = this.selectedUncompressedData[index].selectedOriginalCategory;

      this.selectedUncompressedData[index] = wellFromServer;
      this.selectedUncompressedData[index].isActiveWell = wasActive;

      // Restore zone data if it existed
      if (preservedZoneData) {
        this.selectedUncompressedData[index].zoneData = preservedZoneData;
      }
      if (preservedCoordSysGroup) {
        this.selectedUncompressedData[index].coordSysGroup = preservedCoordSysGroup;
      }
      if (preservedCoordSysCountry) {
        this.selectedUncompressedData[index].coordSysCountry = preservedCoordSysCountry;
      }
      if (preservedCoordSysZone) {
        this.selectedUncompressedData[index].coordSysZone = preservedCoordSysZone;
      }
      // Restore calculated magnetic values if they existed
      if (preservedMagFieldStrength !== null && preservedMagFieldStrength !== undefined) {
        this.selectedUncompressedData[index].MagFieldStrength = preservedMagFieldStrength;
      }
      if (preservedMagDip !== null && preservedMagDip !== undefined) {
        this.selectedUncompressedData[index].MagDip = preservedMagDip;
      }
      if (preservedMagneticDeclination !== null && preservedMagneticDeclination !== undefined) {
        this.selectedUncompressedData[index].MagneticDeclination = preservedMagneticDeclination;
      }
      // Restore UI filter state if it existed, or use sharedSelectedRunNumber as fallback
      if (preservedSelectedRunNumber !== null && preservedSelectedRunNumber !== undefined) {
        this.selectedUncompressedData[index].selectedRunNumber = preservedSelectedRunNumber;
      } else if (this.sharedSelectedRunNumber && this.sharedSelectedRunNumber !== 'All') {
        // Fallback to sharedSelectedRunNumber if preserved value is missing
        this.selectedUncompressedData[index].selectedRunNumber = this.sharedSelectedRunNumber;
      }
      if (preservedSelectedSurveyCategory !== null && preservedSelectedSurveyCategory !== undefined) {
        this.selectedUncompressedData[index].selectedSurveyCategory = preservedSelectedSurveyCategory;
      }
      if (preservedSelectedOriginalCategory !== null && preservedSelectedOriginalCategory !== undefined) {
        this.selectedUncompressedData[index].selectedOriginalCategory = preservedSelectedOriginalCategory;
      }
    }
  }


  private updateInternalWellList(wellFromServer: Well, wellId: string) {
    const internalIndex = this.internalWellListArr.findIndex(x => x.Id === wellId);
    if (internalIndex > -1) {
      // Preserve the current isActiveWell state, zone data, calculated magnetic values, AND dashboard state
      const wasActive = this.internalWellListArr[internalIndex].isActiveWell;
      const preservedDashboardState = this.internalWellListArr[internalIndex].isAddToDashboardBtnDisable;
      const preservedZoneData = this.internalWellListArr[internalIndex].zoneData;
      const preservedCoordSysGroup = this.internalWellListArr[internalIndex].coordSysGroup;
      const preservedCoordSysCountry = this.internalWellListArr[internalIndex].coordSysCountry;
      const preservedCoordSysZone = this.internalWellListArr[internalIndex].coordSysZone;
      const preservedMagFieldStrength = this.internalWellListArr[internalIndex].MagFieldStrength;
      const preservedMagDip = this.internalWellListArr[internalIndex].MagDip;
      const preservedMagneticDeclination = this.internalWellListArr[internalIndex].MagneticDeclination;
      // Preserve UI filter state to prevent reset during data refresh
      const preservedSelectedRunNumber = this.internalWellListArr[internalIndex].selectedRunNumber;
      const preservedSelectedSurveyCategory = this.internalWellListArr[internalIndex].selectedSurveyCategory;
      const preservedSelectedOriginalCategory = this.internalWellListArr[internalIndex].selectedOriginalCategory;
      // Preserve last-known IFS status so the dashboard card doesn't flash NA during a reload/save.
      const preservedIfsStatus = this.internalWellListArr[internalIndex].IfsStatus;

      this.internalWellListArr[internalIndex] = wellFromServer;
      this.updateNewSurveyCount(this.internalWellListArr[internalIndex]);
      this.internalWellListArr[internalIndex].isAddToDashboardBtnDisable = preservedDashboardState;
      this.internalWellListArr[internalIndex].isActiveWell = wasActive;
      this.internalWellListArr[internalIndex].IfsStatus = preservedIfsStatus ?? wellFromServer.IfsStatus;

      // Restore zone data if it existed
      if (preservedZoneData) {
        this.internalWellListArr[internalIndex].zoneData = preservedZoneData;
      }
      if (preservedCoordSysGroup) {
        this.internalWellListArr[internalIndex].coordSysGroup = preservedCoordSysGroup;
      }
      if (preservedCoordSysCountry) {
        this.internalWellListArr[internalIndex].coordSysCountry = preservedCoordSysCountry;
      }
      if (preservedCoordSysZone) {
        this.internalWellListArr[internalIndex].coordSysZone = preservedCoordSysZone;
      }
      // Restore calculated magnetic values if they existed
      if (preservedMagFieldStrength !== null && preservedMagFieldStrength !== undefined) {
        this.internalWellListArr[internalIndex].MagFieldStrength = preservedMagFieldStrength;
      }
      if (preservedMagDip !== null && preservedMagDip !== undefined) {
        this.internalWellListArr[internalIndex].MagDip = preservedMagDip;
      }
      if (preservedMagneticDeclination !== null && preservedMagneticDeclination !== undefined) {
        this.internalWellListArr[internalIndex].MagneticDeclination = preservedMagneticDeclination;
      }
      // Restore UI filter state if it existed, or use sharedSelectedRunNumber as fallback
      if (preservedSelectedRunNumber !== null && preservedSelectedRunNumber !== undefined) {
        this.internalWellListArr[internalIndex].selectedRunNumber = preservedSelectedRunNumber;
      } else if (this.sharedSelectedRunNumber && this.sharedSelectedRunNumber !== 'All') {
        // Fallback to sharedSelectedRunNumber if preserved value is missing
        this.internalWellListArr[internalIndex].selectedRunNumber = this.sharedSelectedRunNumber;
      }
      if (preservedSelectedSurveyCategory !== null && preservedSelectedSurveyCategory !== undefined) {
        this.internalWellListArr[internalIndex].selectedSurveyCategory = preservedSelectedSurveyCategory;
      }
      if (preservedSelectedOriginalCategory !== null && preservedSelectedOriginalCategory !== undefined) {
        this.internalWellListArr[internalIndex].selectedOriginalCategory = preservedSelectedOriginalCategory;
      }

      const currentWellId = this.getCurrentWellIdFromUrl();
      // Also apply on the IFS tab route (ifs/:wellId) - without this, a live well refresh (e.g. a
      // new Run created via InSite/Agent) never reaches selectedWellDataForInternalUser while the
      // IFS tab is open, so its Run dropdown stays stale until the user leaves and reopens the tab.
      if (currentWellId === wellId && (window.location.href.includes('well-details') || window.location.href.includes('open-well') || window.location.href.includes('/ifs/'))) {
        const selectedWellIndex = this.internalWellListArr.findIndex(x => x.Id === currentWellId);
        this.selectedWellDataForInternalUser = wellFromServer;
        // CRITICAL: Preserve selectedRunNumber on selectedWellDataForInternalUser reference
        if (this.internalWellListArr[internalIndex].selectedRunNumber) {
          this.selectedWellDataForInternalUser.selectedRunNumber = this.internalWellListArr[internalIndex].selectedRunNumber;
        }
        this.selectedWellDataForInternalUser.isActiveWell = true;
        this.selectedWellDataForInternalUser.isWellUpdated = false;
        this.internalWellListArr[selectedWellIndex].isActiveWell = true;
      }

      // Notify the home component well list to refresh its display.
      // Without this the home page filteredWellList stays stale after a real-time SignalR push
      // because wellListUpdated is only emitted on initial load, not on per-well updates.
      this.wellListUpdated.emit(true);
    }
  }

  public wellModifiedStatus(wellId: string, status: boolean) {
    const internalIndex = this.internalWellListArr.findIndex(x => x.Id === wellId);
    if (internalIndex > -1) {
      this.internalWellListArr[internalIndex].isWellUpdated = status;
    }

    if (wellId === this.selectedWellDataForInternalUser.Id) {
      this.selectedWellDataForInternalUser.isWellUpdated = status;
    }
  }

  /**
   * Discard all changes and reset well to last saved state (sacredWell)
   * PRODUCTION-SAFE: Properly restores well with charts and processed surveys
   */
  public discardWellChanges(): void {
    if (!this.selectedWellDataForInternalUser || !this.sacredWell) {
      return;
    }

    const wellId = this.selectedWellDataForInternalUser.Id;
    const wellName = this.selectedWellDataForInternalUser.Name;

    try {
      // CRITICAL: Deep clone sacredWell to restore original state
      const restoredWell = _.cloneDeep(this.sacredWell);

      // PRODUCTION-SAFE: Call updateWellData to ensure surveys/charts are properly processed
      // This regenerates AllRawSurveys, AllCorrectedSurveys, AllChartData, etc.
      this.updateWellData(restoredWell, wellId);

      // Update selectedWellDataForInternalUser reference
      // Note: updateInternalWellList already updates this.selectedWellDataForInternalUser
      // if the current URL matches the wellId

      // Clear dirty flag
      this.wellModifiedStatus(wellId, false);

      // Restore unit system state and notify subscribers only if the unit system actually changed
      // Compare against BehaviorSubject value (what subscribers actually have), not currentUnitSystem
      // because handleUnitSystemChange emits to BehaviorSubject without updating currentUnitSystem
      if (this.unitSystemChanged.getValue() !== restoredWell.UnitSystem) {
        this.currentUnitSystem = restoredWell.UnitSystem;
        this.unitSystemChanged.next(restoredWell.UnitSystem);
      }

      // Emit all UI update events to refresh components
      // These are emitted by updateWellData already, but we emit again to ensure UI catches them
      this.isWaypointUpdated.emit(true);
      this.isUncertaintyUpdated.emit(true);

      this._notification.success('Changes Discarded', `All changes to Well '${wellName}' have been discarded.`);
    } catch (error) {
      console.error('Error discarding well changes:', error);
      this._notification.error('Discard Failed', `Failed to discard changes to Well '${wellName}'. Please try again.`);
    }
  }

  /**
   * Check if current well can be saved (validation check)
   * Returns validation result with errors if any
   */
  public checkWellValidation(): { isValid: boolean; errorMessage: string } {
    if (!this.selectedWellDataForInternalUser) {
      return { isValid: true, errorMessage: '' };
    }

    const canEdit = this.selectedWellDataForInternalUser.LockedBy?.toLowerCase() === this._authService.userInfo?.email?.toLowerCase();
    const validation = this._wellValidationService.isWellValidToSave(
      this.selectedWellDataForInternalUser,
      true,
      canEdit
    );

    return {
      isValid: validation.isValidToSave,
      errorMessage: validation.errorMessage
    };
  }

  /**
   * Show navigation confirmation modal with validation check
   * Returns a Promise that resolves to true if navigation should proceed, false otherwise
   */
  public async showNavigationModal(): Promise<boolean> {
    if (!this.selectedWellDataForInternalUser?.isWellUpdated) {
      return true; // No changes, allow navigation
    }

    // Prevent duplicate modals from rapid clicks — return the existing Promise if a modal is already open
    if (this._navigationModalPromise) {
      return this._navigationModalPromise;
    }

    const wellName = this.selectedWellDataForInternalUser.Name;
    const validation = this.checkWellValidation();

    this._navigationModalPromise = new Promise<boolean>((resolve) => {
      const isBasicUser = this._mxsAuthorizationService.getCurrentUserAuthRole() === 'Basic';

      if (isBasicUser) {
        // Basic license - cannot save, show Discard only
        const modal = this.modelService.create({
          nzTitle: 'Discard Changes?',
          nzContent: `<p>Basic license does not allow saving changes.</p><p>Changes made to Well '${wellName}' will be discarded.</p>`,
          nzFooter: [
            {
              label: 'Discard',
              type: 'primary',
              danger: true,
              onClick: () => {
                modal.destroy();
                this.discardWellChanges();
                resolve(true);
              }
            }
          ],
          nzClosable: false,
          nzMaskClosable: false
        });
      } else if (validation.isValid) {
        // Well is VALID - show 3-button modal: Save, Discard, Cancel
        const modal = this.modelService.create({
          nzTitle: 'Save Changes?',
          nzContent: `Do you want to save the changes made to Well '${wellName}'?`,
          nzFooter: [
            {
              label: 'Save',
              type: 'primary',
              onClick: () => {
                modal.destroy();
                // Wait for save to complete before navigating
                this.isWellSaved.pipe(
                  first(saved => saved === true)
                ).subscribe(() => {
                  resolve(true);
                });
                this.saveWell();
              }
            },
            {
              label: 'Discard',
              onClick: () => {
                modal.destroy();
                this.discardWellChanges();
                resolve(true);
              }
            },
            {
              label: 'Cancel',
              onClick: () => {
                modal.destroy();
                resolve(false);
              }
            }
          ],
          nzClosable: false,
          nzMaskClosable: false
        });
      } else {
        // Well is INVALID - show 2-button modal: Discard, Stay (no Save option)
        const modal = this.modelService.create({
          nzTitle: 'Validation Errors',
          nzContent: `<p>Well '${wellName}' has validation errors and cannot be saved:</p><p style="color: red; margin-top: 10px;">${validation.errorMessage.replace(/\n/g, '<br/>')}</p><p style="margin-top: 10px;">Do you want to discard your changes?</p>`,
          nzFooter: [
            {
              label: 'Discard Changes',
              type: 'primary',
              danger: true,
              onClick: () => {
                modal.destroy();
                this.discardWellChanges();
                resolve(true);
              }
            },
            {
              label: 'Stay and Fix',
              onClick: () => {
                modal.destroy();
                resolve(false);
              }
            }
          ],
          nzClosable: false,
          nzMaskClosable: false,
          nzWidth: 600
        });
      }
    });

    // Clear the guard when the modal resolves (user made a choice)
    this._navigationModalPromise.finally(() => {
      this._navigationModalPromise = null;
    });

    return this._navigationModalPromise;
  }


  public async addWellToDashboard(wells: any[]) {
    if (wells.length === 0) return;

    // Fetch the current well ID from the URL
    const wellIdFromUrl = this.getCurrentWellIdFromUrl();
    let prioritizedWell = null;

    // Check if the URL contains a specific well ID and prioritize it
    if (wellIdFromUrl && window.location.href.includes('well-details')) {
      prioritizedWell = wells.find(well => well.Id === wellIdFromUrl);
      if (prioritizedWell) {
        await this.addWellToDashboardProcess(prioritizedWell, wells.indexOf(prioritizedWell));
      }
    }

    for (const [index, wellData] of wells.entries()) {
      if (prioritizedWell && wellData.Id === prioritizedWell.Id) continue;
      await this.addWellToDashboardProcess(wellData, index);
    }
  }

  private async addWellToDashboardProcess(wellData: any, index: number) {
    if (await this.handleExistingWell(wellData)) return;
    const existingWellIndex = this.internalWellListArr.findIndex(item => item.Id === wellData.Id);
    if (existingWellIndex !== -1 && this.internalWellListArr[existingWellIndex].isAddToDashboardBtnDisable) {
      return;
    }

    if (!wellData.isAddToDashboardBtnDisable) {
      loadingServiceShow(1, 'addwellbtn', true, 'Adding Well To Dashboard');

      try {
        if (existingWellIndex == -1) {
          return;
        }
        const wellFromServer = await this.fetchAndProcessWellData(wellData.Id);
        this.addWellToDashboardList(wellFromServer, index);
        this.handleWellSelection(wellFromServer, index);
        this.emitDashboardUpdate();
        this.internalUserdashboardCardCount++;
        if (!this.router.url.includes('well-details')) {
          const displayName = (wellFromServer && (wellFromServer.Name)) || wellData.Name || wellData.WellName || '';
          this.showSuccessNotification(`'${displayName}' &nbsp; Well Added To Dashboard Successfully`);
        }

        const storageId = (wellFromServer && wellFromServer.Id) || wellData.Id;
        const storageName = (wellFromServer && (wellFromServer.Name)) || wellData.Name || wellData.WellName || '';
        this.updateLocalStorage(storageId, storageName, true);
      } catch (error) {
        // Clean up inaccessible wells
        this.updateLocalStorage(wellData.Id, wellData.Name || '', false);
      } finally {
        loadingServiceHide('addwellbtn');
      }
    } else {
      this.showErrorNotification(wellData.Name);
    }
  }

  private async handleExistingWell(wellData: any): Promise<boolean> {
    const existingWellIndex = this.internalWellListArr.findIndex(item => item.Id === wellData.Id);

    if (existingWellIndex !== -1 && this.internalWellListArr[existingWellIndex].isAddToDashboardBtnDisable) {
      this.showErrorNotification(`'${wellData.Name || ''}' &nbsp; Well already exist.`);
      return true;
    }

    return false;
  }

  private async fetchAndProcessWellData(wellId: string): Promise<Well> {
    const response: any = await this._communicationService.getCompressedWell(wellId).toPromise();
    const wellFromServer: Well = this.parseCompressedData(response.Data);
    const surveyData = this._surveyProcessingService.processAllSurveys(wellFromServer);
    wellFromServer.AllRawSurveys = surveyData.allRawSurveys;
    wellFromServer.AllPlanSurveys = surveyData.allPlanSurveys;
    wellFromServer.AllCorrectedSurveys = surveyData.allCorrectedSurveys;
    wellFromServer.AllShortSurveys = surveyData.allShortSurveys;
    wellFromServer.AllRunNumbers = surveyData.allRunNumbers;
    wellFromServer.AllRunNumbersWithSlNoArr = surveyData.allRunNumbersWithSlNoArr;
    wellFromServer.AllSolutions = surveyData.allSolutions;
    wellFromServer.TotalCorrection = this.calculateTotalCorrection(wellFromServer.Declination, wellFromServer.GridConvergence, wellFromServer.NorthReference);
    this.chart_helper.addChartsData(wellFromServer, this.selectedKeys, this.seriesSelctedParentKeys);
    wellFromServer.AllChartData = this.chart_helper.getDataSeries();
    wellFromServer.isAddToDashboardBtnDisable = true;
    return wellFromServer;
  }

  private addWellToDashboardList(well: Well, index: number): void {
    const existingWellIndex = this.internalWellListArr.findIndex(item => item.Id === well.Id);
    if (existingWellIndex === -1) {
      this.internalWellListArr.push(well);
    } else {
      // Preserve the already-known IFS status so the card doesn't flash NA before the refresh.
      well.IfsStatus = this.internalWellListArr[existingWellIndex].IfsStatus ?? well.IfsStatus;
      this.internalWellListArr[existingWellIndex] = well;
    }

    const selectedIndex = this.selectedUncompressedData.findIndex(item => item.Id === well.Id);
    if (selectedIndex > -1) {
      this.selectedUncompressedData[selectedIndex] = well;
    } else {
      this.selectedUncompressedData.push(well);
    }

    this.filteredWellList = [...this.internalWellListArr];
    this._signalRService.pinWell([well.Id]);
    this.dashboardCollapsePanelStatus = true;
    // A freshly pinned well object has no IFS status yet; fetch it.
    this.loadIfsStatuses();
  }

  private async handleWellSelection(well: Well, index: number) {
    this.GetWellsData();
    const wellId = await this.getCurrentWellIdFromUrl();
    let wellIndex = this.internalWellListArr.findIndex(x => x.Id == wellId)
    let UncompressedWellIndex = this.selectedUncompressedData.findIndex(x => x.Id == wellId)
    if (wellIndex > -1) {
      this.internalWellListArr[wellIndex].isActiveWell = true
    }

    if (UncompressedWellIndex > -1) {
      this.selectedUncompressedData[UncompressedWellIndex].isActiveWell = true
    }

    const wellWaypoints = this.selectedUncompressedData[UncompressedWellIndex]?.Waypoints || well.Waypoints;
    const mfmWaypoints = wellWaypoints?.filter(
      w => w.Type === MxSWaypointTypeEnum.MFM && !w.Deleted
    ).sort((a, b) => Number(a.StartDepth || 0) - Number(b.StartDepth || 0));
    if (mfmWaypoints && mfmWaypoints.length > 0) {
      const lastMfmWaypoint = mfmWaypoints[mfmWaypoints.length - 1];
      this.selectedWaypoint = lastMfmWaypoint;
      this.selectedWaypointSubject?.next({
        selectedWaypoint: lastMfmWaypoint,
        selectedProperty: '',
      });
    }
    if (window.location.href.includes('well-details') && wellId === well.Id) {
      this.selectedWellDataForInternalUser = this.selectedUncompressedData[index];
      this.selecteWellDetails(wellId);
    }
  }

  private emitDashboardUpdate(): void {
    this.isWellAddedOrRemovedFromDashboard.emit(true);
    this.markRecentlyUpdatedWells();
    this.sortWellsByLastEditedTime();
  }

  public routeToExistingWellIfWellDetailsOpened() {
    const currentWellId = this.router.url.split('/').pop();
    if (currentWellId) {
      this.selecteWellDetails(currentWellId);
      this.router.navigateByUrl('/well-details/' + currentWellId);

    }
    // this.selectedWellDataForInternalUser.isActiveWell = true
  }

  public removeWellFromDashboard(wellData: Well) {
    // CRITICAL FIX: Check if we're removing a DIFFERENT well than the currently selected one
    const isRemovingDifferentWell = this.selectedWellDataForInternalUser &&
      this.selectedWellDataForInternalUser.Id !== wellData.Id;

    // If removing a different well, just unpin it without any save prompts
    if (isRemovingDifferentWell) {
      this.unpinWell(wellData);
      return;
    }

    // CRITICAL: If removing the currently selected well with unsaved changes, prompt first
    // We must do this BEFORE unpinning because unpinning triggers navigation which can change selectedWellDataForInternalUser
    if (wellData.Id === this.selectedWellDataForInternalUser?.Id &&
      this.selectedWellDataForInternalUser?.isWellUpdated) {

      const isBasicUser = this._mxsAuthorizationService.getCurrentUserAuthRole() === 'Basic';

      if (isBasicUser) {
        // Basic license cannot save — discard changes and proceed with unpin
        this.selectedWellDataForInternalUser = this.sacredWell;
        this.updateWellData(this.sacredWell, this.sacredWell.Id);
      } else {
        const confirmed = confirm(`Do you want to save the changes made to Well '${wellData.Name}' data?`);

        if (confirmed) {
          // Save first, then unpin after save completes
          this.isWellSaved.pipe(
            first(saved => saved === true)
          ).subscribe(() => {
            this.proceedWithUnpin(wellData);
          });
          this.saveWell();
          return;
        } else {
          // Reset to sacred well to discard changes
          this.selectedWellDataForInternalUser = this.sacredWell;
          this.updateWellData(this.sacredWell, this.sacredWell.Id);
        }
      }
    }

    // Proceed with normal unpin flow
    this.proceedWithUnpin(wellData);
  }

  private proceedWithUnpin(wellData: Well) {
    const canEdit = wellData && wellData.Locked && wellData.LockedBy &&
      wellData.LockedBy.toLowerCase() === this._authService.userInfo?.email?.toLowerCase();

    if (canEdit && wellData.ASAMode === MxSASAModeEnum.Live) {
      this.modelService.confirm({
        nzTitle: `Max Survey`,
        nzContent: `Well is in live mode , Are you sure do you want to unpin the well?`,
        nzOkText: 'No',
        nzCancelText: 'Yes',
        nzOkType: 'default',
        nzAutofocus: 'cancel',
        nzOnOk: () => {
        },
        nzOnCancel: async () => {
          await this.resetASASessionAndUnpin(wellData);
        }
      });
    } else {
      this.unpinWell(wellData);
    }
  }

  private async resetASASessionAndUnpin(wellData: Well): Promise<void> {
    const asaResetPayload = {
      Well: null,
      ASASessionCount: wellData.ASASessionCount,
      ASAMode: MxSASAModeEnum.OFF,
      WellId: wellData.Id,
      NewClient: true
    };

    const jsonString = JSON.stringify(asaResetPayload);
    const zipped = pako.gzip(jsonString);
    const formData = new FormData();
    formData.append('asaReset', new Blob([zipped]));

    try {
      const response: any = await this._communicationService.resetASASession(formData).toPromise();
      if (response && response.Success) {
        this.unpinWell(wellData);
      } else {
        console.error('ASA Session reset failed', response);
        this.modelService.error({
          nzTitle: 'Max Survey',
          nzContent: 'Failed to reset ASA session. Please try again.'
        });
      }
    } catch (err) {
      console.error('Failed to reset ASA session:', err);
      this.modelService.error({
        nzTitle: 'Max Survey',
        nzContent: 'Failed to reset ASA session. Please try again.'
      });
    }
  }

  private unpinWell(wellData: Well) {

    if (!wellData) {
      return;
    }

    // Clear any running status interval for this well
    if (this.lastSurveyStatusIntervals.has(wellData.Id)) {
      clearInterval(this.lastSurveyStatusIntervals.get(wellData.Id));
      this.lastSurveyStatusIntervals.delete(wellData.Id);
    }

    this._signalRService.unPinWell(wellData.Id);
    if (this.selectedWellDataForInternalUser !== null && this.selectedWellDataForInternalUser?.Id === wellData?.Id) {
      this.selectedMultiWellCount = 0;
    }
    let i = this.internalWellListArr.findIndex(x => x.Id === wellData.Id);
    if (i > -1) {
      this.internalWellListArr[i].isAddToDashboardBtnDisable = false;
      this.internalUserdashboardCardCount--;
      this.internalWellListArr = [...this.internalWellListArr];
      this.filteredWellList = [...this.internalWellListArr];
      this.isWellAddedOrRemovedFromDashboard.emit(true);
    }
    
    this.updateLocalStorage(wellData.Id, wellData.Name, false);
    
    let j = this.selectedUncompressedData.findIndex(x => x.Id === wellData.Id);
    if (j > -1) {
      this.selectedUncompressedData.splice(j, 1);
    }
    const currentWellId = this.router.url.split('/').pop();
    if (currentWellId === wellData.Id) {
      // If in standalone well window (opened via open-well route), close the tab
      if (this.isStandaloneWellWindow) {
        window.close();
      } else {
        this.router.navigate(['/home']);
      }
    }

    setTimeout(() => {
      this.internalWellListArr = [...this.internalWellListArr];
      this.filteredWellList = [...this.internalWellListArr];

      const remainingDashboardWells = this.internalWellListArr.filter(well => well.isAddToDashboardBtnDisable);

      // Only auto-select if the removed well was the currently selected well
      if (remainingDashboardWells && remainingDashboardWells.length > 0 &&
        this.selectedWellDataForInternalUser?.Id === wellData.Id) {

        // Clear active state from all wells first
        this.internalWellListArr.forEach(well => well.isActiveWell = false);

        // Find the position of the removed well in the original list
        const originalWellIndex = this.internalWellListArr.findIndex(well => well.Id === wellData.Id);
        let wellToSelect = null;
        const listOfPinnedWells = JSON.parse(localStorage.getItem('listOfPinnedWells')) || [];

        // Try to select the first well that was originally added (from localStorage order)
        for (const pinnedWell of listOfPinnedWells) {
          const foundWell = remainingDashboardWells.find(w => w.Id == pinnedWell.Id);
          if (foundWell) {
            wellToSelect = foundWell;
            break; // Select the first one found (initially added well)
          }
        }
        if (!wellToSelect) {
          wellToSelect = remainingDashboardWells[0];
        }

        if (wellToSelect) {
          wellToSelect.isActiveWell = true;
          this.userSelectedWells = [wellToSelect];
          this.selectedWellDataForInternalUser = wellToSelect;
          this.activeWell = true;

        }

        // Trigger dashboard update
        this.isWellAddedOrRemovedFromDashboard.emit(true);
      } else if (remainingDashboardWells.length === 0) {
        // No wells left on dashboard, clear selections
        this.userSelectedWells = [];
        this.selectedWellDataForInternalUser = null;
        this.activeWell = false;  // Clear global active well flag
        this.isWellAddedOrRemovedFromDashboard.emit(true);
      }
    }, 200);

    this._notification.success('', `'${wellData.Name ? wellData.Name : ''}' &nbsp; Well Removed From Dashboard Successfully`, {
      nzClass: 'notification-class',
      nzPlacement: 'topRight',
      nzDuration: 2000,
    });
  }

  public updateLocalStorage(wellId: number, wellName: string, add: boolean) {
    let listOfPinnedWells: { Id: number, Name: string, ShowActive: boolean }[] = JSON.parse(localStorage.getItem('listOfPinnedWells')) || [];
    
    if (add) {
      if (!listOfPinnedWells.some(well => well.Id === wellId)) {
        listOfPinnedWells.push({ Id: wellId, Name: wellName, ShowActive: true });
      }
    } else {
      listOfPinnedWells = listOfPinnedWells.filter(well => well.Id !== wellId);
    }

    // Update both localStorage keys
    try {
      localStorage.setItem('listOfPinnedWells', JSON.stringify(listOfPinnedWells));
      const mxsState = JSON.parse(localStorage.getItem('mxs_user_state') || '{}');
      mxsState.listOfPinnedWells = listOfPinnedWells;
      localStorage.setItem('mxs_user_state', JSON.stringify(mxsState));
    } catch (e) {}

    // Immediate DB save for pin/unpin
    const email = this._authService.userInfo?.email;
    if (email) {
      this._userStateService.saveGlobalState(email, { listOfPinnedWells } as any);
      this._userStateService.flushPendingSaves();
    }
  }

  private loadPinnedWellsFromLocalStorage() {
    // Use DB as source of truth for cross-browser sync
    const cached = this._userStateService.getCachedGlobalSettings();
    if (cached) {
      this.restorePinnedWellsFromCache(cached);
    } else {
      this._userStateService.stateLoaded$.pipe(take(1)).subscribe(() => {
        const dbCached = this._userStateService.getCachedGlobalSettings();
        if (dbCached) {
          this.restorePinnedWellsFromCache(dbCached);
        } else {
          // Fallback to localStorage for new users
          const localPinned = JSON.parse(localStorage.getItem('listOfPinnedWells') || '[]');
          if (localPinned.length > 0) {
            this.addWellToDashboard(localPinned);
          }
        }
      });
    }
  }

  private restorePinnedWellsFromCache(cached: any) {
    const dbPinned = cached?.['listOfPinnedWells'];
    if (dbPinned?.length > 0) {
      // Sync both localStorage keys
      try { 
        localStorage.setItem('listOfPinnedWells', JSON.stringify(dbPinned)); 
        const mxsState = JSON.parse(localStorage.getItem('mxs_user_state') || '{}');
        mxsState.listOfPinnedWells = dbPinned;
        localStorage.setItem('mxs_user_state', JSON.stringify(mxsState));
      } catch (e) {}
      this.addWellToDashboard(dbPinned);
    } else {
      // Clear stale localStorage data
      try {
        localStorage.removeItem('listOfPinnedWells');
        const mxsState = JSON.parse(localStorage.getItem('mxs_user_state') || '{}');
        delete mxsState.listOfPinnedWells;
        localStorage.setItem('mxs_user_state', JSON.stringify(mxsState));
      } catch (e) {}
    }
  }

  public addSurveysToWorkbench(rawSurvey: Array<RawSurvey>, tabIndex: number, isPlanSurveys: boolean): void {
    // Safety-net resync: ensure every selected raw survey points at the CURRENT
    // solution for its run when one exists. The workbench launch resolves the
    // solution from AllSolutions via SolutionId, so a stale id after a
    // delete/re-add cycle would open the workbench with empty data.
    // IMPORTANT: only update when a matching solution is found. Setting
    // SolutionId to null here would create a phantom save diff and trigger an
    // EF optimistic-concurrency exception on the next save (RawSurvey.SolutionId
    // is serialized in the save payload).
    if (!isPlanSurveys && Array.isArray(rawSurvey)) {
      rawSurvey.forEach(rs => {
        const matched = this.findSolutionForRawSurveyDynamic(rs);
        if (matched && rs.SolutionId !== matched.Id) {
          rs.SolutionId = matched.Id;
          rs.Solution = matched;
          if (rs.CorrectedSurvey) rs.CorrectedSurvey.Solution = matched;
        }
      });
    }

    if (rawSurvey.length === 0) {
      this.modelService.error({
        nzTitle: `No Surveys Selected`,
        nzContent: `Please select surveys before proceeding.`,
        nzOkText: 'OK',
        nzCancelText: null,
        nzOnOk: () => {
          return;
        }
      });
      return;
    }

    // Check for missing solution
    if (!this.selectedWellDataForInternalUser?.AllSolutions || this.selectedWellDataForInternalUser.AllSolutions.length === 0) {
      this.modelService.error({
        nzTitle: 'Missing Solution',
        nzContent: 'Unable to launch workbench since surveys have no corresponding solution.',
        nzOkText: 'OK',
        nzCancelText: null,
        nzOnOk: () => {
          return;
        }
      });
      return;
    }

    if (isPlanSurveys) {
      this.selectedSurveys = rawSurvey;
    } else {
      let referenceSurveys: RawSurvey[] = [];
      if (rawSurvey.length === 1) {
        const selectedSurvey = rawSurvey[0];
        const runNumber = selectedSurvey.Run?.RunNumber;
        const selectedDepth = selectedSurvey.Depth;

        if (runNumber) {
          referenceSurveys = this.selectedWellDataForInternalUser.AllRawSurveys
            ?.filter(survey =>
              survey.Run?.RunNumber === runNumber &&
              survey.Depth <= selectedDepth &&
              survey.CorrectedSurvey !== null &&
              survey.CorrectedSurvey !== undefined
            )
            .sort((a, b) => {
              if (a.Depth !== b.Depth) {
                return a.Depth - b.Depth;
              }
              return new Date(a.DateTime).getTime() - new Date(b.DateTime).getTime();
            }) || [];
          if (!referenceSurveys.some(rs => rs.Id === selectedSurvey.Id)) {
            referenceSurveys.push(selectedSurvey);
          }
        } else {
          referenceSurveys = [selectedSurvey];
        }
      } else {
        const sortedSurveys = [...rawSurvey].sort((a, b) => {
          if (a.Depth !== b.Depth) return a.Depth - b.Depth;
          return new Date(a.DateTime).getTime() - new Date(b.DateTime).getTime();
        });
        const lastSurvey = sortedSurveys[sortedSurveys.length - 1];
        const lastRunNumber = lastSurvey.Run?.RunNumber;

        if (lastRunNumber == null) {
          referenceSurveys = rawSurvey;
        } else {
          // Filter to only surveys from the last run
          referenceSurveys = rawSurvey.filter(survey =>
            survey.Run?.RunNumber === lastRunNumber
          );
        }
      }

      const fullSurveys = referenceSurveys.filter(survey => !this.isShortSurvey(survey));

      // WPF parity (CheckNecessaryCorrectedSurveysExisted):
      //   var solution = correctedSurveys?.LastOrDefault()?.FindSolution();
      //   if (solution == null) return false;
      // After a solution is deleted, surveys in its depth range have Solution = null
      // (set by show-solutions.deleteSolution -> updateRawSurveySolutions), but their
      // SurveyStatus stays Processed/BackCorrected. Without this check the WebClient
      // would silently launch the workbench while WPF errors out.
      const lastFullSurvey = fullSurveys.length > 0 ? fullSurveys[fullSurveys.length - 1] : null;
      const lastFullSurveySolution = lastFullSurvey
        ? this.findSolutionForRawSurveyDynamic(lastFullSurvey)
        : null;
      if (lastFullSurvey && !lastFullSurveySolution) {
        this.modelService.error({
          nzTitle: `No necessary inputs`,
          nzContent: `Some surveys have no necessary input data. Please process them first.`,
          nzOkText: 'OK',
          nzCancelText: null,
          nzOnOk: () => {
            return;
          }
        });
        return;
      }

      const hasInvalidStatusSurvey = fullSurveys.some(survey =>
        survey?.CorrectedSurvey?.SurveyStatus !== MxSSurveyStatus.Processed &&
        survey?.CorrectedSurvey?.SurveyStatus !== MxSSurveyStatus.BackCorrected
      );

      if (hasInvalidStatusSurvey) {
        this.modelService.error({
          nzTitle: `No necessary inputs`,
          nzContent: `Some surveys have no necessary input data. Please process them first.`,
          nzOkText: 'OK',
          nzCancelText: null,
          nzOnOk: () => {
            return;
          }
        });
        return;
      }

      this.selectedSurveys = fullSurveys.filter(survey =>
        survey?.CorrectedSurvey?.SurveyStatus === MxSSurveyStatus.Processed ||
        survey?.CorrectedSurvey?.SurveyStatus === MxSSurveyStatus.BackCorrected
      );

      this.selectedSurveys = this.selectedSurveys.filter(survey =>
        survey?.Depth > 0
      );

      if (this.selectedSurveys.length === 0) {
        this.modelService.error({
          nzTitle: `No necessary inputs`,
          nzContent: `Some surveys have no necessary input data. Please process them first.`,
          nzOkText: 'OK',
          nzCancelText: null,
          nzOnOk: () => {
            return;
          }
        });
        return;
      }

      if (this.selectedSurveys.length < 5) {
        this.modelService.error({
          nzTitle: 'MSA Validation',
          nzContent: 'A minimum of 5 surveys are required for MSA calculations.',
          nzOkText: 'OK',
          nzCancelText: null,
          nzCentered: true,
          nzMaskClosable: false,
          nzOnOk: () => { return; }
        });
        return;
      }

      if (tabIndex !== 3) {
        const consecutiveStations = tabIndex === 0
          ? (this.selectedSolution?.IcarusStationsCount || 9)  // Icarus uses IcarusStationsCount, default 9
          : (this.selectedSolution?.ConsecutiveStation || 5);  // Cazandra uses ConsecutiveStation, default 5

        if (this.selectedSurveys.length < consecutiveStations) {
          this.modelService.warning({
            nzTitle: 'Warning',
            nzContent: `The count of the reference surveys is smaller than Consecutive stations count ${consecutiveStations}.`,
            nzOkText: 'OK',
            nzCancelText: null,
            nzCentered: true,
            nzMaskClosable: false,
            nzOnOk: () => {
              // Continue to open workbench after user acknowledges the warning
              this.openWorkbenchWindow(tabIndex, isPlanSurveys);
            }
          });
          return; // Don't proceed immediately - wait for user to click OK
        }
      }
    }
    this.openWorkbenchWindow(tabIndex, isPlanSurveys);
  }


  private openWorkbenchWindow(tabIndex: number, isPlanSurveys: boolean): void {
    this.activeWorkbenchTab = tabIndex;
    const newWindow = window.open('/workbench', '_blank');
    if (newWindow) {
      // ✅ WPF MATCH: Conditional filtering based on survey type
      // PLAN SURVEYS: Skip filter (null sensors are EXPECTED)
      // CORRECTED SURVEYS: Filter out short surveys (null sensors are INVALID)
      const fullSurveys = isPlanSurveys
        ? this.selectedSurveys  // Plan surveys: NO FILTER (allow null sensors)
        : this.selectedSurveys?.filter(survey => !this.isShortSurvey(survey)) || [];

      // ✅ WPF MATCH: Skip "No Full Surveys" validation for plan surveys
      if (fullSurveys.length === 0 && !isPlanSurveys) {
        this.modelService.error({
          nzTitle: 'No Full Surveys',
          nzContent: 'Unable to launch workbench. Workbench requires full surveys (short surveys cannot be used).',
          nzOkText: 'OK',
          nzCancelText: null
        });
        newWindow.close();
        return;
      }

      // ✅ NEW: Separate validation for plan surveys
      if (isPlanSurveys && this.selectedSurveys.length === 0) {
        this.modelService.error({
          nzTitle: 'No Plan Surveys',
          nzContent: 'Unable to launch workbench. No plan surveys selected.',
          nzOkText: 'OK',
          nzCancelText: null
        });
        newWindow.close();
        return;
      }

      let solutionToUse = this.workbenchSelectedSolution;

      // ✅ Use appropriate surveys for solution lookup (plan surveys or full surveys)
      const surveysForSolutionLookup = isPlanSurveys ? this.selectedSurveys : fullSurveys;

      if (surveysForSolutionLookup.length > 0) {
        // Sort surveys by Depth (descending), then by DateTime (descending)
        const sortedSurveys = [...surveysForSolutionLookup].sort((a, b) => {
          if (b.Depth !== a.Depth) {
            return b.Depth - a.Depth; // Higher depth first
          }
          return new Date(b.DateTime).getTime() - new Date(a.DateTime).getTime(); // Later date first
        });

        // Get the last survey (highest depth, latest time)
        const lastSurvey = sortedSurveys[0];

        // ✅ Use SolutionId to lookup from AllSolutions (handles circular reference removal)
        if (lastSurvey?.SolutionId && this.selectedWellDataForInternalUser?.AllSolutions) {
          solutionToUse = this.selectedWellDataForInternalUser.AllSolutions.find(
            s => s.Id === lastSurvey.SolutionId
          );
        }
      }

      // Get the consecutive stations based on workbench type
      const consecutiveStations = tabIndex === 0
        ? (solutionToUse?.IcarusStationsCount || 9)  // Icarus uses IcarusStationsCount, default 9
        : (solutionToUse?.ConsecutiveStation || 5);  // Cazandra uses ConsecutiveStation, default 5

      // ✅ FIX: Set AziErrorSurveySource based on survey type BEFORE sending to workbench
      // This ensures the Solution property inside PlanSurveys has the correct value
      if (solutionToUse && isPlanSurveys) {
        solutionToUse.AziErrorSurveySource = 3; // Plan = 3 (MxSAziErrorSurveySource.Plan)
      } else if (solutionToUse && !isPlanSurveys) {
        solutionToUse.AziErrorSurveySource = 0; // Surveys = 0 (MxSAziErrorSurveySource.Surveys)
      }

      const messageData = {
        selectedSurveys: isPlanSurveys ? this.selectedSurveys : fullSurveys, // ✅ WPF MATCH: Send plan surveys or full surveys based on context
        tabIndex: this.activeWorkbenchTab,
        selectedWellData: this.selectedWellDataForInternalUser,
        selectedSolution: solutionToUse,
        compressedWell: this.getCompressSelectedWellData(),
        isPlanSurveys: isPlanSurveys,
        consecutiveStations: consecutiveStations, // Pass consecutive stations to workbench
        workbenchPumpStatus: _.cloneDeep(this.workbenchPumpStatus) // Deep clone to prevent shared reference
      };

      // Set up message listener for child window ready signal
      const targetOrigin = window.location.origin;
      const messageListener = (event: MessageEvent) => {
        if (event.source === newWindow && event.data?.type === 'WORKBENCH_READY') {
          newWindow.postMessage(messageData, targetOrigin);
        }
      };

      window.addEventListener('message', messageListener);

      // Send message immediately (in case window is already loaded)
      setTimeout(() => {
        newWindow.postMessage(messageData, targetOrigin);
      }, 100);

      // Also send on load event
      newWindow.addEventListener('load', () => {
        newWindow.postMessage(messageData, targetOrigin);
      });

      // Keep trying for a few seconds in case of timing issues
      let messageAttempts = 0;
      const maxAttempts = 10;
      const intervalId = setInterval(() => {
        messageAttempts++;
        newWindow.postMessage(messageData, targetOrigin);

        if (messageAttempts >= maxAttempts) {
          clearInterval(intervalId);
          window.removeEventListener('message', messageListener);
        }
      }, 500);

      // Clean up after 10 seconds
      setTimeout(() => {
        clearInterval(intervalId);
        window.removeEventListener('message', messageListener);
      }, 10000);
    }
  }

  public DownloadToolCode(data, toolcode): Well {
    const binData = window.atob(data);
    const uint8Array = new Uint8Array(binData.length);
    for (let i = 0; i < binData.length; i++) {
      uint8Array[i] = binData.charCodeAt(i);
    }
    const blob = new Blob([uint8Array]);
    const link = document.createElement('a');
    link.href = URL.createObjectURL(blob);
    link.download = toolcode.FileName + "-" + toolcode.Id + ".xml";
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
    URL.revokeObjectURL(link.href);
    const well: Well = parseXmlData(data);
    const resolveCircularReferences = (obj: any, parent: any = null) => {
      for (const key in obj) {
        if (obj[key] && typeof obj[key] === 'object') {
          if (obj[key].$ref) {
            obj[key] = parent;
          } else if (Array.isArray(obj[key])) {
            for (let i = 0; i < obj[key].length; i++) {
              resolveCircularReferences(obj[key][i], obj);
            }
          } else {
            resolveCircularReferences(obj[key], obj);
          }
        }
      }
    };
    resolveCircularReferences(well);
    return well;
  }

  populateNotifications(selectedWell: Well): void {
    let messages: string[] = [];
    this.showWarningIcon = this._mFMIFRService.showNotificationIcon(selectedWell, messages);
    this.warningMessage = messages.join(' ');
    selectedWell.showWarnIcon = this.showWarningIcon;
    selectedWell.warnMessage = this.warningMessage;
  }


  saveWell(checkRuns: boolean = true) {
    this._wellConfigService.checkModificationsAndSave(
      this.selectedWellDataForInternalUser,  // current well data
      this.sacredWell,                       // original well data  
      () => this.originalSaveWell(),         // callback to original saveWell
      this.modelService,
      checkRuns,
      undefined,                            // customRestoreMessage
      this.isSurveyUpdated,                  // Pass InternalUserCommonService's event
      this.isChartDataUpdated                // Pass InternalUserCommonService's event
    );
  }

  registerPreSaveCallback(callback: () => Promise<void>): void {
    this.preSaveCallback = callback;
  }

  unregisterPreSaveCallback(): void {
    this.preSaveCallback = null;
  }

  async originalSaveWell() {
    if (this.preSaveCallback) {
      try {
        await this.preSaveCallback();
      } catch (error) {
        console.error('Error executing pre-save callback:', error);
      }
    }

    let wellValidation = this._wellValidationService.isWellValidToSave(this.selectedWellDataForInternalUser, true, this.selectedWellDataForInternalUser.LockedBy.toLowerCase() == this._authService.userInfo.email.toLowerCase())
    if (wellValidation.isValidToSave) {
      this.selectedWellDataForInternalUser.isWellUpdated = false;
      this.selectedWellDataForInternalUser.LastEditedTime = new Date();
      let updateWellPayload: UpdateWellPayload = this._saveWellService.getUpdateWellPayload(this.sacredWell, this.selectedWellDataForInternalUser);

      const hasChanges = updateWellPayload.Payload && updateWellPayload.Payload.length > 0;

      if (!hasChanges) {
        this.wellModifiedStatus(this.selectedWellDataForInternalUser.Id, false);
        this.isWellSaved.emit(true);
        this._notification.info('', `No changes to save for '${this.selectedWellDataForInternalUser.Name}'`, {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
        return;
      }

      loadingServiceShow(1, 'addwellbtn', true, 'Saving Well');
      this._communicationService.updateWell(updateWellPayload).subscribe(data => {
        loadingServiceHide('addwellbtn');
        if (data.Success) {
          this._notification.success('', `'${this.selectedWellDataForInternalUser.Name ? this.selectedWellDataForInternalUser.Name : ''} '` + '&nbsp;' + 'Well Saved Successfully', {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 2000,
          });

          // Refresh dashboard IFS status immediately on our own save - don't rely solely on the
          // SignalR loop-back broadcast (extra safety net if that relay is slow/unavailable).
          this.loadIfsStatuses();

          setTimeout(() => {
            this.wellModifiedStatus(this.selectedWellDataForInternalUser.Id, false)
            this.isWellSaved.emit(true);
          });
        }
      }, (err) => {
        loadingServiceHide('addwellbtn');
        this.errorHandeling(err);
        this.isWellSaveFailed.emit(err);
      });
    }
    else {
      this.modelService.confirm({
        nzTitle: `The Well ${this.selectedWellDataForInternalUser.Name} will not be saved because of the following errors`,
        nzContent: wellValidation.errorMessage.replace(/\n/g, '<br/>'),
        nzOkText: 'OK',
        nzCancelText: null,
        nzOnOk: () => {
        },
        nzOnCancel: () => {
        }
      });
    }
  }

  public getASAEquationJsondata() {
    this._communicationService.getASAEquationsData().subscribe(data => {
      this.asaEquationJsonDataForSurveysAcceptance = data;
    });

  }
  public getUnitNamesJsonData() {
    this._communicationService.getUnitName().subscribe(data => {
      this.displayUnitNames = data;
    });
  }

  GetWellsData() {
    this.internalWellListArr.forEach(well => {
      if (well.isAddToDashboardBtnDisable == true) {
        this.updateNewSurveyCount(well);
      }
    });
  }

  updateNewSurveyCount(well: Well) {
    let wellIndex = this.internalWellListArr.findIndex(x => x.Id == well.Id)
    this.setWaitingObservatoryNotification(well);

    this.internalWellListArr[wellIndex].NewSurveysCount = this.FindSurveyCountByDepth(well);
    this.internalWellListArr[wellIndex].LastSurveyDepth = this.findLastSurveyDepth(well)
    this.internalWellListArr[wellIndex].ProcessingStatus = this.getProcessingStatus(well)
    this.updateLastSurveyStatus(well);
    this.populateNotifications(well);

    if (this.currentSaveCallerEnum !== null) {
      this._signalRService.wellDataUpdatedForAudio.emit(well.Id);
    }
    this.currentSaveCallerEnum = null;
    // Clear any existing status interval for this well before setting a new one
    if (this.lastSurveyStatusIntervals.has(well.Id)) {
      clearInterval(this.lastSurveyStatusIntervals.get(well.Id));
    }
    const intervalId = setInterval(() => {
      this.updateLastSurveyStatus(well);
    }, 10000);
    this.lastSurveyStatusIntervals.set(well.Id, intervalId);
  }


  FindSurveyCountByDepth(well: Well): any {
    const baseline = this.getNewSurveyCountBaseline(well.Id);

    if (well.Runs.length > 0) {
      const allRawSurveys = this.getAllRawSurveys(well);
      const activeSurveys = allRawSurveys.filter(survey => survey.State !== MxSState.Deleted);
      const newSurveys = activeSurveys.filter(survey => {
        const depthCheck = survey.Depth > baseline.depth;
        const timeCheck = baseline.resetTime > 0 && this.parseDateAsUtc(survey.CreatedTime) > baseline.resetTime;
        return depthCheck || timeCheck;
      });
      return newSurveys.length;
    } else {
      return 0;
    }
  }

  getAllRawSurveys(well: Well): any[] {
    let rawSurveyArr: Array<any> = Array<any>();

    well.Runs.forEach(run => {
      rawSurveyArr.push(run.RawSurveys)
    });
    return rawSurveyArr.flat();
  }

  getAllPlanSurveys(well: Well): any[] {
    let planSurveyArr: Array<any> = Array<any>();
    well.Runs.forEach(run => {
      run.Solutions.forEach(solution => {
        planSurveyArr.push(solution.PlanSurveys)
      });
    });
    return planSurveyArr
  }


  findLastSurveyDepth(well: Well): number {
    if (!well || !well.Runs || well.Runs.length === 0) {
      return null;
    }

    const allRawSurveys = this.getAllRawSurveys(well);
    if (allRawSurveys.length === 0) {
      return null;
    }

    const sortedSurveys = [...allRawSurveys].sort((a, b) => {
      const aDate = new Date(a.DateTime).getTime();
      const bDate = new Date(b.DateTime).getTime();

      if (bDate !== aDate) {
        return bDate - aDate; // Most recent first
      }
      return b.Depth - a.Depth; // If same time, deeper first
    });

    return sortedSurveys[0].Depth;
  }

  /**
   * Find the deepest survey depth regardless of DateTime
   * Used for reset count baseline
   */
  findDeepestSurveyDepth(well: Well): number {
    if (!well || !well.Runs || well.Runs.length === 0) {
      return null;
    }

    const allRawSurveys = this.getAllRawSurveys(well);
    if (allRawSurveys.length === 0) {
      return null;
    }

    // Find the deepest survey by depth only (not by date)
    const activeSurveys = allRawSurveys.filter(survey => survey.State !== MxSState.Deleted);
    const sortedByDepth = [...activeSurveys].sort((a, b) => b.Depth - a.Depth);

    return sortedByDepth[0].Depth;
  }

  getNewSurveyCountBaseline(wellId: string): { depth: number, resetTime: number } {
    const defaultBaseline = { depth: MxSConstant.DefaultDepth, resetTime: 0 };
    const existingEntries = localStorage.getItem('newSurveyCountDepths');
    if (!existingEntries) {
      return defaultBaseline;
    }

    const entries: { wellId: string, depth: number, resetTime?: string }[] = JSON.parse(existingEntries);
    const entry = entries.find(e => e.wellId === wellId);

    if (!entry) {
      return defaultBaseline;
    }

    // Validate stored baseline - auto-correct if stale (e.g., after survey deletion)
    const well = this.internalWellListArr.find(w => w.Id === wellId);
    if (well) {
      const deepestActiveSurvey = this.findDeepestSurveyDepth(well);
      
      // If stored baseline > deepest active survey, it's stale (survey was deleted)
      if (deepestActiveSurvey !== null && entry.depth > deepestActiveSurvey) {
        // Auto-correct to new deepest survey (maintains "count = 0" behavior after deletion)
        const correctedDepth = deepestActiveSurvey ?? MxSConstant.DefaultDepth;
        
        // Update localStorage with corrected value
        const existingIndex = entries.findIndex(e => e.wellId === wellId);
        if (existingIndex !== -1) {
          entries[existingIndex].depth = correctedDepth;
          try { localStorage.setItem('newSurveyCountDepths', JSON.stringify(entries)); } catch (e) { console.warn('[localStorage] newSurveyCountDepths write failed:', e); }
        }
        
        return { depth: correctedDepth, resetTime: entry.resetTime ? new Date(entry.resetTime).getTime() : 0 };
      }
    }

    return { depth: entry.depth, resetTime: entry.resetTime ? new Date(entry.resetTime).getTime() : 0 };
  }

  private parseDateAsUtc(dateTime: string | Date | null | undefined): number {
    if (!dateTime) return 0;
    const str = typeof dateTime === 'string' ? dateTime : dateTime.toISOString();
    if (str.includes('Z') || str.includes('+') || /\d{2}-\d{2}:\d{2}$/.test(str)) {
      return new Date(str).getTime();
    }
    return new Date(str + 'Z').getTime();
  }

  checkSpecifyStatus(surveys: CorrectedSurvey[], status: MxSSurveyStatus): boolean {
    return surveys.find(item => item && item.SurveyStatus === status) !== undefined;
  }

  setNewSurveyCountDepth(wellId: string, depth?: number): void {
    const well = this.internalWellListArr.find(w => w.Id === wellId);
    if (!well) {
      return;
    }

    // Use DEEPEST survey for depth baseline (so depth-based count becomes 0 immediately)
    const deepestSurveyDepth = this.findDeepestSurveyDepth(well);
    const actualDepth = depth !== undefined ? depth : (deepestSurveyDepth ?? MxSConstant.DefaultDepth);
    // Store current time as resetTime so time-based count also becomes 0
    const resetTime = new Date().toISOString();

    const existingEntries = localStorage.getItem('newSurveyCountDepths');
    let newEntries: { wellId: string, depth: number, resetTime?: string }[] = [];

    if (existingEntries) {
      newEntries = JSON.parse(existingEntries);
    }

    const existingIndex = newEntries.findIndex(entry => entry.wellId === wellId);
    if (existingIndex !== -1) {
      newEntries[existingIndex].depth = actualDepth;
      newEntries[existingIndex].resetTime = resetTime;
    } else {
      newEntries.push({ wellId, depth: actualDepth, resetTime });
    }
    try { localStorage.setItem('newSurveyCountDepths', JSON.stringify(newEntries)); } catch (e) { console.warn('[localStorage] newSurveyCountDepths write failed:', e); }
    this.GetWellsData();
  }

  private setWaitingObservatoryNotification(well: Well): void {
    const result = this.getWaitingObservatoryNotification(well);
    well.WaitingObservatoryNotification = result;
  }

  private getWaitingObservatoryNotification(well: Well): string {
    if (!this.containsCorrectedSurveyWithSpecificStatus(well, MxSSurveyStatus.WaitObs)) {
      return '';
    }
    if (this.containsCorrectedSurveyWithSpecificStatus(well, MxSSurveyStatus.WaitObsOver20Minutes)) {
      return this.WaitObsOver20Minutes;
    }
    if (this.containsCorrectedSurveyWithSpecificStatus(well, MxSSurveyStatus.WaitObsOver10Minutes)) {
      return this.WaitObsOver10Minutes;
    }
    if (this.containsCorrectedSurveyWithSpecificStatus(well, MxSSurveyStatus.WaitObsOver5Minutes)) {
      return this.WaitObsOver5Minutes;
    }
    if (this.containsCorrectedSurveyWithSpecificStatus(well, MxSSurveyStatus.WaitObs)) {
      return this.WaitObsLess5Minutes;
    }
    return '';
  }

  public getWaitingObservatoryNotificationColor(well: Well): string {
    const notification = this.getWaitingObservatoryNotification(well);
    return notification ? this.WaitingObservatoryColor : '';
  }

  private containsCorrectedSurveyWithSpecificStatus(well: Well, status: MxSSurveyStatus): boolean {
    if (well == null) {
      return false;
    }

    const correctedSurveys = this.getCorrectedSurveys(well);
    return correctedSurveys.some(correctedSurvey =>
      correctedSurvey != null && correctedSurvey.SurveyStatus >= status
    );
  }

  private getCorrectedSurveys(well: Well): CorrectedSurvey[] {
    if (!well || !well.Runs) {
      return [];
    }

    const correctedSurveys: CorrectedSurvey[] = [];

    well.Runs.forEach(run => {
      if (run.RawSurveys) {
        run.RawSurveys.forEach(rawSurvey => {
          if (rawSurvey.CorrectedSurvey && !this.isShortSurvey(rawSurvey)) {
            correctedSurveys.push(rawSurvey.CorrectedSurvey);
          }
        });
      }
    });
    return correctedSurveys;
  }

  getProcessingStatus(well: Well): string | null {
    try {
      let surveys: Array<CorrectedSurvey> = well.AllRawSurveys.map(x => x.CorrectedSurvey)

      if (!surveys.length) {
        return this.NullValue;
      }
      if (this.checkSpecifyStatus(surveys, MxSSurveyStatus.Error)) {
        return this.SurveyErrorStatus;
      }
      if (this.checkSpecifyStatus(surveys, MxSSurveyStatus.New)) {
        return "New";
      }
      if (well.WaitingObservatoryNotification && well.WaitingObservatoryNotification.trim()) {
        return well.WaitingObservatoryNotification;
      }
      return "OK";
    } catch (error) {
      console.error('Error in getProcessingStatus:', error);
      return this.NullValue;
    }
  }

  /**
   * Safely parse DateTime string to Date object, handling cases where 'Z' suffix may or may not be present
   */
  private parseSurveyDateTime(dateTime: string | Date): Date {
    if (dateTime instanceof Date) {
      return dateTime;
    }
    // If DateTime already ends with 'Z', use it as is; otherwise append 'Z' to treat as UTC
    const dateTimeStr = dateTime.toString();
    return new Date(dateTimeStr.endsWith('Z') ? dateTimeStr : dateTimeStr + 'Z');
  }

  getSinceLastSurveyTime(well: Well, survey: RawSurvey): string {
    const atomicTime = this.getAtomicRigTime(survey);
    const surveyDateTime = this.parseSurveyDateTime(survey.DateTime);

    return this.timeHelper.getSinceLastSurveyTime(
      surveyDateTime,
      atomicTime
    );
  }

  updateLastSurveyStatus(well: Well): void {
    let survey = this.findLastSurvey(well);
    if (this.updateSurveyStatusForNullValue(well, survey)) {
      return;
    }
    well.SinceLastSurveyTime = this.getSinceLastSurveyTime(well, survey);
  }

  findLastSurvey(well: Well): RawSurvey | null {
    let surveys = well.Runs
      .filter(run => run.RawSurveys.length !== 0)
      .map(run => {
        const sortedSurveys = [...run.RawSurveys].sort((a, b) => {
          const aDate = new Date(a.DateTime);
          const bDate = new Date(b.DateTime);
          return bDate.getTime() - aDate.getTime() || b.Depth - a.Depth;
        });
        return sortedSurveys[0]; // Take the first survey (most recent)
      })
      .filter(item => item !== undefined); // Ensure we don't include undefined items


    if (surveys[0] === undefined) {
      return null;
    }
    return surveys
      .sort((a, b) => {
        const aDate = a?.DateTime ? new Date(a.DateTime) : new Date(0); // fallback to epoch if null/invalid
        const bDate = b?.DateTime ? new Date(b.DateTime) : new Date(0);

        return bDate.getTime() - aDate.getTime() || b?.Depth - a?.Depth;
      })
      .shift() || null; // .FirstOrDefault() equivalent

  }
  updateSurveyStatusForNullValue(well: Well, survey: RawSurvey | null): boolean {
    if (survey === null) {
      //well.LastSurveyDepth = this.NullValue;
      well.SinceLastSurveyTime = this.NullValue;
      return true;
    }
    return false;
  }

  getAtomicRigTime(survey: RawSurvey): Date | null {
    return this.getAtomicRigTimeFromCorrectedSurvey(survey?.CorrectedSurvey) ?? null;
  }

  isAtomicTimeCalculationPossible(survey: CorrectedSurvey): boolean {
    return survey?.RigTimeOffset !== undefined && survey?.RigTimeOffset !== null;
  }

  public getAtomicRigTimeFromCorrectedSurvey(survey: CorrectedSurvey): Date | null {
    if (this.isAtomicTimeCalculationPossible(survey)) {
      // Parse DateTime with 'Z' to treat as UTC (matching WPF behavior)
      const surveyDateTime = this.parseSurveyDateTime(survey.DateTime);

      if (survey.RigTimeOffset === undefined || survey.RigTimeOffset === null) {
        return surveyDateTime;
      }

      const timeOffsetMilliseconds = this.timeHelper.getTimeSpanFromTicks(survey.RigTimeOffset);
      const minDateTime = new Date(0);

      if (surveyDateTime.getTime() - minDateTime.getTime() > -timeOffsetMilliseconds) {
        return new Date(surveyDateTime.getTime() + timeOffsetMilliseconds);
      }

      return surveyDateTime;
    }

    return null;
  }


  public DownloadMetadatas(data, name): Well {
    const binData = window.atob(data);
    const uint8Array = new Uint8Array(binData.length);
    for (let i = 0; i < binData.length; i++) {
      uint8Array[i] = binData.charCodeAt(i);
    }
    const blob = new Blob([uint8Array]);
    const link = document.createElement('a');
    link.href = URL.createObjectURL(blob);

    link.download = name + ".xml";  // Specify the desired file name here
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
    URL.revokeObjectURL(link.href);
    const well: Well = parseXmlData(data);
    const resolveCircularReferences = (obj: any, parent: any = null) => {
      for (const key in obj) {
        if (obj[key] && typeof obj[key] === 'object') {
          if (obj[key].$ref) {
            obj[key] = parent;
          } else if (Array.isArray(obj[key])) {
            // Handle circular references in arrays
            for (let i = 0; i < obj[key].length; i++) {
              resolveCircularReferences(obj[key][i], obj);
            }
          } else {
            resolveCircularReferences(obj[key], obj);
          }
        }
      }
    };
    resolveCircularReferences(well);
    well.isAddToDashboardBtnDisable = true;
    return well;
  }
  public showSuccessNotification(message) {
    this._notification.success('', message, {
      nzClass: 'notification-class',
      nzPlacement: 'topRight',
      nzDuration: 5000,
    });
  }

  public showErrorNotification(message) {
    this._notification.error('', message, {
      nzClass: 'notification-class',
      nzPlacement: 'topRight',
      nzDuration: 2000,
    });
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

  associateUserFor3MWD() {
    let selectedUserId = []
    this.selectedUsersListForAssignment.forEach(element => {
      selectedUserId.push(element.id)
    });
    loadingServiceShow(1, 'addwellbtn', true, 'Assigning Users');
    this._communicationService.associate3mwduser(this.selectedWellDataForInternalUser.Id, selectedUserId).subscribe((data: ResultObject) => {
      //this.selectedUsersListForAssignment = []
      loadingServiceHide('addwellbtn');
      this._notification.success('', 'Successfully associated 3MWD user to well', {
        nzDuration: 3000
      });
    }, (err) => {
      this.errorHandeling(err)
    })
  }

  removeUserAssociation() {
    let assignedUserId = []
    this.selectedWellDataForInternalUser.MappedAppUsers.forEach(element => {
      assignedUserId.push(element.Id)
    });
    loadingServiceShow(1, 'addwellbtn', true, 'Removing Users');
    this._communicationService.remove3mwduser(this.selectedWellDataForInternalUser.Id, assignedUserId).subscribe((data: ResultObject) => {
      loadingServiceHide('addwellbtn');
      this._notification.success('', 'Successfully deleted 3MWD user from well association', {
        nzDuration: 3000
      });
    }, (err) => {
      this.errorHandeling(err)
    })
  }

  formatDateToDDMMMYY(inputDate): string {
    if (!inputDate) {
      return '';
    }

    const dateObj = new Date(inputDate);

    if (isNaN(dateObj.getTime())) {
      return '';
    }

    const day = String(dateObj.getDate()).padStart(2, '0');
    const month = dateObj.toLocaleString('en-us', { month: 'short' });
    const year = String(dateObj.getFullYear() % 100).padStart(2, '0');
    const hours = String(dateObj.getHours()).padStart(2, '0');
    const minutes = String(dateObj.getMinutes()).padStart(2, '0');
    const seconds = String(dateObj.getSeconds()).padStart(2, '0');
    const meridian = dateObj.getHours() < 12 ? 'AM' : 'PM';
    // const formattedTime = `${hours}:${minutes}:${seconds} ${meridian}`;
    const formattedTime = `${hours}:${minutes}:${seconds}`;
    const formattedDate = `${day}-${month}-${year} ${formattedTime}`;
    return formattedDate;
  }

  formatDateToDDMMMYY_UTC(inputDate): string {
    if (!inputDate) {
      return '';
    }

    const dateObj = new Date(inputDate);

    if (isNaN(dateObj.getTime())) {
      return '';
    }

    const day = String(dateObj.getUTCDate()).padStart(2, '0');
    const month = dateObj.toLocaleString('en-us', { month: 'short', timeZone: 'UTC' });
    const year = String(dateObj.getUTCFullYear() % 100).padStart(2, '0');
    const hours = String(dateObj.getUTCHours()).padStart(2, '0');
    const minutes = String(dateObj.getUTCMinutes()).padStart(2, '0');
    const seconds = String(dateObj.getUTCSeconds()).padStart(2, '0');
    const formattedTime = `${hours}:${minutes}:${seconds}`;
    const formattedDate = `${day}-${month}-${year} ${formattedTime}`;
    return formattedDate;
  }

  getMagneticModelData() {
    this._communicationService.getMagneticModelsInfo().subscribe((data: any) => {
      if (data.Success) {
        this.magModelData = Object.keys(data.Data).map(key => ({ label: key, value: data.Data[key] }));
      }
    });
  }

  public parseCompressedData(data: string): Well {
    const binData = window.atob(data);
    const well: Well = JSON.parse(pako.inflate(binData, { to: 'string' }));

    const resolveCircularReferences = (obj: any) => {
      const referencesMap = {};

      const resolveReference = (refKey: string) => {
        return referencesMap[refKey] || null;
      };

      const traverseAndUpdateReferences = (obj: any) => {
        for (const key in obj) {
          if (obj[key] && typeof obj[key] === 'object') {
            if (obj[key].$id) {
              referencesMap[obj[key].$id] = obj[key];
            }
            if (obj[key].$ref) {
              const referencedObject = resolveReference(obj[key].$ref);
              if (referencedObject) {
                obj[key] = referencedObject;
              }
            } else {
              traverseAndUpdateReferences(obj[key]);
            }
          }
        }
      };

      traverseAndUpdateReferences(obj);
    };

    resolveCircularReferences(well);
    return well;
  }


  private ensureDefaultTemplateSelection(): void {
    if (this.selectedDisplayTemplateinformation && this.selectedDisplayTemplateinformation.length > 0) {
      const templateExists = this.selectedDisplayTemplateinformation.some(template => template.Id === this.selectedImportTemplate);
      if (!this.selectedImportTemplate || !templateExists) {
        const sortedDisplayTemplates = [...this.selectedDisplayTemplateinformation]
          .sort((a, b) => a.TemplateName.localeCompare(b.TemplateName));
        this.selectedImportTemplate = sortedDisplayTemplates[0]?.Id;
      }
    }

    if (this.exportTemplateArr && this.exportTemplateArr.length > 0) {
      const exportTemplateExists = this.exportTemplateArr.some(template => template.Id === this.selectedExportTemplate);

      if (!this.selectedExportTemplate || !exportTemplateExists) {
        const sortedExportTemplates = [...this.exportTemplateArr]
          .sort((a, b) => a.TemplateName.localeCompare(b.TemplateName));
        this.selectedExportTemplate = sortedExportTemplates[0]?.Id;
      }
    }
  }

  templateDisplayInformationForCorrectedSurveys() {
    loadingServiceShow(1, 'addwellbtn', true, 'Loading Templates');

    this._communicationService.getTemplateDisplayInformation(MxSTemplateType.Import).subscribe((importData: any) => {
      this.importTemplateArr = importData.Data;
      this._communicationService.getTemplateDisplayInformation(MxSTemplateType.Export).subscribe((exportData: any) => {
        this.selectedDisplayTemplateinformation = exportData.Data;
        this.exportTemplateArr = exportData.Data;
        this.ensureDefaultTemplateSelection();
        this.isImportExportTemplateName.emit(true);
        this.GetExportImportTemplateFromUI();
        if (this.internalWellListArr && this.internalWellListArr.length > 0) {
          this.markRecentlyUpdatedWells();
        }

        loadingServiceHide('addwellbtn');
      }, (err) => {
        this.errorHandeling(err);
        this.isImportExportTemplateName.emit(true);
        loadingServiceHide('addwellbtn');
      });
    }, (err) => {
      this.errorHandeling(err);
      this.isImportExportTemplateName.emit(true);
      loadingServiceHide('addwellbtn');
    });
  }

  async GetExportImportTemplateFromUI() {
    const localStorageKey = 'exportTemplate';
    let storedTemplates = localStorage.getItem(localStorageKey);
    let templates = storedTemplates ? JSON.parse(storedTemplates) : {};

    const wellId = this.selectedWellDataForInternalUser?.Id;
    const headerStorageKey = 'correctedSurveyHeaders';
    const headersInStorage = localStorage.getItem(headerStorageKey);
    const headersArray = headersInStorage ? JSON.parse(headersInStorage) : [];
    const headerCacheHit = headersArray.some(item => item.wellId === wellId);

    if (templates[this.selectedImportTemplate]) {
      const resultArray = templates[this.selectedImportTemplate];
      this.defaultTemplateColumnsForSurveys = resultArray;
      // Force reload headers with fresh template order
      await this.getCorrectedSurveysHeaders();
    } else {
      // Check if there's already an active fetch for this template ID
      const activeFetch = this.activeTemplateFetches.get(this.selectedImportTemplate);
      if (activeFetch) {
        await activeFetch;
        // After the active fetch completes, template should be in localStorage
        storedTemplates = localStorage.getItem(localStorageKey);
        templates = storedTemplates ? JSON.parse(storedTemplates) : {};
        if (templates[this.selectedImportTemplate]) {
          this.defaultTemplateColumnsForSurveys = templates[this.selectedImportTemplate];
          await this.getCorrectedSurveysHeaders();
          return;
        }
      }

      // Create and store the fetch promise to prevent duplicates
      const fetchPromise = firstValueFrom(
        this._communicationService.getExportImportTemplateFromUI(this.selectedImportTemplate)
      );
      this.activeTemplateFetches.set(this.selectedImportTemplate, fetchPromise);

      try {
        const data: any = await fetchPromise;
        const mappingConfigurations = data.Data.ExportTemplateConfiguration.TemplateContent;
        const variableKeys = mappingConfigurations;

        let cleanStr = variableKeys.replace(/[^a-zA-Z0-9.]/g, ' ');
        let resultArray = cleanStr.split(' ').filter(Boolean);

        templates[this.selectedImportTemplate] = resultArray;
        localStorage.setItem(localStorageKey, JSON.stringify(templates));

        this.defaultTemplateColumnsForSurveys = resultArray;
        await this.getCorrectedSurveysHeaders();
      } finally {
        // Clean up the active fetch reference
        this.activeTemplateFetches.delete(this.selectedImportTemplate);
      }
    }
  }

  private static readonly MAX_CACHED_HEADER_WELLS = 10;

  async getCorrectedSurveysHeaders(): Promise<void> {
    const wellName = this.selectedWellDataForInternalUser?.Name;
    const wellId = this.selectedWellDataForInternalUser?.Id;
    const storageKey = 'correctedSurveyHeaders';
    const storedArray = localStorage.getItem(storageKey);
    let headersArray = storedArray ? JSON.parse(storedArray) : [];
    const existingIndex = headersArray.findIndex(item => item.wellId === wellId);

    if (existingIndex > -1) {
      this.processCorrectedSurveyHeaders(headersArray[existingIndex].headers, true);
    } else {
      const data: any = await firstValueFrom(
        this._communicationService.getCorrectedSurveysHeaders()
      );
      this.processCorrectedSurveyHeaders(data, false);
      headersArray.push({ wellId: wellId, wellName: wellName, headers: data });
      // Evict oldest wells if over cap
      while (headersArray.length > InternalUserCommonService.MAX_CACHED_HEADER_WELLS) {
        headersArray.shift();
      }
      try { localStorage.setItem(storageKey, JSON.stringify(headersArray)); } catch (e) { console.warn('[localStorage] correctedSurveyHeaders write failed:', e); }
    }

    // After headers are set, check if we have DB state for this well.
    // If we do, signal the service to re-apply it (overrides any defaults).
    if (wellId != null) {
      this._userStateService.reapplyWellState(String(wellId));
    }
  }

  processCorrectedSurveyHeaders(data: any, preserveOrder: boolean = false) {
    this.correctedSurveysHeadersArr = data;

    const orderedTemplateColumns = this.defaultTemplateColumnsForSurveys.map((variable, index) => ({
      Variable: variable,
      Order: index + 1,
      LastWord: variable.split('.').pop()?.toLowerCase()
    }));

    this.correctedSurveysHeadersArr = this.correctedSurveysHeadersArr.map(header => {
      const templateColumn = orderedTemplateColumns.find(template => template.Variable === header.Variable);
      if (!templateColumn) {
        const matchingTemplate = orderedTemplateColumns.find(template =>
          header.Variable?.split('.').pop()?.toLowerCase() === template.LastWord ||
          header.FriendlyName?.toLowerCase() === template.LastWord
        );
        if (matchingTemplate) {
          return { ...header, Order: matchingTemplate.Order };
        }
      }
      return { ...header, Order: templateColumn ? templateColumn.Order : header.Order };
    });

    // Always sort by template order first (respects template column order from Move Up/Down)
    this.correctedSurveysHeadersArr.sort((a, b) => a.Order - b.Order);

    // Check if global layout exists and should be applied for new wells
    if (!preserveOrder) {
      const globalKey = 'surveys_globalColumnLayout';
      const savedGlobalLayout = localStorage.getItem(globalKey);
      let shouldApplyGlobalOrder = false;
      let globalColumnOrder: any[] = [];

      if (savedGlobalLayout) {
        try {
          const globalData = JSON.parse(savedGlobalLayout);
          if (globalData.columns && globalData.timestamp) {
            globalColumnOrder = globalData.columns;
            shouldApplyGlobalOrder = true;
          }
        } catch (e) {
          // Invalid format, fall back to default sort
        }
      }

      if (shouldApplyGlobalOrder && globalColumnOrder.length > 0) {
        // Apply global column order (overrides template order for wells with saved layout)
        const orderedHeaders: any[] = [];
        globalColumnOrder.forEach(savedCol => {
          const header = this.correctedSurveysHeadersArr.find(h => h.FriendlyName === savedCol.name);
          if (header) {
            // Also apply width from global layout
            if (savedCol.width) {
              const width = parseInt(savedCol.width);
              if (!isNaN(width) && width > 0) {
                header.ColumnWidth = width;
              }
            }
            orderedHeaders.push(header);
          }
        });

        // Add any headers not in saved layout (in case new columns were added)
        this.correctedSurveysHeadersArr.forEach(header => {
          if (!orderedHeaders.find(h => h.FriendlyName === header.FriendlyName)) {
            orderedHeaders.push(header);
          }
        });

        this.correctedSurveysHeadersArr = orderedHeaders;
      }
    }

    this.correctedSurveysHeadersArrTempArr = _.cloneDeep(this.correctedSurveysHeadersArr);
    this.correctedSurveysHeadersArrDefaultArr = _.cloneDeep(this.correctedSurveysHeadersArr);
    this.correctedSurveysUsersList = [];
    this.correctedSurveysUsersTempList = [];
    const dynamicKeywords = this.defaultTemplateColumnsForSurveys.map(variable => variable.split('.').pop()?.toLowerCase());
    this.correctedSurveysHeadersArr.forEach(element => {
      const isVisible = this.defaultTemplateColumnsForSurveys.includes(element.Variable) ||
        dynamicKeywords.some(keyword =>
          element.Variable?.split('.').pop()?.toLowerCase() === keyword ||
          element.FriendlyName?.toLowerCase() === keyword
        );
      if (!this.correctedSurveysUsersList.some(user => user.key === element.FriendlyName)) {
        const user = { key: element.FriendlyName, title: element.FriendlyName, direction: isVisible ? 'right' : 'left' };
        this.correctedSurveysUsersList.push(user);
        this.correctedSurveysUsersTempList.push(_.cloneDeep(user));
      }
      element.Visible = isVisible;
    });

    this.correctedSurveysHeadersArr = this.correctedSurveysHeadersArr.map(header => ({
      ...header,
      Visible: this.correctedSurveysUsersList.some(user => user.key === header.FriendlyName && user.direction === 'right')
    }));
    this.isSurveyUpdated.emit(true);
  }

  ngOnDestroy() {
    this.destroy$.next();
    this.destroy$.complete();
    // Clear any pending template fetches
    this.activeTemplateFetches.clear();
  }

  isWellPropertiesLocked(): boolean {

    let isWellUnLocked: boolean = !this.selectedWellDataForInternalUser.Locked;
    let isInValidUser: boolean = this.selectedWellDataForInternalUser.LockedBy?.toLowerCase() !== this._authService.userInfo.email.toLowerCase();
    let wellPropsDisabled = isWellUnLocked || isInValidUser;
    return wellPropsDisabled;
  }


  tableScroll = { x: '1600px', y: '200px' };

  getRunCollapsePanelHeader(): string {
    if (this.selectedRun) {
      return `Run : ${this.selectedRun.RunNumber} - ${this.selectedRun.SerialNumber ? this.selectedRun.SerialNumber : ''} | ${MxSToolTypeOptions[this.selectedRun.ToolType]}`;
    } else {
      return `Run`;
    }
  }


  getSolutionCollapsePanelHeader(): string {
    if (this.selectedRun && this.selectedSolution) {
      const isMetric = this.selectedWellDataForInternalUser.UnitSystem === 1;
      const unitLabel = isMetric ? 'm' : 'ft';
      let startDepthDisplay: string;
      if (isMetric) {
        const convertedValue = this.convertDepthValue(this.selectedSolution.StartDepth, 'ft', 'm');
        startDepthDisplay = convertedValue.toFixed(2);
      } else {
        startDepthDisplay = this.selectedSolution.StartDepth?.toFixed(2) || '0.00';
      }

      let endDepthDisplay: string;
      if (this.selectedSolution.ShowEnd) {
        endDepthDisplay = 'End';
      } else if (isMetric) {
        const convertedValue = this.convertDepthValue(this.selectedSolution.EndDepth, 'ft', 'm');
        endDepthDisplay = convertedValue.toFixed(2);
      } else {
        endDepthDisplay = this.selectedSolution.EndDepth?.toFixed(2) || '0.00';
      }

      const serviceName = this.serviceOptions.find(i => i.value === this.selectedSolution?.Service)?.name || '';
      return `Solution: ${startDepthDisplay} - ${endDepthDisplay} ${unitLabel} | ${serviceName}`;
    }
    return `Solution`;
  }

  private convertDepthValue(value: number, fromUnit: string, toUnit: string): number {
    if (!value || fromUnit === toUnit) return value;
    const request = {
      value: [value],
      from: fromUnit,
      to: toUnit,
      isshortunit: true
    };

    const result = this._unitsHandlingService._coreUnitManagerService.uomConvert(request);
    const convertedValue = result?.value?.[0];
    const num = typeof convertedValue === 'string' ? parseFloat(convertedValue) : convertedValue;
    return isNaN(num) ? value : num;
  }

  updateEditedWellStatus() {
    this.wellModifiedStatus(this.selectedWellDataForInternalUser.Id, true);
  }

  handleUnitSystemChange(newUnitSystem: number) {
    if (this.currentUnitSystem !== newUnitSystem) {
      this.selectedWellDataForInternalUser.UnitSystem = newUnitSystem;
      this.currentUnitSystem = newUnitSystem;
      this.unitSystemChanged.next(newUnitSystem);
    }
    this.updateEditedWellStatus();
  }

  onUnitDropdownOpenChange(isOpen: boolean) {
    if (isOpen) {
      this.currentUnitSystem = this.selectedWellDataForInternalUser.UnitSystem;
    }
  }

  /**
   * Re-sync selectedWellDataForInternalUser and unitSystemChanged from the canonical
   * selectedUncompressedData array. Call this on pages (e.g. IFS) that load outside
   * well-details to ensure the unit system is up-to-date after navigation.
   */
  syncUnitSystemFromWellData(wellId?: string): void {

    if(wellId !== this.selectedWellDataForInternalUser?.Id){
      return;
    }    
    
    const id = wellId || this.selectedWellDataForInternalUser?.Id;
    if (!id) return;
    const well = this.selectedUncompressedData.find(w => w.Id === id);
    if (!well) return;

    // If selectedWellDataForInternalUser is a stale reference, refresh it
    if (this.selectedWellDataForInternalUser !== well) {
      this.selectedWellDataForInternalUser = well;
    }

    // Sync BehaviorSubject if it disagrees with the well's unit system
    if (this.unitSystemChanged.getValue() !== well.UnitSystem) {
      this.currentUnitSystem = well.UnitSystem;
      this.unitSystemChanged.next(well.UnitSystem);
    }
  }

  formatDateToDDMMMYYForMag(inputDate) {
    const dateObj = new Date(inputDate);
    const day = String(dateObj.getDate()).padStart(2, '0');
    const month = dateObj.toLocaleString('en-us', { month: 'short' });
    const year = String(dateObj.getFullYear()).slice(-2); // Get last two digits of the year
    const formattedDate = `${day}-${month}-${year}`;
    return formattedDate;
  }

  multiWellIFR1(well: Well[]) {
    this.selectedMultiWellCount = well.length;
    if (well.length == 1) {
      this.selectedMultiWellDataForInternalUser = well[0];
    }
  }

  getImportExportTemplateNameById(templateId: string, templateType: number) {
    if (!templateId || templateId === '00000000-0000-0000-0000-000000000000') return 'None';
    const templates = templateType === MxSTemplateType.Import
      ? this.importTemplateArr : this.exportTemplateArr;
    const template = templates.find(t => t.Id === templateId);
    return template ? template.TemplateName : 'None';
  }



  newWellNotification() {
    this._signalRService.NewWellRecieved.pipe(takeUntil(this.destroy$)).subscribe(wellId => {
      if (wellId) {
        this.internalUserWellList();
        this._notification.success(wellId + ' Well Added', '')
        this.newWellNotified.emit(true)
      }
    });
  }


  private isShortSurvey(rawSurvey: RawSurvey): boolean {
    const values: (number | null | undefined)[] = [
      rawSurvey.Bx,
      rawSurvey.By,
      rawSurvey.Bz,
      rawSurvey.Gx,
      rawSurvey.Gy,
      rawSurvey.Gz
    ];
    return values.every(item => item == null);
  }

  /**
   * WPF parity for CorrectedSurvey.FindSolution() / Run.FindSolution(depth, pumpStatus).
   * Resolves the matching solution dynamically from the survey's Run, instead of
   * relying on a possibly-stale rawSurvey.Solution reference. Returns null when
   * no solution covers the survey's depth+pump-status (e.g. after a solution was
   * deleted and not re-added) — this is the signal the workbench launch uses to
   * abort with the "Some surveys have no necessary input data" error, matching WPF.
   */
  private findSolutionForRawSurveyDynamic(rawSurvey: RawSurvey): Solution | null {
    if (!rawSurvey || !rawSurvey.Run || !Array.isArray(rawSurvey.Run.Solutions)) {
      return null;
    }
    const pumpStatus: MxSSurveyPumpStatus = rawSurvey.CorrectedSurvey
      ? rawSurvey.CorrectedSurvey.PumpStatus
      : rawSurvey.PumpStatus;
    const depth = rawSurvey.Depth;

    const candidates = rawSurvey.Run.Solutions.filter((s: Solution) =>
      depth >= s.StartDepth &&
      depth < s.EndDepth &&
      ((s.AllowedPumpStatus & pumpStatus) === pumpStatus)
    );
    if (candidates.length === 0) return null;
    if (candidates.length === 1) return candidates[0];

    // Multiple matches → resolve by pump-status precedence (mirrors show-solutions.findBestPumpStatusMatch)
    const byFilter = (f: MxSPumpStatusFilter) => candidates.find(c => c.PumpStatusFilter === f) || null;
    switch (pumpStatus) {
      case MxSSurveyPumpStatus.NA:
        return byFilter(MxSPumpStatusFilter.NAandOff) || byFilter(MxSPumpStatusFilter.All);
      case MxSSurveyPumpStatus.On:
        return byFilter(MxSPumpStatusFilter.On) || byFilter(MxSPumpStatusFilter.All);
      case MxSSurveyPumpStatus.Off:
        return byFilter(MxSPumpStatusFilter.Off) || byFilter(MxSPumpStatusFilter.NAandOff) || byFilter(MxSPumpStatusFilter.All);
      default:
        return candidates[0];
    }
  }

  /**
   * Check if a service includes Cazandra
   */
  public isCazandraService(service: MxSSolutionService): boolean {
    return this.CAZANDRA_SERVICES.includes(service);
  }

  /**
   * Check if AziType should be editable for a given solution
   */
  public isAziTypeEditable(solution: Solution): boolean {
    if (!solution || !solution.Service) {
      return true; // Default to editable if no solution
    }
    return !this.isCazandraService(solution.Service);
  }
}

function parseXmlData(data: any): Well {
  throw new Error('Function not implemented.');
}



