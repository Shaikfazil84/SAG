import { Component, EventEmitter, Input, Output, inject, OnInit, OnChanges, SimpleChanges, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { NgZorroAntdModule } from 'src/app/shared-module/ng-zorro-antd.module';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { QueryInsiteConfigComponent } from 'src/app/components/query-insite-config/query-insite-config.component';
import { CommunicationService } from 'src/app/services/communication.service';
import { MxSWellType } from 'src/app/enums/MxSWellType';
import { MxSUnitSystemEnum } from 'src/app/enums/MxSUnitSystemEnum';
import { MxSNorthReference } from 'src/app/enums/MxSNorthReference';
import { DraggableModalDirective } from 'src/app/directives/draggable-modal.directive';

interface ServerConnection {
  ipAddress: string;
  username: string;
  displayName: string;
  isLocal: boolean;
  lastUsed: string;
}

@Component({
  selector: 'app-home-insite-query',
  standalone: true,
  imports: [CommonModule, FormsModule, NgZorroAntdModule, QueryInsiteConfigComponent, DraggableModalDirective],
  templateUrl: './home-insite-query.component.html',
  styleUrls: ['./home-insite-query.component.less']
})
export class HomeInsiteQueryComponent implements OnInit, OnChanges {
  private _http = inject(HttpClient);
  private _notification = inject(NzNotificationService);
  private _communicationService = inject(CommunicationService);
  private _cdr = inject(ChangeDetectorRef);
  // Browse Database Server Modal
  @Input() browseDatabaseServerVisible: boolean = false;
  @Output() browseDatabaseServerVisibleChange = new EventEmitter<boolean>();
  @Output() serverSelected = new EventEmitter<any>();
  private isBrowsing: boolean = false; // Track browse operation in progress

  public manulServerMode: boolean = true;
  public recentAccessServerMode: boolean = false;
  public browseManualInput: string = '';
  public browseDomainValue: string = 'VSOFTWARECONSUL';
  public browseServerValue: string = '-LOCAL-';

  // Query InSite Modal
  @Input() queryInsiteVisible: boolean = false;
  @Input() currentWellFormData: any = null;
  @Input() activeWellName: string | null = null;
  @Input() isAddNewWellMode: boolean = false; // Track if adding new well or editing
  @Output() queryInsiteVisibleChange = new EventEmitter<boolean>();
  @Output() queryInsiteOkClicked = new EventEmitter<any>(); // Changed from string to any to send well data

  public queryInsiteServerIP: string = '-LOCAL-';
  public serverList: ServerConnection[] = [];
  public isServerListLoaded: boolean = false;
  public isLoadingWells: boolean = false;
  public queryInsiteWellList: string[] = [];
  public selectedQueryInsiteWell: string = '';
  public isLoadingWellList: boolean = false;

  // Database Compare Modal
  @Input() databaseCompareVisible: boolean = false;
  @Output() databaseCompareVisibleChange = new EventEmitter<boolean>();
  @Output() databaseCompareApplyClicked = new EventEmitter<Set<string>>();
  @Output() databaseCompareOkClicked = new EventEmitter<any>();

  // Store raw well data for merging
  private rawMaxSurveyData: any = null;
  private rawFieldData: any = null;

  public databaseCompareData: any = {
    general: {
      maxSurvey: { wellId: '', wellName: '', wellType: '', unitSet: '', region: '', country: '', district: '', customer: '', directionalCompany: '', field: '', rig: '', jobNumber: '', apiNumber: '', timezone: '' },
      field: { wellId: '', wellName: '', wellType: '', unitSet: '', region: '', country: '', district: '', customer: '', directionalCompany: '', field: '', rig: '', jobNumber: '', apiNumber: '', timezone: '' }
    },
    location: {
      maxSurvey: { elevation: '', northingsEastings: '', longitudeLatitude: '', northReference: '', gridSystem: '' },
      field: { elevation: '', northingsEastings: '', longitudeLatitude: '', northReference: '', gridSystem: '' }
    },
    magneticReference: {
      maxSurvey: { magneticModel: '', dateOfMagneticData: '', magneticField: '', magneticDip: '', magneticDeclination: '', dataSource: '', gridCorrection: '', centralMeridian: '' },
      field: { magneticModel: '', dateOfMagneticData: '', magneticField: '', magneticDip: '', magneticDeclination: '', dataSource: '', gridCorrection: '', centralMeridian: '' }
    },
    tieIn: {
      maxSurvey: { measuredDepth: '', inclination: '', azimuth: '', tvd: '', nsDeparture: '', ewDeparture: '' },
      field: { measuredDepth: '', inclination: '', azimuth: '', tvd: '', nsDeparture: '', ewDeparture: '' }
    }
  };
  public selectedCompareItems = new Set<string>();
  public isLoadingWellSummary: boolean = false;

  // Logout Modal
  public isLogoutModalVisible: boolean = false;



  populateMaxSurveyFromForm(formData: any): void {
    // Store raw form data
    this.rawMaxSurveyData = { ...formData };

    this.databaseCompareData.general.maxSurvey = {
      wellId: formData.InsiteWellId || '',
      wellName: formData.Name || '',
      wellType: this.getWellTypeString(formData.WellType),
      unitSet: this.getUnitSystemString(formData.UnitSystem),
      region: formData.Region || '',
      country: formData.Country || '',
      district: formData.District || '',
      customer: formData.Customer || '',
      directionalCompany: formData.Company || '',
      field: formData.FieldName || '',
      rig: formData.Rig || '',
      jobNumber: formData.JobNumber || '',
      apiNumber: formData.APINumber || '',
      timezone: formData.TimeZone || ''
    };

    this.databaseCompareData.location.maxSurvey = {
      elevation: this.formatNumber(formData.Elevation, 2),
      northingsEastings: `${this.formatNumber(formData.Northing, 3)}/${this.formatNumber(formData.Easting, 2)}`,
      longitudeLatitude: `${this.formatNumber(formData.Longitude, 6)}/${this.formatNumber(formData.Latitude, 6)}`,
      northReference: this.getNorthReferenceString(formData.NorthReference),
      gridSystem: formData.ProjectionGridSystem || ''
    };

    this.databaseCompareData.magneticReference.maxSurvey = {
      magneticModel: formData.MagneticModel || '',
      dateOfMagneticData: formData.MagneticCalcDate ? this.formatDate(formData.MagneticCalcDate) : '',
      magneticField: this.formatNumber(formData.MagFieldStrength || formData.BTotal, 2),
      magneticDip: this.formatNumber(formData.MagDip || formData.Dip, 3),
      magneticDeclination: this.formatNumber(formData.Declination, 3),
      dataSource: formData.MagDataSource || '',
      gridCorrection: this.formatNumber(formData.GridConvergence, 3),
      centralMeridian: this.formatNumber(formData.ProjectionCentralMeridian, 2)
    };

    this.databaseCompareData.tieIn.maxSurvey = {
      measuredDepth: this.formatNumber(formData.MeasuredDepth, 2),
      inclination: this.formatNumber(formData.Inclination, 2),
      azimuth: this.formatNumber(formData.Azimuth, 2),
      tvd: this.formatNumber(formData.TVD, 2),
      nsDeparture: this.formatNumber(formData.NSDeparture, 2),
      ewDeparture: this.formatNumber(formData.EWDeparture, 2)
    };
  }

  getNorthReferenceString(value: any): string {
    if (typeof value === 'string') return value;
    switch (value) {
      case MxSNorthReference.Grid: return 'Grid';
      case MxSNorthReference.True: return 'True';
      case MxSNorthReference.Magnetic: return 'Magnetic';
      default: return 'Grid';
    }
  }

  getUnitSystemString(value: any): string {
    if (typeof value === 'string') return value;
    switch (value) {
      case MxSUnitSystemEnum.English: return 'English';
      case MxSUnitSystemEnum.Metric: return 'Metric';
      default: return 'English';
    }
  }

  formatNumber(value: any, decimals: number): string {
    if (value === null || value === undefined || value === '') return '0';
    const num = typeof value === 'string' ? parseFloat(value) : value;
    if (isNaN(num)) return '0';
    // Use toFixed to get the desired decimals, then remove trailing zeros
    return parseFloat(num.toFixed(decimals)).toString();
  }

  formatDate(dateValue: any): string {
    if (!dateValue) return '';
    const date = new Date(dateValue);
    if (isNaN(date.getTime())) return '';

    // Format: dd-MMM-yy HH.mm.ss (e.g., 17-Feb-20 16.47.19) - matches WPF format
    const day = date.getDate().toString().padStart(2, '0');
    const monthNames = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];
    const month = monthNames[date.getMonth()];
    const year = date.getFullYear().toString().slice(-2);
    const hours = date.getHours().toString().padStart(2, '0');
    const minutes = date.getMinutes().toString().padStart(2, '0');
    const seconds = date.getSeconds().toString().padStart(2, '0');

    return `${day}-${month}-${year} ${hours}.${minutes}.${seconds}`;
  }

  getWellTypeString(wellType: number): string {
    switch (wellType) {
      case MxSWellType.NA: return 'NA';
      case MxSWellType.Vertical: return 'Vertical';
      case MxSWellType.Deviated: return 'Deviated';
      case MxSWellType.Horizontal: return 'Horizontal';
      case MxSWellType.Multilateral: return 'Multilateral';
      case MxSWellType.ExtendedReach: return 'Extended Reach';
      default: return 'NA';
    }
  }

  loadQueryInsiteWellList(): void {
    this.isLoadingWellList = true;
    this._communicationService.queryInsiteWellList()
      .subscribe({
        next: (response) => {
          if (response.Success && response.Data) {
            this.queryInsiteWellList = response.Data
              .sort((a, b) => a.localeCompare(b, undefined, { sensitivity: 'base' }));
          } else {
            this.queryInsiteWellList = [];
          }
          this.isLoadingWellList = false;
        },
        error: (error) => {
          this.queryInsiteWellList = [];
          this.isLoadingWellList = false;
        }
      });
  }

  loadWellSummary(wellName: string): void {
    this.isLoadingWellSummary = true;
    this._communicationService.getWellSummary(wellName, this.queryInsiteServerIP)
      .subscribe({
        next: (response) => {
          if (response.Success && response.Data) {
            const data = response.Data;

            const wellType = this.getWellTypeString(data.WellType);
            const northReference = this.getNorthReferenceString(data.NorthReference);
            const unitSet = data.UnitSet || this.getUnitSystemString(data.UnitSystem);

            // Store raw field data
            this.rawFieldData = { ...data };

            // Populate field database data
            this.databaseCompareData.general.field = {
              wellId: data.InsiteWellId || '',
              wellName: data.Name || '',
              wellType: wellType,
              unitSet: unitSet,
              region: data.Region || '',
              country: data.Country || '',
              district: data.District || '',
              customer: data.Customer || '',
              directionalCompany: data.Company || '',
              field: data.FieldName || '',
              rig: data.Rig || '',
              jobNumber: data.JobNumber || '',
              apiNumber: data.APINumber || '',
              timezone: data.TimeZone || ''
            };

            this.databaseCompareData.location.field = {
              elevation: this.formatNumber(data.Elevation, 2),
              northingsEastings: `${this.formatNumber(data.Northing, 3)}/${this.formatNumber(data.Easting, 2)}`,
              longitudeLatitude: `${this.formatNumber(data.Longitude, 6)}/${this.formatNumber(data.Latitude, 6)}`,
              northReference: northReference,
              gridSystem: data.ProjectionGridSystem || ''
            };

            this.databaseCompareData.magneticReference.field = {
              magneticModel: data.MagneticModel || '',
              dateOfMagneticData: data.MagneticCalcDate ? this.formatDate(data.MagneticCalcDate) : '',
              magneticField: this.formatNumber(data.BTotal || data.MagFieldStrength, 2),
              magneticDip: this.formatNumber(data.Dip || data.MagDip, 3),
              magneticDeclination: this.formatNumber(data.Declination, 3),
              dataSource: data.MagDataSource || '',
              gridCorrection: this.formatNumber(data.GridConvergence, 3),
              centralMeridian: this.formatNumber(data.ProjectionCentralMeridian, 2)
            };

            this.databaseCompareData.tieIn.field = {
              measuredDepth: this.formatNumber(data.MeasuredDepth, 2),
              inclination: this.formatNumber(data.Inclination, 2),
              azimuth: this.formatNumber(data.Azimuth, 2),
              tvd: this.formatNumber(data.TVD, 2),
              nsDeparture: this.formatNumber(data.NSDeparture, 2),
              ewDeparture: this.formatNumber(data.EWDeparture, 2)
            };
          }
          this.isLoadingWellSummary = false;
        },
        error: (error) => {
          this.isLoadingWellSummary = false;
        }
      });
  }
  public logoutServerList: string[] = ['VSC-DT-020', '-LOCAL-', 'SERVER-001'];
  public selectedLogoutServer: string = 'VSC-DT-020';

  // InSite Database Login Modal
  public insiteDatabaseLoginVisible: boolean = false;
  public insiteServerIP: string = '';
  public insiteUsername: string = '';
  public insitePassword: string = '';
  public isInsiteConnecting: boolean = false;

  ngOnInit(): void {
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['queryInsiteVisible'] && changes['queryInsiteVisible'].currentValue === true) {
      // Reset stale data from previous well's Query Insite session
      // This ensures the Database Compare modal uses the current well's form data
      this.rawMaxSurveyData = null;
      this.rawFieldData = null;
      this.selectedCompareItems.clear();

      this.loadServerList();
      if (this.queryInsiteServerIP) {
        this.loadWellList(this.queryInsiteServerIP);
      }
    }
    
    if (changes['databaseCompareVisible'] && changes['databaseCompareVisible'].currentValue === true) {
      // Use rawMaxSurveyData if it exists (contains merged data from Apply), otherwise use currentWellFormData
      const dataToPopulate = this.rawMaxSurveyData || this.currentWellFormData;
      if (dataToPopulate) {
        this.populateMaxSurveyFromForm(dataToPopulate);
      } 
    }
  }

  loadServerList(): void {
    if (this.isServerListLoaded) {
      return;
    }
    this._communicationService.getInsiteServerList()
      .subscribe({
        next: (response) => {
          if ((response.Success || response.success) && (response.Data || response.data)) {
            this.serverList = response.Data || response.data;
            this.isServerListLoaded = true;
          }
        },
        error: (error) => {
          this._notification.error('Error', 'Failed to load server list');
        }
      });
  }

  onBrowseDatabaseServerCancel(): void {
    this.browseDatabaseServerVisible = false;
    this.browseDatabaseServerVisibleChange.emit(this.browseDatabaseServerVisible);
  }

  onBrowseDatabaseServerOk(config: any): void {
    const selectedData = {
      mode: config.manualServerMode ? 'manual' : 'recent',
      manualInput: config.manualInput,
      domain: config.domain,
      server: config.server
    };
    this.serverSelected.emit(selectedData);
    this.browseDatabaseServerVisible = false;
    this.browseDatabaseServerVisibleChange.emit(this.browseDatabaseServerVisible);
  }

  onBrowse(): void {
  }

  onConnect(config?: any): void {
    if (config) {
      this.insiteServerIP = config.manualServerMode ? config.manualInput : config.server;
    } else {
      this.insiteServerIP = this.manulServerMode ? this.browseManualInput : this.browseServerValue;
    }

    if (!this.insiteServerIP) {
      this._notification.warning('Warning', 'Please enter a server IP address');
      return;
    }

    this._communicationService.validateInsiteServer(this.insiteServerIP)
      .subscribe({
        next: (response: any) => {
          if (response.success || response.Success) {
            this._notification.success('Success', 'Server validated successfully');
            // Reset flag to force reload of server list after successful validation
            this.isServerListLoaded = false;
            this.loadServerList();
          } else {
            this._notification.error('Validation Failed', response.message || 'Server validation failed');
          }
        },
        error: (error) => {
          const errorMessage = error.error?.message || error.message || 'Failed to validate server connection';
          this._notification.error('Connection Error', errorMessage);
        }
      });
  }

  onInsiteLoginConnect(): void {
    if (this.insiteUsername && this.insitePassword && this.insiteServerIP) {
      this.isInsiteConnecting = true;

      this._communicationService.connectToInsiteServer(this.insiteServerIP, this.insiteUsername, this.insitePassword)
        .subscribe({
          next: (response: any) => {
            this.isInsiteConnecting = false;
            if (response.success || response.Success) {
              this._notification.success('Success', 'Connected to InSite server successfully');
              this.insiteDatabaseLoginVisible = false;
              this.insiteUsername = '';
              this.insitePassword = '';
              // Reset flag to force reload of server list after successful connection
              this.isServerListLoaded = false;
              this.loadServerList();
            } else {
              this._notification.error('Error', response.message || 'Failed to connect to server');
              this.insiteDatabaseLoginVisible = false;
            }
          },
          error: (error) => {
            console.error('onInsiteLoginConnect - Error occurred:', error);
            this.isInsiteConnecting = false;
            this.insiteDatabaseLoginVisible = false;
            const errorMessage = error.error?.message || error.message || 'Failed to connect to InSite server';
            this._notification.error('Connection Error', errorMessage);
          }
        });
    } else {
      console.warn('onInsiteLoginConnect - Missing required fields:', {
        hasUsername: !!this.insiteUsername,
        hasPassword: !!this.insitePassword,
        hasServerIP: !!this.insiteServerIP
      });
    }
  }

  onInsiteLoginCancel(): void {
    this.insiteDatabaseLoginVisible = false;
    this.insiteUsername = '';
    this.insitePassword = '';
    this.isInsiteConnecting = false;
  }

  onInsiteLoginChangePassword(): void {
  }

  onInsiteLoginRequestAccess(): void {
  }

  onInsiteLoginHelp(): void {
  }

  onLogout(): void {
    this.isLogoutModalVisible = true;
  }

  onLogoutOk(): void {
    this.isLogoutModalVisible = false;
  }

  onLogoutAll(): void {
    this.isLogoutModalVisible = false;
  }

  onLogoutCancel(): void {
    this.isLogoutModalVisible = false;
  }

  onLogoutHelp(): void {
  }

  onAbout(): void {
  }

  onHelp(): void {
    // Help functionality
  }

  onQueryInsiteOk(): void {
    if (this.selectedQueryInsiteWell) {
      this.isLoadingWellSummary = true;
      this._communicationService.getWellSummary(this.selectedQueryInsiteWell,this.queryInsiteServerIP)
        .subscribe({
          next: (response) => {
            if (response.Success && response.Data) {
              const data = response.Data;

              const wellType = this.getWellTypeString(data.WellType);
              const northReference = this.getNorthReferenceString(data.NorthReference);
              const unitSet = data.UnitSet || this.getUnitSystemString(data.UnitSystem);
           

              // Normalize field names for consistency with parent form expectations
              this.rawFieldData = { 
                ...data,
                // Ensure magnetic field and dip use the expected field names
                MagFieldStrength: data.MagFieldStrength || data.BTotal,
                MagDip: data.MagDip || data.Dip
              };

              this.databaseCompareData.general.field = {
                wellId: data.InsiteWellId || '',
                wellName: data.Name || '',
                wellType: wellType,
                unitSet: unitSet,
                region: data.Region || '',
                country: data.Country || '',
                district: data.District || '',
                customer: data.Customer || '',
                directionalCompany: data.Company || '',
                field: data.FieldName || '',
                rig: data.Rig || '',
                jobNumber: data.JobNumber || '',
                apiNumber: data.APINumber || '',
                timezone: data.TimeZone || ''
              };

              this.databaseCompareData.location.field = {
                elevation: this.formatNumber(data.Elevation, 2),
                northingsEastings: `${this.formatNumber(data.Northing, 3)}/${this.formatNumber(data.Easting, 2)}`,
                longitudeLatitude: `${this.formatNumber(data.Longitude, 6)}/${this.formatNumber(data.Latitude, 6)}`,
                northReference: northReference,
                gridSystem: data.ProjectionGridSystem || ''
              };

              this.databaseCompareData.magneticReference.field = {
                magneticModel: data.MagneticModel || '',
                dateOfMagneticData: data.MagneticCalcDate ? this.formatDate(data.MagneticCalcDate) : '',
                magneticField: this.formatNumber(data.BTotal || data.MagFieldStrength, 2),
                magneticDip: this.formatNumber(data.Dip || data.MagDip, 3),
                magneticDeclination: this.formatNumber(data.Declination, 3),
                dataSource: data.MagDataSource || '',
                gridCorrection: this.formatNumber(data.GridConvergence, 3),
                centralMeridian: this.formatNumber(data.ProjectionCentralMeridian, 2)
              };

              this.databaseCompareData.tieIn.field = {
                measuredDepth: this.formatNumber(data.MeasuredDepth, 2),
                inclination: this.formatNumber(data.Inclination, 2),
                azimuth: this.formatNumber(data.Azimuth, 2),
                tvd: this.formatNumber(data.TVD, 2),
                nsDeparture: this.formatNumber(data.NSDeparture, 2),
                ewDeparture: this.formatNumber(data.EWDeparture, 2)
              };
            }
            this.isLoadingWellSummary = false;

            this.queryInsiteVisible = false;
            this.queryInsiteVisibleChange.emit(this.queryInsiteVisible);

            if (this.isAddNewWellMode) {
              this.queryInsiteOkClicked.emit(this.rawFieldData);
            } else {
              this.queryInsiteOkClicked.emit(this.rawFieldData);
            }
          },
          error: (error) => {
            this.isLoadingWellSummary = false;
          }
        });
    }
  }

  onQueryInsiteCancel(): void {
    this.queryInsiteVisible = false;
    this.queryInsiteVisibleChange.emit(this.queryInsiteVisible);
    this.selectedQueryInsiteWell = '';
  }

  onBrowseServerIP(): void {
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
            this.loadServerList(); // Refresh server list after browsing
            const serverAddress = data.serverAddress;
            
            if (serverAddress) {
              const exists = this.serverList.some(s => s.ipAddress === serverAddress);  
              this.queryInsiteServerIP = serverAddress;     
              this._cdr.detectChanges(); 
              this.loadWellList(this.queryInsiteServerIP);
            }
          } 
        },
        error: (error) => {
          this.isBrowsing = false;
          this._notification.error('Error', 'Failed to browse servers');
        }
      });
  }

  onServerIPChange(serverIP: string): void {
    this.queryInsiteServerIP = serverIP;
    if (serverIP) {
      this.loadWellList(serverIP);
    }
  }

  loadWellList(serverIP: string): void {
    this.isLoadingWells = true;
    this.queryInsiteWellList = [];
    
    const activeWellName = this.activeWellName || this.currentWellFormData?.Name;
    
    this._communicationService.queryInsiteWellList(serverIP)
      .subscribe({
        next: (response) => {
          this.isLoadingWells = false;
          if ((response.Success || response.success) && (response.Data || response.data)) {
            this.queryInsiteWellList = (response.Data || response.data)
              .sort((a, b) => a.localeCompare(b, undefined, { sensitivity: 'base' }));
            this.selectedQueryInsiteWell = (activeWellName && this.queryInsiteWellList.includes(activeWellName)) 
              ? activeWellName 
              : this.queryInsiteWellList[0] || '';
          }
        },
        error: (error) => {
          this.isLoadingWells = false;
          this._notification.error('Error', 'Failed to load well list');
        }
      });
  }

  onDatabaseCompareOk(): void {
    this.applyDatabaseCompareSelection();
    this.databaseCompareOkClicked.emit(this.rawMaxSurveyData);

    this.databaseCompareVisible = false;
    this.databaseCompareVisibleChange.emit(this.databaseCompareVisible);
    this.selectedCompareItems.clear();
  }

  onDatabaseCompareCancel(): void {
    this.databaseCompareVisible = false;
    this.databaseCompareVisibleChange.emit(this.databaseCompareVisible);
    this.selectedCompareItems.clear();
  }

  onDatabaseCompareApply(): void {
    this.applyDatabaseCompareSelection();
    this.databaseCompareApplyClicked.emit(this.selectedCompareItems);
  }

  private applyDatabaseCompareSelection(): void {
    const allItems = [
      'general.wellId', 'general.wellName', 'general.wellType', 'general.unitSet', 'general.region',
      'general.country', 'general.district', 'general.customer', 'general.directionalCompany',
      'general.field', 'general.rig', 'general.jobNumber', 'general.apiNumber', 'general.timezone',
      'location.elevation', 'location.northingsEastings', 'location.longitudeLatitude',
      'location.northReference', 'location.gridSystem',
      'magneticReference.magneticModel', 'magneticReference.dateOfMagneticData',
      'magneticReference.magneticField', 'magneticReference.magneticDip',
      'magneticReference.magneticDeclination', 'magneticReference.dataSource',
      'magneticReference.gridCorrection', 'magneticReference.centralMeridian',
      'tieIn.measuredDepth', 'tieIn.inclination', 'tieIn.azimuth', 'tieIn.tvd',
      'tieIn.nsDeparture', 'tieIn.ewDeparture'
    ];

    const itemsToMerge = allItems.filter(item => !this.selectedCompareItems.has(item));

    itemsToMerge.forEach(item => {
      const [section, field] = item.split('.');

      if (this.databaseCompareData[section] &&
        this.databaseCompareData[section].field &&
        this.databaseCompareData[section].maxSurvey) {
        this.databaseCompareData[section].maxSurvey[field] =
          this.databaseCompareData[section].field[field];
      }
    });

    if (this.rawFieldData && this.rawMaxSurveyData) {
      this.mergeRawData(itemsToMerge);
    }
              }

  private mergeRawData(itemsToMerge: string[]): void {
    itemsToMerge.forEach(item => {
      const fieldMapping: any = {
        'general.wellId': 'InsiteWellId',
        'general.wellName': 'Name',
        'general.wellType': 'WellType',
        'general.unitSet': 'UnitSystem',
        'general.region': 'Region',
        'general.country': 'Country',
        'general.district': 'District',
        'general.customer': 'Customer',
        'general.directionalCompany': 'Company',
        'general.field': 'FieldName',
        'general.rig': 'Rig',
        'general.jobNumber': 'JobNumber',
        'general.apiNumber': 'APINumber',
        'general.timezone': 'TimeZone',
        'location.elevation': 'Elevation',
        'location.northingsEastings': ['Northing', 'Easting'],
        'location.longitudeLatitude': ['Longitude', 'Latitude'],
        'location.northReference': 'NorthReference',
        'location.gridSystem': 'ProjectionGridSystem',
        'magneticReference.magneticModel': 'MagneticModel',
        'magneticReference.dateOfMagneticData': 'MagneticCalcDate',
        'magneticReference.magneticField': ['BTotal', 'MagFieldStrength'],
        'magneticReference.magneticDip': ['Dip', 'MagDip'],
        'magneticReference.magneticDeclination': 'Declination',
        'magneticReference.dataSource': 'MagDataSource',
        'magneticReference.gridCorrection': 'GridConvergence',
        'magneticReference.centralMeridian': 'ProjectionCentralMeridian',
        'tieIn.measuredDepth': 'MeasuredDepth',
        'tieIn.inclination': 'Inclination',
        'tieIn.azimuth': 'Azimuth',
        'tieIn.tvd': 'TVD',
        'tieIn.nsDeparture': 'NSDeparture',
        'tieIn.ewDeparture': 'EWDeparture'
      };

      const mappedField = fieldMapping[item];
      if (mappedField) {
        if (Array.isArray(mappedField)) {
          let foundValue = false;
          for (const field of mappedField) {
            if (this.rawFieldData[field] !== undefined && !foundValue) {
              if (item.includes('northingsEastings') || item.includes('longitudeLatitude')) {
                this.rawMaxSurveyData[field] = this.rawFieldData[field];
              } else {
                this.rawMaxSurveyData[mappedField[0]] = this.rawFieldData[field];
                this.rawMaxSurveyData[mappedField[1]] = this.rawFieldData[field];
                foundValue = true;
              }
            }
          }
        } else if (this.rawFieldData[mappedField] !== undefined) {
          this.rawMaxSurveyData[mappedField] = this.rawFieldData[mappedField];
        }
      }
    });
  }

  toggleSelectAll(section: string): void {
    const prefix = `${section}.`;
    
    Array.from(this.selectedCompareItems)
      .filter(item => item.startsWith(prefix))
      .forEach(item => this.selectedCompareItems.delete(item));

    if (section === 'general') {
      this.selectedCompareItems.add('general.wellId');
      this.selectedCompareItems.add('general.wellName');
      this.selectedCompareItems.add('general.wellType');
      this.selectedCompareItems.add('general.region');
      this.selectedCompareItems.add('general.country');
      this.selectedCompareItems.add('general.district');
      this.selectedCompareItems.add('general.customer');
      this.selectedCompareItems.add('general.directionalCompany');
      this.selectedCompareItems.add('general.field');
      this.selectedCompareItems.add('general.rig');
      this.selectedCompareItems.add('general.jobNumber');
      this.selectedCompareItems.add('general.apiNumber');
      this.selectedCompareItems.add('general.unitSet');
      this.selectedCompareItems.add('general.timezone');
    } else if (section === 'location') {
      this.selectedCompareItems.add('location.elevation');
      this.selectedCompareItems.add('location.northingsEastings');
      this.selectedCompareItems.add('location.longitudeLatitude');
      this.selectedCompareItems.add('location.northReference');
      this.selectedCompareItems.add('location.gridSystem');

      Array.from(this.selectedCompareItems)
        .filter(item => item.startsWith('magneticReference.'))
        .forEach(item => this.selectedCompareItems.delete(item));
      this.selectedCompareItems.add('magneticReference.magneticModel');
      this.selectedCompareItems.add('magneticReference.dateOfMagneticData');
      this.selectedCompareItems.add('magneticReference.magneticField');
      this.selectedCompareItems.add('magneticReference.magneticDip');
      this.selectedCompareItems.add('magneticReference.magneticDeclination');
      this.selectedCompareItems.add('magneticReference.dataSource');
      this.selectedCompareItems.add('magneticReference.gridCorrection');
      this.selectedCompareItems.add('magneticReference.centralMeridian');
    } else if (section === 'magneticReference') {
      this.selectedCompareItems.add('magneticReference.magneticModel');
      this.selectedCompareItems.add('magneticReference.dateOfMagneticData');
      this.selectedCompareItems.add('magneticReference.magneticField');
      this.selectedCompareItems.add('magneticReference.magneticDip');
      this.selectedCompareItems.add('magneticReference.magneticDeclination');
      this.selectedCompareItems.add('magneticReference.dataSource');
      this.selectedCompareItems.add('magneticReference.gridCorrection');
      this.selectedCompareItems.add('magneticReference.centralMeridian');
    } else if (section === 'tieIn') {
      this.selectedCompareItems.add('tieIn.measuredDepth');
      this.selectedCompareItems.add('tieIn.inclination');
      this.selectedCompareItems.add('tieIn.azimuth');
      this.selectedCompareItems.add('tieIn.tvd');
      this.selectedCompareItems.add('tieIn.nsDeparture');
      this.selectedCompareItems.add('tieIn.ewDeparture');
    }
    
    this._cdr.detectChanges();
  }

  toggleFieldSelectAll(section: string): void {
    const prefix = `${section}.`;
    
    Array.from(this.selectedCompareItems)
      .filter(item => item.startsWith(prefix))
      .forEach(item => this.selectedCompareItems.delete(item));

    if (section === 'location') {
      Array.from(this.selectedCompareItems)
        .filter(item => item.startsWith('magneticReference.'))
        .forEach(item => this.selectedCompareItems.delete(item));
    }
    
    this._cdr.detectChanges();
  }

  isFieldSelectAllActive(section: string): boolean {
    const prefix = `${section}.`;
    const sectionItems = Array.from(this.selectedCompareItems).filter(item => item.startsWith(prefix));

    return sectionItems.length === 0;
  }

  isMaxSurveySelectAllActive(section: string): boolean {
    return this.isSectionFullySelected(section);
  }

  toggleCompareItem(item: string): void {
    if (this.selectedCompareItems.has(item)) {
      this.selectedCompareItems.delete(item);
    } else {
      this.selectedCompareItems.add(item);
    }

    if (item.startsWith('location.')) {
      const locationItemsSelected = Array.from(this.selectedCompareItems)
        .filter(i => i.startsWith('location.')).length;
      const magneticItemsSelected = Array.from(this.selectedCompareItems)
        .filter(i => i.startsWith('magneticReference.')).length;

      if (locationItemsSelected > 0 && magneticItemsSelected === 0) {
        this.selectedCompareItems.add('magneticReference.magneticModel');
        this.selectedCompareItems.add('magneticReference.dateOfMagneticData');
        this.selectedCompareItems.add('magneticReference.BTotal');
        this.selectedCompareItems.add('magneticReference.Dip');
        this.selectedCompareItems.add('magneticReference.magneticDeclination');
        this.selectedCompareItems.add('magneticReference.dataSource');
        this.selectedCompareItems.add('magneticReference.gridCorrection');
        this.selectedCompareItems.add('magneticReference.centralMeridian');
      } else if (locationItemsSelected === 0) {
        Array.from(this.selectedCompareItems)
          .filter(i => i.startsWith('magneticReference.'))
          .forEach(i => this.selectedCompareItems.delete(i));
      }
    }
  }

  isItemSelected(item: string): boolean {
    return this.selectedCompareItems.has(item);
  }

  isSectionFullySelected(section: string): boolean {
    const prefix = `${section}.`;
    const allItems = Array.from(this.selectedCompareItems).filter(item => item.startsWith(prefix));

    let expectedCount = 0;
    if (section === 'general') expectedCount = 14; // wellId, wellName, wellType, region, country, district, customer, directionalCompany, field, rig, jobNumber, apiNumber, unitSet, timezone
    else if (section === 'location') expectedCount = 5;
    else if (section === 'magneticReference') expectedCount = 8;
    else if (section === 'tieIn') expectedCount = 6;

    return allItems.length === expectedCount;
  }
}
