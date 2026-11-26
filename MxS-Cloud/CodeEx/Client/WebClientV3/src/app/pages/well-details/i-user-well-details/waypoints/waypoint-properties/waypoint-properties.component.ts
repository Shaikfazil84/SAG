import { CommonModule } from '@angular/common';
import { Component, effect, signal, computed, inject, HostListener } from '@angular/core';
import {
  ReactiveFormsModule,
  FormsModule,
  UntypedFormBuilder,
  UntypedFormGroup,
  Validators,
  AbstractControl,
  ValidationErrors,
} from '@angular/forms';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzCollapseModule } from 'ng-zorro-antd/collapse';
import { NzDatePickerModule } from 'ng-zorro-antd/date-picker';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { MxSConstant } from 'src/app/constants/MxSConstant';
import { MxSNorthReference } from 'src/app/enums/MxSNorthReference';
import {
  IFR1WaypointMode,
  MFMWaypointMode,
  MxSIFR1WaypointMode,
  MxSMFMWaypointMode,
  MxSWaypointModeEnum,
} from 'src/app/enums/MxSWaypointModeEnum';
import { MxSWaypointTypeEnum } from 'src/app/enums/MxSWaypointTypeEnum';
import { Waypoint } from 'src/app/models/Waypoint';
import { EnumKeyValueListPipe } from 'src/app/pipes/enum-key-value.pipe';
import { UnitLabelPipe } from 'src/app/pipes/unit-label.pipe';
import { CommonService } from 'src/app/services/common.service';
import { CommunicationService } from 'src/app/services/communication.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { UnitsHandlingService } from 'src/app/services/units-handling.service';
import { WellValidationService } from 'src/app/services/well-validation-helper.service';
import { FormatHelper } from 'src/app/utilities/formatHelper';
import { NzSpaceModule } from 'ng-zorro-antd/space';
import { Subject, takeUntil } from 'rxjs';
import { Well } from 'src/app/models/Well';
import { ParamStatus } from 'src/app/utilities/ParamStatus';
import { MFMIFRValidatorService } from 'src/app/utilities/MFMIFRValidator.util';
import { ParamKey } from 'src/app/utilities/MFMIFRValidator.util';
import { NzToolTipModule } from 'ng-zorro-antd/tooltip';
import { JSONService } from 'src/app/services/default-json.service';
import { AlphabeticalSortPipe } from 'src/app/pipes/aplabatic-sort.pipe';
import { NzNotificationService } from 'ng-zorro-antd/notification';

@Component({
  selector: 'app-waypoint-properties',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    FormsModule,
    NzFormModule,
    NzInputModule,
    NzSelectModule,
    EnumKeyValueListPipe,
    NzButtonModule,
    NzCollapseModule,
    NzCheckboxModule,
    NzDatePickerModule,
    NzSpaceModule,
    UnitLabelPipe,
    NzToolTipModule,
    AlphabeticalSortPipe,
  ],
  templateUrl: './waypoint-properties.component.html',
  styleUrl: './waypoint-properties.component.less',
})
export class WaypointPropertiesComponent {
  // Unit system signal and computed unit label
  unitSystemSignal = signal<number>(0);
  unitLabel = computed(() => (this.unitSystemSignal() === 1 ? 'm' : 'ft'));

  public _jsonService = inject(JSONService);
  public waypointPropertiesForm: UntypedFormGroup;
  public mfmPropertiesForm: UntypedFormGroup;
  public mfmDownwardContinuation: UntypedFormGroup;
  public ifr1PropertiesForm: UntypedFormGroup;
  public ifr1DownwardContinuation: UntypedFormGroup;

  public waypointType = MxSWaypointTypeEnum;
  public mfmWaypointMode = MxSMFMWaypointMode;
  public ifr1WaypointMode = MxSIFR1WaypointMode;
  public wayPointMode: any;
  public northReference = MxSNorthReference;
  public selectedWaypoint: Waypoint;
  public magneticData: any;
  public hypercubeWebSites: any[] = [];
  public isCallFromService = false;
  public isGeoDecimal: boolean = false;
  selectedWell: Well;
  gridHighlight: boolean = false;
  declHighlight: boolean = false;
  gridToolTip: string = "";
  declToolTip: string = "";

  // Store original EndDepth values before ShowEnd is set (for WPF OrignalSolution.EndDepth equivalent)
  private originalEndDepthValues = new Map<string, number>();
  
  // Store original form values for dirty checking
  private originalWaypoint: any = {};
  private originalMFM: any = {};
  private originalIFR1: any = {};

  // Flag to prevent triggering wellModifiedStatus during programmatic form updates
  private isUpdatingFormProgrammatically: boolean = false;

  constructor(
    public _internalUserCommonService: InternalUserCommonService,
    private fb: UntypedFormBuilder,
    private _communicationService: CommunicationService,
    private _wellvalidatinService: WellValidationService,
    private _unitsHandlingService: UnitsHandlingService,
    private _mFMIFRService: MFMIFRValidatorService,
    private _commonService: CommonService,
    private notification: NzNotificationService
  ) {
    this.selectedWell = this._internalUserCommonService?.selectedWellDataForInternalUser;
    // First check if there's already a selected waypoint in the service
    if (this._internalUserCommonService.selectedWaypoint) {
      this.selectedWaypoint = this._internalUserCommonService.selectedWaypoint;
    } else if (!this.selectedWaypoint) {
      // Only fallback to default selection if no waypoint is selected in service
      if (this._internalUserCommonService?.selectedWellDataForInternalUser?.Waypoints.length > 0) {
        const waypoints =
          this._internalUserCommonService?.selectedWellDataForInternalUser?.Waypoints?.filter(
            m => m.Type === MxSWaypointTypeEnum.MFM
          );
        // Select the last waypoint (most recently added)
        this.selectedWaypoint = waypoints[waypoints.length - 1];
        // Update the service to keep everything in sync
        this._internalUserCommonService.selectedWaypoint = this.selectedWaypoint;
      }
    }
    if (!this.selectedWaypoint) {
      this.selectedWaypoint = new Waypoint();
    }

    // Initialize isGeoDecimal from localStorage or waypoint's property
    this.restoreGeoDecimalFromLocalStorage();
    this.waypointPropertiesForm = this.intializeWaypointProperties();
    this.mfmPropertiesForm = this.intializeMFMProperties();
    this.mfmDownwardContinuation = this.intializeMFMDownwardContinuation();
    this.ifr1PropertiesForm = this.intializeIFR1Properies();
    this.ifr1DownwardContinuation = this.intializeIFR1DownwardContinuation();
    if (this.magneticData === undefined) {
      this._communicationService.getMagneticModels().subscribe(data => {
        this.magneticData = data;
      });
    }
    this.getHypercubeWebSites();
    this.updateWaypointMode();
    this.subscribeWaypointChange();
    this.subscribeToShowEnd();

    this._internalUserCommonService.isSurveyUpdated.pipe(takeUntil(this.destroy$)).subscribe(data => {
      const well = this._internalUserCommonService.selectedWellDataForInternalUser;
      const mfmWps = well?.Waypoints?.filter(m => m.Type === MxSWaypointTypeEnum.MFM);

      // Pick correct waypoint for the new well (WaypointsComponent may not be alive to do this)
      const currentWpId = this._internalUserCommonService.selectedWaypoint?.Id;
      const belongsToNewWell = mfmWps?.some(w => w.Id === currentWpId);
      if (mfmWps?.length > 0 && !belongsToNewWell) {
        this._internalUserCommonService.selectedWaypoint = mfmWps[mfmWps.length - 1];
      } else if (!mfmWps?.length) {
        this._internalUserCommonService.selectedWaypoint = null;
      }
      // Let subscribeWaypointChange() handle the full form refresh
      this._internalUserCommonService.isWaypointUpdated.emit(true);
    });

    // Clear original values after well is saved so that saved values become the new baseline
    this._internalUserCommonService.isWellSaved.pipe(takeUntil(this.destroy$)).subscribe(data => {
      this.clearOriginalValues();
    });

    // Setup unit system monitoring
    this.setupUnitSystemMonitoring();

    // Effect to refresh values when unit system changes
    effect(() => {
      const currentUnitSystem = this.unitSystemSignal();
      // Only refresh if we have a form and the unit system is actually set
      if (this.waypointPropertiesForm && currentUnitSystem !== undefined) {
        this.refreshValuesOnUnitSystemChange();
      }
    });
  }

  private destroy$ = new Subject<void>();

 
  private updateSourceOnPropertyChange(propertyName: string): void {
    const excludedProperties = [
      'Source',
      'IFRTotalCorrection',
      'BGGMTotalCorrection',
      'MagneticFieldStrength',
      'MagneticDipAngle',
      'MagneticDeclination',
      'IsStartDepthValid',
      'IsEndDepthValid',
      'IFRBTotal',  
      'IFRDip',   
      'IFRDeclination' 
    ];

    if (!excludedProperties.includes(propertyName) && 
        this._commonService.userInfo?.email &&
        !this.isUpdatingFormProgrammatically &&
        this.selectedWaypoint?.Source) {
      
      this.selectedWaypoint.Source = this._commonService.userInfo.email;
      if (this.mfmPropertiesForm?.controls['Source']) {
        this.mfmPropertiesForm.controls['Source'].setValue(this.selectedWaypoint.Source, { emitEvent: false });
      }
      if (this.mfmDownwardContinuation?.controls['Source']) {
        this.mfmDownwardContinuation.controls['Source'].setValue(this.selectedWaypoint.Source, { emitEvent: false });
      }
      if (this.ifr1PropertiesForm?.controls['Source']) {
        this.ifr1PropertiesForm.controls['Source'].setValue(this.selectedWaypoint.Source, { emitEvent: false });
      }
      if (this.ifr1DownwardContinuation?.controls['Source']) {
        this.ifr1DownwardContinuation.controls['Source'].setValue(this.selectedWaypoint.Source, { emitEvent: false });
      }
    }
  }

  ngOnInit(): void {
    this.storeOriginalFormValues();
    this.watchField('MagneticModel');
    this.watchField('CalculatedDate');

    this.watchField('Type', value => {
      this.updateWaypointMode();

      // Only set default mode when waypoints exist (matching WPF behavior)
      if (this._internalUserCommonService.selectedWellDataForInternalUser?.Waypoints?.length > 0) {
        if (value === MxSWaypointTypeEnum.MFM) {
          const defaultMode = MxSMFMWaypointMode.Waypoint;
          this.waypointPropertiesForm
            .get('WaypointMode')
            ?.setValue(defaultMode, { emitEvent: false });
          this.selectedWaypoint.WaypointMode = defaultMode;
        } else if (value === MxSWaypointTypeEnum.IFR1) {
          const defaultMode = MxSIFR1WaypointMode.WayPoint;
          this.waypointPropertiesForm
            .get('WaypointMode')
            ?.setValue(defaultMode, { emitEvent: false });
          this.selectedWaypoint.IFR1WaypointMode = defaultMode;
        }
      } else {
        // Clear WP Mode when no waypoints exist
        this.waypointPropertiesForm
          .get('WaypointMode')
          ?.setValue(null, { emitEvent: false });
      }

      this.intializeMFMAndIFR1Forms();
      this.updateSelectedWaypointToWell();
    });

    this.watchField('WaypointMode', () => {
      this.onWaypointModeChanges();
    });
  }

  private watchField(controlName: string, extraCallback?: (value: any) => void) {
    this.waypointPropertiesForm
      .get(controlName)
      ?.valueChanges.pipe(takeUntil(this.destroy$))
      .subscribe(value => {
        this.updateWaypointGeneralFormValue(controlName);
        extraCallback?.(value);

        // Only mark as modified if this is a user-initiated change, not a programmatic update
        if (!this.isUpdatingFormProgrammatically && this.selectedWaypoint?.WellId) {
          this._internalUserCommonService.wellModifiedStatus(this.selectedWaypoint.WellId, true);
        }
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  private negativeSignValidator(control: AbstractControl): ValidationErrors | null {
    const value = control.value;
    if (value === null || value === undefined || value === '') {
      return null;
    }
    
    const stringValue = value.toString().trim();
    if (stringValue === '-') {
      return { 'incompleteNegative': true };
    }
    return null;
  }

  public intializeWaypointProperties() {
    const formGroup = this.fb.group({
      ShowEnd: [this.selectedWaypoint?.ShowEnd],
      Name: [this.selectedWaypoint?.Name ?? '', [Validators.required]],
      Type: [this.selectedWaypoint?.Type],
      WaypointMode: [this.selectedWaypoint?.WaypointMode],
      StartDepth: [
        this.selectedWaypoint?.StartDepth != null
          ? Number(this.selectedWaypoint.StartDepth).toFixed(2)
          : null,
        [Validators.required, this.negativeSignValidator.bind(this)]
      ],
      EndDepth: [
        this.selectedWaypoint?.EndDepth === MxSConstant.MaximumDepth
          ? 'End'
          : this.selectedWaypoint?.EndDepth != null
            ? Number(this.selectedWaypoint.EndDepth).toFixed(2)
            : null,
        [
          Validators.required,
          this.negativeSignValidator.bind(this)
        ]
      ],

      VerticalDepth: [this.selectedWaypoint?.VerticalDepth],
      Latitude: [FormatHelper.ParseGeoLatitudeToString(this.selectedWaypoint?.Latitude)],
      Longitude: [FormatHelper.ParseGeoLongitudeToString(this.selectedWaypoint?.Longitude)],
      MagneticModel: [this.selectedWaypoint?.MagneticModel],
      CalculatedDate: [this.selectedWaypoint?.CalculatedDate],
      IsForceMagDate: [this.selectedWaypoint?.IsForceMagDate],
    });

    if (this.selectedWaypoint?.EndDepth === MxSConstant.MaximumDepth) {
      formGroup.get('EndDepth')?.disable();
    }
    return formGroup;
  }

  public validateMagParams(param: string) {
    let ps: ParamStatus = this._mFMIFRService.populateWPParam(this.selectedWell, this.selectedWaypoint, param);
    if (param === "Grid") {
      this.gridHighlight = ps.highlight;
      this.gridToolTip = ps.message;
    } else if (param === "Decl") {
      this.declHighlight = ps.highlight;
      this.declToolTip = ps.message;
    }
  }

  public intializeMFMProperties() {
    this.validateMagParams("Decl");
    this.validateMagParams("Grid");
    return this.fb.group({
      BGGMBTotal: [Math.round(this.selectedWaypoint?.BGGMBTotal || 0), [Validators.required]],
      BGGMDip: [Number(this.selectedWaypoint?.BGGMDip)?.toFixed(3), [Validators.required]],
      BGGMDeclination: [Number(this.selectedWaypoint?.BGGMDeclination)?.toFixed(3), [Validators.required]],
      GridConvergence: [Number(this.selectedWaypoint?.GridConvergence)?.toFixed(3), [Validators.required]],
      BGGMTotalCorrection: [
        { value: Number(this.selectedWaypoint?.BGGMTotalCorrection)?.toFixed(3), disabled: true },
      ],
      NorthReference: [
        {
          value:
            MxSNorthReference[
            this._internalUserCommonService?.selectedWellDataForInternalUser?.NorthReference
            ],
          disabled: true,
        },
      ],
      Source: [{ value: this.selectedWaypoint?.Source, disabled: true }],
    });
  }

  public intializeMFMDownwardContinuation() {
    return this.fb.group({
      GridConvergence: [Number(this.selectedWaypoint?.GridConvergence)?.toFixed(3), [Validators.required]],
      NorthReference: [
        {
          value:
            MxSNorthReference[
            this._internalUserCommonService?.selectedWellDataForInternalUser?.NorthReference
            ],
          disabled: true,
        },
      ],
      Source: [{ value: this.selectedWaypoint?.Source, disabled: true }],
    });
  }
  checkLockStatusAndUpdateForm(): boolean {
    const isLocked = this._internalUserCommonService.isWellPropertiesLocked();
    const controlsToToggle = ['Name', 'StartDepth', 'EndDepth', 'VerticalDepth', 'Latitude', 'Longitude'];

    controlsToToggle.forEach(controlName => {
      const control = this.waypointPropertiesForm.get(controlName);
      if (control) {
        if (isLocked) {
          control.disable();
        } else {
          // Special handling for EndDepth - don't enable if ShowEnd is true
          if (controlName === 'EndDepth' && this.selectedWaypoint?.ShowEnd) {
            control.disable(); // Keep disabled if ShowEnd is true
          } else {
            control.enable();
          }
        }
      }
    });
    return isLocked;
  }
  checkLockStatusAndUpdateMFMForm(): boolean {
    const isLocked = this._internalUserCommonService.isWellPropertiesLocked();
    const controlsToToggle = ['BGGMBTotal', 'BGGMDip', 'BGGMDeclination', 'GridConvergence'];

    controlsToToggle.forEach(controlName => {
      const control = this.mfmPropertiesForm.get(controlName);
      if (control) {
        if (isLocked) {
          control.disable({ emitEvent: false });
        } else {
          control.enable({ emitEvent: false });
        }
      }
    });

    return isLocked;
  }
checkLockStatusAndUpdateIFR1Form(): boolean {
    const isLocked = this._internalUserCommonService.isWellPropertiesLocked();
    const controlsToToggle = [
      'BGGMBTotal', 'CABtOffset', 'RefBTotal', 
      'BGGMDip', 'CADipOffset', 'RefDip',
      'BGGMDeclination', 'CADecOffset', 'RefDeclination',
      'GridConvergence'
    ];

    controlsToToggle.forEach(controlName => {
      const control = this.ifr1PropertiesForm.get(controlName);
      if (control) {
        if (isLocked) {
          control.disable({ emitEvent: false });
        } else {
          control.enable({ emitEvent: false });
        }
      }
    });

    return isLocked;
  }
  public intializeIFR1Properies() {
    let computeStatus = this._internalUserCommonService.suppressIFRWPCompute;
    if (!computeStatus) {
      /*let ps: ParamStatus = this._mFMIFRService.populateWPParam(this.selectedWell, this.selectedWaypoint, "Grid");
      this.gridHighlight = ps.highlight;
      this.gridToolTip = ps.message;

      ps = this._mFMIFRService.populateWPParam(this.selectedWell, this.selectedWaypoint, "Decl");
      this.declHighlight = ps.highlight;
      this.declToolTip = ps.message;*/
      this.validateMagParams("Decl");
      this.validateMagParams("Grid");
    } 
    return this.fb.group({
      BGGMBTotal: [Math.round(this.selectedWaypoint?.BGGMBTotal || 0), [Validators.required]],
      CABtOffset: [Math.round(this.selectedWaypoint?.CABtOffset ?? 0), [Validators.required]],
      IFRBTotal: [{ value: Math.round(this.selectedWaypoint?.IFRBTotal ?? 0), disabled: true }],
      RefBTotal: [Math.round(this.selectedWaypoint?.RefBTotal ?? 0), [Validators.required]],
      BGGMDip: [Number(this.selectedWaypoint?.BGGMDip ?? 0).toFixed(3), [Validators.required]],
      CADipOffset: [Number(this.selectedWaypoint?.CADipOffset ?? 0).toFixed(3), [Validators.required]],
      IFRDip: [{ value: Number(this.selectedWaypoint?.IFRDip ?? 0).toFixed(3), disabled: true }],
      RefDip: [Number(this.selectedWaypoint?.RefDip ?? 0).toFixed(3), [Validators.required]],
      BGGMDeclination: [Number(this.selectedWaypoint?.BGGMDeclination ?? 0).toFixed(3), [Validators.required]],
      CADecOffset: [Number(this.selectedWaypoint?.CADecOffset ?? 0).toFixed(3), [Validators.required]],
      IFRDeclination: [
        { value: Number(this.selectedWaypoint?.IFRDeclination ?? 0).toFixed(3), disabled: true },
      ],
      RefDeclination: [Number(this.selectedWaypoint?.RefDeclination ?? 0).toFixed(3), [Validators.required]],
      GridConvergence: [Number(this.selectedWaypoint?.GridConvergence ?? 0).toFixed(3), [Validators.required]],
      IFRTotalCorrection: [
        {
          value: Number(this.selectedWaypoint?.IFRTotalCorrection ?? 0).toFixed(3),
          disabled: true,
        },
      ],

      Source: [{ value: this.selectedWaypoint?.Source ?? '', disabled: true }],
      NorthReference: [
        {
          value:
            MxSNorthReference[
            this._internalUserCommonService?.selectedWellDataForInternalUser?.NorthReference
            ] ?? '',
          disabled: true,
        },
      ],
    });
  }

  public intializeIFR1DownwardContinuation() {
    return this.fb.group({
      HyperCube: [this.selectedWaypoint?.HyperCube],
      GridConvergence: [Number(this.selectedWaypoint?.GridConvergence)?.toFixed(3)],
      Source: [{ value: this.selectedWaypoint?.Source, disabled: true }],
      NorthReference: [
        {
          value:
            MxSNorthReference[
            this._internalUserCommonService?.selectedWellDataForInternalUser?.NorthReference
            ],
          disabled: true,
        },
      ],
    });
  }

  subscribeWaypointChange() {
    this._internalUserCommonService.isWaypointUpdated.pipe(takeUntil(this.destroy$)).subscribe(data => {
      this.selectedWaypoint = this._internalUserCommonService.selectedWaypoint;

      if (!this.selectedWaypoint) {
        this.selectedWaypoint = new Waypoint();
        this.mfmPropertiesForm = this.intializeMFMProperties();
        // Clear original values when no waypoint is selected
        this.clearOriginalValues();
      } else {
        // Initialize ShowEnd based on EndDepth value (equivalent to WPF logic)
        this.initializeShowEndForWaypoint(this.selectedWaypoint);
      }

      // Update isGeoDecimal from localStorage or the newly selected waypoint
      this.restoreGeoDecimalFromLocalStorage();

      // Set flag to prevent marking as modified during programmatic updates
      this.isUpdatingFormProgrammatically = true;

      this.updateWaypointGeneralFormValues();
      this.updateWaypointMode();
      this.recalculateTotalCorrection();
      // Calculate IFR values BEFORE building the form so intializeMFMAndIFR1Forms()
      // reads the already-computed IFRBTotal/IFRDip/IFRDeclination values
      this.calculateIFRValuesOnSelection(false);
      this.intializeMFMAndIFR1Forms();

      // Clear the flag after updates are complete
      this.isUpdatingFormProgrammatically = false;
      
      // Store original values after loading waypoint
      this.storeOriginalFormValues();
    });
  }

  /**
   * Calculate IFR values automatically when waypoint is selected (equivalent to WPF SafeCalculateIFRValues)
   */
  private calculateIFRValuesOnSelection(shouldMarkAsModified: boolean = false): void {
    if (this.selectedWaypoint?.Type === MxSWaypointTypeEnum.IFR1) {
      // Calculate IFR values based on BGGM + CA offset values
      this.selectedWaypoint.IFRBTotal =
        Number(this.selectedWaypoint.BGGMBTotal || 0) + Number(this.selectedWaypoint.CABtOffset || 0);

      this.selectedWaypoint.IFRDip =
        Number(this.selectedWaypoint.BGGMDip || 0) + Number(this.selectedWaypoint.CADipOffset || 0);

      this.selectedWaypoint.IFRDeclination =
        Number(this.selectedWaypoint.BGGMDeclination || 0) + Number(this.selectedWaypoint.CADecOffset || 0);

      // Update the waypoint in the well data
      this.updateSelectedWaypointToWell();

      // Only mark as modified if explicitly requested (i.e., due to user input changes)
      if (shouldMarkAsModified) {
        this._internalUserCommonService.wellModifiedStatus(
          this._internalUserCommonService.selectedWellDataForInternalUser.Id,
          true
        );
      }
    }
  }

  updateWaypointMode() {
    if (this.selectedWaypoint?.Type === MxSWaypointTypeEnum.MFM) {
      this.wayPointMode = MFMWaypointMode;
    } else {
      this.wayPointMode = IFR1WaypointMode;
    }
  }

  onWaypointModeChanges() {
    const wpMode = this.waypointPropertiesForm.controls['WaypointMode'].value;

    if (this.selectedWaypoint?.Type === MxSWaypointTypeEnum.IFR1) {
      this.selectedWaypoint.IFR1WaypointMode = wpMode;
    } else {
      this.selectedWaypoint.WaypointMode = wpMode;
    }

    // Calculate IFR values when waypoint mode changes (mark as modified since user changed mode)
    this.calculateIFRValuesOnSelection(true);

    this.intializeMFMAndIFR1Forms();
    this.updateSelectedWaypointToWell();
  }

  hasValidWaypoint(): boolean {
    return (
      (this.selectedWaypoint?.Type === this.waypointType.IFR1 &&
        this.selectedWaypoint?.IFR1WaypointMode === this.ifr1WaypointMode.WayPoint) ||
      (this.selectedWaypoint?.Type === this.waypointType.MFM &&
        this.selectedWaypoint?.WaypointMode === this.mfmWaypointMode.Waypoint)
    );
  }

  calculateMFMValues() {
    this._communicationService.calculateMFMValues(this.selectedWaypoint).subscribe((result: any) => {
      if (result && result.Success && result.Data) {
        this.selectedWaypoint.BGGMBTotal = result.Data?.BGGMBTotal;
        this.selectedWaypoint.BGGMDip = result.Data?.BGGMDip;
        this.selectedWaypoint.BGGMDeclination = result.Data?.BGGMDeclination;
        this.selectedWaypoint.GridConvergence = result.Data?.GridConvergence;
        this.selectedWaypoint.BGGMTotalCorrection = result.Data?.BGGMTotalCorrection;
        this.selectedWaypoint.IFRTotalCorrection = result.Data?.IFRTotalCorrection;

        if (this._commonService.userInfo?.email) {
          this.selectedWaypoint.Source = this._commonService.userInfo.email;
        }

        // Calculate IFR values after MFM calculation
        this.calculateIFRValuesOnSelection();

        this.intializeMFMAndIFR1Forms();

        this._internalUserCommonService.wellModifiedStatus(
          this.selectedWaypoint.WellId,
          true
        );

        // Display warning messages if present in the response
        if (result._messages && result._messages.length > 0) {
          result._messages.forEach((msg: string) => {
            this.notification.warning('Warning', msg, {
              nzDuration: 5000
            });
          });
        }
      }
    },
      err => {
        this._internalUserCommonService.errorHandeling(err);
      }
    );
  }

  pullfromWellInfo() {
    // Only update the Source field, don't overwrite user's manual changes
    this.selectedWaypoint.Elevation =
      this._internalUserCommonService.selectedWellDataForInternalUser.Elevation;
    this.selectedWaypoint.Latitude =
      this._internalUserCommonService.selectedWellDataForInternalUser.Latitude;
    this.selectedWaypoint.Longitude =
      this._internalUserCommonService.selectedWellDataForInternalUser.Longitude;
    this.selectedWaypoint.CalculatedDate =
      this._internalUserCommonService.selectedWellDataForInternalUser.MagneticCalcDate;
    this.selectedWaypoint.MagneticModel =
      this._internalUserCommonService.selectedWellDataForInternalUser.MagneticModel;
    this.selectedWaypoint.BGGMBTotal =
      this._internalUserCommonService.selectedWellDataForInternalUser.BTotal;
    this.selectedWaypoint.BGGMDip =
      this._internalUserCommonService.selectedWellDataForInternalUser.Dip;
    this.selectedWaypoint.BGGMDeclination =
      this._internalUserCommonService.selectedWellDataForInternalUser.Declination;
    this.selectedWaypoint.GridConvergence =
      this._internalUserCommonService.selectedWellDataForInternalUser.GridConvergence;
    this.selectedWaypoint.BGGMTotalCorrection = this.calculateTotalCorrection(
      this.selectedWaypoint.BGGMDeclination,
      this.selectedWaypoint.GridConvergence,
      this._internalUserCommonService.selectedWellDataForInternalUser.NorthReference
    );
    this.selectedWaypoint.IFRTotalCorrection = this.calculateTotalCorrection(
      this.selectedWaypoint.IFRDeclination,
      this.selectedWaypoint.GridConvergence,
      this._internalUserCommonService.selectedWellDataForInternalUser.NorthReference
    );
    this.selectedWaypoint.Source = 'Pull from well';

    // Calculate IFR values after pulling from well info (mark as modified since user clicked pull)
    this.calculateIFRValuesOnSelection(true);

    // Set flag to prevent marking as modified during programmatic form updates
    this.isUpdatingFormProgrammatically = true;

    // Refresh forms to show the updated Source value
    this.updateWaypointGeneralFormValues(); // This updates the main form (Latitude, Longitude, etc.)
    this.intializeMFMAndIFR1Forms(); // This updates MFM and IFR1 forms
    this.loadWaypointValuesForDisplay(); // This ensures all form controls reflect the updated values immediately

    // Clear the flag after updates are complete
    this.isUpdatingFormProgrammatically = false;
    
    this._internalUserCommonService.wellModifiedStatus(
      this.selectedWaypoint.WellId,
      true
    );
  }

  calculateGridConvergence() {
    this._communicationService.calculateGridConvergence(this.selectedWaypoint).subscribe(
      (result: any) => {
        if (result && result.Success && result.Data) {
          this.selectedWaypoint.GridConvergence = result.Data?.GridConvergence;
          this.selectedWaypoint.BGGMTotalCorrection = result.Data?.BGGMTotalCorrection;
          this.selectedWaypoint.IFRTotalCorrection = result.Data?.IFRTotalCorrection;

          if (this._commonService.userInfo?.email) {
            this.selectedWaypoint.Source = this._commonService.userInfo.email;
          }

          // Calculate IFR values after grid convergence calculation (mark as modified since user clicked calculate)
          this.calculateIFRValuesOnSelection(true);

          // Set flag to prevent marking as modified during programmatic form updates
          this.isUpdatingFormProgrammatically = true;

          this.intializeMFMAndIFR1Forms();

          // Clear the flag after updates are complete
          this.isUpdatingFormProgrammatically = false;
        }
      },
      err => {
        this._internalUserCommonService.errorHandeling(err);
      }
    );
  }

  focusFunctionForLatitude() {
    this.waypointPropertiesForm.controls['Latitude'].setValue(
      FormatHelper.ToGeoLatitudeString(
        this.waypointPropertiesForm.controls['Latitude'].value,
      this.isGeoDecimal
      )
    );
    // Update the waypoint and table row when leaving the field
    this.updateWaypointGeneralFormValue('Latitude');
  }

  focusFunctionForLongitude() {
    // this.waypointPropertiesForm.controls["Longitude"].setValue(FormatHelper.ToGeoLatitudeString(this.waypointPropertiesForm.controls['Longitude'].value, this.isGeoDecimal));
    this.waypointPropertiesForm.controls['Longitude'].setValue(
      FormatHelper.ToGeoLongitudeString(
        this.waypointPropertiesForm.controls['Longitude'].value,
      this.isGeoDecimal
      )
    );
    // Update the waypoint and table row when leaving the field
    this.updateWaypointGeneralFormValue('Longitude');
  }

  convertStringToDouble() {
    // Toggle the decimal format for THIS waypoint only
    this.isGeoDecimal = !this.isGeoDecimal;
    this.selectedWaypoint.IsGeographicLocationInDecimal = this.isGeoDecimal;

    // Save format preference to localStorage
    this.saveGeoDecimalToLocalStorage();

    // Set flag to prevent triggering wellModifiedStatus from valueChanges
    this.isUpdatingFormProgrammatically = true;

    this.waypointPropertiesForm.controls['Latitude'].setValue(
      FormatHelper.ToGeoLatitudeString(
        this.waypointPropertiesForm.controls['Latitude'].value,
        this.isGeoDecimal
      )
    );
    this.waypointPropertiesForm.controls['Longitude'].setValue(
      FormatHelper.ToGeoLongitudeString(
        this.waypointPropertiesForm.controls['Longitude'].value,
        this.isGeoDecimal
      )
    );

    // Update the waypoint model and table row with the converted values
    this.updateWaypointGeneralFormValue('Latitude');
    this.updateWaypointGeneralFormValue('Longitude');

    // Clear flag and manually mark as modified since this is a user action
    this.isUpdatingFormProgrammatically = false;
    this._internalUserCommonService.wellModifiedStatus(
      this._internalUserCommonService.selectedWellDataForInternalUser.Id,
      true
    );
  }

  convertDoubleToString() {
    // Toggle the decimal format for THIS waypoint only
    this.isGeoDecimal = !this.isGeoDecimal;
    this.selectedWaypoint.IsGeographicLocationInDecimal = this.isGeoDecimal;

    // Save format preference to localStorage
    this.saveGeoDecimalToLocalStorage();

    // Set flag to prevent triggering wellModifiedStatus from valueChanges
    this.isUpdatingFormProgrammatically = true;

    this.waypointPropertiesForm.controls['Latitude'].setValue(
      FormatHelper.ToGeoLatitudeString(
        this.waypointPropertiesForm.controls['Latitude'].value,
        this.isGeoDecimal
      )
    );
    this.waypointPropertiesForm.controls['Longitude'].setValue(
      FormatHelper.ToGeoLongitudeString(
        this.waypointPropertiesForm.controls['Longitude'].value,
        this.isGeoDecimal
      )
    );

    // Update the waypoint model and table row with the converted values
    this.updateWaypointGeneralFormValue('Latitude');
    this.updateWaypointGeneralFormValue('Longitude');

    // Clear flag and manually mark as modified since this is a user action
    this.isUpdatingFormProgrammatically = false;
    this._internalUserCommonService.wellModifiedStatus(
      this._internalUserCommonService.selectedWellDataForInternalUser.Id,
      true
    );
  }

  updateWaypointGeneralFormValue(formControlName: string) {
    const controlValue = this.waypointPropertiesForm.controls[formControlName].value;
    const previousValue = this.selectedWaypoint[formControlName];
    if (formControlName === 'StartDepth' || formControlName === 'EndDepth') {
      if (this.isCallFromService) {
        return;
      }

      // Special handling for EndDepth when ShowEnd is true
      if (formControlName === 'EndDepth' && controlValue === 'End') {
        // Don't override the MaximumDepth value when form shows 'End'
        // The actual EndDepth value should already be set to MaximumDepth
        if (this.selectedWaypoint.EndDepth !== MxSConstant.MaximumDepth) {
          this.selectedWaypoint.EndDepth = MxSConstant.MaximumDepth;
        }
      } else {
        this.selectedWaypoint[formControlName] =
          this.waypointPropertiesForm.controls[formControlName].value;
      }

      this._wellvalidatinService.isWayPointOverlap(
        this._internalUserCommonService.selectedWellDataForInternalUser,
        this.selectedWaypoint.Type
      );
    } else if (formControlName === 'Latitude') {
      if (controlValue === '' || controlValue === null) {
        this.selectedWaypoint.Latitude = 0;
      } else {
        this.selectedWaypoint[formControlName] = FormatHelper.ParseGeographicLatitude(
          this.waypointPropertiesForm.controls['Latitude'].value
        );
      }
    } else if (formControlName === 'Longitude') {
      if (controlValue === '' || controlValue === null) {
        this.selectedWaypoint.Longitude = 0;
      } else {
        this.selectedWaypoint[formControlName] = FormatHelper.ParseGeographicLongitude(
          this.waypointPropertiesForm.controls['Longitude'].value
        );
      }
    } else if (formControlName === 'VerticalDepth') {
      if (this.selectedWaypoint.Type === MxSWaypointTypeEnum.MFM) {
        this.selectedWaypoint.Elevation =
          this.waypointPropertiesForm.controls['VerticalDepth'].value;
      } else {
        this.selectedWaypoint.VerticalDepth =
          this.waypointPropertiesForm.controls['VerticalDepth'].value;
      }
    } else {
      this.selectedWaypoint[formControlName] =
        this.waypointPropertiesForm.controls[formControlName].value;
    }

    this.updateSourceOnPropertyChange(formControlName);
    
    this.updateSelectedWaypointToWell();

    if (this.selectedWaypoint[formControlName] !== previousValue) {
      this._internalUserCommonService.wellModifiedStatus(
        this._internalUserCommonService.selectedWellDataForInternalUser.Id,
        true
      );
    }
  }

  updateMFMFormValue(formControlName: string) {
    this.selectedWaypoint[formControlName] = this.mfmPropertiesForm.controls[formControlName].value;
    if (this.selectedWaypoint[formControlName] === null || this.selectedWaypoint[formControlName] === '' || isNaN(Number(this.selectedWaypoint[formControlName]))) {
      this.selectedWaypoint[formControlName] = 0;
    } else {
      this.selectedWaypoint[formControlName] = Number(this.selectedWaypoint[formControlName]);
    }
    if (formControlName === 'BGGMBTotal') {
      this.selectedWaypoint.IFRBTotal =
        this.selectedWaypoint.BGGMBTotal + this.selectedWaypoint.CABtOffset;
    } else if (formControlName === 'BGGMDip') {
      this.selectedWaypoint.IFRDip =
        this.selectedWaypoint.BGGMDip + this.selectedWaypoint.CADipOffset;
    } else if (formControlName === 'BGGMDeclination') {
      this.recalculateTotalCorrection();
      this.mfmPropertiesForm.controls['BGGMTotalCorrection'].setValue(this.selectedWaypoint.BGGMTotalCorrection);
      this.selectedWaypoint.IFRDeclination = this.selectedWaypoint.BGGMDeclination + this.selectedWaypoint.CADecOffset;
      this.validateMagParams("Decl");
    } else if (formControlName === 'GridConvergence') {
      this.recalculateTotalCorrection();
      this.mfmPropertiesForm.controls['BGGMTotalCorrection'].setValue(this.selectedWaypoint.BGGMTotalCorrection);
      this.validateMagParams("Grid");
    }

    this.updateSourceOnPropertyChange(formControlName);
    this.mfmPropertiesForm.controls['Source'].setValue(this.selectedWaypoint.Source);
    this.updateSelectedWaypointToWell();
    // this._internalUserCommonService.wellModifiedStatus(
    //   this._internalUserCommonService.selectedWellDataForInternalUser.Id,
    //   true
    // );
  }

  updateMFMDownwardFormValue(formControlName: string) {
    this.selectedWaypoint[formControlName] =
      this.mfmDownwardContinuation.controls[formControlName].value;

    this.updateSourceOnPropertyChange(formControlName);
    this.mfmDownwardContinuation.controls['Source'].setValue(this.selectedWaypoint.Source);
    this.updateSelectedWaypointToWell();
    this._internalUserCommonService.wellModifiedStatus(
      this._internalUserCommonService.selectedWellDataForInternalUser.Id,
      true
    );
  }

  updateIFR1FormValue(formControlName: string) {
    this.selectedWaypoint[formControlName] = this.ifr1PropertiesForm.controls[formControlName].value;

    // const updateIFRBTotal = () => {
    //   this.selectedWaypoint.IFRBTotal = Number(this.selectedWaypoint.BGGMBTotal) + Number(this.selectedWaypoint.CABtOffset);
    //   this.ifr1PropertiesForm.controls['IFRBTotal'].setValue(this.selectedWaypoint.IFRBTotal);
    // }
    const updateIFRBTotal = () => {
      this.selectedWaypoint.IFRBTotal = Math.round(
        Number(this.selectedWaypoint.BGGMBTotal) + Number(this.selectedWaypoint.CABtOffset)
      );
      this.ifr1PropertiesForm.controls['IFRBTotal'].setValue(this.selectedWaypoint.IFRBTotal);
    };
    const updateIFRDip = () => {
      this.selectedWaypoint.IFRDip =
        Number(this.selectedWaypoint.BGGMDip) + Number(this.selectedWaypoint.CADipOffset);
      this.ifr1PropertiesForm.controls['IFRDip'].setValue(this.selectedWaypoint.IFRDip);
    };

    const updateIFRDeclination = () => {
      this.selectedWaypoint.IFRDeclination =
        Number(this.selectedWaypoint.BGGMDeclination) + Number(this.selectedWaypoint.CADecOffset);
      this.ifr1PropertiesForm.controls['IFRDeclination'].setValue(
        this.selectedWaypoint.IFRDeclination
      );
    };

    switch (formControlName) {
      case 'BGGMBTotal':
      case 'CABtOffset':
        updateIFRBTotal();
        break;
      case 'BGGMDip':
      case 'CADipOffset':
        updateIFRDip();
        break;
      case 'BGGMDeclination':
      case 'CADecOffset':
        updateIFRDeclination();
        break;
      case 'GridConvergence':
        this.recalculateTotalCorrection();
        this.ifr1PropertiesForm.controls['IFRTotalCorrection'].setValue(this.selectedWaypoint.IFRTotalCorrection);
        this.validateMagParams("Grid");
        break;
      default:
        break;
    }
    if (formControlName === 'BGGMDeclination') {
      this.recalculateTotalCorrection();
      this.ifr1PropertiesForm.controls['IFRTotalCorrection'].setValue(
        this.selectedWaypoint.IFRTotalCorrection
      );
    }

    this.updateSourceOnPropertyChange(formControlName);
    this.ifr1PropertiesForm.controls['Source'].setValue(this.selectedWaypoint.Source);
    this.updateSelectedWaypointToWell();
    // this._internalUserCommonService.wellModifiedStatus(
    //   this._internalUserCommonService.selectedWellDataForInternalUser.Id,
    //   true
    // );
  }

  updateIFR1Downward(formControlName: string) {
    this.selectedWaypoint[formControlName] =
      this.ifr1DownwardContinuation.controls[formControlName].value;

    this.updateSourceOnPropertyChange(formControlName);
    this.ifr1DownwardContinuation.controls['Source'].setValue(this.selectedWaypoint.Source);
    this.updateSelectedWaypointToWell();
    this._internalUserCommonService.wellModifiedStatus(
      this._internalUserCommonService.selectedWellDataForInternalUser.Id,
      true
    );
  }

  // updateWaypointGeneralFormValues() {
  //   if (!this.selectedWaypoint) {
  //     this.waypointPropertiesForm.controls["Name"].setValue('');
  //     this.waypointPropertiesForm.controls["StartDepth"].setValue('');
  //     this.waypointPropertiesForm.controls["EndDepth"].setValue('');
  //    this.waypointPropertiesForm.controls["CalculatedDate"].setValue('');
  //    this.mfmPropertiesForm.controls['Source'].setValue('')
  //   }

  //   this.waypointPropertiesForm.controls["ShowEnd"].setValue(this.selectedWaypoint.ShowEnd);
  //   this.waypointPropertiesForm.controls["Name"].setValue(this.selectedWaypoint.Name);
  //   this.waypointPropertiesForm.controls["Type"].setValue(this.selectedWaypoint.Type);
  //   if (this.selectedWaypoint.Type === MxSWaypointTypeEnum.MFM) {
  //     this.waypointPropertiesForm.controls["WaypointMode"].setValue(this.selectedWaypoint.WaypointMode);
  //     this.waypointPropertiesForm.controls["VerticalDepth"].setValue(Number(this.selectedWaypoint.Elevation)?.toFixed(2));
  //   }
  //   else {
  //     this.waypointPropertiesForm.controls["WaypointMode"].setValue(this.selectedWaypoint.IFR1WaypointMode);
  //     this.waypointPropertiesForm.controls["VerticalDepth"].setValue(Number(this.selectedWaypoint.VerticalDepth)?.toFixed(2));
  //   }

  //   this.waypointPropertiesForm.controls["StartDepth"].setValue(Number(this.selectedWaypoint.StartDepth)?.toFixed(2));
  //   //this.waypointPropertiesForm.controls["EndDepth"].setValue(Number(this.selectedWaypoint.EndDepth)?.toFixed(2));
  //   this.waypointPropertiesForm.controls["Latitude"].setValue(FormatHelper.ParseGeoLatitudeToString(this.selectedWaypoint?.Latitude));
  //   this.waypointPropertiesForm.controls["Longitude"].setValue(FormatHelper.ParseGeoLongitudeToString(this.selectedWaypoint?.Longitude));
  //   this.waypointPropertiesForm.controls["MagneticModel"].setValue(this.selectedWaypoint.MagneticModel);
  //   this.waypointPropertiesForm.controls["CalculatedDate"].setValue(this.selectedWaypoint.CalculatedDate);
  // }

  updateWaypointGeneralFormValues() {
    if (!this.selectedWaypoint) {
      this.waypointPropertiesForm.controls['Name'].setValue('', { emitEvent: false });
      this.waypointPropertiesForm.controls['StartDepth'].setValue('', { emitEvent: false });
      this.waypointPropertiesForm.controls['EndDepth'].setValue('', { emitEvent: false });
      this.waypointPropertiesForm.controls['CalculatedDate'].setValue('', { emitEvent: false });
      this.mfmPropertiesForm.controls['Source'].setValue('', { emitEvent: false });
      return;
    }

    this.waypointPropertiesForm.controls['ShowEnd'].setValue(this.selectedWaypoint.ShowEnd, {
      emitEvent: false,
    });

    if (this.selectedWaypoint.Type === MxSWaypointTypeEnum.MFM) {
      this.waypointPropertiesForm.controls['StartDepth'].setValue(
        this.selectedWaypoint.WaypointMode,
        { emitEvent: false }
      );
    }
    if (this.selectedWaypoint.Type === MxSWaypointTypeEnum.MFM) {
      this.waypointPropertiesForm.controls['EndDepth'].setValue(
        this.selectedWaypoint.WaypointMode,
        { emitEvent: false }
      );
    }
    if (this.selectedWaypoint.ShowEnd) {
      this.waypointPropertiesForm.get('EndDepth')?.disable();
      this.waypointPropertiesForm.controls['EndDepth'].setValue('End', { emitEvent: false });
    } else {
      // Don't enable/disable here - let loadWaypointValuesForDisplay handle it at the end
      // Don't set EndDepth value here - let loadWaypointValuesForDisplay handle it
    }
    this.waypointPropertiesForm.controls['Name'].setValue(this.selectedWaypoint.Name, {
      emitEvent: false,
    });
    this.waypointPropertiesForm.controls['Type'].setValue(this.selectedWaypoint.Type, {
      emitEvent: false,
    });

    if (this.selectedWaypoint.Type === MxSWaypointTypeEnum.MFM) {
      this.waypointPropertiesForm.controls['WaypointMode'].setValue(
        this.selectedWaypoint.WaypointMode,
        { emitEvent: false }
      );
      // Don't set VerticalDepth value here - let loadWaypointValuesForDisplay handle it
    } else {
      this.waypointPropertiesForm.controls['WaypointMode'].setValue(
        this.selectedWaypoint.IFR1WaypointMode,
        { emitEvent: false }
      );
      // Don't set VerticalDepth value here - let loadWaypointValuesForDisplay handle it
    }

    // Don't set StartDepth value here - let loadWaypointValuesForDisplay handle it
    this.waypointPropertiesForm.controls['Latitude'].setValue(
        FormatHelper.ToGeoLatitudeString(
          FormatHelper.ParseGeoLatitudeToString(this.selectedWaypoint?.Latitude),
          this.isGeoDecimal
        ),
      { emitEvent: false }
    );
    this.waypointPropertiesForm.controls['Longitude'].setValue(
        FormatHelper.ToGeoLongitudeString(
          FormatHelper.ParseGeoLongitudeToString(this.selectedWaypoint?.Longitude),
          this.isGeoDecimal
        ),
      { emitEvent: false }
    );
    
    // Set MagneticModel: clear it if the waypoint has none, otherwise set it only if it exists in the dropdown
    if (this.waypointPropertiesForm.controls['MagneticModel']) {
      if (!this.selectedWaypoint.MagneticModel) {
        this.waypointPropertiesForm.controls['MagneticModel'].setValue(null, { emitEvent: false });
      } else {
        const modelExists = this._jsonService.magneticModelInfo?.some(
          model => model.Id === this.selectedWaypoint.MagneticModel
        );
        this.waypointPropertiesForm.controls['MagneticModel'].setValue(
          modelExists ? this.selectedWaypoint.MagneticModel : null,
          { emitEvent: false }
        );
      }
    }
 
    this.waypointPropertiesForm.controls['CalculatedDate'].setValue(
      this.selectedWaypoint.CalculatedDate,
      { emitEvent: false }
    );
  
    // Load values for display immediately without setTimeout
    this.loadWaypointValuesForDisplay();
  }

  private intializeMFMAndIFR1Forms() {
    if (this.selectedWaypoint.Type === MxSWaypointTypeEnum.MFM) {
      if (this.selectedWaypoint.WaypointMode === MxSMFMWaypointMode.Waypoint) {
        this.selectedWell = this._internalUserCommonService.selectedWellDataForInternalUser;
        this.mfmPropertiesForm = this.intializeMFMProperties();
      } else {
        this.mfmDownwardContinuation = this.intializeMFMDownwardContinuation();
      }
    } else {
      if (this.selectedWaypoint.Type === MxSWaypointTypeEnum.IFR1) {
        if (this.selectedWaypoint.IFR1WaypointMode === MxSIFR1WaypointMode.WayPoint) {
          this.ifr1PropertiesForm = this.intializeIFR1Properies();
        } else {
          this.ifr1DownwardContinuation = this.intializeIFR1DownwardContinuation();
        }
      }
    }
    
    // Store original values after form initialization to avoid false dirty indicators
    this.storeOriginalFormValues();
  }

  private getHypercubeWebSites() {
    this._communicationService.getHypercubeWebSites(true).subscribe(
      (result: any) => {
        if (result && result.Success && result.Data) {
          this.hypercubeWebSites = result.Data.map(h => h.HypercubeSiteName);
        }
      },
      err => {
        this._internalUserCommonService.errorHandeling(err);
      }
    );
  }

  private recalculateTotalCorrection() {
    this.selectedWaypoint.BGGMTotalCorrection = this.calculateTotalCorrection(
      this.selectedWaypoint.BGGMDeclination,
      this.selectedWaypoint.GridConvergence,
      this._internalUserCommonService.selectedWellDataForInternalUser.NorthReference
    );
    this.selectedWaypoint.IFRTotalCorrection = this.calculateTotalCorrection(
      this.selectedWaypoint.IFRDeclination,
      this.selectedWaypoint.GridConvergence,
      this._internalUserCommonService.selectedWellDataForInternalUser.NorthReference
    );
  }

  private calculateTotalCorrection(
    declination: number,
    gridConvergence: number,
    referenceTo: MxSNorthReference
  ): number {
    let totalCorrection: number = declination;
    switch (referenceTo) {
      case MxSNorthReference.Magnetic:
        totalCorrection = 0;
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

  subscribeToShowEnd() {
    this.waypointPropertiesForm.get('ShowEnd').valueChanges.pipe(takeUntil(this.destroy$)).subscribe(checked => {
      if (this.isCallFromService) {
        return;
      }

      if (this.selectedWaypoint?.Id) {
        const waypointKey = this.selectedWaypoint.Id.toString();

        this.selectedWaypoint.ShowEnd = checked;
        if (checked) {
          // Store original EndDepth value before setting to MaximumDepth (equivalent to WPF OrignalSolution.EndDepth)
          if (!this.originalEndDepthValues.has(waypointKey)) {
            this.originalEndDepthValues.set(waypointKey, Number(this.selectedWaypoint.EndDepth));
          }

          this.isCallFromService = true;
          this.selectedWaypoint.EndDepth = MxSConstant.MaximumDepth;
          this.waypointPropertiesForm.controls['EndDepth'].setValue('End');
          this.waypointPropertiesForm.controls['ShowEnd'].setValue(true);
          this.waypointPropertiesForm.controls['EndDepth'].disable();
          this.isCallFromService = false;
        } else {
          this.isCallFromService = true;
          
          // Enable EndDepth field immediately when ShowEnd is unchecked
          this.waypointPropertiesForm.controls['EndDepth'].enable();
          this.waypointPropertiesForm.controls['ShowEnd'].setValue(false);

          // Restore original EndDepth value when ShowEnd is false
          const originalValue = this.originalEndDepthValues.get(waypointKey);
          if (originalValue !== undefined) {
            this.selectedWaypoint.EndDepth = originalValue;

            // Handle unit conversion for display
            if (this.isMetricSystem()) {
              this._unitsHandlingService
                .getVariableInfo(originalValue, 'EndDepth', 'English', 'Metric')
                .subscribe(convertedValue => {
                  const formattedValue = this.formatValueForDisplay(convertedValue);
                  this.waypointPropertiesForm.controls['EndDepth'].setValue(formattedValue);
                });
            } else {
              const formattedValue = this.formatValueForDisplay(originalValue);
              this.waypointPropertiesForm.controls['EndDepth'].setValue(formattedValue);
            }
          } else {
            // Fallback if no original value stored
            // Handle unit conversion when unchecking "End of Data"
            if (this.selectedWaypoint.EndDepth === MxSConstant.MaximumDepth) {
              // If it was maximum depth, convert and display based on unit system
              if (this.isMetricSystem()) {
                // Convert from feet (storage) to meters (display)
                this._unitsHandlingService
                  .getVariableInfo(MxSConstant.MaximumDepth, 'EndDepth', 'English', 'Metric')
                  .subscribe(convertedValue => {
                    const formattedValue = this.formatValueForDisplay(convertedValue);
                    this.waypointPropertiesForm.controls['EndDepth'].setValue(formattedValue);
                  });
              } else {
                // Display in feet with proper formatting
                const formattedValue = this.formatValueForDisplay(MxSConstant.MaximumDepth);
                this.waypointPropertiesForm.controls['EndDepth'].setValue(formattedValue);
              }
            } else {
              // For normal values, use existing logic with proper formatting
              const numValue = Number(this.selectedWaypoint.EndDepth);
              if (!isNaN(numValue)) {
                if (this.isMetricSystem()) {
                  this._unitsHandlingService
                    .getVariableInfo(numValue, 'EndDepth', 'English', 'Metric')
                    .subscribe(convertedValue => {
                      const formattedValue = this.formatValueForDisplay(convertedValue);
                      this.waypointPropertiesForm.controls['EndDepth'].setValue(formattedValue);
                    });
                } else {
                  const formattedValue = this.formatValueForDisplay(numValue);
                  this.waypointPropertiesForm.controls['EndDepth'].setValue(formattedValue);
                }
              }
            }
          }

          this.isCallFromService = false;
        }
        this.updateSelectedWaypointToWell();

        // Mark as modified only when user manually changes ShowEnd (not during programmatic updates)
        if (!this.isUpdatingFormProgrammatically && this.selectedWaypoint?.WellId) {
          this._internalUserCommonService.wellModifiedStatus(this.selectedWaypoint.WellId, true);
        }
      }
    });
  }

  // formatToDecimal(formName: string, controlName: string, decimal: number) {
  //   const control = this[formName].get(controlName);
  //   if (control && control.value) {
  //     const value = parseFloat(control.value);
  //     if (!isNaN(value)) {
  //       control.setValue(value.toFixed(decimal));
  //     }
  //   }
  // }
  previousValues: { [key: string]: any } = {};
  storePreviousValue(endDepth) {
    this.previousValues['EndDepth'] = endDepth;
  }

  formatToDecimal(formName: string, controlName: string, decimal: number) {
    const control = this[formName].get(controlName);
    if (control) {
      let value = parseFloat(control.value);

      if (isNaN(value) || control.value === '') {
        control.setValue(this.previousValues[controlName] || '0.000');
      } else {
        control.setValue(value.toFixed(decimal));
      }
    }
  }

  updateSelectedWaypointToWell() {
    let waypointIndex =
      this._internalUserCommonService.selectedWellDataForInternalUser.Waypoints.findIndex(
        x => x.Id === this.selectedWaypoint.Id
      );
    this._internalUserCommonService.selectedWellDataForInternalUser.Waypoints[waypointIndex] =
      this.selectedWaypoint;
  }

  // Setup unit system monitoring
  setupUnitSystemMonitoring(): void {
    this.unitSystemSignal.set(
      this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem
    );

    this._internalUserCommonService.unitSystemChanged
      .pipe(takeUntil(this.destroy$))
      .subscribe((newUnitSystem: number) => {
        if (newUnitSystem !== this.unitSystemSignal()) {
          this.unitSystemSignal.set(newUnitSystem);
        }
      });
  }

  // Load waypoint values for display based on current unit system
  loadWaypointValuesForDisplay(): void {
    if (!this.waypointPropertiesForm || !this.selectedWaypoint) return;

    // Always convert from the stored values in the selectedWaypoint object (stored in feet)
    // rather than from current form values to avoid double conversion issues

    if (this.isMetricSystem()) {
      // Convert from feet (storage) to meters (display) for depth fields
      if (this.selectedWaypoint.StartDepth != null && this.selectedWaypoint.StartDepth !== '') {
        const numValue = parseFloat(this.selectedWaypoint.StartDepth.toString());
        if (!isNaN(numValue)) {
          this._unitsHandlingService
            .getVariableInfo(numValue, 'StartDepth', 'English', 'Metric')
            .subscribe(convertedValue => {
              this.waypointPropertiesForm.patchValue(
                {
                  StartDepth: this.formatValueForDisplay(convertedValue),
                },
                { emitEvent: false }
              );
            });
        }
      }

      if (
        this.selectedWaypoint.EndDepth != null &&
        this.selectedWaypoint.EndDepth !== '' &&
        this.selectedWaypoint.EndDepth !== 'End'
      ) {
        // Check if EndDepth equals maximum depth and display "End"
        if (this.selectedWaypoint.EndDepth === MxSConstant.MaximumDepth) {
          this.waypointPropertiesForm.patchValue(
            {
              EndDepth: 'End',
            },
            { emitEvent: false }
          );
        } else {
          const numValue = parseFloat(this.selectedWaypoint.EndDepth.toString());
          if (!isNaN(numValue)) {
            this._unitsHandlingService
              .getVariableInfo(numValue, 'EndDepth', 'English', 'Metric')
              .subscribe(convertedValue => {
                this.waypointPropertiesForm.patchValue(
                  {
                    EndDepth: this.formatValueForDisplay(convertedValue),
                  },
                  { emitEvent: false }
                );
              });
          }
        }
      }

      // Handle VerticalDepth - check both Elevation (MFM) and VerticalDepth (IFR1)
      let verticalDepthValue =
        this.selectedWaypoint.Type === MxSWaypointTypeEnum.MFM
          ? this.selectedWaypoint.Elevation
          : this.selectedWaypoint.VerticalDepth;

      if (verticalDepthValue != null) {
        const numValue = parseFloat(verticalDepthValue.toString());
        if (!isNaN(numValue)) {
          this._unitsHandlingService
            .getVariableInfo(numValue, 'VerticalDepth', 'English', 'Metric')
            .subscribe(convertedValue => {
              this.waypointPropertiesForm.patchValue(
                {
                  VerticalDepth: this.formatValueForDisplay(convertedValue),
                },
                { emitEvent: false }
              );
            });
        }
      }
    } else {
      // Display in feet (no conversion needed) for depth fields - use stored values directly
      if (this.selectedWaypoint.StartDepth != null && this.selectedWaypoint.StartDepth !== '') {
        const numValue = parseFloat(this.selectedWaypoint.StartDepth.toString());
        if (!isNaN(numValue)) {
          this.waypointPropertiesForm.patchValue(
            {
              StartDepth: this.formatValueForDisplay(numValue),
            },
            { emitEvent: false }
          );
        }
      }

      if (
        this.selectedWaypoint.EndDepth != null &&
        this.selectedWaypoint.EndDepth !== '' &&
        this.selectedWaypoint.EndDepth !== 'End'
      ) {
        // Check if EndDepth equals maximum depth and display "End"
        if (this.selectedWaypoint.EndDepth === MxSConstant.MaximumDepth) {
          this.waypointPropertiesForm.patchValue(
            {
              EndDepth: 'End',
            },
            { emitEvent: false }
          );
        } else {
          const numValue = parseFloat(this.selectedWaypoint.EndDepth.toString());
          if (!isNaN(numValue)) {
            this.waypointPropertiesForm.patchValue(
              {
                EndDepth: this.formatValueForDisplay(numValue),
              },
              { emitEvent: false }
            );
          }
        }
      }

      // Handle VerticalDepth - check both Elevation (MFM) and VerticalDepth (IFR1)
      let verticalDepthValue =
        this.selectedWaypoint.Type === MxSWaypointTypeEnum.MFM
          ? this.selectedWaypoint.Elevation
          : this.selectedWaypoint.VerticalDepth;

      if (verticalDepthValue != null) {
        const numValue = parseFloat(verticalDepthValue.toString());
        if (!isNaN(numValue)) {
          this.waypointPropertiesForm.patchValue(
            {
              VerticalDepth: this.formatValueForDisplay(numValue),
            },
            { emitEvent: false }
          );
        }
      }
    }
    
    // Apply ShowEnd logic after all values are set to ensure EndDepth disable state is correct
    if (this.selectedWaypoint.ShowEnd) {
      this.waypointPropertiesForm.get('EndDepth')?.disable();
    } else {
      this.waypointPropertiesForm.get('EndDepth')?.enable();
    }
  }

  // Method to refresh values when unit system changes
  refreshValuesOnUnitSystemChange(): void {
    this.loadWaypointValuesForDisplay();
  }

  // Format value for display based on unit system
  formatValueForDisplay(value: number): string {
    if (value == null || isNaN(value)) return '';

    if (this.isMetricSystem()) {
      return value.toFixed(3); // 3 decimal places for metric
    } else {
      return value.toFixed(2); // 2 decimal places for English
    }
  }

  convertInputToFeetForStorage(value: string, propertyName: string): void {
    if (value === 'End' || value === '') return; // Skip conversion for special values

    const numValue = parseFloat(value);
    if (isNaN(numValue)) return;

    if (this.isMetricSystem()) {
      // Convert from meters (input) to feet (storage)
      this._unitsHandlingService
        .getVariableInfo(numValue, propertyName, 'Metric', 'English')
        .subscribe(convertedValue => {
          // Update the selectedWaypoint object - handle VerticalDepth mapping
          if (propertyName === 'VerticalDepth') {
            if (this.selectedWaypoint.Type === MxSWaypointTypeEnum.MFM) {
              this.selectedWaypoint.Elevation = convertedValue;
            } else {
              this.selectedWaypoint.VerticalDepth = convertedValue;
            }
          } else {
            this.selectedWaypoint[propertyName] = convertedValue;
          }
          this.updateSourceOnPropertyChange(propertyName);
          this.updateSelectedWaypointToWell();
          this._internalUserCommonService.updateEditedWellStatus();
        });
    } else {
      // Store directly in feet (no conversion needed) - handle VerticalDepth mapping
      if (propertyName === 'VerticalDepth') {
        if (this.selectedWaypoint.Type === MxSWaypointTypeEnum.MFM) {
          this.selectedWaypoint.Elevation = numValue;
        } else {
          this.selectedWaypoint.VerticalDepth = numValue;
        }
      } else {
        this.selectedWaypoint[propertyName] = numValue;
      }
      this.updateSourceOnPropertyChange(propertyName);
      this.updateSelectedWaypointToWell();
      this._internalUserCommonService.updateEditedWellStatus();
    }
  }

  // Check if current unit system is metric
  isMetricSystem(): boolean {
    return this.unitSystemSignal() === 1;
  }

  // Input handler for StartDepth that triggers on every keystroke
  onStartDepthInput(event: any): void {
    // Get the actual input value from the DOM element immediately
    const currentInputValue = event.target.value;
    // First update the general form (existing functionality)
    this.updateWaypointGeneralFormValue('StartDepth');

    // Then handle unit conversion if there's a value
    if (currentInputValue && currentInputValue !== '') {
      // Use the captured DOM value for unit conversion
      this.convertInputToFeetForStorage(currentInputValue.toString(), 'StartDepth');
      // Don't format to decimal here - let user finish typing first
    }
  }

  // Input handler for EndDepth that triggers on every keystroke
  onEndDepthInput(event: any): void {
    // Get the actual input value from the DOM element immediately
    const currentInputValue = event.target.value;
    // First update the general form (existing functionality)
    this.updateWaypointGeneralFormValue('EndDepth');

    // Then handle unit conversion if there's a value
    if (currentInputValue && currentInputValue !== '') {
      // Use the captured DOM value for unit conversion
      this.convertInputToFeetForStorage(currentInputValue.toString(), 'EndDepth');
      // Don't format to decimal here - let user finish typing first
    }
  }

  // Blur handlers for depth fields
  onStartDepthBlur(event: any): void {
    // Use setTimeout to ensure the DOM and form control are fully synchronized
    setTimeout(() => {
      // Get the actual input value from the DOM element
      const currentInputValue = event.target.value;
      if (currentInputValue) {
        // Use the captured DOM value, which is the newly entered value
       // this.convertInputToFeetForStorage(currentInputValue.toString(), 'StartDepth');
        // Use formatValueForDisplay which handles unit system logic
        const numValue = parseFloat(currentInputValue);
        if (!isNaN(numValue)) {
          const formattedValue = this.formatValueForDisplay(numValue);
          this.waypointPropertiesForm.get('StartDepth')?.setValue(formattedValue, { emitEvent: false });
        }
      }
    }, 10); // Small delay to ensure DOM is updated
  }

  onEndDepthBlur(event: any): void {
    // Use setTimeout to ensure the DOM and form control are fully synchronized
    setTimeout(() => {
      // Get the actual input value from the DOM element
      const currentInputValue = event.target.value;
      if (currentInputValue && currentInputValue !== 'End') {
        // Use the captured DOM value, which is the newly entered value
       // this.convertInputToFeetForStorage(currentInputValue.toString(), 'EndDepth');

        // Check if the stored value equals maximum depth and display "End" if so
        if (this.selectedWaypoint.EndDepth === MxSConstant.MaximumDepth) {
          this.waypointPropertiesForm.get('EndDepth')?.setValue('End', { emitEvent: false });
        } else {
          // Use formatValueForDisplay which handles unit system logic
          const numValue = parseFloat(currentInputValue);
          if (!isNaN(numValue)) {
            const formattedValue = this.formatValueForDisplay(numValue);
            this.waypointPropertiesForm.get('EndDepth')?.setValue(formattedValue, { emitEvent: false });
          }
        }
      }
    }, 10); // Small delay to ensure DOM is updated
  }

  onVerticalDepthBlur(): void {
    const verticalDepthValue = this.waypointPropertiesForm.get('VerticalDepth')?.value;
    if (verticalDepthValue) {
      this.convertInputToFeetForStorage(verticalDepthValue.toString(), 'VerticalDepth');
    }
  }
    onVerticalDepthBlurs(): void {
    const verticalDepthValue = this.waypointPropertiesForm.get('VerticalDepth')?.value;
      // Format the displayed value based on unit system (2 decimals for Feet, 3 for Metric)
      const numValue = parseFloat(verticalDepthValue);
      if (!isNaN(numValue)) {
        const formattedValue = this.formatValueForDisplay(numValue);
        this.waypointPropertiesForm.get('VerticalDepth')?.setValue(formattedValue, { emitEvent: false });
      }
    
  }

  // Initialize ShowEnd property for waypoint based on EndDepth value (equivalent to WPF logic)
  private initializeShowEndForWaypoint(waypoint: Waypoint): void {
    if (!waypoint?.Id) return;

    const waypointKey = waypoint.Id.toString();

    // If EndDepth equals MaximumDepth, set ShowEnd to true (like WPF does)
    if (Number(waypoint.EndDepth) === MxSConstant.MaximumDepth && !waypoint.ShowEnd) {
      waypoint.ShowEnd = true;
      // Store the original value for change tracking
      if (!this.originalEndDepthValues.has(waypointKey)) {
        this.originalEndDepthValues.set(waypointKey, Number(waypoint.EndDepth));
      }
    }
  }

  // Clear original values cache
  private clearOriginalValues(): void {
    this.originalEndDepthValues.clear();
  }

  // Save isGeoDecimal format preference to localStorage
  private saveGeoDecimalToLocalStorage(): void {
    if (this.selectedWaypoint?.Id && this.selectedWell?.Id) {
      const key = `geoDecimal_${this.selectedWell.Id}_${this.selectedWaypoint.Id}`;
      localStorage.setItem(key, JSON.stringify(this.isGeoDecimal));
    }
  }

  // Restore isGeoDecimal format preference from localStorage
  private restoreGeoDecimalFromLocalStorage(): void {
    if (this.selectedWaypoint?.Id && this.selectedWell?.Id) {
      const key = `geoDecimal_${this.selectedWell.Id}_${this.selectedWaypoint.Id}`;
      const stored = localStorage.getItem(key);
      if (stored !== null) {
        this.isGeoDecimal = JSON.parse(stored);
        this.selectedWaypoint.IsGeographicLocationInDecimal = this.isGeoDecimal;
      } else {
        // Fallback to waypoint's stored property
        this.isGeoDecimal = this.selectedWaypoint?.IsGeographicLocationInDecimal ?? false;
      }
    } else {
      this.isGeoDecimal = this.selectedWaypoint?.IsGeographicLocationInDecimal ?? false;
    }
  }
  onBlurResetDecimal(formName: string, controlName: string, decimal: number) {
    const control = this[formName]?.get(controlName);
    if (control) {
      let value = parseFloat(control.value);

      if (isNaN(value) || control.value === '' || control.value === null) {
        control.setValue(this.previousValues[controlName] || '0');
      }

      this.updateIFR1FormValue(controlName);
    }
  }

  onGridConvergenceBlur(formName: string): void {
    const control = this[formName]?.get('GridConvergence');
    if (control && (control.value === null || control.value === '' || control.value === undefined)) {
      control.setValue('0.000');
      this.selectedWaypoint.GridConvergence = 0;
      this.updateSelectedWaypointToWell();
    }
  }

    // ================== CONTEXT MENU LOGIC ==================
contextMenuVisible = false;
contextMenuPosition = { x: 0, y: 0 };
currentInput: HTMLInputElement | null = null;

@HostListener('document:click')
hideMenu() {
  this.contextMenuVisible = false;
}

onRightClick(event: MouseEvent) {
  event.preventDefault();
  const input = (event.target as HTMLElement).closest('input') as HTMLInputElement | null;
  if (!input) return;
  this.currentInput = input;
  this.contextMenuPosition = { x: event.clientX, y: event.clientY };
  this.contextMenuVisible = true;
}

cutText() {
  if (!this.currentInput) return;
  navigator.clipboard.writeText(this.currentInput.value);
  this.currentInput.value = '';
  this.currentInput.dispatchEvent(new Event('input'));
  this.contextMenuVisible = false;
}

copyText() {
  if (!this.currentInput) return;
  navigator.clipboard.writeText(this.currentInput.value);
  this.contextMenuVisible = false;
}

async pasteText() {
  if (!this.currentInput) return;
  this.currentInput.value = await navigator.clipboard.readText();
  this.currentInput.dispatchEvent(new Event('input'));
  this.contextMenuVisible = false;
}

  // Store original form values for dirty field tracking
  private storeOriginalFormValues(): void {
    // Store waypoint general form values
    this.originalWaypoint = {};
    if (this.waypointPropertiesForm) {
      Object.keys(this.waypointPropertiesForm.controls).forEach(key => {
        this.originalWaypoint[key] = this.waypointPropertiesForm.get(key)?.value;
      });
    }

    // Store MFM form values
    this.originalMFM = {};
    if (this.mfmPropertiesForm) {
      Object.keys(this.mfmPropertiesForm.controls).forEach(key => {
        this.originalMFM[key] = this.mfmPropertiesForm.get(key)?.value;
      });
    }

    // Store IFR1 form values
    this.originalIFR1 = {};
    if (this.ifr1PropertiesForm) {
      Object.keys(this.ifr1PropertiesForm.controls).forEach(key => {
        this.originalIFR1[key] = this.ifr1PropertiesForm.get(key)?.value;
      });
    }
  }

  // Check if a field has been modified from its original value
  public isFieldDirty(formName: 'waypoint' | 'mfm' | 'ifr1', fieldName: string): boolean {
    let originalValues: any;
    let currentForm: UntypedFormGroup;

    switch (formName) {
      case 'waypoint':
        originalValues = this.originalWaypoint;
        currentForm = this.waypointPropertiesForm;
        break;
      case 'mfm':
        originalValues = this.originalMFM;
        currentForm = this.mfmPropertiesForm;
        break;
      case 'ifr1':
        originalValues = this.originalIFR1;
        currentForm = this.ifr1PropertiesForm;
        break;
      default:
        return false;
    }

    if (!currentForm || !originalValues || originalValues[fieldName] === undefined) {
      return false;
    }

    const currentValue = currentForm.get(fieldName)?.value;
    const originalValue = originalValues[fieldName];

    // Handle different value types
    if (currentValue === null && originalValue === null) {
      return false;
    }
    if (currentValue === null || originalValue === null) {
      return true;
    }

    // For numeric fields, compare as numbers
    if (typeof currentValue === 'number' || typeof originalValue === 'number') {
      return Number(currentValue) !== Number(originalValue);
    }

    // For date fields
    if (currentValue instanceof Date || originalValue instanceof Date) {
      return new Date(currentValue).getTime() !== new Date(originalValue).getTime();
    }

    // For string/other fields
    return currentValue !== originalValue;
  }

}
