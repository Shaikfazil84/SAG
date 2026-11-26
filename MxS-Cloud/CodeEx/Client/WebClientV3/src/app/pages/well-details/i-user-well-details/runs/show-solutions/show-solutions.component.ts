import { ChangeDetectorRef, Component, HostListener, signal, ViewChild } from '@angular/core';
import { NzResizableModule, NzResizeEvent } from 'ng-zorro-antd/resizable';
import { NzTableComponent, NzTableModule, NzTableQueryParams } from 'ng-zorro-antd/table';
import { NzTransferModule, TransferChange, TransferItem } from 'ng-zorro-antd/transfer';
import { Observable, Subject, map, takeUntil } from 'rxjs';
import { MxSAzimuthTypeEnum } from 'src/app/enums/MxSAzimuthTypeEnum';
import { MxSFormatType } from 'src/app/enums/MxSFormatTypeEnum';
import { IcarusProbeEnum } from 'src/app/enums/MxSIcarusProbeEnum';
import { MxSIcarusSolution } from 'src/app/enums/MxSIcarusSolution';
import { MxSInclinationSolutionType } from 'src/app/enums/MxSInclinationSolutionType';
import { MxSLogicalConditionEnum } from 'src/app/enums/MxSLogicalConditionEnum';
import { MxSOperatorsEnum } from 'src/app/enums/MxSOperatorsEnum';
import { MxSPrimaryOrSecondary } from 'src/app/enums/MxSPrimaryOrSecondary';
import { MxSPumpStatusFilter } from 'src/app/enums/MxSPumpStatusFilter';
import { MxSSagCorrectionLevel } from 'src/app/enums/MxSSagCorrectionLevel';
import { MxSSolutionService, MxSSolutionServiceDescriptions } from 'src/app/enums/MxSSolutionService';
import { MxSSolutionType } from 'src/app/enums/MxSSolutionType';
import { MxSToolTypeOptions } from 'src/app/enums/MxSToolTypeOptions';
import { MxSUnitSystemEnum } from 'src/app/enums/MxSUnitSystemEnum';
import { CommunicationService } from 'src/app/services/communication.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { RunService } from 'src/app/services/run.service';
import _ from 'lodash';
import { Solution } from 'src/app/models/Solutions';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule } from '@angular/forms';
import { NzModalModule, NzModalService } from 'ng-zorro-antd/modal';
import { CommonService } from 'src/app/services/common.service';
import { NzMenuModule } from 'ng-zorro-antd/menu';
import { RunSolutionJsonService } from 'src/app/services/run-solution-json.service';
import { MxSSurveyPumpStatus } from 'src/app/enums/MxSSurveyPumpStatus';
import { RawSurvey } from 'src/app/models/RawSurvey ';
import { v4 as uuidv4 } from 'uuid';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { UnitFromatPipe } from 'src/app/pipes/unit-fromat.pipe';
import { UnitLabelPipe } from 'src/app/pipes/unit-label.pipe';
import { UnitsHandlingService } from 'src/app/services/units-handling.service';
import { CdkDragDrop, DragDropModule, moveItemInArray } from '@angular/cdk/drag-drop';
import { UserStateService } from 'src/app/services/user-state.service';
import { ColumnSettings, PageTableSettings } from 'src/app/models/user-state.model';
import { initializeHybridUserState, HybridStateConfig } from 'src/app/core/user-state.mixin';
import { DraggableModalDirective } from 'src/app/directives/draggable-modal.directive';
@Component({
  selector: 'app-show-solutions',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, NzTableModule, NzResizableModule, NzMenuModule, NzTransferModule, NzModalModule, NzButtonModule, UnitFromatPipe, UnitLabelPipe, DragDropModule, DraggableModalDirective],
  templateUrl: './show-solutions.component.html',
  styleUrl: './show-solutions.component.less'
})

export class ShowSolutionsComponent {

  @ViewChild('virtualTable', { static: false }) nzTableComponent?: NzTableComponent<any>;
  
  // User state management
  private userStateManager: any;
  private currentWellId: string | null = null;
  
  public filteredSolutionList: Array<Solution> = new Array<Solution>()
  private selectedSolutionIdByRunNumber: Record<string, string> = {};
  private destroy$ = new Subject<boolean>();
  public sortName: string | null = null;
  public sortValue: string | null = null;

  public showSolutionMenubar: boolean = false;
  public showColumnMenu: boolean = false;
  public lastSelectedSolutionsRow: number;
  public solutionMenuPosition = { x: 0, y: 0 };

  // Enums
  public solutionTypeList = MxSSolutionType;
  public pumpsStatusList = MxSPumpStatusFilter;
  public toolTypeOptions = MxSToolTypeOptions;
  public primaryOrSecondaryOptions = MxSPrimaryOrSecondary;
  public sagCorrectionLevelOptions = MxSSagCorrectionLevel;
  public serviceOptions = MxSSolutionServiceDescriptions;
  public inclinationSolutionType = MxSInclinationSolutionType;
  public azimuthType = MxSAzimuthTypeEnum;
  public icarusSolution = MxSIcarusSolution;
  public icarusProbeEnum = IcarusProbeEnum;
  public operatorsEnum = MxSOperatorsEnum;
  public logicalConditionEnum = MxSLogicalConditionEnum;
  public unitSystemEnum = MxSUnitSystemEnum;
  public formatTypeEnum = MxSFormatType;
  public isTransferListModified = signal<boolean>(false);

  // Table resize properties
  public solutionTableHeight: number = 150; // Default height in pixels
  public maxTableHeight: number = window.innerHeight * 0.8; // 80% of viewport height

  constructor(private _communicationService: CommunicationService,
    public _internalUserCommonService: InternalUserCommonService,
    public _runService: RunService,
    public _commonService: CommonService,
    private _modalService: NzModalService,
    public _runSolutionJsonService: RunSolutionJsonService,
    private _unitsHandlingService: UnitsHandlingService,
    private cdr: ChangeDetectorRef,
    public _userStateService: UserStateService
  ) {
    this.applyFilters();
    this.updateRunSelection()
    this.selectDefaultSolution()
    this.checkTransferListModified();
  }

  ngOnInit(): void {
    // Initialize HYBRID user state management
    // - Column config (visibility, width, order) → GLOBAL (applies to ALL wells)
    // - Table settings (height, scroll, sort) → WELL-SPECIFIC (per well)
    const hybridConfig: HybridStateConfig<PageTableSettings> = {
      // Extract GLOBAL settings (column configuration)
      extractGlobalSettings: (state: PageTableSettings) => {
        // Return the FULL headers array for backward compatibility
        return this._runSolutionJsonService.solutionsHeaders;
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
          columns = this._runSolutionJsonService.solutionsHeaders.map((header, index) => ({
            name: header.FriendlyName,
            width: `${header.ColumnWidth}px`,
            visible: header.Visible !== false,
            order: index
          }));
        }
        
        const merged: PageTableSettings = {
          columns: columns,
          tableHeight: wellSettings?.tableHeight || this.solutionTableHeight,
          scrollTop: wellSettings?.scrollTop || 0,
          sortField: wellSettings?.sortField,
          sortOrder: wellSettings?.sortOrder
        };
        return merged;
      }
    };

    this.userStateManager = initializeHybridUserState<PageTableSettings>(
      'solutions',
      this,
      () => ({
        columns: this._runSolutionJsonService.solutionsHeaders.map((header, index) => ({
          name: header.FriendlyName,
          width: `${header.ColumnWidth}px`,
          visible: header.Visible !== false,
          order: index
        })),
        tableHeight: this.solutionTableHeight,
        scrollTop: this.nzTableComponent?.cdkVirtualScrollViewport?.measureScrollOffset('top') || 0,
        sortField: this.sortName || undefined,
        sortOrder: (this.sortValue as 'asc' | 'desc') || undefined
      }),
      (settings) => {
        if (!settings) return;
        
        // Apply GLOBAL column settings (from all wells)
        if (settings.columns) {
          settings.columns.forEach(savedCol => {
            const header = this._runSolutionJsonService.solutionsHeaders.find(h => h.FriendlyName === savedCol.name);
            if (header) {
              header.ColumnWidth = parseInt(savedCol.width || '100');
              header.Visible = savedCol.visible !== false;
              if (savedCol.order !== undefined) header.Order = savedCol.order;
            }
          });
          
          // Sort by saved order before regenerating transfer list
          this._runSolutionJsonService.solutionsHeaders.sort((a, b) => (a.Order || 0) - (b.Order || 0));
          // Regenerate transfer list to sync with restored column order
          const restoredSolRight = this._runSolutionJsonService.solutionsHeaders
            .filter(h => h.Visible && h.Variable !== 'SLNumber')
            .map(header => ({ key: header.ColumnKey, title: header.FriendlyName || 'Unknown Title', direction: 'right' as any }));
          const restoredSolLeft = this._runSolutionJsonService.solutionsHeaders
            .filter(h => !h.Visible && h.Variable !== 'SLNumber')
            .map(header => ({ key: header.ColumnKey, title: header.FriendlyName || 'Unknown Title', direction: 'left' as any }))
            .sort((a, b) => a.title.localeCompare(b.title));
          this._runSolutionJsonService.solutionsHeadersList = [...restoredSolLeft, ...restoredSolRight];
          this._runSolutionJsonService.solutionsHeaderTempArr = _.cloneDeep(this._runSolutionJsonService.solutionsHeaders);
        }
        
        // Apply WELL-SPECIFIC settings (per well)
        if (settings.tableHeight) this.solutionTableHeight = settings.tableHeight;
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
        this._runSolutionJsonService.solutionsHeaders = _.cloneDeep(this._runSolutionJsonService.solutionsHeaderDefaultArr);
        this.solutionTableHeight = 150;
        this.sortName = null;
        this.sortValue = null;
        
        // Regenerate transfer list for defaults
        this._runSolutionJsonService.solutionsHeadersList = this._runSolutionJsonService.solutionsHeaderDefaultArr
          .filter(header => header.Variable !== 'SLNumber')
          .map(header => ({
            key: header.ColumnKey,
            title: header.FriendlyName || 'Unknown Title',
            direction: header.Visible ? 'right' : 'left'
          }));
        this._runSolutionJsonService.solutionsHeaderTempArr = _.cloneDeep(this._runSolutionJsonService.solutionsHeaderDefaultArr);
        
        // Trigger change detection
        setTimeout(() => this.cdr.detectChanges(), 0);
      }
    );

    // Store initial well ID
    this.currentWellId = this._internalUserCommonService.selectedWellDataForInternalUser?.Id;
  }

  updateRunSelection() {
  this._internalUserCommonService.isSolutionUpdated.pipe(takeUntil(this.destroy$)).subscribe(data => {
    this.applyFilters();
  })

  this._internalUserCommonService.isRunNumberUpdated.pipe(takeUntil(this.destroy$)).subscribe(data => {
    this.applyFilters();
    this.selectDefaultSolution();
  })
}

  onResize({ width }: NzResizeEvent, FriendlyName: string): void {
    // Check for well change and reload settings if needed
    this.checkWellChange();
    
    this._runSolutionJsonService.solutionsHeaders = this._runSolutionJsonService.solutionsHeaders.map(header => {
      if (header.FriendlyName === FriendlyName) {
        return { ...header, ColumnWidth: width };
      } else {
        return header;
      }
    });
    
    // ✅ Save state
    this.userStateManager.save();
  }

  // Column reordering handler for drag-drop functionality
  dropSolutionColumn(event: CdkDragDrop<string[]>): void {
    moveItemInArray(this._runSolutionJsonService.solutionsHeaders, event.previousIndex, event.currentIndex);
    
    // Save to localStorage
    localStorage.setItem(
      'solutionsHeaders',
      JSON.stringify(this._runSolutionJsonService.solutionsHeaders)
    );
    
    // ✅ Save state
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
      // Clear per-run solution memory so stale Ids from the previous well are not reused
      this.selectedSolutionIdByRunNumber = {};
      if (this.userStateManager) {
        this.userStateManager.reload();
        // Schedule change detection after current cycle to avoid assertion errors
        setTimeout(() => this.cdr.detectChanges(), 0);
      }
    }
  }

  trackByIndex(_: number, data: any): number {
    return _;
  }

  ngAfterViewInit(): void {
    // Check for well change when view initializes
    this.checkWellChange();
    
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
    
    // ✅ Save state
    this.userStateManager?.save();
  }

  sortListBasedOnLastEditedTime(): void {
    this.filteredSolutionList.sort((a, b) => {
      const timeA = new Date(a.LastEditedTime).getTime();
      const timeB = new Date(b.LastEditedTime).getTime();
      return timeB - timeA;
    });
  }

  applyFilters(): void {
    // Check for well change before applying filters
    this.checkWellChange();
    
    if (this._internalUserCommonService?.selectedRun) {
      this._runService.isSolutionOverlap(this._internalUserCommonService.selectedRun);
    }
    this.filteredSolutionList = this._internalUserCommonService?.selectedRun?.Solutions
      ? [...this._internalUserCommonService.selectedRun.Solutions]
      : this._internalUserCommonService?.selectedRun?.Solutions;
    if (this.filteredSolutionList && this.filteredSolutionList.length > 0) {
      this.filteredSolutionList = this.filteredSolutionList.map(solution => {
        // const modifiedSolution = this._runService.AreDepthsValid(solution);
        return solution;
      });

      if (this.sortName && this.sortName.trim() !== '') {
        this.sortFilteredWellList();
      } else {
        this.sortListBasedOnLastEditedTime();
      }

      this.filteredSolutionList.sort((a,b) => a.StartDepth - b.StartDepth);
    }

    // this.selectDefaultSolution()

  }

  selectDefaultSolution() {
    if (!this.filteredSolutionList || this.filteredSolutionList.length === 0) {
      this._internalUserCommonService.selectedSolution = null;
      this.lastSelectedSolutionsRow = null;
      return;
    }

    // 1. Try to preserve the currently selected solution (e.g. after save/refresh)
    const currentSolutionId = this._internalUserCommonService.selectedSolution?.Id;
    const currentSolutionMatch = currentSolutionId
      ? this.filteredSolutionList.find(solution => solution.Id === currentSolutionId)
      : null;

    // 2. Fall back to saved per-run selection
    const runNumber = String(this._internalUserCommonService.selectedRun?.RunNumber ?? '');
    const savedSolutionId = this.selectedSolutionIdByRunNumber[runNumber];
    const savedSolutionMatch = savedSolutionId
      ? this.filteredSolutionList.find(solution => solution.Id === savedSolutionId)
      : null;

    // 3. Final fallback: last solution in the list
    const solutionToSelect = currentSolutionMatch || savedSolutionMatch || this.filteredSolutionList[this.filteredSolutionList.length - 1];
    this._internalUserCommonService.selectedSolution = solutionToSelect;
    this.lastSelectedSolutionsRow = this.filteredSolutionList.findIndex(solution => solution.Id === solutionToSelect?.Id);

    if (runNumber && solutionToSelect?.Id) {
      this.selectedSolutionIdByRunNumber[runNumber] = solutionToSelect.Id;
    }
  }

  sortFilteredWellList(): void {
    if (typeof this.sortName === 'string' && this.sortName.trim() !== '') {
      this.filteredSolutionList.sort((a, b) => {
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

  filterOption = (inputValue: string, item: any) => {
    return item.title.toLowerCase().indexOf(inputValue.toLowerCase()) > -1;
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

    if (run.ShowEnd && variable == 'EndDepth') {
      value = 'End'
    }

    if (enumType) {
      if (enumType === 'serviceOptions') {
        return this.serviceOptions.find(i => i.value === value).name;
      }
      else {
        return this[enumType][value];
      }
    }
    if (isDate) {
      value = this._internalUserCommonService.formatDateToDDMMMYY(value);
    }

    if (isDecimal && typeof value === 'number') {
      return value;
    }

    return value;
  }

  getBackgroundColor(variable: string, solution: any): string {
    if (variable === 'StartDepth') {
      return solution.IsStartDepthValid ? 'transparent' : 'red';
    } else if (variable === 'EndDepth') {
      return solution.IsEndDepthValid ? 'transparent' : 'red';
    } else {
      return 'transparent';
    }
  }

  // @HostListener('document:click')
  @HostListener('document:click', ['$event'])

  onDocumentClick(event: MouseEvent) {
    if (event.button === 0) {
      this.hideSolutionMenu();
    }
  }

  onSolutionRightClick(event: MouseEvent) {
    event.preventDefault();
    event.stopPropagation(); 
    if (this._internalUserCommonService.selectedRun) {
      this.showSolutionMenubar = true;
      this.showColumnMenu = false;
      this.solutionMenuPosition = { x: event.clientX, y: event.clientY };
    } else {
      this.showSolutionMenubar = false;
    }
  }

  columnOptionRightClick(event: MouseEvent) {
    event.preventDefault();
    event.stopPropagation(); 
    this.showColumnMenu = true;
    this.showSolutionMenubar = false;
    this.solutionMenuPosition = { x: event.clientX, y: event.clientY };
  }

  hideSolutionMenu() {
    this.showSolutionMenubar = false;
    this.showColumnMenu = false;
  }

  onSolutionSelectRow(event: MouseEvent, rowData: any, rowIndex: number): void {
    this.clearSolutionSelection();
    this._internalUserCommonService.selectedSolution = rowData;
    this.lastSelectedSolutionsRow = rowIndex;
    const runNumber = String(this._internalUserCommonService.selectedRun?.RunNumber ?? '');
    if (runNumber && rowData?.Id) {
      this.selectedSolutionIdByRunNumber[runNumber] = rowData.Id;
    }
    this._internalUserCommonService.isSolutionUpdated.emit(true)
  }

  clearSolutionSelection(): void {
    this._internalUserCommonService.selectedSolution = null;
    this.lastSelectedSolutionsRow = null;
  }

  isSolutionSelected(rowData: any): boolean {
    return this.lastSelectedSolutionsRow != null && this.filteredSolutionList[this.lastSelectedSolutionsRow] === rowData;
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

  deleteSolution() {
    if (this._internalUserCommonService.selectedSolution) {
      let solutionIndex = this._internalUserCommonService.selectedRun.Solutions.findIndex(x => x.Id == this._internalUserCommonService.selectedSolution.Id);
      if (solutionIndex > -1) {
        this._internalUserCommonService.selectedRun.Solutions.splice(solutionIndex, 1);
        // this._internalUserCommonService.isRunNumberUpdated.emit(true)
        // this._internalUserCommonService.isSolutionUpdated.emit(true)
        this._internalUserCommonService.updateWellData(this._internalUserCommonService.selectedWellDataForInternalUser,this._internalUserCommonService.selectedWellDataForInternalUser.Id)
        this._internalUserCommonService.wellModifiedStatus(this._internalUserCommonService.selectedWellDataForInternalUser.Id, true)
      }
    }
    this.updateRawSurveySolutions();
  }

  findBestPumpStatusMatch(pumpStatus: MxSSurveyPumpStatus, solutions: Solution[]): Solution | null {
    let result: Solution | null = null;

    switch (pumpStatus) {
      case MxSSurveyPumpStatus.NA:
        // Precedence = NAandOff , All
        result = solutions.find(x => x.PumpStatusFilter === MxSPumpStatusFilter.NAandOff) || null;
        if (result === null) {
          result = solutions.find(x => x.PumpStatusFilter === MxSPumpStatusFilter.All) || null;
        }
        break;

      case MxSSurveyPumpStatus.On:
        // Precedence = On , All
        result = solutions.find(x => x.PumpStatusFilter === MxSPumpStatusFilter.On) || null;
        if (result === null) {
          result = solutions.find(x => x.PumpStatusFilter === MxSPumpStatusFilter.All) || null;
        }
        break;

      case MxSSurveyPumpStatus.Off:
        // Precedence = Off , NAandOff, All
        result = solutions.find(x => x.PumpStatusFilter === MxSPumpStatusFilter.Off) || null;
        if (result === null) {
          result = solutions.find(x => x.PumpStatusFilter === MxSPumpStatusFilter.NAandOff) || null;
        }
        if (result === null) {
          result = solutions.find(x => x.PumpStatusFilter === MxSPumpStatusFilter.All) || null;
        }
        break;
    }

    return result;
  }


  findSolution(depth: number, pumpStatus: MxSSurveyPumpStatus): Solution | null {
    let result: Solution | null = null;

    const solutions =  this._internalUserCommonService.selectedRun.Solutions
      .filter((solution: Solution) =>
        this.isDepthInRange(depth, solution.StartDepth, solution.EndDepth) &&
        this.supportsPumpStatus(pumpStatus, solution.AllowedPumpStatus)
      );

    if (solutions.length === 1) {
      result = solutions[0];
    } else if (solutions.length > 1) {
      // Found more than one solution, then we need to match on the specific pump status.
      result = this.findBestPumpStatusMatch(pumpStatus, solutions);
    }

    return result;
  }

  findSolutionForRawSurvey(rawSurvey: RawSurvey): any {
    const pumpStatus = rawSurvey.CorrectedSurvey ? rawSurvey.CorrectedSurvey.PumpStatus : rawSurvey.PumpStatus;
    const solution =  this.findSolution(rawSurvey.Depth, pumpStatus);
    if(solution)
    {
      return solution;

    }
    else
    {
      return null;
    }
  }

  updateRawSurveySolutions(): void {
    // Only refresh in-memory Solution reference. When no match is found, leave
    // SolutionId and CorrectedSurvey.Solution untouched. Writing null to
    // SolutionId here (RawSurvey.SolutionId is serialized in the save payload)
    // would create a phantom UPDATE diff alongside the DELETE Solution diff
    // and trigger an EF optimistic-concurrency exception ("0 row(s) affected").
    // The workbench launch validates via depth+pump-status lookup
    // (findSolutionForRawSurveyDynamic), so the WPF "no necessary inputs"
    // popup still fires correctly even when SolutionId is stale.
    this._internalUserCommonService.selectedRun.RawSurveys.forEach(rawSurvey => {
      const matched = this.findSolutionForRawSurvey(rawSurvey);
      rawSurvey.Solution = matched;
      if (matched) {
        rawSurvey.SolutionId = matched.Id;
        if (rawSurvey.CorrectedSurvey) {
          rawSurvey.CorrectedSurvey.Solution = matched;
        }
      }
    });
  }


  isDepthInRange(depth: number, StartDepth: any, EndDepth: any): boolean {
    return depth >= StartDepth && depth < EndDepth;
  }

  // Method to check if the solution supports a specific pump status
  supportsPumpStatus(pumpStatus: MxSSurveyPumpStatus, AllowedPumpStatus: any): boolean {
    return (AllowedPumpStatus & pumpStatus) === pumpStatus;
  }

  isDisabledSolutions(): boolean {
    const userEmail = this._commonService.userInfo?.email?.toLowerCase();
    const lockedByEmail = this._internalUserCommonService.selectedWellDataForInternalUser?.LockedBy?.toLowerCase();
    const noFilteredSurveys = this.filteredSolutionList?.length === 0;
    return (noFilteredSurveys || lockedByEmail !== userEmail);
  }

  onSolutionDoubleClick(): void {
    this._internalUserCommonService.verticalTabselectedTabIndex = 2;
  }

  //Solution column option code
  defaultColumnOptions() {
    this.getUserConfirmStatus(`Are you sure you want to reset to 'Default' columns? `, 'Yes', 'No', '').pipe(takeUntil(this.destroy$)).subscribe((confirmStatus: boolean) => {
      if (confirmStatus) {
        // Only update temp arrays - don't clear saved state until user clicks OK (matches Originals behavior)
        const allHeaders = this._runSolutionJsonService.solutionsHeaderDefaultArr
          .filter(header => header.Variable !== 'SLNumber')
          .map(header => ({
            key: header.ColumnKey,
            title: header.FriendlyName || 'Unknown Title',
            direction: header.Visible ? 'right' : 'left'
          }));
        const rightItems = allHeaders.filter(h => h.direction === 'right');
        const leftItems = allHeaders.filter(h => h.direction === 'left');
        leftItems.sort((a, b) => a.title.localeCompare(b.title));
        this._runSolutionJsonService.solutionsHeadersList = [...leftItems, ...rightItems];
        this._runSolutionJsonService.solutionsHeaderTempArr = _.cloneDeep(this._runSolutionJsonService.solutionsHeaderDefaultArr);
        this.checkTransferListModified();
      }
    });
  }

  onSubmitColumOptions() {
    const solutionRightItems = this._runSolutionJsonService.solutionsHeadersList.filter(i => (i as any).direction === 'right');
    if (solutionRightItems.length === 0) {
      this._modalService.confirm({
        nzTitle: 'MaxSurvey',
        nzContent: 'Choose at least one column.',
        nzOkText: 'OK',
        nzCancelText: null,
        nzIconType: 'exclamation-circle'
      });
      return;
    }
    const solutionLeftItems = this._runSolutionJsonService.solutionsHeadersList.filter(i => (i as any).direction === 'left');
    const slNoHeader = this._runSolutionJsonService.solutionsHeaders.find(h => h.Variable === 'SLNumber');
    const reorderedSolHeaders: any[] = slNoHeader ? [{ ...slNoHeader, Visible: true }] : [];
    solutionRightItems.forEach((item, idx) => {
      const h = this._runSolutionJsonService.solutionsHeaders.find(hdr => hdr.ColumnKey === item['key']);
      if (h) reorderedSolHeaders.push({ ...h, Visible: true, Order: idx + 1 });
    });
    solutionLeftItems.forEach(item => {
      const h = this._runSolutionJsonService.solutionsHeaders.find(hdr => hdr.ColumnKey === item['key']);
      if (h) reorderedSolHeaders.push({ ...h, Visible: false });
    });
    this._runSolutionJsonService.solutionsHeaders = reorderedSolHeaders;
    this._runSolutionJsonService.solutionsHeaderTempArr = _.cloneDeep(reorderedSolHeaders);
    this._runSolutionJsonService.solutionsHeadersList = reorderedSolHeaders
      .filter(header => header.Variable !== 'SLNumber')
      .map(header => ({
        key: header.ColumnKey,
        title: header.FriendlyName || 'Unknown Title',
        direction: header.Visible ? 'right' : 'left'
      }));
    this._runSolutionJsonService.isSolutionColumnOptionVissible = false;
    this.userStateManager?.save();
  }

  onColumnOptionCancel() {
    this._runSolutionJsonService.isSolutionColumnOptionVissible = false;
    const cancelSolRight = this._runSolutionJsonService.solutionsHeaders
      .filter(h => h.Visible && h.Variable !== 'SLNumber')
      .map(header => ({ key: header.ColumnKey, title: header.FriendlyName || 'Unknown Title', direction: 'right' as any }));
    const cancelSolLeft = this._runSolutionJsonService.solutionsHeaders
      .filter(h => !h.Visible && h.Variable !== 'SLNumber')
      .map(header => ({ key: header.ColumnKey, title: header.FriendlyName || 'Unknown Title', direction: 'left' as any }))
      .sort((a, b) => a.title.localeCompare(b.title));
    this._runSolutionJsonService.solutionsHeadersList = [...cancelSolLeft, ...cancelSolRight];
    this._runSolutionJsonService.solutionsHeaderTempArr = _.cloneDeep(this._runSolutionJsonService.solutionsHeaders);
    this.checkTransferListModified();
  }

  change(transferredList: TransferChange): void {
    const solList = this._runSolutionJsonService.solutionsHeadersList;
    const movedTitles = new Set(transferredList.list.map((item: TransferItem) => item['title']));
    const existingRightItems = solList.filter(
      i => (i as any).direction === 'right' && !movedTitles.has(i['title'])
    );
    transferredList.list.forEach((item: TransferItem) => {
      const index = solList.findIndex(x => x['title'] === item['title']);
      if (index > -1) {
        (solList[index] as any).direction = transferredList.to === 'right' ? 'right' : 'left';
      }
    });
    const leftItems = solList.filter(i => (i as any).direction === 'left');
    leftItems.sort((a, b) => a.title.localeCompare(b.title));
    if (transferredList.to === 'right') {
      const newlyAdded = solList.filter(i => (i as any).direction === 'right' && movedTitles.has(i['title']));
      this._runSolutionJsonService.solutionsHeadersList = [...leftItems, ...existingRightItems, ...newlyAdded];
    } else {
      this._runSolutionJsonService.solutionsHeadersList = [...leftItems, ...existingRightItems];
    }
    this.checkTransferListModified();
  }

  checkTransferListModified(): void {
    const isModified = this._runSolutionJsonService.solutionsHeaderDefaultArr.some(original => {
      const listItem = this._runSolutionJsonService.solutionsHeadersList.find(h => h['key'] === original.ColumnKey);
      return listItem && ((listItem as any).direction === 'right') !== original.Visible;
    });
    this.isTransferListModified.set(isModified);
  }

  get exactlyOneSelectedSolutionColumn(): boolean {
    const selected = this._runSolutionJsonService.solutionsHeadersList
      .filter(i => (i as any).direction === 'right' && (i as any).checked);
    return selected.length === 1;
  }

  moveSolutionColumnUp(): void {
    const list = this._runSolutionJsonService.solutionsHeadersList;
    const rightItems = list.filter(i => (i as any).direction === 'right');
    const selected = rightItems.filter(i => (i as any).checked);
    if (selected.length !== 1) return;
    const idx = rightItems.findIndex(i => i['title'] === selected[0]['title']);
    if (idx <= 0) return;
    [rightItems[idx - 1], rightItems[idx]] = [rightItems[idx], rightItems[idx - 1]];
    const leftItems = list.filter(i => (i as any).direction === 'left');
    this._runSolutionJsonService.solutionsHeadersList = [...leftItems, ...rightItems];
  }

  moveSolutionColumnDown(): void {
    const list = this._runSolutionJsonService.solutionsHeadersList;
    const rightItems = list.filter(i => (i as any).direction === 'right');
    const selected = rightItems.filter(i => (i as any).checked);
    if (selected.length !== 1) return;
    const idx = rightItems.findIndex(i => i['title'] === selected[0]['title']);
    if (idx >= rightItems.length - 1) return;
    [rightItems[idx + 1], rightItems[idx]] = [rightItems[idx], rightItems[idx + 1]];
    const leftItems = list.filter(i => (i as any).direction === 'left');
    this._runSolutionJsonService.solutionsHeadersList = [...leftItems, ...rightItems];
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

  // Dynamic table scroll configuration
  get solutionTableScroll() {
    const scrollHeight = this.solutionTableHeight - 40;
    return { x: '1200px', y: scrollHeight + 'px' };
  }

  // Table resize handler
  onSolutionTableResize({ height }: NzResizeEvent): void {
    requestAnimationFrame(() => {
      this.solutionTableHeight = Math.max(26, Math.min(height!, this.maxTableHeight));
      
      // ✅ Save state
      this.userStateManager?.save();
    });
  }

  // ====================================================================
  // USER STATE MANAGEMENT - Simplified
  // ====================================================================
}

