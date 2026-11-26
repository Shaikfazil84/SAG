import { Component, OnInit, OnDestroy, Input, Output, EventEmitter } from '@angular/core';
import { ReactiveFormsModule, UntypedFormBuilder, UntypedFormGroup } from '@angular/forms';
import { Subject, takeUntil } from 'rxjs';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { CommunicationService } from 'src/app/services/communication.service';
import { MxWorkBenchIcarusSol } from 'src/app/enums/MxsWorkBench';
import { WorkbenchService } from '../../workbench.service';
import { MxSShortCollarCorrectionQuadrant } from 'src/app/enums/MxSShortCollarCorrectionQuadrant';
import { InputSidebarComponent } from '../input-sidebar.component';
import { CommonModule } from '@angular/common';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzInputModule } from 'ng-zorro-antd/input';
import { EnumKeyValueListPipe } from 'src/app/pipes/enum-key-value.pipe';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzCollapseModule } from 'ng-zorro-antd/collapse';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzMenuModule } from 'ng-zorro-antd/menu';

@Component({
  selector: 'app-input-caz',
  standalone: true,
  imports: [CommonModule,ReactiveFormsModule,NzFormModule,NzSelectModule,NzInputModule,EnumKeyValueListPipe,NzCheckboxModule,NzCollapseModule,NzButtonModule,NzMenuModule],
  templateUrl: './input-caz.component.html',
  styleUrls: ['./input-caz.component.less']
})

export class InputCazComponent implements OnInit, OnDestroy {
  
  public mxWorkBenchIcarusSol = MxWorkBenchIcarusSol;
  public mxWorkBenchQuadrant = MxSShortCollarCorrectionQuadrant;
  @Input() deferProcessing: boolean;
  @Input() variable: string;
  @Input() cazForm: UntypedFormGroup;
  @Output() processForm: EventEmitter<void> = new EventEmitter<void>();
  
  // Context menu properties
  public showContextMenu: boolean = false;
  public contextMenuPosition = { x: 0, y: 0 };
  public contextMenuField: string = '';
  private contextMenuValue: string = '';
  private hasSelection: boolean = false;
  public hasClipboardData: boolean = false;
  private currentInputElement: HTMLInputElement | null = null;
  private destroy$ = new Subject<void>();

  constructor(public _internalUserCommonService: InternalUserCommonService, public _communicationService: CommunicationService, private fb: UntypedFormBuilder,
    public _workbenchService: WorkbenchService, public _inputSidebarComponent: InputSidebarComponent
  ) {}

  ngOnInit(): void {
    // Load solution data when component initializes
    this.loadSolutionData();

    // Also listen for when workbench data is loaded
    this._workbenchService.isWorkbenchDataLoaded
      .pipe(takeUntil(this.destroy$))
      .subscribe((loaded) => {
        if (loaded) {
          this.loadSolutionData();
          this.updateMSAStates();
        }
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  /**
   * Load CAZ solution data from workbench service
   */
  private loadSolutionData(): void {
    // Priority: receivedSelectedSolution (from navigation) > selectedWellData.Runs[0].Solutions[0]
    const solution = this._workbenchService.receivedSelectedSolution || 
                     this._workbenchService.selectedWellData?.Runs?.[0]?.Solutions?.[0];
    const wellData = this._workbenchService.selectedWellData;
    
    if (solution && this.cazForm) {
      // Initialize Reference Offset Values to 0 (matching WPF ResetDeltaValues behavior)
      // WPF: CazandraWorkBenchController.ResetDeltaValues() sets DeltaBe=0, DeltaDip=0
      // These are runtime UI offsets, NOT persisted in database
      // Purpose: Apply temporary corrections to ALL reference surveys before calculation
      this.cazForm.get('deltaBe')?.setValue(0, { emitEvent: false });
      this.cazForm.get('deltaDip')?.setValue('0.000', { emitEvent: false });
      
      // Load OSS values section
      if (solution.DBx !== undefined) {
        let control = this.cazForm.get('DBx') || this.cazForm.get('dBx') || this.cazForm.get('dbx');
        control?.setValue(Math.round(Number(solution.DBx)).toString(), { emitEvent: false });
      }
      if (solution.DBy !== undefined) {
        let control = this.cazForm.get('DBy') || this.cazForm.get('dBy') || this.cazForm.get('dby');
        control?.setValue(Math.round(Number(solution.DBy)).toString(), { emitEvent: false });
      }
      if (solution.DBz !== undefined) {
        let control = this.cazForm.get('DBz') || this.cazForm.get('dBz') || this.cazForm.get('dbz');
        control?.setValue(Math.round(Number(solution.DBz)).toString(), { emitEvent: false });
      }
      
      // Load scale factors
      if (solution.SFBx !== undefined) this.cazForm.get('SFBx')?.setValue(Number(solution.SFBx).toFixed(3), { emitEvent: false });
      if (solution.SFBy !== undefined) this.cazForm.get('SFBy')?.setValue(Number(solution.SFBy).toFixed(3), { emitEvent: false });
      
      // Load Quadrant settings
      if (solution.RawdataQuadrant !== undefined) this.cazForm.get('RawdataQuadrant')?.setValue(solution.RawdataQuadrant, { emitEvent: false });
      if (solution.TFCQuadrant !== undefined) this.cazForm.get('TFCQuadrant')?.setValue(solution.TFCQuadrant, { emitEvent: false });
      if (solution.TransXYQuadrant !== undefined) this.cazForm.get('TransXYQuadrant')?.setValue(solution.TransXYQuadrant, { emitEvent: false });
      if (solution.SFEQuadrant !== undefined) this.cazForm.get('SFEQuadrant')?.setValue(solution.SFEQuadrant, { emitEvent: false });
      if (solution.DIYQuadrant !== undefined) this.cazForm.get('DIYQuadrant')?.setValue(solution.DIYQuadrant, { emitEvent: false });
      
      let control = this.cazForm.get('ConsecutiveStation') || this.cazForm.get('consecutiveStation') || this.cazForm.get('consecStations');
      if (control && !control.dirty) {
        // Use Cazandra's own consecutive stations value, not the shared service value
        const consecStationsValue = solution.ConsecutiveStation || 9;
        control.setValue(consecStationsValue, { emitEvent: false });
      }
      
      if (solution.CazandraSolution !== undefined) this.cazForm.get('CazandraSolution')?.setValue(solution.CazandraSolution, { emitEvent: false });
    if (solution.ApplyBGMisalignment !== undefined) {
      this.cazForm.get('ApplyBGMisalignment')?.setValue(solution.ApplyBGMisalignment, { emitEvent: false });
      if (solution.ApplyBGMisalignment) {
        this.cazForm.get('BGMisalignment')?.enable({ emitEvent: false });
      } else {
        this.cazForm.get('BGMisalignment')?.disable({ emitEvent: false });
      }
    }
    if (solution.BGMisalignment !== undefined) this.cazForm.get('BGMisalignment')?.setValue(Number(solution.BGMisalignment).toFixed(3), { emitEvent: false });
    if (solution.ApplyBzOffset !== undefined) {
      this.cazForm.get('ApplyBzOffset')?.setValue(solution.ApplyBzOffset, { emitEvent: false });
      if (solution.ApplyBzOffset) {
        this.cazForm.get('BzOffset')?.enable({ emitEvent: false });
      } else {
        this.cazForm.get('BzOffset')?.disable({ emitEvent: false });
      }
    }
      if (solution.BzOffset !== undefined) this.cazForm.get('BzOffset')?.setValue(solution.BzOffset, { emitEvent: false });
    if (solution.UseIcarusGz !== undefined) this.cazForm.get('UseIcarusGz')?.setValue(solution.UseIcarusGz, { emitEvent: false });
    }
  }

  /**
   * Update MSA states for excluded and ignored surveys
   */
  private updateMSAStates(): void {
    const solution = this._workbenchService.selectedWellData?.Runs?.[0]?.Solutions?.[0];
    
    if (!solution) return;

    // Determine which CAZ data to update based on variable name
    let excludedSurveys = '';
    let ignoredSurveys = '';
    
    if (this.variable === 'cazOneData') {
      excludedSurveys = solution.CazandraExcludedSurveys || '';
      ignoredSurveys = solution.CazandraIngoredSurveys || '';
    } else if (this.variable === 'cazTwoData') {
      excludedSurveys = solution.CazandraExcludedSurveys || '';
      ignoredSurveys = solution.CazandraIngoredSurveys || '';
    }

    // Update excluded surveys (MSA State = 1)
    if (excludedSurveys) {
      const excludedList = this.parseSurveyString(excludedSurveys);
      excludedList.forEach(survey => {
        this.setMSAStateForSurveys(survey, 1);
      });
    }

    // Update ignored surveys (MSA State = 2)
    if (ignoredSurveys) {
      const ignoredList = this.parseSurveyString(ignoredSurveys);
      ignoredList.forEach(survey => {
        this.setMSAStateForSurveys(survey, 2);
      });
    }
  }

  /**
   * Parse survey string into array of survey objects
   */
  private parseSurveyString(surveyString: string): any[] {
    if (!surveyString) return [];
    
    return surveyString.split(',').map(item => {
      const [dateTime, depth] = item.split('|');
      return {
        dateTime: dateTime?.trim(),
        depth: parseFloat(depth?.trim())
      };
    }).filter(survey => survey.dateTime && !isNaN(survey.depth));
  }

  /**
   * Set MSA state for surveys across all CAZ data tabs
   */
  private setMSAStateForSurveys(survey: any, msaState: number): void {
    const cazData = this.variable === 'cazOneData' ? 
      this._workbenchService.cazOneFilteredData : 
      this._workbenchService.cazTwoFilteredData;

    if (!cazData) return;
    
    const serviceName = this.variable === 'cazOneData' ? 'Caz1' : 'Caz2';

    // Update Input surveys 
    cazData.InputSurveys?.forEach(inputSurvey => {
      if (this.isSurveyMatch(inputSurvey, survey)) {
        inputSurvey.msaState = msaState;
        
        // Store MSA State change to preserve during pump filter reload (matching WPF UpdateMsaState)
        this._workbenchService.storeMsaStateChange(serviceName, inputSurvey.depth, inputSurvey.dateTime, msaState);
      }
    });

    // Update Raw Data surveys
    cazData.RawDatas?.forEach(rawData => {
      if (this.isSurveyMatch(rawData, survey)) {
        rawData.msaState = msaState;
      }
    });

    // Update TFC surveys
    cazData.TfcDatas?.forEach(tfcData => {
      if (this.isSurveyMatch(tfcData, survey)) {
        tfcData.msaState = msaState;
      }
    });

    // Update Trans XY surveys
    cazData.TransDatas?.forEach(txyData => {
      if (this.isSurveyMatch(txyData, survey)) {
        txyData.msaState = msaState;
      }
    });

    // Update SFE surveys
    cazData.SfeDatas?.forEach(sfeData => {
      if (this.isSurveyMatch(sfeData, survey)) {
        sfeData.msaState = msaState;
      }
    });

    // Update OSS surveys (if available)
    cazData.OssDatas?.forEach(ossData => {
      if (this.isSurveyMatch(ossData, survey)) {
        ossData.msaState = msaState;
      }
    });
  }

  /**
   * Check if survey matches by comparing depth and datetime
   */
  private isSurveyMatch(dataRow: any, targetSurvey: any): boolean {
    // Try different depth property names
    const dataDepth = dataRow?.depth || dataRow?.Depth || dataRow?.MD || dataRow?.md;
    const targetDepth = targetSurvey?.depth || targetSurvey?.Depth || targetSurvey?.MD || targetSurvey?.md;
    
    if (dataDepth === undefined || targetDepth === undefined) {
      return false;
    }
    
    // Compare depths with small tolerance for floating point precision
    return Math.abs(dataDepth - targetDepth) < 0.001;
  }

  onApplyCheck($event, input: string) {
    if ($event === true) {
      this.cazForm.get(input).enable();
    } else {
      this.cazForm.get(input).disable();
    }
  }

  public isInvalid(controlName: string) {
    const control = this.cazForm.get(controlName);
    return control && control.dirty && control.invalid;
  }

  submitCazForm() {
    // Check if there's a calculation error for this tab
    const tabName = this.variable === 'cazOneData' ? 'Caz1' : 'Caz2';
    const calculationError = this._workbenchService.hasCalculationError.get(tabName);
    
    if (calculationError) {
      // Show the same error popup without making API call
      this._workbenchService.showCalculationErrorPopup(calculationError, tabName);
      return;
    }
    
    const consecStationsValue = this.cazForm.get('consecStations')?.value || 0;
    
    // Validate minimum value
    if (consecStationsValue < 5) {
      // Mark the control as touched to show validation error
      this.cazForm.get('consecStations')?.markAsTouched();
      return;
    }

    // Store the consecutive stations value to preserve it during solution updates
    const currentConsecStations = this.cazForm.get('consecStations')?.value;

    // WPF: DeltaBe and DeltaDip are runtime-only UI offsets
    // They are applied to reference surveys BEFORE calculation (via cazandraSettings payload)
    // They are NOT persisted to well properties or solution properties
    // The backend applies these offsets when processing the calculation request
    
    // Preserve the consecutive stations value by temporarily storing it
    const preserveConsecStations = () => {
      setTimeout(() => {
        if (currentConsecStations && this.cazForm.get('consecStations')?.value !== currentConsecStations) {
          this.cazForm.get('consecStations')?.setValue(currentConsecStations, { emitEvent: false });
        }
      }, 100);
    };
    
    // Call preserve function after processing
    preserveConsecStations();
    
    this.processForm.emit();
  }

  formatInputValue(event: any, decimal: number = 3, formControlName?: string): void {
    const inputValue = event.target.value;
    if (inputValue === '' || inputValue === null || inputValue === undefined) {
      const defaultValue = (0).toFixed(decimal);
      event.target.value = defaultValue;
      if (formControlName) {
        this.cazForm.get(formControlName)?.setValue(defaultValue);
      }
    } else if (!isNaN(parseFloat(inputValue))) {
      const formattedValue = parseFloat(inputValue).toFixed(decimal);
      event.target.value = formattedValue;
      if (formControlName) {
        this.cazForm.get(formControlName)?.setValue(formattedValue);
      }
    } else {
      const defaultValue = (0).toFixed(decimal);
      event.target.value = defaultValue;
      if (formControlName) {
        this.cazForm.get(formControlName)?.setValue(defaultValue);
      }
    }
    this.onChangeProcessForm()
  }

  onChangeProcessForm() {
    if (!this._inputSidebarComponent.deferProcessing) {
      this._inputSidebarComponent.requestProcessing()
    }
  }

  convertToDecimal(value?: string | number, decimal: number = 0, controlName: string = 'BzOffset') {
    const control = this.cazForm?.get(controlName);
    const rawValue = value !== undefined ? value : control?.value;

    if (rawValue === '' || rawValue === null || rawValue === undefined) {
      const defaultValue = (0).toFixed(decimal);
      control?.setValue(defaultValue);
    } else if (typeof rawValue === 'string') {
      const parsed = parseFloat(rawValue);
      if (!isNaN(parsed)) {
        const roundedValue = Number(parsed.toFixed(decimal));
        control?.setValue(roundedValue.toFixed(decimal));
      } else {
        const defaultValue = (0).toFixed(decimal);
        control?.setValue(defaultValue);
      }
    } else if (typeof rawValue === 'number') {
      const roundedValue = Number(rawValue.toFixed(decimal));
      control?.setValue(roundedValue.toFixed(decimal));
    } else {
      const defaultValue = (0).toFixed(decimal);
      control?.setValue(defaultValue);
    }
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
          this.cazForm.get(this.contextMenuField)?.setValue(newValue);
        } else {
          this.cazForm.get(this.contextMenuField)?.setValue('');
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
        const control = this.cazForm.get(this.contextMenuField);
        if (control) {
          control.setValue(trimmed);
          control.markAsDirty();
          this.onChangeProcessForm();
        }
      } catch (err) {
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

