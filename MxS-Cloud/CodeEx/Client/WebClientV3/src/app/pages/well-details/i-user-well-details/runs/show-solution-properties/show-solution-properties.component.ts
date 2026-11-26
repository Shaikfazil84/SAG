import { CommonModule } from '@angular/common';
import { Component, DoCheck, HostListener, OnDestroy } from '@angular/core';
import { FormsModule, ReactiveFormsModule, UntypedFormGroup } from '@angular/forms';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzCollapseModule } from 'ng-zorro-antd/collapse';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzTimePickerModule } from 'ng-zorro-antd/time-picker';
import { Observable, of, Subject, takeUntil } from 'rxjs';
import { MxSConstant } from 'src/app/constants/MxSConstant';
import { MxSCazandraSolutionDescriptions } from 'src/app/enums/MxSCazandraSolution';
import { MxSIcarusSolution } from 'src/app/enums/MxSIcarusSolution';
import { MxSInclinationSolutionType } from 'src/app/enums/MxSInclinationSolutionType';
import { MxSPumpStatusFilter } from 'src/app/enums/MxSPumpStatusFilter';
import { MxSQCType } from 'src/app/enums/MxSQCType';
import { MxSSolutionService, MxSSolutionServiceDescriptions } from 'src/app/enums/MxSSolutionService';
import { MxSSolutionType } from 'src/app/enums/MxSSolutionType';
import { DynamicQCService } from 'src/app/services/DynamicQCService';
import { Run } from 'src/app/models/Runs';
import { Solution } from 'src/app/models/Solutions';
import { AlphabeticalSortPipe } from 'src/app/pipes/aplabatic-sort.pipe';
import { EnumKeyValueListPipe } from 'src/app/pipes/enum-key-value.pipe';
import { UnitFromatPipe } from 'src/app/pipes/unit-fromat.pipe';
import { UnitLabelPipe } from 'src/app/pipes/unit-label.pipe';
import { CommonService } from 'src/app/services/common.service';
import { CommunicationService } from 'src/app/services/communication.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';

import { RunService } from 'src/app/services/run.service';
import { UnitsHandlingService } from 'src/app/services/units-handling.service';
import { getUTCNow } from 'src/app/utilities/formatHelper';

@Component({
  selector: 'app-show-solution-properties',
  standalone: true,
  imports: [CommonModule, NzFormModule, ReactiveFormsModule, NzInputModule, NzSelectModule, EnumKeyValueListPipe, NzCheckboxModule, NzCollapseModule, FormsModule,
    NzTimePickerModule, NzInputNumberModule, AlphabeticalSortPipe, NzButtonModule, UnitFromatPipe, UnitLabelPipe],
  providers: [RunService],
  templateUrl: './show-solution-properties.component.html',
  styleUrl: './show-solution-properties.component.less'
})

export class ShowSolutionPropertiesComponent implements DoCheck, OnDestroy {

  private destroy$ = new Subject<void>();
  private currentWellId: string | null = null;

  /**
   * Updates LastEditedBy and LastEditedTime for a solution
   */
  private updateSolutionAudit(solution: Solution): void {
    if (solution) {
      solution.LastEditedBy = this._commonService.userInfo?.email;
      solution.LastEditedTime = getUTCNow();
    }
  }

  public serviceOptions = MxSSolutionServiceDescriptions;
  public serviceEnumDescription = MxSSolutionServiceDescriptions;
  public inclinationSolutionType = MxSInclinationSolutionType;
  public solutiontype: MxSSolutionType[] = [MxSSolutionType.ShortCollar, MxSSolutionType.LongCollar];
  public qcTypeList = MxSQCType;
  public pumpsStatusList = MxSPumpStatusFilter;
  public cazandraDescriptions = MxSCazandraSolutionDescriptions;
  public icarusDescriptions = MxSIcarusSolution;
  public validateSolutionPropertiesSidePanelForm: UntypedFormGroup;
  public showEnd: boolean = false;
  public selectedRun: Run;
  public selectedSolution: Solution;
  public selectedRunSolutions: any;
  public isItLoaded: boolean = false;
  public timeOffsetSign: '+' | '-' = '+';
  public timeOffsetHours: number | string = '';
  public timeOffsetMinutes: number | string = '';
  public timeOffsetSeconds: number | string = '';
  public startDepth: string = '';
  public endDepth: string = '';
  // Track individual solution depth values to prevent cross-contamination
  private solutionDepthValues = new Map<string, { startDepth: string; endDepth: string }>();
  // Track individual solution time offset values to prevent cross-contamination
  private solutionTimeOffsetValues = new Map<string, { 
    sign: '+' | '-'; 
    hours: number | string; 
    minutes: number | string; 
    seconds: number | string; 
  }>();
  // Cache for converted header values to avoid async issues in template
  private headerDisplayCache = new Map<string, { startDepth: string; endDepth: string }>();
  // Store original EndDepth values before ShowEnd is set (for WPF OrignalSolution.EndDepth equivalent)
  private originalEndDepthValues = new Map<string, number>();
  private currentUnitSystem: number | null = null;
  public inclinationOptionsWithIca = [{ name: 'Raw ', index: MxSInclinationSolutionType.Raw },{ name: 'Icarus', index: MxSInclinationSolutionType.Icarus }];
  public inclinationOptionsWithoutIca = [{ name: 'Raw', index: MxSInclinationSolutionType.Raw }];

  constructor(private _runService: RunService, public _internalUserCommonService: InternalUserCommonService, private _communicationService: CommunicationService, 
    public _commonService: CommonService, private _unitsHandlingService: UnitsHandlingService) {
    this.selectedRun = this._internalUserCommonService.selectedRun
    this.currentWellId = this._internalUserCommonService.selectedWellDataForInternalUser?.Id || null;
    this.updateMSASummart()
  }

  private resetTransientSolutionState(): void {
    this.solutionDepthValues.clear();
    this.solutionTimeOffsetValues.clear();
    this.headerDisplayCache.clear();
    this.originalEndDepthValues.clear();
    this.startDepth = '';
    this.endDepth = '';
    this.timeOffsetHours = '';
    this.timeOffsetMinutes = '';
    this.timeOffsetSeconds = '';
  }

  private checkWellChange(): boolean {
    const activeWellId = this._internalUserCommonService.selectedWellDataForInternalUser?.Id || null;
    if (this.currentWellId === activeWellId) {
      return false;
    }

    this.currentWellId = activeWellId;
    return true;
  }

  updateWellData(): void {
    if (!this.checkWellChange()) {
      return;
    }

    this.resetTransientSolutionState();
    this.selectedRun = this._internalUserCommonService.selectedRun;
    this.selectedSolution = this._internalUserCommonService.selectedSolution;
    this.selectedSolutionTimeOffSetValue();
    this.loadDepthValuesForDisplay();
    this.initializeShowEndForAllSolutions();
    this.selectedRun?.Solutions?.forEach(solution => {
      this.preloadHeaderDisplayValues(solution);
    });
  }

  ngOnInit(): void {
    // Register pre-save callback to save all pending time offsets before well save
    this._internalUserCommonService.registerPreSaveCallback(async () => {
      await this.saveAllPendingTimeOffsets();
    });

    this._internalUserCommonService.isRunNumberUpdated.pipe(takeUntil(this.destroy$)).subscribe(data => {
      this.updateWellData();
      this.selectedRun = this._internalUserCommonService.selectedRun;
      this.updateMSASummart()
      this.solutiontype = [MxSSolutionType.ShortCollar, MxSSolutionType.LongCollar];
      // Check and update ShowEnd for all solutions based on EndDepth
      this.initializeShowEndForAllSolutions();
      // Preload header values for all solutions
      this.selectedRun?.Solutions?.forEach(solution => {
        this.preloadHeaderDisplayValues(solution);
      });
    })

    this._internalUserCommonService.isSolutionUpdated.pipe(takeUntil(this.destroy$)).subscribe(data => {
      this.updateWellData();
      this.selectedSolution = this._internalUserCommonService.selectedSolution;
      this.selectedSolutionTimeOffSetValue();
      this.loadDepthValuesForDisplay();
    });

    this._internalUserCommonService.isSurveyUpdated.pipe(takeUntil(this.destroy$)).subscribe(() => {
      this.updateWellData();
    });

    // Clear original values after well is saved so that saved values become the new baseline
    this._internalUserCommonService.isWellSaved.pipe(takeUntil(this.destroy$)).subscribe(data => {
      this.originalEndDepthValues.clear();
      this.solutionTimeOffsetValues.clear(); // Clear time offset values too
    });

    this.selectedSolution = this._internalUserCommonService.selectedSolution;
    this.selectedSolutionTimeOffSetValue();
    this.loadDepthValuesForDisplay();
    
    // Check and update ShowEnd for all solutions based on EndDepth
    this.initializeShowEndForAllSolutions();
    // Initial preload of header values
    this.selectedRun?.Solutions?.forEach(solution => {
      this.preloadHeaderDisplayValues(solution);
    });
  }

  ngDoCheck(): void {
    // Check for unit system changes
    const currentSystem = this._internalUserCommonService.selectedWellDataForInternalUser?.UnitSystem;
    if (this.currentUnitSystem !== null && this.currentUnitSystem !== currentSystem) {
      this.currentUnitSystem = currentSystem;
      this.refreshAllSolutionValues();
    } else if (this.currentUnitSystem === null) {
      this.currentUnitSystem = currentSystem;
    }
  }

  // Refresh all solution values when unit system changes
  private refreshAllSolutionValues(): void {
    // Clear all caches so values are recalculated with new unit system
    this.solutionDepthValues.clear();
    this.headerDisplayCache.clear();
    this.originalEndDepthValues.clear();
    this.solutionTimeOffsetValues.clear(); // Clear time offset cache too
    
    // Preload header values for all solutions with the new unit system
    this.selectedRun?.Solutions?.forEach(solution => {
      this.preloadHeaderDisplayValues(solution);
      // Reinitialize time offset values for each solution
      this.getSolutionTimeOffsetValues(solution);
    });
    
    // Also refresh the legacy values for backward compatibility
    this.refreshValuesOnUnitSystemChange();
  }

  // Load depth values and convert them for display based on current unit system
  loadDepthValuesForDisplay(): void {
    if (!this.selectedSolution) return;

    if (this.isMetricSystem()) {
      // Convert from feet (stored) to meters (display)
      this._unitsHandlingService.getVariableInfo(this.selectedSolution.StartDepth, 'StartDepth', 'English', 'Metric').subscribe(convertedValue => {
        this.startDepth = this.formatValueForDisplay(convertedValue) || '';
      });
      
      this._unitsHandlingService.getVariableInfo(this.selectedSolution.EndDepth, 'EndDepth', 'English', 'Metric').subscribe(convertedValue => {
        this.endDepth = this.formatValueForDisplay(convertedValue) || '';
      });
    } else {
      // Display in feet (no conversion needed)
      this.startDepth = this.formatValueForDisplay(this.selectedSolution.StartDepth);
      this.endDepth = this.formatValueForDisplay(this.selectedSolution.EndDepth);
    }
  }

  // Method to refresh values when unit system changes
  refreshValuesOnUnitSystemChange(): void {
    if (this.selectedSolution) {
      this.loadDepthValuesForDisplay();
    }
  }

  updateMSASummart() {
    this.selectedRun?.Solutions?.forEach(element => {
      this.setMSASummary(element)
    });
  }

  updateHeader(solution: Solution): string | null {
    if (!solution) return null;
    
    const unitLabel = this.isMetricSystem() ? 'm' : 'ft';
    const serviceName = this.serviceOptions.find(i => i.value === solution.Service)?.name || 'Unknown Service';
    
    // Check cache first for header display values
    const cacheKey = solution.Id?.toString() || '';
    const cachedValues = this.headerDisplayCache.get(cacheKey);
    
    if (cachedValues) {
      // Show "End" when ShowEnd is true, otherwise show the cached endDepth value
      const endDepthDisplay = solution.ShowEnd ? 'End' : cachedValues.endDepth;
      return `${serviceName}  ${cachedValues.startDepth} ${unitLabel}  ${endDepthDisplay} ${unitLabel}`;
    }
    
    // If not cached, preload and return default values for now
    this.preloadHeaderDisplayValues(solution);
    
    // Return default values while async conversion happens
    const defaultStart = this.isMetricSystem() ? '0.000' : '0.00';
    const defaultEnd = solution.ShowEnd ? 'End' : (this.isMetricSystem() ? '0.000' : '0.00');
    
    return `${serviceName}  ${defaultStart} ${unitLabel}  ${defaultEnd} ${unitLabel}`;
  }

  // Preload header display values using UnitsHandlingService
  private preloadHeaderDisplayValues(solution: Solution): void {
    if (!solution?.Id) return;
    
    const cacheKey = solution.Id.toString();
    
    if (this.isMetricSystem()) {
      // Use UnitsHandlingService for proper conversion
      let startDepthDisplay = '0.000';
      let endDepthDisplay = '0.000';
      
      let conversionsCompleted = 0;
      const totalConversions = 2;
      
      if (solution.StartDepth != null) {
        this._unitsHandlingService.getVariableInfo(solution.StartDepth, 'StartDepth', 'English', 'Metric').subscribe(convertedValue => {
          startDepthDisplay = convertedValue?.toFixed(3) || '0.000';
          conversionsCompleted++;
          
          if (conversionsCompleted === totalConversions) {
            this.headerDisplayCache.set(cacheKey, {
              startDepth: startDepthDisplay,
              endDepth: endDepthDisplay
            });
          }
        });
      } else {
        conversionsCompleted++;
      }
      
      if (solution.EndDepth != null) {
        this._unitsHandlingService.getVariableInfo(solution.EndDepth, 'EndDepth', 'English', 'Metric').subscribe(convertedValue => {
          endDepthDisplay = convertedValue?.toFixed(3) || '0.000';
          conversionsCompleted++;
          
          if (conversionsCompleted === totalConversions) {
            this.headerDisplayCache.set(cacheKey, {
              startDepth: startDepthDisplay,
              endDepth: endDepthDisplay
            });
          }
        });
      } else {
        conversionsCompleted++;
      }
      
      // Handle case where both values are null
      if (conversionsCompleted === totalConversions) {
        this.headerDisplayCache.set(cacheKey, {
          startDepth: startDepthDisplay,
          endDepth: endDepthDisplay
        });
      }
    } else {
      // Imperial system - no conversion needed
      const startDepthDisplay = solution.StartDepth?.toFixed(2) || '0.00';
      const endDepthDisplay = solution.EndDepth?.toFixed(2) || '0.00';
      
      this.headerDisplayCache.set(cacheKey, {
        startDepth: startDepthDisplay,
        endDepth: endDepthDisplay
      });
    }
  }

  setMSASummary(solution): string | null {
    if (solution) {
      const description = this.cazandraDescriptions.find(i => i.value === solution.CazandraSolution);
      return solution.MSASummary = `Caz: ${description ? description.name : null} CS: ${solution.ConsecutiveStation} / Ica: (${MxSIcarusSolution[solution.IcarusSolution]}) CS: ${solution.IcarusStationsCount}`;
    }
  }
  async updateAzimuthSolution(solution) {
    // Update SolutionType based on Service
    this.solutiontype = [MxSSolutionType.ShortCollar, MxSSolutionType.LongCollar];

    if (solution.Service && MxSSolutionService[solution.Service]) {
      if (MxSSolutionService[solution.Service].includes("Caz")) {
        this.solutiontype = [MxSSolutionType.Cazandra];
        solution.SolutionType = MxSSolutionType.Cazandra;
      } else {
        this.solutiontype = [MxSSolutionType.ShortCollar, MxSSolutionType.LongCollar];
        solution.SolutionType = MxSSolutionType.ShortCollar;
      }
    }

    // KEY FIX: Update solution data COMPLETELY (including QC parameters) BEFORE emitting event
    // This matches WPF behavior where data updates happen BEFORE PropertyChanged fires
    await this._runService.updateSolutionWithServiceChange(solution);
    
    // NOW emit event - solution data is already complete
    this._internalUserCommonService.isSolutionUpdated.emit(true);
    this.updateSolutionAudit(solution);
  }
  
  updateQCType(solution) {
    let selectedSolutionIndex = this._internalUserCommonService.selectedRun.Solutions.findIndex(x => x.Id === solution.Id);
    this._internalUserCommonService.selectedRun.Solutions[selectedSolutionIndex] = solution;
    this._internalUserCommonService.isSolutionUpdated.emit(true);
    this.updateSolutionAudit(solution);
  }

  updateAzimuthSolutionAndIPMToolCode(solution) {
    let selectedSolutionIndex = this._internalUserCommonService.selectedRun.Solutions.findIndex(x => x.Id === solution.Id);
    solution = this._runService.loadDynamicQCValuesFromSolutionService(solution);
    this._internalUserCommonService.selectedRun.Solutions[selectedSolutionIndex] = solution;
    this._internalUserCommonService.selectedSolution = solution;
    this._internalUserCommonService.isSolutionUpdated.emit(true);
    this.updateSolutionAudit(solution);
  }

  // Wrapper methods for property changes that update audit fields
  onInclinationSolutionChange(solution: Solution): void {
    this._internalUserCommonService.updateEditedWellStatus();
    this.updateSolutionAudit(solution);
  }

  onUseSagIncChange(solution: Solution): void {
    this._internalUserCommonService.updateEditedWellStatus();
    this.updateSolutionAudit(solution);
  }

  onPumpStatusFilterChange(solution: Solution): void {
    this._internalUserCommonService.updateEditedWellStatus();
    this.updateSolutionAudit(solution);
  }

  onForceManualTimeOffsetChange(solution: Solution): void {
    this._internalUserCommonService.updateEditedWellStatus();
    this.updateSolutionAudit(solution);
  }

  getSolutionLabel(value: number): string {
    switch (value) {
      case MxSSolutionType.ShortCollar:
        return 'ShortCollar';
      case MxSSolutionType.LongCollar:
        return 'LongCollar';
      case MxSSolutionType.Cazandra:
        return 'Cazandra';
      default:
        return 'Unknown';
    }
  }
 // Explicit validation status for EndDepth - avoids relying on ng-zorro auto-detection
 // which fails when *ngIf destroys/recreates the NgModel input
 getEndDepthValidationStatus(solution: Solution): string {
   if (solution?.ShowEnd) return '';  // No error state when showing "End"
   
   const solutionKey = solution?.Id?.toString() || '';
   const depthValues = this.solutionDepthValues.get(solutionKey);
   
   if (!depthValues) return '';  // Not initialized yet
   
   const endDepth = depthValues.endDepth;
   if (endDepth === '' || endDepth === null || endDepth === undefined) {
     return 'error';
   }
   
   return '';  // Valid - no forced status
 }
 
  // Get solution types for a specific solution based on its service
  getSolutionTypesForSolution(solution: Solution): MxSSolutionType[] {
    if (!solution) {
      return [MxSSolutionType.ShortCollar, MxSSolutionType.LongCollar];
    }

    if (solution.Service && MxSSolutionService[solution.Service]) {
      if (MxSSolutionService[solution.Service].includes("Caz")) {
        return [MxSSolutionType.Cazandra];
      } else {
        return [MxSSolutionType.ShortCollar, MxSSolutionType.LongCollar];
      }
    }

    // Default to ShortCollar and LongCollar if service is not set or unknown
    return [MxSSolutionType.ShortCollar, MxSSolutionType.LongCollar];
  }

  trackBySolutionId(index: number, solution: any): any {
    return solution?.Id; // Replace 'Id' with the unique property of the solution object
  }

  /**
   * Returns solutions sorted by StartDepth in ascending order
   */
  get sortedSolutions(): Solution[] {
    if (!this.selectedRun?.Solutions) {
      return [];
    }
    return [...this.selectedRun.Solutions].sort((a, b) => {
      const startA = a.StartDepth ?? 0;
      const startB = b.StartDepth ?? 0;
      return startA - startB;
    });
  }

  onUnitBlur(solution: Solution, unit: 'hours' | 'minutes' | 'seconds') {
    const timeOffsetData = this.getSolutionTimeOffsetValues(solution);
    const solutionKey = solution.Id.toString();
    
    // Pad the value on blur
    const currentValue = timeOffsetData[unit];
    if (currentValue === '') {
      timeOffsetData[unit] = '';
    } else {
      timeOffsetData[unit] = currentValue.toString().padStart(2, '0');
    }
    
    this.solutionTimeOffsetValues.set(solutionKey, timeOffsetData);
    
    // Save when user blurs the field if any values are set
    if (timeOffsetData.hours || timeOffsetData.minutes || timeOffsetData.seconds) {
      this.updateRigTimeoffset(solution);
    }
  }

  // Public method to save all pending time offset changes before well save
  public async saveAllPendingTimeOffsets(): Promise<void> {
    const promises: Promise<void>[] = [];
    
    this.solutionTimeOffsetValues.forEach((timeOffsetData, solutionKey) => {
      const solution = this.selectedRun?.Solutions?.find(s => s.Id?.toString() === solutionKey);
      if (solution && (timeOffsetData.hours || timeOffsetData.minutes || timeOffsetData.seconds)) {
        promises.push(this.updateRigTimeoffset(solution));
      }
    });
    
    await Promise.all(promises);
  }

  async updateRigTimeoffset(solution) {
    if (!solution?.Id) return;
    
    const solutionKey = solution.Id.toString();
    const timeOffsetData = this.getSolutionTimeOffsetValues(solution);
    
    const formattedTime = [
      timeOffsetData.hours.toString().padStart(2, '0'),
      timeOffsetData.minutes.toString().padStart(2, '0'),
      timeOffsetData.seconds.toString().padStart(2, '0')
    ].join(':');

    // Backend logic: isInverse=true stores NEGATIVE, isInverse=false stores POSITIVE
    // UI logic: '+' should store NEGATIVE, '-' should store POSITIVE
    // So: UI '+' => isInverse=true (stores negative), UI '-' => isInverse=false (stores positive)
    const flag = timeOffsetData.sign === '+';

    try {
      const result = await this._communicationService.rigTimeOffset(formattedTime, flag).toPromise();
      if (result.Success && result.Data) {
        solution.RigTimeOffset = result.Data.RigTimeOffset;
        solution.RigTimeOffsetForBinding = result.Data.RigTimeOffsetForBinding;
        
        // Update the solution-specific values with the response
        timeOffsetData.hours = result.Data.Hours?.toString().padStart(2, '0');
        timeOffsetData.minutes = result.Data.Minutes?.toString().padStart(2, '0');
        timeOffsetData.seconds = result.Data.Seconds?.toString().padStart(2, '0');
        
        // Re-determine sign from returned RigTimeOffset: negative DB = positive UI, positive DB = negative UI
        if (result.Data.RigTimeOffset === 0) {
        } else {
          timeOffsetData.sign = result.Data.RigTimeOffset < 0 ? '+' : '-';
        }
        
        this.solutionTimeOffsetValues.set(solutionKey, timeOffsetData);
        this.updateSolutionAudit(solution);
      }
    } catch (error) {
      console.error("Error updating rig time offset:", error);
    }
  }

  onUnitInput(event: any, unit: 'hours' | 'minutes' | 'seconds', solution: Solution) {
    if (!solution?.Id) return;
    
    const raw = event.target.value;
    const num = Number(raw.replace(/\D/g, '')); // Strip non-digit characters

    let clamped = num;

    if (unit === 'hours') clamped = Math.min(23, Math.max(0, num));
    if (unit === 'minutes' || unit === 'seconds') clamped = Math.min(59, Math.max(0, num));

    const solutionKey = solution.Id.toString();
    const timeOffsetData = this.getSolutionTimeOffsetValues(solution);
    
    switch (unit) {
      case 'hours':
        timeOffsetData.hours = clamped;
        break;
      case 'minutes':
        timeOffsetData.minutes = clamped;
        break;
      case 'seconds':
        timeOffsetData.seconds = clamped;
        break;
    }
    
    // Update the solution-specific values
    this.solutionTimeOffsetValues.set(solutionKey, timeOffsetData);
    
    // Mark well as updated when time offset values are modified
    this._internalUserCommonService.updateEditedWellStatus();
  }

  validateSignInput(event: KeyboardEvent): boolean {
    const allowedChars = ['+', '-'];
    if (!allowedChars.includes(event.key)) {
      event.preventDefault();
      return false;
    }
    return true;
  }

  onSignChangeHandler(value: string, solution: Solution): void {
    // Only process if value is '+' or '-'
    if (value === '+' || value === '-') {
      this.getSolutionTimeOffsetValues(solution).sign = value;
      this.onSignChange(solution);
    }
    // If empty or invalid, don't call onSignChange - let the placeholder show
  }

  onSignChange(solution: Solution): void {
    if (!solution?.Id) return;
    
    const solutionKey = solution.Id.toString();
    const timeOffsetData = this.getSolutionTimeOffsetValues(solution);
    
    if (timeOffsetData.sign !== '+' && timeOffsetData.sign !== '-') {
      timeOffsetData.sign = '+';
    }
    
    // Update the solution-specific values
    this.solutionTimeOffsetValues.set(solutionKey, timeOffsetData);
    
    // Call API to save the sign change if time values exist
    if (timeOffsetData.hours || timeOffsetData.minutes || timeOffsetData.seconds) {
      this.updateRigTimeoffset(solution);
    }
    
    // Mark well as updated when time offset sign is changed
    this._internalUserCommonService.updateEditedWellStatus();
  }

  clearTimeOffset(solution: Solution): void {
    if (!solution?.Id) return;
    
    const solutionKey = solution.Id.toString();
    
    // Clear solution-specific time offset values
    this.solutionTimeOffsetValues.set(solutionKey, {
      sign: '+',
      hours: '',
      minutes: '',
      seconds: ''
    });

    solution.RigTimeOffset = null;
    solution.RigTimeOffsetForBinding = null;
    
    // Mark well as updated when time offset is cleared
    // this._internalUserCommonService.updateEditedWellStatus();
    this.updateSolutionAudit(solution);
  }

  selectedSolutionTimeOffSetValue() {
    if (!this.selectedSolution?.Id) return;
    
    const solutionKey = this.selectedSolution.Id.toString();
    
    // If we already have cached values for this solution, preserve them.
    // The user may have entered values that haven't been persisted to the
    // solution object yet (updateRigTimeoffset API call still in flight).
    // Overwriting here would cause the intermittent loss of time offset values.
    if (this.solutionTimeOffsetValues.has(solutionKey)) {
      const cached = this.solutionTimeOffsetValues.get(solutionKey)!;
      // Sync legacy properties for backward compatibility
      this.timeOffsetSign = cached.sign;
      this.timeOffsetHours = cached.hours;
      this.timeOffsetMinutes = cached.minutes;
      this.timeOffsetSeconds = cached.seconds;
      return;
    }
    
    const offset = this.selectedSolution?.RigTimeOffsetForBinding;
    
    if (offset) {
      const [hours, minutes, seconds] = offset.split(':');
      // INVERTED LOGIC: negative DB value = positive UI sign, positive DB value = negative UI sign
      const sign = this.selectedSolution.RigTimeOffset !== null && this.selectedSolution.RigTimeOffset < 0 ? '+' : '-';
      this.solutionTimeOffsetValues.set(solutionKey, {
        sign: sign,
        hours: hours.replace('-', '').padStart(2, '0'),
        minutes: minutes.padStart(2, '0'),
        seconds: seconds.padStart(2, '0')
      });
      
      // Also update legacy properties for backward compatibility with selected solution
      this.timeOffsetHours = hours.padStart(2, '0');
      this.timeOffsetMinutes = minutes.padStart(2, '0');
      this.timeOffsetSeconds = seconds.padStart(2, '0');
    } else {
      this.solutionTimeOffsetValues.set(solutionKey, {
        sign: '+',
        hours: '',
        minutes: '',
        seconds: ''
      });
      
      // Also clear legacy properties
      this.timeOffsetHours = '';
      this.timeOffsetMinutes = '';
      this.timeOffsetSeconds = '';
    }
  }  

  onSolutionInputChange(value: string, solution: Solution, key: 'StartDepth' | 'EndDepth'): void {
    if (!solution || !solution.Id) return;
    
    const solutionKey = solution.Id.toString();
    
    // Get or initialize the depth values for this solution
    if (!this.solutionDepthValues.has(solutionKey)) {
      this.initializeSolutionDepthValues(solution);
    }
    
    // Update the specific solution's depth value in local cache
    const currentValues = this.solutionDepthValues.get(solutionKey);
    if (currentValues) {
      if (key === 'StartDepth') {
        currentValues.startDepth = value;
      } else {
        currentValues.endDepth = value;
      }
      this.solutionDepthValues.set(solutionKey, currentValues);
      
      // Update header display cache with raw value (don't convert yet)
      this.headerDisplayCache.set(solutionKey, {
        startDepth: currentValues.startDepth || (this.isMetricSystem() ? '0.000' : '0.00'),
        endDepth: currentValues.endDepth || (this.isMetricSystem() ? '0.000' : '0.00')
      });
    }
    
    // Don't convert immediately - let the user finish typing
    // Conversion and storage will happen on blur
  //     if (value) {
  //   this.convertInputToFeetForStorage(Number(value), solution, key, true);
  //   this.updateSolutionAudit(solution);
  // }
  }

  onInputChange(value: string, solution: Solution, key: 'StartDepth' | 'EndDepth'): void {
    if (value) {
      if (key === 'StartDepth') {
        this.startDepth = value;
      } else {
        this.endDepth = value;
      }
      
      // Convert input value to feet for storage if needed
      this.convertInputToFeetForStorage(Number(value), solution, key);
      this.updateSolutionAudit(solution);
    }
  }

  onInputBlur(solution: Solution, key: 'StartDepth' | 'EndDepth'): void {
    if (!solution || !solution.Id) return;
    
    const solutionKey = solution.Id.toString();
    const currentValues = this.solutionDepthValues.get(solutionKey);
    
    if (!currentValues) return;
    
    const inputValue = key === 'StartDepth' ? currentValues.startDepth : currentValues.endDepth;
    const parsed = parseFloat(inputValue);
    const depth = isNaN(parsed) ? null : parsed;

    if (depth !== null) {
      // Convert and save to solution object (this is user input, so trigger edit status)
      this.convertInputToFeetForStorage(depth, solution, key, true);
      
      // Format the display value and update the individual solution's value
      const formatted = this.formatValueForDisplay(depth);
      if (key === 'StartDepth') {
        currentValues.startDepth = formatted;
      } else {
        currentValues.endDepth = formatted;
      }
      this.solutionDepthValues.set(solutionKey, currentValues);
      this.updateSolutionAudit(solution);
    }
  }

  // Convert user input to feet for database storage
  convertInputToFeetForStorage(value: number, solution: Solution, key: 'StartDepth' | 'EndDepth', triggerEditStatus: boolean = true): void {
    if (this.isMetricSystem()) {
      // User entered meters, convert to feet for storage
      this._unitsHandlingService.getVariableInfo(value, key, 'Metric', 'English').subscribe(feetValue => {
        if (solution[key] !== feetValue) {
          solution[key] = feetValue;
          if (triggerEditStatus) {
            this._internalUserCommonService.updateEditedWellStatus();
          }
          // Recalculate depth validation flags immediately
          this._runService.AreDepthsValid(solution);
          // Trigger solution overlap check for the entire run
          this._runService.isSolutionOverlap(this.selectedRun);
          // Emit to update UI
          this._internalUserCommonService.isSolutionUpdated.emit(true);
        }
      });
    } else {
      // User entered feet, store as-is
      if (solution[key] !== value) {
        solution[key] = value;
        if (triggerEditStatus) {
          this._internalUserCommonService.updateEditedWellStatus();
        }
        // Recalculate depth validation flags immediately
        this._runService.AreDepthsValid(solution);
        // Trigger solution overlap check for the entire run
        this._runService.isSolutionOverlap(this.selectedRun);
        // Emit to update UI
        this._internalUserCommonService.isSolutionUpdated.emit(true);
      }
    }
  }

  // Check if current unit system is metric
  isMetricSystem(): boolean {
    return this._internalUserCommonService.selectedWellDataForInternalUser?.UnitSystem === 1;
  }

  formatValueForDisplay(value: number): string {
    if (value == null) return '';
    
    if (this.isMetricSystem()) {
      return value.toFixed(3); // Metric: 3 decimal places
    } else {
      return value.toFixed(2); // English: 2 decimal places
    }
  }

  getServiceName(service: number): string | undefined {
    return MxSSolutionServiceDescriptions.find(x => x.value === service)?.name;
  }

  // Solution-specific depth getters that return individual values for each solution
  getSolutionStartDepth(solution: Solution): string {
    if (!solution) return '';
    
    const solutionKey = solution.Id?.toString() || '';
    
    // Get or initialize the depth values for this solution
    if (!this.solutionDepthValues.has(solutionKey)) {
      this.initializeSolutionDepthValues(solution);
    }
    
    return this.solutionDepthValues.get(solutionKey)?.startDepth || '';
  }

  getSolutionEndDepth(solution: Solution): string {
    if (!solution) return '';
    
    const solutionKey = solution.Id?.toString() || '';
    
    // Get or initialize the depth values for this solution
    if (!this.solutionDepthValues.has(solutionKey)) {
      this.initializeSolutionDepthValues(solution);
    }
    
    return this.solutionDepthValues.get(solutionKey)?.endDepth || '';
  }

  // Initialize depth values for a solution from its stored data (without triggering edit status)
  private initializeSolutionDepthValues(solution: Solution): void {
    const solutionKey = solution.Id?.toString() || '';
    
    if (this.isMetricSystem()) {
      // Use UnitsHandlingService for consistent conversion
      let startDepthDisplay = '';
      let endDepthDisplay = '';
      
      let conversionsCompleted = 0;
      const totalConversions = 2;
      
      if (solution.StartDepth != null) {
        this._unitsHandlingService.getVariableInfo(solution.StartDepth, 'StartDepth', 'English', 'Metric').subscribe(convertedValue => {
          startDepthDisplay = convertedValue?.toFixed(3) || '';
          conversionsCompleted++;
          
          if (conversionsCompleted === totalConversions) {
            this.solutionDepthValues.set(solutionKey, {
              startDepth: startDepthDisplay,
              endDepth: endDepthDisplay
            });
          }
        });
      } else {
        conversionsCompleted++;
      }
      
      if (solution.EndDepth != null) {
        this._unitsHandlingService.getVariableInfo(solution.EndDepth, 'EndDepth', 'English', 'Metric').subscribe(convertedValue => {
          endDepthDisplay = convertedValue?.toFixed(3) || '';
          conversionsCompleted++;
          
          if (conversionsCompleted === totalConversions) {
            this.solutionDepthValues.set(solutionKey, {
              startDepth: startDepthDisplay,
              endDepth: endDepthDisplay
            });
          }
        });
      } else {
        conversionsCompleted++;
      }
      
      // Handle case where both values are null
      if (conversionsCompleted === totalConversions) {
        this.solutionDepthValues.set(solutionKey, {
          startDepth: startDepthDisplay,
          endDepth: endDepthDisplay
        });
      }
    } else {
      // Imperial system - no conversion needed
      const startDepthDisplay = solution.StartDepth?.toFixed(2) || '';
      const endDepthDisplay = solution.EndDepth?.toFixed(2) || '';
      
      this.solutionDepthValues.set(solutionKey, {
        startDepth: startDepthDisplay,
        endDepth: endDepthDisplay
      });
    }
  }

 public isWellLocked(): boolean {
  const well = this._internalUserCommonService.selectedWellDataForInternalUser;
  const currentUser = this._commonService.userInfo?.email?.toLowerCase();
  return !(well?.LockedBy && well?.LockedBy.toLowerCase() === currentUser);
}

  // Handle ShowEnd checkbox change - equivalent to WPF Depth2EndConverter logic
  onShowEndChange(solution: Solution): void {
    if (!solution?.Id) return;
    
    const solutionKey = solution.Id.toString();
    
    if (solution.ShowEnd) {
      // Store original EndDepth value before setting to MaximumDepth (equivalent to WPF OrignalSolution.EndDepth)
      this.originalEndDepthValues.set(solutionKey, solution.EndDepth);
      
      // Set EndDepth to MaximumDepth when ShowEnd is true
      solution.EndDepth = MxSConstant.MaximumDepth;
      
      // Update display values to show "End"
      this.updateDisplayValuesForShowEnd(solution, true);
    } else {
      // Restore original EndDepth value when ShowEnd is false
      const originalValue = this.originalEndDepthValues.get(solutionKey);
      if (originalValue !== undefined) {
        solution.EndDepth = originalValue;
      }
      
      // Update display values to show numeric value
      this.updateDisplayValuesForShowEnd(solution, false);
    }
    
    // Trigger change detection and validation
    this._internalUserCommonService.updateEditedWellStatus();
    
    // Refresh header display to show "End" or numeric value
    this.preloadHeaderDisplayValues(solution);
    this.updateSolutionAudit(solution);
  }

  // Update display values when ShowEnd state changes
  private updateDisplayValuesForShowEnd(solution: Solution, showEnd: boolean): void {
    if (!solution?.Id) return;
    
    const solutionKey = solution.Id.toString();
    
    if (showEnd) {
      // When showing "End", update the cached display value
      const currentValues = this.solutionDepthValues.get(solutionKey);
      if (currentValues) {
        // Keep the current display value but we'll show "End" in UI via ShowEnd property
        this.solutionDepthValues.set(solutionKey, currentValues);
      }
    } else {
      // When showing numeric value, reinitialize from the restored EndDepth
      this.solutionDepthValues.delete(solutionKey);
      this.initializeSolutionDepthValues(solution);
    }
    
    // Clear header cache to force refresh
    this.headerDisplayCache.delete(solutionKey);
  }

  // Initialize ShowEnd property for all solutions based on their EndDepth values (equivalent to WPF logic)
    private initializeShowEndForAllSolutions(enableAutoCheck: boolean = false): void {
    if (!this.selectedRun?.Solutions) return;
    
    this.selectedRun.Solutions.forEach(solution => {
      if (Number(solution.EndDepth) === MxSConstant.MaximumDepth) {

        if (enableAutoCheck && !solution.ShowEnd) {
          solution.ShowEnd = true;
        }
        // Store the original value for change tracking (only if not already stored)
        const solutionKey = solution.Id?.toString();
        if (solutionKey && !this.originalEndDepthValues.has(solutionKey)) {
          this.originalEndDepthValues.set(solutionKey, solution.EndDepth);
        }
      }
    });
  }

  // Get or initialize time offset values for a specific solution
  getSolutionTimeOffsetValues(solution: Solution): { sign: '+' | '-'; hours: number | string; minutes: number | string; seconds: number | string; } {
    if (!solution?.Id) {
      return { sign: '+', hours: '', minutes: '', seconds: '' };
    }
    
    const solutionKey = solution.Id.toString();
    
    if (!this.solutionTimeOffsetValues.has(solutionKey)) {
      // Initialize from solution's RigTimeOffsetForBinding if available
      const offset = solution.RigTimeOffsetForBinding;
      if (offset) {
        const [hours, minutes, seconds] = offset.split(':');
        // INVERTED LOGIC: negative DB value = positive UI sign, positive DB value = negative UI sign
        const sign = solution.RigTimeOffset !== null && solution.RigTimeOffset < 0 ? '+' : '-';
        this.solutionTimeOffsetValues.set(solutionKey, {
          sign: sign,
          hours: hours.replace('-', '').padStart(2, '0'),
          minutes: minutes.padStart(2, '0'),
          seconds: seconds.padStart(2, '0')
        });
      } else {
        this.solutionTimeOffsetValues.set(solutionKey, {
          sign: '+',
          hours: '',
          minutes: '',
          seconds: ''
        });
      }
    }
    
    return this.solutionTimeOffsetValues.get(solutionKey)!;
  }

  // Template getter methods for time offset values
  getSolutionTimeOffsetSign(solution: Solution): '+' | '-' {
    return this.getSolutionTimeOffsetValues(solution).sign;
  }

  getSolutionTimeOffsetHours(solution: Solution): number | string {
    return this.getSolutionTimeOffsetValues(solution).hours;
  }

  getSolutionTimeOffsetMinutes(solution: Solution): number | string {
    return this.getSolutionTimeOffsetValues(solution).minutes;
  }

  getSolutionTimeOffsetSeconds(solution: Solution): number | string {
    return this.getSolutionTimeOffsetValues(solution).seconds;
  }
contextMenuVisible = false;
contextMenuPosition = { x: 0, y: 0 };
currentInput: HTMLInputElement | null = null;
private currentSolution: any = null;

@HostListener('document:click')
hideMenu() {
  this.contextMenuVisible = false;
}

onRightClick(event: MouseEvent, solution?: any) {
  event.preventDefault();
  const input = (event.target as HTMLElement).closest('input') as HTMLInputElement | null;
  if (!input) return;
  this.currentInput = input;
  this.currentSolution = solution || null;
  this.contextMenuPosition = { x: event.clientX, y: event.clientY };
  this.contextMenuVisible = true;
}

cutText() {
  const input = this.currentInput;
  this.contextMenuVisible = false;
  if (!input) return;
  navigator.clipboard.writeText(input.value);
  const fieldName = input.getAttribute('name') as 'StartDepth' | 'EndDepth' | null;
  if (fieldName && this.currentSolution && (fieldName === 'StartDepth' || fieldName === 'EndDepth')) {
    this.onSolutionInputChange('', this.currentSolution, fieldName);
    this.onInputBlur(this.currentSolution, fieldName);
  } else {
    input.value = '';
    input.dispatchEvent(new Event('input'));
  }
}

copyText() {
  if (!this.currentInput) return;
  navigator.clipboard.writeText(this.currentInput.value);
  this.contextMenuVisible = false;
}

async pasteText() {
  const input = this.currentInput;
  const solution = this.currentSolution;
  this.contextMenuVisible = false;
  if (!input) return;
  try {
    const text = await navigator.clipboard.readText();
    const trimmed = text?.trim() ?? '';
    const fieldName = input.getAttribute('name') as 'StartDepth' | 'EndDepth' | null;
    if (fieldName && solution && (fieldName === 'StartDepth' || fieldName === 'EndDepth')) {
      const num = parseFloat(trimmed);
      if (!isNaN(num)) {
        this.onSolutionInputChange(trimmed, solution, fieldName);
        this.onInputBlur(solution, fieldName);
      }
    } else {
      input.value = trimmed;
      input.dispatchEvent(new Event('input'));
    }
    input.focus();
  } catch {
    input.focus();
  }
}

  ngOnDestroy(): void {
    // Unregister pre-save callback
    this._internalUserCommonService.unregisterPreSaveCallback();
    
    this.destroy$.next();
    this.destroy$.complete();
  }

}
