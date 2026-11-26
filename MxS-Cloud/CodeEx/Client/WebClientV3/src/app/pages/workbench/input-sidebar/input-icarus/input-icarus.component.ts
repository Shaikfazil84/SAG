import { Component, OnInit, OnDestroy, Input, Output, EventEmitter } from '@angular/core';
import { FormGroup, ReactiveFormsModule, UntypedFormBuilder, UntypedFormGroup } from '@angular/forms';
import { Subject, takeUntil } from 'rxjs';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { CommunicationService } from 'src/app/services/communication.service';
import { WorkbenchService } from '../../workbench.service';
import { FormatHelper } from 'src/app/utilities/formatHelper';
import { InputSidebarComponent } from '../input-sidebar.component';
import { CommonModule } from '@angular/common';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzCollapseModule } from 'ng-zorro-antd/collapse';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzMenuModule } from 'ng-zorro-antd/menu';

@Component({
  selector: 'app-input-icarus',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, NzFormModule, NzCollapseModule, NzInputModule, NzSelectModule, NzButtonModule, NzMenuModule],
  templateUrl: './input-icarus.component.html',
  styleUrls: ['./input-icarus.component.less'],
})

export class InputIcarusComponent implements OnInit, OnDestroy {

  public inputData: any = null;
  public lockSelectLatitude: boolean = true;
  public isDecimalBtnActive: boolean = false;
  private defaultGravityValue: number;
  private hasProbeChanged: boolean = false;
  private manualGravityValue: number | null = null; // Store user's manual gravity value (WPF: _mannulGravityValue)
  private isLoadingSolutionData: boolean = false; // Flag to prevent recalculation during load
  private previousProbeValue: string = '';
  private destroy$ = new Subject<void>();
  @Input() deferProcessing: boolean;
  @Input() icarusForm: UntypedFormGroup;
  @Output() processForm: EventEmitter<void> = new EventEmitter<void>();
  
  // Context menu properties
  public showContextMenu: boolean = false;
  public contextMenuPosition = { x: 0, y: 0 };
  public contextMenuField: string = '';
  private contextMenuValue: string = '';
  private hasSelection: boolean = false;
  public hasClipboardData: boolean = false;
  private currentInputElement: HTMLInputElement | null = null;

  constructor(
    public _internalUserCommonService: InternalUserCommonService,
    public _communicationService: CommunicationService,
    private fb: UntypedFormBuilder,
    public _workbenchService: WorkbenchService,
    public _inputSidebarComponent: InputSidebarComponent
  ) { }

  ngOnInit(): void {
    this._communicationService
      .getWBData('WBSidebarIcarus')
      .pipe(takeUntil(this.destroy$))
      .subscribe((data) => {
        this.inputData = data;
        this.loadSolutionData();
      });

    // Also listen for when workbench data is loaded
    this._workbenchService.isWorkbenchDataLoaded
      .pipe(takeUntil(this.destroy$))
      .subscribe((loaded) => {
        if (loaded && this.inputData) {
          this.loadSolutionData();
        }
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  private loadSolutionData(): void {
    // Priority: receivedSelectedSolution (from navigation) > selectedWellData.Runs[0].Solutions[0]
    const solution = this._workbenchService.receivedSelectedSolution || 
                     this._workbenchService.selectedWellData?.Runs?.[0]?.Solutions?.[0];
    if (solution && this.icarusForm) {
      // Set flag to prevent handlers from recalculating during load
      this.isLoadingSolutionData = true;
      
      // Don't overwrite form values if user has made changes (form is dirty)
      // if (this.icarusForm.dirty) {
      //  return; // Preserve user changes
      // }
      
      // Load OSS values
      if (solution.IcarusDGx !== undefined) this.icarusForm.get('icarusDGx')?.setValue(Number(solution.IcarusDGx).toFixed(4));
      if (solution.IcarusDGy !== undefined) this.icarusForm.get('icarusDGy')?.setValue(Number(solution.IcarusDGy).toFixed(4));
      if (solution.IcarusDGz !== undefined) this.icarusForm.get('icarusDGz')?.setValue(Number(solution.IcarusDGz).toFixed(4));
      if (solution.IcarusSFGx !== undefined) this.icarusForm.get('icarusSFGx')?.setValue(Number(solution.IcarusSFGx).toFixed(3));
      if (solution.IcarusSFGy !== undefined) this.icarusForm.get('icarusSFGy')?.setValue(Number(solution.IcarusSFGy).toFixed(3));
      
      // Load other values  
      if (solution.TheoreticGravity !== undefined && solution.TheoreticGravity !== null) {
        const gravityValue = Number(solution.TheoreticGravity);
        this.defaultGravityValue = gravityValue; // Store solution gravity as default
        this.icarusForm.get('TheorerticGravity')?.setValue(gravityValue.toFixed(4));
        this._workbenchService.gravity = gravityValue;
      } else {
        // If no gravity in solution, set a default that makes sense
        const fallbackGravity = 1.0000;
        this.defaultGravityValue = fallbackGravity;
        this.icarusForm.get('TheorerticGravity')?.setValue(fallbackGravity.toFixed(4));
        this._workbenchService.gravity = fallbackGravity;
      }
            const consecStationsControl = this.icarusForm.get('consecStations');
      if (consecStationsControl && !consecStationsControl.dirty) {
        // Use Icarus's own consecutive stations value, not the shared service value
        const consecStationsValue = solution.IcarusStationsCount || 9;
        consecStationsControl.setValue(consecStationsValue);
      }
      if (solution.IcarusLatitudeType !== undefined && this.inputData?.gravity?.latitude) {
        const latitudeOption = this.inputData.gravity.latitude.find(lat => lat.id === solution.IcarusLatitudeType.toString());
        if (latitudeOption) {
          // Set the ID value (not name) as that's what the dropdown expects
          this.icarusForm.get('IcarusLatitudeType')?.setValue(latitudeOption.id);
        }
      }
      
      // Load latitude values (format them to geo latitude string)
      if (solution.IcarusCalibrationLatitude !== undefined) {
        const formattedCalibLat = solution.IcarusCalibrationLatitude ? 
          FormatHelper.ToGeoLatitudeString(solution.IcarusCalibrationLatitude.toString(), false) : 
          "0° 0' 0.0000\" N";
        this.icarusForm.get('calibrationLatitude')?.setValue(formattedCalibLat);
      }
      
      if (solution.IcarusWellLatitude !== undefined) {
        // If IcarusWellLatitude is 0/falsy, fall back to the well's geographic latitude
        // (matches WPF where solution.IcarusWellLatitude is populated from well.Latitude)
        let wellLat = solution.IcarusWellLatitude;
        if (!wellLat && this._workbenchService.selectedWellData?.Latitude) {
          wellLat = this._workbenchService.selectedWellData.Latitude;
          // Also update the solution so gravity calculations use it
          solution.IcarusWellLatitude = wellLat;
        }
        const formattedWellLat = wellLat ? 
          FormatHelper.ToGeoLatitudeString(wellLat.toString(), false) : 
          "0° 0' 0.0000\" N";
        this.icarusForm.get('wellLatitude')?.setValue(formattedWellLat);
      }
      
      // Load probe type (IcarusToolType is boolean: true = DEP/PCDx/DM/PM3, false = PM/Other)
      if (solution.IcarusToolType !== undefined && this.inputData?.gravity?.probe) {
        const probeName = solution.IcarusToolType ? 'DEP/PCDx/DM/PM3' : 'PM/Other';
        const probeOption = this.inputData.gravity.probe.find(p => p.name === probeName);
        
        if (probeOption) {
          this.icarusForm.get('probe')?.setValue(probeOption.name);
          // Initialize previousProbeValue with the loaded value
          this.previousProbeValue = probeOption.name;
        }
      }
      
      // Sync excluded and ignored surveys to workbench icarus data
      if (this._workbenchService.IcarusInputData?.Runs?.[0]?.Solutions?.[0]) {
        if (solution.IcarusExcludedSurveys) {
          this._workbenchService.IcarusInputData.Runs[0].Solutions[0].IcarusExcludedSurveys = solution.IcarusExcludedSurveys;
        }
        if (solution.IcarusIngoredSurveys) {
          this._workbenchService.IcarusInputData.Runs[0].Solutions[0].IcarusIngoredSurveys = solution.IcarusIngoredSurveys;
        }
      }
      
      // Update MSA states for excluded and ignored surveys
      this.updateMSAStates(solution);
      
      // Clear loading flag after everything is loaded
      this.isLoadingSolutionData = false;
    }
  }

  /**
   * Update MSA states for excluded and ignored surveys
   */
  private updateMSAStates(solution: any): void {
    // Parse excluded surveys and set MSA state to Excluded (1)
    if (solution.IcarusExcludedSurveys) {
      const excludedSurveys = this.parseSurveyString(solution.IcarusExcludedSurveys);
      this.setMSAStateForSurveys(excludedSurveys, 1); // Excluded
    }

    // Parse ignored surveys and set MSA state to Ignored (2)  
    if (solution.IcarusIngoredSurveys) {
      const ignoredSurveys = this.parseSurveyString(solution.IcarusIngoredSurveys);
      this.setMSAStateForSurveys(ignoredSurveys, 2); // Ignored
    }
  }

  /**
   * Parse survey string format: "2015-12-12 12:12:12|134.00000000000,2015-12-12 15:09:53|225.00000000000"
   */
  private parseSurveyString(surveyString: string): any[] {
    if (!surveyString) return [];
    
    return surveyString.split(',').map(survey => {
      const [datetime, depth] = survey.split('|');
      return {
        datetime: datetime.trim(),
        depth: parseFloat(depth)
      };
    });
  }

  /**
   * Set MSA state for matching surveys across all data arrays
   */
  private setMSAStateForSurveys(surveys: any[], msaState: number): void {
    if (!this._workbenchService.icarusFilteredData) return;

    surveys.forEach(survey => {
      // Update Input surveys (note: Input tab uses MsaState with capital M)
      this._workbenchService.icarusFilteredData.InputSurveys?.forEach(inputSurvey => {
        if (this.isSurveyMatch(inputSurvey, survey)) {
          inputSurvey.MsaState = msaState;  // Capital M for Input tab
          inputSurvey.msaState = msaState;  // Also set lowercase for consistency
          
          // Store MSA State change to preserve during pump filter reload (matching WPF UpdateMsaState)
          this._workbenchService.storeMsaStateChange('Icarus', inputSurvey.Depth, inputSurvey.DateTime, msaState);
        }
      });

      // Update Raw data
      this._workbenchService.icarusFilteredData.RawDatas?.forEach(rawData => {
        if (this.isSurveyMatch(rawData, survey)) {
          rawData.msaState = msaState;
        }
      });

      // Update TFC data
      this._workbenchService.icarusFilteredData.TfcDatas?.forEach(tfcData => {
        if (this.isSurveyMatch(tfcData, survey)) {
          tfcData.msaState = msaState;
        }
      });

      // Update Trans XY data
      this._workbenchService.icarusFilteredData.TxyDatas?.forEach(txyData => {
        if (this.isSurveyMatch(txyData, survey)) {
          txyData.msaState = msaState;
        }
      });

      // Update SFE data
      this._workbenchService.icarusFilteredData.SfeDatas?.forEach(sfeData => {
        if (this.isSurveyMatch(sfeData, survey)) {
          sfeData.msaState = msaState;
        }
      });

      // Update OSS data
      this._workbenchService.icarusFilteredData.DiyDatas?.forEach(ossData => {
        if (this.isSurveyMatch(ossData, survey)) {
          ossData.msaState = msaState;
        }
      });
    });
  }

  /**
   * Check if survey matches by comparing depth and datetime
   */
  private isSurveyMatch(surveyData: any, targetSurvey: any): boolean {
    // Try different depth property names (Input surveys use different property names)
    const surveyDepth = surveyData?.depth || surveyData?.Depth || surveyData?.MD || surveyData?.md;
    const targetDepth = targetSurvey?.depth || targetSurvey?.Depth || targetSurvey?.MD || targetSurvey?.md;
    const surveyDateTime = surveyData?.DateTime || surveyData?.dateTime;
    const targetDateTime = targetSurvey?.datetime;
    
    // Compare by depth (with tolerance)
    if (surveyDepth !== undefined && targetDepth !== undefined) {
      const depthDiff = Math.abs(surveyDepth - targetDepth);
      const depthMatch = depthDiff < 0.001;
      
      // If datetime is available, match by BOTH depth and datetime
      if (surveyDateTime && targetDateTime) {
        const normalizedSurveyDateTime = surveyDateTime.replace('T', ' ').trim();
        const normalizedTargetDateTime = targetDateTime.trim();
        const dateTimeMatch = normalizedSurveyDateTime === normalizedTargetDateTime;
        return depthMatch && dateTimeMatch;
      }
      
      // Fallback to depth-only match if datetime not available
      return depthMatch;
    }
    
    return false;
  }

  onGravityClickHandler($event) {
    $event.stopPropagation();
  }

  /**
   * Store manual gravity value when user edits it in OSS/Manual mode
   * This allows restoring the value when switching back from Probe mode
   */
  onGravityChangeHandler($event: any) {
    const gravityControl = this.icarusForm.get('TheorerticGravity');
    const currentIcarusToolType = this._workbenchService.receivedSelectedSolution?.IcarusToolType || true;
    
    // Only store if in OSS/Manual mode (IcarusToolType = true)
    if (currentIcarusToolType === true && gravityControl.value) {
      const gravityValue = parseFloat(gravityControl.value);
      if (!isNaN(gravityValue)) {
        this.manualGravityValue = gravityValue;
        this._workbenchService.gravity = gravityValue;
        
        // Update solution
        if (this._workbenchService.receivedSelectedSolution) {
          this._workbenchService.receivedSelectedSolution.TheoreticGravity = gravityValue;
        }
      }
    }
  }

probeChangeHandler($event: string) {
  const probeControl = this.icarusForm.get('probe');
  const gravityControl = this.icarusForm.get("TheorerticGravity");
  const latitudeTypeControl = this.icarusForm.get('IcarusLatitudeType');
  const calibLatControl = this.icarusForm.get('calibrationLatitude');
  const wellLatControl = this.icarusForm.get('wellLatitude');

  // Update the previous probe value
  this.previousProbeValue = $event;

  this.lockSelectLatitude = !$event.toLowerCase().includes('pm/other');

  const newIcarusToolType = this.lockSelectLatitude;
  
  if (!this.isLoadingSolutionData) {
    if (this._workbenchService.receivedSelectedSolution) {
      this._workbenchService.receivedSelectedSolution.IcarusToolType = newIcarusToolType;
    }
    
    if (this._workbenchService.selectedWellData?.Runs?.[0]?.Solutions?.[0]) {
      this._workbenchService.selectedWellData.Runs[0].Solutions[0].IcarusToolType = newIcarusToolType;
    }
  }

  // For DEP/PCDx/DM/PM3 (Manual/OSS mode): restore gravity immediately
  // For PM/Other: gravity will be calculated by selectLatChangeHandler below
  if (!this.isLoadingSolutionData && newIcarusToolType === true) {
    const gravityValue = this.manualGravityValue !== null ? this.manualGravityValue : this.defaultGravityValue;
    gravityControl.setValue(gravityValue.toFixed(4));
    this._workbenchService.gravity = gravityValue;
    
    if (this._workbenchService.receivedSelectedSolution) {
      this._workbenchService.receivedSelectedSolution.TheoreticGravity = gravityValue;
    }
  }

  if (this.lockSelectLatitude) {
    gravityControl.enable();
    latitudeTypeControl.disable();
    wellLatControl.disable();
    
    if (this.hasProbeChanged) {
      calibLatControl.enable();
    } else {
      calibLatControl.disable();
    }
  } else {
    gravityControl.disable();
    latitudeTypeControl.enable();
    wellLatControl.enable();
    this.hasProbeChanged = true;

    // Enable calibrationLatitude only if Custom (id="0") is selected
    const selectedLatitudeType = latitudeTypeControl.value;
    if (selectedLatitudeType === "0") {
      calibLatControl.enable();
    } else {
      calibLatControl.disable();
    }

    // Trigger latitude change cascade to set calibration latitude from preset
    // and calculate gravity.
    if (!this.isLoadingSolutionData) {
      this.selectLatChangeHandler(latitudeTypeControl.value || '0');
    }
  }
}

  selectLatChangeHandler($event: string) {
  const calibLatControl = this.icarusForm.get('calibrationLatitude');
  const latitudeKey = $event.toLowerCase();
  
  if ($event === "0" && !this.lockSelectLatitude) {
    calibLatControl.enable();
  } else {
    calibLatControl.disable();
  }

  if (this.isDecimalBtnActive) {
    calibLatControl.setValue(
      $event === "0"
        ? calibLatControl.value
        : this.inputData.gravity[latitudeKey]?.calibrationLatitudeDeci
    );
  } else {
    calibLatControl.setValue(
      this.inputData.gravity[latitudeKey]?.calibrationLatitudeDeg
    );
  }

  const currentIcarusToolType = this._workbenchService.receivedSelectedSolution?.IcarusToolType;
  if (currentIcarusToolType === false) {
    const calculatedGravity = this.getTheoreticalGravity(this.isDecimalBtnActive);
    this._workbenchService.gravity = calculatedGravity;
    this.icarusForm.controls["TheorerticGravity"].setValue(
      calculatedGravity.toFixed(4)
    );
    
    // Update solution
    if (this._workbenchService.receivedSelectedSolution) {
      this._workbenchService.receivedSelectedSolution.TheoreticGravity = calculatedGravity;
      this._workbenchService.receivedSelectedSolution.IcarusLatitudeType = parseInt($event);
      
      // Update calibration latitude from selected type
      const calibLatValue = calibLatControl.value;
      const calibLatDecimal = FormatHelper.ParseGeoLatitudeToDouble(calibLatValue);
      this._workbenchService.receivedSelectedSolution.IcarusCalibrationLatitude = Math.abs(calibLatDecimal);
    }
  }
}

  /**
   * Calculate theoretical gravity using International Gravity Formula (1980)
   * Only called in Probe mode (IcarusToolType = false)
   */
  getTheoreticalGravity(isDecimal: boolean): number {
    const { calibrationLatitude, wellLatitude } = this.icarusForm.controls;
    let g: number = this.defaultGravityValue;
    let lat_cali: number = Number(FormatHelper.GetTheoreticalGravity(calibrationLatitude.value, isDecimal)) * Math.PI / 180.0;
    let lat_rad: number = Number(FormatHelper.GetTheoreticalGravity(wellLatitude.value, isDecimal)) * Math.PI / 180.0;
    
    // If latitudes are identical, return default
    if (lat_cali === lat_rad) {
      return g;
    }
    
    // Calculate gravity at calibration latitude
    let g_cali: number = (1 + 0.0052884 * Math.pow(Math.sin(lat_cali), 2) -
      0.0000059 * Math.pow(Math.sin(2 * lat_cali), 2)) * 978.049 / 980.0;
    
    // Calculate gravity at well latitude
    g = (1 + 0.0052884 * Math.pow(Math.sin(lat_rad), 2) - 0.0000059 * Math.pow(Math.sin(2 * lat_rad), 2)) *
      978.049 / 980.0;
    
    // Return ratio
    return g / g_cali;
  }

  /**
   * Convert latitude string (DMS or decimal) to decimal degrees
   * Supports formats: "45° 30' 15.5\" N" or "45.50431111 N"
   */
  private convertLatitudeToDecimal(latitudeStr: string): number {
    if (!latitudeStr || latitudeStr.trim() === '') {
      return 0;
    }
    
    // Check if already decimal format (e.g., "45.50431111 N")
    const decimalMatch = latitudeStr.match(/^([+-]?\d+\.\d+)\s*([NSEW])?/i);
    if (decimalMatch) {
      let value = parseFloat(decimalMatch[1]);
      const direction = decimalMatch[2];
      if (direction && (direction.toUpperCase() === 'S' || direction.toUpperCase() === 'W')) {
        value = -Math.abs(value);
      }
      return value;
    }
    
    // Parse DMS format (e.g., "45° 30' 15.5\" N")
    const dmsMatch = latitudeStr.match(/(\d+)[°]\s*(\d+)'?\s*(\d+(\.\d+)?)\"+?\s*([NSEW])?/i);
    if (dmsMatch) {
      const degrees = parseFloat(dmsMatch[1]);
      const minutes = parseFloat(dmsMatch[2]);
      const seconds = parseFloat(dmsMatch[3]);
      const direction = dmsMatch[5];
      
      let decimal = degrees + (minutes / 60) + (seconds / 3600);
      if (direction && (direction.toUpperCase() === 'S' || direction.toUpperCase() === 'W')) {
        decimal = -Math.abs(decimal);
      }
      return decimal;
    }
    
    // Fallback: try to parse as simple number
    const numValue = parseFloat(latitudeStr);
    return isNaN(numValue) ? 0 : numValue;
  }



  private changeOssData(): void {
    const { DiyDatas: ossData } = this._workbenchService.icarusData;
    const { icarusDGx, icarusDGy, icarusDGz, icarusSFGx, icarusSFGy } = this.icarusForm.controls;
    const firstEl = ossData[0];
    const controlProperties = { icarusDGx, icarusDGy, icarusDGz, icarusSFGx, icarusSFGy };
    Object.keys(controlProperties).forEach((key) => {
      if (controlProperties[key]) {
        firstEl[key] = Number(controlProperties[key].value);
      }
    });
  }

  formatInputValue(event: any, decimal: number, formControlName: string): void {
    const inputValue = event.target.value;
    if (inputValue === '' || inputValue === null || inputValue === undefined) {
      const defaultValue = (0).toFixed(decimal);
      event.target.value = defaultValue;
      this.icarusForm.controls[formControlName].setValue(defaultValue);
    } else if (!isNaN(parseFloat(inputValue))) {
      const formattedValue = parseFloat(inputValue).toFixed(decimal);
      event.target.value = formattedValue;
      this.icarusForm.controls[formControlName].setValue(formattedValue);
    } else {
      const defaultValue = (0).toFixed(decimal);
      event.target.value = defaultValue;
      this.icarusForm.controls[formControlName].setValue(defaultValue);
    }

    this.onChangeProcessForm();
  }

  onChangeProcessForm() {
    if (!this._inputSidebarComponent.deferProcessing) {
      this._inputSidebarComponent.requestProcessing()
    }
  }

  public onOssBlur(controlName: string): void {
    this.changeOssData();
    const control = this.icarusForm.get(controlName);
    if (control && control.dirty) {
      control.updateValueAndValidity();
    }
  }

  public isInvalid(controlName: string) {
    const control = this.icarusForm.get(controlName);
    return control && control.dirty && control.invalid;
  }

  submitIcarusForm() {
    const consecStationsValue = this.icarusForm.get('consecStations')?.value || 0;
    
    // Validate minimum value
    if (consecStationsValue < 5) {
      // Mark the control as touched to show validation error
      this.icarusForm.get('consecStations')?.markAsTouched();
      return;
    }
    
    this.processForm.emit();
  }

  convertStringToDouble(formControlNames: string[]) {
    this.isDecimalBtnActive = !this.isDecimalBtnActive;
    formControlNames.forEach(formControlName => {
      let value: string = this.icarusForm.controls[formControlName]?.value;
      let formattedValue = FormatHelper.ToGeoLatitudeString(value, this.isDecimalBtnActive);
      this.icarusForm.controls[formControlName].setValue(formattedValue);
    });
  }

  convertDoubleToString(formControlNames: string[]) {
    this.isDecimalBtnActive = !this.isDecimalBtnActive;
    formControlNames.forEach(formControlName => {
      let value: string = this.icarusForm.controls[formControlName]?.value;
      let formattedValue = FormatHelper.ToGeoLatitudeString(value, this.isDecimalBtnActive);
      this.icarusForm.controls[formControlName].setValue(formattedValue);
    });
  }

  /**
   * Handle well latitude change - format value and recalculate gravity in Probe mode
   */
  focusFunctionForLatitude() {
    if (this.isLoadingSolutionData) {
      return;
    }
    
    let value: string = this.icarusForm.controls['wellLatitude']?.value;
    let formattedValue = FormatHelper.ToGeoLatitudeString(value, this.isDecimalBtnActive);
    this.icarusForm.controls['wellLatitude'].setValue(formattedValue);
    
    const currentIcarusToolType = this._workbenchService.receivedSelectedSolution?.IcarusToolType;
    if (currentIcarusToolType === false) {
      const calculatedGravity = this.getTheoreticalGravity(this.isDecimalBtnActive);
      this.icarusForm.get('TheorerticGravity')?.setValue(calculatedGravity.toFixed(4));
      this._workbenchService.gravity = calculatedGravity;
      
      // Update solution
      if (this._workbenchService.receivedSelectedSolution) {
        this._workbenchService.receivedSelectedSolution.TheoreticGravity = calculatedGravity;
      }
      
      // Update well latitude in solution (convert from formatted string to decimal)
      const wellLatDecimal = FormatHelper.ParseGeoLatitudeToDouble(formattedValue);
      if (this._workbenchService.receivedSelectedSolution) {
        this._workbenchService.receivedSelectedSolution.IcarusWellLatitude = Math.abs(wellLatDecimal);
      }
    }
  }

  focusFunctionForLatitude1() {
    if (this.isLoadingSolutionData) {
      return;
    }
    
    let value: string = this.icarusForm.controls['calibrationLatitude']?.value;
    let formattedValue = FormatHelper.ToGeoLatitudeString(value, this.isDecimalBtnActive);
    this.icarusForm.controls['calibrationLatitude'].setValue(formattedValue);
    
    const currentIcarusToolType = this._workbenchService.receivedSelectedSolution?.IcarusToolType;
    if (currentIcarusToolType === false) {
      const calculatedGravity = this.getTheoreticalGravity(this.isDecimalBtnActive);
      this.icarusForm.get('TheorerticGravity')?.setValue(calculatedGravity.toFixed(4));
      this._workbenchService.gravity = calculatedGravity;
      
      // Update solution
      if (this._workbenchService.receivedSelectedSolution) {
        this._workbenchService.receivedSelectedSolution.TheoreticGravity = calculatedGravity;
      }
      
      // Update calibration latitude in solution (convert from formatted string to decimal)
      const calibLatDecimal = FormatHelper.ParseGeoLatitudeToDouble(formattedValue);
      if (this._workbenchService.receivedSelectedSolution) {
        this._workbenchService.receivedSelectedSolution.IcarusCalibrationLatitude = Math.abs(calibLatDecimal);
      }
    }
  }

  validateGravity(event: Event) {
    const inputElement = event.target as HTMLInputElement;
    let value = parseFloat(inputElement.value);

    // Updated range: 0.995 to 1.005
    if (isNaN(value) || value < 0.995 || value > 1.005) {
      // Use stored gravity from workbench service or default value as fallback
      const fallbackValue = this._workbenchService.gravity || this.defaultGravityValue;
      const formattedFallback = fallbackValue.toFixed(4);
      inputElement.value = formattedFallback;
      this.icarusForm.get('TheorerticGravity')?.setValue(formattedFallback);
    } else {
      // Format valid input to 4 decimal places
      const formattedValue = value.toFixed(4);
      inputElement.value = formattedValue;
      this.icarusForm.get('TheorerticGravity')?.setValue(formattedValue);
      // Update the workbench service with the new valid value
      this._workbenchService.gravity = value;
    }
  }

  // Context menu methods for OSS Values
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
          this.icarusForm.get(this.contextMenuField)?.setValue(newValue);
        } else {
          this.icarusForm.get(this.contextMenuField)?.setValue('');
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
        const control = this.icarusForm.get(this.contextMenuField);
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
