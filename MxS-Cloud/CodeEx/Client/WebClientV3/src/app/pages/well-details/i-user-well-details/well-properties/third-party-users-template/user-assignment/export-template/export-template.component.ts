import { AfterViewInit, Component, Input, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { CommunicationService } from 'src/app/services/communication.service';
import { MxSTemplateType } from 'src/app/enums/MxSTemplateType';
import { ResultObject } from 'src/app/models/ResultObject';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { TemplateDisplayInformation } from 'src/app/models/TemplateDisplayInformation';
import { TemplateWellInformation } from 'src/app/models/TemplateWellInformation';
import { CommonModule } from '@angular/common';
import { NzTableComponent, NzTableModule } from 'ng-zorro-antd/table';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { MxSROCOptions } from 'src/app/enums/MxSROCOptions';
import { DateFormatPipe } from 'src/app/pipes/date-time-format.pipe';
import { EnumKeyValueListPipe } from 'src/app/pipes/enum-key-value.pipe';
import { AlphabeticalSortPipe } from 'src/app/pipes/aplabatic-sort.pipe';
import { NzTransferModule } from 'ng-zorro-antd/transfer';
import { Subject, takeUntil } from 'rxjs';

const EMPTY_GUID = '00000000-0000-0000-0000-000000000000';

@Component({
  selector: 'app-export-template',
  standalone: true,
  imports: [CommonModule, NzTableModule, FormsModule, NzFormModule, NzSelectModule, NzInputModule, NzIconModule, NzButtonModule, ReactiveFormsModule,
    NzCheckboxModule, DateFormatPipe, EnumKeyValueListPipe, AlphabeticalSortPipe, NzTransferModule],
  templateUrl: './export-template.component.html',
  styleUrls: ['./export-template.component.less']
})

export class ExportTemplateComponent implements OnInit, AfterViewInit, OnDestroy {

  // when true, reads/writes the IFS-specific export template fields on the well instead of the regular ones
  @Input() isIfsMode: boolean = false;

  @ViewChild('virtualTable', { static: false }) nzTableComponent?: NzTableComponent<any>;
  private destroy$ = new Subject<boolean>();

  public selectedTemplateId: string = '';
  selectedTemplate: string = 'All Wells';
  displayTemplates: string[] = ['All Wells', 'Wells pinned to my dashboard', 'Wells not pinned to my dashboard'];
  public rocOptionList = MxSROCOptions;
  public selectedRocOptions: MxSROCOptions = MxSROCOptions.All;
  public indexNumbers: Map<string, number> = new Map<string, number>()
  public searchText: any;
  public filteredExportTempDisplayInfo: Array<TemplateDisplayInformation> = new Array<TemplateDisplayInformation>()
  public filteredExportData: TemplateDisplayInformation[] = [];

  constructor(
    private _communicationService: CommunicationService,
    public _internalUserCommonService: InternalUserCommonService
  ) { }

  ngOnInit(): void {

    this.defaultSelectedExportTemplateData()
    let templateTypeForExport = MxSTemplateType.Export;
    this._communicationService.getTemplateWellInformation(templateTypeForExport).subscribe((data: ResultObject) => {
      this._internalUserCommonService.exportTemplateWellInformation = data.Data;
    })
    this._communicationService.getTemplateDisplayInformation(templateTypeForExport).subscribe({
      next: (data: ResultObject) => {
        this._internalUserCommonService.exportTemplateDisplayInformation = data.Data;
        this.filteredExportTempDisplayInfo = data.Data;
      },
      error: () => {
        // Fallback to cached data if API fails
        this._internalUserCommonService.exportTemplateDisplayInformation = this._internalUserCommonService.exportTemplateArr;
        this.filteredExportTempDisplayInfo = this._internalUserCommonService.exportTemplateArr;
      }
    })

    this.selectedTemplateId = this.isIfsMode
      ? this._internalUserCommonService.selectedWellDataForInternalUser.IFSExportTemplateId
      : this._internalUserCommonService.selectedWellDataForInternalUser.ExportTemplateId
  }

  public onChangeSelectedExportTemplate(templateDisplayInformation: TemplateDisplayInformation, index: number, event: boolean) {
    this._internalUserCommonService.exportTemplateDisplayInformation.forEach((template, i) => {
      template.isTemplateNameChecked = (i === index);
    });
    this._internalUserCommonService.disabledAssignExportTemplateBtn = !event;
    if (templateDisplayInformation.isTemplateNameChecked) {
      this._internalUserCommonService.emitSelectedExportTemplateData.emit(templateDisplayInformation);
    }

    this.selectedTemplateId = templateDisplayInformation.Id
  }

  defaultSelectedExportTemplateData() {
    const well = this._internalUserCommonService.selectedWellDataForInternalUser;
    this._internalUserCommonService.selectedExportTemplateData.Id = this.isIfsMode ? well.IFSExportTemplateId : well.ExportTemplateId;
    this._internalUserCommonService.selectedExportTemplateData.ROC = well.ROC;
    this._internalUserCommonService.selectedExportTemplateData.TemplateName = this.isIfsMode ? well.IFSExportTemplateName : well.ExportTemplateName;
  }

  get currentExportTemplateName(): string {
    const well = this._internalUserCommonService.selectedWellDataForInternalUser;
    const name = this.isIfsMode ? well?.IFSExportTemplateName : well?.ExportTemplateName;
    return name || 'None';
  }

  getIndexNumber(index: number, name: string) {
    if (this.indexNumbers.has(name)) {
      this.indexNumbers.set(name, this.indexNumbers.get(name) + 1)
    }
    else {
      this.indexNumbers.set(name, 1)
    }
    return this.indexNumbers.get(name);
  }

  public selectedtemplateData: TemplateDisplayInformation[] = [];
  public lastSelectedRow: number | null = null;

  public isSelected(rowData: any): boolean {
    return this._internalUserCommonService.selectedExportTemplateData?.Id === rowData?.Id;
  }

  // public onSelectRow(event: MouseEvent, rowData: any, rowIndex: number): void {
  //   if (!(event.ctrlKey || event.shiftKey)) {
  //     this.clearSelection();
  //   }
  //   this.clearSelection();
  //   this.selectedtemplateData.push(rowData);
  //   this.lastSelectedRow = rowIndex;
  //   this._internalUserCommonService.selectedExportTemplateData = rowData;
  // }

  public onSelectRow(event: MouseEvent, templateDisplayInformation: TemplateDisplayInformation, index: number): void {
    this.clearSelection();
    this.selectedTemplateId = templateDisplayInformation.Id; // Set selected template ID
    this._internalUserCommonService.emitSelectedExportTemplateData.emit(templateDisplayInformation); // Emit selected data
    this.selectedtemplateData.push(templateDisplayInformation);
    this.lastSelectedRow = index;
  }


  public clearSelection(): void {
    this.selectedtemplateData = [];
    this.lastSelectedRow = null;
  }

  public onChangeExportDisplayTemp() {
    let exportFilteredData: TemplateDisplayInformation[] = [...this.filteredExportTempDisplayInfo];
    if (this.selectedTemplate === 'Wells pinned to my dashboard') {
      exportFilteredData = exportFilteredData.filter(template =>
        this._internalUserCommonService.internalWellListArr.some(
          well => well.ExportTemplateId === template.Id && well.isAddToDashboardBtnDisable
        )
      );
    } else if (this.selectedTemplate === 'Wells not pinned to my dashboard') {
      exportFilteredData = exportFilteredData.filter(template =>
        this._internalUserCommonService.internalWellListArr.every(
          well => well.ExportTemplateId !== template.Id || !well.isAddToDashboardBtnDisable
        )
      );
    }
    this.filteredExportData = this.applyRocFilter(exportFilteredData);
    this._internalUserCommonService.exportTemplateDisplayInformation = this.filterBySearchText(this.filteredExportData);
  }

  public getRocLabel(value: number): string {
    const label = MxSROCOptions[value];
    return label;
  }

  onChangeExportROC() {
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

  public search(): void {
    // this._internalUserCommonService.exportTemplateDisplayInformation = [...this.filteredExportTempDisplayInfo];
    // this._internalUserCommonService.exportTemplateDisplayInformation = this.filterBySearchText(this._internalUserCommonService.exportTemplateDisplayInformation);
    let filteredData: TemplateDisplayInformation[] = this.filteredExportTempDisplayInfo;

    if (this.selectedTemplate === 'All Wells') {
      filteredData = [...filteredData];
    } else if (this.selectedTemplate === 'Wells pinned to my dashboard') {
      filteredData = filteredData.filter(template =>
        this._internalUserCommonService.internalWellListArr.some(
          well => well.ExportTemplateId === template.Id && well.isAddToDashboardBtnDisable
        )
      );
    } else if (this.selectedTemplate === 'Wells not pinned to my dashboard') {
      filteredData = filteredData.filter(template =>
        this._internalUserCommonService.internalWellListArr.every(
          well => well.ExportTemplateId !== template.Id || !well.isAddToDashboardBtnDisable
        )
      );
    }
    filteredData = this.applyRocFilter(filteredData);
    this._internalUserCommonService.exportTemplateDisplayInformation = this.filterBySearchText(filteredData);
  }

  public filterBySearchText(wellList: any[]): any[] {
    const lowerCaseSearchQuery = this.searchText?.trim().toLowerCase();
    if (lowerCaseSearchQuery) {
      return wellList.filter((well) => well.TemplateName?.toLowerCase().includes(lowerCaseSearchQuery));
    }
    return wellList;
  }

  get filteredTemplateWellInformation() {
    // GUIDs from the template list and the well information can differ in casing, so compare case-insensitively
    const selectedId = this.selectedTemplateId?.toLowerCase();
    if (!selectedId || selectedId === EMPTY_GUID) {
      return [];
    }
    if (this.isIfsMode) {
      // IFS template assignments aren't returned by the well-information endpoint, so derive them from the loaded well list
      return this._internalUserCommonService.internalWellListArr
        .filter((well) => well.IFSExportTemplateId?.toLowerCase() === selectedId)
        .map((well) => {
          const info = new TemplateWellInformation();
          info.WellId = well.Id;
          info.WellName = well.Name;
          info.LockedBy = well.LockedBy;
          info.ExportTemplateId = well.IFSExportTemplateId;
          return info;
        });
    }
    return this._internalUserCommonService.exportTemplateWellInformation.filter(
      (item) => item.ExportTemplateId?.toLowerCase() === selectedId
    );
  }

  public onPaste(event: ClipboardEvent): void {
    const pastedText = event.clipboardData?.getData('text');
    this.searchText = pastedText;
    this.search();
    event.preventDefault();
  }

  trackByIndex(_: number, data: any): number {
    return data.index;
  }

  ngAfterViewInit(): void {
    this.nzTableComponent?.cdkVirtualScrollViewport?.scrolledIndexChange
      .pipe(takeUntil(this.destroy$))
      .subscribe((data: number) => {
        console.log('scroll index to', data);
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next(true);
    this.destroy$.complete();
  }
}
