import { CommonModule } from '@angular/common';
import { Component, HostListener, OnDestroy } from '@angular/core';
import {
  FormGroup,
  ReactiveFormsModule,
  UntypedFormBuilder,
  UntypedFormGroup,
} from '@angular/forms';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzCollapseModule } from 'ng-zorro-antd/collapse';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzMenuModule } from 'ng-zorro-antd/menu';
import { NzModalService } from 'ng-zorro-antd/modal';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { NzPageHeaderModule } from 'ng-zorro-antd/page-header';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { NzTableModule } from 'ng-zorro-antd/table';
import { map, Observable, Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import { MxSConstant } from 'src/app/constants/MxSConstant';
import { MxSRigType } from 'src/app/enums/MxSRigType';
import { MxSToolface } from 'src/app/enums/MxSToolface';
import { OdisseusToolCode } from 'src/app/models/Odisseus/OdisseusToolCode';
import { OdisseusToolCodeParams } from 'src/app/models/Odisseus/OdisseusToolCodeParams';
import { OdisseusToolCodeSection } from 'src/app/models/Odisseus/OdisseusToolCodeSection';
import { Well } from 'src/app/models/Well';
import { AlphabeticalSortPipe } from 'src/app/pipes/aplabatic-sort.pipe';
import { EnumKeyValueListPipe } from 'src/app/pipes/enum-key-value.pipe';
import { UnitFromatPipe } from 'src/app/pipes/unit-fromat.pipe';
import { UserStateService } from 'src/app/services/user-state.service';
import { initializeUserState } from 'src/app/core/user-state.mixin';
import { PageTableSettings } from 'src/app/models/user-state.model';
import { CommonService } from 'src/app/services/common.service';
import { CommunicationService } from 'src/app/services/communication.service';
import { ContextMenuService } from 'src/app/services/content-menu.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { UncertaintyService } from 'src/app/services/uncertainty.service';
import { v4 as uuidv4 } from 'uuid';
import { forkJoin } from 'rxjs';
import { MxSState } from 'src/app/enums/MxSState';

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

@Component({
  selector: 'app-uncertainty',
  standalone: true,
  imports: [
    CommonModule,
    NzInputModule,
    NzButtonModule,
    NzTableModule,
    NzPageHeaderModule,
    NzMenuModule,
    NzCollapseModule,
    NzFormModule,
    NzSelectModule,
    NzSpinModule,
    ReactiveFormsModule,
    EnumKeyValueListPipe,
    AlphabeticalSortPipe,
    UnitFromatPipe,
  ],
  templateUrl: './uncertainty.component.html',
  styleUrl: './uncertainty.component.less',
})
export class UncertaintyComponent implements OnDestroy {
  private destroy$ = new Subject<void>();
  public rigType = MxSRigType;
  public toolFace = MxSToolface;
  public uncertaintyForm: UntypedFormGroup;
  public constants: MxSConstant;

  // Sorting properties
  public sortName: string | null = null;
  public sortStartDepth: string | null = null;
  public sortEndDepth: string | null = null;
  public sortToolCode: string | null = null;
  private currentSortColumn: string | null = null;
  private currentSortOrder: string | null = null;

  // User state management
  private userStateManager: any;
  private currentWellId: string | null = null;

  public formatDepthValue(value: any): string {
    // Handle various input types safely
    if (value == null || value === undefined || value === '') return '';
    
    // Convert to number if it's a string
    const numValue = typeof value === 'string' ? parseFloat(value) : value;
    
    // Check if it's a valid number after conversion
    if (isNaN(numValue)) return '';
    
    const currentUnitSystem = this._internalUserCommonService.selectedWellDataForInternalUser?.UnitSystem;
    const decimalPlaces = currentUnitSystem === 1 ? 3 : 2; // Metric=3, English=2
    return numValue.toFixed(decimalPlaces);
  }

  // Method to handle unit conversion and formatting together
  public getFormattedDepthValue(value: number, isMetricConversion: boolean = false): string {
    if (value == null || isNaN(value)) return '';
    
    const currentUnitSystem = this._internalUserCommonService.selectedWellDataForInternalUser?.UnitSystem;
    
    if (isMetricConversion && currentUnitSystem === 1) {
      // For metric conversion, we need to convert first then format
      const convertedValue = value * 0.3048; // ft to m conversion
      return this.formatDepthValue(convertedValue);
    } else {
      // For English or no conversion needed
      return this.formatDepthValue(value);
    }
  }

  constructor(
    public _uncertaintyService: UncertaintyService,
    public _internalUserCommonService: InternalUserCommonService,
    public _communicationService: CommunicationService,
    public _commonService: CommonService,
    private fb: UntypedFormBuilder,
    private contextMenuService: ContextMenuService,
    private _notification: NzNotificationService,
    private _modalService: NzModalService,
    public _userStateService: UserStateService
  ) {}

  ngOnInit(): void {
    
     
    loadingServiceShow(1, 'addwellbtn', true, 'Loading uncertainity...');
    
    try {
      this.subscribeToToolCodeFileChanges();
      this.uncertaintyForm = this.initSettingsForm();
      this.updatePlanData();
      this.updateControlStates();
      
      // Store initial well ID
      this.currentWellId = this._internalUserCommonService.selectedWellDataForInternalUser?.Id;
      
      // Initialize user state management with well change detection
      this.userStateManager = initializeUserState(
        'uncertainty',
        this,
        () => {
          const formValue = this.uncertaintyForm?.value;
          return {
            sortField: this.currentSortColumn || undefined,
            sortOrder: (this.currentSortOrder as 'asc' | 'desc') || undefined,
            uncertaintySettings: formValue ? {
              rigType: formValue.RigType,
              toolFace: formValue.ToolFace,
              sigmaValue: formValue.SigmaValue,
              gTotal: formValue.GTotal,
              toolCodeFile: formValue.ToolCodeFile
            } : undefined
          };
        },
        (settings: any) => {
          if (!settings) return;
          if (settings.sortField) {
            this.currentSortColumn = settings.sortField;
            this.currentSortOrder = settings.sortOrder || 'ascend';
          }
          if (settings.uncertaintySettings && this.uncertaintyForm) {
            const patchValues: any = {};
            if (settings.uncertaintySettings.rigType !== undefined) patchValues.RigType = settings.uncertaintySettings.rigType;
            if (settings.uncertaintySettings.toolFace !== undefined) patchValues.ToolFace = settings.uncertaintySettings.toolFace;
            if (settings.uncertaintySettings.sigmaValue !== undefined) patchValues.SigmaValue = settings.uncertaintySettings.sigmaValue;
            if (settings.uncertaintySettings.gTotal !== undefined) patchValues.GTotal = settings.uncertaintySettings.gTotal;
            if (settings.uncertaintySettings.toolCodeFile !== undefined) patchValues.ToolCodeFile = settings.uncertaintySettings.toolCodeFile;
            this.uncertaintyForm.patchValue(patchValues, { emitEvent: false });
          }
        },
        () => {
          // Reset to defaults
          this.currentSortColumn = null;
          this.currentSortOrder = null;
        }
      );
      
      this.setupPropertyChangeListeners();
      
      this._uncertaintyService.EmitWellDataChange.pipe(takeUntil(this.destroy$)).subscribe(data => {
        this.updateWellData();
      });
      
      // Hide page loader after initialization completes
      setTimeout(() => {
        
       loadingServiceHide('addwellbtn');
      }, 1000);
    } catch (error) {
      console.error('Error during page initialization:', error);
         loadingServiceHide('addwellbtn');
    
    }
    
  }

  subscribeToToolCodeFileChanges(){
    this._uncertaintyService.emitToolCodeFileChange.pipe(takeUntil(this.destroy$)).subscribe((data:boolean)=>{
      if(!data){
        this.uncertaintyForm.patchValue({
          ToolCodeFile: this._uncertaintyService.selectedToolCodeFile.Id,
        }, { emitEvent: false });
        this._uncertaintyService.refreshToolCodeSections();
         const defaultToolCodeName = this._uncertaintyService.toolCodeParams?.[0]?.ToolCodeName ?? null;
      this.uncertaintyForm.patchValue({
        ToolCodeName: defaultToolCodeName
      }, { emitEvent: false });
      }
    });
  }

  updateWellData() {
    // Check for well change first
    this.checkWellChange();
    
    this.uncertaintyForm = this.initSettingsForm();
    this.updateControlStates();
  }

  /**
   * Check if well changed and reload settings if needed
   */
  private checkWellChange(): void {
    const newWellId = this._internalUserCommonService.selectedWellDataForInternalUser?.Id;
    if (newWellId && this.currentWellId !== newWellId) {
      this.currentWellId = newWellId;
      if (this.userStateManager) {
        this.userStateManager.reload();
      }
    }
  }

  updatePlanData() {
    this._internalUserCommonService.isSurveyUpdated.pipe(takeUntil(this.destroy$)).subscribe(data => {
      this.updateControlStates();
    });
  }

  private updateControlStates() {
    const isDisabled =
      this._internalUserCommonService.selectedWellDataForInternalUser?.LockedBy?.toLowerCase() !=
      this._commonService.userInfo?.email?.toLowerCase();
    if (isDisabled) {
      this.uncertaintyForm.get('SigmaValue')?.disable({ emitEvent: false });
      this.uncertaintyForm.get('GTotal')?.disable({ emitEvent: false });
    } else {
      this.uncertaintyForm.get('SigmaValue')?.enable({ emitEvent: false });
      this.uncertaintyForm.get('GTotal')?.enable({ emitEvent: false });
    }
  }

  private initSettingsForm(): FormGroup {
    const data = this._internalUserCommonService.selectedWellDataForInternalUser;
    let initialToolCodeFileId: string | null = null;
    
    if (this._uncertaintyService.selectedToolCodeFile?.Id) {
      initialToolCodeFileId = this._uncertaintyService.selectedToolCodeFile.Id;
    } else if (this._uncertaintyService.toolCodeFiles?.length > 0) {
      initialToolCodeFileId = this._uncertaintyService.toolCodeFiles[0].Id;
    } 
    const form = this.fb.group({
      RigType: [data?.RigType ?? MxSRigType.Float],
      ToolFace: [data?.Toolface ?? MxSToolface.TFIndependent],
      SigmaValue: [data?.SigmaValue ? data.SigmaValue.toFixed(2) : '2.00'],
      GTotal: [data?.GTotal ? data.GTotal.toFixed(4) : '1.0000'],
      ToolCodeFile: [initialToolCodeFileId],
    });

    form.get('RigType')?.valueChanges.pipe(takeUntil(this.destroy$)).subscribe(value => {
      this._internalUserCommonService.selectedWellDataForInternalUser.RigType = value;
      this.userStateManager?.save();
    });

    form.get('ToolFace')?.valueChanges.pipe(takeUntil(this.destroy$)).subscribe(value => {
      this._internalUserCommonService.selectedWellDataForInternalUser.Toolface = value;
      this.userStateManager?.save();
    });

    form.get('SigmaValue')?.valueChanges.pipe(takeUntil(this.destroy$)).subscribe(value => {
      this._internalUserCommonService.selectedWellDataForInternalUser.SigmaValue = parseFloat(value);
      this.userStateManager?.save();
    });

    form.get('GTotal')?.valueChanges.pipe(takeUntil(this.destroy$)).subscribe(value => {
      this._internalUserCommonService.selectedWellDataForInternalUser.GTotal = parseFloat(value);
      this.userStateManager?.save();
    });

    form.get('ToolCodeFile')?.valueChanges.pipe(takeUntil(this.destroy$)).subscribe(value => {
      this.userStateManager?.save();
    });

    return form;
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  onChangeValue() {
    this._internalUserCommonService.updateEditedWellStatus();
  }

  onBlur(controlName: string): void {
    const control = this.uncertaintyForm.get(controlName);
    let value = parseFloat(control?.value);

    if (!isNaN(value)) {
      let decimals = 2;
      if (controlName === 'GTotal') {
        decimals = 4;
        if (value < 0.995 || value > 1.005) {
          value = 1.0;
        }
      } else if (controlName === 'SigmaValue') {
        decimals = 2;
      }
      control?.setValue(value.toFixed(decimals), { emitEvent: false });
      if (controlName === 'GTotal') {
        this._internalUserCommonService.selectedWellDataForInternalUser.GTotal = value;
      } else if (controlName === 'SigmaValue') {
        this._internalUserCommonService.selectedWellDataForInternalUser.SigmaValue = value;
      }
    }
  }


  public onToolCodeFileChange(toolCodeFileId: string): void {
    this._uncertaintyService.selectedToolCodeFile = this._uncertaintyService.toolCodeFiles.find(t => t.Id === toolCodeFileId) || null;
    this._uncertaintyService.toolCodeParams = this._uncertaintyService.toolcodeParamMap[toolCodeFileId] || [];
    this.setupToolCodeSections();
    this._uncertaintyService.emitToolCodeFileChange.emit(true);
  }

  public getToolCodeParams(toolCodeId: string): void {
    this._communicationService.getToolCodeParmsById(toolCodeId).subscribe({
      next: data => {
        this._uncertaintyService.selectedToolCodeParam = data[0];
        this._uncertaintyService.toolCodeParams = data;
      },
      error: err => {
        console.error('Error fetching tool code parameters:', err);
        this._notification.error('Error', 'Failed to fetch tool code parameters');
      },
    });
  }

  getBackgroundColor(variable: string, section: OdisseusToolCodeSection): string {
    if (variable === 'StartDepth') {
      return section.IsStartDepthValid ? 'transparent' : 'red';
    } else if (variable === 'EndDepth') {
      return section.IsEndDepthValid ? 'transparent' : 'red';
    } else {
      return 'transparent';
    }
  }

  // Mimics WPF ToolCodeSections getter - calls validation automatically
  get validatedToolCodeSections(): OdisseusToolCodeSection[] {
    // Check for well change before accessing data
    this.checkWellChange();
    
    if (this._uncertaintyService.toolcodeSection?.length > 0) {
      this.validateToolCodeSections();
      
      let sections = [...this._uncertaintyService.toolcodeSection];
      if (this.currentSortColumn && this.currentSortOrder) {
        sections = this.sortSections(sections, this.currentSortColumn, this.currentSortOrder);
      } else {
        sections.sort((x, y) => {
          if (x.StartDepth > y.StartDepth) {
            return 1;
          }
          if (x.StartDepth < y.StartDepth) {
            return -1;
          }
          return 0;
        });
      }
      return sections;
    }
    return this._uncertaintyService.toolcodeSection || [];
  }

  private validateToolCodeSections(): void {
    if (!this._internalUserCommonService.selectedWellDataForInternalUser.OdisseusToolCodeSections || this._internalUserCommonService.selectedWellDataForInternalUser.OdisseusToolCodeSections.length === 0) {
      return;
    }

    // First validate individual depth relationships
    for (const section of this._internalUserCommonService.selectedWellDataForInternalUser.OdisseusToolCodeSections) {
      this.compareToolCodesDepth(section);
    }

    // Then check for overlaps between sections
    this.isToolCodeSectionsOverlap();
  }

  private compareToolCodesDepth(toolCodeSection: any): boolean {
    const startDepth = parseFloat(this.getPrecisionDepth(toolCodeSection.StartDepth));
    const endDepth = parseFloat(this.getPrecisionDepth(toolCodeSection.EndDepth));

    if (endDepth > startDepth) {
      toolCodeSection.IsStartDepthValid = true;
      toolCodeSection.IsEndDepthValid = true;
      return true;
    }
    toolCodeSection.IsStartDepthValid = false;
    toolCodeSection.IsEndDepthValid = false;
    return false;
  }

    private isToolCodeSectionsOverlap(): void {
    if (!this._internalUserCommonService.selectedWellDataForInternalUser.OdisseusToolCodeSections || this._internalUserCommonService.selectedWellDataForInternalUser.OdisseusToolCodeSections.length === 0) {
      return;
    }

    // Filter out deleted sections
    const toolCodeSections = this._internalUserCommonService.selectedWellDataForInternalUser.OdisseusToolCodeSections
    
    // First, reset all validity flags to true (assume no overlaps initially)
    for (const section of toolCodeSections) {
      // Only reset if individual depth validation passed
      if (parseFloat(this.getPrecisionDepth(section.EndDepth)) > parseFloat(this.getPrecisionDepth(section.StartDepth))) {
        section.IsStartDepthValid = true;
        section.IsEndDepthValid = true;
      }
    }
    
    // Sort by StartDepth
    toolCodeSections.sort((x, y) => {
      if (x.StartDepth > y.StartDepth) {
        return 1;
      }
      if (x.StartDepth < y.StartDepth) {
        return -1;
      }
      return 0;
    });

    // Check for overlaps between ALL pairs, not just adjacent ones
    for (let i = 0; i < toolCodeSections.length; i++) {
      const currentSection = toolCodeSections[i];
      const currentStart = parseFloat(this.getPrecisionDepth(currentSection.StartDepth));
      const currentEnd = parseFloat(this.getPrecisionDepth(currentSection.EndDepth));

      for (let j = i + 1; j < toolCodeSections.length; j++) {
        const otherSection = toolCodeSections[j];
        const otherStart = parseFloat(this.getPrecisionDepth(otherSection.StartDepth));
        const otherEnd = parseFloat(this.getPrecisionDepth(otherSection.EndDepth));

        // Check if sections overlap: (start1 < end2) && (start2 < end1)
        const overlaps = (currentStart < otherEnd) && (otherStart < currentEnd);
        
        if (overlaps) {
          // Overlap detected - mark both sections as invalid
          currentSection.IsStartDepthValid = false;
          currentSection.IsEndDepthValid = false;
          otherSection.IsStartDepthValid = false;
          otherSection.IsEndDepthValid = false;
        }
      }
    }
  }

  private getPrecisionDepth(depth: number): string {
    // This mimics the C# precision logic - convert to string with 2 decimal places
    return Number(depth).toFixed(2);
  }

  // Mimics WPF OnToolCodeSectionsPropertyChanged event handler
  private setupPropertyChangeListeners(): void {
    // Subscribe to properties component changes that affect depth values
    this._internalUserCommonService.selectedSectionSubject.pipe(takeUntil(this.destroy$)).subscribe(data => {
      if (data?.selectedSection) {
        // When depth properties change, trigger validation like WPF does
        this.validateToolCodeSections();
        this.setupToolCodeSections();
      }
    });
  }

  // Method to select the last section by default (like WPF)
  private selectLastSectionByDefault(): void {
    const sections = this.validatedToolCodeSections;
    if (sections && sections.length > 0) {
      const lastSection = sections[sections.length - 1];
      
      // Update the selection in the service
      this._uncertaintyService.selectedSection = lastSection;
      
      // Notify properties component
      this._uncertaintyService.selectedToolcodeSection$.next(lastSection);
    }
  }

  addToolCodeSection() {
    if (this._internalUserCommonService.selectedWellDataForInternalUser) {
      const toolCodeSection = this.createEmptyDefaultOdisseusToolCodeSection();
      toolCodeSection.CreatedTime = new Date();
      toolCodeSection.OdisseusToolCodeParams = this._uncertaintyService.selectedToolCodeParam;
      toolCodeSection.OdisseusToolCodeParamsId = this._uncertaintyService.selectedToolCodeParam.Id;
      toolCodeSection.ToolCodeName = this._uncertaintyService.selectedToolCodeParam.ToolCodeName;
      this.setupToolCodeSections();
    }
    this.selectLastSectionByDefault();
    this.onChangeValue();
  }

  private createEmptyDefaultOdisseusToolCodeSection(): OdisseusToolCodeSection {
    const toolCodeSection: OdisseusToolCodeSection = {
      WellId: this._internalUserCommonService.selectedWellDataForInternalUser?.Id || '',
      OdisseusToolCodeParams: null,
      IsStartDepthValid: false,
      IsEndDepthValid: false,
      ToolCodeName: '',
      OdisseusToolCodeParamsId: '',
      Well: new Well(),
      StartDepth: 0.0,
      EndDepth: MxSConstant.MaximumDepth,
      ShowEnd: true,
      Customer: '',
      IsEndDepthEnabled: true,  // Matches WPF: IsEndDepthEnabled = true
      Id: uuidv4(),
      CreatedBy: this._commonService.userInfo.email.toLowerCase(),
      CreatedTime: new Date(),
      LastEditedBy: this._commonService.userInfo.email.toLowerCase(),
      LastEditedTime: new Date(),
    };
    toolCodeSection.Customer = this.GenerateSectionName(
      MxSConstant.NewOdisseusToolCodeSectionPrefix
    );
    this._internalUserCommonService.selectedWellDataForInternalUser.OdisseusToolCodeSections.push(toolCodeSection);
    return toolCodeSection;
  }

  deleteToolCodeSection(): void {
    const selectedId = this._uncertaintyService.selectedSection?.Id;
    if (!selectedId) {
      console.warn('No section selected for deletion.');
      return;
    }
    this.getUserConfirmStatus(
      'Delete Section',
      'Yes',
      'No',
      'Are you sure you want to delete the ToolCodeSection?'
    ).subscribe((confirmStatus: boolean) => {
      if (confirmStatus) {
        this._uncertaintyService.toolcodeSection =
          this._uncertaintyService.toolcodeSection.filter(
            (section: any) => section.Id !== selectedId
          );
        if (this._internalUserCommonService.selectedWellDataForInternalUser?.OdisseusToolCodeSections) {
          this._internalUserCommonService.selectedWellDataForInternalUser.OdisseusToolCodeSections =
            this._internalUserCommonService.selectedWellDataForInternalUser.OdisseusToolCodeSections.filter(
              section => section.Id !== selectedId
            );
        }
        this._uncertaintyService.selectedSection = null;
        this.setupToolCodeSections();
        this.onChangeValue();
        this._uncertaintyService.emitToolCodeFileChange.emit(true);
      }
    });
  }

  public getUserConfirmStatus(
    title: string,
    okText: string,
    cancelText: string,
    content: string
  ): Observable<boolean> {
    let confirmStatus: boolean = false;
    return this._modalService
      .confirm({
        nzTitle: title,
        nzContent: content,
        nzOkText: okText,
        nzCancelText: cancelText,
        nzClassName: 'confirm-popup',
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

  public GenerateSectionName(prefix: string): string {
    let fullname: string;
    let found: boolean = false;
    let index: number = 1;
    do {
      fullname = `${prefix} ${index}`;
      // Match WPF logic: check for same name AND not deleted state
      const wp = this._internalUserCommonService.selectedWellDataForInternalUser.OdisseusToolCodeSections.find(x => 
        x.Customer === fullname && !x.IsDeleted && x.State !== 'Deleted'
      );
      found = wp !== undefined;
      index++;
    } while (found);
    const result: string = !found ? fullname : '';
    return result;
  }

  private setupToolCodeSections() {
    if (this._internalUserCommonService.selectedWellDataForInternalUser) {
      this._uncertaintyService.refreshToolCodeSections();
    }
  }


  //RightMenu and onSelectRow refactor code//
  menuPosition = { x: 0, y: 0 };

  AddMenu = false;

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent) {
    const targetElement = event.target as HTMLElement;
    if (!targetElement.closest('nz-table')) {
      this.hideAllMenu();
    }
  }

  onRightClick(
    event: MouseEvent,
    rowData: any,
    rowIndex: number,
    selectedVariable: string,
    tableData: any
  ) {
    const targetElement = event.target as HTMLElement;
    if (targetElement.closest('nz-table')) {
      event.preventDefault();
      event.stopPropagation();
      if (
        this._uncertaintyService[selectedVariable] &&
        this._uncertaintyService[selectedVariable].length <= 1 &&
        rowData
      ) {
        this.contextMenuService.selectRow(event, rowData, rowIndex, tableData);
        this._uncertaintyService[selectedVariable] =
          this.contextMenuService.getSelectedData();
      }

      this.contextMenuService.openMenu(event);
      this.AddMenu = this.contextMenuService.showMenu;
      this.menuPosition = this.contextMenuService.menuPosition;
    }
  }

  hideAllMenu() {
    this.contextMenuService.closeMenu();
    this.AddMenu = false;
  }

  onSelectRow(
    event: MouseEvent,
    rowData: any,
    rowIndex: number,
    selectedVariable: string,
    tableData: any
  ) {
    this.AddMenu = false;
    this.contextMenuService.selectRow(event, rowData, rowIndex, tableData);
    this._uncertaintyService[selectedVariable] = rowData;
    this._uncertaintyService.selectedToolcodeSection$.next(rowData);
  }

  clearSelection(selectedVariable: string): void {
    this._uncertaintyService[selectedVariable] = [];
  }

  isSelected(rowData: any, selectedVariable: string): boolean {
    return this._uncertaintyService[selectedVariable]?.Id == rowData?.Id;
  }

  onSortChange(column: string, order: string | null): void {
    // Check for well change before applying sort
    this.checkWellChange();
    
    if (column !== 'Name') this.sortName = null;
    if (column !== 'StartDepth') this.sortStartDepth = null;
    if (column !== 'EndDepth') this.sortEndDepth = null;
    if (column !== 'ToolCode') this.sortToolCode = null;

    this.currentSortColumn = order ? column : null;
    this.currentSortOrder = order;
    
    // Save state after sort changes
    this.userStateManager?.save();
  }

  private sortSections(sections: OdisseusToolCodeSection[], column: string, order: string): OdisseusToolCodeSection[] {
    return sections.sort((a, b) => {
      let compareA: any;
      let compareB: any;

      switch (column) {
        case 'Name':
          compareA = (a.Customer || '').toLowerCase();
          compareB = (b.Customer || '').toLowerCase();
          break;
        case 'StartDepth':
          compareA = a.StartDepth;
          compareB = b.StartDepth;
          break;
        case 'EndDepth':
          compareA = a.EndDepth;
          compareB = b.EndDepth;
          break;
        case 'ToolCode':
          compareA = (a.ToolCodeName || '').toLowerCase();
          compareB = (b.ToolCodeName || '').toLowerCase();
          break;
        default:
          return 0;
      }

      if (compareA < compareB) {
        return order === 'ascend' ? -1 : 1;
      }
      if (compareA > compareB) {
        return order === 'ascend' ? 1 : -1;
      }
      return 0;
    });
  }

  //RightMenu and onSelectRow refactor code//
}
