import { DateFormatPipe } from 'src/app/pipes/date-time-format.pipe';
import {
  AfterViewInit,
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  ElementRef,
  HostListener,
  OnDestroy,
  OnInit,
  QueryList,
  ViewChild,
  ViewChildren,
  signal,
} from '@angular/core';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { firstValueFrom } from 'rxjs';
import { NzTableComponent, NzTableModule, NzTableQueryParams } from 'ng-zorro-antd/table';
import { Observable, Subject, map, takeUntil, debounceTime, take } from 'rxjs';
import { MxSCategory } from 'src/app/enums/MxSCategory';
import { Well } from 'src/app/models/Well';
import { CommonService } from 'src/app/services/common.service';
import { CommunicationService } from 'src/app/services/communication.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import * as _ from 'lodash';
import { MxSAzimuthTypeEnum } from 'src/app/enums/MxSAzimuthTypeEnum';
import { MxSNorthReference } from 'src/app/enums/MxSNorthReference';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NzTransferModule, TransferChange, TransferItem } from 'ng-zorro-antd/transfer';
import { NzResizableModule, NzResizeEvent } from 'ng-zorro-antd/resizable';
import { RawSurvey } from 'src/app/models/RawSurvey ';
import { ProcessingPayload } from 'src/app/models/MxSProcessingPayload';
import { MxSSurveyStatus } from 'src/app/enums/MxSSurveyStatus';
import { NzModalModule, NzModalService } from 'ng-zorro-antd/modal';
import { CommonModule } from '@angular/common';
import { EnumKeyValueListPipe } from 'src/app/pipes/enum-key-value.pipe';
import * as XLSX from 'xlsx';
import { saveAs } from 'file-saver';
import { MxSASAModeEnum } from 'src/app/enums/MxSASAModeEnum';
import { MxSASAStatusEnum } from 'src/app/enums/MxSASAStatusEnum';
import { MxSRuleResultEnum } from 'src/app/enums/MxSRuleResultEnum';
import { MxSSurveyPumpStatus } from 'src/app/enums/MxSSurveyPumpStatus';
import { MxSSurveyType } from 'src/app/enums/MxSSurveyType';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzPageHeaderModule } from 'ng-zorro-antd/page-header';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzMenuModule } from 'ng-zorro-antd/menu';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzToolTipModule } from 'ng-zorro-antd/tooltip';
import { NzSwitchModule } from 'ng-zorro-antd/switch';
import { SurveyPlanJsonService } from 'src/app/services/survey-plan-json.service';
import { MxSSurveyCategoryEnum } from 'src/app/enums/MxSSurveyCategoryEnum';
import { SurveyProcessingService } from 'src/app/services/survey-processing.service';
import { ContextMenuService } from 'src/app/services/content-menu.service';
import { VariableValuePipe } from 'src/app/pipes/home-variable.pipe';
import { AlphabeticalSortPipe } from 'src/app/pipes/aplabatic-sort.pipe';
import { UnitFromatPipe } from 'src/app/pipes/unit-fromat.pipe';
import { UnitLabelPipe } from 'src/app/pipes/unit-label.pipe';
import { UnitsHandlingService } from 'src/app/services/units-handling.service';
import { MxsAuthorizationService } from 'src/app/services/mxs-authorization.service';
import { TimeHelperService } from 'src/app/services/time-helper.service';
import { MxSTimeZoneTypes } from 'src/app/enums/MxSTimeZoneTypes';
import { CorrectedSurvey } from 'src/app/models/CorrectedSurvey';
import { ShortSurvey } from 'src/app/models/ShortSurvey ';
import { v4 as uuidv4 } from 'uuid';
import { Uncertainty } from 'src/app/models/Uncertainty';
import { SurveyQCLimits } from 'src/app/models/SurveyQCLimits';
import { CdkDragDrop, DragDropModule, moveItemInArray } from '@angular/cdk/drag-drop';
import { FormatHelper, getUTCNow } from 'src/app/utilities/formatHelper';
import { Solution } from 'src/app/models/Solutions';
import { MxSPumpStatusFilter } from 'src/app/enums/MxSPumpStatusFilter';
import { RunService } from 'src/app/services/run.service';
import { UserStateService } from 'src/app/services/user-state.service';
import { initializeUserState } from 'src/app/core/user-state.mixin';
import { ColumnSettings, PageTableSettings } from 'src/app/models/user-state.model';
import { TimeFormatService } from 'src/app/services/time-format.service';
import { DraggableModalDirective } from 'src/app/directives/draggable-modal.directive';
import { ExportTemplateService } from 'src/app/services/export-template.service';
import { IfsLoaderService } from 'src/app/services/ifs-loader.service';

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

@Component({
  selector: 'app-surveys',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    FormsModule,
    EnumKeyValueListPipe,
    NzFormModule,
    NzPageHeaderModule,
    NzSelectModule,
    NzInputModule,
    NzButtonModule,
    NzTableModule,
    NzResizableModule,
    NzMenuModule,
    NzModalModule,
    NzTransferModule,
    NzCheckboxModule,
    NzIconModule,
    NzToolTipModule,
    NzSwitchModule,
    DragDropModule,
    VariableValuePipe,
    AlphabeticalSortPipe,
    UnitFromatPipe,
    UnitLabelPipe,
    DraggableModalDirective
  ],
  templateUrl: './surveys.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
  styleUrl: './surveys.component.less',
})
export class SurveysComponent implements OnInit, AfterViewInit, OnDestroy {

  isWorkbenchRestricted(): boolean {
    const role = this._mxsAuthorizationService.getCurrentUserAuthRole();
    return role === 'Basic' || role === 'Standard';
  }
  @ViewChild('virtualTable', { static: false }) nzTableComponent?: NzTableComponent<RawSurvey>;
  @ViewChild('parentDiv', { static: false }) parentDivRef?: ElementRef<HTMLDivElement>;
  @ViewChildren(NzTableComponent) rawSurveyTable: QueryList<any>;
  private destroy$ = new Subject<boolean>();
  public localTimeZone: string = '';

  // Enums //
  public aziTypeEnum = MxSAzimuthTypeEnum;
  public categoryOptions = MxSCategory;

  // Getter and setter for selectedSurveyCategory to make it well-based (not user-based)
  get selectedSurveyCategory(): MxSCategory {
    const value = this._internalUserCommonService.selectedWellDataForInternalUser?.selectedSurveyCategory ?? MxSCategory.All;
    return value;
  }
  set selectedSurveyCategory(value: MxSCategory) {
    if (this._internalUserCommonService.selectedWellDataForInternalUser) {
      this._internalUserCommonService.selectedWellDataForInternalUser.selectedSurveyCategory = value;
      this.userStateManager?.save();
    }
  }

  public SurveyStatusEnum = MxSSurveyStatus;
  public RuleResultEnum = MxSRuleResultEnum;
  public SurveyCategoryEnum = MxSSurveyCategoryEnum;
  public ASAStatusEnum = MxSASAStatusEnum;
  public ASAModeEnum = MxSASAModeEnum;
  public pumpsEnum = MxSSurveyPumpStatus;
  public surveyTypeEnum = MxSSurveyType;
  public northReferenceEnum = MxSNorthReference;

  surveyTypeEnumForMenu = Object.keys(MxSSurveyType)
    .filter(key => isNaN(Number(MxSSurveyType[key])))
    .map(key => ({ name: MxSSurveyType[key], value: parseInt(key) }));

  //right click for Pumps menu
  pumpsEnumForMenu = Object.keys(MxSSurveyPumpStatus)
    .filter(key => isNaN(Number(MxSSurveyPumpStatus[key])))
    .map(key => ({ name: MxSSurveyPumpStatus[key], value: parseInt(key) }));

  rows = new Array(8);
  columns = new Array(16);
  columnWidth = '80px';
  previousValues: { [key: string]: number | null } = {};
  inputValueChanged: { [key: string]: boolean } = {};
  public isASAResultModalVisible: boolean = false;
  public isASAResultModalFullscreen: boolean = false;
  public selectedASAResultModalData: any;
  public isonColumnOptionVissible: boolean = false;
  public defaultButtonClicked: boolean = false;
  public $asTransferItems = (data: unknown): TransferItem[] => data as TransferItem[];
  public disabled = false;
  public showSearch = false;
  public isShowDefinativeEnabled: boolean = false;
  // Category+Run filtered surveys captured before the "Show Definitive" filter is applied in filterByCategory().
  // Export uses this so the view-only Show Definitive toggle never affects what gets exported.
  private filteredRawSurveyArrForExport: any[] = [];
  public isTransferChanged: boolean = false;
  public isTransferListModified = signal<boolean>(false);
  public isVisibleStausError: boolean = false;
  public sortName: string | null = null;
  public sortValue: string | null = null;
  public isSimulateASAVisible: boolean = false;
  enableExport: boolean;

  // Drag selection
  private dragStartIdx: number = -1;
  private dragPreservedSelection: any[] = []; // Preserved selection for Ctrl+Drag batch select
  private wasDragging = false; // Differentiates Ctrl+Click from Ctrl+Drag

  // Debounce timer for saving headers to localStorage cache on resize
  private _headersSaveTimer: ReturnType<typeof setTimeout> | null = null;

  public asaSimulationArr: any;
  public selectedSimulationASAData: Array<any> = new Array<any>();
  public isASASimulationModalVisible: boolean = false;
  public isASASimulationModalFullscreen: boolean = false;
  public selectedSimulationASAModalArr: any;
  public simulateASARuleHeadersArr: any = [
    {
      Order: 0,
      FriendlyName: 'Time&Date',
      Visible: true,
      Variable: 'DateTime',
      ColumnWidth: 250,
      FormatType: null,
      IsDateFormat: true,
      showSortIcon: true,
      RequiresUnitConversion: false
    },
    {
      Order: 1,
      FriendlyName: 'Depth',
      Visible: true,
      Variable: 'Depth',
      ColumnWidth: 200,
      FormatType: null,
      showSortIcon: true,
      RequiresUnitConversion: true
    },
    {
      Order: 2,
      FriendlyName: 'ASA',
      Visible: true,
      Variable: 'ASAResult',
      ColumnWidth: 200,
      FormatType: null,
      showSortIcon: true,
      EnumName: 'RuleResultEnum',
      RequiresUnitConversion: false
    },
    {
      Order: 3,
      FriendlyName: 'Message',
      Visible: true,
      Variable: 'RuleSetResponse.Message',
      ColumnWidth: 200,
      FormatType: null,
      showSortIcon: true,
      RequiresUnitConversion: false
    },
  ];

  // Getter and setter for selectedRunNumber to sync with well object (matching Originals pattern)
  get selectedRunNumber(): string {
    const value = this._internalUserCommonService.selectedWellDataForInternalUser?.selectedRunNumber || 'All';
    return value;
  }
  set selectedRunNumber(value: string) {
    if (this._internalUserCommonService.selectedWellDataForInternalUser) {
      this._internalUserCommonService.selectedWellDataForInternalUser.selectedRunNumber = value;
      // Sync to sharedSelectedRunNumber so Originals tab sees the change
      this._internalUserCommonService.sharedSelectedRunNumber = value;
      this.userStateManager?.save();
    }
  }

  private currentWellId: string | null = null; // Track current well to detect well changes
  private wellChangeTimestamp: number = 0; // Track when well last changed to prevent immediate sync
  private lastSyncTimestamp: number = 0; // Track when last cross-tab sync happened
  public runNumberArr: Array<any> = Array<any>();

  // Debounced subject for row selection sync emissions (run/solution/waypoint)
  // Service properties are updated immediately for UI display; only EventEmitter emissions are debounced
  private selectionSyncSubject$ = new Subject<RawSurvey | null>();

  // Debounced subject for applyFilters to prevent multiple rapid calls during well switch
  private applyFiltersSubject$ = new Subject<void>();

  // User state management
  private userStateManager: any;

  // Cache for template-specific column settings (preserves columns for all templates used by this well)
  private cachedTemplateColumns: { [templateId: string]: any[] } = {};

  // Track previous template to properly save widths before switching
  private previousTemplateId: string | null = null;

  // Flag to prevent cache contamination during template switching
  private isTemplateChanging: boolean = false;

  // True only when the user explicitly selects a template from the dropdown.
  // Prevents redundant global writes during programmatic state restores.
  private isUserInitiatedTemplateChange: boolean = false;

  constructor(
    public _internalUserCommonService: InternalUserCommonService,
    private _notification: NzNotificationService,
    private cdr: ChangeDetectorRef,
    public _commonService: CommonService,
    private surveyProcessingService: SurveyProcessingService,
    private _modalService: NzModalService,
    private contextMenuService: ContextMenuService,
    private _communicationService: CommunicationService,
    public _surveyPlanJsonService: SurveyPlanJsonService,
    private _unitsHandlingService: UnitsHandlingService,
    private _mxsAuthorizationService: MxsAuthorizationService,
    private timeHelper: TimeHelperService,
    private _timeFormatService: TimeFormatService,
    private _runService: RunService,
    public _userStateService: UserStateService,
    private _exportTemplateService: ExportTemplateService,
    private _ifsLoaderService: IfsLoaderService
  ) { }

  /**
   * Helper function to format number with toFixed while preventing negative zero display
   * Matches WPF behavior where ToString("F") automatically handles negative zero
   */
  private formatFixed(value: number, precision: number): string {
    const formatted = value.toFixed(precision);
    // Prevent negative zero display (matching WPF ToString("F") behavior)
    // JavaScript toFixed() can produce "-0.0000" from small negative numbers
    return formatted.replace(/^-0(?=\.0*$)/, '0');
  }

  ngOnInit(): void {
    // Initialize time zone using existing TimeHelperService (matches Observatory pattern)
    this.localTimeZone = this.timeHelper.getLocalTimeZone();

    // Subscribe to show decimal degrees changes
    this._internalUserCommonService.showDecimalDegreesChanged
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => {
        this.cdr.markForCheck();
      });

    // Subscribe to persistSortOrder changes
    this._internalUserCommonService.persistSortOrderChanged
      .pipe(takeUntil(this.destroy$))
      .subscribe((enabled: boolean) => {
        if (!enabled) {
          // Clear sort state when persistSortOrder is disabled
          this.sortName = null;
          this.sortValue = null;
          // Refresh to apply default sort
          this.applyFilters();
        }
      });

    // Initialize current well ID tracking
    this.currentWellId = this._internalUserCommonService.selectedWellDataForInternalUser?.Id || null;

    // Initialize well object properties if not set
    this.isActiveTab = false;

    // Load sort state from localStorage if persistSortOrder is enabled (matching WPF behavior)
    if (this._internalUserCommonService.persistSortOrder) {
      const savedSortState = localStorage.getItem('surveys_sortState');
      if (savedSortState) {
        try {
          const sortState = JSON.parse(savedSortState);
          this.sortName = sortState.column;
          this.sortValue = sortState.direction;
        } catch (error) {
          // Invalid sort state, ignore
          this.sortName = null;
          this.sortValue = null;
        }
      }
    }

    // Defer initial data load to ngAfterViewInit to prevent UI freeze
    // this.loadDefaultData(); // MOVED TO ngAfterViewInit

    // Load headers first, then apply global layout after headers are loaded
    this._internalUserCommonService.getCorrectedSurveysHeaders();

    // Update time column headers with timezone offset after headers are loaded
    setTimeout(() => {
      this.updateTimeColumnHeaders();
      this.cdr.markForCheck();
    }, 0);

    // Wait for headers to be loaded before applying global layout
    // This ensures the global layout isn't overridden by header loading

    const globalKey = 'surveys_globalColumnLayout';
    const savedGlobalLayout = localStorage.getItem(globalKey);

    if (savedGlobalLayout && this._internalUserCommonService.correctedSurveysHeadersArr?.length > 0) {
      try {
        const globalData = JSON.parse(savedGlobalLayout);
        const globalTimestamp = globalData.timestamp || 0;

        // Check if this well has user state
        const wellId = this._internalUserCommonService.selectedWellDataForInternalUser?.Id;
        const userStateKey = `mxs_well_state_${wellId}`;
        const wellUserState = localStorage.getItem(userStateKey);

        // Apply global layout ONLY if no well-specific user state exists,
        // OR if global layout is newer (user clicked Save Column Layout after per-well changes)
        if (!wellUserState) {
          // No user state - apply global layout as default
          this.loadGlobalColumnLayout();
          this.cdr.markForCheck();
        } else {
          // Well state exists - check if global layout was saved more recently
          try {
            const userState = JSON.parse(wellUserState);
            const wellPages = userState?.pages?.surveys;
            const wellTimestamp = wellPages?.columnLayoutTimestamp || 0;

            if (globalTimestamp > wellTimestamp) {
              this.loadGlobalColumnLayout();
              this.cdr.markForCheck();
            }
          } catch (e) {
            // Invalid user state - apply global layout
            this.loadGlobalColumnLayout();
            this.cdr.markForCheck();
          }
        }
      } catch (e) {
        // Invalid global layout data - skip
      }
    }

    this.checkTransferListModified();
    this._internalUserCommonService.updateContentHeight.emit(true);

    this._internalUserCommonService.isSurveyUpdated.pipe(takeUntil(this.destroy$)).subscribe(data => {
      // Skip heavy data processing when tab is hidden to prevent DOM accumulation
      if (!this.isActiveTab) {
        this.needsRefresh = true;
        return;
      }
      // Show loader immediately on well switch
      loadingServiceShow(1, 'addwellbtn', true, 'Loading Surveys...');

      this.updateWellData();
      if (this.selectedSurveyCategory == null) {
        this.selectedSurveyCategory = MxSCategory.All;
      }
      this.updateTimeColumnHeaders();

      // Execute filters immediately (bypass debounce for well switch)
      // This prevents the 1-2 second delay after loader disappears
      this.executeApplyFilters();

      // Hide loader after UI update
      setTimeout(() => {
        loadingServiceHide('addwellbtn');
        this.cdr.markForCheck();
      }, 0);
    });

    this._internalUserCommonService.isWellSaved.pipe(takeUntil(this.destroy$)).subscribe(data => {
      this.clearSelection('selectedRawSurveysData');

      // Re-process IFS only when a qualifying change was flagged (definitive type change or raw delete)
      if (this._internalUserCommonService.pendingIfsReprocessRunId) {
        const runId = this._internalUserCommonService.pendingIfsReprocessRunId;
        this._internalUserCommonService.pendingIfsReprocessRunId = null;

        this.reprocessIfsForRun(runId);
      }
    });

    // Reset the IFS reprocess flag if save fails so it doesn't fire on the next unrelated save
    this._internalUserCommonService.isWellSaveFailed.pipe(takeUntil(this.destroy$)).subscribe(() => {
      this._internalUserCommonService.pendingIfsReprocessRunId = null;
    });

    // Debounced row-selection sync: emits run/solution/waypoint events after user stops clicking
    this.selectionSyncSubject$.pipe(
      debounceTime(150),
      takeUntil(this.destroy$)
    ).subscribe(survey => {
      this.emitSelectionSyncEvents(survey);
    });

    // Debounced applyFilters: prevents multiple rapid filter calls during well switches
    // This solves the 2-3 second delay caused by 6-7 rapid detectChanges() calls
    this.applyFiltersSubject$.pipe(
      debounceTime(50), // Short debounce to batch rapid calls
      takeUntil(this.destroy$)
    ).subscribe(() => {
      this.executeApplyFilters();
    });

    // Subscribe to survey selection changes for bi-directional sync with runs
    // When run is manually selected, this will clear survey selection
    this._internalUserCommonService.surveySelectionChanged.pipe(takeUntil(this.destroy$)).subscribe(count => {
      if (count === 0 && this.selectedRawSurveysData.length > 0) {
        // Clear local selection array without re-emitting
        this.selectedRawSurveysData = [];
        this.editingRowId = null;
        this.cdr.markForCheck(); // Use markForCheck for non-blocking change detection
      }
    });

    // Subscribe to workbench launch from horizontal menu
    this._internalUserCommonService.launchWorkbench.pipe(takeUntil(this.destroy$)).subscribe(workbenchValue => {
      this.handleWorkbenchLaunch(workbenchValue);
    });

    // Subscribe to tab changes for run selection synchronization
    this._internalUserCommonService.tabChanged.pipe(takeUntil(this.destroy$)).subscribe(tabKey => {
      if (tabKey === 'surveysComponent') {
        // This tab is now active
        this.isActiveTab = true;

        // Process deferred data update if well switched while tab was hidden
        if (this.needsRefresh) {
          this.needsRefresh = false;
          this.updateWellData();
          if (this.selectedSurveyCategory == null) {
            this.selectedSurveyCategory = MxSCategory.All;
          }
          this.updateTimeColumnHeaders();
          this.executeApplyFilters();
        }

        // Check if headers cache was cleared (by Export Template Manager save)
        const wellId = this._internalUserCommonService.selectedWellDataForInternalUser?.Id;
        if (wellId) {
          const headerKey = 'correctedSurveyHeaders';
          const headersJson = localStorage.getItem(headerKey);
          const headersArray = headersJson ? JSON.parse(headersJson) : [];
          const cachedHeaders = headersArray.find(item => item.wellId === wellId);

          if (!cachedHeaders) {
            this._internalUserCommonService.GetExportImportTemplateFromUI().then(() => {
              this.cdr.markForCheck();
            });
          }
        }

        // Sync with shared run selection ONLY if:
        // 1. We're in the same well
        // 2. Well change was NOT recent (at least 1 second ago)
        const serviceWellId = this._internalUserCommonService.selectedWellDataForInternalUser?.Id;
        const isSameWell = this.currentWellId === serviceWellId;
        const timeSinceWellChange = Date.now() - this.wellChangeTimestamp;
        const isRecentWellChange = this.wellChangeTimestamp > 0 && timeSinceWellChange < 1000;

        let needsFilterApplication = false;
        if (isSameWell && !isRecentWellChange && this.selectedRunNumber !== this._internalUserCommonService.sharedSelectedRunNumber) {
          // Same well, no recent change, different filter - sync from other tab's change
          // Directly update well object to avoid extra save in setter
          if (this._internalUserCommonService.selectedWellDataForInternalUser) {
            this._internalUserCommonService.selectedWellDataForInternalUser.selectedRunNumber = this._internalUserCommonService.sharedSelectedRunNumber;
          }
          this.lastSyncTimestamp = Date.now();
          this.userStateManager?.save();
          needsFilterApplication = true;
        } else if (isSameWell && !isRecentWellChange) {
          // Even if values are already synced, still need to apply filters when tab becomes active
          // This ensures the table displays the correct filtered data
          needsFilterApplication = true;
        }

        if (needsFilterApplication) {
          this.applyFilters();
        }

        // Reset virtual scroll viewport when tab becomes active
        this.resetVirtualScrollViewport();
        // Initialize ResizeObserver for flex scroll and recalculate dimensions
        this.initResizeObserver();
        setTimeout(() => {
          this.updateScrollDimensions();
        }, 100);
      } else {
        // Another tab is active - preserve selections in this tab
        this.isActiveTab = false;
      }
    });

    // Subscribe to table height updates
    this._internalUserCommonService.updateContentHeight.pipe(takeUntil(this.destroy$)).subscribe(data => {
      if (data) {
        setTimeout(() => {
          this.updateScrollDimensions().then(() => {
            // After height recalculation (e.g. eye icon toggle), restore scroll position
            if (this._internalUserCommonService.scrollToBottomEnabled.value && this._internalUserCommonService.filteredRawSurveyArr?.length > 0) {
              this.scrollToBottom();
            }
          });
        }, 400); // Increased to 400ms to match parent component timing
      }
    });

    // Subscribe to template save events to reload headers when template is edited
    this._exportTemplateService.templateSaved$.pipe(takeUntil(this.destroy$)).subscribe(() => {
      // Clear localStorage cache for this well to force fresh template data load
      const wellId = this._internalUserCommonService.selectedWellDataForInternalUser?.Id;
      if (wellId) {
        const storageKey = 'correctedSurveyHeaders';
        const storedArray = localStorage.getItem(storageKey);
        if (storedArray) {
          let headersArray = JSON.parse(storedArray);
          // Remove this well's cached headers
          headersArray = headersArray.filter(item => item.wellId !== wellId);
          try { localStorage.setItem(storageKey, JSON.stringify(headersArray)); } catch (e) { console.warn('[localStorage] correctedSurveyHeaders write failed:', e); }
        }

        // Clear template cache in localStorage to force re-fetch
        const templateKey = 'exportTemplate';
        const storedTemplates = localStorage.getItem(templateKey);
        if (storedTemplates) {
          const templates = JSON.parse(storedTemplates);
          // Clear the current template's cached columns
          if (this._internalUserCommonService.selectedImportTemplate) {
            delete templates[this._internalUserCommonService.selectedImportTemplate];
            localStorage.setItem(templateKey, JSON.stringify(templates));
          }
        }

        // Reload template and headers
        this._internalUserCommonService.GetExportImportTemplateFromUI();

        // Reload headers with fresh template data
        setTimeout(() => {
          this._internalUserCommonService.getCorrectedSurveysHeaders();
          this.updateTimeColumnHeaders();
          this.cdr.detectChanges();
        }, 100);
      }
    });

    // Initialize user state management with well change detection
    this.userStateManager = initializeUserState<PageTableSettings>(
      'surveys',
      this,
      () => {
        const currentTemplateId = this._internalUserCommonService.selectedImportTemplate;
        const currentColumns = this._internalUserCommonService.correctedSurveysHeadersArr.map(header => ({
          name: header.FriendlyName,
          width: typeof header.ColumnWidth === 'string' ? header.ColumnWidth : `${header.ColumnWidth}px`,
          visible: header.Visible,
          order: header.Order
        }));

        if (currentTemplateId && !this.isTemplateChanging) {
          this.cachedTemplateColumns[currentTemplateId] = currentColumns;
        }

        const state = {
          templateColumns: { ...this.cachedTemplateColumns }, // Save all template-specific columns
          sortField: this.sortName || undefined,
          sortOrder: this.sortValue as 'asc' | 'desc' | undefined,
          scrollTop: this.nzTableComponent?.cdkVirtualScrollViewport?.measureScrollOffset('top') || 0,
          selectedRunNumber: this.selectedRunNumber !== 'All' ? this.selectedRunNumber : undefined,
          selectedCategory: this.selectedSurveyCategory,
          exportTemplateId: this._internalUserCommonService.selectedExportTemplate,
          viewTemplateId: this._internalUserCommonService.selectedImportTemplate,
          isShowDefinativeEnabled: this.isShowDefinativeEnabled,
          columnLayoutTimestamp: Date.now()
        };

        return state;
      },
      (settings) => {
        if (!settings) {
          return;
        }

        if (settings.templateColumns) {
          this.cachedTemplateColumns = { ...settings.templateColumns };
        }

        const globalKey = 'surveys_globalColumnLayout';
        const savedGlobalLayout = localStorage.getItem(globalKey);
        let shouldUseGlobal = false;
        let globalTemplateId: string | null = null;

        if (savedGlobalLayout) {
          try {
            const globalData = JSON.parse(savedGlobalLayout);
            const globalTimestamp = globalData.timestamp || 0;
            const wellTimestamp = settings.columnLayoutTimestamp || 0;
            globalTemplateId = globalData.templateId || null;

            if (globalTimestamp > wellTimestamp) {
              shouldUseGlobal = true;
            }
          } catch (e) {}
        }

        if (shouldUseGlobal) {
          if (globalTemplateId && globalTemplateId !== this._internalUserCommonService.selectedImportTemplate) {
            this._internalUserCommonService.selectedImportTemplate = globalTemplateId;

            this.onViewTemplateChange().then(() => {
              this.loadGlobalColumnLayout();

              if (settings.columns && settings.columns.length > 0) {
                settings.columns.forEach(savedCol => {
                  const header = this._internalUserCommonService.correctedSurveysHeadersArr.find(h => h.FriendlyName === savedCol.name);
                  if (header) {
                    header.Visible = savedCol.visible !== false;
                  }
                });
              }
              this.cdr.detectChanges();
            });
          } else {
            this.loadGlobalColumnLayout();

            if (settings.columns && settings.columns.length > 0) {
              settings.columns.forEach(savedCol => {
                const header = this._internalUserCommonService.correctedSurveysHeadersArr.find(h => h.FriendlyName === savedCol.name);
                if (header) {
                  header.Visible = savedCol.visible !== false;
                }
              });
            }
          }
        } else {
          const currentTemplateId = this._internalUserCommonService.selectedImportTemplate;
          const savedTemplateId = settings.viewTemplateId || currentTemplateId;
          const willReloadTemplate = savedTemplateId && savedTemplateId !== currentTemplateId;

          if (willReloadTemplate) {
            // Skip column application - let onViewTemplateChange() handle it
          } else {
            let columnsToApply = null;
            const templateIdToUse = settings.templateColumns && settings.templateColumns[currentTemplateId]
              ? currentTemplateId
              : savedTemplateId;

            if (settings.templateColumns && templateIdToUse && settings.templateColumns[templateIdToUse]) {
              columnsToApply = settings.templateColumns[templateIdToUse];
            } else if (settings.columns && settings.columns.length > 0) {
              columnsToApply = settings.columns;
            }

            if (columnsToApply && columnsToApply.length > 0) {
              columnsToApply.forEach(savedCol => {
                const header = this._internalUserCommonService.correctedSurveysHeadersArr.find(h => h.FriendlyName === savedCol.name);
                if (header && savedCol.width) {
                  const width = parseInt(savedCol.width);
                  if (!isNaN(width) && width > 0) {
                    header.ColumnWidth = width;
                  }
                  header.Visible = savedCol.visible !== false;
                  if (savedCol.order !== undefined) header.Order = savedCol.order;
                }
              });

              this._internalUserCommonService.correctedSurveysUsersList = this._internalUserCommonService.correctedSurveysHeadersArr.map(header => ({
                key: header.FriendlyName,
                title: header.FriendlyName,
                direction: header.Visible ? 'right' : 'left'
              }));
              this._internalUserCommonService.correctedSurveysHeadersArrTempArr = _.cloneDeep(this._internalUserCommonService.correctedSurveysHeadersArr);
            }
          }
        }
        if (settings.sortField && settings.sortOrder) {
          this.sortName = settings.sortField;
          this.sortValue = settings.sortOrder;
        }
        if (this._internalUserCommonService.selectedWellDataForInternalUser) {
          const timeSinceLastSync = Date.now() - this.lastSyncTimestamp;
          const wasRecentSync = timeSinceLastSync < 1000;
          const wellDbValue = this._internalUserCommonService.selectedWellDataForInternalUser.selectedRunNumber;

          if (wellDbValue !== undefined && wellDbValue !== null) {
            this._internalUserCommonService.sharedSelectedRunNumber = wellDbValue;
          } else if (!wasRecentSync) {
            if (settings?.selectedRunNumber) {
              this._internalUserCommonService.selectedWellDataForInternalUser.selectedRunNumber = settings.selectedRunNumber;
              this._internalUserCommonService.sharedSelectedRunNumber = settings.selectedRunNumber;
            } else {
              this._internalUserCommonService.selectedWellDataForInternalUser.selectedRunNumber = 'All';
              this._internalUserCommonService.sharedSelectedRunNumber = 'All';
            }
          } else {
            this._internalUserCommonService.sharedSelectedRunNumber = this.selectedRunNumber;
          }
        }
        if (settings.selectedCategory !== undefined && this._internalUserCommonService.selectedWellDataForInternalUser) {
          this._internalUserCommonService.selectedWellDataForInternalUser.selectedSurveyCategory = settings.selectedCategory;
        } else if (this._internalUserCommonService.selectedWellDataForInternalUser) {
          this._internalUserCommonService.selectedWellDataForInternalUser.selectedSurveyCategory = MxSCategory.All;
        }
        if (settings.exportTemplateId) {
          this._internalUserCommonService.selectedExportTemplate = settings.exportTemplateId;
        }

        if (!shouldUseGlobal || !globalTemplateId) {
          // Use globally-persisted template if available; fall back to well-specific
          const globalViewTemplate = this.getGlobalViewTemplate();
          const effectiveTemplateId = globalViewTemplate || settings.viewTemplateId;

          const needsTemplateReload = effectiveTemplateId &&
            effectiveTemplateId !== this._internalUserCommonService.selectedImportTemplate;

          if (effectiveTemplateId) {
            this._internalUserCommonService.selectedImportTemplate = effectiveTemplateId;

            if (needsTemplateReload) {
              const savedTemplateId = effectiveTemplateId;
              let savedColumnSettings = [];

              if (settings.templateColumns && savedTemplateId && settings.templateColumns[savedTemplateId]) {
                savedColumnSettings = settings.templateColumns[savedTemplateId].map(col => ({
                  name: col.name,
                  width: col.width,
                  visible: col.visible,
                  order: col.order
                }));
              } else if (settings.columns) {
                savedColumnSettings = settings.columns.map(col => ({
                  name: col.name,
                  width: col.width,
                  visible: col.visible,
                  order: col.order
                }));
              }

              this.onViewTemplateChange().then(() => {
                if (savedColumnSettings.length > 0) {
                  savedColumnSettings.forEach(savedCol => {
                    const header = this._internalUserCommonService.correctedSurveysHeadersArr.find(h => h.FriendlyName === savedCol.name);
                    if (header && savedCol.width) {
                      const width = parseInt(savedCol.width);
                      if (!isNaN(width) && width > 0) {
                        header.ColumnWidth = width;
                      }
                      header.Visible = savedCol.visible !== false;
                      if (savedCol.order !== undefined) header.Order = savedCol.order;
                    }
                  });

                  this.cdr.detectChanges();
                }
              });
            }
          }
        }

        if (settings.isShowDefinativeEnabled !== undefined) {
          this.isShowDefinativeEnabled = settings.isShowDefinativeEnabled;
        }
        if (settings.scrollTop !== undefined) {
          setTimeout(() => {
            this.nzTableComponent?.cdkVirtualScrollViewport?.scrollToOffset(settings.scrollTop || 0);
          }, 100);
        }

        setTimeout(() => this.cdr.detectChanges(), 0);
      },
      () => {
        // Reset to defaults - this runs for NEW wells that have no user state
        this._internalUserCommonService.correctedSurveysHeadersArr.forEach(header => {
          header.ColumnWidth = 100;
        });

        // Apply global layout if it exists (for newly pinned wells)
        this.loadGlobalColumnLayout();

        // Apply globally-persisted view template so new wells inherit the last selection
        const globalTemplate = this.getGlobalViewTemplate();
        if (globalTemplate && globalTemplate !== this._internalUserCommonService.selectedImportTemplate) {
          this._internalUserCommonService.selectedImportTemplate = globalTemplate;
          this.onViewTemplateChange();
        }

        // Regenerate transfer list for defaults
        this._internalUserCommonService.correctedSurveysUsersList = this._internalUserCommonService.correctedSurveysHeadersArr.map(header => ({
          key: header.FriendlyName,
          title: header.FriendlyName,
          direction: header.Visible ? 'right' : 'left'
        }));
        this._internalUserCommonService.correctedSurveysHeadersArrTempArr = _.cloneDeep(this._internalUserCommonService.correctedSurveysHeadersArr);
      }
    );

    //this.onDecimalChanges();
  }
  //   onDecimalChanges() {
  //   const rawSurveys = this._internalUserCommonService.selectedWellDataForInternalUser.AllRawSurveys;
  //   const filteredArr = this._internalUserCommonService.filteredRawSurveyArr;

  //   rawSurveys.forEach(rawSurvey => {
  //     const matchIndex = filteredArr.findIndex(
  //       s =>
  //         s.Depth === rawSurvey.Depth &&
  //         new Date(s.DateTime).getTime() === new Date(rawSurvey.DateTime).getTime()
  //     );

  //     if (matchIndex !== -1) {
  //       filteredArr[matchIndex].CorrectedSurvey = {
  //         ...rawSurvey.CorrectedSurvey,
  //         Gx:
  //           rawSurvey.CorrectedSurvey.Gx !== undefined &&
  //           rawSurvey.CorrectedSurvey.Gx !== null
  //             ? (+rawSurvey.CorrectedSurvey.Gx).toFixed(5)
  //             : "0.00000",
  //         Gy:
  //           rawSurvey.CorrectedSurvey.Gy !== undefined &&
  //           rawSurvey.CorrectedSurvey.Gy !== null
  //             ? (+rawSurvey.CorrectedSurvey.Gy).toFixed(5)
  //             : "0.00000",
  //         Gz:
  //           rawSurvey.CorrectedSurvey.Gz !== undefined &&
  //           rawSurvey.CorrectedSurvey.Gz !== null
  //             ? (+rawSurvey.CorrectedSurvey.Gz).toFixed(5)
  //             : "0.00000",
  //       };
  //     }
  //   });
  // }

  updateWellData() {
    // Get current well ID to detect well changes
    const newWellId = this._internalUserCommonService.selectedWellDataForInternalUser?.Id;
    const isWellChanged = this.currentWellId !== null && this.currentWellId !== newWellId;

    // If well changed, reload user state settings
    if (isWellChanged && this.userStateManager) {
      this.currentWellId = newWellId;
      this.wellChangeTimestamp = Date.now();

      this._internalUserCommonService.correctedSurveysHeadersArr.forEach(header => {
        header.ColumnWidth = 100;
      });

      this.loadGlobalColumnLayout();
      this.userStateManager.reload();

      this.previousTemplateId = this._internalUserCommonService.selectedImportTemplate;

      // Schedule change detection after current cycle to avoid assertion errors
      setTimeout(() => this.cdr.markForCheck(), 0);

      // Clear survey selection when switching wells
      this.clearSelection('selectedRawSurveysData');
    } else if (this.currentWellId === null) {
      // First load
      this.currentWellId = newWellId;

      // On first load, also try to apply global column layout
      this.loadGlobalColumnLayout();

      // Initialize previous template tracker
      this.previousTemplateId = this._internalUserCommonService.selectedImportTemplate;
    }

    this.loadDefaultData().then(() => {
      // After loading data, apply filters with the restored settings
      // The userStateManager.reload() already restored selectedRunNumber, selectedCategory, etc.
      this.applyFilters();
    });
  }

  loadDefaultData(): Promise<void> {
    return Promise.resolve()
      .then(() => this.applyFilters())
      .catch(error => {
      });
  }

  /**
   * Update time column headers with system timezone offset (matches Observatory pattern)
   * Updates: Atomic Survey Time, Observatory Time, Receive Time, Processed Time, Set Definitive Time
   */
  updateTimeColumnHeaders(): void {
    if (!this._internalUserCommonService.correctedSurveysHeadersArr) return;

    const timeColumns = [
      { variable: 'CorrectedSurvey.AtomicRigTime', baseName: 'Atomic Survey Time' },
      { variable: 'CorrectedSurvey.ObservatoryDateTimeRaw', baseName: 'Obs Time&Date Raw' }
    ];

    timeColumns.forEach(col => {
      const header = this._internalUserCommonService.correctedSurveysHeadersArr.find(
        h => h.Variable === col.variable
      );
      if (header) {
        header.FriendlyName = `${col.baseName} [UTC ${this.localTimeZone}]`;
      }
    });
  }

  isShortSurvey(rawSurvey: RawSurvey): boolean {
    // Original short survey detection logic only
    // Do NOT check for _isWrappedShortSurvey here as it affects existing functionality
    const values: (number | null)[] = [
      rawSurvey.Bx,
      rawSurvey.By,
      rawSurvey.Bz,
      rawSurvey.Gx,
      rawSurvey.Gy,
      rawSurvey.Gz,
    ];
    return this.isAllNull(values);
  }

  isAllNull(list: (number | null)[]): boolean {
    return list.every(item => item === null);
  }

  selectDefaultRawSurvey() {
    if (this._internalUserCommonService.filteredRawSurveyArr.length > 0) {
      this.selectedRawSurveysData.push(this._internalUserCommonService.filteredRawSurveyArr[0]);
    }
  }

  trackByIndex(index: number, item: any): any {
    return item?.Id ?? index;
  }

  public onPumpStatusChange(event: number, depth: string) {
    const survey = this._internalUserCommonService.filteredRawSurveyArr.find(
      s => s.Depth.toString() == depth
    );

    if (!survey) {
      return;
    }

    // Use centralized handler for all common logic
    this.onSurveyPropertyChanged(survey, 'PumpStatus', event);

    // PumpStatus-specific logic: maintain workbench pump status tracking
    this._internalUserCommonService.workbenchPumpStatus = {
      ...this._internalUserCommonService.workbenchPumpStatus,
      [depth]: event,
    };
  }

  /**
   * Centralized handler for survey property changes (matching WPF OnSelectedSurveyPropertyChanged)
   * Handles all 11 WPF properties: Enabled, PumpStatus, AzimuthType, Gx, Gy, Gz, Bx, By, Bz, MWDInclination, MWDShortCollar, MWDLongCollar
   * Called by: onPumpStatusChange, onAzimuthTypeChange, updateValue (for Gx, Gy, Gz, Bx, By, Bz, etc.)
   * @param isMetadataOnly - If true, skips status/QC updates (for comment-only changes)
   */
  private onSurveyPropertyChanged(survey: RawSurvey, propertyName: string, newValue: any, isMetadataOnly: boolean = false): void {
    if (!survey?.CorrectedSurvey) {
      return;
    }

    const correctedSurvey = survey.CorrectedSurvey;
    const currentUserEmail = this._commonService.userInfo?.email;
    const currentTime = new Date();

    // Define fields that don't require reprocessing (matching WPF behavior)
    const nonReprocessingFields = ['SagInclination', 'Depth'];
    const requiresReprocessing = !nonReprocessingFields.includes(propertyName);

    // Update the property value
    correctedSurvey[propertyName] = newValue;

    // Only update status and QC if this is NOT a metadata-only change AND field requires reprocessing
    if (!isMetadataOnly && requiresReprocessing) {
      // Reset survey status if not already New (matching WPF behavior)
      if (correctedSurvey.SurveyStatus !== this.SurveyStatusEnum.New) {
        correctedSurvey.SurveyStatus = this.SurveyStatusEnum.New;
      }
      // Update QC levels only for fields that require reprocessing
      this.updateQCLevels(correctedSurvey);
    }

    // Update audit fields (always update these)
    correctedSurvey.LastEditedBy = currentUserEmail;
    correctedSurvey.LastEditedTime = currentTime;
    survey.LastEditedBy = currentUserEmail;
    survey.LastEditedTime = currentTime;

    // Sync with original survey in AllRawSurveys
    const originalSurvey = this._internalUserCommonService.selectedWellDataForInternalUser.AllRawSurveys?.find(
      raw => raw.Id === survey.Id
    );

    if (originalSurvey?.CorrectedSurvey) {
      originalSurvey.CorrectedSurvey[propertyName] = newValue;
      // Only update status if NOT metadata-only AND field requires reprocessing
      if (!isMetadataOnly && requiresReprocessing) {
        originalSurvey.CorrectedSurvey.SurveyStatus = this.SurveyStatusEnum.New;
      }
      originalSurvey.CorrectedSurvey.LastEditedBy = currentUserEmail;
      originalSurvey.CorrectedSurvey.LastEditedTime = currentTime;
      originalSurvey.LastEditedBy = currentUserEmail;
      originalSurvey.LastEditedTime = currentTime;
    }

    // Mark well as modified
    this._internalUserCommonService.wellModifiedStatus(
      this._internalUserCommonService.selectedWellDataForInternalUser.Id,
      true
    );

    this.cdr.detectChanges();
  }

  /**
   * Generic handler for AzimuthType changes
   * Call from HTML: (ngModelChange)="onAzimuthTypeChange($event, data)"
   */
  public onAzimuthTypeChange(event: any, survey: RawSurvey): void {
    // Find the actual survey from filteredRawSurveyArr to ensure we're working with the correct reference
    const actualSurvey = this._internalUserCommonService.filteredRawSurveyArr.find(
      s => s.Id === survey.Id
    );

    if (actualSurvey) {
      this.onSurveyPropertyChanged(actualSurvey, 'AzimuthType', event);
    }
  }

  /**
   * Updates QC levels for a corrected survey (matching WPF UpdateQCLevels method)
   * This recalculates all QC level properties when survey data changes
   */
  private updateQCLevels(correctedSurvey: any): void {
    // Calculate QC deltas first (this updates the delta values used for QC level calculations)
    this.surveyProcessingService.calculateQCDeltas(correctedSurvey);

    // Assign QC levels based on well's QC limits (this updates GtLevel, BtLevel, DipLevel, etc.)
    const well = this._internalUserCommonService.selectedWellDataForInternalUser;
    this.surveyProcessingService.assignQCLevels(
      correctedSurvey,
      well.LowAzimuthQcLimit,
      well.HighAzimuthQcLimit,
      well.GtQcLimit
    );

  }

  public simulateASA(data) {
    this.isSimulateASAVisible = true;
  }

  ngAfterViewInit(): void {
    // Defer initial data load to prevent UI freeze on initial well load
    // This allows the view to render first, making the UI responsive immediately
    setTimeout(() => {
      this.loadDefaultData();
    }, 0);

    this.nzTableComponent?.cdkVirtualScrollViewport?.scrolledIndexChange
      .pipe(takeUntil(this.destroy$))
      .subscribe((data: number) => {
        this.userStateManager?.save();
      });

    // Check if this component is visible after view init (means tab is active on load)
    setTimeout(() => {
      const element = document.querySelector('app-surveys') as HTMLElement;
      if (element && element.offsetParent !== null) {
        this.isActiveTab = true;
        this.initResizeObserver();
        this.updateScrollDimensions();
        // Process any deferred refresh that arrived before offsetParent check
        if (this.needsRefresh) {
          this.needsRefresh = false;
          this.updateWellData();
          if (this.selectedSurveyCategory == null) {
            this.selectedSurveyCategory = MxSCategory.All;
          }
          this.updateTimeColumnHeaders();
          this.executeApplyFilters();
        }
      }
    }, 100);

    this._internalUserCommonService.scrollToBottomEnabled
      .pipe(takeUntil(this.destroy$))
      .subscribe((enabled: boolean) => {
        // Scroll to bottom when enabled, scroll to top when disabled
        if (this._internalUserCommonService.filteredRawSurveyArr?.length > 0) {
          if (enabled) {
            this.scrollToBottom();
          } else {
            this.scrollToTop();
          }
        }
      });
  }

  onResize({ width }: NzResizeEvent, FriendlyName: string): void {
    this._internalUserCommonService.correctedSurveysHeadersArr =
      this._internalUserCommonService.correctedSurveysHeadersArr.map(header => {
        if (header.FriendlyName === FriendlyName) {
          return { ...header, ColumnWidth: width };
        } else {
          return header;
        }
      });

    this.userStateManager?.save();

    if (this._headersSaveTimer) clearTimeout(this._headersSaveTimer);
    this._headersSaveTimer = setTimeout(() => this.saveHeadersToStorage(), 300);
  }

  onColumnHeaderRightClick(event: MouseEvent, header: any): void {
    event.preventDefault();
    event.stopPropagation();

    // Set menu position
    this.menuPosition = { x: event.clientX, y: event.clientY };

    // Close other menus and show column header menu
    this.showMenu = false;
    this.showSurveyTypeMenu = false;
    this.showPumpsMenu = false;
    this.showErrorMenu = false;
    this.showColumnHeaderMenu = true;

    this.cdr.markForCheck(); // Use markForCheck for non-blocking change detection
  }

  saveColumnLayoutGlobally(): void {
    const columnWidths = this._internalUserCommonService.correctedSurveysHeadersArr.map((header, index) => ({
      name: header.FriendlyName,
      width: typeof header.ColumnWidth === 'string' ? header.ColumnWidth : `${header.ColumnWidth}px`,
      order: index
    }));

    const globalKey = 'surveys_globalColumnLayout';
    const globalData = {
      columns: columnWidths,
      templateId: this._internalUserCommonService.selectedImportTemplate,
      timestamp: Date.now()
    };
    localStorage.setItem(globalKey, JSON.stringify(globalData));

    this._notification.success('Column Layout Saved', 'Column widths and order will be applied to all wells.');
    this.hideAllMenu();
  }

  loadGlobalColumnLayout(): boolean {
    const globalKey = 'surveys_globalColumnLayout';
    const savedLayout = localStorage.getItem(globalKey);

    if (savedLayout) {
      try {
        const globalData = JSON.parse(savedLayout);
        let columnWidths = [];
        let globalTimestamp = 0;
        let globalTemplateId = null;

        if (Array.isArray(globalData)) {
          columnWidths = globalData;
        } else if (globalData.columns && globalData.timestamp) {
          columnWidths = globalData.columns;
          globalTimestamp = globalData.timestamp;
          globalTemplateId = globalData.templateId;
        }

        const currentTemplateId = this._internalUserCommonService.selectedImportTemplate;
        if (globalTemplateId && globalTemplateId !== currentTemplateId) {
          return false;
        }

        // Apply saved widths to current headers
        columnWidths.forEach(savedCol => {
          const header = this._internalUserCommonService.correctedSurveysHeadersArr.find(
            h => h.FriendlyName === savedCol.name
          );
          if (header && savedCol.width) {
            const width = parseInt(savedCol.width);
            if (!isNaN(width) && width > 0) {
              header.ColumnWidth = width;
            }
          }
        });

        // Restore column order if available
        if (columnWidths.length > 0 && columnWidths[0].order !== undefined) {
          // Sort headers array based on saved order
          const orderedHeaders = [];
          columnWidths.forEach(savedCol => {
            const header = this._internalUserCommonService.correctedSurveysHeadersArr.find(
              h => h.FriendlyName === savedCol.name
            );
            if (header) {
              orderedHeaders.push(header);
            }
          });

          // Add any headers not in saved layout (in case new columns were added)
          this._internalUserCommonService.correctedSurveysHeadersArr.forEach(header => {
            if (!orderedHeaders.find(h => h.FriendlyName === header.FriendlyName)) {
              orderedHeaders.push(header);
            }
          });

          this._internalUserCommonService.correctedSurveysHeadersArr = orderedHeaders;
        }

        this.cdr.markForCheck();
        return true;
      } catch (error) {
        return false;
      }
    }
    return false;
  }

  private updateGlobalLayoutIfExists(): void {
    const globalKey = 'surveys_globalColumnLayout';
    const savedLayout = localStorage.getItem(globalKey);

    if (savedLayout) {
      try {
        const globalData = JSON.parse(savedLayout);

        if (globalData.columns && globalData.timestamp) {
          const columnWidths = this._internalUserCommonService.correctedSurveysHeadersArr.map((header, index) => ({
            name: header.FriendlyName,
            width: typeof header.ColumnWidth === 'string' ? header.ColumnWidth : `${header.ColumnWidth}px`,
            order: index
          }));

          globalData.columns = columnWidths;
          globalData.timestamp = Date.now();

          localStorage.setItem(globalKey, JSON.stringify(globalData));
        }
      } catch (error) {}
    }
  }

  onRulesetResize({ width }: NzResizeEvent, FriendlyName: string): void {
    this._surveyPlanJsonService.rulesetModalHeadersArr =
      this._surveyPlanJsonService.rulesetModalHeadersArr.map(header => {
        if (header.FriendlyName === FriendlyName) {
          return { ...header, ColumnWidth: `${width}` };
        } else {
          return header;
        }
      });
  }

  applyFilters(): void {
    // Trigger debounced filter application
    this.applyFiltersSubject$.next();
  }

  // Renamed from applyFilters - this does the actual work
  private executeApplyFilters(): void {
    if (this._internalUserCommonService.selectedWellDataForInternalUser.AllRawSurveys) {
      // Step 1: Apply category filtering first
      this.filterByCategory();

      // Save filter state when filters change
      this.userStateManager?.save();

      // Step 2: Shallow copy the array
      let filteredData = [...this._internalUserCommonService.filteredRawSurveyArr];

      this.runNumberArr = this._internalUserCommonService.selectedWellDataForInternalUser.AllRunNumbers;

      if (this.selectedRunNumber && this.selectedRunNumber !== 'All' && this.runNumberArr?.length > 0) {
        // Validate against the Runs array using RunNumber-SerialNumber format
        const runsArr = this._internalUserCommonService.selectedWellDataForInternalUser?.Runs || [];
        const runExistsInWell = runsArr.some(run => {
          const runValue = run.SerialNumber ? `${run.RunNumber}-${run.SerialNumber}` : run.RunNumber?.toString();
          return runValue === this.selectedRunNumber;
        });
        if (!runExistsInWell) {
          this.selectedRunNumber = 'All';
        }
      }

      // Step 3: Apply run number filtering
      if (this.selectedRunNumber && this.selectedRunNumber !== 'All') {
        filteredData = this.filterByRunNumber(filteredData, this.selectedRunNumber);
      }
      // Step 5: Apply sorting
      if (filteredData?.length > 0) {
        if (this.sortName && this.sortName.trim() !== '') {
          const shouldUseSavedSort = this._internalUserCommonService.persistSortOrder;

          if (shouldUseSavedSort) {
            this._internalUserCommonService.filteredRawSurveyArr = filteredData;
            this.sortFilteredWellList();
            filteredData = this._internalUserCommonService.filteredRawSurveyArr;
          } else {
            this._internalUserCommonService.filteredRawSurveyArr = filteredData;
            this.sortFilteredWellList();
            filteredData = this._internalUserCommonService.filteredRawSurveyArr;
          }
        } else {
          filteredData.sort((a, b) => {
            if (a.Depth !== b.Depth) {
              return a.Depth - b.Depth;
            }
            // Secondary: Sort by DateTime (ascending) when depths are equal
            return new Date(a.DateTime).getTime() - new Date(b.DateTime).getTime();
          });
        }

        filteredData.forEach((rawSurvey, index) => {
          const rigTimeOffsetValue = rawSurvey.CorrectedSurvey?.RigTimeOffset;

          if (rigTimeOffsetValue !== undefined && rigTimeOffsetValue !== null) {
            const formattedValue = this.formatRigTimeOffset(rigTimeOffsetValue);

            if (rawSurvey.CorrectedSurvey) {
              (rawSurvey.CorrectedSurvey as any).FormattedRigTimeOffset = formattedValue;
            }
          } else {
            if (rawSurvey.CorrectedSurvey) {
              (rawSurvey.CorrectedSurvey as any).FormattedRigTimeOffset = '';
            }
          }
        });

        this._internalUserCommonService.filteredRawSurveyArr = filteredData;
      } else {
        this._internalUserCommonService.filteredRawSurveyArr = filteredData;
      }

      this.cdr.markForCheck();

      // Force CDK virtual scroll to recalculate after data change.
      // On browser refresh, data loads while tableScroll.y is still the service
      // default (200px). CDK sizes its render window for that tiny viewport and
      // never recalculates even after tableScroll.y is corrected later, causing
      // only a subset of surveys to be visible / scrollable.
      setTimeout(() => {
        if (this.nzTableComponent?.cdkVirtualScrollViewport) {
          this.nzTableComponent.cdkVirtualScrollViewport.checkViewportSize();
        }
      }, 0);

      // Scroll to bottom if enabled
      if (this._internalUserCommonService.scrollToBottomEnabled.value) {
        this.scrollToBottom();
      }
    }
  }

  // Wrapper method for Export Template changes to save user state
  onExportTemplateChange(): void {
    this.useCurrentViewColumnsForExport = false;
    // Service handles template loading, we just need to save state
    this.userStateManager?.save();
  }

  // Called from HTML template when user explicitly selects a view template
  onUserViewTemplateChange(): void {
    this.isUserInitiatedTemplateChange = true;
    this.onViewTemplateChange();
  }

  // Wrapper method for View Template changes to save user state
  async onViewTemplateChange(): Promise<void> {
    const newTemplateId = this._internalUserCommonService.selectedImportTemplate;
    const oldTemplateId = this.previousTemplateId || newTemplateId;

    loadingServiceShow(1, 'addwellbtn', true, 'Loading Template...');
    this.useCurrentViewColumnsForExport = false;

    this.isTemplateChanging = true;

    if (oldTemplateId && oldTemplateId !== newTemplateId) {
      const currentColumns = this._internalUserCommonService.correctedSurveysHeadersArr.map(header => ({
        name: header.FriendlyName,
        width: typeof header.ColumnWidth === 'string' ? header.ColumnWidth : `${header.ColumnWidth}px`,
        visible: header.Visible,
        order: header.Order
      }));

      this.cachedTemplateColumns[oldTemplateId] = currentColumns;
    }

    try {
      await this._internalUserCommonService.GetExportImportTemplateFromUI();

      this.updateTimeColumnHeaders()

      this.previousTemplateId = newTemplateId;

      this._internalUserCommonService.correctedSurveysHeadersArr.forEach(header => {
        header.ColumnWidth = 100;
      });

      if (this.cachedTemplateColumns[newTemplateId]) {
        this.cachedTemplateColumns[newTemplateId].forEach(savedCol => {
          const header = this._internalUserCommonService.correctedSurveysHeadersArr.find(h => h.FriendlyName === savedCol.name);
          if (header && savedCol.width) {
            const width = parseInt(savedCol.width);
            if (!isNaN(width) && width > 0) {
              header.ColumnWidth = width;
            }
            header.Visible = savedCol.visible !== false;
            if (savedCol.order !== undefined) header.Order = savedCol.order;
          }
        });
      } else {
        const globalKey = 'surveys_globalColumnLayout';
        const savedGlobalLayout = localStorage.getItem(globalKey);

        if (savedGlobalLayout) {
          try {
            const globalData = JSON.parse(savedGlobalLayout);

            if (globalData.templateId === newTemplateId) {
              const globalWidthsMap = new Map<string, number>(
                globalData.columns.map((col: any) => [col.name, parseInt(col.width)])
              );

              this._internalUserCommonService.correctedSurveysHeadersArr.forEach(header => {
                const globalWidth = globalWidthsMap.get(header.FriendlyName);
                if (globalWidth !== undefined && globalWidth > 0) {
                  header.ColumnWidth = globalWidth;
                }
              });
            }
          } catch (error) {}
        }
      }

      this.isTemplateChanging = false;
      this.cdr.detectChanges();
      this.userStateManager?.save();

      // Persist the selected view template globally so it applies to all wells
      // Only write when the user explicitly changed the template (not during state restore)
      if (this.isUserInitiatedTemplateChange) {
        this.saveViewTemplateToGlobal(newTemplateId);
        this.isUserInitiatedTemplateChange = false;
      }
    } finally {
      setTimeout(() => {
        loadingServiceHide('addwellbtn');
      }, 100);
    }
  }

  /**
   * Persists the selected view template ID into the user's global settings
   * so that every well (including newly created ones) uses the same template.
   */
  private saveViewTemplateToGlobal(templateId: string): void {
    const email = this._commonService.userInfo?.email;
    if (!email || !templateId) return;

    const globalSettings = this._userStateService.getCachedGlobalSettings() || {};
    globalSettings['surveysViewTemplate'] = templateId;
    this._userStateService.saveGlobalState(email, globalSettings);
  }

  /**
   * Reads the globally-persisted view template ID.
   * Returns null if nothing has been saved yet or the saved template is no
   * longer available in the current template list.
   */
  private getGlobalViewTemplate(): string | null {
    const globalSettings = this._userStateService.getCachedGlobalSettings();
    const templateId = globalSettings?.['surveysViewTemplate'] as string | undefined;
    if (!templateId) return null;

    // Validate the template still exists in the current list
    const templates = this._internalUserCommonService.selectedDisplayTemplateinformation;
    if (templates && templates.length > 0) {
      const exists = templates.some(t => t.Id === templateId);
      if (!exists) return null;
    }
    return templateId;
  }

  sortFilteredWellList(): void {
    // Only apply sort if a sort is active
    if (typeof this.sortName === 'string' && this.sortName.trim() !== '') {
      this._internalUserCommonService.filteredRawSurveyArr.sort((a, b) => {
        // Handle nested properties (e.g., CorrectedSurvey.Depth)
        let valueA = this.getNestedValue(a, this.sortName);
        let valueB = this.getNestedValue(b, this.sortName);

        // Fallback to direct property access if nested access returns undefined
        if (valueA === undefined) valueA = a[this.sortName];
        if (valueB === undefined) valueB = b[this.sortName];

        if (valueA === null || valueA === undefined) {
          return this.sortValue === 'ascend' ? -1 : 1;
        }
        if (valueB === null || valueB === undefined) {
          return this.sortValue === 'ascend' ? 1 : -1;
        }
        if (typeof valueA === 'number' && typeof valueB === 'number') {
          return (valueA - valueB) * (this.sortValue === 'ascend' ? 1 : -1);
        } else if (this.isDate(valueA) && this.isDate(valueB)) {
          const dateA = new Date(valueA).getTime();
          const dateB = new Date(valueB).getTime();
          return (dateA - dateB) * (this.sortValue === 'ascend' ? 1 : -1);
        } else {
          const strValueA = String(valueA).toLowerCase();
          const strValueB = String(valueB).toLowerCase();

          if (strValueA < strValueB) {
            return this.sortValue === 'ascend' ? -1 : 1;
          } else if (strValueA > strValueB) {
            return this.sortValue === 'ascend' ? 1 : -1;
          } else {
            return 0;
          }
        }
      });
    } else {
      this.sortListBasedOnLastEditedTime();
    }
  }

  isDate(value: any): boolean {
    return value instanceof Date || /^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(\.\d{3})?Z$/.test(value);
  }

  filterByRun(): void {
    // Clear stale row selection on run filter change to match WPF behavior.
    // Without this, previously-selected surveys from other runs remain in
    // selectedRawSurveysData (now hidden) and downstream actions
    // (Process, Workbench, Copy, Delete) operate on invisible rows —
    // e.g. triggering the "reprocess definitive surveys" warning for a run
    // that's no longer visible.
    if (this.selectedRawSurveysData?.length > 0) {
      this.clearSelection('selectedRawSurveysData');
    }
    // Setter already synced sharedSelectedRunNumber and saved to DB
    // Just apply the filters
    this.applyFilters();
  }

  get filteredRunsWithDisplay() {
    // Use a sorted copy so well.Runs retains its original server order for API payloads
    const sortedRuns = [...(this._internalUserCommonService.selectedWellDataForInternalUser?.Runs || [])]
      .sort((r1, r2) => Number(r1.RunNumber) - Number(r2.RunNumber));

    return sortedRuns.filter(run =>
      run.RunNumber &&
      run.RunNumber !== '0000' &&
      run.RunNumber !== '0'
    ).map(run => ({
      value: run.SerialNumber ? `${run.RunNumber}-${run.SerialNumber}` : run.RunNumber?.toString(),
      label: run.SerialNumber ? `${run.RunNumber}-${run.SerialNumber}` : run.RunNumber,
      originalRun: run
    }));
  }


  onFiltersChange(columnKey: string, selectedFilterValue: string): void {
    // Only update selectedRunNumber when the Run column filter changes
    if (columnKey === 'RunNumber') {
      // Clear stale row selection on run filter change to match WPF behavior.
      // Without this, previously-selected surveys from other runs remain in
      // selectedRawSurveysData (now hidden) and downstream actions
      // (Process, Workbench, Copy, Delete) operate on invisible rows.
      if (this.selectedRawSurveysData?.length > 0) {
        this.clearSelection('selectedRawSurveysData');
      }
      this.selectedRunNumber = selectedFilterValue;
      // Apply filters (setter already saved to DB)
      this.applyFilters();
    }
  }

  filterByRunNumber(wellList: any[], selectedFilterValue: string): any[] {
    if (!selectedFilterValue || selectedFilterValue === 'All') {
      return wellList;
    }

    // Match by RunNumber-SerialNumber combo to handle duplicate RunNumbers
    const result = wellList.filter(item => {
      const run = item.Run;
      const itemValue = run?.SerialNumber ? `${run.RunNumber}-${run.SerialNumber}` : run?.RunNumber?.toString();
      return itemValue === selectedFilterValue;
    });
    return result;
  }

  sortTableData(params: NzTableQueryParams): void {
    const { sort } = params;
    const currentSort = sort.find(item => item.value !== null);
    this.sortName = (currentSort && currentSort.key) || null;
    this.sortValue = (currentSort && currentSort.value) || null;

    // Always save sort state to localStorage (for immediate sorting)
    // But it will only be restored on refresh if persistSortOrder is enabled
    if (this._internalUserCommonService.persistSortOrder) {
      const sortState = {
        column: this.sortName,
        direction: this.sortValue
      };
      localStorage.setItem('surveys_sortState', JSON.stringify(sortState));
    }

    this.applyFilters();
    this.userStateManager?.save();
  }

  sortListBasedOnLastEditedTime(): void {
    this._internalUserCommonService.filteredRawSurveyArr.sort((a, b) => {
      const timeA = new Date(a.LastEditedTime).getTime();
      const timeB = new Date(b.LastEditedTime).getTime();
      return timeB - timeA;
    });
  }

  public onCancelStausError(): void {
    this.isVisibleStausError = false;
  }

  public showSurveyStatusError(): void {
    this.isVisibleStausError = true;
  }

  async copySurveys(withPrecision: boolean) {
    const visibleHeaders = this._internalUserCommonService.correctedSurveysHeadersArr.filter(
      header => header.Visible
    );
    const currentUnitSystem = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem;
    const isMetric = currentUnitSystem === 1;

    // Update header units based on current unit system
    const headerRow = visibleHeaders
      .map(header => {
        let unitName = header.UnitName;

        // Update unit labels for RequiresUnitConversion columns
        if (header.RequiresUnitConversion) {
          unitName = this.getUnitLabel(header);
        }

        const nameWithUnit = unitName
          ? `${header.FriendlyName} (${unitName})`
          : header.FriendlyName;
        return nameWithUnit;
      })
      .join('\t');

    // Process each survey with unit conversion
    const clipboardDataPromises = this.selectedRawSurveysData.map(async (rawSurvey) => {
      const rowPromises = visibleHeaders.map(async (header) => {
        const variable = header.Variable;
        const enumType = header.EnumName;
        const formatType = header.FormatType;
        const IsDateFormat = header.IsDateFormat;
        const requiresUnitConversion = header.RequiresUnitConversion;

        const keys = variable.split('.');
        let value: RawSurvey | string | number = rawSurvey;
        for (const key of keys) {
          if (key == 'RunNumber') {
            let run =
              this._internalUserCommonService.selectedWellDataForInternalUser?.Runs.find(
                x => x.Id == rawSurvey.RunId
              );
            value = run?.RunNumber ?? '';
            break;
          }
          value = value[key];
        }
        if (value === null || value === undefined) {
          return '';
        }
        if (enumType) {
          const enumObj = this[enumType];
          if (!enumObj) {
            return '';
          }
          // Guard access in case value is out of enum range. Try numeric key if string key fails.
          if (enumObj[value] !== undefined && enumObj[value] !== null) {
            return enumObj[value];
          }
          const numericKey = Number(value);
          if (!isNaN(numericKey) && enumObj[numericKey] !== undefined && enumObj[numericKey] !== null) {
            return enumObj[numericKey];
          }
          return '';
        }
        if (header.convertProcessTIme || header.convertProcessTime) {
          return this._timeFormatService.getTimeSpanStringFromObject(value as any) || '';
        }
        // Special handling for RigTimeOffset (Survey Time Offset) - format as hh:mm:ss
        if (variable === 'RigTimeOffset' || variable === 'CorrectedSurvey.RigTimeOffset') {
          // Use pre-formatted value if available, otherwise format the raw value
          const formattedValue = (rawSurvey.CorrectedSurvey as any)?.FormattedRigTimeOffset ??
            (rawSurvey as any).FormattedRigTimeOffset;
          if (formattedValue) {
            return formattedValue;
          }
          // If no pre-formatted value, format it now
          if (value !== null && value !== undefined) {
            return this.formatRigTimeOffset(value);
          }
          return '';
        }
        if (IsDateFormat) {
          return this._internalUserCommonService.formatDateToDDMMMYY(value) || '';
        }
        // Apply unit conversion if required and value is numeric
        if (requiresUnitConversion && typeof value === 'number' && isMetric) {
          try {
            const convertedValue = await this._unitsHandlingService
              .getVariableInfo(value, variable, 'English', 'Metric')
              .toPromise();

            if (convertedValue !== null && convertedValue !== undefined) {
              value = convertedValue;
            }
          } catch (error) {
          }
        }
        // Apply precision formatting
        if (formatType !== undefined && typeof value === 'number' && withPrecision) {
          if (requiresUnitConversion) {
            // Use formatNumberNoCommas for proper decimal places based on unit system
            return this._unitsHandlingService.formatNumberNoCommas(
              value,
              currentUnitSystem,
              formatType,
              header.FriendlyName
            );
          }
          return this.formatFixed(value, formatType);
        }

        return value;
      });

      const rowValues = await Promise.all(rowPromises);
      return rowValues.join('\t');
    });

    const clipboardDataRows = await Promise.all(clipboardDataPromises);
    const clipboardData = clipboardDataRows.join('\n');
    const dataWithHeaders = `${headerRow}\n${clipboardData}`;

    navigator.clipboard
      .writeText(dataWithHeaders)
      .then(() => {
        this._notification.success('', 'Surveys copied to clipboard', {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
      })
      .catch(err => {
        this._notification.error('', 'Failed to copied clipboard', {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
      });
  }

  deleteSurveys() {
    this._internalUserCommonService.filteredRawSurveyArr.forEach(selectedSurvey => {
      const index = this._internalUserCommonService.selectedWellAllRawSurveys.findIndex(
        filteredSurvey => filteredSurvey.Id === selectedSurvey.Id
      );
      if (index !== -1) {
        this._internalUserCommonService.filteredRawSurveyArr.splice(index, 1);
      }
    });
    this.cdr.detectChanges();
  }

  private originalSurveyTypeValues = new Map<string, number>();

  onClickSurveyTypeOrPumps(value: number, isSurveyType: boolean, currentData?: any) {
    const numericValue = Number(value);

    // Show warning modal before changing survey type if definitivePositionWarning is enabled (matching WPF logic)
    if (isSurveyType && this._internalUserCommonService.definitivePositionWarning && this._internalUserCommonService.selectedWellDataForInternalUser.AutoCalcPosition) {
      // Get all surveys from the well
      const allSurveys = this._internalUserCommonService.selectedWellDataForInternalUser.AllRawSurveys || [];

      // Find the maximum depth from selected surveys
      const maxDepth = Math.max(...this.selectedRawSurveysData.map(s => s.Depth || 0));

      // Find affected surveys: deeper definitive surveys that will be reprocessed
      // Matching WPF: allSurveys.Where(s => s.CorrectedSurvey.Depth > maxDepth && s.CorrectedSurvey.SurveyType == SurveyType.Definitive)
      const listOfAffectedSurveys = allSurveys.filter(s =>
        s.CorrectedSurvey &&
        s.CorrectedSurvey.Depth > maxDepth &&
        s.CorrectedSurvey.SurveyType === this.surveyTypeEnum.Definitive
      );

      // Only show warning if there are affected surveys (matching WPF: listOfAffectedSurveys.Count > 0)
      if (listOfAffectedSurveys.length > 0) {
        let okClicked = false;
        const modal = this._modalService.warning({
          nzTitle: 'MaxSurvey',
          nzContent: 'Warning, the position of deeper definitive surveys will be reprocessed',
          nzOkText: 'OK',
          nzClassName: 'warning-modal',
          nzOnOk: () => {
            okClicked = true;
            if (currentData?.Id) {
              this.originalSurveyTypeValues.set(currentData.Id, numericValue);
            }
            // Proceed with survey type change
            this.applySurveyTypeChange(numericValue, isSurveyType);
          }
        });

        // Handle close icon click (X button) - only process if OK wasn't clicked
        modal.afterClose
          .pipe(takeUntil(this.destroy$))
          .subscribe(() => {
          if (!okClicked) {
            if (currentData?.Id) {
              this.originalSurveyTypeValues.set(currentData.Id, numericValue);
            }
            // Proceed with survey type change
            this.applySurveyTypeChange(numericValue, isSurveyType);
          }
        });
      } else {
        // No affected surveys, proceed without warning
        if (currentData?.Id) {
          this.originalSurveyTypeValues.set(currentData.Id, numericValue);
        }
        this.applySurveyTypeChange(numericValue, isSurveyType);
      }
    } else {
      // For pump status changes or if warning is disabled, proceed without confirmation
      this.applySurveyTypeChange(numericValue, isSurveyType);
    }
  }

  private applySurveyTypeChange(numericValue: number, isSurveyType: boolean) {
    if (isSurveyType) {

      // Flag IFS reprocess if type is changing TO or FROM Definitive
      const isChangingToDefinitive = numericValue === this.surveyTypeEnum.Definitive;
      const isChangingFromDefinitive = this.selectedRawSurveysData.some(s =>
        s.CorrectedSurvey?.SurveyType === this.surveyTypeEnum.Definitive && numericValue !== this.surveyTypeEnum.Definitive
      );

      if (isChangingToDefinitive || isChangingFromDefinitive) {
        // Any change to the definitive set requires IFS reprocess (algorithm uses all definitives).
        const surveysForRun = isChangingFromDefinitive
          ? this.selectedRawSurveysData.filter(s =>
              s.CorrectedSurvey?.SurveyType === this.surveyTypeEnum.Definitive && numericValue !== this.surveyTypeEnum.Definitive
            )
          : this.selectedRawSurveysData;

        const distinctRuns = new Map<string, string>();
        for (const s of surveysForRun) {
          const runId = s.Run.Id;
          const runNumber = s.Run?.RunNumber;
          if (runId && runNumber && !distinctRuns.has(runNumber)) {
            distinctRuns.set(runNumber, runId);
          }
        }
        const sortedRunId = [...distinctRuns.entries()]
          .sort((a, b) => Number(b[0]) - Number(a[0]))[0]?.[1] || null;
        if (sortedRunId) {
          this._internalUserCommonService.pendingIfsReprocessRunId = sortedRunId;
        }
      }

      this.selectedRawSurveysData.forEach(selectedSurvey => {
        if (this.isWrappedShortSurvey(selectedSurvey)) {
          const originalShortSurvey = this.getOriginalShortSurvey(selectedSurvey);
          if (originalShortSurvey) {
            const shortSurvey = this._internalUserCommonService.selectedWellDataForInternalUser.AllShortSurveys?.find(
              s => s.Id === originalShortSurvey.Id
            );
            if (shortSurvey) {
              shortSurvey.SurveyType = numericValue;
              selectedSurvey.CorrectedSurvey.SurveyType = numericValue;
              // Handle SetDefinitiveTime based on survey type (matching WPF behavior)
              if (numericValue === this.surveyTypeEnum.Definitive) {
                selectedSurvey.CorrectedSurvey.SetDefinitiveTime = getUTCNow();
              } else {
                selectedSurvey.CorrectedSurvey.SetDefinitiveTime = null;
              }
            }
          }
        } else {
          const rawSurvey = this._internalUserCommonService.selectedWellDataForInternalUser.AllRawSurveys.find(
            rs => rs.Id === selectedSurvey.Id
          );
          if (rawSurvey) {
            rawSurvey.CorrectedSurvey.SurveyType = numericValue;
            // Handle SetDefinitiveTime based on survey type (matching WPF behavior)
            if (numericValue === this.surveyTypeEnum.Definitive) {
              rawSurvey.CorrectedSurvey.SetDefinitiveTime = getUTCNow();
            } else {
              rawSurvey.CorrectedSurvey.SetDefinitiveTime = null;
            }
          }
        }
      });
      // Trigger change detection after survey type changes to ensure UI and arrays update
      this.cdr.markForCheck();
      // Let Tie MWD (and anything else gated on HasDefinitive) react to the type change instantly,
      // without waiting on the slow Save -> reprocess -> reload round trip.
      this._internalUserCommonService.ifsConfigLocalRefresh.emit();
      
      // Mark well as modified whenever survey type changes (regardless of AutoCalcPosition)
      this._internalUserCommonService.wellModifiedStatus(
        this._internalUserCommonService.selectedWellDataForInternalUser.Id,
        true
      );
      
      if (this._internalUserCommonService.selectedWellDataForInternalUser.AutoCalcPosition) {
        this.processSurveyTypeChanger(numericValue, isSurveyType);
      } else {
        // No API call - update CorrectedSurvey LastEditedTime with UTC
        const currentUserEmail = this._commonService.userInfo?.email;
        const currentUtcTime = getUTCNow();
        this.selectedRawSurveysData.forEach(selectedSurvey => {
          if (selectedSurvey.CorrectedSurvey) {
            selectedSurvey.CorrectedSurvey.LastEditedBy = currentUserEmail;
            selectedSurvey.CorrectedSurvey.LastEditedTime = currentUtcTime;
          }
        });
      }
    } else {
      // Pump status change - use onSurveyPropertyChanged (no backend processing)
      this.selectedRawSurveysData.forEach(selectedSurvey => {
        this.onSurveyPropertyChanged(selectedSurvey, 'PumpStatus', numericValue);
        // Update workbench pump status tracking for each survey
        const depth = selectedSurvey.Depth?.toString();
        if (depth) {
          this._internalUserCommonService.workbenchPumpStatus = {
            ...this._internalUserCommonService.workbenchPumpStatus,
            [depth]: numericValue,
          };
        }
      });

      // Force UI update by creating new object references for Angular's OnPush change detection
      // Map through the array to create new survey objects with updated values
      this._internalUserCommonService.filteredRawSurveyArr = this._internalUserCommonService.filteredRawSurveyArr.map(survey => {
        // If this survey was updated, create a new reference
        const wasUpdated = this.selectedRawSurveysData.some(s => s.Id === survey.Id);
        if (wasUpdated) {
          return { ...survey, CorrectedSurvey: { ...survey.CorrectedSurvey } };
        }
        return survey;
      });

      // Mark component for check to ensure UI update with OnPush strategy
      this.cdr.markForCheck();
    }
  }

  // filterByCategory(): void {
  //   const { AllShortSurveys, AllRawSurveys } = this._internalUserCommonService.selectedWellDataForInternalUser;

  //   if (this.selectedCategory === MxSCategory.Short) {
  //     this._internalUserCommonService.filteredRawSurveyArr = AllShortSurveys.filter(
  //       survey => survey.CorrectedSurvey !== undefined && survey.CorrectedSurvey !== null
  //     );
  //   } else if (this.selectedCategory === MxSCategory.Full) {
  //     this._internalUserCommonService.filteredRawSurveyArr = AllRawSurveys.filter(
  //       survey => survey.CorrectedSurvey !== undefined && survey.CorrectedSurvey !== null
  //     );
  //   } else {
  //     this._internalUserCommonService.filteredRawSurveyArr = [
  //       ...AllRawSurveys.filter(survey => survey.CorrectedSurvey !== undefined && survey.CorrectedSurvey !== null),
  //       ...AllShortSurveys.filter(survey => survey.CorrectedSurvey !== undefined && survey.CorrectedSurvey !== null)
  //     ];
  //   }
  //   this._internalUserCommonService.filteredRawSurveyArr.sort((a, b) => a.Depth - b.Depth);
  // }

  filterByCategory(): void {
    const selectedCategoryType = this.selectedSurveyCategory;
    const { AllShortSurveys, AllRawSurveys } = this._internalUserCommonService.selectedWellDataForInternalUser;

    if (selectedCategoryType === MxSCategory.Short) {
      // For short surveys: use original data if they have CorrectedSurvey, otherwise convert them
      const shortSurveysWithCorrected = AllShortSurveys?.filter(
        survey => survey.CorrectedSurvey !== undefined && survey.CorrectedSurvey !== null
      ) || [];

      // If short surveys don't have CorrectedSurvey data, convert them
      const shortSurveysToConvert = AllShortSurveys?.filter(
        survey => (survey.CorrectedSurvey === undefined || survey.CorrectedSurvey === null) && survey.Enabled
      ) || [];
      const convertedShortSurveys = shortSurveysToConvert.map(shortSurvey => this.wrapShortSurveyAsRawSurvey(shortSurvey));

      this._internalUserCommonService.filteredRawSurveyArr = [...shortSurveysWithCorrected, ...convertedShortSurveys];
    } else if (selectedCategoryType === MxSCategory.Full) {
      this._internalUserCommonService.filteredRawSurveyArr = AllRawSurveys?.filter(
        survey => survey.CorrectedSurvey !== undefined && survey.CorrectedSurvey !== null
      ) || [];
    } else {
      // Combine both types
      const rawSurveys = AllRawSurveys?.filter(survey => survey.CorrectedSurvey !== undefined && survey.CorrectedSurvey !== null) || [];

      const shortSurveysWithCorrected = AllShortSurveys?.filter(
        survey => survey.CorrectedSurvey !== undefined && survey.CorrectedSurvey !== null
      ) || [];

      const shortSurveysToConvert = AllShortSurveys?.filter(
        survey => (survey.CorrectedSurvey === undefined || survey.CorrectedSurvey === null) && survey.Enabled
      ) || [];
      const convertedShortSurveys = shortSurveysToConvert.map(shortSurvey => this.wrapShortSurveyAsRawSurvey(shortSurvey));

      this._internalUserCommonService.filteredRawSurveyArr = [...rawSurveys, ...shortSurveysWithCorrected, ...convertedShortSurveys];
    }

    // Save filter state when category changes
    this.userStateManager?.save();

    // NOTE: Do not apply definitive filter here - it will be applied in applyFilters() after run filtering
    // Sort by Depth (primary) and DateTime (secondary) - matching WPF behavior
    this._internalUserCommonService.filteredRawSurveyArr.sort((a, b) => {
      // Primary: Sort by Depth (ascending)
      if (a.Depth !== b.Depth) {
        return a.Depth - b.Depth;
      }
      // Secondary: Sort by DateTime (ascending) when depths are equal
      return new Date(a.DateTime).getTime() - new Date(b.DateTime).getTime();
    });

    // Apply run and definitive filters
    let filteredData = [...this._internalUserCommonService.filteredRawSurveyArr];
    filteredData = this.filterByRunNumber(filteredData, this.selectedRunNumber);
    // Snapshot before the Show Definitive filter — this is what Export should use (view-only toggle).
    this.filteredRawSurveyArrForExport = filteredData;
    if (this.isShowDefinativeEnabled) {
      filteredData = filteredData.filter(
        survey => survey.CorrectedSurvey && Number(survey.CorrectedSurvey.SurveyType) === MxSSurveyType.Definitive
      );
    }
    this._internalUserCommonService.filteredRawSurveyArr = filteredData;

    this.cdr.markForCheck(); // Use markForCheck instead of detectChanges for non-blocking change detection

    // Scroll to bottom if enabled
    if (this._internalUserCommonService.scrollToBottomEnabled.value && this._internalUserCommonService.filteredRawSurveyArr?.length > 0) {
      this.scrollToBottom();
    }
  }

  defaultColumnOptions() {
    this.defaultButtonClicked = true;
    this.getUserConfirmStatus(
      'Are you sure to reset to default columns?',
      'Yes',
      'No',
      ''
    )
      .pipe(takeUntil(this.destroy$))
      .subscribe((confirmStatus: boolean) => {
      if (confirmStatus) {
        const wellId = this._internalUserCommonService.selectedWellDataForInternalUser.Id;
        const storageKey = 'correctedSurveyHeaders';
        const storedArray = localStorage.getItem(storageKey);
        let headersArray = storedArray ? JSON.parse(storedArray) : [];
        const existingHeaders = headersArray.find(item => item.wellId === wellId);
        if (existingHeaders) {
          this._internalUserCommonService.correctedSurveysUsersList = _.cloneDeep(
            this._internalUserCommonService.correctedSurveysUsersTempList
          );
          this._internalUserCommonService.correctedSurveysHeadersArrTempArr = _.cloneDeep(
            existingHeaders.headers
          );
          this._internalUserCommonService.correctedSurveysHeadersArrDefaultArr = _.cloneDeep(
            existingHeaders.headers
          );
          // Don't sort - maintain template order
          // this._internalUserCommonService.correctedSurveysUsersList.sort((a, b) =>
          //   a.title.localeCompare(b.title)
          // );
        }
      }
    });
    this.isTransferChanged = true;
    this.checkTransferListModified();
  }

  onSettingsColumns() {
    if (this.isDefaultTemplateSelected) {
      return;
    }

    // Right items in current order, left items sorted alphabetically
    const surveyRightItems = this._internalUserCommonService.correctedSurveysHeadersArr
      .filter(h => h.Visible)
      .map(header => ({ key: header.FriendlyName, title: header.FriendlyName, direction: 'right' as any }));
    const surveyLeftItems = this._internalUserCommonService.correctedSurveysHeadersArr
      .filter(h => !h.Visible)
      .map(header => ({ key: header.FriendlyName, title: header.FriendlyName, direction: 'left' as any }))
      .sort((a, b) => a.title.localeCompare(b.title));
    this._internalUserCommonService.correctedSurveysUsersList = [...surveyLeftItems, ...surveyRightItems];
    this._internalUserCommonService.correctedSurveysHeadersArrTempArr =
      _.cloneDeep(this._internalUserCommonService.correctedSurveysHeadersArr);
    this.isonColumnOptionVissible = true;
    this.isTransferListModified.set(false);
  }
  get isDefaultTemplateSelected(): boolean {
    const selectedTemplate = this._internalUserCommonService.selectedImportTemplate;
    const templateObj = this._internalUserCommonService.selectedDisplayTemplateinformation
      ?.find(t => t.Id === selectedTemplate);

    return templateObj?.TemplateName?.toLowerCase() === 'default';
  }


  filterOption = (inputValue: string, item: any) => {
    return item.title.toLowerCase().indexOf(inputValue.toLowerCase()) > -1;
  };

  drop(event: CdkDragDrop<string[]>) {
    const visible = this._internalUserCommonService.correctedSurveysHeadersArr.filter(h => h.Visible);
    const prev = this._internalUserCommonService.correctedSurveysHeadersArr.indexOf(visible[event.previousIndex]);
    const curr = this._internalUserCommonService.correctedSurveysHeadersArr.indexOf(visible[event.currentIndex]);
    moveItemInArray(this._internalUserCommonService.correctedSurveysHeadersArr, prev, curr);
    this.saveHeadersToStorage();

    this.updateGlobalLayoutIfExists();

    this.updateViewTemplateInDatabase();
    this.cdr.detectChanges();
  }


  private updateViewTemplateInDatabase(): void {
    const selectedTemplateId = this._internalUserCommonService.selectedImportTemplate;

    if (!selectedTemplateId) {
      return;
    }

    this._communicationService.getExportImportTemplateFromUI(selectedTemplateId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
      next: (response: any) => {
        const templateConfig = response?.Data?.ExportTemplateConfiguration;

        if (!templateConfig) {
          return;
        }

        const visibleColumns = this._internalUserCommonService.correctedSurveysHeadersArr
          .filter(h => h.Visible)
          .map(h => this._exportTemplateService.toWpfColumnName(h.Variable));

        templateConfig.TemplateContent = visibleColumns.join('á');

        const payload = {
          Data: this.encodeToBase64(JSON.stringify(templateConfig)),
          TemplateName: templateConfig.TemplateName,
          Description: templateConfig.Description,
          ImportFileName: templateConfig.ImportFileName,
          IsDefault: templateConfig.IsDefault ?? false,
          TemplateType: templateConfig.TemplateType,
          ROC: templateConfig.ROC,
          CreatedBy: templateConfig.CreatedBy,
          CreatedTime: templateConfig.CreatedTime,
          LastEditedBy: this._commonService.userInfo.email.toLowerCase(),
          LastEditedTime: new Date().toISOString(),
          Id: selectedTemplateId,
          State: templateConfig.State ?? 0
        };

        this._communicationService.saveExportImportTemplate(payload)
          .pipe(takeUntil(this.destroy$))
          .subscribe({
          next: () => {
            this.clearTemplateCache(selectedTemplateId);
          },
          error: (err) => {
          }
        });
      },
      error: (err) => {
      }
    });
  }


  private clearTemplateCache(templateId: string): void {
    try {

      const templateKey = 'exportTemplate';
      const storedTemplates = localStorage.getItem(templateKey);
      if (storedTemplates) {
        const templates = JSON.parse(storedTemplates);
        delete templates[templateId];
        localStorage.setItem(templateKey, JSON.stringify(templates));
      }


      const wellId = this._internalUserCommonService.selectedWellDataForInternalUser?.Id;
      if (wellId) {
        const storageKey = 'correctedSurveyHeaders';
        const storedArray = localStorage.getItem(storageKey);
        if (storedArray) {
          let headersArray = JSON.parse(storedArray);
          headersArray = headersArray.filter(item => item.wellId !== wellId);
          localStorage.setItem(storageKey, JSON.stringify(headersArray));
        }
      }


      const globalLayoutKey = 'surveys_globalColumnLayout';
      localStorage.removeItem(globalLayoutKey);

    } catch (e) {
    }
  }


  private encodeToBase64(str: string): string {
    return btoa(encodeURIComponent(str).replace(/%([0-9A-F]{2})/g,
      (_, p1) => String.fromCharCode(parseInt(p1, 16))));
  }

  private readonly MAX_CACHED_HEADER_WELLS = 10;

  private saveHeadersToStorage() {
    try {
      const wellId = this._internalUserCommonService.selectedWellDataForInternalUser.Id;
      const storageKey = 'correctedSurveyHeaders';
      const stored = localStorage.getItem(storageKey);
      const arr = stored ? JSON.parse(stored) : [];
      const idx = arr.findIndex(item => item.wellId === wellId);
      const headers = _.cloneDeep(this._internalUserCommonService.correctedSurveysHeadersArr);
      if (idx > -1) arr[idx].headers = headers;
      else arr.push({ wellId, wellName: this._internalUserCommonService.selectedWellDataForInternalUser.Name, headers });
      while (arr.length > this.MAX_CACHED_HEADER_WELLS) arr.shift();
      localStorage.setItem(storageKey, JSON.stringify(arr));
    } catch (e) { console.warn('[localStorage] correctedSurveyHeaders write failed:', e); }
    this._internalUserCommonService.correctedSurveysHeadersArrTempArr =
      _.cloneDeep(this._internalUserCommonService.correctedSurveysHeadersArr);
  }

  change(transferredList: TransferChange): void {
    this.isTransferChanged = true;
    const usersList = this._internalUserCommonService.correctedSurveysUsersList;
    const movedTitles = new Set(transferredList.list.map((item: TransferItem) => item['title']));
    const existingRightItems = usersList.filter(
      i => (i as any).direction === 'right' && !movedTitles.has(i['title'])
    );
    transferredList.list.forEach((item: TransferItem) => {
      const index = usersList.findIndex(x => x['title'] === item['title']);
      if (index > -1) {
        (usersList[index] as any).direction = transferredList.to === 'right' ? 'right' : 'left';
      }
    });
    const leftItems = usersList.filter(i => (i as any).direction === 'left');
    leftItems.sort((a, b) => a.title.localeCompare(b.title));
    if (transferredList.to === 'right') {
      const newlyAdded = usersList.filter(i => (i as any).direction === 'right' && movedTitles.has(i['title']));
      this._internalUserCommonService.correctedSurveysUsersList = [...leftItems, ...existingRightItems, ...newlyAdded];
    } else {
      this._internalUserCommonService.correctedSurveysUsersList = [...leftItems, ...existingRightItems];
    }
    this.checkTransferListModified();
  }

  checkTransferListModified(): void {
    const usersList = this._internalUserCommonService.correctedSurveysUsersList;
    const isModified = this._internalUserCommonService.correctedSurveysHeadersArrDefaultArr?.some(original => {
      const listItem = usersList.find(h => h['key'] === original.FriendlyName);
      return listItem && ((listItem as any).direction === 'right') !== original.Visible;
    });
    this.isTransferListModified.set(!!isModified);
  }

  get exactlyOneSelectedRightItem(): boolean {
    const selected = this._internalUserCommonService.correctedSurveysUsersList
      .filter(i => (i as any).direction === 'right' && (i as any).checked);
    return selected.length === 1;
  }

  moveSurveyColumnUp(): void {
    const usersList = this._internalUserCommonService.correctedSurveysUsersList;
    const rightItems = usersList.filter(i => (i as any).direction === 'right');
    const selected = rightItems.filter(i => (i as any).checked);
    if (selected.length !== 1) return;
    const idx = rightItems.findIndex(i => i['title'] === selected[0]['title']);
    if (idx <= 0) return;
    [rightItems[idx - 1], rightItems[idx]] = [rightItems[idx], rightItems[idx - 1]];
    const leftItems = usersList.filter(i => (i as any).direction === 'left');
    this._internalUserCommonService.correctedSurveysUsersList = [...leftItems, ...rightItems];
    this.isTransferChanged = true;
  }

  moveSurveyColumnDown(): void {
    const usersList = this._internalUserCommonService.correctedSurveysUsersList;
    const rightItems = usersList.filter(i => (i as any).direction === 'right');
    const selected = rightItems.filter(i => (i as any).checked);
    if (selected.length !== 1) return;
    const idx = rightItems.findIndex(i => i['title'] === selected[0]['title']);
    if (idx >= rightItems.length - 1) return;
    [rightItems[idx + 1], rightItems[idx]] = [rightItems[idx], rightItems[idx + 1]];
    const leftItems = usersList.filter(i => (i as any).direction === 'left');
    this._internalUserCommonService.correctedSurveysUsersList = [...leftItems, ...rightItems];
    this.isTransferChanged = true;
  }

  onSubmitColumOptions() {
    const wellId = this._internalUserCommonService.selectedWellDataForInternalUser.Id;
    const storageKey = 'correctedSurveyHeaders';
    const storedArray = localStorage.getItem(storageKey);
    let headersArray = storedArray ? JSON.parse(storedArray) : [];
    // Rebuild main array preserving order from transfer list
    const surveyRightTransfer = this._internalUserCommonService.correctedSurveysUsersList
      .filter(i => (i as any).direction === 'right');
    if (surveyRightTransfer.length === 0) {
      this._modalService.confirm({
        nzTitle: 'MaxSurvey',
        nzContent: 'Choose at least one column.',
        nzOkText: 'OK',
        nzCancelText: null,
        nzIconType: 'exclamation-circle'
      });
      return;
    }
    const surveyLeftTransfer = this._internalUserCommonService.correctedSurveysUsersList
      .filter(i => (i as any).direction === 'left');
    const reorderedSurveyHeaders: any[] = [];
    surveyRightTransfer.forEach(item => {
      const h = this._internalUserCommonService.correctedSurveysHeadersArr.find(hdr => hdr.FriendlyName === item['key']);
      if (h) reorderedSurveyHeaders.push({ ...h, Visible: true });
    });
    surveyLeftTransfer.forEach(item => {
      const h = this._internalUserCommonService.correctedSurveysHeadersArr.find(hdr => hdr.FriendlyName === item['key']);
      if (h) reorderedSurveyHeaders.push({ ...h, Visible: false });
    });
    this._internalUserCommonService.correctedSurveysHeadersArr = reorderedSurveyHeaders;
    this._internalUserCommonService.correctedSurveysHeadersArrTempArr = _.cloneDeep(reorderedSurveyHeaders);

    const index = headersArray.findIndex(item => item.wellId === wellId);
    if (index > -1) {
      headersArray[index].headers = _.cloneDeep(this._internalUserCommonService.correctedSurveysHeadersArr);
    } else {
      headersArray.push({
        wellId: wellId,
        wellName: this._internalUserCommonService.selectedWellDataForInternalUser.Name,
        headers: _.cloneDeep(this._internalUserCommonService.correctedSurveysHeadersArr),
      });
    }
    while (headersArray.length > this.MAX_CACHED_HEADER_WELLS) headersArray.shift();
    try { localStorage.setItem(storageKey, JSON.stringify(headersArray)); } catch (e) { console.warn('[localStorage] correctedSurveyHeaders write failed:', e); }
    this._internalUserCommonService.correctedSurveysUsersList =
      this._internalUserCommonService.correctedSurveysHeadersArr.map(headers => ({
        key: headers.FriendlyName,
        title: headers.FriendlyName,
        direction: headers.Visible ? 'right' : 'left',
      }));
    this.showSearch = false;
    this.isonColumnOptionVissible = false;
    this.isTransferChanged = false;
    this.isTransferListModified.set(false);
    this.useCurrentViewColumnsForExport = true;

    // Save column visibility settings to user state
    this.userStateManager?.save();
    this.updateViewTemplateInDatabase();
  }

  onColumnOptionCancel() {
    //  this._internalUserCommonService.correctedSurveysHeadersArr = _.cloneDeep(this._internalUserCommonService.correctedSurveysHeadersArrTempArr);
    this._internalUserCommonService.correctedSurveysUsersList =
      this._internalUserCommonService.correctedSurveysHeadersArr.map(headers => ({
        key: headers.FriendlyName,
        title: headers.FriendlyName,
        direction: headers.Visible ? 'right' : 'left',
      }));
    this.showSearch = false;
    this.isonColumnOptionVissible = false;
  }

  showDefinative() {
    // When Show Definitive checkbox is toggled, reapply all filters (category + run + definitive)
    // applyFilters() will automatically save the state
    this.applyFilters();
  }

  showASAResultViewModal(data) {
    this.selectedASAResultModalData = data;
    this.isASAResultModalVisible = true;
  }

  closeASAResultModal() {
    this.isASAResultModalVisible = false;
  }

  onASAResultModalClosed() {
    this.isASAResultModalFullscreen = false;
  }

  toggleASAResultModalFullscreen() {
    this.isASAResultModalFullscreen = !this.isASAResultModalFullscreen;
    this.cdr.detectChanges();
    setTimeout(() => {
      const modalBody = document.querySelector('.ant-modal-body');
      if (modalBody) {
      }
      const tableWrapper = document.querySelector('.rules-table.original-table');
      if (tableWrapper) {
      }
      const nzTable = document.querySelector('nz-table');
      if (nzTable) {
      }
    }, 100);
  }

  getASAResultDisplayValue(): string {
    const result = this.selectedASAResultModalData?.CorrectedSurvey?.ASAResult;
    const status = this.selectedASAResultModalData?.CorrectedSurvey?.SurveyStatus;
    if (status === MxSSurveyStatus.BackCorrected && result === MxSRuleResultEnum.NotExecuted) {
      return 'Not Executed';
    }
    return this.RuleResultEnum[result] || '';
  }




  public async exportTableToExcel(tableId: string, fileName: string): Promise<void> {
    if (this.isExporting) {
      return;
    }
    this.isExporting = true;
    let exportNonDefinitive = false;
    const exportTemplateIds = this._internalUserCommonService.selectedExportTemplate;
    const definitiveRows = this.filteredRawSurveyArrForExport.filter(
      row => row.CorrectedSurvey.SurveyType === MxSSurveyType.Definitive
    );
    const selectedId = this._internalUserCommonService.selectedExportTemplate;
    const templates = this._internalUserCommonService.selectedDisplayTemplateinformation;
    fileName = `${fileName} ${templates ? templates.find(t => t.Id === selectedId)?.TemplateName : ''}`;
    // Just store the API response in a variable - that's it
    const data: any = await firstValueFrom(this._communicationService.getExportImportTemplateFromUI(exportTemplateIds));


    // Extract ExportNonDefinitiveSurveys directly from the template configuration
    const exportConfig = data.Data.ExportTemplateConfiguration;
    exportNonDefinitive = exportConfig.ExportNonDefinitiveSurveys ?? false;
    if (definitiveRows.length === 0 && !exportNonDefinitive) {
      this._modalService.warning({
        nzTitle: 'Warning',
        nzContent:
          'Surveys cannot be exported. To export the surveys, change the Type of the surveys to "Definitive".',
        nzClassName: 'confirm-popup',
        nzAutofocus: 'ok',
        nzOkText: 'OK',
        nzOnOk: () => {
          this.isExporting = false;
        },
      });
      this.isExporting = false;
      return;
    }

    const isRigTimeZoneSet =
      this._internalUserCommonService.selectedWellDataForInternalUser.TimeZone;
    if (!isRigTimeZoneSet) {
      this._modalService.warning({
        nzTitle: 'Warning',
        nzContent:
          'Rig "Time Zone" has not been  set. Please set rig "Time Zone" in "Well Properties > Well Info" before exporting the survey.',
        nzOnOk: () => {
          this.exportData(tableId, fileName, definitiveRows)
            .finally(() => {
              this.isExporting = false;
            });
        },
        nzOnCancel: () => {
          this.isExporting = false;
        }
      });
      return;
    }

    // Export data - no template switching needed (exportData fetches headers independently)
    this.exportData(tableId, fileName, definitiveRows)
      .catch(error => {
        console.error('Export failed:', error);
        this._modalService.error({
          nzTitle: 'Export Error',
          nzContent: `Failed to export: ${error?.message || 'Unknown error'}`
        });
      })
      .finally(() => {
        this.isExporting = false;
      });
  }


  private async exportData(tableId: string, fileName: string, definitiveRows: any[]): Promise<void> {
    let exportNonDefinitive = false;
    const specialFormat = this._unitsHandlingService.specialFormatVariables;

    // Fetch export template configuration and headers independently
    const exportTemplateId = this._internalUserCommonService.selectedExportTemplate;
    const templateData: any = await firstValueFrom(this._communicationService.getExportImportTemplateFromUI(exportTemplateId));
    const exportConfig = templateData.Data.ExportTemplateConfiguration;

    // Parse template content to get column variables
    const templateContent = exportConfig.TemplateContent || '';
    let exportTemplateVariables = templateContent.split('á')
      .map(variable => variable.trim())
      .filter(Boolean)
      .map(variable => this._exportTemplateService.toAngularColumnName(variable)); // Convert WPF → Angular format
    const selectedTemplateVariables = new Set(exportTemplateVariables.map(variable => variable.toLowerCase()));

    // Create ordered template columns
    const orderedTemplateColumns = exportTemplateVariables.map((variable, index) => ({
      Variable: variable,
      Order: index + 1,
      LastWord: variable.split('.').pop()?.toLowerCase()
    }));

    // Fetch all available headers from API (not from service state)
    const allHeadersData: any = await firstValueFrom(this._communicationService.getCorrectedSurveysHeaders());

    // Map headers with order and visibility based on export template
    let exportTemplateHeaders = allHeadersData.map(header => {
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

    // Set Visible property based on exact template variable matching
    exportTemplateHeaders = exportTemplateHeaders.map(header => {
      const headerVariable = (header.Variable || '').toLowerCase();
      const headerVariableWithoutPrefix = headerVariable.replace(/^correctedsurvey\./, '');
      const isVisible =
        selectedTemplateVariables.has(headerVariable) ||
        selectedTemplateVariables.has(headerVariableWithoutPrefix) ||
        selectedTemplateVariables.has(`correctedsurvey.${headerVariableWithoutPrefix}`);

      return { ...header, Visible: isVisible };
    });

    // Sort by order
    exportTemplateHeaders.sort((a, b) => a.Order - b.Order);
    exportNonDefinitive = exportConfig.ExportNonDefinitiveSurveys ?? false;

    const surveysToProcess = exportNonDefinitive
      ? this.filteredRawSurveyArrForExport.filter(
        row => row.CorrectedSurvey?.SurveyType === MxSSurveyType.Definitive ||
          row.CorrectedSurvey?.SurveyType === MxSSurveyType.Undefined
      )
      : definitiveRows;

    const currentUnitSystem = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem;
    const isMetric = currentUnitSystem === 1;

    // Get timezone type from export template configuration (Number() ensures string "0" from API matches enum 0)
    const timeZoneType = Number(exportConfig.TimeZoneType ?? MxSTimeZoneTypes.RigTimeZone);
    const rigTimeZone = this._internalUserCommonService.selectedWellDataForInternalUser?.TimeZone || '';

    // Always use export template headers for export (not view template headers)
    const visibleHeaders = exportTemplateHeaders.filter(h => h.Visible);

    if (visibleHeaders.length === 0) {
      console.error('No visible headers found for export!');
      throw new Error('No visible columns found in export template');
    }

    const headers = visibleHeaders.map(h => {
      if (h.IsDateFormat && (h.FriendlyName.includes('Time&Date') || h.FriendlyName.includes('[UTC'))) {
        // Use TimeHelper to get timezone-aware header for Time&Date, Atomic Survey Time, and Obs Time&Date Raw
        return this.timeHelper.getTimeZoneHeader(h.FriendlyName, timeZoneType.toString(), rigTimeZone);
      }

      // Temperature: update unit based on current system (stored in F, shown as F or C)
      if (h.FriendlyName?.toLowerCase().includes('temperature') || h.Variable?.toLowerCase().includes('temperature')) {
        const tempUnit = isMetric ? '°C' : '°F';
        return `${h.FriendlyName} (${tempUnit})`;
      }

      // Only add unit labels if UnitName exists
      if (h.UnitName && h.UnitName.trim() !== '') {
        // For RequiresUnitConversion columns, show unit based on system
        if (h.RequiresUnitConversion) {
          const unitLabel = isMetric ? 'm' : 'ft';
          return `${h.FriendlyName} (${unitLabel})`;
        }
        // For non-conversion columns, use original UnitName
        return `${h.FriendlyName} (${h.UnitName})`;
      }

      // No UnitName, return just FriendlyName
      return h.FriendlyName;
    });

    const rows = surveysToProcess.map((survey, surveyIndex) => {
      return visibleHeaders.map(header => {
        const keys = header.Variable.split('.');
        let value: any = survey;
        for (const key of keys) {
          if (key === 'RunNumber') {
            value = survey.Run?.RunNumber || '';
            break;
          }
          value = value?.[key];
        }
        if (value === null || value === undefined) return '';
        if (header.EnumName) {
          const enumObj = this[header.EnumName];
          if (!enumObj) {
            return '';
          }
          if (enumObj[value] !== undefined && enumObj[value] !== null) return enumObj[value];
          const numericKey = Number(value);
          if (!isNaN(numericKey) && enumObj[numericKey] !== undefined && enumObj[numericKey] !== null) return enumObj[numericKey];
          return '';
        }
        if (header.IsDateFormat) {
          // Timezone conversion for date fields
          // DateTime: stored as CLIENT/LOCAL time - needs conversion
          // ObservatoryDateTimeRaw: stored as UTC - needs conversion
          // AtomicRigTime: stored as UTC - needs conversion
          const needsTimezoneConversion = header.Variable === 'CorrectedSurvey.DateTime' ||
            header.Variable === 'DateTime' ||
            header.Variable === 'CorrectedSurvey.ObservatoryDateTimeRaw' ||
            header.Variable === 'CorrectedSurvey.AtomicRigTime';

          const isDateTimeField = header.Variable === 'CorrectedSurvey.DateTime' || header.Variable === 'DateTime';

          if (needsTimezoneConversion && timeZoneType !== undefined) {
            let parsedDate: Date | null = null;

            if (value instanceof Date) {
              parsedDate = value;
            } else if (typeof value === 'string') {
              // Try "MM-dd-yyyy HH:mm:ss.SSS" format (objectMapper output) - parse as UTC
              const mmddParts = value.match(/^(\d{2})-(\d{2})-(\d{4})\s+(\d{2}):(\d{2}):(\d{2})(?:\.(\d{3}))?$/);
              if (mmddParts) {
                parsedDate = new Date(Date.UTC(+mmddParts[3], +mmddParts[1] - 1, +mmddParts[2], +mmddParts[4], +mmddParts[5], +mmddParts[6], +(mmddParts[7] || 0)));
              } else if (value.match(/^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}/)) {
                // Try ISO format
                const utcValue = value.endsWith('Z') ? value : value + 'Z';
                parsedDate = new Date(utcValue);
              } else {
                // Try dd-MMM-yy HH:mm:ss format (e.g., "12-Mar-26 17:05:38")
                const ddMMMyyParts = value.match(/^(\d{1,2})-([A-Za-z]{3})-(\d{2})\s+(\d{2}):(\d{2}):(\d{2})$/);
                if (ddMMMyyParts) {
                  const monthMap = { 'jan': 0, 'feb': 1, 'mar': 2, 'apr': 3, 'may': 4, 'jun': 5, 'jul': 6, 'aug': 7, 'sep': 8, 'oct': 9, 'nov': 10, 'dec': 11 };
                  const monthNum = monthMap[ddMMMyyParts[2].toLowerCase()];
                  if (monthNum !== undefined) {
                    const fullYear = 2000 + parseInt(ddMMMyyParts[3]);
                    // For DateTime, parse as UTC so numbers match (17:05 → UTC 17:05), then convert from rig time
                    // For others, already UTC
                    if (isDateTimeField) {
                      parsedDate = new Date(Date.UTC(fullYear, monthNum, +ddMMMyyParts[1], +ddMMMyyParts[4], +ddMMMyyParts[5], +ddMMMyyParts[6]));
                    } else {
                      parsedDate = new Date(Date.UTC(fullYear, monthNum, +ddMMMyyParts[1], +ddMMMyyParts[4], +ddMMMyyParts[5], +ddMMMyyParts[6]));
                    }
                  }
                }
              }
            }

            if (parsedDate && !isNaN(parsedDate.getTime())) {
              const rigOffsetMinutes = this.parseTimezoneOffset(rigTimeZone);
              let displayDate: Date;

              if (isDateTimeField) {
                // DateTime value is in RIG timezone - convert to target timezone
                const rigOffsetMinutes = this.parseTimezoneOffset(rigTimeZone);

                if (timeZoneType === MxSTimeZoneTypes.RigTimeZone) {
                  // Keep as rig time
                  displayDate = parsedDate;
                } else if (timeZoneType === MxSTimeZoneTypes.UTCTimeZone) {
                  // Rig → UTC: subtract rig offset from the parsed value
                  displayDate = new Date(parsedDate.getTime() - (rigOffsetMinutes * 60000));
                } else if (timeZoneType === MxSTimeZoneTypes.ClientTimeZone) {
                  // Rig → UTC → Client
                  const clientOffsetMinutes = -new Date().getTimezoneOffset();
                  const utcTime = parsedDate.getTime() - (rigOffsetMinutes * 60000);
                  displayDate = new Date(utcTime + (clientOffsetMinutes * 60000));
                } else {
                  displayDate = parsedDate;
                }
              } else {
                // ObservatoryDateTimeRaw & AtomicRigTime are stored as UTC - convert FROM UTC TO target timezone
                if (timeZoneType === MxSTimeZoneTypes.RigTimeZone) {
                  // UTC → Rig: add rig offset
                  displayDate = new Date(parsedDate.getTime() + (rigOffsetMinutes * 60000));
                } else if (timeZoneType === MxSTimeZoneTypes.UTCTimeZone) {
                  // Already UTC
                  displayDate = parsedDate;
                } else if (timeZoneType === MxSTimeZoneTypes.ClientTimeZone) {
                  // UTC → Client: add client offset
                  const clientOffsetMinutes = -new Date().getTimezoneOffset();
                  displayDate = new Date(parsedDate.getTime() + (clientOffsetMinutes * 60000));
                } else {
                  displayDate = parsedDate;
                }
              }

              const month = displayDate.getUTCMonth() + 1;
              const day = displayDate.getUTCDate();
              const year = displayDate.getUTCFullYear();
              const hours = displayDate.getUTCHours().toString().padStart(2, '0');
              const minutes = displayDate.getUTCMinutes().toString().padStart(2, '0');
              return `${month}/${day}/${year} ${hours}:${minutes}`;
            }
          }
          const date = new Date(value);
          const month = date.getMonth() + 1;
          const day = date.getDate();
          const year = date.getFullYear();
          const hours = date.getHours().toString().padStart(2, '0');
          const minutes = date.getMinutes().toString().padStart(2, '0');

          return `${month}/${day}/${year} ${hours}:${minutes}`;
        }

        // Special handling for Latitude and Longitude fields
        const friendlyNameLower = header.FriendlyName?.toLowerCase();
        if (friendlyNameLower === 'latitude' || friendlyNameLower === 'longitude') {
          if (value !== null && value !== undefined && value !== '') {
            const numValue = typeof value === 'number' ? value : parseFloat(value);
            if (!isNaN(numValue)) {
              const isLatitude = friendlyNameLower === 'latitude';
              const useDecimalFormat = this._internalUserCommonService.showDecimalDegrees;
              if (isLatitude) {
                return FormatHelper.ParseGeoLatitudeToString(numValue, useDecimalFormat);
              } else {
                return FormatHelper.ParseGeoLongitudeToString(numValue, useDecimalFormat);
              }
            }
          }
          return '';
        }

        if (header.convertProcessTIme || header.convertProcessTime) {
          const formattedTime = this._timeFormatService.getTimeSpanStringFromObject(value as any);
          if (formattedTime) return formattedTime;
          // If value is an object with no valid timespan properties, return empty string
          // This prevents "[object Object]" from appearing in Excel when Process Time is missing
          if (typeof value === 'object') return '';
          return value?.toString?.() || '';
        }

        // Special handling for RigTimeOffset (Survey Time Offset) - format as hh:mm:ss for Excel export
        if (header.Variable === 'RigTimeOffset' || header.Variable === 'CorrectedSurvey.RigTimeOffset') {
          // Use pre-formatted value if available, otherwise format the raw value
          const formattedValue = (survey.CorrectedSurvey as any)?.FormattedRigTimeOffset ??
            (survey as any).FormattedRigTimeOffset;
          if (formattedValue) {
            return formattedValue;
          }
          // If no pre-formatted value, format it now
          if (value !== null && value !== undefined) {
            return this.formatRigTimeOffset(value);
          }
          return '';
        }

        // Apply unit conversion if required and value is numeric
        if (header.RequiresUnitConversion && typeof value === 'number') {
          if (isMetric) {
            // Convert from feet to meters using UnitsHandlingService (data is stored in feet)
            const request = {
              value: [value],
              from: 'ft',
              to: 'm',
              isshortunit: true
            };
            const result = this._unitsHandlingService._coreUnitManagerService.uomConvert(request);
            const convertedValue = result?.value?.[0];
            value = typeof convertedValue === 'string' ? parseFloat(convertedValue) : convertedValue;
          }
        }

        if ((header.FriendlyName?.toLowerCase().includes('temperature') ||
          header.Variable?.toLowerCase().includes('temperature')) &&
          typeof value === 'number') {
          value = survey.CorrectedSurvey?.Temperature ?? value;
          const isFahrenheit = (header.UnitName?.toLowerCase() === 'f' || header.UnitName?.toLowerCase() === '°f');
          if (isMetric && isFahrenheit) {
            value = (value - 32) * 5 / 9;
          }
          return parseFloat(this.formatFixed(value, header.FormatType));
        }

        if (specialFormat.includes(header.FriendlyName)) {
          return parseFloat(this.formatFixed(value, header.FormatType));
        }

        // Apply decimal formatting based on system and UnitName
        if (typeof value === 'number') {
          if (header.UnitName && header.UnitName.trim() !== '') {
            // For RequiresUnitConversion columns, show unit based on system
            if (header.RequiresUnitConversion) {
              // If metric system, use 3 decimals (data converted to meters)
              if (isMetric) {
                return parseFloat(this.formatFixed(value, 3));
              }
              // If NOT metric and unit is ft, use 2 decimals
              else {
                return parseFloat(this.formatFixed(value, 2));
              }
            }
            // For columns with UnitName but no conversion, use FormatType if available

            return parseFloat(this.formatFixed(value, header.FormatType));

          }
          // No UnitName, use FormatType if available
          else {
            return parseFloat(this.formatFixed(value, header.FormatType));
          }
        }
        return value;
      });
    });

    const wb: XLSX.WorkBook = XLSX.utils.book_new();
    if (this._internalUserCommonService.mergeAllSpreadsheet) {
      // Export all surveys in a single sheet (merged mode)
      const dataToExport = rows.length > 0 ? [headers, ...rows] : [headers];
      const ws: XLSX.WorkSheet = XLSX.utils.aoa_to_sheet(dataToExport);
      this.formatLeadingZeroCells(ws);
      XLSX.utils.book_append_sheet(wb, ws, 'All Surveys');
    }
    else {
      const runGroups = this.groupSurveysByRun(surveysToProcess);

      runGroups.forEach((runSurveys, runNumber) => {
        const runRows = runSurveys.map(s => rows[surveysToProcess.findIndex(d => d?.Id === s?.Id)]);
        const ws: XLSX.WorkSheet = XLSX.utils.aoa_to_sheet([headers, ...runRows]);
        this.formatLeadingZeroCells(ws);
        XLSX.utils.book_append_sheet(wb, ws, `Run ${runNumber}`);
      });
    }

    const wbout: ArrayBuffer = XLSX.write(wb, { bookType: 'xlsx', type: 'array' });
    const filePath = `${fileName}.xlsx`;
    saveAs(new Blob([wbout], { type: 'application/octet-stream' }), filePath);

    setTimeout(() => {
      const runGroups = this.groupSurveysByRun(surveysToProcess);
      const runMessages: string[] = [];
      runGroups.forEach((runSurveys, runNumber) => {
        runMessages.push(`Run ${runNumber.toString().padStart(4, '0')} : Success Total Survey Counts: ${runSurveys.length}`);
      });
      this._modalService.success({
        nzTitle: 'Max Survey',
        nzContent: 'Survey exported successfully.<br>' + runMessages.join('<br>')
      });
    }, 2000);

  }

  /**
   * Post-process worksheet to convert leading-zero numeric strings (e.g. RunNumber "0300")
   * into proper numeric cells with a zero-padded format so Excel displays them correctly
   * without the "number stored as text" warning.
   */
  private formatLeadingZeroCells(ws: XLSX.WorkSheet): void {
    const ref = ws['!ref'];
    if (!ref) return;
    const range = XLSX.utils.decode_range(ref);
    for (let R = range.s.r + 1; R <= range.e.r; ++R) { // skip header row
      for (let C = range.s.c; C <= range.e.c; ++C) {
        const cell = ws[XLSX.utils.encode_cell({ r: R, c: C })];
        if (cell && cell.t === 's' && typeof cell.v === 'string' && /^\d+$/.test(cell.v)) {
          const originalLength = cell.v.length;
          const hasLeadingZero = originalLength > 1 && cell.v[0] === '0';
          cell.v = parseInt(cell.v, 10);
          cell.t = 'n';
          if (hasLeadingZero) {
            cell.z = '0'.repeat(originalLength); // e.g. "0000" for "0300"
          }
        }
      }
    }
  }

  /**
   * Group surveys by run number for separate sheet export
   */
  private groupSurveysByRun(definitiveRows: any[]): Map<string, any[]> {
    const runGroups = new Map<string, any[]>();

    definitiveRows.forEach(survey => {
      const runNumber = survey?.Run?.RunNumber || 'Unknown';
      if (!runGroups.has(runNumber)) {
        runGroups.set(runNumber, []);
      }
      runGroups.get(runNumber).push(survey);
    });

    return runGroups;
  }

  // processCorrectedSurvey(processMSA: boolean, processPositionOnly: boolean, processUncertainityOnly: boolean) {
  //   let isProcessingCanceled = false
  //   // const selectedSurveys: any[] = this.selectedRawSurveysData.map(item => ({
  //   //     Id: item?.CorrectedSurvey?.Id,
  //   //     Depth: item?.CorrectedSurvey?.Depth,
  //   //     DateTime: item?.CorrectedSurvey?.DateTime,
  //   // }));

  //   const filteredSurveys = this.selectedRawSurveysData.filter(item =>
  //     !item?.CorrectedSurvey?.Solution?.IcarusExcludedSurveys && !item?.CorrectedSurvey?.Solution?.CazandraExcludedSurveys &&
  //     !item?.CorrectedSurvey?.Solution?.AziErrorExcludedSurveys
  //   );

  //   const selectedSurveys: any[] = filteredSurveys.map(item => ({
  //     Id: item?.CorrectedSurvey?.Id,
  //     Depth: item?.CorrectedSurvey?.Depth,
  //     DateTime: item?.CorrectedSurvey?.DateTime,
  //     SurveyType:item?.CorrectedSurvey?.SurveyType
  //   }));

  //   const reprocessingSurveys = filteredSurveys.filter(item =>
  //     item?.CorrectedSurvey?.SurveyStatus === MxSSurveyStatus.Processed &&
  //     item?.CorrectedSurvey?.SurveyType === MxSSurveyType.Definitive
  //   );

  //   if (reprocessingSurveys.length > 0) {
  //     this._modalService.warning({
  //       nzTitle: 'MaxSurvey',
  //       nzContent: 'Warning, you are about to reprocess one or more definitive surveys.Are you sure you wish to continue?',
  //       nzOkText: 'OK',
  //       nzClassName: 'warning-modal',
  //       nzOnOk: () =>{}

  //     });
  //     return; // Stop processing
  //   }

  //   const uniqueSelectedSurveys = selectedSurveys.filter((survey, index, self) =>
  //     index === self.findIndex(s => s.Id === survey.Id)
  //   );
  //   let processingPayload: ProcessingPayload = new ProcessingPayload();
  //   processingPayload.compressedwell = this._internalUserCommonService.getCompressSelectedWellData();
  //   processingPayload.CorrectedSurveys = uniqueSelectedSurveys;
  //   processingPayload.IsAutoProcessEnabled = true;
  //   processingPayload.processingOptions = {
  //     runASA: false,
  //     processingCaller: 1,
  //     isProcessMSA: processMSA,
  //     isProcessPositionOnly: processPositionOnly,
  //     processUncertainityOnly: processUncertainityOnly
  //   };
  //   processingPayload.WellId = this._internalUserCommonService.selectedWellDataForInternalUser.Id;
  //   loadingServiceShow(1, 'addwellbtn', true, 'Processing Surveys Press Esc key to cancel');

  //   const escKeyListener = (event: KeyboardEvent) => {
  //     if (event.key === 'Escape') {
  //       isProcessingCanceled = true;
  //       loadingServiceHide('addwellbtn');
  //       this._notification.warning('', 'Process survey is cancelled', {
  //         nzClass: 'notification-class',
  //         nzPlacement: 'topRight',
  //         nzDuration: 2000,
  //       });
  //       document.removeEventListener('keydown', escKeyListener);
  //     }
  //   };

  //   document.addEventListener('keydown', escKeyListener);
  //   if (!isProcessingCanceled) {
  //     this._communicationService.ProcessCorrectedSurveys(processingPayload).subscribe((data: any) => {
  //       if (data.Success && !isProcessingCanceled) {
  //         loadingServiceHide('addwellbtn');
  //         let updateWell: Well = this._internalUserCommonService.parseCompressedData(data.Data);
  //         if (!processUncertainityOnly) {
  //           this._internalUserCommonService.selectedWellDataForInternalUser = updateWell;
  //           this._internalUserCommonService.updateWellData(updateWell, updateWell.Id);
  //           this._internalUserCommonService.wellModifiedStatus(updateWell.Id, true);
  //         }
  //         this.clearSelection('selectedRawSurveysData');
  //         this._notification.success('', 'Surveys processed successfully', {
  //           nzClass: 'notification-class',
  //           nzPlacement: 'topRight',
  //           nzDuration: 2000,
  //         });
  //       }
  //     }, (err) => {
  //       if (!isProcessingCanceled) {
  //         this._internalUserCommonService.errorHandeling(err);
  //       }
  //     });
  //   }

  //   if (!isProcessingCanceled) {
  //     this.clearSelection('selectedRawSurveysData');
  //   }
  // }
  processCorrectedSurvey(
    processMSA: boolean,
    processPositionOnly: boolean,
    processUncertainityOnly: boolean
  ) {
    let isProcessingCanceled = false;

    const filteredSurveys = this.selectedRawSurveysData.filter(
      item =>
        !item?.CorrectedSurvey?.Solution?.IcarusExcludedSurveys &&
        !item?.CorrectedSurvey?.Solution?.CazandraExcludedSurveys &&
        !item?.CorrectedSurvey?.Solution?.AziErrorExcludedSurveys
    );

    const selectedSurveys: any[] = filteredSurveys.map(item => ({
      Id: item?.CorrectedSurvey?.Id,
      Depth: item?.CorrectedSurvey?.Depth,
      DateTime: item?.CorrectedSurvey?.DateTime,
      SurveyType: item?.CorrectedSurvey?.SurveyType,
    }));

    const reprocessingSurveys = filteredSurveys.filter(
      item => item?.CorrectedSurvey?.SurveyType === MxSSurveyType.Definitive
    );

    const continueProcessing = () => {
      const uniqueSelectedSurveys = selectedSurveys.filter(
        (survey, index, self) => index === self.findIndex(s => s.Id === survey.Id)
      );

      // ⭐ CLEANUP VALUES BEFORE SENDING TO API
      if (processPositionOnly) {
        const selectedSurveyIds = uniqueSelectedSurveys.map(s => s.Id);
        this._internalUserCommonService.selectedWellDataForInternalUser.AllRawSurveys?.forEach(rawSurvey => {
          if (rawSurvey?.CorrectedSurvey && selectedSurveyIds.includes(rawSurvey.CorrectedSurvey.Id)) {
            rawSurvey.CorrectedSurvey.Values = [];
          }
        });
      }

      let processingPayload: ProcessingPayload = new ProcessingPayload();
      processingPayload.compressedwell =
        this._internalUserCommonService.getCompressSelectedWellData();

      processingPayload.CorrectedSurveys = uniqueSelectedSurveys;
      processingPayload.IsAutoProcessEnabled = true;
      processingPayload.processingOptions = {
        runASA: false,
        processingCaller: 1,
        isProcessMSA: processMSA,
        isProcessPositionOnly: processPositionOnly,
        isProcessUncertainityOnly: processUncertainityOnly,
      };
      processingPayload.WellId = this._internalUserCommonService.selectedWellDataForInternalUser.Id;

      loadingServiceShow(1, 'addwellbtn', true, 'Processing Surveys Press Esc key to cancel');

      const escKeyListener = (event: KeyboardEvent) => {
        if (event.key === 'Escape') {
          isProcessingCanceled = true;
          loadingServiceHide('addwellbtn');
          this._notification.warning('', 'Process survey is cancelled', {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 2000,
          });
          document.removeEventListener('keydown', escKeyListener);
        }
      };

      document.addEventListener('keydown', escKeyListener);

      if (!isProcessingCanceled) {
        this._communicationService.ProcessCorrectedSurveys(processingPayload)
          .pipe(takeUntil(this.destroy$))
          .subscribe(
          (data: any) => {
            if (data.Success && !isProcessingCanceled) {
              loadingServiceHide('addwellbtn');
              let updateWell: Well = this._internalUserCommonService.parseCompressedData(data.Data);

              this._internalUserCommonService.selectedWellDataForInternalUser = updateWell;
              this._internalUserCommonService.updateWellData(updateWell, updateWell.Id);

              const currentUserEmail = this._commonService.userInfo?.email;
              const currentTime = new Date();
              const filteredSurveyIds = filteredSurveys.map(survey => survey.CorrectedSurvey?.Id);

              this._internalUserCommonService.selectedWellDataForInternalUser.AllRawSurveys?.forEach(rawSurvey => {
                if (rawSurvey.CorrectedSurvey && filteredSurveyIds.includes(rawSurvey.CorrectedSurvey.Id)) {
                  rawSurvey.CorrectedSurvey.LastEditedBy = currentUserEmail;
                  rawSurvey.CorrectedSurvey.LastEditedTime = currentTime;
                }
              });

              this._internalUserCommonService.wellModifiedStatus(updateWell.Id, true);
              this.clearSelection('selectedRawSurveysData');
              this._notification.success('', 'Surveys processed successfully', {
                nzClass: 'notification-class',
                nzPlacement: 'topRight',
                nzDuration: 2000,
              });


              if (this._internalUserCommonService.scrollToBottomEnabled.value) {
                this.scrollToBottom();
              }
            }
          },
          err => {
            if (!isProcessingCanceled) {
              this._internalUserCommonService.errorHandeling(err);
            }
          }
        );
      }

      if (!isProcessingCanceled) {
        this.clearSelection('selectedRawSurveysData');
      }
    };

    if (reprocessingSurveys.length > 0 && this._internalUserCommonService.reprocessDefinitiveWarning) {
      this._modalService.warning({
        nzTitle: 'MaxSurvey',
        nzContent:
          'Warning, you are about to reprocess one or more definitive surveys. Are you sure you wish to continue?',
        nzOkText: 'OK',
        nzCancelText: 'Cancel',
        nzOnOk: () => {
          continueProcessing();
        },
      });
    } else {
      continueProcessing();
    }
  }

  processSurveyTypeChanger(numericValue: number, isSurveyType: boolean) {
    const selectedSurveys: any[] = this.selectedRawSurveysData.map(item => ({
      Id: item?.CorrectedSurvey?.Id,
      Depth: item?.CorrectedSurvey?.Depth,
      DateTime: item?.CorrectedSurvey?.DateTime,
      SurveyType: item?.CorrectedSurvey?.SurveyType

    }));


    const uniqueSelectedSurveys = selectedSurveys.filter(
      (survey, index, self) => index === self.findIndex(s => s.Id === survey.Id)
    );

    let processingPayload: any = {};
    processingPayload.compressedwell =
      this._internalUserCommonService.getCompressSelectedWellData();
    processingPayload.correctedSurveys = uniqueSelectedSurveys;
    processingPayload.processCorrectedSurveyForPosition = {
      runASA: false,
      processingCaller: 1,
      isProcessMSA: false,
      isProcessPositionOnly: true,
      processUncertainityOnly: false,
    };
    processingPayload.definitivePositionWarning = true;
    processingPayload.processCorrectedSurveyForUncertainity = {
      runASA: false,
      processingCaller: 1,
      isProcessMSA: false,
      isProcessPositionOnly: false,
      isProcessUncertainityOnly: true,
    };
    processingPayload.WellId = this._internalUserCommonService.selectedWellDataForInternalUser.Id;

    this._communicationService.processSurveyTypeChange(processingPayload)
      .pipe(takeUntil(this.destroy$))
      .subscribe(
      (data: any) => {
        if (data.Success) {
          let updateWell: Well = this._internalUserCommonService.parseCompressedData(data.Data);
          const selectedSurveyIds = uniqueSelectedSurveys.map(survey => survey.Id);

          this._internalUserCommonService.selectedWellDataForInternalUser = updateWell;
          this._internalUserCommonService.updateWellData(updateWell, updateWell.Id);

          // Update LastEditedBy only after successful processing
          const currentUserEmail = this._commonService.userInfo?.email;
          const currentTime = getUTCNow();

          // Update AllRawSurveys
          this._internalUserCommonService.selectedWellDataForInternalUser.AllRawSurveys?.forEach(rawSurvey => {
            if (rawSurvey.CorrectedSurvey && selectedSurveyIds.includes(rawSurvey.CorrectedSurvey.Id)) {
              if (isSurveyType) {
                rawSurvey.LastEditedBy = currentUserEmail;
                rawSurvey.LastEditedTime = currentTime;
                rawSurvey.CorrectedSurvey.LastEditedBy = currentUserEmail;
                rawSurvey.CorrectedSurvey.LastEditedTime = currentTime;
                // Only set TypeEditedBy for Raw Surveys (not Short Surveys)
                if (!this.isShortSurvey(rawSurvey)) {
                  rawSurvey.CorrectedSurvey.TypeEditedBy = currentUserEmail;
                }
              }
            }
          });

          // Update AllShortSurveys
          this._internalUserCommonService.selectedWellDataForInternalUser.AllShortSurveys?.forEach(shortSurvey => {
            if (selectedSurveyIds.includes(shortSurvey.Id)) {
              if (isSurveyType) {
                shortSurvey.LastEditedBy = currentUserEmail;
                shortSurvey.LastEditedTime = currentTime;
              }
            }
          });

          this._internalUserCommonService.wellModifiedStatus(updateWell.Id, true);

          this._notification.success('', 'Surveys processed successfully', {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 2000,
          });

          // Scroll to bottom after processing if enabled
          if (this._internalUserCommonService.scrollToBottomEnabled.value) {
            this.scrollToBottom();
          }

           
        }
      },
      err => {
        this._internalUserCommonService.errorHandeling(err);
      }
    );
  }

  resetToOriginals() {
    const selectedSurveys: any[] = this.selectedRawSurveysData.map(item => ({
      Id: item?.CorrectedSurvey?.Id,
      Depth: item?.CorrectedSurvey?.Depth,
      DateTime: item?.CorrectedSurvey?.DateTime,
    }));
    const uniqueSelectedSurveys = selectedSurveys.filter(
      (survey, index, self) => index === self.findIndex(s => s.Id === survey.Id)
    );
    let processingPayload: ProcessingPayload = new ProcessingPayload();
    processingPayload.compressedwell =
      this._internalUserCommonService.getCompressSelectedWellData();
    processingPayload.CorrectedSurveys = uniqueSelectedSurveys;
    processingPayload.IsAutoProcessEnabled = true;
    processingPayload.processingOptions = {
      runASA: false,
      processingCaller: 1,
      isProcessMSA: true,
      isProcessPositionOnly: true,
      isProcessUncertainityOnly: true,
    };
    processingPayload.WellId = this._internalUserCommonService.selectedWellDataForInternalUser.Id;

    loadingServiceShow(1, 'addwellbtn', true, 'Resetting Surveys');
    this._communicationService.resetToOriginalsSurveys(processingPayload)
      .pipe(takeUntil(this.destroy$))
      .subscribe(
      response => {
        loadingServiceHide('addwellbtn');
        const updateWell: Well = this._internalUserCommonService.parseCompressedData(response.Data);
        const currentUserEmail = this._commonService.userInfo?.email;
        const selectedIds = new Set(uniqueSelectedSurveys.map(s => s.Id));

        updateWell.Runs?.forEach(run => run.RawSurveys?.forEach(rawSurvey => {
          if (rawSurvey?.CorrectedSurvey?.Id && selectedIds.has(rawSurvey.CorrectedSurvey.Id)) {
            rawSurvey.CorrectedSurvey.LastEditedBy = rawSurvey.CorrectedSurvey.TypeEditedBy = currentUserEmail;
          }
        }));
        this._internalUserCommonService.selectedWellDataForInternalUser = updateWell;
        this._internalUserCommonService.updateWellData(updateWell, updateWell.Id);
        this._internalUserCommonService.wellModifiedStatus(updateWell.Id, true);
        this._notification.success('', 'Surveys Reset Successfully', {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
      },
      err => {
        this._internalUserCommonService.errorHandeling(err);
      }
    );
    this.clearSelection('selectedRawSurveysData');
  }

  /**
   * Triggers IFS re-processing after raw survey edit/delete.
   * Fetches the active IFS session for the current well/run and re-processes
   * using the current raw surveys in DB to update IFS results tables and UI.
   */

  /**
   * Triggers IFS re-processing for a specific RunId (used by the flag-based deferred approach).
   * Called only after save succeeds when a qualifying type change or delete was flagged.
   */
  private reprocessIfsForRun(runId: string): void {
    const wellId = this._internalUserCommonService.selectedWellDataForInternalUser?.Id;
    if (!wellId || !runId) return;

    this._communicationService.ifsGetSessionConfig(wellId, runId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (sessionResult: any) => {
          if (sessionResult.Success && sessionResult.Data?.Id) {
            const sessionId = sessionResult.Data.Id;
            this._ifsLoaderService.startLoading(sessionId);
            this._communicationService.ifsReprocessIfs(sessionId)
              .pipe(take(1))
              .subscribe({
                next: (reprocessResult: any) => {
                  this._ifsLoaderService.stopLoading(sessionId);
                  if (!reprocessResult.Success) {
                    console.warn('IFS reprocess failed:', reprocessResult.Message);
                  }
                  // Reload IFS config (e.g. HasDefinitive/TieMWD) regardless of calc success -
                  // going from 2 Definitive -> 0 Definitive makes the calc fail (insufficient data)
                  // but HasDefinitive still needs to be refreshed so Tie MWD disables again.
                  if (runId === this._internalUserCommonService.selectedRun?.Id) {
                    this._internalUserCommonService.ifsConfigReload.emit();
                  }
                  // Reprocess resets approval (e.g. Undefinitive -> Definitive) - refresh the dashboard
                  // status now instead of waiting on the IfsCompleted broadcast loop-back.
                  this._internalUserCommonService.loadIfsStatuses();
                },
                error: (err: any) => {
                  this._ifsLoaderService.stopLoading(sessionId);
                  console.warn('IFS reprocess error:', err);
                }
              });
          }
        },
        error: () => { /* No IFS session for this well/run — skip */ }
      });
  }

  ngOnDestroy(): void {
    if (this._headersSaveTimer) clearTimeout(this._headersSaveTimer);
    if (this.resizeObserver) {
      this.resizeObserver.disconnect();
      this.resizeObserver = null;
    }
    this.destroy$.next(true);
    this.destroy$.complete();
  }

  public getUserConfirmStatus(
    title: string,
    okText: string,
    cancelText: string,
    content: string
  ): Observable<boolean> {
    let confirmStatus: boolean = false;
    return this._modalService
      .confirm({
        nzTitle: title,
        nzContent: content,
        nzOkText: okText,
        nzCancelText: cancelText,
        nzClassName: 'confirm-popup',
        nzOnOk(): void {
          confirmStatus = true;
        },
        nzOnCancel(): void {
          confirmStatus = false;
        },
      })
      .afterClose.pipe(
        map(() => {
          return confirmStatus;
        })
      );
  }

  trackByValue(index: number, item: any): any {
    return item.value;
  }

  updateSurveyStatus(rawSurvey: RawSurvey, skipStatusChange: boolean = false) {
    const updatedSurvey = {
      ...rawSurvey,
      CorrectedSurvey: {
        ...rawSurvey.CorrectedSurvey,
        // Only update status to New if skipStatusChange is false
        ...(skipStatusChange ? {} : { SurveyStatus: this.SurveyStatusEnum.New }),
      },
    };
    const updatedFilteredSurveyArr = this._internalUserCommonService.filteredRawSurveyArr.map(
      survey => (survey.Id === rawSurvey.Id ? updatedSurvey : survey)
    );
    this._internalUserCommonService.filteredRawSurveyArr = [...updatedFilteredSurveyArr];
    this._internalUserCommonService.wellModifiedStatus(this._internalUserCommonService.selectedWellDataForInternalUser.Id, true);
  }

  onlyAllowIntegers(event: KeyboardEvent): void {
    if (!/^\d$/.test(event.key)) event.preventDefault();
  }

  allowDecimals(event: KeyboardEvent): void {
    const allowedKeys = ['.', '-', 'Backspace', 'Tab', 'Enter'];
    if (!/^\d$/.test(event.key) && !allowedKeys.includes(event.key)) {
      event.preventDefault();
    }
  }

  preventNegative(event: KeyboardEvent): void {
    if (event.key === '-') {
      event.preventDefault();
    }
  }

  onCommentBlur(event: any, data: any): void {
    const previousValue = data['_previousComment'];
    const currentValue = event.target.value?.trim() || '';

    // Clean up the temporary previous value
    delete data['_previousComment'];

    // Only update if value has actually changed
    if (previousValue !== currentValue) {
      // Update the CorrectedSurvey Comment property
      data.CorrectedSurvey.Comment = currentValue;

      // Use centralized handler with isMetadataOnly=true to ONLY update LastEditedBy/Time
      // This skips status changes and QC updates since Comment is just metadata
      this.onSurveyPropertyChanged(data, 'Comment', currentValue, true);

      // Update UI by creating new object references WITHOUT changing status to New
      this.updateSurveyStatus(data, true);
    }
  }

  isDisabledSurveys(): boolean {
    const userEmail = this._commonService.userInfo?.email?.toLowerCase();
    const lockedByEmail =
      this._internalUserCommonService.selectedWellDataForInternalUser?.LockedBy?.toLowerCase();
    const hasSelectedSurveys =
      this.selectedRawSurveysData && this.selectedRawSurveysData?.length === 0;
    const noFilteredSurveys = this._internalUserCommonService.filteredRawSurveyArr?.length === 0;
    return (
      noFilteredSurveys ||
      lockedByEmail !== userEmail ||
      hasSelectedSurveys ||
      (this._internalUserCommonService.selectedWellDataForInternalUser.selectedSurveyCategory === MxSCategory.Short && hasSelectedSurveys)
    );
  }

  isDisabledExportSurveys(): boolean {
    return this._internalUserCommonService.selectedWellDataForInternalUser.selectedSurveyCategory === MxSCategory.Short;
  }

  isCopyOrFullPrecisionEnabled(): boolean {
    return (
      this._internalUserCommonService.filteredRawSurveyArr?.length === 0 ||
      this.selectedRawSurveysData?.length === 0
    );
  }

  // Add similar helper for Save button if needed later

  // Right Menu & Selection refactor code //

  selectedRawSurveysData: Array<RawSurvey> = new Array<RawSurvey>();
  selectedASAResultRuleData: any = null;
  selectedASASimulationRuleData: any = null;
  showMenu = false;
  showSurveyTypeMenu = false;
  showPumpsMenu = false;
  showErrorMenu = false;
  showColumnHeaderMenu = false;
  menuPosition = { x: 0, y: 0 };

  // Row edit mode tracking for performance optimization
  public editingRowId: string | null = null;

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent) {
    const targetElement = event.target as HTMLElement;
    this.isInsideTable = targetElement.closest('nz-table') !== null;
    if (!targetElement.closest('nz-table')) {
      this.hideAllMenu();
      // Don't exit edit mode when clicking outside - edit mode persists as long as row is selected
      // Only clear selection/edit if clicking on another table row or specific deselect actions
    }
    if (this.showMenu || this.showSurveyTypeMenu || this.showPumpsMenu || this.showErrorMenu || this.showColumnHeaderMenu) {
      this.hideAllMenu();
    }
  }

  onRightClick(
    event: MouseEvent,
    rowData: any,
    rowIndex: number,
    selectedVariable: string,
    tableData: any,
    menuName: string,
    status?: MxSSurveyStatus,
    header?: any
  ) {
    const targetElement = event.target as HTMLElement;
    if (targetElement.closest('nz-table')) {
      event.preventDefault();
      event.stopPropagation();
      if (this[selectedVariable] && this[selectedVariable].length <= 1 && rowData) {
        this.contextMenuService.selectRow(event, rowData, rowIndex, tableData);
        this[selectedVariable] = this.contextMenuService.getSelectedData();
      }
      this.contextMenuService.openMenu(event);
      if (menuName == 'showMenu') {
        this[menuName] = true;
        this.showSurveyTypeMenu = false;
        this.showPumpsMenu = false;
        this.showErrorMenu = false;
      } else if (menuName == 'showSurveyTypeMenu') {
        this[menuName] = true;
        this.showMenu = false;
        this.showPumpsMenu = false;
        this.showErrorMenu = false;
      } else if (menuName == 'showPumpsMenu') {
        this[menuName] = true;
        this.showSurveyTypeMenu = false;
        this.showMenu = false;
        this.showErrorMenu = false;
      } else if (menuName === 'showErrorMenu' && status === this.SurveyStatusEnum.Error) {
        if (
          header.FriendlyName === 'Status' &&
          rowData.CorrectedSurvey.SurveyStatus === this.SurveyStatusEnum.Error
        ) {
          this.showErrorMenu = true;
          this.showSurveyTypeMenu = false;
          this.showMenu = false;
          this.showPumpsMenu = false;
        } else {
          this.showMenu = true;
          this.showSurveyTypeMenu = false;
          this.showPumpsMenu = false;
          this.showErrorMenu = false;
        }
      }
      this.menuPosition = this.contextMenuService.menuPosition;
    }
  }

  hideAllMenu() {
    this.contextMenuService.closeMenu();
    this.showMenu = false;
    this.showSurveyTypeMenu = false;
    this.showPumpsMenu = false;
    this.showErrorMenu = false;
    this.showColumnHeaderMenu = false;
  }

  // Row edit mode management methods for performance optimization
  enterRowEditMode(rowId: string): void {
    this.editingRowId = rowId;
    const survey = this._internalUserCommonService.filteredRawSurveyArr.find(s => s.Id === rowId);
    if (survey?.CorrectedSurvey?.SurveyType !== undefined) {
      this.originalSurveyTypeValues.set(rowId, survey.CorrectedSurvey.SurveyType);
    }
  }

  exitRowEditMode(): void {
    this.editingRowId = null;
  }

  isRowInEditMode(rowId: string): boolean {
    return this.selectedRawSurveysData.some(survey => survey.Id === rowId);
  }

  onSelectRow(
    event: MouseEvent,
    rowData: any,
    rowIndex: number,
    selectedVariable: string,
    tableData: any,
    menuName: string
  ) {
    this[menuName] = false;

    // Check if Ctrl key is pressed for toggle selection
    if (event.ctrlKey) {
      // If a Ctrl+Drag just occurred, skip toggle — drag already handled selection
      if (this.wasDragging) {
        this.wasDragging = false;
        if (selectedVariable === 'selectedRawSurveysData') {
          this._internalUserCommonService.selectedSurveysCount = this.selectedRawSurveysData.length;
          this._internalUserCommonService.surveySelectionChanged.emit(this.selectedRawSurveysData.length);
          this.scheduleSelectionSync();
        }
        this.hideAllMenu();
        return;
      }
      // Toggle selection: add if not selected, remove if already selected
      const index = this[selectedVariable].findIndex(item => item.Id === rowData.Id);
      if (index > -1) {
        // Already selected, remove it
        this[selectedVariable].splice(index, 1);
        // Exit edit mode when deselecting
        if (selectedVariable === 'selectedRawSurveysData' && this.editingRowId === rowData.Id) {
          this.editingRowId = null;
        }
      } else {
        // Not selected, add it
        this[selectedVariable].push(rowData);
        // Enter edit mode for newly selected row
        if (selectedVariable === 'selectedRawSurveysData') {
          this.enterRowEditMode(rowData.Id);
        }
      }
      // REMOVED: this.cdr.markForCheck(); 
      // Change detection runs automatically on click events with OnPush strategy

      // Handle selection sync for selectedRawSurveysData
      if (selectedVariable === 'selectedRawSurveysData') {
        this._internalUserCommonService.selectedSurveysCount = this.selectedRawSurveysData.length;
        this._internalUserCommonService.surveySelectionChanged.emit(this.selectedRawSurveysData.length);
        this.scheduleSelectionSync();
      }
    } else {
      // Normal click without Ctrl - use contextMenuService for range selection logic
      // but maintain our own selection array to avoid cross-tab interference
      this.contextMenuService.selectRow(event, rowData, rowIndex, tableData);
      const selectedData = this.contextMenuService.getSelectedData();

      // Only update this component's selection array (don't share with other tabs)
      this[selectedVariable] = [...selectedData];
      this.selectedSimulationASAModalArr = rowData;

      // Auto-enter edit mode for newly selected row, or exit if deselected
      if (selectedVariable === 'selectedRawSurveysData') {
        if (this[selectedVariable].some(item => item.Id === rowData.Id)) {
          this.enterRowEditMode(rowData.Id);
        } else {
          this.editingRowId = null;
        }

        this._internalUserCommonService.selectedSurveysCount = this.selectedRawSurveysData.length;
        this._internalUserCommonService.surveySelectionChanged.emit(this.selectedRawSurveysData.length);
        this.scheduleSelectionSync();
      }
    }

    this.hideAllMenu();
  }

  clearSelection(selectedVariable: string): void {
    this[selectedVariable] = [];

    // Exit edit mode when selection is cleared
    if (selectedVariable === 'selectedRawSurveysData') {
      this.editingRowId = null;

      // Emit survey selection change for selectedRawSurveysData
      this._internalUserCommonService.selectedSurveysCount = 0;
      this._internalUserCommonService.surveySelectionChanged.emit(0);

      // Note: Don't clear run selection here - user may want to keep run selected
    }
  }

  isSelected(rowData: any, selectedVariable: string): boolean {
    if (selectedVariable === 'selectedASAResultRuleData') {
      return this.selectedASAResultRuleData === rowData;
    }
    if (selectedVariable === 'selectedASASimulationRuleData') {
      return this.selectedASASimulationRuleData === rowData;
    }
    return this[selectedVariable].includes(rowData);
  }

  selectAllSurveys(): void {
    // Select all surveys from the filtered list
    this.selectedRawSurveysData = [...this._internalUserCommonService.filteredRawSurveyArr];
    this._internalUserCommonService.surveySelectionChanged.emit(this._internalUserCommonService.selectedSurveysCount = this.selectedRawSurveysData.length);
  }

  onRowMouseDown(e: MouseEvent, row: any, idx: number, sv: string, td: any): void {
    // Ignore right-click (button 2) to allow context menu
    if (e.button === 2) return;

    const el = e.target as HTMLElement;

    // Don't start drag selection when clicking on interactive elements
    if (['INPUT', 'SELECT', 'TEXTAREA', 'BUTTON', 'A'].includes(el.tagName) ||
      el.closest('.ant-select, .ant-input, .ant-btn, .custom-select, .underline, .editable-text')) {
      return;
    }

    // Check if an input/select currently has focus - if so, let it blur naturally first
    const activeElement = document.activeElement as HTMLElement;
    if (activeElement && ['INPUT', 'SELECT', 'TEXTAREA'].includes(activeElement.tagName)) {
      // Don't prevent default - allow blur event to fire
      // Delay drag selection start to ensure blur completes first
      const isCtrl = e.ctrlKey;
      setTimeout(() => {
        this.wasDragging = false;
        this.dragStartIdx = idx;
        if (isCtrl) {
          // Ctrl+Drag: preserve current selection; don't modify this[sv] yet
          this.dragPreservedSelection = [...(this[sv] || [])];
        } else {
          this.dragPreservedSelection = [];
          this[sv] = [];
          if (!this[sv].includes(row)) this[sv].push(row);
        }
        this.cdr.markForCheck();
      }, 0);
      return;
    }

    // Only prevent default for drag selection when no input has focus
    e.preventDefault();
    this.wasDragging = false;
    this.dragStartIdx = idx;

    if (e.ctrlKey) {
      // Ctrl+Drag: preserve current selection; don't modify this[sv] yet
      // Actual selection update happens in onRowMouseEnter when drag occurs
      // If no drag occurs, onSelectRow handles the Ctrl+Click toggle
      this.dragPreservedSelection = [...(this[sv] || [])];
    } else {
      // Normal drag: clear previous selection
      this.dragPreservedSelection = [];
      this[sv] = [];
      if (!this[sv].includes(row)) this[sv].push(row);
    }
    this.cdr.markForCheck(); // Use markForCheck for non-blocking change detection
  }

  onRowMouseEnter(e: MouseEvent, row: any, idx: number, sv: string, td: any): void {
    // Don't process drag selection if dimensions are updating
    if (this.isUpdatingDimensions) return;

    // Don't continue drag if not started
    if (this.dragStartIdx === -1) return;

    const el = e.target as HTMLElement;

    // Don't extend selection over interactive elements
    if (el.closest('.ant-select, .ant-input, .ant-btn, .custom-select, .underline, .editable-text')) {
      return;
    }

    this.wasDragging = true;
    // Build new drag range
    const newRange: any[] = [];
    for (let i = Math.min(this.dragStartIdx, idx); i <= Math.max(this.dragStartIdx, idx); i++) {
      if (td[i]) newRange.push(td[i]);
    }
    // Merge preserved selection (from Ctrl+Drag) with new drag range
    const merged = [...this.dragPreservedSelection];
    for (const item of newRange) {
      if (!merged.includes(item)) merged.push(item);
    }
    this[sv] = merged;
    if (sv === 'selectedRawSurveysData') {
      this._internalUserCommonService.selectedSurveysCount = this.selectedRawSurveysData.length;
      this._internalUserCommonService.surveySelectionChanged.emit(this.selectedRawSurveysData.length);
    }
    this.cdr.markForCheck(); // Use markForCheck for non-blocking change detection (critical for smooth scrolling)
  }

  @HostListener('document:mouseup')
  onDocumentMouseUp(): void {
    this.dragStartIdx = -1;
    this.dragPreservedSelection = [];
  }

  // Right Menu & Selection refactor code //

  //  Simulation ASA
  addSimlationHeaderResize({ width }: NzResizeEvent, FriendlyName: string): void {
    this.simulateASARuleHeadersArr = this.simulateASARuleHeadersArr.map(header => {
      if (header.FriendlyName === FriendlyName) {
        return { ...header, ColumnWidth: `${width}` };
      } else {
        return header;
      }
    });
  }

  showASASimulationViewModal(data: any) {
    this.selectedSimulationASAModalArr = {};

    // Extract CorrectedSurvey IDs from selected raw surveys
    const correctedSurveyIds = data.map((survey: any) => survey.CorrectedSurvey?.Id).filter((id: any) => id);

    let payload: any = {
      CompressedWell: '',
      selectedSolutionId: '',
      CorrectedSurveyIds: correctedSurveyIds,
      SimulateFromSurvey: true
    };

    payload.CompressedWell = this._internalUserCommonService.getCompressSelectedWellData();
    payload.selectedSolutionId = this._internalUserCommonService.selectedSolution?.Id;

    loadingServiceShow(1, 'addwellbtn', true, 'Simulating ASA rules');
    this._communicationService.simulateRules(payload)
      .pipe(takeUntil(this.destroy$))
      .subscribe(
      (response) => {
        loadingServiceHide('addwellbtn');
        this.asaSimulationArr = response.Data;
        this.isASASimulationModalVisible = true;
        this.cdr.detectChanges();
      },
      (err) => {
        loadingServiceHide('addwellbtn');
        this._internalUserCommonService.errorHandeling(err);
      }
    );
  }

  public closeSimulationASAModal() {
    this.isASASimulationModalVisible = false;
  }

  public onSimulationASAModalClosed() {
    // Called after modal close animation completes
    this.isASASimulationModalFullscreen = false;
    this.selectedSimulationASAModalArr = null;
  }

  public toggleASASimulationModalFullscreen() {
    this.isASASimulationModalFullscreen = !this.isASASimulationModalFullscreen;
    this.cdr.detectChanges();
    setTimeout(() => {
      const modalBody2 = document.querySelector('.ant-modal-body');
      if (modalBody2) {
      }
      const tableWrapper2 = document.querySelector('.rules-table.original-table');
      if (tableWrapper2) {
      }
      const nzTable2 = document.querySelector('nz-table');
      if (nzTable2) {
      }
    }, 100);
  }

  getVariableValue(
    rawSurvey: any,
    variable: string,
    enumType: any,
    isDateFormat: boolean,
    formatType: number
  ): any {
    const keys = variable.split('.');
    let value = rawSurvey;

    for (const key of keys) {
      if (value === null || value === undefined) return null;

      if (key === 'RunNumber' || key.includes('RunNumber')) {
        const run = this._internalUserCommonService.selectedWellDataForInternalUser?.Runs.find(
          x => x.Id === rawSurvey.RunId
        );
        value = run?.RunNumber || null;
        return value;
      }
      value = value?.[key];
      if (value === undefined) return null;
    }
    if (enumType) {
      const enumObj = this[enumType];
      if (enumObj) {
        if (enumObj[value] !== undefined && enumObj[value] !== null) {
          return (value = enumObj[value]);
        }
        const numericKey = Number(value);
        if (!isNaN(numericKey) && enumObj[numericKey] !== undefined && enumObj[numericKey] !== null) {
          return (value = enumObj[numericKey]);
        }
        return null;
      }
      return null;
    }
    if (isDateFormat) {
      value = this._internalUserCommonService.formatDateToDDMMMYY(value);
    }
    if (formatType !== null && value !== null) {
      return this.formatFixed(value, formatType);
    }

    return value;
  }

  isShowErrorDisabled(): boolean {
    return this.selectedRawSurveysData?.length > 1;
  }

  getNestedValue(obj: any, path: string): any {
    return path.split('.').reduce((acc, key) => acc?.[key], obj);
  }

  getDecimalFormat(header: any): string {
    const currentWellUnitSystem = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem;
    return this._unitsHandlingService.getDecimalFormat(currentWellUnitSystem, header.FormatType, header.FriendlyName);
  }

  formatValueNoCommas(value: any, header: any): string {
    if (value == null || value == undefined) return '';
    const numericValue = parseFloat(value);
    if (isNaN(numericValue)) return '';

    const currentWellUnitSystem = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem;
    return this._unitsHandlingService.formatNumberNoCommas(numericValue, currentWellUnitSystem, header.FormatType, header.FriendlyName);
  }



  shouldShowDecimalDegrees(header: any): boolean {
    const friendlyName = header.FriendlyName?.toLowerCase();
    return !this._internalUserCommonService.showDecimalDegrees &&
      (friendlyName === 'latitude' || friendlyName === 'longitude');
  }

  convertToDecimalDegrees(dataOrValue: any, headerOrIsLatitude: any): string {
    // Handle both old signature (value, boolean) and new signature (data, header)
    let numValue: number;
    let isLatitude: boolean;

    if (typeof headerOrIsLatitude === 'boolean') {
      // Old signature: (value, isLatitude)
      if (dataOrValue === null || dataOrValue === undefined || dataOrValue === '') return '';
      numValue = typeof dataOrValue === 'number' ? dataOrValue : parseFloat(dataOrValue);
      isLatitude = headerOrIsLatitude;
    } else {
      // New signature: (data, header) - extract raw numeric value
      const header = headerOrIsLatitude;
      const rawValue = this.getNestedValue(dataOrValue, header.Variable);
      if (rawValue === null || rawValue === undefined || rawValue === '') return '';
      numValue = typeof rawValue === 'number' ? rawValue : parseFloat(rawValue);
      isLatitude = header.FriendlyName?.toLowerCase() === 'latitude';
    }

    // Use FormatHelper methods for consistent formatting
    if (isLatitude) {
      return FormatHelper.ParseGeoLatitudeToString(numValue, false);
    } else {
      return FormatHelper.ParseGeoLongitudeToString(numValue, false);
    }
  }

  getUnitLabel(header: any): string {
    if (!header.RequiresUnitConversion) {
      return header.UnitName;
    }

    // Define unit mappings for different measurement types
    const unitMappings: { [key: string]: { metric: string; english: string } } = {
      'Temperature': {
        metric: '°C',
        english: '°F'
      }
      // Add more unit mappings as needed for future columns
    };

    const isMetric = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem === 1;

    // Check if we have a specific mapping for this column
    const mapping = unitMappings[header.FriendlyName];
    if (mapping) {
      return isMetric ? mapping.metric : mapping.english;
    }

    // Fall back to the generic unit label pipe for distance/length measurements
    const unitSystem = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem;
    return isMetric ? 'm' : 'ft'; // Default fallback for length measurements
  }

  formatRigTimeOffset(value: any): string {
    if (value == null || value === '') return '';

    if (typeof value === 'string') {
      if (value.startsWith('_')) {
        value = -parseFloat(value.substring(1));
      } else if (!isNaN(parseFloat(value))) {
        value = parseFloat(value);
      } else if (value.includes(':')) {
        return value;
      } else {
        return value.toString();
      }
    }

    if (typeof value === 'number' && Math.abs(value) > 10000000) {
      const seconds = (-value) / 10000000;
      return this.formatSeconds(seconds);
    }

    if (typeof value === 'number') {
      return this.formatSeconds(-value);
    }

    return value.toString();
  }

  private formatSeconds(seconds: number): string {
    const sign = seconds < 0 ? '-' : '+';
    seconds = Math.abs(seconds);

    const days = Math.floor(seconds / 86400);
    const hours = Math.floor((seconds % 86400) / 3600);
    const minutes = Math.floor((seconds % 3600) / 60);
    const secs = Math.floor(seconds % 60);

    const pad = (n: number) => n.toString().padStart(2, '0');

    if (days > 0) {
      return `${sign}${days}.${pad(hours)}:${pad(minutes)}:${pad(secs)}`;
    }
    return `${sign}${pad(hours)}:${pad(minutes)}:${pad(secs)}`;
  }

  public isInsideTable: boolean = false;
  private isActiveTab: boolean = false; // Track if this component's tab is active
  private needsRefresh: boolean = false; // Defer data reload when tab is hidden
  private isExporting: boolean = false;
  private useCurrentViewColumnsForExport: boolean = false;
  private isUpdatingDimensions: boolean = false; // Prevent rapid multiple updates
  private resizeObserver: ResizeObserver | null = null;

  // Scroll dimension management
  public tableScroll = { x: '1200px', y: '200px' };

  @HostListener('window:resize', ['$event'])
  onWindowResize(event: Event): void {
    // Dispatch custom event for parent component to handle
    window.dispatchEvent(new CustomEvent('updateTableScrollDimensions'));
    // Trigger change detection to update the view - increased timeout to reduce flickering
    setTimeout(() => {
      this.cdr.detectChanges();
    }, 400); // Increased to 400ms to match other update timings
  }

  @HostListener('document:keydown', ['$event'])
  onKeyDown(event: KeyboardEvent): void {
    if (this.isASASimulationModalVisible && event.ctrlKey && (event.key === 'a' || event.key === 'A')) {
      event.preventDefault();
      this.selectAllASASimulation();
      return;
    }

    if (this.isASASimulationModalVisible && event.ctrlKey && (event.key === 'c' || event.key === 'C')) {
      const target = event.target as HTMLElement;
      if (target && (
        target.tagName === 'INPUT' ||
        target.tagName === 'TEXTAREA' ||
        target.isContentEditable
      )) {
        return;
      }

      event.preventDefault();
      this.showCopyHeaderConfirmation();
      return;
    }

    // Handle Ctrl+A for Select All in main table
    if (this.isActiveTab && event.ctrlKey && (event.key === 'a' || event.key === 'A')) {
      event.preventDefault();
      this.selectedRawSurveysData = [...this._internalUserCommonService.filteredRawSurveyArr];
      this.cdr.detectChanges();
    }
    // Handle Ctrl+E for Export
    if (event.ctrlKey && (event.key === 'e' || event.key === 'E')) {
      if (!this.isActiveTab) {
        return;
      }
      event.preventDefault();
      event.stopPropagation();
      if (this.isExporting) {
        return;
      }
      if (this.isDisabledExportSurveys && this.isDisabledExportSurveys()) {
        return;
      }
      const fileName = `${this._internalUserCommonService.selectedWellDataForInternalUser.Name} run ${this.selectedRunNumber}`;
      this.exportTableToExcel('surveyTable', fileName);
      return;
    }
    // Handle Ctrl+C for Copy
    if (event.ctrlKey && (event.key === 'c' || event.key === 'C')) {
      // Only copy if this tab is active
      if (!this.isActiveTab) {
        return;
      }

      // Don't interfere with copy in input fields, textareas, or contenteditable elements
      const target = event.target as HTMLElement;
      if (target && (
        target.tagName === 'INPUT' ||
        target.tagName === 'TEXTAREA' ||
        target.isContentEditable
      )) {
        return; // Let browser handle normal copy in input fields
      }

      // Don't copy if there are no selected surveys or if copying is disabled
      if (this.isCopyOrFullPrecisionEnabled()) {
        return;
      }

      // Prevent default browser copy behavior
      event.preventDefault();

      // Copy surveys with full precision
      this.copySurveys(true);
    }
  }

  selectAllASASimulation(): void {
    if (this.asaSimulationArr && this.asaSimulationArr.length > 0) {
      this.selectedSimulationASAData = [...this.asaSimulationArr];
      this.cdr.detectChanges();
    }
  }

  showCopyHeaderConfirmation(): void {
    if (!this.selectedSimulationASAData || this.selectedSimulationASAData.length === 0) {
      this._notification.warning('', 'No data selected to copy', {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 2000,
      });
      return;
    }

    this._modalService.confirm({
      nzTitle: 'Copy Data',
      nzContent: 'Do you want to copy the headers as well as the data?',
      nzOkText: 'Yes',
      nzCancelText: 'No',
      nzOnOk: () => {
        this.copyASASimulationData(true);
      },
      nzOnCancel: () => {
        this.copyASASimulationData(false);
      }
    });
  }

  async copyASASimulationData(includeHeaders: boolean): Promise<void> {
    const visibleHeaders = this.simulateASARuleHeadersArr.filter(header => header.Visible);
    const currentUnitSystem = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem;
    const isMetric = currentUnitSystem === 1;

    let clipboardText = '';

    // Add headers if requested
    if (includeHeaders) {
      const headerRow = visibleHeaders
        .map(header => {
          let unitName = header.UnitName || '';

          // Update unit labels for RequiresUnitConversion columns
          if (header.RequiresUnitConversion) {
            unitName = this.getUnitLabel(header);
          }

          const nameWithUnit = unitName
            ? `${header.FriendlyName} (${unitName})`
            : header.FriendlyName;
          return nameWithUnit;
        })
        .join('\t');

      clipboardText = headerRow + '\n';
    }

    // Process each selected row
    const rowPromises = this.selectedSimulationASAData.map(async (rowData) => {
      const cellPromises = visibleHeaders.map(async (header) => {
        const variable = header.Variable;
        const formatType = header.FormatType;
        const isDateFormat = header.IsDateFormat;
        const requiresUnitConversion = header.RequiresUnitConversion;

        let value = rowData[variable];

        if (value === null || value === undefined) {
          return '';
        }

        // Handle date formatting
        if (isDateFormat) {
          return this._internalUserCommonService.formatDateToDDMMMYY(value) || '';
        }

        // Apply unit conversion if required
        if (requiresUnitConversion && typeof value === 'number' && isMetric) {
          try {
            const convertedValue = await this._unitsHandlingService
              .getVariableInfo(value, variable, 'English', 'Metric')
              .toPromise();

            if (convertedValue !== null && convertedValue !== undefined) {
              value = convertedValue;
            }
          } catch (error) {
          }
        }

        // Apply precision formatting
        if (formatType !== undefined && formatType !== null && typeof value === 'number') {
          if (requiresUnitConversion) {
            return this._unitsHandlingService.formatNumberNoCommas(
              value,
              currentUnitSystem,
              formatType,
              header.FriendlyName
            );
          }
          return this.formatFixed(value, formatType);
        }

        return value;
      });

      const cellValues = await Promise.all(cellPromises);
      return cellValues.join('\t');
    });

    const dataRows = await Promise.all(rowPromises);
    clipboardText += dataRows.join('\n');

    // Copy to clipboard
    try {
      await navigator.clipboard.writeText(clipboardText);
      this._notification.success('', 'ASA Simulation data copied to clipboard', {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 2000,
      });
    } catch (err) {
      this._notification.error('', 'Failed to copy to clipboard', {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 2000,
      });
    }
  }

  // Map display names to actual property names in CorrectedSurvey
  private readonly propertyNameMapping: { [key: string]: string } = {
    'Sag Inc': 'SagInclination',
    'Depth': 'Depth',
    // Add other mappings here as needed
    // 'Display Name': 'ActualPropertyName'
  };
  storePreviousValue(event: any, data: any, field: string): void {
    // Store the current value when focus enters the field
    data['_previous' + field] = event.target.value;
    const currentValue = data['_previous' + field];
  }

  onfocusBlur(event: any, data: any, field: string, formatType: number): void {

    const previousValue = data['_previous' + field];
    const currentValue = event.target.value;

    // Map display name to actual property name
    const actualPropertyName = this.propertyNameMapping[field] || field;

    // Get the current CorrectedSurvey value to compare against
    const correctedSurveyValue = data.CorrectedSurvey?.[actualPropertyName];

    const currNumValue = parseFloat(currentValue);

    // Format/round current value to the specified decimal places
    let currRounded = currentValue;

    if (!isNaN(currNumValue) && formatType !== null && formatType !== undefined) {
      currRounded = this.formatFixed(currNumValue, formatType);
      // Update the display with rounded value
      event.target.value = currRounded;
    }

    let shouldUpdate = false;

    if (previousValue !== undefined && previousValue !== null) {
      // If we have previousValue, use the original comparison logic
      const prevNumValue = parseFloat(previousValue);
      let prevRounded = previousValue;

      if (!isNaN(prevNumValue) && formatType !== null && formatType !== undefined) {
        prevRounded = this.formatFixed(prevNumValue, formatType);
      }

      shouldUpdate = prevRounded !== currRounded;
    } else {
      // If previousValue is missing, compare with current CorrectedSurvey value
      // This ensures we don't skip updates when focus wasn't properly captured
      const correctedRounded = correctedSurveyValue !== null && correctedSurveyValue !== undefined
        ? (formatType !== null && formatType !== undefined ? this.formatFixed(correctedSurveyValue, formatType) : String(correctedSurveyValue))
        : '';
      shouldUpdate = correctedRounded !== currRounded;
    }

    // Trigger update if value changed
    if (shouldUpdate) {
      // Update the event target value with the rounded value before calling updateValue
      event.target.value = currRounded;
      this.updateValue(event, data, field);

      const nonReprocessingFields = ['SagInclination', 'Depth'];
      const skipStatusChange = nonReprocessingFields.includes(actualPropertyName);

      // Only update status if the field requires reprocessing
      this.updateSurveyStatus(data, skipStatusChange);
    }

    delete data['_previous' + field];
  }

  /**
   * Focus blur handler with unit conversion for fields like Depth
   * Converts displayed value (in user's unit system) back to internal storage format (feet)
   */
  async onfocusBlurWithUnitConversion(event: any, data: any, field: string, formatType: number): Promise<void> {
    const previousValue = data['_previous' + field];
    const currentDisplayValue = event.target.value;

    // Map display name to actual property name
    const actualPropertyName = this.propertyNameMapping[field] || field;

    // Get the current internal value (in feet) from CorrectedSurvey
    const currentInternalValue = data.CorrectedSurvey?.[actualPropertyName];

    const currNumValue = parseFloat(currentDisplayValue);

    // Prevent negative values for Depth
    if (actualPropertyName === 'Depth' && currNumValue < 0) {
      event.target.value = previousValue || '0';
      delete data['_previous' + field];
      return;
    }

    // Format/round current display value
    let currRounded = currentDisplayValue;
    if (!isNaN(currNumValue) && formatType !== null && formatType !== undefined) {
      currRounded = this.formatFixed(currNumValue, formatType);
      event.target.value = currRounded;
    }

    // Check if value changed
    let shouldUpdate = false;

    if (previousValue !== undefined && previousValue !== null) {
      const prevNumValue = parseFloat(previousValue);
      let prevRounded = previousValue;

      if (!isNaN(prevNumValue) && formatType !== null && formatType !== undefined) {
        prevRounded = this.formatFixed(prevNumValue, formatType);
      }

      shouldUpdate = prevRounded !== currRounded;
    } else {
      // Compare with current internal value converted to display units
      const currentUnitSystem = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem;
      const fromUnit = currentUnitSystem === 1 ? 'Metric' : 'English';

      try {
        const displayValue = await this._unitsHandlingService.getVariableInfo(
          currentInternalValue,
          actualPropertyName,
          'English', // Internal storage is always in feet (English)
          fromUnit
        ).toPromise();

        const correctedRounded = displayValue !== null && displayValue !== undefined
          ? (formatType !== null && formatType !== undefined ? this.formatFixed(displayValue, formatType) : String(displayValue))
          : '';
        shouldUpdate = correctedRounded !== currRounded;
      } catch (error) {
        console.error('Unit conversion error:', error);
        shouldUpdate = false;
      }
    }

    if (shouldUpdate && !isNaN(currNumValue)) {
      // Convert from display units back to internal units (feet)
      const currentUnitSystem = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem;
      const fromUnit = currentUnitSystem === 1 ? 'Metric' : 'English';

      try {
        const internalValue = await this._unitsHandlingService.getVariableInfo(
          currNumValue,
          actualPropertyName,
          fromUnit,
          'English' // Convert to feet for internal storage
        ).toPromise();

        if (internalValue !== null && internalValue !== undefined) {
          // Create a synthetic event with the converted value
          const syntheticEvent = {
            target: { value: internalValue.toString() }
          };

          this.updateValue(syntheticEvent, data, field);

          const nonReprocessingFields = ['SagInclination', 'Depth'];
          const skipStatusChange = nonReprocessingFields.includes(actualPropertyName);

          this.updateSurveyStatus(data, skipStatusChange);
        }
      } catch (error) {
        console.error('Unit conversion error during save:', error);
        this._notification.error('', 'Failed to convert depth value', {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
      }
    }

    delete data['_previous' + field];
  }
  updateValue(event: any, data: any, propertyName: string): void {

    this._internalUserCommonService.wellModifiedStatus(this._internalUserCommonService.selectedWellDataForInternalUser.Id, true)
    // Get the input value from the event target
    const inputValue = event.target?.value;

    // If the input is empty (null, undefined, or empty string), keep the original value
    if (inputValue === null || inputValue === undefined || inputValue === '') {
      // Keep the original value - no change needed
      return;
    }

    // Map display name to actual property name
    const actualPropertyName = this.propertyNameMapping[propertyName] || propertyName;

    // Convert to number since it's a number input
    const numericValue = parseFloat(inputValue);

    // Update with the new value if it's a valid number
    if (!isNaN(numericValue)) {
      // Use centralized handler to match WPF behavior (resets status, updates QC, syncs to AllRawSurveys)
      this.onSurveyPropertyChanged(data, actualPropertyName, numericValue);
    }
  }

  /**
   * Parses timezone offset from rig timezone string
   * @param rigTimeZone - Rig timezone string (e.g., "(UTC-11:00) Coordinated Universal Time-11")
   * @returns Offset in minutes (positive for east, negative for west)
   */
  parseTimezoneOffset(rigTimeZone: string): number {
    if (!rigTimeZone) {
      return 0;
    }

    // Extract offset using TimeHelper service
    const offsetString = this.timeHelper.getRigTimeZoneOffset(rigTimeZone);

    if (!offsetString || offsetString === 'UTC') {
      return 0;
    }

    // Parse "+05:30" or "-11:00" format
    const match = offsetString.match(/([+-])(\d{1,2}):(\d{2})/);
    if (!match) {
      return 0;
    }

    const sign = match[1] === '+' ? 1 : -1;
    const hours = parseInt(match[2], 10);
    const minutes = parseInt(match[3], 10);

    return sign * (hours * 60 + minutes);
  }

  /**
   * Converts a ShortSurvey to a CorrectedSurvey for display purposes
   * Based on the WPF constructor CorrectedSurvey(ShortSurvey shortSurvey)
   */
  convertShortSurveyToCorrectedSurvey(shortSurvey: ShortSurvey, well: Well): CorrectedSurvey {
    const correctedSurvey = new CorrectedSurvey();
    correctedSurvey.Id = shortSurvey.Id;

    correctedSurvey.DateTime = shortSurvey.DateTime;
    correctedSurvey.Depth = shortSurvey.Depth;
    correctedSurvey.SolInc = shortSurvey.Inclination;
    correctedSurvey.SolAzm = shortSurvey.Azimuth;
    correctedSurvey.SolBt = shortSurvey.BTotal;
    correctedSurvey.SolGt = shortSurvey.GTotal;
    correctedSurvey.SurveyType = shortSurvey.SurveyType;
    correctedSurvey.Enabled = shortSurvey.Enabled;
    correctedSurvey.NorthSouth = shortSurvey.NorthSouth;
    correctedSurvey.EastWest = shortSurvey.EastWest;
    correctedSurvey.Northing = shortSurvey.Northing;
    correctedSurvey.Easting = shortSurvey.Easting;
    correctedSurvey.TVD = shortSurvey.TVD;
    correctedSurvey.TVDss = shortSurvey.TVDss;
    correctedSurvey.Latitude = shortSurvey.Latitude;
    correctedSurvey.Longitude = shortSurvey.Longitude;
    correctedSurvey.CourseLength = shortSurvey.CourseLength;
    correctedSurvey.LastEditedBy = shortSurvey.LastEditedBy || this._commonService.userInfo?.email || '';
    correctedSurvey.CreatedBy = shortSurvey.CreatedBy;
    // Note: Do NOT set TypeEditedBy for Short Surveys - only Raw Surveys should have this field

    // Set nominal values - matching backend defaults
    correctedSurvey.NomGt = 1.0;
    correctedSurvey.PumpStatus = MxSSurveyPumpStatus.NA;
    // Set ASA-related default values
    correctedSurvey.ASAStatusEnum = MxSASAStatusEnum.NA;
    correctedSurvey.ASAMode = MxSASAModeEnum.OFF;
    correctedSurvey.ASAResult = MxSRuleResultEnum.NotExecuted;

    // Set Azimuth Type - default to ShortCollar for short surveys
    correctedSurvey.AzimuthType = MxSAzimuthTypeEnum.ShortCollar;

    // Initialize correction values to 0.0
    correctedSurvey.IcadGx = 0.0;
    correctedSurvey.IcadGy = 0.0;
    correctedSurvey.IcadGz = 0.0;
    correctedSurvey.IcaSFGx = 0.0;
    correctedSurvey.IcaSFGy = 0.0;
    correctedSurvey.CazdBx = 0.0;
    correctedSurvey.CazdBy = 0.0;
    correctedSurvey.CazdBz = 0.0;
    correctedSurvey.SoldBx = 0.0;
    correctedSurvey.SoldBy = 0.0;
    correctedSurvey.SoldBz = 0.0;
    correctedSurvey.CazSFBx = 0.0;
    correctedSurvey.CazSFBy = 0.0;

    // Add uncertainty values if they exist
    if (shortSurvey.SigmaN !== null || shortSurvey.SigmaE !== null || shortSurvey.SigmaV !== null || shortSurvey.ToolCode) {
      const uncertainty = new Uncertainty();
      uncertainty.Id = uuidv4();
      uncertainty.SigmaN = shortSurvey.SigmaN;
      uncertainty.SigmaE = shortSurvey.SigmaE;
      uncertainty.SigmaV = shortSurvey.SigmaV;
      uncertainty.SigmaL = shortSurvey.SigmaL;
      uncertainty.SigmaH = shortSurvey.SigmaH;
      uncertainty.SigmaA = shortSurvey.SigmaA;
      uncertainty.BiasN = shortSurvey.BiasN;
      uncertainty.BiasE = shortSurvey.BiasE;
      uncertainty.BiasV = shortSurvey.BiasV;
      uncertainty.BiasH = shortSurvey.BiasH;
      uncertainty.BiasL = shortSurvey.BiasL;
      uncertainty.BiasA = shortSurvey.BiasA;
      uncertainty.CorrHL = shortSurvey.CorrHL;
      uncertainty.CorrHA = shortSurvey.CorrHA;
      uncertainty.CorrLA = shortSurvey.CorrLA;
      uncertainty.HMajSA = shortSurvey.HMajSA;
      uncertainty.HMinSA = shortSurvey.HMinSA;
      uncertainty.RotAng = shortSurvey.RotAng;
      uncertainty.SemiAx1 = shortSurvey.SemiAx1;
      uncertainty.SemiAx2 = shortSurvey.SemiAx2;
      uncertainty.SemiAx3 = shortSurvey.SemiAx3;
      uncertainty.CovNN = shortSurvey.CovNN;
      uncertainty.CovNE = shortSurvey.CovNE;
      uncertainty.CovNV = shortSurvey.CovNV;
      uncertainty.CovEE = shortSurvey.CovEE;
      uncertainty.CovEV = shortSurvey.CovEV;
      uncertainty.CovVV = shortSurvey.CovVV;
      uncertainty.ToolCode = shortSurvey.ToolCode;
      uncertainty.CorrectedSurveyId = correctedSurvey.Id;

      correctedSurvey.UncertaintyValues = [uncertainty];
    } else {
      correctedSurvey.UncertaintyValues = [];
    }

    // Create a dummy RawSurvey reference with the Run
    correctedSurvey.RawSurvey = {
      Run: shortSurvey.Run,
      Depth: shortSurvey.Depth,
      DateTime: shortSurvey.DateTime
    } as any;
    //ll
    // Initialize QCLimits if the well has static QC enabled
    if (shortSurvey.Run?.Well?.IsEnableStaticQc) {
      const qcLimits = new SurveyQCLimits();
      qcLimits.WellId = shortSurvey.Run.Well.Id;
      qcLimits.GtLimit = shortSurvey.Run.Well.GtQcLimit;
      qcLimits.BtLimit = shortSurvey.Run.Well.BtQcLimit;
      qcLimits.BtDipLimit = shortSurvey.Run.Well.BtDipQcLimit;
      qcLimits.DipLimit = shortSurvey.Run.Well.DipQcLimit;
      qcLimits.AzimLowLimit = shortSurvey.Run.Well.LowAzimuthQcLimit;
      qcLimits.AzimHighLimit = shortSurvey.Run.Well.HighAzimuthQcLimit;
      correctedSurvey.QCLimits = qcLimits;
    }

    // Calculate MM (Magnetic Model) values from related waypoint
    const relatedWaypoint = this.getRelatedWaypoint(well?.Waypoints || [], shortSurvey.Depth);
    if (relatedWaypoint) {
      correctedSurvey.MMDipe = relatedWaypoint.BGGMDip;
      correctedSurvey.MMBe = relatedWaypoint.BGGMBTotal;
      correctedSurvey.MMTotalDec = relatedWaypoint.BGGMDeclination;
    }

    // Set PumpStatus - default to NA (matching backend default)
    correctedSurvey.PumpStatus = MxSSurveyPumpStatus.NA;

    // Set ReceiveTime
    correctedSurvey.ReceiveTime = getUTCNow();

    // Set SurveyCategory based on RawSurvey (Short for all short surveys)
    correctedSurvey.SurveyCategory = MxSSurveyCategoryEnum.Short;

    // Set ToolfaceOffset from Run
    correctedSurvey.ToolfaceOffset = shortSurvey.Run?.ToolfaceOffset ?? null;

    // Apply all the processing methods from survey-processing.service.ts to ensure consistency
    // These methods calculate and populate various computed properties
    this.surveyProcessingService.setUncertaintyProperties(correctedSurvey);
    this.surveyProcessingService.getSurveyTotalTime(correctedSurvey);
    this.surveyProcessingService.getSurveyReturnTime(correctedSurvey, 'SetDefinitiveTime', 'ReceiveTime', 'SurveyReturnTime');
    this.surveyProcessingService.getSurveyReturnTime(correctedSurvey, 'ProcessedTime', 'ReceiveTime', 'SurveyProcessTime');
    correctedSurvey.GtRawQC = this.surveyProcessingService.calculateGtRawQc(correctedSurvey);

    // Calculate QC deltas and assign QC levels using survey processing service methods
    if (shortSurvey.Run?.Well) {
      this.surveyProcessingService.calculateQCDeltas(correctedSurvey);
      this.surveyProcessingService.assignQCLevels(
        correctedSurvey,
        shortSurvey.Run.Well.LowAzimuthQcLimit,
        shortSurvey.Run.Well.HighAzimuthQcLimit,
        shortSurvey.Run.Well.GtQcLimit
      );
    }

    // Set survey status to New (as per WPF code)
    correctedSurvey.SurveyStatus = MxSSurveyStatus.New;

    return correctedSurvey;
  }

  /**
   * Get the waypoint that contains the given depth
   * Matches the backend GetRelateWaypoint logic
   */
  private getRelatedWaypoint(waypoints: any[], depth: number): any | null {
    if (!waypoints || waypoints.length === 0) {
      return null;
    }
    return waypoints.find(wp => wp.StartDepth <= depth && wp.EndDepth > depth) || null;
  }

  /**
   * Wraps a short survey into a RawSurvey-like structure with CorrectedSurvey
   * This allows short surveys to be displayed in the same table as regular surveys
   */
  wrapShortSurveyAsRawSurvey(shortSurvey: ShortSurvey): any {
    const well = this._internalUserCommonService.selectedWellDataForInternalUser;
    const correctedSurvey = this.convertShortSurveyToCorrectedSurvey(shortSurvey, well);

    // Set QCLimits for the wrapped short survey

    if (correctedSurvey) {
      correctedSurvey.QCLimits = this.surveyProcessingService.getSurveyQCLimits(well);
    }

    return {
      Id: shortSurvey.Id,
      Depth: shortSurvey.Depth,
      DateTime: shortSurvey.DateTime,
      Run: shortSurvey.Run,
      LastEditedBy: shortSurvey.LastEditedBy || this._commonService.userInfo?.email || '',
      CorrectedSurvey: correctedSurvey,
      // Mark this as a wrapped short survey for identification
      _isWrappedShortSurvey: true,
      _originalShortSurvey: shortSurvey
    };
  }

  /**
   * Gets the original short survey from a wrapped survey object
   */
  getOriginalShortSurvey(wrappedSurvey: any): ShortSurvey | null {
    return wrappedSurvey?._isWrappedShortSurvey ? wrappedSurvey._originalShortSurvey : null;
  }

  /**
   * Checks if a survey object is a wrapped short survey
   */
  isWrappedShortSurvey(survey: any): boolean {
    return Boolean(survey?._isWrappedShortSurvey);
  }

  /**
   * Resets the virtual scroll viewport to show table data after tab switching
   */
  private resetVirtualScrollViewport(): void {
    // Use setTimeout to ensure the DOM has updated
    setTimeout(() => {
      if (this.nzTableComponent?.cdkVirtualScrollViewport) {
        const viewport = this.nzTableComponent.cdkVirtualScrollViewport;

        // Reset scroll position to top
        viewport.scrollToIndex(0);

        // Force viewport to recalculate its size
        viewport.checkViewportSize();

        // Trigger change detection to refresh the view
        this.cdr.detectChanges();
      }
    }, 0);
  }

  /**
   * Initializes a ResizeObserver on the parent container to automatically
   * update scroll dimensions when the container size changes (flex scroll).
   */
  private initResizeObserver(): void {
    const containerEl = this.parentDivRef?.nativeElement;
    if (!containerEl || this.resizeObserver) return;

    this.resizeObserver = new ResizeObserver(() => {
      if (!this.isActiveTab) return;
      this.updateScrollDimensions();
    });
    this.resizeObserver.observe(containerEl);
  }

  /**
   * Updates scroll dimensions based on parent container height.
   * Automatically called by ResizeObserver when the container resizes,
   * achieving flex scroll behavior without fixed pixel heights.
   */
  async updateScrollDimensions(retryCount: number = 0): Promise<void> {
    if (!this.isActiveTab) {
      return;
    }
    if (this.isUpdatingDimensions) {
      return;
    }

    // Skip if DOM element is detached (e.g. after route change)
    const containerEl = this.parentDivRef?.nativeElement;
    if (containerEl && !containerEl.isConnected) {
      return;
    }

    this.isUpdatingDimensions = true;
    let tableBodyHeight: number;

    if (containerEl && containerEl.clientHeight > 100) {
      const headerAndScrollbarOffset = 30;
      tableBodyHeight = containerEl.clientHeight - headerAndScrollbarOffset;
    } else {
      this.isUpdatingDimensions = false;
      if (retryCount < 8) {
        const delay = (retryCount + 1) * 200;
        setTimeout(() => this.updateScrollDimensions(retryCount + 1), delay);
        return;
      }
      const wellPageDiv = document.getElementById('wellPageDiv');
      const contentDivHeight = wellPageDiv ? wellPageDiv.clientHeight : window.innerHeight;
      const fixedOffset = 140;
      tableBodyHeight = contentDivHeight - fixedOffset;
    }

    tableBodyHeight = Math.max(tableBodyHeight, 200);

    this._internalUserCommonService.tableScroll = { x: '1200px', y: tableBodyHeight + 'px' };
    this.cdr.detectChanges();

    requestAnimationFrame(() => {
      if (this.nzTableComponent?.cdkVirtualScrollViewport) {
        this.nzTableComponent.cdkVirtualScrollViewport.checkViewportSize();
      }
    });

    setTimeout(() => {
      this.isUpdatingDimensions = false;
    }, 100);
  }

  /**
   * Updates table height w hen scroll dimensions change
   */
  private updateTableHeight(): void {
    setTimeout(() => {
      if (this.nzTableComponent?.cdkVirtualScrollViewport) {
        const viewport = this.nzTableComponent.cdkVirtualScrollViewport;

        // Force viewport to recalculate its size with new dimensions
        viewport.checkViewportSize();

        // Trigger change detection to apply new scroll dimensions
        this.cdr.detectChanges();

        // Double-check after a brief delay to ensure proper rendering
        setTimeout(() => {
          viewport.checkViewportSize();
        }, 50);
      }
    }, 0);
  }

  /**
   * Scrolls the table to the bottom and selects the last survey.
   * Selecting the last survey automatically syncs the Run/Solution panels
   * via scheduleSelectionSync → emitSelectionSyncEvents.
   */
  private scrollToBottom(): void {
    setTimeout(() => {
      if (this.nzTableComponent?.cdkVirtualScrollViewport) {
        const viewport = this.nzTableComponent.cdkVirtualScrollViewport;
        const dataLength = this._internalUserCommonService.filteredRawSurveyArr?.length || 0;

        if (dataLength > 0) {
          viewport.scrollToIndex(dataLength - 1);

          // Auto-select the last survey so the Run/Solution panels show the latest
          const lastSurvey = this._internalUserCommonService.filteredRawSurveyArr[dataLength - 1];
          this.selectedRawSurveysData = [lastSurvey];
          this._internalUserCommonService.selectedSurveysCount = 1;
          this._internalUserCommonService.surveySelectionChanged.emit(1);
          this.scheduleSelectionSync();

          this.cdr.markForCheck();
        }
      }
    }, 100);
  }

  /**
   * Scrolls the table to the top
   */
  private scrollToTop(): void {
    setTimeout(() => {
      if (this.nzTableComponent?.cdkVirtualScrollViewport) {
        const viewport = this.nzTableComponent.cdkVirtualScrollViewport;
        // Scroll to the first item in the table
        viewport.scrollToIndex(0);
        this.cdr.detectChanges();
      }
    }, 100);
  }

  /**
   * Check if workbench operations should be disabled
   * Returns true when workbench should be disabled
   */
  private isWorkbenchOperationDisabled(): boolean {
    return (
      this._internalUserCommonService.filteredRawSurveyArr?.length === 0 ||
      this.selectedRawSurveysData?.length === 0
    );
  }

  /**
   * Handle workbench launch request from horizontal menu
   */
  private handleWorkbenchLaunch(workbenchValue: number): void {
    // Check if we can launch workbench with properly named method
    if (this.isWorkbenchOperationDisabled() || this.isWorkbenchRestricted()) {
      return;
    }

    // Launch workbench with selected surveys (same as right-click menu functionality)
    this._internalUserCommonService.addSurveysToWorkbench(
      this.selectedRawSurveysData,
      workbenchValue,
      false
    );
  }

  /**
   * Find the solution that contains a survey based on depth and pump status
   * Matches WPF logic for solution assignment to surveys
   */
  private findSolutionForSurvey(rawSurvey: RawSurvey): Solution | null {
    if (!rawSurvey?.Run) {
      return null;
    }
    return this._runService.findSolutionForRawSurvey(rawSurvey, rawSurvey.Run);
  }

  sortASAModalTableData(params: NzTableQueryParams): void {
    const { sort } = params;
    const currentSort = sort.find(item => item.value !== null);

    if (!currentSort || !currentSort.value) {
      return;
    }

    const sortKey = currentSort.key;
    const sortOrder = currentSort.value; // 'ascend' or 'descend'

    // Sort ASA Result Modal data
    if (this.selectedASAResultModalData?.CorrectedSurvey?.RuleSetResponse?.RulesResponse) {
      this.selectedASAResultModalData.CorrectedSurvey.RuleSetResponse.RulesResponse =
        this.sortArray(this.selectedASAResultModalData.CorrectedSurvey.RuleSetResponse.RulesResponse, sortKey, sortOrder);
    }

    // Sort ASA Simulation Modal data
    if (this.selectedSimulationASAModalArr?.RuleSetResponse?.RulesResponse) {
      this.selectedSimulationASAModalArr.RuleSetResponse.RulesResponse =
        this.sortArray(this.selectedSimulationASAModalArr.RuleSetResponse.RulesResponse, sortKey, sortOrder);
    }

    // Sort ASA Simulation top table
    if (this.asaSimulationArr?.length) {
      this.asaSimulationArr = this.sortArray(this.asaSimulationArr, sortKey, sortOrder);
      this.cdr.markForCheck();
    }
  }

  private sortArray(data: any[], key: string, order: string): any[] {
    return [...data].sort((a, b) => {
      let aVal = this.getNestedValue(a, key);
      let bVal = this.getNestedValue(b, key);

      // Handle null/undefined values
      if (aVal == null && bVal == null) return 0;
      if (aVal == null) return order === 'ascend' ? 1 : -1;
      if (bVal == null) return order === 'ascend' ? -1 : 1;

      // Convert to comparable values
      if (typeof aVal === 'string') aVal = aVal.toLowerCase();
      if (typeof bVal === 'string') bVal = bVal.toLowerCase();

      // Compare values
      if (aVal < bVal) return order === 'ascend' ? -1 : 1;
      if (aVal > bVal) return order === 'ascend' ? 1 : -1;
      return 0;
    });
  }

  /**
   * Schedules debounced emission of run/solution/waypoint sync events.
   * Service properties (selectedRun, selectedSolution, selectedWaypoint) are set immediately
   * inside emitSelectionSyncEvents so the UI always displays the correct data;
   * only the EventEmitter emissions are debounced to prevent cascading change detection
   * when the user rapidly clicks between survey rows.
   */
  private scheduleSelectionSync(): void {
    if (this.selectedRawSurveysData.length > 0) {
      this.selectionSyncSubject$.next(this.selectedRawSurveysData[0]);
    } else {
      this.selectionSyncSubject$.next(null);
    }
  }

  /**
   * Emits run/solution/waypoint sync events for the given survey.
   * Called by the debounced selectionSyncSubject$ subscription.
   * Updates service properties immediately so solution/waypoint panels show the right data.
   */
  private emitSelectionSyncEvents(survey: RawSurvey | null): void {
    if (!survey) return;

    // Guard: skip if the survey is no longer in the current selection
    // This prevents stale emissions after well switches or selection clears
    if (!this.selectedRawSurveysData.some(s => s.Id === survey.Id)) return;

    // Sync selected run based on the selected survey's run (bi-directional sync)
    if (survey.Run) {
      this._internalUserCommonService.selectedRun = survey.Run;
      this._internalUserCommonService.isRunNumberUpdated.emit(true);

      // Sync selected solution based on survey depth and pump status
      const matchingSolution = this.findSolutionForSurvey(survey);
      if (matchingSolution) {
        this._internalUserCommonService.selectedSolution = matchingSolution;
        this._internalUserCommonService.isSolutionUpdated.emit(true);
      }
    }

    // Auto-populate Waypoint Properties with utilized waypoint (matching WPF behavior)
    // Only update waypoint if exactly one survey is selected to match WPF OnSelectedSurveyChanged
    if (this.selectedRawSurveysData.length === 1) {
      this.updateWaypointFromSelectedSurvey(survey);
    }
  }

  /**
   * Auto-populate Waypoint Properties with the waypoint that contains the selected survey's depth
   */
  private updateWaypointFromSelectedSurvey(survey: RawSurvey): void {
    if (!survey?.CorrectedSurvey?.Depth) {
      return;
    }

    const waypoints = this._internalUserCommonService.selectedWellDataForInternalUser?.Waypoints;

    if (!waypoints || waypoints.length === 0) {
      return;
    }

    const surveyDepth = survey.CorrectedSurvey.Depth;

    // Get Solution from SolutionId (matches WPF and workbench logic)
    let solution = null;
    if (survey.SolutionId && this._internalUserCommonService.selectedWellDataForInternalUser?.AllSolutions) {
      solution = this._internalUserCommonService.selectedWellDataForInternalUser.AllSolutions.find(
        s => s.Id === survey.SolutionId
      );
    }

    let utilizedWaypoint = null;

    // Try to find by Solution.SelectedWayPoint ID first (if processed survey has solution)
    if (solution?.SelectedWayPoint) {
      utilizedWaypoint = waypoints.find(wp => wp.Id === solution.SelectedWayPoint);
    }

    // If not found by ID, find by depth/type
    if (!utilizedWaypoint) {
      utilizedWaypoint = this.findWaypointForSolution(waypoints, solution, surveyDepth);
    }

    // Update waypoint properties if found
    if (utilizedWaypoint) {
      this._internalUserCommonService.selectedWaypoint = utilizedWaypoint;
      this._internalUserCommonService.selectedWaypointSubject?.next({
        selectedWaypoint: utilizedWaypoint,
        selectedProperty: '',
      });

      // Emit waypoint update event
      this._internalUserCommonService.isWaypointUpdated.emit(true);
    }
  }

  /**
   * Find waypoint that contains the survey depth
   * If solution exists, uses service flags to determine waypoint type
   * Otherwise defaults to MFM waypoint
   */
  private findWaypointForSolution(waypoints: any[], solution: any, surveyDepth: number): any | null {
    if (!waypoints) {
      return null;
    }

    // Default to MFM (0) if no solution
    let waypointType: number = 0;

    if (solution) {
      // Get Service Flags (bitwise check)
      const service = solution.Service || 0;

      // Check Flags (bitwise) - IFR2 (4) or IFR1 (2)? Otherwise MFM (0)
      if ((service & 4) !== 0) {
        waypointType = 1; // IFR1
      } else if ((service & 2) !== 0) {
        waypointType = 1; // IFR1
      } else {
        waypointType = 0; // MFM
      }
    }

    // Find waypoint: StartDepth <= depth && EndDepth > depth && Type == waypointType
    return waypoints.find(wp =>
      wp.StartDepth <= surveyDepth &&
      wp.EndDepth > surveyDepth &&
      wp.Type === waypointType
    ) || null;
  }
}

