import { Component, Input, OnInit, OnDestroy, Output, EventEmitter, ChangeDetectorRef } from '@angular/core';
import { Subject, takeUntil } from 'rxjs';
import { ReactiveFormsModule, UntypedFormBuilder, UntypedFormGroup } from '@angular/forms';
import { CommunicationService } from 'src/app/services/communication.service';
import { MxCazandraSol, MxSMagneticRef, MxSMultiStation } from 'src/app/enums/MxsWorkBench';
import { InputSidebarComponent } from '../input-sidebar.component';
import { WorkbenchService } from '../../workbench.service';
import { CommonModule, DatePipe } from '@angular/common';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzRadioModule } from 'ng-zorro-antd/radio';
import { EnumKeyValueListPipe } from 'src/app/pipes/enum-key-value.pipe';
import { NzCollapseModule } from 'ng-zorro-antd/collapse';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { DynamicQCService } from 'src/app/services/DynamicQCService';
import { NzMenuModule } from 'ng-zorro-antd/menu';
import { RunService } from 'src/app/services/run.service';

@Component({
  selector: 'app-input-azi-error',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, NzFormModule, NzSelectModule, NzCheckboxModule, NzRadioModule, EnumKeyValueListPipe, NzCollapseModule, NzInputModule, NzButtonModule, NzMenuModule],
  providers:[DatePipe, RunService],
  templateUrl: './input-azi-error.component.html',
  styleUrls: ['./input-azi-error.component.less'],
})

export class InputAziErrorComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();
  
  public sidebarData: any;
  public MxCazandraSol = MxCazandraSol;
  public mxMageneticReference = MxSMagneticRef;
  public mxMultiStation = MxSMultiStation;
  public chartData: any;
  public certaintyText: string = '=95.45% certainty';  // Default value

  @Input() deferProcessing: boolean;
  @Input() aziErrorInputForm: UntypedFormGroup;
  @Output() processForm: EventEmitter<void> = new EventEmitter<void>();


  areButtonsEnabled: boolean;

  // Context menu properties
  public showContextMenu: boolean = false;
  public contextMenuPosition = { x: 0, y: 0 };
  public contextMenuField: string = '';
  private contextMenuValue: string = '';
  private hasSelection: boolean = false;
  public hasClipboardData: boolean = false;
  private currentInputElement: HTMLInputElement | null = null;
  
  // Flag to prevent API overwrites during XML load
  private isLoadingFromXml: boolean = false;

  constructor(
    public _communicationService: CommunicationService,
    public _inputSidebarComponent: InputSidebarComponent,
    private fb: UntypedFormBuilder,
    public _workbenchService: WorkbenchService,
    private _notification: NzNotificationService,
    private _dynamicQCService: DynamicQCService,
    private _runService: RunService
  ) { }

  async ngOnInit(): Promise<void> {
    const isDeferProcessing = this._inputSidebarComponent.deferProcessing;
    this._inputSidebarComponent.deferProcessing = true;

    this.initializeSidebarData();

    // Synchronize initialization: only run form setup after solution is set
    const runFormInit = async () => {
      if (this.aziErrorInputForm) {
        await this.initializeFormDefaults();
        this.setupFormSubscriptions();
      }
      this.setupChartStateSubscription();
      // Restore defer processing and force processing
      this._inputSidebarComponent.deferProcessing = isDeferProcessing;
      if (!isDeferProcessing) {
        this._inputSidebarComponent.processForm();
      }
    };

    if (this._workbenchService.receivedSelectedSolution) {
      await runFormInit();
    } else {
      // Wait for workbench data to be loaded (solution set)
      this._workbenchService.isWorkbenchDataLoaded
        .pipe(takeUntil(this.destroy$))
        .subscribe(async () => {
          await runFormInit();
        });
    }
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  private initializeSidebarData(): void {
    this._communicationService
      .getWBData('WBSidebarAziErr')
      .pipe(takeUntil(this.destroy$))
      .subscribe((data) => {
        this.sidebarData = data;
      });
  }

  private async initializeFormDefaults(): Promise<void> {
    // Pull magnetic settings from well data
    this.pullMagneticSettingsOnInit();
    
    // Set survey source IMMEDIATELY based on isPlanSurveys to prevent UI flash
    const PLAN_SURVEY_SOURCE_ID = 3;
    const DEFAULT_SURVEY_SOURCE_ID = 0;
    const initialSurveySource = this._workbenchService.isPlanSurveys ? PLAN_SURVEY_SOURCE_ID : DEFAULT_SURVEY_SOURCE_ID;
    this.aziErrorInputForm.get('aziErrorSurveySource')?.setValue(initialSurveySource, { emitEvent: false });
    
    // Disable survey source if plan surveys
    if (this._workbenchService.isPlanSurveys) {
      this.aziErrorInputForm.get('aziErrorSurveySource')?.disable({ emitEvent: false });
    }
    
    // Set declination option defaults
    this.aziErrorInputForm.get('declErrorRadioBtn')?.setValue('A', { emitEvent: false });
    
    // Set UseNominalValuesForAziError to true
    this.aziErrorInputForm.get('UseNominalValuesForAziError')?.setValue(true, { emitEvent: false });
    
    // Set mode to BasicMode (0)
    this.aziErrorInputForm.get('Mode')?.setValue(0, { emitEvent: false });
    
    // Set default sigma value and calculate initial certainty
    const defaultSigma = this.aziErrorInputForm.get('AziErrorSigma')?.value || 2.0;
    if (!this.aziErrorInputForm.get('AziErrorSigma')?.value) {
      this.aziErrorInputForm.get('AziErrorSigma')?.setValue(defaultSigma, { emitEvent: false });
    }
    this.onSigmaChange(defaultSigma);
    
    // Load IPM settings
    await this.loadIPMSettingsOption();
    
    // Apply use nominal values logic
    this.onUseNominalChange(1);
    
    // Apply mode selection logic
    await this.onModesChange(0);
    
    // Apply survey source logic to enable/disable UseMovingAverageForAziError
    // Only enabled for Caz1 (1) or Caz2 (2) survey sources AND Azimuth Type is NOT ShortCollar (0)
    this.updateUseMovingAverageState();
  }

  private setupFormSubscriptions(): void {
    // Subscribe to sigma changes
    this.aziErrorInputForm.get('AziErrorSigma')?.valueChanges
      .pipe(takeUntil(this.destroy$))
      .subscribe(value => {
        this.onSigmaChange(value);
      });

    // Subscribe to DEC and DBH changes to update total declination error
    this.aziErrorInputForm.get('AziErrorDEC')?.valueChanges
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => {
        this.updateTotalDeclinationError();
      });
    
    this.aziErrorInputForm.get('AziErrorDBH')?.valueChanges
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => {
        this.updateTotalDeclinationError();
      });

    // Subscribe to magnetic field changes (Be and Dipe) when not using nominal values
    this.aziErrorInputForm.get('AziErrorBe')?.valueChanges
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => {
        if (!this.isUsingNominalValues()) {
          this.updateTotalDeclinationError();
        }
      });
    
    this.aziErrorInputForm.get('AziErrorDipe')?.valueChanges
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => {
        if (!this.isUsingNominalValues()) {
          this.updateTotalDeclinationError();
        }
      });
  }

  private setupChartStateSubscription(): void {
    this._workbenchService.chartStateChanged
      .pipe(takeUntil(this.destroy$))
      .subscribe((data) => {
      this.chartData = data;
      // Note: Form fields are NOT updated from API response to match WPF behavior.
      // User's manual entries persist across Process clicks.
      // Form updates only on: init, Pull Magnetic Settings button, or Load XML.
      // Backend determines which values to use based on UseNominalValuesForAziError checkbox state.
    });
  }

  private isUsingNominalValues(): boolean {
    return this.aziErrorInputForm.get('UseNominalValuesForAziError')?.value === true;
  }

  private pullMagneticSettingsOnInit(): void {
    // Pull magnetic settings from well data during initialization (matching WPF PullMagneticSettings)
    // This sets the ACTUAL magnetic field values (Be, Dipe), NOT the error values (dBe, dDipe)
    const well = this._workbenchService.selectedWellData;
    
    if (well) {
      this.updateMagneticFieldValues(well);
    }
  }

  private updateMagneticFieldValues(well: any): void {
    this.aziErrorInputForm.patchValue({
      AziErrorBe: well.BTotal?.toString() || '0',
      AziErrorDipe: well.Dip?.toFixed(3) || '0.000',
      AziErrorDecle: well.Declination?.toFixed(3) || '0.000',
      AziErrorGridConvergence: well.GridConvergence?.toFixed(3) || '0.000',
    }, { emitEvent: false });
  }
  private populateFormFromAPI(data: any): void {
    if (!this.aziErrorInputForm || !data) {
      return;
    }

    const inputSurveys = data.InputSurveys;
    if (!inputSurveys || inputSurveys.length === 0) {
      return;
    }

    const survey = inputSurveys[0];
    const well = this._workbenchService.selectedWellData;
    const values = this.extractMagneticValuesFromSurveyAndWell(survey, well);
    
    if (Object.keys(values).length > 0) {
      this.aziErrorInputForm.patchValue(values, { emitEvent: false });
    }
  }

  private extractMagneticValuesFromSurveyAndWell(survey: any, well: any): any {
    const values: any = {};
    
    // Always prefer well data for actual magnetic field values (Be, Dipe, Decle, GridConvergence)
    // Only use API values if well data is not available
    this.setValueWithPreference(values, 'AziErrorBe', 
      well?.BTotal, 
      survey.aziErrorBe, 
      (val) => val.toString(), 
      (val) => val !== null && val !== undefined && val !== 0);
    
    this.setValueWithPreference(values, 'AziErrorDipe', 
      well?.Dip, 
      survey.aziErrorDipe, 
      (val) => val.toFixed(3), 
      (val) => val !== null && val !== undefined && val !== 0);
    
    this.setValueWithPreference(values, 'AziErrorDecle', 
      well?.Declination, 
      survey.aziErrorDecle, 
      (val) => val.toFixed(3), 
      (val) => val !== null && val !== undefined);
    
    this.setValueWithPreference(values, 'AziErrorGridConvergence', 
      well?.GridConvergence, 
      survey.aziErrorConve, 
      (val) => val.toFixed(3), 
      (val) => val !== null && val !== undefined);
    
    return values;
  }

  private setValueWithPreference(
    values: any, 
    key: string, 
    wellValue: any, 
    surveyValue: any, 
    formatter: (val: any) => string, 
    surveyValidator: (val: any) => boolean
  ): void {
    if (wellValue) {
      values[key] = formatter(wellValue);
    } else if (surveyValidator(surveyValue)) {
      values[key] = formatter(surveyValue);
    }
  }

  onSigmaChange(value: number | string): void {
    // Calculate certainty value from sigma using Chi-squared distribution
    const sigmaNum = this.parseNumericValue(value);
    const certaintyValue = this.calculateCertaintyFromSigma(sigmaNum);
    this.updateCertaintyText(certaintyValue);
    this.onChangeProcessForm();
  }

  private parseNumericValue(value: number | string): number {
    return typeof value === 'string' ? parseFloat(value) : value;
  }

  private updateCertaintyText(certaintyValue: number): void {
    this.certaintyText = `=${certaintyValue.toFixed(2)}% certainty`;
  }

  private calculateCertaintyFromSigma(sigma: number): number {
    // Matching WPF: CalcHelper.GetCertainityValueFromSigmaValue()
    // Uses ChiSquared(1).CumulativeDistribution(sigma^2)
    const MAX_SIGMA_THRESHOLD = 4.0;
    const MAX_CERTAINTY = 99.99;
    
    try {
      if (sigma > MAX_SIGMA_THRESHOLD) {
        return MAX_CERTAINTY;
      }
      
      const chiSquaredValue = Math.pow(sigma, 2);
      const erfValue = this.calculateErrorFunction(chiSquaredValue);
      
      return Math.round(erfValue * 100 * 100) / 100; // Round to 2 decimals
    } catch {
      return 0.0;
    }
  }

  private calculateErrorFunction(chiSquaredValue: number): number {
    // Chi-squared CDF with 1 degree of freedom = erf(sqrt(x/2))
    const erfInput = Math.sqrt(chiSquaredValue / 2);
    
    // Error function approximation (Abramowitz and Stegun)
    const sign = erfInput >= 0 ? 1 : -1;
    const absX = Math.abs(erfInput);
    
    return this.erfApproximation(absX, sign);
  }

  private erfApproximation(absX: number, sign: number): number {
    // Abramowitz and Stegun approximation coefficients
    const ERF_COEFFICIENTS = {
      a1: 0.254829592,
      a2: -0.284496736,
      a3: 1.421413741,
      a4: -1.453152027,
      a5: 1.061405429,
      p: 0.3275911
    };
    
    const t = 1.0 / (1.0 + ERF_COEFFICIENTS.p * absX);
    const polynomial = (
      ((((ERF_COEFFICIENTS.a5 * t + ERF_COEFFICIENTS.a4) * t + 
      ERF_COEFFICIENTS.a3) * t + ERF_COEFFICIENTS.a2) * t + 
      ERF_COEFFICIENTS.a1) * t
    );
    
    return sign * (1.0 - polynomial * Math.exp(-absX * absX));
  }

  formatSigma(value: number): string {
    return value.toFixed(2);
  }

  onSurveysChange(surveySource: number): void {
    this.updateCazandraSolutionState(surveySource);
    this.updateUseMovingAverageState();
  }

  private updateCazandraSolutionState(surveySource: number): void {
    const { AziErrorCazandraSolution } = this.aziErrorInputForm.controls;
    
    // Enable Cazandra Solution only for Caz1 (1) or Caz2 (2)
    if (this.isCazandraSurveySource(surveySource)) {
      AziErrorCazandraSolution.enable();
    } else {
      AziErrorCazandraSolution.disable();
    }
  }

  private isCazandraSurveySource(surveySource: number): boolean {
    const CAZ1 = 1;
    const CAZ2 = 2;
    return surveySource === CAZ1 || surveySource === CAZ2;
  }

  public isSurveySourceDisabled(): boolean {
    return this._workbenchService.isPlanSurveys;
  }

  onChangeProcessForm(): void {
    if (!this._inputSidebarComponent.deferProcessing) {
      this._inputSidebarComponent.requestProcessing();
    }
  }

  async onModesChange(mode: number): Promise<void> {
    const currentSigmaValue = this.backupSigmaValue();
    
    this.updateControlStatesForMode(mode);
    this.restoreSigmaValue(currentSigmaValue);
    this.resetFormToDefaults();
    
    await this.loadIPMSettingsOption();
    
    this.areButtonsEnabled = this.isExpertMode(mode);
  }

  private backupSigmaValue(): number {
    const DEFAULT_SIGMA = 2.0;
    return this.aziErrorInputForm.get('AziErrorSigma')?.value || DEFAULT_SIGMA;
  }

  private updateControlStatesForMode(mode: number): void {
    const ADVANCED_MODE = 1;
    const EXPERT_MODE = 2;
    
    const controlEnableConditions = {
      MagneticReference: mode === ADVANCED_MODE,
      MSA: mode === ADVANCED_MODE,
      AziErrordBz: mode === EXPERT_MODE,
      AziErrordDipe: mode === EXPERT_MODE,
      AziErrordBe: mode === EXPERT_MODE,
      declErrorRadioBtn: mode === EXPERT_MODE,
      AziErrorDEC: mode === EXPERT_MODE,
      AziErrorDBH: mode === EXPERT_MODE,
      AziErrorBGm: true,
    };

    this.applyControlStates(controlEnableConditions);
  }

  private applyControlStates(conditions: Record<string, boolean>): void {
    Object.entries(conditions).forEach(([controlName, shouldEnable]) => {
      const control = this.aziErrorInputForm.get(controlName);
      if (control) {
        shouldEnable ? control.enable() : control.disable();
      }
    });
  }

  private restoreSigmaValue(sigmaValue: number): void {
    this.aziErrorInputForm.get('AziErrorSigma')?.setValue(sigmaValue, { emitEvent: false });
    this.onSigmaChange(sigmaValue);
  }

  private resetFormToDefaults(): void {
    const form = this.aziErrorInputForm;
    
    // Reset to declination option (matching WPF: IsDeclinationOption = true; IsTotalDeclinationOption = false;)
    form.get('declErrorRadioBtn')?.setValue('A', { emitEvent: false });
    
    // Reset azimuth type to default (0 - ShortCollar)
    form.get('AziErrorSelectedAziType')?.setValue(0, { emitEvent: false });
    
    // Reset IPM Tool Code to empty string before loading IPM settings
    form.get('IPMToolCode')?.setValue('', { emitEvent: false });
  }

  private isExpertMode(mode: number): boolean {
    const EXPERT_MODE = 2;
    return mode === EXPERT_MODE;
  }

  private async loadIPMSettingsOption(): Promise<void> {
    const isDeferProcessing = this._inputSidebarComponent.deferProcessing;
    this._inputSidebarComponent.deferProcessing = true;

    this.resetIPMSettingsToDefaults();
    await this.IPMSettingsSelectionChanged();

    this._inputSidebarComponent.deferProcessing = isDeferProcessing;
    if (!isDeferProcessing) {
      this._inputSidebarComponent.processForm();
    }
  }

  private resetIPMSettingsToDefaults(): void {
    // Get current solution from workbench service
    const currentSolution = this._workbenchService.receivedSelectedSolution;
    if (!currentSolution) return;
    // Call existing loadDefaultDynamicQCValueFromSolutionProperties to determine defaults based on service type
    const solutionWithDefaults = this._runService.loadDefaultDynamicQCValueFromSolutionProperties(currentSolution);
    
    // Set form values from solution defaults
    this.aziErrorInputForm.get('MagneticReference')?.setValue(solutionWithDefaults.MagneticReference, { emitEvent: false });
    this.aziErrorInputForm.get('AziErrorSelectedAziType')?.setValue(solutionWithDefaults.AziType, { emitEvent: false });
    this.aziErrorInputForm.get('MSA')?.setValue(solutionWithDefaults.MSA, { emitEvent: false });
    // For User Defined Mode, preserve IPM Tool Code from solution
    const currentMode = this.aziErrorInputForm.get('Mode')?.value;
    const USER_DEFINED_MODE = 2;
    if (currentMode === USER_DEFINED_MODE && currentSolution.IPMToolCode) {
      this.aziErrorInputForm.get('IPMToolCode')?.setValue(currentSolution.IPMToolCode, { emitEvent: false });
    }
  }

  private async IPMSettingsSelectionChanged(): Promise<void> {
    // Don't fetch from API when loading from XML - preserve XML values
    if (this.isLoadingFromXml) {
      return;
    }
    
    const ipmSettings = this.getIPMSettingsFromForm();
    const aziErrorParameters = await this.fetchDynamicQCParameters(ipmSettings);
    
    // Keep current sigma value, matching WPF: aziErrorParameters.Sigma = InputSolution.AziErrorSigma;
    // Dynamic QC doesn't initialize default value for Sigma.
    this.preserveCurrentSigmaValue(aziErrorParameters);
    
    this.updateErrorParameters(aziErrorParameters);
  }

  private getIPMSettingsFromForm(): { magneticReference: number; aziType: number; msa: number } {
    return {
      magneticReference: this.aziErrorInputForm.get('MagneticReference')?.value,
      aziType: this.aziErrorInputForm.get('AziErrorSelectedAziType')?.value,
      msa: this.aziErrorInputForm.get('MSA')?.value
    };
  }

  private async fetchDynamicQCParameters(settings: { magneticReference: number; aziType: number; msa: number }): Promise<any> {
    return await this._dynamicQCService.getDynamicQCParameters(
      settings.magneticReference,
      settings.aziType,
      settings.msa
    );
  }

  private preserveCurrentSigmaValue(aziErrorParameters: any): void {
    const DEFAULT_SIGMA = 2.0;
    const currentSigma = this.aziErrorInputForm.get('AziErrorSigma')?.value;
    aziErrorParameters.Sigma = currentSigma || DEFAULT_SIGMA;
  }

  private updateErrorParameters(aziErrorParameters: any): void {
    const isDeferProcessing = this._inputSidebarComponent.deferProcessing;
    this._inputSidebarComponent.deferProcessing = true;

    // Update form values from parameters (matching WPF UpdateErrorParamaters)
    // Note: This updates the ERROR values (dBe, dDipe, dBz, etc.) from DynamicQC service
    // The actual magnetic field values (Be, Dipe) come from well data via PullMagneticSettings
    this.patchErrorParametersToForm(aziErrorParameters);
    this.updateSigmaFromParameters(aziErrorParameters);
    this.updateTotalDeclinationError();

    // Restore defer processing state
    this._inputSidebarComponent.deferProcessing = isDeferProcessing;
    if (!isDeferProcessing) {
      this._inputSidebarComponent.processForm();
    }
  }

  private patchErrorParametersToForm(params: any): void {
    this.aziErrorInputForm.patchValue({
      IPMToolCode: params.IPMToolCode || '',
      AziErrordBz: params.DBzMod ? Math.round(params.DBzMod).toString() : '0',
      AziErrordBe: params.DBe ? Math.round(params.DBe).toString() : '0',
      AziErrordDipe: params.DDipe ? params.DDipe.toFixed(3) : '0.000',
      AziErrorSxy: params.Sxy ? params.Sxy.toFixed(3) : '0.000',
      AziErrorDEC: params.DEC ? params.DEC.toFixed(3) : '0.000',
      AziErrorDBH: params.DBH ? params.DBH.toFixed(3) : '0.000',
      AziErrorBGm: params.BGm ? params.BGm.toFixed(3) : '0.000'
    }, { emitEvent: false });
  }

  private updateSigmaFromParameters(params: any): void {
    const DEFAULT_SIGMA = 2.0;
    // Update sigma - should always have a value (either from form or defaulted to 2.0)
    const sigmaValue = params.Sigma || DEFAULT_SIGMA;
    this.aziErrorInputForm.get('AziErrorSigma')?.setValue(sigmaValue, { emitEvent: false });
    this.onSigmaChange(sigmaValue);
  }

  private updateTotalDeclinationError(): void {
    // Skip calculation if total declination option is selected (matching WPF: if (!IsTotalDeclinationOption))
    if (this.isTotalDeclinationOption()) {
      return;
    }

    const magneticValues = this.getMagneticFieldValues();
    const errorValues = this.getDeclinationErrorValues();
    
    const totalDeclinationError = this.calculateTotalDeclinationError(
      magneticValues.btotal,
      magneticValues.dip,
      errorValues.dbh,
      errorValues.dec
    );
    
    this.setTotalDeclinationError(totalDeclinationError);
  }

  private isTotalDeclinationOption(): boolean {
    return this.aziErrorInputForm.get('declErrorRadioBtn')?.value === 'B';
  }

  private getMagneticFieldValues(): { btotal: number; dip: number } {
    const useNominal = this.aziErrorInputForm.get('UseNominalValuesForAziError')?.value;

    if (useNominal) {
      // Use nominal values from current well data (matching WPF: CurrentWell.BTotal, CurrentWell.Dip)
      return {
        btotal: this._workbenchService.selectedWellData?.BTotal || 0,
        dip: this._workbenchService.selectedWellData?.Dip || 0
      };
    } else {
      // Use form values (matching WPF: InputSolution.AziErrorBe.Value, InputSolution.AziErrorDipe.Value)
      return {
        btotal: parseFloat(this.aziErrorInputForm.get('AziErrorBe')?.value || '0'),
        dip: parseFloat(this.aziErrorInputForm.get('AziErrorDipe')?.value || '0')
      };
    }
  }

  private getDeclinationErrorValues(): { dbh: number; dec: number } {
    return {
      dbh: parseFloat(this.aziErrorInputForm.get('AziErrorDBH')?.value || '0'),
      dec: parseFloat(this.aziErrorInputForm.get('AziErrorDEC')?.value || '0')
    };
  }

  private setTotalDeclinationError(value: number): void {
    this.aziErrorInputForm.get('AziErrordDecle')?.setValue(value.toFixed(3), { emitEvent: false });
  }

  private calculateTotalDeclinationError(btotal: number, dip: number, dbh: number, dec: number): number {
    const ben = this.calculateNorthComponent(btotal, dip);
    const MINIMUM_THRESHOLD = 0.001;
    
    if (Math.abs(ben) > MINIMUM_THRESHOLD) {
      return Math.sqrt(Math.pow(dbh / ben, 2) + Math.pow(dec, 2));
    }
    
    return 0.0;
  }

  private calculateNorthComponent(btotal: number, dip: number): number {
    const dipInRadians = (dip * Math.PI) / 180.0;
    return btotal * Math.cos(dipInRadians);
  }

  async onMagRefChange(): Promise<void> {
    await this.IPMSettingsSelectionChanged();
    this.updateDeclinationControlStates();
  }

  private updateDeclinationControlStates(): void {
    const mode = this.aziErrorInputForm.get('Mode')?.value;
    const aziErrorDEC = this.aziErrorInputForm.get('AziErrorDEC');
    const aziErrorDBH = this.aziErrorInputForm.get('AziErrorDBH');
    
    if (this.isExpertMode(mode)) {
      aziErrorDEC?.enable();
      aziErrorDBH?.enable();
    } else {
      aziErrorDEC?.disable();
      aziErrorDBH?.disable();
    }
  }

  async onAzimuthChange(azimuthType: number): Promise<void> {
    this.updateUseMovingAverageState();
    await this.IPMSettingsSelectionChanged();
  }

  private updateUseMovingAverageState(): void {
    const surveySource = this.aziErrorInputForm.get('aziErrorSurveySource')?.value || 0;
    const aziType = this.aziErrorInputForm.get('AziErrorSelectedAziType')?.value || 0;
    const useMovingAverage = this.aziErrorInputForm.get('UseMovingAverageForAziError');
    
    // Enable only when:
    // 1. Survey Source is Caz1 (1) or Caz2 (2) AND
    // 2. Azimuth Type is NOT ShortCollar (0)
    // Matching WPF: MovingAverageIsEnabledConverter with MultiBinding on AziErrorSurveySource and AziErrorSelectedAziType
    if (this.shouldEnableMovingAverage(surveySource, aziType)) {
      useMovingAverage?.enable();
    } else {
      useMovingAverage?.disable();
    }
  }

  private shouldEnableMovingAverage(surveySource: number, aziType: number): boolean {
    const SHORT_COLLAR = 0;
    return this.isCazandraSurveySource(surveySource) && aziType !== SHORT_COLLAR;
  }

  public onMSAChange = async (): Promise<void> => {
    await this.IPMSettingsSelectionChanged();
  };

  public async resetBtnClick(): Promise<void> {
    const SHORT_COLLAR = 0;
    // Reset azimuth type to default (0 - ShortCollar)
    this.aziErrorInputForm.get('AziErrorSelectedAziType')?.setValue(SHORT_COLLAR, { emitEvent: false });
    
    // Load IPM settings which resets to defaults and loads parameters from service
    await this.loadIPMSettingsOption();
  }

  onUseNominalChange(useNominal: number): void {
    this.toggleMagneticFieldControls(useNominal);
    this.updateTotalDeclinationError();
    this.onChangeProcessForm();
  }

  private toggleMagneticFieldControls(useNominal: number): void {
    const { AziErrorBe, AziErrorDipe, AziErrorDecle, AziErrorGridConvergence } =
      this.aziErrorInputForm.controls;

    const controls = [AziErrorBe, AziErrorDipe, AziErrorDecle, AziErrorGridConvergence];
    
    if (useNominal) {
      controls.forEach(control => control.disable());
    } else {
      controls.forEach(control => control.enable());
    }
  }

  public onPullMagClick(): void {
    const isDeferProcessing = this._inputSidebarComponent.deferProcessing;
    this._inputSidebarComponent.deferProcessing = true;

    this.pullMagneticSettingsFromWell();
    this.updateTotalDeclinationError();

    // Restore defer processing state
    this._inputSidebarComponent.deferProcessing = isDeferProcessing;
    if (!isDeferProcessing) {
      this._inputSidebarComponent.processForm();
    }
  }

  private pullMagneticSettingsFromWell(): void {
    // Pull magnetic settings from current well data
    // In WPF: CurrentWell.BTotal, CurrentWell.Dip, CurrentWell.Declination, CurrentWell.GridConvergence
    const well = this._workbenchService.selectedWellData;
    
    if (well) {
      this.updateMagneticFieldValues(well);
    }
  }

  public isInvalid(controlName: string): boolean {
    const control = this.aziErrorInputForm.get(controlName);
    return control ? (control.dirty && control.invalid) : false;
  }

  public formatToInteger(controlName: string): void {
    const control = this.aziErrorInputForm.get(controlName);
    if (!control) return;
    
    const inputValue = control.value;
    if (inputValue === '' || inputValue === null || inputValue === undefined) {
      const defaultValue = '0';
      control.setValue(defaultValue);
    } else if (!isNaN(parseFloat(inputValue))) {
      const formattedValue = Math.round(parseFloat(inputValue)).toString();
      control.setValue(formattedValue);
    } else {
      const defaultValue = '0';
      control.setValue(defaultValue);
    }
    this.onChangeProcessForm();
  }

  public formatToThreeDecimals(controlName: string): void {
    const control = this.aziErrorInputForm.get(controlName);
    if (!control) return;
    
    const inputValue = control.value;
    if (inputValue === '' || inputValue === null || inputValue === undefined) {
      const defaultValue = (0).toFixed(3);
      control.setValue(defaultValue);
    } else if (!isNaN(parseFloat(inputValue))) {
      const formattedValue = parseFloat(inputValue).toFixed(3);
      control.setValue(formattedValue);
    } else {
      const defaultValue = (0).toFixed(3);
      control.setValue(defaultValue);
    }
    this.onChangeProcessForm();
  }

  private isValidForFormatting(control: any): boolean {
    if (!control) return false;
    const val = control.value;
    return val !== null && val !== undefined && val !== '';
  }

  private parseControlValue(value: any): number | null {
    const num = Number(parseFloat(value));
    return isNaN(num) ? null : num;
  }

  SubmitAziErrorForm(): void {
    this.processForm.emit();
  }

  saveAziErrorParameters(): void {
    const parameters = this.getErrorParameters();
    this.saveXmlToFile(parameters, 'AziErrorParameters.xml');
  }

  private saveXmlToFile(data: any, fileName: string): void {
    const xmlContent = this.convertToXml(data);
    const xmlBlob = this.createXmlBlob(xmlContent);
    this.downloadFile(xmlBlob, fileName);
    this.showDownloadSuccessNotification(fileName);
  }

  private createXmlBlob(xmlContent: string): Blob {
    return new Blob([xmlContent], { type: 'application/xml' });
  }

  private downloadFile(blob: Blob, fileName: string): void {
    const downloadLink = document.createElement('a');
    downloadLink.href = window.URL.createObjectURL(blob);
    downloadLink.download = fileName;

    document.body.appendChild(downloadLink);
    downloadLink.click();
    document.body.removeChild(downloadLink);
  }

  private showDownloadSuccessNotification(fileName: string): void {
    this._notification.success(
      '',
      `${fileName} Downloaded Successfully`,
      {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 2000,
      }
    );
  }

  private convertToXml(data: any): string {
    const xmlHeader = '<?xml version="1.0" encoding="utf-8"?>\n';
    const xmlRoot = '<DynamicQCParameters xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance" xmlns:xsd="http://www.w3.org/2001/XMLSchema">\n';
    const xmlBody = this.buildXmlBody(data);
    const xmlFooter = '</DynamicQCParameters>';
    return xmlHeader + xmlRoot + xmlBody + '\n' + xmlFooter;
  }

  private buildXmlBody(data: any): string {
    const parameters = [
      { tag: 'Sigma', value: data.Sigma ?? 2 },  // WPF default is 2.0, not 0
      { tag: 'AziType', value: data.AziType ?? 'ShortCollar' },
      { tag: 'MSA', value: data.MSA ?? 'Yes' },
      { tag: 'DBxyz', value: null, isNullable: true },      // Always null (unused by AziError)
      { tag: 'DGxyz', value: null, isNullable: true },      // Always null (unused by AziError)
      { tag: 'DBzMod', value: data.DBzMod ?? 0 },
      { tag: 'DDipe', value: data.DDipe ?? 0 },
      { tag: 'DBe', value: data.DBe ?? 0 },
      { tag: 'DEC', value: data.DEC ?? 0 },
      { tag: 'DBH', value: data.DBH ?? 0 },
      { tag: 'DBNoise', value: null, isNullable: true },    // Always null (unused by AziError)
      { tag: 'DDipNoise', value: null, isNullable: true },  // Always null (unused by AziError)
      { tag: 'Sxy', value: data.Sxy ?? 0 },
      { tag: 'BGm', value: data.BGm ?? 0 },
      { tag: 'MagneticReference', value: data.MagneticReference ?? 'BGGM' }
      // IPMToolCode is NOT included (WPF doesn't save it)
    ];

    const xmlElements = parameters.map(param => {
      if (param.isNullable && param.value === null) {
        return `  <${param.tag} xsi:nil="true"/>`;
      }
      return `  <${param.tag}>${param.value}</${param.tag}>`;
    }).join('\n');
    
    return xmlElements;
  }

  private getErrorParameters(): any {
    return {
      Sigma: this.getFormNumericValue('AziErrorSigma') ?? 2.0,  // WPF default is 2.0, not 0.0
      AziType: this.aziTypeToString(this.getFormValue('AziErrorSelectedAziType') ?? 0),
      MSA: this.msaToString(this.getFormValue('MSA') ?? 0),
      // DBxyz: Not included - will be null in XML (WPF doesn't set this)
      // DGxyz: Not included - will be null in XML (WPF doesn't set this)
      DBzMod: this.getFormNumericValue('AziErrordBz') ?? 0.0,
      DDipe: this.getFormNumericValue('AziErrordDipe') ?? 0.0,
      DBe: this.getFormNumericValue('AziErrordBe') ?? 0.0,
      DEC: this.getFormNumericValue('AziErrorDEC') ?? 0.0,
      DBH: this.getFormNumericValue('AziErrorDBH') ?? 0.0,
      // DBNoise: Not included - will be null in XML (WPF doesn't set this)
      // DDipNoise: Not included - will be null in XML (WPF doesn't set this)
      Sxy: this.getFormNumericValue('AziErrorSxy') ?? 0.0,
      BGm: this.getFormNumericValue('AziErrorBGm') ?? 0.0,
      MagneticReference: this.magneticRefToString(this.getFormValue('MagneticReference') ?? 0),
      // IPMToolCode: NOT included (WPF doesn't save it - it's reconstructed on load)
    };
  }

  private getFormValue(controlName: string): any {
    return this.aziErrorInputForm.get(controlName)?.value;
  }

  // Enum to String converters (for XML save)
  private aziTypeToString(value: number): string {
    const map: { [key: number]: string } = {
      0: 'ShortCollar',
      1: 'LongCollar',
      2: 'NA'
    };
    return map[value] || 'ShortCollar';
  }

  private msaToString(value: number): string {
    return value === 0 ? 'Yes' : 'No';
  }

  private magneticRefToString(value: number): string {
    const map: { [key: number]: string } = {
      0: 'BGGM',
      1: 'IGRF',
      2: 'HDGM',
      3: 'IFR1',
      4: 'IFR2'
    };
    return map[value] || 'BGGM';
  }

  private getFormNumericValue(controlName: string): number | null {
    const value = this.getFormValue(controlName);
    return this.parseNumericStringValue(value);
  }

  private parseNumericStringValue(value: any): number | null {
    if (value === null || value === undefined || value === '') return null;
    const num = parseFloat(value);
    return isNaN(num) ? null : num;
  }

  loadAziErrorParameters(event: any): void {
    const fileInput = event.target;
    if (!fileInput.value) return;

    if (!this.isValidXmlFile(fileInput)) {
      this.showInvalidFileTypeError();
      fileInput.value = '';
      return;
    }

    const file = fileInput.files[0];
    this.readAndProcessXmlFile(file);
  }

  private isValidXmlFile(fileInput: any): boolean {
    const validExts = ['.xml', '.XML'];
    const fileExt = fileInput.value.substring(fileInput.value.lastIndexOf('.'));
    return validExts.includes(fileExt);
  }

  private showInvalidFileTypeError(): void {
    this._notification.error('', 'Invalid File Type, Only .xml File is allowed.', {
      nzClass: 'notification-class',
      nzPlacement: 'topRight',
      nzDuration: 2000,
    });
  }

  private readAndProcessXmlFile(file: File): void {
    const reader = new FileReader();
    reader.onload = () => {
      try {
        const xmlDoc = this.parseXmlContent(reader.result as string);
        this.updateErrorParametersFromXml(xmlDoc);
        this.showLoadSuccessNotification();
      } catch (error) {
        this.showLoadErrorNotification();
      }
    };
    reader.onerror = () => {
      this.showLoadErrorNotification();
    };
    reader.readAsText(file);
  }

  private parseXmlContent(fileContent: string): Document {
    const parser = new DOMParser();
    const xmlDoc = parser.parseFromString(fileContent, 'text/xml');
    const parserError = xmlDoc.querySelector('parsererror');
    if (parserError) {
      throw new Error('Invalid XML file.');
    }
    return xmlDoc;
  }

  private showLoadSuccessNotification(): void {
    this._notification.success('', 'Parameters loaded successfully', {
      nzClass: 'notification-class',
      nzPlacement: 'topRight',
      nzDuration: 2000,
    });
  }

  private showLoadErrorNotification(): void {
    this._notification.error('', 'Invalid XML file.', {
      nzClass: 'notification-class',
      nzPlacement: 'topRight',
      nzDuration: 2000,
    });
  }

  private updateErrorParametersFromXml(xmlDoc: Document): void {
    const currentDeferProcessing = this._inputSidebarComponent.deferProcessing;
    this._inputSidebarComponent.deferProcessing = true;
    this.isLoadingFromXml = true;
    this.applyXmlParametersToForm(xmlDoc);
    this.isLoadingFromXml = false;
    this._inputSidebarComponent.deferProcessing = currentDeferProcessing;
  }

  private applyXmlParametersToForm(xmlDoc: Document): void {
    const getXmlValue = (tagName: string): string | null => {
      const element = xmlDoc.querySelector(tagName);
      if (!element) return null;
      
      // Check for xsi:nil="true" (WPF uses this for null values)
      const isNil = element.getAttribute('xsi:nil') === 'true' || 
                    element.getAttributeNS('http://www.w3.org/2001/XMLSchema-instance', 'nil') === 'true';
      if (isNil) return null;
      
      return element.textContent;
    };

    const updates = [
      { xmlTag: 'AziType', formControl: 'AziErrorSelectedAziType', formatter: (val: string) => this.parseAziType(val) },
      { xmlTag: 'MagneticReference', formControl: 'MagneticReference', formatter: (val: string) => this.parseMagneticRef(val) },
      { xmlTag: 'MSA', formControl: 'MSA', formatter: (val: string) => this.parseMSA(val) },
      { xmlTag: 'DBzMod', formControl: 'AziErrordBz', formatter: (val: string) => this.formatIntegerValue(val) },
      { xmlTag: 'DBe', formControl: 'AziErrordBe', formatter: (val: string) => this.formatIntegerValue(val) },
      { xmlTag: 'DDipe', formControl: 'AziErrordDipe', formatter: (val: string) => this.formatDecimalValue(val) },
      { xmlTag: 'Sxy', formControl: 'AziErrorSxy', formatter: (val: string) => this.formatDecimalValue(val) },
      { xmlTag: 'DEC', formControl: 'AziErrorDEC', formatter: (val: string) => this.formatDecimalValue(val) },
      { xmlTag: 'DBH', formControl: 'AziErrorDBH', formatter: (val: string) => this.formatDecimalValue(val) },
      { xmlTag: 'BGm', formControl: 'AziErrorBGm', formatter: (val: string) => this.formatDecimalValue(val) }
      // IPMToolCode is NOT loaded (it's reconstructed from MagneticReference + AziType + MSA)
    ];

    updates.forEach(update => {
      const xmlValue = getXmlValue(update.xmlTag);
      if (xmlValue !== null) {
        this.aziErrorInputForm.get(update.formControl)?.setValue(update.formatter(xmlValue), { emitEvent: false });
      }
    });
    this.updateSigmaFromXml(getXmlValue('Sigma'));
  }

  // String to Enum parsers (for XML load - handles both string names and numeric values)
  private parseAziType(value: string): number {
    if (!value) return 0;
    
    // Try parsing as string enum name first (WPF format)
    const stringMap: { [key: string]: number } = {
      'ShortCollar': 0,
      'LongCollar': 1,
      'NA': 2
    };
    
    const normalizedValue = value.trim();
    if (stringMap[normalizedValue] !== undefined) {
      return stringMap[normalizedValue];
    }
    
    // Fallback to numeric parsing (Angular format)
    const num = parseInt(value);
    return isNaN(num) ? 0 : num;
  }

  private parseMagneticRef(value: string): number {
    if (!value) return 0;
    
    // Try parsing as string enum name first (WPF format)
    const stringMap: { [key: string]: number } = {
      'BGGM': 0,
      'IGRF': 1,
      'HDGM': 2,
      'IFR1': 3,
      'IFR2': 4
    };
    
    const normalizedValue = value.trim();
    if (stringMap[normalizedValue] !== undefined) {
      return stringMap[normalizedValue];
    }
    
    // Fallback to numeric parsing (Angular format)
    const num = parseInt(value);
    return isNaN(num) ? 0 : num;
  }

  private parseMSA(value: string): number {
    if (!value) return 0;
    
    // Try parsing as string enum name first (WPF format)
    const normalizedValue = value.trim();
    if (normalizedValue === 'Yes') return 0;
    if (normalizedValue === 'No') return 1;
    
    // Fallback to numeric parsing (Angular format)
    const num = parseInt(value);
    return isNaN(num) ? 0 : num;
  }

  private formatIntegerValue(value: string): string {
    const num = parseFloat(value);
    return isNaN(num) ? '0' : Math.round(num).toString();
  }

  private formatDecimalValue(value: string): string {
    const num = parseFloat(value);
    return isNaN(num) ? '0.000' : num.toFixed(3);
  }

  private updateSigmaFromXml(sigmaStr: string | null): void {
    const DEFAULT_SIGMA = 2.0;  // WPF default is 2.0
    
    if (sigmaStr !== null) {
      const value = parseFloat(sigmaStr);
      const sigmaValue = isNaN(value) ? DEFAULT_SIGMA : value;
      this.aziErrorInputForm.get('AziErrorSigma')?.setValue(sigmaValue, { emitEvent: false });
      this.onSigmaChange(sigmaValue);
    } else {
      // If Sigma is null or missing in XML, use default of 2.0 (matching WPF behavior)
      this.aziErrorInputForm.get('AziErrorSigma')?.setValue(DEFAULT_SIGMA, { emitEvent: false });
      this.onSigmaChange(DEFAULT_SIGMA);
    }
  }

  resetFileInput(event: any): void {
    event.target.value = '';
  }

  onDeclRadioChange(value: string): void {
    // Only enable/disable controls, never copy values between fields
    const decControl = this.aziErrorInputForm.get('AziErrorDEC');
    const dbhControl = this.aziErrorInputForm.get('AziErrorDBH');
    const dDecleControl = this.aziErrorInputForm.get('AziErrordDecle');

    if (value === 'A') {
      // Option 1: Use DEC and DBH errors
      decControl?.enable();
      dbhControl?.enable();
      dDecleControl?.disable();
      // Recalculate dDecle from DEC/DBH
      this.updateTotalDeclinationError();
    } else if (value === 'B') {
      // Option 2: Use total declination error
      decControl?.disable();
      dbhControl?.disable();
      dDecleControl?.enable();
      // Do NOT recalculate or copy values
    }
    // No value copying between fields!
  }

  // Context menu methods
  onContextMenu(event: MouseEvent, fieldName: string) {
    event.preventDefault();
    event.stopPropagation();
    
    const target = event.target as HTMLInputElement;
    this.currentInputElement = target;
    this.contextMenuValue = target.value || '';
    this.contextMenuField = fieldName;
    
    // Check if there's a text selection
    this.hasSelection = target.selectionStart !== target.selectionEnd;
    
    // Check if clipboard has data
    this.checkClipboardData();
    
    this.contextMenuPosition = {
      x: event.clientX,
      y: event.clientY
    };
    this.showContextMenu = true;
    
    // Close menu when clicking anywhere else
    setTimeout(() => {
      document.addEventListener('click', this.closeContextMenu.bind(this), { once: true });
    }, 0);
  }

  async checkClipboardData() {
    try {
      const text = await navigator.clipboard.readText();
      this.hasClipboardData = text && text.length > 0;
    } catch (err) {
      this.hasClipboardData = false;
    }
  }

  closeContextMenu() {
    this.showContextMenu = false;
  }

  isCutCopyEnabled(): boolean {
    return this.hasSelection || (this.contextMenuValue && this.contextMenuValue.length > 0);
  }

  onContextMenuCut() {
    if (this.contextMenuField && this.isCutCopyEnabled() && this.currentInputElement) {
      const start = this.currentInputElement.selectionStart || 0;
      const end = this.currentInputElement.selectionEnd || 0;
      const valueToCut = this.hasSelection ? 
        this.contextMenuValue.substring(start, end) : this.contextMenuValue;
      
      // Copy to clipboard
      navigator.clipboard.writeText(valueToCut).then(() => {
        // Clear the field or selection
        if (this.hasSelection) {
          const newValue = this.contextMenuValue.substring(0, start) + this.contextMenuValue.substring(end);
          this.aziErrorInputForm.get(this.contextMenuField)?.setValue(newValue);
        } else {
          this.aziErrorInputForm.get(this.contextMenuField)?.setValue('');
        }
        this.onChangeProcessForm();
      });
    }
    this.closeContextMenu();
  }

  onContextMenuCopy() {
    if (this.isCutCopyEnabled() && this.currentInputElement) {
      const start = this.currentInputElement.selectionStart || 0;
      const end = this.currentInputElement.selectionEnd || 0;
      const valueToCopy = this.hasSelection ? 
        this.contextMenuValue.substring(start, end) : this.contextMenuValue;
      navigator.clipboard.writeText(valueToCopy);
    }
    this.closeContextMenu();
  }

  async onContextMenuPaste() {
    this.closeContextMenu();
    if (this.contextMenuField && this.hasClipboardData) {
      try {
        const text = await navigator.clipboard.readText();
        const trimmed = text?.trim() ?? '';
        const control = this.aziErrorInputForm.get(this.contextMenuField);
        if (control) {
          control.setValue(trimmed);
          control.markAsDirty();
          this.onChangeProcessForm();
        }
      } catch (err) {
        // Clipboard API blocked — focus input so user can Ctrl+V
        this.currentInputElement?.focus();
      }
    }
  }

  // Keyboard event handler for text inputs
  onInputKeyDown(event: KeyboardEvent, fieldName: string) {
    // Ctrl+A - Select all text in the input
    if (event.ctrlKey && (event.key === 'a' || event.key === 'A')) {
      event.preventDefault();
      event.stopPropagation();
      const target = event.target as HTMLInputElement;
      target.select();
    }
  }
}
