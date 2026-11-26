import { CommonModule } from '@angular/common';
import {
  AfterViewInit,
  ChangeDetectorRef,
  Component,
  HostListener,
  OnDestroy,
  OnInit,
  ViewChild,
} from '@angular/core';
import {
  FormsModule,
  ReactiveFormsModule,
  UntypedFormBuilder,
  UntypedFormGroup,
} from '@angular/forms';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzMenuModule } from 'ng-zorro-antd/menu';
import { NzResizableModule, NzResizeEvent } from 'ng-zorro-antd/resizable';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzTableComponent, NzTableModule, NzTableQueryParams } from 'ng-zorro-antd/table';
import { MxSLogicalConditionEnum } from 'src/app/enums/MxSLogicalConditionEnum';
import { MxSOperatorsEnum } from 'src/app/enums/MxSOperatorsEnum';
import { ASAExportInformation } from 'src/app/models/ASAExportInformation';
import { EquationUnit } from 'src/app/models/EquationUnit';
import { MaxSurveyPreConditionRule } from 'src/app/models/MaxSurveyPreConditionRule';
import { MaxSurveyRule } from 'src/app/models/MaxSurveyRule';
import { Solution } from 'src/app/models/Solutions';
import { EnumKeyValueListPipe } from 'src/app/pipes/enum-key-value.pipe';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { RunService } from 'src/app/services/run.service';
import { UnitsHandlingService } from 'src/app/services/units-handling.service';
import { ASAHelper } from 'src/app/utilities/asaHelper';
import { GlobalRulesComponent } from './global-rules/global-rules.component';
import { NzModalModule, NzModalService } from 'ng-zorro-antd/modal';
import { AsaGlobalRuleService } from 'src/app/services/asa-global-rule.service';
import { CommunicationService } from 'src/app/services/communication.service';
import { SaveWellService } from 'src/app/services/save-well.service';
import { MxSRuleResultEnum } from 'src/app/enums/MxSRuleResultEnum';
import { CorrectedSurvey } from 'src/app/models/CorrectedSurvey';
import { SurveyPlanJsonService } from 'src/app/services/survey-plan-json.service';
import { map, Observable, Subject, takeUntil } from 'rxjs';
import { AdminJsonService } from 'src/app/services/admin-json.service';
import { v4 as uuidv4 } from 'uuid';
import { ContextMenuService } from 'src/app/services/content-menu.service';
import { AlphabeticalSortPipe } from 'src/app/pipes/aplabatic-sort.pipe';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { NzAutocompleteModule } from 'ng-zorro-antd/auto-complete';
import cloneDeep from 'lodash/cloneDeep';
import { CommonService } from 'src/app/services/common.service';
import { WellValidationService } from 'src/app/services/well-validation-helper.service';
import { ViewChildren, QueryList } from '@angular/core';
import { NzAutocompleteTriggerDirective } from 'ng-zorro-antd/auto-complete';
import { UnitFromatPipe } from 'src/app/pipes/unit-fromat.pipe';
import { UnitLabelPipe } from 'src/app/pipes/unit-label.pipe';
import { BulkEquationUnit, RuleConversionResult, RuleEquation } from 'src/app/interface/BulkEquationUnit';
import { DraggableModalDirective } from 'src/app/directives/draggable-modal.directive';

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

@Component({
  selector: 'app-automatic-survey-acceptance',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    NzTableModule,
    FormsModule,
    NzResizableModule,
    NzSelectModule,
    NzInputModule,
    EnumKeyValueListPipe,
    NzFormModule,
    NzCheckboxModule,
    NzButtonModule,
    NzIconModule,
    NzMenuModule,
    GlobalRulesComponent,
    NzModalModule,
    AlphabeticalSortPipe,
    NzAutocompleteModule,
    UnitFromatPipe,
    UnitLabelPipe,
    DraggableModalDirective
  ],
  templateUrl: './automatic-survey-acceptance.component.html',
  styleUrl: './automatic-survey-acceptance.component.less',
})
export class AutomaticSurveyAcceptanceComponent implements OnInit, AfterViewInit, OnDestroy {
  @ViewChild('virtualTable', { static: false }) nzTableComponent?: NzTableComponent<any>;
  private destroy$ = new Subject<boolean>();
  private unitConversionTimeout: any;
  public operatorsEnum = MxSOperatorsEnum;
  public RuleResultEnum = MxSRuleResultEnum;
  public automaticSurveyAcceptanceForm: UntypedFormGroup;
  public preConditionRules: { Id: string; RuleName: string; PreConditionMapId: string }[] = [];
  public automaticMenuPosition = { x: 0, y: 0 };
  public simulateRulesArr: Array<any> = new Array<any>();
  public isAddGlobalModalVisible: boolean = false;
  public isSimulateRulesModalVisible: boolean = false;
  public isSimulateRulesModalFullscreen: boolean = false;
  public selectedWellData: any;
  public copiedRules: any[] = [];
  public copiedPreRules: any[] = [];
  public selectedRule: MaxSurveyRule | null = null;
    private dragStartIdx: number = -1;
  public isASADisabled: boolean = false;

  hasSolutionData(): boolean {
    const hasData = !!(this._internalUserCommonService.selectedSolution && 
              this._internalUserCommonService.selectedSolution.Id);
    this.isASADisabled = !hasData || this._internalUserCommonService.isWellPropertiesLocked();
    return hasData;
  }

  public addRuleHeadersArr: any = [
    {
      Order: 0,
      FriendlyName: 'Enabled',
      Visible: true,
      Variable: 'Enabled',
      ColumnWidth: 100,
      FormatType: null,
    },
    {
      Order: 1,
      FriendlyName: 'Rule Name',
      Visible: true,
      Variable: 'RuleName',
      ColumnWidth: 200,
      FormatType: null,
      showSortIcon: true,
    },
    {
      Order: 2,
      FriendlyName: 'PreCondition',
      Visible: true,
      Variable: 'PreCondition',
      ColumnWidth: 200,
      FormatType: null,
    },
    {
      Order: 3,
      FriendlyName: 'Equation 1',
      Visible: true,
      Variable: 'LHS',
      ColumnWidth: 200,
      FormatType: null,
    },
    {
      Order: 4,
      FriendlyName: 'Operator',
      Visible: true,
      Variable: 'Operator',
      ColumnWidth: 200,
      FormatType: null,
    },
    {
      Order: 5,
      FriendlyName: 'Equation 2',
      Visible: true,
      Variable: 'RHS',
      ColumnWidth: 200,
      FormatType: null,
    },
    {
      Order: 6,
      FriendlyName: 'Units',
      Visible: true,
      Variable: 'Units',
      ColumnWidth: 150,
      FormatType: null,
    },
  ];

  public addPreconditionHeadersArr: any = [
    {
      Order: 0,
      FriendlyName: 'PreCondition Name',
      Visible: true,
      Variable: 'PreCondition Name',
      ColumnWidth: 200,
      FormatType: null,
      showSortIcon: true,
    },
    {
      Order: 1,
      FriendlyName: 'Equation 1',
      Visible: true,
      Variable: 'Equation 1',
      ColumnWidth: 200,
      FormatType: null,
    },
    {
      Order: 2,
      FriendlyName: 'Operator',
      Visible: true,
      Variable: 'Operator',
      ColumnWidth: 200,
      FormatType: null,
    },
    {
      Order: 3,
      FriendlyName: 'Equation 2',
      Visible: true,
      Variable: 'Equation 2',
      ColumnWidth: 200,
      FormatType: null,
    },
    {
      Order: 4,
      FriendlyName: 'Units',
      Visible: true,
      Variable: 'Units',
      ColumnWidth: 150,
      FormatType: null,
    },
  ];

  public simulateRuleHeadersArr: any = [
    {
      Order: 0,
      FriendlyName: 'Time&Date',
      Visible: true,
      Variable: 'DateTime',
      ColumnWidth: 250,
      FormatType: null,
      IsDateFormat: true,
      showSortIcon: true,
    },
    {
      Order: 1,
      FriendlyName: 'Depth',
      Visible: true,
      Variable: 'Depth',
      ColumnWidth: 200,
      FormatType: null,
      showSortIcon: true,
    },
    {
      Order: 2,
      FriendlyName: 'ASA',
      Visible: true,
      Variable: 'ASAResult',
      ColumnWidth: 200,
      FormatType: null,
      showSortIcon: true,
      EnumName: 'RuleResultEnum',
    },
    {
      Order: 3,
      FriendlyName: 'Message',
      Visible: true,
      Variable: 'RuleSetResponse.Message',
      ColumnWidth: 200,
      FormatType: null,
      showSortIcon: true,
    },
  ];
  showEquationDropdown: boolean;
  filteredOptions: { value: string; text: string }[];

  constructor(
    private fb: UntypedFormBuilder,
    public _runservices: RunService,
    private _asaHelper: ASAHelper,
    public _internalUserCommonService: InternalUserCommonService,
    public _asaGlobalRuleService: AsaGlobalRuleService,
    public _communicatioService: CommunicationService,
    public _saveWellService: SaveWellService,
    public _surveyPlanJsonService: SurveyPlanJsonService,
    public _cdr: ChangeDetectorRef,
    public _adminJsonService: AdminJsonService,
    private contextMenuService: ContextMenuService,
    private _modalService: NzModalService,
    private _notification: NzNotificationService,
    public _commonService: CommonService,
    public _wellValidationService: WellValidationService,
    private _unitsHandlingService: UnitsHandlingService
  ) {
    this.automaticSurveyAcceptanceForm = this.initAutomaticSurveyAcceptance();
  }

  ngOnInit(): void {
    this.loadPreConditionRules();
    this._internalUserCommonService.isPreConditionRuleNameAdded.subscribe(data => {
      this.loadPreConditionRules();
    });

    // Subscribe to solution changes to recalculate units when solution is switched or newly created
    this._internalUserCommonService.isSolutionUpdated.pipe(takeUntil(this.destroy$)).subscribe(data => {
      this.loadPreConditionRules();
      this.sortASARules();
      this.sortPreconditionRules();
      this.calculateUnitsForExistingRules();
    });

    // Subscribe to unit system changes to recalculate units
    this._internalUserCommonService.unitSystemChanged.pipe(takeUntil(this.destroy$)).subscribe(newUnitSystem => {
      if (newUnitSystem !== undefined && newUnitSystem !== null) {
        this.calculateUnitsForExistingRules();
      }
    });

    this._internalUserCommonService.selectedSolution.ASARules =
      this._internalUserCommonService.selectedSolution?.ASARules?.map(rule => ({
        ...rule,
        PreConditionRule: { ...rule.PreConditionRule },
      }));

    const ASA = this._internalUserCommonService?.selectedSolution?.ASARules;
    this.selectedWellData = this._internalUserCommonService.selectedWellDataForInternalUser;
    this.sortASARules();
    this.sortPreconditionRules();
    this.calculateUnitsForExistingRules();
  }

  isRunNumberValid(): boolean {
    return this._internalUserCommonService.selectedWellDataForInternalUser?.Runs?.length > 0;
  }

  generateGuid(): string {
    return 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, function (c) {
      const r = (Math.random() * 16) | 0;
      const v = c === 'x' ? r : (r & 0x3) | 0x8;
      return v.toString(16);
    });
  }
  private loadPreConditionRules(): void {
    const seenRuleNames = new Set<string>();
    this.preConditionRules = [];
    this._internalUserCommonService?.selectedSolution?.ASAPreconditionRules.forEach(a => {
      const ruleName = a.RuleName?.trim();
      const id = a.Id;
      const preConditionMapId = a.PreConditionMapId;
      // Only add preconditions that have valid names, IDs, and PreConditionMapId
      if (ruleName && id && preConditionMapId) {
        this.preConditionRules.push({ Id: id, RuleName: ruleName, PreConditionMapId: preConditionMapId });
        seenRuleNames.add(ruleName);
      }
    });
  }

  get filteredPreconditionRules() {
    if (this._internalUserCommonService.selectedSolution) {
      return this._internalUserCommonService.selectedSolution.ASAPreconditionRules.filter(
        rule => rule.RuleName !== 'None'
      );
    }
  }

  onPreConditionRuleChange(selectedId: string, well: any): void {
    if (!this._internalUserCommonService?.selectedSolution?.ASAPreconditionRules || !well) {
      return;
    }

    // Find the selected precondition rule by Id
    const selectedPreConditionRule = this._internalUserCommonService.selectedSolution.ASAPreconditionRules.find(
      p => p.Id === selectedId
    );

    if (selectedPreConditionRule) {
      // Update both the object reference and the mapping ID
      well.PreConditionRule = selectedPreConditionRule;
      well.PreConditionMapId = selectedPreConditionRule.PreConditionMapId;
    }
  }

  // CompareWith function for dropdown binding
  comparePreconditionRules = (o1: any, o2: any): boolean => {
    return o1 && o2 ? o1 === o2 : o1 === o2;
  }

  getSelectedPreConditionId(well: any): string | null {
    if (!well) {
      return null;
    }

    if (well.PreConditionRule?.Id) {
      return well.PreConditionRule.Id;
    }

    return this.preConditionRules.find(rule => rule.PreConditionMapId === well.PreConditionMapId)?.Id || null;
  }

  public initAutomaticSurveyAcceptance() {
    return this.fb.group({
      checkboxOfMisalignment: [],
      checkboxOfBGOffset: [],
      load: [],
      save: [],
      resetButton: [],
      PreConditionRule: [],
      Operator: [],
      LHS: [],
      RHS: [],
    });
  }

  //Units//

  public addRuleHeaderResize({ width }: NzResizeEvent, FriendlyName: string): void {
    this.addRuleHeadersArr = this.addRuleHeadersArr.map(header => {
      if (header.FriendlyName === FriendlyName) {
        return { ...header, ColumnWidth: width };
      } else {
        return header;
      }
    });
  }

  public addPreconditionHeaderResize({ width }: NzResizeEvent, FriendlyName: string): void {
    this.addPreconditionHeadersArr = this.addPreconditionHeadersArr.map(header => {
      if (header.FriendlyName === FriendlyName) {
        return { ...header, ColumnWidth: width };
      } else {
        return header;
      }
    });
  }
  simulateRuleHeaderResize(event: any, columnName: string): void {
    const header = this.simulateRuleHeadersArr.find(h => h.FriendlyName === columnName);
    if (header) {
      header.ColumnWidth = event.width;
    }
    else {
      return header;
    }
  }

  public onRulesetHeaderResize({ width }: NzResizeEvent, FriendlyName: string): void {
    this._surveyPlanJsonService.rulesetModalHeadersArr = this._surveyPlanJsonService.rulesetModalHeadersArr.map(header => {
      if (header.FriendlyName === FriendlyName) {
        return { ...header, ColumnWidth: width };
      } else {
        return header;
      }
    });
  }

  //ForASA Rule//
  public addASARule(): void {
    if (this._internalUserCommonService.selectedSolution) {
      let rule = new MaxSurveyRule();
      rule.Id = uuidv4();
      rule.UnitSystem = ''; // Will be calculated when equations are entered
      rule.LogicalCondition = MxSLogicalConditionEnum.And;
      rule.RuleName = this._asaHelper.generateNewASARuleName(
        'NewRule',
        false,
        this._internalUserCommonService.selectedSolution
      );
      rule.Operator = MxSOperatorsEnum.Equals;
      rule.LastEditedTime = getUTCNow();
      rule.CreatedTime = getUTCNow();
      rule.SolutionId = this._internalUserCommonService.selectedSolution.Id;

      // PreConditionRule is already initialized as null in the constructor
      // The template now uses safe navigation operator (?.Id) to handle this

      this._asaHelper.addMaxSurveyRule(rule, this._internalUserCommonService.selectedSolution);
      this._internalUserCommonService.isPreConditionRuleNameAdded.emit(true);
      this.sortASARules();

      // Clear other table selection and auto-select the newly added rule
      this.selectedPreconditionRuleData = [];
      this.editingPreconditionRowId = null;
      this.selectedAsaRuleData = [rule];
      this.enterRowEditMode(rule.Id, false);
      this.lastActiveTable = 'asa';

      this._internalUserCommonService.wellModifiedStatus(
        this._internalUserCommonService.selectedWellDataForInternalUser.Id,
        true
      );
      this._cdr.detectChanges();
    }
  }

  deleteASARule(): void {
    if (!this.selectedAsaRuleData || this.selectedAsaRuleData.length === 0 || this.isDeletingInProgress) {
      return;
    }
    this.isDeletingInProgress = true;
    this.getUserConfirmStatus(
      'Delete Rule',
      'Yes',
      'No',
      'Are you sure you want to delete Rule(s)?',
      true
    ).subscribe((confirmStatus: boolean) => {
      if (confirmStatus) {
        const selectedRuleIds = this.selectedAsaRuleData.map((rule: any) => rule.Id);

        this._internalUserCommonService.selectedSolution.ASARules =
          this._internalUserCommonService.selectedSolution.ASARules.filter(
            (rule: any) => !selectedRuleIds.includes(rule.Id)
          );

        this.selectedAsaRuleData = [];

        this._internalUserCommonService.wellModifiedStatus(
          this._internalUserCommonService.selectedWellDataForInternalUser.Id,
          true
        );
      }
      this.isDeletingInProgress = false;
    });
  }

  public setSelectedRule(rule: MaxSurveyRule): void {
    this.selectedRule = rule;
  }

  // Copy and Paste for ASARule //
  public copyASARule(): void {
    this.copiedRules = [];
    if (this._internalUserCommonService?.selectedSolution?.ASARules) {
      const asaRules = this._internalUserCommonService.selectedSolution.ASARules;
      if (Array.isArray(this.selectedAsaRuleData) && this.selectedAsaRuleData.length > 0) {
        this.selectedAsaRuleData.forEach(selectedRule => {
          const ruleToCopy = asaRules.find(rule => rule.Id === selectedRule.Id);
          if (ruleToCopy) {
            const copiedRule = new MaxSurveyRule();
            copiedRule.UnitSystem = ruleToCopy.UnitSystem;
            copiedRule.LogicalCondition = ruleToCopy.LogicalCondition;
            // copiedRule.RuleName = this.GenerateWaypointName(ruleToCopy.RuleName, 'Copy');
            copiedRule.RuleName = ruleToCopy.RuleName;
            copiedRule.LHS = ruleToCopy.LHS;
            copiedRule.RHS = ruleToCopy.RHS;
            copiedRule.Operator = ruleToCopy.Operator;
            copiedRule.PreConditionRule = ruleToCopy.PreConditionRule;
            copiedRule.PreConditionMapId = ruleToCopy.PreConditionMapId; // Copy the mapping ID
            copiedRule.IsValidRule = ruleToCopy.IsValidRule ?? true;
            copiedRule.LastEditedTime = getUTCNow();
            copiedRule.CreatedTime = getUTCNow();
            copiedRule.SolutionId = this._internalUserCommonService.selectedSolution.Id;
            //  this._asaHelper.addMaxSurveyRule(copiedRule, this._internalUserCommonService.selectedSolution);
            this.copiedRules.push(copiedRule);
          }
        });
        this._notification.success('Success', 'ASARules copied successfully!', {
          nzDuration: 3000,
        });
        this._cdr.detectChanges();
      } else {
        this._notification.error('error', 'No rules selected to copy!', { nzDuration: 3000 });
      }
    } else {
      this._notification.error('error', 'ASARules are not available in the selected solution.!', {
        nzDuration: 3000,
      });
    }
  }

  public pasteASARule(): void {
    this.copiedRules = this.copiedRules || [];
    if (this.copiedRules.length === 0) {
      console.error('No rules available to paste. Please copy rules first.');
      return;
    }

    if (this._internalUserCommonService?.selectedSolution?.ASARules) {
      const solution = this._internalUserCommonService.selectedSolution;
      const pastedRules = [];

      this.copiedRules.forEach(copiedRule => {
        const pastedRule = new MaxSurveyRule();
        pastedRule.Id = uuidv4();
        pastedRule.UnitSystem = copiedRule.UnitSystem;
        pastedRule.LogicalCondition = copiedRule.LogicalCondition;
        //  pastedRule.RuleName = copiedRule.RuleName;
        pastedRule.RuleName = this._asaHelper.ensureUniqueRuleName(copiedRule.RuleName, false, solution);
        pastedRule.LHS = copiedRule.LHS;
        pastedRule.RHS = copiedRule.RHS;
        pastedRule.Operator = copiedRule.Operator;
        pastedRule.PreConditionRule = copiedRule.PreConditionRule;
        pastedRule.PreConditionMapId = copiedRule.PreConditionMapId; // Copy the mapping ID
        pastedRule.IsValidRule = copiedRule.IsValidRule ?? true;
        pastedRule.LastEditedTime = getUTCNow();
        pastedRule.CreatedTime = getUTCNow();
        pastedRule.SolutionId = solution.Id;
        this._asaHelper.addMaxSurveyRule(pastedRule, solution);
        pastedRules.push(pastedRule);
      });
      this.selectedAsaRuleData = pastedRules;
      this.calculateUnitsForNewlyAddedRules();
      // this.validateSolutionRules(solution);
      this._internalUserCommonService.isPreConditionRuleNameAdded.emit(true);
      this._internalUserCommonService.wellModifiedStatus(
        this._internalUserCommonService.selectedWellDataForInternalUser.Id,
        true
      );
      this._cdr.detectChanges();
      this._notification.success('Success', 'ASARules are pasted successfully!', {
        nzDuration: 3000,
      });

    } else {
      this._notification.error('Error', 'ASARules are not available in the selected solution!', {
        nzDuration: 3000,
      });
    }
  }

  private validateSolutionRules(solution: Solution): void {
    const validationResult =
      this._wellValidationService.containsInvalidASARulesAndASAPreconditionRules(solution);
    if (validationResult.isInValid) {
      this._notification.error('Validation Error', validationResult.errorMessage, {
        nzDuration: 5000,
      });
    } else {
      this._internalUserCommonService.wellModifiedStatus(
        this._internalUserCommonService.selectedWellDataForInternalUser.Id,
        true
      );
    }
    this._cdr.detectChanges();
  }
  // Copy and Paste for ASARule //

  //ASA Precondition //
  public addPreconditionRule(): void {
    if (this._internalUserCommonService.selectedSolution) {
      const currentCount = this._internalUserCommonService.selectedSolution.ASAPreconditionRules.length;
      this._asaHelper.addPreConditionRule(this._internalUserCommonService.selectedSolution);
      this._internalUserCommonService.isPreConditionRuleNameAdded.emit(true);
      this.sortPreconditionRules();

      // Clear other table selection and auto-select the newly added precondition rule
      const newCount = this._internalUserCommonService.selectedSolution.ASAPreconditionRules.length;
      if (newCount > currentCount) {
        const newRule = this._internalUserCommonService.selectedSolution.ASAPreconditionRules[newCount - 1];
        this.selectedAsaRuleData = [];
        this.editingRowId = null;
        this.selectedPreconditionRuleData = [newRule];
        this.enterRowEditMode(newRule.Id, true);
        this.lastActiveTable = 'precondition';
      }

      this._internalUserCommonService.wellModifiedStatus(
        this._internalUserCommonService.selectedWellDataForInternalUser.Id,
        true
      );
      this._cdr.detectChanges();
    }
  }

  deleteASAPreconditionRule(): void {
    if (!this.selectedPreconditionRuleData || this.selectedPreconditionRuleData.length === 0 || this.isDeletingInProgress) {
      return;
    }
    this.isDeletingInProgress = true;
    this.getUserConfirmStatus(
      'Delete Rule',
      'Yes',
      'No',
      'Are you sure you want to delete PreconditionRule(s)?',
      true
    ).subscribe((confirmStatus: boolean) => {
      if (confirmStatus) {
        this.selectedPreconditionRuleData.forEach((rule: any) => {
          const index =
            this._internalUserCommonService?.selectedSolution?.ASAPreconditionRules.findIndex(
              (x: any) => x.Id === rule.Id
            );
          if (index > -1) {
            this._internalUserCommonService?.selectedSolution?.ASAPreconditionRules.splice(
              index,
              1
            );
            const preConditionIndex = this.preConditionRules.findIndex(
              x => x.Id === rule.Id
            );
            if (preConditionIndex > -1) {
              this.preConditionRules.splice(preConditionIndex, 1);
            }
          }
        });
        const solution = this._internalUserCommonService.selectedSolution;
        const preConditions = solution.ASAPreconditionRules;
        const nonePreConditionRule = preConditions.find((rule: any) => rule.RuleName === 'None');

        solution.ASARules?.forEach((well: any) => {
          const selectedMapId = well?.PreConditionMapId;
          if (preConditions.some((rule: any) => rule.PreConditionMapId === selectedMapId)) {
            return;
          }

          const nextRule = preConditions.find(
            (rule: any) =>
              rule.RuleName === well?.PreConditionRule?.RuleName &&
              rule.PreConditionMapId !== selectedMapId
          ) || nonePreConditionRule;

          well.PreConditionRule = nextRule || null;
          well.PreConditionMapId = nextRule?.PreConditionMapId || null;
        });

        this._internalUserCommonService.selectedSolution.ASAPreconditionRules = [
          ...this._internalUserCommonService.selectedSolution.ASAPreconditionRules,
        ];

        this._internalUserCommonService.wellModifiedStatus(
          this._internalUserCommonService.selectedWellDataForInternalUser.Id,
          true
        );
        // this._internalUserCommonService.saveWell();
      }
      this.isDeletingInProgress = false;
    });
  }

  // Copy and Paste for ASARule //
  public copyASAPreconditionRule(): void {
    this.copiedPreRules = [];
    if (this._internalUserCommonService?.selectedSolution?.ASAPreconditionRules) {
      const asaPreRules = this._internalUserCommonService.selectedSolution.ASAPreconditionRules;
      if (
        Array.isArray(this.selectedPreconditionRuleData) &&
        this.selectedPreconditionRuleData.length > 0
      ) {
        this.selectedPreconditionRuleData.forEach(selectedRule => {
          const ruleToCopy = asaPreRules.find(rule => rule.Id === selectedRule.Id);
          if (ruleToCopy) {
            const preConditionRule = new MaxSurveyRule();
            preConditionRule.UnitSystem = ruleToCopy.UnitSystem;
            preConditionRule.LogicalCondition = ruleToCopy.LogicalCondition;
            preConditionRule.RuleName = this.GenerateRuleName(ruleToCopy.RuleName, 'Copy');
            preConditionRule.LHS = ruleToCopy.LHS;
            preConditionRule.RHS = ruleToCopy.RHS;
            preConditionRule.Operator = ruleToCopy.Operator;
            preConditionRule.IsValidRule = ruleToCopy.IsValidRule ?? true;
            preConditionRule.LastEditedTime = getUTCNow();
            preConditionRule.CreatedTime = getUTCNow();
            preConditionRule.SolutionId = this._internalUserCommonService.selectedSolution.Id;
            // this._asaHelper.addMaxSurveyPreConditionRule(preConditionRule, this._internalUserCommonService.selectedSolution);
            this.copiedPreRules.push(preConditionRule);
          }
        });
        this._internalUserCommonService.isPreConditionRuleNameAdded.emit(true);
        this._cdr.detectChanges();
        this._notification.success('Success', 'ASAPreConditionRules are copied successfully!', {
          nzDuration: 3000,
        });
      } else {
        this._notification.error('Error', 'No rules selected to copy.!', { nzDuration: 3000 });
      }
    } else {
      this._notification.error('Error', 'ASARules are not available in the selected solution..!', {
        nzDuration: 3000,
      });
    }
  }

  public pasteASAPreconditionRule(): void {
    this.copiedPreRules = this.copiedPreRules || [];
    if (this.copiedPreRules.length === 0) {
      console.error('No rules available to paste. Please copy rules first.');
      return;
    }
    if (this._internalUserCommonService?.selectedSolution?.ASAPreconditionRules) {
      const solution = this._internalUserCommonService.selectedSolution;
      const pastedRules = [];
      this.copiedPreRules.forEach(copiedRule => {
        const pastedRule = new MaxSurveyPreConditionRule();
        pastedRule.UnitSystem = copiedRule.UnitSystem;
        pastedRule.LogicalCondition = copiedRule.LogicalCondition;
        pastedRule.RuleName = this._asaHelper.ensureUniqueRuleName(copiedRule.RuleName, true, solution);
        pastedRule.LHS = copiedRule.LHS;
        pastedRule.RHS = copiedRule.RHS;
        pastedRule.Operator = copiedRule.Operator;
        pastedRule.IsValidRule = copiedRule.IsValidRule ?? true;
        pastedRule.LastEditedTime = getUTCNow();
        pastedRule.CreatedTime = getUTCNow();
        pastedRule.SolutionId = solution.Id;
        pastedRule.PreConditionMapId = uuidv4(); // Generate new mapping ID for pasted rule
        this._asaHelper.addMaxSurveyPreConditionRule(pastedRule, solution);
        pastedRules.push(pastedRule);
      });
      this.selectedPreconditionRuleData = pastedRules;
      this.calculateUnitsForNewlyAddedRules();
      this.validateSolutionRules(solution);
      this._internalUserCommonService.isPreConditionRuleNameAdded.emit(true);
      this._internalUserCommonService.wellModifiedStatus(
        this._internalUserCommonService.selectedWellDataForInternalUser.Id,
        true
      );
      this._cdr.detectChanges();
      this._notification.success('Success', 'ASAPreConditionRules are pasted successfully.', {
        nzDuration: 3000,
      });
    } else {
      this._notification.error('Error', 'ASARules are not available in the selected solution..', {
        nzDuration: 3000,
      });
    }
  }
  // Copy and Paste for ASARule //

  //ASA Precondition//
  private GenerateRuleName(prefix: string, suffix: string): string {
    let fullname: string;
    let found: boolean;

    do {
      fullname = prefix + suffix;
      const wp = this._internalUserCommonService?.selectedSolution?.ASARules.find(
        x => x.RuleName === fullname
      );
      found = wp !== undefined;
      if (found) {
        prefix = fullname;
      }
    } while (found);

    return fullname;
  }

  public getUserConfirmStatus(
    title: string,
    okText: string,
    cancelText: string,
    content: string,
    autoFocusOk: boolean = false
  ): Observable<boolean> {
    let confirmStatus: boolean = false;
    return this._modalService
      .confirm({
        nzTitle: title,
        nzContent: content,
        nzOkText: okText,
        nzCancelText: cancelText,
        nzClassName: 'confirm-popup',
        nzAutofocus: autoFocusOk ? 'ok' : null,
        nzOnOk(): void {
          confirmStatus = true;
        },
        nzOnCancel(): void {
          confirmStatus = false;
        },
      })
      .afterClose.pipe(
        map(() => {
          return confirmStatus;
        })
      );
  }

  nzFilterOption = (): boolean => true;
  async onEquationChange(well: any): Promise<void> {
    if (well.LHS && well.RHS && well.LHS.trim() && well.RHS.trim()) {
      try {
        const expression = `(${well.LHS.trim()}) == (${well.RHS.trim()})`;
        const serverValidationResult = await this._communicatioService.getIsExpressionValid(expression).toPromise();
        well.IsValidRule = serverValidationResult?.Data?.IsValid || false;
      } catch (error) {
        well.IsValidRule = false;
      }
    } else {
      well.IsValidRule = false;
    }
    this.updateUnitsForRule(well);
  }

  async onPreconditionEquationChange(preconditionRule: any): Promise<void> {
    if (preconditionRule.LHS && preconditionRule.RHS && preconditionRule.LHS.trim() && preconditionRule.RHS.trim()) {
      try {
        const expression = `(${preconditionRule.LHS.trim()}) == (${preconditionRule.RHS.trim()})`;
        const serverValidationResult = await this._communicatioService.getIsExpressionValid(expression).toPromise();
        preconditionRule.IsValidRule = serverValidationResult?.Data?.IsValid || false;
      } catch (error) {
        preconditionRule.IsValidRule = false;
      }
    } else {
      preconditionRule.IsValidRule = false;
    }

    this.updateUnitsForPreconditionRule(preconditionRule);
  }

  updateUnitsForRule(rule: any): void {
    if (!rule.LHS || !rule.RHS || !rule.LHS.trim() || !rule.RHS.trim()) {
      rule.UnitSystem = '';
      return;
    }

    const lhsTrimmed = rule.LHS.trim();
    const rhsTrimmed = rule.RHS.trim();

    this.callUnitConversionAPI(rule, lhsTrimmed, rhsTrimmed);
  }

  private callUnitConversionAPI(rule: any, lhsExpression: string, rhsExpression: string): void {
    const expressions = [lhsExpression, rhsExpression];

    const unitSystemValue = this._internalUserCommonService.selectedWellDataForInternalUser?.UnitSystem;
    const currentUnitSystem =  unitSystemValue === 1 ? 'Metric' : 'English';

    const equationUnit: EquationUnit = {
      Expressions: expressions,
      UnitSystem: currentUnitSystem
    };

    const loadingId = `unit-conversion-${rule.Id}`;

    loadingServiceShow(1, loadingId, true, 'Calculating units...');

    this._communicatioService.convertEquationToUnit(equationUnit).subscribe({
      next: (result) => {
        loadingServiceHide(loadingId);
        if (result.Success && result.Data) {
          rule.UnitSystem = result.Data;
          this._cdr.detectChanges();
        } else {
          rule.UnitSystem = '';
          if (result._messages && result._messages.length > 0) {
            console.warn('Unit conversion failed:', result._messages);
          }
        }
      },
      error: (error) => {
        loadingServiceHide(loadingId);
        rule.UnitSystem = '';
        console.error('Error calling convertEquationToUnit API:', error);
      }
    });
  }

  private calculateUnitsForExistingRules(): void {
    const unitSystemValue = this._internalUserCommonService.selectedWellDataForInternalUser?.UnitSystem;
    const currentUnitSystem = unitSystemValue === 1 ? 'Metric' : 'English';

    const asaRulesToProcess = (this._internalUserCommonService.selectedSolution?.ASARules || []).filter(rule =>
      rule.LHS && rule.RHS && rule.LHS.trim() && rule.RHS.trim()
    );

    const preconditionRulesToProcess = (this._internalUserCommonService.selectedSolution?.ASAPreconditionRules || []).filter(rule =>
      rule.LHS && rule.RHS && rule.LHS.trim() && rule.RHS.trim()
    );

    const allRulesToProcess = [...asaRulesToProcess, ...preconditionRulesToProcess];

    if (allRulesToProcess.length === 0) return;

    const ruleEquations: RuleEquation[] = allRulesToProcess.map(rule => ({
      RuleId: rule.Id,
      Expressions: [rule.LHS.trim(), rule.RHS.trim()]
    }));

    const bulkRequest: BulkEquationUnit = {
      UnitSystem: currentUnitSystem,
      RuleEquations: ruleEquations
    };

    const loadingId = 'bulk-unit-conversion';
    loadingServiceShow(1, loadingId, true, 'Calculating units for all rules...');

    this._communicatioService.convertRulesForUnitSystem(bulkRequest).subscribe({
      next: (result) => {
        loadingServiceHide(loadingId);
        if (result.Success && result.Data) {
          result.Data.forEach((ruleResult: RuleConversionResult) => {
            const asaRule = this._internalUserCommonService.selectedSolution.ASARules?.find(r => r.Id === ruleResult.RuleId);
            if (asaRule) {
              asaRule.UnitSystem = ruleResult.PrimaryUnit;
            }

            const preconditionRule = this._internalUserCommonService.selectedSolution.ASAPreconditionRules?.find(r => r.Id === ruleResult.RuleId);
            if (preconditionRule) {
              preconditionRule.UnitSystem = ruleResult.PrimaryUnit;
            }
          });

          this._cdr.detectChanges();
        } else {
          if (result._messages && result._messages.length > 0) {
            console.warn('Bulk unit conversion failed:', result._messages);
          }
        }
      },
      error: (error) => {
        loadingServiceHide(loadingId);
        console.error('Error calling convertRulesForUnitSystem API:', error);
      }
    });
  }

  private calculateUnitsForPreconditionRules(rules: any[], unitSystem: string): void {
    const ruleEquations: RuleEquation[] = rules.map(rule => ({
      RuleId: rule.Id,
      Expressions: [rule.LHS.trim(), rule.RHS.trim()]
    }));

    const bulkRequest: BulkEquationUnit = {
      UnitSystem: unitSystem,
      RuleEquations: ruleEquations
    };

    this._communicatioService.convertRulesForUnitSystem(bulkRequest).subscribe({
      next: (result) => {
        if (result.Success && result.Data) {
          result.Data.forEach((ruleResult: RuleConversionResult) => {
            const rule = this._internalUserCommonService.selectedSolution.ASAPreconditionRules.find(r => r.Id === ruleResult.RuleId);
            if (rule) {
              rule.UnitSystem = ruleResult.PrimaryUnit;
            }
          });
          this._cdr.detectChanges();
        }
      },
      error: (error) => {
        console.error('Error calculating units for precondition rules:', error);
      }
    });
  }

  private convertGlobalRulesToCurrentUnitSystem(): void {
    if (!this._asaGlobalRuleService.globalRulesData || this._asaGlobalRuleService.globalRulesData.length === 0) {
      return;
    }

    const unitSystemValue = this._internalUserCommonService.selectedWellDataForInternalUser?.UnitSystem;
    const currentUnitSystem = unitSystemValue === 1 ? 'Metric' : 'English';

    const globalRulesToProcess = this._asaGlobalRuleService.globalRulesData.filter(rule =>
      rule.LHS && rule.RHS && rule.LHS.trim() && rule.RHS.trim()
    );

    if (globalRulesToProcess.length > 0) {
      const globalRuleEquations: RuleEquation[] = globalRulesToProcess.map(rule => ({
        RuleId: rule.Id,
        Expressions: [rule.LHS.trim(), rule.RHS.trim()]
      }));

      const globalBulkRequest: BulkEquationUnit = {
        UnitSystem: currentUnitSystem,
        RuleEquations: globalRuleEquations
      };

      this._communicatioService.convertRulesForUnitSystem(globalBulkRequest).subscribe({
        next: (result) => {
          if (result.Success && result.Data) {
            result.Data.forEach((ruleResult: RuleConversionResult) => {
              const rule = this._asaGlobalRuleService.globalRulesData.find(r => r.Id === ruleResult.RuleId);
              if (rule) {
                rule.UnitSystem = ruleResult.PrimaryUnit;
              }
            });
            this._cdr.detectChanges();
          }
        },
        error: (error) => {
          console.error('Error converting global rules to current unit system:', error);
        }
      });
    }

    const preconditionRulesToProcess = this._asaGlobalRuleService.preconditionRules.filter(rule =>
      rule.LHS && rule.RHS && rule.LHS.trim() && rule.RHS.trim()
    );

    if (preconditionRulesToProcess.length > 0) {
      const preconditionRuleEquations: RuleEquation[] = preconditionRulesToProcess.map(rule => ({
        RuleId: rule.Id,
        Expressions: [rule.LHS.trim(), rule.RHS.trim()]
      }));

      const preconditionBulkRequest: BulkEquationUnit = {
        UnitSystem: currentUnitSystem,
        RuleEquations: preconditionRuleEquations
      };

      this._communicatioService.convertRulesForUnitSystem(preconditionBulkRequest).subscribe({
        next: (result) => {
          if (result.Success && result.Data) {
            result.Data.forEach((ruleResult: RuleConversionResult) => {
              const rule = this._asaGlobalRuleService.preconditionRules.find(r => r.Id === ruleResult.RuleId);
              if (rule) {
                rule.UnitSystem = ruleResult.PrimaryUnit;
              }
            });
            this._cdr.detectChanges();
          }
        },
        error: (error) => {
          console.error('Error converting global precondition rules to current unit system:', error);
        }
      });
    }
  }

  private calculateUnitsForNewlyAddedRules(): void {
    if (!this._internalUserCommonService?.selectedSolution?.ASARules) {
      return;
    }

    const rulesToProcess = this._internalUserCommonService.selectedSolution.ASARules.filter(rule =>
      rule.LHS && rule.RHS && rule.LHS.trim() && rule.RHS.trim() &&
      (!rule.UnitSystem || rule.UnitSystem.trim() === '')
    );

    rulesToProcess.forEach((rule) => {
      this.updateUnitsForRule(rule);
    });

    if (this._internalUserCommonService?.selectedSolution?.ASAPreconditionRules) {
      const preconditionRulesToProcess = this._internalUserCommonService.selectedSolution.ASAPreconditionRules.filter(rule =>
        rule.LHS && rule.RHS && rule.LHS.trim() && rule.RHS.trim() &&
        (!rule.UnitSystem || rule.UnitSystem.trim() === '')
      );

      preconditionRulesToProcess.forEach((rule) => {
        this.updateUnitsForPreconditionRule(rule);
      });
    }
  }

  private updateUnitsForPreconditionRule(preconditionRule: any): void {
    if (!preconditionRule.LHS || !preconditionRule.RHS || !preconditionRule.LHS.trim() || !preconditionRule.RHS.trim()) {
      preconditionRule.UnitSystem = '';
      return;
    }

    const lhsTrimmed = preconditionRule.LHS.trim();
    const rhsTrimmed = preconditionRule.RHS.trim();

    this.callPreconditionUnitConversionAPI(preconditionRule, lhsTrimmed, rhsTrimmed);
  }


  private callPreconditionUnitConversionAPI(preconditionRule: any, lhsExpression: string, rhsExpression: string): void {
    const expressions = [lhsExpression, rhsExpression];

    const unitSystemValue = this._internalUserCommonService.selectedWellDataForInternalUser?.UnitSystem;
    const currentUnitSystem = unitSystemValue === 1 ? 'Metric' : 'English';

    const equationUnit: EquationUnit = {
      Expressions: expressions,
      UnitSystem: currentUnitSystem
    };

    const loadingId = `precondition-unit-conversion-${preconditionRule.Id}`;

    loadingServiceShow(1, loadingId, true, 'Calculating units...');

    this._communicatioService.convertEquationToUnit(equationUnit).subscribe({
      next: (result) => {
        loadingServiceHide(loadingId);

        if (result.Success && result.Data) {
          preconditionRule.UnitSystem = result.Data;
          this._cdr.detectChanges();
        } else {
          preconditionRule.UnitSystem = '';
          if (result._messages && result._messages.length > 0) {
            console.warn('Precondition unit conversion failed:', result._messages);
          }
        }
      },
      error: (error) => {
        loadingServiceHide(loadingId);
        preconditionRule.UnitSystem = '';
        console.error(`Error calling convertEquationToUnit API for precondition rule "${preconditionRule.RuleName}":`, error);
      }
    });
  }

  searchASAEquation(value: string): void {
    const text = value || '';
    const lastOpen = text.lastIndexOf('[');
    const lastClose = text.lastIndexOf(']');

    if (lastOpen > lastClose) {
      const tokenInsideBrackets = text.substring(lastOpen).toLowerCase();
      this.filteredOptions = tokenInsideBrackets
        ? this._adminJsonService.listOfOption.filter(option =>
          option.text.toLowerCase().startsWith(tokenInsideBrackets)
        )
        : this._adminJsonService.listOfOption;

      this.showEquationDropdown = true;
    } else {
      this.filteredOptions = [];
      this.showEquationDropdown = false;
    }
  }
  @ViewChildren(NzAutocompleteTriggerDirective)
  autocompleteTriggers!: QueryList<NzAutocompleteTriggerDirective>;

  selectASAOption(selectedValue: string, well: any, field: 'LHS' | 'RHS'): void {
    const text = well[field] || '';
    const lastOpen = text.lastIndexOf('[');
    const lastClose = text.lastIndexOf(']');
    let newText = '';
    if (lastOpen > lastClose) {
      newText = text.substring(0, lastOpen) + selectedValue;
    } else {
      newText = text + selectedValue;
    }
    well[field] = newText;
    this.onEquationChange(well);
    this.resetASAEquationList();
    this.showEquationDropdown = false;

    setTimeout(() => {
      const triggers = this.autocompleteTriggers.toArray();
      if (field === 'LHS') {
        triggers[0]?.closePanel(); // first autocomplete
      } else {
        triggers[1]?.closePanel(); // second autocomplete
      }
    }, 0);

    this.updateUnitsForRule(well);
  }

  resetASAEquationList(): void {
    this._adminJsonService.listOfOption = this._adminJsonService.ASAEquationsData.map(item => ({
      value: item,
      text: item,
    }));
  }

  showEquationList(): void {
    this.resetASAEquationList();
    this.filteredOptions = [...this._adminJsonService.listOfOption];
    this.showEquationDropdown = true;
  }

  public uploadRules(event) {
    if (!this._internalUserCommonService.selectedSolution) {
      this._modalService.error({
        nzTitle: 'Rules Import',
        nzContent: 'No solution selected. Please select a solution first.',
        nzClassName: 'confirm-popup',
      });
      return;
    }

    const files = event.target.files[0];
    if (!files) {
      return;
    }

    const fileReader = new FileReader();

    fileReader.onerror = () => {
      this._modalService.error({
        nzTitle: 'Rules Import',
        nzContent: 'Failed to import rules from file.',
        nzClassName: 'confirm-popup',
      });
      event.target.value = '';
    };

    fileReader.onload = () => {
      try {
        const actwell = fileReader.result.toString();
        const jsonObj: ASAExportInformation = JSON.parse(actwell);

        if (!jsonObj || (!jsonObj.ASARules && !jsonObj.ASAPreconditionRules)) {
          this._modalService.error({
            nzTitle: 'Rules Import',
            nzContent: 'Failed to import rules from file. Invalid file format.',
            nzClassName: 'confirm-popup',
          });
          event.target.value = '';
          return;
        }

        const importResult = this._asaHelper.importRules(this._internalUserCommonService.selectedSolution, jsonObj);

        if (importResult.skippedCount > 0) {
          this._notification.info(
            'Info',
            `${importResult.skippedCount} rule(s) were skipped because rules with the same name already exist.`,
            { nzDuration: 4000 }
          );
        }

        if (importResult.addedCount === 0) {
          this.loadPreConditionRules();
          this.sortASARules();
          this.sortPreconditionRules();
          this._cdr.detectChanges();
          return;
        }

        if (this._internalUserCommonService.selectedSolution?.ASARules) {
          this._internalUserCommonService.selectedSolution.ASARules.forEach(rule => {
            rule.UnitSystem = '';
          });
        }
        if (this._internalUserCommonService.selectedSolution?.ASAPreconditionRules) {
          this._internalUserCommonService.selectedSolution.ASAPreconditionRules.forEach(rule => {
            rule.UnitSystem = '';
          });
        }

        this.calculateUnitsForExistingRules();
        this.loadPreConditionRules();
        this.sortASARules();
        this.sortPreconditionRules();
        this._internalUserCommonService.wellModifiedStatus(
          this._internalUserCommonService.selectedWellDataForInternalUser.Id,
          true
        );
        this._cdr.detectChanges();
      } catch (error) {
        console.error('Error importing rules:', error);
        this._modalService.error({
          nzTitle: 'Rules Import',
          nzContent: 'Failed to import rules from file.',
          nzClassName: 'confirm-popup',
        });
      } finally {
        event.target.value = '';
      }
    };
    fileReader.readAsText(files);
  }

  public exportRules() {
    try {
      let selectedSolution: Solution = this._internalUserCommonService.selectedSolution;
      const exportData: ASAExportInformation = {
        ASARules: selectedSolution.ASARules.map(({ Solution, ...rule }) => rule as MaxSurveyRule),
        ASAPreconditionRules: selectedSolution.ASAPreconditionRules.map(
          ({ Solution, ...rule }) => rule as MaxSurveyPreConditionRule
        ),
      };
      exportData.ASARules.forEach(asaRule => {
        asaRule.PreConditionRule.Solution = null;
      });
      const jsonString = JSON.stringify(exportData);
      const blob = new Blob([jsonString], { type: 'application/json' });
      const link = document.createElement('a');
      link.href = window.URL.createObjectURL(blob);
      document.body.appendChild(link);
      link.download = 'ASA-Rules.Rules';
      link.click();
      document.body.removeChild(link);
      URL.revokeObjectURL(link.href);
    } catch (error) {
      console.error('An error occurred while exporting rules:', error);
    }
  }

  public reset(event) {}
  public checkFileExist(e) {}

  //Add Global Rules
  public addGlobalRules() {
    this._asaGlobalRuleService.getGlobalRules();
    this._asaGlobalRuleService.getPreconditionRules();

    setTimeout(() => {
      this.convertGlobalRulesToCurrentUnitSystem();
      this.isAddGlobalModalVisible = true;
    }, 600);
  }

  public onCloseGlobalModal() {
    this.isAddGlobalModalVisible = false;
  }

  public submitGlobalRules() {
    const solution = this._internalUserCommonService.selectedSolution;
    let skippedCount = 0;

    this._asaGlobalRuleService.selectedGlobalRules.forEach((rule: any) => {
      // Skip if a rule with the same name already exists in the solution
      if (this._asaHelper.isRuleNameDuplicate(rule.RuleName, false, solution)) {
        skippedCount++;
        return;
      }

      const clonedRule = cloneDeep(rule);

      // Generate new PreConditionMapId for tracking
      if (!clonedRule.PreConditionMapId) {
        clonedRule.PreConditionMapId = uuidv4();
      }

      // Check if precondition rule already exists by name or PreConditionMapId
      const existingPreConditionByMapId = solution.ASAPreconditionRules.find(
        (p: any) => p.PreConditionMapId === clonedRule.PreConditionMapId
      );

      if (!existingPreConditionByMapId && clonedRule.PreConditionRuleId !== null) {
        // Find and clone the global precondition rule
        this._asaGlobalRuleService.preconditionRules.forEach(precondition => {
          if (precondition.Id === clonedRule.PreConditionRuleId) {
            const clonedPreCondition = cloneDeep(precondition);
            clonedPreCondition.PreConditionMapId = clonedRule.PreConditionMapId;
            clonedRule.ASAGlobalPreConditionRule = clonedPreCondition;
          }
        });

        if (clonedRule.ASAGlobalPreConditionRule) {
          // Check if a precondition with the same name already exists
          const existingPreConditionByName = solution.ASAPreconditionRules.find(
            (p: any) => p.RuleName?.toLowerCase() === clonedRule.ASAGlobalPreConditionRule.RuleName?.toLowerCase()
          );

          if (existingPreConditionByName) {
            // Reuse the existing precondition rule
            clonedRule.PreConditionRule = existingPreConditionByName;
            clonedRule.PreConditionMapId = existingPreConditionByName.PreConditionMapId;
          } else {
            this._asaHelper.addMaxSurveyPreConditionRule(
              clonedRule.ASAGlobalPreConditionRule,
              solution
            );
            // Update reference to newly added precondition
            clonedRule.PreConditionRule = solution.ASAPreconditionRules.find(
              p => p.PreConditionMapId === clonedRule.PreConditionMapId
            );
            clonedRule.PreConditionMapId = clonedRule.PreConditionRule?.PreConditionMapId;
          }
        }
      } else if (existingPreConditionByMapId) {
        // Use the existing precondition rule
        clonedRule.PreConditionRule = existingPreConditionByMapId;
        clonedRule.PreConditionMapId = existingPreConditionByMapId.PreConditionMapId;
      }

      this._asaHelper.addMaxSurveyRule(
        clonedRule,
        solution
      );
    });

    if (skippedCount > 0) {
      this._notification.info(
        'Info',
        `${skippedCount} rule(s) were skipped because rules with the same name already exist.`,
        { nzDuration: 4000 }
      );
    }

    // Refresh precondition rules dropdown
    this.loadPreConditionRules();

    // Sort the rules after adding
    this.sortASARules();
    this.sortPreconditionRules();

    this.calculateUnitsForNewlyAddedRules();
    this.isAddGlobalModalVisible = false;
    this._asaGlobalRuleService.selectedGlobalRules = [];
    this._internalUserCommonService.wellModifiedStatus(
      this._internalUserCommonService.selectedWellDataForInternalUser.Id,
      true
    );

    // Trigger change detection
    this._cdr.detectChanges();
  }

  public deepClone<T>(object: T): T {
    return JSON.parse(JSON.stringify(object));
  }

  public simulateRules() {
    // Validate rules before simulating using existing validation service
    if (this._internalUserCommonService?.selectedSolution) {
      const validationResult = this._wellValidationService.containsInvalidASARulesAndASAPreconditionRules(
        this._internalUserCommonService.selectedSolution
      );
      
      if (validationResult.isInValid) {
        this._modalService.error({
          nzTitle: 'Invalid Rules',
          nzContent: 'Well cannot be saved as there are invalid rules.\n\n' + validationResult.errorMessage,
          nzOkText: 'OK',
          nzClassName: 'confirm-popup',
          nzStyle: { whiteSpace: 'pre-line' }
        });
        return;
      }
    }

    // loadingServiceShow(1, 'addwellbtn', true, 'Fetching simulate rules');
    let payload: any = {
      CompressedWell: '',
      selectedSolutionId: '',
      SimulateFromSurvey:false
    };
    payload.CompressedWell = this._internalUserCommonService.getCompressSelectedWellData();
    payload.selectedSolutionId = this._internalUserCommonService.selectedSolution?.Id;
    this._communicatioService.simulateRules(payload).subscribe(
      data => {
        loadingServiceHide('addwellbtn');
        this.simulateRulesArr = data.Data;
        this.isSimulateRulesModalVisible = true;
        // if (this.simulateRulesArr && this.simulateRulesArr.length > 0) {
        //   this.selectDefaultRawSurvey();
        //   this.isSimulateRulesModalVisible = true;
        // } else {
        //   this.isSimulateRulesModalVisible = false;
        // }
      },
      err => {
        loadingServiceHide('addwellbtn');
        this._internalUserCommonService.errorHandeling(err);
      }
    );
  }

  closeSimulateRulesModal() {
    this.isSimulateRulesModalVisible = false;
    this.isSimulateRulesModalFullscreen = false;
    this.selectedCorrectedSurveyData = null;
  }

  toggleSimulateRulesFullscreen() {
    this.isSimulateRulesModalFullscreen = !this.isSimulateRulesModalFullscreen;
  }

  getVariableValue(
    rawSurvey: any,
    variable: string,
    enumType: any,
    isDateFormat: boolean,
    formatType: number
  ): any {
    const keys = variable.split('.');
    let value = rawSurvey;

    for (const key of keys) {
      if (value === null || value === undefined) return null;

      if (key === 'RunNumber' || key.includes('RunNumber')) {
        const run = this._internalUserCommonService.selectedWellDataForInternalUser?.Runs.find(
          x => x.Id === rawSurvey.RunId
        );
        value = run?.RunNumber || null;
        return value;
      }
      value = value?.[key];
      if (value === undefined) return null;
    }
    if (enumType && this[enumType]) {
      value = this[enumType][value] || null;
    }
    if (isDateFormat) {
      value = this._internalUserCommonService.formatDateToDDMMMYY(value);
    }
    if (formatType !== null && value !== null) {
      return value.toFixed(formatType);
    }

    return value;
  }

  public selectedCorrectedSurveyData: CorrectedSurvey | null = null;
  public sortName: string | null = null;
  public sortValue: string | null = null;

  applyFilters(): void {
    if (this.selectedCorrectedSurveyData && this.selectedCorrectedSurveyData.RuleSetResponse) {
      // if (this.sortName && this.sortName.trim() !== '') {
      // this.sortFilteredWellList();
      //  this.sortRules();
      // } else {
      //   this.selectedCorrectedSurveyData.RuleSetResponse.sort((a,b)=> a.Depth - b.Depth)
      // }
    }
  }

  trackByIndex(index: number, item: any): number {
    return item.Id;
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

  sortRules(rules: any[]): void {
    if (rules && rules.length > 0) {
      rules.sort((a, b) => {
        const valueA = a.RuleName.toLowerCase();
        const valueB = b.RuleName.toLowerCase();

        if (valueA < valueB) return -1; // Ascending order comparison
        if (valueA > valueB) return 1;
        return 0;
      });
    }
  }

  sortASARules(): void {
    const asarules = this._internalUserCommonService.selectedSolution?.ASARules;
    if (asarules) {
      this.sortRules(asarules);
    }
  }

  sortPreconditionRules(): void {
    const preconditionRules =
      this._internalUserCommonService.selectedSolution?.ASAPreconditionRules;
    if (preconditionRules) {
      this.sortRules(preconditionRules);
    }
  }

  sortTableData(params: NzTableQueryParams, surveyType?: string): void {
    const { sort } = params;
    const currentSort = sort.find(item => item.value !== null);
    this.sortName = (currentSort && currentSort.key) || null;
    this.sortValue = (currentSort && currentSort.value) || null;
    switch (surveyType) {
      case 'filteredASARule':
        this.sortDataArray(this._internalUserCommonService.selectedSolution?.ASARules);
        break;
      case 'filteredPreconditionRule':
        this.sortDataArray(this._internalUserCommonService?.selectedSolution?.ASAPreconditionRules);
        break;
      case 'simulateRules':
        this.sortDataArray(this.simulateRulesArr);
        break;
      case 'simulateRulesResponse':
        if (this.selectedCorrectedSurveyData?.RuleSetResponse?.RulesResponse) {
          this.sortDataArray(this.selectedCorrectedSurveyData.RuleSetResponse.RulesResponse);
        }
        break;
      default:
        break;
    }
  }

  sortDataArray(surveyDataArray: any[]): void {
    if (typeof this.sortName === 'string' && this.sortName.trim() !== '') {
      const getVal = (obj: any, path: string) => path.split('.').reduce((cur: any, k: string) => cur?.[k], obj);
      surveyDataArray.sort((a, b) => {
        const valueA = getVal(a, this.sortName);
        const valueB = getVal(b, this.sortName);

        if (valueA === null || valueA === undefined) {
          return this.sortValue === 'ascend' ? -1 : 1;
        }
        if (valueB === null || valueB === undefined) {
          return this.sortValue === 'ascend' ? 1 : -1;
        } else {
          const strValueA = String(valueA).toLowerCase();
          const strValueB = String(valueB).toLowerCase();

          if (strValueA < strValueB) {
            return this.sortValue === 'ascend' ? -1 : 1;
          } else if (strValueA > strValueB) {
            return this.sortValue === 'ascend' ? 1 : -1;
          } else {
            return 0;
          }
        }
      });
    }
  }

  // Right Menu refactor code //

  public selectedAsaRuleData: Array<any> = new Array<any>();
  public selectedPreconditionRuleData: Array<any> = new Array<any>();
  public selectedSimulationData: Array<any> = new Array<any>();
  public selectedSimulationRuleData: any = null;
  public showMenu: boolean = false;
  public showPreConditionRule: boolean = false;
  public menuPosition = { x: 0, y: 0 };

  // Row edit mode tracking for performance optimization
  public editingRowId: string | null = null;
  public editingPreconditionRowId: string | null = null;
  public lastActiveTable: 'asa' | 'precondition' | null = null;
  private isDeletingInProgress: boolean = false;

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent) {
    const targetElement = event.target as HTMLElement;
    
    // Get event path (works with Shadow DOM)
    const path = this.getEventPath(event);
    
    // Check if click is inside component or overlay
    const clickedInside = this.isClickInsideComponent(path, targetElement);
    
    if (!clickedInside) {
      this.clearSelectionsAndEditMode();
      return;
    }
    
    // Hide menus when clicking outside table but inside component
    if (!targetElement.closest('nz-table')) {
      this.hideAllMenu();
    }
    
    if (this.showMenu || this.showPreConditionRule) {
      this.hideAllMenu();
    }
  }

  private getEventPath(event: MouseEvent): EventTarget[] {
    // Use composedPath for Shadow DOM support
    if (event.composedPath) {
      return event.composedPath();
    }
    
    // Fallback for older browsers
    const path: EventTarget[] = [];
    let current = event.target as HTMLElement | null;
    
    while (current) {
      path.push(current);
      current = current.parentElement;
    }
    
    path.push(document, window);
    return path;
  }

  private isClickInsideComponent(path: EventTarget[], targetElement: HTMLElement): boolean {
    return path.some((node) => {
      if (!(node instanceof Element)) return false;
      
      const element = node as Element;
      
      // Check using closest for better performance
      return !!(
        element.closest?.('app-automatic-survey-acceptance') ||
        element.closest?.('.right-menu') ||
        element.closest?.('.ant-dropdown') ||
        element.closest?.('.cdk-overlay-container') ||
        element.closest?.('nz-table') ||
        element.closest?.('nz-autocomplete') ||
        this.isSelectDropdownElement(element)
      );
    });
  }

  private isSelectDropdownElement(element: Element): boolean {
    const dropdownClasses = [
      'nz-auto-option',
      'ant-select-dropdown',
      'ant-select-item-option-content',
      'ant-select-item'
    ];
    
    return dropdownClasses.some(className => element.classList.contains(className));
  }

  private clearSelectionsAndEditMode(): void {
    this.hideAllMenu();
    this.selectedAsaRuleData = [];
    this.selectedPreconditionRuleData = [];
    this.editingRowId = null;
    this.editingPreconditionRowId = null;
    this.lastActiveTable = null;
    this._cdr.detectChanges();
  }

  onRightClick(
    event: MouseEvent,
    rowData: any,
    rowIndex: number,
    selectedVariable: string,
    tableData: any,
    menuName: string
  ) {
    const targetElement = event.target as HTMLElement;
    if (targetElement.closest('nz-table')) {
      event.preventDefault();
      event.stopPropagation();

      if (
        this._internalUserCommonService.selectedWellDataForInternalUser?.LockedBy?.toLowerCase() !==
        this._commonService.userInfo?.email?.toLowerCase()
      ) {
        return;
      }

      if (this[selectedVariable] && this[selectedVariable].length <= 1 && rowData) {
        this.contextMenuService.selectRow(event, rowData, rowIndex, tableData);
        this[selectedVariable] = this.contextMenuService.getSelectedData();
      }
      this.contextMenuService.openMenu(event);
      if (menuName == 'showMenu') {
        this[menuName] = true;
        this.showPreConditionRule = false;
      } else if (menuName == 'showPreConditionRule') {
        this[menuName] = true;
        this.showMenu = false;
      }
      this.menuPosition = this.contextMenuService.menuPosition;
    }
  }

  hideAllMenu() {
    this.contextMenuService.closeMenu();
    this.showMenu = false;
    this.showPreConditionRule = false;
  }

  onSelectRow(
    event: MouseEvent,
    rowData: any,
    rowIndex: number,
    selectedVariable: string,
    tableData: any,
    menuName?: string
  ) {
    this[menuName] = false;

    // Check if this is a new selection or deselection
    const wasAlreadySelected = this[selectedVariable].some(item => item.Id === rowData.Id);

    this.contextMenuService.selectRow(event, rowData, rowIndex, tableData);
    this[selectedVariable] = this.contextMenuService.getSelectedData();
    this.selectedCorrectedSurveyData = rowData;
    this.hideAllMenu();

    // Auto-enter edit mode for newly selected row, or exit if deselected
    if (selectedVariable === 'selectedAsaRuleData') {
      if (this[selectedVariable].some(item => item.Id === rowData.Id)) {
        this.enterRowEditMode(rowData.Id, false);
      } else {
        this.editingRowId = null;
      }
    } else if (selectedVariable === 'selectedPreconditionRuleData') {
      if (this[selectedVariable].some(item => item.Id === rowData.Id)) {
        this.enterRowEditMode(rowData.Id, true);
      } else {
        this.editingPreconditionRowId = null;
      }
    }
  }

  setActiveTable(tableType: 'asa' | 'precondition'): void {
    this.lastActiveTable = tableType;

    // Clear selection from the other table to avoid confusion
    if (tableType === 'asa') {
      this.selectedPreconditionRuleData = [];
      this.editingPreconditionRowId = null;
    } else if (tableType === 'precondition') {
      this.selectedAsaRuleData = [];
      this.editingRowId = null;
    }
  }

  clearSelection(selectedVariable: string): void {
    this[selectedVariable] = [];

    // Exit edit mode when selection is cleared
    if (selectedVariable === 'selectedAsaRuleData') {
      this.editingRowId = null;
    } else if (selectedVariable === 'selectedPreconditionRuleData') {
      this.editingPreconditionRowId = null;
    }
  }

  isSelected(rowData: any, selectedVariable: string): boolean {
    if (selectedVariable === 'selectedSimulationRuleData') {
      return this.selectedSimulationRuleData === rowData;
    }
    return this[selectedVariable].includes(rowData);
  }

  isDisabledDeleteRule(): boolean {
    const isWellLocked = this._internalUserCommonService.isWellPropertiesLocked();
    return isWellLocked || this.selectedAsaRuleData.length === 0 || this.selectedAsaRuleData.some((rule: any) => rule.IsMandatory);
  }

  isDisabledDeletePreconditionRules(): boolean {
    const isWellLocked = this._internalUserCommonService.isWellPropertiesLocked();
    return isWellLocked || this.selectedPreconditionRuleData.length === 0 || this.selectedPreconditionRuleData.some((rule: any) => rule.IsMandatory);
  }

  isDisabledCopy(): boolean {
    const isWellLocked = this._internalUserCommonService.isWellPropertiesLocked();
    return isWellLocked || (
      this._internalUserCommonService?.selectedSolution?.ASARules.length == 0 ||
      !this._internalUserCommonService?.selectedSolution ||
      !this._internalUserCommonService?.selectedSolution?.ASAPreconditionRules ||
      this.selectedAsaRuleData.length === 0
    );
  }

  isDisabledPreCopy() {
    const isWellLocked = this._internalUserCommonService.isWellPropertiesLocked();
    return isWellLocked || (
      this._internalUserCommonService?.selectedSolution?.ASAPreconditionRules.length == 0 ||
      !this._internalUserCommonService?.selectedSolution ||
      !this._internalUserCommonService?.selectedSolution?.ASAPreconditionRules ||
      this.selectedPreconditionRuleData.length === 0
    );
  }
  // Right Menu refactor code //

  @HostListener('window:keydown', ['$event'])
  onKeyDown(event: KeyboardEvent) {
    // Ctrl + I to add new rule
    if (event.ctrlKey && event.key.toLowerCase() === 'i') {
      event.preventDefault();

      // Determine which table to add to based on last clicked table
      if (this.lastActiveTable === 'precondition') {
        this.addPreconditionRule();
      } else {
        // Default to adding ASA rule
        this.addASARule();
      }
    }

    // Ctrl + A to select all rules in active table
    if (event.ctrlKey && event.key.toLowerCase() === 'a') {
      event.preventDefault();

      // Select all rules in the active table
      if (this.lastActiveTable === 'precondition') {
        this.selectAllPreconditionRules();
      } else if (this.lastActiveTable === 'asa') {
        this.selectAllASARules();
      }
    }

    // Delete key to delete selected rule
    if (event.key === 'Delete') {
      // Determine which table to delete from based on last clicked table
      if (this.lastActiveTable === 'precondition' && this.selectedPreconditionRuleData?.length > 0) {
        this.deleteASAPreconditionRule();
      } else if (this.lastActiveTable === 'asa' && this.selectedAsaRuleData?.length > 0) {
        this.deleteASARule();
      }
    }
  }

  // Select all rules in ASA Rules table
  selectAllASARules(): void {
    if (this._internalUserCommonService?.selectedSolution?.ASARules) {
      this.selectedAsaRuleData = [...this._internalUserCommonService.selectedSolution.ASARules];
      this.selectedPreconditionRuleData = [];
      this.editingPreconditionRowId = null;
      this.editingRowId = null;
    }
  }

  // Select all rules in Precondition Rules table
  selectAllPreconditionRules(): void {
    if (this._internalUserCommonService?.selectedSolution?.ASAPreconditionRules) {
      this.selectedPreconditionRuleData = [...this._internalUserCommonService.selectedSolution.ASAPreconditionRules];
      this.selectedAsaRuleData = [];
      this.editingRowId = null;
      this.editingPreconditionRowId = null;
    }
  }

  // Row edit mode management methods for performance optimization
  enterRowEditMode(rowId: string, isPrecondition: boolean = false): void {
    if (isPrecondition) {
      this.editingPreconditionRowId = rowId;
      // Clear main table edit mode when precondition row is selected
      this.editingRowId = null;
    } else {
      this.editingRowId = rowId;
      // Clear precondition table edit mode when main row is selected
      this.editingPreconditionRowId = null;
    }
  }

  exitRowEditMode(): void {
    this.editingRowId = null;

    this.editingPreconditionRowId = null;
  }

  // Check if row should remain in edit mode based on selection state
  shouldRowBeInEditMode(rowId: string, isPrecondition: boolean = false): boolean {
    if (isPrecondition) {
      return this.selectedPreconditionRuleData.some(item => item.Id === rowId) &&
        this.editingPreconditionRowId === rowId;
    } else {
      return this.selectedAsaRuleData.some(item => item.Id === rowId) &&
        this.editingRowId === rowId;
    }
  }
    onRowMouseDown(e: MouseEvent, row: any, idx: number, sv: string, td: any): void {
    // Ignore right-click (button 2) to allow context menu
    if (e.button === 2) return;
    
    // If Ctrl key is pressed, let onSelectRow handle the selection logic
    // Don't interfere with Ctrl+click functionality
    if (e.ctrlKey) return;
    
    const el = e.target as HTMLElement;
    if (['INPUT', 'SELECT', 'TEXTAREA', 'BUTTON', 'A'].includes(el.tagName) || 
        el.closest('.ant-select, .ant-input, .ant-btn, .custom-select, .underline, .editable-text')) return;
    e.preventDefault();
    this.dragStartIdx = idx;
    this[sv] = [];
    if (!this[sv].includes(row)) this[sv].push(row);
    this._cdr.detectChanges();
  }

  onRowMouseEnter(e: MouseEvent, row: any, idx: number, sv: string, td: any): void {
    // Don't process drag selection if Ctrl key is pressed
    if (e.ctrlKey) return;
    
    if (this.dragStartIdx === -1 || 
        (e.target as HTMLElement).closest('.ant-select, .ant-input, .ant-btn, .custom-select, .underline, .editable-text')) return;
    this[sv] = [];
    for (let i = Math.min(this.dragStartIdx, idx); i <= Math.max(this.dragStartIdx, idx); i++) {
      if (td[i] && !this[sv].includes(td[i])) this[sv].push(td[i]);
    }
    this._cdr.detectChanges();
  }

  @HostListener('document:mouseup')
  onDocumentMouseUp(): void {
    this.dragStartIdx = -1;
  }

  isRowInEditMode(rowId: string, isPrecondition: boolean = false): boolean {
    if (isPrecondition) {
      return this.editingPreconditionRowId === rowId;
    } else {
      return this.editingRowId === rowId;
    }
  }

  // Helper method to get display values for read-only mode
  getDisplayValue(item: any, fieldName: string): string {
    switch (fieldName) {
      case 'Operator':
        const operatorKeys = Object.keys(this.operatorsEnum);
        const operatorEntry = operatorKeys.find(key => this.operatorsEnum[key] === item.Operator);
        return operatorEntry || item.Operator?.toString() || '-';
      case 'PreCondition':
        const preConditionRule = this.preConditionRules.find(rule => rule.PreConditionMapId === item.PreConditionMapId);
        return preConditionRule?.RuleName || item?.PreConditionRule?.RuleName || 'None';
      case 'RuleName':
        return item.RuleName || '-';
      case 'LHS':
        return item.LHS || '-';
      case 'RHS':
        return item.RHS || '-';
      default:
        return item[fieldName] || '-';
    }
  }

  formatValueNoCommas(value: any, header: any): string {
    if (value == null || value == undefined) return '';
    const numericValue = parseFloat(value);
    if (isNaN(numericValue)) return value.toString();

    const currentWellUnitSystem = this._internalUserCommonService.selectedWellDataForInternalUser?.UnitSystem || 0;
    return this._unitsHandlingService.formatNumberNoCommas(numericValue, currentWellUnitSystem, header?.FormatType, header?.FriendlyName);
  }
}

export function getUTCNow(): Date {
  // Date.now() returns UTC milliseconds, so just create a Date from it
  // JavaScript Date objects are always stored as UTC milliseconds internally
  return new Date();
}
