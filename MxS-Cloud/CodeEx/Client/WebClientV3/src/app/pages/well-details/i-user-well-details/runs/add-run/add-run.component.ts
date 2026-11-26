import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormControl, FormGroup, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzGridModule } from 'ng-zorro-antd/grid';
import { MxSAzimuthTypeEnum } from 'src/app/enums/MxSAzimuthTypeEnum';
import { MxSFormatType } from 'src/app/enums/MxSFormatTypeEnum';
import { IcarusProbeEnum } from 'src/app/enums/MxSIcarusProbeEnum';
import { MxSIcarusSolution } from 'src/app/enums/MxSIcarusSolution';
import { MxSInclinationSolutionType } from 'src/app/enums/MxSInclinationSolutionType';
import { MxSLogicalConditionEnum } from 'src/app/enums/MxSLogicalConditionEnum';
import { MxSOperatorsEnum } from 'src/app/enums/MxSOperatorsEnum';
import { MxSPrimaryOrSecondary } from 'src/app/enums/MxSPrimaryOrSecondary';
import { MxSPumpStatusFilter } from 'src/app/enums/MxSPumpStatusFilter';
import { MxSSagCorrectionLevel } from 'src/app/enums/MxSSagCorrectionLevel';
import { MxSSolutionService } from 'src/app/enums/MxSSolutionService';
import { MxSSolutionType } from 'src/app/enums/MxSSolutionType';
import { MxSToolTypeOptions } from 'src/app/enums/MxSToolTypeOptions';
import { MxSUnitSystemEnum } from 'src/app/enums/MxSUnitSystemEnum';
import { Run } from 'src/app/models/Runs';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { RunService } from 'src/app/services/run.service';
import { NzToolTipModule } from 'ng-zorro-antd/tooltip';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzInputModule } from 'ng-zorro-antd/input';
import { EnumKeyValueListPipe } from 'src/app/pipes/enum-key-value.pipe';
import { NzDividerModule } from 'ng-zorro-antd/divider';
import { NzDatePickerModule } from 'ng-zorro-antd/date-picker';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { AlphabeticalSortPipe } from 'src/app/pipes/aplabatic-sort.pipe';
import { MxSConstant } from 'src/app/constants/MxSConstant';
import { UnitLabelPipe } from '../../../../../pipes/unit-label.pipe';

@Component({
  selector: 'app-add-run',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    FormsModule,
    NzButtonModule,
    NzGridModule,
    NzToolTipModule,
    NzSelectModule,
    NzInputModule,
    NzFormModule,
    EnumKeyValueListPipe,
    NzDividerModule,
    NzDatePickerModule,
    NzCheckboxModule,
    AlphabeticalSortPipe,
    UnitLabelPipe,
  ],
  templateUrl: './add-run.component.html',
  styleUrl: './add-run.component.less',
})
export class AddRunComponent {
  public toolTypeOptions = MxSToolTypeOptions;
  public solutionTypeList = MxSSolutionType;
  public pumpsStatusList = MxSPumpStatusFilter;
  public primaryOrSecondaryOptions = MxSPrimaryOrSecondary;
  public sagCorrectionLevelOptions = MxSSagCorrectionLevel;
  public serviceOptions = MxSSolutionService;
  public inclinationSolutionType = MxSInclinationSolutionType;
  public azimuthType = MxSAzimuthTypeEnum;
  public icarusSolution = MxSIcarusSolution;
  public icarusProbeEnum = IcarusProbeEnum;
  public operatorsEnum = MxSOperatorsEnum;
  public logicalConditionEnum = MxSLogicalConditionEnum;
  public unitSystemEnum = MxSUnitSystemEnum;
  public formatTypeEnum = MxSFormatType;
  public unitSystem: number;

  private isCallFromService = false;

  constructor(
    public _runService: RunService,
    public _internalUserCommonService: InternalUserCommonService
  ) {
    this.subscribeToShowEnd();
  }
  ngOnInit(): void {
    this._internalUserCommonService.unitSystemChanged.subscribe(newUnitSystem => {
      this.unitSystem = newUnitSystem;
      // Re-format depth fields when unit system changes
      this.formatDepthFieldsOnInit();
    });

    // Format depth fields on initial load
      this.formatDepthFieldsOnInit();
  }

  private formatDepthFieldsOnInit(): void {
    const depthFields = ['StartDepth', 'EndDepth', 'NonMagAboveSensor', 'NonMagBelowSensor', 'DistanceToBit'];
    const currentUnitSystem = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem;
    const decimalPlaces = currentUnitSystem === 1 ? 3 : 2; // Metric: 3, English: 2

    depthFields.forEach(fieldName => {
      const control = this._runService.addOrEditRunForm.get(fieldName);
      if (control && control.value !== null && control.value !== undefined && control.value !== '' && control.value !== 'End') {
        const value = parseFloat(control.value);
        if (!isNaN(value)) {
          control.setValue(value.toFixed(decimalPlaces), { emitEvent: false });
        }
      }
    });
  }


  public runNumberAsyncValidator(): void {
    // let pors: number = this._runService.addOrEditRunForm.get('PrimaryOrSecondary').value
    // let run: number = Number(this._runService.addOrEditRunForm.get('RunNumber').value)
    // if (run) {
    //   let i = this._internalUserCommonService.selectedWellDataForInternalUser.Runs.findIndex((w: Run) => {
    //     return (Number(w.RunNumber) == run) && w.PrimaryOrSecondary == pors
    //   });
    //   // if (i > -1) {
    //   //   this._runService.addOrEditRunForm.controls['RunNumber'].setErrors({ duplicated: true })
    //   // }
    //   // else {
    //   //   this._runService.addOrEditRunForm.controls['RunNumber'].setErrors(null)
    //   // }

    // }
    let pors: number = this._runService.addOrEditRunForm.get('PrimaryOrSecondary').value;
    let run: number = Number(this._runService.addOrEditRunForm.get('RunNumber').value);
    let currentRunId = this._internalUserCommonService.selectedRun?.Id;

    if (run) {
      let index = this._internalUserCommonService.selectedWellDataForInternalUser.Runs.findIndex(
        (w: Run) => {
          return (
            Number(w.RunNumber) == run && w.PrimaryOrSecondary == pors && w.Id !== currentRunId
          );
        }
      );

      if (index > -1) {
        this._runService.addOrEditRunForm.controls['RunNumber'].setErrors({ duplicated: true });
      } else {
        this._runService.addOrEditRunForm.controls['RunNumber'].setErrors(null);
      }
    }
  }
  formatToTwoDecimal(controlName: string) {
    const control = this._runService.addOrEditRunForm.get(controlName);
    if (control && control.value !== null && control.value !== undefined && control.value !== '') {
      const inputValue = control.value.toString();
      
      if (inputValue.includes('e') || inputValue.includes('E') || inputValue.length > 15) {
        return;
      }

      const numericValue = parseFloat(inputValue);
      if (!isNaN(numericValue)) {
        control.setValue(numericValue.toFixed(2));
      }
    }
  }
    formatDecimals(controlName: string) {
    const control = this._runService.addOrEditRunForm.get(controlName);
    if (control && control.value !== null && control.value !== undefined && control.value !== '') {
      const inputValue = control.value.toString();
      
      if (inputValue.includes('e') || inputValue.includes('E') || inputValue.length > 15) {
        return;
      }

      const numericValue = parseFloat(inputValue);
      if (!isNaN(numericValue)) {
        const currentUnitSystem = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem;
        const decimalPlaces = currentUnitSystem === 1 ? 3 : 2; // Metric: 3, English: 2
        control.setValue(numericValue.toFixed(decimalPlaces));
      }
    }
  }

  subscribeToShowEnd() {
    this._runService.addOrEditRunForm.get('ShowEnd').valueChanges.subscribe(checked => {
      if (this.isCallFromService) return;
      this.updateEndDepthAndShowEnd(checked);
    });
  }

  private updateEndDepthAndShowEnd(checked?: boolean) {
    this.isCallFromService = true;
    const currentUnitSystem = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem;
    const isMetric = currentUnitSystem === MxSUnitSystemEnum.Metric;
    const decimalPlaces = isMetric ? 3 : 2; // Metric: 3 decimals, English: 2 decimals
    const conversionFactor = 0.3048; // feet to meters

    if (checked) {
      this._runService.addOrEditRunForm.controls['EndDepth'].setValue('End');
      this._runService.addOrEditRunForm.controls['ShowEnd'].setValue(true);
      this._runService.addOrEditRunForm.controls['EndDepth'].disable();
    } else {
      // Convert MaximumDepth to metric if needed
      const endDepthValue = isMetric 
        ? (MxSConstant.MaximumDepth * conversionFactor)
        : MxSConstant.MaximumDepth;
      
      this._runService.addOrEditRunForm.controls['EndDepth'].setValue(
        endDepthValue.toFixed(decimalPlaces)
      );
      this._runService.addOrEditRunForm.controls['ShowEnd'].setValue(false);
      this._runService.addOrEditRunForm.controls['EndDepth'].enable();
    }
    this.isCallFromService = false;
  }
}
