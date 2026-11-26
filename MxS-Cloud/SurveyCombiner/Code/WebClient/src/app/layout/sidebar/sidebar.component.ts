import { Component, OnInit } from '@angular/core';
import { environment } from '../../../environments/environment';
import { CommonModule } from '@angular/common';
import { FormControl, FormGroup, FormsModule, NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { NgZorroAntdModule } from '../../shared/shared-module/ng-zorro-antd.module';
import { SignalRService } from '../../services/signalr.service';
import { JobManagerService } from '../../services/jobmanager.service';
import { WellInformation } from '../../models/WellInformation';
import { RunInformation } from '../../models/RunInformation';
import { RecordInformation } from '../../models/RecordInformation';
import { SurveyCombinerResult } from '../../models/SurveyCombinerResult';
import { DatabaseWellsInformation } from '../../models/DatabaseWellsInformation';
import { MemoryProcessPayload } from '../../models/MemoryProcessPayload';
import { DatabaseServerInfo } from '../../models/DatabaseServerInfo';
import { WellRunIdentifier } from '../../models/WellRunIdentifier';
import { RecordInfo } from '../../models/RecordInfo';
import { NzNotificationService } from 'ng-zorro-antd/notification';

@Component({
  selector: 'app-sidebar',
  imports: [CommonModule, FormsModule, ReactiveFormsModule, NgZorroAntdModule],
  templateUrl: './sidebar.component.html',
  styleUrl: './sidebar.component.less'
})
export class SidebarComponent implements OnInit {
  private isUpdatingFromService = false;

  // public serverConnectionLight = false;
  public environment = environment;

  wells: WellInformation[] = [];
  selectedWellRuns: RunInformation[] = [];
  selectedRunPrimaryRecords: RecordInformation[] = [];
  selectedRunSecondaryRecords: RecordInformation[] = [];
  selectedRunResultRecords: RecordInformation[] = [];

  selectedRecordPrimaryDescriptions: string[] = [];
  selectedRecordSecondaryDescriptions: string[] = [];
  selectedRecordResultDescriptions: string[] = [];

  activeWell: string;
  activeRun: string;

  surveyForm: FormGroup<{
    well: FormControl<any>;
    run: FormControl<any>;
    primarySurveyRecord: FormControl<any>;
    primarySurveyDescription: FormControl<any>;
    secondarySurveyRecord: FormControl<any>;
    secondarySurveyDescription: FormControl<any>;
    resultSurveyRecord: FormControl<any>;
    resultSurveyDescription: FormControl<any>;
  }>;

  constructor(private fb: NonNullableFormBuilder, public jobManagerService: JobManagerService ) {
   
  }

  ngOnInit(): void {
    this.initializeSurveyForm();
    this.loadWellsData();
  }

  private initializeSurveyForm(): void {
    this.surveyForm = this.fb.group({
      well: ['', [Validators.required]],
      run: ['', [Validators.required]],
      primarySurveyRecord: ['', [Validators.required]],
      primarySurveyDescription: ['', [Validators.required]],
      secondarySurveyRecord: ['', [Validators.required]],
      secondarySurveyDescription: ['', [Validators.required]],
      resultSurveyRecord: ['', [Validators.required]],
      resultSurveyDescription: ['', [Validators.required]]
    });
  }

  private loadWellsData(): void {
    this.jobManagerService.getWells().subscribe((data: SurveyCombinerResult<DatabaseWellsInformation>) => {
      this.jobManagerService.databaseWellInfo = data.result;
      this.activeWell = this.jobManagerService.databaseWellInfo.activeWell;
      this.activeRun = this.jobManagerService.databaseWellInfo.activeRun;
      this.wells = this.jobManagerService.databaseWellInfo.wells || [];
      this.isUpdatingFromService = true;
      this.updateSurveyFormValues();
      this.isUpdatingFromService = false;
    },
      (err) => {
        this.jobManagerService.handleError(err);
      }
    );
  }

  private updateSurveyFormValues(): void {
    const wellInfo = this.wells.find((w) => w.wellId === this.activeWell);
    if (wellInfo) {
      this.surveyForm.controls['well'].setValue(wellInfo.wellId);
      this.updateRunInformation(wellInfo, this.activeRun);
    }
  }

  private updateRunInformation(wellInfo: WellInformation, run: string): void {
    this.selectedWellRuns = wellInfo.runInformation;
    const runInfo = wellInfo.runInformation.find((r) => r.run === run);
    if (runInfo) {
      this.surveyForm.controls['run'].setValue(runInfo.run);
      this.updateRecordInformation(runInfo);
    }
  }

  private updateRecordInformation(runInfo: RunInformation): void {
    this.updateSurveyRecords(runInfo.primaryRecordInformation, 'primary');
    this.updateSurveyRecords(runInfo.secondaryRecordInformation, 'secondary');
    this.updateSurveyRecords(runInfo.resultRecordInformation, 'result');
  }

  private updateSurveyRecords(records: RecordInformation[], type: 'primary' | 'secondary' | 'result'): void {
    const recordKey = `${type}SurveyRecord`;
    const descriptionKey = `${type}SurveyDescription`;
    const selectedRecords = records || [];

    let firstRecord = null;
    if (type === 'secondary') {
      firstRecord = selectedRecords[1];
    }
    else {
      firstRecord = selectedRecords[0];
    }
    if (firstRecord) {
      this.surveyForm.controls[recordKey].setValue(firstRecord.record);
      if (type !== 'result') {
        const descriptions = firstRecord.descriptions || [];
        if (descriptions.length > 0) {
          this.surveyForm.controls[descriptionKey].setValue(descriptions[0]);
        }
        this[`selectedRecord${type.charAt(0).toUpperCase() + type.slice(1)}Descriptions`] = descriptions;
      }
      else {
        this.surveyForm.controls[descriptionKey].setValue('CombinedResult');
      }
      this[`selectedRun${type.charAt(0).toUpperCase() + type.slice(1)}Records`] = selectedRecords;
    }
  }

  startMemoryProcess() {
    let memoryProcessPayload: MemoryProcessPayload = new MemoryProcessPayload();
    let serverInfo: DatabaseServerInfo = new DatabaseServerInfo();
    serverInfo.serverName = '-LOCAL-';

    let wellRunInfo: WellRunIdentifier = new WellRunIdentifier();
    wellRunInfo.wellId = this.surveyForm.controls['well'].value;
    wellRunInfo.runNumber = this.surveyForm.controls['run'].value;

    let primaryRecordInfo: RecordInfo = new RecordInfo();
    primaryRecordInfo.record = this.surveyForm.controls['primarySurveyRecord'].value;
    primaryRecordInfo.description = this.surveyForm.controls['primarySurveyDescription'].value;

    let secondaryRecordInfo: RecordInfo = new RecordInfo();
    secondaryRecordInfo.record = this.surveyForm.controls['secondarySurveyRecord'].value;
    secondaryRecordInfo.description = this.surveyForm.controls['secondarySurveyDescription'].value;

    let resultRecordInfo: RecordInfo = new RecordInfo();
    resultRecordInfo.record = this.surveyForm.controls['resultSurveyRecord'].value;
    resultRecordInfo.description = this.surveyForm.controls['resultSurveyDescription'].value;

    memoryProcessPayload.databaseServerInfo = serverInfo;
    memoryProcessPayload.wellRunIdentifier = wellRunInfo;
    memoryProcessPayload.primaryRecordInfo = primaryRecordInfo;
    memoryProcessPayload.secondaryRecordInfo = secondaryRecordInfo;
    memoryProcessPayload.resultRecordInfo = resultRecordInfo;
    this.jobManagerService.process(memoryProcessPayload);
  }

  get isStartMemoryButtonDisabled(): boolean {
    let primaryRecordInfo: RecordInfo = new RecordInfo();
    primaryRecordInfo.record = this.surveyForm.controls['primarySurveyRecord'].value;
    primaryRecordInfo.description = this.surveyForm.controls['primarySurveyDescription'].value;

    let secondaryRecordInfo: RecordInfo = new RecordInfo();
    secondaryRecordInfo.record = this.surveyForm.controls['secondarySurveyRecord'].value;
    secondaryRecordInfo.description = this.surveyForm.controls['secondarySurveyDescription'].value;

    let resultRecordInfo: RecordInfo = new RecordInfo();
    resultRecordInfo.description = this.surveyForm.controls['resultSurveyDescription'].value;

    const isResultDescriptionInvalid = !resultRecordInfo.description || resultRecordInfo.description.trim() === '';

    return isResultDescriptionInvalid ||
      (primaryRecordInfo.record === secondaryRecordInfo.record && primaryRecordInfo.description === secondaryRecordInfo.description) ||
      (primaryRecordInfo.description === secondaryRecordInfo.description && primaryRecordInfo.record === secondaryRecordInfo.record);
  }

  onWellChange(): void {
    if (this.isUpdatingFromService) return;
    this.isUpdatingFromService = true;

    const wellId = this.surveyForm.controls['well'].value;
    const wellInfo = this.wells.find((w) => w.wellId === wellId);
    if (wellInfo) {
      this.updateRunInformation(wellInfo, wellInfo.runInformation[0]?.run);
    }

    this.isUpdatingFromService = false;
  }

  onRunChange(): void {
    if (this.isUpdatingFromService) return;
    this.isUpdatingFromService = true;

    const wellId = this.surveyForm.controls['well'].value;
    const wellInfo = this.wells.find((w) => w.wellId === wellId);
    if (wellInfo) {
      const run = this.surveyForm.controls['run'].value;
      this.updateRunInformation(wellInfo, run);
    }

    this.isUpdatingFromService = false;
  }

  onRecordChange(type: 'primary' | 'secondary' | 'result'): void {
    if (this.isUpdatingFromService) return;
    this.isUpdatingFromService = true;

    const record = this.surveyForm.controls[`${type}SurveyRecord`].value;
    const descriptions = this[`selectedRun${type.charAt(0).toUpperCase() + type.slice(1)}Records`].find((r) => r.record === record).descriptions;

    if (descriptions && descriptions.length > 0) {
      this[`selectedRecord${type.charAt(0).toUpperCase() + type.slice(1)}Descriptions`] = descriptions;
      this.surveyForm.controls[`${type}SurveyDescription`].setValue(descriptions[0]);
    }

    this.isUpdatingFromService = false;
  }

  // private subscribeToConnectionStatus(): void {
  //   this.signalRService.isServerConnected$.subscribe((data: boolean) => {
  //     this.serverConnectionLight = data;
  //   });
  // }
}
