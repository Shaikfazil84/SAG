import { Component, OnInit, ViewChild, AfterViewInit, AfterViewChecked, OnDestroy, ChangeDetectorRef, ChangeDetectionStrategy, HostListener, signal, Input } from '@angular/core';
import * as _ from 'lodash';
import { forkJoin, of } from 'rxjs';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { Subject } from 'rxjs';
import { NzTableComponent, NzTableModule, NzTableQueryParams } from 'ng-zorro-antd/table';
import { takeUntil, map } from 'rxjs/operators';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { CommunicationService } from 'src/app/services/communication.service';
import { WorkbenchService } from '../workbench.service';
import { MxWorkBenchMSAState } from 'src/app/enums/MxsWorkBench';
import { number } from 'echarts';
import { CommonModule } from '@angular/common';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { FormsModule } from '@angular/forms';
import { EnumKeyValueListPipe } from 'src/app/pipes/enum-key-value.pipe';
import { NzMenuModule } from 'ng-zorro-antd/menu';
import { UnitFromatPipe } from 'src/app/pipes/unit-fromat.pipe';
import { NorthReferencePipe } from 'src/app/pipes/north-reference.pipe';
import { UnitsHandlingService } from 'src/app/services/units-handling.service';
import { NzTransferModule, TransferChange, TransferItem } from 'ng-zorro-antd/transfer';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzSwitchModule } from 'ng-zorro-antd/switch';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzResizableModule, NzResizeEvent } from 'ng-zorro-antd/resizable';
import { CdkDragDrop, DragDropModule, moveItemInArray } from '@angular/cdk/drag-drop';
import { CommonService } from 'src/app/services/common.service';
import { DraggableModalDirective } from 'src/app/directives/draggable-modal.directive';

@Component({
  selector: 'app-caz-one',
  standalone: true,
  imports: [CommonModule, NzTabsModule, NzTableModule, NzSelectModule, FormsModule, EnumKeyValueListPipe, NzMenuModule, UnitFromatPipe, NorthReferencePipe, NzTransferModule, NzModalModule, NzSwitchModule, NzButtonModule, NzIconModule, NzResizableModule, DragDropModule, DraggableModalDirective],
  templateUrl: './caz-one.component.html',
  styleUrls: ['./caz-one.component.less'],
  changeDetection: ChangeDetectionStrategy.OnPush
})

export class CazOneComponent implements OnInit, AfterViewInit, AfterViewChecked, OnDestroy {
  private isCheckingView = false;

  @Input() activeSidebar: string = 'Caz1';
  @ViewChild('virtualTable', { static: false }) nzTableComponent?: NzTableComponent<any>;
  private destroy$ = new Subject();
  private currHeader: string = 'input';
  private tabSwitchStartTime: number = 0;
  public currentTabIndex: number = 0;
  public selectedRows: any[] = [];
  public headers: Map<string, any> = new Map();
  public headersDefault: Map<string, any> = new Map();
  public headersTempArr: Map<string, any> = new Map();
  public colorCodes: any;
  public MsaState = MxWorkBenchMSAState;
  public activeTab: string = 'wbInput';
  public mstaState = 0;
  public CazExcludedSurveys = ''
  public sortName: string | null = null;
  public sortValue: string | null = null;
  public filteredInputSurveys: [];
  showMenu = false;
  showMsaMenu = false;
  menuPosition = { x: 0, y: 0 };
  private isActiveTab: boolean = true; // Track if this component's tab is active
  public currentTab: string = 'input'; // Track current active tab
  
  // Selection key mapping to avoid duplication
  private readonly selectionKeyMap = {
    input: 'input',
    raw: 'raw',
    TFC: 'TFC',
    TransXY: 'TransXY',
    SFE: 'SFE',
    OSS: 'OSS'
  };
  
  // Column options properties
  public isonColumnOptionVissible: boolean = false;
  public usersList: TransferItem[] = [];
  public usersTempList: TransferItem[] = [];
  public isMainTransferListModified = signal(false);
  public disabled = false;
  public showSearch = false;
  public isTransferChanged = false;
  public filterOption = (inputValue: string, item: any): boolean => {
    return item.title.toLowerCase().indexOf(inputValue.toLowerCase()) > -1;
  };
  
  public selectedData: { [key: string]: Array<any> } = {
    input: [],
    raw: [],
    TFC: [],
    TransXY: [],
    SFE: [],
    OSS: []
  };

  public lastSelectedRow: { [key: string]: any } = {
    input: null,
    raw: null,
    TFC: null,
    TransXY: null,
    SFE: null,
    OSS: null
  };

  // Drag selection
  private dragStartIdx: number = -1;
  private dragPreservedSelection: any[] = [];
  private wasDragging = false;
  private dragKey: string = '';

  // Table height properties - shared across all workbench tabs via service
  get tableHeight(): number { return this._workbenchService.sharedTableHeight; }
  set tableHeight(val: number) { this._workbenchService.sharedTableHeight = val; }
  get rawDataTableHeight(): number { return this._workbenchService.sharedTableHeight; }
  set rawDataTableHeight(val: number) { this._workbenchService.sharedTableHeight = val; }
  get tfcTableHeight(): number { return this._workbenchService.sharedTableHeight; }
  set tfcTableHeight(val: number) { this._workbenchService.sharedTableHeight = val; }
  get transXYTableHeight(): number { return this._workbenchService.sharedTableHeight; }
  set transXYTableHeight(val: number) { this._workbenchService.sharedTableHeight = val; }
  get sfeTableHeight(): number { return this._workbenchService.sharedTableHeight; }
  set sfeTableHeight(val: number) { this._workbenchService.sharedTableHeight = val; }
  get ossTableHeight(): number { return this._workbenchService.sharedTableHeight; }
  set ossTableHeight(val: number) { this._workbenchService.sharedTableHeight = val; }
  public maxTableHeight: number = window.innerHeight * 0.7; // 70% of viewport height

  // Fullscreen property
  public isFullscreen: boolean = false;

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
    const initStartTime = performance.now();
    
    // Subscribe to data changes to refresh viewport
    this._workbenchService.chartStateChanged.pipe(takeUntil(this.destroy$)).subscribe((payload) => {
      const data = payload?.data || payload;
      // ⚠️ FIX: Check only activeSidebar, not payload.service (which is null from pump filter)
      if (this.activeSidebar === 'Caz1' && data) {
        // ⚠️ FIX: Check for InputSurveys too - after pump filter, only InputSurveys may be populated
        if (data && (data.InputSurveys || data.RawDatas || data.TfcDatas || data.TxyDatas || data.SfeDatas || data.DiyDatas)) {
          this.cdr.detectChanges();
          setTimeout(() => { this.refreshVirtualScrollViewport(); }, 50);
          setTimeout(() => { this.refreshVirtualScrollViewport(); }, 200);
          setTimeout(() => { this.refreshVirtualScrollViewport(); }, 500);
          setTimeout(() => { this.refreshVirtualScrollViewport(); }, 1000);
        }
      }
    });

    this.setPumpStatus("cazOneData", "RawDatas", this._workbenchService.pumpStatus)
    this.setPumpStatus("cazOneData", "TfcDatas", this._workbenchService.pumpStatus)
    this.setPumpStatus("cazOneData", "TxyDatas", this._workbenchService.pumpStatus)
    this.setPumpStatus("cazOneData", "SfeDatas", this._workbenchService.pumpStatus)
    this.setPumpStatus("cazOneData", "DiyDatas", this._workbenchService.pumpStatus)

    const headerEndPoints = [
      'CazOneInput',
      'CazRawData',
      'CazTFC',
      'CazTransXY',
      'CazSFE',
      'CazOss',
    ];

    let headerRequests = headerEndPoints.map((endpoint) =>
      this._communicationService.getWBData(endpoint)
    );

    forkJoin(headerRequests).subscribe((headersData) => {
      headersData.forEach((data: any, index) => {
        const headerKey = this.getHeaderKey(index);
        const storageKey = `cazOneHeadersArray_${headerKey}`;
        const storedHeaders = localStorage.getItem(storageKey);
        
        let headers = data;
        if (storedHeaders) {
          // Merge stored visibility settings with fetched headers
          const parsedStored = JSON.parse(storedHeaders);
          const visibilityMap = new Map(parsedStored.map(h => [h.FriendlyName, h.Visible]));
          headers = data.map(header => {
            if (header.IsDisabledInColumnOptions) {
              return {
                ...header,
                Visible: true
              };
            }
            return {
              ...header,
              Visible: visibilityMap.has(header.FriendlyName) ? visibilityMap.get(header.FriendlyName) : true
            };
          });
        } else {
          // No stored settings - set all columns to visible by default
          headers = data.map(header => ({
            ...header,
            Visible: true
          }));
        }
        
        this.headers.set(headerKey, headers);
        // Default headers should also have all columns visible
        const defaultHeaders = data.map(header => ({
          ...header,
          Visible: true
        }));
        this.headersDefault.set(headerKey, _.cloneDeep(defaultHeaders));
        this.headersTempArr.set(headerKey, _.cloneDeep(headers));
      });
      
      // Trigger change detection after headers load to render table columns
      this.cdr.detectChanges();
    });

    this._communicationService.getWBData("CazColorCodes").subscribe(data => {
      this.colorCodes = data;
    })
  }

  private getHeaderKey(index: number): string {
    const keyMap = ['input', 'raw', 'TFC', 'TransXY', 'SFE', 'OSS'];
    return keyMap[index] || `other${index + 1}`;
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
    
    // Backend already processes these Visible properties for all tabs:
    // - OSS: bGmVisible, bGmMavVisible, sxyVisible, sxyMavVisible
    // - TFC: bGmVisible, bGmMavVisible, sxyVisible, sxyMavVisible
    // - Raw: bGmMavVisible, sxyVisible, sxyMavVisible
    // - SFE: bGmVisible, bGmMavVisible
    // - TransXY: bGmMavVisible, sxyVisible, sxyMavVisible
    // Backend transforms: null → "n/a", NaN → "No IFR1", number → string
    // So we don't need special handling - just pass through
    
    if (value.bGmMav == null) {
     value.bGmMav = (0).toFixed(3);
    }
    if (value.sxy == null) {
      value.sxy = (0).toFixed(3);
    }
    if (value?.sx) {
      value?.sx?.toFixed(3);
    }
    if (value?.sy) {
      value?.sy?.toFixed(3);
    }
    if (value?.dDip) {
      value?.dDip?.toFixed(3);
    }
    if (value.nomDip !== undefined && value.nomDip !== null) {
      if (value.nomDip !== 0) {
        value.nomDip = parseFloat(value.nomDip).toFixed(3);
      } else {
        value.nomDip = (0).toFixed(3);
      }
    }

    if (value.nomGrid !== undefined && value.nomGrid !== null) {
      if (value.nomGrid !== 0) {
        value.nomGrid = parseFloat(value.nomGrid).toFixed(3);
      } else {
        value.nomGrid = (0).toFixed(3);
      }
    }

    if (value.nomDeclination !== undefined && value.nomDeclination !== null) {
      if (value.nomDeclination !== 0) {
        value.nomDeclination = parseFloat(value.nomDeclination).toFixed(3);
      } else {
        value.nomDeclination = (0).toFixed(3);
      }
    }

    // for (const key of keys) {
    //   if (value[key] && typeof value[key] === 'number') {
    //     value = value[key]?.toFixed(decimalPlaces);
    //   } else {
    //     value = value[key];
    //   }
    // }

    for (const key of keys) {
      const numValue = value[key];
      // Check if it's a valid numeric value, excluding empty strings
      if (numValue !== null && numValue !== undefined && numValue !== '' && !isNaN(Number(numValue))) {
        value = Number(numValue).toFixed(decimalPlaces);
      } else {
        value = numValue; 
      }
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

  /**
   * Get the display header with dynamic north reference
   * @param header Column header configuration object
   * @returns Formatted header string with current north reference
   */
  getColumnHeader(header: any): string {
    // If column doesn't require north reference conversion, return as-is
    if (!header.RequiresNorthReference) {
      return header.FriendlyName;
    }

    // Get current north reference from service
    const northRef = this._workbenchService.selectedWellData?.NorthReference;
    
    // Convert enum to display text
    const northRefDisplay = this.getNorthReferenceDisplayText(northRef);
    
    // Replace placeholder with actual north reference
    return header.FriendlyName.replace('{NorthReference}', northRefDisplay);
  }

  /**
   * Get display text for north reference enum
   * @param northRef North reference enum value (0=Grid, 1=True, 2=Magnetic)
   * @returns Display text (True, Grid, or Magnetic)
   */
  private getNorthReferenceDisplayText(northRef: number | undefined): string {
    if (northRef === undefined || northRef === null) {
      return 'Grid'; // Default fallback
    }
    
    switch (northRef) {
      case 1: // MxSNorthReference.True
        return 'True';
      case 0: // MxSNorthReference.Grid
        return 'Grid';
      case 2: // MxSNorthReference.Magnetic
        return 'Magnetic';
      default:
        return 'Grid';
    }
  }


  onTabChange(tabIndex: number) {
    this.tabSwitchStartTime = performance.now();
    this.currentTabIndex = tabIndex;
    const targetTab = this.getHeaderKey(tabIndex);
    const dataSize = this._workbenchService.cazOneFilteredData?.InputSurveys?.length || 0;
    
    
    this.selectedRows = [];
    this.currHeader = targetTab;
    
    const methodEndTime = performance.now();
    
    // Trigger change detection tracking
    this.cdr.detectChanges();
    
    // Log after change detection completes and RESET to stop infinite logging
    setTimeout(() => {
      const renderCompleteTime = performance.now();
      const totalTime = renderCompleteTime - this.tabSwitchStartTime;
      
      // CRITICAL: Reset to stop ngAfterViewChecked from logging infinitely
      this.tabSwitchStartTime = 0;
    }, 0);
  }

  sortTableData(params: NzTableQueryParams): void {
    const { sort } = params;
    const currentSort = sort.find((item) => item.value !== null);
    this.sortName = (currentSort && currentSort.key) || null;
    this.sortValue = (currentSort && currentSort.value) || null;
    this.applyFilters();
  }

  applyFilters(): void {
    this.filteredInputSurveys = this._workbenchService.cazOneFilteredData.InputSurveys;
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
      this.selectedRows.push(correctedSurvey);
    } else {

      let index = this.selectedRows.findIndex(x => x.Id == correctedSurvey.Id)
      this.selectedRows.splice(index, 1)

    }
  }

  onCopyPrecision(data: any) {
    this.copyDataWithUnitConversion(data, false); // Copy raw data with full precision
  }

  onCopy(data: any) {
    this.copyDataWithUnitConversion(data, true); // Copy formatted data as displayed
  }

  onCopyMeanAllValues(data: any) {
    this.copySurveys(true, true); // withPrecision = true, meanAllOnly = true
  }

  hasMeanAllInSelection(key: string): boolean {
    // Check if any of the selected rows has 'Mean All' as msaStaticState
    const selectedRows = this.selectedData[key] || [];
    return selectedRows.some((row: any) => row.msaStaticState === 'Mean All');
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
        const nameWithUnit = unitLabel && unitLabel !== ''
          ? `${header.FriendlyName} (${unitLabel})`
          : header.FriendlyName;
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
        
        // Handle MSA State column specially
        if (variable === 'MsaState' || variable === 'msaState' || header.FriendlyName === 'MSA State') {
          // Handle static state rows first
          if (rowData.msaStaticState) {
            return of(rowData.msaStaticState);
          }
          
          const msaState = rowData.MsaState ?? rowData.msaState;
          if (msaState !== null && msaState !== undefined) {
            // Convert enum value to label
            const enumKeys = Object.keys(this.MsaState).filter(key => !isNaN(Number(this.MsaState[key])));
            const enumKey = enumKeys.find(key => this.MsaState[key] === msaState);
            return of(enumKey || msaState.toString());
          }
          return of('');
        }
        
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
   if (typeof value === 'string') {
          const parsed = parseFloat(value);
          if (!isNaN(parsed)) {
            value = parsed;
          }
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

  // onInputMSAChange(event: number, correctedSurvey: any) {
  //   this._workbenchService.cazOneFilteredData.InputSurveys.forEach(survey => {
  //     if (survey && survey.depth === correctedSurvey.depth) {
  //       survey.msaState = event;
  //     }
  //   })
  // }
  onInputMSAChange(event: number, correctedSurvey: any) {
  this._workbenchService.cazOneFilteredData.InputSurveys.forEach(survey => {
    if (survey === correctedSurvey) {
      survey.msaState = event;
      // Store MSA state change to update solution (matching WPF WorkbanchResult_PropertyChanged)
      if (survey.depth !== undefined && survey.dateTime) {
        this._workbenchService.storeMsaStateChange('Caz1', survey.depth, survey.dateTime, event);
      }
    }
  });
}

  setMsaStateForSelected(msaState: number) {
    const tabKey = this.currentTab;
    const selectedRows = this.selectedData[tabKey];
    
    if (selectedRows && selectedRows.length > 0) {
      selectedRows.forEach(row => {
        // All tabs in caz-one use lowercase msaState
        row.msaState = msaState;
        // Store MSA state change to update solution (matching WPF WorkbanchResult_PropertyChanged)
        if (row.depth !== undefined && row.dateTime) {
          this._workbenchService.storeMsaStateChange('Caz1', row.depth, row.dateTime, msaState);
        }
      });
      this.showMsaMenu = false;
      this.cdr.detectChanges();
    }
  }


  onRawMSAChange(event: number, correctedSurvey: any) {
    // Update Raw data display
    this._workbenchService.cazOneFilteredData.RawDatas?.forEach(survey => {
      if (survey && survey.depth === correctedSurvey.depth && survey.dateTime === correctedSurvey.dateTime) {
        survey.msaState = event;
      }
    });
    
    // Find matching Input survey by depth/dateTime and persist (matching WPF WorkbanchResult_PropertyChanged)
    const inputSurvey = this._workbenchService.cazOneFilteredData.InputSurveys?.find(s => 
      s.depth === correctedSurvey.depth && s.dateTime === correctedSurvey.dateTime
    );
    if (inputSurvey) {
      inputSurvey.msaState = event;
      this._workbenchService.storeMsaStateChange('Caz1', inputSurvey.depth, inputSurvey.dateTime, event);
    }
  }

 onTFSMSAChange(event: number, correctedSurvey: any) {
    // Update TFC data display
    this._workbenchService.cazOneFilteredData.TfcDatas?.forEach(survey => {
      if (survey && survey.depth === correctedSurvey.depth && survey.dateTime === correctedSurvey.dateTime) {
        survey.msaState = event;
      }
    });
    
    // Find matching Input survey by depth/dateTime and persist (matching WPF WorkbanchResult_PropertyChanged)
    const inputSurvey = this._workbenchService.cazOneFilteredData.InputSurveys?.find(s => 
      s.depth === correctedSurvey.depth && s.dateTime === correctedSurvey.dateTime
    );
    if (inputSurvey) {
      inputSurvey.msaState = event;
      this._workbenchService.storeMsaStateChange('Caz1', inputSurvey.depth, inputSurvey.dateTime, event);
    }
  }

  onTransMSAChange(event: number, correctedSurvey: any) {
    // Update TransXY data display
    this._workbenchService.cazOneFilteredData.TxyDatas?.forEach(survey => {
      if (survey && survey.depth === correctedSurvey.depth && survey.dateTime === correctedSurvey.dateTime) {
        survey.msaState = event;
      }
    });
    
    // Find matching Input survey by depth/dateTime and persist (matching WPF WorkbanchResult_PropertyChanged)
    const inputSurvey = this._workbenchService.cazOneFilteredData.InputSurveys?.find(s => 
      s.depth === correctedSurvey.depth && s.dateTime === correctedSurvey.dateTime
    );
    if (inputSurvey) {
      inputSurvey.msaState = event;
      this._workbenchService.storeMsaStateChange('Caz1', inputSurvey.depth, inputSurvey.dateTime, event);
    }
  }

  onSFEMSAChange(event: number, correctedSurvey: any) {
    // Update SFE data display
    this._workbenchService.cazOneFilteredData.SfeDatas?.forEach(survey => {
      if (survey && survey.depth === correctedSurvey.depth && survey.dateTime === correctedSurvey.dateTime) {
        survey.msaState = event;
      }
    });
    
    // Find matching Input survey by depth/dateTime and persist (matching WPF WorkbanchResult_PropertyChanged)
    const inputSurvey = this._workbenchService.cazOneFilteredData.InputSurveys?.find(s => 
      s.depth === correctedSurvey.depth && s.dateTime === correctedSurvey.dateTime
    );
    if (inputSurvey) {
      inputSurvey.msaState = event;
      this._workbenchService.storeMsaStateChange('Caz1', inputSurvey.depth, inputSurvey.dateTime, event);
    }
  }

  onoSSMSAChange(event: number, correctedSurvey: any) {
    // Update DIY data display
    this._workbenchService.cazOneFilteredData.DiyDatas?.forEach(survey => {
      if (survey && survey.depth === correctedSurvey.depth && survey.dateTime === correctedSurvey.dateTime) {
        survey.msaState = event;
      }
    });
    
    // Find matching Input survey by depth/dateTime and persist (matching WPF WorkbanchResult_PropertyChanged)
    const inputSurvey = this._workbenchService.cazOneFilteredData.InputSurveys?.find(s => 
      s.depth === correctedSurvey.depth && s.dateTime === correctedSurvey.dateTime
    );
    if (inputSurvey) {
      inputSurvey.msaState = event;
      this._workbenchService.storeMsaStateChange('Caz1', inputSurvey.depth, inputSurvey.dateTime, event);
    }
  }

  private setPumpStatus(currTab: string, variable: string, event: number) {
    let selectSurvey = this._internalUserCommonService.selectedSurveys

    let filteredPupStatusSurvey = selectSurvey.filter(x => x.PumpStatus == event)

    this._workbenchService.selectedSurveys
    const data = { ...this._workbenchService[currTab] }
    if (data[variable]) {
      if (this._internalUserCommonService.workbenchPumpStatus) {
        data[variable].forEach((item) => {
          if (this._internalUserCommonService.workbenchPumpStatus[item.depth]) {
            item.pumpStatus =
              this._internalUserCommonService.workbenchPumpStatus[item.depth];
          }
        });
        let filterPump = 0;
        const filtered = data[variable].filter(
          (item) => {
            if (event === 1) {
              filterPump = 2;
            }
            if (event === 2) {
              filterPump = 1;
            }
            return item.pumpStatus !== filterPump;
          }
        );
        this._workbenchService.icarusFilteredData[variable] = filtered;
      }
    }
  }

  public setColorCode(data: any, header: any) {
    if (header.ColorVariable == "dByAccStatus" || header.ColorVariable == "dBxAccStatus" || header.ColorVariable == "dBxStatus" || header.ColorVariable == "dByStatus" ||
        header.ColorVariable == "sxStatus" || header.ColorVariable == "syStatus" || header.ColorVariable == "sxAccStatus" || header.ColorVariable == "syAccStatus") {
      const colorEnums: number[] = [0, 1, 2, 3];
      if (!header?.ColorVariable || !header?.ColorCodes) {
        return null;
      }
      const colorVariableValue = data?.[header.ColorVariable];
      const colorVariablePresent = colorEnums.includes(colorVariableValue);
      
      if (colorVariablePresent) {
        if (colorVariableValue === 2 && data?.[header.Variable] !== null && data?.[header.Variable] !== undefined) {
          return 'bg-yellow';
        }
      }
      return null;
    }
    if (header.ColorVariable) {
      if (header.ColorCodes.length === 1) {
        return header.ColorCodes[0]
      }
      else {
        const index = data[header.ColorVariable]
        return header.ColorCodes[index]
      }
    }
    return null
  }

  private refreshVirtualScrollViewport(): void {
    if (this.nzTableComponent?.cdkVirtualScrollViewport) {
      const viewport = this.nzTableComponent.cdkVirtualScrollViewport;
      // Just force viewport to recalculate size without scrolling
      viewport.checkViewportSize();
    }
  }

  ngAfterViewChecked(): void {
    if (this.tabSwitchStartTime > 0 && !this.isCheckingView) {
      this.isCheckingView = true;
      setTimeout(() => {
        const viewCheckTime = performance.now() - this.tabSwitchStartTime;
        this.isCheckingView = false;
      }, 0);
    }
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

  trackByIndex(index: number, item: any): number {
    return index;
  }

  onRightClick(event: MouseEvent,) {
    event.preventDefault();
    this.showMenu = true;
    this.showMsaMenu = false;
    this.menuPosition = { x: event.clientX, y: event.clientY };
  }

  onMsaRightClick(event: MouseEvent, rowData: any, tabKey: string) {
    event.preventDefault();
    event.stopPropagation();
    this.showMsaMenu = true;
    this.showMenu = false;
    this.currentTab = tabKey;
    this.menuPosition = { x: event.clientX, y: event.clientY };
  }
  @HostListener('document:click')
  hideMenu() {
    this.showMenu = false;
    this.showMsaMenu = false;
  }

  @HostListener('document:click', ['$event'])
  handleClick(event: MouseEvent) {
    const clickedInsideMenu = (event.target as HTMLElement).closest('.context-menu, .msa-context-menu');
    if (!clickedInsideMenu) {
      this.showMenu = false;
      this.showMsaMenu = false;
    }

    // Clear selection only when clicking on background/empty areas
    const clickedElement = event.target as HTMLElement;
    const tagName = clickedElement.tagName.toLowerCase();
    
    // Only clear if clicked on body or main container backgrounds (not on any interactive elements)
    if (tagName === 'body' || clickedElement.classList.contains('caz-one-container')) {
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
    if (this.activeSidebar !== 'Caz1') {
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
      if (this.isonColumnOptionVissible) {
        return; // Let the modal handle the event
      }

      event.preventDefault();
      this.selectAllRows();
      this.cdr.detectChanges();
    }

    // Handle Ctrl+C (Copy)
    if (event.ctrlKey && (event.key === 'c' || event.key === 'C')) {
      // Check if any modal is open
      if (this.isonColumnOptionVissible) {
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
      input: this._workbenchService.cazOneFilteredData?.InputSurveys || [],
      raw: this._workbenchService.cazOneFilteredData?.RawDatas || [],
      TFC: this._workbenchService.cazOneFilteredData?.TfcDatas || [],
      TransXY: this._workbenchService.cazOneFilteredData?.TxyDatas || [],
      SFE: this._workbenchService.cazOneFilteredData?.SfeDatas || [],
      OSS: this._workbenchService.cazOneFilteredData?.DiyDatas || []
    };

    const selectionKey = this.selectionKeyMap[this.currHeader];
    this.selectedData[selectionKey] = [...dataMap[this.currHeader]];
    this.cdr.detectChanges();
  }

  copySurveys(withPrecision: boolean, meanAllOnly: boolean = false): void {
    const selectionKey = this.selectionKeyMap[this.currHeader];

    const currentHeaders = this.headers.get(this.currHeader) || [];
    const visibleHeaders = currentHeaders.filter(header => header.Visible);
    
    if (visibleHeaders.length === 0 || this.selectedData[selectionKey].length === 0) {
      return;
    }

    const shouldFilterSDColumns = meanAllOnly || this.selectedData[selectionKey].every(row => row.msaStaticState === 'Mean All');
    const headersToInclude = shouldFilterSDColumns
      ? visibleHeaders.filter(header => {
        if (header.Variable === 'MsaState' || header.Variable === 'msaState' || header.FriendlyName === 'MSA State') {
          return true;
        }
        const isSdColumn = (header.FriendlyName && header.FriendlyName.includes('SD')) ||
          (header.Variable && header.Variable.includes('SD')) ||
          (header.Variable && header.Variable.toLowerCase().includes('sd'));
        return !isSdColumn;
      })
      : visibleHeaders;

    // Build header row
    const headerRow = headersToInclude
      .map(header => {
        const unitLabel = this.getUnitLabel(header);
        const nameWithUnit = unitLabel && unitLabel !== ''
          ? `${header.FriendlyName} (${unitLabel})`
          : header.FriendlyName;
        return nameWithUnit;
      })
      .join('\t');

    // Get unit system
    const unitSystem = this._workbenchService.selectedWellData.UnitSystem || 0;
    const isMetric = unitSystem === 1;

    // Process each row and collect observables for unit conversions
    const rowObservables = this.selectedData[selectionKey].map(rowData => {
      const cellObservables = headersToInclude.map(header => {
        const variable = header.Variable;
        
        // Handle MSA State column specially
        if (variable === 'MsaState' || variable === 'msaState' || header.FriendlyName === 'MSA State') {
          // Handle static state rows first
          if (rowData.msaStaticState) {
            return of(rowData.msaStaticState);
          }
          
          const msaState = rowData.MsaState ?? rowData.msaState;
          if (msaState !== null && msaState !== undefined) {
            // Convert enum value to label
            const enumKeys = Object.keys(this.MsaState).filter(key => !isNaN(Number(this.MsaState[key])));
            const enumKey = enumKeys.find(key => this.MsaState[key] === msaState);
            return of(enumKey || msaState.toString());
          }
          return of('');
        }
        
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
            const message = meanAllOnly ? 'Copied mean value' : 'Data copied to clipboard';
            this._notification.success('', message, {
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

  clearSelection(key: string): void {
    this.selectedData[key] = [];
    this.lastSelectedRow[key] = null;
  }

  isSelected(rowData: any, key: string): boolean {
    return this.selectedData[key].includes(rowData);
  }

  onSelectRow(event: MouseEvent, rowData: any, rowIndex: number, key: string, dataList: any[]): void {
    if (!(event.ctrlKey || event.shiftKey)) {
      // Normal click — skip if drag just occurred (drag already set selection)
      if (this.wasDragging) {
        this.wasDragging = false;
        return;
      }
      this.clearSelection(key);
      this.selectedData[key] = [rowData];
      this.lastSelectedRow[key] = rowIndex;
    } else if (event.ctrlKey) {
      // If a Ctrl+Drag just occurred, skip toggle — drag already handled selection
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

  // Column Options Methods
  onSettingsColumns() {
    this.isonColumnOptionVissible = true;
    const currentHeaders = this.headers.get(this.currHeader) || [];
    this.usersList = currentHeaders.map(header => ({
      key: header.FriendlyName,
      title: this.getColumnHeader(header),
      direction: header.Visible ? 'right' : 'left',
      disabled: header.IsDisabledInColumnOptions || false,
    }));
    this.usersList.sort((a, b) => a.title.localeCompare(b.title));
  }

  change(transferredList: TransferChange): void {
    this.isTransferChanged = transferredList.to.length > 0 || transferredList.from.length > 0;
    const currentTempHeaders = this.headersTempArr.get(this.currHeader) || _.cloneDeep(this.headers.get(this.currHeader));
    
    transferredList.list.map((item: TransferItem) => {
      const index: number = currentTempHeaders.findIndex(
        x => x.FriendlyName === item['key']
      );
      if (index > -1) {
        if (currentTempHeaders[index].IsDisabledInColumnOptions) {
          currentTempHeaders[index].Visible = true;
        } else {
          currentTempHeaders[index].Visible = transferredList.to === 'right';
        }
      }
    });

    this.headersTempArr.set(this.currHeader, currentTempHeaders);
    this.checkMainTransferListModified();
  }

  checkMainTransferListModified(): void {
    const defaultHeaders = this.headersDefault.get(this.currHeader) || [];
    const tempHeaders = this.headersTempArr.get(this.currHeader) || this.headers.get(this.currHeader) || [];
    
    const isModified = defaultHeaders.some((original, index) => {
      const temp = tempHeaders[index];
      return temp && original.Visible !== temp.Visible;
    });
    this.isMainTransferListModified.set(isModified);
  }

  defaultColumnOptions() {
    const defaultHeaders = _.cloneDeep(this.headersDefault.get(this.currHeader));
    this.headersTempArr.set(this.currHeader, defaultHeaders);
    this.usersList = defaultHeaders.map(header => ({
      key: header.FriendlyName,
      title: this.getColumnHeader(header),
      direction: header.Visible ? 'right' : 'left',
      disabled: header.IsDisabledInColumnOptions || false,
    }));
    this.usersList.sort((a, b) => a.title.localeCompare(b.title));
    this.checkMainTransferListModified();
    this.cdr.detectChanges();
  }

  onSubmitColumOptions() {
    const storageKey = `cazOneHeadersArray_${this.currHeader}`;
    const tempHeaders = this.headersTempArr.get(this.currHeader) || this.headers.get(this.currHeader);
    
    // Update main array using Map-based approach
    const headerMap = new Map(tempHeaders.map(header => [header.FriendlyName, header.Visible]));
    const currentHeaders = this.headers.get(this.currHeader);
    currentHeaders.forEach(header => {
      const newVisibility = headerMap.get(header.FriendlyName);
      if (newVisibility !== undefined && header.Visible !== newVisibility) {
        header.Visible = newVisibility;
      }
    });

    // Update localStorage
    localStorage.setItem(storageKey, JSON.stringify(currentHeaders));
    
    this.isonColumnOptionVissible = false;
    this.cdr.detectChanges();
  }

  onColumnOptionCancel() {
    this.isonColumnOptionVissible = false;
    this.headersTempArr.set(this.currHeader, _.cloneDeep(this.headers.get(this.currHeader)));
    this.checkMainTransferListModified();
  }

  onSearchToggleChange(event: boolean) {
    this.showSearch = event;
  }

  // Table resize handlers for all tabs
  onTableResize({ height }: any): void {
    this.tableHeight = height;
  }

  onRawDataTableResize({ height }: any): void {
    this.rawDataTableHeight = height;
  }

  onTfcTableResize({ height }: any): void {
    this.tfcTableHeight = height;
  }

  onTransXYTableResize({ height }: any): void {
    this.transXYTableHeight = height;
  }

  onSfeTableResize({ height }: any): void {
    this.sfeTableHeight = height;
  }

  onOssTableResize({ height }: any): void {
    this.ossTableHeight = height;
  }

  // Column resize handlers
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
    }
  }

  // Fullscreen toggle method
  toggleFullscreen(): void {
    this.isFullscreen = !this.isFullscreen;
    this._commonService.setFullscreen(this.isFullscreen);
    
    // Update table heights for fullscreen mode
    if (this.isFullscreen) {
      const fullscreenHeight = window.innerHeight - 120; // Account for header and padding
      this.tableHeight = fullscreenHeight;
      this.rawDataTableHeight = fullscreenHeight;
      this.tfcTableHeight = fullscreenHeight;
      this.transXYTableHeight = fullscreenHeight;
      this.sfeTableHeight = fullscreenHeight;
      this.ossTableHeight = fullscreenHeight;
      this.maxTableHeight = fullscreenHeight;
    } else {
      // Reset to default heights
      this.tableHeight = 300;
      this.rawDataTableHeight = 300;
      this.tfcTableHeight = 300;
      this.transXYTableHeight = 300;
      this.sfeTableHeight = 300;
      this.ossTableHeight = 300;
      this.maxTableHeight = window.innerHeight * 0.7;
    }
    
    this.cdr.detectChanges();
    
    // Force table refresh after a short delay
    setTimeout(() => {
      this.refreshVirtualScrollViewport();
    }, 100);
  }

  // Generic column reordering handler for all tables
  dropColumn(headerKey: string, event: CdkDragDrop<string[]>, skipFirstColumn: boolean = true): void {
    const headers = this.headers.get(headerKey);
    if (headers) {
      // Adjust indices to skip MSA State (index 0) for tables that have it in the headers array
      const adjustedPrevIndex = skipFirstColumn ? event.previousIndex + 1 : event.previousIndex;
      const adjustedCurrentIndex = skipFirstColumn ? event.currentIndex + 1 : event.currentIndex;
      moveItemInArray(headers, adjustedPrevIndex, adjustedCurrentIndex);
      localStorage.setItem(`cazOneHeadersArray_${headerKey}`, JSON.stringify(headers));
      this.headersTempArr.set(headerKey, _.cloneDeep(headers));
      this.cdr.detectChanges();
    }
  }

  // Wrapper methods for column reordering in each table
  dropInputColumn(event: CdkDragDrop<string[]>): void {
    // Input table has MSA State at index 0, so skip it
    this.dropColumn('input', event, true);
  }

  dropRawDataColumn(event: CdkDragDrop<string[]>): void {
    this.dropColumn('raw', event);
  }

  dropTFCColumn(event: CdkDragDrop<string[]>): void {
    this.dropColumn('TFC', event);
  }

  dropTransXYColumn(event: CdkDragDrop<string[]>): void {
    this.dropColumn('TransXY', event);
  }

  dropSFEColumn(event: CdkDragDrop<string[]>): void {
    this.dropColumn('SFE', event);
  }

  dropOSSColumn(event: CdkDragDrop<string[]>): void {
    this.dropColumn('OSS', event);
  }

}
