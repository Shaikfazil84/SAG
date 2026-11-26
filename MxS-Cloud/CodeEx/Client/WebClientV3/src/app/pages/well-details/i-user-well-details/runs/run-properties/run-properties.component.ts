import { CommonModule } from '@angular/common';
import { Component, OnInit, OnDestroy, HostListener, DoCheck } from '@angular/core';
import { FormGroup, FormsModule, ReactiveFormsModule, UntypedFormBuilder, UntypedFormGroup, Validators } from '@angular/forms';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzDatePickerModule } from 'ng-zorro-antd/date-picker';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzToolTipModule } from 'ng-zorro-antd/tooltip';
import { MxSConstant } from 'src/app/constants/MxSConstant';
import { MxSUnitSystemEnum } from 'src/app/enums/MxSUnitSystemEnum';
import { MxSFormatType } from 'src/app/enums/MxSFormatTypeEnum';
import { MxSPrimaryOrSecondary } from 'src/app/enums/MxSPrimaryOrSecondary';
import { MxSSagCorrectionLevel } from 'src/app/enums/MxSSagCorrectionLevel';
import { MxSToolTypeOptions } from 'src/app/enums/MxSToolTypeOptions';
import { Run } from 'src/app/models/Runs';
import { Well } from 'src/app/models/Well';
import { IfsSession } from 'src/app/models/Ifs/IfsModels';
import { AlphabeticalSortPipe } from 'src/app/pipes/aplabatic-sort.pipe';
import { EnumKeyValueListPipe } from 'src/app/pipes/enum-key-value.pipe';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { CommunicationService } from 'src/app/services/communication.service';
import { RunService } from 'src/app/services/run.service';
import { UnitsHandlingService } from 'src/app/services/units-handling.service';
import { Subscription, Subject, take, forkJoin } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import { getUTCNow } from 'src/app/utilities/formatHelper';
import { IfsLoaderService } from 'src/app/services/ifs-loader.service';

@Component({
  selector: 'app-run-properties',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, NzFormModule, NzInputModule, NzSelectModule, EnumKeyValueListPipe, NzCheckboxModule, NzButtonModule, FormsModule, NzDatePickerModule, AlphabeticalSortPipe, NzToolTipModule],
  providers: [RunService],
  templateUrl: './run-properties.component.html',
  styleUrls: ['./run-properties.component.less']
})

export class RunPropertiesComponent implements OnInit, OnDestroy, DoCheck {
  public sagCorrectionLevelOptions = MxSSagCorrectionLevel;
  public primaryOrSecondaryOptions = MxSPrimaryOrSecondary;
  public toolTypeOptions = MxSToolTypeOptions;
  public runPropertiesForm: UntypedFormGroup;
  public selectedWell: Well;
  public selectedRun: Run;
  public originalRun: any = {}; 
  public previousValues: { [key: string]: any } = {};

  private isCallFromService = false;
  private subscriptions: Subscription = new Subscription();
  private destroy$ = new Subject<void>();
  private lastShowEnd: boolean = null;
  private previousWellId: string = null;
  private previousRunId: string = null;

  // Performance optimizations - cache frequently accessed values
  private cachedDecimalFormat: string | null = null;
  private cachedUnitSystem: number | null = null;

  // Type safety - define depth fields interface
  private readonly DEPTH_FIELDS = ['StartDepth', 'EndDepth', 'NonMagAboveSensor', 'NonMagBelowSensor', 'DistanceToBit'] as const;
  private readonly FORM_CONTROL_FIELDS = [
    'ShowEnd', 'RunNumber', 'SerialNumber','EndDepth', 'ToolType', 'PrimaryOrSecondary',
    'SagCorrectionLevel', 'StartTime', 'EndTime', 'StartDepth',
    'NonMagAboveSensor', 'NonMagBelowSensor', 'DistanceToBit', 'ToolfaceOffset',
    'InclinationTolerance', 'AzimuthLongCollarTolerance', 'Comments', 'IsPending'
  ] as const;

  // IFS Config
  public ifsSessionConfig: IfsSession | null = null;
  public isLoadingIfsConfig = false;
  public ifsConfigForm: UntypedFormGroup;
  public ifsConfigDirty = false;

  constructor(private fb: UntypedFormBuilder, private _runService: RunService, public _internalUserCommonService: InternalUserCommonService, private _unitsHandlingService: UnitsHandlingService, private _communicationService: CommunicationService, private _ifsLoaderService: IfsLoaderService) {
    this.selectedWell = this._internalUserCommonService.selectedWellDataForInternalUser;
    this.selectedRun = this._internalUserCommonService.selectedRun;
    this.runPropertiesForm = this.defaultRunForm();
    this.ifsConfigForm = this.fb.group({
      IncDiffLimit:   [null, [Validators.required, Validators.min(0.001)]],
      DepthIncrement: [null, [Validators.required, Validators.min(0), Validators.max(this.maxDepthLimit)]],
      MinNMeas:       [null, [Validators.required, Validators.min(1)]],
      StartDepth:     [null, [Validators.required, Validators.min(0), Validators.max(this.maxDepthLimit)]],
      TieMWD: [false]
    });
    // capture initial ShowEnd to avoid reacting to identical programmatic sets
    this.lastShowEnd = this.runPropertiesForm.get('ShowEnd')?.value ?? null;
    this.runSelectionChange();
    this.subscribeToShowEnd();

    // Subscribe to unit system changes to reformat values
    this.subscriptions.add(
      this._internalUserCommonService.unitSystemChanged
        .pipe(takeUntil(this.destroy$))
        .subscribe(() => {
          this.invalidateCache();
          this.updateFormValues();
          this.updateIfsDepthMaxValidators();
          // Re-convert IFS depth fields for the new unit system
          if (this.ifsSessionConfig) {
            this.patchIfsDepthFieldsForDisplay(
              this.ifsSessionConfig.DepthIncrement,
              this.ifsSessionConfig.StartDepth
            );
          }
        })
    );
  }

  // upper bound for Start Depth / Depth Increment, unit-aware (1,000,000 ft / 304,800 m)
  get maxDepthLimit(): number {
    return this.getCurrentUnitSystem() === MxSUnitSystemEnum.Metric ? 304800 : 1000000;
  }

  private updateIfsDepthMaxValidators(): void {
    const max = this.maxDepthLimit;
    ['DepthIncrement', 'StartDepth'].forEach(fieldName => {
      const control = this.ifsConfigForm.get(fieldName);
      control?.setValidators([Validators.required, Validators.min(0), Validators.max(max)]);
      control?.updateValueAndValidity({ emitEvent: false });
    });
  }

  ngOnInit(): void {
    this.checkLockStatusAndUpdateForm();
    this.storeOriginalFormValues();
    this.previousWellId = this._internalUserCommonService.selectedWellDataForInternalUser?.Id;
    this.previousRunId = this._internalUserCommonService.selectedRun?.Id;
    this.loadIfsConfig();

    // Reload IFS config when surveys component triggers a reprocess for the current run
    this._internalUserCommonService.ifsConfigReload
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => {
        this.loadIfsConfig();
      });

    // Instant (no backend call) Tie MWD enable/disable as soon as a survey type change is applied
    this._internalUserCommonService.ifsConfigLocalRefresh
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => {
        this.refreshHasDefinitiveLocally();
      });

    // Track IFS config form changes via reactive form (more reliable than DOM events)
    this.ifsConfigForm.valueChanges
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => {
        this.ifsConfigDirty = true;
      });

    this.subscriptions.add(
      this._internalUserCommonService.isWellSaveFailed
        .pipe(takeUntil(this.destroy$))
        .subscribe(() => {
          this.restoreRunValues();
        })
    );
  }

  ngDoCheck(): void {
    const currentWellId = this._internalUserCommonService.selectedWellDataForInternalUser?.Id;
    const currentRunId = this._internalUserCommonService.selectedRun?.Id;
    if (currentWellId !== this.previousWellId || currentRunId !== this.previousRunId) {
      // Save pending IFS config changes before switching to new well/run
      this.saveIfsConfig();
      this.previousWellId = currentWellId;
      this.previousRunId = currentRunId;
      this.selectedWell = this._internalUserCommonService.selectedWellDataForInternalUser;
      this.selectedRun = this._internalUserCommonService.selectedRun;
      this.lastShowEnd = this.selectedRun?.ShowEnd ?? null;
      this.updateFormValues();
      this.loadIfsConfig();
    }
  }

  /** Called by DynamicTabsDirective when this tab is being switched away from */
  onDeactivate(): void {
    this.saveIfsConfig();
  }

  private storeOriginalFormValues(): void {
    this.originalRun = {};
    this.FORM_CONTROL_FIELDS.forEach(fieldName => {
      const control = this.runPropertiesForm.get(fieldName);
      if (control) {
        this.originalRun[fieldName] = control.value;
      }
    });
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
  const input = this.currentInput;
  this.contextMenuVisible = false;
  if (!input) return;
  try {
    const text = await navigator.clipboard.readText();
    const formControlName = input.getAttribute('formcontrolname');
    if (formControlName) {
      const control = this.runPropertiesForm.get(formControlName);
      if (control) {
        const trimmed = text?.trim() ?? '';
        if (input.type === 'number') {
          const num = parseFloat(trimmed);
          if (!isNaN(num)) {
            control.setValue(num);
          }
        } else {
          control.setValue(trimmed);
        }
        control.markAsDirty();
        this.updateFormValue(formControlName);
      }
    }
    input.focus();
  } catch {
    // Clipboard API blocked – focus input so user can paste with Ctrl+V
    input.focus();
  }
}

  private getRoundValueByPrecision(value: number, precision: number): number {
    return Math.sign(value) * Math.round(Math.abs(value) * Math.pow(10, precision)) / Math.pow(10, precision);
  }

  private patchIfsDepthFieldsForDisplay(depthIncrementEn: number | null, startDepthEn: number | null): void {
    const unitSystem = this.getCurrentUnitSystem();

    if (unitSystem === MxSUnitSystemEnum.Metric) {
      if (depthIncrementEn != null && !isNaN(depthIncrementEn)) {
        this.subscriptions.add(
          this._unitsHandlingService.getVariableInfo(depthIncrementEn, 'DepthIncrement', 'English', 'Metric')
            .pipe(takeUntil(this.destroy$))
            .subscribe({
              next: (v) => this.ifsConfigForm.get('DepthIncrement')?.setValue(
                this.getRoundValueByPrecision(Number(v), 3), { emitEvent: false }),
              error: () => this.ifsConfigForm.get('DepthIncrement')?.setValue(
                depthIncrementEn, { emitEvent: false })
            })
        );
      }
      if (startDepthEn != null && !isNaN(startDepthEn)) {
        this.subscriptions.add(
          this._unitsHandlingService.getVariableInfo(startDepthEn, 'StartDepth', 'English', 'Metric')
            .pipe(takeUntil(this.destroy$))
            .subscribe({
              next: (v) => this.ifsConfigForm.get('StartDepth')?.setValue(
                this.getRoundValueByPrecision(Number(v), 3), { emitEvent: false }),
              error: () => this.ifsConfigForm.get('StartDepth')?.setValue(
                startDepthEn, { emitEvent: false })
            })
        );
      }
    } else {
      if (depthIncrementEn != null && !isNaN(depthIncrementEn)) {
        this.ifsConfigForm.get('DepthIncrement')?.setValue(depthIncrementEn, { emitEvent: false });
      }
      if (startDepthEn != null && !isNaN(startDepthEn)) {
        this.ifsConfigForm.get('StartDepth')?.setValue(startDepthEn, { emitEvent: false });
      }
    }
  }

  loadIfsConfig(): void {
    const wellId = this._internalUserCommonService.selectedWellDataForInternalUser?.Id;
    const runId = this._internalUserCommonService.selectedRun?.Id;
    if (!wellId || !runId) { this.ifsSessionConfig = null; return; }
    this.isLoadingIfsConfig = true;
    this._communicationService.ifsGetSessionConfig(wellId, runId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (result: any) => {
          this.isLoadingIfsConfig = false;
          this.ifsSessionConfig = (result.Success && result.Data) ? result.Data : null;
          if (this.ifsSessionConfig) {
            const hasDefinitive = this.ifsSessionConfig.HasDefinitive !== false;
            this.ifsConfigForm.patchValue({
              IncDiffLimit: this.ifsSessionConfig.IncDiffLimit,
              MinNMeas: this.ifsSessionConfig.MinNMeas,
              TieMWD: hasDefinitive ? (this.ifsSessionConfig.TieMWD ?? false) : false
            }, { emitEvent: false });
            // Depth fields need unit conversion when the well is in Metric
            this.patchIfsDepthFieldsForDisplay(
              this.ifsSessionConfig.DepthIncrement,
              this.ifsSessionConfig.StartDepth
            );
            this.applyIfsConfigLockState(this._internalUserCommonService.isWellPropertiesLocked());
            this.ifsConfigDirty = false;
          }
        },
        error: () => {
          this.isLoadingIfsConfig = false;
          this.ifsSessionConfig = null;
        }
      });
  }

  onIfsConfigChange(): void {
    this.ifsConfigDirty = true;
  }

  /** Tie MWD is a discrete toggle (not a value being typed) - save right away instead of waiting for tab/run switch */
  onTieMwdChange(): void {
    this.onIfsConfigChange();
    this.saveIfsConfig();
  }

  saveIfsConfig(): void {
    if (!this.ifsSessionConfig || !this.ifsConfigDirty) {
      return;
    }
    // Don't save invalid values — keep dirty so the next valid change triggers a save
    if (!this.ifsConfigForm.valid) {
      return;
    }
    this.ifsConfigDirty = false; // Reset immediately to prevent duplicate saves
    const formVal = this.ifsConfigForm.value;
    const sessionId = this.ifsSessionConfig.Id;
    const unitSystem = this.getCurrentUnitSystem();

    const sendPayload = (depthIncrement: number, startDepth: number) => {
      const payload = {
        SessionId: sessionId,
        IncDiffLimit: Number(formVal.IncDiffLimit),
        DepthIncrement: depthIncrement,
        MinNMeas: Number(formVal.MinNMeas),
        StartDepth: startDepth,
        TieMWD: formVal.TieMWD ?? false
      };
      this._ifsLoaderService.startLoading(sessionId);
      this._communicationService.ifsUpdateSessionConfig(payload)
        .pipe(take(1))
        .subscribe({
          next: (result: any) => {
            this._ifsLoaderService.stopLoading(sessionId);
            if (result.Success) {
              // Update local cache with English values
              this.ifsSessionConfig.IncDiffLimit = payload.IncDiffLimit;
              this.ifsSessionConfig.DepthIncrement = payload.DepthIncrement;
              this.ifsSessionConfig.MinNMeas = payload.MinNMeas;
              this.ifsSessionConfig.StartDepth = payload.StartDepth;
              this.ifsSessionConfig.TieMWD = payload.TieMWD;
              // config change may have invalidated approval; refresh dashboard status without waiting for a tab switch
              this._internalUserCommonService.loadIfsStatuses();
            } else {
              // Restore dirty flag so user can retry
              this.ifsConfigDirty = true;
            }
          },
          error: (err: any) => {
            this._ifsLoaderService.stopLoading(sessionId);
            console.error('Failed to save IFS config', err);
            this.ifsConfigDirty = true; // Restore dirty flag on failure
          }
        });
    };

    if (unitSystem === MxSUnitSystemEnum.Metric) {
      // Convert Depth Increment and Start Depth from Metric back to English before saving
      forkJoin({
        depthIncrement: this._unitsHandlingService.getVariableInfo(Number(formVal.DepthIncrement), 'DepthIncrement', 'Metric', 'English'),
        startDepth: this._unitsHandlingService.getVariableInfo(Number(formVal.StartDepth), 'StartDepth', 'Metric', 'English')
      }).pipe(take(1)).subscribe({
        next: ({ depthIncrement, startDepth }) => sendPayload(Number(depthIncrement), Number(startDepth)),
        error: () => sendPayload(Number(formVal.DepthIncrement), Number(formVal.StartDepth))
      });
    } else {
      sendPayload(Number(formVal.DepthIncrement), Number(formVal.StartDepth));
    }
  }

  ngOnDestroy(): void {
    if (this.ifsSessionConfig && this.ifsConfigDirty && this.ifsConfigForm.valid) {
      const formVal = this.ifsConfigForm.value;
      const sessionId = this.ifsSessionConfig.Id;
      const unitSystem = this.getCurrentUnitSystem();

      const sendDestroySave = (depthIncrement: number, startDepth: number) => {
        const payload = {
          SessionId: sessionId,
          IncDiffLimit: Number(formVal.IncDiffLimit),
          DepthIncrement: depthIncrement,
          MinNMeas: Number(formVal.MinNMeas),
          StartDepth: startDepth,
          TieMWD: formVal.TieMWD ?? false
        };
        this._ifsLoaderService.startLoading(sessionId);
        this._communicationService.ifsUpdateSessionConfig(payload)
          .pipe(take(1))
          .subscribe({
            next: () => this._ifsLoaderService.stopLoading(sessionId),
            error: () => this._ifsLoaderService.stopLoading(sessionId)
          });
      };

      if (unitSystem === MxSUnitSystemEnum.Metric) {
        // Convert Depth Increment and Start Depth from Metric back to English before saving
        forkJoin({
          depthIncrement: this._unitsHandlingService.getVariableInfo(Number(formVal.DepthIncrement), 'DepthIncrement', 'Metric', 'English'),
          startDepth: this._unitsHandlingService.getVariableInfo(Number(formVal.StartDepth), 'StartDepth', 'Metric', 'English')
        }).pipe(take(1)).subscribe({
          next: ({ depthIncrement, startDepth }) => sendDestroySave(Number(depthIncrement), Number(startDepth)),
          error: () => sendDestroySave(Number(formVal.DepthIncrement), Number(formVal.StartDepth))
        });
      } else {
        sendDestroySave(Number(formVal.DepthIncrement), Number(formVal.StartDepth));
      }
    }
    this.destroy$.next();
    this.destroy$.complete();
  }

  // Performance optimization - cache management
  private invalidateCache(): void {
    this.cachedDecimalFormat = null;
    this.cachedUnitSystem = null;
  }

  // Type safety helper
  private isDepthField(fieldName: string): fieldName is typeof this.DEPTH_FIELDS[number] {
    return this.DEPTH_FIELDS.includes(fieldName as any);
  }



  checkLockStatusAndUpdateForm(): void {
    const isLocked = this._internalUserCommonService.isWellPropertiesLocked();

    this.FORM_CONTROL_FIELDS.forEach(controlName => {
      const control = this.runPropertiesForm.get(controlName);
      if (control) {
        if (isLocked) {
          control.disable();
        } else {
          if (controlName === 'EndDepth' && this.runPropertiesForm.get('ShowEnd')?.value === true) {
            return;
          }
          control.enable();
        }
      }
    });

    this.applyIfsConfigLockState(isLocked);
  }

  // IFS Config is auto-saved/re-processed on change, so it must respect the same well lock as the rest of Run Properties
  private applyIfsConfigLockState(isLocked: boolean): void {
    const hasDefinitive = this.ifsSessionConfig?.HasDefinitive !== false;
    ['IncDiffLimit', 'DepthIncrement', 'MinNMeas', 'StartDepth'].forEach(fieldName => {
      const control = this.ifsConfigForm.get(fieldName);
      if (isLocked) {
        control?.disable({ emitEvent: false });
      } else {
        control?.enable({ emitEvent: false });
      }
    });

    const tieMwdControl = this.ifsConfigForm.get('TieMWD');
    if (isLocked || !hasDefinitive) {
      tieMwdControl?.disable({ emitEvent: false });
    } else {
      tieMwdControl?.enable({ emitEvent: false });
    }
  }

  // Re-checks HasDefinitive from in-memory survey data (set by surveys.component on a type change)
  // and immediately re-applies the Tie MWD enable/disable state - no backend round trip.
  private refreshHasDefinitiveLocally(): void {
    if (!this.ifsSessionConfig || !this.selectedRun?.Id) {
      return;
    }
    const hasDefinitive = this._internalUserCommonService.hasDefinitiveSurveyForRun(this.selectedRun.Id);
    if (this.ifsSessionConfig.HasDefinitive === hasDefinitive) {
      return;
    }
    this.ifsSessionConfig.HasDefinitive = hasDefinitive;
    if (!hasDefinitive) {
      this.ifsConfigForm.get('TieMWD')?.setValue(false, { emitEvent: false });
    }
    this.applyIfsConfigLockState(this._internalUserCommonService.isWellPropertiesLocked());
  }

  public defaultRunForm() {
    const isEndDepthMax = Number(this._internalUserCommonService.selectedRun?.EndDepth) === MxSConstant.MaximumDepth;
    
    const formGroup = this.fb.group({
      Id: [null],
      ShowEnd: [isEndDepthMax ? true : (this._internalUserCommonService.selectedRun?.ShowEnd ?? null)],
      RunNumber: [this._internalUserCommonService.selectedRun?.RunNumber ?? null, [Validators.required, Validators.min(1)]],
      SerialNumber: [this._internalUserCommonService.selectedRun?.SerialNumber ?? null],
      ToolType: [this._internalUserCommonService.selectedRun?.ToolType ?? null],
      PrimaryOrSecondary: [this._internalUserCommonService.selectedRun?.PrimaryOrSecondary ?? null, [Validators.required]],
      SagCorrectionLevel: [this._internalUserCommonService.selectedRun?.SagCorrectionLevel ?? null],
      StartTime: [this._internalUserCommonService.selectedRun?.StartTime ?? null],
      EndTime: [this._internalUserCommonService.selectedRun?.EndTime ?? null],
      StartDepth: [this._internalUserCommonService.selectedRun?.StartDepth ?? null, [Validators.required, this._runService.numericValidator]],
      EndDepth: [isEndDepthMax ? 'End' : this.formatDisplayValue(this._internalUserCommonService.selectedRun?.EndDepth), isEndDepthMax ? [] : [Validators.required, this._runService.numericValidator]],
      NonMagAboveSensor: [this._internalUserCommonService.selectedRun?.NonMagAboveSensor ?? null, [Validators.required, this._runService.numericValidator]],
      NonMagBelowSensor: [this._internalUserCommonService.selectedRun?.NonMagBelowSensor ?? null, [Validators.required, this._runService.numericValidator]],
      DistanceToBit: [this._internalUserCommonService.selectedRun?.DistanceToBit ?? null, [Validators.required, this._runService.numericValidator]],
      ToolfaceOffset: [this._internalUserCommonService.selectedRun?.ToolfaceOffset ?? null],
      InclinationTolerance: [this._internalUserCommonService.selectedRun?.InclinationTolerance ?? null],
      AzimuthLongCollarTolerance: [this._internalUserCommonService.selectedRun?.AzimuthLongCollarTolerance ?? null],
      Comments: [this._internalUserCommonService.selectedRun?.Comments ?? null],
      IsPending: [this._internalUserCommonService.selectedRun?.IsPending ?? null],
    })

    if (isEndDepthMax) {
      formGroup.get('EndDepth')?.disable();
    }

    // Convert StartDepth/EndDepth to display units based on selected well unit system
    this.loadInitialDepthValues(formGroup);

    return formGroup;
  }

  private loadInitialDepthValues(formGroup: UntypedFormGroup): void {
    const unitSystem = this.getCurrentUnitSystem();

    // Load all depth fields efficiently
    this.DEPTH_FIELDS.forEach(fieldName => {
      this.loadInitialDepthField(formGroup, fieldName, unitSystem);
    });
  }

  private loadInitialDepthField(formGroup: UntypedFormGroup, fieldName: string, unitSystem: number): void {
    const control = formGroup.get(fieldName);
    const rawValue = this._internalUserCommonService.selectedRun?.[fieldName];

    if (!control || rawValue === undefined || rawValue === null) {
      return;
    }

    // Handle EndDepth special case
    if (fieldName === 'EndDepth' && Number(rawValue) === MxSConstant.MaximumDepth) {
      control.setValue('End');
      control.disable();
      return;
    }

    const numericValue = Number(rawValue);
    if (isNaN(numericValue)) {
      return;
    }

    // Get proper decimal places for display formatting
    const decimalFormat = this.getDecimalFormatCached();
    const decimalPlaces = parseInt(decimalFormat.split('.')[1]) || 2;

    if (unitSystem === MxSUnitSystemEnum.Metric) {
      this.subscriptions.add(
        this._unitsHandlingService.getVariableInfo(numericValue, fieldName, 'English', 'Metric')
          .pipe(takeUntil(this.destroy$))
          .subscribe({
            next: (convertedValue) => {
              // Format for DISPLAY only - use proper decimal places
              control.setValue(convertedValue?.toFixed(decimalPlaces), { emitEvent: false });
            },
            error: (error) => this.handleConversionError(fieldName, numericValue, error)
          })
      );
    } else {
      // Format for DISPLAY only - use proper decimal places
      control.setValue(numericValue.toFixed(decimalPlaces), { emitEvent: false });
    }
  }

  // Helper methods for improved functionality
  private getCurrentUnitSystem(): number {
    return this._internalUserCommonService.selectedWellDataForInternalUser?.UnitSystem ?? 0;
  }

  private formatDisplayValue(value: any): string {
    if (value === null || value === undefined) return '';
    const numericValue = Number(value);
    if (isNaN(numericValue)) return '';

    const decimalFormat = this.getDecimalFormatCached();
    const decimalPlaces = parseInt(decimalFormat.split('.')[1]) || 2;
    return numericValue.toFixed(decimalPlaces);
  }

  private getDecimalFormatCached(): string {
    const currentUnitSystem = this.getCurrentUnitSystem();

    if (this.cachedDecimalFormat && this.cachedUnitSystem === currentUnitSystem) {
      return this.cachedDecimalFormat;
    }

    this.cachedDecimalFormat = this.getDecimalFormat(MxSFormatType.MeasuredDepthDistance);
    this.cachedUnitSystem = currentUnitSystem;
    return this.cachedDecimalFormat;
  }

  private handleConversionError(fieldName: string, fallbackValue: number, error?: any): void {
    console.warn(`Conversion failed for ${fieldName}, using fallback value:`, error);
    const control = this.runPropertiesForm.get(fieldName);
    if (control) {
      // UI should show formatted value, but preserve precision internally
      const decimalFormat = this.getDecimalFormatCached();
      const decimalPlaces = parseInt(decimalFormat.split('.')[1]) || 2;
      control.setValue(fallbackValue.toFixed(decimalPlaces), { emitEvent: false });
    }
  }

  private updateDepthFieldForDisplay(fieldName: string, rawValue: number): void {
    const unitSystem = this.getCurrentUnitSystem();
    const decimalFormat = this.getDecimalFormatCached();
    const decimalPlaces = parseInt(decimalFormat.split('.')[1]);

    const control = this.runPropertiesForm.get(fieldName);
    if (!control) return;

    if (unitSystem === MxSUnitSystemEnum.Metric) {
      this.subscriptions.add(
        this._unitsHandlingService.getVariableInfo(rawValue, fieldName, 'English', 'Metric')
          .pipe(takeUntil(this.destroy$))
          .subscribe({
            next: (convertedValue) => {
              control.setValue(Number(convertedValue).toFixed(decimalPlaces), { emitEvent: false });
            },
            error: (error) => this.handleConversionError(fieldName, rawValue, error)
          })
      );
    } else {
      control.setValue(rawValue.toFixed(decimalPlaces), { emitEvent: false });
    }
  }

  private runSelectionChange(): void {
    this.subscriptions.add(
      this._internalUserCommonService.isRunNumberUpdated
        .pipe(takeUntil(this.destroy$))
        .subscribe(runChanged => {
          if (runChanged) {
            this.selectedRun = this._internalUserCommonService.selectedRun;
            if (this.selectedRun) {
              this.updateEndDepthAndShowEnd();
            }
            this.updateFormValues();
          }
        })
    );
  }

  private subscribeToShowEnd(): void {
    this.subscriptions.add(
      this.runPropertiesForm.get('ShowEnd')!.valueChanges
        .pipe(takeUntil(this.destroy$))
        .subscribe((checked) => {
          if (this.isCallFromService) return;
          // ignore identical consecutive values (prevents redundant handling)
          if (this.lastShowEnd === checked) return;
          this.lastShowEnd = checked;

          if (!this.selectedRun) return;
          this.selectedRun.ShowEnd = checked;
          // Update LastEditedBy and LastEditedTime
          this.selectedRun.LastEditedBy = this._internalUserCommonService['_authService']?.userInfo?.email || '';
          this.selectedRun.LastEditedTime = getUTCNow();
          this.updateEndDepthAndShowEnd(checked);
        })
    );
  }

  updateFormValue(formControlName: string): void {
    if (!this.selectedRun || this.isCallFromService) {
      return;
    }

    const control = this.runPropertiesForm.controls[formControlName];
    if (!control) return;
    if (formControlName === 'RunNumber') {
      const value = Number(control.value);
      if (isNaN(value) || value < 1) {
        return;
      }
      // Pad RunNumber with leading zeros (same as Add Run flow)
      this.selectedRun.RunNumber = this._runService.formatRunNumber(control.value);   
      return;
    }

    // Handle depth fields specially: convert display value back to English (feet) for storage
    if (this.isDepthField(formControlName)) {
      this.handleDepthFieldUpdate(formControlName, control.value);
      return;
    }

    // Default behavior for other controls
    this.selectedRun[formControlName] = control.value;
    
    // Update LastEditedBy and LastEditedTime for run changes
    this.selectedRun.LastEditedBy = this._internalUserCommonService['_authService']?.userInfo?.email || '';
    this.selectedRun.LastEditedTime = getUTCNow();
  }
  public isFieldDirty(fieldName: string): boolean {
    if (!this.originalRun) return false;
    
    const control = this.runPropertiesForm.get(fieldName);
    if (!control) return false;

    const currentValue = control.value;
    const originalValue = this.originalRun[fieldName];
    if ((currentValue == null || currentValue === '') && (originalValue == null || originalValue === '')) {
      return false;
    }

    if (currentValue instanceof Date && originalValue instanceof Date) {
      return currentValue.getTime() !== originalValue.getTime();
    }
    const currNum = Number(currentValue);
    const origNum = Number(originalValue);
    if (!isNaN(currNum) && !isNaN(origNum)) {
      return Math.abs(currNum - origNum) > 0.0001;
    }
    return currentValue !== originalValue;
  }

  updateFormValueAndMarkEdited(formControlName: string): void {
    this.updateFormValue(formControlName);
    if (!this.isCallFromService) {
      this._internalUserCommonService.updateEditedWellStatus();
    }
  }

  private handleDepthFieldUpdate(formControlName: string, displayVal: any): void {
    // Handle EndDepth 'End' sentinel
    if (formControlName === 'EndDepth') {
      // ignore empty string while user is typing
      if (displayVal === '') return;
      if (displayVal === 'End' || displayVal === null || displayVal === undefined) {
        this._internalUserCommonService.selectedRun.EndDepth = MxSConstant.MaximumDepth;
        this._internalUserCommonService.selectedRun.ShowEnd = true;
        // Update LastEditedBy and LastEditedTime
        this._internalUserCommonService.selectedRun.LastEditedBy = this._internalUserCommonService['_authService']?.userInfo?.email || '';
        this._internalUserCommonService.selectedRun.LastEditedTime = getUTCNow();
        return;
      }
    }

    // Parse numeric value
    const parsed = typeof displayVal === 'string' ? parseFloat(displayVal) : displayVal;
    if (isNaN(parsed)) return;

    const unitSystem = this.getCurrentUnitSystem();

    if (unitSystem === MxSUnitSystemEnum.Metric) {
      // Convert from metric to English for storage - PRESERVE FULL PRECISION
      this.subscriptions.add(
        this._unitsHandlingService.getVariableInfo(parsed, formControlName, 'Metric', 'English')
          .pipe(takeUntil(this.destroy$))
          .subscribe({
            next: (feetValue) => {
              // Store with FULL PRECISION - no rounding for database
              this._internalUserCommonService.selectedRun[formControlName] = Number(feetValue);
              // Update LastEditedBy and LastEditedTime
              this._internalUserCommonService.selectedRun.LastEditedBy = this._internalUserCommonService['_authService']?.userInfo?.email || '';
              this._internalUserCommonService.selectedRun.LastEditedTime = getUTCNow();
            },
            error: (error) => this.handleConversionError(formControlName, parsed, error)
          })
      );
    } else {
      // Store with FULL PRECISION - no rounding for database
      this._internalUserCommonService.selectedRun[formControlName] = Number(parsed);
      // Update LastEditedBy and LastEditedTime
      this._internalUserCommonService.selectedRun.LastEditedBy = this._internalUserCommonService['_authService']?.userInfo?.email || '';
      this._internalUserCommonService.selectedRun.LastEditedTime = getUTCNow();
    }
  }

  updateFormValues(): void {
    if (!this.selectedRun) {
      this.clearFormValues();
      return;
    }

    this.isCallFromService = true;

    this.updateNonDepthFields();
    this.updateAllDepthFields();
    this.updateNumericFields();
    this.checkLockStatusAndUpdateForm();

    this.lastShowEnd = this.runPropertiesForm.get('ShowEnd')?.value ?? null;
    this.isCallFromService = false;
    setTimeout(() => {
      this.storeOriginalFormValues();
    }, 100);
  }
  private restoreRunValues(): void {
    if (!this.selectedRun || !this.originalRun) return;

    const originalSerialNumber = this.originalRun['SerialNumber'];
    const originalRunNumber = this.originalRun['RunNumber'];
    if (originalSerialNumber !== undefined && this.selectedRun['SerialNumber'] !== undefined) {
      this.selectedRun['SerialNumber'] = originalSerialNumber;
    }
    if (originalRunNumber !== undefined && this.selectedRun['RunNumber'] !== undefined) {
      this.selectedRun['RunNumber'] = originalRunNumber;
    }

    this.updateFormValues();
  }
  private clearFormValues(): void {
    this.isCallFromService = true;
    this.FORM_CONTROL_FIELDS.forEach(fieldName => {
      const control = this.runPropertiesForm.get(fieldName);
      if (control) {
        control.setValue(null, { emitEvent: false });
        control.markAsPristine();
        control.markAsUntouched();
      }
    });
    const endDepthControl = this.runPropertiesForm.get('EndDepth');
    if (endDepthControl) {
      endDepthControl.clearValidators();
      endDepthControl.updateValueAndValidity();
    }
    this.originalRun = {};
    this.lastShowEnd = null;
    this.isCallFromService = false;
  }

  private updateNonDepthFields(): void {
    const nonDepthUpdates = {
      'SerialNumber': this.selectedRun?.SerialNumber,
      'ToolType': this.selectedRun?.ToolType,
      'RunNumber': this.selectedRun?.RunNumber,
      'PrimaryOrSecondary': this.selectedRun?.PrimaryOrSecondary,
      'EndTime': this.selectedRun?.EndTime,
      'StartTime': this.selectedRun?.StartTime,
      'SagCorrectionLevel': this.selectedRun?.SagCorrectionLevel,
      'Comments': this.selectedRun?.Comments,
      'IsPending': this.selectedRun?.IsPending
    };

    Object.entries(nonDepthUpdates).forEach(([controlName, value]) => {
      this.runPropertiesForm.controls[controlName]?.setValue(value, { emitEvent: false });
    });
  }

  private updateAllDepthFields(): void {
    // Handle StartDepth and standard depth fields
    ['StartDepth', 'NonMagAboveSensor', 'NonMagBelowSensor', 'DistanceToBit'].forEach(fieldName => {
      this.updateStandardDepthField(fieldName);
    });

    // Handle EndDepth special case
    this.updateEndDepthField();
  }

  private updateStandardDepthField(fieldName: string): void {
    try {
      const rawValue = Number(this.selectedRun?.[fieldName]);
      if (!isNaN(rawValue)) {
        this.updateDepthFieldForDisplay(fieldName, rawValue);
      }
    } catch (e) {
      this.handleConversionError(fieldName, Number(this.selectedRun?.[fieldName] ?? 0));
    }
  }

  private updateEndDepthField(): void {
    try {
      const rawEnd = Number(this.selectedRun?.EndDepth);

      if (Number(this.selectedRun?.EndDepth) === MxSConstant.MaximumDepth) {
        this.runPropertiesForm.controls['EndDepth'].setValue('End', { emitEvent: false });
        this.runPropertiesForm.controls['EndDepth'].disable();
      } else if (!isNaN(rawEnd)) {
        this.updateDepthFieldForDisplay('EndDepth', rawEnd);
        this.runPropertiesForm.controls['EndDepth'].enable();
      }
    } catch (e) {
      this.handleConversionError('EndDepth', Number(this.selectedRun?.EndDepth ?? 0));
    }
  }

  private updateNumericFields(): void {
    const numericFields = [
      'ToolfaceOffset',
      'InclinationTolerance',
      'AzimuthLongCollarTolerance'
    ];

    numericFields.forEach(fieldName => {
      const rawValue = this.selectedRun?.[fieldName];
      if (fieldName === 'ToolfaceOffset') {
        // For ToolfaceOffset: null/undefined stays null, 0 shows "0.00", other numbers show formatted
        if (rawValue === null || rawValue === undefined) {
          this.runPropertiesForm.controls[fieldName]?.setValue(null, { emitEvent: false });
        } else {
          const numValue = Number(rawValue);
          this.runPropertiesForm.controls[fieldName]?.setValue(
            isNaN(numValue) ? null : numValue.toFixed(2),
            { emitEvent: false }
          );
        }
      } else {
        // For other fields: null/undefined shows "0.00"
        const value = Number(rawValue);
        this.runPropertiesForm.controls[fieldName]?.setValue(
          isNaN(value) ? '0.00' : value.toFixed(2),
          { emitEvent: false }
        );
      }
    });
  }

  private updateEndDepthAndShowEnd(showEnd?: boolean): void {
    if (!this.selectedRun) return;

    if (showEnd === undefined) {
      showEnd = Number(this.selectedRun?.EndDepth) === MxSConstant.MaximumDepth;
    }

    this.isCallFromService = true;

    if (showEnd) {
      this.selectedRun.EndDepth = MxSConstant.MaximumDepth;
      this.selectedRun.ShowEnd = showEnd;
      this.runPropertiesForm.controls["EndDepth"].clearValidators();
      this.runPropertiesForm.controls["EndDepth"].setValue('End', { emitEvent: false });
      this.runPropertiesForm.controls["ShowEnd"].setValue(true, { emitEvent: false });
      this.runPropertiesForm.controls["EndDepth"].disable();
      this.runPropertiesForm.controls["EndDepth"].updateValueAndValidity();
    } else {
      this.runPropertiesForm.controls["EndDepth"].setValidators([Validators.required, this._runService.numericValidator]);
      this.runPropertiesForm.controls["EndDepth"].enable();
      // Convert EndDepth for display if needed
      try {
        const rawEnd = Number(this.selectedRun.EndDepth);
        if (!isNaN(rawEnd)) {
          this.updateDepthFieldForDisplay('EndDepth', rawEnd);
        }
      } catch (e) {
        this.handleConversionError('EndDepth', Number(this.selectedRun.EndDepth ?? 0));
      }
      this.runPropertiesForm.controls["ShowEnd"].setValue(false, { emitEvent: false });
      this.runPropertiesForm.controls["EndDepth"].updateValueAndValidity();
    }

    this.isCallFromService = false;
  }

  // Utility methods
  setpreviousValueEmpty(controlName: string): void {
    const control = this.runPropertiesForm.get(controlName);
    if (control) {
      const currentValue = control.value;
      const previousValue = this.previousValues[controlName];
      if (controlName === 'ToolfaceOffset') {
        const formattedPreviousValue = previousValue != null && previousValue !== '' ? parseFloat(previousValue).toFixed(2) : null;
        control.patchValue(currentValue != null && currentValue !== '' ? currentValue : formattedPreviousValue);
      } else {
        const formattedPreviousValue = previousValue != null && previousValue !== '' ? parseFloat(previousValue).toFixed(2) : '0.00';
        control.patchValue(currentValue != null && currentValue !== '' ? currentValue : formattedPreviousValue);
      }
    }
  }

  formatToDecimal(controlName: string, decimal?: number): void {
  const control = this.runPropertiesForm.get(controlName);
  if (control && control.value != null && control.value !== '') {
    const value = parseFloat(control.value);
    if (!isNaN(value)) {
      // If decimal is not provided, use unit system specific decimal places
      if (decimal === undefined) {
        const currentUnitSystem = this.getCurrentUnitSystem();
        decimal = currentUnitSystem === MxSUnitSystemEnum.Metric ? 3 : 2;
      }
      control.setValue(value.toFixed(decimal));
    } else if (controlName === 'ToolfaceOffset') {
      // For Toolface Offset, set to null if invalid value
      control.setValue(null);
    }
  }
}

  getDecimalFormat(formatType: any): string {
    const currentWellUnitSystem = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem;
    return this._unitsHandlingService.getDecimalFormat(currentWellUnitSystem, formatType);
  }
}
