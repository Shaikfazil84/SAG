import { CommonModule, DatePipe } from '@angular/common';
import { AfterViewInit, Component, OnDestroy, OnInit } from '@angular/core';
import { FormsModule, ReactiveFormsModule, UntypedFormBuilder, UntypedFormGroup } from '@angular/forms';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzDividerModule } from 'ng-zorro-antd/divider';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzSwitchModule } from 'ng-zorro-antd/switch';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzToolTipModule } from 'ng-zorro-antd/tooltip';
import { NzTransferModule, TransferChange, TransferItem } from 'ng-zorro-antd/transfer';
import { Subject, takeUntil } from 'rxjs';
import { MxSCazandraSolution, MxSCazandraSolutionDescriptions } from 'src/app/enums/MxSCazandraSolution';
import { MxSQuadrant } from 'src/app/enums/MxSQuadrantEnum';
import { MxSSelectedSurveyService } from 'src/app/enums/MxSSelectedSurveyService';
import { MxSSelectedSurveyType } from 'src/app/enums/MxSSelectedSurveyType';
import { MxSSolutionService } from 'src/app/enums/MxSSolutionService';
import { RawSurvey } from 'src/app/models/RawSurvey ';
import { Solution } from 'src/app/models/Solutions';
import { DateFormatPipe } from 'src/app/pipes/date-time-format.pipe';
import { EnumKeyValueListPipe } from 'src/app/pipes/enum-key-value.pipe';
import { UnitFromatPipe } from 'src/app/pipes/unit-fromat.pipe';
import { CommunicationService } from 'src/app/services/communication.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { RunService } from 'src/app/services/run.service';
import { DraggableModalDirective } from 'src/app/directives/draggable-modal.directive';

@Component({
  selector: 'app-cazandra',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, NzFormModule, NzSelectModule, NzInputModule, EnumKeyValueListPipe, NzDividerModule, NzToolTipModule,
    NzTableModule, DateFormatPipe, UnitFromatPipe, NzModalModule, NzTransferModule, NzSwitchModule, NzButtonModule, FormsModule, NzCheckboxModule, DraggableModalDirective],
  providers: [DatePipe],
  templateUrl: './cazandra.component.html',
  styleUrl: './cazandra.component.less'
})

export class CazandraComponent implements OnInit, AfterViewInit, OnDestroy {


  private servicesIncludingCazandraIcarus: MxSSolutionService[] = [MxSSolutionService.MFMCazIca, MxSSolutionService.MFMIFRCazIca, MxSSolutionService.MFMIIFRCazIca]
  public selectedSolution: Solution
  public quadrantEnum = MxSQuadrant;
  public cazandraSolutions = MxSCazandraSolutionDescriptions;
  public cazandraPropertiesForm: UntypedFormGroup;
  public isExcludedIgnoredSurveysVisible: boolean = false;
  public cazExcludedSurveys: RawSurvey[] = [];
  public cazIgnoredSurveys: RawSurvey[] = [];
  public surveysList: RawSurvey[] = [];
  public surveyType: MxSSelectedSurveyType;
  public isUseIcarusGzDisabled: boolean;
  public isCazandraDisabled: boolean = true;
  private destroy$ = new Subject<boolean>();
  public applicationVersion: string;


  constructor(
    public internalUserCommonService: InternalUserCommonService,
    private _runService: RunService,
    private fb: UntypedFormBuilder,
    private _communicationService: CommunicationService,
    private datePipe: DatePipe) {
    this.selectedSolution = this.internalUserCommonService.selectedSolution;
    this.cazandraPropertiesForm = this.initCazandraProperties();
    this.refreshExcludeIgnoreSurveys();
    if (this.selectedSolution) {
      this.isCazandraIcarusService();
      this.isCazandraService();

      //this.subscribeSolutionChange();
    }

  }

  ngOnInit(): void {
    this.subscribeSolutionChange();
    this.getVersion();
  }

  getVersion() {
    this._communicationService.getVersion().subscribe((data: any) => {
      this.applicationVersion = data.Data;
      // Update the form control after getting the version
      this.cazandraPropertiesForm.patchValue({
        CazandraVersion: this.applicationVersion
      });
    })
  }

  public initCazandraProperties() {
    return this.fb.group({
      CazandraSolution: [this.selectedSolution?.CazandraSolution],
      CazandraVersion: [{ value: this.applicationVersion || '6.0.0.0', disabled: true }],
      ConsecutiveStation: [this.selectedSolution?.ConsecutiveStation],
      ApplyBGMisalignment: [this.selectedSolution?.ApplyBGMisalignment],
      BGMisalignment: [{ value: this.selectedSolution?.BGMisalignment != null ? Number(this.selectedSolution?.BGMisalignment).toFixed(3) : '0.000', disabled: !this.selectedSolution?.ApplyBGMisalignment }],
      ApplyBzOffset: [this.selectedSolution?.ApplyBzOffset],
      BzOffset: [{ value: this.selectedSolution?.BzOffset != null ? this.selectedSolution?.BzOffset : '0', disabled: !this.selectedSolution?.ApplyBzOffset }],
      UseIcarusGz: [this.selectedSolution?.UseIcarusGz],
      DBx: [this.selectedSolution?.DBx],
      DBy: [this.selectedSolution?.DBy],
      DBz: [this.selectedSolution?.DBz],
      SFBx: [this.selectedSolution?.SFBx?.toFixed(3)],
      SFBy: [this.selectedSolution?.SFBy?.toFixed(3)],
      RawdataQuadrant: [this.selectedSolution?.RawdataQuadrant],
      TFCQuadrant: [this.selectedSolution?.TFCQuadrant],
      TransXYQuadrant: [this.selectedSolution?.TransXYQuadrant],
      SFEQuadrant: [this.selectedSolution?.SFEQuadrant],
      DIYQuadrant: [this.selectedSolution?.DIYQuadrant],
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

  private onRunSolutionUpdate() {
    this.selectedSolution = this.internalUserCommonService.selectedSolution;
    this.cazandraPropertiesForm = this.initCazandraProperties();
    this.refreshExcludeIgnoreSurveys()
    this.isCazandraIcarusService();
    this.isCazandraService();
  }

  isCazandraService() {
    const isWellLocked = this.internalUserCommonService.isWellPropertiesLocked();
    if (MxSSolutionService[this.selectedSolution?.Service]?.includes('Caz') && !isWellLocked) {
      this.isCazandraDisabled = false;
      ['CazandraSolution', 'RawdataQuadrant', 'TFCQuadrant', 'TransXYQuadrant', 'SFEQuadrant', 'DIYQuadrant'].forEach(control => {
        this.cazandraPropertiesForm.controls[control]?.enable({ emitEvent: false });
      });
    }
    else {
      this.isCazandraDisabled = true;
      ['CazandraSolution', 'RawdataQuadrant', 'TFCQuadrant', 'TransXYQuadrant', 'SFEQuadrant', 'DIYQuadrant'].forEach(control => {
        this.cazandraPropertiesForm.controls[control]?.disable({ emitEvent: false });
      });
    }
  }

  isCazandraIcarusService() {
    const index: number = this.servicesIncludingCazandraIcarus.findIndex(s => s == this.selectedSolution?.Service)
    if (index > -1) {
      this.cazandraPropertiesForm.get('UseIcarusGz').enable();
    }
    else {
      this.cazandraPropertiesForm.get('UseIcarusGz').disable();

    }
  }

  onSubmitExcludedIgnoredSurveys() {
    this.isExcludedIgnoredSurveysVisible = false;
    let selectedRawSurveys: RawSurvey[] = []
    this.transferlist.forEach(item => {
      if (item.direction == "right") {
        selectedRawSurveys.push(this.surveysList.find(sur => sur.Id == item['key']))
      }
    })
    this._runService.updateSolutionExcludeAndIgnoreSurveys(selectedRawSurveys, MxSSelectedSurveyService.Cazandra, this.surveyType);
    this.refreshExcludeIgnoreSurveys();
    this.transferlist = [];
    this.internalUserCommonService.wellModifiedStatus(this.internalUserCommonService.selectedWellDataForInternalUser.Id, true)
  }

  onCancelExcludedIgnoredSurveys() {
    this.isExcludedIgnoredSurveysVisible = false;
    this.transferlist = [];
  }

  updateFormValue(formControlName: string, decimal?: number) {
    setTimeout(() => {
      const control = this.cazandraPropertiesForm.get(formControlName);
      const newValue = control?.value;
      this.selectedSolution[formControlName] = newValue;
      if (formControlName === 'SFBx' || formControlName === 'SFBy') {
        this.formatToDecimal();
      }

      if (formControlName === 'BGMisalignment'|| formControlName === 'BzOffset') {
        // Only format on blur event (when decimal parameter is provided)
        if (decimal !== undefined) {
          this.convertToDecimal(newValue, decimal, formControlName);
        } else {
          // On change/input, just update the value without formatting
          if (newValue === null || newValue === undefined || newValue === '') {
            this.selectedSolution[formControlName] = 0;
            return;
          }
          const numValue = parseFloat(newValue);
          if (!isNaN(numValue)) {
            this.selectedSolution[formControlName] = numValue;
          }
        }
      }

      if (formControlName === 'DBx' || formControlName === 'DBy' || formControlName === 'DBz') {
        this.convertToDecimal(newValue, 0, formControlName);
      }

      if (formControlName === 'ApplyBGMisalignment') {
        const apply = this.cazandraPropertiesForm.get('ApplyBGMisalignment')?.value;
        if (apply) {
          this.cazandraPropertiesForm.get('BGMisalignment')?.enable();
        } else {
          this.cazandraPropertiesForm.get('BGMisalignment')?.disable();
        }
      }

      if (formControlName === 'ApplyBzOffset') {
        const apply = this.cazandraPropertiesForm.get('ApplyBzOffset')?.value;
        if (apply) {
          this.cazandraPropertiesForm.get('BzOffset')?.enable();
        } else {
          this.cazandraPropertiesForm.get('BzOffset')?.disable();
        }
      }

      if (formControlName === 'ConsecutiveStation') {
        const currentControl = this.cazandraPropertiesForm.get('ConsecutiveStation');
        if (!(currentControl as any)._lastValidValue) {
          (currentControl as any)._lastValidValue = 9;
        }
        if (!newValue || isNaN(newValue) || newValue < 5) {
          const lastValue = (currentControl as any)._lastValidValue;
          control?.setValue(lastValue);
          this.selectedSolution[formControlName] = lastValue;
          return;
        } else {
          (currentControl as any)._lastValidValue = parseInt(newValue, 10);
          this.selectedSolution[formControlName] = (currentControl as any)._lastValidValue;
        }
      }

      // ✅ NEW: Sync AziType with Cazandra solution selection
      if (formControlName === 'CazandraSolution') {
        this.syncAziTypeWithCazandraSolution(newValue);
      }

      this.internalUserCommonService.wellModifiedStatus(
        this.internalUserCommonService.selectedWellDataForInternalUser.Id,
        true
      );
    }, 0);
  }

  /**
   * Synchronize AziType in Dynamic QC based on Cazandra solution selection
   */
  private syncAziTypeWithCazandraSolution(cazandraSolution: MxSCazandraSolution): void {
    if (!this.selectedSolution || cazandraSolution === null || cazandraSolution === undefined) return;
    
    const cazSolutionStr = MxSCazandraSolutionDescriptions[cazandraSolution]?.name || '';
    
    // Check if it's a ShortCollar solution (contains "S(")
    if (cazSolutionStr.includes('S(')) {
      this.selectedSolution.AziType = 0; // ShortCollar
    } 
    // Check if it's a LongCollar solution (contains "L(")
    else if (cazSolutionStr.includes('L(')) {
      this.selectedSolution.AziType = 1; // LongCollar
    }
    
    // Notify that solution updated so Dynamic QC refreshes
    this.internalUserCommonService.isSolutionUpdated.emit(true);
  }

  formatToDecimal() {
    const SFBx = this.cazandraPropertiesForm.controls["SFBx"].value;
    const SFBy = this.cazandraPropertiesForm.controls["SFBy"].value
    this.cazandraPropertiesForm.controls["SFBx"].setValue(parseFloat(SFBx).toFixed(3));
    this.cazandraPropertiesForm.controls["SFBy"].setValue(parseFloat(SFBy).toFixed(3));
  }
  convertToDecimal(value: string | number | null | undefined, decimal: number, propertyName: string) {
    if (value === null || value === undefined || value === '') {
      this.selectedSolution[propertyName] = 0;
      this.cazandraPropertiesForm.get(propertyName)?.setValue('0.' + '0'.repeat(decimal), { emitEvent: false });
      return;
    }

    const numValue = typeof value === 'string' ? parseFloat(value) : value;
    if (isNaN(numValue)) {
      // If invalid input, revert to stored value or 0
      const storedValue = this.selectedSolution[propertyName] ?? 0;
      this.cazandraPropertiesForm.get(propertyName)?.setValue(storedValue.toFixed(decimal), { emitEvent: false });
      return;
    }

    const roundedValue = Number(numValue.toFixed(decimal));
    this.selectedSolution[propertyName] = roundedValue;
    this.cazandraPropertiesForm.get(propertyName)?.setValue(roundedValue.toFixed(decimal), { emitEvent: false });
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
      excludedIgnoredList = this._runService.getSelectedSurvey(this.selectedSolution?.CazandraExcludedSurveys);
    }
    else {
      this.surveyType = MxSSelectedSurveyType.Ignored;
      excludedIgnoredList = this._runService.getSelectedSurvey(this.selectedSolution?.CazandraIngoredSurveys);
    }
    this.showTransferWindow(excludedIgnoredList)
  }

  refreshExcludeIgnoreSurveys() {
    this.cazExcludedSurveys = []
    this.cazIgnoredSurveys = []

    const excludedSurveys: RawSurvey[] = this._runService.getSelectedSurvey(this.selectedSolution?.CazandraExcludedSurveys)
    if (excludedSurveys) {
      this.cazExcludedSurveys.push(...excludedSurveys);
    }

    const ignoredSurveys: RawSurvey[] = this._runService.getSelectedSurvey(this.selectedSolution?.CazandraIngoredSurveys)
    if (ignoredSurveys) {
      this.cazIgnoredSurveys.push(...ignoredSurveys);
    }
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
      // Match by unique survey Id (key) instead of title (DateTime).
      // Multiple surveys in a run can share the same DateTime; matching by title caused all
      // persisted surveys to map to the first row, silently dropping the rest on save.
      const index: number = this.transferlist.findIndex(sur => sur['key'] === eis.Id);
      if (index > -1) {
        this.transferlist[index].direction = 'right';
      }
    })
  }

  getSurveyTitle(): string {
    return MxSSelectedSurveyType[this.surveyType] + ' surveys'
  }

  //Transfer need to update naming convention
  transferlist: TransferItem[] = [];
  $asTransferItems = (data: unknown): TransferItem[] => data as TransferItem[];
  showTransferSearch = false;

  transferChange(ret: TransferChange): void {
    // Match by unique key, not title. Multiple surveys may share the same DateTime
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

  ngAfterViewInit(): void {
  }

  ngOnDestroy(): void {
    this.destroy$.next(true);
    this.destroy$.complete();
  }

}
