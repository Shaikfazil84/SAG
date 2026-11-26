import { Component, OnInit, ViewChild, ChangeDetectorRef, HostListener, AfterViewInit, OnDestroy, signal, Input } from '@angular/core';
import * as _ from 'lodash';
import { forkJoin, of } from 'rxjs';
import { Subject } from 'rxjs';
import { NzTableComponent, NzTableModule, NzTableQueryParams } from 'ng-zorro-antd/table';
import { takeUntil, map } from 'rxjs/operators';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { CommunicationService } from 'src/app/services/communication.service';
import { MxWorkBenchMSAState } from 'src/app/enums/MxsWorkBench';
import { WorkbenchService } from '../workbench.service';
import { CommonModule } from '@angular/common';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { NzMenuModule } from 'ng-zorro-antd/menu';
import { UnitFromatPipe } from 'src/app/pipes/unit-fromat.pipe';
import { UnitsHandlingService } from 'src/app/services/units-handling.service';
import { NzTransferModule } from 'ng-zorro-antd/transfer';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzSwitchModule } from 'ng-zorro-antd/switch';
import { FormsModule } from '@angular/forms';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { MxSNorthReference } from 'src/app/enums/MxSNorthReference';
import { NzResizableModule, NzResizeEvent } from 'ng-zorro-antd/resizable';
import { CdkDragDrop, DragDropModule, moveItemInArray } from '@angular/cdk/drag-drop';
import { CommonService } from 'src/app/services/common.service';
import { DraggableModalDirective } from 'src/app/directives/draggable-modal.directive';

@Component({
  selector: 'app-azi-error',
  standalone: true,
  imports: [CommonModule,NzTabsModule,NzTableModule,NzMenuModule,UnitFromatPipe,NzTransferModule,NzModalModule,NzSwitchModule,FormsModule,NzButtonModule,NzIconModule,NzResizableModule,DragDropModule,DraggableModalDirective],
  templateUrl: './azi-error.component.html',
  styleUrls: ['./azi-error.component.less'],
})

export class AziErrorComponent implements OnInit, AfterViewInit, OnDestroy {

  @Input() activeSidebar: string = 'AziError';
  @ViewChild('virtualTable', { static: false }) nzTableComponent?: NzTableComponent<any>;
  private destroy$ = new Subject();
  private currHeader: string = 'input';
  public selectedRows: any[] = [];
  public headers: Map<string, any> = new Map();
  public MsaState = MxWorkBenchMSAState;
  public activeTab: string = 'wbInput';
  public aziErrorData: any = [];
  public sortName: string | null = null;
  public sortValue: string | null = null;
  public filteredInputSurveys: [];
  showMenu = false;
  menuPosition = { x: 0, y: 0 };
  private isActiveTab: boolean = true; // Track if this component's tab is active
  
  // Selection key mapping to avoid duplication
  private readonly selectionKeyMap = {
    input: 'input',
    pos: 'pos',
    lc: 'lc',
    sc: 'sc',
    lcpe: 'lcpe',
    scpe: 'scpe'
  };

  // Helper method to get current tab data
  private getCurrentTabData(): any[] {
    const dataMap = {
      input: this._workbenchService.aziErrorFilteredData?.InputSurveys || [],
      pos: this._workbenchService.aziErrorFilteredData?.PositionDatas || [],
      lc: this._workbenchService.aziErrorFilteredData?.LCDatas || [],
      sc: this._workbenchService.aziErrorFilteredData?.SCDatas || [],
      lcpe: this._workbenchService.aziErrorFilteredData?.LCPositionDatas || [],
      scpe: this._workbenchService.aziErrorFilteredData?.SCPositionDatas || []
    };
    return dataMap[this.currHeader] || [];
  }
  
  public selectedData: { [key: string]: Array<any> } = {
    input: [],
    pos: [],
    sc: [],
    lc: [],
    lcpe: [],
    scpe: []
  };

  public lastSelectedRow: { [key: string]: any } = {
    input: null,
    pos: null,
    sc: null,
    lc: null,
    lcpe: null,
    scpe: null
  };

  // Drag selection
  private dragStartIdx: number = -1;
  private dragPreservedSelection: any[] = [];
  private wasDragging = false;
  private dragKey: string = '';

  // Table height properties - shared across all workbench tabs via service
  get tableHeight(): number { return this._workbenchService.sharedTableHeight; }
  set tableHeight(val: number) { this._workbenchService.sharedTableHeight = val; }
  get posTableHeight(): number { return this._workbenchService.sharedTableHeight; }
  set posTableHeight(val: number) { this._workbenchService.sharedTableHeight = val; }
  get lcTableHeight(): number { return this._workbenchService.sharedTableHeight; }
  set lcTableHeight(val: number) { this._workbenchService.sharedTableHeight = val; }
  get scTableHeight(): number { return this._workbenchService.sharedTableHeight; }
  set scTableHeight(val: number) { this._workbenchService.sharedTableHeight = val; }
  get lcpeTableHeight(): number { return this._workbenchService.sharedTableHeight; }
  set lcpeTableHeight(val: number) { this._workbenchService.sharedTableHeight = val; }
  get scpeTableHeight(): number { return this._workbenchService.sharedTableHeight; }
  set scpeTableHeight(val: number) { this._workbenchService.sharedTableHeight = val; }
  public maxTableHeight: number = window.innerHeight * 0.7; // 70% of viewport height

  // Fullscreen property
  public isFullscreen: boolean = false;

  // Column Options Properties
  public isColumnOptionsModalVisible = false;
  public usersList: any[] = [];
  public isMainTransferListModified = signal(false);
  public currentTabKey: string = 'input';
  public disabled = false;
  public showSearch = false;
  public filterOption = (inputValue: string, item: any): boolean => {
    return item.title.toLowerCase().indexOf(inputValue.toLowerCase()) > -1;
  };
  
  constructor(
    public _internalUserCommonService: InternalUserCommonService,
    public _communicationService: CommunicationService,
    private _notification: NzNotificationService,
    public _workbenchService: WorkbenchService,
    private cdr: ChangeDetectorRef,
    private _unitsHandlingService: UnitsHandlingService,
    private _commonService: CommonService
  ) { }

  ngOnInit(): void {
    // Subscribe to data changes to refresh viewport
    this._workbenchService.chartStateChanged.pipe(takeUntil(this.destroy$)).subscribe((data) => {
      if (data && (data.Input || data.Pos || data.LC || data.SC || data.LCPE || data.SCPE)) {
        const surveyCount = data.Input?.length || 0;
        
        // Trigger change detection
        this.cdr.detectChanges();
        
        // Multiple refresh attempts to ensure all data renders
        this.scheduleViewportRefresh();
      }
    });

    const headerEndPoints = [
      'AziInput',
      'AziPos',
      'AziLC',
      'AziSC',
      'AziLCPE',
      'AziSCPE',
    ];

    let headerRequests = headerEndPoints.map((endpoint) =>
      this._communicationService.getWBData(endpoint)
    );

    forkJoin(headerRequests).subscribe((headersData) => {
      headersData.forEach((data, index) => {
        this.headers.set(this.getHeaderKey(index), data);
      });
      
      // Load column options from localStorage
      this.loadColumnOptionsFromStorage();
    });
  }

  private loadColumnOptionsFromStorage(): void {
    const tabKeys = ['input', 'pos', 'lc', 'sc', 'lcpe', 'scpe'];
    
    // Helper function to get frozen columns based on tab
    const getFrozenColumns = (tabKey: string): string[] => {
      if (tabKey === 'lc' || tabKey === 'sc') {
        return ['Depth', 'Inc', 'Azi', 'TF']; // 4 columns for LC and SC
      }
      return ['Depth', 'Inc', 'Azi']; // 3 columns for other tabs
    };
    
    tabKeys.forEach(tabKey => {
      const frozenColumns = getFrozenColumns(tabKey);
      const storageKey = `aziErrorHeadersArray_${tabKey}`;
      const storedHeaders = localStorage.getItem(storageKey);
      
      if (storedHeaders) {
        try {
          const parsedHeaders = JSON.parse(storedHeaders);
          const currentHeaders = this.headers.get(tabKey);
          
          if (currentHeaders && Array.isArray(currentHeaders)) {
            const mergedHeaders = currentHeaders.map(header => {
              const isFrozen = frozenColumns.includes(header.FriendlyName);
              if (header.IsDisabledInColumnOptions) {
                return { ...header, Visible: true, IsFrozen: isFrozen };
              }
              const stored = parsedHeaders.find((h: any) => h.FriendlyName === header.FriendlyName);
              return stored ? { ...header, Visible: stored.Visible, IsFrozen: stored.IsFrozen !== undefined ? stored.IsFrozen : isFrozen } : { ...header, Visible: true, IsFrozen: isFrozen };
            });
            this.headers.set(tabKey, mergedHeaders);
          }
        } catch (error) {
          console.error(`Error parsing stored headers for ${tabKey}:`, error);
        }
      } else {
        // Set all columns visible by default if no stored data
        const currentHeaders = this.headers.get(tabKey);
        if (currentHeaders && Array.isArray(currentHeaders)) {
          const defaultHeaders = currentHeaders.map(header => {
            const isFrozen = frozenColumns.includes(header.FriendlyName);
            return { ...header, Visible: true, IsFrozen: isFrozen };
          });
          this.headers.set(tabKey, defaultHeaders);
        }
      }
    });
  }

  private getHeaderKey(index: number): string {
    const keyMap = ['input', 'pos', 'lc', 'sc', 'lcpe', 'scpe'];
    return keyMap[index] || `other${index + 1}`;
  }

  /**
   * Rounds value to specified precision, similar to old app's FormatHelper.GetRoundValueByPrecision()
   * This handles floating-point precision issues and ensures consistent formatting
   */
  private getRoundValueByPrecision(value: number, decimalPlaces: number): number {
    if (value == null || isNaN(value)) {
      return 0;
    }
    
    // Use parseFloat to handle string conversion and rounding precision
    const factor = Math.pow(10, decimalPlaces);
    return Math.round((value + Number.EPSILON) * factor) / factor;
  }

  /**
   * Gets raw numeric value from object without any rounding or formatting.
   * Used for unit conversion where precision must be preserved before conversion.
   */
  getRawVariableValue(rawSurvey: any, variable: string): any {
    const keys = variable.split('.');
    let value = rawSurvey;

    for (const key of keys) {
      value = value?.[key];
    }

    // Return raw numeric value
    if (typeof value === 'number' && !isNaN(value)) {
      return value;
    }
    
    // Try to parse string to number
    if (typeof value === 'string') {
      const parsed = parseFloat(value);
      return isNaN(parsed) ? value : parsed;
    }
    
    return value;
  }

  getVariableValue(rawSurvey: any, variable: string, decimalPlaces: number): any {
    const keys = variable.split('.');
    let value = rawSurvey;

    for (const key of keys) {
      value = value?.[key];
    }



    // Apply precision rounding then format (matches old app's FormatHelper.GetRoundValueByPrecision + ToString("F3"))
    if (typeof value === 'number' && !isNaN(value)) {
      const roundedValue = this.getRoundValueByPrecision(value, decimalPlaces);
      return roundedValue.toFixed(decimalPlaces);
    }
    
    return value;
  }

  formatValueNoCommas(value: any, header: any): string {
    if (value == null || value == undefined) return '';
    const numericValue = parseFloat(value);
    if (isNaN(numericValue)) return value.toString();

    const currentWellUnitSystem = this._workbenchService.selectedWellData.UnitSystem || 0;
    return this._unitsHandlingService.formatNumberNoCommas(numericValue, currentWellUnitSystem, header.FormatType, header.FriendlyName);
  }

   getUnitLabel(header: any): string {
    if (!header.RequiresUnitConversion) {
      return header.UnitName || '';
    }

    // Define unit mappings for different measurement types
    const unitMappings: { [key: string]: { metric: string; english: string } } = {
      'Temperature': {
        metric: '°C',
        english: '°F'
      }
      // Add more unit mappings as needed for future columns
    };

    const unitSystem = this._workbenchService.selectedWellData.UnitSystem || 0;
    const isMetric = unitSystem === 1;
    
    // Check if we have a specific mapping for this column
    const mapping = unitMappings[header.FriendlyName];
    if (mapping) {
      return isMetric ? mapping.metric : mapping.english;
    }

    // Fall back to the generic unit label pipe for distance/length measurements
    return isMetric ? 'm' : 'ft';
  }

  onTabChange(tabIndex: number) {
    this.selectedRows = [];
    this.currHeader = this.getHeaderKey(tabIndex);
    this.currentTabKey = this.currHeader;
  }

  // Column Options Methods
  public onSettingsColumns(): void {
    const headers = this.headers.get(this.currentTabKey);
    if (headers && Array.isArray(headers)) {
      this.usersList = headers.map(header => ({
        key: header.FriendlyName,
        title: header.FriendlyName,
        direction: header.Visible ? 'right' : 'left',
        disabled: header.IsDisabledInColumnOptions || false,
        Visible: header.Visible
      }));
      this.usersList.sort((a, b) => a.title.localeCompare(b.title));
      this.isColumnOptionsModalVisible = true;
      this.isMainTransferListModified.set(false);
    }
  }

  public change(ret: any): void {
    this.isMainTransferListModified.set(true);
  }

  public onSearchToggleChange(event: boolean): void {
    this.showSearch = event;
  }

  public defaultColumnOptions(): void {
    // Helper function to get frozen columns based on tab
    const getFrozenColumns = (tabKey: string): string[] => {
      if (tabKey === 'lc' || tabKey === 'sc') {
        return ['Depth', 'Inc', 'Azi', 'TF']; // 4 columns for LC and SC
      }
      return ['Depth', 'Inc', 'Azi']; // 3 columns for other tabs
    };
    
    const frozenColumns = getFrozenColumns(this.currentTabKey);
    const headers = this.headers.get(this.currentTabKey);
    if (headers && Array.isArray(headers)) {
      const resetHeaders = headers.map(header => {
        const isFrozen = frozenColumns.includes(header.FriendlyName);
        return { ...header, Visible: true, IsFrozen: isFrozen };
      });
      this.headers.set(this.currentTabKey, resetHeaders);
      
      this.usersList = resetHeaders.map(header => ({
        key: header.FriendlyName,
        title: header.FriendlyName,
        direction: 'right',
        disabled: header.IsDisabledInColumnOptions || false,
        Visible: true
      }));
      this.usersList.sort((a, b) => a.title.localeCompare(b.title));
      
      const storageKey = `aziErrorHeadersArray_${this.currentTabKey}`;
      localStorage.setItem(storageKey, JSON.stringify(resetHeaders));
      this.isMainTransferListModified.set(false);
    }
  }

  public onSubmitColumOptions(): void {
    const headers = this.headers.get(this.currentTabKey);
    if (headers && Array.isArray(headers)) {
      const updatedHeaders = headers.map(header => {
        if (header.IsDisabledInColumnOptions) {
          return {
            ...header,
            Visible: true
          };
        }
        const transferItem = this.usersList.find(item => item.key === header.FriendlyName);
        return {
          ...header,
          Visible: transferItem ? transferItem.direction === 'right' : true
        };
      });
      
      this.headers.set(this.currentTabKey, updatedHeaders);
      
      const storageKey = `aziErrorHeadersArray_${this.currentTabKey}`;
      localStorage.setItem(storageKey, JSON.stringify(updatedHeaders));
      
      this.isColumnOptionsModalVisible = false;
      this.isMainTransferListModified.set(false);
    }
  }

  public onCancelColumnOptions(): void {
    this.isColumnOptionsModalVisible = false;
    this.isMainTransferListModified.set(false);
  }

  sortTableData(params: NzTableQueryParams): void {
    const { sort } = params;
    const currentSort = sort.find((item) => item.value !== null);
    this.sortName = (currentSort && currentSort.key) || null;
    this.sortValue = (currentSort && currentSort.value) || null;
    this.applyFilters();
  }

  applyFilters(): void {
    // Safety check: ensure aziErrorFilteredData and InputSurveys exist
    if (!this._workbenchService.aziErrorFilteredData || 
        !this._workbenchService.aziErrorFilteredData.InputSurveys) {
      console.warn('[AziError] Cannot apply filters: aziErrorFilteredData not ready');
      this.filteredInputSurveys = [];
      return;
    }
    
    this.filteredInputSurveys = this._workbenchService.aziErrorFilteredData.InputSurveys;
    if (this.sortName && this.sortName.trim() !== '') {
      this.sortFilteredData();
    }
    this.cdr.detectChanges();
  }

  sortFilteredData(): void {
    if (typeof this.sortName === 'string' && this.sortName.trim() !== '') {
      this.filteredInputSurveys.sort((a, b) => {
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
        }

        else {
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
    }
  }

  copyToClipboard(event, correctedSurvey) {
    if (event.target.checked) {
      this.selectedRows.push(correctedSurvey); // Add to selectedRows when checked
    } else {

      let index = this.selectedRows.findIndex(x => x.Id == correctedSurvey.Id)
      this.selectedRows.splice(index, 1)

    }
  }

  onRightClick(event: MouseEvent,) {
    event.preventDefault();
    this.showMenu = true;
    this.menuPosition = { x: event.clientX, y: event.clientY };
  }
  @HostListener('document:click')
  hideMenu() {
    this.showMenu = false;
  }

  @HostListener('document:click', ['$event'])
  handleClick(event: MouseEvent) {
    const clickedInsideMenu = (event.target as HTMLElement).closest('.context-menu');
    if (!clickedInsideMenu) {
      this.showMenu = false;
    }

    // Clear selection only when clicking on background/empty areas
    const clickedElement = event.target as HTMLElement;
    const tagName = clickedElement.tagName.toLowerCase();
    
    // Only clear if clicked on body or main container backgrounds (not on any interactive elements)
    if (tagName === 'body' || clickedElement.classList.contains('azi-error-container')) {
      const selectionKey = this.selectionKeyMap[this.currHeader];
      if (this.selectedData[selectionKey] && this.selectedData[selectionKey].length > 0) {
        this.clearSelection(selectionKey);
        this.cdr.detectChanges();
      }
    }
  }

  @HostListener('document:keydown', ['$event'])
  onKeyDown(event: KeyboardEvent): void {
    // Only process keyboard events if this tab is active
    if (this.activeSidebar !== 'AziError') {
      return;
    }

    // Handle Escape key for fullscreen
    if (event.key === 'Escape' && this.isFullscreen) {
      this.toggleFullscreen();
      event.preventDefault();
      return;
    }

    // Handle Ctrl+A (Select All)
    if (event.ctrlKey && (event.key === 'a' || event.key === 'A')) {
      // Check if any modal is open
      if (this.isColumnOptionsModalVisible) {
        return; // Let the modal handle the event
      }

      event.preventDefault();
      this.selectAllRows();
      this.cdr.detectChanges();
    }

    // Handle Ctrl+C (Copy)
    if (event.ctrlKey && (event.key === 'c' || event.key === 'C')) {
      // Check if any modal is open
      if (this.isColumnOptionsModalVisible) {
        return; // Let the modal handle the event
      }

      // Check if focus is on an input/textarea - let browser handle native copy
      const activeElement = document.activeElement as HTMLElement;
      if (activeElement && (activeElement.tagName === 'INPUT' || activeElement.tagName === 'TEXTAREA' || activeElement.isContentEditable)) {
        return; // Let the input/textarea handle its own copy
      }

      const selectionKey = this.selectionKeyMap[this.currHeader];

      // Only copy if there are selected rows
      if (this.selectedData[selectionKey].length === 0) {
        return;
      }

      event.preventDefault();
      this.copySurveys(true); // Copy with precision
      this.cdr.detectChanges();
    }
  }

  selectAllRows(): void {
    // Select all rows from the current tab's data
    const dataMap = {
      input: this._workbenchService.aziErrorFilteredData?.InputSurveys || [],
      pos: this._workbenchService.aziErrorFilteredData?.PositionDatas || [],
      lc: this._workbenchService.aziErrorFilteredData?.LCDatas || [],
      sc: this._workbenchService.aziErrorFilteredData?.SCDatas || [],
      lcpe: this._workbenchService.aziErrorFilteredData?.LCPositionDatas || [],
      scpe: this._workbenchService.aziErrorFilteredData?.SCPositionDatas || []
    };

    const selectionKey = this.selectionKeyMap[this.currHeader];
    this.selectedData[selectionKey] = [...dataMap[this.currHeader]];
    this.cdr.detectChanges();
  }

  copySurveys(withPrecision: boolean): void {
    const selectionKey = this.selectionKeyMap[this.currHeader];

    const currentHeaders = this.headers.get(this.currHeader) || [];
    const visibleHeaders = currentHeaders.filter(header => header.Visible);
    
    if (visibleHeaders.length === 0 || this.selectedData[selectionKey].length === 0) {
      return;
    }

    // Build header row
    const headerRow = visibleHeaders
      .map(header => {
        const unitLabel = this.getUnitLabel(header);
        const headerName = this.getDynamicHeaderName(header);
        const nameWithUnit = unitLabel && unitLabel !== ''
          ? `${headerName} (${unitLabel})`
          : headerName;
        return nameWithUnit;
      })
      .join('\t');

    // Build data rows
    const clipboardData = this.selectedData[selectionKey]
      .map(rowData => {
        const rowValues = visibleHeaders
          .map(header => {
            const variable = header.Variable;
            
            // Handle other columns
            const keys = variable.split('.');
            let value: any = rowData;
            
            for (const key of keys) {
              if (value == null) {
                break;
              }
              value = value[key];
            }

            if (value === null || value === undefined) {
              return '';
            }

            // Handle numeric values
            if (typeof value === 'number') {
              if (withPrecision) {
                // Special handling for Depth: 3 decimals in metric, 2 in ft
                const unitSystem = this._workbenchService.selectedWellData.UnitSystem || 0;
                const isMetric = unitSystem === 1;
                const isDepthColumn = header.FriendlyName === 'Depth' || variable === 'Depth' || variable.endsWith('.Depth');
                
                if (isDepthColumn) {
                  return value.toFixed(isMetric ? 3 : 2);
                }
                if (header.DecPlaces !== undefined) {
                  return value.toFixed(header.DecPlaces);
                }
              }
              return value.toString();
            }

            // Handle date formats
            if (header.IsDateFormat && this._internalUserCommonService) {
              return this._internalUserCommonService.formatDateToDDMMMYY(value) || '';
            }

            return value.toString();
          });
        
        return rowValues.join('\t');
      })
      .join('\n');

    const dataWithHeaders = `${headerRow}\n${clipboardData}`;
    
    navigator.clipboard
      .writeText(dataWithHeaders)
      .then(() => {
        this._notification.success('', 'Data copied to clipboard', {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
      })
      .catch(err => {
        console.error('Failed to copy to clipboard:', err);
        this._notification.error('', 'Failed to copy to clipboard', {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
      });
  }


  clearSelection(key: string): void {
    this.selectedData[key] = [];
    this.lastSelectedRow[key] = null;
  }

  isSelected(rowData: any, key: string): boolean {
    return this.selectedData[key].includes(rowData);
  }

  onSelectRow(event: MouseEvent, rowData: any, rowIndex: number, key: string, dataList: any[]): void {
    if (!(event.ctrlKey || event.shiftKey)) {
      if (this.wasDragging) {
        this.wasDragging = false;
        return;
      }
      this.clearSelection(key);
      this.selectedData[key] = [rowData];
      this.lastSelectedRow[key] = rowIndex;
    } else if (event.ctrlKey) {
      if (this.wasDragging) {
        this.wasDragging = false;
        return;
      }
      const index = this.selectedData[key].findIndex(data => data === rowData);
      if (index !== -1) {
        this.selectedData[key].splice(index, 1);
      } else {
        this.selectedData[key].push(rowData);
      }
      this.lastSelectedRow[key] = rowIndex;
    } else if (event.shiftKey && this.lastSelectedRow[key] !== null) {
      const start = Math.min(this.lastSelectedRow[key], rowIndex);
      const end = Math.max(this.lastSelectedRow[key], rowIndex);
      for (let i = start; i <= end; i++) {
        if (!this.selectedData[key].includes(dataList[i])) {
          this.selectedData[key].push(dataList[i]);
        }
      }
    }
  }

  // Drag selection methods
  onRowMouseDown(e: MouseEvent, row: any, idx: number, key: string, td: any): void {
    if (e.button === 2) return;
    if (e.shiftKey) return;
    const el = e.target as HTMLElement;
    if (['INPUT', 'SELECT', 'TEXTAREA', 'BUTTON', 'A'].includes(el.tagName) ||
        el.closest('.ant-select, .ant-input, .ant-btn, .custom-select')) return;
    e.preventDefault();
    this.wasDragging = false;
    this.dragStartIdx = idx;
    this.dragKey = key;
    if (e.ctrlKey) {
      this.dragPreservedSelection = [...(this.selectedData[key] || [])];
    } else {
      this.dragPreservedSelection = [];
      this.selectedData[key] = [row];
      this.lastSelectedRow[key] = idx;
    }
    this.cdr.detectChanges();
  }

  onRowMouseEnter(e: MouseEvent, row: any, idx: number, key: string, td: any): void {
    if (this.dragStartIdx === -1 || key !== this.dragKey) return;
    this.wasDragging = true;
    const start = Math.min(this.dragStartIdx, idx);
    const end = Math.max(this.dragStartIdx, idx);
    const newRange = Array.isArray(td) ? td.slice(start, end + 1) : [];
    const merged = [...this.dragPreservedSelection];
    for (const item of newRange) {
      if (!merged.includes(item)) merged.push(item);
    }
    this.selectedData[key] = merged;
    this.cdr.detectChanges();
  }

  @HostListener('document:mouseup')
  onDocumentMouseUp(): void {
    this.dragStartIdx = -1;
    this.dragPreservedSelection = [];
  }

  onCopyPrecision(data: any) {
    this.copyDataWithUnitConversion(data, false); // Copy raw data with full precision
  }

  onCopy(data: any) {
    this.copyDataWithUnitConversion(data, true); // Copy formatted data as displayed
  }

  private copyDataWithUnitConversion(data: any[], withPrecision: boolean): void {
    const currentHeaders = this.headers.get(this.currHeader) || [];
    const visibleHeaders = currentHeaders.filter(header => header.Visible);
    
    if (visibleHeaders.length === 0 || !data || data.length === 0) {
      return;
    }

    // Build header row
    const headerRow = visibleHeaders
      .map(header => {
        const unitLabel = this.getUnitLabel(header);
        const headerName = this.getDynamicHeaderName(header);
        const nameWithUnit = unitLabel && unitLabel !== ''
          ? `${headerName} (${unitLabel})`
          : headerName;
        return nameWithUnit;
      })
      .join('\t');

    // Get unit system
    const unitSystem = this._workbenchService.selectedWellData.UnitSystem || 0;
    const isMetric = unitSystem === 1;

    // Process each row and collect observables for unit conversions
    const rowObservables = data.map(rowData => {
      const cellObservables = visibleHeaders.map(header => {
        const variable = header.Variable;
        
        // Handle other columns
        const keys = variable.split('.');
        let value: any = rowData;
        
        for (const key of keys) {
          if (value == null) {
            break;
          }
          value = value[key];
        }

        if (value === null || value === undefined) {
          return of('');
        }

        // Handle date formats
        if (header.IsDateFormat && this._internalUserCommonService) {
          return of(this._internalUserCommonService.formatDateToDDMMMYY(value) || '');
        }

        // Handle numeric values with unit conversion
        if (typeof value === 'number') {
          // Apply unit conversion if required
          if (header.RequiresUnitConversion && isMetric) {
            return this._unitsHandlingService.getVariableInfo(value, variable, 'English', 'Metric').pipe(
              map(convertedValue => {
                if (convertedValue === null || convertedValue === undefined) {
                  return '';
                }
                if (withPrecision) {
                  // Special handling for Depth: 3 decimals in metric, 2 in ft
                  const isDepthColumn = header.FriendlyName === 'Depth' || variable === 'Depth' || variable.endsWith('.Depth');
                  if (isDepthColumn) {
                    return convertedValue.toFixed(3); // Metric uses 3 decimals
                  }
                  if (header.DecPlaces !== undefined) {
                    return convertedValue.toFixed(header.DecPlaces);
                  }
                }
                return convertedValue.toString();
              })
            );
          } else {
            // No conversion needed (English/ft)
            if (withPrecision) {
              // Special handling for Depth: 2 decimals in ft
              const isDepthColumn = header.FriendlyName === 'Depth' || variable === 'Depth' || variable.endsWith('.Depth');
              if (isDepthColumn) {
                return of(value.toFixed(2)); // English/ft uses 2 decimals
              }
              if (header.DecPlaces !== undefined) {
                return of(value.toFixed(header.DecPlaces));
              }
            }
            return of(value.toString());
          }
        }

        return of(value.toString());
      });
      
      // Combine all cell values for this row
      return forkJoin(cellObservables).pipe(
        map((cellValues: string[]) => cellValues.join('\t'))
      );
    });

    // Wait for all rows to be processed
    forkJoin(rowObservables).subscribe({
      next: (rows: string[]) => {
        const clipboardData = rows.join('\n');
        const dataWithHeaders = `${headerRow}\n${clipboardData}`;
        
        navigator.clipboard
          .writeText(dataWithHeaders)
          .then(() => {
            this._notification.success('', 'Table data copied', {
              nzClass: 'notification-class',
              nzPlacement: 'topRight',
              nzDuration: 2000,
            });
          })
          .catch(err => {
            console.error('Failed to copy table data:', err);
            this._notification.error('', 'Failed to copy to clipboard', {
              nzClass: 'notification-class',
              nzPlacement: 'topRight',
              nzDuration: 2000,
            });
          });
      },
      error: (err) => {
        console.error('Failed to process data for clipboard:', err);
        this._notification.error('', 'Failed to copy to clipboard', {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
      }
    });
  }

  public setColorCode(data: any, header: any) {
    if (header.ColorVariable) {
      if (header.ColorCodes.length === 1) {
        return header.ColorCodes[0]
      } else {
        const index = data[header.ColorVariable]
        return header.ColorCodes[index]
      }
    }

    return null
  }

  getDynamicHeaderName(header: any): string {
    if (header.Variable === 'aziErrorAzimuth') {
      const northRef = this.getNorthReferenceType();
      return `Azi <${northRef}>`;
    }
    return header.FriendlyName;
  }

  /**
   * Get the left position for frozen columns
   * Returns pixel value for frozen columns, false for non-frozen
   */
  getColumnLeftPosition(tabKey: string, index: number): string | boolean {
    const headers = this.headers.get(tabKey);
    if (!headers || !Array.isArray(headers)) {
      return false;
    }

    const header = headers[index];
    if (!header || !header.IsFrozen) {
      return false;
    }

    // Calculate cumulative width for frozen columns
    let leftPosition = 45; // Start after Sl No column (45px)
    
    for (let i = 0; i < index; i++) {
      const prevHeader = headers[i];
      if (prevHeader && prevHeader.Visible && prevHeader.IsFrozen) {
        // Parse width from string like "100px" to number
        const widthStr = prevHeader.ColumnWidth || '100px';
        const width = parseInt(widthStr.replace('px', ''), 10) || 100;
        leftPosition += width;
      }
    }

    return `${leftPosition}px`;
  }

  private getNorthReferenceType(): string {
    // Get the north reference from the selected well data (set when user adds/selects the well)
    const northRef = this._workbenchService.selectedWellData?.NorthReference ?? MxSNorthReference.Grid;
    
    switch (northRef) {
      case MxSNorthReference.Grid:
        return 'Grid';
      case MxSNorthReference.True:
        return 'True';
      case MxSNorthReference.Magnetic:
        return 'Magnetic';
      default:
        return 'Grid';
    }
  }

  private refreshVirtualScrollViewport(): void {
    if (this.nzTableComponent?.cdkVirtualScrollViewport) {
      const viewport = this.nzTableComponent.cdkVirtualScrollViewport;
      // Just force viewport to recalculate size without scrolling
      viewport.checkViewportSize();
    }
  }

  private scheduleViewportRefresh(): void {
    const delays = [50, 200, 500, 1000];
    delays.forEach(delay => {
      setTimeout(() => {
        this.refreshVirtualScrollViewport();
      }, delay);
    });
  }

  ngAfterViewInit(): void {
    this.nzTableComponent?.cdkVirtualScrollViewport?.scrolledIndexChange
      .pipe(takeUntil(this.destroy$))
      .subscribe((data: number) => {
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next(true);
    this.destroy$.complete();
  }

  // Table resize handlers for all tabs
  onTableResize({ height }: any): void {
    this.tableHeight = height;
  }

  onPosTableResize({ height }: any): void {
    this.posTableHeight = height;
  }

  onLcTableResize({ height }: any): void {
    this.lcTableHeight = height;
  }

  onScTableResize({ height }: any): void {
    this.scTableHeight = height;
  }

  onLcpeTableResize({ height }: any): void {
    this.lcpeTableHeight = height;
  }

  onScpeTableResize({ height }: any): void {
    this.scpeTableHeight = height;
  }

  // Generic column resize handler for all tables
  onColumnResize({ width }: NzResizeEvent, friendlyName: string, tabName: string): void {
    const headerArray = this.headers.get(tabName);
    if (headerArray) {
      const updatedHeaders = headerArray.map((header: any) => {
        if (header.FriendlyName === friendlyName) {
          return { ...header, ColumnWidth: `${width}px` };
        }
        return header;
      });
      this.headers.set(tabName, updatedHeaders);
      localStorage.setItem(`aziErrorHeadersArray_${tabName}`, JSON.stringify(updatedHeaders));
      this.cdr.detectChanges();
    }
  }

  // Generic column reordering handler for all tables
  dropColumn(headerKey: string, event: CdkDragDrop<string[]>): void {
    const headers = this.headers.get(headerKey);
    if (headers) {
      // Adjust indices to skip the first non-draggable column (index 0)
      const adjustedPrevIndex = event.previousIndex + 1;
      const adjustedCurrentIndex = event.currentIndex + 1;
      moveItemInArray(headers, adjustedPrevIndex, adjustedCurrentIndex);
      localStorage.setItem(`aziErrorHeadersArray_${headerKey}`, JSON.stringify(headers));
      this.cdr.detectChanges();
    }
  }

  // Wrapper methods for each table to maintain compatibility
  dropInputColumn(event: CdkDragDrop<string[]>): void {
    this.dropColumn('input', event);
  }

  dropPosColumn(event: CdkDragDrop<string[]>): void {
    this.dropColumn('pos', event);
  }

  dropLcColumn(event: CdkDragDrop<string[]>): void {
    this.dropColumn('lc', event);
  }

  dropScColumn(event: CdkDragDrop<string[]>): void {
    this.dropColumn('sc', event);
  }

  dropLcpeColumn(event: CdkDragDrop<string[]>): void {
    this.dropColumn('lcpe', event);
  }

  dropScpeColumn(event: CdkDragDrop<string[]>): void {
    this.dropColumn('scpe', event);
  }

  // Fullscreen toggle method
  toggleFullscreen(): void {
    this.isFullscreen = !this.isFullscreen;
    this._commonService.setFullscreen(this.isFullscreen);
    
    // Update table heights for fullscreen mode
    if (this.isFullscreen) {
      const fullscreenHeight = window.innerHeight - 120; // Account for header and padding
      this.tableHeight = fullscreenHeight;
      this.posTableHeight = fullscreenHeight;
      this.lcTableHeight = fullscreenHeight;
      this.scTableHeight = fullscreenHeight;
      this.lcpeTableHeight = fullscreenHeight;
      this.scpeTableHeight = fullscreenHeight;
      this.maxTableHeight = fullscreenHeight;
    } else {
      // Reset to default heights
      this.tableHeight = 300;
      this.posTableHeight = 300;
      this.lcTableHeight = 300;
      this.scTableHeight = 300;
      this.lcpeTableHeight = 300;
      this.scpeTableHeight = 300;
      this.maxTableHeight = window.innerHeight * 0.7;
    }
    
    this.cdr.detectChanges();
    
    // Force table refresh after a short delay
    setTimeout(() => {
      this.refreshVirtualScrollViewport();
    }, 100);
  }

}