import { Component, Input, OnDestroy } from '@angular/core';
import { FormGroup, UntypedFormBuilder, UntypedFormGroup, Validators} from '@angular/forms';
import { catchError, debounceTime, forkJoin, of, Subject, takeUntil } from 'rxjs';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { NzModalService } from 'ng-zorro-antd/modal';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { CommunicationService } from 'src/app/services/communication.service';
import { WorkbenchService } from '../workbench.service';
import { WorkbenchComponent } from '../workbench.component';
import { CommonModule } from '@angular/common';
import { NzLayoutModule } from 'ng-zorro-antd/layout';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { InputIcarusComponent } from './input-icarus/input-icarus.component';
import { InputCazComponent } from './input-caz/input-caz.component';
import { InputAziErrorComponent } from './input-azi-error/input-azi-error.component';
import { MxSSolutionType } from 'src/app/enums/MxSSolutionType';
import { MxSState } from 'src/app/enums/MxSState';

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

@Component({
  selector: 'app-input-sidebar',
  standalone: true,
  imports: [CommonModule,NzLayoutModule,NzIconModule,InputIcarusComponent,InputCazComponent,InputAziErrorComponent],
  templateUrl: './input-sidebar.component.html',
  styleUrls: ['./input-sidebar.component.less'],
})
export class InputSidebarComponent implements OnDestroy {

  public isCollapsed = false;
  @Input() activeSidebar = '';
  @Input() deferProcessing: boolean;
  @Input() PumpStatusFilter: string = '0';
  private inputSolution = {};
  private cazandraSettings = {
    deltaBe: 0,
    deltaDip: 0
  }
  public aziErrorForm: UntypedFormGroup;
  public cazOneForm: UntypedFormGroup;
  public cazTwoForm: UntypedFormGroup;
  public icarusForm: UntypedFormGroup;

  // Dragging/Resizing properties
  public sidebarWidth: number = 350;
  private isResizing: boolean = false;
  private startX: number = 0;
  private startWidth: number = 0;
  private minWidth: number = 250;
  private maxWidth: number = 1000;
  private isProcessing: boolean = false; // Flag to prevent duplicate processing
  private hasPendingChange: boolean = false; // Flag to re-process after current completes
  private processRequest$ = new Subject<void>(); // Debounced processing trigger
  private hasShownValidation: boolean = false; // Flag to show validation popup only once when defer processing is disabled
  private destroy$ = new Subject<void>();

  // Bound references for proper removeEventListener
  private boundOnResizeMove = this.onResizeMove.bind(this);
  private boundOnResizeEnd = this.onResizeEnd.bind(this);

  constructor(
    public _internalUserCommonService: InternalUserCommonService,
    public _communicationService: CommunicationService,
    private fb: UntypedFormBuilder,
    private _notification: NzNotificationService,
    private _workbenchService: WorkbenchService,
    private _workbenchComponent: WorkbenchComponent,
    private _modal: NzModalService
  ) { }

  ngOnInit(): void {
    this.icarusForm = this.initIcarusForm();
    this.aziErrorForm = this.initAziForm();
    this.cazOneForm = this.initCazOneForm();
    this.cazTwoForm = this.initCazOneForm();
    this.cazTwoForm.patchValue({
      IcarusSolution: 4,
    });

    // Debounced auto-processing: collapses rapid blur events into a single API call
    this.processRequest$.pipe(
      debounceTime(400),
      takeUntil(this.destroy$)
    ).subscribe(() => {
      this.processForm();
    });

    // Set the correct survey source based on navigation origin
    this._workbenchService.isWorkbenchDataLoaded
      .pipe(takeUntil(this.destroy$))
      .subscribe(data => {
      if (data) {
        const surveySource = this._workbenchService.isPlanSurveys ? 3 : 0;
        this.aziErrorForm.patchValue({
          aziErrorSurveySource: surveySource
        });
      }
    });
    
    // Only process form on pump status change if defer processing is enabled
    // Otherwise, the workbench service handles the reload automatically
    this._workbenchService.pumpStatusChanged
      .pipe(takeUntil(this.destroy$))
      .subscribe(process => {
      // Sync PumpStatusFilter with the workbench service's global pump status
      if (process && process.event !== undefined) {
        this.PumpStatusFilter = process.event.toString();
      }
      
      if (process?.processAllTabs) {
        // Pump filter change: process ALL tabs in parallel using Process API
        this.processAllTabsOnPumpChange(process);
      } else if (!process?.syncOnly) {
        // Single tab processing (e.g., MSA auto-processing)
        this.processForm(process);
      }
    });

    // ✅ Subscribe to MSA auto-processing trigger (when defer is OFF)
    this._workbenchService.triggerProcessing
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => {
      // Call the existing processForm method (same as Process button)
      this.processForm();
    });

  }

  public initIcarusForm() {
    return this.fb.group({
      consecStations: [9, [Validators.min(5)]],
      TheorerticGravity: ['', [Validators.pattern(/^-?\d*\.?\d+$/)]],
      probe: ['DEP/PCDx/DM/PM3'],
      IcarusLatitudeType: ["0"],
      calibrationLatitude: [{ value: "0° 0' 0.0000\" N", disabled: true }],

      // wellLatitude: ["0° 0' 0.0000° N"],
      wellLatitude: [{ value: "0° 0' 0.0000\" N", disabled: true }],
      icarusDGx: [(0).toFixed(4), [Validators.pattern(/^-?\d*\.?\d+$/)]],
      icarusDGy: [(0).toFixed(4), [Validators.pattern(/^-?\d*\.?\d+$/)]],
      icarusDGz: [(0).toFixed(4), [Validators.pattern(/^-?\d*\.?\d+$/)]],
      icarusSFGx: [(0).toFixed(3), [Validators.pattern(/^-?\d*\.?\d+$/)]],
      icarusSFGy: [(0).toFixed(3), [Validators.pattern(/^-?\d*\.?\d+$/)]],
    });
  }

  public initCazOneForm() {
    return this.fb.group({
      IcarusSolution: [{ value: 4, disabled: false }],
      consecStations: [9, [Validators.min(5), Validators.pattern(/^-?\d*\.?\d+$/)]],
      ApplyBGMisalignment: [false],
      BGMisalignment: [{ value: '0.000', disabled: true }, [Validators.pattern(/^-?\d*\.?\d+$/)]],
      ApplyBzOffset: [false],
      BzOffset: [{ value: '0', disabled: true }, [Validators.pattern(/^-?\d*\.?\d+$/)]],
      UseIcarusGz: [false],
      UseMFMAsIFR1: [false],
      dBx: [0, [Validators.pattern(/^-?\d*\.?\d+$/)]],
      dBy: [0, [Validators.pattern(/^-?\d*\.?\d+$/)]],
      dBz: [0, [Validators.pattern(/^-?\d*\.?\d+$/)]],
      SFBx: [(0).toFixed(3), [Validators.pattern(/^-?\d*\.?\d+$/)]],
      SFBy: [(0).toFixed(3), [Validators.pattern(/^-?\d*\.?\d+$/)]],
      RawdataQuadrant: [0],
      TFCQuadrant: [0],
      TransXYQuadrant: [0],
      SFEQuadrant: [0],
      DIYQuadrant: [0],
      deltaBe: [0, [Validators.pattern(/^-?\d*\.?\d+$/)]],
      deltaDip: [(0).toFixed(3), [Validators.pattern(/^-?\d*\.?\d+$/)]],
    });
  }

  public initAziForm() {
    const form = this.fb.group({
      aziErrorSurveySource: [0],
      AziErrorCazandraSolution: [{ value: 0, disabled: true }],
      UseMovingAverageForAziError: [{ value: true, disabled: true }],
      Mode: [0],
      MagneticReference: [{ value: 0, disabled: true }],
      AziErrorSelectedAziType: [0],
      MSA: [{ value: 1, disabled: true }],
      IPMToolCode: [{ value: 'MWD+SC+BGGM', disabled: true }],
      AziErrorSigma: [2.0],
      AziErrordBz: [{ value: '220', disabled: true }, [Validators.pattern(/^-?\d*\.?\d+$/)]],
      AziErrorBGm: ['0.000', [Validators.pattern(/^-?\d*\.?\d+$/)]],
      AziErrordDipe: [{ value: '0.200', disabled: true }, [Validators.pattern(/^-?\d*\.?\d+$/)]],
      AziErrordBe: [{ value: 130, disabled: true }, [Validators.pattern(/^-?\d*\.?\d+$/)]],
      declErrorRadioBtn: [{ value: 'A', disabled: true }],
      AziErrorDEC: [{ value: '0.360', disabled: true }, [Validators.pattern(/^-?\d*\.?\d+$/)]],
      AziErrorDBH: [{ value: '5000.000', disabled: true }, [Validators.pattern(/^-?\d*\.?\d+$/)]],
      AziErrordDecle: [{ value: '0.000', disabled: true }, [Validators.pattern(/^-?\d*\.?\d+$/)]],
      AziErrorSxy: ['0.000', [Validators.pattern(/^-?\d*\.?\d+$/)]],
      UseNominalValuesForAziError: [true],
      AziErrorBe: [{ value: '0', disabled: true }, [Validators.pattern(/^-?\d*\.?\d+$/)]],
      AziErrorDipe: [{ value: '0.000', disabled: true }, [Validators.pattern(/^-?\d*\.?\d+$/)]],
      AziErrorDecle: [{ value: '0.000', disabled: true }, [Validators.pattern(/^-?\d*\.?\d+$/)]],
      AziErrorGridConvergence: [{ value: '0.000', disabled: true }, [Validators.pattern(/^-?\d*\.?\d+$/)]],
    });

    form.get('declErrorRadioBtn').valueChanges.subscribe((useDeclValue) => {
      const { AziErrorDEC, AziErrorDBH, AziErrordDecle } = form.controls;
      if (useDeclValue === 'B') {
        AziErrorDEC.disable();
        AziErrorDBH.disable();
        AziErrordDecle.enable();
        // Do NOT copy value from DEC to dDecle
      } else {
        AziErrorDEC.enable();
        AziErrorDBH.enable();
        AziErrordDecle.disable();
      }
    });
    return form;
  }

  private populatePayload = (form: FormGroup, payload: any) => {
    if (form.controls) {
      // Use getRawValue() to include values from both enabled AND disabled controls
      // This ensures all form values are captured when processing
      const formValues = form.getRawValue();
      Object.keys(formValues).forEach((controlName) => {
        if (controlName && formValues[controlName] !== undefined) {
          payload[controlName] = formValues[controlName];
        }
      });
    }
  };

  /**
   * Validates consecutive stations against filtered survey count for a specific tab.
   * Matches WPF CheckValidBeforeProcessSurvey logic.
   * 
   * @param tabName - 'Icarus', 'Caz1', 'Caz2', or 'AziError'
   * @param filteredSurveyCount - Count of surveys after pump filter applied
   * @returns Validation result with isValid flag and optional error message
   */
  public validateConsecutiveStationsForTab(
    tabName: string, 
    filteredSurveyCount: number
  ): { isValid: boolean; errorMessage?: string } {
    
    if (tabName === 'AziError') {
      return { isValid: true }; // AziError doesn't have consecutive stations validation
    }
    
    let consecStationsValue = 0;
    
    // Get consecutive stations value based on tab
    if (tabName === 'Icarus') {
      consecStationsValue = this.icarusForm.get('consecStations')?.value || 0;
    } else if (tabName === 'Caz1') {
      consecStationsValue = this.cazOneForm.get('consecStations')?.value || 0;
    } else if (tabName === 'Caz2') {
      consecStationsValue = this.cazTwoForm.get('consecStations')?.value || 0;
    }
    
    // Check minimum value (must be >= 5)
    if (consecStationsValue < 5) {
      return { isValid: false, errorMessage: 'Consecutive stations must be at least 5.' };
    }
    
    // WPF validation logic: surveyCount < consecutiveStations && surveyCount > MinimumSurveysCount(5)
    // This triggers when survey count is between 6 and (consecutiveStations - 1)
    if (filteredSurveyCount < consecStationsValue && filteredSurveyCount > 5) {
      const errorMessage = `The count of the reference surveys (${filteredSurveyCount}) is smaller than Consecutive stations count ${consecStationsValue}.`;
      return { isValid: false, errorMessage };
    }
    
    return { isValid: true };
  }

  private setData(data: Object, service: string) {
    switch (service) {
      case 'Icarus':
        this._workbenchService.icarusData = { ...data };
        this._workbenchService.icarusFilteredData = { ...data }
        this._workbenchService.chartData = { ...data };
        break;
      case 'Caz1':
        this._workbenchService.cazOneData = data;
        this._workbenchService.cazOneFilteredData.InputSurveys.forEach(survey => {
          survey.msaState = event;
        }
        )
        this._workbenchService.cazOneData.RawDatas.forEach(element => {
          if (element.msaState == null)
            // element.msaState = 0
            element.msaState;
        });


        this._workbenchService.cazOneFilteredData = { ...data }
        this._workbenchService.chartData = data;
        break;
      case 'Caz2':
        this._workbenchService.cazTwoData = data;
        this._workbenchService.cazTwoFilteredData.InputSurveys.forEach(survey => {
          survey.msaState = event;
        }
        )
        this._workbenchService.cazTwoData.RawDatas.forEach(element => {
          if (element.msaState == null)
            // element.msaState = 0
            element.msaState;
        });

        this._workbenchService.cazTwoFilteredData = { ...data }
        this._workbenchService.chartData = data;
        break;
      case 'AziError':
        this._workbenchService.aziErrorData = data;
        this._workbenchService.aziErrorFilteredData = { ...data }
        this._workbenchService.chartData = data;
        break;
    }
  }

  /**
   * Called by child components on blur when defer processing is OFF.
   * Debounces rapid changes so multiple field edits are batched into one API call.
   * If processing is already in-flight, marks a pending flag to re-process after completion.
   */
  public requestProcessing(): void {
    if (this.isProcessing) {
      this.hasPendingChange = true;
    } else {
      this.processRequest$.next();
    }
  }

  processForm(process?) {
    // Prevent duplicate processing
    if (this.isProcessing) {
      this.hasPendingChange = true;
      return;
    }
    
    // Check if there's a calculation error for the current active tab
    if (this._workbenchService.hasCalculationError.has(this.activeSidebar)) {
      const errorMessage = this._workbenchService.hasCalculationError.get(this.activeSidebar);
      // Show the same error popup without making API call
      this._workbenchService.showCalculationErrorPopup(errorMessage, this.activeSidebar);
      return;
    }
    
    if (process) {
      this.activeSidebar = process.currTab;
    } else {
      // Check if workbench is in plan survey mode
      if (this._workbenchService.isPlanSurveys) {
        // For plan surveys: use workbench's stored copy
        process = {
          currTab: this.activeSidebar,
          filteredPupStatusSurvey: this._workbenchService.storedPlanSurveys
        };
      } else {
        // For corrected surveys: use pump filter logic
        // Get the filtered surveys based on current pump status
        const referenceSurveys = this._workbenchService.referenceSurveys || [];
        const currentPumpStatus = this.PumpStatusFilter ? parseInt(this.PumpStatusFilter) : 0;
        
        let filteredSurveys = [];
        switch (currentPumpStatus) {
          case 0: // All
            filteredSurveys = referenceSurveys;
            break;
          case 1: // On - show ON and N/A
            filteredSurveys = referenceSurveys.filter(x => x.CorrectedSurvey && 
              (x.CorrectedSurvey.PumpStatus === 1 || x.CorrectedSurvey.PumpStatus === 0));
            break;
          case 2: // Off - show OFF and N/A
            filteredSurveys = referenceSurveys.filter(x => x.CorrectedSurvey && 
              (x.CorrectedSurvey.PumpStatus === 2 || x.CorrectedSurvey.PumpStatus === 0));
            break;
          case 4: // NAandOff
            filteredSurveys = referenceSurveys.filter(x => x.CorrectedSurvey && 
              (x.CorrectedSurvey.PumpStatus === 0 || x.CorrectedSurvey.PumpStatus === 2));
            break;
          default:
            filteredSurveys = referenceSurveys.filter(x => x.CorrectedSurvey && 
              x.CorrectedSurvey.PumpStatus === currentPumpStatus);
        }
        
        // Build the process object
        process = {
          currTab: this.activeSidebar,
          filteredPupStatusSurvey: filteredSurveys
        };
      }
    }
    
    const aziErrorForm = this.aziErrorForm;
    const { icarusDGx, icarusDGy, icarusDGz, icarusSFGx, icarusSFGy } =
      this.icarusForm.controls;
    const { deltaBe: deltaBeCazOne, deltaDip: deltaDipCazOne } =
      this.cazOneForm.controls;
    const { deltaBe: deltaBeCazTwo, deltaDip: deltaDipCazTwo } =
      this.cazTwoForm.controls;

    let service = this.activeSidebar.toUpperCase();
    if (this.activeSidebar === 'Caz1' || this.activeSidebar === 'Caz2') {
      service = 'CAZANDRA';
    }

    // Initialize inputSolution with base solution data FIRST
    const baseSolution = this._workbenchService.receivedSelectedSolution;
    
    this.inputSolution = {
      // Preserve all non-circular base solution properties
      ...(baseSolution ? {
        Id: baseSolution.Id,
        StartDepth: baseSolution.StartDepth,
        EndDepth: baseSolution.EndDepth,
        Service: baseSolution.Service,
        SolutionType: baseSolution.SolutionType,
        SolutionTypes: baseSolution.SolutionTypes,
        ToolTypeOptions: baseSolution.ToolTypeOptions,
        PrimaryOrSecondary: baseSolution.PrimaryOrSecondary,
        SagCorrectionLevel: baseSolution.SagCorrectionLevel,
        InclinationSolution: baseSolution.InclinationSolution,
        AziType: baseSolution.AziType,
        MSA: baseSolution.MSA,
        IPMToolCode: baseSolution.IPMToolCode,
        MagneticReference: baseSolution.MagneticReference,
        IcarusToolType: baseSolution.IcarusToolType,
        IcarusSolution: baseSolution.IcarusSolution,
        MagneticModel: baseSolution.MagneticModel,
        ObservatoryStation: baseSolution.ObservatoryStation,
        NorthReference: baseSolution.NorthReference,
        QCType: baseSolution.QCType,
        PumpStatusFilter: baseSolution.PumpStatusFilter,
        State: baseSolution.State,
        ShowEnd: baseSolution.ShowEnd,
        ConsecutiveStation: baseSolution.ConsecutiveStation,
        CazandraSolution: baseSolution.CazandraSolution,
        CazandraMagneticValsType: baseSolution.CazandraMagneticValsType,
        TheorerticGravity: baseSolution.TheorerticGravity,
        Probe: baseSolution.Probe,
        IcarusLatitudeType: baseSolution.IcarusLatitudeType,
        CalibrationLatitude: baseSolution.CalibrationLatitude,
        WellLatitude: baseSolution.WellLatitude,
        IcarusDGx: baseSolution.IcarusDGx,
        IcarusDGy: baseSolution.IcarusDGy,
        IcarusDGz: baseSolution.IcarusDGz,
        IcarusSFGx: baseSolution.IcarusSFGx,
        IcarusSFGy: baseSolution.IcarusSFGy,
        IcarusStationsCount: baseSolution.IcarusStationsCount,
        DBx: baseSolution.DBx,
        DBy: baseSolution.DBy,
        DBz: baseSolution.DBz,
        SFBx: baseSolution.SFBx,
        SFBy: baseSolution.SFBy,
        CertainityValue: baseSolution.CertainityValue,
        
        // Preserve non-prefixed Dynamic QC parameters from initial solution
        // These come from the initial solution and should be sent to backend
        Sigma: baseSolution.Sigma,
        DGxyz: baseSolution.DGxyz,
        DBxyz: baseSolution.DBxyz,
        DBzMod: baseSolution.DBzMod,
        DDipe: baseSolution.DDipe,
        DBe: baseSolution.DBe,
        DEC: baseSolution.DEC,
        DBH: baseSolution.DBH,
        DBNoise: baseSolution.DBNoise,
        DDipNoise: baseSolution.DDipNoise,
        Sxy: baseSolution.Sxy
      } : {}),
      
      // Override with current form values (fixing the SFGy bug)
      icarusDGx: icarusDGx ? icarusDGx.value : (baseSolution?.IcarusDGx || 0),
      icarusDGy: icarusDGy ? icarusDGy.value : (baseSolution?.IcarusDGy || 0),
      icarusDGz: icarusDGz ? icarusDGz.value : (baseSolution?.IcarusDGz || 0),
      icarusSFGx: icarusSFGx ? icarusSFGx.value : (baseSolution?.IcarusSFGx || 0),
      icarusSFGy: icarusSFGy ? icarusSFGy.value : (baseSolution?.IcarusSFGy || 0),
      
      // Session-specific values
      PumpStatusFilter: this.PumpStatusFilter,
      TheoreticGravity: this._workbenchService.gravity || baseSolution?.TheorerticGravity,
      IcarusWellLatitude: this.convertToDecimal(this.icarusForm.get('wellLatitude').value) ?? this._workbenchService.receivedSelectedSolution?.IcarusWellLatitude ?? baseSolution?.WellLatitude ?? 0,
      IcarusLatitudeType: this.icarusForm.get('IcarusLatitudeType').value,
      IcarusCalibrationLatitude: this.convertToDecimal(this.icarusForm.get('calibrationLatitude').value) ?? this._workbenchService.receivedSelectedSolution?.IcarusCalibrationLatitude ?? baseSolution?.CalibrationLatitude ?? 0
    };

    // Ensure SolutionTypes has proper default values if empty
    if (!this.inputSolution['SolutionTypes'] || this.inputSolution['SolutionTypes'].length === 0) {
      this.inputSolution['SolutionTypes'] = [MxSSolutionType.ShortCollar, MxSSolutionType.LongCollar];
    }

    // Ensure State is Added for new/workbench processing (like old application)
    if (this.inputSolution['State'] === undefined || this.inputSolution['State'] === null) {
      this.inputSolution['State'] = MxSState.Added;
    }

    // NOW apply form values on top of the base solution
    if (this.aziErrorForm && this.aziErrorForm.controls) {
      this.populatePayload(aziErrorForm, this.inputSolution);
      
      // Restore IPMToolCode, MagneticReference, and Dynamic QC properties from baseSolution
      // populatePayload() overwrites these with form defaults, but we need initialization values
      if (baseSolution?.IPMToolCode) {
        this.inputSolution['IPMToolCode'] = baseSolution.IPMToolCode;
      }
      if (baseSolution?.MagneticReference !== undefined) {
        this.inputSolution['MagneticReference'] = baseSolution.MagneticReference;
      }
      if (baseSolution?.Sigma !== undefined) this.inputSolution['Sigma'] = baseSolution.Sigma;
      if (baseSolution?.DGxyz !== undefined) this.inputSolution['DGxyz'] = baseSolution.DGxyz;
      if (baseSolution?.DBxyz !== undefined) this.inputSolution['DBxyz'] = baseSolution.DBxyz;
      if (baseSolution?.DBzMod !== undefined) this.inputSolution['DBzMod'] = baseSolution.DBzMod;
      if (baseSolution?.DDipe !== undefined) this.inputSolution['DDipe'] = baseSolution.DDipe;
      if (baseSolution?.DBe !== undefined) this.inputSolution['DBe'] = baseSolution.DBe;
      if (baseSolution?.DEC !== undefined) this.inputSolution['DEC'] = baseSolution.DEC;
      if (baseSolution?.DBH !== undefined) this.inputSolution['DBH'] = baseSolution.DBH;
      if (baseSolution?.DBNoise !== undefined) this.inputSolution['DBNoise'] = baseSolution.DBNoise;
      if (baseSolution?.DDipNoise !== undefined) this.inputSolution['DDipNoise'] = baseSolution.DDipNoise;
      if (baseSolution?.Sxy !== undefined) this.inputSolution['Sxy'] = baseSolution.Sxy;
      
      const aziErrorSurveySource = aziErrorForm.get(
        'aziErrorSurveySource'
      ).value;
      if (aziErrorSurveySource === 1) {
        this.populatePayload(this.cazOneForm, this.inputSolution);
        this.cazandraSettings.deltaBe = deltaBeCazOne.value
        this.cazandraSettings.deltaDip = deltaDipCazOne.value
      } else if (aziErrorSurveySource === 2) {
        this.populatePayload(this.cazTwoForm, this.inputSolution);
        this.cazandraSettings.deltaBe = deltaBeCazTwo.value
        this.cazandraSettings.deltaDip = deltaDipCazTwo.value
      }
    }

    if (this.cazOneForm && this.cazOneForm.controls) {
      if (this.activeSidebar === 'Caz1') {
        this.populatePayload(this.cazOneForm, this.inputSolution);
        // Ensure consecutive stations value from form is used
        const consecStationsValue = this.cazOneForm.get('consecStations')?.value;
        if (consecStationsValue !== undefined && consecStationsValue !== null) {
          this.inputSolution['ConsecutiveStation'] = Number(consecStationsValue);
        }
      }
    }

    if (this.cazTwoForm && this.cazTwoForm.controls) {
      if (this.activeSidebar === 'Caz2') {
        this.populatePayload(this.cazTwoForm, this.inputSolution);
        // Ensure consecutive stations value from form is used
        const consecStationsValue = this.cazTwoForm.get('consecStations')?.value;
        if (consecStationsValue !== undefined && consecStationsValue !== null) {
          this.inputSolution['ConsecutiveStation'] = Number(consecStationsValue);
        }
      }
    }

    if (this.icarusForm && this.icarusForm.controls) {
      if (this.activeSidebar === 'Icarus') {
        // Ensure consecutive stations value from form is used for Icarus
        const consecStationsValue = this.icarusForm.get('consecStations')?.value;
        if (consecStationsValue !== undefined && consecStationsValue !== null) {
          this.inputSolution['IcarusStationsCount'] = Number(consecStationsValue);
          this.inputSolution['ConsecutiveStation'] = Number(consecStationsValue);
        }
      }
    }

    if (this.activeSidebar === 'Caz1' && this.cazOneForm && this.cazOneForm.controls) {
      this.cazandraSettings.deltaBe = deltaBeCazOne.value
      this.cazandraSettings.deltaDip = deltaDipCazOne.value
    } else if (this.activeSidebar === 'Caz2' && this.cazTwoForm && this.cazTwoForm.controls) {
      this.cazandraSettings.deltaBe = deltaBeCazTwo.value
      this.cazandraSettings.deltaDip = deltaDipCazTwo.value
    }

    let IcarusExcludedSurveys: string;
    let IcarusIgnoredSurveys: string;
    let CazandraExcludedSurveys: string;
    let CazandraIgnoredSurveys: string;
    let IcarusCalibrationLatitude: any;

    if (this.activeSidebar === 'Icarus') {
      this._workbenchService.icarusData.InputSurveys.forEach(survey => {

        // item.RawSurveys.forEach(survey => {
        //@ts-ignore
        const format = survey.DateTime.replace('T', ' ') + '|' + survey.Depth;
        //@ts-ignore

        if (survey.MsaState === 1) {
          if (!IcarusExcludedSurveys) {
            IcarusExcludedSurveys = format;
          } else {
            IcarusExcludedSurveys += ',' + format;
          }
          //@ts-ignore
        } else if (survey.MsaState === 2) {
          if (!IcarusIgnoredSurveys) {
            IcarusIgnoredSurveys = format;
          } else {
            IcarusIgnoredSurveys += ',' + format;
          }
        }
        // })
      })

    }
    if (this.activeSidebar === 'Caz1') {

      this._workbenchService.cazOneFilteredData?.InputSurveys.forEach(survey => {
        if (survey) {
          const format = survey.dateTime.replace('T', ' ') + '|' + survey.depth;
          if (survey.msaState === 1) {
            if (!CazandraExcludedSurveys) {
              CazandraExcludedSurveys = format;
            } else {
              CazandraExcludedSurveys += ',' + format;
            }
          } else if (survey.msaState === 2) {

            if (!CazandraIgnoredSurveys) {
              CazandraIgnoredSurveys = format;
            } else {
              CazandraIgnoredSurveys += ',' + format;
            }
          }
        }
      })
    } else if (this.activeSidebar === 'Caz2') {
      this._workbenchService.cazTwoFilteredData?.InputSurveys.forEach(survey => {
        if (survey) {
          const format = survey.dateTime.replace('T', ' ') + '|' + survey.depth;
          if (survey.msaState === 1) {
            if (!CazandraExcludedSurveys) {
              CazandraExcludedSurveys = format;
            } else {
              CazandraExcludedSurveys += ',' + format;
            }
          } else if (survey.msaState === 2) {
            if (!CazandraIgnoredSurveys) {
              CazandraIgnoredSurveys = format;
            } else {
              CazandraIgnoredSurveys += ',' + format;
            }
          }
        }
      })
    }
    
    // Apply survey-specific settings to the already constructed inputSolution
    this.inputSolution['IcarusExcludedSurveys'] = IcarusExcludedSurveys || '';
    this.inputSolution['IcarusIngoredSurveys'] = IcarusIgnoredSurveys || '';
    this.inputSolution['CazandraExcludedSurveys'] = CazandraExcludedSurveys || '';
    this.inputSolution['CazandraIngoredSurveys'] = CazandraIgnoredSurveys || '';

    const selectedSurveys: string[] =
      this._internalUserCommonService.selectedSurveys;
    delete this.inputSolution['declErrorRadioBtn'];
    delete this.inputSolution['Mode'];
    // Keep MSA, IPMToolCode, MagneticReference - they're needed in aziErrorSettings
     delete this.inputSolution["MSA"];
     delete this.inputSolution["IPMToolCode"];
     delete this.inputSolution["MagneticReference"]
    
    // Extract ALL AziError form values including disabled controls using getRawValue()
    const aziErrorFormValues = aziErrorForm.getRawValue();
    
    // Set AziErrorSurveySource in inputSolution based on survey type (matching WPF)
    if (this._workbenchService.isPlanSurveys) {
      this.inputSolution['AziErrorSurveySource'] = 3; // Plan = 3 (MxSAziErrorSurveySource.Plan)
    } else {
      // For corrected surveys, use form value (0 = Surveys, 1 = Caz1, 2 = Caz2, 3 = Plan)
      this.inputSolution['AziErrorSurveySource'] = aziErrorFormValues.aziErrorSurveySource || 0;
    }
    
    // Get plan surveys when user selects "Plan" source from dropdown
    let planSurveysForPayload = null;
    if (!this._workbenchService.isPlanSurveys && aziErrorFormValues.aziErrorSurveySource === 3) {
      // Get plan surveys from well data (matching how Plan component accesses them)
      const planSurveys = this._workbenchService.storedPlanSurveys?.length > 0
        ? this._workbenchService.storedPlanSurveys
        : this._workbenchService.selectedWellData?.AllPlanSurveys || 
          this._internalUserCommonService.selectedWellAllPlanSurveys;
      
      // Validate plan surveys are available
      if (!planSurveys || planSurveys.length === 0) {
        this._notification.warning('', 'No plan surveys available. Please ensure plan surveys exist or use "Surveys + Plan" option.', {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 5000,
        });
        this.isProcessing = false;
        return;
      }
      
      // Map plan surveys for payload (workbench uses separate copy, doesn't affect original well)
      planSurveysForPayload = planSurveys.map(survey => ({
        Id: survey.Id,
        Depth: survey.Depth,
        DateTime: survey.DateTime
      }));
    }
    
    // Build different payload based on survey type
    const payload = this._workbenchService.isPlanSurveys
      ? {
          // PLAN SURVEY PAYLOAD (same as initial launch)
          serviceTitle: this.activeSidebar,
          service: service,
          correctedSurveys: [],
          correctedSurveyIds: [],
          planSurveys: process.filteredPupStatusSurvey.map(survey => {
            // Remove circular references (Solution property)
            const { Solution, ...cleanSurvey } = survey;
            return cleanSurvey;
          }),
          compressedWell: this._workbenchService.getCompressSelectedWellData(),
          aziErrorSurveySource: aziErrorFormValues.aziErrorSurveySource || 3,
          aziErrorSettings: {
            Sigma: parseFloat(aziErrorFormValues.AziErrorSigma) || 2.0,
            AziType: parseInt(aziErrorFormValues.AziErrorSelectedAziType) || 0,
            MSA: parseInt(aziErrorFormValues.MSA) || 1,
            DBzMod: parseFloat(aziErrorFormValues.AziErrordBz) || 220,
            DDipe: parseFloat(aziErrorFormValues.AziErrordDipe) || 0.2,
            DBe: parseFloat(aziErrorFormValues.AziErrordBe) || 130,
            DEC: parseFloat(aziErrorFormValues.AziErrorDEC) || 0.36,
            DBH: parseFloat(aziErrorFormValues.AziErrorDBH) || 5000,
            Decle: parseFloat(aziErrorFormValues.AziErrordDecle) || 0,
            Sxy: parseFloat(aziErrorFormValues.AziErrorSxy) || 0,
            BGm: parseFloat(aziErrorFormValues.AziErrorBGm) || 0,
            MagneticReference: parseInt(aziErrorFormValues.MagneticReference) || 0,
            Be: parseFloat(aziErrorFormValues.AziErrorBe) || 0,
            Dipe: parseFloat(aziErrorFormValues.AziErrorDipe) || 0,
            DecleActual: parseFloat(aziErrorFormValues.AziErrorDecle) || 0,
            GridConvergence: parseFloat(aziErrorFormValues.AziErrorGridConvergence) || 0,
            UseNominalValuesForAziError: aziErrorFormValues.UseNominalValuesForAziError !== undefined ? aziErrorFormValues.UseNominalValuesForAziError : true,
            IsTotalDeclinationOption: aziErrorFormValues.declErrorRadioBtn === 'B',
            IsInitialProcess: false,
          },
          icarusSettings: {
            icarusDGy: icarusDGy ? icarusDGy.value : 0,
            icarusDGx: icarusDGx ? icarusDGx.value : 0,
            icarusDGz: icarusDGz ? icarusDGz.value : 0,
            icarusSFGx: icarusSFGx ? icarusSFGx.value : 0,
            icarusSFGy: icarusSFGx ? icarusSFGy.value : 0,
          },
          cazandraSettings: this.cazandraSettings,
          inputSolution: this.inputSolution,
          InputSolutionId: this._workbenchService.receivedSelectedSolution?.Id || this._workbenchService.selectedWellData.Runs[0]?.Solutions[0]?.Id,
          IsInitialProcess: false
        }
      : {
          // CORRECTED SURVEY PAYLOAD (existing code)
          serviceTitle: this.activeSidebar,
          service: service,
          correctedSurveys: process.filteredPupStatusSurvey.map(item => ({
            Id: item.Id,
            Depth: item.Depth,
            DateTime: item.DateTime,
          })),
          correctedSurveyIds: process.filteredPupStatusSurvey
            .filter(survey => survey.CorrectedSurvey && survey.CorrectedSurvey.Id)
            .map(survey => survey.CorrectedSurvey.Id),
          compressedWell: this._workbenchService.getCompressSelectedWellData(),
          aziErrorSurveySource: aziErrorFormValues.aziErrorSurveySource || 0,
          planSurveys: planSurveysForPayload,
          aziErrorSettings: {
            Sigma: parseFloat(aziErrorFormValues.AziErrorSigma) || 2.0,
            AziType: parseInt(aziErrorFormValues.AziErrorSelectedAziType) || 0,
            MSA: parseInt(aziErrorFormValues.MSA) || 1,
            DBzMod: parseFloat(aziErrorFormValues.AziErrordBz) || 220,
            DDipe: parseFloat(aziErrorFormValues.AziErrordDipe) || 0.2,
            DBe: parseFloat(aziErrorFormValues.AziErrordBe) || 130,
            DEC: parseFloat(aziErrorFormValues.AziErrorDEC) || 0.36,
            DBH: parseFloat(aziErrorFormValues.AziErrorDBH) || 5000,
            Decle: parseFloat(aziErrorFormValues.AziErrordDecle) || 0,
            Sxy: parseFloat(aziErrorFormValues.AziErrorSxy) || 0,
            BGm: parseFloat(aziErrorFormValues.AziErrorBGm) || 0,
            MagneticReference: parseInt(aziErrorFormValues.MagneticReference) || 0,
            Be: parseFloat(aziErrorFormValues.AziErrorBe) || 0,
            Dipe: parseFloat(aziErrorFormValues.AziErrorDipe) || 0,
            DecleActual: parseFloat(aziErrorFormValues.AziErrorDecle) || 0,
            GridConvergence: parseFloat(aziErrorFormValues.AziErrorGridConvergence) || 0,
            UseNominalValuesForAziError: aziErrorFormValues.UseNominalValuesForAziError !== undefined ? aziErrorFormValues.UseNominalValuesForAziError : true,
            IsTotalDeclinationOption: aziErrorFormValues.declErrorRadioBtn === 'B',
            IsInitialProcess: false,
          },
          icarusSettings: {
            icarusDGy: icarusDGy ? icarusDGy.value : 0,
            icarusDGx: icarusDGx ? icarusDGx.value : 0,
            icarusDGz: icarusDGz ? icarusDGz.value : 0,
            icarusSFGx: icarusSFGx ? icarusSFGx.value : 0,
            icarusSFGy: icarusSFGx ? icarusSFGy.value : 0,
          },
          cazandraSettings: this.cazandraSettings,
          inputSolution: this.inputSolution,
          InputSolutionId: this._workbenchService.receivedSelectedSolution?.Id || this._workbenchService.selectedWellData.Runs[0]?.Solutions[0]?.Id,
          IsInitialProcess: false
        };
    
    // ⭐ UPDATE SOLUTION CLONE WITH FORM VALUE ⭐
    // The IcarusSolution dropdown value needs to be synced to the solution clone
    // so the chart subtitle reflects the user's selection
    if (this.inputSolution['IcarusSolution'] !== undefined) {
      const icarusSolutionValue = Number(this.inputSolution['IcarusSolution']);
      
      // Update the appropriate solution clone based on active tab
      switch (this.activeSidebar) {
        case 'Icarus':
          if (this._workbenchService.icarusSolution) {
            this._workbenchService.icarusSolution.IcarusSolution = icarusSolutionValue;
          }
          break;
        case 'Caz1':
          if (this._workbenchService.cazOneSolution) {
            this._workbenchService.cazOneSolution.IcarusSolution = icarusSolutionValue;
          }
          break;
        case 'Caz2':
          if (this._workbenchService.cazTwoSolution) {
            this._workbenchService.cazTwoSolution.IcarusSolution = icarusSolutionValue;
          }
          break;
        case 'AziError':
          if (this._workbenchService.aziErrorSolution) {
            this._workbenchService.aziErrorSolution.IcarusSolution = icarusSolutionValue;
          }
          break;
      }
    }

    // Validate consecutive stations before processing
    if (this.activeSidebar === 'Icarus' || this.activeSidebar === 'Caz1' || this.activeSidebar === 'Caz2') {
      // Use the same survey source that gets sent to the API for processing
      const referenceSurveysCount = process?.filteredPupStatusSurvey?.length || 0;
      
      // Use the new validation method (DRY principle)
      const validationResult = this.validateConsecutiveStationsForTab(this.activeSidebar, referenceSurveysCount);
      
      if (!validationResult.isValid) {
        this.isProcessing = false; // Reset flag before returning
        
        // Only show validation popups if defer processing is enabled OR if not shown yet
        const shouldShowValidation = this.deferProcessing || !this.hasShownValidation;
        
        if (shouldShowValidation) {
          this.hasShownValidation = true;
          this._modal.warning({
            nzTitle: 'MaxSurvey',
            nzContent: validationResult.errorMessage,
            nzOkText: 'OK',
            nzWidth: 500
          });
        }
        return; // Stop processing
      }
    }

    this.isProcessing = true; // Set flag before API call
    
    loadingServiceShow(1, 'addwellbtn', true, 'Processing');
    
    // Call correct API endpoint based on survey type
    const apiCall = this._workbenchService.isPlanSurveys
      ? this._communicationService.getWorkbenchPlanData('', payload)
      : this._communicationService.getWorkbenchInputProcess('', payload);
    
    apiCall.pipe(
        catchError((error) => {
          console.error('❌ [processForm] API ERROR', error);
          this.isProcessing = false; // Reset flag on error
          this.checkPendingChange(); // Re-process if changes came in during flight
          this._notification.error('', error.message, {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 2000,
          });
          return of(null);
        })
      ).subscribe((response: any) => {
        loadingServiceHide('addwellbtn');
        this.isProcessing = false; // Reset flag after processing
        this.checkPendingChange(); // Re-process if changes came in during flight
        
        if (response.Success) {
          // Show success message
          this._notification.success('', 'Processed successfully', {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 3000,
          });
          
          if (response.Data) {
            // ⚠️ FIX: Only update activeSidebar if response has a valid service name
            // When using pump filter, backend may return null for Service property
            // We should preserve the current activeSidebar value in that case
            if (response.Data.Service && typeof response.Data.Service === 'string') {
              this.activeSidebar = response.Data.Service;
            }
          } else {
            // Data is null (e.g. Plan source with 0 plan surveys) — clear the active tab
            // to show empty workbench, matching WPF behavior
            this._workbenchService.clearTabData(this.activeSidebar);
          }

          if (response.Data) {
            
            // Update the main data variable
            const variableMap = {
              'Icarus': 'icarusData',
              'Caz1': 'cazOneData',
              'Caz2': 'cazTwoData',
              'AziError': 'aziErrorData'
            };
            const variable = variableMap[this.activeSidebar];
            if (variable) {
              this._workbenchService[variable] = response.Data;
              
              // Update consecutive stations in service from the processed solution
              if (response.Data.Solution) {
                if (this.activeSidebar === "Icarus" && response.Data.Solution.IcarusStationsCount) {
                  this._workbenchService.consecutiveStations = response.Data.Solution.IcarusStationsCount;
                } else if ((this.activeSidebar === "Caz1" || this.activeSidebar === "Caz2") && response.Data.Solution.ConsecutiveStation) {
                  this._workbenchService.consecutiveStations = response.Data.Solution.ConsecutiveStation;
                }
              }
              
              // Use workbench service's setData to properly process InputSurveys
              this._workbenchService.setData(response.Data, this.activeSidebar);
              
              // Handle Icarus special processing for InputSurveys
              if (this.activeSidebar === "Icarus") {
                this._workbenchService.processIcarusInputSurveys(variable, this.activeSidebar);
              }
              // Handle Cazandra (Caz1/Caz2) InputSurveys processing
              else if (this.activeSidebar === "Caz1" || this.activeSidebar === "Caz2") {
                this._workbenchService.processCazandraInputSurveys(variable, this.activeSidebar);
              }
              else {
                // For AziError, just emit the chart state
                this._workbenchService.chartStateChanged.next(response.Data);
              }
            }
          }
        } else {
          if (response) {
            this._notification.error('', response._messages, {
              nzClass: 'notification-class',
              nzPlacement: 'topRight',
              nzDuration: 2000,
            });
          }
        }
      }, (err => {
        this.isProcessing = false;
        this.checkPendingChange();
        this._internalUserCommonService.errorHandeling(err)
      }));
  }

  /**
   * If changes arrived while processing was in-flight, trigger a new debounced processing cycle.
   */
  private checkPendingChange(): void {
    if (this.hasPendingChange) {
      this.hasPendingChange = false;
      this.processRequest$.next();
    }
  }

  /**
   * Build a complete payload for a specific workbench tab using current form values.
   * This is a pure function — it does NOT mutate this.inputSolution or this.cazandraSettings.
   * Replicates the payload construction logic from processForm() but parameterized by tab name.
   *
   * @param tabName - 'Icarus', 'Caz1', 'Caz2', or 'AziError'
   * @param filteredSurveys - Pump-filtered surveys to process
   * @returns Complete payload ready for getWorkbenchInputProcess API
   */
  private buildPayloadForTab(tabName: string, filteredSurveys: any[]): { payload: any, inputSolution: any } {
    const aziErrorForm = this.aziErrorForm;
    const { icarusDGx, icarusDGy, icarusDGz, icarusSFGx, icarusSFGy } =
      this.icarusForm.controls;
    const { deltaBe: deltaBeCazOne, deltaDip: deltaDipCazOne } =
      this.cazOneForm.controls;
    const { deltaBe: deltaBeCazTwo, deltaDip: deltaDipCazTwo } =
      this.cazTwoForm.controls;

    let service = tabName.toUpperCase();
    if (tabName === 'Caz1' || tabName === 'Caz2') {
      service = 'CAZANDRA';
    }

    const baseSolution = this._workbenchService.receivedSelectedSolution;

    // Build inputSolution locally (no side effects)
    const inputSolution: any = {
      ...(baseSolution ? {
        Id: baseSolution.Id,
        StartDepth: baseSolution.StartDepth,
        EndDepth: baseSolution.EndDepth,
        Service: baseSolution.Service,
        SolutionType: baseSolution.SolutionType,
        SolutionTypes: baseSolution.SolutionTypes,
        ToolTypeOptions: baseSolution.ToolTypeOptions,
        PrimaryOrSecondary: baseSolution.PrimaryOrSecondary,
        SagCorrectionLevel: baseSolution.SagCorrectionLevel,
        InclinationSolution: baseSolution.InclinationSolution,
        AziType: baseSolution.AziType,
        MSA: baseSolution.MSA,
        IPMToolCode: baseSolution.IPMToolCode,
        MagneticReference: baseSolution.MagneticReference,
        IcarusToolType: baseSolution.IcarusToolType,
        IcarusSolution: baseSolution.IcarusSolution,
        MagneticModel: baseSolution.MagneticModel,
        ObservatoryStation: baseSolution.ObservatoryStation,
        NorthReference: baseSolution.NorthReference,
        QCType: baseSolution.QCType,
        PumpStatusFilter: baseSolution.PumpStatusFilter,
        State: baseSolution.State,
        ShowEnd: baseSolution.ShowEnd,
        ConsecutiveStation: baseSolution.ConsecutiveStation,
        CazandraSolution: baseSolution.CazandraSolution,
        CazandraMagneticValsType: baseSolution.CazandraMagneticValsType,
        TheorerticGravity: baseSolution.TheorerticGravity,
        Probe: baseSolution.Probe,
        IcarusLatitudeType: baseSolution.IcarusLatitudeType,
        CalibrationLatitude: baseSolution.CalibrationLatitude,
        WellLatitude: baseSolution.WellLatitude,
        IcarusDGx: baseSolution.IcarusDGx,
        IcarusDGy: baseSolution.IcarusDGy,
        IcarusDGz: baseSolution.IcarusDGz,
        IcarusSFGx: baseSolution.IcarusSFGx,
        IcarusSFGy: baseSolution.IcarusSFGy,
        IcarusStationsCount: baseSolution.IcarusStationsCount,
        DBx: baseSolution.DBx,
        DBy: baseSolution.DBy,
        DBz: baseSolution.DBz,
        SFBx: baseSolution.SFBx,
        SFBy: baseSolution.SFBy,
        CertainityValue: baseSolution.CertainityValue,
        Sigma: baseSolution.Sigma,
        DGxyz: baseSolution.DGxyz,
        DBxyz: baseSolution.DBxyz,
        DBzMod: baseSolution.DBzMod,
        DDipe: baseSolution.DDipe,
        DBe: baseSolution.DBe,
        DEC: baseSolution.DEC,
        DBH: baseSolution.DBH,
        DBNoise: baseSolution.DBNoise,
        DDipNoise: baseSolution.DDipNoise,
        Sxy: baseSolution.Sxy
      } : {}),
      icarusDGx: icarusDGx ? icarusDGx.value : (baseSolution?.IcarusDGx || 0),
      icarusDGy: icarusDGy ? icarusDGy.value : (baseSolution?.IcarusDGy || 0),
      icarusDGz: icarusDGz ? icarusDGz.value : (baseSolution?.IcarusDGz || 0),
      icarusSFGx: icarusSFGx ? icarusSFGx.value : (baseSolution?.IcarusSFGx || 0),
      icarusSFGy: icarusSFGy ? icarusSFGy.value : (baseSolution?.IcarusSFGy || 0),
      PumpStatusFilter: this.PumpStatusFilter,
      TheoreticGravity: this._workbenchService.gravity || baseSolution?.TheorerticGravity,
      IcarusWellLatitude: this.convertToDecimal(this.icarusForm.get('wellLatitude').value) ?? this._workbenchService.receivedSelectedSolution?.IcarusWellLatitude ?? baseSolution?.WellLatitude ?? 0,
      IcarusLatitudeType: this.icarusForm.get('IcarusLatitudeType').value,
      IcarusCalibrationLatitude: this.convertToDecimal(this.icarusForm.get('calibrationLatitude').value) ?? this._workbenchService.receivedSelectedSolution?.IcarusCalibrationLatitude ?? baseSolution?.CalibrationLatitude ?? 0
    };

    // Ensure defaults
    if (!inputSolution['SolutionTypes'] || inputSolution['SolutionTypes'].length === 0) {
      inputSolution['SolutionTypes'] = [MxSSolutionType.ShortCollar, MxSSolutionType.LongCollar];
    }
    if (inputSolution['State'] === undefined || inputSolution['State'] === null) {
      inputSolution['State'] = MxSState.Added;
    }

    // Local cazandraSettings (no side effect on this.cazandraSettings)
    const localCazandraSettings = { deltaBe: 0, deltaDip: 0 };

    // Apply aziErrorForm overlay + restore baseSolution Dynamic QC params
    if (this.aziErrorForm && this.aziErrorForm.controls) {
      this.populatePayload(aziErrorForm, inputSolution);
      if (baseSolution?.IPMToolCode) inputSolution['IPMToolCode'] = baseSolution.IPMToolCode;
      if (baseSolution?.MagneticReference !== undefined) inputSolution['MagneticReference'] = baseSolution.MagneticReference;
      if (baseSolution?.Sigma !== undefined) inputSolution['Sigma'] = baseSolution.Sigma;
      if (baseSolution?.DGxyz !== undefined) inputSolution['DGxyz'] = baseSolution.DGxyz;
      if (baseSolution?.DBxyz !== undefined) inputSolution['DBxyz'] = baseSolution.DBxyz;
      if (baseSolution?.DBzMod !== undefined) inputSolution['DBzMod'] = baseSolution.DBzMod;
      if (baseSolution?.DDipe !== undefined) inputSolution['DDipe'] = baseSolution.DDipe;
      if (baseSolution?.DBe !== undefined) inputSolution['DBe'] = baseSolution.DBe;
      if (baseSolution?.DEC !== undefined) inputSolution['DEC'] = baseSolution.DEC;
      if (baseSolution?.DBH !== undefined) inputSolution['DBH'] = baseSolution.DBH;
      if (baseSolution?.DBNoise !== undefined) inputSolution['DBNoise'] = baseSolution.DBNoise;
      if (baseSolution?.DDipNoise !== undefined) inputSolution['DDipNoise'] = baseSolution.DDipNoise;
      if (baseSolution?.Sxy !== undefined) inputSolution['Sxy'] = baseSolution.Sxy;

      const aziErrorSurveySource = aziErrorForm.get('aziErrorSurveySource').value;
      if (aziErrorSurveySource === 1) {
        this.populatePayload(this.cazOneForm, inputSolution);
        localCazandraSettings.deltaBe = deltaBeCazOne.value;
        localCazandraSettings.deltaDip = deltaDipCazOne.value;
      } else if (aziErrorSurveySource === 2) {
        this.populatePayload(this.cazTwoForm, inputSolution);
        localCazandraSettings.deltaBe = deltaBeCazTwo.value;
        localCazandraSettings.deltaDip = deltaDipCazTwo.value;
      }
    }

    // Tab-specific form overlays
    if (tabName === 'Caz1' && this.cazOneForm?.controls) {
      this.populatePayload(this.cazOneForm, inputSolution);
      const consecStationsValue = this.cazOneForm.get('consecStations')?.value;
      if (consecStationsValue !== undefined && consecStationsValue !== null) {
        inputSolution['ConsecutiveStation'] = Number(consecStationsValue);
      }
    }
    if (tabName === 'Caz2' && this.cazTwoForm?.controls) {
      this.populatePayload(this.cazTwoForm, inputSolution);
      const consecStationsValue = this.cazTwoForm.get('consecStations')?.value;
      if (consecStationsValue !== undefined && consecStationsValue !== null) {
        inputSolution['ConsecutiveStation'] = Number(consecStationsValue);
      }
    }
    if (tabName === 'Icarus' && this.icarusForm?.controls) {
      const consecStationsValue = this.icarusForm.get('consecStations')?.value;
      if (consecStationsValue !== undefined && consecStationsValue !== null) {
        inputSolution['IcarusStationsCount'] = Number(consecStationsValue);
        inputSolution['ConsecutiveStation'] = Number(consecStationsValue);
      }
    }

    // Tab-specific cazandraSettings
    if (tabName === 'Caz1' && this.cazOneForm?.controls) {
      localCazandraSettings.deltaBe = deltaBeCazOne.value;
      localCazandraSettings.deltaDip = deltaDipCazOne.value;
    } else if (tabName === 'Caz2' && this.cazTwoForm?.controls) {
      localCazandraSettings.deltaBe = deltaBeCazTwo.value;
      localCazandraSettings.deltaDip = deltaDipCazTwo.value;
    }

    // Build MSA excluded/ignored surveys from current InputSurveys data
    let IcarusExcludedSurveys: string;
    let IcarusIgnoredSurveys: string;
    let CazandraExcludedSurveys: string;
    let CazandraIgnoredSurveys: string;

    if (tabName === 'Icarus') {
      this._workbenchService.icarusData?.InputSurveys?.forEach(survey => {
        const format = survey.DateTime?.replace('T', ' ') + '|' + survey.Depth;
        if (survey.MsaState === 1) {
          IcarusExcludedSurveys = IcarusExcludedSurveys ? IcarusExcludedSurveys + ',' + format : format;
        } else if (survey.MsaState === 2) {
          IcarusIgnoredSurveys = IcarusIgnoredSurveys ? IcarusIgnoredSurveys + ',' + format : format;
        }
      });
    }
    if (tabName === 'Caz1') {
      this._workbenchService.cazOneFilteredData?.InputSurveys?.forEach(survey => {
        if (survey) {
          const format = survey.dateTime?.replace('T', ' ') + '|' + survey.depth;
          if (survey.msaState === 1) {
            CazandraExcludedSurveys = CazandraExcludedSurveys ? CazandraExcludedSurveys + ',' + format : format;
          } else if (survey.msaState === 2) {
            CazandraIgnoredSurveys = CazandraIgnoredSurveys ? CazandraIgnoredSurveys + ',' + format : format;
          }
        }
      });
    } else if (tabName === 'Caz2') {
      this._workbenchService.cazTwoFilteredData?.InputSurveys?.forEach(survey => {
        if (survey) {
          const format = survey.dateTime?.replace('T', ' ') + '|' + survey.depth;
          if (survey.msaState === 1) {
            CazandraExcludedSurveys = CazandraExcludedSurveys ? CazandraExcludedSurveys + ',' + format : format;
          } else if (survey.msaState === 2) {
            CazandraIgnoredSurveys = CazandraIgnoredSurveys ? CazandraIgnoredSurveys + ',' + format : format;
          }
        }
      });
    }

    inputSolution['IcarusExcludedSurveys'] = IcarusExcludedSurveys || '';
    inputSolution['IcarusIngoredSurveys'] = IcarusIgnoredSurveys || '';
    inputSolution['CazandraExcludedSurveys'] = CazandraExcludedSurveys || '';
    inputSolution['CazandraIngoredSurveys'] = CazandraIgnoredSurveys || '';

    delete inputSolution['declErrorRadioBtn'];
    delete inputSolution['Mode'];
    delete inputSolution['MSA'];
    delete inputSolution['IPMToolCode'];
    delete inputSolution['MagneticReference'];

    const aziErrorFormValues = aziErrorForm.getRawValue();

    if (this._workbenchService.isPlanSurveys) {
      inputSolution['AziErrorSurveySource'] = 3;
    } else {
      inputSolution['AziErrorSurveySource'] = aziErrorFormValues.aziErrorSurveySource || 0;
    }

    // Common settings blocks
    const aziErrorSettings = {
      Sigma: parseFloat(aziErrorFormValues.AziErrorSigma) || 2.0,
      AziType: parseInt(aziErrorFormValues.AziErrorSelectedAziType) || 0,
      MSA: parseInt(aziErrorFormValues.MSA) || 1,
      DBzMod: parseFloat(aziErrorFormValues.AziErrordBz) || 220,
      DDipe: parseFloat(aziErrorFormValues.AziErrordDipe) || 0.2,
      DBe: parseFloat(aziErrorFormValues.AziErrordBe) || 130,
      DEC: parseFloat(aziErrorFormValues.AziErrorDEC) || 0.36,
      DBH: parseFloat(aziErrorFormValues.AziErrorDBH) || 5000,
      Decle: parseFloat(aziErrorFormValues.AziErrordDecle) || 0,
      Sxy: parseFloat(aziErrorFormValues.AziErrorSxy) || 0,
      BGm: parseFloat(aziErrorFormValues.AziErrorBGm) || 0,
      MagneticReference: parseInt(aziErrorFormValues.MagneticReference) || 0,
      Be: parseFloat(aziErrorFormValues.AziErrorBe) || 0,
      Dipe: parseFloat(aziErrorFormValues.AziErrorDipe) || 0,
      DecleActual: parseFloat(aziErrorFormValues.AziErrorDecle) || 0,
      GridConvergence: parseFloat(aziErrorFormValues.AziErrorGridConvergence) || 0,
      UseNominalValuesForAziError: aziErrorFormValues.UseNominalValuesForAziError !== undefined ? aziErrorFormValues.UseNominalValuesForAziError : true,
      IsTotalDeclinationOption: aziErrorFormValues.declErrorRadioBtn === 'B',
      IsInitialProcess: false,
    };

    const icarusSettings = {
      icarusDGy: icarusDGy ? icarusDGy.value : 0,
      icarusDGx: icarusDGx ? icarusDGx.value : 0,
      icarusDGz: icarusDGz ? icarusDGz.value : 0,
      icarusSFGx: icarusSFGx ? icarusSFGx.value : 0,
      icarusSFGy: icarusSFGx ? icarusSFGy.value : 0,
    };

    // Build payload
    const payload = this._workbenchService.isPlanSurveys
      ? {
          serviceTitle: tabName,
          service: service,
          correctedSurveys: [],
          correctedSurveyIds: [],
          planSurveys: filteredSurveys.map(survey => {
            const { Solution, ...cleanSurvey } = survey;
            return cleanSurvey;
          }),
          compressedWell: null, // Will be set by caller for efficiency
          aziErrorSurveySource: aziErrorFormValues.aziErrorSurveySource || 3,
          aziErrorSettings: aziErrorSettings,
          icarusSettings: icarusSettings,
          cazandraSettings: localCazandraSettings,
          inputSolution: inputSolution,
          InputSolutionId: this._workbenchService.receivedSelectedSolution?.Id || this._workbenchService.selectedWellData.Runs[0]?.Solutions[0]?.Id,
          IsInitialProcess: false
        }
      : {
          serviceTitle: tabName,
          service: service,
          correctedSurveys: filteredSurveys.map(item => ({
            Id: item.Id,
            Depth: item.Depth,
            DateTime: item.DateTime,
          })),
          correctedSurveyIds: filteredSurveys
            .filter(survey => survey.CorrectedSurvey && survey.CorrectedSurvey.Id)
            .map(survey => survey.CorrectedSurvey.Id),
          compressedWell: null, // Will be set by caller for efficiency
          aziErrorSurveySource: aziErrorFormValues.aziErrorSurveySource || 0,
          planSurveys: null,
          aziErrorSettings: aziErrorSettings,
          icarusSettings: icarusSettings,
          cazandraSettings: localCazandraSettings,
          inputSolution: inputSolution,
          InputSolutionId: this._workbenchService.receivedSelectedSolution?.Id || this._workbenchService.selectedWellData.Runs[0]?.Solutions[0]?.Id,
          IsInitialProcess: false
        };

    return { payload, inputSolution };
  }

  /**
   * Process ALL workbench tabs in parallel on pump status filter change.
   * Uses getWorkbenchInputProcess (Process API) — same as Process button — so all
   * current sidebar form values (IcarusSolution, ConsecutiveStation, deltaBe, MSA states, etc.)
   * are included in each tab's payload.
   *
   * Maintains CAZANDRA workaround: one API call for Caz1, response reused for Caz2
   * (backend file-locking issue with parallel CAZANDRA requests).
   */
  private processAllTabsOnPumpChange(process: any): void {
    if (this.isProcessing) return;

    this.isProcessing = true;
    loadingServiceShow(1, 'addwellbtn', true, 'Processing...');

    const filteredSurveys = process.filteredPupStatusSurvey;
    const isPlanSurveys = this._workbenchService.isPlanSurveys;

    // Determine which tabs to process
    // Plan surveys only have AziError; corrected surveys have all 4
    // Caz1 and Caz2 are separate tabs with different sidebars — each needs its own API call
    const tabsToCall = isPlanSurveys
      ? ['AziError']
      : ['Icarus', 'Caz1', 'Caz2', 'AziError'];

    // Compress well data once (expensive operation — avoid repeating per tab)
    const compressedWell = this._workbenchService.getCompressSelectedWellData();

    // Build API call observables for each tab
    const apiCalls: { [key: string]: any } = {};

    tabsToCall.forEach(tabName => {
      const { payload } = this.buildPayloadForTab(tabName, filteredSurveys);
      payload.compressedWell = compressedWell; // Set pre-computed compressed well

      const apiCall = isPlanSurveys
        ? this._communicationService.getWorkbenchPlanData('', payload)
        : this._communicationService.getWorkbenchInputProcess('', payload);

      apiCalls[tabName] = apiCall.pipe(
        catchError(error => of({ _isError: true, _error: error, _tabName: tabName }))
      );
    });

    // Execute all API calls in parallel
    forkJoin(apiCalls).subscribe({
      next: (results) => {
        // Process all tabs
        const allTabs = isPlanSurveys
          ? ['AziError']
          : ['Icarus', 'Caz1', 'Caz2', 'AziError'];

        allTabs.forEach(tabName => {
          const response = results[tabName];
          if (response) {
            this.processTabResponse(response, tabName);
          }
        });

        // Re-emit chartStateChanged for the active tab so the visible chart
        // reflects the correct data (processing all tabs overwrites it each time)
        const activeFilteredMap = {
          'Icarus': 'icarusFilteredData',
          'Caz1': 'cazOneFilteredData',
          'Caz2': 'cazTwoFilteredData',
          'AziError': 'aziErrorFilteredData'
        };
        const activeFilteredVar = activeFilteredMap[this.activeSidebar];
        if (activeFilteredVar && this._workbenchService[activeFilteredVar]) {
          this._workbenchService.chartStateChanged.next(this._workbenchService[activeFilteredVar]);
        }

        loadingServiceHide('addwellbtn');
        this.isProcessing = false;
      },
      error: (error) => {
        console.error('Error processing all tabs on pump change:', error);
        loadingServiceHide('addwellbtn');
        this.isProcessing = false;
      }
    });
  }

  /**
   * Handle a single tab's API response during processAllTabsOnPumpChange.
   * Mirrors the response handling logic in processForm() but for a specific tab name.
   */
  private processTabResponse(response: any, tabName: string): void {
    if (!response || response._isError) {
      if (response?._isError) {
        console.error(`Error processing ${tabName}:`, response._error);
      }
      return;
    }

    if (!response.Success) {
      console.error(`${tabName} processing failed:`, response._messages);
      return;
    }

    // Success but no data (e.g. Plan source with 0 surveys) — clear the tab
    if (!response.Data) {
      this._workbenchService.clearTabData(tabName);
      return;
    }

    const variableMap = {
      'Icarus': 'icarusData',
      'Caz1': 'cazOneData',
      'Caz2': 'cazTwoData',
      'AziError': 'aziErrorData'
    };
    const variable = variableMap[tabName];
    if (!variable) return;

    // Each tab gets its own API response — assign directly
    this._workbenchService[variable] = response.Data;

    // Update consecutive stations from response
    if (response.Data.Solution) {
      if (tabName === 'Icarus' && response.Data.Solution.IcarusStationsCount) {
        this._workbenchService.consecutiveStations = response.Data.Solution.IcarusStationsCount;
      } else if ((tabName === 'Caz1' || tabName === 'Caz2') && response.Data.Solution.ConsecutiveStation) {
        this._workbenchService.consecutiveStations = response.Data.Solution.ConsecutiveStation;
      }
    }

    // Use workbench service's setData to properly update filtered data + chart data
    this._workbenchService.setData(response.Data, tabName);

    // Tab-specific InputSurveys post-processing
    if (tabName === 'Icarus') {
      this._workbenchService.processIcarusInputSurveys(variable, tabName);
    } else if (tabName === 'Caz1' || tabName === 'Caz2') {
      this._workbenchService.processCazandraInputSurveys(variable, tabName);
    } else {
      // AziError — just emit chart state
      this._workbenchService.chartStateChanged.next(response.Data);
    }
  }

  convertToDecimal(coordinate: string): number | null {
    coordinate = coordinate.trim();
    const decimalFormat = /^-?\d+(\.\d+)?\s?[NSEW]$/;
    if (decimalFormat.test(coordinate)) {
      const value = parseFloat(coordinate);
      const direction = coordinate.slice(-1).toUpperCase();
      if (isNaN(value) || !['N', 'S', 'E', 'W'].includes(direction)) {
        return null;
      }
      return ['N', 'E'].includes(direction) ? value : -value;
    }
    const parts = coordinate.split(/[°'"]/);
    if (parts.length !== 4) {
      return null; // Invalid format
    }
    const degrees = parseFloat(parts[0]);
    const minutes = parseFloat(parts[1]);
    const seconds = parseFloat(parts[2]);
    const direction = parts[3].trim().toUpperCase();

    if (isNaN(degrees) || isNaN(minutes) || isNaN(seconds) || !['N', 'S', 'E', 'W'].includes(direction)) {
      return null;
    }
    const decimalDegrees = degrees + (minutes / 60) + (seconds / 3600);
    return ['N', 'E'].includes(direction) ? decimalDegrees : -decimalDegrees;
  }

  // Resize functionality
  onResizeStart(event: MouseEvent): void {
    event.preventDefault();
    this.isResizing = true;
    this.startX = event.clientX;
    this.startWidth = this.sidebarWidth;

    // Add event listeners for mouse move and mouse up
    document.addEventListener('mousemove', this.boundOnResizeMove);
    document.addEventListener('mouseup', this.boundOnResizeEnd);
    
    // Prevent text selection during resize
    document.body.style.userSelect = 'none';
    document.body.style.cursor = 'ew-resize';
  }

  private onResizeMove(event: MouseEvent): void {
    if (!this.isResizing) return;

    const deltaX = this.startX - event.clientX; // Reversed for left side
    const newWidth = this.startWidth + deltaX;

    // Constrain width between min and max
    if (newWidth >= this.minWidth && newWidth <= this.maxWidth) {
      this.sidebarWidth = newWidth;
    }
  }

  private onResizeEnd(event: MouseEvent): void {
    if (!this.isResizing) return;

    this.isResizing = false;
    
    // Remove event listeners
    document.removeEventListener('mousemove', this.boundOnResizeMove);
    document.removeEventListener('mouseup', this.boundOnResizeEnd);
    
    // Restore default styles
    document.body.style.userSelect = '';
    document.body.style.cursor = '';
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
    // Clean up any lingering resize listeners
    document.removeEventListener('mousemove', this.boundOnResizeMove);
    document.removeEventListener('mouseup', this.boundOnResizeEnd);
  }

}
