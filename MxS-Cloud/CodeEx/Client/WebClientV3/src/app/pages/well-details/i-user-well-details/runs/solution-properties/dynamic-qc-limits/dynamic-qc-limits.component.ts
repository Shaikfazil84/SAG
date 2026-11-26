import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import {
  FormsModule,
  ReactiveFormsModule,
  UntypedFormBuilder,
  UntypedFormGroup,
} from '@angular/forms';
import { NzAutocompleteModule } from 'ng-zorro-antd/auto-complete';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzCollapseModule } from 'ng-zorro-antd/collapse';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { MxSAzimuthTypeEnum } from 'src/app/enums/MxSAzimuthTypeEnum';
import { MxSDynamicQCModes } from 'src/app/enums/MxSDynamicQCModes';
import { MxSMSA } from 'src/app/enums/MxSMSA';
import { MxSMagneticModelType } from 'src/app/enums/MxSMagneticModelType';
import { MxSQCType } from 'src/app/enums/MxSQCType';
import { MxSSolutionType } from 'src/app/enums/MxSSolutionType';
import { DynamicQCInputParameters } from 'src/app/models/MxSDynamicQCInputParameters';
import { Solution } from 'src/app/models/Solutions';
import { EnumKeyValueListPipe } from 'src/app/pipes/enum-key-value.pipe';
import { DynamicQCService } from 'src/app/services/DynamicQCService';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { RunService } from 'src/app/services/run.service';
import { NzDropDownModule } from 'ng-zorro-antd/dropdown';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { Subject, takeUntil } from 'rxjs';

@Component({
  selector: 'app-dynamic-qc-limits',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    NzFormModule,
    NzSelectModule,
    NzInputModule,
    NzCollapseModule,
    NzButtonModule,
    EnumKeyValueListPipe,
    FormsModule,
    NzInputNumberModule,
    NzAutocompleteModule,
    NzDropDownModule,
    NzIconModule,
  ],
  templateUrl: './dynamic-qc-limits.component.html',
  styleUrl: './dynamic-qc-limits.component.less',
})
export class DynamicQCLimitsComponent implements OnInit, OnDestroy {
  public azimuthType = MxSAzimuthTypeEnum;
  public multiStationAnalysisEnum = MxSMSA;
  public dynamicQCLimitsModes = MxSDynamicQCModes;
  public magneticReferenceEnum = MxSMagneticModelType;
  public dynamicQCLimitsPropertiesForm: UntypedFormGroup;
  private previouslySelFile: string = '';
  private isUpdatingFromService: boolean = false;
  public certaintyResult: any;
  public inputSigmaDefaultValueArr: Array<number> = [1.0, 2.0, 2.58, 3.0, 4.0];
  private destroy$ = new Subject<void>();

  public selectedSolution: Solution;
  public isDynamicQCDisabled: boolean = false;
  
  // Track previous solution state to detect Service/SolutionType changes
  private previousSolutionState: {
    solutionId: string | null;
    service: number | null;
    magneticReference: number | null;
    aziType: number | null;
    msa: number | null;
  } = {
    solutionId: null,
    service: null,
    magneticReference: null,
    aziType: null,
    msa: null
  };

  constructor(
    private fb: UntypedFormBuilder,
    private _runservice: RunService,
    public _internalUserCommonService: InternalUserCommonService,
    private _dynamicService: DynamicQCService,
    private _notification: NzNotificationService
  ) {
    this.selectedSolution = this._internalUserCommonService.selectedSolution;
    if (this.selectedSolution) {
      this.certaintyResult = this.selectedSolution.CertainityValue;
    }
  }

  ngOnInit(): void {
    this.selectedSolution = this.selectedSolution || new Solution();
    this.dynamicQCLimitsPropertiesForm = this.initDynamicQCLimitsProperties();
    this.dynamicQCLimitsPropertiesForm.controls['Sigma'].valueChanges.pipe(takeUntil(this.destroy$)).subscribe(value => {
        if (value !== null && value !== undefined && value !== '' && !this.isUpdatingFromService) {
          const numericValue = typeof value === 'string' ? parseFloat(value) : value;
          if (!isNaN(numericValue) && this._internalUserCommonService.selectedSolution) {
            // Update the solution in the service's run array to ensure proper isolation by run number
            const currentRun = this._internalUserCommonService.selectedRun;
            if (currentRun && currentRun.Solutions) {
              const solutionIndex = currentRun.Solutions.findIndex(
                s => s.Id === this._internalUserCommonService.selectedSolution.Id
              );
              if (solutionIndex !== -1) {
                currentRun.Solutions[solutionIndex].Sigma = numericValue;
              }
            }
            this._internalUserCommonService.selectedSolution.Sigma = numericValue;
            this.calculateCertaintyValueFromSigmaValue();
          }
        }
    });
    this._internalUserCommonService.isSolutionUpdated.pipe(takeUntil(this.destroy$)).subscribe(data => {
      // Just refresh UI to reflect the changes
      
      // Save current sigma value before switching solutions
      if (this.selectedSolution) {
        const currentSigma = this.dynamicQCLimitsPropertiesForm.controls['Sigma'].value;
        if (currentSigma !== null && currentSigma !== undefined && currentSigma !== '') {
          const numericValue = parseFloat(currentSigma);
          if (!isNaN(numericValue)) {
            this.selectedSolution.Sigma = numericValue;
          }
        }
      }
      
      this.selectedSolution = this._internalUserCommonService.selectedSolution;
      
      if (!this.selectedSolution || !this.selectedSolution.Id) {
        this.isUpdatingFromService = true;
        this.updateFormValues();
        this.isUpdatingFromService = false;
        this.dynamicQCLimitsPropertiesForm.disable();
      } else {
        this.isUpdatingFromService = true;
        this.updateFormValues();
        this.isUpdatingFromService = false;
        this.updateFormState();
      }
    });
    this._internalUserCommonService.isRunNumberUpdated.pipe(takeUntil(this.destroy$)).subscribe(data => {
      this.selectedSolution = this._internalUserCommonService.selectedSolution;
      this.dynamicQCLimitsPropertiesForm = this.initDynamicQCLimitsProperties();
      
      if (!this.selectedSolution || !this.selectedSolution.Id) {
        this.isUpdatingFromService = true;
        this.updateFormValues();
        this.isUpdatingFromService = false;
        this.dynamicQCLimitsPropertiesForm.disable();
      } else {
        // Don't recreate the form, just update the values
        this.isUpdatingFromService = true;
        this.updateFormValues();
        this.updateSigmaDefaultValues();
        this.isUpdatingFromService = false;
        this.updateFormState();
      }
    });
    
    if (this.selectedSolution) {
      this.updateFormState();
      this.calculateCertaintyValueFromSigmaValue();
      this.updateSigmaDefaultValues();
      this.syncAziTypeWithService();
    }
  }



  public azimuthTypeOptions = [
    { name: 'Short Collar', value: MxSAzimuthTypeEnum.ShortCollar },
    { name: 'Long Collar', value: MxSAzimuthTypeEnum.LongCollar },
  ];


  public get dynamicAzimuthTypeOptions() {
    return this.azimuthTypeOptions;
  }

  /**
   * AziType is enabled ONLY in Advanced and User Defined modes
   * INDEPENDENT of whether service includes Cazandra (per WPF)
   */
  public get isAziTypeEnabled(): boolean {
    if (!this.selectedSolution) {
      return true;
    }
    return this.selectedSolution.Mode === MxSDynamicQCModes.AdvancedMode ||
           this.selectedSolution.Mode === MxSDynamicQCModes.UserDefinedMode;
  }

  public initDynamicQCLimitsProperties() {
    return this.fb.group({
      // Mode: [this.selectedSolution?.Mode],
      // MagneticReference: [this.selectedSolution?.MagneticReference],
      // AziType: [this.selectedSolution?.AziType],
      // MSA: [this.selectedSolution?.MSA],
      // IPMToolCode: [this.selectedSolution?.IPMToolCode],
      // Sigma: [this.selectedSolution?.Sigma],
      // DGxyz: [this.selectedSolution?.DGxyz],
      // DBxyz: [this.selectedSolution?.DBxyz?.toFixed(3)],
      // DBzMod: [this.selectedSolution?.DBzMod?.toFixed(3)],
      // DDipe: [this.selectedSolution?.DDipe?.toFixed(3)],
      // DBe: [this.selectedSolution?.DBe?.toFixed(3)],
      // DEC: [this.selectedSolution?.DEC?.toFixed(3)],
      // DBH: [this.selectedSolution?.DBH?.toFixed(3)],
      // DBNoise: [this.selectedSolution?.DBNoise?.toFixed(3)],
      // DDipNoise: [this.selectedSolution?.DDipNoise?.toFixed(3)],
      // Sxy: [this.selectedSolution?.Sxy?.toFixed(3)],

      Mode: [this.isRunNumberValid() ? this.selectedSolution?.Mode : ''],
      MagneticReference: [this.isRunNumberValid() ? this.selectedSolution?.MagneticReference : ''],
      AziType: [this.isRunNumberValid() ? this.selectedSolution?.AziType : ''],
      MSA: [this.isRunNumberValid() ? this.selectedSolution?.MSA : ''],
      IPMToolCode: [this.isRunNumberValid() ? this.selectedSolution?.IPMToolCode : ''],
      Sigma: [this.isRunNumberValid() && this.selectedSolution?.Sigma ? this.selectedSolution.Sigma.toFixed(2) : ''],
      DGxyz: [this.isRunNumberValid() ? this.selectedSolution?.DGxyz?.toFixed(4) : ''],
      DBxyz: [this.isRunNumberValid() ? this.selectedSolution?.DBxyz?.toFixed(3) : ''],
      DBzMod: [this.isRunNumberValid() ? this.selectedSolution?.DBzMod?.toFixed(3) : ''],
      DDipe: [this.isRunNumberValid() ? this.selectedSolution?.DDipe?.toFixed(3) : ''],
      DBe: [this.isRunNumberValid() ? this.selectedSolution?.DBe?.toFixed(3) : ''],
      DEC: [this.isRunNumberValid() ? this.selectedSolution?.DEC?.toFixed(3) : ''],
      DBH: [this.isRunNumberValid() ? this.selectedSolution?.DBH?.toFixed(3) : ''],
      DBNoise: [this.isRunNumberValid() ? this.selectedSolution?.DBNoise?.toFixed(3) : ''],
      DDipNoise: [this.isRunNumberValid() ? this.selectedSolution?.DDipNoise?.toFixed(3) : ''],
      Sxy: [this.isRunNumberValid() ? this.selectedSolution?.Sxy?.toFixed(3) : ''],
    });
  }

  async loadDynamicQCValuesForUserDefinedMode() {
   
    // Ensure we have the correct selected solution reference
    //this.selectedSolution = this._internalUserCommonService.selectedSolution;
   
    
    this.selectedSolution.Mode = this.dynamicQCLimitsPropertiesForm.controls['Mode'].value;
    if (this.selectedSolution.Mode === MxSDynamicQCModes.BasicMode) {
       this.updateFormState();
      await this.getDynamicQCParameters();
    } else if (this.selectedSolution.Mode === MxSDynamicQCModes.AdvancedMode) {
       this.updateFormState();
      await this.getDynamicQCParameters();
    }
    this.updateFormState();
    
    // Mark well as modified
    
  }

  loadDefaultDynamicQCValueFromSolutionProperties() {
    this.selectedSolution = this._runservice.loadDefaultDynamicQCValueFromSolutionProperties(
      this.selectedSolution
    );
    this.isUpdatingFromService = true;
    this.dynamicQCLimitsPropertiesForm.controls['MagneticReference'].setValue(
      this.selectedSolution.MagneticReference
    );
    this.dynamicQCLimitsPropertiesForm.controls['AziType'].setValue(this.selectedSolution.AziType);
    this.dynamicQCLimitsPropertiesForm.controls['MSA'].setValue(this.selectedSolution.MSA);
    this.isUpdatingFromService = false;
  }

  calculateCertainityValueFromSigmaValue() { }

  saveDynamicQCParameters() {
    this.saveJsonToFile(this.createDynamicQCInputParameters(), 'New');
    this.enableOrDisabledynamicQCLimitsControls();
  }

  isRunNumberValid(): boolean {
    return this._internalUserCommonService.selectedWellDataForInternalUser?.Runs?.length > 0;
  }

  private saveJsonToFile(data: any, fileName: string) {
    const jsonBlob = new Blob([JSON.stringify(data)], { type: 'application/json' });
    const downloadLink = document.createElement('a');
    downloadLink.href = window.URL.createObjectURL(jsonBlob);
    downloadLink.download = fileName || 'dynamicQCParameters.json';

    this._notification.success(
      '',
      `${fileName ? fileName : 'download.json'} Downloaded Successfully`,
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

  createDynamicQCInputParameters(): DynamicQCInputParameters {
    let dynamicQCInputParameters = new DynamicQCInputParameters();
    dynamicQCInputParameters.Sigma = this.selectedSolution.Sigma;
    dynamicQCInputParameters.AziType = this.selectedSolution.AziType;
    dynamicQCInputParameters.MSA = this.selectedSolution.MSA;
    dynamicQCInputParameters.DBxyz = this.selectedSolution.DBxyz;
    dynamicQCInputParameters.DGxyz = this.selectedSolution.DGxyz;
    dynamicQCInputParameters.DBzMod = this.selectedSolution.DBzMod;
    dynamicQCInputParameters.DDipe = this.selectedSolution.DDipe;
    dynamicQCInputParameters.DBe = this.selectedSolution.DBe;
    dynamicQCInputParameters.DEC = this.selectedSolution.DEC;
    dynamicQCInputParameters.DBH = this.selectedSolution.DBH;
    dynamicQCInputParameters.DBNoise = this.selectedSolution.DBNoise;
    dynamicQCInputParameters.DDipNoise = this.selectedSolution.DDipNoise;
    dynamicQCInputParameters.Sxy = this.selectedSolution.Sxy;
    dynamicQCInputParameters.MagneticReference = this.selectedSolution.MagneticReference;
    dynamicQCInputParameters.IPMToolCode = this.selectedSolution.IPMToolCode;

    return dynamicQCInputParameters;
  }

  public loadDynamicQCParameters(event: any) {
    const fileInput = event.target;
    if (!fileInput.value) return;
    const validExts = ['.json', '.JSON'];
    const fileExt = fileInput.value.substring(fileInput.value.lastIndexOf('.'));
    if (!validExts.includes(fileExt)) {
      this._notification.error('', 'Invalid File Type, Only .json File is allowed.', {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 2000,
      });
      fileInput.value = '';
      return;
    }
    const file = fileInput.files[0];
    const reader = new FileReader();
    reader.onload = () => {
      try {
        const fileContent = reader.result as string;
        const jsonObj: DynamicQCInputParameters = JSON.parse(fileContent);

        this.selectedSolution.AziType = jsonObj.AziType;
        this.selectedSolution.MSA = jsonObj.MSA;
        this.selectedSolution.MagneticReference = jsonObj.MagneticReference;
        this.selectedSolution.Sigma = jsonObj.Sigma;
        this.selectedSolution.IPMToolCode = jsonObj.IPMToolCode;

        const numberFields = [
          'DBe',
          'DBH',
          'DBNoise',
          'DBxyz',
          'DBzMod',
          'DDipe',
          'DDipNoise',
          'DEC',
          'DGxyz',
          'Sxy',
        ];
        numberFields.forEach(field => {
          const value = parseFloat(jsonObj[field]);
          const formattedValue = isNaN(value) ? '0.000' : value.toFixed(3);
          this.selectedSolution[field] = parseFloat(formattedValue);
          if (this.dynamicQCLimitsPropertiesForm.controls[field]) {
            this.dynamicQCLimitsPropertiesForm.controls[field].setValue(formattedValue);
          }
        });
        if (this.dynamicQCLimitsPropertiesForm.controls['Sigma']) {
          this.dynamicQCLimitsPropertiesForm.controls['Sigma'].setValue(
            this.selectedSolution.Sigma
          );
        }

        // Update form state after loading parameters to ensure correct enable/disable states
        this.enableOrDisabledynamicQCLimitsControls();
      } catch (error) {
        this._notification.error('', 'Invalid JSON file.', {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
      }
    };
    reader.readAsText(file);
  }

  public reset(event) {
    event.target.value = '';
  }

  public checkFileExist(e) {
    if (e.target.value == '' && this.previouslySelFile != '') {
      e.target.setAttribute('title', this.previouslySelFile);
    }
  }

  calculateCertaintyValueFromSigmaValue() {
    try {
      const sigma = this.dynamicQCLimitsPropertiesForm?.controls['Sigma']?.value;

      if (sigma === null || sigma === undefined || isNaN(sigma)) {
        this.certaintyResult = 0;
        return;
      }
      if (sigma > 4) {
        this.certaintyResult = 99.99;
      } else {
        const sigmaSquared = Math.pow(sigma, 2);
        const cdfValue = this.chiSquaredCDF(sigmaSquared, 1);
        this.certaintyResult = Math.round(cdfValue * 100 * 100) / 100; // Round to 2 decimal places
      }

      if (this.selectedSolution) {
        this.selectedSolution.CertainityValue = this.certaintyResult;
      }
    } catch (error) {
      console.error('Error calculating certainty value:', error);
      this.certaintyResult = 0;
    }
  }


  private chiSquaredCDF(x: number, k: number): number {
    if (x <= 0) return 0;
    if (k !== 1) {
      console.warn('chiSquaredCDF: Only k=1 is implemented');
      return 0;
    }

    const sqrtHalfX = Math.sqrt(x / 2);
    return this.erf(sqrtHalfX);
  }

  private erf(x: number): number {
    const a1 = 0.254829592;
    const a2 = -0.284496736;
    const a3 = 1.421413741;
    const a4 = -1.453152027;
    const a5 = 1.061405429;
    const p = 0.3275911;

    const sign = x < 0 ? -1 : 1;
    x = Math.abs(x);

    const t = 1.0 / (1.0 + p * x);
    const y = 1.0 - (((((a5 * t + a4) * t) + a3) * t + a2) * t + a1) * t * Math.exp(-x * x);

    return sign * y;
  }

  async getDynamicQCParameters() {
    // Store the solution ID at the time of the request to detect race conditions
    const requestSolutionId = this.selectedSolution?.Id;
    
    let dynamicQCParameters = await this._dynamicService.getDynamicQCParameters(
      this.selectedSolution.MagneticReference,
      this.selectedSolution.AziType,
      this.selectedSolution.MSA
    );
    
    // Check if the solution changed while we were fetching defaults
    if (this.selectedSolution?.Id !== requestSolutionId) {
      return; // Discard the fetched defaults
    }
    
    this.selectedSolution.IPMToolCode = dynamicQCParameters.IPMToolCode;
    this.selectedSolution.DGxyz = dynamicQCParameters.DGxyz;
    this.selectedSolution.DBxyz = dynamicQCParameters.DBxyz;
    this.selectedSolution.DBzMod = dynamicQCParameters.DBzMod;
    this.selectedSolution.DEC = dynamicQCParameters.DEC;
    this.selectedSolution.DBH = dynamicQCParameters.DBH;
    this.selectedSolution.DDipe = dynamicQCParameters.DDipe;
    this.selectedSolution.DBe = dynamicQCParameters.DBe;
    this.selectedSolution.Sxy = dynamicQCParameters.Sxy;
    this.selectedSolution.DBNoise = dynamicQCParameters.DBNoise;
    this.selectedSolution.DDipNoise = dynamicQCParameters.DDipNoise;

    this.selectedSolution.Sigma = this.dynamicQCLimitsPropertiesForm.controls['Sigma'].value;
    this.isUpdatingFromService = true;
    this.updateFormValues();
    this.isUpdatingFromService = false;
  }

  enableOrDisabledynamicQCLimitsControls() {
    // NOTE: AziType enable/disable is INDEPENDENT of Cazandra service
    // It depends ONLY on the Dynamic QC Mode (per WPF implementation)
    
    if (this.selectedSolution.Mode === MxSDynamicQCModes.UserDefinedMode) {
      // UserDefinedMode: Enable AziType and other values, disable MSA and MagneticReference
      this.dynamicQCLimitsPropertiesForm.get('AziType').enable(); // ✅ ENABLED
      this.dynamicQCLimitsPropertiesForm.get('Sigma').enable();
      this.dynamicQCLimitsPropertiesForm.get('DGxyz').enable();
      this.dynamicQCLimitsPropertiesForm.get('DBxyz').enable();
      this.dynamicQCLimitsPropertiesForm.get('DBzMod').enable();
      this.dynamicQCLimitsPropertiesForm.get('DDipe').enable();
      this.dynamicQCLimitsPropertiesForm.get('DBe').enable();
      this.dynamicQCLimitsPropertiesForm.get('DEC').enable();
      this.dynamicQCLimitsPropertiesForm.get('DBH').enable();
      this.dynamicQCLimitsPropertiesForm.get('DBNoise').enable();
      this.dynamicQCLimitsPropertiesForm.get('DDipNoise').enable();
      this.dynamicQCLimitsPropertiesForm.get('Sxy').enable();

      this.dynamicQCLimitsPropertiesForm.get('MagneticReference').disable();
      this.dynamicQCLimitsPropertiesForm.get('IPMToolCode').disable();
      this.dynamicQCLimitsPropertiesForm.get('MSA').disable();
    } else if (this.selectedSolution.Mode === MxSDynamicQCModes.BasicMode) {
      // BasicMode: Enable MSA only, disable AziType and MagneticReference
      this.dynamicQCLimitsPropertiesForm.get('MSA').enable();
      this.dynamicQCLimitsPropertiesForm.get('MagneticReference').disable();
      this.dynamicQCLimitsPropertiesForm.get('AziType').disable(); // ❌ DISABLED
      this.dynamicQCLimitsPropertiesForm.get('IPMToolCode').disable();
      this.dynamicQCLimitsPropertiesForm.get('Sigma').enable();
      this.dynamicQCLimitsPropertiesForm.get('DGxyz').disable();
      this.dynamicQCLimitsPropertiesForm.get('DBxyz').disable();
      this.dynamicQCLimitsPropertiesForm.get('DBzMod').disable();
      this.dynamicQCLimitsPropertiesForm.get('DDipe').disable();
      this.dynamicQCLimitsPropertiesForm.get('DBe').disable();
      this.dynamicQCLimitsPropertiesForm.get('DEC').disable();
      this.dynamicQCLimitsPropertiesForm.get('DBH').disable();
      this.dynamicQCLimitsPropertiesForm.get('DBNoise').disable();
      this.dynamicQCLimitsPropertiesForm.get('DDipNoise').disable();
      this.dynamicQCLimitsPropertiesForm.get('Sxy').disable();
    } else if (this.selectedSolution.Mode === MxSDynamicQCModes.AdvancedMode) {
      // AdvancedMode: Enable MSA, MagneticReference, and AziType
      this.dynamicQCLimitsPropertiesForm.get('MSA').enable();
      this.dynamicQCLimitsPropertiesForm.get('MagneticReference').enable();
      this.dynamicQCLimitsPropertiesForm.get('AziType').enable(); // ✅ ENABLED
      this.dynamicQCLimitsPropertiesForm.get('IPMToolCode').disable();
      this.dynamicQCLimitsPropertiesForm.get('Sigma').enable();
      this.dynamicQCLimitsPropertiesForm.get('DGxyz').disable();
      this.dynamicQCLimitsPropertiesForm.get('DBxyz').disable();
      this.dynamicQCLimitsPropertiesForm.get('DBzMod').disable();
      this.dynamicQCLimitsPropertiesForm.get('DDipe').disable();
      this.dynamicQCLimitsPropertiesForm.get('DBe').disable();
      this.dynamicQCLimitsPropertiesForm.get('DEC').disable();
      this.dynamicQCLimitsPropertiesForm.get('DBH').disable();
      this.dynamicQCLimitsPropertiesForm.get('DBNoise').disable();
      this.dynamicQCLimitsPropertiesForm.get('DDipNoise').disable();
      this.dynamicQCLimitsPropertiesForm.get('Sxy').disable();
    }
  }

  /**
   * Initialize AziType with default value if not set
   * Note: AziType enable/disable is controlled ONLY by Dynamic QC Mode (in enableOrDisabledynamicQCLimitsControls)
   * It is INDEPENDENT of whether the service includes Cazandra
   */
  private syncAziTypeWithService(): void {
    if (!this.selectedSolution) return;
    
    // Default to ShortCollar if not already set (for all services)
    if (this.selectedSolution.AziType === undefined || 
        this.selectedSolution.AziType === null ||
        this.selectedSolution.AziType === MxSAzimuthTypeEnum.NA) {
      this.selectedSolution.AziType = MxSAzimuthTypeEnum.ShortCollar;
      this.isUpdatingFromService = true;
      this.dynamicQCLimitsPropertiesForm.get('AziType')?.setValue(
        MxSAzimuthTypeEnum.ShortCollar, 
        { emitEvent: false }
      );
      this.isUpdatingFromService = false;
    }
  }

  updateFormValue(formControlName: string) {
    this.selectedSolution[formControlName] =
      this.dynamicQCLimitsPropertiesForm.controls[formControlName].value;

    // if (formControlName === 'AziType') {
    //   this.selectedSolution.SolutionType = this.selectedSolution.AziType as any;
    // }

    this._internalUserCommonService.wellModifiedStatus(this._internalUserCommonService.selectedWellDataForInternalUser.Id, true)
  }

  onModeChange() {
    this.loadDynamicQCValuesForUserDefinedMode();
    if (!this.isUpdatingFromService) {  
      this._internalUserCommonService.wellModifiedStatus(
        this._internalUserCommonService.selectedWellDataForInternalUser.Id,
        true
      );
    }
  }

  wellModifyStatus(event: any) {
    // Always mark well as modified
    this._internalUserCommonService.wellModifiedStatus(
      this._internalUserCommonService.selectedWellDataForInternalUser.Id,
      true
    );
  }

  async updateFormValueOnChanges(formControlName: string) {
    if (this.isUpdatingFromService) {
      return;
    }
    const msaControl = this.dynamicQCLimitsPropertiesForm.controls['MSA'];
    const aziTypeControl = this.dynamicQCLimitsPropertiesForm.controls['AziType'];
    this.selectedSolution[formControlName] =
      this.dynamicQCLimitsPropertiesForm.controls[formControlName].value;

    // if (formControlName === 'AziType') {
    //   this.selectedSolution.SolutionType = this.selectedSolution.AziType as any;
    // }

    // WPF behavior: When MSA changes, update AziType accordingly
    // MSA = No → Short Collar, MSA = Yes → Long Collar
    if (formControlName === 'MSA') {
      const newAziType = this.selectedSolution.MSA === MxSMSA.Yes 
        ? MxSAzimuthTypeEnum.LongCollar 
        : MxSAzimuthTypeEnum.ShortCollar;
      this.selectedSolution.AziType = newAziType;
      this.isUpdatingFromService = true;
      aziTypeControl.setValue(newAziType);
      this.isUpdatingFromService = false;
    }

    if (
      formControlName === 'MagneticReference' ||
      formControlName === 'MSA' ||
      formControlName === 'AziType'
    ) {
      // WPF behavior: ALWAYS call LoadDefaultDynamicQCValueFromSolutionProperties() 
      // when MagneticReference/MSA/AziType changes - NO Mode check
      // This matches WPF PropertyChanged handler exactly
      this.isUpdatingFromService = true;
      await this.getDynamicQCParameters();
      this.isUpdatingFromService = false;

      // Update previousSolutionState after manual changes to prevent false change detection
      // This ensures that when save triggers isSolutionUpdated, we don't think these values "changed"
      this.updatePreviousSolutionState();

      this._internalUserCommonService.wellModifiedStatus(
        this._internalUserCommonService.selectedWellDataForInternalUser.Id,
        true
      );
    }
  }

  updateFormValues() {
    // If no solution exists, clear all form values
    if (!this.selectedSolution || !this.selectedSolution.Id) {
      this.dynamicQCLimitsPropertiesForm.controls['Mode'].setValue('', { emitEvent: false });
      this.dynamicQCLimitsPropertiesForm.controls['MagneticReference'].setValue('', { emitEvent: false });
      this.dynamicQCLimitsPropertiesForm.controls['AziType'].setValue('', { emitEvent: false });
      this.dynamicQCLimitsPropertiesForm.controls['MSA'].setValue('', { emitEvent: false });
      this.dynamicQCLimitsPropertiesForm.controls['IPMToolCode'].setValue('', { emitEvent: false });
      this.dynamicQCLimitsPropertiesForm.controls['Sigma'].setValue('', { emitEvent: false });
      this.dynamicQCLimitsPropertiesForm.controls['DGxyz'].setValue('', { emitEvent: false });
      this.dynamicQCLimitsPropertiesForm.controls['DBxyz'].setValue('', { emitEvent: false });
      this.dynamicQCLimitsPropertiesForm.controls['DBzMod'].setValue('', { emitEvent: false });
      this.dynamicQCLimitsPropertiesForm.controls['DDipe'].setValue('', { emitEvent: false });
      this.dynamicQCLimitsPropertiesForm.controls['DBe'].setValue('', { emitEvent: false });
      this.dynamicQCLimitsPropertiesForm.controls['DEC'].setValue('', { emitEvent: false });
      this.dynamicQCLimitsPropertiesForm.controls['DBH'].setValue('', { emitEvent: false });
      this.dynamicQCLimitsPropertiesForm.controls['DBNoise'].setValue('', { emitEvent: false });
      this.dynamicQCLimitsPropertiesForm.controls['DDipNoise'].setValue('', { emitEvent: false });
      this.dynamicQCLimitsPropertiesForm.controls['Sxy'].setValue('', { emitEvent: false });
      return;
    }

    this.dynamicQCLimitsPropertiesForm.controls['Mode'].setValue(
      this.selectedSolution.Mode
    );
    this.dynamicQCLimitsPropertiesForm.controls['MagneticReference'].setValue(
      this.selectedSolution.MagneticReference
    );
    this.dynamicQCLimitsPropertiesForm.controls['AziType'].setValue(this.selectedSolution.AziType);
    this.dynamicQCLimitsPropertiesForm.controls['MSA'].setValue(this.selectedSolution.MSA);
    this.dynamicQCLimitsPropertiesForm.controls['IPMToolCode'].setValue(
      this.selectedSolution.IPMToolCode
    );
    // Update Sigma value from selectedSolution
    if (this.selectedSolution.Sigma !== null && this.selectedSolution.Sigma !== undefined) {
      const numericValue = parseFloat(this.selectedSolution.Sigma.toString());
      
      this.dynamicQCLimitsPropertiesForm.controls['Sigma'].setValue(
        numericValue.toFixed(2), { emitEvent: false }
      );
    }
    this.dynamicQCLimitsPropertiesForm.controls['DGxyz'].setValue(
      this.selectedSolution.DGxyz != null ? this.selectedSolution.DGxyz.toFixed(4) : ''
    );
    this.dynamicQCLimitsPropertiesForm.controls['DBxyz'].setValue(
      this.selectedSolution.DBxyz != null ? this.selectedSolution.DBxyz.toFixed(3) : ''
    );
    this.dynamicQCLimitsPropertiesForm.controls['DBzMod'].setValue(
      this.selectedSolution.DBzMod != null ? this.selectedSolution.DBzMod.toFixed(3) : ''
    );
    this.dynamicQCLimitsPropertiesForm.controls['DDipe'].setValue(
      this.selectedSolution.DDipe != null ? this.selectedSolution.DDipe.toFixed(3) : ''
    );
    this.dynamicQCLimitsPropertiesForm.controls['DBe'].setValue(
      this.selectedSolution.DBe != null ? this.selectedSolution.DBe.toFixed(3) : ''
    );
    this.dynamicQCLimitsPropertiesForm.controls['DEC'].setValue(
      this.selectedSolution.DEC != null ? this.selectedSolution.DEC.toFixed(3) : ''
    );
    this.dynamicQCLimitsPropertiesForm.controls['DBH'].setValue(
      this.selectedSolution.DBH != null ? this.selectedSolution.DBH.toFixed(3) : ''
    );
    this.dynamicQCLimitsPropertiesForm.controls['DBNoise'].setValue(
      this.selectedSolution.DBNoise != null ? this.selectedSolution.DBNoise.toFixed(3) : ''
    );
    this.dynamicQCLimitsPropertiesForm.controls['DDipNoise'].setValue(
      this.selectedSolution.DDipNoise != null ? this.selectedSolution.DDipNoise.toFixed(3) : ''
    );
    this.dynamicQCLimitsPropertiesForm.controls['Sxy'].setValue(
      this.selectedSolution.Sxy != null ? this.selectedSolution.Sxy.toFixed(3) : ''
    );
    
    // Only restore CertainityValue if it's > 0 (was previously calculated)
    // If it's 0, recalculate from Sigma
    if (this.selectedSolution.CertainityValue && this.selectedSolution.CertainityValue > 0) {
      this.certaintyResult = this.selectedSolution.CertainityValue;
    } else {
      this.calculateCertaintyValueFromSigmaValue();
    }
  }

  updateFormState() {
    if (!this.selectedSolution || !this.selectedSolution.Id) {
      this.dynamicQCLimitsPropertiesForm.disable();
      this.isDynamicQCDisabled = true;
      return;
    }

    const isWellPropertiesLocked = this._internalUserCommonService.isWellPropertiesLocked();

    if (isWellPropertiesLocked) {
      this.dynamicQCLimitsPropertiesForm.disable();
      this.isDynamicQCDisabled = true;
    } else if (this.selectedSolution.QCType === MxSQCType.Static) {
      this.dynamicQCLimitsPropertiesForm.disable();
      this.isDynamicQCDisabled = true;
    } else {
      this.isDynamicQCDisabled = false;
      this.dynamicQCLimitsPropertiesForm.get('Mode')?.enable();
      this.enableOrDisabledynamicQCLimitsControls();
      this.syncAziTypeWithService(); // Ensure AziType is synced
    }
  }

  private updateSigmaDefaultValues(): void {
    const solution = this._internalUserCommonService.selectedSolution;
    if (solution?.Sigma !== null && solution?.Sigma !== undefined) {
      const formattedSigma = solution.Sigma.toFixed(2);
      this.dynamicQCLimitsPropertiesForm.controls['Sigma'].setValue(formattedSigma, { emitEvent: false });
      this.certaintyResult = solution.CertainityValue;
    }
  }

  get isSigmaDropdownDisabled(): boolean {
    return this._internalUserCommonService.isWellPropertiesLocked() || 
           this.dynamicQCLimitsPropertiesForm?.controls['Sigma']?.disabled || false;
  }

  setSigmaValue(value: number) {
    if (value !== null && value !== undefined && this._internalUserCommonService.selectedSolution) {
      const formattedValue = value.toFixed(2);
      this.isUpdatingFromService = true;
      this.dynamicQCLimitsPropertiesForm.controls['Sigma'].setValue(formattedValue, { emitEvent: false });
      this.isUpdatingFromService = false;
      this._internalUserCommonService.selectedSolution.Sigma = value;
      this.calculateCertaintyValueFromSigmaValue();
      this.wellModifyStatus(null);
    }
  }

  onSigmaInput(event: any) {
    this.wellModifyStatus(event);
  }

  formatSigmaValue() {
    const value = this.dynamicQCLimitsPropertiesForm.controls['Sigma'].value;
    if (value !== null && value !== undefined && value !== '' && this._internalUserCommonService.selectedSolution) {
      const numericValue = parseFloat(value);
      if (!isNaN(numericValue)) {
        const formattedValue = numericValue.toFixed(2);
        this._internalUserCommonService.selectedSolution.Sigma = numericValue;
       
        this.dynamicQCLimitsPropertiesForm.controls['Sigma'].setValue(formattedValue, { emitEvent: false });
        this.calculateCertaintyValueFromSigmaValue();
      }
    }
  }

  /**
   * Detect if critical properties changed that require parameter refetch.
   * Matches WPF behavior: Service and MagneticReference/AziType/MSA changes trigger LoadDefaultDynamicQCValueFromSolutionProperties()
   * This happens REGARDLESS of Mode (even in UserDefined mode, per WPF specification)
   */
  private detectCriticalPropertyChanges(): boolean {
    if (!this.selectedSolution) return false;
    
    const currentSolutionId = this.selectedSolution.Id?.toString() || null;
    const currentService = this.selectedSolution.Service;
    const currentMagRef = this.selectedSolution.MagneticReference;
    const currentAziType = this.selectedSolution.AziType;
    const currentMsa = this.selectedSolution.MSA;
    
    // If solution changed (different ID), update state but don't refetch
    // (user just switched to a different solution)
    if (this.previousSolutionState.solutionId !== currentSolutionId) {
      return false;
    }
    
    // If same solution but Service changed → refetch (matches WPF: Service PropertyChanged triggers reload)
    if (this.previousSolutionState.service !== null && 
        this.previousSolutionState.service !== currentService) {
      return true;
    }
    
    // If MagneticReference/AziType/MSA changed → refetch
    // (These are set by loadDynamicQCValuesFromSolutionService when Service/SolutionType changes)
    if (this.previousSolutionState.magneticReference !== null && 
        this.previousSolutionState.magneticReference !== currentMagRef) {
      return true;
    }
    
    if (this.previousSolutionState.aziType !== null && 
        this.previousSolutionState.aziType !== currentAziType) {
      return true;
    }
    
    if (this.previousSolutionState.msa !== null && 
        this.previousSolutionState.msa !== currentMsa) {
      return true;
    }
    
    return false;
  }

  /**
   * Update tracked state after processing solution changes
   */
  private updatePreviousSolutionState(): void {
    if (!this.selectedSolution) {
      this.previousSolutionState = {
        solutionId: null,
        service: null,
        magneticReference: null,
        aziType: null,
        msa: null
      };
      return;
    }
    
    this.previousSolutionState = {
      solutionId: this.selectedSolution.Id?.toString() || null,
      service: this.selectedSolution.Service,
      magneticReference: this.selectedSolution.MagneticReference,
      aziType: this.selectedSolution.AziType,
      msa: this.selectedSolution.MSA
    };
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
