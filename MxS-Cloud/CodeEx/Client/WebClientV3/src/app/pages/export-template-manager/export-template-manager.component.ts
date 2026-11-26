import { AfterViewInit, Component, ElementRef, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { NzModalService } from 'ng-zorro-antd/modal';
import { CommunicationService } from 'src/app/services/communication.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzTableComponent, NzTableModule } from 'ng-zorro-antd/table';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzFormModule } from 'ng-zorro-antd/form';
import { Subject, takeUntil } from 'rxjs';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { MxSROCOptions } from 'src/app/enums/MxSROCOptions';
import { EnumKeyValueListPipe } from "../../pipes/enum-key-value.pipe";
import { NewTemplateComponent } from './new-template/new-template.component';
import { TemplateDisplayInformation } from 'src/app/models/TemplateDisplayInformation';
import { AlphabeticalSortPipe } from "../../pipes/aplabatic-sort.pipe";
import { MxSTemplateType } from 'src/app/enums/MxSTemplateType';
import { ResultObject } from 'src/app/models/ResultObject';
import { ExportTemplateService } from 'src/app/services/export-template.service';
import { NzUploadModule } from 'ng-zorro-antd/upload';

@Component({
  selector: 'app-export-template-manager',
  standalone: true,
  imports: [CommonModule, FormsModule, NzButtonModule, NzModalModule, NzTableModule, NzTabsModule, NzInputModule, NzSelectModule, NzCheckboxModule,
    NzFormModule, NzIconModule, EnumKeyValueListPipe, NewTemplateComponent, AlphabeticalSortPipe, NzUploadModule],
  templateUrl: './export-template-manager.component.html',
  styleUrl: './export-template-manager.component.less'
})
export class ExportTemplateManagerComponent implements OnInit, AfterViewInit, OnDestroy {

  @ViewChild('virtualTable', { static: false }) nzTableComponent?: NzTableComponent<any>;
  @ViewChild('fileInput', { static: false }) fileInput!: ElementRef<HTMLInputElement>;
  @ViewChild(NewTemplateComponent) newTemplateComponent!: NewTemplateComponent;

  // Template validation constants - matching WPF
  private readonly ALPHANUMERIC_PATTERN = /^[A-Za-z_0-9]+$/;
  private readonly TEMPLATE_NAME_VALIDATION_MESSAGE = 'Only Alphanumeric characters are allowed.';
  private readonly TEMPLATE_NAME_EMPTY_VALIDATION_MESSAGE = 'Template name cannot be empty.';

  private destroy$ = new Subject<boolean>();
  public selectedServerTemplate: TemplateDisplayInformation | null = null;
  public displayFilterOptions = ['Wells not pinned to my dashboard', 'All Wells', 'Wells pinned to my dashboard'];
  public selectedDisplayFilter: string = 'All Wells';
  public selectedTemplateId: string = '';
  public searchText: any;
  public rocOptionList = MxSROCOptions;
  public selectedRocOptions: MxSROCOptions = MxSROCOptions.All;
  public selectedTabIndex = 0;
  public filteredExportTempDisplayInfo: Array<TemplateDisplayInformation> = new Array<TemplateDisplayInformation>();
  public filteredExportData: TemplateDisplayInformation[] = [];
  public selectedtemplateData: TemplateDisplayInformation[] = [];
  public lastSelectedRow: number | null = null;

  constructor(
    private communicationService: CommunicationService,
    public internalUserCommonService: InternalUserCommonService,
    private modal: NzModalService,
    public exportTemplateService: ExportTemplateService
  ) { }

  ngOnInit(): void {
    let templateTypeForExport = MxSTemplateType.Export;
    this.filteredExportTempDisplayInfo = this.internalUserCommonService.exportTemplateArr;
    this.exportTemplateService.getExportTemplateData();

    this.communicationService.getTemplateWellInformation(templateTypeForExport).subscribe((data: ResultObject) => {
      this.internalUserCommonService.exportTemplateWellInformation = data.Data;

      this.exportTemplateService.templateSaved$
        .pipe(takeUntil(this.destroy$))
        .subscribe(() => {
          this.selectedServerTemplate = null;
        });
    });
  }

  get filteredTemplateWellInformation() {
    return this.internalUserCommonService.exportTemplateWellInformation.filter(
      (item) => item.ExportTemplateId === this.selectedTemplateId
    );
  }

  isSaveDisabled(): boolean {
    return !this.newTemplateComponent?.isReadyToSave;
  }

  selectServerTemplate(template: TemplateDisplayInformation): void {
    this.selectedServerTemplate = template;
  }

  public onSelectRow(event: MouseEvent, templateDisplayInformation: TemplateDisplayInformation, index: number): void {
    this.clearSelection();
    this.selectedTemplateId = templateDisplayInformation.Id;
    this.internalUserCommonService.emitSelectedExportTemplateData.emit(templateDisplayInformation);
    this.selectedtemplateData.push(templateDisplayInformation);
    this.lastSelectedRow = index;
  }

  public clearSelection(): void {
    this.selectedtemplateData = [];
    this.lastSelectedRow = null;
  }

  deleteServerTemplate(): void {
    if (!this.selectedServerTemplate) return;
    this.modal.confirm({
      nzTitle: 'Confirm Delete',
      nzContent: `Are you sure you want to delete ${this.selectedServerTemplate.TemplateName}?`,
      nzOnOk: () => {
        const deletedId = this.selectedServerTemplate.Id;
        this.communicationService.deleteServerTemplate(deletedId).subscribe({
          next: (response: ResultObject) => {
            if (!response || response.Success === false) {
              this.showDeleteFailedModal(response?._messages?.join(' '));
              return;
            }
            this.internalUserCommonService.exportTemplateArr = this.internalUserCommonService.exportTemplateArr.filter(
              item => item.Id !== deletedId
            );
            this.internalUserCommonService.selectedDisplayTemplateinformation = this.internalUserCommonService.selectedDisplayTemplateinformation.filter(
              item => item.Id !== deletedId
            );
            
            // Reset selected template if the deleted one was selected
            const remainingTemplates = this.internalUserCommonService.selectedDisplayTemplateinformation;
            
            if (this.internalUserCommonService.selectedImportTemplate === deletedId) {
              this.internalUserCommonService.selectedImportTemplate = remainingTemplates.length > 0 ? remainingTemplates[0].Id : null;
              if (this.internalUserCommonService.selectedImportTemplate) {
                this.internalUserCommonService.GetExportImportTemplateFromUI();
                this.internalUserCommonService.getCorrectedSurveysHeaders();
              }
            }
            
            if (this.internalUserCommonService.selectedExportTemplate === deletedId) {
              this.internalUserCommonService.selectedExportTemplate = remainingTemplates.length > 0 ? remainingTemplates[0].Id : null;
            }
            
            this.selectedServerTemplate = null;
            this.exportTemplateService.getExportTemplateData();
          },
          error: (error) => {
            console.error('Delete failed', error);
            this.showDeleteFailedModal();
          }
        });
      }
    });
  }

  private showDeleteFailedModal(message?: string): void {
    const content = (message || 'Failed to delete the template.').replace(/\n/g, '<br>');
    this.modal.error({
      nzTitle: 'Unable to Delete Template',
      nzContent: content,
    });
  }

  openNewTemplateModal(): void {
    this.exportTemplateService.showNewTemplateModal();
  }

  trackByIndex(_: number, data: any): number {
    return data.index;
  }

  ngAfterViewInit(): void {
    this.nzTableComponent?.cdkVirtualScrollViewport?.scrolledIndexChange
      .pipe(takeUntil(this.destroy$))
      .subscribe((data: number) => {
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next(true);
    this.destroy$.complete();
  }

  public onChangeExportDisplayTemp(): void {
    let exportFilteredData = this.filterByDashboardStatus([...this.filteredExportTempDisplayInfo]);
    this.exportTemplateService.sortTemplatesByName(exportFilteredData);
    this.filteredExportData = this.applyRocFilter(exportFilteredData);
    this.internalUserCommonService.exportTemplateDisplayInformation = this.filterBySearchText(this.filteredExportData);
  }

  public getRocLabel(value: number): string {
    const label = MxSROCOptions[value];
    return label;
  }

  onChangeExportROC(): void {
    this.filteredExportData = this.applyRocFilter(this.filteredExportTempDisplayInfo);
    this.onChangeExportDisplayTemp();
  }

  private applyRocFilter(data: TemplateDisplayInformation[]): TemplateDisplayInformation[] {
    if (this.selectedRocOptions === -1) {
      return [...data];
    } else {
      return data.filter(template => template.ROC.toString() === this.getRocLabel(this.selectedRocOptions));
    }
  }

  public filterBySearchText(wellList: any[]): any[] {
    const lowerCaseSearchQuery = this.searchText?.trim().toLowerCase();
    if (lowerCaseSearchQuery) {
      return wellList.filter((well) => well.TemplateName?.toLowerCase().includes(lowerCaseSearchQuery));
    }
    return wellList;
  }

  public onPaste(event: ClipboardEvent): void {
    const pastedText = event.clipboardData?.getData('text');
    this.searchText = pastedText;
    this.onServerSearchChange();
    event.preventDefault();
  }

  public onServerSearchChange(): void {
   
    this.filteredExportTempDisplayInfo = this.internalUserCommonService.exportTemplateArr;
    let filteredData = this.filterByDashboardStatus([...this.filteredExportTempDisplayInfo]);
    this.exportTemplateService.sortTemplatesByName(filteredData);
    filteredData = this.applyRocFilter(filteredData);
    this.internalUserCommonService.exportTemplateDisplayInformation = this.filterBySearchText(filteredData);
  }

  importTemplate(): void {
    this.fileInput.nativeElement.click();
  }

  private filterByDashboardStatus(data: TemplateDisplayInformation[]): TemplateDisplayInformation[] {
    switch (this.selectedDisplayFilter) {
      case 'Wells pinned to my dashboard':
        return data.filter(template =>
          this.internalUserCommonService.internalWellListArr.some(
            well => well.ExportTemplateId === template.Id && well.isAddToDashboardBtnDisable
          )
        );
      case 'Wells not pinned to my dashboard':
        return data.filter(template =>
          this.internalUserCommonService.internalWellListArr.every(
            well => well.ExportTemplateId !== template.Id || !well.isAddToDashboardBtnDisable
          )
        );
      default:
        return data;
    }
  }

  submitData() {
    const payload = this.exportTemplateService.buildTemplatePayload();
    const templateName = payload.TemplateName?.trim();
    const validationResult = this.isValidTemplateName(templateName);
    if (!validationResult.isValid) {
      this.modal.warning({
        nzTitle: 'Template name is not valid',
        nzContent: validationResult.errorMessage,
        nzOkText: 'OK',
        nzWidth: 600
      });
      return;
    }
    const existingTemplate = this.internalUserCommonService.exportTemplateDisplayInformation
      .find(t => t.TemplateName?.toLowerCase() === templateName?.toLowerCase());

    if (existingTemplate) {
      if (existingTemplate.IsDefault) {
        const warnRef: any = this.modal.warning({
          nzTitle: 'Default template',
          nzContent: 'The template name is same as default template name. Please change the template name and try again.',
          nzOkText: 'OK',
          nzWidth: 600
        });

        // When the warning modal is closed (user clicks OK), close the new-template modal as well
        try {
          warnRef.afterClose?.subscribe(() => {
            this.exportTemplateService.onCloseNewTemplateModal();
          });
        } catch { /* ignore if subscription not available */ }

        this.exportTemplateService.newTemplateForm.get('TemplateName')?.reset();
        return;
      }

      this.modal.confirm({
        nzTitle: 'Template already exists',
        nzContent: `A template name "${templateName}" already exists. Do you want to overwrite it?`,
        nzOkText: 'Yes',
        nzCancelText: 'No',
        nzOnOk: () => this.exportTemplateService.submitonNewTemplateData(),
        nzOnCancel: () => this.exportTemplateService.newTemplateForm.get('TemplateName')?.reset()
      });
    } else {
      this.exportTemplateService.submitonNewTemplateData()
    }
  }

  submitImportData() {
    this.modal.warning({
      nzTitle: 'MaxSurvey',
      nzContent: 'The template name already exits. Please rename the file and try again?',
    });
  }

  onResetTemplate(): void {
    this.exportTemplateService.onResetNewTemplateData();
    if (this.newTemplateComponent) {
      this.newTemplateComponent.isIfsTemplate = false;
      this.newTemplateComponent.refreshTransferList();
    }
  }

  public handleFileUpload(event: Event): void {
    const file = (event.target as HTMLInputElement).files?.[0];
    if (!file) return;
    const reader = new FileReader();
    reader.onload = () => {
      try {
        let fileNameWithoutExt = file.name.replace(/\.[^/.]+$/, "");
        fileNameWithoutExt = fileNameWithoutExt.replace(/\s*\(\d+\)$/, "");
        const exists = this.internalUserCommonService.exportTemplateDisplayInformation
          .some(t => t.TemplateName?.toLowerCase() === fileNameWithoutExt.toLowerCase());

        if (exists) {
          this.submitImportData();
        } else {
          const parsedData = this.exportTemplateService.parseTemplateFile(reader.result as string);
          this.exportTemplateService.processImportedTemplate(parsedData, fileNameWithoutExt);
        }
      } catch (err) {
        console.error('Import failed:', err);
      }
    };
    reader.readAsText(file);
  }

  private isValidTemplateName(filename: string | null | undefined): { isValid: boolean; errorMessage: string } {
    let errorMessage = '';

    if (!filename || filename.trim() === '') {
      errorMessage = this.TEMPLATE_NAME_EMPTY_VALIDATION_MESSAGE;
      return { isValid: false, errorMessage };
    }

    if (!this.ALPHANUMERIC_PATTERN.test(filename)) {
      errorMessage = this.TEMPLATE_NAME_VALIDATION_MESSAGE;
      return { isValid: false, errorMessage };
    }

    return { isValid: true, errorMessage: '' };
  }
}
