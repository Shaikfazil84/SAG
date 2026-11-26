import { Component, EventEmitter, Input, Output, ChangeDetectionStrategy, ChangeDetectorRef, OnInit, OnChanges, SimpleChanges, HostListener } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzTableModule, NzTableQueryParams } from 'ng-zorro-antd/table';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzMenuModule } from 'ng-zorro-antd/menu';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { QueryInsiteConfigComponent } from '../../../../../components/query-insite-config/query-insite-config.component';
import { CommunicationService } from '../../../../../services/communication.service';
import { MxSSurveyPumpStatus } from '../../../../../enums/MxSSurveyPumpStatus';
import { MxSAzimuthTypeEnum } from '../../../../../enums/MxSAzimuthTypeEnum';
import { MxSToolTypeOptions } from '../../../../../enums/MxSToolTypeOptions';
import { UnitFromatPipe } from '../../../../../pipes/unit-fromat.pipe';
import { InternalUserCommonService } from '../../../../../services/internal-user-common.service';
import { UnitsHandlingService } from '../../../../../services/units-handling.service';
import { DraggableModalDirective } from '../../../../../directives/draggable-modal.directive';

@Component({
  selector: 'app-original-insite-query',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    FormsModule,
    NzModalModule,
    NzSelectModule,
    NzButtonModule,
    NzTableModule,
    NzCheckboxModule,
    NzInputModule,
    NzMenuModule,
    QueryInsiteConfigComponent,
    UnitFromatPipe,
    DraggableModalDirective
  ],
  templateUrl: './original-insite-query.component.html',
  styleUrl: './original-insite-query.component.less'
})
export class OriginalInsiteQueryComponent implements OnInit, OnChanges {
  @Input() visible: boolean = false;
  @Input() existingSurveys: Array<any> = []; // Existing originals surveys to check against
  @Output() visibleChange = new EventEmitter<boolean>();
  @Output() importComplete = new EventEmitter<any>();

  public isFullscreen: boolean = false;

  public insiteServerList: Array<{ ipAddress: string }> = [];
  public selectedInsiteServer: string = '';
  public showNewOnly: boolean = false;
  public insiteWellList: Array<any> = [];
  public insiteSelectedWell: any = null;
  public insiteRunList: Array<any> = [];
  public insiteDirectionalToolInfo: any = null;
  public insiteSurveyValues: Array<any> = [];
  public insiteLogs: string = '';
  public isBrowseConfigVisible: boolean = false;
  public isServerListLoaded: boolean = false;
  get filteredInsiteSurveyValues(): Array<any> {
    if (!this.showNewOnly) {
      return this.insiteSurveyValues;
    }
    // Filter to show only new surveys (IsNew === true)
    return this.insiteSurveyValues.filter(survey => survey.IsNew === true);
  }

  /**
   * Cross-check InSite surveys against existing originals and update IsNew property
   */
  private updateSurveyNewStatus(): void {
    if (!this.existingSurveys || this.existingSurveys.length === 0) {
      return;
    }

    // Create a Set of existing survey depths for fast lookup
    const existingDepths = new Set(
      this.existingSurveys.map(survey => survey.Depth)
    );

    // Update IsNew property for each InSite survey
    this.insiteSurveyValues.forEach(survey => {
      // If a survey with this depth exists, mark as not new
      if (existingDepths.has(survey.Depth)) {
        survey.IsNew = false;
      }
    });
  }

  // Selection tracking
  public selectedRunListItems: Array<any> = [];
  public selectedValuesItems: Array<any> = [];
  private lastSelectedRunIndex = -1;
  private lastSelectedValueIndex = -1;
  private dragStartIdx: number = -1; // Track drag selection start index for values table
  public insiteValuesHeaders: Array<any> = [];
  private isBrowsing: boolean = false; // Track browse operation in progress

  // Sorting properties
  public sortName: string | null = null;
  public sortValue: string | null = null;

  // Right-click context menu
  public showContextMenu: boolean = false;
  public menuPosition = { x: 0, y: 0 };

  constructor(
    private _notification: NzNotificationService,
    private cdr: ChangeDetectorRef,
    private http: HttpClient,
    private _communicationService: CommunicationService,
    public _internalUserCommonService: InternalUserCommonService,
    private _unitsHandlingService: UnitsHandlingService
  ) {}

  ngOnInit(): void {
    this.loadInsiteHeaders();
  }

  ngOnChanges(changes: SimpleChanges): void {
    // Load server list when modal becomes visible
    if (changes['visible'] && changes['visible'].currentValue === true) {
      this.loadServerList();
      // Also load wells for the currently selected server
      if (this.selectedInsiteServer) {
        this.loadInsiteWellList(this.selectedInsiteServer);
      }
    }
  }

  private loadServerList(): void {
    if (this.isServerListLoaded) {
      return;
    }

    this._communicationService.getInsiteServerList()
      .subscribe({
        next: (response) => {
          // Handle both uppercase and lowercase response properties
          if ((response.Success || response.success) && (response.Data || response.data)) {
            this.insiteServerList = response.Data || response.data;
            this.isServerListLoaded = true;
            if (this.insiteServerList.length > 0) {
              this.selectedInsiteServer = this.insiteServerList[0].ipAddress;
              // Load wells for the first server
              this.loadInsiteWellList(this.selectedInsiteServer);
            }
          } else {
            this.insiteServerList = [];
          }
          this.cdr.markForCheck();
        },
        error: (error) => {
          this.insiteServerList = [];
          this.cdr.markForCheck();
        }
      });
  }

  private loadInsiteHeaders(): void {
    this.http.get<any[]>('json/InsiteValuesHeaders.json').subscribe({
      next: (headers) => {
        this.insiteValuesHeaders = headers.filter(h => h.Visible);
        this.cdr.markForCheck();
      },
      error: (err) => {
        this._notification.error('Error', 'Failed to load table headers');
      }
    });
  }

  private loadInsiteWellList(serverIP: string): void {
    const currentWellName = this._internalUserCommonService.selectedWellDataForInternalUser?.Name;
    this._communicationService.queryInsiteWellList(serverIP).subscribe({
      next: (response) => {
        if ((response.Success || response.success) && (response.Data || response.data)) {
          const wellData = response.Data || response.data;
          this.insiteWellList = wellData
            .map((wellName: string) => ({ name: wellName }))
            .sort((a, b) => a.name.localeCompare(b.name, undefined, { sensitivity: 'base' }));
          const matchingWell = currentWellName ? this.insiteWellList.find(w => w.name === currentWellName) : null;
          this.insiteSelectedWell = matchingWell || this.insiteWellList[0] || null;
          if (this.insiteSelectedWell) {
            this.loadInsiteRunList(this.insiteSelectedWell);
          }
        } else {
          this.insiteWellList = [];
        }
        this.cdr.markForCheck();
      },
      error: (error) => {
        this._notification.error('Error', 'Failed to load InSite well list');
        this.insiteWellList = [];
        this.cdr.markForCheck();
      }
    });
  }

  onInsiteServerChange(serverIP: string): void {
    this.selectedInsiteServer = serverIP;
    if (serverIP) {
      this.loadInsiteWellList(serverIP);
    }
  }

  onShowNewOnlyChange(): void {
    // When checkbox changes, update selected items to only include visible items
    if (this.showNewOnly) {
      // Filter selected items to only include new surveys
      this.selectedValuesItems = this.selectedValuesItems.filter(item => item.IsNew === true);
    }
    // Force change detection to update the table
    this.cdr.detectChanges();
  }

  onBrowseInsite(): void {
    // Prevent duplicate browse operation if already in progress
    if (this.isBrowsing) {
      return;
    }

    this.isBrowsing = true;
    this._communicationService.browseInsiteServersWithDomain()
      .subscribe({
        next: (response) => {
          this.isBrowsing = false;
          if ((response.Success || response.success) && (response.Data || response.data)) {
            const data = response.Data || response.data;
            // Reset flag to force reload of server list
            this.isServerListLoaded = false;
            this.loadServerList();
            const serverAddress = data.serverAddress;

            if (serverAddress) {
              const exists = this.insiteServerList.some(s => s.ipAddress === serverAddress);
              if (!exists) {
                this.insiteServerList.push({ ipAddress: serverAddress });
              }
              this.selectedInsiteServer = serverAddress;
              this.cdr.detectChanges();
              this.loadInsiteWellList(this.selectedInsiteServer);
            }
          }
        },
        error: (error) => {
          this.isBrowsing = false;
          this._notification.error('Error', 'Failed to browse servers');
        }
      });
  }

  onInsiteWellSelect(well: any): void {
    this.insiteSelectedWell = well;
    this.loadInsiteRunList(well);
    this.cdr.markForCheck();
  }

  private loadInsiteRunList(well: any): void {
    if (!well || !well.name) {
      this.insiteRunList = [];
      this.insiteDirectionalToolInfo = null;
      this.insiteSurveyValues = [];
      this.cdr.markForCheck();
      return;
    }

    // Call API to get survey hierarchy (run list) for the selected well
    this._communicationService.getSurveyHierarchy(well.name).subscribe({
      next: (response) => {
        let runData: any[] = [];

        // Handle different response structures
        if (response && response.Success === true && Array.isArray(response.Data)) {
          runData = response.Data;
        } else if (Array.isArray(response)) {
          runData = response;
        } else if (response && Array.isArray(response.data)) {
          runData = response.data;
        } else if (response && typeof response === 'object') {
          runData = [response];
        }

        // Transform data to match template expectations
        this.insiteRunList = runData.map((item: any) => ({
          RunNumber: item.Run || item.RunNumber || item.run || item.runNumber || '',
          Record: item.Record || item.record || '',
          Description: item.Description || item.description || item.desc || '',
          Well: item.Well || item.well || ''
        }));

        // Clear survey data - user must select a run to load surveys
        this.insiteDirectionalToolInfo = null;
        this.insiteSurveyValues = [];
        this.selectedValuesItems = [];

        this.cdr.markForCheck();
      },
      error: (error) => {
        this._notification.error('Error', 'Failed to load InSite run list');
        this.insiteRunList = [];
        this.insiteDirectionalToolInfo = null;
        this.insiteSurveyValues = [];
        this.selectedValuesItems = [];
        this.cdr.markForCheck();
      }
    });
  }

  private loadInsiteSurveyData(run: any, well?: any): void {
    const wellName = well?.name || this.insiteSelectedWell?.name || '';
    if (!wellName || !run) {
      this.insiteSurveyValues = [];
      this.selectedValuesItems = [];
      this.insiteDirectionalToolInfo = null;
      this.cdr.markForCheck();
      return;
    }

    const runNumber = run.RunNumber || run.Run || '';
    const record = run.Record || '';
    const description = run.Description || '';

    // Call API to get survey data (returns decompressed PotentialSurvey[])
    this._communicationService.getSurveys(wellName, runNumber, record, description).subscribe({
      next: (potentialSurveys) => {
        if (Array.isArray(potentialSurveys)) {
          // customDeserialize already resolved $ref, so no need to filter it
          const filtered = potentialSurveys.filter((item: any) => item.RawSurvey);

          // Create new array with mapped data
          const mappedData = filtered.map((item: any) => ({
            ...item.RawSurvey,
            IsNew: item.IsNew  // Add IsNew from PotentialSurvey
          }));

          // Set the data array - virtual scroll will handle rendering
          this.insiteSurveyValues = [...mappedData];

          // Cross-check with existing originals and update IsNew status
          this.updateSurveyNewStatus();

          // Auto-select only new surveys if showNewOnly is enabled, otherwise all
          if (this.showNewOnly) {
            this.selectedValuesItems = mappedData.filter(s => s.IsNew === true);
          } else {
            this.selectedValuesItems = [...mappedData];
          }
          this.lastSelectedValueIndex = mappedData.length > 0 ? mappedData.length - 1 : -1;

          // Force table to recalculate virtual scroll after a tick
          setTimeout(() => {
            this.cdr.detectChanges();
          }, 0);

          // Extract directional tool info from first survey's Run data
          const firstSurvey = mappedData.length > 0 ? mappedData[0] : null;
          const runData = firstSurvey?.Run;

          this.insiteDirectionalToolInfo = {
            run: runNumber,
            type: runData?.ToolType != null ? this.getToolTypeString(runData.ToolType) : '',
            serial: runData?.SerialNumber || '',
            toBit: runData?.DistanceToBit ?? null
          };
        } else {
          this.insiteSurveyValues = [];
          this.selectedValuesItems = [];
          this.insiteDirectionalToolInfo = {
            run: runNumber,
            type: '',
            serial: '',
            toBit: null
          };
        }

        this.cdr.detectChanges();
      },
      error: (error) => {
        this._notification.error('Error', 'Failed to load survey data');
        this.insiteSurveyValues = [];
        this.selectedValuesItems = [];
        this.insiteDirectionalToolInfo = null;
        this.cdr.markForCheck();
      }
    });
  }

  onImportFromInsite(): void {
    // Validation checks
    if (!this.insiteSelectedWell) {
      this._notification.warning('Warning', 'Please select a well');
      return;
    }

    if (this.selectedValuesItems.length === 0) {
      this._notification.warning('Warning', 'Please select at least one survey to import');
      return;
    }

    if (this.selectedRunListItems.length === 0) {
      this._notification.warning('Warning', 'Please select a run to import into');
      return;
    }

    let invalidDepthCount = 0;
    let shortCollarCount = 0;
    let alreadyImportedCount = 0;
    const totalSelected = this.selectedValuesItems.length;

    // Determine Enabled state based on Record field (same logic as WPF)
    // If Record contains "Disabled", set Enabled = false, otherwise true
    const selectedRecord = this.selectedRunListItems[0].Record || '';
    const isRecordDisabled = selectedRecord.includes('Disabled');

    const convertedSurveys = this.selectedValuesItems
      .filter(survey => {
        // Skip surveys that are already imported
        if (survey.IsNew === false) {
          alreadyImportedCount++;
          return false;
        }
        // Skip surveys with invalid depth
        if (!survey.Depth || survey.Depth <= 0) {
          invalidDepthCount++;
          return false;
        }
        return true;
      })
      .map(survey => {
        // Parse serial number: convert to int if it's a valid number, otherwise null
        let serialNumber = null;
        const serialStr = this.insiteDirectionalToolInfo?.serial;
        if (serialStr && serialStr.trim() !== '') {
          const parsed = parseInt(serialStr, 10);
          serialNumber = !isNaN(parsed) ? parsed : null;
        }

        return {
          AzimuthType: survey.AzimuthType ?? 0,
          Bx: survey.Bx ?? null,
          By: survey.By ?? null,
          Bz: survey.Bz ?? null,
          DateTime: survey.DateTime || '01-Jan-70 00:00:00',
          Depth: survey.Depth || 0,
          Gx: survey.Gx ?? null,
          Gy: survey.Gy ?? null,
          Gz: survey.Gz ?? null,
          MWDInclination: survey.MWDInclination ?? null,
          MWDShortCollar: survey.MWDShortCollar ?? null,
          MWDLongCollar: survey.MWDLongCollar ?? null,
          MWDToolface: survey.MWDToolface ?? null,
          sagInclination: survey.SagInclination ?? null,
          BvMeasured: survey.BvMeasured ?? null,
          BhMeasured: survey.BhMeasured ?? null,
          SurveyStatus: survey.IsNew ? 'Yes' : 'No',
          PumpStatus: survey.PumpStatus ?? 0,
          Temperature: survey.Temperature ?? null,
          ImportSource: survey.ImportSource ?? 0  ,
          isSurveyinsite: true,
          Serialnumber: serialNumber,
          Enabled: !isRecordDisabled,
          Azimuth: survey.Azimuth ?? null,
          Inclination: survey.Inclination ?? null,
          GTotal: survey.GTotal ?? null,
          BTotal: survey.BTotal ?? null,
          ToolfaceOffset: survey.Run?.ToolfaceOffset ?? null,
          StartTime: survey.Run?.StartTime,
          EndTime: survey.Run?.EndTime,
          Type: survey.Run?.ToolType ,
          DistanceToBit: survey.Run?.DistanceToBit
          
        };
      });
     
    // Build skip details message dynamically (only show non-zero counts)
    const skipDetails: string[] = [];
    if (invalidDepthCount > 0) skipDetails.push(`invalid depth ${invalidDepthCount}`);
    if (shortCollarCount > 0) skipDetails.push(`short survey${shortCollarCount > 1 ? 's' : ''} ${shortCollarCount}`);
    
    const totalSkipped = alreadyImportedCount + invalidDepthCount + shortCollarCount;
    
    if (convertedSurveys.length === 0) {
      const skipMessage = skipDetails.length > 0 ? `, ${skipDetails.join(', ')}` : '';
      this.insiteLogs = `Selected ${totalSelected} Surveys${totalSelected > 1 ? 's' : ''}, skipping ${totalSkipped} Surveys${totalSkipped > 1 ? 's' : ''}${skipMessage}`;
      this.cdr.detectChanges();
      this._notification.warning('Warning', 'No new surveys to import. All selected surveys were either already imported or have invalid data.');
      return;
    }
    const hasExistingSurveys = this.selectedValuesItems.some(s => s.IsNew === false);
    const skipMessage = totalSkipped > 0 && skipDetails.length > 0 ? `, skipping ${totalSkipped} survey${totalSkipped > 1 ? 's' : ''}, ${skipDetails.join(', ')}` : '';
    this.insiteLogs = `Selected ${totalSelected} survey${totalSelected > 1 ? 's' : ''}${skipMessage}.\nFinished insert surveys ${convertedSurveys.length} row${convertedSurveys.length > 1 ? 's' : ''}.`;
    this.cdr.detectChanges();

    const importData = {
      action: 'import',
      selectedRawSurveys: convertedSurveys,
      selectedRun: this.selectedRunListItems[0].RunNumber,
      IsAutoProcessed: false,
      surveyCount: convertedSurveys.length,
      runNumber: this.selectedRunListItems[0].RunNumber
    };
    
    this.importComplete.emit(importData);

    if (alreadyImportedCount === 0 && invalidDepthCount === 0 ) {
      this.closeModal();
    }
  }

  closeModal(): void {
    this.isFullscreen = false;
    this.closeContextMenu();
    this.resetData();
    this.visible = false;
    this.visibleChange.emit(false);
  }

  toggleFullscreen(): void {
    this.isFullscreen = !this.isFullscreen;
    this.cdr.markForCheck();
  }

  private resetData(): void {
    this.insiteSelectedWell = null;
    this.insiteRunList = [];
    this.insiteDirectionalToolInfo = null;
    this.insiteSurveyValues = [];
    this.insiteLogs = '';
    this.selectedRunListItems = [];
    this.selectedValuesItems = [];
    this.lastSelectedRunIndex = -1;
    this.lastSelectedValueIndex = -1;
    this.showContextMenu = false;
    this.cdr.markForCheck();
  }

  // Browse config modal event handlers
  onBrowseConfigOk(config: any): void {
    if (config.manualServerMode) {
      const serverName = config.manualInput;
      if (serverName && !this.insiteServerList.find(s => s.ipAddress === serverName)) {
        this.insiteServerList.push({ ipAddress: serverName });
        this.selectedInsiteServer = serverName;
      }
    } else if (config.recentAccessServerMode) {
      const serverName = config.server;
      if (serverName && !this.insiteServerList.find(s => s.ipAddress === serverName)) {
        this.insiteServerList.push({ ipAddress: serverName });
        this.selectedInsiteServer = serverName;
      }
    }
    if (this.selectedInsiteServer) {
      this.loadInsiteWellList(this.selectedInsiteServer);
    }
    this.cdr.markForCheck();
  }

  onBrowseConfigConnect(): void {
    this._notification.info('Info', 'Connect functionality to be implemented');
  }

  onBrowseConfigLogout(): void {
    this._notification.info('Info', 'Logout functionality to be implemented');
  }

  onBrowseConfigAbout(): void {
    this._notification.info('Info', 'About InSite ADI Server');
  }

  onBrowseConfigHelp(): void {
    this._notification.info('Info', 'Help documentation to be implemented');
  }

  // Format DateTime to match WPF format: DD-MMM-YY HH.mm.ss (e.g., 27-Feb-11 12.18.24)
  private formatDateTime(dateValue: string): string {
    if (!dateValue) {
      return '';
    }

    try {
      const date = new Date(dateValue);
      if (isNaN(date.getTime())) {
        return dateValue; // Return original if invalid date
      }

      const day = String(date.getDate()).padStart(2, '0');
      const monthNames = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];
      const month = monthNames[date.getMonth()];
      const year = String(date.getFullYear()).slice(-2);
      const hours = String(date.getHours()).padStart(2, '0');
      const minutes = String(date.getMinutes()).padStart(2, '0');
      const seconds = String(date.getSeconds()).padStart(2, '0');

      return `${day}-${month}-${year} ${hours}:${minutes}:${seconds}`;
    } catch (error) {
      return dateValue; // Return original if error
    }
  }

  // Row selection methods
  isSelected(rowData: any, arrayName: 'selectedRunListItems' | 'selectedValuesItems'): boolean {
    return this[arrayName].includes(rowData);
  }

  // TrackBy function for virtual scroll performance
  trackByIndex(index: number): number {
    return index;
  }

  // Helper method to map InsiteValuesHeaders variable names to actual RawSurvey property names and apply formatting
  getSurveyValue(survey: any, header: any): any {
    const propertyMap: { [key: string]: string } = {
      'New': 'IsNew',
      'TimeDate': 'DateTime',
      'MwdInc': 'MWDInclination',
      'SagInc': 'SagInclination',
      'MwdSc': 'MWDShortCollar',
      'MwdLc': 'MWDLongCollar',
      'AziType': 'AzimuthType',
      'Pumps': 'PumpStatus'
    };

    const actualProperty = propertyMap[header.Variable] || header.Variable;
    const value = survey[actualProperty];

    // Handle enum values
    if (header.Variable === 'Pumps' && value !== null && value !== undefined) {
      // Convert PumpStatus enum to readable text
      switch (Number(value)) {
        case MxSSurveyPumpStatus.On: return 'On';
        case MxSSurveyPumpStatus.Off: return 'Off';
        case MxSSurveyPumpStatus.NA: return 'N/A';
        default: return value;
      }
    }

    if (header.Variable === 'AziType' && value !== null && value !== undefined) {
      // Convert AzimuthType enum to readable text
      switch (Number(value)) {
        case MxSAzimuthTypeEnum.ShortCollar: return 'Short Collar';
        case MxSAzimuthTypeEnum.LongCollar: return 'Long Collar';
        case MxSAzimuthTypeEnum.NA: return 'N/A';
        default: return value;
      }
    }

    if (header.Variable === 'New' && value !== null && value !== undefined) {
      // Display 'Yes' for new surveys, 'No' for already imported surveys
      return value === true || value === 'true' || value === 1 ? 'Yes' : 'No';
    }

    if (header.Variable === 'TimeDate' && value !== null && value !== undefined) {
      // Format date to match WPF format: DD-MMM-YY HH.mm.ss
      return this.formatDateTime(value);
    }

    // Skip formatting for fields that require unit conversion - they will be formatted after conversion
    if (header.RequiresUnitConversion) {
      return value;
    }

    // Apply numeric formatting based on FormatType
    if (value !== null && value !== undefined && !isNaN(value)) {
      if (header.FormatType !== null) {
        // Apply decimal formatting (e.g., 2 decimals for Depth, 5 for Gx/Gy/Gy)
        return Number(value).toFixed(header.FormatType);
      } else {
        // Round to nearest integer for fields like Bx, By, Bz (nT values)
        return Math.round(Number(value));
      }
    }

    return value;
  }

  onSelectRunRow(event: MouseEvent, run: any, index: number): void {
    if (event.ctrlKey) {
      // Ctrl+Click: Toggle selection
      const selectedIndex = this.selectedRunListItems.findIndex(item => item === run);
      if (selectedIndex > -1) {
        this.selectedRunListItems.splice(selectedIndex, 1);
      } else {
        this.selectedRunListItems.push(run);
      }
      this.lastSelectedRunIndex = index;
    } else if (event.shiftKey && this.lastSelectedRunIndex > -1) {
      // Shift+Click: Range selection
      const start = Math.min(this.lastSelectedRunIndex, index);
      const end = Math.max(this.lastSelectedRunIndex, index);
      this.selectedRunListItems = [];
      for (let i = start; i <= end; i++) {
        if (this.insiteRunList[i]) {
          this.selectedRunListItems.push(this.insiteRunList[i]);
        }
      }
    } else {
      // Normal click: Single selection
      this.selectedRunListItems = [run];
      this.lastSelectedRunIndex = index;
    }

    // Load survey data for the last selected run
    if (this.selectedRunListItems.length > 0) {
      this.loadInsiteSurveyData(this.selectedRunListItems[this.selectedRunListItems.length - 1]);
    }

    event.stopPropagation();
    this.cdr.markForCheck();
  }

  onSelectValueRow(event: MouseEvent, value: any, index: number): void {
    if (event.ctrlKey) {
      // Ctrl+Click: Toggle selection
      const selectedIndex = this.selectedValuesItems.findIndex(item => item === value);
      if (selectedIndex > -1) {
        this.selectedValuesItems.splice(selectedIndex, 1);
      } else {
        this.selectedValuesItems.push(value);
      }
      this.lastSelectedValueIndex = index;
    } else if (event.shiftKey && this.lastSelectedValueIndex > -1) {
      // Shift+Click: Range selection (use filtered list)
      const filteredList = this.filteredInsiteSurveyValues;
      const start = Math.min(this.lastSelectedValueIndex, index);
      const end = Math.max(this.lastSelectedValueIndex, index);
      this.selectedValuesItems = [];
      for (let i = start; i <= end; i++) {
        if (filteredList[i]) {
          this.selectedValuesItems.push(filteredList[i]);
        }
      }
    } else {
      // Normal click: Single selection
      this.selectedValuesItems = [value];
      this.lastSelectedValueIndex = index;
    }

    event.stopPropagation();
    this.cdr.markForCheck();
  }

  // Drag selection methods for values table only
  onRowMouseDown(e: MouseEvent, row: any, idx: number): void {
    // Ignore right-click (button 2) to allow context menu
    if (e.button === 2) return;
    
    // If Ctrl key is pressed, let onSelectValueRow handle the selection logic
    if (e.ctrlKey) return;
    
    const el = e.target as HTMLElement;
    if (['INPUT', 'SELECT', 'TEXTAREA', 'BUTTON', 'A'].includes(el.tagName) || 
        el.closest('.ant-select, .ant-input, .ant-btn, .custom-select, .underline, .editable-text')) return;
    e.preventDefault();
    this.dragStartIdx = idx;
    this.selectedValuesItems = [];
    if (!this.selectedValuesItems.includes(row)) this.selectedValuesItems.push(row);
    this.cdr.detectChanges();
  }

  onRowMouseEnter(e: MouseEvent, row: any, idx: number): void {
    // Don't process drag selection if Ctrl key is pressed
    if (e.ctrlKey) return;
    
    // Only perform drag selection if mouse button is still pressed (e.buttons & 1 means left button is down)
    if (this.dragStartIdx === -1 || !(e.buttons & 1) ||
        (e.target as HTMLElement).closest('.ant-select, .ant-input, .ant-btn, .custom-select, .underline, .editable-text')) return;
    
    const filteredList = this.filteredInsiteSurveyValues;
    this.selectedValuesItems = [];
    for (let i = Math.min(this.dragStartIdx, idx); i <= Math.max(this.dragStartIdx, idx); i++) {
      if (filteredList[i] && !this.selectedValuesItems.includes(filteredList[i])) {
        this.selectedValuesItems.push(filteredList[i]);
      }
    }
    this.cdr.detectChanges();
  }

  @HostListener('document:mouseup')
  onDocumentMouseUp(): void { 
    this.dragStartIdx = -1; 
  }

  private getToolTypeString(toolType: MxSToolTypeOptions): string {
    const toolTypes = ['DM', 'PCD', 'PCDC', 'PCD P4M', 'PM III', 'N/A', 'BaseStar', 'iCruise'];
    return toolTypes[toolType] || '';
  }

  // Select all rows in values table (toggle behavior)
  selectAllValueRows(): void {
    if (this.selectedValuesItems.length === this.filteredInsiteSurveyValues.length) {
      this.selectedValuesItems = [];
    } else {
      this.selectedValuesItems = [...this.filteredInsiteSurveyValues];
    }
    this.cdr.markForCheck();
  }

  // Returns the unit label for a header, similar to originals.component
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

  formatValueNoCommas(value: any, header: any): string {
    if (value == null || value == undefined) return '';
    const numericValue = parseFloat(value);
    if (isNaN(numericValue)) return value.toString();

    const currentWellUnitSystem = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem;
    return this._unitsHandlingService.formatNumberNoCommas(numericValue, currentWellUnitSystem, header.FormatType, header.FriendlyName);
  }

  // Right-click handler for values table
  onRightClick(event: MouseEvent, value?: any, index?: number): void {
    event.preventDefault();
    event.stopPropagation();

    // If right-clicking on a row, select it if not already selected
    if (value && index !== undefined && !this.isSelected(value, 'selectedValuesItems')) {
      this.selectedValuesItems = [value];
      this.lastSelectedValueIndex = index;
      this.cdr.markForCheck();
    }

    this.menuPosition = { x: event.clientX, y: event.clientY };
    this.showContextMenu = true;
    this.cdr.markForCheck();
  }

  // Close context menu
  closeContextMenu(): void {
    this.showContextMenu = false;
    this.cdr.markForCheck();
  }

  // Copy selected surveys to clipboard
  async copySurveys(): Promise<void> {
    if (this.selectedValuesItems.length === 0) {
      this._notification.warning('Warning', 'No surveys selected to copy');
      return;
    }

    const visibleHeaders = this.insiteValuesHeaders.filter(header => header.Visible && header.Variable !== 'SlNo');
    const currentUnitSystem = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem;
    const isMetric = currentUnitSystem === 1;

    // Build header row with units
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
    const clipboardDataPromises = this.selectedValuesItems.map(async (survey) => {
      const rowPromises = visibleHeaders.map(async (header) => {
        let value = this.getSurveyValue(survey, header);

        if (value === null || value === undefined) {
          return '';
        }

        // Apply unit conversion if required and value is numeric
        if (header.RequiresUnitConversion && typeof value === 'number' && isMetric) {
          try {
            const convertedValue = await this._unitsHandlingService
              .getVariableInfo(value, header.Variable, 'English', 'Metric')
              .toPromise();

            if (convertedValue !== null && convertedValue !== undefined) {
              value = convertedValue;
            }
          } catch (error) {
            console.error(`Error converting ${header.Variable}:`, error);
          }
        }

        // Apply precision formatting
        if (header.FormatType !== undefined && typeof value === 'number') {
          return this._unitsHandlingService.formatNumberNoCommas(
            value,
            currentUnitSystem,
            header.FormatType,
            header.FriendlyName
          );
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
        this._notification.success('', 'InSite surveys copied to clipboard', {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
        this.closeContextMenu();
      })
      .catch(err => {
        this._notification.error('', 'Failed to copy to clipboard', {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
      });
  }

  // Check if copy is disabled
  isCopyDisabled(): boolean {
    return this.selectedValuesItems.length === 0;
  }

  // Sorting method similar to surveys component
  sortTableData(params: NzTableQueryParams): void {
    const { sort } = params;
    const currentSort = sort.find(item => item.value !== null);
    this.sortName = (currentSort && currentSort.key) || null;
    this.sortValue = (currentSort && currentSort.value) || null;

    if (!this.sortName || !this.sortValue) {
      // No sorting - restore original order
      return;
    }

    // Find the header configuration
    const header = this.insiteValuesHeaders.find(h => h.columnKey === this.sortName);
    if (!header) {
      return;
    }

    // Property mapping (same as getSurveyValue)
    const propertyMap: { [key: string]: string } = {
      'New': 'IsNew',
      'TimeDate': 'DateTime',
      'MwdInc': 'MWDInclination',
      'SagInc': 'SagInclination',
      'MwdSc': 'MWDShortCollar',
      'MwdLc': 'MWDLongCollar',
      'AziType': 'AzimuthType',
      'Pumps': 'PumpStatus'
    };

    const actualProperty = propertyMap[header.Variable] || header.Variable;
    const isDescending = this.sortValue === 'descend';

    // Create a new sorted array to trigger change detection
    this.insiteSurveyValues = [...this.insiteSurveyValues].sort((a, b) => {
      let aVal = a[actualProperty];
      let bVal = b[actualProperty];

      // Handle null/undefined values - always put them at the end
      if (aVal == null && bVal == null) return 0;
      if (aVal == null) return 1;
      if (bVal == null) return -1;

      // For string comparison
      if (typeof aVal === 'string' || typeof bVal === 'string') {
        aVal = String(aVal).toLowerCase();
        bVal = String(bVal).toLowerCase();
        const comparison = aVal.localeCompare(bVal);
        return isDescending ? -comparison : comparison;
      }

      // For numeric comparison
      const numA = parseFloat(aVal);
      const numB = parseFloat(bVal);

      if (!isNaN(numA) && !isNaN(numB)) {
        return isDescending ? (numB - numA) : (numA - numB);
      }

      // Fallback to string comparison
      return isDescending ?
        String(bVal).localeCompare(String(aVal)) :
        String(aVal).localeCompare(String(bVal));
    });

    this.cdr.detectChanges();
  }
}
