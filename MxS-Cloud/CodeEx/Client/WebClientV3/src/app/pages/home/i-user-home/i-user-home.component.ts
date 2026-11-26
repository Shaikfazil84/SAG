import {
  ChangeDetectorRef,
  Component,
  ElementRef,
  HostListener,
  inject,
  OnDestroy,
  OnInit,
  QueryList,
  Renderer2,
  signal,
  ViewChild,
  ViewChildren,
} from '@angular/core';
import { NgZorroAntdModule } from '../../../shared-module/ng-zorro-antd.module';
import { map, Observable, Subject, takeUntil } from 'rxjs';
import {
  FormsModule,
  ReactiveFormsModule,
  UntypedFormBuilder,
  UntypedFormGroup,
  Validators,
} from '@angular/forms';
import { NzTableComponent, NzTableQueryParams } from 'ng-zorro-antd/table';

import _ from 'lodash';
import { NzNotificationService } from 'ng-zorro-antd/notification';

import { saveAs } from 'file-saver';

import { v4 as uuidv4 } from 'uuid';

import { TransferChange, TransferItem } from 'ng-zorro-antd/transfer';
import { NzResizeEvent } from 'ng-zorro-antd/resizable';
import { MxSROCOptions } from '../../../enums/MxSROCOptions';
import { MxSWellType } from '../../../enums/MxSWellType';
import { MxSUnitSystemEnum } from '../../../enums/MxSUnitSystemEnum';
import { MxSLocationUnitEnum } from '../../../enums/MxSLOCUnit';
import { MxSWellStatus } from '../../../enums/MxSWellStatus';
import { LockOptionsEnum } from '../../../enums/MxSLockEnum';
import { MxSNorthReference } from '../../../enums/MxSNorthReference';
import { Well } from '../../../models/Well';
import { InternalUserCommonService } from '../../../services/internal-user-common.service';
import { CommonService } from '../../../services/common.service';
import { SaveWellService } from '../../../services/save-well.service';
import { WellConfigService } from '../../../services/Well-config.service';
import { MagneticModel } from '../../../models/MagneticModel';
import { CommonModule, DatePipe } from '@angular/common';
import { GridCoordSystem } from '../../../models/GridCoordSystem';
import { FormMapper } from '../../../utilities/formMapper';
import { Coordinates } from '../../../models/Coordinates';
import { MxSCoordinateType } from '../../../enums/MxSCoordinateType';
import { FormatHelper, getUTCNow } from '../../../utilities/formatHelper';
import { Waypoint } from '../../../models/Waypoint';
import { MxSWaypointTypeEnum } from '../../../enums/MxSWaypointTypeEnum';
import { SaveWellPayload } from '../../../models/SaveWellPayload';
import { ObjectMapper } from '../../../utilities/objectMapper';
import { CalcMagValues } from '../../../models/CalcMagValues';
import { CommunicationService } from '../../../services/communication.service';
import { ResultObject } from '../../../models/ResultObject';
import * as pako from 'pako';
import { Location, Region, Zone } from 'src/app/models/CoordSys';
import { UpdateWellPayload } from 'src/app/models/UpdateWellPayload';
import { MxSIFR1WaypointModeEnum } from 'src/app/enums/MxSIFR1WaypointModeEnum';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzModalRef, NzModalService } from 'ng-zorro-antd/modal';
import { DateFormatPipe } from 'src/app/pipes/date-time-format.pipe';
import { EnumKeyValueListPipe } from 'src/app/pipes/enum-key-value.pipe';
import { InternalUserDashboardComponent } from '../../dashboard/i-user-dashboard/i-user-dashboard.component';
import { JSONService } from 'src/app/services/default-json.service';
import { DynamicTitleService } from 'src/app/services/title.services';
import { VariableValuePipe } from 'src/app/pipes/home-variable.pipe';
import { ContextMenuService } from 'src/app/services/content-menu.service';
import { MxSIFR1WaypointMode, MxSMFMWaypointMode } from 'src/app/enums/MxSWaypointModeEnum';
import { AlphabeticalSortPipe } from 'src/app/pipes/aplabatic-sort.pipe';
import { MxSCartesianCordsUnitOptions } from 'src/app/enums/MxSCartesianCordsUnitOptions';
import { Subscription } from 'rxjs';
import { RouterLink } from '@angular/router';
import { SignalRService } from 'src/app/services/signalr.service';
import { environment } from 'src/environments/environment';
import { UnitFromatPipe } from 'src/app/pipes/unit-fromat.pipe';
import { UnitLabelPipe } from 'src/app/pipes/unit-label.pipe';
import { UnitsHandlingService } from 'src/app/services/units-handling.service';
import { MxsAuthorizationService } from 'src/app/services/mxs-authorization.service';
import { Router } from '@angular/router';
import { UserStateService } from 'src/app/services/user-state.service';
import { GlobalSettings } from 'src/app/models/user-state.model';
import { PdfHelpViewerComponent } from 'src/app/shared/components/pdf-help-viewer/pdf-help-viewer.component';
import { HomeInsiteQueryComponent } from './home-insite-query/home-insite-query.component';
import { MessageConstants } from 'src/app/utilities/messageConstants';
import { DraggableModalDirective } from 'src/app/directives/draggable-modal.directive';
import {
  DownloadedIfsSessionData,
  IfsCiReading,
  IfsProcessRequest,
  IfsSession,
  IfsResultsResponse,
  MxSIfsInputMode,
} from 'src/app/models/Ifs/IfsModels';

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

@Component({
  selector: 'app-i-user-home',
  standalone: true,
  imports: [
    NgZorroAntdModule,
    CommonModule,
    FormsModule,
    RouterLink,
    ReactiveFormsModule,
    EnumKeyValueListPipe,
    InternalUserDashboardComponent,
    VariableValuePipe,
    AlphabeticalSortPipe,
    UnitFromatPipe,
    UnitLabelPipe,
    PdfHelpViewerComponent,
    HomeInsiteQueryComponent,
    DraggableModalDirective
  ],
  providers: [DatePipe, NzModalService, DynamicTitleService],
  templateUrl: './i-user-home.component.html',
  styleUrl: './i-user-home.component.less',
})
export class InternalUserHomeComponent implements OnInit, OnDestroy {
  private dynamicTitleService = inject(DynamicTitleService);

  convertToDipQC($event: FocusEvent, arg1: string) {
    throw new Error('Method not implemented.');
  }

  updateDistrict($event: any) {
    throw new Error('Method not implemented.');
  }
  @ViewChild('fileInput', { static: false }) fileInput: ElementRef;
  @ViewChild('virtualTable', { static: false }) nzTableComponent?: NzTableComponent<any>;
  @ViewChildren(NzTableComponent) tables: QueryList<any>;
  previousValues: { [key: string]: any } = {};
  private destroy$ = new Subject<boolean>();
  private subscriptions: Subscription = new Subscription();
  private resizeObserver?: ResizeObserver;
  public checked: boolean = true;
  public rocOptionList = MxSROCOptions;
  public lockOptionsList = LockOptionsEnum;
  public wellTypeList = MxSWellType;
  public wellStatusList = MxSWellStatus;
  public unitsSystem = MxSUnitSystemEnum;
  public locationUnit = MxSLocationUnitEnum;
  public magNorthReference = MxSNorthReference;
  public unitSetEnum = MxSUnitSystemEnum;
  public NzPopconfirmModule = NzPopconfirmModule;
  public environment = environment;
  // public createWellData: Root;
  public sortName: string | null = null;
  public sortValue: string | null = null;
  public uploadedFile: any;

  // Transfer columns code

  public $asTransferItems = (data: unknown): TransferItem[] => data as TransferItem[];
  public disabled = false;
  public showSearch = false;

  public isAddWellModalVisible: boolean = false;
  public isEditWellModalVisible: boolean = false;
  public isMagneticModelModalVisible: boolean = false;
  public isSelectGridModalVisible: boolean = false;
  public isQueryInsiteModalVisible: boolean = false;
  public isDatabaseCompareModalVisible: boolean = false;
  public isBrowseDatabaseServerModalVisible: boolean = false;
  public headerForGridSystem: string;
  public isonColumnOptionVissible: boolean = false;
  public isHelpModalVisible: boolean = false;
  public helpPdfUrl: string = 'MaxSurvey Client User Guide.pdf';
  public helpPdfSection: string = '5.2 Well Selector';
  public isHelpTOCVisible: boolean = true;
  public defaultButtonClicked: boolean = false;
  public showManagementModal: boolean = false;
  public selectedCountries: any;
  np;
  public selectedCountryListObj: any;
  public countrys: string[] = [];
  public countriesList: string[] = [];
  public districts: string[] = [];
  public districtsList: string[] = [];
  public onChangeTagInfoStatus: Set<string> = new Set<string>();
  public validateGeneralForm: UntypedFormGroup;
  public gridCoordSysForm: UntypedFormGroup;
  public magneticModelForm: UntypedFormGroup;
  public gridCoordSysFormBackUp!: UntypedFormGroup;
  public value: any;
  public validationConstraints: any;

  public magneticModelList: any;
  public dateFormagneticCalc = new Date();
  public latitudeValue = '0° 0\' 0.0000" N';
  public longitudeValue = '0° 0\' 0.0000" E';

  public compressedWellData: any;
  public isTransferChanged: boolean = false;
  public isTransferListModified = signal<boolean>(false);

  public isRemove: boolean = true;
  public isInputsDisabledForWell = true;

  public selectedWellData: Array<Well> = new Array<Well>();
  public searchText: any;
  private previouslySelFile: string = '';
  public wellNameForAddEdit: string;
  public isGeoDecimal: boolean = false;

  public selectedROCFilter: MxSROCOptions = MxSROCOptions.All;
  public selectedLockFilter: LockOptionsEnum = LockOptionsEnum.All;

  private originalWell: any;

  public gridCoorSysDataList: Region[] = [];
  public gridCoordSysGroupOrRegionList: string[] = [];
  public coordSysLocationNameList: string[] = [];
  public coordSysZoneList: string[] = [];

  public filteredWellList: Array<Well> = new Array<Well>();
  public selectedRowIndex: number | null = null;
  public selectedMagneticModelRowIndex: number | null = null;
  public selectedRegion: Region = new Region();
  public selectedLocation: Location = new Location();
  public selectedZone: Zone = new Zone();
  private isUpdatingFromFunction: boolean = false;
  public magneticModel: MagneticModel = new MagneticModel();
  public isInputsDisabledForGridSystem: boolean = false;
  public oldCoordSys: string = 'Undefined';
  public newCoordSys: string = 'Undefined';

  // Zone variant mappings - resolves zone variants to canonical zone IDs
  // Matches WPF's native CoordSys DLL variant resolution behavior
  private readonly ZONE_VARIANT_MAPPINGS: Record<string, string> = {
    'AZ83-CIF': 'SS:IGN-LSA',  // Central International Foot → Lambert Sud Algeria
    'AZ83-IF': 'SS:IGN-LSA',   // International Foot → Lambert Sud Algeria
    // Add more mappings as discovered from WPF testing
  };
  private centralMeridianChangeTimeout: any;
  private zoneDataRequestGeneration: number = 0;
  public gridCoordSysHemisphereList: string[] = ['Northern', 'Southern'];
  public labelLocation: string = '';

  // Central Meridian validation
  public isCentralMeridianInvalid: boolean = false;
  public centralMeridianErrorMessage: string = '';

  //private subscriptions: Subscription[] = [];

  filterROC = [
    { text: 'All', value: MxSROCOptions.All, byDefault: true },
    { text: 'Other', value: MxSROCOptions.Other },
    { text: 'Aberdeen', value: MxSROCOptions.Aberdeen },
    { text: 'Alaska', value: MxSROCOptions.Alaska },
    { text: 'Brazil', value: MxSROCOptions.Brazil },
    { text: 'Nisku', value: MxSROCOptions.Nisku },
    { text: 'Houston', value: MxSROCOptions.Houston },
    { text: 'Norway', value: MxSROCOptions.Norway },
    { text: 'PMR', value: MxSROCOptions.PMR },
    { text: 'Russia', value: MxSROCOptions.Russia },
    { text: 'UAE', value: MxSROCOptions.UAE },
  ];

  filterLock = [
    { text: 'All', value: LockOptionsEnum.All, byDefault: true },
    { text: 'My Locks', value: LockOptionsEnum.MyLocks },
    { text: 'Locked', value: LockOptionsEnum.Locked },
    { text: 'Unlocked', value: LockOptionsEnum.Unlocked },
  ];
  // wellSelectorHeaders: any;
  public isWellHeadersLoadedFromLocalStorage: boolean = false;
  public fetchRigTargetDataEnumArr: any = [];
  public MxSLocationUnitEnumLabel: any;
  public MxSLocationUnitEnumValue: any;
  public selectedFetchRigTargetDataEnum: any = [];
  addNewData: boolean;
  loadingServiceHide: any;
  modalService: any;
  confirmModal?: NzModalRef;

  private cartesianMap: Map<string, number> = new Map();
  private previousUnitSystem: number = 0; // Track previous unit system for depth fields

  // Modal properties now managed by home-insite-query component

  // Display values for coordinates (metric conversion for display only)
  public northingDisplayValue: number = 0;
  public eastingDisplayValue: number = 0;
  private isUpdatingDisplayValues: boolean = false;
  public _jsonService = inject(JSONService);

  // Highlight Recent Wells option
  public highlightRecentWells: boolean = true;
  
  // Local SignalR connection status
  public isLocalServerConnected: boolean = false;

  // Third party users settings //
  constructor(
    private router: Router,
    public _internalUserCommonService: InternalUserCommonService,
    private _communicationService: CommunicationService,
    private _notification: NzNotificationService,
    public _commonService: CommonService,
    public _authService: CommonService,
    private _saveWellService: SaveWellService,
    private _wellConfigService: WellConfigService,
    private cdr: ChangeDetectorRef,
    private modal: NzModalService,
    private datePipe: DatePipe,
    private _signalRService: SignalRService,
    private nzMessageService: NzMessageService,
    private contextMenuService: ContextMenuService,
    private _modalService: NzModalService,
    private fb: UntypedFormBuilder,
    private _unitsHandlingService: UnitsHandlingService,
    public mxsAuthService: MxsAuthorizationService,
    private _userStateService: UserStateService,
    //private sanitizer: DomSanitizer,
  ) {
    if (this._commonService.userInfo) {
      this.validateGeneralForm = this.initAddWellForm();
      this.gridCoordSysForm = this.initGridCoordSysForm();
      this.magneticModelForm = this.initMagneticModelForm();
    }

    this._internalUserCommonService.newWellNotified
      .pipe(takeUntil(this.destroy$))
      .subscribe((status: boolean) => {
      if (status) {
        setTimeout(() => {
          this.applyFilters();
        }, 300);
      }
    });
  }

  selectRow(index: number) {
    this.selectedRowIndex = index;

    // Get the well from filteredWellList at the clicked index
    const selectedWell = this.filteredWellList[index];
    if (selectedWell) {
      // Set all wells as inactive first
      this._internalUserCommonService.internalWellListArr.forEach(well => {
        well.isActiveWell = false;
      });

      // Set the clicked well as active
      selectedWell.isActiveWell = true;
      //  this._internalUserCommonService.selectedWellDataForInternalUser = selectedWell;
      //   this._internalUserCommonService.activeWell = true;
      this.selectedWell = [selectedWell];
    }
  }

  selectMagneticModelRow(index: number) {
    this.selectedMagneticModelRowIndex = index;
  }

  // Add a key-value pair to the Map
  addCartesianKeyValue(key: string, value: number): void {
    this.cartesianMap.set(key, value);
  }

  getValue(key: string): number | undefined {
    return this.cartesianMap.get(key);
  }

  ngOnInit(): void {
    this.previousValues['CartesianCordsUnitOption'] = 0;

    this.dynamicTitleService.init('Home');

    // Subscribe to local SignalR connection status
    this._signalRService.isLocalServerConnected$
      .pipe(takeUntil(this.destroy$))
      .subscribe(connected => {
        this.isLocalServerConnected = connected;
        this.cdr.markForCheck();
      });

    // Load global settings from user state (with retry mechanism for async initialization)
    this.loadGlobalSettingsWithRetry();

    // Restore dashboard panel height from saved state
    this.restoreHomeDashboardPanelHeight();

    // Load highlight recent wells preference from localStorage (default: true)
    const savedPreference = localStorage.getItem('highlightRecentWells');
    this.highlightRecentWells = savedPreference !== null ? savedPreference === 'true' : true;

    // Subscribe to highlight recent wells changes from horizontal menu
    this._internalUserCommonService.highlightRecentWellsChanged
      .pipe(takeUntil(this.destroy$))
      .subscribe(value => {
        this.highlightRecentWells = value;
      });

    // Set up the unit system subscription
    this.setupUnitSystemSubscription();

    this.checkTransferListModified();

    if (
      this._internalUserCommonService.selectedWellDataForInternalUser === null ||
      this._internalUserCommonService.selectedWellDataForInternalUser === undefined
    ) {
      this._internalUserCommonService.selectedMultiWellDataForInternalUser = null;
      this._internalUserCommonService.selectedMultiWellCount = 0;
    }

    this._internalUserCommonService.isWellAddedOrRemovedFromDashboard
      .pipe(takeUntil(this.destroy$))
      .subscribe(data => {
      setTimeout(() => {
        this.updateScrollDimensions();
      }, 300);
      this.applyFilters();
    });

    this.updateContentHeight();

    // Subscribe to well list updates from service
    this._internalUserCommonService.wellListUpdated
      .pipe(takeUntil(this.destroy$))
      .subscribe(data => {
      if (data) {
        this.applyFilters();
      }
    });

    const checkConditionAndExecute = () => {
      if (this._internalUserCommonService.internalWellListArr.length > 0) {
        this.applyFilters();
        // this._internalUserCommonService.selectedWellDataForInternalUser = null
        // this.applyFilters();
      } else {
        setTimeout(checkConditionAndExecute, 100);
      }
    };
    checkConditionAndExecute();

    enum MxSLocationUnitEnum {
      auto = 0,
      meters = 1,
      feet = 2,
      USfeet = 3,
    }

    const MxSLocationUnitEnumLabel = new Map<number, string>([
      [MxSLocationUnitEnum.auto, 'auto'],
      [MxSLocationUnitEnum.meters, 'meters'],
      [MxSLocationUnitEnum.feet, 'feet'],
      [MxSLocationUnitEnum.USfeet, 'US feet'],
    ]);

    const MxSLocationUnitEnumValue = new Map<string, number>([
      ['auto', MxSLocationUnitEnum.auto],
      ['meters', MxSLocationUnitEnum.meters],
      ['feet', MxSLocationUnitEnum.feet],
      ['US feet', MxSLocationUnitEnum.USfeet],
    ]);

    let fetchRigTargetDataEnumKeys: any[] = _.values(MxSLocationUnitEnum);
    for (let i = 0; i < fetchRigTargetDataEnumKeys.length; i++) {
      if (typeof fetchRigTargetDataEnumKeys[i] === 'number') {
        this.fetchRigTargetDataEnumArr.push(
          MxSLocationUnitEnumLabel.get(fetchRigTargetDataEnumKeys[i])
        );
      }
    }
    this.selectedFetchRigTargetDataEnum = [...this.fetchRigTargetDataEnumArr];

    this.onAddWellhandleOk();
    this.initActionFromHorizontalMenu();

  }

  updatePreviousValues(controlName: string, value: any): void {
    if (value !== null && !isNaN(value)) {
      const previousValue = this.previousValues[controlName];
      if (previousValue !== value) {
        this.previousValues[controlName] = value;
        //this.formatToDecimal(controlName,value);
      }
    }
  }

  validCartParam(value: number): boolean {
    let validParam: boolean = false;
    if (value !== null && !isNaN(value)) {
      validParam = true;
    }
    return validParam;
  }

  onOptionSelected(): void {
    const newUnit = this.validateGeneralForm.get('CartesianCordsUnitOption')?.value;
    const previousUnit = this.previousValues['CartesianCordsUnitOption'];

    // Guard: skip if triggered by form reset (null values) or no actual change
    if (newUnit == null || newUnit === previousUnit) {
      this.previousValues['CartesianCordsUnitOption'] = newUnit;
      return;
    }

    // Convert current display values from previous unit to metric (base unit)
    // Get the previous unit string — default to current resolved unit if previousUnit is null
    // (prevents treating meters as feet when previousValues was corrupted by form reset)
    const previousUnitString = previousUnit != null
      ? this.getUnitStringForOption(previousUnit)
      : this.getAddonAfterValue();

    // Convert display values to metric base
    const northingMetric = FormatHelper.convertCoordinateMapToMetric(previousUnitString, this.northingDisplayValue);
    const eastingMetric = FormatHelper.convertCoordinateMapToMetric(previousUnitString, this.eastingDisplayValue);

    // Update form controls with metric values
    this.validateGeneralForm.get('Northing')?.setValue(northingMetric, { emitEvent: false });
    this.validateGeneralForm.get('Easting')?.setValue(eastingMetric, { emitEvent: false });

    // Update display values based on new unit selection (converts FROM metric TO new unit)
    this.northingDisplayValue = this.getNorthingValue(northingMetric);
    this.eastingDisplayValue = this.getEastingValue(eastingMetric);

    // Update previous values to prevent unnecessary API calls
    // Since only the display unit changed, not the actual coordinate values
    this.previousValues['NorthingDisplayValue'] = this.northingDisplayValue;
    this.previousValues['EastingDisplayValue'] = this.eastingDisplayValue;
    this.previousValues['CartesianCordsUnitOption'] = newUnit;
  }

  isCartesianMapValid(): boolean {
    return this.cartesianMap !== null && this.cartesianMap.size > 0;
  }

  // Unit conversion methods
  setupUnitSystemSubscription(): void {
    // Initialize the previous unit system
    this.previousUnitSystem = Number(this.validateGeneralForm.get('UnitSystem')?.value ?? 0);

    // Sync previousValues for CartesianCordsUnitOption to prevent null-state bugs
    this.previousValues['CartesianCordsUnitOption'] = this.validateGeneralForm.get('CartesianCordsUnitOption')?.value ?? 0;

    // Initialize display values for coordinates
    this.updateCoordinateFieldsForDisplay();

    // Subscribe to UnitSystem changes
    this.validateGeneralForm.get('UnitSystem')?.valueChanges
      .pipe(takeUntil(this.destroy$))
      .subscribe((newUnitSystem: number) => {
        // Only convert if unit system actually changed
        if (this.previousUnitSystem !== newUnitSystem && this.previousUnitSystem !== undefined) {
          this.convertDepthFieldsOnUnitChange(this.previousUnitSystem, newUnitSystem);
        }
        this.previousUnitSystem = newUnitSystem;
      });
  }

  private async getFormattedDepthValue(value: number, unitSystem: number, fieldName: string): Promise<number> {
    if (value === null || value === undefined || isNaN(value)) {
      return 0;
    }

    // Database always stores in feet
    if (unitSystem === 1) {
      // Convert feet to meters - return RAW number with full precision
      const converted = await this._unitsHandlingService.getVariableInfo(value, fieldName, 'English', 'Metric').toPromise();
      return Number(converted);
    } else {
      // Keep in feet - return RAW number
      return Number(value);
    }
  }

  private convertDepthFieldsOnUnitChange(fromUnitSystem: number, toUnitSystem: number): void {
    const fields = ['MeasuredDepth', 'TVD', 'NSDeparture', 'EWDeparture', 'Elevation'];
    const decimalPlaces = toUnitSystem === 1 ? 3 : 2;

    fields.forEach(fieldName => {
      const control = this.validateGeneralForm.get(fieldName);
      if (!control) return;

      const currentValue = Number(control.value);
      if (isNaN(currentValue) || currentValue === 0) return;

      if (fromUnitSystem === 0 && toUnitSystem === 1) {
        // English to Metric: feet to meters - STORE RAW VALUE then format
        this._unitsHandlingService.getVariableInfo(currentValue, fieldName, 'English', 'Metric')
          .pipe(takeUntil(this.destroy$))
          .subscribe({
            next: (convertedValue) => {
              control.setValue(Number(convertedValue), { emitEvent: false });
              // Format the display after setting the value
              setTimeout(() => this.formatToDecimal(fieldName, decimalPlaces), 0);
            },
            error: (error) => {
              console.error(`Error converting ${fieldName}:`, error);
            }
          });
      } else if (fromUnitSystem === 1 && toUnitSystem === 0) {
        // Metric to English: meters to feet - STORE RAW VALUE then format
        this._unitsHandlingService.getVariableInfo(currentValue, fieldName, 'Metric', 'English')
          .pipe(takeUntil(this.destroy$))
          .subscribe({
            next: (convertedValue) => {
              control.setValue(Number(convertedValue), { emitEvent: false });
              // Format the display after setting the value
              setTimeout(() => this.formatToDecimal(fieldName, decimalPlaces), 0);
            },
            error: (error) => {
              console.error(`Error converting ${fieldName}:`, error);
            }
          });
          
      }
    });

    this.updateCoordinateFieldsForDisplay();
  }

  private updateCoordinateFieldsForDisplay(): void {
    if (this.isUpdatingDisplayValues) {
      return; // Prevent infinite loops
    }
    
    const northingFormValue = this.validateGeneralForm.get('Northing')?.value || '';
    const eastingFormValue = this.validateGeneralForm.get('Easting')?.value || '';
    
    this.northingDisplayValue = this.getNorthingValue(northingFormValue);
    this.eastingDisplayValue = this.getEastingValue(eastingFormValue);
  }

  getUnitLabel(field: string): string {
    const unitSystem = Number(this.validateGeneralForm.get('UnitSystem')?.value ?? 0);
    return unitSystem === 1 ? 'm' : 'ft';
  }

  // Format depth value for display - like show-solution-properties.component.ts
  formatValueForDisplay(value: any, fieldName: string): string {
    if (value == null || value === '') return '';
    
    // Convert to number if it's a string
    const numValue = typeof value === 'string' ? Number(value) : value;
    if (isNaN(numValue)) return '';

    const unitSystem = Number(this.validateGeneralForm.get('UnitSystem')?.value ?? 0);
    const decimalPlaces = unitSystem === 1 ? 3 : 2; // Metric: 3, English: 2

    return this._unitsHandlingService.formatNumberNoCommas(numValue, unitSystem, decimalPlaces, fieldName);
  }

  async onUnitFieldBlur(field: string) {
    const control = this.validateGeneralForm.get(field);
    if (!control) return;
    const inputValue = control.value;
    if (inputValue == null || inputValue === '') return;

    const numValue = Number(inputValue);
    if (isNaN(numValue)) return;

    // Store ONLY the raw numeric value - NO formatting
    control.setValue(numValue, { emitEvent: false });
  }

  // EXACT copy from run-properties - this is how it should work
  updateDepthFieldsForDisplay(): void {
    const fields = ['MeasuredDepth', 'TVD', 'NSDeparture', 'EWDeparture'];

    fields.forEach(fieldName => {
      this.updateDepthFieldForDisplay(fieldName);
    });
  }

  private updateDepthFieldForDisplay(fieldName: string): void {
    const unitSystem = Number(this.validateGeneralForm.get('UnitSystem')?.value ?? 0);
    const control = this.validateGeneralForm.get(fieldName);
    if (!control) return;

    const rawValue = Number(control.value);
    if (isNaN(rawValue) || rawValue === 0) return; // Skip if no value or zero

    // For well creation, we need to check the current unit system and convert if needed
    // The logic: if switching to Metric, convert feet to meters
    // if switching to English, convert meters to feet
    if (unitSystem === 1) { // Metric - assume current value is in feet, convert to meters
      this._unitsHandlingService.getVariableInfo(rawValue, fieldName, 'English', 'Metric')
        .pipe(takeUntil(this.destroy$))
        .subscribe({
          next: (convertedValue) => {
            control.setValue(Number(convertedValue).toFixed(3), { emitEvent: false });
          },
          error: (error) => { }
        });
    } else { // English - assume current value is in meters, convert to feet
      this._unitsHandlingService.getVariableInfo(rawValue, fieldName, 'Metric', 'English')
        .pipe(takeUntil(this.destroy$))
        .subscribe({
          next: (convertedValue) => {
            control.setValue(Number(convertedValue).toFixed(2), { emitEvent: false });
          },
          error: (error) => { }
        });
    }
  }

  convertValues(currentUnit: number, previousUnit: number): void {
    if (this.isCartesianMapValid && currentUnit !== previousUnit) {
      this.cartesianMap.forEach((value, key) => {
        let convertedValue = value;
        if (
          currentUnit !== MxSCartesianCordsUnitOptions.Metric &&
          previousUnit === MxSCartesianCordsUnitOptions.Metric
        ) {
          // Convert from meters to feet
          convertedValue = value * 3.28084;
        } else if (
          currentUnit === MxSCartesianCordsUnitOptions.Metric &&
          previousUnit !== MxSCartesianCordsUnitOptions.Metric
        ) {
          // Convert from feet to meters
          convertedValue = value / 3.28084;
        }
        this.validateGeneralForm.get(key)?.setValue(convertedValue, { emitEvent: false });
      });
    }
    //this.previousValues['CartesianCordsUnitOption'] = currentUnit;
  }

  populateCartesianMap(): void {
    const northingValue = this.validateGeneralForm.get('Northing')?.value;
    const eastingValue = this.validateGeneralForm.get('Easting')?.value;
    if (this.validCartParam(northingValue)) {
      this.addCartesianKeyValue('Northing', northingValue);
    }
    if (this.validCartParam(eastingValue)) {
      this.addCartesianKeyValue('Easting', eastingValue);
    }
  }

  convertValue(value: number, currentUnit: number, previousUnit: number): void {
    let convertedValue = value;
    if (currentUnit !== previousUnit) {
      if (
        currentUnit !== MxSCartesianCordsUnitOptions.Metric &&
        previousUnit === MxSCartesianCordsUnitOptions.Metric
      ) {
        // Convert from meters to feet
        convertedValue = value * 3.28084;
      } else if (
        currentUnit === MxSCartesianCordsUnitOptions.Metric &&
        previousUnit !== MxSCartesianCordsUnitOptions.Metric
      ) {
        // Convert from feet to meters
        convertedValue = value / 3.28084;
      }
      if (Number.isInteger(convertedValue)) {
        convertedValue = parseFloat(convertedValue.toFixed(3));
      }
    }
    this.validateGeneralForm.get('Northing')?.setValue(convertedValue, { emitEvent: false });
    this.previousValues['CartesianCordsUnitOption'] = currentUnit;
  }

  formatNumber(value: number): number {
    if (Number.isInteger(value)) {
      const floatVal = parseFloat(value.toFixed(3));
      return floatVal;
    }
    return value;
  }

  async onDoubleClick(event: MouseEvent, well: Well, index: number) {
    // Update selected row index
    this.selectedRowIndex = index;

    // Add to dashboard first (using the well parameter directly to ensure correct well is added)
    await this._internalUserCommonService.addWellToDashboard([well]);

    // After successfully adding to dashboard, find the well from internalWellListArr and set as active
    const dashboardWell = this._internalUserCommonService.internalWellListArr.find(w => w.Id === well.Id);

    if (dashboardWell) {
      // Set all wells as inactive first
      this._internalUserCommonService.internalWellListArr.forEach(w => {
        w.isActiveWell = false;
      });

      // Set the double-clicked well as active
      dashboardWell.isActiveWell = true;
      this._internalUserCommonService.selectedWellDataForInternalUser = dashboardWell;
      this._internalUserCommonService.activeWell = true;
      this.selectedWell = [dashboardWell];
    }

    if (this._internalUserCommonService.selectedMultiWellDataForInternalUser !== null) {
      this._internalUserCommonService.selectedMultiWellDataForInternalUser = null;
      this._internalUserCommonService.selectedMultiWellCount = 0;
    }
  }

  /**
   * Opens multiple selected wells by adding them all to the dashboard.
   * Sets the first well as active after all wells are added.
   */
  async openWells() {
    if (this.selectedWell.length === 0) return;

    // Add all selected wells to dashboard
    await this._internalUserCommonService.addWellToDashboard(this.selectedWell);

    // After successfully adding to dashboard, set the first well as active
    const firstWellId = this.selectedWell[0].Id;
    const dashboardWell = this._internalUserCommonService.internalWellListArr.find(w => w.Id === firstWellId);

    if (dashboardWell) {
      // Set all wells as inactive first
      this._internalUserCommonService.internalWellListArr.forEach(w => {
        w.isActiveWell = false;
      });

      // Set the first well as active
      dashboardWell.isActiveWell = true;
      this._internalUserCommonService.selectedWellDataForInternalUser = dashboardWell;
      this._internalUserCommonService.activeWell = true;
      this.selectedWell = [dashboardWell];
    }

    if (this._internalUserCommonService.selectedMultiWellDataForInternalUser !== null) {
      this._internalUserCommonService.selectedMultiWellDataForInternalUser = null;
      this._internalUserCommonService.selectedMultiWellCount = 0;
    }
  }

  // const cachedWellSelectorHeaders = localStorage.getItem('wellSelectorHeaders');
  // if (cachedWellSelectorHeaders) {
  //   this.wellSelectorHeaders = JSON.parse(cachedWellSelectorHeaders);
  //   this.wellSelectorsHeaderTempArr = _.cloneDeep(this.wellSelectorHeaders);
  //   this.wellSelectorsHeaderDefaultArr = _.cloneDeep(this.wellSelectorHeaders);
  //   this.getAvailableHeaders(this.wellSelectorHeaders);
  //   this.isWellHeadersLoadedFromLocalStorage = true;
  // } else {
  //   this._communicationService.getWellSelectorHeaders().subscribe((data: any) => {
  //     localStorage.setItem('wellSelectorHeaders', JSON.stringify(data));
  //     this.wellSelectorHeaders = data;
  //     this.wellSelectorsHeaderTempArr = _.cloneDeep(data);
  //     this.wellSelectorsHeaderDefaultArr = _.cloneDeep(data);
  //     this.getAvailableHeaders(data);
  //     this.isWellHeadersLoadedFromLocalStorage = true;
  //   });
  // }
  // }

  onResize({ width }: NzResizeEvent, FriendlyName: string): void {
    const MIN_COLUMN_WIDTH = 50; // Minimum width in pixels
    
    this._jsonService.wellSelectorHeaders = this._jsonService.wellSelectorHeaders.map(header => {
      if (header.FriendlyName === FriendlyName) {
        // Enforce minimum width constraint, no maximum limit
        const newWidth = Math.max(MIN_COLUMN_WIDTH, width || MIN_COLUMN_WIDTH);
        return { ...header, ColumnWidth: newWidth };
      } else {
        return header;
      }
    });
    
    // Save global settings with updated column widths
    this.saveGlobalSettings();
  }

  /**
   * Save global settings (home page columns, theme, etc.)
   */
  private saveGlobalSettings(): void {
    const email = this._commonService.userInfo?.email;
    if (!email) return;

    const globalSettings: GlobalSettings = {
      email: email,
      theme: localStorage.getItem('selectedTheme') || 'default',
      dashboardView: this._internalUserCommonService.selectedDashboardView || 'Top',
      lockFilter: this.selectedLockFilter,
      rocFilter: this.selectedROCFilter,
      homeColumns: this._jsonService.wellSelectorHeaders.map((header, idx) => ({
        name: header.FriendlyName,
        width: `${header.ColumnWidth}px`,
        visible: header.Visible !== false,
        order: idx   // actual array position = display order
      }))
    };

    this._userStateService.saveGlobalState(email, globalSettings);
  }

  /**
   * Load global settings with retry mechanism (waits for async initialization)
   */
  private loadGlobalSettingsWithRetry(attemptCount: number = 0): void {
    const email = this._commonService.userInfo?.email;
    if (!email) {
      if (attemptCount < 10) {
        setTimeout(() => this.loadGlobalSettingsWithRetry(attemptCount + 1), 100);
      }
      return;
    }

    const globalSettings = this._userStateService.getCachedGlobalSettings();
    if (!globalSettings && attemptCount < 20) {
      setTimeout(() => this.loadGlobalSettingsWithRetry(attemptCount + 1), 100);
      return;
    }

    // Wait for wellSelectorHeaders to be populated before restoring saved column order
    if (this._jsonService.wellSelectorHeaders.length === 0 && attemptCount < 50) {
      setTimeout(() => this.loadGlobalSettingsWithRetry(attemptCount + 1), 100);
      return;
    }

    this.loadGlobalSettings();
  }

  /**
   * Load global settings on component init
   */
  private loadGlobalSettings(): void {
    const email = this._commonService.userInfo?.email;
    if (!email) return;

    const globalSettings = this._userStateService.getCachedGlobalSettings();
    
    if (globalSettings) {
      // Apply theme if saved
      if (globalSettings.theme) {
        localStorage.setItem('selectedTheme', globalSettings.theme);
      }
      
      // Apply dashboard view if saved
      if (globalSettings.dashboardView) {
        this._internalUserCommonService.selectedDashboardView = globalSettings.dashboardView;
      }
      
      if (globalSettings.lockFilter !== undefined && globalSettings.lockFilter !== null) {
        this.selectedLockFilter = globalSettings.lockFilter as LockOptionsEnum;
        this.filterLock.forEach(filter => {
          filter.byDefault = filter.value === this.selectedLockFilter;
        });
        if (this._internalUserCommonService.internalWellListArr.length > 0) {
          this.applyFilters();
        }
      }
      
      if (globalSettings.rocFilter !== undefined && globalSettings.rocFilter !== null) {
        this.selectedROCFilter = globalSettings.rocFilter as MxSROCOptions;
        this.filterROC.forEach(filter => {
          filter.byDefault = filter.value === this.selectedROCFilter;
        });
        if (this._internalUserCommonService.internalWellListArr.length > 0) {
          this.applyFilters();
        }
      }
      // Apply home column widths and ORDER if saved
      if (globalSettings.homeColumns && globalSettings.homeColumns.length > 0) {
        const savedColumns = globalSettings.homeColumns;
        const rebuiltHeaders: any[] = [];

        // Rebuild array in the exact saved order (savedColumns is already sorted by index)
        savedColumns
          .slice()
          .sort((a, b) => (a.order ?? 0) - (b.order ?? 0))
          .forEach(savedCol => {
            const header = this._jsonService.wellSelectorHeaders.find(
              h => h.FriendlyName === savedCol.name
            );
            if (header) {
              rebuiltHeaders.push({
                ...header,
                ColumnWidth: parseInt(savedCol.width || '100'),
                Visible: savedCol.visible !== false,
                IsVisible: savedCol.visible !== false
              });
            }
          });

        // Append any new columns from JSON that weren't in saved settings
        this._jsonService.wellSelectorHeaders.forEach(header => {
          if (!savedColumns.find(col => col.name === header.FriendlyName)) {
            rebuiltHeaders.push(header);
          }
        });

        this._jsonService.wellSelectorHeaders = rebuiltHeaders;
        this._jsonService.wellSelectorsHeaderTempArr = _.cloneDeep(rebuiltHeaders);
        this._jsonService.wellSelectorsHeaderDefaultArr = _.cloneDeep(rebuiltHeaders);

        // Clear conflicting localStorage
        localStorage.removeItem('wellSelectorHeaders');
      }
    }
  }

  selectedWellbgColor(well: any) {
    this._internalUserCommonService.selectedWellDataForInternalUser.BackgroundColorOfSelectedWell =
      well;
  }

  public initAddWellForm() {
    this.isGeoDecimal = false;
    return this.fb.group({
      Id: [],
      Name: ['', [Validators.required]],
      InsiteWellId: [{ value: null, disabled: this.isInputsDisabledForWell }],
      WellType: [0],
      ROC: [0],
      Status: [1],
      JobNumber: [null],
      APINumber: [null],
      Region: [null],
      Country: [],
      District: [null],
      UnitSystem: [0],
      Customer: [null],
      TimeZone: [null],
      Company: [null],
      FieldName: [null],
      Rig: [null],
      Elevation: ['0.00'],
      CartesianCordsUnitOption: [0],
      Northing: ['0.000'],
      Latitude: ['0° 0\' 0.0000" N', [Validators.required]],
      Easting: ['0.000'],
      Longitude: ['0° 0\' 0.0000" E', [Validators.required]],
      ProjectionGridSystem: [{ value: null, disabled: this.isInputsDisabledForWell }],
      ProjectionMethod: [{ value: null, disabled: this.isInputsDisabledForWell }],
      ProjectionReference: [{ value: null, disabled: this.isInputsDisabledForWell }],
      ProjectionDescription: [{ value: null, disabled: this.isInputsDisabledForWell }],
      ProjectionGroup: [{ value: null, disabled: this.isInputsDisabledForWell }],
      ProjectionCentralMeridian: [{ value: 0, disabled: this.isInputsDisabledForWell }],
      GeodeticScaleFactorEnum: [0],
      GeodeticScaleFactorValue: [null],
      OverrideGeodeticScaleFactor: [false],
      MagneticModel: [''], // Will be set dynamically in addNew_Well()
      MagneticCalcDate: [this.dateFormagneticCalc],
      MagDataSource: [{ value: null, disabled: this.isInputsDisabledForWell }],
      MagFieldStrength: ['0'],
      MagDip: ['0.000'],
      NorthReference: [0],
      BTotal: [{ value: 0.0, disabled: this.isInputsDisabledForWell }],
      Dip: [{ value: '0.000', disabled: this.isInputsDisabledForWell }],
      MagneticDeclination: [{ value: '0.000', disabled: this.isInputsDisabledForWell }],
      TotalCorrection: [{ value: '0.000', disabled: this.isInputsDisabledForWell }],
      Declination: ['0.000'],
      GridConvergence: ['0.000'],
      MeasuredDepth: ['0.00'],
      Inclination: ['0.00'],
      Azimuth: ['0.00'],
      TVD: ['0.00'],
      NSDeparture: ['0.00'],
      EWDeparture: ['0.00'],
      tieInDescription: [{ value: 'Survey', disabled: this.isInputsDisabledForWell }],
      GtQcLimit: ['0.0030'],
      BtDipQcLimit: [300],
      BtQcLimit: [225],
      LowAzimuthQcLimit: [0.01],
      DipQcLimit: ['0.250'],
      HighAzimuthQcLimit: [0.02],
      IsEnableStaticQc: [true],
      WgsLatitude: [null],
      WgsLongitude: [null],
      // Manually Added properties for creating well
      // CreatedBy: this._commonService.userInfo.email.toLowerCase(),
      // LastEditedBy: this._commonService.userInfo.email.toLowerCase(),
      Locked: true,
      LockedBy: [
        {
          value: this._commonService.userInfo?.email.toLowerCase(),
          disabled: this.isInputsDisabledForWell,
        },
      ],
      // LockedBy:  this._commonService.userInfo.email.toLowerCase(),
      // CreatedTime : this.currentDate,
      // LastEditedTime : this.currentDate
    });
  }

  public initGridCoordSysForm() {
    this.UpdateHeaderForGridSystem();
    return this.fb.group({
      coordSysGroupOrRegion: ['Undefined'],
      coordSysCentralMeridian: ['0.000'],
      coordSysHemisphere: [''],
      coordSysCountry: [''],
      coordSysZone: [''],
      coordSysDescription: [''],
      coordSysSource: [''],
      coordSysProjection: [''],
      coordSysDatum: [''],
      coordSysEllipsoid: [''],
      coordSysCentralMeridian2: ['0.00'],
      coordSysFalseEasting: ['0.00'],
      coordSysFalseNorthing: ['0.00'],
      coordSysLatitude: ['0° 0\' 0.0000" N'],
      coordSysLongitude: ['0° 0\' 0.0000" E'],
      coordSysScaleReduction: ['0.00000000'],
      coordSysEquatorialRadius: ['0.00'],
      coordSysPolarRadius: ['0.00'],
      coordSysInverse: ['0.00'],
      coordSysEccentricity: ['0.00000000'],
    });
  }

  initMagneticModelForm() {
    return this.fb.group({
      MagneticModelName: ['', [Validators.required]],
      MagneticModelDescription: ['', [Validators.required]],
    });
  }

  // Grid system Tab Start

  onSelectGrid() {
    this._communicationService.getGridCoorSysList()
      .pipe(takeUntil(this.destroy$))
      .subscribe(data => {
      if (data) {
        this.gridCoorSysDataList = data;
        this.gridCoordSysGroupOrRegionList = data.map(item => item.RegionName).sort();
        this.gridCoordSysGroupOrRegionList.unshift('Undefined');
        this.gridCoordSysForm.disable();
        this.gridCoordSysForm.get('coordSysGroupOrRegion').enable();
        this.isUpdatingFromFunction = true;
        
        // Check form's ProjectionGridSystem value (works for both Edit mode and Query Insite)
        const currentGridSystem = this.validateGeneralForm.get('ProjectionGridSystem')?.value;
        if (currentGridSystem && currentGridSystem !== 'Undefined') {
          this.GetZoneDataByProjectionGridSystem(currentGridSystem);
          // Don't call onChangeGroupOrRegion() here - GetZoneDataByProjectionGridSystem() already populated everything
          // gridCoordSysFormBackUp will be saved inside GetZoneDataByProjectionGridSystem after data loads
        } else {
          // For new wells / Undefined - directly reset the form (don't call onChangeGroupOrRegion
          // since isUpdatingFromFunction is true and the form is already in Undefined state)
          this.gridCoordSysFormBackUp = this.gridCoordSysForm.value;
        }
        
        this.isUpdatingFromFunction = false;
      }
    });

    this.isCentralMeridianInvalid = false;
    this.centralMeridianErrorMessage = '';
    this.isSelectGridModalVisible = true;
  }

  onChangeGroupOrRegion(selectedGroup: any) {
    // Skip if we're programmatically updating the form (prevents setValue from triggering this)
    if (this.isUpdatingFromFunction) {
      return;
    }
    
    // Clear any pending Central Meridian timeout from a previous UTM selection
    clearTimeout(this.centralMeridianChangeTimeout);
    
    // Reset CM validation when region changes
    this.isCentralMeridianInvalid = false;
    this.centralMeridianErrorMessage = '';

    // Reset Central Meridian to 0 when switching groups to prevent carry-over
    this.gridCoordSysForm.get('coordSysCentralMeridian')?.setValue('0.000');

    if (selectedGroup == undefined || selectedGroup == 'Undefined') {
      this.gridCoordSysForm = this.initGridCoordSysForm();
      this.gridCoordSysForm.disable();
      this.gridCoordSysForm.get('coordSysGroupOrRegion').enable();
      
      // Update newCoordSys when Undefined is selected
      this.UpdateHeaderForGridSystem('Undefined', '');
      return; // Exit early, no need to process further
    }

    this._internalUserCommonService.coordSysGroup = [];
    this._internalUserCommonService.coordSysGroup.push(selectedGroup);
    this.selectedRegion = this.gridCoorSysDataList.find(
      group => group.RegionName === selectedGroup
    );
    if (this.selectedRegion) {
      this.coordSysLocationNameList = this.selectedRegion?.Locations.map(
        location => location.LocationName
      ).sort();
      this.selectedLocation = this.selectedRegion.Locations?.find(
        location => location.LocationName === this.coordSysLocationNameList[0]
      );
      if (this.coordSysLocationNameList.length > 0) {
        this.gridCoordSysForm.get('coordSysCountry').enable();
        // User Defined regions have locations (ellipsoids) but Zone must stay disabled (WPF type 3)
        if (selectedGroup.startsWith('User Defined')) {
          this.gridCoordSysForm.get('coordSysZone').disable();
          this.gridCoordSysForm.get('coordSysHemisphere').disable();
        } else {
          this.gridCoordSysForm.get('coordSysZone').enable();
        }
        this.isUpdatingFromFunction = true;
        this.UpdateCountry(this.coordSysLocationNameList[0]);
        this.isUpdatingFromFunction = false;
        this.GetZoneData();
      } else {
        this.gridCoordSysForm.controls['coordSysCountry'].setValue(null);
        this.gridCoordSysForm.controls['coordSysZone'].setValue(null);
        this.gridCoordSysForm.get('coordSysCountry').disable();
        this.gridCoordSysForm.get('coordSysZone').disable();
        this.gridCoordSysForm.get('coordSysCentralMeridian').enable();
        if (selectedGroup == 'Standard UTM') {
          this.gridCoordSysForm.get('coordSysHemisphere').enable();
          this.gridCoordSysForm.controls['coordSysHemisphere'].setValue(
            this.gridCoordSysHemisphereList[0]
          );
          this.gridCoordSysForm.controls['coordSysCentralMeridian'].setValue(3.0);
        }
        if (selectedGroup == 'UTM-NAD83' || selectedGroup == 'UTM-NAD27') {
          this.gridCoordSysForm.get('coordSysHemisphere').disable();
          this.gridCoordSysForm.controls['coordSysHemisphere'].setValue('');
          this.gridCoordSysForm.controls['coordSysCentralMeridian'].setValue(0);
        }
        if (
          selectedGroup == 'Standard UTM' ||
          selectedGroup == 'UTM-NAD83' ||
          selectedGroup == 'UTM-NAD27'
        ) {
          this.onChangeCentralMeridian();
        }
        this.coordSysZoneList = [];
      }
    }
  }
  onChangeHemisphere(): void {
    if (this.isUpdatingFromFunction) return;
    const region = this.gridCoordSysForm.get('coordSysGroupOrRegion')?.value;
    const cmValue = parseFloat(this.gridCoordSysForm.get('coordSysCentralMeridian')?.value);
    if (!isNaN(cmValue)) {
      clearTimeout(this.centralMeridianChangeTimeout);
      const zoneId = this.getUTMCoordinateSystemString(
        region,
        cmValue,
        this.gridCoordSysForm.get('coordSysHemisphere')?.value === 'Southern'
      );
      this.selectedZone = new Zone(zoneId);
      this.GetZoneData();
    }
  }

  onChangeCentralMeridian(): void {
    const region = this.gridCoordSysForm.get('coordSysGroupOrRegion')?.value;
    const cmValue = parseFloat(this.gridCoordSysForm.get('coordSysCentralMeridian')?.value);
    this.validateCentralMeridian(region, cmValue);

    clearTimeout(this.centralMeridianChangeTimeout);
    // Only fetch zone data if the CM value is a valid number
    if (!isNaN(cmValue)) {
      // User Defined regions don't use UTM zone calculation — just re-fetch with new CM
      if (region && region.startsWith('User Defined')) {
        this.centralMeridianChangeTimeout = setTimeout(() => {
          this.GetZoneData();
        }, 1000);
        return;
      }
      this.centralMeridianChangeTimeout = setTimeout(() => {
        const zoneId = this.getUTMCoordinateSystemString(
          region,
          cmValue,
          this.gridCoordSysForm.get('coordSysHemisphere')?.value === 'Southern'
        );
        this.selectedZone = new Zone(zoneId);
        this.GetZoneData();
      }, 1000);
    }
  }

  private validateCentralMeridian(region: string, centralMeridian: number): void {
    const regionUpper = (region || '').toUpperCase();
    if (regionUpper === 'UTM-NAD27' || regionUpper === 'UTM-NAD83') {
      const MIN_CM = 195;
      const MAX_CM = 309;
      if (isNaN(centralMeridian) || centralMeridian < MIN_CM || centralMeridian > MAX_CM) {
        this.isCentralMeridianInvalid = true;
        this.centralMeridianErrorMessage = 'Legal CM range is 195 to 309';
        return;
      }
    }
    this.isCentralMeridianInvalid = false;
    this.centralMeridianErrorMessage = '';
  }

  private getUTMCoordinateSystemString(
    region: string,
    centralMeridian: number,
    hemisphereSouthern: boolean
  ): string {
    // This function should only be called for UTM regions
    if (region && region.startsWith('User Defined')) {
      return this.selectedZone?.ID || '';
    }

    let coordSys = this.verifyCentralMeridian(region, centralMeridian);
    const parsedCentralMeridian = parseFloat(coordSys);
    if (!isNaN(parsedCentralMeridian)) {
      centralMeridian = parsedCentralMeridian;
      let cm = Math.floor((centralMeridian + 186) / 6) + -60 * (centralMeridian >= 180 ? 1 : 0);

      if (region === 'UTM-NAD83') {
        coordSys = 'UTM83-' + cm.toString();
      } else if (region === 'UTM-NAD27') {
        coordSys = 'UTM27-' + cm.toString();
      } else {
        coordSys = 'UTM-' + cm.toString() + (hemisphereSouthern ? 'S' : 'N');
      }
    }

    return coordSys;
  }

  private verifyCentralMeridian(region: string, centralMeridian: number): string {
    if (
      region == 'Standard UTM' ||
      region == 'UTM-NAD83' ||
      region == 'UTM-NAD27' ||
      region == 'User Defined - Northern Hemisphere' ||
      region === 'User Defined - Southern Hemisphere'
    ) {
      centralMeridian = this.limit360(centralMeridian);
      if (region == 'Standard UTM' || region == 'UTM-NAD83' || region == 'UTM-NAD27') {
        return this.standardizeCentralMeridian(centralMeridian).toFixed(3);
      }
    }
    return Number(centralMeridian).toFixed(3);
  }

  private limit360(angle: number): number {
    if (angle !== Number.MIN_VALUE && angle !== Number.MAX_VALUE) {
      while (angle < 0.0) {
        angle += 360.0;
      }
      while (angle >= 360.0) {
        angle -= 360.0;
      }
    }
    return angle;
  }

  private standardizeCentralMeridian(centralMeridian: number): number {
    return Math.floor(centralMeridian / 6) * 6 + 3;
  }

  private UpdateCountry(defaultCountry: string) {
    this.selectedLocation = this.selectedRegion?.Locations?.find(
      location => location.LocationName === defaultCountry
    );
    if (this.selectedLocation) {
      this.coordSysZoneList = this.selectedLocation?.Zones.map(zone => zone.ZoneName).sort();
      this.gridCoordSysForm.controls['coordSysCountry'].setValue(defaultCountry);
      this._internalUserCommonService.coordSysCountry = [];
      this._internalUserCommonService.coordSysCountry.push(defaultCountry);
      this.UpdateZone(this.coordSysZoneList[0]);
    }
  }

  private UpdateZone(defaultZone: string) {
    this.selectedZone = this.selectedLocation?.Zones.find(zone => zone.ZoneName === defaultZone);
    if (this.coordSysZoneList.length > 0) {
      this.gridCoordSysForm.controls['coordSysZone'].setValue(defaultZone);
      this._internalUserCommonService.coordSysZone = [];
      this._internalUserCommonService.coordSysZone.push(defaultZone);
    }
  }
  onChangeCountry(selectedCountry: any) {
    if (this.isUpdatingFromFunction) {
      return;
    }
    this.selectedLocation = this.selectedRegion?.Locations?.find(
      location => location.LocationName === selectedCountry
    );
    if (this.selectedLocation) {
      this._internalUserCommonService.coordSysCountry = [selectedCountry];
      this.coordSysZoneList = this.selectedLocation?.Zones.map(zone => zone.ZoneName).sort();
      this.UpdateZone(this.coordSysZoneList[0]);
      this.GetZoneData();
    }
  }

  onChangeZone(selectedZone: any) {
    this.selectedZone = this.selectedLocation?.Zones.find(zone => zone.ZoneName === selectedZone);
    if (this.coordSysZoneList.length > 0 && !this.isUpdatingFromFunction) {
      this.GetZoneData();
    }
  }

  private GetZoneData() {
    let zoneId = this.selectedZone?.ID;
    if (zoneId) {
      if (zoneId.startsWith('UD:') && zoneId.split(':').length <= 2) {
        // Normalize CM to 0-360 range and format with 3 decimals (WPF behavior)
        const rawCm = parseFloat(this.gridCoordSysForm.get('coordSysCentralMeridian').value);
        const normalizedCm = isNaN(rawCm) ? 0 : ((rawCm % 360) + 360) % 360;
        zoneId += `:${normalizedCm.toFixed(3)}`;
      }
      // Increment generation to ignore stale responses from previous calls
      const currentGeneration = ++this.zoneDataRequestGeneration;
      this._communicationService.getCoordSysData(zoneId)
        .pipe(takeUntil(this.destroy$))
        .subscribe((data: ResultObject) => {
        // Ignore stale responses - only process if this is the latest request
        if (currentGeneration !== this.zoneDataRequestGeneration) {
          return;
        }
        if (data.Success) {
          let gridCoordSystem: GridCoordSystem = data?.Data;
          this.isUpdatingFromFunction = true;
          this.labelLocation = gridCoordSystem.LabelLocation;
          FormMapper.MapGridCoordSystemToForm(gridCoordSystem, this.gridCoordSysForm);
          this.updateFormControlsState(gridCoordSystem);
          
          // WPF parity: NAD regions must show blank hemisphere (API may return "Northern")
          const currentRegion = this.gridCoordSysForm.get('coordSysGroupOrRegion')?.value;
          if (currentRegion === 'UTM-NAD27' || currentRegion === 'UTM-NAD83') {
            this.gridCoordSysForm.get('coordSysHemisphere')?.setValue('');
            this.gridCoordSysForm.get('coordSysHemisphere')?.disable();
          }
          
          // Re-enable Country/Zone if the current region has locations,
          // but respect the API's ZoneEnable flag (User Defined type 3 disables Zone)
          if (this.coordSysLocationNameList && this.coordSysLocationNameList.length > 0) {
            if (gridCoordSystem.LocationEnable) {
              this.gridCoordSysForm.get('coordSysCountry')?.enable();
            }
            if (gridCoordSystem.ZoneEnable) {
              this.gridCoordSysForm.get('coordSysZone')?.enable();
            }
          }
          
          this.UpdateHeaderForGridSystem(zoneId, gridCoordSystem.GridTitle);
          this._internalUserCommonService.zoneData = gridCoordSystem;

          // Assign ScaleReduction to well's GeodeticScaleFactorValue if not overridden
          if (!this.validateGeneralForm.get('OverrideGeodeticScaleFactor')?.value && gridCoordSystem.ScaleReduction != null) {
            this.validateGeneralForm.get('GeodeticScaleFactorValue')?.setValue(gridCoordSystem.ScaleReduction);
            // Also update selectedWellData if we're editing
            if (this.selectedWellData && this.selectedWellData.length > 0) {
              this.selectedWellData[0].GeodeticScaleFactorValue = gridCoordSystem.ScaleReduction;
            }
          }

          // Convert Grid Coordinate fields if unit system is Metric
          const unitSystem = Number(this.validateGeneralForm.get('UnitSystem')?.value ?? 0);
          if (unitSystem === 1) {
            this.convertGridCoordFieldsToMetric();
          }
          this.isUpdatingFromFunction = false;
        }
      });
    }
  }

  // Convert Grid Coordinate fields from feet (API) to meters for display
  private convertGridCoordFieldsToMetric(): void {
    const gridFields = ['coordSysFalseEasting', 'coordSysFalseNorthing', 'coordSysEquatorialRadius', 'coordSysPolarRadius'];

    gridFields.forEach(fieldName => {
      const control = this.gridCoordSysForm.get(fieldName);
      if (!control) return;

      const feetValue = Number(control.value);
      if (isNaN(feetValue) || feetValue === 0) return;

      this._unitsHandlingService.getVariableInfo(feetValue, fieldName, 'English', 'Metric')
        .pipe(takeUntil(this.destroy$))
        .subscribe({
          next: (metersValue) => {
            control.setValue(Number(metersValue).toFixed(2), { emitEvent: false });
          },
          error: (error) => {
            console.error(`Error converting ${fieldName}:`, error);
          }
        });
    });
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

  /**
   * Updates projection fields on Location tab with correct zone data from API.
   * Called after Query Insite to replace potentially wrong projection data with correct values.
   * @param projectionGridSystem - Original zone ID from Query Insite (e.g., "AZ83-CIF")
   */
  private updateProjectionFieldsWithCorrectZoneData(projectionGridSystem: string): void {
    // Resolve zone variant to canonical zone ID
    const resolvedZoneId = this.resolveZoneVariant(projectionGridSystem);
    
    // Fetch correct zone data from API
    this._communicationService.getCoordSysData(resolvedZoneId)
      .pipe(takeUntil(this.destroy$))
      .subscribe((response: ResultObject) => {
      if (response.Success) {
        const gridCoordSystem: GridCoordSystem = response?.Data;

        // Update Location tab projection fields with CORRECT data
        this.validateGeneralForm.get('ProjectionDescription')?.setValue(gridCoordSystem.Description);
        this.validateGeneralForm.get('ProjectionMethod')?.setValue(gridCoordSystem.Projection);
        this.validateGeneralForm.get('ProjectionReference')?.setValue(gridCoordSystem.Datum);
        this.validateGeneralForm.get('ProjectionGroup')?.setValue(gridCoordSystem.Source);
        // Use raw central meridian value (0-360 range) to match WPF behavior
        const cm = gridCoordSystem.CentralMeridian ? parseFloat(gridCoordSystem.CentralMeridian.toString()) : 0;
        this.validateGeneralForm.get('ProjectionCentralMeridian')?.setValue(cm.toFixed(3));
        
        // Update gridCoordSysForm as well (used when modal opens)
        this.gridCoordSysForm.get('coordSysDescription')?.setValue(gridCoordSystem.Description);
        this.gridCoordSysForm.get('coordSysProjection')?.setValue(gridCoordSystem.Projection);
        this.gridCoordSysForm.get('coordSysSource')?.setValue(gridCoordSystem.Source);
        this.gridCoordSysForm.get('coordSysCentralMeridian')?.setValue(cm.toFixed(3));
        
        // Store old coord sys for confirmation popup
        this.oldCoordSys = projectionGridSystem;
        
        // Refresh coordinate display now that ProjectionDescription is set correctly.
        // This handles the case where the initial setTimeout(300ms) ran before this
        // HTTP response arrived — display values are now recalculated with the correct unit.
        this.updateCoordinateFieldsForDisplay();
      }
    });
  }

  // Fetch zone data based on ProjectionGridSystem from well data
  private GetZoneDataByProjectionGridSystem(projectionGridSystem: string) {
    if (!projectionGridSystem) {
      return;
    }

    // Resolve zone variant to canonical zone ID (e.g., "AZ83-CIF" → "SS:IGN-LSA")
    const resolvedZoneId = this.resolveZoneVariant(projectionGridSystem);

    // Store ORIGINAL value for confirmation popup comparison
    this.oldCoordSys = projectionGridSystem;

    let zoneId = resolvedZoneId;
    if (zoneId.startsWith('UD:')) {
      // Only append CM if not already present (well stores "UD:AIRY1830:264.000")
      if (zoneId.split(':').length <= 2) {
        zoneId += `:${this.gridCoordSysForm.get('coordSysCentralMeridian').value}`;
      }
    }

    this._communicationService.getCoordSysData(zoneId)
      .pipe(takeUntil(this.destroy$))
      .subscribe((data: ResultObject) => {
      if (data.Success) {
        let gridCoordSystem: GridCoordSystem = data?.Data;
        
        this.isUpdatingFromFunction = true;
        this.labelLocation = gridCoordSystem.LabelLocation;

        FormMapper.MapGridCoordSystemToForm(gridCoordSystem, this.gridCoordSysForm);
        this.updateFormControlsState(gridCoordSystem);
        this.UpdateHeaderForGridSystem(zoneId, gridCoordSystem.GridTitle);
        this._internalUserCommonService.zoneData = gridCoordSystem;

        // Format Central Meridian to 3 decimal places
        const cmValue = this.gridCoordSysForm.get('coordSysCentralMeridian')?.value;
        if (cmValue != null) {
          this.gridCoordSysForm.get('coordSysCentralMeridian')?.setValue(
            parseFloat(cmValue).toFixed(3)
          );
        }

        // Convert grid fields if unit system is metric (zone data from API is always in feet)
        const unitSystem = Number(this.validateGeneralForm.get('UnitSystem')?.value ?? 0);
        if (unitSystem === 1) {
          this.convertGridCoordFieldsToMetric();
        }

        // Populate the form dropdowns using RESOLVED zone ID for JSON lookup
        this.populateFormDropdownsFromProjectionGridSystem(resolvedZoneId);
        
        // After populating dropdowns, re-apply CM for UTM zones
        // (MapGridCoordSystemToForm normalized CM when region was still 'Undefined')
        const regionAfterPopulate = this.gridCoordSysForm.get('coordSysGroupOrRegion')?.value;
        if (regionAfterPopulate === 'Standard UTM' || regionAfterPopulate === 'UTM-NAD83' || regionAfterPopulate === 'UTM-NAD27') {
          const rawCM = gridCoordSystem.CentralMeridian ? parseFloat(gridCoordSystem.CentralMeridian.toString()) : 0;
          this.gridCoordSysForm.get('coordSysCentralMeridian')?.setValue(rawCM.toFixed(3));
        }
        
        // Clear any validation errors that may have been set by race conditions
        // (onChangeGroupOrRegion can fire asynchronously during form population)
        this.isCentralMeridianInvalid = false;
        this.centralMeridianErrorMessage = '';
        
        this.isUpdatingFromFunction = false;
        
        // Save form backup AFTER data is fully loaded (not before async response)
        // Use setTimeout to capture the final state after nz-select re-applies values
        setTimeout(() => {
          this.gridCoordSysFormBackUp = this.gridCoordSysForm.value;
        });
      }
    });
  }

  // Populate form dropdowns by finding matching region, location, and zone
  // Uses the service's centralized method to find zone details
  private populateFormDropdownsFromProjectionGridSystem(projectionGridSystem: string) {
    if (!this.gridCoorSysDataList || this.gridCoorSysDataList.length === 0) return;

    // Special handling for UTM zones that don't exist in GridCoordSystemList.json
    // Pattern 1: UTM-##N or UTM-##S (Standard UTM)
    const utmPattern = /^UTM-(\d{1,2})([NS])$/i;
    const utmMatch = projectionGridSystem.match(utmPattern);
    
    // Pattern 2: UTM27-## (UTM-NAD27) or UTM83-## (UTM-NAD83)
    const utmNadPattern = /^UTM(27|83)-(\d{1,2})$/i;
    const utmNadMatch = projectionGridSystem.match(utmNadPattern);
    
    if (utmMatch) {
      const zoneNumber = parseInt(utmMatch[1]);
      const hemisphere = utmMatch[2].toUpperCase() === 'N' ? 'Northern' : 'Southern';
      
      // Find "Standard UTM" region
      const standardUtmRegion = this.gridCoorSysDataList.find(r => r.RegionName === 'Standard UTM');
      if (standardUtmRegion) {
        this.gridCoordSysForm.get('coordSysGroupOrRegion')?.setValue('Standard UTM');
        this.selectedRegion = standardUtmRegion;
        
        // UTM regions have no locations/zones, only CM and Hemisphere
        this.coordSysLocationNameList = [];
        this.coordSysZoneList = [];
        this.gridCoordSysForm.get('coordSysCountry')?.setValue(null);
        this.gridCoordSysForm.get('coordSysZone')?.setValue(null);
        this.gridCoordSysForm.get('coordSysCountry')?.disable();
        this.gridCoordSysForm.get('coordSysZone')?.disable();
        
        // Set hemisphere
        this.gridCoordSysForm.get('coordSysHemisphere')?.setValue(hemisphere);
        this.gridCoordSysForm.get('coordSysHemisphere')?.enable();
        this.gridCoordSysForm.get('coordSysCentralMeridian')?.enable();
        
        return; // Early return, skip JSON search
      }
    } else if (utmNadMatch) {
      const nadVersion = utmNadMatch[1]; // '27' or '83'
      const zoneNumber = parseInt(utmNadMatch[2]);
      const regionName = nadVersion === '27' ? 'UTM-NAD27' : 'UTM-NAD83';
      
      // Find the appropriate NAD region
      const nadRegion = this.gridCoorSysDataList.find(r => r.RegionName === regionName);
      if (nadRegion) {
        this.gridCoordSysForm.get('coordSysGroupOrRegion')?.setValue(regionName);
        this.selectedRegion = nadRegion;
        
        // NAD regions have no locations/zones, only CM (no hemisphere)
        this.coordSysLocationNameList = [];
        this.coordSysZoneList = [];
        this.gridCoordSysForm.get('coordSysCountry')?.setValue(null);
        this.gridCoordSysForm.get('coordSysZone')?.setValue(null);
        this.gridCoordSysForm.get('coordSysCountry')?.disable();
        this.gridCoordSysForm.get('coordSysZone')?.disable();
        this.gridCoordSysForm.get('coordSysHemisphere')?.setValue('');
        this.gridCoordSysForm.get('coordSysHemisphere')?.disable();
        this.gridCoordSysForm.get('coordSysCentralMeridian')?.enable();
        
        return; // Early return, skip JSON search
      }
    }

    // Use the service's centralized method to find zone details
    // Pass stored country name as hint to disambiguate duplicate zone IDs
    const preferredLocation = this._internalUserCommonService.coordSysCountry?.[0];
    const zoneDetails = this._internalUserCommonService.findZoneDetailsInGridList(
      projectionGridSystem,
      this.gridCoorSysDataList,
      preferredLocation
    );

    if (zoneDetails) {
      const { region, location, zone } = zoneDetails;

      // Flag should already be set by caller, populate the form with found values
      this.gridCoordSysForm.get('coordSysGroupOrRegion')?.setValue(region.RegionName);
      this.selectedRegion = region;

      // UTM regions (UTM-NAD27, UTM-NAD83, Standard UTM) have no Locations — only a
      // Central Meridian / Hemisphere.  findZoneDetailsInGridList returns location as
      // an empty string '' for these regions, so we must guard against that.
      if (location && typeof location === 'object' && region.Locations?.length > 0) {
        this.coordSysLocationNameList = region.Locations.map(loc => loc.LocationName).sort();

        this.gridCoordSysForm.get('coordSysCountry')?.setValue(location.LocationName);
        this.selectedLocation = location;
        this._internalUserCommonService.coordSysCountry = [location.LocationName];
        this.coordSysZoneList = location.Zones.map(z => z.ZoneName).sort();

        this.gridCoordSysForm.get('coordSysZone')?.setValue(zone.ZoneName);
        this.selectedZone = zone;

        // Enable the appropriate form controls, respecting API's ZoneEnable flag
        this.gridCoordSysForm.get('coordSysCountry')?.enable();
        if (this._internalUserCommonService.zoneData?.ZoneEnable !== false) {
          this.gridCoordSysForm.get('coordSysZone')?.enable();
        }

        // nz-select may internally reset to first option when options list changes
        // and control is re-enabled. Re-apply correct values after Angular renders.
        const correctCountry = location.LocationName;
        const correctZone = zone.ZoneName;
        setTimeout(() => {
          this.isUpdatingFromFunction = true;
          this.gridCoordSysForm.get('coordSysCountry')?.setValue(correctCountry);
          this.gridCoordSysForm.get('coordSysZone')?.setValue(correctZone);
          this.isUpdatingFromFunction = false;
        });
      } else {
        // UTM-type region with no locations — disable location/zone dropdowns
        this.coordSysLocationNameList = [];
        this.coordSysZoneList = [];
        this.gridCoordSysForm.get('coordSysCountry')?.setValue(null);
        this.gridCoordSysForm.get('coordSysZone')?.setValue(null);
        this.gridCoordSysForm.get('coordSysCountry')?.disable();
        this.gridCoordSysForm.get('coordSysZone')?.disable();
      }
    }
  }

  private updateFormControlsState(gridCoordSystem: GridCoordSystem) {
    const controlMappings = [
      { property: 'CenMeridianEnable', controlName: 'coordSysCentralMeridian' },
      { property: 'HemiEnable', controlName: 'coordSysHemisphere' },
      { property: 'LocationEnable', controlName: 'coordSysCountry' },
      { property: 'ZoneEnable', controlName: 'coordSysZone' },
    ];

    for (const mapping of controlMappings) {
      const control = this.gridCoordSysForm.get(mapping.controlName);
      if (gridCoordSystem[mapping.property]) {
        control.enable();
      } else {
        control.disable();
      }
    }
  }

  private UpdateHeaderForGridSystem(newValue: string = '', gridTitle: string = '') {
    if (newValue === '' || newValue === 'Undefined') {
      this.headerForGridSystem = 'Grid Coordinate System: Undefined';
      this.newCoordSys = 'Undefined';
    } else {
      this.headerForGridSystem = gridTitle;
      this.newCoordSys = newValue;
    }
  }

  onSelectGridhandleCancel() {
    this.isSelectGridModalVisible = false;
    this.isCentralMeridianInvalid = false;
    this.centralMeridianErrorMessage = '';
    // Restore grid form to the state it was in when the modal was opened
    if (this.gridCoordSysFormBackUp) {
      this.gridCoordSysForm.patchValue(this.gridCoordSysFormBackUp);
    }
    // Revert newCoordSys back to oldCoordSys since user cancelled
    this.newCoordSys = this.oldCoordSys;
  }

  async onSelectGridhandleOk() {
    this.isSelectGridModalVisible = false;
    this.isCentralMeridianInvalid = false;
    this.centralMeridianErrorMessage = '';
    
    if (!this.newCoordSys) {
      return;
    }
    // Check if grid system changed - show popup for ANY change (including to/from Undefined)
    if (this.oldCoordSys != this.newCoordSys) {
      const content =
        `You have changed the coordinate system from ${this.oldCoordSys} to ${this.newCoordSys}.<br/>` +
        `Do you wish to preserve the Cartesian coordinates or the Geographic coordinates?<br/><br/>` +
        `Click "Yes" to preserve the Cartesian coordinates.<br/>` +
        `Click "No" to preserve the Geographic coordinates.<br/>` +
        `Click "Cancel" to revert to the ${this.oldCoordSys} coordinate system.`;
      const confirmStatus = await this.getUserConfirmStatusForGridSystem(
        'MaxSurvey',
        content
      ).toPromise();
      if (confirmStatus == 'Yes' || confirmStatus == 'No') {
        // Handle "Undefined" selection - clear all projection fields and reset coordinates
        if (this.newCoordSys === '' || this.newCoordSys === 'Undefined') {
          // Update validateGeneralForm (main well form)
          this.validateGeneralForm.controls['ProjectionGridSystem'].setValue('Undefined');
          this.validateGeneralForm.controls['ProjectionMethod'].setValue('');
          this.validateGeneralForm.controls['ProjectionReference'].setValue('');
          this.validateGeneralForm.controls['ProjectionDescription'].setValue('');
          this.validateGeneralForm.controls['ProjectionGroup'].setValue('');
          this.validateGeneralForm.controls['ProjectionCentralMeridian'].setValue('0.000');
          this.validateGeneralForm.controls['GeodeticScaleFactorValue'].setValue(1.0);
          
          // Reset coordinates to zero
          this.validateGeneralForm.controls['Latitude'].setValue('0° 0\' 0.000000" N');
          this.validateGeneralForm.controls['Longitude'].setValue('0° 0\' 0.000000" E');
          this.validateGeneralForm.controls['Northing'].setValue(0);
          this.validateGeneralForm.controls['Easting'].setValue(0);
          this.validateGeneralForm.controls['WgsLatitude'].setValue(null);
          this.validateGeneralForm.controls['WgsLongitude'].setValue(null);
          
          // Update selectedWellData if in edit mode
          if (this.selectedWellData && this.selectedWellData.length > 0) {
            this.selectedWellData[0].ProjectionGridSystem = null;
            this.selectedWellData[0].ProjectionMethod = null;
            this.selectedWellData[0].ProjectionReference = null;
            this.selectedWellData[0].ProjectionDescription = null;
            this.selectedWellData[0].ProjectionGroup = null;
            this.selectedWellData[0].ProjectionCentralMeridian = 0;
            this.selectedWellData[0].GeodeticScaleFactorValue = 1.0;
            this.selectedWellData[0].Latitude = 0;
            this.selectedWellData[0].Longitude = 0;
            this.selectedWellData[0].Northing = 0;
            this.selectedWellData[0].Easting = 0;
            this.selectedWellData[0].WgsLatitude = null;
            this.selectedWellData[0].WgsLongitude = null;
          }
          
          // Clear internalUserCommonService zoneData
          if (this._internalUserCommonService.zoneData) {
            this._internalUserCommonService.zoneData = null;
          }
          
          this.oldCoordSys = 'Undefined';
          return;
        }

        // Capture the unit string BEFORE updating projection data so we convert
        // the user-entered display values from the OLD grid system's unit (the unit
        // that was visible when they typed the value), not the NEW one.
        const oldUnitString = this.getAddonAfterValue();

        // Normal grid system change - convert coordinates
        this.updateProjectionData();
        
        let coordinates = new Coordinates();
        coordinates.ProjectionGridSystem = this.newCoordSys;

        if (confirmStatus == 'Yes') {
          // Get display values (what user actually entered) and convert to metric
          // using the OLD unit (the unit shown when the user entered them).
          const northingMetric = FormatHelper.convertCoordinateMapToMetric(oldUnitString, this.northingDisplayValue);
          const eastingMetric = FormatHelper.convertCoordinateMapToMetric(oldUnitString, this.eastingDisplayValue);
          
          coordinates.CoordinateType = MxSCoordinateType.Cartesian;
          coordinates.Northing = northingMetric;
          coordinates.Easting = eastingMetric;
          
          coordinates = await this.getCoordinatesData(coordinates);
          
          this.validateGeneralForm.controls['Latitude'].setValue(
            FormatHelper.ParseGeoLatitudeToString(coordinates.Latitude)
          );
          this.validateGeneralForm.controls['Longitude'].setValue(
            FormatHelper.ParseGeoLongitudeToString(coordinates.Longitude)
          );
          
          // Store WGS coordinates from API response (datum transform to WGS84)
          this.validateGeneralForm.controls['WgsLatitude'].setValue(coordinates.WgsLatitude);
          this.validateGeneralForm.controls['WgsLongitude'].setValue(coordinates.WgsLongitude);
          
          // PRESERVE Cartesian coordinates - restore the metric values we sent
          this.validateGeneralForm.controls['Northing'].setValue(northingMetric, { emitEvent: false });
          this.validateGeneralForm.controls['Easting'].setValue(eastingMetric, { emitEvent: false });
          
          this.updateCoordinateFieldsForDisplay();
          
          // Update previous values to match current values
          this.previousValues['NorthingDisplayValue'] = this.northingDisplayValue;
          this.previousValues['EastingDisplayValue'] = this.eastingDisplayValue;
          this.previousValues['Latitude'] = this.validateGeneralForm.controls['Latitude'].value;
          this.previousValues['Longitude'] = this.validateGeneralForm.controls['Longitude'].value;
          
          this.oldCoordSys = this.newCoordSys;
        } else {
          coordinates.CoordinateType = MxSCoordinateType.Geographic;
          coordinates.Latitude = FormatHelper.ParseGeoLatitudeToDouble(
            this.validateGeneralForm.controls['Latitude'].value
          );
          coordinates.Longitude = FormatHelper.ParseGeoLongitudeToDouble(
            this.validateGeneralForm.controls['Longitude'].value
          );
          
          coordinates = await this.getCoordinatesData(coordinates);
          
          this.validateGeneralForm.controls['Northing'].setValue(coordinates.Northing);
          this.validateGeneralForm.controls['Easting'].setValue(coordinates.Easting);
          
          // Store WGS coordinates from API response (datum transform to WGS84)
          this.validateGeneralForm.controls['WgsLatitude'].setValue(coordinates.WgsLatitude);
          this.validateGeneralForm.controls['WgsLongitude'].setValue(coordinates.WgsLongitude);
          
          this.updateCoordinateFieldsForDisplay();
          
          // Update previous values to match current values
          this.previousValues['NorthingDisplayValue'] = this.northingDisplayValue;
          this.previousValues['EastingDisplayValue'] = this.eastingDisplayValue;
          this.previousValues['Latitude'] = this.validateGeneralForm.controls['Latitude'].value;
          this.previousValues['Longitude'] = this.validateGeneralForm.controls['Longitude'].value;
          
          this.oldCoordSys = this.newCoordSys;
        }
      } else if (confirmStatus == 'Cancel') {
        this.gridCoordSysForm.patchValue(this.gridCoordSysFormBackUp);
        // Revert newCoordSys back to oldCoordSys since user cancelled
        this.newCoordSys = this.oldCoordSys;
        // Restore the header to show old grid system
        this.UpdateHeaderForGridSystem(this.oldCoordSys, this.headerForGridSystem || `Grid Coordinate System: ${this.oldCoordSys}`);
      }
    } else {
    }
  }

  async getCoordinatesData(coordinates: Coordinates): Promise<Coordinates> {
    const result: any = await this._communicationService
      .getCoordinatesData(coordinates)
      .toPromise();
    if (result.Success) {
      return result.Data;
    }
  }

  private updateProjectionData() {
    this.validateGeneralForm.controls['ProjectionGridSystem'].setValue(this.newCoordSys);
    this.validateGeneralForm.controls['ProjectionMethod'].setValue(
      this.gridCoordSysForm.get('coordSysProjection').value
    );
    this.validateGeneralForm.controls['ProjectionReference'].setValue(this._internalUserCommonService.zoneData.Datum);
    this.validateGeneralForm.controls['ProjectionDescription'].setValue(
      this.gridCoordSysForm.get('coordSysDescription').value
    );
    this.validateGeneralForm.controls['ProjectionGroup'].setValue(
      this.gridCoordSysForm.get('coordSysSource').value
    );
    this.validateGeneralForm.controls['ProjectionCentralMeridian'].setValue(
      this.gridCoordSysForm.get('coordSysCentralMeridian2').value
    );
    
    // Set GeodeticScaleFactorValue from ScaleReduction if not overridden
    if (!this.validateGeneralForm.controls['OverrideGeodeticScaleFactor'].value) {
      this.validateGeneralForm.controls['GeodeticScaleFactorValue'].setValue(
        this._internalUserCommonService.zoneData.ScaleReduction
      );
    }
  }

  // Grid system Tab End

  private getMaxBGGMMagneticModel(): string {
    const BGGM_MODEL = 'BGGM';
    if (this._jsonService.magneticModelInfo && this._jsonService.magneticModelInfo.length > 0) {
      // Get all magnetic model IDs and filter for BGGM models
      const magneticModels = this._jsonService.magneticModelInfo
        .map(model => model.Id)
        .sort();

      // Find BGGM models and extract the year numbers
      const bggmModels = magneticModels
        .filter(x => x.includes(BGGM_MODEL))
        .map(v => {
          const yearPart = v.substring(4); // Remove 'BGGM' prefix
          const year = parseInt(yearPart, 10);
          return isNaN(year) ? 0 : year;
        })
        .filter(year => year > 0);

      if (bggmModels.length > 0) {
        // Get the maximum year
        const maxYear = Math.max(...bggmModels);
        const maxBggmModel = BGGM_MODEL + maxYear;

        // Verify the model exists in our list
        const modelExists = magneticModels.includes(maxBggmModel);
        if (modelExists) {
          return maxBggmModel;
        }
      }

      // Fallback: if no BGGM models found or max not found, return the first BGGM model found
      const fallbackBggm = magneticModels.find(x => x.includes(BGGM_MODEL));
      if (fallbackBggm) {
        return fallbackBggm;
      }
    }

    // Final fallback
    return 'BGGM2019';
  }

  addNew_Well() {
    this.wellNameForAddEdit = 'Add a New Well';
    this.validateGeneralForm = this.initAddWellForm();
    this.setupUnitSystemSubscription(); // Set up subscription after form is created

    // Set the magnetic model to the maximum BGGM model available
    const maxBggmModel = this.getMaxBGGMMagneticModel();
    this.validateGeneralForm.get('MagneticModel').setValue(maxBggmModel);

    this.isAddWellModalVisible = true;
    this.gridCoordSysForm = this.initGridCoordSysForm();
    this.magneticModelForm = this.initMagneticModelForm();
  }

  onEnableStaticQCChange() {
    const enableStaticQC = this.validateGeneralForm.get('IsEnableStaticQc');
    if (enableStaticQC.value) {
      this.validateGeneralForm.get('GtQcLimit').enable();
      this.validateGeneralForm.get('BtDipQcLimit').enable();
      this.validateGeneralForm.get('BtQcLimit').enable();
      this.validateGeneralForm.get('LowAzimuthQcLimit').enable();
      this.validateGeneralForm.get('DipQcLimit').enable();
      this.validateGeneralForm.get('HighAzimuthQcLimit').enable();
    } else {
      this.validateGeneralForm.get('GtQcLimit').disable();
      this.validateGeneralForm.get('BtDipQcLimit').disable();
      this.validateGeneralForm.get('BtQcLimit').disable();
      this.validateGeneralForm.get('LowAzimuthQcLimit').disable();
      this.validateGeneralForm.get('DipQcLimit').disable();
      this.validateGeneralForm.get('HighAzimuthQcLimit').disable();
    }
  }

  public type = MxSWaypointTypeEnum;
  async onAddWellhandleOk() {
    if (this.isAddWellModalVisible) {
      this.isEditWellModalVisible = false;
      const latDMS = this.validateGeneralForm.controls['Latitude'].value;
      const lonDMS = this.validateGeneralForm.controls['Longitude'].value;
      if (this.isGeoDecimal) {
        this.validateGeneralForm.controls['Latitude'].setValue(parseFloat(latDMS));
        this.validateGeneralForm.controls['Longitude'].setValue(parseFloat(lonDMS));
      } else {
        this.validateGeneralForm.controls['Latitude'].setValue(
          FormatHelper.ParseGeoLatitudeToDouble(latDMS)
        );
        this.validateGeneralForm.controls['Longitude'].setValue(
          FormatHelper.ParseGeoLongitudeToDouble(lonDMS)
        );
      }

      // Update Northing and Easting form controls from display values
      const unitString = this.getAddonAfterValue();
      const northingMetric = FormatHelper.convertCoordinateMapToMetric(unitString, this.northingDisplayValue);
      const eastingMetric = FormatHelper.convertCoordinateMapToMetric(unitString, this.eastingDisplayValue);
      this.validateGeneralForm.controls['Northing'].setValue(northingMetric);
      this.validateGeneralForm.controls['Easting'].setValue(eastingMetric);

      const elevationControl = this.validateGeneralForm.controls['Elevation'];
      if (!elevationControl.value || elevationControl.value === '' || isNaN(Number(elevationControl.value))) {
        elevationControl.setValue('0.00');
      }

      const unitSystem = Number(this.validateGeneralForm.get('UnitSystem')?.value ?? 0);
      if (unitSystem === 1) {
        // Metric mode - convert meters to feet for database storage
        const depthFields = ['MeasuredDepth', 'TVD', 'NSDeparture', 'EWDeparture', 'Elevation'];
        for (const fieldName of depthFields) {
          const control = this.validateGeneralForm.get(fieldName);
          if (control && control.value !== null && control.value !== '') {
            const metersValue = Number(control.value);
            if (!isNaN(metersValue)) {
              // Convert meters to feet using UnitsHandlingService
              const feetValue = await this._unitsHandlingService.getVariableInfo(
                metersValue, fieldName, 'Metric', 'English'
              ).toPromise();
              control.setValue(feetValue, { emitEvent: false });
            }
          }
        }
      }

      let wellObj: Well = new Well();

      FormMapper.MapWell(wellObj, this.validateGeneralForm, this._commonService.userInfo?.email);
      wellObj.Id = uuidv4();
      let waypointId: any = uuidv4();
      let waypointObj: Waypoint = {
        WellId: wellObj.Id,
        Name: 'New Waypoint 1',
        StartDepth: 0,
        IsGeographicLocationInDecimal: false,
        EndEditable: false,
        ShowEnd: true,
        EndDepth: 1000000.0,
        IsStartDepthValid: false,
        IsEndDepthValid: false,
        Elevation: 0,
        MeasuredDepth: 0,
        VerticalDepth: wellObj.Elevation,
        Latitude: wellObj.Latitude,
        Longitude: wellObj.Longitude,
        Gravity: 0,
        CalculatedDate: this.dateFormagneticCalc,
        Source: 'Operator',
        GridConvergence: wellObj.GridConvergence,
        Btotal: 0,
        Dip: 0,
        BGGMDeclination: wellObj.Declination,
        BGGMDip:this.validateGeneralForm.controls['MagDip'].value,
        BGGMBTotal: this.validateGeneralForm.controls['MagFieldStrength'].value,
        TotalCorrection: wellObj.TotalCorrection,
        IFRDeclination: 0,
        IFRDip: 0,
        IFRBTotal: 0,
        CADecOffset: 0,
        CADipOffset: 0,
        CABtOffset: 0,
        MagneticFieldStrength: 0,
        MagneticDipAngle: 0,
        MagneticDeclination: 0.0,
        RefDeclination: 0,
        RefDip: 0,
        RefBTotal: 0,
        MagneticModel: this.validateGeneralForm.controls['MagneticModel'].value,
        IsForceMagDate: false,
        HyperCube: null,
        BGGMTotalCorrection: wellObj.TotalCorrection,
        IFRTotalCorrection: 0,
        Deleted: false,
        CreatedBy: this._commonService.userInfo?.email,
        CreatedTime: getUTCNow(),
        LastEditedBy: this._commonService.userInfo?.email,
        LastEditedTime: getUTCNow(),
        Id: waypointId,
        Type: MxSWaypointTypeEnum.MFM,
        WaypointMode: MxSMFMWaypointMode.Waypoint,
        IFR1WaypointMode: MxSIFR1WaypointMode.WayPoint,
        NorthReference: MxSNorthReference.Grid,
        Well: wellObj,
      };
      wellObj.Waypoints = [waypointObj];
      wellObj.BTotal = this.validateGeneralForm.controls['MagFieldStrength'].value;
      wellObj.Dip = this.validateGeneralForm.controls['MagDip'].value;
      wellObj.CreatedBy = this._commonService.userInfo?.email.toLowerCase();
      wellObj.LastEditedBy = this._commonService.userInfo?.email.toLowerCase();
      wellObj.CreatedTime = getUTCNow();
      wellObj.LastEditedTime = getUTCNow();
      wellObj.MagneticCalcDate = this.dateFormagneticCalc;
      let saveWellPayload: SaveWellPayload = this._saveWellService.getSaveWellPayload(
        wellObj,
        true
      );
      loadingServiceShow(1, 'addwellbtn', true, 'Adding Well');
      this._communicationService.saveWell(saveWellPayload)
        .pipe(takeUntil(this.destroy$))
        .subscribe(
        async data => {
          if (data.Success) {
            this._internalUserCommonService.internalWellListArr.push(wellObj);

            // this.filteredWellList = []
            // this.filteredWellList = [...this._internalUserCommonService.internalWellListArr];

            const currentTime = new Date().getTime();
            const twentyFourHoursInMs = 24 * 60 * 60 * 1000;
            this.filteredWellList.forEach(well => {
              const lastEditedTime = new Date(well.LastEditedTime).getTime();
              const timeDifference = currentTime - lastEditedTime;
              well.isWellUpdatedWithin24hours = timeDifference < twentyFourHoursInMs;
            });

            // Set other wells as inactive first
            this._internalUserCommonService.internalWellListArr.forEach(well => {
              well.isActiveWell = false;
            });

            // Add to dashboard and wait for completion
            await this._internalUserCommonService.addWellToDashboard([wellObj]);

            // After dashboard processing, set the newly added well as active
            const addedWell = this._internalUserCommonService.internalWellListArr.find(w => w.Id === wellObj.Id);
            if (addedWell) {
              addedWell.isActiveWell = true;
              this._internalUserCommonService.selectedWellDataForInternalUser = addedWell;
              this._internalUserCommonService.activeWell = true;
              this.selectedWell = [addedWell];
            }

            this.applyFilters();

            loadingServiceHide('addwellbtn');
            this._notification.success('', 'Well Added Successfully', {
              nzClass: 'notification-class',
              nzPlacement: 'topRight',
              nzDuration: 2000,
            });
            // this._internalUserCommonService.internalUserWellList();
          }
        },
        err => {
          this._internalUserCommonService.errorHandeling(err);
        }
      );
      this.validateGeneralForm.reset();
      this.isAddWellModalVisible = false;
      this.isEditWellModalVisible = false;
      this.validateGeneralForm = this.initAddWellForm();
      this.setupUnitSystemSubscription(); // Set up subscription after form is recreated
      this.clearSelection('selectedWell');
    }

    // EditWell
    else if (this.isEditWellModalVisible) {
      this.isAddWellModalVisible = false;
      // if (!this.isGeoDecimal) {
      //   let latDMS = this.validateGeneralForm.controls["Latitude"].value;
      //   let lonDMS = this.validateGeneralForm.controls["Longitude"].value;
      //   let lat = FormatHelper.ParseGeoLatitudeToDouble(latDMS);
      //   let lon = FormatHelper.ParseGeoLongitudeToDouble(lonDMS);
      //   this.validateGeneralForm.controls["Latitude"].setValue(lat);
      //   this.validateGeneralForm.controls["Longitude"].setValue(lon);
      // }
      const latDMS = this.validateGeneralForm.controls['Latitude'].value;
      const lonDMS = this.validateGeneralForm.controls['Longitude'].value;
      if (this.isGeoDecimal) {
        this.validateGeneralForm.controls['Latitude'].setValue(parseFloat(latDMS));
        this.validateGeneralForm.controls['Longitude'].setValue(parseFloat(lonDMS));
      } else {
        this.validateGeneralForm.controls['Latitude'].setValue(
          FormatHelper.ParseGeoLatitudeToDouble(latDMS)
        );
        this.validateGeneralForm.controls['Longitude'].setValue(
          FormatHelper.ParseGeoLongitudeToDouble(lonDMS)
        );
      }

      // Update Northing and Easting form controls from display values
      const unitString = this.getAddonAfterValue();
      const northingMetric = FormatHelper.convertCoordinateMapToMetric(unitString, this.northingDisplayValue);
      const eastingMetric = FormatHelper.convertCoordinateMapToMetric(unitString, this.eastingDisplayValue);
      this.validateGeneralForm.controls['Northing'].setValue(northingMetric);
      this.validateGeneralForm.controls['Easting'].setValue(eastingMetric);

      const elevationControl = this.validateGeneralForm.controls['Elevation'];
      if (!elevationControl.value || elevationControl.value === '' || isNaN(Number(elevationControl.value))) {
        elevationControl.setValue('0.00');
      }

      // Convert depth fields from meters to feet BEFORE FormMapper.MapWell()
      // Database ALWAYS stores in feet, UI displays based on unit system
      const unitSystem = Number(this.validateGeneralForm.get('UnitSystem')?.value ?? 0);
      if (unitSystem === 1) {
        // Metric mode - convert meters to feet for database storage
        const depthFields = ['MeasuredDepth', 'TVD', 'NSDeparture', 'EWDeparture', 'Elevation'];
        for (const fieldName of depthFields) {
          const control = this.validateGeneralForm.get(fieldName);
          if (control && control.value !== null && control.value !== '') {
            const metersValue = Number(control.value);
            if (!isNaN(metersValue)) {
              // Convert meters to feet using UnitsHandlingService
              const feetValue = await this._unitsHandlingService.getVariableInfo(
                metersValue, fieldName, 'Metric', 'English'
              ).toPromise();
              control.setValue(feetValue, { emitEvent: false });
            }
          }
        }
      }
      FormMapper.MapWell(
        this.selectedWellData[0],
        this.validateGeneralForm,
        this._commonService.userInfo?.email
      );
      // const waypoint = this.selectedWellData[0].Waypoints?.[0];
      // if (waypoint) {
      //   waypoint.Btotal = Number(this.validateGeneralForm.get('MagFieldStrength')?.value || 0);
      //   waypoint.Dip = Number(this.validateGeneralForm.get('MagDip')?.value || 0);
      //   waypoint.BGGMBTotal = waypoint.Btotal;
      //   waypoint.BGGMDip = waypoint.Dip;
      // }
      this.selectedWellData[0].LastEditedBy = this._commonService.userInfo?.email.toLowerCase();
      this.selectedWellData[0].LastEditedTime = getUTCNow();
      this.selectedWellData[0].BTotal = this.validateGeneralForm.controls['MagFieldStrength'].value;
      const safeNumber = (val: any, defaultVal = 0) => (val === null || val === undefined || val === '' ? defaultVal : Number(val));

      this.selectedWellData[0].BTotal = safeNumber(this.validateGeneralForm.get('MagFieldStrength')?.value);
      this.selectedWellData[0].Dip = safeNumber(this.validateGeneralForm.get('MagDip')?.value);
      this.selectedWellData[0].Declination = safeNumber(this.validateGeneralForm.get('Declination')?.value);
      this.selectedWellData[0].GridConvergence = safeNumber(this.validateGeneralForm.get('GridConvergence')?.value);




      // this.selectedWellData.TotalCorrection = this.calculateTotalCorrection(this.validateGeneralForm.controls['GridConvergence'].value,
      // this.validateGeneralForm.controls['Declination'].value,
      // this.validateGeneralForm.controls['NorthReference'].value);
      // this.selectedWellData.TotalCorrection = this.validateGeneralForm.controls['TotalCorrection'].value;

      //let formData = new FormData();
      let updateWellPayload: UpdateWellPayload = this._saveWellService.getUpdateWellPayload(
        this.originalWell,
        this.selectedWellData[0],
        false
      );
      //let zipped = pako.gzip(changesJsonString);
      //formData.append(this.selectedWellData.Id, new Blob([zipped]));
      const performUpdate = () => {
        loadingServiceShow(1, 'addwellbtn', true, ' Updating The Well');
        this._communicationService.updateWell(updateWellPayload)
          .pipe(takeUntil(this.destroy$))
          .subscribe(
          data => {
            if (data.Success) {
              loadingServiceHide('addwellbtn');
              this.subscribeNotification(this.selectedWellData[0].Name, ' Well Edited Successfully');

              // Update internal cache manually
              const index = this._internalUserCommonService.internalWellListArr.findIndex(
                w => w.Id === this.selectedWellData[0].Id
              );
              if (index > -1) {
                this._internalUserCommonService.internalWellListArr[index] = _.cloneDeep(this.selectedWellData[0]);
              }

              this.applyFilters();
            }
          },
          err => {
            this._internalUserCommonService.errorHandeling(err);
          }
        );
      };
      this._wellConfigService.checkModificationsAndSave(
        this.selectedWellData[0],
        this.originalWell,
        performUpdate,
        this._modalService,
        true,
        'PLEASE CLOSE WELL AND OPEN AGAIN TO RESTORE STATE'
      );
      this.validateGeneralForm.reset();
      this.isAddWellModalVisible = false;
      this.isEditWellModalVisible = false;
      this.validateGeneralForm = this.initAddWellForm();
      this.setupUnitSystemSubscription(); // Set up subscription after form is recreated
    }
    this.selectedTabIndex = 0;
  }

  public editWell() {

    // Check if triggered from horizontal menu (use service's selectedWellDataForInternalUser)
    // or from table (use local selectedWell array)
    let wellToEdit: Well | null = null;

    if (this._internalUserCommonService.isFromHorizontalMenu &&
      this._internalUserCommonService.selectedWellDataForInternalUser) {
      wellToEdit = this._internalUserCommonService.selectedWellDataForInternalUser;
      this._internalUserCommonService.isFromHorizontalMenu = false;

    } else if (this.selectedWell && this.selectedWell.length > 0) {
      wellToEdit = this.selectedWell[0];

    }

    if (wellToEdit) {
      let fullWellData = this._internalUserCommonService.selectedUncompressedData.find(w => w.Id === wellToEdit.Id);
      if (fullWellData) {
        this.openEditModalWithFullData(fullWellData);
      } else {
        // Preserve calculated magnetic values from local well before fetching from server
        const preservedMagFieldStrength = wellToEdit.MagFieldStrength;
        const preservedMagDip = wellToEdit.MagDip;
        const preservedMagneticDeclination = wellToEdit.MagneticDeclination;
        
        this._communicationService.getCompressedWell(wellToEdit.Id)
          .pipe(takeUntil(this.destroy$))
          .subscribe(
          (response: any) => {
            if (response && response.Data) {
              const binData = window.atob(response.Data);
              const wellFromServer: Well = JSON.parse(pako.inflate(binData, { to: 'string' }));
              
              // Restore calculated magnetic values that aren't returned from server
              if (preservedMagFieldStrength !== null && preservedMagFieldStrength !== undefined) {
                wellFromServer.MagFieldStrength = preservedMagFieldStrength;
              }
              if (preservedMagDip !== null && preservedMagDip !== undefined) {
                wellFromServer.MagDip = preservedMagDip;
              }
              if (preservedMagneticDeclination !== null && preservedMagneticDeclination !== undefined) {
                wellFromServer.MagneticDeclination = preservedMagneticDeclination;
              }
              
              this.openEditModalWithFullData(wellFromServer);
            } else {
              this._notification.error('', 'Failed to load well data', {
                nzClass: 'notification-class',
                nzPlacement: 'topRight',
                nzDuration: 3000,
              });
            }
          },
          (error) => {
            this._internalUserCommonService.errorHandeling(error);
          }
        );
      }
    }
  }

private openEditModalWithFullData(data: Well) {
    this.gridCoordSysForm = this.initGridCoordSysForm();
    this.magneticModelForm = this.initMagneticModelForm();

    // this.wellNameForAddEdit = " Edit " + data.Name + ' Well';
    this.wellNameForAddEdit = ' Edit Well : ' + data.Name;
    this.originalWell = _.cloneDeep(data);
    this.selectedWellData[0] = _.cloneDeep(data);
    this.isAddWellModalVisible = false;
    this.isEditWellModalVisible = true;
    this.validateGeneralForm.get('Id').setValue(data?.Id);
    this.validateGeneralForm.get('Name').setValue(data?.Name);
    this.validateGeneralForm.get('InsiteWellId').setValue(data?.InsiteWellId);
    this.validateGeneralForm.get('WellType').setValue(data?.WellType);
    this.validateGeneralForm.get('ROC').setValue(data?.ROC);
    this.validateGeneralForm.get('Status').setValue(data?.Status);
    this.validateGeneralForm.get('JobNumber').setValue(data?.JobNumber);
    this.validateGeneralForm.get('APINumber').setValue(data?.APINumber);
    this.validateGeneralForm.get('Region').setValue(data?.Region);
    this.validateGeneralForm.get('Country').setValue(data.Country ? data.Country : null);
    this.validateGeneralForm.get('LockedBy').setValue(data?.LockedBy);
    this.validateGeneralForm.get('District').setValue(data?.District);
    this.validateGeneralForm.get('UnitSystem').setValue(data?.UnitSystem);
    this.validateGeneralForm.get('Customer').setValue(data?.Customer);
    this.validateGeneralForm.get('TimeZone').setValue(data?.TimeZone);
    this.validateGeneralForm.get('Company').setValue(data?.Company);
    this.validateGeneralForm.get('FieldName').setValue(data?.FieldName);
    this.validateGeneralForm.get('Rig').setValue(data?.Rig);
    this.validateGeneralForm.get('Elevation').setValue(Number(data?.Elevation).toFixed(2));
    this.validateGeneralForm
      .get('CartesianCordsUnitOption')
      .setValue(data?.CartesianCordsUnitOption);
    // Sync previousValues so onOptionSelected knows the correct "from" unit
    this.previousValues['CartesianCordsUnitOption'] = data?.CartesianCordsUnitOption ?? 0;
    this.validateGeneralForm.get('Northing').setValue(Number(data?.Northing));
    this.validateGeneralForm
      .get('Latitude')
      .setValue(FormatHelper.ParseGeoLatitudeToString(data?.Latitude));
    this.validateGeneralForm.get('Easting').setValue(Number(data?.Easting));
    this.validateGeneralForm
      .get('Longitude')
      .setValue(FormatHelper.ParseGeoLongitudeToString(data?.Longitude));
    this.validateGeneralForm.get('WgsLatitude').setValue(data?.WgsLatitude ?? null);
    this.validateGeneralForm.get('WgsLongitude').setValue(data?.WgsLongitude ?? null);
    this.validateGeneralForm.get('ProjectionGridSystem').setValue(data?.ProjectionGridSystem);

    // If ProjectionGridSystem exists, fetch correct zone data using resolved zone ID
    if (data?.ProjectionGridSystem && data.ProjectionGridSystem !== 'Undefined') {
      // Set ProjectionDescription immediately from well data so that
      // getAddonAfterValue() / getNorthingValue() resolve the correct unit
      // BEFORE the async zone-data fetch completes (avoids race condition).
      this.validateGeneralForm.get('ProjectionDescription').setValue(data?.ProjectionDescription);
      this.updateProjectionFieldsWithCorrectZoneData(data.ProjectionGridSystem);
    } else {
      // No grid system, use data from Query Insite as-is
      this.validateGeneralForm.get('ProjectionDescription').setValue(data?.ProjectionDescription);
      this.validateGeneralForm.get('ProjectionMethod').setValue(data?.ProjectionMethod);
      this.validateGeneralForm.get('ProjectionReference').setValue(data?.ProjectionReference);
      this.validateGeneralForm.get('ProjectionGroup').setValue(data?.ProjectionGroup);
      this.validateGeneralForm
        .get('ProjectionCentralMeridian')
        .setValue(data?.ProjectionCentralMeridian !== undefined && data?.ProjectionCentralMeridian !== null ? data.ProjectionCentralMeridian : '0.000');
      
      // Set oldCoordSys to 'Undefined' for wells with no grid system
      this.oldCoordSys = 'Undefined';
    }
    
    this.validateGeneralForm.get('MagneticModel').setValue(data?.MagneticModel);
    this.validateGeneralForm.get('MagneticCalcDate').setValue(data?.MagneticCalcDate);
    this.validateGeneralForm.get('MagDataSource').setValue(data?.MagDataSource);
    
    // Load magnetic values - prefer MagFieldStrength/MagDip/MagneticDeclination (preserved calculated values)
    // over BTotal/Dip (database values) since calculated values are more current
    const magFieldStrength = data?.MagFieldStrength ?? 0;
    const magDip = data?.MagDip ?? 0;
    const magDeclination = data?.MagneticDeclination ?? 0;
    
    this.validateGeneralForm.get('MagFieldStrength').setValue(Number(data?.BTotal).toFixed(0));
    this.validateGeneralForm.get('MagDip').setValue(Number(data?.Dip).toFixed(3));
    this.validateGeneralForm.get('MagneticDeclination').setValue(Number(magDeclination).toFixed(2));
    this.validateGeneralForm.get('BTotal').setValue(Number(magFieldStrength).toFixed(0));
    this.validateGeneralForm.get('Dip').setValue(Number(magDip).toFixed(3));
    this.validateGeneralForm
      .get('GridConvergence')
      .setValue(Number(data?.GridConvergence).toFixed(3));
    this.validateGeneralForm.get('Declination').setValue(Number(data?.Declination).toFixed(3));

  // Convert depth fields based on unit system - STORE RAW VALUES
  const unitSystem = Number(data?.UnitSystem ?? 0);
  const decimalPlaces = unitSystem === 1 ? 3 : 2;
  Promise.all([
    this.getFormattedDepthValue(data?.MeasuredDepth, unitSystem, 'MeasuredDepth'),
    this.getFormattedDepthValue(data?.TVD, unitSystem, 'TVD'),
    this.getFormattedDepthValue(data?.NSDeparture, unitSystem, 'NSDeparture'),
    this.getFormattedDepthValue(data?.EWDeparture, unitSystem, 'EWDeparture'),
    this.getFormattedDepthValue(data?.Elevation, unitSystem, 'Elevation'),
  ]).then(([md, tvd, ns, ew, elev]) => {
    // Store RAW numbers with full precision - NO toFixed!
    this.validateGeneralForm.get('MeasuredDepth').setValue(md, { emitEvent: false });
    this.validateGeneralForm.get('TVD').setValue(tvd, { emitEvent: false });
    this.validateGeneralForm.get('NSDeparture').setValue(ns, { emitEvent: false });
    this.validateGeneralForm.get('EWDeparture').setValue(ew, { emitEvent: false });
    this.validateGeneralForm.get('Elevation').setValue(elev, { emitEvent: false });
    
    // Format all depth fields after setting values
    setTimeout(() => {
      this.formatToDecimal('MeasuredDepth', decimalPlaces);
      this.formatToDecimal('TVD', decimalPlaces);
      this.formatToDecimal('NSDeparture', decimalPlaces);
      this.formatToDecimal('EWDeparture', decimalPlaces);
      this.formatToDecimal('Elevation', 2);
    }, 0);
  });

    this.validateGeneralForm.get('Inclination').setValue(Number(data?.Inclination).toFixed(2));
    this.validateGeneralForm.get('Azimuth').setValue(data?.Azimuth);
    this.validateGeneralForm.get('tieInDescription').setValue('Survey'); //
    this.validateGeneralForm.get('GtQcLimit').setValue(Number(data?.GtQcLimit).toFixed(4));
    this.validateGeneralForm.get('BtDipQcLimit').setValue(data?.BtDipQcLimit);
    this.validateGeneralForm.get('BtQcLimit').setValue(data?.BtQcLimit);
    this.validateGeneralForm
      .get('LowAzimuthQcLimit')
      .setValue(Number(data?.LowAzimuthQcLimit).toFixed(2));
    this.validateGeneralForm.get('DipQcLimit').setValue(Number(data?.DipQcLimit).toFixed(3));
    this.validateGeneralForm
      .get('HighAzimuthQcLimit')
      .setValue(Number(data?.HighAzimuthQcLimit).toFixed(2));
    this.validateGeneralForm.get('IsEnableStaticQc').setValue(data?.IsEnableStaticQc);
    this.validateGeneralForm
      .get('TotalCorrection')
      .setValue(Number(data?.TotalCorrection).toFixed(3));
    this.validateGeneralForm.get('NorthReference').setValue(data?.NorthReference);
      
      // Recalculate Total Correction after setting all magnetic reference values
      // This ensures Total Correction is correct even if database value is missing/stale
      this.onChangeNorthReference();
      
    // Note: ProjectionCentralMeridian, ProjectionDescription, ProjectionMethod, ProjectionGroup 
    // are updated by updateProjectionFieldsWithCorrectZoneData() with correct zone data
    // Don't populate gridCoordSysForm here to avoid overwriting correct values with wrong Query Insite data
    
    this.gridCoordSysForm
      .get('coordSysFalseEasting')
      .setValue(Number(data?.Easting).toFixed(2));
    this.gridCoordSysForm
      .get('coordSysFalseNorthing')
      .setValue(Number(data?.Northing).toFixed(2));
    this.gridCoordSysForm
      .get('coordSysLatitude')
      .setValue(FormatHelper.ParseGeoLatitudeToString(data?.Latitude));
    this.gridCoordSysForm
      .get('coordSysLongitude')
      .setValue(FormatHelper.ParseGeoLongitudeToString(data?.Longitude));

    // Fetch zone data based on ProjectionGridSystem
    if (data?.ProjectionGridSystem) {
      this.GetZoneDataByProjectionGridSystem(data.ProjectionGridSystem);
    }

    setTimeout(() => {
      // Populate country and district dropdowns based on region
      const region = this.validateGeneralForm.controls['Region'].value;
      if (region && _.has(this._jsonService.regionEntireList, region)) {
        this.selectedCountries = _.get(this._jsonService.regionEntireList, region);
        this.countrys = _.keys(this.selectedCountries);
      }
      
      // Set Country value
      this.validateGeneralForm.controls['Country'].setValue(data?.Country);
      
      // Populate districts array for the selected country and set District value
      if (data?.Country && _.has(this.selectedCountries, data.Country)) {
        this.districts = _.get(this.selectedCountries, data.Country).sort();
      }
      
      // Set District value
      this.validateGeneralForm.controls['District'].setValue(data?.District);

      // Initialize coordinate display values after form is populated
      this.updateCoordinateFieldsForDisplay();

      this.cdr.detectChanges();
    }, 300);
    this.onEnableStaticQCChange();
}

  onAddWellhandleCancel() {
    this.isAddWellModalVisible = false;
    this.isEditWellModalVisible = false;
    this.validateGeneralForm.reset();
    this.validateGeneralForm = this.initAddWellForm();
    this.setupUnitSystemSubscription(); // Set up subscription after form is recreated
    this.selectedTabIndex = 0;
    
    // Reset grid system state to prevent stale values from affecting next Add Well
    this.oldCoordSys = 'Undefined';
    this.newCoordSys = 'Undefined';
    this.headerForGridSystem = 'Grid Coordinate System: Undefined';
  }

  // Query Insite Modal methods
  onQueryInsite() {
    this.isQueryInsiteModalVisible = true;
  }

  onQueryInsiteOkFromComponent(selectedWell: string) {
    // Handle Query Insite OK from component
    if (this.isAddWellModalVisible) {
      this.onDatabaseCompareOkFromComponent(selectedWell);
    } else {
      this.isDatabaseCompareModalVisible = true;
    }
  }

  onDatabaseCompareApplyFromComponent(selectedItems: Set<string>) {
    // Handle Database Compare Apply from component
  }

  updateOnChangeTaginfoStatus(prop: string) {
    this.onChangeTagInfoStatus.add(prop);
  }

  // updateRegion(region: string): void {
  //   this.validateGeneralForm.controls["Country"].setValue('');
  //   this.countrys = [];
  //   this.districts = [];
  //   this.onChangeRegion(region)
  //   if (_.has(this._jsonService.regionEntireList, region)) {
  //     this.selectedCountries = _.get(this._jsonService.regionEntireList, region);
  //     this.countrys = _.keys(this.selectedCountries);
  //   }
  // }
  updateRegion(region: string, preserveDistrict: boolean = false): void {
    if (!preserveDistrict) {
      this.validateGeneralForm.controls['Country'].setValue('');
      this.validateGeneralForm.controls['District'].setValue('');
    }
    this.countrys = [];
    this.districts = [];

    if (_.has(this._jsonService.regionEntireList, region)) {
      this.selectedCountries = _.get(this._jsonService.regionEntireList, region);
      this.countrys = _.keys(this.selectedCountries);

      if (!preserveDistrict && this.countrys.length > 0) {
        const selectedCountry = this.countrys[0];
        this.validateGeneralForm.controls['Country'].setValue(selectedCountry);
        this.updateCountry(selectedCountry, false);
      }
    }
  }

  onChangeRegion(region: any) {
    this.countriesList = [];
    this.districtsList = [];
    if (_.has(this._jsonService.regionEntireList, region)) {
      this.selectedCountryListObj = _.get(this._jsonService.regionEntireList, region);
      this.countriesList = _.keys(this.selectedCountryListObj);
    }
  }

  // updateCountry(country: string, onchange: boolean): void {
  //   this.validateGeneralForm.controls["District"].setValue('');
  //   this.districts = [];
  //   if (_.has(this.selectedCountries, country)) {
  //     this.districts = _.get(this.selectedCountries, country);
  //     if (this.districts.length === 1) {
  //       this.validateGeneralForm.controls["District"].setValue(_.first(this.districts));
  //       if (onchange) {
  //         this.updateOnChangeTaginfoStatus('District');
  //       }
  //     }
  //   }
  // }

  updateCountry(country: string, onchange: boolean, preserveDistrict: boolean = false): void {
    if (!preserveDistrict) {
      this.validateGeneralForm.controls['District'].setValue('');
    }
    this.districts = [];

    if (_.has(this.selectedCountries, country)) {
      this.districts = _.get(this.selectedCountries, country).sort();
      if (!preserveDistrict) {
        if (this.districts.length === 1) {
          const selectedDistrict = this.districts[0];
          this.validateGeneralForm.controls['District'].setValue(selectedDistrict);
        } else {
          this.validateGeneralForm.controls['District'].setValue('');
        }
      }

      if (onchange) {
        this.updateOnChangeTaginfoStatus('District');
      }
    }
  }

  // Magnetic Model

  onMagneticModel() {
    this.isMagneticModelModalVisible = true;
    // Reset magnetic model to create a new instance with a new ID
    this.magneticModel = new MagneticModel();
  }

  onMagneticModelhandleOk() {
    // Validate form before submitting
    if (this.magneticModelForm.invalid) {
      Object.values(this.magneticModelForm.controls).forEach(control => {
        control.markAsDirty();
        control.updateValueAndValidity();
      });
      return;
    }

    // Get form values (user's edited values)
    const modelName = this.magneticModelForm.get('MagneticModelName')?.value;
    const modelDescription = this.magneticModelForm.get('MagneticModelDescription')?.value;

    // Update magneticModel with form values
    this.magneticModel.Name = modelName;
    this.magneticModel.Description = modelDescription;

    loadingServiceShow(1, 'addwellbtn', true, 'Uploading Magnetic Model');
    const formData = new FormData();
    formData.append('model', JSON.stringify(this.magneticModel));
    formData.append('file', this.uploadedFile);
    this._communicationService.AddMagneticModel(formData)
      .pipe(takeUntil(this.destroy$))
      .subscribe(
      (data: ResultObject) => {
        loadingServiceHide('addwellbtn');
        if (data.Success) {
          this._notification.success('', 'Magnetic Model Uploaded Successfully', {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 2000,
          });

          // Refresh the magnetic models list
          this.refreshMagneticModelsList();

          // Reset for next upload - create a new instance with new ID
          this.magneticModel = new MagneticModel();
          this.uploadedFile = null;
        } else {
          if (!data.Success) {
            this._notification.error('', data._messages[0], {
              nzClass: 'notification-class',
              nzPlacement: 'topRight',
              nzDuration: 5000,
            });
          }
        }
      },
      err => {
        this._internalUserCommonService.errorHandeling(err);
      }
    );
    this.isMagneticModelModalVisible = false;
    this.magneticModelForm.reset();
  }

  onMagneticModelhandleApply() {
    // Validate form before applying
    if (this.magneticModelForm.invalid) {
      Object.values(this.magneticModelForm.controls).forEach(control => {
        control.markAsDirty();
        control.updateValueAndValidity();
      });
      return;
    }

    // Get form values (user's edited values)
    const modelName = this.magneticModelForm.get('MagneticModelName')?.value;
    const modelDescription = this.magneticModelForm.get('MagneticModelDescription')?.value;

    // Update magneticModel with form values
    this.magneticModel.Name = modelName;
    this.magneticModel.Description = modelDescription;

    loadingServiceShow(1, 'addwellbtn', true, 'Uploading Magnetic Model');
    const formData = new FormData();
    formData.append('model', JSON.stringify(this.magneticModel));
    formData.append('file', this.uploadedFile);
    this._communicationService.AddMagneticModel(formData)
      .pipe(takeUntil(this.destroy$))
      .subscribe(
      (data: ResultObject) => {
        loadingServiceHide('addwellbtn');
        if (data.Success) {
          this._notification.success('', 'Magnetic Model Uploaded Successfully', {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 2000,
          });

          // Refresh the magnetic models list
          this.refreshMagneticModelsList();

          // Reset for next upload - create a new instance with new ID
          this.magneticModel = new MagneticModel();
          this.uploadedFile = null;
          this.magneticModelForm.reset();
        } else {
          if (!data.Success) {
            this._notification.error('', data._messages[0], {
              nzClass: 'notification-class',
              nzPlacement: 'topRight',
              nzDuration: 5000,
            });
          }
        }
      },
      err => {
        this._internalUserCommonService.errorHandeling(err);
      }
    );
    // Do NOT close modal - keep it open for more uploads
  }

  onMagneticModelhandleCancel() {
    this.isMagneticModelModalVisible = false;
    this.magneticModelForm.reset();
    // Reset magnetic model when canceling
    this.magneticModel = new MagneticModel();
    this.uploadedFile = null;
  }

  // Method to refresh the magnetic models list from the server
  private refreshMagneticModelsList(): void {
    this._communicationService.getMagneticModelsInfo()
      .pipe(takeUntil(this.destroy$))
      .subscribe((data: any) => {
      if (data.Success && data.Data) {
        // Convert the API response to array format
        this._jsonService.magneticModelInfo = Object.keys(data.Data).map(key => ({
          Id: key,
          value: data.Data[key]
        }));

        // Ensure BGGM2019 default value exists
        const defaultValue = 'BGGM2019';
        const hasDefaultValue = this._jsonService.magneticModelInfo.some(model => model.Id === defaultValue);
        if (!hasDefaultValue) {
          this._jsonService.magneticModelInfo.unshift({ Id: defaultValue, value: defaultValue });
        }

        // Update the internal user common service as well
        this._internalUserCommonService.magneticModelInfo = this._jsonService.magneticModelInfo;

      }
    }, (err) => {
      console.error('Error refreshing magnetic models list:', err);
    });
  }

  uploadMagneticModel(event) {
    if (event.target.value == '') {
      return false;
    }
    let validExts = new Array('.dat', '.DAT');
    let fileExt = event.target.value;
    fileExt = fileExt.substring(fileExt.lastIndexOf('.'));
    if (validExts.indexOf(fileExt) < 0) {
      this._notification.error(
        '',
        'Invalid file selected, valid files are of ' + validExts.toString() + ' file.',
        {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        }
      );
      event.target.value = '';
      return false;
    } else {
      this.uploadedFile = event.target.files[0];
      this.updateFileNameAndDescription(this.uploadedFile.name);
    }
  }

  private updateFileNameAndDescription(fileName: any) {
    let modelName = this.magneticModelForm.controls['MagneticModelName'].value || '';
    let description = this.magneticModelForm.controls['MagneticModelDescription'].value || '';

    let ID = fileName.substring(0, fileName.lastIndexOf('.')).toUpperCase();

    if (fileName.endsWith('_backup.dat')) {
      ID = fileName.substring(0, fileName.length - this.getBackupSuffix().length).toUpperCase();
    }

    let Description = 'Unknown Source';

    if (ID.length >= 8 && ID.substring(0, 4) === 'BGGM') {
      const y = parseInt(ID.substring(4, 8), 10);
      Description = `British Geological Society (1945-${y + 2})`;
    }

    // Only auto-fill the model name if the field is empty
    // This prevents overwriting user's manual edits
    if (!modelName || modelName.trim() === '') {
      this.magneticModelForm.get('MagneticModelName')?.setValue(ID);
      this.magneticModel.Name = ID;
    }

    // Only auto-fill the description if the field is empty
    if (!description || description.trim() === '') {
      this.magneticModelForm.get('MagneticModelDescription')?.setValue(Description);
      this.magneticModel.Description = Description;
    }

    this.magneticModel.CreatedBy = this._commonService.userInfo?.email.toLowerCase();
  }

  private getBackupSuffix(): string {
    const currentDate = new Date();
    const formattedDate =
      this.datePipe.transform(currentDate, '_yyyy-MM-dd-HH-mm-ss-SSSS') + '_backup.dat';
    return formattedDate;
  }

  onClickRemove(data) {
    this.getUserConfirmStatus(
      'Are you sure you want to remove this model?',
      'Yes',
      'No',
      ''
    )
      .pipe(takeUntil(this.destroy$))
      .subscribe((confirmStatus: boolean) => {
      if (confirmStatus) {
        let index = this._jsonService.magneticModelInfo.findIndex(d => d.ID == data.ID);
        this._jsonService.magneticModelInfo.splice(index, 1);
      }
    });
  }

  onCalculateMagValues() {
    let magValues: CalcMagValues = new CalcMagValues();
    // magValues.ProjectionGridSystem = this.selectedZone?.ID;
    magValues.ProjectionGridSystem =
      this.validateGeneralForm.controls['ProjectionGridSystem'].value;
    magValues.MagneticModel = this.validateGeneralForm.controls['MagneticModel'].value;
    magValues.MagneticCalcDate = this.validateGeneralForm.controls['MagneticCalcDate'].value;
    magValues.Elevation = this.validateGeneralForm.controls['Elevation'].value;
    magValues.Latitude = FormatHelper.ParseGeoLatitudeToDouble(
      this.validateGeneralForm.controls['Latitude'].value
    );
    magValues.Longitude = FormatHelper.ParseGeoLongitudeToDouble(
      this.validateGeneralForm.controls['Longitude'].value
    );
    magValues.Northing = this.validateGeneralForm.controls['Northing'].value;
    magValues.Easting = this.validateGeneralForm.controls['Easting'].value;

    this._communicationService.calculateMagValues(magValues)
      .pipe(takeUntil(this.destroy$))
      .subscribe((data: ResultObject) => {
      if (data.Success) {
        let magValuesResult: CalcMagValues = data?.Data;
        if (data.Data != null) {
          this.validateGeneralForm
            .get('BTotal')
            .setValue(magValuesResult?.MagneticFieldStrength.toFixed());
          this.validateGeneralForm.get('Dip').setValue(magValuesResult?.MagneticDipAngle);
          this.validateGeneralForm
            .get('MagneticDeclination')
            .setValue(magValuesResult?.MagneticDeclination);
        }
      }
    });
  }

  // onChangeNorthReference() {
  //   let gridConvergence: number = this.validateGeneralForm.controls['GridConvergence'].value;
  //   let declination: number = this.validateGeneralForm.controls['Declination'].value;
  //   let referenceTo: MxSNorthReference = this.validateGeneralForm.controls['NorthReference'].value;
  //   let totalCorrection = this.calculateTotalCorrection(declination, gridConvergence, referenceTo);
  //   this.validateGeneralForm.get('TotalCorrection').setValue(totalCorrection);
  // }
  onInputGridDeclination(inputValue: string, controlName: 'Declination' | 'GridConvergence') {
    let referenceTo: MxSNorthReference = this.validateGeneralForm.controls['NorthReference'].value;
    let declination: number;
    let gridConvergence: number;
    if (controlName === 'Declination') {
      declination = Number.parseFloat(inputValue);
      gridConvergence = this.validateGeneralForm.controls['GridConvergence'].value;
    } else {
      declination = this.validateGeneralForm.controls['Declination'].value;
      gridConvergence = Number.parseFloat(inputValue);
    }
    if (isNaN(declination) || declination === null || declination === undefined) {
      declination = 0;
    }
    if (isNaN(gridConvergence) || gridConvergence === null || gridConvergence === undefined) {
      gridConvergence = 0;
    }
    
    let totalCorrection = this.calculateTotalCorrection(
      declination,
      gridConvergence,
      referenceTo
    );
    this.validateGeneralForm.get('TotalCorrection').setValue(totalCorrection.toFixed(3));
  }

  // onInputGridDeclination(inputValue: string | null, controlName: 'Declination' | 'GridConvergence') {
  //   let referenceTo: MxSNorthReference = this.validateGeneralForm.controls['NorthReference'].value;
  //   let declination: number = Number(this.validateGeneralForm.get('Declination')?.value) || 0.000;
  //   let gridConvergence: number = Number(this.validateGeneralForm.get('GridConvergence')?.value) || 0.000;

  //   // Update the specific control that is being modified
  //   if (controlName === 'Declination') {
  //     declination = (inputValue && inputValue.trim() !== '') ? Number.parseFloat(inputValue) : 0.000;
  //    // this.validateGeneralForm.get('Declination')?.setValue(declination);
  //   } else if (controlName === 'GridConvergence') {
  //     gridConvergence = (inputValue && inputValue.trim() !== '') ? Number.parseFloat(inputValue) : 0.000;
  //    // this.validateGeneralForm.get('GridConvergence')?.setValue(gridConvergence);
  //   }

  //   declination = isNaN(declination) ? 0.000 : declination;
  //   gridConvergence = isNaN(gridConvergence) ? 0.000 : gridConvergence;

  //   let totalCorrection = this.calculateTotalCorrection(declination, gridConvergence, referenceTo);
  //   this.validateGeneralForm.get('TotalCorrection')?.setValue(totalCorrection.toFixed(3));
  // }

  onChangeNorthReference() {
    let gridConvergence: number = this.validateGeneralForm.controls['GridConvergence'].value;
    let declination: number = this.validateGeneralForm.controls['Declination'].value;
    let referenceTo: MxSNorthReference = this.validateGeneralForm.controls['NorthReference'].value;
    let totalCorrection = this.calculateTotalCorrection(declination, gridConvergence, referenceTo);
    this.validateGeneralForm.get('TotalCorrection').setValue(totalCorrection);
  }

  private calculateTotalCorrection(
    declination: number,
    gridConvergence: number,
    referenceTo: MxSNorthReference
  ): number {
    let totalCorrection: number = declination;
    let total: any = '0.000';
    switch (referenceTo) {
      case MxSNorthReference.Magnetic:
        totalCorrection = total;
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

  // Magnetic Model End

  convertStringToDouble(formControlNames: string[]) {
    this.isGeoDecimal = !this.isGeoDecimal;
    formControlNames.forEach(formControlName => {
      let value: string = this.validateGeneralForm.controls[formControlName]?.value;
      if (formControlName == 'Latitude') {
        let stringLatitude = FormatHelper.ToGeoLatitudeString(value, this.isGeoDecimal);
        this.validateGeneralForm.controls[formControlName].setValue(stringLatitude);
        this.previousValues['Latitude'] = stringLatitude;
      } else {
        let stringLongitude = FormatHelper.ToGeoLongitudeString(value, this.isGeoDecimal);
        this.validateGeneralForm.controls[formControlName].setValue(stringLongitude);
        this.previousValues['Longitude'] = stringLongitude;
      }
    });
  }

  convertDoubleToString(formControlNames: string[]) {
    this.isGeoDecimal = !this.isGeoDecimal;
    formControlNames.forEach(formControlName => {
      let coordinate: string = this.validateGeneralForm.controls[formControlName].value.toString();
      if (formControlName == 'Latitude') {
        let stringLatitude = FormatHelper.ToGeoLatitudeString(coordinate, this.isGeoDecimal);
        this.validateGeneralForm.controls[formControlName].setValue(stringLatitude);
        this.previousValues['Latitude'] = stringLatitude;
      } else {
        let stringLongitude = FormatHelper.ToGeoLongitudeString(coordinate, this.isGeoDecimal);
        this.validateGeneralForm.controls[formControlName].setValue(stringLongitude);
        this.previousValues['Longitude'] = stringLongitude;
      }
    });
  }

  public checkFileExist(e) {
    if (e.target.value == '' && this.previouslySelFile != '') {
      e.target.setAttribute('title', this.previouslySelFile);
    }
  }

  public reset(event) {
    event.target.value = '';
  }

  public uploadWell(event) {
    if (event.target.value == '') {
      return false;
    }
    let validExts = new Array('.Json', '.json', '.JSON');
    let fileExt = event.target.value;
    fileExt = fileExt.substring(fileExt.lastIndexOf('.'));
    if (validExts.indexOf(fileExt) < 0) {
      this._notification.error('', 'Invalid File Type, Only .Json File is allowed.', {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 2000,
      });
      event.target.value = '';
      return false;
    } else {
      var files = event.target.files[0];
      const fileReader = new FileReader();
      fileReader.readAsText(files);
      fileReader.onload = () => {
        let actwell = fileReader.result.toString();
        let jsonObj;

        try {
          jsonObj = JSON.parse(actwell);
        } catch (error) {
          this._notification.error('', 'Invalid JSON file.', {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 2000,
          });
          return false;
        }

        if (Array.isArray(jsonObj.Runs) && jsonObj.Runs.length === 0) {
          if (!confirm("Well doesn't contain any runs. Are you sure you want to save the well?")) {
            return false;
          }
          if (!confirm("Saving 'Well' without 'Run' cannot be recovered. Please confirm if you want to proceed further.")) {
            return false;
          }
        }

        const currentUser = this._commonService.userInfo?.email.toLowerCase();
        const currentTime = getUTCNow();

        jsonObj.CreatedBy = currentUser;
        jsonObj.LastEditedBy = currentUser;
        jsonObj.CreatedTime = currentTime;
        jsonObj.LastEditedTime = currentTime;

        if (jsonObj.Runs && Array.isArray(jsonObj.Runs)) {
          jsonObj.Runs.forEach(run => {
            if (run) {
              run.CreatedBy = currentUser;
              run.LastEditedBy = currentUser;
              run.CreatedTime = currentTime;
              run.LastEditedTime = currentTime;

              if (run.Solutions && Array.isArray(run.Solutions)) {
                run.Solutions.forEach(solution => {
                  if (solution) {
                    solution.CreatedBy = currentUser;
                    solution.LastEditedBy = currentUser;
                    solution.CreatedTime = currentTime;
                    solution.LastEditedTime = currentTime;
                  }
                });
              }

              if (run.RawSurveys && Array.isArray(run.RawSurveys)) {
                run.RawSurveys.forEach(rawSurvey => {
                  if (rawSurvey) {
                    rawSurvey.CreatedBy = currentUser;
                    rawSurvey.LastEditedBy = currentUser;
                    rawSurvey.CreatedTime = currentTime;
                    rawSurvey.LastEditedTime = currentTime;

                    if (rawSurvey.CorrectedSurvey) {
                      rawSurvey.CorrectedSurvey.LastEditedBy = currentUser;
                      rawSurvey.CorrectedSurvey.CreatedBy = currentUser;
                      rawSurvey.CorrectedSurvey.CreatedTime = currentTime;
                      rawSurvey.CorrectedSurvey.LastEditedTime = currentTime;
                    }
                  }
                });
              }
            }
          });
        }

        // Extract IFS payload (embedded on download) so it isn't sent as part of the Well graph.
        // We replay it via ProcessIfs after the well is created on the server.
        const ifsSessionsToRestore: DownloadedIfsSessionData[] = Array.isArray((jsonObj as any).IfsData)
          ? (jsonObj as any).IfsData
          : [];
        if ((jsonObj as any).IfsData !== undefined) {
          delete (jsonObj as any).IfsData;
        }

        let wellString = JSON.stringify(jsonObj);
        let zipped = pako.gzip(wellString);
        let formData = new FormData();
        formData.append(jsonObj.Id, new Blob([zipped]));

        loadingServiceShow(1, 'addwellbtn', true, 'Uploading Well');
        this._communicationService.uploadWell(formData)
          .pipe(takeUntil(this.destroy$))
          .subscribe(
          data => {
            loadingServiceHide('addwellbtn');
            if (data.Success) {
              const newWellId: string | null = data?.Data ?? null;
              // Fire-and-forget IFS restore; report but don't block the user.
              if (newWellId && ifsSessionsToRestore.length > 0) {
                this.restoreIfsDataForUploadedWell(newWellId, ifsSessionsToRestore)
                  .catch(err => console.warn('Failed to restore IFS data on uploaded well', err));
              }
              this._notification.success('', 'Well Uploaded Successfully', {
                nzClass: 'notification-class',
                nzPlacement: 'topRight',
                nzDuration: 2000,
              });

              //this._internalUserCommonService.internalUserWellList();
              this.applyFilters();
            } else {
              this._notification.error('', data._messages[0], {
                nzClass: 'notification-class',
                nzPlacement: 'topRight',
                nzDuration: 5000,
              });
            }
          },
          err => {
            this._internalUserCommonService.errorHandeling(err);
          }
        );
      };
    }
  }

  deleteConfirmPopUp() {

    // Check if it's from horizontal menu using the flag
    if (this._internalUserCommonService.isFromHorizontalMenu) {
      // Reset the flag
      this._internalUserCommonService.isFromHorizontalMenu = false;

      // Use the active well from dashboard
      const activeWell = this._internalUserCommonService.selectedWellDataForInternalUser;

      if (activeWell) {
        // Set selectedWell to the active well for deletion
        this.selectedWell = [activeWell];

        // Show confirmation popup for active well
        this.confirmModal = this.modal.confirm({
          nzTitle: 'Delete Well',
          nzContent: `The entire well, including the Magnetic Settings, Solutions, and Surveys, will be permanently 
                        deleted. Are you sure you want to delete the well "${activeWell.Name}" ?`,
          nzOnOk: () => this.deleteWell(),
        });
      }
    } else {
      // Original behavior - use selected well from table
      if (this.selectedWell && this.selectedWell.length > 0) {
        this.confirmModal = this.modal.confirm({
          nzTitle: 'Delete Well',
          nzContent: `The entire well, including the Magnetic Settings, Solutions, and Surveys, will be permanently 
                        deleted. Are you sure you want to delete the well "${this.selectedWell[0].Name}" ?`,
          nzOnOk: () => this.deleteWell(),
        });
      }
    }
  }

  deleteWell() {
    if (this.selectedWell.length > 0) {
      this.selectedWell.forEach(well => {
        // Check if the well being deleted is the active well
        const isActiveWell = well.isActiveWell === true;

        // Find the index BEFORE deletion
        const deletingWellIndex = this._internalUserCommonService.internalWellListArr.findIndex(x => x.Id == well.Id);

        // Get the previous well reference BEFORE removing from array
        let previousWell = null;
        if (isActiveWell && deletingWellIndex > 0) {
          previousWell = this._internalUserCommonService.internalWellListArr[deletingWellIndex - 1];
        }

        loadingServiceShow(1, 'addwellbtn', true, 'Deleting Well');
        this._communicationService.deleteWell(well.Id)
          .pipe(takeUntil(this.destroy$))
          .subscribe(
          data => {
            loadingServiceHide('addwellbtn');
            if (data.Success) {
              this._internalUserCommonService.updateLocalStorage(well.Id, well.Name, false);
              let wellIndex = this._internalUserCommonService.internalWellListArr.findIndex(
                x => x.Id == well.Id
              );// Only decrement dashboard count if the well was actually pinned
              if (this._internalUserCommonService.internalWellListArr[wellIndex]?.isAddToDashboardBtnDisable) {
                this._internalUserCommonService.internalUserdashboardCardCount--;
              }

              this._internalUserCommonService.internalWellListArr.splice(wellIndex, 1);

              // Force new array reference for Angular change detection
              this._internalUserCommonService.internalWellListArr = [...this._internalUserCommonService.internalWellListArr];
              this._internalUserCommonService.filteredWellList = [...this._internalUserCommonService.internalWellListArr];
              // Always handle active well selection when a well is deleted
              if (this._internalUserCommonService.internalWellListArr.length > 0) {
                // Deactivate all wells first
                this._internalUserCommonService.internalWellListArr.forEach(w => w.isActiveWell = false);

                // Always activate the first well in the array (initially added well)
                // The first well at index 0 is always the initially added well because:
                // - New wells are pushed to the end of the array
                // - Double-clicked wells are added in order
                const initiallyAddedWell = this._internalUserCommonService.internalWellListArr[0];

                if (initiallyAddedWell) {
                  initiallyAddedWell.isActiveWell = true;
                  this._internalUserCommonService.selectedWellDataForInternalUser = initiallyAddedWell;
                  this._internalUserCommonService.activeWell = true;
                  this.selectedWell = [initiallyAddedWell];
                }
              } else {

                this.selectedWell = [];
                this._internalUserCommonService.selectedWellDataForInternalUser = null;
                this._internalUserCommonService.activeWell = false;
              }

              // Apply filters AFTER setting the active well
              this.applyFilters();
              this._internalUserCommonService.isWellAddedOrRemovedFromDashboard.emit(true);
              this.subscribeNotification(well.Name, ' Well Deleted Successfully');

              this.router.navigate(['/']);
              // this._internalUserCommonService.internalUserWellList();
            }
            // else {
            //   this._notification.error('', data._messages[0], {
            //     nzClass: 'notification-class',
            //     nzPlacement: 'topRight',
            //     nzDuration: 5000,
            //   });
            // }
          },
          err => {
            this._internalUserCommonService.errorHandeling(err);
          }
        );
      });
    }
  }

  public handleModalCancel(modal: string, form?: string) {
    this[modal] = false;
    this.addNewData = false;
    // this.onSelectRow = null;
    this.showManagementModal = false;
  }
  public openWellInNewWindow(): void {
    if (this.selectedWell.length > 0) {
      this.selectedWell.forEach(well => {
        window.open('/open-well/' + well.Id, '_blank');
      });
    }
  }

  public copyWell() {
    if (this.selectedWell.length > 0) {
      this.selectedWell.forEach(well => {
        loadingServiceShow(1, 'addwellbtn', true, 'Copying The Well ');
        this._communicationService.copyWell(well.Id)
          .pipe(takeUntil(this.destroy$))
          .subscribe(
          (response: any) => {
            if (response.Success) {
              loadingServiceHide('addwellbtn');

              // Set the copied well as NOT pinned initially
              response.Data.isAddToDashboardBtnDisable = false;
              const currentUTCTime = getUTCNow();
              response.Data.CreatedTime = currentUTCTime;
              response.Data.LastEditedTime = currentUTCTime;
              this._internalUserCommonService.internalWellListArr.push(response.Data);
              let wellIndex = this._internalUserCommonService.internalWellListArr.findIndex(
                x => x.Id == response.Data.Id
              );
              this._internalUserCommonService.internalWellListArr[
                wellIndex
              ].isWellUpdatedWithin24hours = true;
              this.applyFilters();
              this._internalUserCommonService.isWellAddedOrRemovedFromDashboard.emit(true);
              this.subscribeNotification(well.Name, ' Well Copied Successfully');
              // this._notification.success('', `'${well.Name} '` + '&nbsp;' + ' Well Copied Successfully ', {
              //   nzClass: 'notification-class',
              //   nzPlacement: 'topRight',
              //   nzDuration: 2000,
              // });
            }
          },
          err => {
            this._internalUserCommonService.errorHandeling(err);
          }
        );
      });
    }
  }

  public lockWell() {
    if (this.selectedWell.length > 0) {
      this.selectedWell.forEach(well => {
        loadingServiceShow(1, 'addwellbtn', true, 'Locking The Well ');
        this._communicationService.lockWell(well.Id)
          .pipe(takeUntil(this.destroy$))
          .subscribe(
          (response: any) => {
            if (response.Success) {
              const wellIndex = this._internalUserCommonService.internalWellListArr.findIndex(
                x => x.Id === well.Id
              );
              if (wellIndex !== -1) {
                const updatedWell = {
                  ...this._internalUserCommonService.internalWellListArr[wellIndex],
                  Locked: true,
                  LockedBy: this._authService.userInfo?.email.toLowerCase(),
                  LastEditedBy: this._authService.userInfo?.email.toLowerCase(),
                  isWellUpdatedWithin24hours: true,
                };
                this._internalUserCommonService.internalWellListArr.splice(
                  wellIndex,
                  1,
                  updatedWell
                );
                this.updateLockStatusForSelectedWell(true);
              }
              this.applyFilters();
              loadingServiceHide('addwellbtn');
              this.subscribeNotification(well.Name, ' Well Locked Successfully');
            }
          },
          err => {
            this._internalUserCommonService.errorHandeling(err);
          }
        );
      });
    }
  }

  updateLockStatusForSelectedWell(isLocking: boolean) {
    if (this._internalUserCommonService.selectedWellDataForInternalUser) {
      this._internalUserCommonService.selectedWellDataForInternalUser.Locked = isLocking;
      this._internalUserCommonService.selectedWellDataForInternalUser.LockedBy = isLocking
        ? this._authService.userInfo?.email.toLowerCase()
        : '';
      this._internalUserCommonService.selectedWellDataForInternalUser.isWellUpdatedWithin24hours =
        true;
    }
  }
  public unlockWell() {
    if (this.selectedWell.length > 0) {
      this.selectedWell.forEach(well => {
        if (!well.Locked) {
          this._notification.error('', well.Name + ' ' + 'is already unlocked', {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 2000,
          });
        } else {
          loadingServiceShow(1, 'addwellbtn', true, 'Unlocking Well');
          this._communicationService.unlockWell(well.Id)
            .pipe(takeUntil(this.destroy$))
            .subscribe(
            (response: any) => {
              if (response.Success) {
                const wellIndex = this._internalUserCommonService.internalWellListArr.findIndex(
                  x => x.Id === well.Id
                );
                if (wellIndex !== -1) {
                  const updatedWell = {
                    ...this._internalUserCommonService.internalWellListArr[wellIndex],
                    Locked: false,
                    LockedBy: '',
                    isWellUpdatedWithin24hours: true,
                  };
                  this._internalUserCommonService.internalWellListArr.splice(
                    wellIndex,
                    1,
                    updatedWell
                  );
                  this.updateLockStatusForSelectedWell(false);
                }
                this.applyFilters();
                this.filteredWellList = [...this.filteredWellList];
                loadingServiceHide('addwellbtn');
                this.subscribeNotification(well.Name, ' Unlocked Successfully');
              }
            },
            err => {
              this._internalUserCommonService.errorHandeling(err);
            }
          );
        }
      });
    }
  }

  public archiveWells() {
    if (this.selectedWell.length === 0) {
      return;
    }

    loadingServiceShow(1, 'addwellbtn', true, 'Archiving well(s).. Please wait...');
    const failedWells: { well: Well; message: string }[] = [];
    const wellsToArchive = [...this.selectedWell];
    let processedCount = 0;

    wellsToArchive.forEach(well => {
      this._communicationService.SyncWellsToArchive(well.Id)
        .pipe(takeUntil(this.destroy$))
        .subscribe(
        (resultObject: any) => {
          processedCount++;
          if (!resultObject.Success) {
            failedWells.push({ well, message: resultObject._messages || resultObject.Message });
          }

          // After all wells processed
          if (processedCount === wellsToArchive.length) {
            loadingServiceHide('addwellbtn');

            if (failedWells.length > 0) {
              let wellsFailedToArchiveMessage = '';
              failedWells.forEach(failed => {
                wellsFailedToArchiveMessage += `${failed.well.Name} - ${failed.message}\n`;
              });
              this._notification.error(
                'Failed to archive the following wells',
                wellsFailedToArchiveMessage,
                {
                  nzClass: 'notification-class',
                  nzPlacement: 'topRight',
                  nzDuration: 5000,
                }
              );
            } else {
              this._notification.success('', 'Successfully archived well(s)', {
                nzClass: 'notification-class',
                nzPlacement: 'topRight',
                nzDuration: 3000,
              });
              // Refresh the well list
              this.reloadWellList();
            }
          }
        },
        err => {
          processedCount++;
          failedWells.push({ well, message: err.message || 'Unknown error' });
          
          if (processedCount === wellsToArchive.length) {
            loadingServiceHide('addwellbtn');
            this._internalUserCommonService.errorHandeling(err);
          }
        }
      );
    });
  }

  public unarchiveWells() {
    if (this.selectedWell.length === 0) {
      return;
    }

    loadingServiceShow(1, 'addwellbtn', true, 'Unarchiving well(s).. Please wait...');
    const failedWells: { well: Well; message: string }[] = [];
    const wellsToUnarchive = [...this.selectedWell];
    let processedCount = 0;

    wellsToUnarchive.forEach(well => {
      this._communicationService.UnArchiveWell(well.Id)
        .pipe(takeUntil(this.destroy$))
        .subscribe(
        (resultObject: any) => {
          processedCount++;
          if (!resultObject.Success) {
            failedWells.push({ well, message: resultObject.Message });
          }

          // After all wells processed
          if (processedCount === wellsToUnarchive.length) {
            loadingServiceHide('addwellbtn');

            if (failedWells.length > 0) {
              let wellsFailedToUnarchiveMessage = '';
              failedWells.forEach(failed => {
                wellsFailedToUnarchiveMessage += `${failed.well.Name} - ${failed.message}\n`;
              });
              this._notification.error(
                'Failed to unarchive the following wells',
                wellsFailedToUnarchiveMessage,
                {
                  nzClass: 'notification-class',
                  nzPlacement: 'topRight',
                  nzDuration: 5000,
                }
              );
            } else {
              this._notification.success('', 'Successfully unarchived well(s)', {
                nzClass: 'notification-class',
                nzPlacement: 'topRight',
                nzDuration: 3000,
              });
              // Refresh the well list
              this.reloadWellList();
            }
          }
        },
        err => {
          processedCount++;
          failedWells.push({ well, message: err.message || 'Unknown error' });
          
          if (processedCount === wellsToUnarchive.length) {
            loadingServiceHide('addwellbtn');
            this._internalUserCommonService.errorHandeling(err);
          }
        }
      );
    });
  }

  public async downloadWell() {
    loadingServiceShow(1, 'addwellbtn', true, 'Download Wells');
    if (this.selectedWell.length > 0) {
      this.selectedWell.forEach(async well => {
        const response: any = await this._communicationService
          .getCompressedWell(well.Id)
          .toPromise();
        let wellFromServer: Well = this._internalUserCommonService.parseCompressedData(
          response.Data
        );
        // Embed IFS sessions (config + enabled CI readings) so Upload can restore them.
        try {
          const ifsData = await this.fetchIfsDataForDownload(wellFromServer);
          if (ifsData && ifsData.length > 0) {
            (wellFromServer as any).IfsData = ifsData;
          }
        } catch (ifsErr) {
          // Non-fatal: continue downloading the well even if IFS fetch fails.
          console.warn('Failed to fetch IFS data for downloaded well', ifsErr);
        }
        const sanitizedFileName = well.Name.replace(/\s+/g, ''); // Replace spaces with underscores
        this.saveJsonToFile(wellFromServer, sanitizedFileName);
        loadingServiceHide('addwellbtn');
      });
    }
  }

  /**
   * Fetches all IFS sessions + enabled CI readings for the given well and returns
   * a slim payload suitable for embedding in the downloaded Well JSON.
   * Runs are identified by RunNumber (+ SerialNumber) so Upload can re-attach IFS
   * data to the newly-created run on the target server.
   */
  private async fetchIfsDataForDownload(well: Well): Promise<DownloadedIfsSessionData[]> {
    const wellId = (well as any)?.Id;
    if (!wellId) {
      return [];
    }
    const sessionsResp: any = await this._communicationService
      .ifsGetSessionsByWell(wellId)
      .toPromise();
    const sessions: IfsSession[] = sessionsResp?.Data ?? [];
    if (!sessions.length) {
      return [];
    }
    const details: any[] = await Promise.all(
      sessions.map(session =>
        this._communicationService.ifsGetResults(session.Id).toPromise()
      )
    );
    const runs: any[] = (well as any)?.Runs ?? [];
    return sessions.map((session, index) => {
      const results: IfsResultsResponse | null = details[index]?.Data ?? null;
      const matchingRun = session.RunId
        ? runs.find(r => r?.Id === session.RunId)
        : null;
      const ciData: IfsCiReading[] = (results?.Inputs ?? [])
        .filter(input => input && input.Enabled !== false)
        .map(input => ({
          Depth: input.Depth,
          Inc: input.Inc,
          Az: input.Az ?? null,
          DateTime: input.DateTime ?? null,
        }));
      return {
        RunNumber: matchingRun?.RunNumber ?? null,
        SerialNumber: matchingRun?.SerialNumber ?? null,
        RecordName: session.RecordName,
        Description: session.Description,
        LimitConfig: {
          IncDiffLimit: session.IncDiffLimit,
          DepthIncrement: session.DepthIncrement,
          MinNMeas: session.MinNMeas,
          StartDepth: session.StartDepth,
          TieMWD: session.TieMWD,
          UseAngDiffFilter: session.UseAngDiffFilter,
        },
        CiData: ciData,
      } as DownloadedIfsSessionData;
    });
  }

  /**
   * Replays the IFS sessions embedded in an uploaded Well JSON against the newly-created
   * server well. Uses WellId + RunNumber (+ SerialNumber) as the business key so the server
   * can resolve the fresh Run without needing to know its new Guid.
   */
  private async restoreIfsDataForUploadedWell(
    newWellId: string,
    sessions: DownloadedIfsSessionData[]
  ): Promise<void> {
    if (!newWellId || !sessions?.length) {
      return;
    }
    for (const session of sessions) {
      if (!session?.RunNumber) {
        continue;
      }
      const payload: IfsProcessRequest = {
        Inputs: {
          MwdData: [],
          CiData: session.CiData ?? [],
        },
        WellInfo: {
          WellId: newWellId,
          InsiteWellId: null,
          RunNumber: session.RunNumber,
          SerialNumber: session.SerialNumber ?? null,
          RecordName: session.RecordName ?? null,
          Description: session.Description ?? null,
        },
        LimitConfig: session.LimitConfig,
        StoreInputData: true,
        InputMode: MxSIfsInputMode.Replace,
      };
      try {
        await this._communicationService.ifsProcessIfs(payload).toPromise();
      } catch (err) {
        console.warn(
          `Failed to restore IFS session for run ${session.RunNumber} on well ${newWellId}`,
          err
        );
      }
    }
  }

  private saveJsonToFile(data: any, fileName: string) {
    const jsonBlob = new Blob([this._saveWellService.stringifyWithCircularReferences(data)], {
      type: 'application/json',
    });
    const downloadLink = document.createElement('a');
    downloadLink.href = window.URL.createObjectURL(jsonBlob);
    downloadLink.download = fileName;
    this._notification.success(
      '',
      `${fileName ? fileName : ''}` + ' ' + 'Downloaded Successfully',
      {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 2000,
      }
    );
    document.body.appendChild(downloadLink);
    downloadLink.click();
    document.body.removeChild(downloadLink);
  }

  scrollToIndex(index: number): void {
    this.nzTableComponent?.cdkVirtualScrollViewport?.scrollToIndex(index);
  }

  trackByIndex(_: number, data: any): number {
    return data.index;
  }

  @ViewChild('parentDiv') parentDiv: ElementRef;
  @ViewChild('pdfIframe') pdfIframe: ElementRef;

  @HostListener('window:resize')
  onWindowResize(): void {
    this.updateScrollDimensions();
  }

  ngAfterViewInit(): void {
    // Use requestAnimationFrame to wait for next paint cycle
    // This runs after draggable-modal directive's MutationObserver initial processing
    // but before visible dead space appears
    requestAnimationFrame(() => {
      this.updateScrollDimensions();
    });

    this.nzTableComponent?.cdkVirtualScrollViewport?.scrolledIndexChange
      .pipe(takeUntil(this.destroy$))
      .subscribe((data: number) => { });
  }

  // setTableColumnWidth(){
  //   this.tables.forEach(table => {
  //     const tableElement = table.elementRef.nativeElement as HTMLElement;
  //     const ths: NodeListOf<Element> = tableElement.querySelectorAll('th');

  //     ths.forEach((th, index) => {
  //       const header = this.wellSelectorHeaders.find(header => header.FriendlyName === th.textContent.trim());
  //       if (header && header.Visible) {
  //         const width = header.ColumnWidth + 'px';
  //         this.renderer.setStyle(th, 'width', width);
  //         // Set width for corresponding td elements in the same column
  //         const tds: NodeListOf<Element> = tableElement.querySelectorAll('td:nth-child(' + (index + 1) + ')');
  //         tds.forEach(td => {
  //           this.renderer.setStyle(td, 'width', width);
  //         });
  //       }
  //     });
  //   });
  // }

  /**
   * Validates that imported Cartesian and Geographic coordinates are consistent.
   * Similar to WPF's CheckCoordinatesWhenImport() method.
   * 
   * Compares imported coordinates with converted coordinates:
   * - Converts Cartesian → Geographic and checks if result matches imported Geographic (threshold: 0.001°)
   * - Converts Geographic → Cartesian and checks if result matches imported Cartesian (threshold: 1 unit)
   * 
   * If mismatch detected, prompts user to choose which coordinates to preserve.
   */
  private async checkCoordinatesWhenImport(): Promise<void> {
    const projectionGridSystem = this.validateGeneralForm.get('ProjectionGridSystem')?.value;
    if (!projectionGridSystem || projectionGridSystem.trim() === '') {
      return;
    }

    // Get imported coordinates from form
    const importedNorthing = Number(this.validateGeneralForm.get('Northing')?.value ?? 0);
    const importedEasting = Number(this.validateGeneralForm.get('Easting')?.value ?? 0);
    const importedLatitudeStr = this.validateGeneralForm.get('Latitude')?.value;
    const importedLongitudeStr = this.validateGeneralForm.get('Longitude')?.value;
    const importedLatitude = FormatHelper.ParseGeoLatitudeToDouble(importedLatitudeStr);
    const importedLongitude = FormatHelper.ParseGeoLongitudeToDouble(importedLongitudeStr);
    // Convert Cartesian → Geographic
    let cartesianToGeoCoords = new Coordinates();
    cartesianToGeoCoords.CoordinateType = MxSCoordinateType.Cartesian;
    cartesianToGeoCoords.ProjectionGridSystem = projectionGridSystem;
    cartesianToGeoCoords.Northing = importedNorthing;
    cartesianToGeoCoords.Easting = importedEasting;

    cartesianToGeoCoords = await this.getCoordinatesData(cartesianToGeoCoords);

    if (!cartesianToGeoCoords) {
      return;
    }

    const calculatedLatitude = cartesianToGeoCoords.Latitude;
    const calculatedLongitude = cartesianToGeoCoords.Longitude;
    // Convert Geographic → Cartesian
    let geoToCartesianCoords = new Coordinates();
    geoToCartesianCoords.CoordinateType = MxSCoordinateType.Geographic;
    geoToCartesianCoords.ProjectionGridSystem = projectionGridSystem;
    geoToCartesianCoords.Latitude = importedLatitude;
    geoToCartesianCoords.Longitude = importedLongitude;

    geoToCartesianCoords = await this.getCoordinatesData(geoToCartesianCoords);

    if (!geoToCartesianCoords) {
      return;
    }

    const calculatedNorthing = geoToCartesianCoords.Northing;
    const calculatedEasting = geoToCartesianCoords.Easting;
    // Normalize lat/lon into [0, 360) before comparing (mirrors WPF's Limit360()).
    // Without this, equivalent angles expressed in different conventions
    // (e.g. -176 vs 184, or -38.67 vs 321.33) yield a fake ~360 delta and
    // trigger a spurious mismatch popup. Northing/Easting are NOT normalized
    // (WPF doesn't normalize them either).
    const limit360 = (v: number): number => {
      if (!Number.isFinite(v)) return v;
      const x = v % 360;
      return x < 0 ? x + 360 : x;
    };
    const deltaLatitude = Math.abs(limit360(importedLatitude) - limit360(calculatedLatitude));
    const deltaLongitude = Math.abs(limit360(importedLongitude) - limit360(calculatedLongitude));
    const deltaNorthing = Math.abs(importedNorthing - calculatedNorthing);
    const deltaEasting = Math.abs(importedEasting - calculatedEasting);
    // Thresholds (matching WPF)
    const deltaGeoThreshold = 0.001; // degrees
    const deltaMapThreshold = 1.0;   // units

    const geoMismatch = deltaLatitude > deltaGeoThreshold || deltaLongitude > deltaGeoThreshold;
    const cartesianMismatch = deltaNorthing > deltaMapThreshold || deltaEasting > deltaMapThreshold;

    if (!geoMismatch && !cartesianMismatch) {
      return;
    }
    // Show mismatch prompt
    const message = MessageConstants.CoordinateMismatchMessage.replace('{0}', projectionGridSystem);
    const confirmStatus = await this.getUserConfirmStatusForGridSystem(
      'Coordinate Mismatch',
      message
    ).toPromise();

    if (confirmStatus === 'Yes') {
      // Preserve Cartesian coordinates - recalculate Geographic
      this.validateGeneralForm.get('Latitude')?.setValue(
        FormatHelper.ParseGeoLatitudeToString(calculatedLatitude)
      );
      this.validateGeneralForm.get('Longitude')?.setValue(
        FormatHelper.ParseGeoLongitudeToString(calculatedLongitude)
      );
      this.updateCoordinateFieldsForDisplay();
    } else if (confirmStatus === 'No') {
      // Preserve Geographic coordinates - recalculate Cartesian
      this.validateGeneralForm.get('Northing')?.setValue(calculatedNorthing);
      this.validateGeneralForm.get('Easting')?.setValue(calculatedEasting);
      this.updateCoordinateFieldsForDisplay();
    } else {
      // Cancel - keep both (no conversion)
    }
  }

  private async convertGeographicToCartesian(coordinateType: 'Latitude' | 'Longitude'): Promise<void> {
    const currentLatitude: string = this.validateGeneralForm.controls['Latitude']?.value;
    const currentLongitude: string = this.validateGeneralForm.controls['Longitude']?.value;

    if (coordinateType === 'Latitude') {
      if (currentLatitude === this.previousValues['Latitude']) {
        return;
      }
      const stringLatitude = FormatHelper.ToGeoLatitudeString(currentLatitude, this.isGeoDecimal);
      this.validateGeneralForm.controls['Latitude'].setValue(stringLatitude, { emitEvent: false });
      this.previousValues['Latitude'] = stringLatitude;
    } else {
      if (currentLongitude === this.previousValues['Longitude']) {
        return;
      }
      const stringLongitude = FormatHelper.ToGeoLongitudeString(currentLongitude, this.isGeoDecimal);
      this.validateGeneralForm.controls['Longitude'].setValue(stringLongitude, { emitEvent: false });
      this.previousValues['Longitude'] = stringLongitude;
    }

    // Check if ProjectionGridSystem is set before calling API (matches WPF behavior)
    const projectionGridSystem = this.validateGeneralForm.controls['ProjectionGridSystem']?.value;
    if (!projectionGridSystem || projectionGridSystem === 'Undefined' || projectionGridSystem.trim() === '') {
      console.warn('⚠️ [GEO→CART] ProjectionGridSystem not set. API call skipped. Please select a Grid System first.');
      // Update previous values to prevent repeated warnings
      this.previousValues['Latitude'] = this.validateGeneralForm.controls['Latitude']?.value;
      this.previousValues['Longitude'] = this.validateGeneralForm.controls['Longitude']?.value;
      return;
    }

    let coordinates: Coordinates = new Coordinates();
    coordinates.CoordinateType = MxSCoordinateType.Geographic;
    coordinates.ProjectionGridSystem = projectionGridSystem;
    coordinates.Latitude = FormatHelper.ParseGeoLatitudeToDouble(this.validateGeneralForm.controls['Latitude']?.value);
    coordinates.Longitude = FormatHelper.ParseGeoLongitudeToDouble(this.validateGeneralForm.controls['Longitude']?.value);

    const result = await this.getCoordinatesData(coordinates);
    if (!result) { 
      console.error('🔴 [GEO→CART] API returned null/undefined result');
      return; 
    }

    this.validateGeneralForm.controls['Northing'].setValue(result.Northing, { emitEvent: false });
    this.validateGeneralForm.controls['Easting'].setValue(result.Easting, { emitEvent: false });
    
    this.northingDisplayValue = this.getNorthingValue(result.Northing);
    this.eastingDisplayValue = this.getEastingValue(result.Easting);
    
    this.previousValues['NorthingDisplayValue'] = this.northingDisplayValue;
    this.previousValues['EastingDisplayValue'] = this.eastingDisplayValue;
  }

  private async convertCartesianToGeographic(coordinateType: 'Northing' | 'Easting'): Promise<void> {
    if (coordinateType === 'Northing') {
      if (this.northingDisplayValue === this.previousValues['NorthingDisplayValue']) {
        return;
      }
    } else {
      if (this.eastingDisplayValue === this.previousValues['EastingDisplayValue']) {
        return;
      }
    }

    // Check if ProjectionGridSystem is set before calling API (matches WPF behavior)
    const projectionGridSystem = this.validateGeneralForm.controls['ProjectionGridSystem']?.value;
    if (!projectionGridSystem || projectionGridSystem === 'Undefined' || projectionGridSystem.trim() === '') {
      console.warn('⚠️ [CART→GEO] ProjectionGridSystem not set. API call skipped. Please select a Grid System first.');
      // Update previous values to prevent repeated warnings
      this.previousValues['NorthingDisplayValue'] = this.northingDisplayValue;
      this.previousValues['EastingDisplayValue'] = this.eastingDisplayValue;
      return;
    }

    const unitString = this.getAddonAfterValue();

    const northingMetric = FormatHelper.convertCoordinateMapToMetric(unitString, this.northingDisplayValue);
    const eastingMetric = FormatHelper.convertCoordinateMapToMetric(unitString, this.eastingDisplayValue);
    
    this.validateGeneralForm.controls['Northing'].setValue(northingMetric, { emitEvent: false });
    this.validateGeneralForm.controls['Easting'].setValue(eastingMetric, { emitEvent: false });

    let coordinates: Coordinates = new Coordinates();
    coordinates.CoordinateType = MxSCoordinateType.Cartesian;
    coordinates.ProjectionGridSystem = projectionGridSystem;
    coordinates.Northing = northingMetric;
    coordinates.Easting = eastingMetric;

    const result = await this.getCoordinatesData(coordinates);
    if (!result) { 
      console.error('🔴 [CART→GEO] API returned null/undefined result');
      return; 
    }

    const newLatitude = FormatHelper.ToGeoLatitudeString(result.Latitude.toString(), this.isGeoDecimal);
    const newLongitude = FormatHelper.ToGeoLongitudeString(result.Longitude.toString(), this.isGeoDecimal);
    this.validateGeneralForm.controls['Latitude'].setValue(newLatitude, { emitEvent: false });
    this.validateGeneralForm.controls['Longitude'].setValue(newLongitude, { emitEvent: false });
    this.previousValues['Latitude'] = newLatitude;
    this.previousValues['Longitude'] = newLongitude;

    // Store WGS coordinates from API response (datum transform to WGS84)
    this.validateGeneralForm.controls['WgsLatitude']?.setValue(result.WgsLatitude);
    this.validateGeneralForm.controls['WgsLongitude']?.setValue(result.WgsLongitude);

    this.northingDisplayValue = this.getNorthingValue(result.Northing);
    this.eastingDisplayValue = this.getEastingValue(result.Easting);
    
    this.previousValues['NorthingDisplayValue'] = this.northingDisplayValue;
    this.previousValues['EastingDisplayValue'] = this.eastingDisplayValue;
  }

  async focusFunctionForLatitude() {
    await this.convertGeographicToCartesian('Latitude');
  }

  async focusFunctionForLongitude() {
    await this.convertGeographicToCartesian('Longitude');
  }

  async focusFunctionForCartesian(coordinateType: 'Northing' | 'Easting') {
    await this.convertCartesianToGeographic(coordinateType);
  }

  getNorthingValue(northing: number): number {
    const cartesianUnitOption = this.validateGeneralForm.get('CartesianCordsUnitOption')?.value;
    const unitSystem = Number(this.validateGeneralForm.get('UnitSystem')?.value ?? 0);
    const projectionDescription = this.validateGeneralForm.get('ProjectionDescription')?.value;
    const value = FormatHelper.GetCartCordsValue(northing,
      cartesianUnitOption,
      projectionDescription,
      unitSystem);
    return value;
  }

  getEastingValue(easting: number): number {
    const cartesianUnitOption = this.validateGeneralForm.get('CartesianCordsUnitOption')?.value;
    const unitSystem = Number(this.validateGeneralForm.get('UnitSystem')?.value ?? 0);
    const projectionDescription = this.validateGeneralForm.get('ProjectionDescription')?.value;
    const value = FormatHelper.GetCartCordsValue(easting,
      cartesianUnitOption,
      projectionDescription,
      unitSystem);
    return value;
  }

  formatCartesianValue(value: number, variableName: 'Northing' | 'Easting', well: any): string {
    if (value == null || value === undefined) return '';

    const cartesianUnitOption = well.CartesianCordsUnitOption || 0;
    const unitSystem = well.UnitSystem || 0;
    const projectionDescription = well.ProjectionDescription || '';

    const convertedValue = FormatHelper.GetCartCordsValue(
      value,
      cartesianUnitOption,
      projectionDescription,
      unitSystem
    );

    // Format with 4 decimal places (FormatType 4)
    const decimalFormat = this._unitsHandlingService.getDecimalFormat(unitSystem, 4);
    const formattedValue = convertedValue.toFixed(parseInt(decimalFormat.split('.')[1]) || 4);

    return this._unitsHandlingService.formatNumberNoCommas(parseFloat(formattedValue), unitSystem, 4, variableName);
  }

  //Filter Logic Starts //
  onFiltersChange(columnKey: string, selectedFilterValue: MxSROCOptions | LockOptionsEnum): void {
    if (columnKey === 'ROC') {
      this.selectedROCFilter = selectedFilterValue as MxSROCOptions;
      this.filterROC.forEach(filter => {
        filter.byDefault = filter.value === this.selectedROCFilter;
      });
      this.saveGlobalSettings();
    } else if (columnKey === 'Locked') {
      this.selectedLockFilter = selectedFilterValue as LockOptionsEnum;
      this.filterLock.forEach(filter => {
        filter.byDefault = filter.value === this.selectedLockFilter;
      });
      this.saveGlobalSettings();
    }
    this.applyFilters();
  }

  applyFilters(): void {
    this.filteredWellList = [...this._internalUserCommonService.internalWellListArr];
    this.filteredWellList = this.filterByROC(this.filteredWellList);
    this.filteredWellList = this.filterByLockStatus(this.filteredWellList);
    this.filteredWellList = this.filterBySearchText(this.filteredWellList);

    if (this.sortName && this.sortName.trim() !== '') {
      this.sortFilteredWellList();
      this._internalUserCommonService.markRecentlyUpdatedWells();
      this._internalUserCommonService.sortWellsByLastEditedTime();
    } else {
      this.sortListBasedOnLastEditedTime();
    }
    // this.clearSelection('selectedWell')
    this.cdr.detectChanges();
  }
  filterByROC(wellList: any[]): any[] {
    if (this.selectedROCFilter !== undefined && this.selectedROCFilter !== MxSROCOptions.All) {
      return wellList.filter(item => item['ROC'] === this.selectedROCFilter);
    }
    return wellList;
  }

  filterByLockStatus(wellList: any[]): any[] {
    switch (this.selectedLockFilter) {
      case LockOptionsEnum.MyLocks:
        return wellList.filter(
          item =>
            item.Locked === true &&
            !!item.LockedBy &&
            item.LockedBy.toLowerCase() === this._commonService.userInfo?.email.toLowerCase()
        );
      case LockOptionsEnum.Locked:
        return wellList.filter(item => item.Locked === true);
      case LockOptionsEnum.Unlocked:
        return wellList.filter(item => item.Locked === false);
      default:
        return wellList;
    }
  }

  filterBySearchText(wellList: any[]): any[] {
    const lowerCaseSearchQuery = this.searchText?.trim().toLowerCase();
    if (lowerCaseSearchQuery) {
      return wellList.filter(well => well.Name?.toLowerCase().includes(lowerCaseSearchQuery));
    }
    return wellList;
  }

  sortFilteredWellList(): void {
    if (typeof this.sortName === 'string' && this.sortName.trim() !== '') {
      this.filteredWellList.sort((a, b) => {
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

  sortTableData(params: NzTableQueryParams): void {
    const { sort } = params;
    const currentSort = sort.find(item => item.value !== null);
    this.sortName = (currentSort && currentSort.key) || null;
    this.sortValue = (currentSort && currentSort.value) || null;
    this.applyFilters();
  }

  sortListBasedOnLastEditedTime(): void {
    this.filteredWellList.sort((a, b) => {
      const timeA = new Date(a.LastEditedTime).getTime();
      const timeB = new Date(b.LastEditedTime).getTime();
      return timeB - timeA;
    });
  }

  onSearchInputChange(): void {
    this.applyFilters();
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
        const allHeaders = this._jsonService.wellSelectorsHeaderDefaultArr
          .filter(header => header.columnKey !== 'SerialNumber')
          .map(header => ({
            key: header.columnKey,
            title: header.FriendlyName || 'Unknown Title',
            direction: header.Visible ? 'right' : 'left',
          }));

        const rightItems = allHeaders.filter(h => h.direction === 'right');
        const leftItems = allHeaders.filter(h => h.direction === 'left');
        leftItems.sort((a, b) => a.title.localeCompare(b.title));

        this._jsonService.headersList = [...leftItems, ...rightItems];

        //this._jsonService.headersList = _.cloneDeep(this._jsonService.wellSelectorsHeaderDefaultArr);
        this._jsonService.wellSelectorsHeaderTempArr = _.cloneDeep(
          this._jsonService.wellSelectorsHeaderDefaultArr
        );
        this.checkTransferListModified();
        //const visibleHeaders = this._jsonService.wellSelectorsHeaderDefaultArr.filter(header => header.Visible);
        //localStorage.setItem('wellListColumns', JSON.stringify(visibleHeaders));
      }
    });
    this.isTransferChanged = true;
  }

  onSettingsColumns() {
    // Sl.No (SerialNumber) is always pinned first — exclude from transfer list
    const rightHeaders = this._jsonService.wellSelectorHeaders
      .filter(h => h.Visible && h.columnKey !== 'SerialNumber')
      .map(header => ({
        key: header.columnKey,
        title: header.FriendlyName || 'Unknown Title',
        direction: 'right' as any
      }));
    const leftHeaders = this._jsonService.wellSelectorHeaders
      .filter(h => !h.Visible && h.columnKey !== 'SerialNumber')
      .map(header => ({
        key: header.columnKey,
        title: header.FriendlyName || 'Unknown Title',
        direction: 'left' as any
      }))
      .sort((a, b) => a.title.localeCompare(b.title));
    this._jsonService.headersList = [...leftHeaders, ...rightHeaders];
    this._jsonService.wellSelectorsHeaderTempArr = _.cloneDeep(this._jsonService.wellSelectorHeaders);
    this.isonColumnOptionVissible = true;
    this.checkTransferListModified();
  }

  openUserGuide() {
    this.isHelpModalVisible = true;
  }

  closeHelpModal() {
    this.isHelpModalVisible = false;
  }

  toggleHelpTOC() {
    this.isHelpTOCVisible = !this.isHelpTOCVisible;
  }

  change(transferredList: TransferChange): void {
    this.isTransferChanged = true;

    const movedKeys = new Set(transferredList.list.map((item: TransferItem) => item['key']));

    // Snapshot of existing right items BEFORE direction update, to preserve their order
    const existingRightItems = this._jsonService.headersList.filter(
      i => (i as any).direction === 'right' && !movedKeys.has(i['key'])
    );

    // Update direction for transferred items
    transferredList.list.forEach((item: TransferItem) => {
      const index = this._jsonService.headersList.findIndex(x => x['key'] === item['key'] || x['title'] === item['title']);
      if (index > -1) {
        (this._jsonService.headersList[index] as any).direction =
          transferredList.to === 'right' ? 'right' : 'left';
      }
    });

    const leftItems = this._jsonService.headersList.filter(i => (i as any).direction === 'left');
    leftItems.sort((a, b) => a.title.localeCompare(b.title));

    if (transferredList.to === 'right') {
      // New items appended at the BOTTOM of the right list
      const newlyAdded = this._jsonService.headersList.filter(
        i => (i as any).direction === 'right' && movedKeys.has(i['key'])
      );
      this._jsonService.headersList = [...leftItems, ...existingRightItems, ...newlyAdded];
    } else {
      // Moving back to left: existing right items keep their order
      this._jsonService.headersList = [...leftItems, ...existingRightItems];
    }

    this.checkTransferListModified();
  }

  checkTransferListModified(): void {
    // Compare headersList direction against defaults
    const isModified = this._jsonService.wellSelectorsHeaderDefaultArr.some(original => {
      const listItem = this._jsonService.headersList.find(h => h['key'] === original.columnKey);
      return listItem && ((listItem as any).direction === 'right') !== original.Visible;
    });
    this.isTransferListModified.set(isModified);
  }

  get hasSelectedRightItem(): boolean {
    return this._jsonService.headersList.some(item => (item as any).direction === 'right' && (item as any).checked);
  }

  get exactlyOneSelectedRightItem(): boolean {
    const selected = this._jsonService.headersList.filter(
      item => (item as any).direction === 'right' && (item as any).checked
    );
    return selected.length === 1;
  }

  moveUp(): void {
    const rightItems = this._jsonService.headersList.filter(i => (i as any).direction === 'right');
    const selected = rightItems.filter(i => (i as any).checked);
    if (selected.length !== 1) return;

    const currentIndex = rightItems.findIndex(i => i['key'] === selected[0]['key']);
    if (currentIndex <= 0) return;

    [rightItems[currentIndex - 1], rightItems[currentIndex]] =
      [rightItems[currentIndex], rightItems[currentIndex - 1]];

    const leftItems = this._jsonService.headersList.filter(i => (i as any).direction === 'left');
    this._jsonService.headersList = [...leftItems, ...rightItems];
    this.isTransferChanged = true;
  }

  moveDown(): void {
    const rightItems = this._jsonService.headersList.filter(i => (i as any).direction === 'right');
    const selected = rightItems.filter(i => (i as any).checked);
    if (selected.length !== 1) return;

    const currentIndex = rightItems.findIndex(i => i['key'] === selected[0]['key']);
    if (currentIndex >= rightItems.length - 1) return;

    [rightItems[currentIndex + 1], rightItems[currentIndex]] =
      [rightItems[currentIndex], rightItems[currentIndex + 1]];

    const leftItems = this._jsonService.headersList.filter(i => (i as any).direction === 'left');
    this._jsonService.headersList = [...leftItems, ...rightItems];
    this.isTransferChanged = true;
  }

  filterOption(inputValue: string, item: TransferItem): boolean {
    return item.title.toLowerCase().includes(inputValue.toLowerCase());
  }

  onSubmitColumOptions() {
    const rightItems = this._jsonService.headersList.filter(x => (x as any).direction === 'right');
    if (rightItems.length === 0) {
      this.modal.confirm({
        nzTitle: 'MaxSurvey',
        nzContent: 'Choose at least one column.',
        nzOkText: 'OK',
        nzCancelText: null,
        nzIconType: 'exclamation-circle'
      });
      return;
    }

    // Rebuild wellSelectorHeaders: Sl.No always first, then right items in order, then left (hidden)
    const leftItems = this._jsonService.headersList.filter(x => (x as any).direction === 'left');
    const reorderedHeaders: any[] = [];

    // Always keep SerialNumber pinned at position 0
    const slNoHeader = this._jsonService.wellSelectorHeaders.find(h => h.columnKey === 'SerialNumber');
    if (slNoHeader) reorderedHeaders.push({ ...slNoHeader, Visible: true, Order: 0 });

    rightItems.forEach((item, idx) => {
      if (item['key'] === 'SerialNumber') return; // Skip SerialNumber as it's already added
      const header = this._jsonService.wellSelectorHeaders.find(h => h.columnKey === item['key']);
      if (header) reorderedHeaders.push({ ...header, Visible: true, Order: idx + 1 });
    });
    leftItems.forEach(item => {
      const header = this._jsonService.wellSelectorHeaders.find(h => h.columnKey === item['key']);
      if (header) reorderedHeaders.push({ ...header, Visible: false });
    });

    this._jsonService.wellSelectorHeaders = reorderedHeaders;
    this._jsonService.wellSelectorsHeaderTempArr = _.cloneDeep(reorderedHeaders);
    this._jsonService.headersList = reorderedHeaders.map(header => ({
      key: header.columnKey,
      title: header.FriendlyName || 'Unknown Title',
      direction: header.Visible ? 'right' : 'left',
    }));

    this.isonColumnOptionVissible = false;
    this.isTransferChanged = false;

    // Persist the updated column order and visibility to global state
    this.saveGlobalSettings();
  }

  onColumnOptionCancel() {
    this.isonColumnOptionVissible = false;
    // this._jsonService.headersList = _.cloneDeep(this._jsonService.usersTempList);
    this._jsonService.headersList = this._jsonService.wellSelectorHeaders.map(header => ({
      key: header.columnKey,
      title: header.FriendlyName || 'Unknown Title',
      direction: header.Visible ? 'right' : 'left',
    }));
    this._jsonService.wellSelectorsHeaderTempArr = _.cloneDeep(
      this._jsonService.wellSelectorHeaders
    );
  }

  // resize //

  contentHeight = 200;
  id = -1;
  siderWidth = 280;

  onContentResize({ height }: NzResizeEvent): void {
    cancelAnimationFrame(this.id);
    this.id = requestAnimationFrame(() => {
      // this.setTableHeight();
      this.contentHeight = height!;
      this.saveHomeDashboardPanelHeight();
      this.updateScrollDimensions();
    });
  }

  /**
   * Save dashboard panel height to global state so it persists across page switches
   */
  private saveHomeDashboardPanelHeight(): void {
    const email = this._commonService.userInfo?.email;
    if (!email) return;

    const globalSettings = this._userStateService.getCachedGlobalSettings() || {} as GlobalSettings;
    globalSettings.homeDashboardPanelHeight = this.contentHeight;
    this._userStateService.saveGlobalState(email, globalSettings);
  }

  /**
   * Restore dashboard panel height from global state
   */
  private restoreHomeDashboardPanelHeight(): void {
    const globalSettings = this._userStateService.getCachedGlobalSettings();
    if (globalSettings?.homeDashboardPanelHeight && globalSettings.homeDashboardPanelHeight > 0) {
      this.contentHeight = globalSettings.homeDashboardPanelHeight;
    }
  }

  onSideResize({ width }: NzResizeEvent): void {
    cancelAnimationFrame(this.id);
    this.id = requestAnimationFrame(() => {
      this.siderWidth = width!;
    });
  }

  // setTableHeight() {
  //   setTimeout(() => {
  //     const parentHeight = this.parentDiv.nativeElement.offsetHeight;
  //     const tableHeight = `calc(${parentHeight}px - 75px)`;
  //     this._internalUserCommonService.tableHeight = { y: tableHeight };
  //   }, 300);

  // }

  /**
   * Get unit string for a CartesianCordsUnitOption value
   * @param unitOption - 0=Auto, 1=Meters, 2=Feet, 3=USFeet
   * @returns Unit string ('m', 'ft', 'usft')
   */
  private getUnitStringForOption(unitOption: number): string {
    const unitSystem = Number(this.validateGeneralForm.get('UnitSystem')?.value ?? 0);
    const projectionDescription = this.validateGeneralForm.get('ProjectionDescription')?.value || '';

    // If Auto (0) or null/undefined, determine from ProjectionDescription or fallback to UnitSystem
    if (unitOption == null || unitOption === 0) {
      const parseResult = FormatHelper.tryParseDescription(projectionDescription);
      if (parseResult.success) {
        switch (parseResult.option) {
          case 1: return 'm';      // Metric
          case 2: return 'ft';     // English (feet)
          case 3: return 'usft';   // USFeet
          default: return unitSystem === 1 ? 'm' : 'ft';
        }
      }
      // Fall back to UnitSystem when no ProjectionDescription
      return unitSystem === 1 ? 'm' : 'ft';
    }

    // Explicit unit option selected
    switch (unitOption) {
      case 1: return 'm';      // meters
      case 2: return 'ft';     // feet
      case 3: return 'usft';   // USfeet
      default: return unitSystem === 1 ? 'm' : 'ft';
    }
  }

  getAddonAfterValue(): string {
    let unitSystem = 0;
    let cartesianUnitOption = 0;
    let projectionDescription = '';

    // Get values from form or table context
    if (this.validateGeneralForm) {
      unitSystem = Number(this.validateGeneralForm.get('UnitSystem')?.value ?? 0);
      cartesianUnitOption = this.validateGeneralForm.get('CartesianCordsUnitOption')?.value;
      projectionDescription = this.validateGeneralForm.get('ProjectionDescription')?.value || '';
    } else if (this.selectedWell && this.selectedWell.length > 0) {
      const well = this.selectedWell[0];
      unitSystem = well.UnitSystem || 0;
      cartesianUnitOption = well.CartesianCordsUnitOption || 0;
      projectionDescription = well.ProjectionDescription || '';
    }

    // If CartesianCordsUnitOption is Auto (0), check ProjectionDescription first
    if (cartesianUnitOption === 0) {
      // Try to parse unit from ProjectionDescription
      const parseResult = FormatHelper.tryParseDescription(projectionDescription);
      if (parseResult.success) {
        let unitString = '';
        switch (parseResult.option) {
          case 1: unitString = 'm'; break;      // Metric
          case 2: unitString = 'ft'; break;     // English (feet)
          case 3: unitString = 'usft'; break;   // USFeet
          default: unitString = unitSystem === 1 ? 'm' : 'ft';
        }
        return unitString;
      }
      // Fall back to UnitSystem when no ProjectionDescription
      return unitSystem === 1 ? 'm' : 'ft';
    }

    // Otherwise use the explicit CartesianCordsUnitOption setting
    let explicitUnit = '';
    switch (cartesianUnitOption) {
      case 1: explicitUnit = 'm'; break;      // meters
      case 2: explicitUnit = 'ft'; break;     // feet
      case 3: explicitUnit = 'usft'; break;   // USfeet
      default: explicitUnit = 'ft';    // fallback
    }
    return explicitUnit;
  }

  getCoordinateDecimalPlaces(): number {
    if (!this.validateGeneralForm) {
      return 2; // Default fallback
    }
    const unitSystem = Number(this.validateGeneralForm.get('UnitSystem')?.value ?? 0);
    // English (0) = 2 decimals, Metric (1) = 3 decimals
    return unitSystem === 1 ? 3 : 2;
  }

  copySurveys(withPrecision: boolean) {
    const visibleHeaders = this._jsonService.wellSelectorHeaders.filter(header => header.Visible);

    const headerRow = visibleHeaders
      .map(header => {
        const nameWithUnit = header.UnitName
          ? `${header.FriendlyName} (${header.UnitName})`
          : header.FriendlyName;
        return nameWithUnit;
      })
      .join('\t');

    const clipboardData = this.selectedWell
      .map(well => {
        return visibleHeaders
          .map(header => {
            const variable = header.Variable;
            const enumType = header.EnumName;
            const formatType = header.FormatType;
            const IsDateFormat = header.IsDateFormat;

            const keys = variable.split('.');
            let value: Well | string | number = well;
            for (const key of keys) {
              if (key == 'RunNumber') {
                let run =
                  this._internalUserCommonService.selectedWellDataForInternalUser?.Runs.find(
                    x => x.Id == well.RunNumber
                  );
                value = run?.RunNumber ?? '';
                break;
              }
              value = value?.[key];
            }

            if (value === null || value === undefined) {
              return '';
            }

            if (enumType) {
              return this[enumType]?.[value] || '';
            }

            if (formatType && typeof value === 'number' && withPrecision) {
              return value.toFixed(formatType);
            }

            if (IsDateFormat) {
              return this._internalUserCommonService.formatDateToDDMMMYY(value) || '';
            }

            return value;
          })
          .join('\t');
      })
      .join('\n');

    const dataWithHeaders = `${headerRow}\n${clipboardData}`;

    navigator.clipboard
      .writeText(dataWithHeaders)
      .then(() => {
        this._notification.success('', 'Wells Copied to Clipboard', {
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

  // formatToDecimal(controlName: string, decimal: number) {
  //  const control = this.validateGeneralForm.get(controlName);
  //   if (control && control.value) {
  //       const value = parseFloat(control.value);
  //       if (!isNaN(value)) {
  //           control.setValue(value.toFixed(decimal));
  //       }
  //   }
  // }

  formatToDecimal(controlName: string, decimal: number) {
    const control = this.validateGeneralForm.get(controlName);
    if (control) {
      const value = parseFloat(control.value);
      if (control.value === null || control.value === '') {
        const defaultValue = this.getDefaultValueForField(controlName);
        control.setValue(defaultValue);
      } else if (isNaN(value)) {
        control.setValue((0).toFixed(decimal));
      } else {
        control.setValue(value.toFixed(decimal));
      }
    }
  }


  getDefaultValueForField(controlName: string): any {
    const defaultValues = {
      GtQcLimit: '0.0030',
      BtDipQcLimit: 300,
      BtQcLimit: 225,
      LowAzimuthQcLimit: 0.01,
      DipQcLimit: '0.250',
      HighAzimuthQcLimit: 0.02,
      IsEnableStaticQc: true,
      MeasuredDepth: '0.00',
      Inclination: '0.00',
      Azimuth: '0.00',
      TVD: '0.00',
      NSDeparture: '0.00',
      EWDeparture: '0.00',
      MagDip: '0.000',
      MagFieldStrength: '0',
    };

    return defaultValues[controlName] || '';
  }

  updatePreviousValueOnBlur(controlName: string, value: any) {
    const control = this.validateGeneralForm.get(controlName);
    if (control) {
      if (control.value !== '') {
        this.previousValues[controlName] = control.value;
      }
    }
  }

  onBlurDeclination(inputValue: string | null) {
    // Apply formatting to 3 decimal places on blur
    const declinationControl = this.validateGeneralForm.get('Declination');
    if (declinationControl) {
      const value = Number.parseFloat(inputValue || '0').toFixed(3);
      declinationControl.setValue(value);
    }
  }

  setDefaultIfEmpty(controlName: string) {
    const control = this.validateGeneralForm.get(controlName);
    if (control) {
      const currentValue = control.value;
      const previousValue = this.previousValues[controlName];
      const formattedPreviousValue = previousValue ? parseFloat(previousValue).toFixed(3) : '0.000';
      control.patchValue(currentValue ? currentValue : formattedPreviousValue);
    }
  }

  tableScroll = { x: '1200px', y: '200px' };
  async updateScrollDimensions() {
    const wellPageDiv = document.getElementById('parentDiv');
    let contentDivHeight = wellPageDiv ? wellPageDiv.clientHeight : window.innerHeight;
    if (this._internalUserCommonService.internalUserdashboardCardCount > 0) {
      const storedSettings = JSON.parse(localStorage.getItem('uiSettings'));
      if (storedSettings) {
        if (storedSettings.dashboardView == 'Top' || storedSettings.dashboardView == 'Bottom') {
          this.tableScroll = { x: '1200px', y: contentDivHeight - 70 + 'px' };
        } else {
          this.tableScroll = { x: '1200px', y: contentDivHeight - 70 + 'px' };
        }
      }
    } else {
      this.tableScroll = { x: '1200px', y: contentDivHeight - 70 + 'px' };
    }
  }


  updateContentHeight() {
    this._internalUserCommonService.updateContentHeight
      .pipe(takeUntil(this.destroy$))
      .subscribe(data => {
      if (data) {
        // Initial update after DOM settles
        setTimeout(() => {
          this.updateScrollDimensions();
        }, 300);
        
        // Secondary update to catch any delayed layout changes
        setTimeout(() => {
          this.updateScrollDimensions();
        }, 500);
    }
    });
  }

  subscribeNotification(wellName: string, message: string) {
    this._notification.success('', `'${wellName ? wellName : ''} '` + '&nbsp;' + ` ${message}`, {
      nzClass: 'notification-class',
      nzPlacement: 'topRight',
      nzDuration: 2000,
    });
  }

  sortData(sortKey: string, sortOrder: string) {
    this._jsonService.magneticModelInfo = [...this._jsonService.magneticModelInfo].sort((a, b) => {
      const valueA = a[sortKey];
      const valueB = b[sortKey];

      if (sortOrder === 'ascend') {
        return valueA > valueB ? 1 : valueA < valueB ? -1 : 0;
      } else if (sortOrder === 'descend') {
        return valueA < valueB ? 1 : valueA > valueB ? -1 : 0;
      }
      return 0;
    });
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

  getUserConfirmStatusForGridSystem(title: string, content: string): Observable<string> {
    const confirmSubject = new Subject<string>();
    const modal: NzModalRef = this._modalService.create({
      nzTitle: title,
      nzContent: content,
      nzFooter: [
        {
          label: 'Yes',
          type: 'default',
          onClick: () => {
            confirmSubject.next('Yes');
            confirmSubject.complete();
            modal.destroy();
          },
        },
        {
          label: 'No',
          type: 'default',
          onClick: () => {
            confirmSubject.next('No');
            confirmSubject.complete();
            modal.destroy();
          },
        },
        {
          label: 'Cancel',
          type: 'primary',
          onClick: () => {
            confirmSubject.next('Cancel');
            confirmSubject.complete();
            modal.destroy();
          },
        },
      ],
    });
    return confirmSubject.asObservable();
  }

  selectedTabIndex = 0;
  tabs = [
    { title: 'General' },
    { title: 'Location' },
    { title: 'Magnetic Reference' },
    { title: 'Tie - In' },
    { title: 'QC Limits' },
  ];

  selectTab(index: number): void {
    this.selectedTabIndex = index;
  }

  get isModalVisible(): boolean {
    return this.isAddWellModalVisible || this.isEditWellModalVisible;
  }

  // selectDefaultWell() {
  //   this.selectedWell.push(this.filteredWellList[0])
  // }
  initActionFromHorizontalMenu() {
    this._internalUserCommonService.triggerEventFromHorizontalMenu
      .pipe(takeUntil(this.destroy$))
      .subscribe(action => {
        switch (action) {
          case 'newWell':
            this.addNew_Well();
            break;
          // case 'openWell':
          //   this.openWell();
            break;
          case 'deleteWell':
            this.deleteConfirmPopUp();
            break;
          case 'editWell':
            this.editWell();
            break;
          case 'uploadWell':
            if (this.fileInput) {
              this.fileInput.nativeElement.click();
            }
            break;
          // Add other cases as necessary
          default:
            break;
        }
      });
  }

  // Right Menu refactor code //

  selectedWell: Array<Well> = new Array<Well>();
  showMenu = false;
  menuPosition = { x: 0, y: 0 };

  // Drag selection
  private dragStartIdx: number = -1;
  private dragPreservedSelection: any[] = []; // Preserved selection for Ctrl+Drag batch select
  private wasDragging = false; // Differentiates Ctrl+Click from Ctrl+Drag

  @HostListener('document:click')
  isContextMenuOpen = false;
  onRightClick(
    event: MouseEvent,
    rowData: any,
    rowIndex: number,
    selectedVariable: string,
    tableData: any
  ) {
    if (event) {
      event.preventDefault();
      this.isContextMenuOpen = true;
      const tableBody = document.querySelector('.cdk-virtual-scroll-viewport') as HTMLElement;
      if (tableBody) {
        tableBody.style.overflow = 'hidden';
      }
      if (this[selectedVariable] && this[selectedVariable].length <= 1) {
        this.contextMenuService.selectRow(event, rowData, rowIndex, tableData);
        this[selectedVariable] = this.contextMenuService.getSelectedData();
        this._internalUserCommonService.multiWellIFR1(this.selectedWell);
      }

      this.contextMenuService.openMenu(event);
      this.showMenu = this.contextMenuService.showMenu;
      this.menuPosition = this.contextMenuService.menuPosition;
      if (selectedVariable === 'selectedWell') {
        this._internalUserCommonService.userSelectedWells = this.selectedWell;
      }
    }
  }
  @HostListener('document:click', ['$event'])
  onGlobalClick(event: MouseEvent) {
    const target = event.target as HTMLElement;
    if (!target.closest('.custom-context-menu')) {
      this.isContextMenuOpen = false;
      const tableBody = document.querySelector('.cdk-virtual-scroll-viewport') as HTMLElement;
      if (tableBody) {
        tableBody.style.overflow = 'auto'; // Restore scrolling
      }
    }
  }

  @HostListener('document:keydown', ['$event'])
  onKeyDown(event: KeyboardEvent) {
    // Check if Ctrl+A is pressed (or Cmd+A on Mac)
    if ((event.ctrlKey || event.metaKey) && event.key === 'a') {
      const target = event.target as HTMLElement;
      // Check if the focus is within the table or parent div
      const isInTable = target.closest('.original-table') || target.closest('#parentDiv');

      if (isInTable && this.filteredWellList && this.filteredWellList.length > 0) {
        event.preventDefault(); // Prevent default browser select all behavior
        this.selectAllRows();
      }
    }
  }
  hideMenu() {
    this.contextMenuService.closeMenu();
    this.showMenu = false;
  }
  onSelectRow(
    event: MouseEvent,
    rowData: any,
    rowIndex: number,
    selectedVariable: string,
    tableData: any
  ) {
    this.showMenu = false;

    // Check if Ctrl key is pressed for toggle selection
    if (event.ctrlKey) {
      // If a Ctrl+Drag just occurred, skip toggle — drag already handled selection
      if (this.wasDragging) {
        this.wasDragging = false;
        if (selectedVariable === 'selectedWell') {
          this._internalUserCommonService.userSelectedWells = this.selectedWell;
        }
        this._internalUserCommonService.multiWellIFR1(this.selectedWell);
        return;
      }
      // Toggle selection: add if not selected, remove if already selected
      const index = this[selectedVariable].indexOf(rowData);
      if (index > -1) {
        // Already selected, remove it
        this[selectedVariable].splice(index, 1);
      } else {
        // Not selected, add it
        this[selectedVariable].push(rowData);
      }
    } else {
      // Normal click without Ctrl - use existing behavior
      this.contextMenuService.selectRow(event, rowData, rowIndex, tableData);
      this[selectedVariable] = this.contextMenuService.getSelectedData();
    }

    // Update the service property so horizontal menu can access the same selected wells
    if (selectedVariable === 'selectedWell') {
      this._internalUserCommonService.userSelectedWells = this.selectedWell;
    }

    this._internalUserCommonService.multiWellIFR1(this.selectedWell);
  }

  clearSelection(selectedVariable: string): void {
    this[selectedVariable] = [];

    // Clear the service property when clearing selectedWell
    if (selectedVariable === 'selectedWell') {
      this._internalUserCommonService.userSelectedWells = [];
    }
  }

  isSelected(rowData: any, selectedVariable: string): boolean {
    return this[selectedVariable].includes(rowData);
  }

  selectAllRows(): void {
    // Select all wells from the filtered list
    this.selectedWell = [...this.filteredWellList];

    // Update the service property
    this._internalUserCommonService.userSelectedWells = this.selectedWell;

    // Update multi-well IFR1
    this._internalUserCommonService.multiWellIFR1(this.selectedWell);
  }

  // Right Menu refactor code //

  onPaste(event: ClipboardEvent): void {
    const pastedText = event.clipboardData?.getData('text');
    this.searchText = pastedText;
    this.applyFilters();
    event.preventDefault();
  }

  getDecimalFormat(header: any, currentWellUnitSystem: number): string {
    return this._unitsHandlingService.getDecimalFormat(currentWellUnitSystem, header.FormatType);
  }
  formatValueNoCommas(value: any, header: any, currentWellUnitSystem: number): string {
    if (value == null || value == undefined) return '';
    const numericValue = parseFloat(value);
    if (isNaN(numericValue)) return value.toString();

    return this._unitsHandlingService.formatNumberNoCommas(numericValue, currentWellUnitSystem, header.FormatType, header.FriendlyName);
  }

  getUnitSystem(): number {
    if (this.selectedWell.length == 0) {
      return 0;
    }
    else {
      return this.selectedWell[0].UnitSystem;
    }
  }

 onDatabaseCompareOkFromComponent(mergedWellData: any) {
    // Handle Database Compare OK - just update the form with merged data
    // The Apply button already merged the data in the modal display
    // OK button should just update the form fields with the merged values
    
    if (!mergedWellData) return;
    
    // Simply update the form with the merged data (which includes both original + InSite changes)
    this.updateFormWithMergedData(mergedWellData);
    
    // Note: We don't reload from database or open edit modal
    // The user can see the updated form and decide to save or continue editing
  }
  private updateFormWithMergedData(data: any): void {
    // Update the form fields with merged data - ALWAYS update, even if empty
    // Populate country and district dropdowns first before setting values
    if (data.Region && _.has(this._jsonService.regionEntireList, data.Region)) {
      this.selectedCountries = _.get(this._jsonService.regionEntireList, data.Region);
      this.countrys = _.keys(this.selectedCountries);
    }
    
    if (data.Country && this.selectedCountries && _.has(this.selectedCountries, data.Country)) {
      this.districts = _.get(this.selectedCountries, data.Country).sort();
    }
    
    // Set all fields, including empty ones
    this.validateGeneralForm.get('Name')?.setValue(data.Name || '');
    this.validateGeneralForm.get('InsiteWellId')?.setValue(data.InsiteWellId || '');
    this.validateGeneralForm.get('WellType')?.setValue(data.WellType !== undefined ? data.WellType : 0);
    this.validateGeneralForm.get('Region')?.setValue(data.Region || '');
    this.validateGeneralForm.get('Country')?.setValue(data.Country || '');
    this.validateGeneralForm.get('District')?.setValue(data.District || '');
    this.validateGeneralForm.get('Customer')?.setValue(data.Customer || '');
    this.validateGeneralForm.get('Company')?.setValue(data.Company || '');
    this.validateGeneralForm.get('FieldName')?.setValue(data.FieldName || '');
    this.validateGeneralForm.get('Rig')?.setValue(data.Rig || '');
    this.validateGeneralForm.get('JobNumber')?.setValue(data.JobNumber || '');
    this.validateGeneralForm.get('APINumber')?.setValue(data.APINumber || '');
    const incomingUnitSystem = data.UnitSystem !== undefined ? Number(data.UnitSystem) : 0;
    this.validateGeneralForm.get('UnitSystem')?.setValue(incomingUnitSystem, { emitEvent: false });
    this.validateGeneralForm.get('TimeZone')?.setValue(data.TimeZone || '');
    
    // Location fields - handle numbers including 0
    this.validateGeneralForm.get('Elevation')?.setValue(data.Elevation !== undefined && data.Elevation !== null ? Number(data.Elevation).toFixed(2) : '0.00');
    this.validateGeneralForm.get('Northing')?.setValue(data.Northing !== undefined && data.Northing !== null ? Number(data.Northing) : 0);
    this.validateGeneralForm.get('Easting')?.setValue(data.Easting !== undefined && data.Easting !== null ? Number(data.Easting) : 0);
    
    if (data.Latitude !== undefined && data.Latitude !== null) {
      // If already a DMS string (from form.value), use directly; if numeric, parse to DMS
      const latValue = typeof data.Latitude === 'string' ? data.Latitude : FormatHelper.ParseGeoLatitudeToString(data.Latitude);
      this.validateGeneralForm.get('Latitude')?.setValue(latValue || '0° 0\' 0.0000" N');
    } else {
      this.validateGeneralForm.get('Latitude')?.setValue('0° 0\' 0.0000" N');
    }
    
    if (data.Longitude !== undefined && data.Longitude !== null) {
      // If already a DMS string (from form.value), use directly; if numeric, parse to DMS
      const lonValue = typeof data.Longitude === 'string' ? data.Longitude : FormatHelper.ParseGeoLongitudeToString(data.Longitude);
      this.validateGeneralForm.get('Longitude')?.setValue(lonValue || '0° 0\' 0.0000" E');
    } else {
      this.validateGeneralForm.get('Longitude')?.setValue('0° 0\' 0.0000" E');
    }
    
    this.validateGeneralForm.get('NorthReference')?.setValue(data.NorthReference !== undefined ? data.NorthReference : 0);
    this.validateGeneralForm.get('ProjectionGridSystem')?.setValue(data.ProjectionGridSystem || '');
    this.validateGeneralForm.get('ProjectionDescription')?.setValue(data.ProjectionDescription || '');
    this.validateGeneralForm.get('ProjectionReference')?.setValue(data.ProjectionReference || '');
    this.validateGeneralForm.get('ProjectionGroup')?.setValue(data.ProjectionGroup || '');
    
    // Magnetic Reference fields
    const mergedMagFieldStrength = data.MagFieldStrength ?? data.BTotal ?? 0;
    const mergedMagDip = data.MagDip ?? data.Dip ?? 0;
    
    // Preserve existing MagneticModel if InSite data is empty
    const currentMagneticModel = this.validateGeneralForm.get('MagneticModel')?.value;
    if (data.MagneticModel && data.MagneticModel.trim() !== '') {
      this.validateGeneralForm.get('MagneticModel')?.setValue(data.MagneticModel);
    } else if (currentMagneticModel) {
      // Keep existing value if InSite data is empty
      this.validateGeneralForm.get('MagneticModel')?.setValue(currentMagneticModel);
    } else {
      this.validateGeneralForm.get('MagneticModel')?.setValue('');
    }
    
    this.validateGeneralForm.get('MagneticCalcDate')?.setValue(data.MagneticCalcDate || null);
    this.validateGeneralForm.get('Declination')?.setValue(
      data.Declination !== undefined && data.Declination !== null ? Number(data.Declination).toFixed(3) : '0.000'
    );
    this.validateGeneralForm.get('MagDip')?.setValue(Number(mergedMagDip).toFixed(3));
    this.validateGeneralForm.get('MagFieldStrength')?.setValue(Number(mergedMagFieldStrength).toFixed(0));
    this.validateGeneralForm.get('GridConvergence')?.setValue(
      data.GridConvergence !== undefined && data.GridConvergence !== null ? Number(data.GridConvergence).toFixed(3) : '0.000'
    );
    this.validateGeneralForm.get('ProjectionCentralMeridian')?.setValue(
      data.ProjectionCentralMeridian !== undefined && data.ProjectionCentralMeridian !== null ? Number(data.ProjectionCentralMeridian).toFixed(3) : '0.000'
    );
    this.validateGeneralForm.get('MagDataSource')?.setValue(data.MagDataSource || '');
    this.onChangeNorthReference();
    this.formatToDecimal('TotalCorrection', 3);
    
    // Tie-In fields - format with 2 decimal places
    this.validateGeneralForm.get('MeasuredDepth')?.setValue(data.MeasuredDepth !== undefined && data.MeasuredDepth !== null ? Number(data.MeasuredDepth).toFixed(2) : '0.00');
    this.validateGeneralForm.get('Inclination')?.setValue(data.Inclination !== undefined && data.Inclination !== null ? Number(data.Inclination).toFixed(2) : '0.00');
    this.validateGeneralForm.get('Azimuth')?.setValue(data.Azimuth !== undefined && data.Azimuth !== null ? Number(data.Azimuth).toFixed(2) : '0.00');
    this.validateGeneralForm.get('TVD')?.setValue(data.TVD !== undefined && data.TVD !== null ? Number(data.TVD).toFixed(2) : '0.00');
    this.validateGeneralForm.get('NSDeparture')?.setValue(data.NSDeparture !== undefined && data.NSDeparture !== null ? Number(data.NSDeparture).toFixed(2) : '0.00');
    this.validateGeneralForm.get('EWDeparture')?.setValue(data.EWDeparture !== undefined && data.EWDeparture !== null ? Number(data.EWDeparture).toFixed(2) : '0.00');

    if (incomingUnitSystem === 1) {
      this.convertDepthFieldsOnUnitChange(0, 1);
    }

    this.previousUnitSystem = incomingUnitSystem;
    
    // Update coordinate display values for Northing/Easting
    this.updateCoordinateFieldsForDisplay();

    // If ProjectionGridSystem is set, fetch the authoritative zone data from API.
    // This ensures ProjectionDescription (which drives the unit label in Auto mode)
    // is correct even when InSite returned stale/empty data.
    // The callback in updateProjectionFieldsWithCorrectZoneData will call
    // updateCoordinateFieldsForDisplay() again with the correct ProjectionDescription.
    const projGridSystem = data.ProjectionGridSystem;
    if (projGridSystem && projGridSystem.trim() !== '' && projGridSystem !== 'Undefined') {
      this.updateProjectionFieldsWithCorrectZoneData(projGridSystem);
    }

    // Validate coordinate consistency after Query Insite import
    // Check if Cartesian and Geographic coordinates convert to each other correctly
    this.checkCoordinatesWhenImport();
  }


  reloadWellList() {
    this._internalUserCommonService.internalUserWellList();
  }

  /**
   * Update highlight recent wells setting
   */
  public updateHighlightRecentWells(value: boolean): void {
    this.highlightRecentWells = value;
    localStorage.setItem('highlightRecentWells', value.toString());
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
    if (this.dragStartIdx === -1) return;
    this.wasDragging = true;
    const start = Math.min(this.dragStartIdx, idx);
    const end = Math.max(this.dragStartIdx, idx);
    const newRange = td.slice(start, end + 1);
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

  ngOnDestroy(): void {
    this.destroy$.next(true);
    this.destroy$.complete();
    this.subscriptions.unsubscribe();
    if (this.resizeObserver) {
      this.resizeObserver.disconnect();
      this.resizeObserver = undefined;
    }
  }

}
