import { CommonModule } from '@angular/common';
import { Component, effect, signal, computed, EventEmitter, OnInit, OnDestroy, HostListener } from '@angular/core';
import {
  FormsModule,
  ReactiveFormsModule,
  UntypedFormBuilder,
  UntypedFormGroup,
} from '@angular/forms';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { Subscription } from 'rxjs';
import { OdisseusToolCodeSection } from 'src/app/models/Odisseus/OdisseusToolCodeSection';
import { Well } from 'src/app/models/Well';
import { AlphabeticalSortPipe } from 'src/app/pipes/aplabatic-sort.pipe';
import { UnitLabelPipe } from 'src/app/pipes/unit-label.pipe';
import { CommonService } from 'src/app/services/common.service';
import { CommunicationService } from 'src/app/services/communication.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { UncertaintyService } from 'src/app/services/uncertainty.service';
import { UnitsHandlingService } from 'src/app/services/units-handling.service';

@Component({
  selector: 'app-uncertainty-properties',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NzFormModule,
    ReactiveFormsModule,
    NzCheckboxModule,
    NzInputModule,
    NzSelectModule,
    AlphabeticalSortPipe,
  ],
  templateUrl: './uncertainty-properties.component.html',
  styleUrl: './uncertainty-properties.component.less',
})
export class UncertaintyPropertiesComponent implements OnInit, OnDestroy {
  // Unit system signal and computed unit label
  unitSystemSignal = signal<number>(0);
  unitLabel = computed(() => (this.unitSystemSignal() === 1 ? 'm' : 'ft'));

  public propertiesform: UntypedFormGroup;
  private lastEnteredEndDepthMap: { [key: string]: string } = {};
  private isConverting: boolean = false; // Flag to prevent multiple conversions
  private subscriptions: Subscription = new Subscription();
  private currentWellId: string | null = null;

  constructor(
    public _internalUserCommonService: InternalUserCommonService,
    public _communicationService: CommunicationService,
    public _commonService: CommonService,
    private fb: UntypedFormBuilder,
    private _unitsHandlingService: UnitsHandlingService,
    public _uncertaintyService: UncertaintyService
  ) {
    this.propertiesform = this.initPropertiesForm();
    // this.updateChackstatus();
    this.uncertaintySelectionChange();
    this.subscribeToolCodeFileChange();
    // Setup unit system monitoring
    this.setupUnitSystemMonitoring();

    // Effect to refresh values when unit system changes - trigger on EVERY change (0 or 1)
    effect(() => {
      const currentUnit = this.unitSystemSignal(); // Read signal to track it
      this.refreshValuesOnUnitSystemChange(); // Always call refresh on any change
    });
  }
  private userClickedDropdown = false;

  markUserInteraction(): void {
    this.userClickedDropdown = true;
  }
  ngOnInit(): void {
    // Subscribe to form changes for well modification tracking
    const toolCodeNameSub = this.propertiesform.get('ToolCodeName')?.valueChanges.subscribe(value => {
      if (this.userClickedDropdown) {
        this.userClickedDropdown = false;
        this._internalUserCommonService.wellModifiedStatus(
          this._internalUserCommonService.selectedWellDataForInternalUser.Id,
          true
        );
      }
    });
    if (toolCodeNameSub) this.subscriptions.add(toolCodeNameSub);

        // Subscribe to uncertainty section updates - following originals.component pattern
    const uncertaintySectionSub = this._uncertaintyService.EmitWellDataChange.subscribe(data => {
      if (data) {
        this.updateWellData();
      }
    });

    if (uncertaintySectionSub) this.subscriptions.add(uncertaintySectionSub);


    // Initialize data from service
    // this.currentWellId = this._internalUserCommonService.selectedWellDataForInternalUser?.Id || null;
    
    // // Get sections from service instead of overriding service state
    // const selectedSection = this._uncertaintyService.toolcodeSection || 
    //   this._internalUserCommonService.selectedWellDataForInternalUser.OdisseusToolCodeSections;
    
    // // Check if this is a new well (no sections) and reset form
    // if (!selectedSection || selectedSection.length === 0) {
    //   this.resetFormForNewWell();
    // }
    
    // Set initial toolcode if available
    if (this._uncertaintyService.toolCodeParams?.length > 0) {
      this.propertiesform.patchValue({
        ToolCodeName: this._uncertaintyService.toolCodeParams[0].ToolCodeName,
      });
    }
    
    this.updateControlStates();
    this.updateShowEndFormValue();



    // Subscribe to section changes
    const sectionSub = this._uncertaintyService.selectedToolcodeSection$.subscribe(selectedRow => {
      if (selectedRow) {
        this.currentWellId = this._internalUserCommonService.selectedWellDataForInternalUser?.Id || null;
        this.updateFormForSection(selectedRow);
      }
      else{
        this.resetFormForNewWell();
      }
    });
    if (sectionSub) this.subscriptions.add(sectionSub);
  }

  ngOnDestroy(): void {
    this.subscriptions.unsubscribe();
  }

  subscribeToolCodeFileChange(): void {
    const toolCodeSub = this._uncertaintyService.emitToolCodeFileChange.subscribe((data) => {
      if (!data) return;
        
        const selectedSection = this._uncertaintyService.selectedSection;
      const toolcodeName = this._uncertaintyService.toolCodeParams?.[0]?.ToolCodeName ?? null;

        if (selectedSection) {
          const sectionExists = this._uncertaintyService.toolcodeSection.findIndex(
            s => s.Id === selectedSection.Id
          );

          if (sectionExists !== -1) {
            this._uncertaintyService.selectedToolcodeSection$.next(selectedSection);
            return;
          }
        }
      this.resetFormWithToolCode(toolcodeName);
    });

    this.subscriptions.add(toolCodeSub);
  }

  private resetFormWithToolCode(toolcodeName: string | null): void {
    this.propertiesform.patchValue(
      {
        Name: [],
        StartDepth: null,
        EndDepth: null,
        ShowEnd: false,
        ToolCodeName: toolcodeName,
      },
      { emitEvent: false }
    );
    this.propertiesform.get('EndDepth')?.enable();
  }

  updateWellData() {
    const newWellId = this._internalUserCommonService.selectedWellDataForInternalUser?.Id;
    const isWellChanged = this.currentWellId !== null && this.currentWellId !== newWellId;
    this.currentWellId = newWellId;
    // Update unit system for new well
    if (isWellChanged) {
      this.unitSystemSignal.set(this._internalUserCommonService.selectedWellDataForInternalUser?.UnitSystem || 0);
    }

    // Reset form if no sections or reload with new data
    if (!this._uncertaintyService.selectedSection) {
      //this.resetFormForNewWell();
    } 
    // else {
    //   // Load the last section from the new well data
    //   const lastSection = this._uncertaintyService.selectedSection[this._uncertaintyService.selectedSection.length - 1];
    //   this.updateFormForSection(lastSection);
    // }

    // Update control states based on new well's lock status
    this.updateControlStates();
  }
  checkLockStatusAndUpdateForm(): boolean {
    const isLocked = this._internalUserCommonService.isWellPropertiesLocked();
    const controlsToToggle = ['Name', 'StartDepth', 'ToolCodeName', 'EndDepth'];

    controlsToToggle.forEach(controlName => {
      const control = this.propertiesform.get(controlName);
      if (control) {
        if (isLocked) {
          control.disable();
        } else {
          control.enable();
        }
      }
    });
    return isLocked;
  }

  private updateControlStates() {
    const isDisabled =
      this._internalUserCommonService.selectedWellDataForInternalUser?.LockedBy?.toLowerCase() !==
      this._commonService.userInfo?.email?.toLowerCase();
    
    if (isDisabled) {
      this.propertiesform.get('Name')?.disable();
      this.propertiesform.get('StartDepth')?.disable();
      this.propertiesform.get('EndDepth')?.disable();
      this.propertiesform.get('ToolCodeName')?.disable();
    } else {
      this.propertiesform.get('Name')?.enable();
      this.propertiesform.get('StartDepth')?.enable();
      this.propertiesform.get('ToolCodeName')?.enable();
      
      // For EndDepth, respect the ShowEnd logic - don't override it
      const showEndValue = this.propertiesform.get('ShowEnd')?.value;
      if (!showEndValue) {
        // Only enable EndDepth if ShowEnd is false
        this.propertiesform.get('EndDepth')?.enable();
      }
      // If ShowEnd is true, leave EndDepth disabled (don't override applyShowEndLogic)
    }
  }

  private initPropertiesForm() {
    return this.fb.group({
      Name: [],
      StartDepth: [null],
      EndDepth: [null],
      ToolCodeName: [null],
      ShowEnd: [false],
    });
  }

  updateShowEndFormValue() {
    const sub = this.propertiesform.get('ShowEnd').valueChanges.subscribe(checked => {
      this.applyShowEndLogic(checked);
    });
    this.subscriptions.add(sub);
  }

  uncertaintySelectionChange() {
    const sub = this._internalUserCommonService.isUncertaintySectionUpdated.subscribe(runChanged => {
      if (runChanged) {
        // Use service state to avoid affecting initial properties
        const selectedSection = this._uncertaintyService.toolcodeSection ||
          this._internalUserCommonService.selectedWellDataForInternalUser.OdisseusToolCodeSections;
        if (!selectedSection || selectedSection.length === 0) {
          this.propertiesform.reset(
            {
              Name: '',
              StartDepth: null,
              EndDepth: null,
              ToolCodeName: null
           
            },
            { emitEvent: false }
          );
        } else {
          this.UpdateValue();
        }
      }
    });
    this.subscriptions.add(sub);
  }

  public UpdateValue() {
    const selectedSection = this._uncertaintyService.toolcodeSection;

    // Initialize lastEnteredEndDepthMap for all sections (preserve actual EndDepth values)
    selectedSection.forEach((section) => {
      if (!this.lastEnteredEndDepthMap[section.Customer]) {
        // Always store the actual EndDepth value, even if ShowEnd is true
        // This preserves the real depth value that was entered
        this.lastEnteredEndDepthMap[section.Customer] = Number(section.EndDepth).toFixed(2);
      }
    });

    // Only update form values for the last section (selected by default) or clear form
    if (selectedSection.length === 0) {
      this.propertiesform.reset();
    } else {
      // Get the last section (like WPF SelectedToolCodeSection = ToolCodeSections.LastOrDefault())
      const lastSection = selectedSection[selectedSection.length - 1];
      this.updateFormForSection(lastSection);
    }
  }

  private updateFormForSection(section: any): void {
  
    
    // Set basic fields first (DO NOT re-initialize unit system monitoring here!)
    this.propertiesform.patchValue(
      {
        [`ShowEnd`]: section.ShowEnd,
        [`Name`]: section.Customer,
        [`ToolCodeName`]: section.ToolCodeName,
      },
      { emitEvent: false }
    );

    // Handle depth fields with unit conversion like run-properties does
    this.updateDepthFieldForDisplay('StartDepth', Number(section.StartDepth));

    if (section.ShowEnd) {
      this.propertiesform.patchValue({ EndDepth: 'End' }, { emitEvent: false });
    } else {
      this.updateDepthFieldForDisplay('EndDepth', Number(section.EndDepth));
    }

    this.applyShowEndLogic(section.ShowEnd);
  }

  // Add method similar to run-properties for proper depth field updates
  private updateDepthFieldForDisplay(fieldName: string, rawValue: number): void {
    const control = this.propertiesform.get(fieldName);
    if (!control || isNaN(rawValue)) {
      return;
    }

    if (this.isMetricSystem()) {
      // Convert from feet (storage) to meters (display) like run-properties does
      this._unitsHandlingService.getVariableInfo(rawValue, fieldName, 'English', 'Metric')
        .subscribe({
          next: (convertedValue) => {
            const displayValue = this.formatValueForDisplay(convertedValue);
            control.setValue(displayValue, { emitEvent: false });
          },
          error: (error) => {
            console.error('🐛 [Properties] Conversion failed for', fieldName, error);
            control.setValue(this.formatValueForDisplay(rawValue), { emitEvent: false });
          }
        });
    } else {
      // Display in feet (no conversion needed)
      const displayValue = this.formatValueForDisplay(rawValue);
      control.setValue(displayValue, { emitEvent: false });
    }
  }

  public isItLoaded: boolean = false;
  public subscribeTheSelectedToolcodeSection(): void {
    const sub = this._internalUserCommonService.selectedSectionSubject.subscribe(
      (data: { selectedSection: OdisseusToolCodeSection; selectedProperty: string }) => {
        this.isItLoaded = false;
        if (data?.selectedSection) {
          const selectedSection = this._uncertaintyService.toolcodeSection;
          // Update form for the specifically selected section
          this.updateFormForSection(data.selectedSection);
          //this._uncertaintyService.toolcodeSection = [...this.selectedSection];
          //this._internalUserCommonService.updateToolcodeSection(this.selectedSection);
        } else {
          this.propertiesform.reset();
        }
      }
    );
    this.subscriptions.add(sub);
  }


  public onEndOfDataBlur(event: any){
  this._internalUserCommonService.updateEditedWellStatus();
    const showEndValue = event?.target.checked;
    if(!showEndValue){
      this.convertInputToFeetForStorage('1000000.00', 'EndDepth');
    }else{
      this.propertiesform.get('EndDepth')?.setValue('End');
      this.storeValueInToolcodeSection('EndDepth', 1000000);
    }
    this.storeValueInToolcodeSection('ShowEnd', showEndValue);
  }

  get uniqueToolCodes() {
    const list = this._uncertaintyService.toolCodeParams || [];
    return list.filter(
      (tool, index, self) => index === self.findIndex(t => t.ToolCodeName === tool.ToolCodeName)
    );
  }

  onUpdatevaluess() {
    this._internalUserCommonService.updateEditedWellStatus();
  }

  // Setup unit system monitoring
  setupUnitSystemMonitoring(): void {
    this.unitSystemSignal.set(
      this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem
    );

    const unitSub = this._internalUserCommonService.unitSystemChanged
      .subscribe((newUnitSystem: number) => {
        if (newUnitSystem !== this.unitSystemSignal()) {
          this.unitSystemSignal.set(newUnitSystem);
        }
      });
    this.subscriptions.add(unitSub);
  }

  // Load uncertainty values for display based on current unit system
  loadUncertaintyValuesForDisplay(): void {
    // Prevent multiple simultaneous conversions
    if (this.isConverting) {
      return;
    }

    this.isConverting = true;
    const currentFormValues = this.propertiesform.value;

    if (this.isMetricSystem()) {
      // Convert from feet (storage) to meters (display) for depth fields
      const conversions: Promise<void>[] = [];
      if (
        currentFormValues.StartDepth != null &&
        currentFormValues.StartDepth !== '' &&
        currentFormValues.StartDepth !== 'End'
      ) {
        const numValue = parseFloat(currentFormValues.StartDepth.toString());
        if (!isNaN(numValue)) {
          const conversionPromise = new Promise<void>((resolve) => {
            this._unitsHandlingService
              .getVariableInfo(numValue, 'Depth', 'English', 'Metric')
              .subscribe(convertedValue => {
                this.propertiesform.patchValue(
                  {
                    StartDepth: this.formatValueForDisplay(convertedValue),
                  },
                  { emitEvent: false }
                );
                resolve();
              });
          });
          conversions.push(conversionPromise);
        }
      }

      if (
        currentFormValues.EndDepth != null &&
        currentFormValues.EndDepth !== '' &&
        currentFormValues.EndDepth !== 'End'
      ) {
        const numValue = parseFloat(currentFormValues.EndDepth.toString());
        if (!isNaN(numValue)) {
          const conversionPromise = new Promise<void>((resolve) => {
            this._unitsHandlingService
              .getVariableInfo(numValue, 'Depth', 'English', 'Metric')
              .subscribe(convertedValue => {
                this.propertiesform.patchValue(
                  {
                    EndDepth: this.formatValueForDisplay(convertedValue),
                  },
                  { emitEvent: false }
                );
                resolve();
              });
          });
          conversions.push(conversionPromise);
        }
      }

      // Reset flag after all conversions complete
      Promise.all(conversions).finally(() => {
        this.isConverting = false;
      });

    } else {
      // Display in feet (no conversion needed) for depth fields
      if (
        currentFormValues.StartDepth != null &&
        currentFormValues.StartDepth !== '' &&
        currentFormValues.StartDepth !== 'End'
      ) {
        const numValue = parseFloat(currentFormValues.StartDepth.toString());
        if (!isNaN(numValue)) {
          this.propertiesform.patchValue(
            {
              StartDepth: this.formatValueForDisplay(numValue),
            },
            { emitEvent: false }
          );
        }
      }

      if (
        currentFormValues.EndDepth != null &&
        currentFormValues.EndDepth !== '' &&
        currentFormValues.EndDepth !== 'End'
      ) {
        const numValue = parseFloat(currentFormValues.EndDepth.toString());
        if (!isNaN(numValue)) {
          this.propertiesform.patchValue(
            {
              EndDepth: this.formatValueForDisplay(numValue),
            },
            { emitEvent: false }
          );
        }
      }

      this.isConverting = false;
    }
  }

  // Method to refresh values when unit system changes
  refreshValuesOnUnitSystemChange(): void {
    // When unit system changes, update the current form values for display
    if (this._uncertaintyService.selectedSection) {
      this.updateFormForSection(this._uncertaintyService.selectedSection);
    } 
  }

  // Add method similar to run-properties for decimal formatting
  private getDecimalFormat(): string {
    const currentUnitSystem = this.unitSystemSignal();
    // UnitSystem: 1 = Metric (3 decimals), 0 = English (2 decimals)
    return currentUnitSystem === 1 ? '0.000' : '0.00';
  }

  private formatValueForDisplay(value: any): string {
    // Handle various input types safely
    if (value == null || value === undefined || value === '') return '';

    // Convert to number if it's a string
    const numValue = typeof value === 'string' ? parseFloat(value) : value;

    // Check if it's a valid number after conversion
    if (isNaN(numValue)) return '';

    const currentUnitSystem = this.unitSystemSignal();
    const decimalPlaces = currentUnitSystem === 1 ? 3 : 2; // Metric=3, English=2
    return numValue.toFixed(decimalPlaces);
  }
FormateDecimals(fieldName: string, event: any): void {
    const formattedValue = this.formatValueForDisplay(event.target.value);
    if (formattedValue !== '') {
        this.propertiesform.patchValue({ [fieldName]: formattedValue });
    }
}
  convertInputToFeetForStorage(value: string, propertyName: string): void {
    if (value === 'End' || value === '') return;
    const numValue = parseFloat(value);
    if (isNaN(numValue)) return;

    if (this.isMetricSystem()) {
      this._unitsHandlingService
        .getVariableInfo(numValue, 'Depth', 'Metric', 'English')
        .subscribe(convertedValue => {
          this.storeValueInToolcodeSection(propertyName, convertedValue);
        });
    } else {
      this.storeValueInToolcodeSection(propertyName, numValue);
    }
  }

  private storeValueInToolcodeSection(propertyName: string, convertedValue: any) {
    if (this._uncertaintyService.selectedSection) {
      const index = this._uncertaintyService.toolcodeSection.findIndex(
        section => section.Id === this._uncertaintyService.selectedSection.Id
      );
      if (index !== -1) {
        this._uncertaintyService.selectedSection[propertyName] = convertedValue;
        this._uncertaintyService.toolcodeSection[index][propertyName] = convertedValue;
      }
    }
  }

  // Check if current unit system is metric
  isMetricSystem(): boolean {
    return this.unitSystemSignal() === 1;
  }

  // Blur handlers for depth fields
  onStartDepthBlur(): void {
     this._internalUserCommonService.wellModifiedStatus(
      this._internalUserCommonService.selectedWellDataForInternalUser.Id,
      true
    );
    const startDepthValue = this.propertiesform.get('StartDepth')?.value;
    if (startDepthValue) {
      this.convertInputToFeetForStorage(startDepthValue.toString(), 'StartDepth');
    }
  }
   onNameBlur(): void {
    this._internalUserCommonService.wellModifiedStatus(
      this._internalUserCommonService.selectedWellDataForInternalUser.Id,
      true
    );
    const nameValue = this.propertiesform.get('Name')?.value;
    if (nameValue && this._uncertaintyService.selectedSection) {
      // Update the Customer property in the selected section
        this._uncertaintyService.selectedSection.Customer = nameValue.toString();
        //this._internalUserCommonService.isUncertaintySectionUpdated.emit(true); 
    }
  }

  onToolCodeChange(toolCodeName: string): void {
    const selectedToolCode = this._uncertaintyService.toolCodeParams?.find(
      tc => tc.ToolCodeName === toolCodeName
    );
    
    if (selectedToolCode) {
      this._uncertaintyService.selectedToolCodeParam = selectedToolCode;
    }
    this.storeValueInToolcodeSection('ToolCodeName', toolCodeName);
    
  }

  onEndDepthBlur(): void {
     this._internalUserCommonService.wellModifiedStatus(
      this._internalUserCommonService.selectedWellDataForInternalUser.Id,
      true
    );
    const endDepthValue = this.propertiesform.get('EndDepth')?.value;
    const customerName = this.propertiesform.get('Name')?.value;
    if (endDepthValue && endDepthValue !== 'End' && customerName) {
      this.lastEnteredEndDepthMap[customerName] = endDepthValue;
      this.convertInputToFeetForStorage(endDepthValue.toString(), 'EndDepth');
    }
  }
  applyShowEndLogic(showEnd: boolean) {
    const endDepthCtrl = this.propertiesform.get('EndDepth');
    const customerName = this.propertiesform.get('Name')?.value;

    if (showEnd) {
      endDepthCtrl?.disable({ emitEvent: false });
      endDepthCtrl?.setValue('End', { emitEvent: false });
    } else {
      endDepthCtrl?.enable({ emitEvent: false });

      // Get the actual EndDepth from the section and convert it properly
      let actualEndDepth: number;
      if (customerName) {
        const section = this._uncertaintyService.selectedSection;
        actualEndDepth = section ? Number(section.EndDepth) : 1000000;

        // Use the same conversion logic as other depth fields
        if (this.isMetricSystem()) {
          this._unitsHandlingService.getVariableInfo(actualEndDepth, 'EndDepth', 'English', 'Metric')
            .subscribe({
              next: (convertedValue) => {
                const displayValue = this.formatValueForDisplay(convertedValue);
                endDepthCtrl?.setValue(displayValue, { emitEvent: false });
                this.lastEnteredEndDepthMap[customerName] = displayValue;
              },
              error: (error) => {
                console.error('🐛 [Properties] EndDepth conversion failed:', error);
                const displayValue = this.formatValueForDisplay(actualEndDepth);
                endDepthCtrl?.setValue(displayValue, { emitEvent: false });
                this.lastEnteredEndDepthMap[customerName] = displayValue;
              }
            });
        } else {
          const displayValue = this.formatValueForDisplay(actualEndDepth);
          endDepthCtrl?.setValue(displayValue, { emitEvent: false });
          this.lastEnteredEndDepthMap[customerName] = displayValue;
        }
      }
    }
  }

  /**
   * Reset form to default values for new wells
   * This only affects the form display, not the global service state
   */
  resetFormForNewWell(): void {
    this.propertiesform.reset({
      Name: '',
      StartDepth: null,
      EndDepth: null,
      ToolCodeName: null,
      ShowEnd: false,
    }, { emitEvent: false });
    
    // Clear the local tracking map as well
    this.lastEnteredEndDepthMap = {};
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

}
