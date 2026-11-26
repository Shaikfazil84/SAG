import { EventEmitter, Injectable } from '@angular/core';
import { AbstractControl, UntypedFormBuilder, UntypedFormGroup, Validators } from '@angular/forms';
import { Run } from '../models/Runs';
import { getUTCNow } from '../utilities/formatHelper';
import { InternalUserCommonService } from './internal-user-common.service';
import { CommonService } from './common.service';
import { Solution } from '../models/Solutions';
import { MxSPumpStatusFilter } from '../enums/MxSPumpStatusFilter';
import { MxSConstant } from '../constants/MxSConstant';
import { MaxSurveyRule } from '../models/MaxSurveyRule';
import { MaxSurveyPreConditionRule } from '../models/MaxSurveyPreConditionRule';
import { DynamicQCService } from './DynamicQCService';
import { CommunicationService } from './communication.service';
import { RunsHelper } from '../utilities/RunsHelper';
import { v4 as uuidv4 } from 'uuid';
import { PlanSurvey } from '../models/PlanSurvey';
import { MxSQCType } from '../enums/MxSQCType';
import { MxSMagneticModelType } from '../enums/MxSMagneticModelType';
import { MxSAzimuthTypeEnum } from '../enums/MxSAzimuthTypeEnum';
import { MxSMSA } from '../enums/MxSMSA';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { NzModalService } from 'ng-zorro-antd/modal';
import { RawSurvey } from '../models/RawSurvey ';
import { MxSSelectedSurveyType } from '../enums/MxSSelectedSurveyType';
import { MxSSelectedSurveyService } from '../enums/MxSSelectedSurveyService';
import { MxSSurveyPumpStatus } from '../enums/MxSSurveyPumpStatus';
import { MxSImportFileType } from '../enums/MxSImportFileType';
import { MxSSolutionType } from '../enums/MxSSolutionType';
import { MxSSolutionService, MxSSolutionServiceDescriptions } from '../enums/MxSSolutionService';
import { MxSDynamicQCModes } from '../enums/MxSDynamicQCModes';
import { DatePipe } from '@angular/common';
import { RunSolutionJsonService } from './run-solution-json.service';
import { SolutionService } from './solution-service';
import { MxSCazandraSolutionDescriptions } from '../enums/MxSCazandraSolution';
import { MxSIcarusSolution } from '../enums/MxSIcarusSolution';
import { UnitsHandlingService } from './units-handling.service';
import { MxSUnitSystemEnum } from '../enums/MxSUnitSystemEnum';
import { firstValueFrom } from 'rxjs';
import _ from 'lodash';

@Injectable({
  providedIn: 'root'
})

export class RunService {
  public isAddOrEditRunVisible: boolean = false;
  public addOrEditRunForm: UntypedFormGroup;
  public runActionHeader: string = 'Add'
  public cazandraDescriptions = MxSCazandraSolutionDescriptions;
  public icarusDescriptions = MxSIcarusSolution;
  private previousValues: { InclinationTolerance?: number; AzimuthLongCollarTolerance?: number } = {};

  constructor(private fb: UntypedFormBuilder,
    private _internalUserCommonService: InternalUserCommonService,
    private _commonService: CommonService,
    private _dynamicService: DynamicQCService,
    private _communicationService: CommunicationService,
    private _notification: NzNotificationService,
    private _modalService: NzModalService,
    private datePipe: DatePipe,
    private _solutionService: SolutionService,
    private _runSolutionJsonService: RunSolutionJsonService,
    private _unitsHandlingService: UnitsHandlingService) {
    this.addOrEditRunForm = this.defaultRunForm();
    this._internalUserCommonService.isGlobalRuleUpdatedInAdmin.subscribe(data => {
      this._runSolutionJsonService.GetMandatoryRules();
    })
  }

  async showAddOrEditRunModal(editRun): Promise<void> {
    if (editRun && this._internalUserCommonService.selectedRun) {
      this.runActionHeader = 'Edit';
      const isMetric = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem === MxSUnitSystemEnum.Metric;

      // Convert English (stored) → Metric (display) for depth-related fields if unit system is Metric
      const startDepth = isMetric
        ? await firstValueFrom(this._unitsHandlingService.getVariableInfo(this._internalUserCommonService.selectedRun.StartDepth, 'StartDepth', 'English', 'Metric'))
        : this._internalUserCommonService.selectedRun.StartDepth;

      const endDepth = this._internalUserCommonService.selectedRun.ShowEnd
        ? 'End'
        : (isMetric
          ? await firstValueFrom(this._unitsHandlingService.getVariableInfo(this._internalUserCommonService.selectedRun.EndDepth, 'EndDepth', 'English', 'Metric'))
          : this._internalUserCommonService.selectedRun.EndDepth);

      const nonMagAbove = isMetric
        ? await firstValueFrom(this._unitsHandlingService.getVariableInfo(this._internalUserCommonService.selectedRun.NonMagAboveSensor, 'NonMagAboveSensor', 'English', 'Metric'))
        : this._internalUserCommonService.selectedRun.NonMagAboveSensor;

      const nonMagBelow = isMetric
        ? await firstValueFrom(this._unitsHandlingService.getVariableInfo(this._internalUserCommonService.selectedRun.NonMagBelowSensor, 'NonMagBelowSensor', 'English', 'Metric'))
        : this._internalUserCommonService.selectedRun.NonMagBelowSensor;

      const distanceToBit = isMetric
        ? await firstValueFrom(this._unitsHandlingService.getVariableInfo(this._internalUserCommonService.selectedRun.DistanceToBit, 'DistanceToBit', 'English', 'Metric'))
        : this._internalUserCommonService.selectedRun.DistanceToBit;

      this.addOrEditRunForm.controls['ShowEnd'].setValue(this._internalUserCommonService.selectedRun.ShowEnd);
      this.addOrEditRunForm.controls['RunNumber'].setValue(this._internalUserCommonService.selectedRun.RunNumber);
      this.addOrEditRunForm.controls['SerialNumber'].setValue(this._internalUserCommonService.selectedRun.SerialNumber);
      this.addOrEditRunForm.controls['ToolType'].setValue(this._internalUserCommonService.selectedRun.ToolType);
      this.addOrEditRunForm.controls['PrimaryOrSecondary'].setValue(this._internalUserCommonService.selectedRun.PrimaryOrSecondary);
      this.addOrEditRunForm.controls['SagCorrectionLevel'].setValue(this._internalUserCommonService.selectedRun.SagCorrectionLevel);
      this.addOrEditRunForm.controls['StartDepth'].setValue(this.formatValueToDecimal(startDepth, 2));
      this.addOrEditRunForm.controls['StartTime'].setValue(this._internalUserCommonService.selectedRun.StartTime);
      this.addOrEditRunForm.controls['EndTime'].setValue(this._internalUserCommonService.selectedRun.EndTime);
      this.addOrEditRunForm.controls['NonMagAboveSensor'].setValue(this.formatValueToDecimal(nonMagAbove, 2));
      this.addOrEditRunForm.controls['NonMagBelowSensor'].setValue(this.formatValueToDecimal(nonMagBelow, 2));
      this.addOrEditRunForm.controls['DistanceToBit'].setValue(this.formatValueToDecimal(distanceToBit, 2));
      this.addOrEditRunForm.controls['ToolfaceOffset'].setValue(this.formatValueToDecimal(this._internalUserCommonService.selectedRun.ToolfaceOffset, 2));
      this.addOrEditRunForm.controls['InclinationTolerance'].setValue(this.formatValueToDecimal(this._internalUserCommonService.selectedRun.InclinationTolerance, 2));
      this.addOrEditRunForm.controls['AzimuthLongCollarTolerance'].setValue(this.formatValueToDecimal(this._internalUserCommonService.selectedRun.AzimuthLongCollarTolerance, 2));
      this.addOrEditRunForm.controls['Comments'].setValue(this._internalUserCommonService.selectedRun.Comments);
      this.addOrEditRunForm.controls['IsPending'].setValue(this._internalUserCommonService.selectedRun.IsPending);

      if (this._internalUserCommonService.selectedRun.ShowEnd) {
        this.addOrEditRunForm.controls["EndDepth"].clearValidators();
        this.addOrEditRunForm.controls["EndDepth"].setValue('End');
        this.addOrEditRunForm.controls["EndDepth"].updateValueAndValidity();
        this.addOrEditRunForm.controls["EndDepth"].disable();
      }
      else {
        this.addOrEditRunForm.controls["EndDepth"].setValidators([Validators.required, this.numericValidator]);
        this.addOrEditRunForm.controls["EndDepth"].setValue(this.formatValueToDecimal(endDepth, 2));
        this.addOrEditRunForm.controls["EndDepth"].updateValueAndValidity();
        this.addOrEditRunForm.controls["EndDepth"].enable();
      }
    }
    else {
      this.addOrEditRunForm = this.defaultRunForm();
      this.runActionHeader = 'Add';
    }
    this.isAddOrEditRunVisible = true;
    this._internalUserCommonService.isGlobalRuleUpdatedInAdmin.emit(true);
  }

  formatValueToDecimal(value: number | null, decimalPlaces: number): string {
    return value !== null && !isNaN(value) ? parseFloat(value.toString()).toFixed(decimalPlaces) : (0).toFixed(decimalPlaces);
  }

  showAddorEditSolutionModal(copysolution): void {
    this.createSolution(this._runSolutionJsonService.defaultRules, this._internalUserCommonService.selectedRun, copysolution, false, true);
  }

  closeAddOrEditRunModal(): void {
    this.isAddOrEditRunVisible = false;
    this.addOrEditRunForm.reset();
    this.addOrEditRunForm = this.defaultRunForm();
  }

  async addOrEditRun(editRun: boolean) {
    let isModified = false;
    let run;
    const defaultDate = new Date('01-Jan-01 00:00:00');

    // Check for form validation errors first
    const runNumberControl = this.addOrEditRunForm.get('RunNumber');
    const serialNumberControl = this.addOrEditRunForm.get('SerialNumber');

    if (runNumberControl?.hasError('duplicated')) {
      this._modalService.error({
        nzTitle: 'Error',
        nzContent: "Only one primary and one secondary per run!",
        nzOkText: 'Ok'
      });
      return;
    }

    if (serialNumberControl?.hasError('duplicated')) {
      this._modalService.error({
        nzTitle: 'Error',
        nzContent: "Serial Number already exists and must be unique for each run. Please change the Serial Number.",
        nzOkText: 'Ok'
      });
      return;
    }

    if (editRun) {
      run = this._internalUserCommonService.selectedRun;
      if (!this.isPositiveInteger(this.addOrEditRunForm.controls['RunNumber'].value)) {
        this.showErrorNotification("Run Number should be a positive number!");
        return;
      }

      // Get the new values from the form
      const formattedRunNumber = this.formatRunNumber(this.addOrEditRunForm.controls['RunNumber'].value);
      const newSerialNumber = Number(this.addOrEditRunForm.controls['SerialNumber'].value) || 0;
      const newPrimaryOrSecondary = this.addOrEditRunForm.controls['PrimaryOrSecondary'].value ?? 0;
      if (this._internalUserCommonService.selectedWellDataForInternalUser.Runs.findIndex(r => 
        this.isSameSerialNumberWithDifferentRunInstance(r, run.Id, formattedRunNumber, newSerialNumber)) !== -1) {
        this.showErrorNotification("Serial Number already exists and must be unique for each run. Please change the Serial Number.");
        return;
      }

      if (this._internalUserCommonService.selectedWellDataForInternalUser.Runs.findIndex(r => 
        this.isSamePrimaryOrSecondaryWithDifferentRunInstance(r, run.Id, formattedRunNumber, newPrimaryOrSecondary)) !== -1) {
        this.showErrorNotification("Only one primary and one secondary per run!");
        return;
      }
      const startDepth = this.addOrEditRunForm.controls['StartDepth'].value;
      const endOfData = this.addOrEditRunForm.controls["ShowEnd"].value;
      const endDepth = endOfData ? MxSConstant.MaximumDepth : this.addOrEditRunForm.controls['EndDepth'].value;
      if (startDepth !== 0.00 && endDepth !== 0.00 && Number(startDepth) > Number(endDepth)) {
        this.showErrorNotification("'Start Depth' should be less than 'End Depth'");
        return;
      }
      const startTime = this.addOrEditRunForm.controls['StartTime'].value;
      const endTime = this.addOrEditRunForm.controls['EndTime'].value;
      if (startTime && endTime && new Date(startTime) > new Date(endTime)) {
        this.showErrorNotification("'Start Time' should be less than 'End Time'");
        return;
      }
      this.setPreviousValueEmpty('InclinationTolerance');
      this.setPreviousValueEmpty('AzimuthLongCollarTolerance');

      // Convert Metric (form) → English (storage) if unit system is Metric
      const isMetric = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem === MxSUnitSystemEnum.Metric;
      const startDepthToSave = isMetric
        ? await firstValueFrom(this._unitsHandlingService.getVariableInfo(this.addOrEditRunForm.controls['StartDepth'].value, 'StartDepth', 'Metric', 'English'))
        : this.addOrEditRunForm.controls['StartDepth'].value;

      const endDepthToSave = endOfData
        ? MxSConstant.MaximumDepth
        : (isMetric
          ? await firstValueFrom(this._unitsHandlingService.getVariableInfo(this.addOrEditRunForm.controls['EndDepth'].value, 'EndDepth', 'Metric', 'English'))
          : this.addOrEditRunForm.controls['EndDepth'].value);

      const nonMagAboveToSave = isMetric
        ? await firstValueFrom(this._unitsHandlingService.getVariableInfo(this.addOrEditRunForm.controls['NonMagAboveSensor'].value, 'NonMagAboveSensor', 'Metric', 'English'))
        : this.addOrEditRunForm.controls['NonMagAboveSensor'].value;

      const nonMagBelowToSave = isMetric
        ? await firstValueFrom(this._unitsHandlingService.getVariableInfo(this.addOrEditRunForm.controls['NonMagBelowSensor'].value, 'NonMagBelowSensor', 'Metric', 'English'))
        : this.addOrEditRunForm.controls['NonMagBelowSensor'].value;

      const distanceToBitToSave = isMetric
        ? await firstValueFrom(this._unitsHandlingService.getVariableInfo(this.addOrEditRunForm.controls['DistanceToBit'].value, 'DistanceToBit', 'Metric', 'English'))
        : this.addOrEditRunForm.controls['DistanceToBit'].value;

      run.ShowEnd = endOfData;
      run.SerialNumber = Number(this.addOrEditRunForm.controls['SerialNumber'].value) || 0;
      run.ToolType = this.addOrEditRunForm.controls['ToolType'].value ?? 0;
      run.PrimaryOrSecondary = this.addOrEditRunForm.controls['PrimaryOrSecondary'].value ?? 0;
      run.SagCorrectionLevel = this.addOrEditRunForm.controls['SagCorrectionLevel'].value ?? 0;
      run.StartDepth = startDepthToSave || 0;
      run.EndDepth = endDepthToSave || 0;
      run.StartTime = this.addOrEditRunForm.controls['StartTime'].value || defaultDate;
      run.EndTime = this.addOrEditRunForm.controls['EndTime'].value || defaultDate;
      run.NonMagAboveSensor = nonMagAboveToSave || 0;
      run.NonMagBelowSensor = nonMagBelowToSave || 0;
      run.DistanceToBit = distanceToBitToSave || 0;
      run.ToolfaceOffset = this.addOrEditRunForm.controls['ToolfaceOffset'].value || 0;
      run.InclinationTolerance = this.addOrEditRunForm.controls['InclinationTolerance'].value || 0.01;
      run.AzimuthLongCollarTolerance = this.addOrEditRunForm.controls['AzimuthLongCollarTolerance'].value || 0.01;
      run.Comments = this.addOrEditRunForm.controls['Comments'].value || "";
      run.IsPending = this.addOrEditRunForm.controls['IsPending'].value;
      run.LastEditedBy = this._commonService.userInfo.email;
      run.LastEditedTime = getUTCNow();


      run.RunNumber = this.formatRunNumber(this.addOrEditRunForm.controls['RunNumber'].value),
        this.updateRunsAndSolutions(run);
      isModified = true;
    }
    else {
      run = new Run();
      run.Id = uuidv4();

      // Convert Metric (form) → English (storage) if unit system is Metric
      const isMetric = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem === MxSUnitSystemEnum.Metric;
      const startDepthToSave = isMetric
        ? await firstValueFrom(this._unitsHandlingService.getVariableInfo(this.addOrEditRunForm.controls['StartDepth'].value, 'StartDepth', 'Metric', 'English'))
        : this.addOrEditRunForm.controls['StartDepth'].value;

      const showEnd = this.addOrEditRunForm.controls['ShowEnd'].value;
      const endDepthToSave = showEnd
        ? MxSConstant.MaximumDepth
        : (isMetric
          ? await firstValueFrom(this._unitsHandlingService.getVariableInfo(this.addOrEditRunForm.controls['EndDepth'].value, 'EndDepth', 'Metric', 'English'))
          : this.addOrEditRunForm.controls['EndDepth'].value);

      const nonMagAboveToSave = isMetric
        ? await firstValueFrom(this._unitsHandlingService.getVariableInfo(this.addOrEditRunForm.controls['NonMagAboveSensor'].value, 'NonMagAboveSensor', 'Metric', 'English'))
        : this.addOrEditRunForm.controls['NonMagAboveSensor'].value;

      const nonMagBelowToSave = isMetric
        ? await firstValueFrom(this._unitsHandlingService.getVariableInfo(this.addOrEditRunForm.controls['NonMagBelowSensor'].value, 'NonMagBelowSensor', 'Metric', 'English'))
        : this.addOrEditRunForm.controls['NonMagBelowSensor'].value;

      const distanceToBitToSave = isMetric
        ? await firstValueFrom(this._unitsHandlingService.getVariableInfo(this.addOrEditRunForm.controls['DistanceToBit'].value, 'DistanceToBit', 'Metric', 'English'))
        : this.addOrEditRunForm.controls['DistanceToBit'].value;

      run.Solutions = [];
      run.ShowEnd = showEnd;
      run.SerialNumber = Number(this.addOrEditRunForm.controls['SerialNumber'].value) || 0;
      run.ToolType = this.addOrEditRunForm.controls['ToolType'].value ?? 0;
      run.PrimaryOrSecondary = this.addOrEditRunForm.controls['PrimaryOrSecondary'].value ?? 0;
      run.SagCorrectionLevel = this.addOrEditRunForm.controls['SagCorrectionLevel'].value ?? 0;
      run.StartDepth = startDepthToSave || 0;
      run.EndDepth = endDepthToSave || 0;
      run.StartTime = this.addOrEditRunForm.controls['StartTime'].value || defaultDate;
      run.EndTime = this.addOrEditRunForm.controls['EndTime'].value || defaultDate;
      run.NonMagAboveSensor = nonMagAboveToSave || 0;
      run.NonMagBelowSensor = nonMagBelowToSave || 0;
      run.DistanceToBit = distanceToBitToSave || 0;
      run.ToolfaceOffset = this.addOrEditRunForm.controls['ToolfaceOffset'].value || 0;

      this.setPreviousValueEmpty('InclinationTolerance');
      this.setPreviousValueEmpty('AzimuthLongCollarTolerance');

      run.InclinationTolerance = this.addOrEditRunForm.controls['InclinationTolerance'].value || 0.01;
      run.AzimuthLongCollarTolerance = this.addOrEditRunForm.controls['AzimuthLongCollarTolerance'].value || 0.01;
      run.Comments = this.addOrEditRunForm.controls['Comments'].value;
      run.IsPending = this.addOrEditRunForm.controls['IsPending'].value;
      run.WellId = this._internalUserCommonService.selectedWellDataForInternalUser.Id;
      run.AverageReturnTimeForRun = null; // Pending from backend side
      run.SurveyDescription = null;
      run.Well = this._internalUserCommonService.selectedWellDataForInternalUser;
      run.Deleted = false;
      run.RawSurveys = [];
      run.ShortSurveys = [];
      run.CreatedBy = this._commonService.userInfo.email;
      run.CreatedTime = getUTCNow();
      run.LastEditedBy = this._commonService.userInfo.email;
      run.LastEditedTime = getUTCNow();


      if (!this.isPositiveInteger(this.addOrEditRunForm.controls['RunNumber'].value)) {
        this.showErrorNotification("Run Number should be a positive number!");
        return;
      }

      if (this.checkEndDepthLessThanStartDepth(run.StartDepth, run.EndDepth)) {
        this.showErrorNotification("'Start Depth' should be less than 'End Depth'");
        return;
      }

      // Simple comparison matching WPF behavior - no default date checking
      const startTime = new Date(run.StartTime);
      const endTime = new Date(run.EndTime);
      if (startTime > endTime) {
        this.showErrorNotification("'Start Time' should be less than 'End Time'");
        return;
      }

      const formattedRunNumber = this.formatRunNumber(this.addOrEditRunForm.controls['RunNumber'].value);
      if (this._internalUserCommonService.selectedWellDataForInternalUser.Runs.findIndex(r => 
        this.isSameSerialNumber(r, formattedRunNumber, run.SerialNumber)) !== -1) {
        this.showErrorNotification("Serial Number already exists and must be unique for each run. Please change the Serial Number.");
        return;
      }

      if (this._internalUserCommonService.selectedWellDataForInternalUser.Runs.findIndex(r => 
        this.isSamePrimaryOrSecondary(r, formattedRunNumber, run.PrimaryOrSecondary)) !== -1) {
        this.showErrorNotification("Only one primary and one secondary per run!");
        return;
      }
      run.RunNumber = this.formatRunNumber(this.addOrEditRunForm.controls['RunNumber'].value),
        run = await this.createSolution(this._runSolutionJsonService.defaultRules, run, false, true);
      isModified = true;
    }
    if (isModified == true) {
      this._internalUserCommonService.wellModifiedStatus(this._internalUserCommonService.selectedWellDataForInternalUser.Id, true)
    }
  }

  setPreviousValueEmpty(controlName: string) {
    const control = this.addOrEditRunForm.get(controlName);
    if (control) {
      let currentValue = control.value;
      let previousValue = this.previousValues?.[controlName];
      if (currentValue === null || currentValue === undefined || currentValue === '' || isNaN(currentValue)) {
        currentValue = previousValue ?? 0.01;
      } else {
        currentValue = !isNaN(currentValue) ? parseFloat(currentValue) : 0.01;
      }
      this.previousValues[controlName] = currentValue;
      control.patchValue(currentValue);
    }
  }

  updateRunsAndSolutions(run: Run) {
    run = this.isSolutionOverlap(run)

    let runIndex = this._internalUserCommonService.selectedWellDataForInternalUser.Runs.findIndex(x => x.Id == run.Id)
    if (runIndex == -1) {
      this._internalUserCommonService.selectedWellDataForInternalUser.Runs.push(run)
      this._internalUserCommonService.selectedRun = run
    }
    else {
      this._internalUserCommonService.selectedWellDataForInternalUser.Runs[runIndex] = run
      this._internalUserCommonService.selectedRun = run
      
      if (this._internalUserCommonService.selectedWellDataForInternalUser.AllRawSurveys) {
        this._internalUserCommonService.selectedWellDataForInternalUser.AllRawSurveys = 
          this._internalUserCommonService.selectedWellDataForInternalUser.AllRawSurveys.map(survey => {
            if (survey.RunId === run.Id || survey.Run?.Id === run.Id) {
              return { ...survey, Run: run };
            }
            return survey;
          });
      }
      
      if (this._internalUserCommonService.selectedWellDataForInternalUser.AllShortSurveys) {
        this._internalUserCommonService.selectedWellDataForInternalUser.AllShortSurveys = 
          this._internalUserCommonService.selectedWellDataForInternalUser.AllShortSurveys.map(survey => {
            if (survey.RunId === run.Id || survey.Run?.Id === run.Id) {
              return { ...survey, Run: run };
            }
            return survey;
          });
      }
    }

    this.isAddOrEditRunVisible = false;
    this.addOrEditRunForm.reset();
    this.addOrEditRunForm = this.defaultRunForm();
    this._internalUserCommonService.isRunNumberUpdated.emit(true)
    this._internalUserCommonService.isSolutionUpdated.emit(true)
    this._internalUserCommonService.isSurveyUpdated.emit(true)
  }

  async copySolution(newSolution: Solution, includeSurveyData: boolean = true, run) {
    // Ensure the solution has a unique ID before copying properties
    if (!newSolution.Id) {
      newSolution.Id = uuidv4();
    }

    newSolution.AsaPassActions = this._internalUserCommonService.selectedSolution.AsaPassActions;
    newSolution.AsaFailActions = this._internalUserCommonService.selectedSolution.AsaFailActions;

    if (includeSurveyData) {
      for (const planSurvey of this._internalUserCommonService.selectedSolution.PlanSurveys) {
      }
    }

    newSolution.CazandraIngoredSurveys = this._internalUserCommonService.selectedSolution.CazandraIngoredSurveys;
    newSolution.CazandraExcludedSurveys = this._internalUserCommonService.selectedSolution.CazandraExcludedSurveys;
    newSolution.IcarusExcludedSurveys = this._internalUserCommonService.selectedSolution.IcarusExcludedSurveys;
    newSolution.IcarusIngoredSurveys = this._internalUserCommonService.selectedSolution.IcarusIngoredSurveys;
    newSolution.EndDepth = this._internalUserCommonService.selectedSolution.EndDepth;
    newSolution.EndTime = this._internalUserCommonService.selectedSolution.EndTime;
    newSolution.InclinationSolution = this._internalUserCommonService.selectedSolution.InclinationSolution;
    newSolution.IsEndDepthValid = this._internalUserCommonService.selectedSolution.IsEndDepthValid;
    newSolution.UseSagInc = this._internalUserCommonService.selectedSolution.UseSagInc;
    newSolution.IsQCTypeEnabled = this._internalUserCommonService.selectedSolution.IsQCTypeEnabled;
    newSolution.IsSolutionActive = this._internalUserCommonService.selectedSolution.IsSolutionActive;
    newSolution.IsSolutionTypeEnabled = this._internalUserCommonService.selectedSolution.IsSolutionTypeEnabled;
    newSolution.IsStartDepthValid = this._internalUserCommonService.selectedSolution.IsStartDepthValid;
    newSolution.MSASummary = this._internalUserCommonService.selectedSolution.MSASummary;
    newSolution.NorthReference = this._internalUserCommonService.selectedSolution.NorthReference;
    newSolution.ObservatoryStation = this._internalUserCommonService.selectedSolution.ObservatoryStation;
    newSolution.MSA = this._internalUserCommonService.selectedSolution.MSA;
    newSolution.PumpStatusFilter = this._internalUserCommonService.selectedSolution.PumpStatusFilter;
    newSolution.QCType = this._internalUserCommonService.selectedSolution.QCType;
    newSolution.QCTypes = this._internalUserCommonService.selectedSolution.QCTypes;
    newSolution.Service = this._internalUserCommonService.selectedSolution.Service;
    newSolution.SolutionType = this._internalUserCommonService.selectedSolution.SolutionType;
    newSolution.SolutionTypes = this._internalUserCommonService.selectedSolution.SolutionTypes;
    newSolution.StartDepth = this._internalUserCommonService.selectedSolution.StartDepth;
    newSolution.StartTime = this._internalUserCommonService.selectedSolution.StartTime;
    newSolution.ToolTypeOptions = this._internalUserCommonService.selectedSolution.ToolTypeOptions;
    newSolution.ShowEnd = this._internalUserCommonService.selectedSolution.ShowEnd;
    newSolution.RigTimeOffset = this._internalUserCommonService.selectedSolution.RigTimeOffset;
    newSolution.RigTimeOffsetForBinding = this._internalUserCommonService.selectedSolution.RigTimeOffsetForBinding;
    newSolution.MagneticModel = this._internalUserCommonService.selectedSolution.MagneticModel;
    newSolution.IcarusToolType = this._internalUserCommonService.selectedSolution.IcarusToolType;
    newSolution.AziType = this._internalUserCommonService.selectedSolution.AziType;
    newSolution.IPMToolCode = this._internalUserCommonService.selectedSolution.IPMToolCode;
    newSolution.DBxyz = this._internalUserCommonService.selectedSolution.DBxyz;
    newSolution.DBzMod = this._internalUserCommonService.selectedSolution.DBzMod;
    newSolution.DDipe = this._internalUserCommonService.selectedSolution.DDipe;
    newSolution.DBe = this._internalUserCommonService.selectedSolution.DBe;
    newSolution.DEC = this._internalUserCommonService.selectedSolution.DEC;
    newSolution.DBH = this._internalUserCommonService.selectedSolution.DBH;
    newSolution.CalculationDate = this._internalUserCommonService.selectedSolution.CalculationDate;
    newSolution.MagneticReference = this._internalUserCommonService.selectedSolution.MagneticReference;
    newSolution.CazandraSolution = this._internalUserCommonService.selectedSolution.CazandraSolution;
    newSolution.DBx = this._internalUserCommonService.selectedSolution.DBx;
    newSolution.DBy = this._internalUserCommonService.selectedSolution.DBy;
    newSolution.DBz = this._internalUserCommonService.selectedSolution.DBz;
    newSolution.SFBx = this._internalUserCommonService.selectedSolution.SFBx;
    newSolution.SFBy = this._internalUserCommonService.selectedSolution.SFBy;
    newSolution.IcarusSolution = this._internalUserCommonService.selectedSolution.IcarusSolution;
    newSolution.IcarusWellLatitude = this._internalUserCommonService.selectedSolution.IcarusWellLatitude;
    newSolution.CertainityValue = this._internalUserCommonService.selectedSolution.CertainityValue;
    newSolution.IcarusDGx = this._internalUserCommonService.selectedSolution.IcarusDGx;
    newSolution.IcarusDGy = this._internalUserCommonService.selectedSolution.IcarusDGy;
    newSolution.IcarusDGz = this._internalUserCommonService.selectedSolution.IcarusDGz;
    newSolution.IcarusSFGx = this._internalUserCommonService.selectedSolution.IcarusSFGx;
    newSolution.IcarusSFGy = this._internalUserCommonService.selectedSolution.IcarusSFGy;
    newSolution.ObservatoryStation = this._internalUserCommonService.selectedSolution.ObservatoryStation;
    newSolution.ObservatoryStationId = this._internalUserCommonService.selectedSolution.ObservatoryStationId;
    newSolution.ObsSiteBTotal = this._internalUserCommonService.selectedSolution.ObsSiteBTotal;
    newSolution.ObsDataType = this._internalUserCommonService.selectedSolution.ObsDataType;
    newSolution.ObsSiteDeclination = this._internalUserCommonService.selectedSolution.ObsSiteDeclination;
    newSolution.ObsSiteDip = this._internalUserCommonService.selectedSolution.ObsSiteDip;

    newSolution.ConsecutiveStation = this._internalUserCommonService.selectedSolution.ConsecutiveStation;
    newSolution.TheoreticGravity = this._internalUserCommonService.selectedSolution.TheoreticGravity;
    newSolution.IcarusStationsCount = this._internalUserCommonService.selectedSolution.IcarusStationsCount;

    newSolution.ForceManualTimeOffset = this._internalUserCommonService.selectedSolution.ForceManualTimeOffset;
    newSolution.ApplyBGMisalignment = this._internalUserCommonService.selectedSolution.ApplyBGMisalignment;
    newSolution.BGMisalignment = this._internalUserCommonService.selectedSolution.BGMisalignment;
    newSolution.ApplyBzOffset = this._internalUserCommonService.selectedSolution.ApplyBzOffset;
    newSolution.BzOffset = this._internalUserCommonService.selectedSolution.BzOffset;
    newSolution.UseIcarusGz = this._internalUserCommonService.selectedSolution.UseIcarusGz;
    newSolution.RawdataQuadrant = this._internalUserCommonService.selectedSolution.RawdataQuadrant;
    newSolution.TFCQuadrant = this._internalUserCommonService.selectedSolution.TFCQuadrant;
    newSolution.TransXYQuadrant = this._internalUserCommonService.selectedSolution.TransXYQuadrant;
    newSolution.SFEQuadrant = this._internalUserCommonService.selectedSolution.SFEQuadrant;
    newSolution.DIYQuadrant = this._internalUserCommonService.selectedSolution.DIYQuadrant;
    newSolution.CreatedBy = this._commonService.userInfo?.email || '';
    newSolution.CreatedTime = getUTCNow();
    newSolution.LastEditedBy = this._commonService.userInfo?.email || '';
    newSolution.LastEditedTime = getUTCNow();

    // Copy ASA Rules and Precondition Rules
    this.copyRules(newSolution, this._internalUserCommonService.selectedSolution);

    newSolution = this.loadDynamicQCValuesFromSolutionService(newSolution);
    newSolution = this.AreDepthsValid(newSolution);
    newSolution = await this._solutionService.getDefaultMagneticModel(newSolution);
    run.Solutions.push(newSolution);
    
    // Reassociate all raw surveys to solutions after adding the new solution
    this.reassociateSolutionsToRawSurveys(run);
    
    this.updateRunsAndSolutions(run);
  }

  private copyRules(newSolution: Solution, solutionToCopy: Solution): void {
    // Create a mapping of old precondition IDs to new precondition IDs
    const preConditionIds: Map<string, string> = new Map<string, string>();

    // First, copy all ASA Precondition Rules and create ID mapping
    if (solutionToCopy.ASAPreconditionRules && solutionToCopy.ASAPreconditionRules.length > 0) {
      solutionToCopy.ASAPreconditionRules.forEach(asaRule => {
        // Create a deep copy of the precondition rule
        const asaRuleToCopy = _.cloneDeep(asaRule);
        // Generate new ID for the copied rule
        const newId = uuidv4();
        // Map old PreConditionMapId to new rule ID
        preConditionIds.set(asaRule.PreConditionMapId, newId);
        // Update the copied rule with new ID
        asaRuleToCopy.Id = newId;
        asaRuleToCopy.PreConditionMapId = newId;
        // Add to the new solution
        newSolution.ASAPreconditionRules.push(asaRuleToCopy);
      });
    }

    // Then, copy all ASA Rules and link them to copied precondition rules
    if (solutionToCopy.ASARules && solutionToCopy.ASARules.length > 0) {
      solutionToCopy.ASARules.forEach(asaRule => {
        // Create a deep copy of the ASA rule
        const asaRuleToCopy = _.cloneDeep(asaRule);
        // Generate new ID for the copied rule
        asaRuleToCopy.Id = uuidv4();
        
        // Link to the copied precondition rule if it exists
        if (asaRule.PreConditionMapId && preConditionIds.has(asaRule.PreConditionMapId)) {
          // Update PreConditionMapId to point to the new precondition rule
          asaRuleToCopy.PreConditionMapId = preConditionIds.get(asaRule.PreConditionMapId);
          // Find and link the PreConditionRule object
          asaRuleToCopy.PreConditionRule = newSolution.ASAPreconditionRules.find(
            p => p.Id === asaRuleToCopy.PreConditionMapId
          ) || null;
        } else {
          const fallbackPreConditionRule = newSolution.ASAPreconditionRules.find(p => p.RuleName === 'None') || newSolution.ASAPreconditionRules[0] || null;
          asaRuleToCopy.PreConditionRule = fallbackPreConditionRule; asaRuleToCopy.PreConditionMapId = fallbackPreConditionRule?.PreConditionMapId || asaRule.PreConditionMapId || uuidv4();
        }

        // Add to the new solution
        newSolution.ASARules.push(asaRuleToCopy);
      });
    }
  }

  /**
   * Reassociate all raw surveys in a run to their appropriate solutions
   * This should be called after adding/removing/modifying solutions
   */
  public reassociateSolutionsToRawSurveys(run: Run): void {
    if (!run || !run.RawSurveys) {
      return;
    }

    // Update each raw survey's solution reference (Solution + SolutionId).
    // SolutionId MUST stay in sync — the workbench launch (openWorkbenchWindow)
    // looks up the solution from AllSolutions via lastSurvey.SolutionId. After a
    // delete + re-add of the same depth-range solution, the new Solution gets a
    // fresh GUID; if SolutionId is left stale, AllSolutions.find returns undefined
    // and the workbench launches with empty/wrong data.
    // Update each raw survey's solution reference.
    // IMPORTANT: only refresh SolutionId when a matching solution is found.
    // Setting SolutionId = null on delete creates a phantom save diff
    // (UPDATE RawSurvey SET SolutionId = null) that races with the
    // DELETE Solution diff and triggers an EF optimistic-concurrency
    // exception ("0 row(s) affected"). The save payload still carries
    // the (now stale) old GUID for orphaned surveys, but that is harmless
    // because the Solution row itself is being deleted in the same payload.
    // The workbench launch validates via depth+pump-status lookup
    // (findSolutionForRawSurveyDynamic), not via SolutionId, so the
    // WPF "no necessary inputs" popup still fires correctly.
    run.RawSurveys.forEach(rawSurvey => {
      const matched = this.findSolutionForRawSurvey(rawSurvey, run);
      rawSurvey.Solution = matched;
      if (matched) {
        rawSurvey.SolutionId = matched.Id;
        if (rawSurvey.CorrectedSurvey) {
          rawSurvey.CorrectedSurvey.Solution = matched;
        }
      }
      // When no match is found, leave rawSurvey.SolutionId and
      // rawSurvey.CorrectedSurvey.Solution untouched. Writing null to
      // SolutionId here would create a phantom UPDATE diff alongside the
      // DELETE Solution diff and trigger an EF optimistic-concurrency
      // exception ("0 row(s) affected").
    });
  }

  /**
   * Find the appropriate solution for a specific raw survey
   */
  public findSolutionForRawSurvey(rawSurvey: RawSurvey, run: Run): Solution | null {
    const pumpStatus = rawSurvey.CorrectedSurvey ? rawSurvey.CorrectedSurvey.PumpStatus : rawSurvey.PumpStatus;
    return this.findSolutionByDepthAndPumpStatus(rawSurvey.Depth, pumpStatus, run);
  }

  /**
   * Find solution that matches depth and pump status
   */
  public findSolutionByDepthAndPumpStatus(depth: number, pumpStatus: MxSSurveyPumpStatus, run: Run): Solution | null {
    let result: Solution | null = null;

    const solutions = run.Solutions.filter((solution: Solution) =>
      this.isDepthWithinRange(depth, solution.StartDepth, solution.EndDepth) &&
      this.solutionSupportsPumpStatus(pumpStatus, solution.AllowedPumpStatus)
    );

    if (solutions.length === 1) {
      result = solutions[0];
    } else if (solutions.length > 1) {
      // Found more than one solution, then we need to match on the specific pump status.
      result = this.findBestPumpStatusMatch(pumpStatus, solutions);
    }

    return result;
  }

  /**
   * Find the best pump status match based on precedence rules
   */
  public findBestPumpStatusMatch(pumpStatus: MxSSurveyPumpStatus, solutions: Solution[]): Solution | null {
    let result: Solution | null = null;

    switch (pumpStatus) {
      case MxSSurveyPumpStatus.NA:
        // Precedence = NAandOff , All
        result = solutions.find(x => x.PumpStatusFilter === MxSPumpStatusFilter.NAandOff) || null;
        if (result === null) {
          result = solutions.find(x => x.PumpStatusFilter === MxSPumpStatusFilter.All) || null;
        }
        break;

      case MxSSurveyPumpStatus.On:
        // Precedence = On , All
        result = solutions.find(x => x.PumpStatusFilter === MxSPumpStatusFilter.On) || null;
        if (result === null) {
          result = solutions.find(x => x.PumpStatusFilter === MxSPumpStatusFilter.All) || null;
        }
        break;

      case MxSSurveyPumpStatus.Off:
        // Precedence = Off , NAandOff, All
        result = solutions.find(x => x.PumpStatusFilter === MxSPumpStatusFilter.Off) || null;
        if (result === null) {
          result = solutions.find(x => x.PumpStatusFilter === MxSPumpStatusFilter.NAandOff) || null;
        }
        if (result === null) {
          result = solutions.find(x => x.PumpStatusFilter === MxSPumpStatusFilter.All) || null;
        }
        break;
    }

    return result;
  }

  /**
   * Check if depth is within solution's depth range
   */
  public isDepthWithinRange(depth: number, startDepth: number, endDepth: number): boolean {
    return depth >= startDepth && depth < endDepth;
  }

  /**
   * Check if solution supports the specific pump status
   */
  public solutionSupportsPumpStatus(pumpStatus: MxSSurveyPumpStatus, allowedPumpStatus: MxSSurveyPumpStatus): boolean {
    return (allowedPumpStatus & pumpStatus) === pumpStatus;
  }

  async createSolution(defaultMandatoryRules: MaxSurveyRule[], run: Run, iscopySolution, showEnd: boolean = false, updateWellModified: boolean = false): Promise<Run> {
    let depth: number = 1000000.0;
    let pumpStatusFilter: MxSPumpStatusFilter = MxSPumpStatusFilter.All;
    var result = this.findSolution(depth, pumpStatusFilter, run);
    
    // If solution already exists with the same depths, don't create a new one
    if (result != null) {
      return run;
    }
    
    let solution = new Solution();
    if (result == null) {
      const [startDepth, endDepth] = this.determineSolutionDepths(depth, run);
      solution.RunId = run.Id;
      solution.Run = run;
      solution.Id = uuidv4();
      solution.EndTime = getUTCNow();
      solution.StartTime = getUTCNow();
      solution.CreatedTime = getUTCNow();
      solution.LastEditedTime = getUTCNow();
      solution.CreatedBy = this._commonService.userInfo?.email || '';
      solution.LastEditedBy = this._commonService.userInfo?.email || '';
      solution.ShowEnd = showEnd;
      solution.PumpStatusFilter = MxSPumpStatusFilter.All;
      solution.QCType = MxSQCType.Static;
      solution.QCTypes = Object.values(MxSQCType).filter(value => typeof value === 'number') as MxSQCType[];
      solution.IsAdvancedMode = false;
      solution.MagneticReference = MxSMagneticModelType.BGGM;
      solution.MSA = MxSMSA.No;
      solution.AziType = solution.MSA == MxSMSA.No ? MxSAzimuthTypeEnum.ShortCollar : MxSAzimuthTypeEnum.LongCollar;
      solution.Sigma = 0.0;
      solution.UseIcarusGz = false;
      solution.ObservatoryStation = null;
      let dynamicQCParameters = await this._dynamicService.getDynamicQCParameters(solution.MagneticReference, solution.AziType, solution.MSA);
      solution.IPMToolCode = dynamicQCParameters.IPMToolCode;
      solution.DGxyz = dynamicQCParameters.DGxyz;
      solution.DBxyz = dynamicQCParameters.DBxyz;
      solution.DBzMod = dynamicQCParameters.DBzMod;
      solution.DEC = dynamicQCParameters.DEC;
      solution.DBH = dynamicQCParameters.DBH;
      solution.DDipe = dynamicQCParameters.DDipe;
      solution.DBe = dynamicQCParameters.DBe;
      solution.Sxy = dynamicQCParameters.Sxy;
      solution.DBNoise = dynamicQCParameters.DBNoise;
      solution.DDipNoise = dynamicQCParameters.DDipNoise;
      solution.MSASummary = this.setMSASummary(solution);
      solution.SolutionTypes = [MxSSolutionType.ShortCollar, MxSSolutionType.LongCollar];
      solution = RunsHelper.fillDefaultDynamicQCParameter(solution)
      // Use the well's GTotal as TheoreticGravity instead of the hardcoded default (1.0).
      // This matches WPF behavior where new solutions inherit the well property value.
      const wellGTotal = this._internalUserCommonService.selectedWellDataForInternalUser?.GTotal;
      if (wellGTotal != null && wellGTotal !== 0) {
        solution.TheoreticGravity = wellGTotal;
        solution.ActualGravity = wellGTotal;
      }
      solution.PumpStatusFilter = pumpStatusFilter,
        solution.IcarusWellLatitude = RunsHelper.getLatitude(this._internalUserCommonService.selectedWellDataForInternalUser),
        solution.IcarusToolType = RunsHelper.isIcarusToolType(run),
        solution.StartDepth = startDepth,
        solution.EndDepth = endDepth;
      if (!iscopySolution) {
        defaultMandatoryRules.forEach(rule => {
          // Clone the rule to avoid modifying the original global rule
          const clonedRule = JSON.parse(JSON.stringify(rule)) as MaxSurveyRule;

          // Check if precondition rule already exists by PreConditionMapId
          if (clonedRule.PreConditionRule && clonedRule.PreConditionRule.PreConditionMapId &&
            !solution.ASAPreconditionRules.some(p => p.PreConditionMapId === clonedRule.PreConditionRule.PreConditionMapId)) {
            const clonedPreCondition = JSON.parse(JSON.stringify(clonedRule.PreConditionRule)) as MaxSurveyPreConditionRule;
            solution = RunsHelper.addMaxSurveyPreConditionRule(solution, clonedPreCondition);
            // Update reference to newly added precondition
            clonedRule.PreConditionRule = solution.ASAPreconditionRules.find(p => p.PreConditionMapId === clonedPreCondition.PreConditionMapId);
            clonedRule.PreConditionMapId = clonedRule.PreConditionRule?.PreConditionMapId;
          } else if (clonedRule.PreConditionRule && clonedRule.PreConditionRule.PreConditionMapId) {
            // Use existing precondition rule
            clonedRule.PreConditionRule = solution.ASAPreconditionRules.find(p => p.PreConditionMapId === clonedRule.PreConditionRule.PreConditionMapId);
            clonedRule.PreConditionMapId = clonedRule.PreConditionRule?.PreConditionMapId;
          }

          solution = RunsHelper.addMaxSurveyRule(solution, clonedRule, this._commonService.userInfo.email);
        });
      }
      else {
        this.copySolution(solution, false, run);
      }
    }
    if (!iscopySolution) {
      solution = this.loadDynamicQCValuesFromSolutionService(solution);
      solution = await this._solutionService.getDefaultMagneticModel(solution);
      run.Solutions.push(solution);
      // Reassociate all raw surveys to solutions after adding the new solution
      this.reassociateSolutionsToRawSurveys(run);
      
      this.updateRunsAndSolutions(run);
    }
    if (updateWellModified == true) {
      this._internalUserCommonService.wellModifiedStatus(this._internalUserCommonService.selectedWellDataForInternalUser.Id, true)
    }
    return run;
  }

  public defaultRunForm() {
    const startTime = new Date();
    const endTime = new Date(startTime.getTime() + 60000); // +1 minute

    return this.fb.group({
      Id: [null],
      ShowEnd: [false],
      RunNumber: ['', [Validators.required]],
      SerialNumber: [],
      ToolType: [0],
      PrimaryOrSecondary: [0, [Validators.required]],
      SagCorrectionLevel: [0],
      StartTime: [startTime],
      EndTime: [endTime],
      StartDepth: [(0).toFixed(2), [Validators.required, this.numericValidator]],
      EndDepth: [(0).toFixed(2), [Validators.required, this.numericValidator]],
      NonMagAboveSensor: [(0).toFixed(2), [Validators.required, this.numericValidator]],
      NonMagBelowSensor: [(0).toFixed(2), [Validators.required, this.numericValidator]],
      DistanceToBit: [(0).toFixed(2), [Validators.required, this.numericValidator]],
      ToolfaceOffset: [null],
      InclinationTolerance: [(0.01).toFixed(2)],
      AzimuthLongCollarTolerance: [(0.01).toFixed(2)],
      Comments: [""],
      IsPending: [false],
    });
  }

  setMSASummary(solution): string | null {
    if (solution) {
      const description = this.cazandraDescriptions.find(i => i.value === solution.CazandraSolution);
      return solution.MSASummary = `Caz: ${description ? description.name : null} CS: ${solution.ConsecutiveStation} / Ica: (${MxSIcarusSolution[solution.IcarusSolution]}) CS: ${solution.IcarusStationsCount}`;
    }
  }

  public numericValidator(control: AbstractControl) {
    const value = control.value;
    if (isNaN(value)) {
      return { 'notANumber': true };
    }
    return null;
  }

  public AreDepthsValid(solution: Solution): Solution {
    if (solution?.EndDepth > solution?.StartDepth) {
      solution.IsEndDepthValid = true;
      solution.IsStartDepthValid = true;
    }
    else {
      solution.IsEndDepthValid = false;
      solution.IsStartDepthValid = false;
    }
    return solution;
  }

  loadDynamicQCValuesFromSolutionService(solution: Solution): Solution {
    if (solution.Mode === MxSDynamicQCModes.BasicMode || solution.Mode === MxSDynamicQCModes.AdvancedMode || solution.Mode === MxSDynamicQCModes.UserDefinedMode) {
      return this.loadDefaultDynamicQCValueFromSolutionProperties(solution);
    }
  }

  /**
   * Centralized method to update solution when Service changes
   * Matches WPF behavior: Updates ALL data BEFORE PropertyChanged event fires
   * Call this BEFORE emitting isSolutionUpdated event
   */
  async updateSolutionWithServiceChange(solution: Solution): Promise<Solution> {
    // 1. Update MagneticReference/AziType/MSA based on Service
    const updatedSolution = this.loadDynamicQCValuesFromSolutionService(solution);
    
    // 2. If Dynamic QC enabled, fetch QC limit values from XML
    if (updatedSolution && updatedSolution.Mode !== null && updatedSolution.Mode !== undefined) {
      try {
        const qcParams = await this._dynamicService.getDynamicQCParameters(
          updatedSolution.MagneticReference,
          updatedSolution.AziType,
          updatedSolution.MSA
        );
        
        // Update all 11 QC properties
        updatedSolution.IPMToolCode = qcParams.IPMToolCode;
        updatedSolution.DGxyz = qcParams.DGxyz;
        updatedSolution.DBxyz = qcParams.DBxyz;
        updatedSolution.DBzMod = qcParams.DBzMod;
        updatedSolution.DEC = qcParams.DEC;
        updatedSolution.DBH = qcParams.DBH;
        updatedSolution.DDipe = qcParams.DDipe;
        updatedSolution.DBe = qcParams.DBe;
        updatedSolution.Sxy = qcParams.Sxy;
        updatedSolution.DBNoise = qcParams.DBNoise;
        updatedSolution.DDipNoise = qcParams.DDipNoise;
        
        // 3. Update all solution references
        this.updateAllSolutionReferences(updatedSolution);
      } catch (error) {
        console.error('Failed to fetch Dynamic QC parameters:', error);
        // Still update references even if fetch fails
        this.updateAllSolutionReferences(updatedSolution);
      }
    } else if (updatedSolution) {
      // No Dynamic QC enabled, just update references
      this.updateAllSolutionReferences(updatedSolution);
    }
    
    return updatedSolution || solution;
  }

  /**
   * Update solution in all three locations to ensure consistency
   */
  private updateAllSolutionReferences(updatedSolution: Solution): void {
    const selectedSolutionIndex = this._internalUserCommonService.selectedRun?.Solutions?.findIndex(
      x => x.Id === updatedSolution.Id
    );
    
    // 1. Update in Run.Solutions array
    if (selectedSolutionIndex !== undefined && selectedSolutionIndex !== -1 && this._internalUserCommonService.selectedRun?.Solutions) {
      Object.assign(this._internalUserCommonService.selectedRun.Solutions[selectedSolutionIndex], updatedSolution);
    }
    
    // 2. Update selectedSolution if this is the currently selected solution
    if (this._internalUserCommonService.selectedSolution?.Id === updatedSolution.Id) {
      Object.assign(this._internalUserCommonService.selectedSolution, updatedSolution);
    }
    
    // 3. Update in AllSolutions array (Process API uses this)
    const allSolutionsIndex = this._internalUserCommonService.selectedWellDataForInternalUser.AllSolutions?.findIndex(
      s => s.Id === updatedSolution.Id
    );
    if (allSolutionsIndex !== undefined && allSolutionsIndex !== -1 && this._internalUserCommonService.selectedWellDataForInternalUser.AllSolutions) {
      Object.assign(this._internalUserCommonService.selectedWellDataForInternalUser.AllSolutions[allSolutionsIndex], updatedSolution);
    }
  }

  loadDefaultDynamicQCValueFromSolutionProperties(solution: Solution): Solution {
    const service = solution.Service; // Assuming 'service' is a property of the class

    switch (service) {
      case MxSSolutionService.MFM:
        solution.MagneticReference = MxSMagneticModelType.BGGM;
        if (solution.SolutionType === MxSSolutionType.LongCollar) {
          solution.AziType = MxSAzimuthTypeEnum.LongCollar;
        } else if (solution.SolutionType === MxSSolutionType.ShortCollar) {
          solution.AziType = MxSAzimuthTypeEnum.ShortCollar;
        }
        solution.MSA = MxSMSA.No;
        break;

      case MxSSolutionService.MFMCaz:
      case MxSSolutionService.MFMCazIca:
        solution.MagneticReference = MxSMagneticModelType.BGGM;
        const cazSolutionName = this.cazandraDescriptions.find(d => d.value === solution.CazandraSolution)?.name || '';
        if (cazSolutionName.includes("L")) {
          solution.AziType = MxSAzimuthTypeEnum.LongCollar;
        } else if (cazSolutionName.includes("S")) {
          solution.AziType = MxSAzimuthTypeEnum.ShortCollar;
        }
        solution.MSA = MxSMSA.Yes;
        break;

      case MxSSolutionService.MFMIca:
        solution.MagneticReference = MxSMagneticModelType.BGGM;
        if (solution.SolutionType === MxSSolutionType.LongCollar) {
          solution.AziType = MxSAzimuthTypeEnum.LongCollar;
        } else if (solution.SolutionType === MxSSolutionType.ShortCollar) {
          solution.AziType = MxSAzimuthTypeEnum.ShortCollar;
        }
        solution.MSA = MxSMSA.Yes;
        break;

      case MxSSolutionService.MFMIFR:
        solution.MagneticReference = MxSMagneticModelType.IFR1;
        if (solution.SolutionType === MxSSolutionType.LongCollar) {
          solution.AziType = MxSAzimuthTypeEnum.LongCollar;
        } else if (solution.SolutionType === MxSSolutionType.ShortCollar) {
          solution.AziType = MxSAzimuthTypeEnum.ShortCollar;
        }
        solution.MSA = MxSMSA.No;
        break;

      case MxSSolutionService.MFMIFRCaz:
      case MxSSolutionService.MFMIFRCazIca:
        solution.MagneticReference = MxSMagneticModelType.IFR1;
        const ifr1CazSolutionName = this.cazandraDescriptions.find(d => d.value === solution.CazandraSolution)?.name || '';
        if (ifr1CazSolutionName.includes("L")) {
          solution.AziType = MxSAzimuthTypeEnum.LongCollar;
        } else if (ifr1CazSolutionName.includes("S")) {
          solution.AziType = MxSAzimuthTypeEnum.ShortCollar;
        }
        solution.MSA = MxSMSA.Yes;
        break;

      case MxSSolutionService.MFMIFRIca:
        solution.MagneticReference = MxSMagneticModelType.IFR1;
        if (solution.SolutionType === MxSSolutionType.LongCollar) {
          solution.AziType = MxSAzimuthTypeEnum.LongCollar;
        } else if (solution.SolutionType === MxSSolutionType.ShortCollar) {
          solution.AziType = MxSAzimuthTypeEnum.ShortCollar;
        }
        solution.MSA = MxSMSA.Yes;
        break;

      case MxSSolutionService.MFMIIFR:
        solution.MagneticReference = MxSMagneticModelType.IFR2;
        if (solution.SolutionType === MxSSolutionType.LongCollar) {
          solution.AziType = MxSAzimuthTypeEnum.LongCollar;
        } else if (solution.SolutionType === MxSSolutionType.ShortCollar) {
          solution.AziType = MxSAzimuthTypeEnum.ShortCollar;
        }
        solution.MSA = MxSMSA.No;
        break;

      case MxSSolutionService.MFMIIFRCaz:
      case MxSSolutionService.MFMIIFRCazIca:
        solution.MagneticReference = MxSMagneticModelType.IFR2;
        const ifr2CazSolutionName = this.cazandraDescriptions.find(d => d.value === solution.CazandraSolution)?.name || '';
        if (ifr2CazSolutionName.includes("L")) {
          solution.AziType = MxSAzimuthTypeEnum.LongCollar;
        } else if (ifr2CazSolutionName.includes("S")) {
          solution.AziType = MxSAzimuthTypeEnum.ShortCollar;
        }
        solution.MSA = MxSMSA.Yes;
        break;

      case MxSSolutionService.MFMIIFRIca:
        solution.MagneticReference = MxSMagneticModelType.IFR2;
        if (solution.SolutionType === MxSSolutionType.LongCollar) {
          solution.AziType = MxSAzimuthTypeEnum.LongCollar;
        } else if (solution.SolutionType === MxSSolutionType.ShortCollar) {
          solution.AziType = MxSAzimuthTypeEnum.ShortCollar;
        }
        solution.MSA = MxSMSA.Yes;
        break;

      default:
        return;
    }
    if (solution.MagneticReference != null && solution.AziType != null && solution.MSA !== undefined) {
      solution.IPMToolCode = this._dynamicService.buildIPMToolCode(solution.MagneticReference, solution.AziType, solution.MSA);
    }
    return solution;
  }

  findSolution(depth: number, pumpStatusFilter: MxSPumpStatusFilter, run: Run): Solution | undefined {
    const solution = run.Solutions.find(s =>
      this.isDepthInRange(s, depth) &&
      s.PumpStatusFilter === pumpStatusFilter
    );
    return solution;
  }

  isDepthInRange(solution: Solution, depth: number): boolean {
    return depth >= solution.StartDepth && depth < solution.EndDepth;
  }

  private determineSolutionDepths(depth: number, run: Run): [number, number] {
    let startDepth = 0.0;
    let endDepth = depth !== MxSConstant.MaximumDepth ? depth : MxSConstant.MaximumDepth;

    let startDepthDiff = Number.MAX_VALUE;
    let endDepthDiff = Number.MAX_VALUE;

    for (const solution of run.Solutions) {
      if (solution.EndDepth <= depth && Math.abs(depth - solution.EndDepth) < startDepthDiff) {
        startDepth = solution.EndDepth;
        startDepthDiff = Math.abs(depth - solution.EndDepth);
      }

      if (solution.StartDepth > depth && Math.abs(depth - solution.StartDepth) < endDepthDiff) {
        endDepth = solution.StartDepth;
        endDepthDiff = Math.abs(depth - solution.StartDepth);
      }
    }
    return [startDepth, endDepth];
  }

  showNotification(message: string) {
    this._notification.success('', `'${message}`, {
      nzClass: 'notification-class',
      nzPlacement: 'topRight',
      nzDuration: 2000,
    });
  }
  //krishna made changes
  showErrorNotification(message: string) {
    this._notification.error('', message, {
      nzClass: 'notification-class',
      nzPlacement: 'topRight',
      nzDuration: 5000,
    });
  }

  public getSelectedSurvey(selectrawSurveyIdsRecord: string): RawSurvey[] {
    if (selectrawSurveyIdsRecord) {
      const rawSurveyIds: string[] = selectrawSurveyIdsRecord.split(',');
      const rawSurveysForAnalysis: RawSurvey[] = this.getRawSurveysForAnalysis();
      return rawSurveysForAnalysis.filter(rawSurvey => {
        return rawSurveyIds.some(id => {
          const [idDateTime, idDepth] = id.split('|');
          const surveyDateTime = this.datePipe.transform(rawSurvey.DateTime, 'yyyy-MM-dd HH:mm:ss');
          return idDateTime === surveyDateTime && Math.abs(parseFloat(idDepth) - rawSurvey.Depth) < 0.0001;
        });
      });
    }
    else {
      return []
    }
  }

  public getUnSelectedSurveys(selectrawSurveyIdsRecord: string) {
    if (selectrawSurveyIdsRecord) {
      const rawSurveyIds: string[] = selectrawSurveyIdsRecord.split(',');
      const rawSurveysForAnalysis: RawSurvey[] = this.getRawSurveysForAnalysis();
      return rawSurveysForAnalysis.filter(rawSurvey => {
        return !rawSurveyIds.some(id => {
          const [idDateTime, idDepth] = id.split('|');
          const surveyDateTime = this.datePipe.transform(rawSurvey.DateTime, 'yyyy-MM-dd HH:mm:ss');
          return idDateTime === surveyDateTime && Math.abs(parseFloat(idDepth) - rawSurvey.Depth) < 0.0001;
        });
      });
    }
    else {
      return []
    }
  }

  public getRawSurveysForAnalysis(): RawSurvey[] {
    const allRawSurveys = this._internalUserCommonService.selectedWellDataForInternalUser.AllRawSurveys;
    const rawSurveysForAnalysis = allRawSurveys.filter(rawSurvey =>
      rawSurvey.ImportSource === MxSImportFileType.ADI ||
      rawSurvey.ImportSource === MxSImportFileType.Realtime ||
      rawSurvey.ImportSource === MxSImportFileType.Excel ||
      rawSurvey.ImportSource === MxSImportFileType.DataGrid ||
      rawSurvey.ImportSource === MxSImportFileType.ThirdParty
    );

    if (rawSurveysForAnalysis.length === 0) {
      return rawSurveysForAnalysis;
    }
    return rawSurveysForAnalysis.sort((a, b) => {
      const depthDiff = a.Depth - b.Depth;
      if (depthDiff !== 0) return depthDiff;

      const dateA = new Date(a.DateTime).getTime();
      const dateB = new Date(b.DateTime).getTime();
      return dateA - dateB;
    });
  }

  public updateSolutionExcludeAndIgnoreSurveys(selectedRawSurveys: RawSurvey[], selectedSurveyService: MxSSelectedSurveyService, selectedSurveyType: MxSSelectedSurveyType) {
    const surveyIdsRecord = this.getSelectedSurveyIdsRecord(selectedRawSurveys);
    if (selectedSurveyService === MxSSelectedSurveyService.Icarus) {
      if (selectedSurveyType === MxSSelectedSurveyType.Ignored) {
        this._internalUserCommonService.selectedSolution.IcarusIngoredSurveys = surveyIdsRecord;
      }
      else if (selectedSurveyType === MxSSelectedSurveyType.Excluded) {
        this._internalUserCommonService.selectedSolution.IcarusExcludedSurveys = surveyIdsRecord;
      }
    }
    else if (selectedSurveyService === MxSSelectedSurveyService.Cazandra) {
      if (selectedSurveyType === MxSSelectedSurveyType.Ignored) {
        this._internalUserCommonService.selectedSolution.CazandraIngoredSurveys = surveyIdsRecord;
      }
      else if (selectedSurveyType === MxSSelectedSurveyType.Excluded) {
        this._internalUserCommonService.selectedSolution.CazandraExcludedSurveys = surveyIdsRecord;
      }
    }
  }

  public getSelectedSurveyIdsRecord(rawSurveys: RawSurvey[]): string {
    if (!rawSurveys || rawSurveys.length === 0) {
      return '';
    }

    let result = '';
    for (const survey of rawSurveys) {
      // Match C# double.ToString() behavior: use toPrecision to get full precision, then remove trailing zeros
      let depthStr = survey.Depth.toPrecision(15); // C# double has ~15-17 significant digits
      // Convert from scientific notation if needed and remove trailing zeros
      depthStr = parseFloat(depthStr).toString();
      result += this.datePipe.transform(survey.DateTime, 'yyyy-MM-dd HH:mm:ss') + '|' + depthStr + ',';
    }
    result = result.slice(0, -1);
    return result;
  }

  public isSolutionOverlap(run: Run): Run {
    if (!run || !run.Solutions) {
      //return false;
    }

    let depthFailed = false;
    const solutions: Solution[] = [];

    for (let solution of run.Solutions) {
      solution = this.AreDepthsValid(solution)
      if (solution.IsStartDepthValid && solution.IsEndDepthValid) {
        solutions.push(solution);
      } else {
        depthFailed = true;
      }
    }

    const onList = solutions.filter(item => item.PumpStatusFilter === MxSPumpStatusFilter.On);
    const offList = solutions.filter(item => item.PumpStatusFilter === MxSPumpStatusFilter.Off);
    const allList = solutions.filter(item => item.PumpStatusFilter === MxSPumpStatusFilter.All);

    const overlapOn = this.isSolutionsOverlap(onList);
    const overlapOff = this.isSolutionsOverlap(offList);
    const overlapAll = this.isSolutionsOverlap(allList);
    if (overlapAll == true) {
      solutions.forEach(solution => {
        let solutionIndex = run.Solutions.findIndex(x => x.Id == solution.Id);
        if (solutionIndex != -1) {
          run.Solutions[solutionIndex] = solution;
        }
      });
    }
    return run;

  }

  isSolutionsOverlap(solutions: Solution[]): boolean {
    let result = false;

    solutions.sort((x, y) => x.StartDepth - y.StartDepth);

    for (let i = 0; i < solutions.length - 1; i++) {
      const s1 = solutions[i];

      for (let j = i + 1; j < solutions.length; j++) {
        const s2 = solutions[j];

        // Check for overlapping start depths
        if (s1.StartDepth === s2.StartDepth) {
          s1.IsStartDepthValid = false;
          s2.IsStartDepthValid = false;
          result = true;
        }

        // Check for overlapping ranges
        if (s2.StartDepth < s1.EndDepth) {
          s2.IsStartDepthValid = false;
          s1.IsEndDepthValid = false;
          result = true;

          if (s2.EndDepth <= s1.EndDepth) {
            s2.IsEndDepthValid = false;
          }
        }
      }
    }
    return result;
  }

  formatRunNumber(runNumber: number): string {
    let result: string = runNumber.toString();
    if (!runNumber || runNumber.toString().trim().length >= 4) {
      return result;
    }

    const realRunNumber: number = parseInt(runNumber.toString());
    if (!isNaN(realRunNumber)) {
      result = realRunNumber.toString().padStart(4, '0');
    }

    return result;
  }


  checkEndDepthLessThanStartDepth(startDepth: any, endDepth: any): boolean {
    startDepth = parseFloat(startDepth);
    endDepth = parseFloat(endDepth);
    return startDepth > endDepth;
  }

  checkEndTimeLessThanStartTime(startTime: any, endTime: any): boolean {
    if (new Date(startTime).getTime() > new Date(endTime).getTime()) {

      return true;
    }
    return false;
  }

  isPositiveInteger(runNumber: string): boolean {
    const outCome = Number(runNumber);
    return Number.isInteger(outCome) && outCome > 0 && outCome <= Number.MAX_SAFE_INTEGER;
  }

  isSameSerialNumber(run: Run, runNumber: string, serialNumber: number): boolean {
    return run.RunNumber === runNumber && Number(run.SerialNumber) === serialNumber;
  }

  isSamePrimaryOrSecondary(run: Run, runNumber: string, primaryOrSecondary: number): boolean {
    return run.RunNumber === runNumber && Number(run.PrimaryOrSecondary) === primaryOrSecondary;
  }

  isSameSerialNumberWithDifferentRunInstance(run: Run, currentRunId: string, runNumber: string, serialNumber: number): boolean {
    return run.Id !== currentRunId && this.isSameSerialNumber(run, runNumber, serialNumber);
  }

  isSamePrimaryOrSecondaryWithDifferentRunInstance(run: Run, currentRunId: string, runNumber: string, primaryOrSecondary: number): boolean {
    return run.Id !== currentRunId && this.isSamePrimaryOrSecondary(run, runNumber, primaryOrSecondary);
  }
}
