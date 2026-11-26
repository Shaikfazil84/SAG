import { ChangeDetectorRef, Component, HostListener, signal, ViewChild } from '@angular/core';
import { NzResizableModule, NzResizeEvent } from 'ng-zorro-antd/resizable';
import { NzTableComponent, NzTableModule, NzTableQueryParams } from 'ng-zorro-antd/table';
import { Observable, Subject, map, takeUntil } from 'rxjs';
import { CommunicationService } from 'src/app/services/communication.service';
import _ from 'lodash';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { Run } from 'src/app/models/Runs';
import { NzTransferModule, TransferChange, TransferItem } from 'ng-zorro-antd/transfer';
import { MxSAzimuthTypeEnum } from 'src/app/enums/MxSAzimuthTypeEnum';
import { MxSFormatType } from 'src/app/enums/MxSFormatTypeEnum';
import { MxSIcarusSolution } from 'src/app/enums/MxSIcarusSolution';
import { MxSInclinationSolutionType } from 'src/app/enums/MxSInclinationSolutionType';
import { MxSLogicalConditionEnum } from 'src/app/enums/MxSLogicalConditionEnum';
import { MxSOperatorsEnum } from 'src/app/enums/MxSOperatorsEnum';
import { MxSPrimaryOrSecondary } from 'src/app/enums/MxSPrimaryOrSecondary';
import { MxSPumpStatusFilter } from 'src/app/enums/MxSPumpStatusFilter';
import { MxSSagCorrectionLevel } from 'src/app/enums/MxSSagCorrectionLevel';
import { MxSSolutionService } from 'src/app/enums/MxSSolutionService';
import { MxSSolutionType } from 'src/app/enums/MxSSolutionType';
import { MxSToolTypeOptions } from 'src/app/enums/MxSToolTypeOptions';
import { MxSUnitSystemEnum } from 'src/app/enums/MxSUnitSystemEnum';
import { RunService } from 'src/app/services/run.service';
import { CommonService } from 'src/app/services/common.service';
import { UserStateService } from 'src/app/services/user-state.service';
import { ColumnSettings, PageTableSettings } from 'src/app/models/user-state.model';
import { initializeHybridUserState, HybridStateConfig } from 'src/app/core/user-state.mixin';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule } from '@angular/forms';
import { NzMenuModule } from 'ng-zorro-antd/menu';
import { NzModalModule, NzModalService } from 'ng-zorro-antd/modal';
import { RunSolutionJsonService } from 'src/app/services/run-solution-json.service';
import { NzSwitchModule } from 'ng-zorro-antd/switch';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { MxSConstant } from 'src/app/constants/MxSConstant';
import { UnitFromatPipe } from 'src/app/pipes/unit-fromat.pipe';
import { UnitsHandlingService } from 'src/app/services/units-handling.service';
import { CdkDragDrop, DragDropModule, moveItemInArray } from '@angular/cdk/drag-drop';
import { DraggableModalDirective } from 'src/app/directives/draggable-modal.directive';

@Component({
  selector: 'app-show-runs',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, NzTableModule, NzResizableModule, NzMenuModule, NzTransferModule, NzModalModule, NzSwitchModule, NzButtonModule, UnitFromatPipe, DragDropModule, DraggableModalDirective],
  templateUrl: './show-runs.component.html',
  styleUrl: './show-runs.component.less'
})

export class ShowRunsComponent {

  @ViewChild('virtualTable', { static: false }) nzTableComponent?: NzTableComponent<any>;

  // User state management
  private userStateManager: any;
  private currentWellId: string | null = null;

  public filteredRunList: Array<Run> = new Array<Run>()
  private destroy$ = new Subject<boolean>();
  public sortName: string | null = null;
  public sortValue: string | null = null;

  public showRunMenubar: boolean = false;
  public lastSelectedRunRow: number;
  public runMenuPosition = { x: 0, y: 0 };

  // Enums
  public solutionTypeList = MxSSolutionType;
  public pumpsStatusList = MxSPumpStatusFilter;
  public toolTypeOptions = MxSToolTypeOptions;
  public primaryOrSecondaryOptions = MxSPrimaryOrSecondary;
  public sagCorrectionLevelOptions = MxSSagCorrectionLevel;
  public serviceOptions = MxSSolutionService;
  public inclinationSolutionType = MxSInclinationSolutionType;
  public azimuthType = MxSAzimuthTypeEnum;
  public icarusSolution = MxSIcarusSolution;
  public operatorsEnum = MxSOperatorsEnum;
  public logicalConditionEnum = MxSLogicalConditionEnum;
  public unitSystemEnum = MxSUnitSystemEnum;
  public formatTypeEnum = MxSFormatType;
  public showRunMenu = false;
  public menuPosition = { x: 0, y: 0 };
  public isTransferListModified = signal<boolean>(true);

  // Table resize properties
  public runTableHeight: number = 150; // Default height in pixels for Run table
  public maxTableHeight: number = window.innerHeight * 0.8; // 80% of viewport height

  constructor(private _communicationService: CommunicationService,
    public _internalUserCommonService: InternalUserCommonService,
    public _runService: RunService,
    public _commonService: CommonService,
    private _modalService: NzModalService,
    private cdr: ChangeDetectorRef,
    public _runSolutionJsonService: RunSolutionJsonService,
    private _unitsHandlingService: UnitsHandlingService,
    public _userStateService: UserStateService
  ) {
    // this.loadWellRunHeaders();
    this.applyFilters();
    this.selectDefaultRun()
    this.checkTransferListModified();



    this._internalUserCommonService.isRunNumberUpdated.pipe(takeUntil(this.destroy$)).subscribe(data => {
      // Check if well changed before applying filters
      this.checkWellChange();
      this.applyFilters();
      this.cdr.detectChanges();
      // this.selectDefaultRun()
    })

    this._internalUserCommonService.isSurveyUpdated.pipe(takeUntil(this.destroy$)).subscribe(data => {
      // Check if well changed before applying filters
      this.checkWellChange();
      this.applyFilters();
      this.selectDefaultRun()
      this.cdr.detectChanges()
    })

    // Subscribe to survey selection changes for bi-directional sync
    // When surveys are selected, this will trigger visual update of selected run
    this._internalUserCommonService.surveySelectionChanged.pipe(takeUntil(this.destroy$)).subscribe(() => {
      this.cdr.detectChanges();
    })
  }

  ngOnInit(): void {
    // Store initial well ID
    const wellId = this._internalUserCommonService.selectedWellDataForInternalUser?.Id;
    
    // Only initialize if we have a valid well ID
    if (!wellId) {
      console.warn('[Runs] No well ID available in ngOnInit, skipping state initialization');
      return;
    }
    
    this.currentWellId = wellId;
    
    // Initialize user state management with global key
    this.initializeStateManager();
  }

  /**
   * Initialize the user state manager with HYBRID storage
   * - Column config (visibility, width, order) → GLOBAL (applies to ALL wells)
   * - Table settings (height, scroll, sort) → WELL-SPECIFIC (per well)
   */
  private initializeStateManager(): void {
    const hybridConfig: HybridStateConfig<PageTableSettings> = {
      // Extract GLOBAL settings (column configuration)
      extractGlobalSettings: (state: PageTableSettings) => {
        // Return the FULL headers array for backward compatibility
        return this._runSolutionJsonService.runsHeaders;
      },
      
      // Extract WELL-SPECIFIC settings (table height, scroll, sort)
      extractWellSettings: (state: PageTableSettings) => ({
        tableHeight: state.tableHeight,
        scrollTop: state.scrollTop,
        sortField: state.sortField,
        sortOrder: state.sortOrder
      }),
      
      // Merge global + well settings back into component state
      mergeSettings: (globalSettings: any, wellSettings: any) => {
        // globalSettings can be full headers array or columns object
        let columns: any[] = [];
        if (Array.isArray(globalSettings)) {
          // It's the full headers array from localStorage
          columns = globalSettings.map((header: any, index: number) => ({
            name: header.FriendlyName,
            width: `${header.ColumnWidth}px`,
            visible: header.Visible !== false,
            order: header.Order !== undefined ? header.Order : index
          }));
        } else if (globalSettings?.columns) {
          columns = globalSettings.columns;
        } else {
          columns = this._runSolutionJsonService.runsHeaders.map((header, index) => ({
            name: header.FriendlyName,
            width: `${header.ColumnWidth}px`,
            visible: header.Visible !== false,
            order: index
          }));
        }
        
        const merged: PageTableSettings = {
          columns: columns,
          tableHeight: wellSettings?.tableHeight || this.runTableHeight,
          scrollTop: wellSettings?.scrollTop || 0,
          sortField: wellSettings?.sortField,
          sortOrder: wellSettings?.sortOrder
        };
        return merged;
      }
    };

    this.userStateManager = initializeHybridUserState<PageTableSettings>(
      'runs',
      this,
      () => ({
        columns: this._runSolutionJsonService.runsHeaders.map((header, index) => ({
          name: header.FriendlyName,
          width: `${header.ColumnWidth}px`,
          visible: header.Visible !== false,
          order: index
        })),
        tableHeight: this.runTableHeight,
        scrollTop: this.nzTableComponent?.cdkVirtualScrollViewport?.measureScrollOffset('top') || 0,
        sortField: this.sortName || undefined,
        sortOrder: (this.sortValue as 'asc' | 'desc') || undefined
      }),
      (settings) => {
        if (!settings) return;
        
        // Apply GLOBAL column settings (from all wells)
        if (settings.columns) {
          settings.columns.forEach(savedCol => {
            const header = this._runSolutionJsonService.runsHeaders.find(h => h.FriendlyName === savedCol.name);
            if (header) {
              header.ColumnWidth = parseInt(savedCol.width || '100');
              header.Visible = savedCol.visible !== false;
              if (savedCol.order !== undefined) header.Order = savedCol.order;
            }
          });
          
          // Sort by saved order before regenerating transfer list
          this._runSolutionJsonService.runsHeaders.sort((a, b) => (a.Order || 0) - (b.Order || 0));
          // Regenerate transfer list to sync with restored column order
          const restoredRunsRight = this._runSolutionJsonService.runsHeaders
            .filter(h => h.Visible && h.Variable !== 'SLNumber')
            .map(header => ({ key: header.columnKey, title: header.FriendlyName || 'Unknown Title', direction: 'right' as any }));
          const restoredRunsLeft = this._runSolutionJsonService.runsHeaders
            .filter(h => !h.Visible && h.Variable !== 'SLNumber')
            .map(header => ({ key: header.columnKey, title: header.FriendlyName || 'Unknown Title', direction: 'left' as any }))
            .sort((a, b) => a.title.localeCompare(b.title));
          this._runSolutionJsonService.runsHeadersList = [...restoredRunsLeft, ...restoredRunsRight];
          this._runSolutionJsonService.runsHeaderTempArr = _.cloneDeep(this._runSolutionJsonService.runsHeaders);
        }
        
        // Apply WELL-SPECIFIC settings (per well)
        if (settings.tableHeight) this.runTableHeight = settings.tableHeight;
        if (settings.sortField) {
          this.sortName = settings.sortField;
          this.sortValue = settings.sortOrder || 'asc';
        }
        if (settings.scrollTop !== undefined) {
          setTimeout(() => {
            this.nzTableComponent?.cdkVirtualScrollViewport?.scrollToOffset(settings.scrollTop || 0);
          }, 100);
        }
        setTimeout(() => this.cdr.detectChanges(), 0);
      },
      hybridConfig,
      () => {
        // Reset to defaults - restore from default array
        this._runSolutionJsonService.runsHeaders = _.cloneDeep(this._runSolutionJsonService.runsHeaderDefaultArr);
        this.runTableHeight = 150;
        this.sortName = null;
        this.sortValue = null;
        
        // Regenerate transfer list for defaults
        this._runSolutionJsonService.runsHeadersList = this._runSolutionJsonService.runsHeaderDefaultArr
          .filter(header => header.Variable !== 'SLNumber')
          .map(header => ({
            key: header.columnKey,
            title: header.FriendlyName || 'Unknown Title',
            direction: header.Visible ? 'right' : 'left'
          }));
        this._runSolutionJsonService.runsHeaderTempArr = _.cloneDeep(this._runSolutionJsonService.runsHeaderDefaultArr);
        
        // Trigger change detection
        setTimeout(() => this.cdr.detectChanges(), 0);
      }
    );
  }

  onResize({ width }: NzResizeEvent, FriendlyName: string): void {
    // Check for well change before saving
    this.checkWellChange();
    
    this._runSolutionJsonService.runsHeaders = this._runSolutionJsonService.runsHeaders.map(header => {
      if (header.FriendlyName === FriendlyName) {
        return { ...header, ColumnWidth: width };
      } else {
        return header;
      }
    });
    
    // ✅ Save to user state
    this.userStateManager.save();
  }

  // Column reordering handler for drag-drop functionality
  dropRunColumn(event: CdkDragDrop<string[]>): void {
    // Check for well change before saving
    this.checkWellChange();
    
    moveItemInArray(this._runSolutionJsonService.runsHeaders, event.previousIndex, event.currentIndex);
    
    // Save to localStorage (legacy support)
    localStorage.setItem(
      'runsHeaders',
      JSON.stringify(this._runSolutionJsonService.runsHeaders)
    );
    
    // ✅ Save to user state
    this.userStateManager.save();
    
    this.cdr.detectChanges();
  }

  /**
   * Check if well changed and reload settings if needed
   */
  private checkWellChange(): void {
    const newWellId = this._internalUserCommonService.selectedWellDataForInternalUser?.Id;
    if (newWellId && this.currentWellId !== newWellId) {
      this.currentWellId = newWellId;
      if (this.userStateManager) {
        this.userStateManager.reload();
        // Schedule change detection after current cycle to avoid assertion errors
        setTimeout(() => this.cdr.detectChanges(), 0);
      }
    }
  }

  trackByIndex(_: number, data: any): number {
    return data.index;
  }

  ngAfterViewInit(): void {
    // Check for well change when view initializes
    this.checkWellChange();
    
    // If state manager wasn't initialized in ngOnInit (well ID not available),
    // initialize it now
    if (!this.userStateManager) {
      const wellId = this._internalUserCommonService.selectedWellDataForInternalUser?.Id;
      if (wellId) {
        this.currentWellId = wellId;
        this.initializeStateManager();
      }
    }
    
    this.nzTableComponent?.cdkVirtualScrollViewport?.scrolledIndexChange
      .pipe(takeUntil(this.destroy$))
      .subscribe((data: number) => {
        this.userStateManager?.save();
      });
  }

  sortTableData(params: NzTableQueryParams): void {
    // Check for well change before sorting
    this.checkWellChange();
    
    const { sort } = params;
    const currentSort = sort.find((item) => item.value !== null);
    this.sortName = (currentSort && currentSort.key) || null;
    this.sortValue = (currentSort && currentSort.value) || null;
    this.applyFilters();
    
    // ✅ Save sort preferences
    this.userStateManager?.save();
  }

  sortListBasedOnRunNumber(): void {
    this.filteredRunList.sort((a, b) => {
      const runNumberA = Number(a.RunNumber);
      const runNumberB = Number(b.RunNumber);
      return runNumberA - runNumberB;
    });
  }


  applyFilters(): void {
    // Check for well change before applying filters
    this.checkWellChange();
    
    this.filteredRunList = [...this._internalUserCommonService.selectedWellDataForInternalUser.Runs]
    
    // Ensure ShowEnd is true when EndDepth equals MaximumDepth
    // and calculate AverageReturnTimeForRun for each run
    this.filteredRunList.forEach(run => {
      if (Number(run.EndDepth) === MxSConstant.MaximumDepth) {
        run.ShowEnd = true;
      }
      // Calculate and set average return time for the run
      this.updateAverageReturnTime(run);
    });
    
    if (this.sortName && this.sortName.trim() !== '') {
      this.sortFilteredWellList();
    } else {
      this.sortListBasedOnRunNumber();
    }
    // this.selectDefaultRun();

  }

  selectDefaultRun() {
    if (this.filteredRunList && this.filteredRunList.length > 0) {
      // Try to preserve the currently selected run (e.g. after save/refresh)
      const currentRunId = this._internalUserCommonService.selectedRun?.Id;
      const currentRunNumber = this._internalUserCommonService.selectedRun?.RunNumber;
      const restoredRun = currentRunId
        ? this.filteredRunList.find(r => r.Id === currentRunId)
          || this.filteredRunList.find(r => r.RunNumber === currentRunNumber)
        : null;

      // Use restored run if found, otherwise fall back to the last run (highest run number)
      this._internalUserCommonService.selectedRun = restoredRun || this.filteredRunList[this.filteredRunList.length - 1];
      this.lastSelectedRunRow = this.filteredRunList.findIndex(r => r === this._internalUserCommonService.selectedRun);
    }
    else {
      this._internalUserCommonService.selectedRun = null;
    }
    // this._internalUserCommonService.isRunNumberUpdated.emit(true)
  }


  sortFilteredWellList(): void {
    if (typeof this.sortName === 'string' && this.sortName.trim() !== '') {
      this.filteredRunList.sort((a, b) => {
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
      this.sortListBasedOnRunNumber();
    }
  }


  isDate(value: any): boolean {
    return value instanceof Date || /^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(\.\d{3})?Z$/.test(value);
  }

  ngOnDestroy(): void {
    this.destroy$.next(true);
    this.destroy$.complete();
  }

  getVariableValue(run: any, variable: string, enumType: any, isDecimal: any, isDate: boolean): any {
    const keys = variable.split('.');
    let value = run;
    for (const key of keys) {
      value = value[key];
    }

    if (variable === 'EndDepth') {
      if (run.EndDepth === MxSConstant.MaximumDepth && run.ShowEnd === false) {
        value = MxSConstant.MaximumDepth;
      }
      else if (run.EndDepth === MxSConstant.MaximumDepth || run.ShowEnd) {
        value = 'End';
      }
      else {
        value = run.EndDepth;
      }
    }


    if (enumType) {
      return this[enumType][value];
    }
    if (isDate) {
      value = this._internalUserCommonService.formatDateToDDMMMYY(value);
      return value;
    }

    // Handle ToolfaceOffset formatting BEFORE generic decimal check
    if (variable === 'ToolfaceOffset' && value != null && !isNaN(value)) {
      return parseFloat(value).toFixed(2);
    }

    // Generic decimal formatting for other fields
    if (isDecimal && typeof value === 'number') {
      return value;
    }
    
    return value;
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent) {
    if (this.showRunMenubar) {
      this.hideRunMenu();
    }
    if (event.button === 0) {
      this.hideRunMenu();
    }
  }

  onRunRightClick(event: MouseEvent) {
    event.preventDefault();
    event.stopPropagation();
    if (this._internalUserCommonService.selectedRun) {
      this.showRunMenubar = true;
      this.showRunMenu = false;
      this.runMenuPosition = { x: event.clientX, y: event.clientY };
    } else {
      this.showRunMenubar = false;
    }
  }

  onColumnRightClick(event: MouseEvent) {
    event.preventDefault();
    event.stopPropagation();
    this.showRunMenu = true;
    this.showRunMenubar = false;
    this.runMenuPosition = { x: event.clientX, y: event.clientY };
  }


  private isClickInsideMenu(event: MouseEvent): boolean {
    const clickedElement = event.target as HTMLElement;
    return !!clickedElement.closest('.right-menu') || !!clickedElement.closest('.nz-table');
  }

  hideRunMenu() {
    this.showRunMenubar = false;
    this.showRunMenu = false;
  }


  onRunSelectRow(event: MouseEvent, rowData: any, rowIndex: number): void {
    this._internalUserCommonService.selectedRun = rowData;
    this.lastSelectedRunRow = rowIndex;
    this._internalUserCommonService.isRunNumberUpdated.emit(true)
    this._internalUserCommonService.isSolutionUpdated.emit(true)

    // Clear survey selection when run is manually selected (bi-directional sync)
    // This prevents confusion when user switches runs
    this._internalUserCommonService.selectedSurveysCount = 0;
    this._internalUserCommonService.surveySelectionChanged.emit(0);
  }


  confirmDeleteRun(): void {
    this.getUserConfirmStatus(`The entire Run including solutions and surveys will be permanently deleted. Are you sure you want to delete the selected Run? `, 'Yes', 'No', '').pipe(takeUntil(this.destroy$)).subscribe((confirmStatus: boolean) => {
      if (confirmStatus) {
        this.deleteRun();
      }
    });
  }

  deleteRun() {
    let runIndex = this._internalUserCommonService.selectedWellDataForInternalUser.Runs.findIndex(x => x.Id == this._internalUserCommonService.selectedRun.Id)
    if (runIndex > -1) {
      this._internalUserCommonService.selectedWellDataForInternalUser.Runs.splice(runIndex, 1);
      // this._internalUserCommonService.isRunNumberUpdated.emit(true)
      // this._internalUserCommonService.isSolutionUpdated.emit(true)
      this._runService.showNotification(`${this._internalUserCommonService.selectedRun.RunNumber}'` + ' ' + 'Run has been deleted')
      this._internalUserCommonService.updateWellData(this._internalUserCommonService.selectedWellDataForInternalUser, this._internalUserCommonService.selectedWellDataForInternalUser.Id)
      this._internalUserCommonService.wellModifiedStatus(this._internalUserCommonService.selectedWellDataForInternalUser.Id, true)
      this.selectDefaultRun()
      // this._internalUserCommonService.isSurveyUpdated.emit(true)
      // this._internalUserCommonService.isChartDataUpdated.emit(true)
    }
  }

  clearRunSelection(): void {
    this._internalUserCommonService.selectedRun = null;
    this.lastSelectedRunRow = null;
  }

isRunSelected(rowData: any): boolean {
  return this._internalUserCommonService.selectedRun == rowData;
}

  public getUserConfirmStatus(title: string, okText: string, cancelText: string, content: string): Observable<boolean> {
    let confirmStatus: boolean = false;
    return this._modalService.confirm(
      {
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
        }
      }).afterClose.pipe(map(() => {
        return confirmStatus;
      }));
  }

  filterOption = (inputValue: string, item: any) => {
    return item.title.toLowerCase().indexOf(inputValue.toLowerCase()) > -1;
  }

  onRunDoubleClick(): void {
    this._internalUserCommonService.verticalTabselectedTabIndex = 1;
  }

  //Runs Column Option code
  onColumnOptionCancel() {
    this._runSolutionJsonService.isRunsColumnOptionVissible = false;
    const cancelRightHeaders = this._runSolutionJsonService.runsHeaders
      .filter(h => h.Visible && h.Variable !== 'SLNumber')
      .map(header => ({ key: header.columnKey, title: header.FriendlyName || 'Unknown Title', direction: 'right' as any }));
    const cancelLeftHeaders = this._runSolutionJsonService.runsHeaders
      .filter(h => !h.Visible && h.Variable !== 'SLNumber')
      .map(header => ({ key: header.columnKey, title: header.FriendlyName || 'Unknown Title', direction: 'left' as any }))
      .sort((a, b) => a.title.localeCompare(b.title));
    this._runSolutionJsonService.runsHeadersList = [...cancelLeftHeaders, ...cancelRightHeaders];
    this._runSolutionJsonService.runsHeaderTempArr = _.cloneDeep(this._runSolutionJsonService.runsHeaders);
    this.checkTransferListModified();
  }

  change(transferredList: TransferChange): void {
    const runsList = this._runSolutionJsonService.runsHeadersList;
    const movedTitles = new Set(transferredList.list.map((item: TransferItem) => item['title']));
    const existingRightItems = runsList.filter(
      i => (i as any).direction === 'right' && !movedTitles.has(i['title'])
    );
    transferredList.list.forEach((item: TransferItem) => {
      const index = runsList.findIndex(x => x['title'] === item['title']);
      if (index > -1) {
        (runsList[index] as any).direction = transferredList.to === 'right' ? 'right' : 'left';
      }
    });
    const leftItems = runsList.filter(i => (i as any).direction === 'left');
    leftItems.sort((a, b) => a.title.localeCompare(b.title));
    if (transferredList.to === 'right') {
      const newlyAdded = runsList.filter(i => (i as any).direction === 'right' && movedTitles.has(i['title']));
      this._runSolutionJsonService.runsHeadersList = [...leftItems, ...existingRightItems, ...newlyAdded];
    } else {
      this._runSolutionJsonService.runsHeadersList = [...leftItems, ...existingRightItems];
    }
    this.checkTransferListModified();
  }

  checkTransferListModified(): void {
    const isModified = this._runSolutionJsonService.runsHeaderDefaultArr.some(original => {
      const listItem = this._runSolutionJsonService.runsHeadersList.find(h => h['key'] === original.columnKey);
      return listItem && ((listItem as any).direction === 'right') !== original.Visible;
    });
    this.isTransferListModified.set(isModified);
  }

  get exactlyOneSelectedRunColumn(): boolean {
    const selected = this._runSolutionJsonService.runsHeadersList
      .filter(i => (i as any).direction === 'right' && (i as any).checked);
    return selected.length === 1;
  }

  moveRunColumnUp(): void {
    const list = this._runSolutionJsonService.runsHeadersList;
    const rightItems = list.filter(i => (i as any).direction === 'right');
    const selected = rightItems.filter(i => (i as any).checked);
    if (selected.length !== 1) return;
    const idx = rightItems.findIndex(i => i['title'] === selected[0]['title']);
    if (idx <= 0) return;
    [rightItems[idx - 1], rightItems[idx]] = [rightItems[idx], rightItems[idx - 1]];
    const leftItems = list.filter(i => (i as any).direction === 'left');
    this._runSolutionJsonService.runsHeadersList = [...leftItems, ...rightItems];
  }

  moveRunColumnDown(): void {
    const list = this._runSolutionJsonService.runsHeadersList;
    const rightItems = list.filter(i => (i as any).direction === 'right');
    const selected = rightItems.filter(i => (i as any).checked);
    if (selected.length !== 1) return;
    const idx = rightItems.findIndex(i => i['title'] === selected[0]['title']);
    if (idx >= rightItems.length - 1) return;
    [rightItems[idx + 1], rightItems[idx]] = [rightItems[idx], rightItems[idx + 1]];
    const leftItems = list.filter(i => (i as any).direction === 'left');
    this._runSolutionJsonService.runsHeadersList = [...leftItems, ...rightItems];
  }

  defaultColumnOptions() {
    this.getUserConfirmStatus(`Are you sure you want to reset to 'Default' columns? `, 'Yes', 'No', '').pipe(takeUntil(this.destroy$)).subscribe((confirmStatus: boolean) => {
      if (confirmStatus) {
        const allHeaders = this._runSolutionJsonService.runsHeaderDefaultArr
          .filter(header => header.Variable !== 'SLNumber')
          .map(header => ({
            key: header.columnKey,
            title: header.FriendlyName || 'Unknown Title',
            direction: header.Visible ? 'right' : 'left'
          }));
        const rightItems = allHeaders.filter(h => h.direction === 'right');
        const leftItems = allHeaders.filter(h => h.direction === 'left');
        leftItems.sort((a, b) => a.title.localeCompare(b.title));
        this._runSolutionJsonService.runsHeadersList = [...leftItems, ...rightItems];
        this._runSolutionJsonService.runsHeaderTempArr = _.cloneDeep(this._runSolutionJsonService.runsHeaderDefaultArr);
        this.checkTransferListModified();
      }
    });
  }

  onSubmitColumOptions() {
    const runsRightItems = this._runSolutionJsonService.runsHeadersList.filter(i => (i as any).direction === 'right');
    if (runsRightItems.length === 0) {
      this._modalService.confirm({
        nzTitle: 'MaxSurvey',
        nzContent: 'Choose at least one column.',
        nzOkText: 'OK',
        nzCancelText: null,
        nzIconType: 'exclamation-circle'
      });
      return;
    }
    const runsLeftItems = this._runSolutionJsonService.runsHeadersList.filter(i => (i as any).direction === 'left');
    const slNoHeader = this._runSolutionJsonService.runsHeaders.find(h => h.Variable === 'SLNumber');
    const reorderedRunHeaders: any[] = slNoHeader ? [{ ...slNoHeader, Visible: true }] : [];
    runsRightItems.forEach((item, idx) => {
      const h = this._runSolutionJsonService.runsHeaders.find(hdr => hdr.columnKey === item['key']);
      if (h) reorderedRunHeaders.push({ ...h, Visible: true, Order: idx + 1 });
    });
    runsLeftItems.forEach(item => {
      const h = this._runSolutionJsonService.runsHeaders.find(hdr => hdr.columnKey === item['key']);
      if (h) reorderedRunHeaders.push({ ...h, Visible: false });
    });
    this._runSolutionJsonService.runsHeaders = reorderedRunHeaders;
    this._runSolutionJsonService.runsHeaderTempArr = _.cloneDeep(reorderedRunHeaders);
    this._runSolutionJsonService.runsHeadersList = reorderedRunHeaders
      .filter(header => header.Variable !== 'SLNumber')
      .map(header => ({
        key: header.columnKey,
        title: header.FriendlyName || 'Unknown Title',
        direction: header.Visible ? 'right' : 'left'
      }));
    this._runSolutionJsonService.isRunsColumnOptionVissible = false;
    this.userStateManager?.save();
  }

  getDecimalFormat(header: any): string {
    const currentWellUnitSystem = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem;
    return this._unitsHandlingService.getDecimalFormat(currentWellUnitSystem, header.FormatType);
  }

  formatValueNoCommas(value: any, header: any): string {
    if (value == null || value == undefined) return '';
    const numericValue = parseFloat(value);
    if (isNaN(numericValue)) return value.toString();
    
    const currentWellUnitSystem = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem;
    return this._unitsHandlingService.formatNumberNoCommas(numericValue, currentWellUnitSystem, header.FormatType);
  }

  private updateAverageReturnTime(run: Run): void {
  if (!run.RawSurveys || run.RawSurveys.length === 0) {
    run.AverageReturnTimeForRun = null;
    return;
  }

  // Filter out null, undefined, and zero values
  const validSurveys = run.RawSurveys.filter(r => {
  const t = r.CorrectedSurvey?.SurveyReturnTime;
  if (t == null || t === undefined) return false;

  // If it's a number or numeric string, accept only if > 0
  if (typeof t === 'number') return !isNaN(t) && t > 0;
  if (typeof t === 'string') {
    const str = String(t);
    const num = Number(str.trim());
    return !isNaN(num) && num > 0;
  }

  // Calculate total milliseconds to check if truly non-zero
  const days = Number((t as any).days ?? 0) || 0;
  const hours = Number((t as any).hours ?? 0) || 0;
  const minutes = Number((t as any).minutes ?? 0) || 0;
  const seconds = Number((t as any).seconds ?? 0) || 0;
  const milliseconds = Number((t as any).milliseconds ?? 0) || 0;

  // Consider non-zero only if any component is > 0
  return (days > 0 || hours > 0 || minutes > 0 || seconds > 0 || milliseconds > 0);
});

  if (validSurveys.length === 0) {
    run.AverageReturnTimeForRun = null;
    return;
  }

  // Convert all to milliseconds - NO SORTING, NO INTERVALS
  const times = validSurveys.map(r => {
    const t = r.CorrectedSurvey!.SurveyReturnTime!;
    if (typeof t === 'number') return t;
    return this.convertTimeObjectToMilliseconds(t);
  });

  // Average directly
  const avgMilliseconds = Math.floor(times.reduce((a, b) => a + b, 0) / times.length);
  run.AverageReturnTimeForRun = this.formatReturnTime(avgMilliseconds);
}

  /**
   * Converts a time object with days, hours, minutes, seconds, milliseconds to total milliseconds
   */
private convertTimeObjectToMilliseconds(timeObj: any): number {  
  const days = Number(timeObj.days) || 0;
  const hours = Number(timeObj.hours) || 0;
  const minutes = Number(timeObj.minutes) || 0;
  const seconds = Number(timeObj.seconds) || 0;
  const milliseconds = Number(timeObj.milliseconds) || 0;

  return (days * 24 * 60 * 60 * 1000) +
         (hours * 60 * 60 * 1000) +
         (minutes * 60 * 1000) +
         (seconds * 1000) +
         milliseconds;
}

private formatReturnTime(milliseconds: number | null): string {
    if (milliseconds == null) return 'N/A';
  if (milliseconds == null || milliseconds === 0) return '';

  const days = Math.floor(milliseconds / 86400000);
  const hours = Math.floor((milliseconds % 86400000) / 3600000);
  const minutes = Math.floor((milliseconds % 3600000) / 60000);
  const seconds = Math.floor((milliseconds % 60000) / 1000);
  const ms = milliseconds % 1000;

  const parts: string[] = [];
  if (days > 0) parts.push(`${days}d`);
  if (hours > 0 || days > 0) parts.push(`${hours}h`);
  parts.push(`${minutes}m`, `${seconds}s`, `${ms}ms`);

  return parts.join(' ');
}

  // Dynamic table scroll configuration
  get runTableScroll() {
    const scrollHeight = this.runTableHeight - 40;
    return { x: '1200px', y: scrollHeight + 'px' };
  }

  // Table resize handler
  onRunTableResize({ height }: NzResizeEvent): void {
    requestAnimationFrame(() => {
      // Check for well change before saving
      this.checkWellChange();
      
      this.runTableHeight = Math.max(26, Math.min(height!, this.maxTableHeight));
      this.cdr.detectChanges();
      
      // ✅ Save table height
      this.userStateManager?.save();
    });
  }

  // ====================================================================
  // USER STATE MANAGEMENT - Simplified
  // ====================================================================

}

