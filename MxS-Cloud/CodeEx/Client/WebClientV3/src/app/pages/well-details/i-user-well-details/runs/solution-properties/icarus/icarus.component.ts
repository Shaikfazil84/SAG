import { CommonModule, DatePipe } from '@angular/common';
import { ChangeDetectorRef, Component, OnDestroy, OnInit } from '@angular/core';
import { FormsModule, ReactiveFormsModule, UntypedFormBuilder, UntypedFormGroup } from '@angular/forms';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzCollapseModule } from 'ng-zorro-antd/collapse';
import { NzDividerModule } from 'ng-zorro-antd/divider';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzSwitchModule } from 'ng-zorro-antd/switch';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzToolTipModule } from 'ng-zorro-antd/tooltip';
import { NzTransferModule, TransferChange, TransferItem } from 'ng-zorro-antd/transfer';
import { IcarusProbeEnumDescriptions } from 'src/app/enums/MxSIcarusProbeEnum';
import { MxSIcarusSolution } from 'src/app/enums/MxSIcarusSolution';
import { MxSLatitudeType } from 'src/app/enums/MxSLatitudeType';
import { MxSSelectedSurveyService } from 'src/app/enums/MxSSelectedSurveyService';
import { MxSSelectedSurveyType } from 'src/app/enums/MxSSelectedSurveyType';
import { MxSSolutionService } from 'src/app/enums/MxSSolutionService';
import { RawSurvey } from 'src/app/models/RawSurvey ';
import { Solution } from 'src/app/models/Solutions';
import { AlphabeticalSortPipe } from 'src/app/pipes/aplabatic-sort.pipe';
import { DateFormatPipe } from 'src/app/pipes/date-time-format.pipe';
import { EnumKeyValueListPipe } from 'src/app/pipes/enum-key-value.pipe';
import { UnitFromatPipe } from 'src/app/pipes/unit-fromat.pipe';
import { CommunicationService } from 'src/app/services/communication.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { RunService } from 'src/app/services/run.service';
import { FormatHelper } from 'src/app/utilities/formatHelper';
import { DraggableModalDirective } from 'src/app/directives/draggable-modal.directive';
import { Subject, takeUntil } from 'rxjs';

@Component({
  selector: 'app-icarus',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, NzFormModule, NzInputModule, NzSelectModule, NzCollapseModule, EnumKeyValueListPipe, NzTableModule, NzDividerModule,
    DateFormatPipe, UnitFromatPipe, NzModalModule, NzTransferModule, FormsModule, NzButtonModule, NzSwitchModule, NzToolTipModule, AlphabeticalSortPipe, DraggableModalDirective],
  providers: [DatePipe],
  templateUrl: './icarus.component.html',
  styleUrl: './icarus.component.less'
})
export class IcarusComponent implements OnInit, OnDestroy {

  public icarusSolution = MxSIcarusSolution;
  private destroy$ = new Subject<void>();
  public selectedSolution: Solution
  public icarusProbeEnumDes = IcarusProbeEnumDescriptions;
  public isExcludedIgnoredSurveysVisible: boolean = false;
  public surveysList: RawSurvey[] = [];
  public surveyType: MxSSelectedSurveyType;
  public icaExcludedSurveys: RawSurvey[] = [];
  public icaIgnoredSurveys: RawSurvey[] = [];
  public transferlist: TransferItem[] = [];
  public isIcarusDisabled: boolean = true;
  public mxsLatitudeEnum = MxSLatitudeType;
  public icarusPropertiesForm: UntypedFormGroup;
  public isGeoDecimal: boolean = this.getStoredLatitudeFormat();
  public isIgnoredSurveysVisible: boolean = false;
  public Version: string;
  isInitialLoad: boolean = true;
  private previousProbeValue: any = null;
  private gravityPerProbe: Map<any, number> = new Map();

  constructor(
    public internalUserCommonService: InternalUserCommonService,
    private _runService: RunService,
    private fb: UntypedFormBuilder,
    private cdr: ChangeDetectorRef,
    private _communicationService : CommunicationService,
    private datePipe: DatePipe) {
    this.selectedSolution = this.internalUserCommonService.selectedSolution;
    this.icarusPropertiesForm = this.initIcarusProperties();
    if(this.selectedSolution){
      this.refreshExcludeIgnoreSurveys();
      this.isIcarusService();
      this.updateGravityUI(this.selectedSolution?.IcarusToolType)
      this.selectedSolution.ActualGravity = this.selectedSolution.TheoreticGravity
      this.previousProbeValue = this.selectedSolution.IcarusToolType;
      this.gravityPerProbe.set(!!this.selectedSolution.IcarusToolType, this.selectedSolution.TheoreticGravity);
    }
    //this.subscribeSolutionChange();

  }

  ngOnInit(): void {
    this.subscribeSolutionChange();
    this.getVersion();
  }

  private getStoredLatitudeFormat(): boolean {
    const stored = localStorage.getItem('icarusLatitudeFormatIsDecimal');
    return stored === 'true';
  }

  private setStoredLatitudeFormat(isDecimal: boolean): void {
    localStorage.setItem('icarusLatitudeFormatIsDecimal', isDecimal.toString());
  }

  getVersion(){
    this._communicationService.getVersion().subscribe((data: any) =>{
      this.Version = data.Data;
      this.icarusPropertiesForm.controls['IcarusVersion'].setValue(this.Version);
    })
  }

  public initIcarusProperties() {
    const hasSolution = this.selectedSolution && this.selectedSolution.Id;
    return this.fb.group({
      IcarusSolution: [hasSolution ? this.selectedSolution?.IcarusSolution : ''],
      IcarusVersion: [{ value: this.Version || '6.0.0.0', disabled: true }],
      IcarusStationsCount: [hasSolution ? this.selectedSolution?.IcarusStationsCount : 9],
      TheoreticGravity: [hasSolution ? Number(this.selectedSolution?.TheoreticGravity || '1.0000').toFixed(4) : '1.0000'], // ActualGravity
      IcarusToolType: [hasSolution ? Number(this.selectedSolution?.IcarusToolType) : ''],
      IcarusLatitudeType: [{ value: hasSolution ? (this.selectedSolution?.IcarusLatitudeType ?? MxSLatitudeType.Custom) : MxSLatitudeType.Custom, disabled: true }],
      IcarusCalibrationLatitude: [{
        value: hasSolution && this.selectedSolution?.IcarusCalibrationLatitude ? FormatHelper.ToGeoLatitudeString(this.selectedSolution?.IcarusCalibrationLatitude.toString(), this.isGeoDecimal) : (this.isGeoDecimal ? "0.00000000 N" : "0° 0' 0.0000\" N"),
        disabled: hasSolution ? (this.selectedSolution?.IcarusToolType === true) : true
      }],
      IcarusWellLatitude: [{
        value: hasSolution && this.selectedSolution?.IcarusWellLatitude ? FormatHelper.ToGeoLatitudeString(this.selectedSolution?.IcarusWellLatitude.toString(), this.isGeoDecimal) : (this.isGeoDecimal ? "0.00000000 N" : "0° 0' 0.0000\" N"),
        disabled: hasSolution ? (this.selectedSolution?.IcarusToolType === true) : true
      }],
      IcarusDGx: [hasSolution ? (this.selectedSolution?.IcarusDGx?.toFixed(4) ?? '0.0000') : '0.0000'],
      IcarusDGy: [hasSolution ? (this.selectedSolution?.IcarusDGy?.toFixed(4) ?? '0.0000') : '0.0000'],
      IcarusDGz: [hasSolution ? (this.selectedSolution?.IcarusDGz?.toFixed(4) ?? '0.0000') : '0.0000'],
      IcarusSFGx: [hasSolution ? (this.selectedSolution?.IcarusSFGx?.toFixed(3) ?? '0.000') : '0.000'],
      IcarusSFGy: [hasSolution ? (this.selectedSolution?.IcarusSFGy?.toFixed(3) ?? '0.000') : '0.000']
    })
  }

  subscribeSolutionChange() {
    this.internalUserCommonService.isSolutionUpdated.pipe(takeUntil(this.destroy$)).subscribe(data => {
      this.onRunSolutionUpdate();
    })

    this.internalUserCommonService.isRunNumberUpdated.pipe(takeUntil(this.destroy$)).subscribe(data => {
      this.onRunSolutionUpdate();
    })
  }

  private onRunSolutionUpdate(){
    this.selectedSolution = this.internalUserCommonService.selectedSolution;
    this.icarusPropertiesForm = this.initIcarusProperties();
    if (!this.selectedSolution || !this.selectedSolution.Id) {
      this.icarusPropertiesForm.disable();
    } else {
      this.selectedSolution.ActualGravity = this.selectedSolution?.TheoreticGravity;
      this.refreshExcludeIgnoreSurveys();
      this.isIcarusService();
      this.updateGravityUI(this.selectedSolution.IcarusToolType);
      // Initialize previousProbeValue with the loaded value
      this.previousProbeValue = this.selectedSolution.IcarusToolType;
    }
  }

  focusFunctionForLatitude(formControlName: string) {
    let latitude: string = this.icarusPropertiesForm.controls[formControlName]?.value;
    let stringLatitude = FormatHelper.ToGeoLatitudeString(latitude, this.isGeoDecimal);
    this.icarusPropertiesForm.controls[formControlName].setValue(stringLatitude);
  }

  convertStringToDouble(formControlNames: string[]) {
    this.isGeoDecimal = !this.isGeoDecimal;
    this.setStoredLatitudeFormat(this.isGeoDecimal);
    formControlNames.forEach(formControlName => {
      let value: string = this.icarusPropertiesForm.controls[formControlName]?.value
      let stringLatitude = FormatHelper.ToGeoLatitudeString(value, this.isGeoDecimal);
      this.icarusPropertiesForm.controls[formControlName].setValue(stringLatitude);
      let numericValue = FormatHelper.ParseGeoLatitudeToDouble(stringLatitude);
      this.selectedSolution[formControlName] = numericValue;
    });

    this.internalUserCommonService.wellModifiedStatus(this.internalUserCommonService.selectedWellDataForInternalUser.Id, true);
    // Only update gravity for PM/Other probe, not for DEP probe
    if (formControlNames.includes('IcarusCalibrationLatitude') && !this.selectedSolution.IcarusToolType) {
      this.selectedSolution.TheoreticGravity = this.getTheoreticalGravity(this.selectedSolution.IcarusCalibrationLatitude);
      this.icarusPropertiesForm.controls['TheoreticGravity'].setValue(this.selectedSolution.TheoreticGravity.toFixed(4), { emitEvent: false });
    }
  }

  convertDoubleToString(formControlNames: string[]) {
    this.isGeoDecimal = !this.isGeoDecimal;
    this.setStoredLatitudeFormat(this.isGeoDecimal);
    formControlNames.forEach(formControlName => {
      let coordinate: string = this.icarusPropertiesForm.controls[formControlName].value.toString();
      let stringLatitude = FormatHelper.ToGeoLatitudeString(coordinate, this.isGeoDecimal);
      this.icarusPropertiesForm.controls[formControlName].setValue(stringLatitude);
      let numericValue = FormatHelper.ParseGeoLatitudeToDouble(stringLatitude);
      this.selectedSolution[formControlName] = numericValue;
    });
    this.internalUserCommonService.wellModifiedStatus(this.internalUserCommonService.selectedWellDataForInternalUser.Id, true);
    // Only update gravity for PM/Other probe, not for DEP probe
    if (formControlNames.includes('IcarusCalibrationLatitude') && !this.selectedSolution.IcarusToolType) {
      this.selectedSolution.TheoreticGravity = this.getTheoreticalGravity(this.selectedSolution.IcarusCalibrationLatitude);
      this.icarusPropertiesForm.controls['TheoreticGravity'].setValue(this.selectedSolution.TheoreticGravity.toFixed(4), { emitEvent: false });
    }
  }

  lastValidTheoreticGravity = '1.0000';
  updateFormValue(formControlName: string) {
    const control = this.icarusPropertiesForm.controls[formControlName];
    let value = control.value;

    if (formControlName === 'IcarusSolution') {
      this.selectedSolution.IcarusSolution = value;
      this.updateGravityUI(this.selectedSolution.IcarusToolType);
      return;
    }

    if (formControlName === 'IcarusToolType') {
      const isNewProbeSelection = !this.isInitialLoad && this.previousProbeValue !== null && this.previousProbeValue !== value;
      if (isNewProbeSelection) {
        const prevProbeKey = !!this.previousProbeValue;
        this.gravityPerProbe.set(prevProbeKey, this.selectedSolution.TheoreticGravity);
      }
      
      this.selectedSolution.IcarusToolType = value;
      this.previousProbeValue = value;
      
      if (isNewProbeSelection) {
        const newProbeKey = !!value;
        const savedGravity = this.gravityPerProbe.get(newProbeKey);
        if (savedGravity !== undefined) {
          this.selectedSolution.TheoreticGravity = savedGravity;
          this.selectedSolution.ActualGravity = savedGravity;
          this.lastValidTheoreticGravity = savedGravity.toFixed(4);
          this.icarusPropertiesForm.controls['TheoreticGravity'].setValue(savedGravity.toFixed(4), { emitEvent: false });
        } else {
          const defaultGravity = 1.0000;
          this.selectedSolution.TheoreticGravity = defaultGravity;
          this.selectedSolution.ActualGravity = defaultGravity;
          this.lastValidTheoreticGravity = defaultGravity.toFixed(4);
          this.icarusPropertiesForm.controls['TheoreticGravity'].setValue(defaultGravity.toFixed(4), { emitEvent: false });
        }
      }
      
      this.updateGravityUI(value);
      this.cdr.detectChanges();
      return;
    }

    if (formControlName == 'TheoreticGravity') {
      if (!value || isNaN(value) || value < 0.995 || value > 1.005) {
        control.setValue(this.lastValidTheoreticGravity);
        this.selectedSolution[formControlName] = parseFloat(this.lastValidTheoreticGravity);
        return;
      }
      value = parseFloat(value).toFixed(4);
      control.setValue(value);
      this.selectedSolution[formControlName] = parseFloat(value);
      this.lastValidTheoreticGravity = value;
      this.gravityPerProbe.set(!!this.selectedSolution.IcarusToolType, parseFloat(value));
      this.internalUserCommonService.wellModifiedStatus(this.internalUserCommonService.selectedWellDataForInternalUser.Id, true);
    } if (['IcarusDGx', 'IcarusDGy', 'IcarusDGz', 'IcarusSFGx', 'IcarusSFGy'].includes(formControlName)) {
      const decimals = formControlName.startsWith('IcarusSF') ? 3 : 4;
      const control = this.icarusPropertiesForm.controls[formControlName];
      const currentControl = control as any;
      if (currentControl._lastValidValue === undefined) {
        const initialVal = this.selectedSolution[formControlName] ?? 0;
        currentControl._lastValidValue = parseFloat(initialVal) || 0;
      }
      if (value !== null && value !== '') {
        value = parseFloat(value).toFixed(decimals);
        control.setValue(value, { emitEvent: false });
        const numericVal = parseFloat(value);
        this.selectedSolution[formControlName] = numericVal;
        currentControl._lastValidValue = numericVal;
      } else {
        const lastVal = currentControl._lastValidValue ?? 0;
        setTimeout(() => {
          control.setValue(lastVal.toFixed(decimals), { emitEvent: false });
          this.selectedSolution[formControlName] = lastVal;
        }, 0);
      }
      return;
    }
    else if (formControlName == 'IcarusStationsCount') {
      const currentControl = this.icarusPropertiesForm.controls[formControlName];
      if (!(currentControl as any)._lastValidValue) {
        (currentControl as any)._lastValidValue = 9;
      }
      if (!value || isNaN(value) || value < 5) {
        value = (currentControl as any)._lastValidValue;
      } else {
        (currentControl as any)._lastValidValue = parseInt(value, 10);
        value = (currentControl as any)._lastValidValue;
      }
      currentControl.setValue(value);
      this.selectedSolution[formControlName] = value;
      this.internalUserCommonService.wellModifiedStatus(this.internalUserCommonService.selectedWellDataForInternalUser.Id, true)
    }
    else if (formControlName == 'IcarusToolType') {
      this.updateGravityUI(value);
    }
    else if (formControlName == 'IcarusLatitudeType') {
      this.selectedSolution.IcarusLatitudeType = value;
      if (value == MxSLatitudeType.Custom) {
        this.icarusPropertiesForm.get('IcarusCalibrationLatitude').enable();
      }
      else {
        this.icarusPropertiesForm.get('IcarusCalibrationLatitude').disable();
      }
      const degLatitude: string = this.getGeographicLatitude(value);
      this.icarusPropertiesForm.controls['IcarusCalibrationLatitude'].setValue(degLatitude);
      this.selectedSolution.IcarusLatitudeType = value;
      this.selectedSolution.IcarusCalibrationLatitude = FormatHelper.ParseGeoLatitudeToDouble(degLatitude);
      if (!this.selectedSolution.IcarusToolType) {
        this.selectedSolution.TheoreticGravity = this.getTheoreticalGravity(this.selectedSolution.IcarusCalibrationLatitude);
        this.icarusPropertiesForm.controls['TheoreticGravity'].setValue(this.selectedSolution.TheoreticGravity.toFixed(4));
        this.gravityPerProbe.set(false, this.selectedSolution.TheoreticGravity);
      }
      this.internalUserCommonService.wellModifiedStatus(this.internalUserCommonService.selectedWellDataForInternalUser.Id, true);
    }
    else if (formControlName === 'IcarusCalibrationLatitude' || formControlName === 'IcarusWellLatitude') {
      const control = this.icarusPropertiesForm.controls[formControlName];
      let value = control.value;

      if (value === null || value.toString().trim() === '') {
        this.selectedSolution[formControlName] = 0;
        control.setValue(this.isGeoDecimal ? '0.000000' : '0° 0\' 0.0000" N', { emitEvent: false });
        return;
      }
      let numericVal = Number(value);
      if (isNaN(numericVal)) {
        numericVal = FormatHelper.ParseGeoLatitudeToDouble(value.toString());
      }

      if (!isNaN(numericVal)) {
        control.setValue(FormatHelper.ToGeoLatitudeString(numericVal.toString(), this.isGeoDecimal), { emitEvent: false });
        this.selectedSolution[formControlName] = numericVal;
        if (!this.selectedSolution.IcarusToolType && formControlName === 'IcarusCalibrationLatitude') {
          this.selectedSolution.TheoreticGravity = this.getTheoreticalGravity(this.selectedSolution.IcarusCalibrationLatitude);
          this.icarusPropertiesForm.controls['TheoreticGravity'].setValue(this.selectedSolution.TheoreticGravity.toFixed(4));
          this.gravityPerProbe.set(false, this.selectedSolution.TheoreticGravity);
        }
      }
    }
    else {
      if (typeof value === 'string' && !isNaN(Number(value)) && value.trim() !== '') {
        this.selectedSolution[formControlName] = Number(value);
      } else {
        this.selectedSolution[formControlName] = value ?? this.selectedSolution[formControlName] ?? 0;
      }
    }
  }

  formatToDecimal() {
    const IcarusDGx = this.icarusPropertiesForm.controls["IcarusDGx"].value;
    const IcarusDGy = this.icarusPropertiesForm.controls["IcarusDGy"].value;
    const IcarusDGz = this.icarusPropertiesForm.controls["IcarusDGz"].value;
    const IcarusSFGx = this.icarusPropertiesForm.controls["IcarusSFGx"].value;
    const IcarusSFGy = this.icarusPropertiesForm.controls["IcarusSFGy"].value;
    this.icarusPropertiesForm.controls["IcarusDGx"].setValue(parseFloat(IcarusDGx).toFixed(4));
    this.icarusPropertiesForm.controls["IcarusDGy"].setValue(parseFloat(IcarusDGy).toFixed(4));
    this.icarusPropertiesForm.controls["IcarusDGz"].setValue(parseFloat(IcarusDGz).toFixed(4));
    this.icarusPropertiesForm.controls["IcarusSFGx"].setValue(parseFloat(IcarusSFGx).toFixed(3));
    this.icarusPropertiesForm.controls["IcarusSFGy"].setValue(parseFloat(IcarusSFGy).toFixed(3));
  }

  updateGravityUI(icarusToolType: boolean) {
    if (icarusToolType) {
      this.icarusPropertiesForm.get('TheoreticGravity').enable();
      this.icarusPropertiesForm.get('IcarusLatitudeType').disable();
      this.icarusPropertiesForm.get('IcarusWellLatitude').disable();
      this.icarusPropertiesForm.get('IcarusCalibrationLatitude').disable();
      if(this.selectedSolution.ActualGravity && (this.selectedSolution.ActualGravity >= 0.995 && this.selectedSolution.ActualGravity <= 1.005)){
        this.selectedSolution.TheoreticGravity = this.selectedSolution.ActualGravity
        this.icarusPropertiesForm.controls['TheoreticGravity'].setValue(Number(this.selectedSolution.TheoreticGravity).toFixed(4));
      }
    }
    else {
      this.icarusPropertiesForm.get('TheoreticGravity').disable();
      this.icarusPropertiesForm.get('IcarusLatitudeType').enable();
      this.icarusPropertiesForm.get('IcarusWellLatitude').enable();
      const latitudeType = this.icarusPropertiesForm.get('IcarusLatitudeType').value;
      if (latitudeType === MxSLatitudeType.Custom) {
        this.icarusPropertiesForm.get('IcarusCalibrationLatitude').enable();
      } else {
        this.icarusPropertiesForm.get('IcarusCalibrationLatitude').disable();
      }
    }
    this.isInitialLoad = false;
  }

  getTheoreticalGravity(latitudeinDecimal: number): number {
    let gravity: number = 1; // DefaultGravity value
    let lat_cali: number = latitudeinDecimal * Math.PI / 180.0;
    let lat_rad: number = this.selectedSolution.IcarusWellLatitude * Math.PI / 180.0;
    if (lat_cali !== lat_rad) {
      let g_cali: number = (1 + 0.0052884 * Math.pow(Math.sin(lat_cali), 2) - 0.0000059 * Math.pow(Math.sin(2 * lat_cali), 2)) * 978.049 / 980.0;
      gravity = (1 + 0.0052884 * Math.pow(Math.sin(lat_rad), 2) - 0.0000059 * Math.pow(Math.sin(2 * lat_rad), 2)) * 978.049 / 980.0;
      gravity = gravity / g_cali;
    }
    return gravity;
  }

  getGeographicLatitude(latitude: MxSLatitudeType): string {
    switch (latitude) {
      case MxSLatitudeType.Custom:
        return FormatHelper.ToGeoLatitudeString(this.selectedSolution.IcarusCalibrationLatitude.toString(), this.isGeoDecimal);
      case MxSLatitudeType.Houston:
        return this.isGeoDecimal ? "29.93750000 N" : "29° 56' 15.0000\" N";
      case MxSLatitudeType.Tewkesbury:
        return this.isGeoDecimal ? "52.00000000 N" : "52° 00' 00.0000\" N";
      case MxSLatitudeType.Cheltenham:
        return this.isGeoDecimal ? "51.89850000 N" : "51° 53' 54.6000\" N";
      default:
        return "NA";
    }
  }

  refreshExcludeIgnoreSurveys() {
    this.icaExcludedSurveys = []
    this.icaIgnoredSurveys = []

    const excludedSurveys: RawSurvey[] = this._runService.getSelectedSurvey(this.selectedSolution.IcarusExcludedSurveys)
    if (excludedSurveys) {
      this.icaExcludedSurveys.push(...excludedSurveys);
    }

    const ignoredSurveys: RawSurvey[] = this._runService.getSelectedSurvey(this.selectedSolution.IcarusIngoredSurveys)
    if (ignoredSurveys) {
      this.icaIgnoredSurveys.push(...ignoredSurveys);
    }
  }

  isIcarusService() {
    const isWellLocked = this.internalUserCommonService.isWellPropertiesLocked();
    if (MxSSolutionService[this.selectedSolution.Service].includes('Ica') && !isWellLocked) {
      this.isIcarusDisabled = false;
      this.icarusPropertiesForm.controls['IcarusSolution'].enable({ emitEvent: false });
      this.icarusPropertiesForm.controls['IcarusToolType'].enable({ emitEvent: false });
    }
    else {
      this.isIcarusDisabled = true;
      this.icarusPropertiesForm.controls['IcarusSolution'].disable({ emitEvent: false });
      this.icarusPropertiesForm.controls['IcarusToolType'].disable({ emitEvent: false });
    }
  }

  onDoubleClickExcludedIgnoredSurveys(surveyType: string) {
    this.isExcludedIgnoredSurveysVisible = true;

    const allSurveys = this._runService.getRawSurveysForAnalysis();

    const selectedRun = this.internalUserCommonService.selectedRun;
    if (selectedRun && selectedRun.Id) {
      this.surveysList = allSurveys.filter(survey => survey.RunId === selectedRun.Id);
    } else {
      this.surveysList = allSurveys;
    }

    let excludedIgnoredList: RawSurvey[] = []
    if (surveyType == "Excluded") {
      this.surveyType = MxSSelectedSurveyType.Excluded;
      excludedIgnoredList = this._runService.getSelectedSurvey(this.selectedSolution?.IcarusExcludedSurveys);
    }
    else {
      this.surveyType = MxSSelectedSurveyType.Ignored;
      excludedIgnoredList = this._runService.getSelectedSurvey(this.selectedSolution?.IcarusIngoredSurveys);
    }
    this.showTransferWindow(excludedIgnoredList)
  }

  getSurveyTitle(): string {
    return MxSSelectedSurveyType[this.surveyType] + ' surveys'
  }

  onSubmitExcludedIgnoredSurveys() {
    this.isExcludedIgnoredSurveysVisible = false;
    let selectedRawSurveys: RawSurvey[] = []
    this.transferlist.forEach(item => {
      if (item.direction == "right") {
        selectedRawSurveys.push(this.surveysList.find(sur => sur.Id == item['key']))
      }
    })
    this._runService.updateSolutionExcludeAndIgnoreSurveys(selectedRawSurveys, MxSSelectedSurveyService.Icarus, this.surveyType);
    this.refreshExcludeIgnoreSurveys();
    this.transferlist = [];
    this.internalUserCommonService.wellModifiedStatus(this.internalUserCommonService.selectedWellDataForInternalUser.Id, true)
  }

  onCancelExcludedIgnoredSurveys() {
    this.isExcludedIgnoredSurveysVisible = false;
    this.transferlist = [];
  }

  showTransferWindow(excludedIgnoredList: RawSurvey[]) {
    this.surveysList.forEach(survey => {
      this.transferlist.push({
        key: survey.Id,
        title: this.datePipe.transform(survey.DateTime, 'yyyy-MM-dd HH:mm:ss'),
        description: survey.Depth.toFixed(2),
        checked: false
      });
    });

    excludedIgnoredList.forEach(eis => {
      // FIX: match by unique survey Id (key) instead of title (DateTime).
      // Multiple surveys in a run can share the same DateTime; matching by title caused all
      // persisted surveys to map to the first row, silently dropping the rest on save.
      const index: number = this.transferlist.findIndex(sur => sur['key'] === eis.Id);
      if (index > -1) {
        this.transferlist[index].direction = 'right'
      }
    })
  }

  $asTransferItems = (data: unknown): TransferItem[] => data as TransferItem[];
  showTransferSearch = false;

  transferChange(ret: TransferChange): void {
    // FIX: match by unique key, not title. Multiple surveys may share the same DateTime
    // (title), which previously caused unrelated rows to be mutated.
    const movedKeys = ret.list.map(l => l['key']);
    const hasOwnKey = (e: TransferItem): boolean => e.hasOwnProperty('key');
    this.transferlist = this.transferlist.map(e => {
      if (hasOwnKey(e) && movedKeys.includes(e['key'])) {
        if (ret.to === 'left') {
          delete e.hide;
        } else if (ret.to === 'right') {
          e.hide = false;
        }
      }
      return e;
    });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
