import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, ViewChild } from '@angular/core';
import {
  ReactiveFormsModule,
  UntypedFormBuilder,
  UntypedFormGroup,
  Validators,
} from '@angular/forms';
import * as _ from 'lodash';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { NzPageHeaderModule } from 'ng-zorro-antd/page-header';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { NzResizableModule, NzResizeEvent } from 'ng-zorro-antd/resizable';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzTableComponent, NzTableModule, NzTableQueryParams } from 'ng-zorro-antd/table';
import { NzToolTipModule } from 'ng-zorro-antd/tooltip';
import { Subject, catchError, of, takeUntil } from 'rxjs';
import { MxSFormatType } from 'src/app/enums/MxSFormatTypeEnum';
import { MxSGlobalOperator } from 'src/app/enums/MxSGlobalOperator';
import { MxSOperatorsEnum } from 'src/app/enums/MxSOperatorsEnum';
import { MxSUnitSystemEnum } from 'src/app/enums/MxSUnitSystemEnum';
import { GlobalRules } from 'src/app/models/Admin/GlobalRules';
import { Precondition } from 'src/app/models/Admin/Precondition';
import { EnumKeyValueListPipe } from 'src/app/pipes/enum-key-value.pipe';
import { AdminJsonService } from 'src/app/services/admin-json.service';
import { CommonService } from 'src/app/services/common.service';
import { CommunicationService } from 'src/app/services/communication.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { EquationUnit } from 'src/app/models/EquationUnit';
import { DraggableModalDirective } from '../../../directives/draggable-modal.directive';

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

@Component({
  selector: 'app-global-rules',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    NzFormModule,
    NzTableModule,
    NzInputModule,
    NzResizableModule,
    NzButtonModule,
    NzPopconfirmModule,
    NzIconModule,
    NzModalModule,
    NzSelectModule,
    EnumKeyValueListPipe,
    NzCheckboxModule,
    NzPageHeaderModule,
    NzToolTipModule,
    DraggableModalDirective,
  ],
  templateUrl: './global-rules.component.html',
  styleUrl: './global-rules.component.less',
})
export class GlobalRulesComponent {
  equation1: any;
  equation2: any;
  onKeyDown($event: KeyboardEvent) {
    throw new Error('Method not implemented.');
  }

  @ViewChild('virtualTable', { static: false }) nzTableComponent?: NzTableComponent<any>;
  private destroy$ = new Subject<boolean>();
  private unitConversionTimeout: any;
  public sortColumn: string | null = null;
  public sortOrder: string | null = null;
  public GlobalRulesModalTitle: string = 'Add GlobalRule Info';
  public addNewData: boolean = false;
  public isMandatory: boolean = false;
  public selectedRow: any;
  public AsaRuleArr: Array<any> = Array<any>();
  public preConditionEnum = MxSOperatorsEnum;
  public PreConRuleArr: Array<any> = Array<any>();
  public showGlobalModal: boolean = false;
  public globalForm: UntypedFormGroup;
  public mxSGlobalOperator = MxSGlobalOperator;
  public showPreconditionModal: boolean = false;
  PreConditionRuleModalTitle: string = 'Add PreCondition Rule Info';
  public preconditionForm: UntypedFormGroup;
  // public globalRulesData: GlobalRules[] = [];
  // public globalRulesRawData: GlobalRules[] = [];
  // public globalRuleHeaders: any = [];
  // public precondarr: Array<any> = Array<any>();
  // public preconditionRules: Precondition[] = [];
  // public preconditionRawRules: Precondition[] = [];
  // public ASAEquationsData: any = [];
  // public CorrectedSurveyFormats: any;
  // public wellSelectorFormats: any;
  // public runFormats: any;
  // public solutionFormats: any;
  // public derivedFormats: any;
  // filteredEquations: string[] = [];
  // public displayUnitNames: any;
  // listOfOption: Array<{ value: string; text: string }> = [];

  private PARAMETERPREVFORMAT = ':PREV';
  private WELL_PREFIX = 'W_';
  private Run_PREFIX = 'R_';
  private Solution_PREFIX = 'S_';
  private DeverivedValues_PREFIX = 'D_';
  private CorrectedSurvey_PREFIX = 'C_';
  searchTerm: string = '';
  private excludedPatterns: string[] = ['$', '@', '#', '"', '`', ';', '{', '}', '\\'];
  public selectedGlobalRuleData: GlobalRules[] = [];
  public lastSelectedGlobalRuleRow: number | null = null;
  public selectedPreConditionRuleData: Precondition[] = [];
  public lastSelectedPreConditionRuleRow: number | null = null;
  public showEquationDropdown = false;
  public showEquationDropdownRHS = false;
  public originalOptions: any[] = [];
  public filteredOptions: any[] = [];
  public filteredOptionsRHS: any[] = [];

  filterEquations(searchTerm: string) {
    if (searchTerm.trim() === '') {
      this._adminJsonService.filteredEquations = this._adminJsonService.ASAEquationsData;
      return;
    }
    this._adminJsonService.filteredEquations = this._adminJsonService.ASAEquationsData.filter(
      equation => equation.toLowerCase().includes(searchTerm.toLowerCase())
    );
  }

  constructor(
    public _internalUserCommonService: InternalUserCommonService,
    private _communicationService: CommunicationService,
    private fb: UntypedFormBuilder,
    private _notification: NzNotificationService,
    private cdr: ChangeDetectorRef,
    private _commonService: CommonService,
    public _adminJsonService: AdminJsonService
  ) {
    // this._communicationService.getAdminHeaders("GlobalRuleHeaders").subscribe((data => {
    //   this.globalRuleHeaders = data;
    // }))
    // this.getPreconditionRules();
    // this.getGlobalRules();
    // this._communicationService.getASAEquationsData().subscribe((data => {
    //   this.ASAEquationsData = data;
    //   this.filteredEquations = this.ASAEquationsData;
    //   this.listOfOption = this.ASAEquationsData.map(item => ({ value: item, text: item }));
    // }))
  }

  ngOnInit(): void {
    this.preconditionForm = this.fb.group({
      RuleName: ['', Validators.required],
      LHS: ['', Validators.required],
      Operator: ['', Validators.required],
      RHS: ['', Validators.required],
      UnitSystem: [''],
    });

    this.preconditionForm.get('LHS').valueChanges
      .pipe(takeUntil(this.destroy$))
      .subscribe(value => {
      this.updateUnitSystem();
    });
    this.preconditionForm.get('RHS').valueChanges
      .pipe(takeUntil(this.destroy$))
      .subscribe(value => {
      this.updateUnitSystem();
    });

    this.globalForm = this.fb.group({
      RuleName: ['', Validators.required],
      LHS: ['', Validators.required],
      Operator: ['', Validators.required],
      RHS: ['', Validators.required],
      UnitSystem: [''],
      ASAGlobalPreConditionRule: [''],
      IsMandatory: [this.isMandatory],
    });
    this.globalForm.get('LHS').valueChanges
      .pipe(takeUntil(this.destroy$))
      .subscribe(value => {
      this.updateUnitSystemForGlobalRule();
    });
    this.globalForm.get('RHS').valueChanges
      .pipe(takeUntil(this.destroy$))
      .subscribe(value => {
      this.updateUnitSystemForGlobalRule();
    });
    // this.getCorrectedSurveyFormats();
    // this.getWellSelectorFormats();
    // this.getRunFormats();
    // this.getSolutionFormats();
    // this.getDerivedSurveyFormats();
    // this.getUnitNamesJsonData();
  }

 
  updateUnitSystem() {
    const equation1 = this.preconditionForm.get('LHS')?.value;
    const equation2 = this.preconditionForm.get('RHS')?.value;
    this.updateUnitsForForm(equation1, equation2, this.preconditionForm, 'precondition');
  }

  updateUnitSystemForGlobalRule() {
    const equation1 = this.globalForm.get('LHS')?.value;
    const equation2 = this.globalForm.get('RHS')?.value;
    this.updateUnitsForForm(equation1, equation2, this.globalForm, 'global');
  }


  private updateUnitsForForm(equation1: string, equation2: string, form: UntypedFormGroup, formType: 'global' | 'precondition'): void {
    if (this.unitConversionTimeout) {
      clearTimeout(this.unitConversionTimeout);
      this.unitConversionTimeout = null;
    }

    if (!equation1 || !equation2 || !equation1.trim() || !equation2.trim()) {
      form.get('UnitSystem')?.setValue('');
      return;
    }

    const lhsTrimmed = equation1.trim();
    const rhsTrimmed = equation2.trim();
    

    this.unitConversionTimeout = setTimeout(() => {
      this.callUnitConversionAPIForForm(lhsTrimmed, rhsTrimmed, form, formType);
    }, 500); 
  }

  private callUnitConversionAPIForForm(lhsExpression: string, rhsExpression: string, form: UntypedFormGroup, formType: 'global' | 'precondition'): void {
    const expressions = [lhsExpression, rhsExpression];
    const currentUnitSystem = 'English';
    
    const equationUnit: EquationUnit = {
      Expressions: expressions,
      UnitSystem: currentUnitSystem
    };
    const loadingId = `unit-conversion-${formType}-${Date.now()}`;
    
    loadingServiceShow(1, loadingId, true, 'Calculating units...');

    this._communicationService.convertEquationToUnit(equationUnit)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
      next: (result) => {
        loadingServiceHide(loadingId);
        if (result.Success && result.Data) {
          form.get('UnitSystem')?.setValue(result.Data);
          this.cdr.detectChanges();
        } else {
          form.get('UnitSystem')?.setValue('');
          if (result._messages && result._messages.length > 0) {
            console.warn('Unit conversion failed:', result._messages);
          }
        }
      },
      error: (error) => {
        loadingServiceHide(loadingId);
        form.get('UnitSystem')?.setValue('');
      }
    });
  }

  // private getGlobalRules() {
  //   this.fetchData("/asa/globalrulesid", 'Fetching Global Rule', (data: GlobalRules[]) => {
  //     this.globalRulesData = data;
  //     this.globalRulesRawData = data;
  //   });
  // }

  public getASAEquation() {
    this._communicationService.getASAEquationsData()
      .pipe(takeUntil(this.destroy$))
      .subscribe((data: any) => {
      this._adminJsonService.ASAEquationsData = data.data;
    });
  }

  nzFilterOption = (): boolean => true;
  searchASAEquation(value: any): void {
    const text = value || '';
    const lastOpen = text.lastIndexOf('[');
    const lastClose = text.lastIndexOf(']');
    if (lastOpen > lastClose) {
      const tokenInsideBrackets = text.substring(lastOpen).toLowerCase();

      if (!tokenInsideBrackets) {
        this.filteredOptions = this._adminJsonService.listOfOption;
      } else {
        this.filteredOptions = this._adminJsonService.listOfOption.filter(option =>
          option.text.toLowerCase().startsWith(tokenInsideBrackets)
        );
      }
      this.showEquationDropdown = true;
    } else {
      this.filteredOptions = [];
      this.showEquationDropdown = false;
    }
  }

  searchASAEquationRHS(value: any): void {
    const text = value || '';
    const lastOpen = text.lastIndexOf('[');
    const lastClose = text.lastIndexOf(']');
    if (lastOpen > lastClose) {
      const tokenInsideBrackets = text.substring(lastOpen).toLowerCase();
      if (!tokenInsideBrackets) {
        this.filteredOptionsRHS = this._adminJsonService.listOfOption;
      } else {
        this.filteredOptionsRHS = this._adminJsonService.listOfOption.filter(option =>
          option.text.toLowerCase().startsWith(tokenInsideBrackets)
        );
      }
      this.showEquationDropdownRHS = true;
    } else {
      this.filteredOptionsRHS = [];
      this.showEquationDropdownRHS = false;
    }
  }

  // private fetchData(endpoint: string, msg, successCallback: (data: any) => void) {
  //   loadingServiceShow(1, 'addwellbtn', true, msg);
  //   this._communicationService.getAdminData(endpoint).pipe(
  //     catchError(error => {
  //       loadingServiceHide('addwellbtn');
  //       this._notification.error('', error.message, {
  //         nzClass: 'notification-class',
  //         nzPlacement: 'topRight',
  //         nzDuration: 2000,
  //       });
  //       return of(null);
  //     })
  //   ).subscribe(response => {
  //     loadingServiceHide('addwellbtn');
  //     if (response && response.Success === true) {
  //       successCallback(response.Data);
  //     } else {
  //       if (response) {
  //         this._notification.error('', response._messages, {
  //           nzClass: 'notification-class',
  //           nzPlacement: 'topRight',
  //           nzDuration: 2000,
  //         });
  //         return;
  //       }
  //     }
  //   });
  // }

  public search(event: Event, key: string, rawVariable: any, variable: any): void {
    variable = this._adminJsonService.globalRulesData;
    rawVariable = this._adminJsonService.globalRulesRawData;
    variable = [...rawVariable];
    const searchText = (event.target as HTMLInputElement).value;
    this._adminJsonService.globalRulesData = variable.filter(data =>
      data[key].toLowerCase().includes(searchText.toLowerCase())
    );
  }

  public searchprec(event: Event, key: string, rawVariable: string, variable: string): void {
    const searchText = (event.target as HTMLInputElement).value;
    this._adminJsonService.preconditionRules = this._adminJsonService.preconditionRawRules.filter(
      data => data.RuleName.toLowerCase().includes(searchText.toLowerCase())
    );
  }

  public onAddBtn(modal: string) {
    this.GlobalRulesModalTitle = 'Add Global Rule Info';
    this.PreConditionRuleModalTitle = 'Add PreCondition Rule Info';
    this[modal] = true;
    this.addNewData = true;
    this._internalUserCommonService.isGlobalPreRuleUpdatedInAdmin.emit(true);
    this._internalUserCommonService.isGlobalRuleUpdatedInAdmin.emit(true);
  }

  sortTableData(params: NzTableQueryParams, variable: any): void {
    if (variable == 'globalRulesData') {
      variable = this._adminJsonService.globalRulesData;
    } else {
      variable = this._adminJsonService.preconditionRules;
    }
    const { sort } = params;
    const currentSort = sort.find(item => item.value !== null);
    this.sortColumn = (currentSort && currentSort.key) || null;
    this.sortOrder = (currentSort && currentSort.value) || null;
    this.sort(variable);
    this.cdr.detectChanges();
  }

  sort(variable: any): void {
    if (this.sortColumn) {
      const data = variable.sort((a, b) => {
        const valueA = a[this.sortColumn];
        const valueB = b[this.sortColumn];
        if (valueA === null || valueA === undefined) {
          return this.sortOrder === 'ascend' ? -1 : 1;
        }
        if (valueB === null || valueB === undefined) {
          return this.sortOrder === 'ascend' ? 1 : -1;
        }
        if (typeof valueA === 'number' && typeof valueB === 'number') {
          return (valueA - valueB) * (this.sortOrder === 'ascend' ? 1 : -1);
        } else if (this.isDate(valueA) && this.isDate(valueB)) {
          const dateA = new Date(valueA).getTime();
          const dateB = new Date(valueB).getTime();
          return (dateA - dateB) * (this.sortOrder === 'ascend' ? 1 : -1);
        }

        if (this.sortOrder === 'ascend') {
          return valueA > valueB ? 1 : -1;
        } else {
          return valueB > valueA ? 1 : -1;
        }
      });
      variable = _.cloneDeep(data);
    }
  }

  isDate(value: any): boolean {
    return value instanceof Date || /^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(\.\d{3})?Z$/.test(value);
  }

  onResizeGlobalRule({ width }: NzResizeEvent, FriendlyName: string): void {
    this._adminJsonService.globalRuleHeaders['globalRule'] =
      this._adminJsonService.globalRuleHeaders['globalRule'].map(header => {
        if (header.FriendlyName === FriendlyName) {
          return { ...header, ColumnWidth: `${width}` };
        } else {
          return header;
        }
      });
  }

  getVariableValue(
    data: any,
    variable: string,
    enumType?,
    subName?,
    IsLatLongFormat?: boolean
  ): any {
    if (data && variable) {
      if ((data[variable] === null || data[variable] === '') && subName) {
        return subName;
      }
      if (enumType === 'preConditionEnum' && data[variable] !== undefined) {
        return this[enumType][data[variable]];
      }
      if (variable === 'PreConditionRuleId' && this._adminJsonService.precondarr.length > 0) {
        const preConditionIndex = this._adminJsonService.precondarr.findIndex(
          x => x.Id === data[variable]
        );
        if (preConditionIndex !== -1) {
          return this._adminJsonService.precondarr[preConditionIndex].RuleName;
        }
      }
      if (variable === 'MinLongitude' || variable === 'MaxLongitude') {
        return this.formatLongitude(data[variable]);
      }
      if (variable === 'MinLatitude' || variable === 'MaxLatitude') {
        return this.formatLatitude(data[variable]);
      }
      // Handle capitalization of boolean values
      if (typeof data[variable] === 'boolean') {
        return data[variable] ? 'True' : 'False';
      }
      return data[variable];
    }
    return null;
  }

  getPreconditionData(data: any, variable: string, enumType?): any {
    if (data && variable) {
      if (
        variable === 'Operator' &&
        enumType &&
        this.preConditionEnum[data[variable]] !== undefined
      ) {
        return this.preConditionEnum[data[variable]];
      } else if (variable === 'Name') {
        return data[variable];
      }
      return data[variable];
    }
    return null;
  }

  formatLongitude(degrees: number | null): string {
    if (degrees === null || isNaN(degrees)) {
      return '';
    }
    const degreeSymbol = '°';
    const minuteSymbol = "'";
    const secondSymbol = '"';
    const direction = degrees >= 0 ? 'E' : 'W';
    const absDegrees = Math.abs(degrees);
    const integerDegrees = Math.floor(absDegrees);
    const remainder = (absDegrees - integerDegrees) * 60;
    const integerMinutes = Math.floor(remainder);
    const seconds = (remainder - integerMinutes) * 60;
    return `${integerDegrees}${degreeSymbol} ${integerMinutes}${minuteSymbol} ${seconds.toFixed(
      4
    )}${secondSymbol} ${direction}`;
  }

  formatLatitude(degrees: number | null): string {
    if (degrees === null || isNaN(degrees)) {
      return '';
    }

    const degreeSymbol = '°';
    const minuteSymbol = "'";
    const secondSymbol = '"';
    const direction = degrees >= 0 ? 'N' : 'S';
    const absDegrees = Math.abs(degrees);
    const integerDegrees = Math.floor(absDegrees);
    const remainder = (absDegrees - integerDegrees) * 60;
    const integerMinutes = Math.floor(remainder);
    const seconds = (remainder - integerMinutes) * 60;
    return `${integerDegrees}${degreeSymbol} ${integerMinutes}${minuteSymbol} ${seconds.toFixed(
      4
    )}${secondSymbol} ${direction}`;
  }

  public onGlobalEditClick(modal: string, rowData: GlobalRules, form: string) {
    this.onEditClick(modal, rowData, form);
    //  const unitSystem = rowData.UnitSystem === " " ? "unitless" : rowData.UnitSystem;
    const unitSystem = !rowData.UnitSystem?.trim() ? 'unitless' : rowData.UnitSystem;
    this[form].controls['UnitSystem'].setValue(unitSystem);
    this[form].controls['ASAGlobalPreConditionRule'].setValue(rowData.PreConditionRuleId);
    this[form].controls['IsMandatory'].setValue(rowData.IsMandatory);
    if (!this._adminJsonService.listOfOption.find(option => option.value === rowData.LHS)) {
      // If not, add the entered value to the list of options
      this._adminJsonService.listOfOption.push({ value: rowData.LHS, text: rowData.LHS });
    }
    if (!this._adminJsonService.listOfOption.find(option => option.value === rowData.RHS)) {
      this._adminJsonService.listOfOption.push({ value: rowData.RHS, text: rowData.RHS });
    }

    if (!this._adminJsonService.listOfOption.find(option => option.value === rowData.UnitSystem)) {
      this._adminJsonService.listOfOption.push({
        value: rowData.UnitSystem,
        text: rowData.UnitSystem,
      });
    }

    this[form].controls['LHS'].setValue(rowData.LHS);
    this[form].controls['RHS'].setValue(rowData.RHS);
    // this[form].controls["UnitSystem"].setValue(rowData.UnitSystem);
    this.isMandatory = rowData.IsMandatory;
  }

  private onEditClick(modal: string, rowData, form: string): void {
    this.GlobalRulesModalTitle = 'Edit Global Rule Info';
    this.PreConditionRuleModalTitle = 'Edit PreCondition Rule';

    const formattedRowData = { ...rowData };
    if (formattedRowData.hasOwnProperty('MaxLatitude')) {
      formattedRowData['MaxLatitude'] = this.formatLatitude(formattedRowData['MaxLatitude']);
    }
    if (formattedRowData.hasOwnProperty('MinLatitude')) {
      formattedRowData['MinLatitude'] = this.formatLatitude(formattedRowData['MinLatitude']);
    }
    if (formattedRowData.hasOwnProperty('MaxLongitude')) {
      formattedRowData['MaxLongitude'] = this.formatLongitude(formattedRowData['MaxLongitude']);
    }
    if (formattedRowData.hasOwnProperty('MinLongitude')) {
      formattedRowData['MinLongitude'] = this.formatLongitude(formattedRowData['MinLongitude']);
    }

    this.selectedRow = formattedRowData;
    const controls = this[form].controls;
    this[modal] = !this[modal];

    Object.keys(controls).forEach(key => {
      if (['MaxLatitude', 'MinLatitude', 'MaxLongitude', 'MinLongitude'].includes(key)) {
        this[form].controls[key].setValue(formattedRowData[key]);
      } else {
        this[form].controls[key].setValue(formattedRowData[key]);
      }

      if (key === 'Locked' && formattedRowData[key] === false) {
        this[form].get(key).setValue(formattedRowData[key]);
        this[form].get(key).disable();
      } else {
        this[form].get(key).setValue(formattedRowData[key]);
      }
    });
  }

  deleteAsaRule(tableData, index, Name: string) {
    loadingServiceShow(1, 'addwellbtn', true, `Deleting Global Rule '${Name}'`);
    this._communicationService.DeleteAsaRule(tableData.Id)
      .pipe(takeUntil(this.destroy$))
      .subscribe(
      (AsaRule: any) => {
        this.AsaRuleArr.splice(index, 1);
        this._adminJsonService.getGlobalRules();
        this.showGlobaldeleteMessage();
        this._internalUserCommonService.isGlobalRuleUpdatedInAdmin.emit(true);
        loadingServiceHide('addwellbtn');
      },
      err => {
        this._internalUserCommonService.errorHandeling(err);
      }
    );
  }

  public showGlobaldeleteMessage() {
    this._notification.success('', 'Global Rule Deleted Successfully', {
      nzClass: 'notification-class',
      nzPlacement: 'topRight',
      nzDuration: 5000,
    });
  }

  // private getPreconditionRules() {
  //   this.fetchData("/asa/asapreconditonrules", ' ', (data: Precondition[]) => {
  //     this.precondarr = data;
  //     this.preconditionRules = data;
  //     this.preconditionRawRules = data;
  //   });
  // }

  public showGlobalPredeleteMessage() {
    this._notification.success('', 'Precondition Rule Deleted Successfully', {
      nzClass: 'notification-class',
      nzPlacement: 'topRight',
      nzDuration: 5000,
    });
  }

  onResizePreRule({ width }: NzResizeEvent, FriendlyName: string): void {
    this._adminJsonService.globalRuleHeaders['preConditionRule'] =
      this._adminJsonService.globalRuleHeaders['preConditionRule'].map(header => {
        if (header.FriendlyName === FriendlyName) {
          return { ...header, ColumnWidth: `${width}` };
        } else {
          return header;
        }
      });
  }

  public onPreconEditClick(modal: string, rowData: Precondition, form: string) {
    this.onEditClick(modal, rowData, form);
    const unitSystem = rowData.UnitSystem === '' ? 'unitless' : rowData.UnitSystem;
    this[form].controls['UnitSystem'].setValue(unitSystem);
    if (!this._adminJsonService.listOfOption.find(option => option.value === rowData.LHS)) {
      // If not, add the entered value to the list of options
      this._adminJsonService.listOfOption.push({ value: rowData.LHS, text: rowData.LHS });
    }
    if (!this._adminJsonService.listOfOption.find(option => option.value === rowData.RHS)) {
      this._adminJsonService.listOfOption.push({ value: rowData.RHS, text: rowData.RHS });
    }

    if (!this._adminJsonService.listOfOption.find(option => option.value === rowData.UnitSystem)) {
      this._adminJsonService.listOfOption.push({
        value: rowData.UnitSystem,
        text: rowData.UnitSystem,
      });
    }

    this[form].controls['LHS'].setValue(rowData.LHS);
    this[form].controls['RHS'].setValue(rowData.RHS);
    this[form].controls['UnitSystem'].setValue(rowData.UnitSystem);
  }

  deletePreConRule(deletePreConRule, preConditionRuleName) {
    loadingServiceShow(
      1,
      'addwellbtn',
      true,
      `Deleting PreCondition Rule '${preConditionRuleName}'`
    );
    this._communicationService.deletePreConRule(deletePreConRule.Id)
      .pipe(takeUntil(this.destroy$))
      .subscribe(
      (PreConRule: any) => {
        this._adminJsonService.getPreconditionRules();
        this.showGlobalPredeleteMessage();
        this._internalUserCommonService.isGlobalPreRuleUpdatedInAdmin.emit(true);
        loadingServiceHide('addwellbtn');
      },
      err => {
        this._internalUserCommonService.errorHandeling(err);
      }
    );
  }

  public handleModalCancel(modal: string, form?: string) {
    this[modal] = false;
    this.selectedRow = null;
    this.addNewData = false;
    if (form) {
      this[form].reset();
    }
  }

  async onSaveGlobalRule(form: string) {
    const payload = this.OnSaveForm(form);

    if (!payload.RuleName.trim()) {
      this._notification.error('', 'RuleName is invalid, please enter the valid RuleName', {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 5000,
      });
      return;
    }

    if (!(await this.isValidRule(form))) {
      this._notification.error(
        '',
        `'${payload.RuleName}' is Invalid Rule, please enter valid equations.`,
        {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 5000,
        }
      );
      return;
    }

    let updatedPayload = { ...payload };
    let findSelectedPreConditionIndex = this._adminJsonService.precondarr.findIndex(
      x => x.Id == payload.ASAGlobalPreConditionRule
    );
    let selectedPreCondition = this._adminJsonService.precondarr[findSelectedPreConditionIndex];
    updatedPayload = {};
    if (!selectedPreCondition) {
      updatedPayload.ASAGlobalPreConditionRule = null;
    } else {
      updatedPayload.ASAGlobalPreConditionRule = selectedPreCondition;
    }
    updatedPayload.CreatedBy = payload.CreatedBy;
    //updatedPayload.Id = payload.Id;
    updatedPayload.Id = payload.Id || '00000000-0000-0000-0000-000000000000';
    updatedPayload.IsMandatory = payload.IsMandatory;
    const isMandatoryValue = payload.IsMandatory === true;
    updatedPayload.IsMandatory = isMandatoryValue;
    updatedPayload.LHS = payload.LHS;
    updatedPayload.LastEditedBy = payload.LastEditedBy;
    updatedPayload.LastEditedTime = payload.LastEditedTime;
    updatedPayload.Operator = payload.Operator;
    updatedPayload.RHS = payload.RHS;
    updatedPayload.RuleName = payload.RuleName;
    updatedPayload.UnitSystem = payload.UnitSystem;
    updatedPayload.Deleted = false;
    updatedPayload.IsEnabled = true;
    updatedPayload.IsValidRule = true;
    updatedPayload.State = 0;
    updatedPayload.LogicalCondition = 0;

    this.updateData(
      '/asa/addglobalrule',
      'Updating Global Rule',
      updatedPayload,
      'Global Rule Added Successfully',
      (response: boolean) => {
        if (response) {
          // this.getPreconditionRules();
          this._adminJsonService.getGlobalRules();
          this._internalUserCommonService.isGlobalRuleUpdatedInAdmin.emit(true);
          this.showGlobalModal = false;
          if (this.globalForm) {
            this.globalForm.reset();
            this.selectedRow = [];
          }
        }
      }
    );
  }

  private updateData(
    endpoint: string,
    msg,
    payload: any,
    successMessage: string,
    successCallback: (data: any) => void
  ) {
    loadingServiceShow(1, 'addwellbtn', true, msg);
    this._communicationService
      .updateAdmin(endpoint, payload)
      .pipe(
        catchError(error => {
          loadingServiceHide('addwellbtn');
          this._notification.error('', error.message, {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 2000,
          });
          return of(null);
        }),
        takeUntil(this.destroy$)
      )
      .subscribe(response => {
        loadingServiceHide('addwellbtn');
        if (response && response.Success === true) {
          this._notification.success('', successMessage, {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 2000,
          });
          successCallback(response.Success);
        } else {
          console.error('Response error:', response);
          this._notification.error('', response._messages, {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 2000,
          });
          return;
        }
      });
  }

  private OnSaveForm(form: string) {
    const controls = this[form].controls;
    const currentDate = new Date();
    const iso8601String = currentDate.toISOString();

    let payload = {
      ...this.selectedRow,
      Id: this.selectedRow ? this.selectedRow.Id : '00000000-0000-0000-0000-000000000000',
      LastEditedBy: this._commonService.userInfo.email.toLowerCase(),
      LastEditedTime: iso8601String,
    };

    if (this.addNewData) {
      payload['CreatedBy'] = this._commonService.userInfo.email.toLowerCase();
    }

    Object.keys(controls).forEach(key => {
      payload[key] = controls[key].value;
    });
    return payload;
  }

  async onSavePrecondition(form: string) {
    const payload = this.OnSaveForm(form);

    if (!(await this.isValidRule(form))) {
      this._notification.error(
        '',
        `'${payload.RuleName}' is Invalid Rule, please enter valid equations.`,
        {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 5000,
        }
      );
      return;
    }

    let updatedPayload = {
      ...payload,
    };
    updatedPayload.Id = payload.Id || '00000000-0000-0000-0000-000000000000';
    if (!this.selectedRow) {
      updatedPayload = {
        ...payload,
        Deleted: false,
        IsEnabled: true,
        IsValidRule: true,
        State: 0,
        LogicalCondition: 0,
      };
    }

    if (!payload.RuleName.trim()) {
      this._notification.error('', 'RuleName is invalid, please enter the valid RuleName', {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 5000,
      });
      return;
    }
    this.updateData(
      '/asa/addglobalruleprecondition',
      'Updating PreCondition Rule',
      updatedPayload,
      'PreCondition Rule Added Successfully',
      (response: boolean) => {
        if (response) {
          this._adminJsonService.getPreconditionRules();
          this._internalUserCommonService.isGlobalPreRuleUpdatedInAdmin.emit(true);
          this.showPreconditionModal = false;
          if (this.preconditionForm) {
            this.preconditionForm.reset();
            this.selectedRow = [];
          }
        }
      }
    );
  }

  async updateUnits(formName: string) {
    const lhs = this[formName].controls['LHS'].value;
    const rhs = this[formName].controls['RHS'].value;
    
    if (formName === 'globalForm') {
      this.updateUnitsForForm(lhs, rhs, this.globalForm, 'global');
      await this.validateEquationsRealTime(lhs, rhs, 'global');
    } else if (formName === 'preconditionForm') {
      this.updateUnitsForForm(lhs, rhs, this.preconditionForm, 'precondition');
      await this.validateEquationsRealTime(lhs, rhs, 'precondition');
    }
  }

  async validateEquationsRealTime(lhs: string, rhs: string, formType: 'global' | 'precondition'): Promise<void> {
    if (lhs && rhs && lhs.trim() && rhs.trim()) {
      try {
        const expression = `(${lhs.trim()}) == (${rhs.trim()})`;
        const serverValidationResult = await this._communicationService.getIsExpressionValid(expression).toPromise();
        const isValid = serverValidationResult?.Data?.IsValid || false;
        const form = formType === 'global' ? this.globalForm : this.preconditionForm;
        if (form.controls['validationResult']) {
          form.controls['validationResult'].setValue(isValid);
        } else {
          form.addControl('validationResult', this.fb.control(isValid));
        }
      } catch (error) {
        const form = formType === 'global' ? this.globalForm : this.preconditionForm;
        if (form.controls['validationResult']) {
          form.controls['validationResult'].setValue(false);
        } else {
          form.addControl('validationResult', this.fb.control(false));
        }
      }
    } else {
      const form = formType === 'global' ? this.globalForm : this.preconditionForm;
      if (form.controls['validationResult']) {
        form.controls['validationResult'].setValue(null);
      }
    }
  }

  private isValidParameter(value: any): boolean {
    if (value === null || value === undefined || value === '') {
      return false;
    }
    return true;
  }

  private getParametersFromExpression(expression: string): string[] {
    if (!expression || expression.trim() === '') {
      return [];
    }
    const matches = expression.replace(/\r?\n/g, '').match(/\[([^[\]]*)\]/g);
    if (!matches) {
      return [];
    }
    return matches.map(match => match.replace(/^\[|\]$/g, ''));
  }

  private getParameterFormatType(key: string): MxSFormatType {
    let found: boolean = false;
    for (let i = 0; i < this._adminJsonService.ASAEquationsData.length; i++) {
      if (this._adminJsonService.ASAEquationsData[i].includes(key)) {
        found = true;
        break;
      }
    }

    if (found) {
      let prefix = key.substring(0, 2);
      if (key.includes(this.PARAMETERPREVFORMAT)) key = key.split(':')[0];
      key = key.substring(2);

      switch (prefix) {
        case this.WELL_PREFIX:
          return this.getFormatType(this._adminJsonService.wellSelectorFormats, key);
        case this.Run_PREFIX:
          return this.getFormatType(this._adminJsonService.runFormats, key);
        case this.Solution_PREFIX:
          return this.getFormatType(this._adminJsonService.solutionFormats, key);
        case this.CorrectedSurvey_PREFIX:
          return this.getFormatType(this._adminJsonService.CorrectedSurveyFormats, key);
        case this.DeverivedValues_PREFIX:
          return this.getFormatType(this._adminJsonService.derivedFormats, key);
        default:
        //this._notification.error('', 'New prefix is added/not found')
      }
    }
    return MxSFormatType.Null;
  }

  selectOption(
    selectedValue: string,
    input: any,
    formType: 'global' | 'precondition',
    field: 'LHS' | 'RHS'
  ): void {
    const text = input.value;
    const lastOpen = text.lastIndexOf('[');
    const lastClose = text.lastIndexOf(']');
    let newText = '';
    if (lastOpen > lastClose) {
      newText = text.substring(0, lastOpen) + selectedValue;
    } else {
      newText = text + selectedValue;
    }
    input.value = newText;
    if (formType === 'global') {
      this.globalForm.controls[field].setValue(newText);
      this.updateUnitSystemForGlobalRule();
    } else {
      this.preconditionForm.controls[field].setValue(newText);
      this.updateUnitSystem();
    }
    if (field === 'LHS') {
      this.showEquationDropdown = false;
      this.filteredOptions = this._adminJsonService.listOfOption;
    } else {
      this.showEquationDropdownRHS = false;
      this.filteredOptionsRHS = this._adminJsonService.listOfOption;
    }
  }

  selectOptionRHS(selectedValue: string, input: any): void {
    const text = input.value;
    const lastOpen = text.lastIndexOf('[');
    const lastClose = text.lastIndexOf(']');
    let newText = '';
    if (lastOpen > lastClose) {
      newText = text.substring(0, lastOpen) + selectedValue;
    } else {
      newText = text + selectedValue;
    }
    input.value = newText;
    this.globalForm.controls['RHS'].setValue(newText);
    this.showEquationDropdownRHS = false;
    this.filteredOptionsRHS = this._adminJsonService.listOfOption;
  }
  onDocumentClick(event: MouseEvent, input: HTMLInputElement): void {
    const target = event.target as HTMLElement;
    if (target !== input && !target.closest('.your-custom-dropdown')) {
      this.showEquationDropdown = false;
    }
  }
  onDocumentClickRHS(event: MouseEvent, input: HTMLInputElement): void {
    const target = event.target as HTMLElement;
    if (target !== input && !target.closest('.your-custom-dropdown')) {
      this.showEquationDropdownRHS = false;
    }
  }

  // private getCorrectedSurveyFormats() {
  //   this._communicationService.getCorrectedSurveyFormats().subscribe((data: any) => {
  //     this.CorrectedSurveyFormats = data
  //   })
  // }

  // getWellSelectorFormats() {
  //   this._communicationService.getWellSelectorFormats().subscribe((data: any) => {
  //     this.wellSelectorFormats = data;
  //   });
  // }

  // getRunFormats() {
  //   this._communicationService.getRunFormats().subscribe((data: any) => {
  //     this.runFormats = data;
  //   })
  // }

  // getSolutionFormats() {
  //   this._communicationService.getSolutionFormats().subscribe((data: any) => {
  //     this.solutionFormats = data;
  //   })
  // }

  // getDerivedSurveyFormats() {
  //   this._communicationService.getDerivedSurveyFormat().subscribe((data: any) => {
  //     this.derivedFormats = data;
  //   })
  // }

  getFormatType(SurveyFormats: any, key: string): MxSFormatType {
    for (const equationKey in SurveyFormats) {
      if (equationKey.includes(`.${key}`) || equationKey === key) {
        return SurveyFormats[equationKey];
      }
    }
    return MxSFormatType.Null;
  }

  // getUnitNamesJsonData() {
  //   this._communicationService.getUnitName().subscribe(data => {
  //     this.displayUnitNames = data;
  //   });
  // }

  getUnitName(formatType: MxSFormatType, formName) {
    this._adminJsonService.displayUnitNames.UnitSet.filter(s => s.type == formatType).forEach(
      element => {
        element.Unit.forEach(unit => {
          if (unit.unitSystem == MxSUnitSystemEnum[MxSUnitSystemEnum.English]) {
            this[formName].controls['UnitSystem'].setValue(unit.name);
          }
        });
      }
    );
  }

  async isValidRule(form: string): Promise<boolean> {
    let expression = `(${this[form].controls['LHS'].value}) == (${this[form].controls['RHS'].value})`;

    if (expression && expression !== '') {
      try {
        const isValid = await this.validateRuleExpression(expression);
        return isValid;
      } catch (error) {
        console.error('Error while validating rule:', error);
        return false;
      }
    }
    return false;
  }

  async validateRuleExpression(expression: string): Promise<boolean> {
    try {
      const data = await this._communicationService.getIsExpressionValid(expression).toPromise();
      return data.Data?.IsValid || false;
    } catch (error) {
      console.error('Error while validating rule expression:', error);
      return false;
    }
  }

  isExpressionValid(expression: string): boolean {
    if (
      this.isEmptyOrContainsExcludedPattern(expression) ||
      !this.isDecimalValid(expression) ||
      !this.isBracketCountValid(expression)
    ) {
      return false;
    }
    try {
      return eval(expression);
    } catch (error) {
      return false;
    }
  }

  isEmptyOrContainsExcludedPattern(expression: string): boolean {
    return !expression || this.excludedPatterns.some(p => expression.includes(p));
  }

  isBracketCountValid(expression: string): boolean {
    return (
      expression.split('').filter(c => c === '[').length ===
      expression.split('').filter(c => c === ']').length
    );
  }

  isDecimalValid(expression: string): boolean {
    if (!expression.includes('.')) {
      return true;
    }
    if (expression.startsWith('.') || expression.endsWith('.')) {
      return false;
    }
    const characters: string[] = expression.split('');
    for (let i = 0; i < characters.length; i++) {
      if (
        characters[i] === '.' &&
        (!this.isDigit(characters[i - 1]) || !this.isDigit(characters[i + 1]))
      ) {
        return false;
      }
    }
    return true;
  }

  isDigit(character: string): boolean {
    return /^\d$/.test(character);
  }

  public isGlobalRuleSelected(globalRowData: any): boolean {
    return this.selectedGlobalRuleData.includes(globalRowData);
  }

  public onSelectGlobalRuleRow(
    event: MouseEvent,
    globalRowData: any,
    globalRowIndex: number
  ): void {
    if (!(event.ctrlKey || event.shiftKey)) {
      this.clearGlobalRuleSelection();
    }
    this.clearGlobalRuleSelection();
    this.selectedGlobalRuleData.push(globalRowData);
    this.lastSelectedGlobalRuleRow = globalRowIndex;
  }

  public clearGlobalRuleSelection(): void {
    this.selectedGlobalRuleData = [];
    this.lastSelectedGlobalRuleRow = null;
  }

  public isPreConditionRuleSelected(rowData: any): boolean {
    return this.selectedPreConditionRuleData.includes(rowData);
  }

  public onSelectPreConditionRuleRow(event: MouseEvent, rowData: any, rowIndex: number): void {
    if (!(event.ctrlKey || event.shiftKey)) {
      this.clearPreConditionRuleSelection();
    }
    this.clearPreConditionRuleSelection();
    this.selectedPreConditionRuleData.push(rowData);
    this.lastSelectedPreConditionRuleRow = rowIndex;
  }

  public clearPreConditionRuleSelection(): void {
    this.selectedPreConditionRuleData = [];
    this.lastSelectedPreConditionRuleRow = null;
  }

  trackByIndex(_: number, data: any): number {
    return data.index;
  }

  ngAfterViewInit(): void {
    this.nzTableComponent?.cdkVirtualScrollViewport?.scrolledIndexChange
      .pipe(takeUntil(this.destroy$))
      .subscribe((data: number) => {});
  }

  ngOnDestroy(): void {
    this.destroy$.next(true);
    this.destroy$.complete();
    if (this.unitConversionTimeout) {
      clearTimeout(this.unitConversionTimeout);
      this.unitConversionTimeout = null;
    }
  }
}
