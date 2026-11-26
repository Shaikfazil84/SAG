import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, inject, OnInit, OnDestroy } from '@angular/core';
import {
  ReactiveFormsModule,
  UntypedFormBuilder,
  UntypedFormGroup,
  Validators,
} from '@angular/forms';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzDatePickerModule } from 'ng-zorro-antd/date-picker';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzModalService } from 'ng-zorro-antd/modal';
import { Subject, Subscription, takeUntil } from 'rxjs';
import { MxSConstant } from 'src/app/constants/MxSConstant';
import { MxSFormatType } from 'src/app/enums/MxSFormatTypeEnum';
import {
  MxSObservatoryDataType,
  MxSObservatoryDataTypeDescriptions,
} from 'src/app/enums/MxSObservatoryDataType';
import {
  MxSSolutionService,
  MxSSolutionServiceDescriptions,
} from 'src/app/enums/MxSSolutionService';
import { MxSUnitSystemEnum } from 'src/app/enums/MxSUnitSystemEnum';
import { MxSWaypointTypeEnum } from 'src/app/enums/MxSWaypointTypeEnum';
import { CalcMagValues } from 'src/app/models/CalcMagValues';
import { Coordinate2D } from 'src/app/models/Coordinate2D';
import { ObservatoryStation } from 'src/app/models/ObservatoryStation';
import { ResultObject } from 'src/app/models/ResultObject';
import { Solution } from 'src/app/models/Solutions';
import { Waypoint } from 'src/app/models/Waypoint';
import { AlphabeticalSortPipe } from 'src/app/pipes/aplabatic-sort.pipe';
import { CommunicationService } from 'src/app/services/communication.service';
import { JSONService } from 'src/app/services/default-json.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { RunService } from 'src/app/services/run.service';
import { SolutionService } from 'src/app/services/solution-service';
import { AppConstants } from 'src/app/utilities/AppConstants';
import { UnitConverter } from 'src/app/utilities/UnitConverter';

@Component({
  selector: 'app-ifr2',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    NzFormModule,
    NzSelectModule,
    NzInputModule,
    NzButtonModule,
    NzCheckboxModule,
    NzDatePickerModule,
    NzIconModule,
    AlphabeticalSortPipe,
  ],
  templateUrl: './ifr2.component.html',
  styleUrl: './ifr2.component.less',
})
export class Ifr2Component implements OnInit, OnDestroy {
  public ifr2PropertiesForm: UntypedFormGroup;
  public observatoryData: any;
  public magneticModelInfo: any = [];
  public enumDescriptions = MxSObservatoryDataTypeDescriptions;
  public solutionService = MxSSolutionService;
  public observatoryStations: any[] = [];
  public isCanEdit: boolean = true;
  public isIfr2Disabled: boolean = true;
  public earthRadius = 6378.137;
  private _originalIFR2MagneticModel: string | null = null;
  private _originalIFR2MagneticFieldStrength: number | null = null;
  private _originalIFR2DipAngle: number | null = null;
  private _originalIFR2Declination: number | null = null;
  public rigToObsOffsetBTotal: any = 'n/a';
  public rigToObsOffsetDip: any = 'n/a';
  public rigToObsOffsetDeclination: any = 'n/a';
  public distance: any = '';
  public distanceUnitLabel = 'miles';
  public isDistanceGreaterthan5km = true;
  public distanceUnit: any;
  public isenablePopulatesitevalues = false;
  public date = new Date();
  public _jsonService = inject(JSONService);
  private destroy$ = new Subject<void>();
  private subscriptions: Subscription = new Subscription();
  private isUpdating: boolean = false; // Flag to prevent re-entrant updates
  private isUpdatingObservatory: boolean = false; // Flag to prevent observatory change loops
  private isInitialMagneticModelLoad: boolean = true; // Flag to track initial form loading


  constructor(
    public _internalUserCommonService: InternalUserCommonService,
    private _runService: RunService,
    private _communicationService: CommunicationService,
    private fb: UntypedFormBuilder,
    private cdr: ChangeDetectorRef,
    private _solutionService: SolutionService,
    private _modal: NzModalService
  ) {
    this.ifr2PropertiesForm = this.initIFR2Properties();
    this.applyFilter();
    this.subscribeSolutionChange();

    this.subscriptions.add(
      this._internalUserCommonService.isMagneticModelUpdate
        .pipe(takeUntil(this.destroy$))
        .subscribe(data => {
          this.applyFilter();
        })
    );

    this.subscriptions.add(
      this._internalUserCommonService.unitSystemChanged
        .pipe(takeUntil(this.destroy$))
        .subscribe(() => {
          this.refreshDistanceToText();
        })
    );
  }

  /**
   * Ensures the solution has a MagneticModel assigned.
   * If not, assigns the latest BGGM model from the service.
   * @returns The magnetic model value (either existing or newly assigned)
   */
  private ensureSolutionHasMagneticModel(): string {
    if (!this._internalUserCommonService.selectedSolution.MagneticModel) {
      const defaultModel = this._solutionService.getMaxBGGMMagneticModel() || 'BGGM2019';
      this._internalUserCommonService.selectedSolution.MagneticModel = defaultModel;
      return defaultModel;
    }
    return this._internalUserCommonService.selectedSolution.MagneticModel;
  }

  /**
   * Ensures the solution has a valid CalculationDate.
   * If the date is MinValue (year <= 1900) or invalid, sets it to today's date.
   * Similar to C# logic: if (CalculationDate == DateTime.MinValue) CalculationDate = DateTime.Now
   */
  private ensureValidCalculationDate(): void {
    if (!this._internalUserCommonService.selectedSolution) return;

    let calcDate = this._internalUserCommonService.selectedSolution.CalculationDate;

    // JSON.parse returns dates as strings — convert to Date object at noon UTC
    // to prevent timezone shifts across day boundaries.
    if (typeof calcDate === 'string') {
      const parsed = new Date(calcDate);
      // Use local date components (since string without Z is parsed as local)
      // and normalize to noon UTC to avoid day-boundary issues.
      calcDate = new Date(Date.UTC(
        parsed.getFullYear(),
        parsed.getMonth(),
        parsed.getDate(),
        12, 0, 0
      ));
      this._internalUserCommonService.selectedSolution.CalculationDate = calcDate;
    }

    const isMinValueOrInvalid = !calcDate || 
                                 !(calcDate instanceof Date) || 
                                 isNaN(calcDate.getTime()) || 
                                 calcDate.getFullYear() <= 1900;

    if (isMinValueOrInvalid) {
      this._internalUserCommonService.selectedSolution.CalculationDate = new Date();
    }
  }

  applyFilter() {
    if (this._internalUserCommonService.magneticModelInfo.length > 0) {
      this.magneticModelInfo = this._internalUserCommonService.magneticModelInfo;
      // Don't re-initialize the form here, just update the magnetic model if needed
      if (this._internalUserCommonService.selectedSolution) {
        this.initializeIFR2Values();
        const magneticModel = this.ensureSolutionHasMagneticModel();
        this.ifr2PropertiesForm.patchValue({
          MagneticModel: magneticModel
        }, { emitEvent: false });
      }
    }
  }
  ngOnInit(): void {
    this.distanceUnitLabel = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem === MxSUnitSystemEnum.English ? 'mile' : 'kilometer';
    this.getObservatoryStation(true);

    if (this._internalUserCommonService.selectedSolution) {
      this.updateFormState();

      this.updateRunSolutionChange();// Set editability based on well lock
      this.isCanEdit = !this._internalUserCommonService.isWellPropertiesLocked();
    } else {
      this.ifr2PropertiesForm = this.initIFR2Properties();
      this.ifr2PropertiesForm.disable();
    }
    this.ifr2PropertiesForm.get('DistanceUnit').disable();
    this.disableFieldsOnInvalidRun();
  }

  ngOnDestroy() {
    this.subscriptions.unsubscribe();
    this.destroy$.next();   // signal completion
    this.destroy$.complete();
  }
  private disableFieldsOnInvalidRun() {
    const hasRun = this.isRunNumberValid();
    const serviceName = MxSSolutionServiceDescriptions.find(
      s => s.value === this._internalUserCommonService.selectedSolution?.Service
    )?.name;
    const isIfr2Service = serviceName?.toUpperCase().includes('IFR2') ?? false;
    const isWellPropertiesLocked = this._internalUserCommonService.isWellPropertiesLocked();
    const controls = [
      'ObservatoryStation',
      'ObsDataType',
      'CalculationDate',
      'MagneticModel',
      'ObsSiteBTotal',
      'ObsSiteDip',
      'ObsSiteDeclination',
    ];
    if (isWellPropertiesLocked) {
      controls.forEach(ctrl => this.ifr2PropertiesForm.get(ctrl)?.disable());
    } else if (hasRun && isIfr2Service) {
      controls.forEach(ctrl => {
        if (ctrl === 'ObsDataType' && this.isenablePopulatesitevalues) {
          this.ifr2PropertiesForm.get(ctrl)?.disable();
        } else {
          this.ifr2PropertiesForm.get(ctrl)?.enable();
        }
      });
    } else {
      controls.forEach(ctrl => this.ifr2PropertiesForm.get(ctrl)?.disable());
    }
    this.ifr2PropertiesForm.get('DistanceUnit')?.disable();
  }

  public initIFR2Properties() {
    const defaultMagneticModel = this._solutionService.getMaxBGGMMagneticModel() || 'BGGM2019';
    return this.fb.group({
      ObservatoryStation: [this._internalUserCommonService.selectedSolution?.ObservatoryStation?.Id || ''],
      IsSolutionActive: [this.getPinWells()?.ShowActive],
      DistanceUnit: [],
      ObsDataType: [this._internalUserCommonService.selectedSolution?.ObsDataType],
      CalculationDate: [this.date],
      MagneticModel: [this._internalUserCommonService.selectedSolution?.MagneticModel || defaultMagneticModel],
      ObsSiteBTotal: [
        this._internalUserCommonService.selectedSolution?.ObsSiteBTotal ?? '',
        [Validators.required],
      ],
      ObsSiteDip: [
        this._internalUserCommonService.selectedSolution?.ObsSiteDip !== null &&
          this._internalUserCommonService.selectedSolution?.ObsSiteDip !== undefined
          ? this._internalUserCommonService.selectedSolution.ObsSiteDip.toFixed(3)
          : '',
        [Validators.required],
      ],
      ObsSiteDeclination: [
        this._internalUserCommonService.selectedSolution?.ObsSiteDeclination !== null &&
          this._internalUserCommonService.selectedSolution?.ObsSiteDeclination !== undefined
          ? this._internalUserCommonService.selectedSolution.ObsSiteDeclination.toFixed(3)
          : '',
        [Validators.required],
      ],
      RigToObsOffsetDeclination: [{ value: this.rigToObsOffsetBTotal, disabled: true }],
      IfrMagneticDipAngle: [{ value: this.rigToObsOffsetDip, disabled: true }],
      IfrDeclination: [{ value: this.rigToObsOffsetDeclination, disabled: true }],
    });
  }

  isRunNumberValid(): boolean {
    return this._internalUserCommonService.selectedWellDataForInternalUser?.Runs?.length > 0;
  }
  subscribeSolutionChange() {
    this.subscriptions.add(
      this._internalUserCommonService.isRunNumberUpdated
        .pipe(takeUntil(this.destroy$))
        .subscribe(data => {
          this.updateRunSolutionChange();
        })
    );

    this.subscriptions.add(
      this._internalUserCommonService.isSolutionUpdated
        .pipe(takeUntil(this.destroy$))
        .subscribe(data => {
          this.updateRunSolutionChange();
        })
    );
  }

  private updateRunSolutionChange() {
    // Prevent re-entrant calls
    if (this.isUpdating) return;

    this.isUpdating = true;

    try {
      if (this._internalUserCommonService.selectedSolution) {
        // Initialize values for comparison
        this.initializeIFR2Values();
        
        // Ensure CalculationDate is set to today if it's MinValue or invalid
        this.ensureValidCalculationDate();

        // Re-evaluate isenablePopulatesitevalues so Data Type stays disabled for JCO/FMC
        const obsDescription = this._internalUserCommonService.selectedSolution?.ObservatoryStation?.Description;
        this.setEnablePopulateSiteValues(obsDescription || '');
        
        this.setRigToObsValues();
        this.refreshDistanceToText();

        // Update all form values with the new solution (without re-initializing the form)
        this.updateFormValues();

        // Update form state (enable/disable controls)
        this.updateFormState();
      } else {
        // No solution selected - reset form
        this.resetForm();
      }
      this.disableFieldsOnInvalidRun();
    } finally {
      // Always reset the flag
      this.isUpdating = false;
    }
  }

  private resetForm() {
    const defaultMagneticModel = this._solutionService.getMaxBGGMMagneticModel() || 'BGGM2019';
    this.ifr2PropertiesForm.reset({
      ObservatoryStation: '',
      IsSolutionActive: this.getPinWells()?.ShowActive,
      DistanceUnit: '',
      ObsDataType: null,
      CalculationDate: this.date,
      MagneticModel: defaultMagneticModel,
      ObsSiteBTotal: '',
      ObsSiteDip: '',
      ObsSiteDeclination: '',
      RigToObsOffsetDeclination: 'n/a',
      IfrMagneticDipAngle: 'n/a',
      IfrDeclination: 'n/a',
    });
    this.rigToObsOffsetBTotal = 'n/a';
    this.rigToObsOffsetDip = 'n/a';
    this.rigToObsOffsetDeclination = 'n/a';
  }

  public getObservatoryStation(showActive: boolean = false) {
    this._communicationService
      .getObservatoryStations(`/observatorystations/${showActive}`)
      .pipe(takeUntil(this.destroy$))
      .subscribe((response: any) => {
        if (response.Success && response.Data) {
          this.observatoryStations = response.Data;

          // After updating the list, check if the current solution's observatory is still in the list
          const currentObservatoryId = this._internalUserCommonService.selectedSolution?.ObservatoryStation?.Id;
          if (currentObservatoryId) {
            const existsInList = this.observatoryStations.some(obs => obs.Id === currentObservatoryId);
            if (existsInList) {
              // Keep the current selection - it exists in the filtered list
              this.ifr2PropertiesForm.controls['ObservatoryStation'].setValue(currentObservatoryId, { emitEvent: false });
            } else {
              // Clear the selection - the current observatory is not in the filtered list
              this.ifr2PropertiesForm.controls['ObservatoryStation'].setValue(null, { emitEvent: false });
            }
          }
        }
      });
  }

  onResetObservatory() {
    this.ifr2PropertiesForm.controls['ObservatoryStation'].setValue('');
  }

  private previousCheckedState: boolean = true;
  onShowObservatory(checked: boolean): void {
    // Add null check to prevent error when selectedSolution is null
    if (this._internalUserCommonService.selectedSolution) {
      this._internalUserCommonService.selectedSolution.IsSolutionActive = this.ifr2PropertiesForm.get('IsSolutionActive').value;
    }
    if (checked !== this.previousCheckedState) {
      this.previousCheckedState = checked;
      // Don't clear the selection yet - wait until we get the new list
      this.getObservatoryStation(checked);
    }
  }

  onObserStationChange(observatoryId: string): void {
    // Prevent infinite loop when updating form values programmatically
    if (this.isUpdatingObservatory || this.isUpdating) {
      return;
    }

    // Check if the observatory is actually changing from the current solution value
    const currentObservatoryId = this._internalUserCommonService.selectedSolution?.ObservatoryStation?.Id;
    const isActualChange = currentObservatoryId !== observatoryId;

    this.isUpdatingObservatory = true;
    try {
      if (this.updateSelectedObservatoryStationById(observatoryId)) {
        // Get the description from the Id to load values
        const observatory = this.observatoryStations?.find(o => o.Id === observatoryId);
        if (observatory) {
          // Only reload observatory site values when the user actually changes the observatory.
          // During component re-initialization (e.g. navigating back from dashboard),
          // the observatory hasn't changed so we must keep the saved values from the database.
          if (isActualChange) {
            this.loadObsSiteValue(observatory.Description);
          }
          this.refreshDistanceToText();

          // Show warning popup only when user actually changes observatory and distance > 5km
          if (isActualChange && this.isDistanceGreaterthan5km) {
            this._modal.warning({
              nzTitle: 'Distance Warning',
              nzContent: 'Verify you have selected the correct observatory station and/or entered the correct well head location. The distance from the well head to the observatory station exceeds 5 km.',
              nzOkText: 'Okay',
              nzCentered: true
            });
          }
          
          // Mark as modified since the user actually changed the observatory
          if (isActualChange) {
            this._internalUserCommonService.wellModifiedStatus(
              this._internalUserCommonService.selectedWellDataForInternalUser.Id,
              true
            );
          }
        }
      }
    } finally {
      this.isUpdatingObservatory = false;
    }
  }

  magneticValuesChangedUpdate() {
    // Prevent infinite loop when updating form values programmatically
    if (this.isUpdatingObservatory || this.isUpdating) return;

    // Skip during initial form load — the magnetic model dropdown fires ngModelChange
    // when first rendered, which would incorrectly trigger an API call and overwrite
    // saved observatory site values (especially for JCO/FMC streams).
    if (this.isInitialMagneticModelLoad) return;

    this._internalUserCommonService.selectedSolution.MagneticModel = this.ifr2PropertiesForm.get('MagneticModel').value;
    if (this._internalUserCommonService.selectedSolution != null && this.isIFR2MagneticValuesDifferent()) {
      if (
        this._internalUserCommonService.selectedSolution?.ObservatoryStation != null &&
        this._internalUserCommonService.selectedSolution?.ObservatoryStation?.Description != null
      ) {
        this.loadObsSiteValue(this._internalUserCommonService.selectedSolution?.ObservatoryStation?.Description);
      }
    }
  }

  onMagneticModelUserChange(newValue: any) {
    // Skip the first call which happens during form initialization
    if (this.isInitialMagneticModelLoad) {
      this.isInitialMagneticModelLoad = false;
      return;
    }
    
    // Only call wellModifiedStatus if it's a real user change (not initial load)
    if (!this.isUpdating && !this.isUpdatingObservatory) {
      this._internalUserCommonService.wellModifiedStatus(
        this._internalUserCommonService.selectedWellDataForInternalUser.Id, 
        true
      );
    }
  }

  private initializeIFR2Values() {
    this._originalIFR2MagneticModel = this._internalUserCommonService.selectedSolution?.MagneticModel;
    this._originalIFR2MagneticFieldStrength = this._internalUserCommonService.selectedSolution?.ObsSiteBTotal;
    this._originalIFR2DipAngle = this._internalUserCommonService.selectedSolution?.ObsSiteDip;
    this._originalIFR2Declination = this._internalUserCommonService.selectedSolution?.ObsSiteDeclination;
  }

  private isIFR2MagneticValuesDifferent(): boolean {
    if (this._originalIFR2MagneticModel !== null) {
      if (
        !(this._internalUserCommonService.selectedSolution.MagneticModel === this._originalIFR2MagneticModel) ||
        this._originalIFR2MagneticFieldStrength !== this._internalUserCommonService.selectedSolution.ObsSiteBTotal ||
        this._originalIFR2DipAngle !== this._internalUserCommonService.selectedSolution.ObsSiteDip ||
        this._originalIFR2Declination !== this._internalUserCommonService.selectedSolution.ObsSiteDeclination
      ) {
        return true;
      }
    }
    return false;
  }

  public setEnablePopulateSiteValues(description: string) {
    if (!description || description.trim() === '') {
      this.isenablePopulatesitevalues = false;
      return;
    }
    if (description.toUpperCase().includes('JCO') || description.toUpperCase().includes('FMC')) {
      this.isenablePopulatesitevalues = true;
    }
    else {
      this.isenablePopulatesitevalues = false;
    }
  }

  public populateSiteValues(description: string) {
    let elevationInMetre = -UnitConverter.convert(
      MxSUnitSystemEnum.English,
      MxSUnitSystemEnum.Metric,
      this._internalUserCommonService.selectedWellDataForInternalUser.Elevation,
      MxSFormatType.MeasuredDepthDistance
    );

    const descriptionUpper = this._internalUserCommonService.selectedSolution?.ObservatoryStation?.Description?.toUpperCase();
    this.setEnablePopulateSiteValues(descriptionUpper);
    if (descriptionUpper.includes('JCO')) {
      elevationInMetre = MxSConstant.ElevationInMetre_JCO;
    } else if (descriptionUpper.includes('FMC')) {
      elevationInMetre = MxSConstant.ElevationInMetre_FMC;
    }
    const coordInput: any = {
      coordSys: this._internalUserCommonService.selectedWellDataForInternalUser.ProjectionGridSystem,
      lat: this._internalUserCommonService.selectedSolution.ObservatoryStation.Latitude,
      lng: this._internalUserCommonService.selectedSolution.ObservatoryStation.Longitude,
    };

    this._communicationService.getCoordinate2D(coordInput)
      .pipe(takeUntil(this.destroy$))
      .subscribe((data: ResultObject) => {
      if (data.Success) {
        const coordinate2Dres: Coordinate2D = data?.Data;
        // Sync form value to solution and ensure it has a magnetic model
        const formMagneticModel = this.ifr2PropertiesForm.get('MagneticModel')?.value;
        if (formMagneticModel) {
          this._internalUserCommonService.selectedSolution.MagneticModel = formMagneticModel;
        }
        const magneticModel = this.ensureSolutionHasMagneticModel();
        
        const advancedCoordInput: any = {
          coordSys: this._internalUserCommonService.selectedWellDataForInternalUser.ProjectionGridSystem,
          magModel: magneticModel,
          date: this._internalUserCommonService.selectedSolution.CalculationDate,
          tvd: elevationInMetre,
          lat: coordinate2Dres.Lat,
          lng: coordinate2Dres.Lng,
        };

        this._communicationService.calculateMagneticParameters(advancedCoordInput)
          .pipe(takeUntil(this.destroy$))
          .subscribe(
          (data: ResultObject) => {
            if (data.Success) {
              const magCoordResults: CalcMagValues = data?.Data;
              this._internalUserCommonService.selectedSolution.ObsSiteBTotal = magCoordResults.MagneticFieldStrength;
              this._internalUserCommonService.selectedSolution.ObsSiteDip = magCoordResults.MagneticDipAngle;
              this._internalUserCommonService.selectedSolution.ObsSiteDeclination = magCoordResults.MagneticDeclination;
              this.setRigToObsValues();
              this.updateFormValues();
            }
          },
          err => {
            this._internalUserCommonService.errorHandeling(err);
          }
        );
      }
    });
    // Note: wellModifiedStatus should be called by the caller (e.g., button click handler)
    // not here, to avoid marking well as modified during automatic loading/refresh
  }

  private loadObsSiteValue(description: string) {
    this.setEnablePopulateSiteValues(description);
    if (this.isenablePopulatesitevalues) {
      this._internalUserCommonService.selectedSolution.ObsDataType = MxSObservatoryDataType.OffsetRequired;
      this.populateSiteValues(description);
    } else {
      this.loadSiteValuesFromWaypoint();
    }
  }

  private loadSiteValuesFromWaypoint() {
    const waypoint = this.getIFRWaypoint();
    if (waypoint != null) {
      this._internalUserCommonService.selectedSolution.ObsSiteBTotal = waypoint.RefBTotal;
      this._internalUserCommonService.selectedSolution.ObsSiteDip = waypoint.RefDip;
      this._internalUserCommonService.selectedSolution.ObsSiteDeclination = waypoint.RefDeclination;
    } else {
      this._internalUserCommonService.selectedSolution.ObsSiteBTotal = 0;
      this._internalUserCommonService.selectedSolution.ObsSiteDip = 0;
      this._internalUserCommonService.selectedSolution.ObsSiteDeclination = 0;
    }
    this.setRigToObsValues();
    this.updateFormValues();
  }

  private getIFRWaypoint(): Waypoint {
    let waypoint = this._internalUserCommonService.selectedWellDataForInternalUser.Waypoints.find(
      w =>
        Number(w.StartDepth) <= this._internalUserCommonService.selectedSolution.StartDepth &&
        Number(w.EndDepth) >= this._internalUserCommonService.selectedSolution.EndDepth &&
        w.Type === MxSWaypointTypeEnum.IFR1
    );

    if (waypoint === null || waypoint === undefined) {
      waypoint = this._internalUserCommonService.selectedWellDataForInternalUser.Waypoints.find(p =>
        (Number(p.EndDepth) >= this._internalUserCommonService.selectedSolution.StartDepth && Number(p.EndDepth) <= this._internalUserCommonService.selectedSolution.EndDepth && p.Type === MxSWaypointTypeEnum.IFR1) ||
        (Number(p.StartDepth) >= this._internalUserCommonService.selectedSolution.StartDepth && p.StartDepth <= this._internalUserCommonService.selectedSolution.EndDepth && p.Type === MxSWaypointTypeEnum.IFR1)
      );
    }
    return waypoint;
  }

  private updateSelectedObservatoryStationById(observatoryId: string): boolean {
    if (!observatoryId) {
      return false;
    }
    const observatoryStation =
      this.tryGetObservatoryStationById(observatoryId) ??
      this.observatoryStations.find(o => o.Id === observatoryId);

    if (observatoryStation) {
      this._internalUserCommonService.selectedSolution.ObservatoryStation = observatoryStation;
      this._internalUserCommonService.selectedSolution.ObservatoryStationId = observatoryStation.Id;
      return true;
    }
    return false;
  }

  private tryGetObservatoryStationById(observatoryId: string): ObservatoryStation | null {
    const well = this._internalUserCommonService.selectedWellDataForInternalUser;
    if (well) {
      for (const run of well.Runs) {
        for (const solution of run.Solutions) {
          if (solution.ObservatoryStation?.Id === observatoryId) {
            return solution.ObservatoryStation;
          }
        }
      }
    }
    return null;
  }

  private setRigToObsValues() {
    const waypoint = this.getIFRWaypoint();
    if (this.checkSolutionForRigToObsOffset(waypoint)) {
      this.rigToObsOffsetBTotal = 'n/a';
      this.rigToObsOffsetDip = 'n/a';
      this.rigToObsOffsetDeclination = 'n/a';
    } else {
      this.rigToObsOffsetBTotal = waypoint.RefBTotal - this._internalUserCommonService.selectedSolution.ObsSiteBTotal;
      this.rigToObsOffsetDip = waypoint.RefDip - this._internalUserCommonService.selectedSolution.ObsSiteDip;
      this.rigToObsOffsetDeclination =
        waypoint.RefDeclination - this._internalUserCommonService.selectedSolution.ObsSiteDeclination;
    }
  }

  private checkSolutionForRigToObsOffset(waypoint: Waypoint | null): boolean {
    return (
      this._internalUserCommonService.selectedSolution == null ||
      this._internalUserCommonService.selectedSolution.ObsDataType === MxSObservatoryDataType.OffsetNotRequired ||
      waypoint == null
    );
  }

  private refreshDistanceToText() {
    // Reset distance and flag
    this.distance = '';
    this.isDistanceGreaterthan5km = false;

    if (!this._internalUserCommonService.selectedWellDataForInternalUser) {
      return;
    }

    // Set distance unit label based on well's unit system
    this.distanceUnit = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem === MxSUnitSystemEnum.English 
      ? AppConstants.Mile 
      : AppConstants.Kilometer;
    this.distanceUnitLabel = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem === MxSUnitSystemEnum.English 
      ? 'mile' 
      : 'kilometer';

    // Only calculate distance for IFR2 solutions with an observatory station
    if (
      this._internalUserCommonService.selectedSolution &&
      this._internalUserCommonService.selectedSolution.ObservatoryStation &&
      MxSSolutionService[this._internalUserCommonService.selectedSolution.Service].includes('IIFR')
    ) {
      // Check if well coordinates are valid
      if (
        this._internalUserCommonService.selectedWellDataForInternalUser.Latitude === 0 || 
        this._internalUserCommonService.selectedWellDataForInternalUser.Longitude === 0
      ) {
        this.distance = 'N/A';
      } else {
        // Calculate distance in kilometers
        let dis = this.calculateDistance(
          this._internalUserCommonService.selectedWellDataForInternalUser.Latitude,
          this._internalUserCommonService.selectedWellDataForInternalUser.Longitude,
          this._internalUserCommonService.selectedSolution.ObservatoryStation.Latitude,
          this._internalUserCommonService.selectedSolution.ObservatoryStation.Longitude
        );

        // Set flag if distance exceeds 5 km
        if (dis > 5) {
          this.isDistanceGreaterthan5km = true;
        } else {
          this.isDistanceGreaterthan5km = false;
        }

        // Convert to miles if unit system is English
        if (this.distanceUnit === AppConstants.Mile) {
          dis = Math.round(dis * AppConstants.MileToKilometer * 100) / 100;
        }

        this.distance = dis.toString();
      }

      // Update the form control with the calculated distance
      this.ifr2PropertiesForm.controls['DistanceUnit'].setValue(this.distance);
    }
  }

  private rad(d: number): number {
    return (d * Math.PI) / 180.0;
  }

  private calculateDistance(lat1: number, lng1: number, lat2: number, lng2: number): number {
    const radLat1 = this.rad(lat1);
    const radLat2 = this.rad(lat2);
    const a = radLat1 - radLat2;
    const b = this.rad(lng1) - this.rad(lng2);
    const s =
      2 *
      Math.asin(
        Math.sqrt(
          Math.pow(Math.sin(a / 2), 2) +
          Math.cos(radLat1) * Math.cos(radLat2) * Math.pow(Math.sin(b / 2), 2)
        )
      );
    const distance = s * this.earthRadius;
    return Math.round(distance * 10000) / 10000;
  }
  // Helper function to format Rig to Observatory offset values with appropriate decimal precision
  formatRigToObsValue = (value: any, decimalPlaces: number): string => {
    if (value === 'n/a' || value === null || value === undefined) return 'n/a';
    if (typeof value === 'string' && value === 'n/a') return value;

    // Convert string to number if needed
    const numValue = typeof value === 'string' ? parseFloat(value) : value;

    // Return formatted string with exact decimal places
    return numValue.toFixed(decimalPlaces);
  };
  updateFormValues() {
    if (!this._internalUserCommonService.selectedSolution) return;
    // Get the observatory Id - use GUID for exact matching
    const observatoryId = this._internalUserCommonService.selectedSolution?.ObservatoryStation?.Id;

    // Set flag BEFORE updating to prevent the ngModelChange event handler from executing
    this.isUpdatingObservatory = true;
    this.isUpdating = true;

    // Ensure solution has a magnetic model assigned
    const magneticModel = this.ensureSolutionHasMagneticModel();

    // Use patchValue - the ngModelChange will fire but will be blocked by our guard flags
    this.ifr2PropertiesForm.patchValue({
      IsSolutionActive: this.getPinWells()?.ShowActive,
      DistanceUnit: this.distance,
      ObservatoryStation: observatoryId, // Set the Id (GUID) for exact matching
      ObsDataType: this._internalUserCommonService.selectedSolution.ObsDataType,
      CalculationDate: this._internalUserCommonService.selectedSolution.CalculationDate,
      MagneticModel: magneticModel,
      ObsSiteBTotal: this.formatRigToObsValue(this._internalUserCommonService.selectedSolution.ObsSiteBTotal, 0),
      ObsSiteDip: this.formatRigToObsValue(this._internalUserCommonService.selectedSolution.ObsSiteDip, 3),
      ObsSiteDeclination: this.formatRigToObsValue(this._internalUserCommonService.selectedSolution.ObsSiteDeclination, 3),
      // Apply decimal precision for Rig to Observatory offsets
      RigToObsOffsetDeclination: this.formatRigToObsValue(this.rigToObsOffsetBTotal, 0), // Magnetic Field Strength: 0 decimals
      IfrMagneticDipAngle: this.formatRigToObsValue(this.rigToObsOffsetDip, 3), // Magnetic Dip Angle: 3 decimals
      IfrDeclination: this.formatRigToObsValue(this.rigToObsOffsetDeclination, 3) // Declination: 3 decimals
    }, { emitEvent: false });

    // Reset flags AFTER a small delay to ensure the change event has been processed
    setTimeout(() => {
      this.isUpdatingObservatory = false;
      this.isUpdating = false;
    }, 0);
  }

  updateFormValue(formControlName: string) {
    // Skip if we're in the middle of updating from solution change
    if (this.isUpdating || this.isUpdatingObservatory) {
      return;
    }
    
    const controlValue = this.ifr2PropertiesForm.controls[formControlName].value;
    
    // Allow dates and numbers (including 0) to be saved, but skip empty strings
    if (controlValue !== null && controlValue !== undefined && controlValue !== '') {
      this._internalUserCommonService.selectedSolution[formControlName] = controlValue;
      
      // Set the CalculationDateChangedFlag when CalculationDate is modified (similar to C# behavior)
      if (formControlName === 'CalculationDate') {
        this._internalUserCommonService.selectedSolution.CalculationDateChangedFlag = true;
        // Normalize to noon UTC for the local date so that formatUTC in objectMapper
        // extracts the correct date regardless of timezone (avoids day-boundary shift).
        if (controlValue instanceof Date) {
          const normalized = new Date(Date.UTC(
            controlValue.getFullYear(),
            controlValue.getMonth(),
            controlValue.getDate(),
            12, 0, 0
          ));
          this._internalUserCommonService.selectedSolution.CalculationDate = normalized;
        }
      }
      
      if (formControlName === 'ObsSiteDip' || formControlName === 'ObsSiteDeclination') {
        this.formatToDecimal();
      }
      
      // Update Rig to Observatory offset fields when ObsDataType or observatory site values change
      if (formControlName === 'ObsDataType' || 
          formControlName === 'ObsSiteBTotal' || 
          formControlName === 'ObsSiteDip' || 
          formControlName === 'ObsSiteDeclination') {
        this.setRigToObsValues();
        this.updateFormValues();
      }
      
      // Mark well as modified when values change
      this._internalUserCommonService.wellModifiedStatus(
        this._internalUserCommonService.selectedWellDataForInternalUser.Id,
        true
      );
    }
  }


  updateFormState(): void {
    if (this._internalUserCommonService.selectedSolution && this.ifr2PropertiesForm) {
      const isWellPropertiesLocked = this._internalUserCommonService.isWellPropertiesLocked();
      const isIFR2Service = MxSSolutionService[this._internalUserCommonService.selectedSolution?.Service]?.includes('IIFR');

      // expose editability so the template can render a read-only dropdown while still showing data
      this.isCanEdit = !isWellPropertiesLocked && isIFR2Service;
      this.isIfr2Disabled = !this.isCanEdit;

      const controlsToToggle = [
        'ObsDataType',
        'CalculationDate',
        'MagneticModel',
        'ObsSiteBTotal',
        'ObsSiteDip',
        'ObsSiteDeclination',
        'ObservatoryStation',
        'IsSolutionActive',
      ];

      controlsToToggle.forEach(control => {
        const formControl = this.ifr2PropertiesForm.get(control);
        if (formControl) {
          if (isWellPropertiesLocked) {
            formControl.disable();
          } else if (isIFR2Service) {
            if (control === 'ObsDataType' && this.isenablePopulatesitevalues) {
              formControl.disable();
            } else {
              formControl.enable();
            }
          } else {
            formControl.disable();
          }
        }
      });
    }
  }

  formatToDecimal() {
    const dip = this.ifr2PropertiesForm.controls['ObsSiteDip'].value;
    const dec = this.ifr2PropertiesForm.controls['ObsSiteDeclination'].value;
    this.ifr2PropertiesForm.controls['ObsSiteDip'].setValue(parseFloat(dip).toFixed(3));
    this.ifr2PropertiesForm.controls['ObsSiteDeclination'].setValue(parseFloat(dec).toFixed(3));
  }

  updateShowActive() {
    const ischecked = this.ifr2PropertiesForm.controls['IsSolutionActive'].value;
    let listOfPinnedWells: { Id: number; Name: string; ShowActive: boolean }[] =
      JSON.parse(localStorage.getItem('listOfPinnedWells')) || [];

    const index = listOfPinnedWells.findIndex(
      well => well.Id === this._internalUserCommonService.selectedWellDataForInternalUser?.Id
    );
    
    // Only update if the well is found in the list (not recently unpinned)
    if (index !== -1) {
      listOfPinnedWells[index].ShowActive = ischecked;
      localStorage.setItem('listOfPinnedWells', JSON.stringify(listOfPinnedWells));
    }
  }

  getPinWells() {
    let listOfPinnedWells: { Id: number; Name: string; ShowActive: boolean }[] =
      JSON.parse(localStorage.getItem('listOfPinnedWells')) || [];
    const pinwell = listOfPinnedWells.find(
      well => well.Id === this._internalUserCommonService.selectedWellDataForInternalUser.Id
    );
    return pinwell;
  }

  onDatePickerOpenChange(open: boolean): void {
    // When the date picker closes, ensure the value is captured and updated
    if (!open) {
      const calculationDate = this.ifr2PropertiesForm.controls['CalculationDate'].value;
      if (calculationDate) {
        this.updateFormValue('CalculationDate');
        this.cdr.detectChanges();
      }
    }
  }
}
