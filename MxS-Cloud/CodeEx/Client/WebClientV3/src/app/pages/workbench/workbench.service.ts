import { EventEmitter, Injectable } from '@angular/core';
import * as _ from 'lodash';
import { BehaviorSubject, forkJoin, of } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { NzModalService } from 'ng-zorro-antd/modal';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { CommunicationService } from 'src/app/services/communication.service';
import { Well } from 'src/app/models/Well';
import { SaveWellService } from 'src/app/services/save-well.service';
import { AziErrorInitializationService } from './azi-error-initialization.service';
import { MxSNorthReference } from 'src/app/enums/MxSNorthReference';
import { NorthReferencePipe } from 'src/app/pipes/north-reference.pipe';
import * as pako from 'pako';

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

@Injectable({
  providedIn: 'root',
})

export class WorkbenchService {

  // Shared table height across all workbench tabs (Grid/Chart splitter)
  public sharedTableHeight: number = 300;

  public pumpStatus: number = 0;
  public icarusData: any;
  public icarusFilteredData: any;
  public cazOneData: any;
  public cazOneFilteredData: any;
  public cazTwoData: any;
  public cazTwoFilteredData: any;
  public aziErrorData: any;
  public aziErrorFilteredData: any;
  public chartData: any;
  public filteredPupStatusSurvey: any[] = [];
  public referenceSurveys: any[] = [];
  chartStateChanged = new BehaviorSubject<any>(null);
  isDataProcessed = new EventEmitter<boolean>();
  isPumpStatusChanged = new EventEmitter<boolean>();
  isWorkbenchDataLoaded = new EventEmitter<boolean>()
  allDataReadyForDisplay = new EventEmitter<boolean>(); // New event to signal UI can display
  pumpStatusChanged = new EventEmitter<{ currTab: string, filterVariable: string, event: number, filteredPupStatusSurvey: any[], syncOnly?: boolean, processAllTabs?: boolean }>();
  private pendingDataProcessing: number = 0; // Track how many tabs are being processed
  public selectedWellData: Well = new Well();
  public receivedSelectedSolution: any = null;
  // Separate solution clones per module (matching WPF architecture)
  public icarusSolution: any = null;
  public cazOneSolution: any = null;
  public cazTwoSolution: any = null;
  public aziErrorSolution: any = null;
  public IcarusExcludedSurvey: string;
  public IcarusInputData: Well = new Well();
  public CazTwoInputData: Well = new Well();
  public cazOneDataForTable: Array<any> = new Array<any>()
  selectedSurveys: any;
  public gravity: any;
  public compressedWell: any;
  public isPlanSurveys: boolean = false;
  public storedPlanSurveys: any[] = []; // Workbench's own copy of plan surveys (independent from parent)
  public consecutiveStations: number;

  // Store user-modified MSA State values (matching WPF Solution properties)
  // Format: Map<depth-datetime, msaState> for quick lookup
  private icarusMsaStateMap: Map<string, number> = new Map();
  private cazOneMsaStateMap: Map<string, number> = new Map();
  private cazTwoMsaStateMap: Map<string, number> = new Map();
  private aziErrorMsaStateMap: Map<string, number> = new Map();

  // Flags to track if data is loading or loaded
  public isIcarusLoading: boolean = false;
  public isCazOneLoading: boolean = false;
  public isCazTwoLoading: boolean = false;
  public isAziErrorLoading: boolean = false;

  // Flag to prevent duplicate initialization
  private isInitialized: boolean = false;

  // Track calculation errors per tab
  public cazandraSettings = { deltaBe: 0, deltaDip: 0 };
  public hasCalculationError: Map<string, string> = new Map(); // Map<tabName, errorMessage>

  // Defer processing flag - controls auto-processing on MSA state changes
  public isDeferProcessing: boolean = true;

  // Event to trigger input sidebar processing (used for MSA auto-processing)
  public triggerProcessing = new EventEmitter<void>();

  private northRefPipe = new NorthReferencePipe();

  constructor(
    public _internalUserCommonService: InternalUserCommonService,
    public _communicationService: CommunicationService,
    public _saveWellService: SaveWellService,
    private _notification: NzNotificationService,
    private _modal: NzModalService,
    private aziErrorInitService: AziErrorInitializationService

  ) {
    this.initializeSelectedWell()
  }

  public initializeSelectedWell(): void {
    // Remove any existing listeners to avoid duplicates
    window.removeEventListener('message', this.handleMessage);

    // Add the message listener
    window.addEventListener('message', this.handleMessage);

    // Also check if we're in a child window and request data from parent
    if (window.opener) {
      window.opener.postMessage({ type: 'WORKBENCH_READY' }, '*');
    }
  }

  private handleMessage = (event: MessageEvent) => {
    if (event.data && event.data.selectedWellData) {
      // Prevent duplicate processing
      if (this.isInitialized || this.pendingDataProcessing > 0) {
        return;
      }

      try {
        this.isInitialized = true;
        this._internalUserCommonService.activeWorkbenchTab = event.data.tabIndex
        this._internalUserCommonService.selectedSurveys = event.data.selectedSurveys
        this.selectedWellData = _.cloneDeep(event.data.selectedWellData);
        this.receivedSelectedSolution = _.cloneDeep(event.data.selectedSolution);
        this.compressedWell = event.data.compressedWell
        this.isPlanSurveys = event.data.isPlanSurveys

        // Store workbench's own copy of plan surveys (independent from parent)
        if (this.isPlanSurveys) {
          this.storedPlanSurveys = _.cloneDeep(event.data.selectedSurveys);
        }

        // Capture consecutive stations from message data
        if (event.data.consecutiveStations !== undefined) {
          this.consecutiveStations = event.data.consecutiveStations;
        }
        // Store the pump status changes from surveys component (deep cloned to prevent shared reference)
        this._internalUserCommonService.workbenchPumpStatus = _.cloneDeep(event.data.workbenchPumpStatus);

        // Set IcarusSolution type based on active module (matches WPF UpdateSolution)
        this.setIcarusSolutionType(this.receivedSelectedSolution);

        this.processSelectedWellData();

        // Load all workbench data at once with single loader
        const activeTabIndex = event.data.tabIndex;

        // Initialize AziError solution BEFORE API call (matching WPF Initialize pattern)
        this.initializeAziErrorSolutionBeforeLoad()
          .then(() => {
            this.loadAllWorkbenchDataAtOnce(activeTabIndex);

            this.isWorkbenchDataLoaded.emit(true);
          })
          .catch(error => {
            console.error('❌ AZI ERROR INITIALIZATION FAILED', error);
            // Still load data even if initialization fails
            this.loadAllWorkbenchDataAtOnce(activeTabIndex);
            this.isWorkbenchDataLoaded.emit(true);
          });
      } catch (error) {

        this.isInitialized = false; // Reset on error
      }
    }
  }

  // Process selected well data after receiving it
  private processSelectedWellData(): void {
    this.selectedWellData.Runs.forEach((wellData) => {
      wellData.RawSurveys.sort((a, b) => a.Depth - b.Depth);
    });

    this.IcarusInputData = _.cloneDeep(this.selectedWellData);
    this.CazTwoInputData = _.cloneDeep(this.selectedWellData);

    // Initialize MSA state maps from solution after referenceSurveys are available
    // This will be called again after loadAllWorkbenchDataAtOnce sets referenceSurveys
  }

  /**
   * Initialize module solutions before loading workbench data
   * Creates 4 separate solution clones (matching WPF architecture)
   * ONLY AziError gets full 9-step initialization
   * All others get clones with circular references removed
   */
  private async initializeAziErrorSolutionBeforeLoad(): Promise<void> {
    if (!this.receivedSelectedSolution || !this.selectedWellData) {
      return;
    }

    try {
      const selectedSurveys = this._internalUserCommonService.selectedSurveys || [];

      // Create ALL 4 solution clones with circular references removed
      // Icarus: Trans solution (IcarusSolution = 1)
      this.icarusSolution = this.removeCircularReferences(this.receivedSelectedSolution);
      this.icarusSolution.IcarusSolution = 1; // Trans

      // Cazandra1: RAW solution (IcarusSolution = 4)
      this.cazOneSolution = this.removeCircularReferences(this.receivedSelectedSolution);
      this.cazOneSolution.IcarusSolution = 4; // RAW

      // Cazandra2: RAW solution (IcarusSolution = 4)
      this.cazTwoSolution = this.removeCircularReferences(this.receivedSelectedSolution);
      this.cazTwoSolution.IcarusSolution = 4; // RAW

      // AziError: Full 9-step initialization (also removes circular refs internally)
      this.aziErrorSolution = await this.aziErrorInitService.initializeAziErrorSolution(
        _.cloneDeep(this.receivedSelectedSolution),
        this.selectedWellData,
        selectedSurveys
      );

      // ✅ FIX: Set AziErrorSurveySource based on survey type for ALL solutions
      // For plan surveys: AziErrorSurveySource = 3 (MxSAziErrorSurveySource.Plan)
      // For corrected surveys: AziErrorSurveySource = 0 (MxSAziErrorSurveySource.Surveys)
      const aziErrorSurveySource = this.isPlanSurveys ? 3 : 0;
      this.icarusSolution.AziErrorSurveySource = aziErrorSurveySource;
      this.cazOneSolution.AziErrorSurveySource = aziErrorSurveySource;
      this.cazTwoSolution.AziErrorSurveySource = aziErrorSurveySource;
      this.aziErrorSolution.AziErrorSurveySource = aziErrorSurveySource;

    } catch (error) {
      console.error('[WORKBENCH] ❌ ERROR during initialization:', error);
      // Fallback: Create basic clones if initialization fails
      if (!this.icarusSolution) {
        this.icarusSolution = this.removeCircularReferences(this.receivedSelectedSolution);
        this.icarusSolution.IcarusSolution = 1;
      }
      if (!this.cazOneSolution) {
        this.cazOneSolution = this.removeCircularReferences(this.receivedSelectedSolution);
        this.cazOneSolution.IcarusSolution = 4; // RAW
      }
      if (!this.cazTwoSolution) {
        this.cazTwoSolution = this.removeCircularReferences(this.receivedSelectedSolution);
        this.cazTwoSolution.IcarusSolution = 4; // RAW
      }
      if (!this.aziErrorSolution) {
        this.aziErrorSolution = this.removeCircularReferences(this.receivedSelectedSolution);
      }
    }
  }

  /**
   * Remove circular references from solution to prevent JSON serialization errors
   * Matches WPF pattern where Run, ASAPreconditionRules, ASARules are deleted
   */
  private removeCircularReferences(solution: any): any {
    const cleanSolution = _.cloneDeep(solution);
    if (cleanSolution?.Run) delete cleanSolution.Run;
    if (cleanSolution?.ASAPreconditionRules) delete cleanSolution.ASAPreconditionRules;
    if (cleanSolution?.ASARules) delete cleanSolution.ASARules;
    if (cleanSolution?.PlanSurveys) delete cleanSolution.PlanSurveys;
    if (cleanSolution?.CorrectedSurveys) delete cleanSolution.CorrectedSurveys;
    return cleanSolution;
  }

  // Initialize MSA state maps from solution properties (matching WPF behavior)
  private initializeMsaStateMapsFromSolution(): void {
    if (!this.receivedSelectedSolution) {
      return;
    }

    // Initialize Icarus map
    this.populateMsaStateMapFromSolution(
      this.icarusMsaStateMap,
      this.receivedSelectedSolution.IcarusIngoredSurveys,
      this.receivedSelectedSolution.IcarusExcludedSurveys,
      'Icarus'
    );

    // Initialize Caz1 map
    this.populateMsaStateMapFromSolution(
      this.cazOneMsaStateMap,
      this.receivedSelectedSolution.CazandraIngoredSurveys,
      this.receivedSelectedSolution.CazandraExcludedSurveys,
      'Cazandra'
    );

    // Initialize Caz2 map (separate from Caz1, even though they use same solution properties for initial load)
    this.populateMsaStateMapFromSolution(
      this.cazTwoMsaStateMap,
      this.receivedSelectedSolution.CazandraIngoredSurveys,
      this.receivedSelectedSolution.CazandraExcludedSurveys,
      'Cazandra'
    );

    // Initialize AziError map
    this.populateMsaStateMapFromSolution(
      this.aziErrorMsaStateMap,
      this.receivedSelectedSolution.AziErrorIgnoredSurveys,
      this.receivedSelectedSolution.AziErrorExcludedSurveys,
      'AziError'
    );
  }

  /**
   * Sets IcarusSolution type based on WorkBench module
   * Matches WPF UpdateSolution() behavior
   * Called ONLY during initialization (not during property changes)
   * 
   * IcarusSolution enum values:
   * 0 = TFC
   * 1 = Trans (Icarus, AziError)
   * 2 = SFE
   * 3 = OSS
   * 4 = RAW (Cazandra1, Cazandra2)
   */
  private setIcarusSolutionType(solution: any): void {
    if (!solution) {

      return;
    }

    // Get active tab name from index
    const activeTab = this.getTabNameFromIndex(this._internalUserCommonService.activeWorkbenchTab);

    // Default to Trans (used by Icarus, Cazandra2, AziError)
    let icarusSolutionType = 1; // Trans = 1

    // Cazandra1 uses RAW Icarus solution
    if (activeTab === 'Caz1') {
      icarusSolutionType = 4; // RAW = 4
    }

    solution.IcarusSolution = icarusSolutionType;

  }

  // Helper to normalize depth precision (fixes floating-point mismatch between solution and surveys)
  private normalizeDepth(depth: any): string {
    return Number(depth).toFixed(8);
  }

  // Populate MSA state map from solution's ignored/excluded survey ID strings
  private populateMsaStateMapFromSolution(
    map: Map<string, number>,
    ignoredIds: string,
    excludedIds: string,
    serviceName: string
  ): void {
    // Parse ignored survey IDs and set MSA state = 2
    // Format: "DateTime|Depth,DateTime|Depth" (e.g., "2011-02-15 22:48:03|2368,2011-02-15 23:28:07|2463")
    if (ignoredIds && ignoredIds.trim() !== '') {
      const pairs = ignoredIds.split(',');
      pairs.forEach(pair => {
        const parts = pair.trim().split('|');
        if (parts.length === 2) {
          const dateTime = parts[0].trim().replace(' ', 'T'); // Normalize: space -> T to match survey format
          const normalizedDepth = this.normalizeDepth(parts[1].trim()); // Normalize depth precision
          const key = `${normalizedDepth}-${dateTime}`;
          map.set(key, 2);  // 2 = Ignored
        }
      });
    }

    // Parse excluded survey IDs and set MSA state = 1
    if (excludedIds && excludedIds.trim() !== '') {
      const pairs = excludedIds.split(',');
      pairs.forEach(pair => {
        const parts = pair.trim().split('|');
        if (parts.length === 2) {
          const dateTime = parts[0].trim().replace(' ', 'T'); // Normalize: space -> T to match survey format
          const normalizedDepth = this.normalizeDepth(parts[1].trim()); // Normalize depth precision
          const key = `${normalizedDepth}-${dateTime}`;
          map.set(key, 1);  // 1 = Excluded
        }
      });
    }
  }

  // Load all workbench data at once with single loading indicator
  public loadAllWorkbenchDataAtOnce(activeTabIndex: number): void {
    // Initialize MSA state maps from solution BEFORE loading workbench data
    this.initializeMsaStateMapsFromSolution();

    const apiCalls: any = {};

    // Only load corrected survey tabs if not plan surveys
    if (!this.isPlanSurveys) {
      if (!this.icarusData && !this.isIcarusLoading) {
        // Wrap in catchError to handle per-request errors without failing forkJoin
        apiCalls['Icarus'] = this.getWorkbenchDataObservable('Icarus', 'icarusData').pipe(
          catchError(error => of({ _isError: true, _error: error, _tabName: 'Icarus' }))
        );
        this.isIcarusLoading = true;
      }
      if (!this.cazOneData && !this.isCazOneLoading) {
        apiCalls['Caz1'] = this.getWorkbenchDataObservable('Caz1', 'cazOneData').pipe(
          catchError(error => of({ _isError: true, _error: error, _tabName: 'Caz1' }))
        );
        this.isCazOneLoading = true;
      }
      if (!this.cazTwoData && !this.isCazTwoLoading) {
        apiCalls['Caz2'] = this.getWorkbenchDataObservable('Caz2', 'cazTwoData').pipe(
          catchError(error => of({ _isError: true, _error: error, _tabName: 'Caz2' }))
        );
        this.isCazTwoLoading = true;
      }
    }

    // Always load AziError if not already loaded
    if (!this.aziErrorData && !this.isAziErrorLoading) {
      apiCalls['AziError'] = this.getWorkbenchDataObservable('AziError', 'aziErrorData').pipe(
        catchError(error => of({ _isError: true, _error: error, _tabName: 'AziError' }))
      );
      this.isAziErrorLoading = true;
    }

    // If there are API calls to make, show single loader and load all at once
    if (Object.keys(apiCalls).length > 0) {
      loadingServiceShow(1, 'addwellbtn', true, 'Loading Workbench Data...');
      this.pendingDataProcessing = Object.keys(apiCalls).length;

      forkJoin(apiCalls).subscribe({
        next: (results) => {
          // Process each result (both success and error)
          Object.keys(results).forEach(tabName => {
            const response = results[tabName];
            this.processWorkbenchResponse(response, tabName);
          });

          // Don't hide loader yet - wait for UI to confirm data is displayed
          // The loader will be hidden when components subscribe to allDataReadyForDisplay
        },
        error: (error) => {
          // This should never happen since all errors are caught per-request with catchError
          loadingServiceHide('addwellbtn');
          this.isIcarusLoading = false;
          this.isCazOneLoading = false;
          this.isCazTwoLoading = false;
          this.isAziErrorLoading = false;
        },
        complete: () => {

        }
      });

    } else {

    }
  }

  // Helper method to get workbench data as observable (without subscribing)
  private getWorkbenchDataObservable(activeTab: string, variable: string) {
    let selectedSurveys: any[];
    let selectedSurveyIds: any[];

    // Validate that we have selected surveys before proceeding
    if (!this._internalUserCommonService.selectedSurveys ||
      this._internalUserCommonService.selectedSurveys.length === 0) {
      console.error('❌ No selected surveys available');
      throw new Error('No selected surveys available');
    }

    if (this.filteredPupStatusSurvey.length > 0) {
      selectedSurveyIds = this.filteredPupStatusSurvey.map(survey => survey.CorrectedSurvey.Id);
      selectedSurveys = this.filteredPupStatusSurvey.map(item => ({
        Id: item.CorrectedSurvey.Id,
        Depth: item.CorrectedSurvey.Depth,
        DateTime: item.CorrectedSurvey.DateTime,
        NomBt: item.CorrectedSurvey.NomBt || item.NomBt || 0,
        NomDip: item.CorrectedSurvey.NomDip || item.NomDip || 0,
        NomDeclination: item.CorrectedSurvey.NomDeclination || item.NomDeclination || 0,
        NomGrid: item.CorrectedSurvey.NomGrid || item.NomGrid || 0,
      }));
    } else {
      // For plan surveys, use workbench's stored copy when available (Process button flow)
      // For initial launch, storedPlanSurveys will be populated so this works for both scenarios
      const sourceSurveys = (this.isPlanSurveys && this.storedPlanSurveys.length > 0)
        ? this.storedPlanSurveys
        : this._internalUserCommonService.selectedSurveys;

      selectedSurveys = sourceSurveys;
      const lastSurvey = this.getLastSurvey(selectedSurveys);
      let referenceSurveys = this.getReferenceSurveys(lastSurvey, selectedSurveys);
      this.referenceSurveys = referenceSurveys;

      if (this.isPlanSurveys) {
        selectedSurveyIds = referenceSurveys.map(survey => survey.Id);
        selectedSurveys = referenceSurveys.map(item => ({
          Id: item.Id,
          Depth: item.Depth,
          DateTime: item.DateTime,
          NomBt: item.NomBt || 0,
          NomDip: item.NomDip || 0,
          NomDeclination: item.NomDeclination || 0,
          NomGrid: item.NomGrid || 0,
        }));
      } else {
        selectedSurveyIds = referenceSurveys.map(survey => survey.CorrectedSurvey.Id);
        selectedSurveys = referenceSurveys.map(item => ({
          Id: item.CorrectedSurvey.Id,
          Depth: item.CorrectedSurvey.Depth,
          DateTime: item.CorrectedSurvey.DateTime,
          NomBt: item.CorrectedSurvey.NomBt || item.NomBt || 0,
          NomDip: item.CorrectedSurvey.NomDip || item.NomDip || 0,
          NomDeclination: item.CorrectedSurvey.NomDeclination || item.NomDeclination || 0,
          NomGrid: item.CorrectedSurvey.NomGrid || item.NomGrid || 0,
        }));
      }
    }

    // Final validation before creating payload
    if (!selectedSurveys || selectedSurveys.length === 0) {
      throw new Error(`No surveys available for ${activeTab} workbench data`);
    }

    let service;
    let serviceTitle;

    // Handle special CAZANDRA case (shared call for both Caz1 and Caz2)
    if (activeTab === 'CAZANDRA') {
      service = 'CAZANDRA';
      serviceTitle = 'Caz1';
    } else if (activeTab === 'Caz1' || activeTab === 'Caz2') {
      service = 'CAZANDRA';
      serviceTitle = activeTab;
    } else {
      service = activeTab;
      serviceTitle = activeTab;
    }

    // Get module-specific solution
    const moduleSolution = this.getModuleSolution(activeTab);

    // Deep clone solution to prevent mutation across parallel API calls
    let cleanSolution = null;
    if (moduleSolution) {
      try {
        cleanSolution = JSON.parse(JSON.stringify(moduleSolution));
      } catch (e) {
        cleanSolution = _.cloneDeep(moduleSolution);
      }

      // Remove survey collections that have circular refs
      delete cleanSolution.PlanSurveys;
      delete cleanSolution.CorrectedSurveys;
      delete cleanSolution.Run;
      delete cleanSolution.ASAPreconditionRules;
      delete cleanSolution.ASARules;
    }

    // Clone CompressedWell to prevent shared reference mutation
    const safeCompressedWell = this.compressedWell ? _.cloneDeep(this.compressedWell) : null;

    const payload = this.isPlanSurveys
      ? {
        ServiceTitle: serviceTitle,
        Service: service.toUpperCase(),
        CorrectedSurveys: [],
        CorrectedSurveyIds: [],
        PlanSurveys: selectedSurveys,
        CompressedWell: safeCompressedWell,
        AziErrorSurveySource: cleanSolution?.AziErrorSurveySource ?? 3,
        AziErrorSettings: {
          IsTotalDeclinationOption: cleanSolution?.IsTotalDeclinationOption ?? false
        },
        IcarusSettings: {
          IcarusDGx: cleanSolution?.IcarusDGx ?? 0,
          IcarusDGy: cleanSolution?.IcarusDGy ?? 0,
          IcarusDGz: cleanSolution?.IcarusDGz ?? 0,
          IcarusSFGx: cleanSolution?.IcarusSFGx ?? 0,
          IcarusSFGy: cleanSolution?.IcarusSFGy ?? 0
        },
        CazandraSettings: { DeltaBe: this.cazandraSettings.deltaBe, DeltaDip: this.cazandraSettings.deltaDip },
        InputSolution: cleanSolution,
        InputSolutionId: cleanSolution?.Id || this.selectedWellData.Runs[0]?.Solutions[0]?.Id
      }
      : {
        ServiceTitle: serviceTitle,
        Service: service.toUpperCase(),
        CorrectedSurveys: selectedSurveys,
        CorrectedSurveyIds: selectedSurveyIds,
        PlanSurveys: [],
        CompressedWell: safeCompressedWell,
        AziErrorSurveySource: cleanSolution?.AziErrorSurveySource ?? 3,
        AziErrorSettings: {
          IsTotalDeclinationOption: cleanSolution?.IsTotalDeclinationOption ?? false
        },
        IcarusSettings: {
          IcarusDGx: cleanSolution?.IcarusDGx ?? 0,
          IcarusDGy: cleanSolution?.IcarusDGy ?? 0,
          IcarusDGz: cleanSolution?.IcarusDGz ?? 0,
          IcarusSFGx: cleanSolution?.IcarusSFGx ?? 0,
          IcarusSFGy: cleanSolution?.IcarusSFGy ?? 0
        },
        CazandraSettings: { DeltaBe: this.cazandraSettings.deltaBe, DeltaDip: this.cazandraSettings.deltaDip },
        InputSolution: cleanSolution,
        InputSolutionId: cleanSolution?.Id || this.selectedWellData.Runs[0]?.Solutions[0]?.Id
      };

    return this.isPlanSurveys
      ? this._communicationService.getWorkbenchPlanData('', payload)
      : this._communicationService.getWorkbenchData('', payload);
  }

  // Process workbench response (extracted from getWorkbench)
  private processWorkbenchResponse(response: any, activeTab: string): void {
    const variableMap = {
      'Icarus': 'icarusData',
      'Caz1': 'cazOneData',
      'Caz2': 'cazTwoData',
      'AziError': 'aziErrorData'
    };

    const variable = variableMap[activeTab];

    if (!variable) {
      return;
    }

    // Reset loading flag
    if (variable === 'icarusData') this.isIcarusLoading = false;
    else if (variable === 'cazOneData') this.isCazOneLoading = false;
    else if (variable === 'cazTwoData') this.isCazTwoLoading = false;
    else if (variable === 'aziErrorData') this.isAziErrorLoading = false;

    // Check if this is an error response from catchError
    if (response._isError) {
      this.handleWorkbenchError(response._error, activeTab, variable);
      this.decrementPendingAndCheckComplete();
      return;
    }
    if (response.Success) {
      // Check if API returned a warning message about solution service change
      // This matches WPF behavior where InputSurveys are returned with a message
      if (response._messages && response._messages.length > 0) {
        const message = response._messages[0];
        // Check if message is about solution service change or requires user acknowledgment
        if (message && (message.toLowerCase().includes('service') ||
          message.toLowerCase().includes('solution') ||
          message.toLowerCase().includes('change'))) {
          // Show notification about the change
          this._notification.warning('Solution Service Changed', message, { nzDuration: 5000 });
        }
      }

      // When backend validation fails (e.g., Caz needs 9 surveys but only 3 sent),
      // backend returns InputSurveys: null. In this case, we need to ensure
      // InputSurveys is set to empty array so the processing methods will
      // transform from filteredPupStatusSurvey (matching WPF behavior).
      if (response.Data && response.Data.InputSurveys === null && this.filteredPupStatusSurvey.length > 0) {
        response.Data.InputSurveys = [];
      }

      // Deep clone response data to prevent shared reference issues between Caz1 and Caz2
      this[variable] = _.cloneDeep(response.Data);

      // Clear any previous calculation errors for successful response
      this.hasCalculationError.delete(activeTab);

      // Handle Icarus special processing
      if (variable === "icarusData") {
        this.processIcarusInputSurveys(variable, activeTab);
      }
      // Handle Cazandra (Caz1/Caz2)
      else if (variable === "cazOneData" || variable === "cazTwoData") {
        this.processCazandraInputSurveys(variable, activeTab);
      }
      else {
        // For AziError or other services, just setData and emit
        this.setData(this[variable], activeTab);
        this.chartStateChanged.next(response.Data);
      }

      // Decrement pending counter and hide loader when all done
      this.decrementPendingAndCheckComplete();
    } else {
      // Handle failure response - extract clean error message
      this.handleWorkbenchError(response, activeTab, variable);
      this.decrementPendingAndCheckComplete();
    }
  }

  // Helper method to initialize empty data structure and build InputSurveys
  private buildFallbackInputSurveys(activeTab: string, variable: string): void {
    if (activeTab === 'Icarus') {
      this[variable] = {
        InputSurveys: [],
        TfcDatas: [],
        TxyDatas: [],
        SfeDatas: [],
        DiyDatas: [],
        RawDatas: []
      };
      this.processIcarusInputSurveys(variable, activeTab);
    } else if (activeTab === 'Caz1' || activeTab === 'Caz2') {
      this[variable] = {
        InputSurveys: [],
        TfcDatas: [],
        TxyDatas: [],
        SfeDatas: [],
        DiyDatas: [],
        RawDatas: []
      };
      this.processCazandraInputSurveys(variable, activeTab);
    } else if (activeTab === 'AziError') {
      this[variable] = {
        InputSurveys: [],
        TfcDatas: [],
        TxyDatas: [],
        SfeDatas: [],
        DiyDatas: [],
        RawDatas: []
      };
    }
  }

  // Extract and handle workbench errors
  private handleWorkbenchError(error: any, activeTab: string, variable: string): void {
    let errorMessage = 'Failed to process workbench data';

    // Extract error message from different possible structures
    if (error._messages && error._messages.length > 0) {
      // API response with _messages array
      errorMessage = error._messages[0];
    } else if (error.error) {
      // HTTP error response
      if (typeof error.error === 'string') {
        errorMessage = error.error;
      } else if (error.error._messages && error.error._messages.length > 0) {
        errorMessage = error.error._messages[0];
      } else if (error.error.message) {
        errorMessage = error.error.message;
      }
    } else if (error.message) {
      errorMessage = error.message;
    }

    // ALWAYS create empty data structure to prevent undefined errors in components
    this[variable] = {
      InputSurveys: [],
      TfcDatas: [],
      TxyDatas: [],
      SfeDatas: [],
      DiyDatas: [],
      RawDatas: []
    };

    // Extract the clean error message from stack trace
    // Example: "Compute Cazandra error: IFR1 has not been calculated! at Sperry.MxS..."
    // Extract only: "IFR1 has not been calculated!"
    if (errorMessage.includes(':')) {
      const parts = errorMessage.split(':');
      if (parts.length > 1) {
        // Get the message after the first colon and before " at "
        let cleanMessage = parts[1].trim();
        if (cleanMessage.includes(' at ')) {
          cleanMessage = cleanMessage.split(' at ')[0].trim();
        }
        // Remove duplicate text (e.g., "IFR1 has not been calculated! IFR1 has not been calculated!")
        const words = cleanMessage.split('!');
        if (words.length > 1 && words[0].trim() === words[1].trim()) {
          cleanMessage = words[0].trim() + '!';
        }
        errorMessage = cleanMessage;
      }
    }

    // Check if error is related to calculation/service issues (show modal popup)
    const isCalculationError = errorMessage.toLowerCase().includes('has not been calculated') ||
      errorMessage.toLowerCase().includes('ifr1') ||
      errorMessage.toLowerCase().includes('ifr2') ||
      errorMessage.toLowerCase().includes('mfm') ||
      errorMessage.toLowerCase().includes('compute') ||
      (errorMessage.toLowerCase().includes('index') && errorMessage.toLowerCase().includes('out of range')) ||
      (errorMessage.toLowerCase().includes('value cannot be null') || errorMessage.toLowerCase().includes('parameter'));

    if (isCalculationError) {
      // Store the error message for this tab
      this.hasCalculationError.set(activeTab, errorMessage);

      // Build fallback InputSurveys data using helper method
      this.buildFallbackInputSurveys(activeTab, variable);

      // Show simple modal popup for user notification
      this._modal.error({
        nzTitle: 'MaxSurvey',
        nzContent: errorMessage,
        nzOkText: 'OK',
        nzWidth: 400,
        nzMaskClosable: false,
        nzOnOk: () => {
          // Data already built above, just emit refresh event
          this.allDataReadyForDisplay.emit(true);
        }
      });
    }
  }

  // Public method to show calculation error popup (called from components)
  public showCalculationErrorPopup(errorMessage: string, activeTab: string): void {
    const variableMap = {
      'Icarus': 'icarusData',
      'Caz1': 'cazOneData',
      'Caz2': 'cazTwoData',
      'AziError': 'aziErrorData'
    };

    const variable = variableMap[activeTab];
    if (!variable) return;

    // Build fallback data using helper method
    this.buildFallbackInputSurveys(activeTab, variable);

    this._modal.error({
      nzTitle: 'MaxSurvey',
      nzContent: errorMessage,
      nzOkText: 'OK',
      nzWidth: 400,
      nzMaskClosable: false,
      nzOnOk: () => {
        // Data already built above, just emit refresh event
        this.allDataReadyForDisplay.emit(true);
      }
    });
  }

  // Decrement pending data processing counter and hide loader when complete
  private decrementPendingAndCheckComplete(): void {
    this.pendingDataProcessing--;
    if (this.pendingDataProcessing <= 0) {
      this.pendingDataProcessing = 0;
      // Small delay to ensure UI has time to render
      setTimeout(() => {
        loadingServiceHide('addwellbtn');
        this.allDataReadyForDisplay.emit(true);
      }, 300);
    }
  }

  // Extract Icarus InputSurveys processing
  public processIcarusInputSurveys(variable: string, activeTab: string): void {
    // ⭐ Safety check: Ensure variable data structure exists
    if (!this[variable]) {
      return;
    }

    if (this.filteredPupStatusSurvey.length > 0) {
      let icarusData = [];
      // FIXED: Removed duplicate depth filtering to display all measurements including duplicates with different DateTime
      // This allows charts and datagrid to show all surveys at the same depth when they have different timestamps
      // ⭐ Clone to avoid mutation during parallel processing
      const safeSurveys = [...this.filteredPupStatusSurvey];
      safeSurveys.forEach(inputSurvey => {
        const { CorrectedSurvey: { Depth, MsaState, Gx, Gy, Gz, DateTime } } = inputSurvey;
        icarusData.push({ Depth, MsaState, Gx: Gx || 0, Gy: Gy || 0, Gz: Gz || 0, DateTime: DateTime || null });
      });
      icarusData.sort((a, b) => a.Depth - b.Depth);
      this[variable].InputSurveys = icarusData;
      // Restore MSA State from stored map before displaying
      this.restoreMsaStateFromMap(activeTab, this[variable].InputSurveys, 'InputSurveys');
      this.setData(this[variable], activeTab);
    } else if (this.referenceSurveys && this.referenceSurveys.length > 0) {
      let icarusData = [];
      // ⭐ Clone to avoid mutation during parallel processing
      const safeSurveys = [...this.referenceSurveys];
      safeSurveys.forEach(inputSurvey => {
        const { CorrectedSurvey: { Depth, MsaState, Gx, Gy, Gz, DateTime } } = inputSurvey;
        icarusData.push({ Depth, MsaState, Gx: Gx || 0, Gy: Gy || 0, Gz: Gz || 0, DateTime: DateTime || null });
      });
      icarusData.sort((a, b) => a.Depth - b.Depth);
      this[variable].InputSurveys = icarusData;
      // Restore MSA State from stored map before displaying
      this.restoreMsaStateFromMap(activeTab, this[variable].InputSurveys, 'InputSurveys');
      this.setData(this[variable], activeTab);
    } else {
      // ⭐ Safety check: no surveys available
      this[variable].InputSurveys = [];
      this.setData(this[variable], activeTab);
    }
    // Emit chart state changed after processing InputSurveys
    this.chartStateChanged.next(this[variable]);
  }

  // Extract Cazandra InputSurveys processing
  public processCazandraInputSurveys(variable: string, activeTab: string): void {
    // ⭐ Safety check: Ensure variable data structure exists
    if (!this[variable]) {
      return;
    }

    if (!this[variable].InputSurveys || this[variable].InputSurveys.length === 0) {
      let cazData = [];
      // Use filtered surveys if pump filter is active, otherwise use all referenceSurveys
      const surveysToProcess = this.filteredPupStatusSurvey.length > 0 ? this.filteredPupStatusSurvey : this.referenceSurveys;

      // ⭐ Safety check: ensure we have surveys to process
      if (!surveysToProcess || surveysToProcess.length === 0) {
        // Set empty InputSurveys to prevent errors
        this[variable].InputSurveys = [];
        this.setData(this[variable], activeTab);
        this.chartStateChanged.next(this[variable]);
        return;
      }

      // ⭐ Clone surveys to avoid mutation during parallel processing
      const safeSurveys = [...surveysToProcess];
      // Get QC limits from well (convert to number to prevent string concatenation)
      const btQcLimit = Number(this.selectedWellData?.BtQcLimit) || 0;
      const dipQcLimit = Number(this.selectedWellData?.DipQcLimit) || 0;
      const btDipQcLimit = Number(this.selectedWellData?.BtDipQcLimit) || 0;

      safeSurveys.forEach((inputSurvey, index) => {
        const { CorrectedSurvey: { Depth, MsaState, Gx, Gy, Gz, Bx, By, Bz, Dipe, Be, Decle, NomGrid, NomDip, NomBt, NomDeclination, DateTime } } = inputSurvey;
        // Use Be if available, otherwise fallback to NomBt (WPF uses Be field, but Angular may receive it as NomBt)
        const beValue = Number(Be ?? NomBt ?? 0);

        cazData.push({
          depth: Depth,
          msaState: MsaState ?? 0,
          gx: Gx || 0,
          gy: Gy || 0,
          gz: Gz || 0,
          bx: Bx || 0,
          by: By || 0,
          bz: Bz || 0,
          dipe: Dipe || 0,
          dipeMaxQc: Number(NomDip || 0) + dipQcLimit,  // NomDip + DipQc for "Dipe +QC" series (nominal value)
          dipeMinQc: Number(NomDip || 0) - dipQcLimit,  // NomDip - DipQc for "Dipe -QC" series (nominal value)
          btDipLimit: btDipQcLimit,  // Constant BtDipQcLimit for "BtDipe +QC" series
          be: beValue,
          beMaxQc: beValue + btQcLimit,  // Be + BtQc for "Be +QC" series
          beMinQc: beValue - btQcLimit,  // Be - BtQc for "Be -QC" series
          decle: Decle || 0,
          nomGrid: NomGrid || 0,
          nomDip: NomDip || 0,
          nomBt: NomBt || 0,
          nomDeclination: NomDeclination || 0,
          dateTime: DateTime || null
        });
      });
      cazData.sort((a, b) => a.depth - b.depth);
      this[variable].InputSurveys = _.cloneDeep(cazData);
      // Restore MSA State from stored map before displaying
      this.restoreMsaStateFromMap(activeTab, this[variable].InputSurveys, 'InputSurveys');
      this.setData(this[variable], activeTab);
    } else {
      // Get QC limits for adding calculated fields to existing data (convert to number to prevent string concatenation)
      const btQcLimit = Number(this.selectedWellData?.BtQcLimit) || 0;
      const dipQcLimit = Number(this.selectedWellData?.DipQcLimit) || 0;
      const btDipQcLimit = Number(this.selectedWellData?.BtDipQcLimit) || 0;

      // ALWAYS recalculate beMaxQc/beMinQc and dipeMaxQc/dipeMinQc for existing InputSurveys
      // API may return incorrect or missing calculated fields
      this[variable].InputSurveys.forEach((survey: any, index: number) => {
        const beValue = Number(survey.be ?? survey.Be ?? survey.nomBt ?? survey.NomBt ?? 0);
        const dipeValue = Number(survey.nomDip ?? survey.NomDip ?? 0);

        survey.be = beValue;
        survey.beMaxQc = beValue + btQcLimit;
        survey.beMinQc = beValue - btQcLimit;
        survey.dipeMaxQc = dipeValue + dipQcLimit;
        survey.dipeMinQc = dipeValue - dipQcLimit;
        survey.btDipLimit = btDipQcLimit;  // Constant BtDipQcLimit for "BtDipe +QC" series
      });

      // Restore MSA State even when InputSurveys exist
      this.restoreMsaStateFromMap(activeTab, this[variable].InputSurveys, 'InputSurveys');
      this.setData(this[variable], activeTab);
    }
    // Emit chart state changed after processing InputSurveys
    this.chartStateChanged.next(this[variable]);
  }

  private calculateRealTimeHsSpread(dataArray: any[], currentIndex: number, fieldName: string): { value: number | null, status: number } {
    // Match WPF: HSSpreadLimit = 0.5 (NOT 0.00035)
    const HSSpreadLimit = 0.5;
    const element = dataArray[currentIndex];
    const spreadField = fieldName === 'hsd' ? 'hsdSpread' : 'hsSpread';
    const statusField = fieldName === 'hsd' ? 'hsdSpreadStatus' : 'hsSpreadStatus';

    // Backend provides HsdSpread values - use them and set status (matching WPF SetRawDataStatus)
    if (element[spreadField] !== null && element[spreadField] !== undefined) {
      const spreadValue = element[spreadField];
      
      // Handle invalid values (NaN or non-numeric)
      if (isNaN(spreadValue)) {
        return { value: null, status: 0 };
      }
      
      // WPF IcaProcessor.LoadRawData: nullifies 0 values
      if (spreadValue === 0) {
        return { value: null, status: 0 };
      }
      
      // WPF SetRawDataStatus: if (rawdata.HsdSpread != null && rawdata.HsdSpread.Value < 0.5)
      let status = element[statusField] || 0;
      if (spreadValue < HSSpreadLimit) {
        status = 3; // OutOfLimitHSSpread
      }
      return {
        value: spreadValue,
        status: status
      };
    }

    // If backend didn't provide value, return null (don't calculate client-side)
    // WPF expects backend to calculate HsdSpread
    return { value: null, status: 0 };
  }

  /**
   * Fix missing azLcTrue/azScTrue/azLcMavTrue values using existing pipe logic
   * Backend calculates these for TfcDatas but NOT for TxyDatas, SfeDatas, DiyDatas
   */
  private fixMissingAzimuthTrueValues(data: any): void {
    if (!this.selectedWellData) return;

    const northRef = this.selectedWellData.NorthReference;
    const wellGridConvergence = this.selectedWellData.GridConvergence || 0;

    // Process each data array
    ['TxyDatas', 'SfeDatas', 'DiyDatas', 'RawDatas', 'OSS'].forEach(arrayName => {
      const array = data[arrayName];
      if (array && Array.isArray(array)) {
        array.forEach(item => {
          const declination = item.decle || 0;
          const itemConvergence = item.conve;

          // Use existing pipe's transform logic (returns string, so parse back to number)
          if (item.azLc != null) {
            const result = this.northRefPipe.transform(item.azLc, northRef, wellGridConvergence, declination, itemConvergence, 4);
            item.azLcTrue = parseFloat(result);
          }
          if (item.azSc != null) {
            const result = this.northRefPipe.transform(item.azSc, northRef, wellGridConvergence, declination, itemConvergence, 4);
            item.azScTrue = parseFloat(result);
          }
          if (item.azLcMAv != null) {
            const result = this.northRefPipe.transform(item.azLcMAv, northRef, wellGridConvergence, declination, itemConvergence, 4);
            item.azLcMavTrue = parseFloat(result);
          }
        });
      }
    });
  }

  public setData(data: Object, service: string) {
    switch (service) {
      case 'Icarus':
        this.icarusFilteredData = { ...data };

        // Apply north reference conversion using existing pipe logic
        this.fixMissingAzimuthTrueValues(this.icarusFilteredData);

        // Restore MSA State for all data arrays (not just InputSurveys)
        this.restoreMsaStateForAllArrays('Icarus', this.icarusFilteredData);

        if (this.icarusFilteredData.RawDatas) {
          const dataRowCount = this.icarusFilteredData.RawDatas.length - 3;
          this.icarusFilteredData.RawDatas.forEach((element: any, index: number) => {
            if (index < dataRowCount) {
              const result = this.calculateRealTimeHsSpread(this.icarusFilteredData.RawDatas, index, 'hsd');
              element.hsdSpread = result.value;
              element.hsdSpreadStatus = result.status;
            }
          });
        }
        //  this.setPumpStatus("icarusData", 'icarusFilteredData', this.pumpStatus)
        this.chartStateChanged.next(this.icarusFilteredData)
        break;

      case 'Caz1':
        this.cazOneFilteredData = { ...data };

        // Apply north reference conversion using existing pipe logic
        this.fixMissingAzimuthTrueValues(this.cazOneFilteredData);

        // Restore MSA State for all data arrays (not just InputSurveys)
        this.restoreMsaStateForAllArrays('Caz1', this.cazOneFilteredData);

        if (this.cazOneFilteredData.RawDatas) {
          const dataRowCount = this.cazOneFilteredData.RawDatas.length - 3;
          this.cazOneFilteredData.RawDatas.forEach((element: any, index: number) => {
            if (index < dataRowCount) {
              const result = this.calculateRealTimeHsSpread(this.cazOneFilteredData.RawDatas, index, 'hsd');
              element.hsdSpread = result.value;
              element.hsdSpreadStatus = result.status;
            }
          });
        }
        //  this.setPumpStatus("cazOneData", 'cazOneFilteredData', this.pumpStatus)
        this.chartStateChanged.next(this.cazOneFilteredData)
        break;
      case 'Caz2':
        this.cazTwoFilteredData = { ...data };

        // Apply north reference conversion using existing pipe logic
        this.fixMissingAzimuthTrueValues(this.cazTwoFilteredData);

        // Restore MSA State for all data arrays (not just InputSurveys)
        this.restoreMsaStateForAllArrays('Caz2', this.cazTwoFilteredData);

        if (this.cazTwoFilteredData.RawDatas) {
          const dataRowCount = this.cazTwoFilteredData.RawDatas.length - 3;
          this.cazTwoFilteredData.RawDatas.forEach((element, index) => {
            if (element.msaState == null)
              element.msaState = 0;

            if (index < dataRowCount) {
              const result = this.calculateRealTimeHsSpread(this.cazTwoFilteredData.RawDatas, index, 'hsd');
              element.hsdSpread = result.value;
              element.hsdSpreadStatus = result.status;
            }
          });
        }
        // this.setPumpStatus("cazTwoData", 'cazTwoFilteredData', this.pumpStatus)
        this.chartStateChanged.next(this.cazTwoFilteredData)
        break;
      case 'AziError':
        this.aziErrorFilteredData = { ...data };

        // Restore MSA State for all data arrays
        this.restoreMsaStateForAllArrays('AziError', this.aziErrorFilteredData);

        // this.setPumpStatus("aziErrorData", 'aziErrorFilteredData', this.pumpStatus)
        this.chartStateChanged.next(this.aziErrorFilteredData)
        break;
    }
  }

  public setPumpStatus(currTab: string, filterVariable: string, event: number): any[] {
    let resultArray: any[] = [];
    let RawSurveys = this._internalUserCommonService.selectedSurveys;
    const lastSurvey = this.getLastSurvey(RawSurveys);
    let referenceSurveys = this.getReferenceSurveys(lastSurvey, RawSurveys);

    // Apply pump status changes made in surveys component
    if (this._internalUserCommonService.workbenchPumpStatus) {
      referenceSurveys.forEach(survey => {
        const depth = survey.CorrectedSurvey?.Depth?.toString() || survey.Depth?.toString();
        if (depth && this._internalUserCommonService.workbenchPumpStatus[depth] !== undefined) {
          // Convert string to number to match filter comparisons
          const newPumpStatus = Number(this._internalUserCommonService.workbenchPumpStatus[depth]);
          if (survey.CorrectedSurvey) {
            survey.CorrectedSurvey.PumpStatus = newPumpStatus;
          }
          if (survey.PumpStatus !== undefined) {
            survey.PumpStatus = newPumpStatus;
          }
        }
      });
    }

    switch (event) {
      case 0: // All
        this.filteredPupStatusSurvey = referenceSurveys;
        break;
      case 1: // On - show ON and N/A
        this.filteredPupStatusSurvey = referenceSurveys.filter(x => x.CorrectedSurvey && (x.CorrectedSurvey.PumpStatus === 1 || x.CorrectedSurvey.PumpStatus === 0));
        break;
      case 2: // Off - show OFF and N/A
        this.filteredPupStatusSurvey = referenceSurveys.filter(x => x.CorrectedSurvey && (x.CorrectedSurvey.PumpStatus === 2 || x.CorrectedSurvey.PumpStatus === 0));
        break;
      case 4: // NAandOff - show N/A and OFF
        this.filteredPupStatusSurvey = referenceSurveys.filter(x => x.CorrectedSurvey && (x.CorrectedSurvey.PumpStatus === 0 || x.CorrectedSurvey.PumpStatus === 2));
        break;
      default:
        this.filteredPupStatusSurvey = referenceSurveys.filter(x => x.CorrectedSurvey && x.CorrectedSurvey.PumpStatus === event);
        break;
    }

    this.pumpStatusChanged.emit({ currTab, filterVariable, event, filteredPupStatusSurvey: this.filteredPupStatusSurvey });

    return resultArray;
  }

  // Validate survey count before processing (matching WPF CheckValidBeforeProcessSurvey)
  private validateSurveyCountBeforeProcess(surveyCount: number, forInit: boolean = false): boolean {
    // ⭐ Check for zero surveys first (WPF bug fix)
    if (surveyCount === 0) {
      if (!forInit) {
        this._notification.warning(
          'Pump Filter',
          'No surveys match the selected pump filter.'
        );
      }
      return false; // STOP - No API call
    }

    // Check minimum required surveys (if consecutiveStations is configured)
    //if (this.consecutiveStations && surveyCount < this.consecutiveStations) {
    //  if (!forInit) {
    //    this._notification.warning(
    //      'Insufficient Surveys',
    //      `Not enough surveys for MSA calculation. Required: ${this.consecutiveStations}, Available: ${surveyCount}`
    //    );
    //  }
    //  return false; // STOP - No API call
    //}

    return true; // Proceed with API call
  }

  // Reload all workbench data with pump-filtered surveys (matching WPF ReloadWorkBenchArea behavior)
  public reloadWorkbenchWithPumpFilter(event: number): void {
    // Update global pump status
    this.pumpStatus = event;
    // First, filter surveys based on pump status
    let RawSurveys = this._internalUserCommonService.selectedSurveys;
    const lastSurvey = this.getLastSurvey(RawSurveys);
    let referenceSurveys = this.getReferenceSurveys(lastSurvey, RawSurveys);

    // Apply pump status changes made in surveys component
    if (this._internalUserCommonService.workbenchPumpStatus) {
      referenceSurveys.forEach(survey => {
        const depth = survey.CorrectedSurvey?.Depth?.toString() || survey.Depth?.toString();
        if (depth && this._internalUserCommonService.workbenchPumpStatus[depth] !== undefined) {
          const newPumpStatus = Number(this._internalUserCommonService.workbenchPumpStatus[depth]);
          if (survey.CorrectedSurvey) {
            survey.CorrectedSurvey.PumpStatus = newPumpStatus;
          }
          if (survey.PumpStatus !== undefined) {
            survey.PumpStatus = newPumpStatus;
          }
        }
      });
    }

    // ⭐ CRITICAL: Update service's referenceSurveys so Caz tabs can fall back to it if needed
    this.referenceSurveys = referenceSurveys;

    // Filter surveys based on pump status
    switch (event) {
      case 0: // All
        this.filteredPupStatusSurvey = referenceSurveys;
        break;
      case 1: // On - show ON and N/A
        this.filteredPupStatusSurvey = referenceSurveys.filter(x => x.CorrectedSurvey && (x.CorrectedSurvey.PumpStatus === 1 || x.CorrectedSurvey.PumpStatus === 0));
        break;
      case 2: // Off - show OFF and N/A
        this.filteredPupStatusSurvey = referenceSurveys.filter(x => x.CorrectedSurvey && (x.CorrectedSurvey.PumpStatus === 2 || x.CorrectedSurvey.PumpStatus === 0));
        break;
      case 4: // NAandOff - show N/A and OFF
        this.filteredPupStatusSurvey = referenceSurveys.filter(x => x.CorrectedSurvey && (x.CorrectedSurvey.PumpStatus === 0 || x.CorrectedSurvey.PumpStatus === 2));
        break;
      default:
        this.filteredPupStatusSurvey = referenceSurveys.filter(x => x.CorrectedSurvey && x.CorrectedSurvey.PumpStatus === event);
        break;
    }

    // ⭐ VALIDATE BEFORE API CALL (matching WPF behavior)
    if (!this.validateSurveyCountBeforeProcess(this.filteredPupStatusSurvey.length, false)) {
      // Validation failed - clear results to avoid showing stale data
      this.clearResults();
      return; // NO API CALL
    }

    // Emit event to input-sidebar with processAllTabs flag
    // input-sidebar will call getWorkbenchInputProcess (Process API) for all tabs in parallel
    const tabName = this.getTabNameFromIndex(this._internalUserCommonService.activeWorkbenchTab);
    this.pumpStatusChanged.emit({
      currTab: tabName,
      filterVariable: 'filteredPupStatusSurvey',
      event: event,
      filteredPupStatusSurvey: this.filteredPupStatusSurvey,
      processAllTabs: true  // Process all tabs using Process API with current form values
    });
  }

  // Helper function to convert tab index to tab name
  private getTabNameFromIndex(tabIndex: number): string {
    const tabMap = ['Icarus', 'Caz1', 'Caz2', 'AziError'];
    return tabMap[tabIndex] || 'Icarus';
  }

  // Get module-specific solution (matching WPF architecture)
  private getModuleSolution(activeTab: string): any {
    switch (activeTab) {
      case 'Icarus':
        return this.icarusSolution || this.receivedSelectedSolution;
      case 'CAZANDRA':
        return this.cazOneSolution || this.receivedSelectedSolution;
      case 'Caz1':
        return this.cazOneSolution || this.receivedSelectedSolution;
      case 'Caz2':
        return this.cazTwoSolution || this.receivedSelectedSolution;
      case 'AziError':
        return this.aziErrorSolution || this.receivedSelectedSolution;
      default:
        return this.receivedSelectedSolution;
    }
  }

  getReferenceSurveys(lastSurvey: any, selectedSurveys: any[]): any[] {
    let result: any[];
    const getRunNumber = (survey: any) => survey?.Solution?.Run?.RunNumber ?? survey?.Run?.RunNumber;
    const lastRunNumber = getRunNumber(lastSurvey);
    result = selectedSurveys.filter(survey => getRunNumber(survey) === lastRunNumber);

    return this.referenceSurveys = result;
  }

  surveyComparer(a: any, b: any): number {
    if (a.someProperty < b.someProperty) return -1;
    if (a.someProperty > b.someProperty) return 1;
    return 0;
  }

  getLastSurvey(surveys: any[]): any {
    return surveys.sort(this.surveyComparer)[surveys.length - 1];
  }

  // Helper method to build comma-separated survey identifiers (matching WPF GetSelectedSurveyIDsRecord)
  private getSelectedSurveyIDsRecord(surveys: any[]): string {
    if (!surveys || surveys.length === 0) {
      return '';
    }

    const surveyIds = surveys
      .map(survey => {
        // Get the RawSurvey's SurveyIdentifier
        if (survey.CorrectedSurvey?.RawSurvey?.SurveyIdentifier) {
          return survey.CorrectedSurvey.RawSurvey.SurveyIdentifier;
        } else if (survey.RawSurvey?.SurveyIdentifier) {
          return survey.RawSurvey.SurveyIdentifier;
        } else if (survey.SurveyIdentifier) {
          return survey.SurveyIdentifier;
        }
        return null;
      })
      .filter(id => id !== null);

    return surveyIds.join(',');
  }

  // Update solution's ignored/excluded survey lists (matching WPF UpdateSolutionMsaState)
  private updateSolutionMsaState(service: string): void {
    if (!service || !this.receivedSelectedSolution || !this.referenceSurveys || this.referenceSurveys.length === 0) {
      return;
    }

    // Get current MSA state map for this service
    let msaStateMap: Map<string, number>;
    switch (service) {
      case 'Icarus':
        msaStateMap = this.icarusMsaStateMap;
        break;
      case 'Caz1':
        msaStateMap = this.cazOneMsaStateMap;
        break;
      case 'Caz2':
        msaStateMap = this.cazTwoMsaStateMap;
        break;
      case 'AziError':
        msaStateMap = this.aziErrorMsaStateMap;
        break;
      default:
        return;
    }

    // Build lists of ignored (MsaState = 1) and excluded (MsaState = 2) surveys
    const ignoredSurveys = [];
    const excludedSurveys = [];

    this.referenceSurveys.forEach(survey => {
      const correctedSurvey = survey.CorrectedSurvey || survey;
      const depth = correctedSurvey.Depth;
      const dateTime = correctedSurvey.DateTime;

      if (depth !== undefined && dateTime) {
        const normalizedDepth = this.normalizeDepth(depth); // Normalize depth precision
        const key = `${normalizedDepth}-${dateTime}`;
        const msaState = msaStateMap.get(key);

        // Check MSA state: 1 = Ignored, 2 = Excluded
        if (msaState === 1) {
          ignoredSurveys.push(survey);
        } else if (msaState === 2) {
          excludedSurveys.push(survey);
        }
      }
    });

    // Build comma-separated ID strings
    const ignoredIds = this.getSelectedSurveyIDsRecord(ignoredSurveys);
    const excludedIds = this.getSelectedSurveyIDsRecord(excludedSurveys);

    // Update solution properties (matching WPF SetMsaStateToSolution)
    this.setMsaStateToSolution(service, ignoredIds, excludedIds);
  }

  // Set MSA state to solution (matching WPF SetMsaStateToSolution)
  private setMsaStateToSolution(service: string, ignoredIds: string, excludedIds: string): void {
    if (!this.receivedSelectedSolution) {
      return;
    }

    switch (service) {
      case 'Icarus':
        this.receivedSelectedSolution.IcarusIngoredSurveys = ignoredIds;
        this.receivedSelectedSolution.IcarusExcludedSurveys = excludedIds;
        break;
      case 'Caz1':
      case 'Caz2':
        this.receivedSelectedSolution.CazandraIngoredSurveys = ignoredIds;
        this.receivedSelectedSolution.CazandraExcludedSurveys = excludedIds;
        break;
      case 'AziError':
        this.receivedSelectedSolution.AziErrorIgnoredSurveys = ignoredIds;
        this.receivedSelectedSolution.AziErrorExcludedSurveys = excludedIds;
        break;
    }
  }

  // Store MSA State change when user modifies it in Input grid (matching WPF UpdateMsaState)
  public storeMsaStateChange(service: string, depth: number, dateTime: string, msaState: number): void {
    const normalizedDepth = this.normalizeDepth(depth); // Normalize depth precision
    // Normalize DateTime to remove milliseconds for consistent matching
    const normalizedDateTime = dateTime.split('.')[0]; // Remove milliseconds
    const key = `${normalizedDepth}-${normalizedDateTime}`;

    switch (service) {
      case 'Icarus':
        this.icarusMsaStateMap.set(key, msaState);
        break;
      case 'Caz1':
        this.cazOneMsaStateMap.set(key, msaState);
        break;
      case 'Caz2':
        this.cazTwoMsaStateMap.set(key, msaState);
        break;
      case 'AziError':
        this.aziErrorMsaStateMap.set(key, msaState);
        break;
    }

    // Update solution's ignored/excluded survey lists (matching WPF behavior)
    this.updateSolutionMsaState(service);

    // ✅ Auto-process if defer processing is OFF (matching WPF behavior)
    // This triggers the input sidebar's onProcessInputClick() method
    if (!this.isDeferProcessing) {
      this.triggerProcessing.emit();
    }
  }

  // Restore MSA State for all data arrays (InputSurveys, RawDatas, TfcDatas, etc.)
  private restoreMsaStateForAllArrays(service: string, data: any): void {
    if (!data) return;

    // Restore MSA State for each array type
    const arrayNames = ['InputSurveys', 'RawDatas', 'TfcDatas', 'TxyDatas', 'SfeDatas', 'DiyDatas', 'OSS'];

    arrayNames.forEach(arrayName => {
      if (data[arrayName] && Array.isArray(data[arrayName]) && data[arrayName].length > 0) {
        this.restoreMsaStateFromMap(service, data[arrayName], arrayName);
      }
    });
  }

  // Restore MSA State from stored map after API reload (matching WPF UpdateInputSurveyMsaStateFromSetting)
  private restoreMsaStateFromMap(service: string, inputSurveys: any[], arrayName?: string): void {
    if (!inputSurveys || inputSurveys.length === 0) {
      return;
    }

    let msaStateMap: Map<string, number>;

    switch (service) {
      case 'Icarus':
        msaStateMap = this.icarusMsaStateMap;
        break;
      case 'Caz1':
        msaStateMap = this.cazOneMsaStateMap;
        break;
      case 'Caz2':
        msaStateMap = this.cazTwoMsaStateMap;
        break;
      case 'AziError':
        msaStateMap = this.aziErrorMsaStateMap;
        break;
      default:
        return;
    }

    // Restore MSA State for each survey
    inputSurveys.forEach((survey) => {
      let depth, dateTime;
      // Detect which casing the row uses (default to lowercase if neither field exists,
      // since most workbench arrays use `msaState`).
      const fieldName = survey.MsaState !== undefined ? 'MsaState' : 'msaState';

      // Handle different property naming conventions (Icarus vs Caz)
      if (survey.Depth !== undefined) {
        depth = survey.Depth;
        dateTime = survey.DateTime;
      } else if (survey.depth !== undefined) {
        depth = survey.depth;
        dateTime = survey.dateTime;
      }

      let storedMsaState: number | undefined;
      if (depth !== undefined && dateTime) {
        const normalizedDepth = this.normalizeDepth(depth); // Normalize depth precision
        // Normalize DateTime to remove milliseconds for consistent matching
        const normalizedDateTime = dateTime.split('.')[0]; // Remove milliseconds: "2026-04-02T13:00:55.005" → "2026-04-02T13:00:55"
        const key = `${normalizedDepth}-${normalizedDateTime}`;
        storedMsaState = msaStateMap.get(key);

        if (storedMsaState !== undefined) {
          // Restore the stored MSA State
          if (survey.MsaState !== undefined) {
            survey.MsaState = storedMsaState;
          } else {
            // Covers both `msaState` already present and field absent (add it so binding can show it)
            survey.msaState = storedMsaState;
          }
        }
      }

      // FIX: WPF defaults null/undefined MsaState to Normal (0) so the dropdown renders
      // a value. Without this, the API's null leaves the [(ngModel)] cell blank for every
      // non-ignored / non-excluded row. Only default rows that actually have a depth
      // (synthetic summary rows like Mean All / SD All / DiyDatas keep null and are
      // already handled by the template's *ngIf="rawData.depth").
      if (storedMsaState === undefined && depth !== null && depth !== undefined && depth !== 0) {
        const currentValue = survey[fieldName];
        if (currentValue === null || currentValue === undefined) {
          survey[fieldName] = 0; // MxWorkBenchMSAState.Normal
        }
      }
    });
  }

  getCompressSelectedWellData() {
    let jsonString: string = this._saveWellService.stringifyWithCircularReferences(this.selectedWellData, true);
    let zipped = pako.gzip(jsonString);
    return Array.from(zipped);
  }

  // Reload specific tab data after error popup (for Icarus)
  private reloadTabData(activeTab: string, variable: string): void {
    // Call API again for this specific tab
    this.getWorkbenchDataObservable(activeTab, variable).subscribe({
      next: (response: any) => {
        if (response.Success) {
          // Clear any calculation error on successful reload
          this.hasCalculationError.delete(activeTab);

          // For Caz1/Caz2, only keep InputSurveys and clear chart data
          if (activeTab === 'Caz1' || activeTab === 'Caz2') {
            this[variable] = {
              InputSurveys: response.Data.InputSurveys || [],
              TfcDatas: [],
              TxyDatas: [],
              SfeDatas: [],
              DiyDatas: [],
              RawDatas: []
            };
          } else {
            // For other tabs (Icarus, AziError), keep all data
            this[variable] = response.Data;
          }

          // Process based on tab type
          if (variable === "icarusData") {
            this.processIcarusInputSurveys(variable, activeTab);
          } else if (variable === "cazOneData" || variable === "cazTwoData") {
            this.processCazandraInputSurveys(variable, activeTab);
          } else {
            this.setData(this[variable], activeTab);
            this.chartStateChanged.next(response.Data);
          }

          // Emit data ready after reload completes
          this.allDataReadyForDisplay.emit(true);
        }
      },
      error: (error) => {
      }
    });
  }

  // Build Cazandra InputSurveys from referenceSurveys when API doesn't return data
  private buildCazandraInputSurveysFromReference(variable: string, activeTab: string): void {
    if (this.referenceSurveys && this.referenceSurveys.length > 0) {
      let cazData = [];
      this.referenceSurveys.forEach(inputSurvey => {
        if (inputSurvey.CorrectedSurvey) {
          const { CorrectedSurvey: { Depth, MsaState, Gx, Gy, Gz, Bx, By, Bz, Dipe, Be, Decle, NomGrid, NomDip, NomBt, NomDeclination, DateTime } } = inputSurvey;
          cazData.push({
            depth: Depth,
            msaState: MsaState ?? 0,
            gx: Gx || 0,
            gy: Gy || 0,
            gz: Gz || 0,
            bx: Bx || 0,
            by: By || 0,
            bz: Bz || 0,
            dipe: Dipe || 0,
            be: Be || 0,
            decle: Decle || 0,
            nomGrid: NomGrid || 0,
            nomDip: NomDip || 0,
            nomBt: NomBt || 0,
            nomDeclination: NomDeclination || 0,
            dateTime: DateTime || null
          });
        }
      });

      cazData.sort((a, b) => a.depth - b.depth);

      this[variable] = {
        InputSurveys: cazData,
        TfcDatas: [],
        TxyDatas: [],
        SfeDatas: [],
        DiyDatas: [],
        RawDatas: []
      };

      // Restore MSA State from stored map before displaying
      this.restoreMsaStateFromMap(activeTab, this[variable].InputSurveys);
      this.setData(this[variable], activeTab);

      this.chartStateChanged.next(this[variable]);
    } else {
    }
  }

  /**
   * Clear a single tab's data (main + filtered) and emit empty chart state.
   * Used when the backend returns Success=true but Data=null (e.g. Plan surveys with 0 rows).
   */
  public clearTabData(tabName: string): void {
    const emptyData = { InputSurveys: [], RawDatas: [], TfcDatas: [], TxyDatas: [], SfeDatas: [], DiyDatas: [], PositionDatas: [] };
    const mainMap = { 'Icarus': 'icarusData', 'Caz1': 'cazOneData', 'Caz2': 'cazTwoData', 'AziError': 'aziErrorData' };
    const filteredMap = { 'Icarus': 'icarusFilteredData', 'Caz1': 'cazOneFilteredData', 'Caz2': 'cazTwoFilteredData', 'AziError': 'aziErrorFilteredData' };
    const mainVar = mainMap[tabName];
    const filteredVar = filteredMap[tabName];
    if (mainVar) this[mainVar] = { ...emptyData };
    if (filteredVar) this[filteredVar] = { ...emptyData };
    this.chartStateChanged.next({ ...emptyData });
  }

  // Clear all workbench results (matching WPF ClearResults behavior)
  private clearResults(): void {
    // Clear all data arrays with EMPTY OBJECTS (not null) to trigger UI clearing
    this.icarusData = { InputSurveys: [], RawDatas: [], TfcDatas: [], TxyDatas: [], SfeDatas: [], DiyDatas: [], PositionDatas: [] };
    this.icarusFilteredData = { InputSurveys: [], RawDatas: [], TfcDatas: [], TxyDatas: [], SfeDatas: [], DiyDatas: [], PositionDatas: [] };

    this.cazOneData = { InputSurveys: [], RawDatas: [], TfcDatas: [], TxyDatas: [], SfeDatas: [], DiyDatas: [], PositionDatas: [] };
    this.cazOneFilteredData = { InputSurveys: [], RawDatas: [], TfcDatas: [], TxyDatas: [], SfeDatas: [], DiyDatas: [], PositionDatas: [] };

    this.cazTwoData = { InputSurveys: [], RawDatas: [], TfcDatas: [], TxyDatas: [], SfeDatas: [], DiyDatas: [], PositionDatas: [] };
    this.cazTwoFilteredData = { InputSurveys: [], RawDatas: [], TfcDatas: [], TxyDatas: [], SfeDatas: [], DiyDatas: [], PositionDatas: [] };

    this.aziErrorData = { InputSurveys: [], RawDatas: [], TfcDatas: [], TxyDatas: [], SfeDatas: [], DiyDatas: [], PositionDatas: [] };
    this.aziErrorFilteredData = { InputSurveys: [], RawDatas: [], TfcDatas: [], TxyDatas: [], SfeDatas: [], DiyDatas: [], PositionDatas: [] };

    this.chartData = { InputSurveys: [], RawDatas: [], TfcDatas: [], TxyDatas: [], SfeDatas: [], DiyDatas: [], PositionDatas: [] };

    // Reset pump filter arrays
    this.filteredPupStatusSurvey = [];
    this.referenceSurveys = [];

    // Reset loading flags
    this.isIcarusLoading = false;
    this.isCazOneLoading = false;
    this.isCazTwoLoading = false;
    this.isAziErrorLoading = false;

    // ⭐ Emit empty chart state to clear charts (matching WPF ClearChart)
    this.chartStateChanged.next({
      InputSurveys: [],
      RawDatas: [],
      TfcDatas: [],
      TxyDatas: [],
      SfeDatas: [],
      DiyDatas: [],
      PositionDatas: []
    });
  }

  // Cleanup method to reset service state (call when workbench closes)
  public cleanup(): void {
    this.isInitialized = false;
    this.pendingDataProcessing = 0;

    // Clear all results and reset state
    this.clearResults();
  }

}



