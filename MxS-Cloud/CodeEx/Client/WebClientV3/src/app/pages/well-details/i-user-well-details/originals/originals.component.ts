import {
  AfterViewInit,
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  ElementRef,
  HostListener,
  inject,
  OnInit,
  QueryList,
  Renderer2,
  signal,
  ViewChild,
  ViewChildren,
} from '@angular/core';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { NzTableComponent, NzTableModule, NzTableQueryParams } from 'ng-zorro-antd/table';
import { EMPTY, firstValueFrom, Observable, Subject, Subscription, catchError, concatMap, finalize, from, map, of, take, takeUntil, tap } from 'rxjs';
import { MxSCategory } from 'src/app/enums/MxSCategory';
import { Well } from 'src/app/models/Well';
import { CommonService } from 'src/app/services/common.service';
import { CommunicationService } from 'src/app/services/communication.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { SignalRService } from 'src/app/services/signalr.service';
import * as _ from 'lodash';
import { MxSAzimuthTypeEnum } from 'src/app/enums/MxSAzimuthTypeEnum';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NzTransferModule, TransferChange, TransferItem } from 'ng-zorro-antd/transfer';
import { NzResizableModule, NzResizeEvent } from 'ng-zorro-antd/resizable';
import { ThirdPartyWell } from 'src/app/models/thirdpartywell';
import { MxSImportFileType } from 'src/app/enums/MxSImportFileType';
import { RawSurvey } from 'src/app/models/RawSurvey ';
import { ProcessingPayload } from 'src/app/models/MxSProcessingPayload';
import { MxSSurveyStatus } from 'src/app/enums/MxSSurveyStatus';
import { CdkDragDrop, DragDropModule, moveItemInArray } from '@angular/cdk/drag-drop';
import { NzModalModule, NzModalRef, NzModalService } from 'ng-zorro-antd/modal';
import { CommonModule, DatePipe } from '@angular/common';
import { EnumKeyValueListPipe } from 'src/app/pipes/enum-key-value.pipe';
import { NzPageHeaderModule } from 'ng-zorro-antd/page-header';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzMenuModule } from 'ng-zorro-antd/menu';
import { NzDividerModule } from 'ng-zorro-antd/divider';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzSwitchModule } from 'ng-zorro-antd/switch';
import { OriginalsHeaderService } from 'src/app/services/originals-header.service';
import { MxSSurveyPumpStatus } from 'src/app/enums/MxSSurveyPumpStatus';
import { ContextMenuService } from 'src/app/services/content-menu.service';
import { VariableValuePipe } from 'src/app/pipes/home-variable.pipe';
import { AlphabeticalSortPipe } from 'src/app/pipes/aplabatic-sort.pipe';
import { WellValidationService } from 'src/app/services/well-validation-helper.service';
import { MxSWaypointTypeEnum } from 'src/app/enums/MxSWaypointTypeEnum';
import { UnitFromatPipe } from 'src/app/pipes/unit-fromat.pipe';
import { UnitsHandlingService } from 'src/app/services/units-handling.service';
import { GlobalClipboardService } from 'src/app/services/global-clipboard.service';
import { TimeFormatService } from 'src/app/services/time-format.service';
import { OriginalInsiteQueryComponent } from './original-insite-query/original-insite-query.component';
import { UserStateService } from 'src/app/services/user-state.service';
import { initializeUserState } from 'src/app/core/user-state.mixin';
import { ColumnSettings, PageTableSettings } from 'src/app/models/user-state.model';
import { DraggableModalDirective } from 'src/app/directives/draggable-modal.directive';

declare function loadingServiceShow(zindex, id, flag, msg, subMessage?);
declare function loadingServiceHide(id);

interface ImportRawSurveyProcessRequest {
  IsExcelImport: boolean;
  AutoProcessSurvey: boolean;
  CompressedWell: any;
  ImportSurveyResult: ImportSurveyResult;
}

interface ImportSurveyResult {
  ShowPreview: boolean;
  ImportGridData: any;
  ResultsGridData: any;
}

@Component({
  selector: 'app-originals',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    FormsModule,
    EnumKeyValueListPipe,
    NzPageHeaderModule,
    NzFormModule,
    NzSelectModule,
    NzButtonModule,
    NzTableModule,
    NzCheckboxModule,
    NzMenuModule,
    NzTransferModule,
    NzModalModule,
    NzDividerModule,
    NzInputModule,
    NzResizableModule,
    NzIconModule,
    NzSwitchModule,
    DragDropModule,
    VariableValuePipe,
    AlphabeticalSortPipe,
    UnitFromatPipe,
    OriginalInsiteQueryComponent,
    DraggableModalDirective,
  ],
  providers: [DatePipe, NzModalService, AlphabeticalSortPipe],
  templateUrl: './originals.component.html',
  styleUrl: './originals.component.less',
})
export class OriginalsComponent implements OnInit, AfterViewInit {
  @ViewChild('virtualTable', { static: false }) nzTableComponent?: NzTableComponent<RawSurvey>;
  @ViewChild('parentDiv', { static: false }) parentDivRef?: ElementRef<HTMLDivElement>;
  @ViewChildren(NzTableComponent) rawSurveyTable: QueryList<any>;
  public runsList: { value: string; RunNumber: string }[] = [];

  private destroy$ = new Subject<boolean>();
  public originalsHeadersArr: any = [];
  public originalsHeadersArrTempArr: Array<any> = Array<any>();
  public originalsHeadersArrDefaultArr: Array<any> = Array<any>();
  public usersList: Array<any> = Array<any>();
  public usersTempList: Array<any> = Array<any>();
  public runNumberArr: Array<any> = Array<any>();
  public runNumberWithSlNoArr: Array<any> = Array<any>();
  private currentWellId: string | null = null; // Track current well to detect well changes
  private wellChangeTimestamp: number = 0; // Track when well last changed to prevent immediate sync
  private lastSyncTimestamp: number = 0; // Track when last cross-tab sync happened

  // Getter and setter for selectedRunNumber to sync with service
  get selectedRunNumber(): string {
    const value = this._internalUserCommonService.selectedWellDataForInternalUser?.selectedRunNumber || 'All';
    return value;
  }
  set selectedRunNumber(value: string) {
    if (this._internalUserCommonService.selectedWellDataForInternalUser) {
      this._internalUserCommonService.selectedWellDataForInternalUser.selectedRunNumber = value;
      // Sync to sharedSelectedRunNumber so Surveys tab sees the change
      this._internalUserCommonService.sharedSelectedRunNumber = value;
      this.userStateManager?.save();
    }
  }

  // Drag selection
  private dragStartIdx: number = -1;
  private dragPreservedSelection: any[] = []; // Preserved selection for Ctrl+Drag batch select
  private wasDragging = false; // Differentiates Ctrl+Click from Ctrl+Drag

  // Getter and setter for auto process to sync with service
  get isAutoProcessEnabled(): boolean {
    return this._internalUserCommonService.isAutoProcessEnabled;
  }
  set isAutoProcessEnabled(value: boolean) {
    this._internalUserCommonService.isAutoProcessEnabled = value;
    // Save state when auto process setting changes
    this.userStateManager?.save();
  }

  private _isSkipPreviewEnabled: boolean = false;
  get isSkipPreviewEnabled(): boolean {
    return this._isSkipPreviewEnabled;
  }
  set isSkipPreviewEnabled(value: boolean) {
    this._isSkipPreviewEnabled = value;
    // Save state when skip preview setting changes
    this.userStateManager?.save();
  }

  // Enums //
  public SurveyStatusEnum = MxSSurveyStatus;
  public aziTypeEnum = MxSAzimuthTypeEnum;
  public pumpsEnum = MxSSurveyPumpStatus;
  public categoryOptions = MxSCategory;
  
  // Getter and setter for selectedOriginalCategory to make it well-based (not user-based)
  get selectedOriginalCategory(): MxSCategory {
    const value = this._internalUserCommonService.selectedWellDataForInternalUser?.selectedOriginalCategory ?? MxSCategory.All;
    return value;
  }
  set selectedOriginalCategory(value: MxSCategory) {
    if (this._internalUserCommonService.selectedWellDataForInternalUser) {
      this._internalUserCommonService.selectedWellDataForInternalUser.selectedOriginalCategory = value;
      this.userStateManager?.save();
    }
  }
  
  public importsource = MxSImportFileType;
  rows = new Array(8);
  columns = new Array(16);
  columnWidth = '80px';
  public _originalsHeaderService = inject(OriginalsHeaderService);
  public selectedRunForImportFromFile: string;
  public filteredRawSurveyArr: Array<RawSurvey> = new Array<RawSurvey>();
  public sortName: string | null = null;
  public sortValue: string | null = null;
  public isonColumnOptionVissible: boolean = false;
  public defaultButtonClicked: boolean = false;
  public isTransferChanged: boolean = false;
  public isMainTransferListModified = signal<boolean>(false);
  public isImportGridTransferListModified = signal<boolean>(false);
  public $asTransferItems = (data: unknown): TransferItem[] => data as TransferItem[];
  public disabled = false;
  public showSearch = false;
  public isImportTemplateVissibleforInternalUser: boolean = false;
  public defaultValues: string;
  public isUploadedModalDataVisible: boolean = false;
  public uploadedResultData: ImportSurveyResult;
  public selectedAllUploadedSurveys: boolean = false;
  public selectedIndex: number = 0;
  public previouslySelFile: string = '';
  public uploadedResultsLog: string;
  public uploadedRawSurveyFromFile: Array<any> = new Array<any>();
  public isImportSurveyFromFileModalVisible: boolean = false;
  public isImportSurveyFomDatagridVisible: boolean = false;
  public filteredImportSurveyArr: Array<RawSurvey> = new Array<RawSurvey>();
  public filteredHeadersArr: any = [];
  public isImportFromInsiteModalVisible: boolean = false;
  public importGridResultsHeaderArr: any[];
  public importGridHeadersArrTempArr: Array<any> = Array<any>();
  public importGridHeadersDefaultArr: Array<any> = Array<any>();
  public usersImportList: Array<any> = Array<any>();
  public usersImportTempList: Array<any> = Array<any>();
  public importGridHeaderMenu: boolean = false;
  importheaderList: any;
  private processingSubscription: Subscription | null = null;
  private boundHandleEscKey = this.handleEscKey.bind(this);
  private previouslyImportedSurveys: any[] = [];
  public isFileUploaded: boolean = false;
  public isLocalServerConnected: boolean = false;
  public deletedSurveys: number[] = [];
  public permanentlyDeletedSurveys: Set<number> = new Set();
  public unitSystem: number;
  private missingTemperatureCount: number = 0; // Track surveys with missing Temperature data

  // User state management
  private userStateManager: any;

  constructor(
    public _internalUserCommonService: InternalUserCommonService,
    private _notification: NzNotificationService,
    private _modalService: NzModalService,
    public _commonService: CommonService,
    private cdr: ChangeDetectorRef,
    private contextMenuService: ContextMenuService,
    public _wellValidationService: WellValidationService,
    private _communicationService: CommunicationService,
    private _unitsHandlingService: UnitsHandlingService,
    private _globalClipboardService: GlobalClipboardService,
    private timeHelper: TimeFormatService,
    public _userStateService: UserStateService,
    private _signalRService: SignalRService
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

  async ngOnInit(): Promise<void> {
    // Reset all modal states on initialization to prevent stale state issues
    this.isImportSurveyFromFileModalVisible = false;
    this.isImportSurveyFomDatagridVisible = false;
  
    // Subscribe to local SignalR connection status
    this._signalRService.isLocalServerConnected$
      .pipe(takeUntil(this.destroy$))
      .subscribe(connected => {
        this.isLocalServerConnected = connected;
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
    if (this._internalUserCommonService.selectedWellDataForInternalUser) {
      if (!this._internalUserCommonService.selectedWellDataForInternalUser.selectedRunNumber) {
        this._internalUserCommonService.selectedWellDataForInternalUser.selectedRunNumber = 'All';
      }
      if (this._internalUserCommonService.selectedWellDataForInternalUser.selectedOriginalCategory === undefined ||
          this._internalUserCommonService.selectedWellDataForInternalUser.selectedOriginalCategory === null) {
        this._internalUserCommonService.selectedWellDataForInternalUser.selectedOriginalCategory = MxSCategory.All;
      }
      // Sync to sharedSelectedRunNumber at initialization
      this._internalUserCommonService.sharedSelectedRunNumber = this.selectedRunNumber;
    }
    // Initialize as inactive tab (will be activated when tab is clicked)
    this.isActiveTab = false;

    // Load sort state from localStorage if persistSortOrder is enabled (matching WPF behavior)
    if (this._internalUserCommonService.persistSortOrder) {
      const savedSortState = localStorage.getItem('originals_sortState');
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

    this.loadDefaultData();
    
    // Load headers first (AWAIT to ensure they're loaded before state initialization)
    // This prevents the race condition where state is initialized with empty headers array
    await this.getOriginalHeaders();
    
    this.checkMainTransferListModified();
    
    // Initialize user state management AFTER headers are loaded
    this.userStateManager = initializeUserState<PageTableSettings>(
      'originals',
      this,
      () => ({
        columns: this.originalsHeadersArr.map(header => ({
          name: header.FriendlyName,
          width: typeof header.ColumnWidth === 'string' ? header.ColumnWidth : `${header.ColumnWidth}px`,
          visible: header.Visible,
          order: header.Order
        })),
        sortField: this.sortName || undefined,
        sortOrder: this.sortValue as 'asc' | 'desc' | undefined,
        selectedRunNumber: this.selectedRunNumber !== 'All' ? this.selectedRunNumber : undefined,
        selectedCategory: this.selectedOriginalCategory,
        scrollTop: this.nzTableComponent?.cdkVirtualScrollViewport?.measureScrollOffset('top') || 0,
        importTemplateId: this._originalsHeaderService.selectedImportTemplate,
        isAutoProcessEnabled: this.isAutoProcessEnabled,
        isSkipPreviewEnabled: this.isSkipPreviewEnabled
      }),
      (settings) => {
        if (!settings) return;
        if (settings.columns) {
          settings.columns.forEach(savedCol => {
            const header = this.originalsHeadersArr.find(h => h.FriendlyName === savedCol.name);
            if (header && savedCol.width) {
              const width = parseInt(savedCol.width);
              if (!isNaN(width) && width > 0) {
                header.ColumnWidth = width;
              }
              header.Visible = savedCol.visible !== false;
              if (savedCol.order !== undefined) header.Order = savedCol.order;
            }
          });
          
          // Regenerate transfer list to sync with restored column order
          this.usersList = this.originalsHeadersArr.map(header => ({
            key: header.FriendlyName,
            title: header.FriendlyName,
            direction: header.Visible ? 'right' : 'left'
          }));
          this.originalsHeadersArrTempArr = _.cloneDeep(this.originalsHeadersArr);
        }
        if (settings.sortField && settings.sortOrder) {
          this.sortName = settings.sortField;
          this.sortValue = settings.sortOrder;
        }
        // Restore filter settings
        if (this._internalUserCommonService.selectedWellDataForInternalUser) {
          const timeSinceLastSync = Date.now() - this.lastSyncTimestamp;
          const wasRecentSync = timeSinceLastSync < 1000;
          const wellDbValue = this._internalUserCommonService.selectedWellDataForInternalUser.selectedRunNumber;
          
          // CRITICAL: ALWAYS check DB value first, regardless of whether there's a saved localStorage value
          // This ensures filters don't revert after multiple well switches
          if (wellDbValue !== undefined && wellDbValue !== null) {
            // Sync sharedSelectedRunNumber to match DB value (do this regardless of wasRecentSync)
            this._internalUserCommonService.sharedSelectedRunNumber = wellDbValue;
          } else if (!wasRecentSync) {
            // No DB value and no recent sync - try to restore from saved state or default
            if (settings?.selectedRunNumber) {
              this._internalUserCommonService.selectedWellDataForInternalUser.selectedRunNumber = settings.selectedRunNumber;
              this._internalUserCommonService.sharedSelectedRunNumber = settings.selectedRunNumber;
            } else {
              // No saved state, default to All
              this._internalUserCommonService.selectedWellDataForInternalUser.selectedRunNumber = 'All';
              this._internalUserCommonService.sharedSelectedRunNumber = 'All';
            }
          } else {
            // Recent sync happened, keep the synced value
            // Still ensure sharedSelectedRunNumber is synced
            this._internalUserCommonService.sharedSelectedRunNumber = this.selectedRunNumber;
          }
        }
        if (settings.selectedCategory !== undefined && this._internalUserCommonService.selectedWellDataForInternalUser) {
          // Directly update well object (not via setter to avoid triggering save during restore)
          this._internalUserCommonService.selectedWellDataForInternalUser.selectedOriginalCategory = settings.selectedCategory;
        } else if (this._internalUserCommonService.selectedWellDataForInternalUser) {
          // Set default if no saved category
          this._internalUserCommonService.selectedWellDataForInternalUser.selectedOriginalCategory = MxSCategory.All;
        }
        // Restore import settings
        if (settings.importTemplateId) {
          this._originalsHeaderService.selectedImportTemplate = settings.importTemplateId;
          // Load the template data to apply columns
          this._originalsHeaderService.GetExportImportTemplateFromUI();
        }
        if (settings.isAutoProcessEnabled !== undefined) {
          this._internalUserCommonService.isAutoProcessEnabled = settings.isAutoProcessEnabled;
        }
        if (settings.isSkipPreviewEnabled !== undefined) {
          this.isSkipPreviewEnabled = settings.isSkipPreviewEnabled;
        }
        if (settings.scrollTop !== undefined) {
          setTimeout(() => {
            this.nzTableComponent?.cdkVirtualScrollViewport?.scrollToOffset(settings.scrollTop || 0);
          }, 100);
        }
        this.cdr.markForCheck();
      },
      () => {
        // Reset to defaults
        this.originalsHeadersArr.forEach(header => {
          header.ColumnWidth = 100;
        });
        
        // Regenerate transfer list for defaults
        this.usersList = this.originalsHeadersArr.map(header => ({
          key: header.FriendlyName,
          title: header.FriendlyName,
          direction: header.Visible ? 'right' : 'left'
        }));
        this.originalsHeadersArrTempArr = _.cloneDeep(this.originalsHeadersArr);
      }
    );
    
    this.checkImportGridTransferListModified();
    if (
      this._internalUserCommonService.selectedWellDataForInternalUser &&
      this._internalUserCommonService.selectedWellDataForInternalUser.AllRunNumbers &&
      this._internalUserCommonService.selectedWellDataForInternalUser.AllRunNumbers.length > 0
    )
      this.selectedRunForImportFromFile =
        this._internalUserCommonService.selectedWellDataForInternalUser.AllRunNumbers[0].value;

    this._internalUserCommonService.isSurveyUpdated.pipe(takeUntil(this.destroy$)).subscribe(data => {
      // Skip heavy data processing when tab is hidden to prevent DOM accumulation
      if (!this.isActiveTab) {
        this.needsRefresh = true;
        return;
      }
      this.updateWellData();
    });

    // Subscribe to tab changes for run selection synchronization
    this._internalUserCommonService.tabChanged.pipe(takeUntil(this.destroy$)).subscribe(tabKey => {
      if (tabKey === 'originalsComponent') {
        // This tab is now active
        this.isActiveTab = true;

        // Process deferred data update if well switched while tab was hidden
        if (this.needsRefresh) {
          this.needsRefresh = false;
          this.updateWellData();
        }

        // Sync with shared run selection ONLY if:
        // 1. We're in the same well
        // 2. Well change was NOT recent (at least 500ms ago)
        const serviceWellId = this._internalUserCommonService.selectedWellDataForInternalUser?.Id;
        const isSameWell = this.currentWellId === serviceWellId;
        const timeSinceWellChange = Date.now() - this.wellChangeTimestamp;
        const isRecentWellChange = timeSinceWellChange < 500;
        
        let needsFilterApplication = false;
        if (isSameWell && !isRecentWellChange && this.selectedRunNumber !== this._internalUserCommonService.sharedSelectedRunNumber) {
          // Same well, no recent change, different filter - sync from other tab's change
          this.selectedRunNumber = this._internalUserCommonService.sharedSelectedRunNumber;
          this.lastSyncTimestamp = Date.now(); // Mark sync timestamp
          // CRITICAL: Save immediately to prevent async state load from overwriting this sync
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
        // Delay updateScrollDimensions to allow the DOM to lay out after tab re-insertion
        setTimeout(() => {
          this.updateScrollDimensions();
        }, 150);
      } else {
        // Another tab is active - preserve selections in this tab
        this.isActiveTab = false;
      }
    });
    this._internalUserCommonService.isAutoProcessEnabledChanged.pipe(takeUntil(this.destroy$)).subscribe(() => this.cdr.markForCheck());

    this._internalUserCommonService.updateContentHeight.emit(true);
    this.defaultValues = this.formatFixed(
      Number(this._internalUserCommonService.selectedWellDataForInternalUser.TotalCorrection),
      2
    );

    this._internalUserCommonService.unitSystemChanged.pipe(takeUntil(this.destroy$)).subscribe(newUnitSystem => {
      this.unitSystem = newUnitSystem;
    });

    // Subscribe to table height updates
    this._internalUserCommonService.updateContentHeight.pipe(takeUntil(this.destroy$)).subscribe(data => {
      if (data) {
        setTimeout(() => {
          this.updateScrollDimensions();
        }, 400); // Increased to 400ms to match parent component timing
      }
    });

    // Subscribe to import triggers from horizontal menu
    this._internalUserCommonService.triggerImportSurveyFromFile.pipe(takeUntil(this.destroy$)).subscribe(() => {
      // CRITICAL: Only respond if this is the active tab AND no other instance is opening the modal
      if (!this.isActiveTab) {
        return;
      }
      
      if (this._internalUserCommonService.isImportSurveyModalCurrentlyOpening) {
        return;
      }
      
      if (this._internalUserCommonService.selectedWellDataForInternalUser?.LockedBy?.toLowerCase() === this._commonService.userInfo?.email?.toLowerCase()) {
        this._internalUserCommonService.isImportSurveyModalCurrentlyOpening = true;
        this.showImportTemplateSurveyFomFileModal();
        // Reset lock after a short delay to allow modal to fully open
        setTimeout(() => {
          this._internalUserCommonService.isImportSurveyModalCurrentlyOpening = false;
        }, 300);
      }
    });

    this._internalUserCommonService.triggerImportSurveyFromDatagrid.pipe(takeUntil(this.destroy$)).subscribe(() => {
      // CRITICAL: Only respond if this is the active tab AND no other instance is opening the modal
      if (!this.isActiveTab) {
        return;
      }
      
      if (this._internalUserCommonService.isImportSurveyModalCurrentlyOpening) {
        return;
      }
      
      if (this._internalUserCommonService.selectedWellDataForInternalUser?.LockedBy?.toLowerCase() === this._commonService.userInfo?.email?.toLowerCase()) {
        this._internalUserCommonService.isImportSurveyModalCurrentlyOpening = true;
        this.showImportSurveyFomDatagridModal();
        // Reset lock after a short delay to allow modal to fully open
        setTimeout(() => {
          this._internalUserCommonService.isImportSurveyModalCurrentlyOpening = false;
        }, 300);
      }
    });
  }
  showImportTemplateSurveyFomFileModal() {
    this.uploadedResultsLog = '';
    this.isImportSurveyFromFileModalVisible = true;
    
    // Load runs from the current well
    const runs = this._internalUserCommonService.selectedWellDataForInternalUser?.Runs || [];
    
    // Clear and populate runNumberWithSlNoArr with actual runs
    this.runNumberWithSlNoArr = [];
    
    const sortedRuns = [...runs]
      .filter(run => run.RunNumber && run.RunNumber !== '0000' && run.RunNumber !== '0')
      .sort((r1, r2) => Number(r1.RunNumber) - Number(r2.RunNumber));
    
    // Check if run 100 (0100) exists in the well runs
    const hasRun100 = sortedRuns.some(run => run.RunNumber === '0100' || run.RunNumber === '100');
    
    // If run 100 doesn't exist, add it as the first option
    if (!hasRun100) {
      this.runNumberWithSlNoArr.push({ 
        text: '0100', 
        value: '0100',
        name: '0100'
      });
    }
    
    // Add all existing runs from the well
    sortedRuns.forEach(run => {
      const displayText = run.SerialNumber ? `${run.RunNumber}-${run.SerialNumber}` : run.RunNumber;
      this.runNumberWithSlNoArr.push({ 
        text: displayText, 
        value: run.RunNumber?.toString(),
        name: displayText // For alphabeticalSort pipe
      });
    });
    
    // Default to 0100 if not already set or if current selection is not in the list
    if (!this.selectedRunForImportFromFile || !this.runNumberWithSlNoArr.find(r => r.value === this.selectedRunForImportFromFile)) {
      this.selectedRunForImportFromFile = '0100';
    }
    
    this.cdr.markForCheck();
  }
  updateWellData() {
    // Get current well ID to detect well changes
    const newWellId = this._internalUserCommonService.selectedWellDataForInternalUser?.Id;
    const isWellChanged = this.currentWellId !== null && this.currentWellId !== newWellId;

    // If well changed, reload user state settings
    if (isWellChanged && this.userStateManager) {
      this.currentWellId = newWellId;
      
      // Mark well change timestamp to prevent immediate cross-tab sync
      this.wellChangeTimestamp = Date.now();
      
      // CRITICAL FIX: Reset all column widths to defaults before restoring user state
      // This prevents column widths from previous well carrying over
      this.originalsHeadersArr.forEach(header => {
        header.ColumnWidth = 100;
      });
      
      // Now reload user state which will apply this well's saved widths
      // NOTE: applyState (called during reload) handles syncing sharedSelectedRunNumber from DB
      this.userStateManager.reload();
      
      // Schedule change detection after current cycle to avoid assertion errors
      setTimeout(() => this.cdr.markForCheck(), 0);
    } else if (this.currentWellId === null) {
      // First load
      this.currentWellId = newWellId;
    }

    // Reset modal states when well changes to prevent stale modal issues
    if (isWellChanged) {
      this.isImportSurveyFromFileModalVisible = false;
      this.isImportSurveyFomDatagridVisible = false;
    }

    this.loadDefaultData().then(() => {
      // After loading data, apply filters with the restored settings
      // The userStateManager.reload() already restored selectedRunNumber, selectedCategory, etc.
      this.applyFilters();
    });
  }

  loadDefaultData(): Promise<void> {
    return Promise.resolve();
  }

  trackByIndex(index: number, item: any): any {
    return item?.Id ?? index;
  }

  ngAfterViewInit(): void {
    this.nzTableComponent?.cdkVirtualScrollViewport?.scrolledIndexChange
      .pipe(takeUntil(this.destroy$))
      .subscribe((data: number) => {
        this.userStateManager?.save();
      });

    // Check if this component is visible after view init (means tab is active on load)
    // Use requestAnimationFrame for earliest possible layout measurement
    requestAnimationFrame(() => {
      const element = document.querySelector('app-originals') as HTMLElement;
      if (element && element.offsetParent !== null) {
        this.isActiveTab = true;
        this.updateScrollDimensions();
        // Process any deferred refresh that arrived before offsetParent check
        if (this.needsRefresh) {
          this.needsRefresh = false;
          this.updateWellData();
        }
      }
    });

    this._internalUserCommonService.scrollToBottomEnabled
      .pipe(takeUntil(this.destroy$))
      .subscribe((enabled: boolean) => {
        // Scroll to bottom when enabled, scroll to top when disabled
        if (this.filteredRawSurveyArr?.length > 0) {
          if (enabled) {
            this.scrollToBottom();
          } else {
            this.scrollToTop();
          }
        }
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next(true);
    this.destroy$.complete();
    document.removeEventListener('keydown', this.boundHandleEscKey);
  }

  onResize({ width }: NzResizeEvent, FriendlyName: string): void {
    this.originalsHeadersArr = this.originalsHeadersArr.map(header => {
      if (header.FriendlyName === FriendlyName) {
        return { ...header, ColumnWidth: width };
      } else {
        return header;
      }
    });
    this.userStateManager?.save();
  }

  onResizeUploadFromFile({ width }: NzResizeEvent, FriendlyName: string): void {
    this._originalsHeaderService.headersForSurveyUploadFromFile = this._originalsHeaderService.headersForSurveyUploadFromFile.map(header => {
      if (header.FriendlyName === FriendlyName) {
        return { ...header, ColumnWidth: width };
      } else {
        return header;
      }
    });
  }

  applyFilters(): void {
    if (this._internalUserCommonService.selectedWellDataForInternalUser.AllRawSurveys) {
      // CRITICAL: Validate selectedRunNumber BEFORE filterByCategory so the stale
      // run filter doesn't drop all surveys when a previously-selected run was
      // deleted (e.g. after delete-all-runs followed by re-import with new run IDs).
      this.runNumberArr = this._internalUserCommonService.selectedWellDataForInternalUser.AllRunNumbers;
      if (this.selectedRunNumber && this.selectedRunNumber !== 'All') {
        const runsArr = this._internalUserCommonService.selectedWellDataForInternalUser?.Runs || [];
        const runExistsInWell = runsArr.some(run => {
          const runValue = run.SerialNumber ? `${run.RunNumber}-${run.SerialNumber}` : run.RunNumber?.toString();
          return runValue === this.selectedRunNumber;
        });
        if (!runExistsInWell) {
          this.selectedRunNumber = 'All';
        }
      }

      // Apply category filtering first (this handles the basic category selection)
      this.filterByCategory();

      let filteredData = this.filterByRunNumber(this.filteredRawSurveyArr, this.selectedRunNumber);

      // Apply sorting
      if (filteredData?.length > 0) {
        // Apply user sort if sortName exists (works even when persistSortOrder is off)
        if (this.sortName && this.sortName.trim() !== '') {
          // Only restore from localStorage if persistSortOrder is enabled
          const shouldUseSavedSort = this._internalUserCommonService.persistSortOrder;
          
          if (shouldUseSavedSort) {
            // Store the filtered data, apply sorting, then get the result
            this.filteredRawSurveyArr = filteredData;
            this.sortFilteredWellList();
            filteredData = this.filteredRawSurveyArr;
          } else {
            // Temporary sort (not persisted) - still allow user to sort by clicking
            // But this will be lost when data refreshes
            this.filteredRawSurveyArr = filteredData;
            this.sortFilteredWellList();
            filteredData = this.filteredRawSurveyArr;
          }
        } else {
          // Sort by Depth (primary) and DateTime (secondary) - matching WPF behavior
          filteredData.sort((a, b) => {
            if (a.Depth !== b.Depth) {
              return a.Depth - b.Depth;
            }
            return new Date(a.DateTime).getTime() - new Date(b.DateTime).getTime();
          });
        }
      }

      // Process RigTimeOffset formatting and PumpStatus for each survey
      filteredData.forEach((rawSurvey, index) => {
        // Only use RawSurvey's RigTimeOffset (not CorrectedSurvey) since we're displaying RawSurveys
        const rigTimeOffsetValue = rawSurvey.RigTimeOffset;

        if (rigTimeOffsetValue !== undefined && rigTimeOffsetValue !== null) {
          // Format the RigTimeOffset value using centralized TimeHelper
          const formattedValue = this.timeHelper.formatRigTimeOffset(rigTimeOffsetValue);

          // Store the formatted value for template use
          rawSurvey.FormattedRigTimeOffset = formattedValue;
        }

        // Set PumpStatus to NA for short surveys
        // Check if this survey is from AllShortSurveys collection
        if ((rawSurvey as any)._isFromShortSurveys) {
          rawSurvey.PumpStatus = MxSSurveyPumpStatus.NA;
          if (rawSurvey.CorrectedSurvey) {
            rawSurvey.CorrectedSurvey.PumpStatus = MxSSurveyPumpStatus.NA;
          }
        }
      });

      this.filteredRawSurveyArr = filteredData;
      this.cdr.detectChanges();

      // Force CDK virtual scroll to recalculate after data change.
      // On browser refresh, data loads while tableScroll.y is still the service
      // default (200px). CDK sizes its render window for that tiny viewport and
      // never recalculates even after tableScroll.y is corrected, causing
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

  // Wrapper method for Import Template changes to save user state
  onImportTemplateChange(): void {
    this._originalsHeaderService.GetExportImportTemplateFromUI();
    // Save state when import template changes
    this.userStateManager?.save();
  }

  updateCorrectedSurveys(): void {
    if (!this.filteredRawSurveyArr) return;

    this.filteredRawSurveyArr.forEach(rawSurvey => {
      const corrected = rawSurvey.CorrectedSurvey;
      if (corrected) {
        corrected.Depth = rawSurvey.Depth;
        corrected.MWDInclination = rawSurvey.MWDInclination;
        corrected.MWDLongCollar = rawSurvey.MWDLongCollar;
        corrected.MWDShortCollar = rawSurvey.MWDShortCollar;
        corrected.BhMeasured = rawSurvey.BhMeasured;
        corrected.BtMeasured = rawSurvey.BtMeasured;
        corrected.BvMeasured = rawSurvey.BvMeasured;
        corrected.Bx = rawSurvey.Bx || null;
        corrected.By = rawSurvey.By || null;
        corrected.Bz = rawSurvey.Bz || null;
        corrected.DipMeasured = rawSurvey.DipMeasured;
        corrected.DipQcDelta = rawSurvey.DipQcDelta;
        corrected.GTotal = rawSurvey.GTotal;
        corrected.GtRawQC = rawSurvey.GtRawQC;
        corrected.Gx = rawSurvey.Gx || null;
        corrected.GxyInclination = rawSurvey.GxyInclination;
        corrected.GxyzInclination = rawSurvey.GxyzInclination;
        corrected.Gy = rawSurvey.Gy || null;
        corrected.Gz = rawSurvey.Gz || null;
        corrected.GzInclination = rawSurvey.GzInclination;
        corrected.Temperature = rawSurvey.Temperature;
        corrected.PumpStatus = rawSurvey.PumpStatus;
        corrected.RigTimeOffset = rawSurvey.RigTimeOffset;
        corrected.ManualTimeOffsetFlag = rawSurvey.ManualTimeOffsetFlag;
        corrected.SagInclination = rawSurvey.SagInclination;
      }
    });
  }

  sortFilteredWellList(): void {
    if (typeof this.sortName === 'string' && this.sortName.trim() !== '') {
      this.filteredRawSurveyArr.sort((a, b) => {
        const valueA = a[this.sortName];
        const valueB = b[this.sortName];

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

  onFiltersChange(columnKey: string, selectedFilterValue: string): void {
    // Only update selectedRunNumber when the Run column filter changes
    if (columnKey === 'Run.RunNumber' || columnKey === 'CorrectedSurvey.RawSurvey.Run.RunNumber') {
      this.selectedRunNumber = selectedFilterValue;
      this.filteredRawSurveyArr = this.filterByRunNumber(
        this.filteredRawSurveyArr,
        this.selectedRunNumber
      );
    }
  }

  filterByRunNumber(wellList: any[], selectedFilterValue: string): any[] {
    if (selectedFilterValue === 'All') {
      return wellList;
    }
    if (selectedFilterValue && selectedFilterValue.trim() !== '') {
      return wellList.filter(item => {
        const run = item.Run || item.CorrectedSurvey?.RawSurvey?.Run;
        const runNumber = run?.RunNumber;
        const serialNumber = run?.SerialNumber;
        // Match by RunNumber-SerialNumber combo to handle duplicate RunNumbers
        const itemValue = serialNumber ? `${runNumber}-${serialNumber}` : runNumber?.toString();
        return itemValue === selectedFilterValue;
      });
    }
    return wellList;
  }

  sortTableData(params: NzTableQueryParams, surveyType: string): void {
    const { sort } = params;
    const currentSort = sort.find(item => item.value !== null);
    this.sortName = (currentSort && currentSort.key) || null;
    this.sortValue = (currentSort && currentSort.value) || null;
    
    // Save sort state to localStorage if persistSortOrder is enabled (matching WPF behavior)
    if (this._internalUserCommonService.persistSortOrder) {
      const sortState = {
        column: this.sortName,
        direction: this.sortValue,
        surveyType: surveyType
      };
      localStorage.setItem('originals_sortState', JSON.stringify(sortState));
    }
    
    switch (surveyType) {
      case 'filteredRawSurvey':
        this.applyFilters();
        break;
      case 'uploadedRawSurvey':
        this.sortDataArray(this.uploadedRawSurveyFromFile);
        break;
      case 'filteredImportSurvey':
        this.sortDataArray(this.filteredImportSurveyArr);
        break;
      default:
        break;
    }
  }

  sortDataArray(surveyDataArray: any[]): void {
    if (typeof this.sortName === 'string' && this.sortName.trim() !== '') {
      surveyDataArray.sort((a, b) => {
        const valueA = a[this.sortName];
        const valueB = b[this.sortName];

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
    }
  }

  sortListBasedOnLastEditedTime(): void {
    this.filteredRawSurveyArr.sort((a, b) => {
      const timeA = new Date(a.LastEditedTime).getTime();
      const timeB = new Date(b.LastEditedTime).getTime();
      return timeB - timeA;
    });
  }

  processSurvey() {
    const selectedSurveys: any[] = this.selectedRawSurveysData.map(item => ({
      Id: item.Id,
      Depth: item.Depth,
      DateTime: item.DateTime,
    }));
    const uniqueSelectedSurveys = selectedSurveys.filter(
      (survey, index, self) => index === self.findIndex(s => s.Id === survey.Id)
    );
    let processingPayload: ProcessingPayload = new ProcessingPayload();
    processingPayload.compressedwell =
      this._internalUserCommonService.getCompressSelectedWellData();
    processingPayload.rawSurveys = uniqueSelectedSurveys;
    processingPayload.IsAutoProcessEnabled = true;
    processingPayload.processingOptions = {
      isProcessMSA: true,
      runASA: false,
      processingCaller: 1,
    };
    processingPayload.WellId = this._internalUserCommonService.selectedWellDataForInternalUser.Id;

    loadingServiceShow(1, 'addwellbtn', true, 'Processing Surveys Press Esc key to cancel');

    this.processingSubscription = this._communicationService
      .processRawSurveys(processingPayload)
      .pipe(takeUntil(this.destroy$))
      .subscribe(
        response => {
          loadingServiceHide('addwellbtn');
          const updateWell: Well = this._internalUserCommonService.parseCompressedData(
            response.Data
          );
          this._internalUserCommonService.selectedWellDataForInternalUser = updateWell;
          this._internalUserCommonService.updateWellData(
            this._internalUserCommonService.selectedWellDataForInternalUser,
            this._internalUserCommonService.selectedWellDataForInternalUser.Id
          );
          this._internalUserCommonService.wellModifiedStatus(
            this._internalUserCommonService.selectedWellDataForInternalUser.Id,
            true
          );
          this._notification.success('', 'Surveys Processed Successfully', {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 2000,
          });

          // Scroll to bottom after processing if enabled
          if (this._internalUserCommonService.scrollToBottomEnabled.value) {
            this.scrollToBottom();
          }
        },
        err => {
          loadingServiceHide('addwellbtn');
          this._internalUserCommonService.errorHandeling(err);
        }
      );

    document.addEventListener('keydown', this.boundHandleEscKey);
  }

  handleEscKey(event: KeyboardEvent) {
    if (event.key === 'Escape' && this.processingSubscription) {
      this.cancelSurveyProcessing();
    }
  }

  cancelSurveyProcessing() {
    if (this.processingSubscription) {
      this.processingSubscription.unsubscribe();
      this.processingSubscription = null;

      loadingServiceHide('addwellbtn');

      document.removeEventListener('keydown', this.boundHandleEscKey);

      this._notification.warning('', 'Process survey is cancelled', {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 2000,
      });
    }
  }

  async copySurveys(withPrecision: boolean) {
    const visibleHeaders = this.originalsHeadersArr.filter(header => header.Visible);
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
          return this[enumType][value] || '';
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
            console.error(`Error converting ${variable}:`, error);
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
        this._notification.success('', 'Originals Surveys copied to clipboard', {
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

  // Copy surveys from Upload From File modal
  async copySurveysFromUploadFile(): Promise<void> {
    if (this.selectedRawSurveysDataForUploadFromFile.length === 0) {
      this._notification.warning('Warning', 'No surveys selected to copy');
      return;
    }

    const visibleHeaders = this._originalsHeaderService.headersForSurveyUploadFromFile.filter(header => header.Visible);
    const currentUnitSystem = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem;
    const isMetric = currentUnitSystem === 1;

    // Build header row with units
    const headerRow = visibleHeaders
      .map(header => {
        let unitName = header.UnitName;
        if (header.RequiresUnitConversion) {
          unitName = this.getUnitLabel(header);
        }
        const nameWithUnit = unitName
          ? `${header.FriendlyName} (${unitName})`
          : header.FriendlyName;
        return nameWithUnit;
      })
      .join('\t');

    // Process each survey
    const clipboardDataPromises = this.selectedRawSurveysDataForUploadFromFile.map(async (rawSurvey) => {
      const rowPromises = visibleHeaders.map(async (header) => {
        const variable = header.Variable;
        const enumType = header.EnumName;
        const formatType = header.FormatType;
        const IsDateFormat = header.IsDateFormat;
        const requiresUnitConversion = header.RequiresUnitConversion;

        const keys = variable.split('.');
        let value: any = rawSurvey;

        for (const key of keys) {
          if (key == 'RunNumber') {
            let run = this._internalUserCommonService.selectedWellDataForInternalUser?.Runs.find(x => x.Id == rawSurvey.RunId);
            value = run?.RunNumber ?? '';
            break;
          }
          value = value[key];
        }

        if (value === null || value === undefined) return '';
        if (enumType) return this[enumType][value] || '';
        if (IsDateFormat) return this._internalUserCommonService.formatDateToDDMMMYY(value) || '';

        if (requiresUnitConversion && typeof value === 'number' && isMetric) {
          try {
            const convertedValue = await this._unitsHandlingService.getVariableInfo(value, variable, 'English', 'Metric').toPromise();
            if (convertedValue !== null && convertedValue !== undefined) value = convertedValue;
          } catch (error) {
            console.error(`Error converting ${variable}:`, error);
          }
        }

        if (formatType !== undefined && typeof value === 'number') {
          if (requiresUnitConversion) {
            return this._unitsHandlingService.formatNumberNoCommas(value, currentUnitSystem, formatType, header.FriendlyName);
          }
          return this.formatFixed(value, formatType);
        }

        return value;
      });

      const rowValues = await Promise.all(rowPromises);
      return rowValues.join('\t');
    });

    const clipboardDataRows = await Promise.all(clipboardDataPromises);
    const dataWithHeaders = `${headerRow}\n${clipboardDataRows.join('\n')}`;

    navigator.clipboard.writeText(dataWithHeaders)
      .then(() => {
        this._notification.success('', 'Surveys copied to clipboard', {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
        this.hideAllMenu();
      })
      .catch(() => {
        this._notification.error('', 'Failed to copy to clipboard', {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
      });
  }

  deleteSurveys() {
    const selectedWell = this._internalUserCommonService.selectedWellDataForInternalUser;
    const wellName = selectedWell?.Name || 'this well';
    const hasOverlap = {
      IFR1: this._wellValidationService.isWayPointOverlap(selectedWell, MxSWaypointTypeEnum.IFR1),
      MFM: this._wellValidationService.isWayPointOverlap(selectedWell, MxSWaypointTypeEnum.MFM)
    };

    const validationType = hasOverlap.IFR1 ? 'IFR1' : hasOverlap.MFM ? 'MFM' : null;

    if (validationType) {
      const validationMessage = `The surveys cannot be deleted as the well ${wellName} has the following validation errors:\n\nWell cannot be saved as there are overlapping ${validationType} waypoints.`;
      this.getUserConfirmStatusforOriginal('MaxSurvey', validationMessage, 'OK', '')
        .pipe(takeUntil(this.destroy$))
        .subscribe(
        () => { }
      );
      return;
    }

    this.getUserConfirmStatusforOriginal(
      'MaxSurvey',
      'The deletion of surveys will be automatically saved to the server along with other pending changes. Are you sure you want to delete survey(s)?',
      'Yes',
      'No'
    )
      .pipe(takeUntil(this.destroy$))
      .subscribe((confirmStatus: boolean) => {
      if (confirmStatus) {
        this.deletedSurveys = this.selectedRawSurveysData.map(survey => survey.Depth);
        this.selectedRawSurveysData.forEach(survey => {
          this.permanentlyDeletedSurveys.add(survey.Depth);
        });

        this.filteredRawSurveyArr = this.filteredRawSurveyArr.filter(filteredSurvey => {
          return !this.selectedRawSurveysData.some(
            selectedSurvey => selectedSurvey?.Id === filteredSurvey.Id
          );
        });
        this._internalUserCommonService.selectedWellAllRawSurveys =
          this._internalUserCommonService.selectedWellAllRawSurveys.filter(rawSurvey => {
            return !this.selectedRawSurveysData.some(
              selectedSurvey => selectedSurvey?.Id === rawSurvey.Id
            );
          });
        const updatedRuns =
          this._internalUserCommonService.selectedWellDataForInternalUser.Runs.map(run => {
            const updatedRawSurveys = run.RawSurveys.filter(rawSurvey => {
              return !this.selectedRawSurveysData.some(
                selectedSurvey => selectedSurvey?.Id === rawSurvey.Id
              );
            });
            const updatedShortSurveys = run.ShortSurveys.filter(shortSurvey => {
              return !this.selectedRawSurveysData.some(
                selectedSurvey => selectedSurvey?.Id === shortSurvey.Id
              );
            });
            return {
              ...run,
              RawSurveys: updatedRawSurveys,
              ShortSurveys: updatedShortSurveys,
            };
          });
        this._internalUserCommonService.selectedWellDataForInternalUser = {
          ...this._internalUserCommonService.selectedWellDataForInternalUser,
          Runs: updatedRuns,
        };
        this.cdr.detectChanges();
        this.getUserConfirmStatusforOriginal(
          'MaxSurvey',
          'Survey(s) deleted successfully.',
          'OK',
          ''
        )
          .pipe(takeUntil(this.destroy$))
          .subscribe(() => {
          // Store the minimum depth of deleted surveys BEFORE saving
          const minDeletedDepth = Math.min(...this.selectedRawSurveysData.map(s => s.Depth));
          
          // Flag IFS reprocess for deleted surveys - collect distinct RunNumbers, sort descending, take first RunId
          const distinctRuns = new Map<string, string>();
          for (const s of this.selectedRawSurveysData) {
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

          this._internalUserCommonService.saveWell();
          this._internalUserCommonService.isSurveyUpdated
            .pipe(
              take(1), // Only take the first emission to prevent infinite loop
              takeUntil(this.destroy$)
            )
            .subscribe(() => {
              // WPF Logic: Only process surveys at or after the minimum deleted depth
              // allSurveys.SkipWhile(x => x.CorrectedSurvey.Depth < selectedRawSurveys.FirstOrDefault()?.Depth)
              const allSurveys = this._internalUserCommonService.selectedWellDataForInternalUser.AllRawSurveys || [];
              
              const surveysToProcess = allSurveys.filter(rawSurvey => 
                rawSurvey.CorrectedSurvey && rawSurvey.CorrectedSurvey.Depth >= minDeletedDepth
              );

              const selectedSurveys: any[] = surveysToProcess.map(item => ({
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
                    this._internalUserCommonService.selectedWellDataForInternalUser = updateWell;
                    this._internalUserCommonService.updateWellData(updateWell, updateWell.Id);

                    // Update LastEditedBy only after successful processing
                    const currentUserEmail = this._commonService.userInfo?.email;
                    const currentTime = new Date();
                    const selectedSurveyIds = uniqueSelectedSurveys.map(survey => survey.Id);

                    // Update AllRawSurveys
                    this._internalUserCommonService.selectedWellDataForInternalUser.AllRawSurveys?.forEach(rawSurvey => {
                      if (rawSurvey.CorrectedSurvey && selectedSurveyIds.includes(rawSurvey.CorrectedSurvey.Id)) {
                        rawSurvey.LastEditedBy = currentUserEmail;
                        rawSurvey.LastEditedTime = currentTime;
                        rawSurvey.CorrectedSurvey.LastEditedBy = currentUserEmail;
                        rawSurvey.CorrectedSurvey.LastEditedTime = currentTime;
                        rawSurvey.CorrectedSurvey.TypeEditedBy = currentUserEmail;
                      }
                    });

                    //this._internalUserCommonService.wellModifiedStatus(updateWell.Id, true);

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

            });
        });
      }
    });
  }

  private readonly MAX_CACHED_HEADER_WELLS = 10;

  async getOriginalHeaders(): Promise<void> {
    const wellName = this._internalUserCommonService.selectedWellDataForInternalUser.Name;
    const wellId = this._internalUserCommonService.selectedWellDataForInternalUser.Id;
    const storageKey = 'originalsSurveysHeadersArray';
    const storedArray = localStorage.getItem(storageKey);
    let headersArray = storedArray ? JSON.parse(storedArray) : [];
    const existingIndex = headersArray.findIndex(item => item.wellId === wellId);
    
    if (existingIndex > -1) {
      this.processOriginalHeaders(headersArray[existingIndex].headers);
    } else {
      const data: any = await firstValueFrom(
        this._communicationService.getOriginalsSurveysHeaders()
      );
      this.processOriginalHeaders(data);
      headersArray.push({
        wellId: wellId,
        wellName: wellName,
        headers: data,
      });
      while (headersArray.length > this.MAX_CACHED_HEADER_WELLS) headersArray.shift();
      try { localStorage.setItem(storageKey, JSON.stringify(headersArray)); } catch (e) { console.warn('[localStorage] originalsSurveysHeadersArray write failed:', e); }
    }
    
    // After headers are set, check if we have DB state for this well.
    // If we do, signal the service to re-apply it (overrides any defaults).
    if (wellId != null) {
      this._userStateService.reapplyWellState(String(wellId));
    }
  }

  private processOriginalHeaders(data: any) {
    const unitSystem = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem;
    this.originalsHeadersArr = data.sort((a, b) => a.Order - b.Order);
    this.originalsHeadersArrTempArr = _.cloneDeep(data);
    this.originalsHeadersArrDefaultArr = _.cloneDeep(data);
    this.usersList = [];
    this.usersTempList = [];
    this.originalsHeadersArr.forEach(element => {
      if (!this.usersList.find(user => user.key === element.FriendlyName)) {
        this.usersList.push({
          key: element.FriendlyName,
          title: element.FriendlyName,
          direction: element.Visible ? 'right' : 'left',
        });
      }
      if (!this.usersTempList.find(user => user.key === element.FriendlyName)) {
        this.usersTempList.push({
          key: element.FriendlyName,
          title: element.FriendlyName,
          direction: element.Visible ? 'right' : 'left',
        });
      }
    });
    // NOTE: No reload() here - reapplyWellState() will handle state restoration after registration
  }

  defaultColumnOptions() {
    this.getUserConfirmStatus(
      'Reset To Default Column',
      'Yes',
      'No',
      'Are you sure you want to reset to ‘Default’ columns?'
    ).subscribe((confirmStatus: boolean) => {
      if (confirmStatus) {
        this.originalsHeadersArrTempArr = _.cloneDeep(this.originalsHeadersArrDefaultArr);
        const allHeaders = this.originalsHeadersArrDefaultArr
          .filter(header => header.Variable !== 'SerialNumber')
          .map(header => ({
            key: header.FriendlyName,
            title: header.FriendlyName,
            direction: header.Visible ? 'right' : 'left',
          }));
        const rightItems = allHeaders.filter(h => h.direction === 'right');
        const leftItems = allHeaders.filter(h => h.direction === 'left');
        leftItems.sort((a, b) => a.title.localeCompare(b.title));
        this.usersList = [...leftItems, ...rightItems];
        this.checkMainTransferListModified();
        this.cdr.detectChanges();
      }
    });
  }

  onSettingsColumns() {
    const rightItems = this.originalsHeadersArr
      .filter(h => h.Visible)
      .map(header => ({ key: header.FriendlyName, title: header.FriendlyName, direction: 'right' as any }));
    const leftItems = this.originalsHeadersArr
      .filter(h => !h.Visible)
      .map(header => ({ key: header.FriendlyName, title: header.FriendlyName, direction: 'left' as any }))
      .sort((a, b) => a.title.localeCompare(b.title));
    this.usersList = [...leftItems, ...rightItems];
    this.originalsHeadersArrTempArr = _.cloneDeep(this.originalsHeadersArr);
    this.isonColumnOptionVissible = true;
  }

  change(transferredList: TransferChange): void {
    this.isTransferChanged = true;
    const movedTitles = new Set(transferredList.list.map((item: TransferItem) => item['title']));
    const existingRightItems = this.usersList.filter(
      i => (i as any).direction === 'right' && !movedTitles.has(i['title'])
    );
    transferredList.list.forEach((item: TransferItem) => {
      const index = this.usersList.findIndex(x => x['title'] === item['title']);
      if (index > -1) {
        (this.usersList[index] as any).direction = transferredList.to === 'right' ? 'right' : 'left';
      }
    });
    const leftItems = this.usersList.filter(i => (i as any).direction === 'left');
    leftItems.sort((a, b) => a.title.localeCompare(b.title));
    if (transferredList.to === 'right') {
      const newlyAdded = this.usersList.filter(i => (i as any).direction === 'right' && movedTitles.has(i['title']));
      this.usersList = [...leftItems, ...existingRightItems, ...newlyAdded];
    } else {
      this.usersList = [...leftItems, ...existingRightItems];
    }
    this.checkMainTransferListModified();
  }

  checkMainTransferListModified(): void {
    const isModified = this.originalsHeadersArrDefaultArr.some(original => {
      const listItem = this.usersList.find(h => h['key'] === original.FriendlyName);
      return listItem && ((listItem as any).direction === 'right') !== original.Visible;
    });
    this.isMainTransferListModified.set(isModified);
  }

  get exactlyOneSelectedRightItem(): boolean {
    const selected = this.usersList.filter(i => (i as any).direction === 'right' && (i as any).checked);
    return selected.length === 1;
  }

  moveUp(): void {
    const rightItems = this.usersList.filter(i => (i as any).direction === 'right');
    const selected = rightItems.filter(i => (i as any).checked);
    if (selected.length !== 1) return;
    const idx = rightItems.findIndex(i => i['title'] === selected[0]['title']);
    if (idx <= 0) return;
    [rightItems[idx - 1], rightItems[idx]] = [rightItems[idx], rightItems[idx - 1]];
    const leftItems = this.usersList.filter(i => (i as any).direction === 'left');
    this.usersList = [...leftItems, ...rightItems];
    this.isTransferChanged = true;
  }

  moveDown(): void {
    const rightItems = this.usersList.filter(i => (i as any).direction === 'right');
    const selected = rightItems.filter(i => (i as any).checked);
    if (selected.length !== 1) return;
    const idx = rightItems.findIndex(i => i['title'] === selected[0]['title']);
    if (idx >= rightItems.length - 1) return;
    [rightItems[idx + 1], rightItems[idx]] = [rightItems[idx], rightItems[idx + 1]];
    const leftItems = this.usersList.filter(i => (i as any).direction === 'left');
    this.usersList = [...leftItems, ...rightItems];
    this.isTransferChanged = true;
  }

  onSubmitColumOptions() {
    const wellId = this._internalUserCommonService.selectedWellDataForInternalUser.Id;
    const storageKey = 'originalsSurveysHeadersArray';
    const storedArray = localStorage.getItem(storageKey);
    let headersArray = storedArray ? JSON.parse(storedArray) : [];

    // Rebuild main array preserving order from transfer list
    const rightTransferItems = this.usersList.filter(i => (i as any).direction === 'right');
    if (rightTransferItems.length === 0) {
      this._modalService.confirm({
        nzTitle: 'MaxSurvey',
        nzContent: 'Choose at least one column.',
        nzOkText: 'OK',
        nzCancelText: null,
        nzIconType: 'exclamation-circle'
      });
      return;
    }
    const leftTransferItems = this.usersList.filter(i => (i as any).direction === 'left');
    const reorderedHeaders: any[] = [];
    rightTransferItems.forEach(item => {
      const h = this.originalsHeadersArr.find(hdr => hdr.FriendlyName === item['key']);
      if (h) reorderedHeaders.push({ ...h, Visible: true });
    });
    leftTransferItems.forEach(item => {
      const h = this.originalsHeadersArr.find(hdr => hdr.FriendlyName === item['key']);
      if (h) reorderedHeaders.push({ ...h, Visible: false });
    });
    this.originalsHeadersArr = reorderedHeaders;

    // Update localStorage
    const index = headersArray.findIndex(item => item.wellId === wellId);
    if (index > -1) {
      headersArray[index].headers = _.cloneDeep(this.originalsHeadersArr);
    } else {
      headersArray.push({
        wellId: wellId,
        wellName: this._internalUserCommonService.selectedWellDataForInternalUser.Name,
        headers: _.cloneDeep(this.originalsHeadersArr),
      });
    }
    while (headersArray.length > this.MAX_CACHED_HEADER_WELLS) headersArray.shift();
    try { localStorage.setItem(storageKey, JSON.stringify(headersArray)); } catch (e) { console.warn('[localStorage] originalsSurveysHeadersArray write failed:', e); }

    // Sync temp array and transfer list
    this.originalsHeadersArrTempArr = _.cloneDeep(this.originalsHeadersArr);
    this.usersList = this.originalsHeadersArr.map(header => ({
      key: header.FriendlyName,
      title: header.FriendlyName,
      direction: header.Visible ? 'right' : 'left',
    }));
    this.showSearch = false;
    this.isonColumnOptionVissible = false;
    this.isTransferChanged = false;
    
    // Save column visibility settings to user state
    this.userStateManager?.save();
  }

  onSearchToggleChange(value: boolean): void {
    if (!value) {
      this.usersList = _.cloneDeep(this.usersTempList);
    }
  }

  onColumnOptionCancel() {
    this.originalsHeadersArrTempArr = _.cloneDeep(this.originalsHeadersArr);
    this.usersList = this.originalsHeadersArr.map(header => ({
      key: header.FriendlyName,
      title: header.FriendlyName,
      direction: header.Visible ? 'right' : 'left',
    }));
    this.showSearch = false;
    this.isonColumnOptionVissible = false;
    this.checkMainTransferListModified();
  }

  public importGridColumnModal() {
    this.importGridHeadersArrTempArr = _.cloneDeep(this.filteredHeadersArr);
    const uniqueHeaders = new Map();
    this.importheaderList = [...this.filteredHeadersArr];

    this.filteredHeadersArr.forEach(element => {
      if (!uniqueHeaders.has(element.FriendlyName)) {
        const newHeader = {
          key: element.FriendlyName,
          title: element.FriendlyName,
          direction: element.Visible ? 'right' : 'left',
        };
        uniqueHeaders.set(element.FriendlyName, newHeader);
      }
    });

    this.importheaderList = Array.from(uniqueHeaders.values());
    this.importGridHeaderMenu = true;
  }

  public onCancelImportGridColumnOption() {
    this.importGridHeaderMenu = false;
    this.importheaderList = this.filteredHeadersArr.map(header => ({
      key: header.FriendlyName,
      title: header.FriendlyName,
      direction: header.Visible ? 'right' : 'left',
    }));
    this.checkImportGridTransferListModified();
    this.cdr.detectChanges();
  }

  onChangeImport(transferredList: TransferChange): void {
    this.isTransferChanged = transferredList.to.length > 0 || transferredList.from.length > 0;

    transferredList.list.forEach((item: TransferItem) => {
      const index = this.importheaderList.findIndex(x => x.key === item.title);
      if (index > -1) {
        this.importheaderList[index].direction = transferredList.to === 'right' ? 'right' : 'left';
      }
    });

    this.checkImportGridTransferListModified();
  }

  checkImportGridTransferListModified(): void {
    // Check if any direction is different between the default and current import header list
    const isModified = this.importGridHeadersDefaultArr.some((original, index) => {
      const current = this.importheaderList.find(h => h.key === original.FriendlyName);
      const expectedDirection = original.Visible ? 'right' : 'left';
      return current && current.direction !== expectedDirection;
    });
    this.isImportGridTransferListModified.set(isModified);
  }

  public defaultImportGridColumnOptions() {
    this.getUserConfirmStatus(
      'Are you sure to reset to default columns?',
      'Yes',
      'No',
      ''
    )
      .pipe(takeUntil(this.destroy$))
      .subscribe((confirmStatus: boolean) => {
      if (confirmStatus) {
        this.importheaderList = this.importGridHeadersDefaultArr.map(header => ({
          key: header.FriendlyName,
          title: header.FriendlyName || 'Unknown Title',
          direction: header.Visible ? 'right' : 'left',
        }));
        this.importheaderList.sort((a, b) => a.title.localeCompare(b.title));
        this.checkImportGridTransferListModified();
      }
    });
  }

  public onSubmitImportGridColumOptions() {
    // Update filteredHeadersArr based on importheaderList using Map
    const headerMap = new Map(this.importheaderList.map(h => [h.title, h.direction === 'right']));

    this.filteredHeadersArr = this.filteredHeadersArr.map(header => ({
      ...header,
      Visible: headerMap.get(header.FriendlyName) ?? header.Visible
    }));

    // Sync temp array
    this.importGridHeadersArrTempArr = _.cloneDeep(this.filteredHeadersArr);

    // Regenerate import header list
    this.importheaderList = this.filteredHeadersArr.map(header => ({
      key: header.FriendlyName,
      title: header.FriendlyName,
      direction: header.Visible ? 'right' : 'left',
    }));

    this.isTransferChanged = false;
    this.importGridHeaderMenu = false;
    this.cdr.detectChanges();
  }

  filterOption = (inputValue: string, item: any) => {
    return item.title.toLowerCase().indexOf(inputValue.toLowerCase()) > -1;
  };

  drop(event: CdkDragDrop<string[]>) {
    const visible = this.originalsHeadersArr.filter(h => h.Visible);
    const prev = this.originalsHeadersArr.indexOf(visible[event.previousIndex]);
    const curr = this.originalsHeadersArr.indexOf(visible[event.currentIndex]);
    moveItemInArray(this.originalsHeadersArr, prev, curr);
    this.saveHeadersToStorage();
    this.cdr.detectChanges();
  }

  private saveHeadersToStorage() {
    try {
      const wellId = this._internalUserCommonService.selectedWellDataForInternalUser.Id;
      const storageKey = 'originalsSurveysHeadersArray';
      const stored = localStorage.getItem(storageKey);
      const arr = stored ? JSON.parse(stored) : [];
      const idx = arr.findIndex(item => item.wellId === wellId);
      const headers = _.cloneDeep(this.originalsHeadersArr);
      if (idx > -1) arr[idx].headers = headers;
      else arr.push({ wellId, wellName: this._internalUserCommonService.selectedWellDataForInternalUser.Name, headers });
      while (arr.length > this.MAX_CACHED_HEADER_WELLS) arr.shift();
      localStorage.setItem(storageKey, JSON.stringify(arr));
    } catch (e) { console.warn('[localStorage] originalsSurveysHeadersArray write failed:', e); }
    this.originalsHeadersArrTempArr = _.cloneDeep(this.originalsHeadersArr);
  }

  dropUploadFromFile(event: CdkDragDrop<string[]>) {
    const visible = this._originalsHeaderService.headersForSurveyUploadFromFile.filter(h => h.Visible);
    const prev = this._originalsHeaderService.headersForSurveyUploadFromFile.indexOf(visible[event.previousIndex]);
    const curr = this._originalsHeaderService.headersForSurveyUploadFromFile.indexOf(visible[event.currentIndex]);
    moveItemInArray(this._originalsHeaderService.headersForSurveyUploadFromFile, prev, curr);
    this.cdr.detectChanges();
  }

  dropImportDatagrid(event: CdkDragDrop<string[]>) {
    const visible = this.filteredHeadersArr.filter(h => h.Visible);
    const prev = this.filteredHeadersArr.indexOf(visible[event.previousIndex]);
    const curr = this.filteredHeadersArr.indexOf(visible[event.currentIndex]);
    moveItemInArray(this.filteredHeadersArr, prev, curr);
    this.cdr.detectChanges();
  }

  isShortSurvey(rawSurvey: RawSurvey): boolean {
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
  filterByRun(): void {
    // Sync run filter selection with other tabs (surveys)
    this._internalUserCommonService.sharedSelectedRunNumber = this.selectedRunNumber;
    // Apply all filters together (category + run)
    // Save filter state to database
    this.userStateManager?.save();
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

  filterByCategory(): void {
    const selectedCategoryType = this.selectedOriginalCategory;
    const { AllShortSurveys, AllRawSurveys } =
      this._internalUserCommonService.selectedWellDataForInternalUser;
    let surveys;

    if (selectedCategoryType === MxSCategory.Short) {
      surveys = AllShortSurveys || [];
      // Mark all surveys from AllShortSurveys as short surveys for PumpStatus logic
      surveys.forEach(survey => {
        survey._isFromShortSurveys = true;
      });
    } else if (selectedCategoryType === MxSCategory.Full) {
      surveys = AllRawSurveys || [];
    } else {
      // Mark surveys from AllShortSurveys when combining both
      const shortSurveys = (AllShortSurveys || []).map(survey => {
        survey._isFromShortSurveys = true;
        return survey;
      });
      surveys = [...(AllRawSurveys || []), ...shortSurveys];
    }
    // Apply filters for undefined surveys
    // this.filteredRawSurveyArr = surveys.filter(
    //   survey => survey.CorrectedSurvey !== undefined && survey.CorrectedSurvey !== null
    // );
    this.filteredRawSurveyArr = surveys;
    
    // Save filter state when category changes
    this.userStateManager?.save();

    // Mark surveys as new or existing for "New" column display (matches WPF behavior)
    this.markSurveysAsNewOrExisting(this.filteredRawSurveyArr);

    // Apply run filter to category-filtered data
    this.filteredRawSurveyArr = this.filterByRunNumber(this.filteredRawSurveyArr, this.selectedRunNumber);

    // Sort by Depth (primary) and DateTime (secondary) - matching WPF behavior
    this.filteredRawSurveyArr.sort((a, b) => {
      if (a.Depth !== b.Depth) {
        return a.Depth - b.Depth;
      }
      return new Date(a.DateTime).getTime() - new Date(b.DateTime).getTime();
    });
    
    // Scroll to bottom if enabled
    if (this._internalUserCommonService.scrollToBottomEnabled.value && this.filteredRawSurveyArr?.length > 0) {
      this.scrollToBottom();
    }
  }

  onClickImportTemplate() {
    if (this.isSkipPreviewEnabled) {
      let payload: any = {
        IsExcelImport: false,
        AutoProcessSurvey: false,
        CompressedWell: '',
        TemplateId: '',
        ImportGridData: false,
      };
      payload.CompressedWell = this._internalUserCommonService.getCompressSelectedWellData();
      payload.AutoProcessSurvey = this.isAutoProcessEnabled;
      payload.TemplateId = this._originalsHeaderService.selectedImportTemplate;
      this._communicationService.importRawSurveySkipPreview(payload)
        .pipe(takeUntil(this.destroy$))
        .subscribe(
        (data: any) => {
          if (data.Success) {
            this.updateExcelData(data);
          }
        },
        err => {
          this._internalUserCommonService.errorHandeling(err);
        }
      );
    } else {
      this.isImportTemplateVissibleforInternalUser = true;
    }
    this.getTemplateNameFromId();
  }

  onImportTemplateForInternalUser() {
    this.isImportTemplateVissibleforInternalUser = false;
  }

  // upload excel //
  public uploadedModalDataCancel(): void {
    this.uploadedResultsLog = '';
    this.isImportTemplateVissibleforInternalUser = false;
    this.uploadedResultData.ImportGridData.Rows = [];
    this.uploadedResultData.ImportGridData.Columns = [];
    this.previouslySelFile = '';
  }

  public submitUploadedModalData(wellId, uploadedData) {
    this.selectedIndex = 0;
    this.uploadedResultsLog = '';
    this.isImportTemplateVissibleforInternalUser = false;
    uploadedData.ImportGridData.Rows = uploadedData.ImportGridData.Rows.filter(
      obj => obj.Values[0].Value
    );
    let payload: ImportRawSurveyProcessRequest = {
      IsExcelImport: false,
      AutoProcessSurvey: false,
      CompressedWell: '',
      ImportSurveyResult: {
        ShowPreview: false,
        ImportGridData: {},
        ResultsGridData: {},
      },
    };
    const savedCategory = this.selectedOriginalCategory;
    payload.CompressedWell = this._internalUserCommonService.getCompressSelectedWellData();
    payload.AutoProcessSurvey = this.isAutoProcessEnabled;
    payload.ImportSurveyResult.ImportGridData = uploadedData.ImportGridData;
    this._communicationService.submitParseImportSurveysFromExcel(payload)
      .pipe(takeUntil(this.destroy$))
      .subscribe(
      data => {
        if (data.Success) {
          this.updateExcelData(data);
          this.selectedOriginalCategory = savedCategory;
          this.filterByCategory();
          this._internalUserCommonService.wellModifiedStatus(
            this._internalUserCommonService.selectedWellDataForInternalUser.Id,
            true
          );
        }
      },
      err => {
        this._internalUserCommonService.errorHandeling(err);
      }
    );
    this.uploadedResultData.ImportGridData.Rows = [];
    this.uploadedResultData.ImportGridData.Columns = [];
  }

  public submitUploadedModalDataForUploadSurveyFromFile() {
    let payload: any = {
      CompressedWell: '',
      selectedRawSurveys: [],
      selectedRun: '',
      AutoProcessSurvey: false,
    };
    
    // Validation checks - show notifications like InSite does
    if (this.uploadedRawSurveyFromFile.length === 0) {
      this._notification.warning('Warning', 'No surveys loaded from file. Please browse and select a file.');
      return;
    }
    
    if (this.selectedRawSurveysDataForUploadFromFile.length === 0) {
      this._notification.warning('Warning', 'Please select at least one survey to import');
      return;
    }
    
    const totalSelected = this.selectedRawSurveysDataForUploadFromFile.length;
    
    // Filter out surveys that already exist (SurveyStatus === 'No')
    const newSurveysToImport = this.selectedRawSurveysDataForUploadFromFile.filter(
      survey => (survey as any).SurveyStatus === 'Yes'
    );
    const skippedCount = totalSelected - newSurveysToImport.length;
    
    // If no new surveys to import
    if (newSurveysToImport.length === 0) {
      this.uploadedResultsLog = `Selected ${totalSelected} survey(s), skipping ${skippedCount} survey(s).\nNo new surveys to import.`;
      this.cdr.markForCheck();
      return;
    }
    
    // Update log to show what will be imported
    if (skippedCount === 0) {
      this.uploadedResultsLog = `Selected ${totalSelected} survey(s).\nFinished insert surveys ${newSurveysToImport.length} rows.`;
    } else {
      this.uploadedResultsLog = `Selected ${totalSelected} survey(s), skipping ${skippedCount} survey(s).\nFinished insert surveys ${newSurveysToImport.length} rows.`;
    }
    this.cdr.markForCheck();
    
    this.previouslyImportedSurveys.push(...newSurveysToImport);
    payload.CompressedWell = this._internalUserCommonService.getCompressSelectedWellData();
    
    // Get the selected run's serial number
    const selectedRun = this._internalUserCommonService.selectedWellDataForInternalUser?.Runs?.find(
      r => r.RunNumber === this.selectedRunForImportFromFile
    );
    const serialNumber = selectedRun?.SerialNumber || '';
    

    
    // Convert to backend-compatible format and add serial number (only new surveys)
    payload.selectedRawSurveys = newSurveysToImport.map(survey => ({
      ...this.convertToTempSurvey(survey),
      SerialNumber: serialNumber
    }));
    payload.selectedRun = this.selectedRunForImportFromFile;
    payload.IsAutoProcessed = this.isAutoProcessEnabled;

    loadingServiceShow(1, 'addwellbtn', true, 'Importing Surveys', 'Press Esc key to cancel');

    let importSubscription: Subscription | null = null;

    const escKeyListener = (event: KeyboardEvent) => {
      if (event.key === 'Escape') {
        if (importSubscription) {
          importSubscription.unsubscribe();
          importSubscription = null;
        }
        this.isImportSurveyFromFileModalVisible = false;
        this.uploadedRawSurveyFromFile = [];
        loadingServiceHide('addwellbtn');
        this._notification.warning('Survey Import', 'The survey import process has been canceled.');
        window.removeEventListener('keydown', escKeyListener);
      }
    };
    window.addEventListener('keydown', escKeyListener);

    importSubscription = this._communicationService.submitImportSurveysFromFile(payload)
      .pipe(takeUntil(this.destroy$))
      .subscribe(
      data => {
        window.removeEventListener('keydown', escKeyListener);
        loadingServiceHide('addwellbtn');
        if (data.Success) {
          this.updateExcelData(data);
          this._internalUserCommonService.wellModifiedStatus(
            this._internalUserCommonService.selectedWellDataForInternalUser.Id,
            true
          );
          this.isFileUploaded = true;
        }
      },
      err => {
        window.removeEventListener('keydown', escKeyListener);
        this._internalUserCommonService.errorHandeling(err);
      }
    );
    
    // Only close modal if no surveys were skipped (matches InSite pattern)
    if (skippedCount === 0) {
      this.isImportSurveyFromFileModalVisible = false;
      this.uploadedRawSurveyFromFile = [];
      this.selectedRawSurveysDataForUploadFromFile = [];
    }
  }

  private convertToTempSurvey(survey: any): any {
    // Convert our parsed survey object to the backend TempSurveys format
    // Send null for missing values since backend now has nullable properties
    return {
      AzimuthType: survey.AzimuthType || 0,
      Bx: survey.Bx ?? null,
      By: survey.By ?? null,
      Bz: survey.Bz ?? null,
      DateTime: survey.DateTime || '01-Jan-70 00:00:00',
      Depth: survey.Depth || 0,
      Gx: survey.Gx ?? null,
      Gy: survey.Gy ?? null,
      Gz: survey.Gz ?? null,
      // Add the missing properties from PMD/PMS/SV files
      MWDInclination: survey.MWDInclination ?? null,
      MWDShortCollar: survey.MWDShortCollar ?? null,
      BvMeasured: survey.BvMeasured ?? null,
      BhMeasured: survey.BhMeasured ?? null,
      SurveyStatus: survey.SurveyStatus || 'Yes',
      ImportSource: survey.ImportSource || MxSImportFileType.DataGrid,
      SerialNumber: survey.SerialNumber ?? null,
      isSurveyinsite: false
    };
  }

  public uploadSurvey(event, id) {
    let saveWellPayload: any = {};
    saveWellPayload.CompressedWell = this._internalUserCommonService.getCompressSelectedWellData();
    saveWellPayload.ImportTemplateId = this._originalsHeaderService.selectedImportTemplate;
    if (event.target.value == '') {
      return false;
    }
    if (id === undefined) {
      id = this._internalUserCommonService.selectedWellDataForInternalUser.Id;
    }
    let validExts = new Array('.xlsx', '.xls', '.xlsm', '.XLSX', '.XLS', '.XLSM');
    let fileExt = event.target.value;
    fileExt = fileExt.substring(fileExt.lastIndexOf('.'));
    if (validExts.indexOf(fileExt) < 0) {
      this._notification.error(
        '',
        'Invalid file selected, valid files are of ' + validExts.toString() + ' types.',
        {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        }
      );
      event.target.value = '';
      return false;
    } else {
      var files = event.target.files;
      var dataBody = new FormData();
      dataBody.append('saveWellPayload', JSON.stringify(saveWellPayload));

      for (var i = 0; i < files.length; i++) {
        dataBody.append(files[i].name, files[i]);
      }
      loadingServiceShow(1, 'addwellbtn', true, 'Uploading Surveys');
      this._communicationService.parseImportSurveysFromExcel(dataBody)
        .pipe(takeUntil(this.destroy$))
        .subscribe(
        surveyData => {
          loadingServiceHide('addwellbtn');
          if (surveyData.error) {
            this._notification.error('', surveyData.error, {
              nzClass: 'notification-class',
              nzPlacement: 'topRight',
              nzDuration: 2000,
            });
            return;
          } else if (!surveyData.Success) {
            this._notification.error('', surveyData._messages, {
              nzClass: 'notification-class',
              nzPlacement: 'topRight',
              nzDuration: 2000,
            });
            return;
          }
          this.uploadedResultsLog = '';
          this.isUploadedModalDataVisible = true;
          this.uploadedResultData = surveyData.Data;
          let allSelected = true;

          const rowSelectionColumnIndex =
            this.uploadedResultData.ImportGridData.Columns.indexOf('RowSelectionColumn');
          if (rowSelectionColumnIndex !== -1) {
            this.uploadedResultData.ImportGridData.Columns.splice(rowSelectionColumnIndex, 1);
            this.uploadedResultData.ImportGridData.Rows.forEach(row => {
              row.Values.splice(rowSelectionColumnIndex, 1);
            });
          }
          this.uploadedResultData.ImportGridData.Columns.unshift('#');
          this.uploadedResultData.ImportGridData.Rows.forEach(element => {
            if (element.Values[0].Value == 'No' || element.Values[0].Value == null) {
              element.Values.unshift({ Value: false, ToolTip: '', State: 0 });
              this.selectedAllUploadedSurveys = !allSelected;
            } else {
              this.onChangeCheckuploadedSurveyEnableStatus();
              element.Values.unshift({ Value: true, ToolTip: '', State: 0 });
            }
            element.Values.forEach((valueObj, index) => {
              if (valueObj.Value === null || valueObj.Value === undefined) {
                valueObj.Value = '';
              }
            });
          });

          var indexVal = event.target.value.lastIndexOf('\\');
          this.previouslySelFile = event.target.value.slice(indexVal + 1);
          this.cdr.detectChanges();
          return true;
        },
        error => {
          loadingServiceHide('addwellbtn');
          if (error.status < 200 || error.status >= 300) {
            this._notification.error(
              '',
              'Server Error. Please Contact MaxSurvey Support. \n\n Message : ' + error.message,
              {
                nzClass: 'notification-class',
                nzPlacement: 'topRight',
                nzDuration: 2000,
              }
            );
          }
          this.cdr.detectChanges();
        }
      );
    }
  }

  public uploadSurveyFromFile(event: any): boolean {
    let saveWellPayload: any = {};
    saveWellPayload.CompressedWell = this._internalUserCommonService.getCompressSelectedWellData();
    saveWellPayload.ImportTemplateId = this._originalsHeaderService.selectedImportTemplate;
    if (event.target.value === '') {
      return false;
    }
    const validExts = ['.mrd', '.MRD', '.pmd', '.PMD', '.pms', '.PMS', '.sv', '.SV'];
    let fileExt = event.target.value;
    fileExt = fileExt.substring(fileExt.lastIndexOf('.'));
    if (validExts.indexOf(fileExt) < 0) {
      this._notification.error(
        '',
        'An invalid file was selected. Valid files are of ' + validExts.toString() + ' types.',
        {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        }
      );
      event.target.value = '';
      return false;
    }
    const file = event.target.files[0];
    const reader = new FileReader();
    reader.onload = (e: any) => {
      const content = e.target.result;
      // Pass the file extension to determine the file type
      const array = this.convertFileContentToArray(content, fileExt.toLowerCase());
      this.uploadedRawSurveyFromFile = array;

      // Mark newly imported surveys as "New" (Yes) - matches WPF behavior
      this.markSurveysAsNewOrExisting(this.uploadedRawSurveyFromFile);

      // Auto-select all uploaded surveys by default
      this.selectedRawSurveysDataForUploadFromFile = [...this.uploadedRawSurveyFromFile];
      this.cdr.detectChanges();
    };
    reader.readAsText(file);
    return true;
  }

  private convertFileContentToArray(data: string, fileExtension?: string): any[] {
    const lines: string[] = data.trim().split(/\r?\n/);

    // Filter out comment lines (lines starting with "!")
    const validLines = lines.filter(line => !line.trim().startsWith('!'));

    const existingSurveyDepths = new Set(
      // Only check depths from the TARGET import run (not all displayed surveys)
      // This matches WPF behavior where duplicate detection is per-run
      (this._internalUserCommonService.selectedWellDataForInternalUser?.Runs
        ?.find(r => r.RunNumber === this.selectedRunForImportFromFile)
        ?.RawSurveys || []).map(s => s.Depth)
    );

    const arrayOfObjects = validLines
      .map((line, index) => {
        let rowObject: any = null;

        // Determine file type and parse accordingly
        switch (fileExtension) {
          case '.pmd':
            rowObject = this.parsePMDLine(line);
            break;
          case '.pms':
            rowObject = this.parsePMSLine(line);
            break;
          case '.sv':
            rowObject = this.parseSVLine(line);
            break;
          case '.mrd':
          default:
            rowObject = this.parseMRDLine(line);
            break;
        }

        if (!rowObject) {
          return null;
        }

        const depth = rowObject.Depth;

        rowObject.SurveyStatus = existingSurveyDepths.has(depth) ? 'No' : 'Yes';

        return rowObject;
      })
      .filter(row => row !== null);

    if (arrayOfObjects.length === 0) {
      return this.getDefaultEmptyRow();
    }

    return arrayOfObjects;
  }

  private parseMRDLine(line: string): any | null {
    const stringArray: string[] = line.trim().split(/\s+/);
    if (stringArray.length !== 7) {
      return null; // MRD files should have exactly 7 columns
    }

    const numberArray: number[] = stringArray.map(value => {
      const parsedValue = Number(value);
      return Number.isNaN(parsedValue) ? NaN : parsedValue;
    });

    if (numberArray.some(val => Number.isNaN(val))) {
      return null; // Skip invalid rows
    }

    return {
      SurveyStatus: 'Yes',
      DateTime: '01-Jan-70 00:00:00',
      Depth: numberArray[0],
      Gx: numberArray[1],
      Gy: numberArray[2],
      Gz: numberArray[3],
      Bx: numberArray[4],
      By: numberArray[5],
      Bz: numberArray[6],
      MWDInclination: null,
      MWDShortCollar: null,
      BvMeasured: null,
      BhMeasured: null,
      AzimuthType: 0,
      ImportSource: MxSImportFileType.MRD,
    };
  }

  private parsePMDLine(line: string): any | null {
    // Try tab-separated first, then space-separated if that doesn't work
    let stringArray: string[] = line.trim().split(/\t/);

    // If tab separation doesn't give us the expected columns, try space separation
    if (stringArray.length < 5) {
      stringArray = line.trim().split(/\s+/);
    }

    // PMD files should have at least 5 columns: Depth, MWDInclination, MWDShortCollar, Bg, Bh
    if (stringArray.length < 5) {
      return null;
    }

    const numberArray: number[] = stringArray.slice(0, 5).map(value => {
      const parsedValue = Number(value);
      return Number.isNaN(parsedValue) ? NaN : parsedValue;
    });

    if (numberArray.some(val => Number.isNaN(val))) {
      return null;
    }

    return {
      SurveyStatus: 'Yes',
      DateTime: '01-Jan-70 00:00:00',
      Depth: numberArray[0],
      Gx: null,
      Gy: null,
      Gz: null,
      Bx: null,
      By: null,
      Bz: null,
      MWDInclination: numberArray[1],
      MWDShortCollar: numberArray[2],
      BvMeasured: numberArray[3], // Bg maps to BvMeasured
      BhMeasured: numberArray[4], // Bh maps to BhMeasured
      AzimuthType: 0, // ShortCollar
      ImportSource: MxSImportFileType.PMD,
    };
  }

  private parsePMSLine(line: string): any | null {
    const stringArray: string[] = line.trim().split(/\s+/);
    if (stringArray.length !== 3) {
      return null; // PMS files should have exactly 3 columns
    }

    const numberArray: number[] = stringArray.map(value => {
      const parsedValue = Number(value);
      return Number.isNaN(parsedValue) ? NaN : parsedValue;
    });

    if (numberArray.some(val => Number.isNaN(val))) {
      return null; // Skip invalid rows
    }

    return {
      SurveyStatus: 'Yes',
      DateTime: '01-Jan-70 00:00:00',
      Depth: numberArray[0],
      Gx: null,
      Gy: null,
      Gz: null,
      Bx: null,
      By: null,
      Bz: null,
      MWDInclination: numberArray[1],
      MWDShortCollar: numberArray[2],
      BvMeasured: null,
      BhMeasured: null,
      AzimuthType: 0, // ShortCollar
      ImportSource: MxSImportFileType.PMS,
    };
  }

  private parseSVLine(line: string): any | null {
    const stringArray: string[] = line.trim().split(/\s+/);

    // SV files can have 3 or more columns, but we only need the first 3
    if (stringArray.length < 3) {
      return null; // Need at least 3 columns: Depth, MWDInclination, MWDShortCollar
    }

    // Only parse the first 3 values
    const numberArray: number[] = stringArray.slice(0, 3).map(value => {
      const parsedValue = Number(value);
      return Number.isNaN(parsedValue) ? NaN : parsedValue;
    });

    if (numberArray.some(val => Number.isNaN(val))) {
      return null; // Skip invalid rows
    }

    return {
      SurveyStatus: 'Yes',
      DateTime: '01-Jan-70 00:00:00',
      Depth: numberArray[0],
      Gx: null,
      Gy: null,
      Gz: null,
      Bx: null,
      By: null,
      Bz: null,
      MWDInclination: numberArray[1],
      MWDShortCollar: numberArray[2],
      BvMeasured: null,
      BhMeasured: null,
      AzimuthType: 0, // ShortCollar
      ImportSource: MxSImportFileType.SV,
    };
  }

  private getDefaultEmptyRow(): any[] {
    return [
      {
        SurveyStatus: 'Yes',
        DateTime: '01-Jan-70 00:00:00',
        Depth: NaN,
        Gx: NaN,
        Gy: NaN,
        Gz: NaN,
        Bx: NaN,
        By: NaN,
        Bz: NaN,
        MWDInclination: NaN,
        MWDShortCollar: NaN,
        BvMeasured: NaN,
        BhMeasured: NaN,
        AzimuthType: 0,
        ImportSource: MxSImportFileType.DataGrid,
      },
    ];
  }

  public checkFileExist(e) {
    if (e.target.value == '' && this.previouslySelFile != '') {
      e.target.setAttribute('title', this.previouslySelFile);
    }
  }

  public reset(event) {
    event.target.value = '';
  }

  public selectAllRows(rows: any[], value: boolean) {
    rows.forEach(row => {
      row.Values[0].Value = value;
    });
  }

  public onChangeCheckuploadedSurveyEnableStatus() {
    const { ImportGridData } = this.uploadedResultData;
    const allSelected = ImportGridData?.Rows.every(element => element.Values[0].Value);
    this.selectedAllUploadedSurveys = allSelected;
  }

  public anySurveyChecked(): boolean {
    if (!this.uploadedResultData?.ImportGridData?.Rows) {
      return false;
    }
    return this.uploadedResultData.ImportGridData.Rows.some(row => row.Values[0].Value);
  }

  updateExcelData(data) {
    let updateWell: Well = this._internalUserCommonService.parseCompressedData(data.Data.Well);

    // Get existing survey IDs before import to identify newly imported surveys
    const existingSurveyIds = new Set<number>();
    if (this._internalUserCommonService.selectedWellDataForInternalUser?.Runs) {
      this._internalUserCommonService.selectedWellDataForInternalUser.Runs.forEach(run => {
        run.RawSurveys?.forEach(survey => {
          if (survey.Id) existingSurveyIds.add(survey.Id);
        });
        run.ShortSurveys?.forEach(survey => {
          if (survey.Id) existingSurveyIds.add(survey.Id);
        });
      });
    }

    // Set CreatedBy and LastEditedBy ONLY for newly imported surveys
    const currentUserEmail = this._commonService.userInfo?.email;
    const currentTime = new Date();
    if (updateWell?.Runs?.length > 0) {
      updateWell.Runs.forEach(run => {
        // Update Raw Surveys - only for newly imported ones
        if (run.RawSurveys?.length > 0) {
          run.RawSurveys.forEach(rawSurvey => {
            const isNewlyImported = !existingSurveyIds.has(rawSurvey.Id);
            
            if (isNewlyImported) {
              // Set CreatedBy if this is a new survey
              if (!rawSurvey.CreatedBy) {
                rawSurvey.CreatedBy = currentUserEmail;
                rawSurvey.CreatedTime = currentTime;
              }

              // Update LastEditedBy for newly imported surveys
              rawSurvey.LastEditedBy = currentUserEmail;
              rawSurvey.LastEditedTime = currentTime;

              // Update CorrectedSurvey if it exists
              if (rawSurvey.CorrectedSurvey) {
                if (!rawSurvey.CorrectedSurvey.CreatedBy) {
                  rawSurvey.CorrectedSurvey.CreatedBy = currentUserEmail;
                  rawSurvey.CorrectedSurvey.CreatedTime = currentTime;
                }
                rawSurvey.CorrectedSurvey.LastEditedBy = currentUserEmail;
                rawSurvey.CorrectedSurvey.LastEditedTime = currentTime;
                rawSurvey.CorrectedSurvey.TypeEditedBy = currentUserEmail;
              }
            }
          });
        }

        // Update Short Surveys - only for newly imported ones
        if (run.ShortSurveys?.length > 0) {
          run.ShortSurveys.forEach(shortSurvey => {
            const isNewlyImported = !existingSurveyIds.has(shortSurvey.Id);
            
            if (isNewlyImported) {
              // Set CreatedBy if this is a new survey
              if (!shortSurvey.CreatedBy) {
                shortSurvey.CreatedBy = currentUserEmail;
                shortSurvey.CreatedTime = currentTime;
              }
              shortSurvey.LastEditedBy = currentUserEmail;
              shortSurvey.LastEditedTime = currentTime;
            }
          });
        }

        // Update Solutions - only for newly created ones
        if (run.Solutions?.length > 0) {
          run.Solutions.forEach(solution => {
            // Only update if CreatedBy is not set (indicates new solution from processing)
            if (!solution.CreatedBy) {
              solution.CreatedBy = currentUserEmail;
              solution.CreatedTime = currentTime;
              solution.LastEditedBy = currentUserEmail;
              solution.LastEditedTime = currentTime;
            }
          });
        }

        // Update Run-level metadata only if there were new surveys added
        const hasNewSurveys = run.RawSurveys?.some(s => !existingSurveyIds.has(s.Id)) || 
                              run.ShortSurveys?.some(s => !existingSurveyIds.has(s.Id));
        
        if (hasNewSurveys) {
          run.LastEditedBy = currentUserEmail;
          run.LastEditedTime = currentTime;
          if (!run.CreatedBy) {
            run.CreatedBy = currentUserEmail;
            run.CreatedTime = currentTime;
          }
        }
      });
    }

    this._internalUserCommonService.selectedWellDataForInternalUser = updateWell;
    this._internalUserCommonService.updateWellData(
      this._internalUserCommonService.selectedWellDataForInternalUser,
      this._internalUserCommonService.selectedWellDataForInternalUser.Id
    );
    this._internalUserCommonService.wellModifiedStatus(
      this._internalUserCommonService.selectedWellDataForInternalUser.Id,
      true
    );
    // Update run numbers array to refresh the run dropdown after import
    this.runNumberArr = this._internalUserCommonService.selectedWellDataForInternalUser.AllRunNumbers;
    // CRITICAL: Validate selectedRunNumber against the new run set so a stale
    // run filter (e.g. from a previously-deleted run) doesn't hide the freshly
    // imported surveys. Reset to 'All' if the previously-selected run no longer exists.
    if (this.selectedRunNumber && this.selectedRunNumber !== 'All') {
      const runsArr = this._internalUserCommonService.selectedWellDataForInternalUser?.Runs || [];
      const runExistsInWell = runsArr.some(run => {
        const runValue = run.SerialNumber ? `${run.RunNumber}-${run.SerialNumber}` : run.RunNumber?.toString();
        return runValue === this.selectedRunNumber;
      });
      if (!runExistsInWell) {
        this.selectedRunNumber = 'All';
      }
    }
    this.filterByCategory();
    this.cdr.detectChanges();
    // Success notification removed as per user request
    // if (data.Data.ImportLogs && data.Data.ImportLogs.length > 0) {
    //   const logs = Array.isArray(data.Data.ImportLogs) ? data.Data.ImportLogs : [data.Data.ImportLogs];
    //   const uniqueLogs = [...new Set(logs)];
    //   const logMessage = uniqueLogs.join('\n');
    //   this._notification.success('', logMessage, {
    //     nzClass: 'notification-class',
    //     nzPlacement: 'topRight',
    //     nzDuration: 2000,
    //   });
    // }
  }

  getTemplateNameFromId() {
    if (this._originalsHeaderService.selectedDisplayTemplateinformation.length > 0) {
      this._originalsHeaderService.selectedDisplayTemplateinformation.forEach(element => {
        if (element.Id == this._originalsHeaderService.selectedImportTemplate) {
          this._originalsHeaderService.selectedImportTemplateName = element.TemplateName;
        }
      });
    }
  }

  closeImportTemplateSurveyFomFileModal() {
    this.isImportSurveyFromFileModalVisible = false;
    this.uploadedRawSurveyFromFile = [];
    this.uploadedResultsLog = '';
    this.selectedRunForImportFromFile = null;
    // Clear the runs array to free memory
    this.runNumberWithSlNoArr = [];
    this.hideAllMenu();
    // Force change detection to ensure modal closes properly
    this.cdr.detectChanges();
  }

  onImportSurveyFomDatagridResize({ width }: NzResizeEvent, FriendlyName: string): void {
    this.filteredHeadersArr = this.filteredHeadersArr.map(header => {
      if (header.FriendlyName === FriendlyName) {
        return { ...header, ColumnWidth: width };
      } else {
        return header;
      }
    });
  }

  filterHeadersForModal() {
    this.filteredHeadersArr = this.originalsHeadersArr.filter(
      header =>
        header.FriendlyName !== 'Survey Time Offset (hh:mm:ss)' &&
        header.FriendlyName !== 'Last Edited By'
    );
  }

  public 
  
  
  showImportSurveyFomDatagridModal(): void {
    this.filterHeadersForModal();
    this.isImportSurveyFomDatagridVisible = true;
  }

  public async onSubmitImportSurveyFomDatagrid(): Promise<void> {
    this.isImportSurveyFomDatagridVisible = false;
    
    // DO NOT convert Temperature - backend handles conversion based on Well.UnitSystem
    // If well is Metric, backend expects Celsius values and converts to Fahrenheit for storage
    // await this.convertImportedSurveysWithUnitSystem(this.selectedImportSurveyDatagrid);
    
    let payload: any = {
      CompressedWell: '',
      SelectedRawSurveys: [],
      SelectedRun: '',
      IsAutoProcessed: this.isAutoProcessEnabled,
      ImportGridData: false,
    };
    payload.CompressedWell = this._internalUserCommonService.getCompressSelectedWellData();

    const convertedGridData = this.selectedImportSurveyDatagrid.map(row => {
      const convertedRow = { ...row };
      if (convertedRow['Pumps'] !== undefined) {
        convertedRow['PumpStatus'] = convertedRow['Pumps'];
        delete convertedRow['Pumps'];
      }
      if (convertedRow['Azi Type'] !== undefined) {
        convertedRow['AzimuthType'] = convertedRow['Azi Type'];
        delete convertedRow['Azi Type'];
      }
      if (convertedRow['Serial Number'] !== undefined) {
        convertedRow['SerialNumber'] = convertedRow['Serial Number'];
        delete convertedRow['Serial Number'];
      }
      return convertedRow;
    });

    // WPF parity: skip duplicate rows with same Depth + Time&Date (keep first occurrence)
    const seen = new Set<string>();
    const deduplicatedGridData = convertedGridData.filter(row => {
      const key = `${row['Depth']}|${row['Time&Date']}`;
      if (seen.has(key)) {
        return false;
      }
      seen.add(key);
      return true;
    });

    payload.ImportGridData = deduplicatedGridData;
    payload.IsAutoProcessed = this.isAutoProcessEnabled;
    loadingServiceShow(1, 'addwellbtn', true, 'Importing Surveys');
    this._communicationService.submitSurveysFromGrid(payload)
      .pipe(takeUntil(this.destroy$))
      .subscribe(
      data => {
        loadingServiceHide('addwellbtn');
        if (data.Success) {
          this.updateExcelData(data);
        }
      },
      err => {
        this._internalUserCommonService.errorHandeling(err);
        loadingServiceHide('addwellbtn');
      }
    );
    this.isImportSurveyFomDatagridVisible = false;
    this.filteredImportSurveyArr = [];
  }

  public onCancelImportSurveyFomDatagrid(): void {
    this.isImportSurveyFomDatagridVisible = false;
    this.filteredImportSurveyArr = [];
    this.cdr.detectChanges();
  }

  public onPasteImportSurveyFomDatagrid(): void {
    this.handlePasteForImportSurveys();
  }

  public selectDefaultImportGridSurvey() {
    this.selectedImportSurveyDatagrid = this.filteredImportSurveyArr;
  }

  handlePasteForImportSurveys() {
    navigator.clipboard
      .readText()
      .then(text => {
        try {
          const parsedRows = this.parseImportSurveyFomDatagridData(text);

          if (parsedRows.length === 0) {
            this._notification.warning('', 'No valid data found in clipboard', {
              nzClass: 'notification-class',
              nzPlacement: 'topRight',
              nzDuration: 2000,
            });
            return;
          }

          this.filteredImportSurveyArr = [...this.filteredImportSurveyArr, ...parsedRows];

          this.filteredImportSurveyArr.sort((a, b) => {
            const depthA = parseFloat(String(a['Depth'])) || 0;
            const depthB = parseFloat(String(b['Depth'])) || 0;
            return depthA - depthB;
          });

          this.selectDefaultImportGridSurvey();
          this.cdr.detectChanges();

          let successMessage = `${parsedRows.length} survey(s) pasted successfully`;
          if (this.missingTemperatureCount > 0) {
            successMessage += `, ${this.missingTemperatureCount} had missing Temperature data`;
          }

          this._notification.success('', successMessage, {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 3000,
          });
        } catch (error) {
          console.error('❌ Paste error:', error);
          this._notification.error('', 'Failed to parse clipboard data: ' + error.message, {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 3000,
          });
        }
      })
      .catch(err => {
        console.error('❌ Clipboard read error:', err);
        this._notification.error('', 'Failed to read clipboard', {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
      });
  }


  parseImportSurveyFomDatagridData(data: string): any[] {
    if (!data || data.trim() === '') {
      return [];
    }

    this.missingTemperatureCount = 0;

    const rows = data.split(/\r?\n/).filter(row => row.trim() !== '');

    if (rows.length === 0) {
      return [];
    }
    const columnMapping = this.buildColumnMappingForImport();
    const parsedRows: any[] = [];
    let headerDetected = false;

    for (let i = 0; i < rows.length; i++) {
      const line = rows[i];
      const columns = line.split('\t');
      if (columns.every(col => !col || col.trim() === '')) {
        continue;
      }

      if (!headerDetected && this.isHeaderRow(columns, columnMapping)) {
        headerDetected = true;
        continue;
      }

      try {
        const dataObject = this.createDataObjectFromColumns(columns, columnMapping);

        const depth = parseFloat(dataObject['Depth']);
        if (isNaN(depth)) {
          console.warn('⚠️ Skipping row with invalid Depth:', columns);
          continue;
        }
        if (!dataObject['Temperature'] || dataObject['Temperature'] === '') {
          this.missingTemperatureCount++;
        }

        parsedRows.push(dataObject);
      } catch (error) {
        console.warn('⚠️ Skipping invalid row:', columns, error);
      }
    }

    return parsedRows;
  }

  private buildColumnMappingForImport(): Array<{ index: number; header: any }> {
    return this.filteredHeadersArr
      .filter(h => h.Visible)
      .map((header, originalIndex) => ({
        index: originalIndex,
        header: header,
        order: header.Order || 999
      }))
      .sort((a, b) => a.order - b.order)
      .map((item, sortedIndex) => ({
        index: sortedIndex,
        header: item.header
      }));
  }


  private isHeaderRow(columns: string[], columnMapping: Array<{ index: number; header: any }>): boolean {
    const hasNumericValue = columns.some(col => {
      if (!col || col.trim() === '') return false;
      const trimmed = col.trim();
      return !isNaN(parseFloat(trimmed)) && isFinite(parseFloat(trimmed));
    });

    return !hasNumericValue;
  }


  private createDataObjectFromColumns(columns: string[], columnMapping: Array<{ index: number; header: any }>): any {
    const dataObject: any = {};
    columnMapping.forEach(({ index, header }) => {
      const rawValue = columns[index]?.trim() || '';
      const friendlyName = header.FriendlyName;
      const variable = header.Variable;
      const enumName = header.EnumName;
      let convertedValue: any;
      if (friendlyName === 'Enabled') {
        convertedValue = this.parseBoolean(rawValue);
      }
      else if (friendlyName === 'Time&Date') {
        convertedValue = this.parseDateTime(rawValue);
      }
      else if (enumName === 'pumpsEnum') {
        convertedValue = this.parsePumpStatus(rawValue);
      }
      else if (enumName === 'aziTypeEnum') {
        convertedValue = this.parseAzimuthType(rawValue);
      }
      else if (enumName === 'importsource') {
        convertedValue = rawValue ? this.parseImportSource(rawValue) : MxSImportFileType.DataGrid;
      }
      else if (friendlyName === 'Temperature') {
        convertedValue = this.parseTemperature(rawValue);
      }
      else if (this.isNumericField(friendlyName)) {
        convertedValue = this.parseNumeric(rawValue, friendlyName);
      }
      else {
        convertedValue = rawValue || this.getDefaultValue(friendlyName);
      }

      dataObject[friendlyName] = convertedValue;
    });

    return dataObject;
  }

  private parseBoolean(value: string): string {
    if (!value) return 'FALSE';
    const lower = value.toLowerCase().trim();
    return (lower === 'true' || lower === '1' || lower === 'yes') ? 'TRUE' : 'FALSE';
  }

  private parseDateTime(value: string): string {
    if (!value || value.trim() === '') {
      return '01-Jan-70 00:00:00';
    }

    const date = new Date(value);
    if (!isNaN(date.getTime()) && isNaN(Number(value))) {
      return value; // Valid date string
    }

    return '01-Jan-70 00:00:00';
  }

  private parseTemperature(value: string): string {
    if (!value || value.trim() === '') {
      return '';
    }
    const num = parseFloat(value);
    if (isNaN(num)) {
    return '';
  }
    return value.trim();
  }


  getPumpStatusDisplay(pumpStatus: number): string {
    switch (pumpStatus) {
      case MxSSurveyPumpStatus.NA: return 'NA';
      case MxSSurveyPumpStatus.On: return 'On';
      case MxSSurveyPumpStatus.Off: return 'Off';
      default: return 'NA';
    }
  }


  private parsePumpStatus(value: string): number {
    if (!value || value.trim() === '') {
      return MxSSurveyPumpStatus.NA;
    }

    let pumpStatusValue = value.trim();

    if (pumpStatusValue.includes(',')) {
      pumpStatusValue = pumpStatusValue.split(',')[0].trim();
    }

    if (pumpStatusValue === '0') {
      pumpStatusValue = '2';
    }

    const numValue = parseInt(pumpStatusValue, 10);

    if (!isNaN(numValue)) {
      switch (numValue) {
        case 0:
          return MxSSurveyPumpStatus.NA;   // NA = 0
        case 1:
          return MxSSurveyPumpStatus.On;   // On = 1
        case 2:
          return MxSSurveyPumpStatus.Off;  // Off = 2
      }
    }

    const upperValue = pumpStatusValue.toUpperCase();
    if (upperValue === 'NA') return MxSSurveyPumpStatus.NA;
    if (upperValue === 'ON') return MxSSurveyPumpStatus.On;
    if (upperValue === 'OFF') return MxSSurveyPumpStatus.Off;

    if (pumpStatusValue && pumpStatusValue.trim() !== '') {
      const upperPumpValue = pumpStatusValue.toUpperCase();

      const array_Off = ['OFF', 'NO', 'DOWN'];
      if (array_Off.includes(upperPumpValue)) {
        return MxSSurveyPumpStatus.Off;
      }

      const array_On = ['ON', 'YES', 'UP'];
      if (array_On.includes(upperPumpValue)) {
        return MxSSurveyPumpStatus.On;
      }
    }

    return MxSSurveyPumpStatus.NA;
  }


  private parseAzimuthType(value: string): number {
    if (!value || value.trim() === '') {
      return MxSAzimuthTypeEnum.ShortCollar;
    }

    const normalized = value.replace(/\s+/g, '').toUpperCase();

    if (normalized === 'LC' || normalized === 'LONGCOLLAR') {
      return MxSAzimuthTypeEnum.LongCollar;
    }

    if (normalized === 'SC' || normalized === 'SHORTCOLLAR') {
      return MxSAzimuthTypeEnum.ShortCollar;
    }

    if (MxSAzimuthTypeEnum[normalized] !== undefined) {
      return MxSAzimuthTypeEnum[normalized];
    }

    return MxSAzimuthTypeEnum.ShortCollar;
  }


  private parseImportSource(value: string): number {
    if (!value || value.trim() === '') {
      return MxSImportFileType.DataGrid;
    }

    const upper = value.toUpperCase().trim();

    if (MxSImportFileType[upper] !== undefined) {
      return MxSImportFileType[upper];
    }

    const numValue = parseInt(value, 10);
    if (!isNaN(numValue) && MxSImportFileType[numValue] !== undefined) {
      return numValue;
    }

    return MxSImportFileType.DataGrid;
  }

  private isNumericField(friendlyName: string): boolean {
    const numericFields = [
      'Depth', 'Gx Raw', 'Gy Raw', 'Gz Raw', 'Bx Raw', 'By Raw', 'Bz Raw',
      'MWD Inc', 'Sag Inc', 'MWD SC', 'MWD LC', // Removed 'Temperature' - handled separately
      'Bh Measured', 'Bv Measured', 'Bt Measured', 'Dip Measured',
      'Gt Raw QC', 'Raw Gxyz Inc', 'Raw Gz Inc', 'Raw Gxy Inc'
    ];
    return numericFields.includes(friendlyName);
  }


  private parseNumeric(value: string, friendlyName: string): number | string {
    if (!value || value.trim() === '') {
      if (friendlyName === 'Depth') {
        return 0;
      }
      return '';
    }

    const num = parseFloat(value);
    if (isNaN(num)) {
      if (friendlyName === 'Depth') {
        throw new Error(`Invalid Depth value: ${value}`);
      }
      return '';
    }

    // Return the raw parsed number to preserve full precision.
    // The variableValue pipe handles display formatting using header.FormatType.
    return num;
  }

  private getDefaultValue(friendlyName: string): string | number {
    switch (friendlyName) {
      case 'Enabled':
        return 'FALSE';
      case 'Run':
        return '0100';
      case 'Time&Date':
        return '01-Jan-70 00:00:00';
      case 'Depth':
        return '0.00';
      case 'Temperature':
        return ''; // Temperature should always default to empty (matches WPF)
      case 'Pumps':
        return MxSSurveyPumpStatus.NA;
      case 'Azi Type':
        return MxSAzimuthTypeEnum.ShortCollar;
      case 'Import Source':
        return MxSImportFileType.DataGrid;
      default:
        return '';
    }
  }

  private async convertImportedSurveysWithUnitSystem(importedSurveys: any[]): Promise<void> {
    // NOTE: This method is currently NOT used for DataGrid import
    // Backend handles Temperature conversion based on Well.UnitSystem
    // Keeping this method for potential future use with file imports
    const currentUnitSystem = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem;

    // Only convert if well is in Metric (need to convert C→F for database storage)
    if (currentUnitSystem !== 1) {
      return; // Already in English units, no conversion needed
    }

    let convertedCount = 0;
    let skippedCount = 0;

    for (const survey of importedSurveys) {
      const tempValue = survey['Temperature'];

      // Skip if Temperature field is missing or empty
      if (!tempValue || tempValue === '' || (typeof tempValue === 'string' && tempValue.trim() === '')) {
        skippedCount++;
        continue;
      }

      const tempNumber = parseFloat(tempValue);
      
      // Skip if not a valid number (but allow 0 since 0°C = 32°F)
      if (isNaN(tempNumber)) {
        skippedCount++;
        continue;
      }

      // Manual conversion: F = (C × 9/5) + 32
      const fahrenheit = (tempNumber * 9 / 5) + 32;
      survey['Temperature'] = fahrenheit.toString();
      convertedCount++;
    }
  }

  @HostListener('window:keydown.control.v', ['$event'])
  onCtrlV(event: Event) {
    this._globalClipboardService.handleGlobalPaste(
      event as KeyboardEvent,
      () => this.handlePasteForImportSurveys(),
      'Originals Component',
      this.isImportSurveyFomDatagridVisible,
      'nz-table, .import-survey-container'
    );
  }

  public deleteImportSurveyFomDatagrid(): void {
    if (this.selectedImportSurveyDatagrid.length > 0) {
      this.filteredImportSurveyArr = this.filteredImportSurveyArr.filter(
        data => !this.selectedImportSurveyDatagrid.includes(data)
      );
      this.selectedImportSurveyDatagrid = [];
    }
  }

  public deleteAllImportSurveysFomDatagrid(): void {
    this.filteredImportSurveyArr = [];
  }

  trackByValue(index: number, item: any): any {
    return item.value;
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

  public getUserConfirmStatusforOriginal(
    title: string,
    content: string,
    okText: string,
    cancelText: string
  ): Observable<boolean> {
    let confirmStatus: boolean = false;
    return this._modalService
      .confirm({
        nzTitle: title,
        nzContent: content,
        nzOkText: okText,
        nzCancelText: cancelText,
        nzClassName: 'confirm-popup',
        nzWidth: '600px',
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

  onChangeUpdateRawSurvey(rawSurvey: RawSurvey) {
    // Set LastEditedBy for raw survey changes and also store in TypeEditedBy
    rawSurvey.LastEditedBy = this._commonService.userInfo?.email;
    rawSurvey.LastEditedTime = new Date();

    // Also set TypeEditedBy on CorrectedSurvey if it exists
    if (rawSurvey.CorrectedSurvey) {
      rawSurvey.CorrectedSurvey.TypeEditedBy = this._commonService.userInfo?.email;
    }

    if (rawSurvey.Enabled) {
      let payload: any = {
        CompressedWell: '',
        RawSurveyId: '',
      };

      payload.CompressedWell = this._internalUserCommonService.getCompressSelectedWellData();
      payload.RawSurveyId = rawSurvey.Id;

      this._communicationService.enableOrDisableRawSurveys(payload)
        .pipe(takeUntil(this.destroy$))
        .subscribe(
        (data: any) => {
          if (data.Success) {
            this.updateExcelData(data);
          }
        },
        err => {
          this._internalUserCommonService.errorHandeling(err);
        }
      );
    }
  }

  // Bulk enable selected surveys
  checkSelectedSurveys() {
    if (!this.selectedRawSurveysData || this.selectedRawSurveysData.length === 0) {
      return;
    }

    // Filter surveys that need to be enabled
    const surveysToEnable = this.selectedRawSurveysData.filter(survey => !survey.Enabled);
    
    if (surveysToEnable.length === 0) {
      return; // All selected surveys are already enabled
    }

    const loadingId = 'enableSurveys';
    loadingServiceShow(1, loadingId, true, `Enabling ${surveysToEnable.length} survey(s)...`);

    const allSelectedSurveyIds = this.selectedRawSurveysData.map(s => s.Id);
    const surveyIdsToEnable = surveysToEnable.map(s => s.Id);

  
    const well = this._internalUserCommonService.selectedWellDataForInternalUser;
    let updatedCount = 0;
    if (well?.Runs) {
      well.Runs.forEach(run => {
        run.RawSurveys?.forEach(rawSurvey => {
          if (surveyIdsToEnable.includes(rawSurvey.Id)) {
            rawSurvey.Enabled = true;
            rawSurvey.LastEditedBy = this._commonService.userInfo?.email;
            rawSurvey.LastEditedTime = new Date();
            if (rawSurvey.CorrectedSurvey) {
              rawSurvey.CorrectedSurvey.TypeEditedBy = this._commonService.userInfo?.email;
            }
            updatedCount++;
          }
        });
        // Also update ShortSurveys (fix for Short Surveys not checking when "Check All" is used)
        run.ShortSurveys?.forEach(shortSurvey => {
          if (surveyIdsToEnable.includes(shortSurvey.Id)) {
            shortSurvey.Enabled = true;
            shortSurvey.LastEditedBy = this._commonService.userInfo?.email;
            shortSurvey.LastEditedTime = new Date();
           
            updatedCount++;
          }
        });
      });
    }

    const payload: any = {
      CompressedWell: this._internalUserCommonService.getCompressSelectedWellData(),
      RawSurveyIds: surveyIdsToEnable,
    };

   

    // Make single API call for all surveys
    this._communicationService.enableOrDisableRawSurveys(payload).pipe(
      tap((data: any) => {
        if (data.Success && data.Data?.Well) {
          const updateWell = this._internalUserCommonService.parseCompressedData(data.Data.Well);
          
          // Update well data and refresh UI
          this._internalUserCommonService.updateWellData(updateWell, updateWell.Id);
          this._internalUserCommonService.wellModifiedStatus(updateWell.Id, true);
          
          // Apply filters to refresh the display
          this.filterByCategory();
          
          // Re-select ALL previously selected surveys to maintain highlighting
          this.selectedRawSurveysData = this.filteredRawSurveyArr.filter(s => allSelectedSurveyIds.includes(s.Id));
          
          this.cdr.detectChanges();
        }
      }),
      catchError(err => {
        this._notification.error('', `Failed to enable selected surveys`, {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 3000,
        });
        
        // Revert local changes on error
        surveysToEnable.forEach(survey => {
          survey.Enabled = false;
        });
        this.cdr.detectChanges();
        
        return of(null);
      }),
      finalize(() => {
        loadingServiceHide(loadingId);
        this._internalUserCommonService.updateEditedWellStatus();
        this.cdr.detectChanges();
      }),
      takeUntil(this.destroy$)
    ).subscribe();
  }

  // Bulk disable selected surveys
  uncheckSelectedSurveys() {
    if (this.selectedRawSurveysData && this.selectedRawSurveysData.length > 0) {
      const surveysToDisable = this.selectedRawSurveysData.filter(survey => survey.Enabled);

      if (surveysToDisable.length === 0) {
        return; // No surveys to disable
      }

      // Update all surveys locally
      surveysToDisable.forEach(survey => {
        survey.Enabled = false;
        survey.LastEditedBy = this._commonService.userInfo?.email;
        survey.LastEditedTime = new Date();
        if (survey.CorrectedSurvey) {
          survey.CorrectedSurvey.TypeEditedBy = this._commonService.userInfo?.email;
        }
      });

      // Update the well status and trigger change detection immediately
      this._internalUserCommonService.updateEditedWellStatus();
      this.cdr.detectChanges();
    }
  }

  // Check if check/uncheck menu items should be disabled
  isCheckUncheckDisabled(): boolean {
    const userEmail = this._commonService.userInfo?.email?.toLowerCase();
    const lockedByEmail = this._internalUserCommonService.selectedWellDataForInternalUser?.LockedBy?.toLowerCase();
    const noSurveyData = this.selectedRawSurveysData && this.selectedRawSurveysData?.length === 0;
    const noFilteredSurveys = this.filteredRawSurveyArr?.length === 0;
    return noFilteredSurveys || lockedByEmail !== userEmail || noSurveyData;
  }

  isDisabledOriginals(): boolean {
    const userEmail = this._commonService.userInfo?.email?.toLowerCase();
    const lockedByEmail =
      this._internalUserCommonService.selectedWellDataForInternalUser?.LockedBy?.toLowerCase();
    const noSurveyData = this.selectedRawSurveysData && this.selectedRawSurveysData?.length === 0;
    const noFilteredSurveys = this.filteredRawSurveyArr?.length === 0;
    return noFilteredSurveys || lockedByEmail !== userEmail || noSurveyData;
  }

  isCopyOrFullPrecisionEnabled(): boolean {
    return this.selectedRawSurveysData?.length === 0 || this.filteredRawSurveyArr.length === 0;
  }

  // Right Menu & Selection refactor code //
  public showMenu = false;
  public showEnabledMenu = false;
  public menuPosition = { x: 0, y: 0 };
  public showImportSurveyFomDatagridMenu = false;
  public importGridMenu = false;
  public showUploadFromFileMenu = false;
  public selectedImportTemplateData: Array<any> = new Array<any>();
  public selectedRawSurveysData: Array<RawSurvey> = new Array<RawSurvey>();
  public selectedImportSurveyDatagrid: Array<RawSurvey> = new Array<RawSurvey>();
  public selectedRawSurveysDataForUploadFromFile: Array<RawSurvey> = new Array<RawSurvey>();

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: Event) {
    const targetElement = event.target as HTMLElement;
    const wasInsideTable = this.isInsideTable;
    this.isInsideTable = targetElement.closest('nz-table') !== null;

    // Debug logging for focus changes
    if (wasInsideTable !== this.isInsideTable) {
    }

    if (!targetElement.closest('nz-table')) {
      this.hideAllMenu();
    }
    if (this.showMenu || this.showImportSurveyFomDatagridMenu || this.showEnabledMenu || this.showUploadFromFileMenu) {
      this.hideAllMenu();
    }
  }

  onRightClick(
    event: MouseEvent,
    rowData: any,
    rowIndex: number,
    selectedVariable: string,
    tableData: any,
    menuName?: string
  ) {
    const targetElement = event?.target as HTMLElement;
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
        this.showImportSurveyFomDatagridMenu = false;
        this.importGridMenu = false;
        this.showEnabledMenu = false;
        this.showUploadFromFileMenu = false;
      } else if (menuName == 'showImportSurveyFomDatagridMenu') {
        this[menuName] = true;
        this.showMenu = false;
        this.importGridMenu = false;
        this.showEnabledMenu = false;
        this.showUploadFromFileMenu = false;
      } else if (menuName == 'importGridMenu') {
        this[menuName] = true;
        this.showMenu = false;
        this.showImportSurveyFomDatagridMenu = false;
        this.showEnabledMenu = false;
        this.showUploadFromFileMenu = false;
      } else if (menuName == 'showUploadFromFileMenu') {
        this.showUploadFromFileMenu = true;
        this.showMenu = false;
        this.showImportSurveyFomDatagridMenu = false;
        this.importGridMenu = false;
        this.showEnabledMenu = false;
      }

      this.menuPosition = this.contextMenuService.menuPosition;
    }
  }

  onRightClickEnabledColumn(
    event: MouseEvent,
    rowData: any,
    rowIndex: number,
    selectedVariable: string,
    tableData: any
  ) {
    const targetElement = event?.target as HTMLElement;
    if (targetElement.closest('nz-table')) {
      event.preventDefault();
      event.stopPropagation();

      if (this[selectedVariable] && this[selectedVariable].length <= 1 && rowData) {
        this.contextMenuService.selectRow(event, rowData, rowIndex, tableData);
        this[selectedVariable] = this.contextMenuService.getSelectedData();
      }

      this.contextMenuService.openMenu(event);
      this.showEnabledMenu = true;
      this.showMenu = false;
      this.showImportSurveyFomDatagridMenu = false;
      this.importGridMenu = false;
      this.menuPosition = this.contextMenuService.menuPosition;
    }
  }
  selectAllRawSurveys(): void {
    if (this.selectedRawSurveysData.length === this.filteredRawSurveyArr.length) {
      this.selectedRawSurveysData = [];
    } else {
      this.selectedRawSurveysData = [...this.filteredRawSurveyArr];
    }
  }

  selectAllUploadFromFileSurveys(): void {
    if (this.selectedRawSurveysDataForUploadFromFile.length === this.uploadedRawSurveyFromFile.length) {
      this.selectedRawSurveysDataForUploadFromFile = [];
    } else {
      this.selectedRawSurveysDataForUploadFromFile = [...this.uploadedRawSurveyFromFile];
    }
  }

  hideAllMenu() {
    this.contextMenuService.closeMenu();
    this.showMenu = false;
    this.showImportSurveyFomDatagridMenu = false;
    this.importGridMenu = false;
    this.showEnabledMenu = false;
    this.showUploadFromFileMenu = false;
  }

  onSelectRow(
    event: MouseEvent,
    rowData: any,
    rowIndex: number,
    selectedVariable: string,
    tableData: any,
    menuName?: string
  ) {
    this[menuName] = false;

    // Check if Ctrl key is pressed for toggle selection
    if (event.ctrlKey) {
      // If a Ctrl+Drag just occurred, skip toggle — drag already handled selection
      if (this.wasDragging) {
        this.wasDragging = false;
        this.hideAllMenu();
        return;
      }
      // Toggle selection: add if not selected, remove if already selected
      const index = this[selectedVariable].findIndex(item => item.Id === rowData.Id);
      if (index > -1) {
        // Already selected, remove it
        this[selectedVariable].splice(index, 1);
      } else {
        // Not selected, add it
        this[selectedVariable].push(rowData);
      }
      this.cdr.detectChanges();
    } else {
      // Normal click without Ctrl - use contextMenuService for range selection logic
      // but maintain our own selection array to avoid cross-tab interference
      this.contextMenuService.selectRow(event, rowData, rowIndex, tableData);
      const selectedData = this.contextMenuService.getSelectedData();

      // Only update this component's selection array (don't share with other tabs)
      this[selectedVariable] = [...selectedData];
    }

    this.hideAllMenu();
  }

  clearSelection(selectedVariable: string): void {
    this[selectedVariable] = [];
  }

  isSelected(rowData: any, selectedVariable: string): boolean {
    return this[selectedVariable].includes(rowData);
  }

  // Drag selection methods
  onRowMouseDown(e: MouseEvent, row: any, idx: number, sv: string, td: any): void {
    // Ignore right-click (button 2) to allow context menu
    if (e.button === 2) return;
    
    const el = e.target as HTMLElement;
    if (['INPUT', 'SELECT', 'TEXTAREA', 'BUTTON', 'A'].includes(el.tagName) || 
        el.closest('.ant-select, .ant-input, .ant-btn, .custom-select, .underline, .editable-text')) return;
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
    this.cdr.detectChanges();
  }

  onRowMouseEnter(e: MouseEvent, row: any, idx: number, sv: string, td: any): void {
    // Don't process drag selection if dimensions are updating
    if (this.isUpdatingDimensions) return;
    
    if (this.dragStartIdx === -1 || 
        (e.target as HTMLElement).closest('.ant-select, .ant-input, .ant-btn, .custom-select, .underline, .editable-text')) return;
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
    this.cdr.detectChanges();
  }

  @HostListener('document:mouseup')
  onDocumentMouseUp(): void {
    this.dragStartIdx = -1;
    this.dragPreservedSelection = [];
  }

  // Right Menu & Selection refactor code //

  public isInsideTable: boolean = false;
  private isActiveTab: boolean = false; // Track if this component's tab is active
  private needsRefresh: boolean = false; // Defer data reload when tab is hidden
  private isUpdatingDimensions: boolean = false; // Prevent rapid multiple updates
  private _scrollRetryCount: number = 0; // Retry counter for updateScrollDimensions

  @HostListener('document:keydown', ['$event'])
  onKeyDown(event: KeyboardEvent): void {
    // Handle Ctrl+A for Select All
    if (event.ctrlKey && (event.key === 'a' || event.key === 'A')) {

      // Check if any modal is open and handle accordingly
      if (this.isImportTemplateVissibleforInternalUser) {
        event.preventDefault();
        this.selectedImportTemplateData = this.uploadedResultData?.ImportGridData?.Rows || [];
        this.cdr.detectChanges();
        return;
      }

      if (this.isImportSurveyFromFileModalVisible) {
        event.preventDefault();
        this.selectedRawSurveysDataForUploadFromFile = [...this.uploadedRawSurveyFromFile];
        this.cdr.detectChanges();
        return;
      }

      if (this.isImportSurveyFomDatagridVisible) {
        event.preventDefault();
        this.selectedImportSurveyDatagrid = [...this.filteredImportSurveyArr];
        this.cdr.detectChanges();
        return;
      }

      if (this.isImportFromInsiteModalVisible) {
        // Don't handle Ctrl+A when InSite modal is open - let InSite component handle it
        return;
      }

      // Only select all in main table if this tab is active
      if (!this.isActiveTab) {
        return;
      }

      // If no modal is open and this tab is active, select all in main table
      event.preventDefault();
      this.selectedRawSurveysData = [...this.filteredRawSurveyArr];
      this.cdr.detectChanges();
    }

    // Handle Ctrl+C for Copy
    if (event.ctrlKey && (event.key === 'c' || event.key === 'C')) {
      // Only copy if this tab is active and there are selected surveys
      if (!this.isActiveTab) {
        return;
      }

      // Don't copy if a modal is open (let modal handle its own copy)
      if (this.isImportTemplateVissibleforInternalUser ||
        this.isImportSurveyFromFileModalVisible ||
        this.isImportSurveyFomDatagridVisible ||
        this.isImportFromInsiteModalVisible) {
        return;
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

  getDecimalFormat(header: any): string {
    const currentWellUnitSystem = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem;
    return this._unitsHandlingService.getDecimalFormat(currentWellUnitSystem, header.FormatType, header.FriendlyName);
  }

  formatValueNoCommas(value: any, header: any): string {
    if (value == null || value == undefined) return '';
    const numericValue = parseFloat(value);
    if (isNaN(numericValue)) return value.toString();

    const currentWellUnitSystem = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem;
    return this._unitsHandlingService.formatNumberNoCommas(numericValue, currentWellUnitSystem, header.FormatType, header.FriendlyName);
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

    // Fall back to the generic unit label for distance/length measurements
    return isMetric ? 'm' : 'ft'; // Default fallback for length measurements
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
   * Updates scroll dimensions based on parent container height.
   * Only runs when this component is the active tab to avoid overwriting
   * the shared tableScroll with stale measurements from a detached view.
   */
  async updateScrollDimensions(): Promise<void> {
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
      if (!this._scrollRetryCount) this._scrollRetryCount = 0;
      if (this._scrollRetryCount < 8) {
        this._scrollRetryCount++;
        const delay = this._scrollRetryCount * 200;
        setTimeout(() => this.updateScrollDimensions(), delay);
        return;
      }
      this._scrollRetryCount = 0;
      const wellPageDiv = document.getElementById('wellPageDiv');
      const contentDivHeight = wellPageDiv ? wellPageDiv.clientHeight : window.innerHeight;
      const fixedOffset = 140;
      tableBodyHeight = contentDivHeight - fixedOffset;
    }
    
    this._scrollRetryCount = 0;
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
    }, 150);
  }

  /**
   * Updates table height when scroll dimensions change
   */
  private updateTableHeight(): void {
    setTimeout(() => {
      if (this.nzTableComponent?.cdkVirtualScrollViewport) {
        const viewport = this.nzTableComponent.cdkVirtualScrollViewport;

        // Force viewport to recalculate its size with new dimensions
        viewport.checkViewportSize();

        // Trigger change detection to apply new scroll dimensions
        this.cdr.detectChanges();
      }
    }, 0);
  }

  /**
   * Scrolls the table to the bottom
   */
  private scrollToBottom(): void {
    setTimeout(() => {
      if (this.nzTableComponent?.cdkVirtualScrollViewport) {
        const viewport = this.nzTableComponent.cdkVirtualScrollViewport;
        const dataLength = this.filteredRawSurveyArr?.length || 0;

        if (dataLength > 0) {
          // Scroll to the last item in the table
          viewport.scrollToIndex(dataLength - 1);
          this.cdr.detectChanges();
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

  private markSurveysAsNewOrExisting(surveys: RawSurvey[]): void {
    if (!surveys || surveys.length === 0) return;

    surveys.forEach(survey => {
      survey.IsNew = !survey.Id;
    });
  }
  
  onQueryInsite(): void {
    this.hideAllMenu();
    this.isImportFromInsiteModalVisible = true;
  }

  onInsiteImportComplete(data: any): void {
    if (!data || data.action !== 'import') {
      return;
    }

    // Prepare payload (same structure as file import)
    const payload: any = {
      CompressedWell: this._internalUserCommonService.getCompressSelectedWellData(),
      selectedRawSurveys: data.selectedRawSurveys,
      selectedRun: data.selectedRun,
      AutoProcessSurvey: this.isAutoProcessEnabled,
      IsAutoProcessed: this.isAutoProcessEnabled
    };

    // Show loading indicator
    loadingServiceShow(1, 'addwellbtn', true, 
      `Importing ${data.surveyCount} survey(s) from InSite`, 
      'Press Esc key to cancel');
    
    let importSubscription: Subscription | null = null;
    
    // Setup ESC key listener to cancel import
    const escKeyListener = (event: KeyboardEvent) => {
      if (event.key === 'Escape') {
        if (importSubscription) {
          importSubscription.unsubscribe();
          importSubscription = null;
        }
        loadingServiceHide('addwellbtn');
        this._notification.warning('Survey Import', 'The survey import process has been canceled.');
        window.removeEventListener('keydown', escKeyListener);
      }
    };
    window.addEventListener('keydown', escKeyListener);

    // Call the same API endpoint as file import
    importSubscription = this._communicationService.submitImportSurveysFromFile(payload)
      .pipe(takeUntil(this.destroy$))
      .subscribe({

      next: (response) => {

        window.removeEventListener('keydown', escKeyListener);
        loadingServiceHide('addwellbtn');
        
        if (response.Success) {

          this._notification.success('Success', 
            `${data.surveyCount} survey(s) imported successfully to Run ${data.runNumber}`);

          // Update the well data (same as file import)
          this.updateExcelData(response);
          
          // Mark well as modified
          this._internalUserCommonService.wellModifiedStatus(
            this._internalUserCommonService.selectedWellDataForInternalUser.Id,
            true
          );
        } else {
          this._notification.error('Error', response.Message || 'Failed to import surveys from InSite');
        }
      },
      error: (error) => {
        window.removeEventListener('keydown', escKeyListener);
        loadingServiceHide('addwellbtn');
        this._internalUserCommonService.errorHandeling(error);
      }
    });
  }
}

