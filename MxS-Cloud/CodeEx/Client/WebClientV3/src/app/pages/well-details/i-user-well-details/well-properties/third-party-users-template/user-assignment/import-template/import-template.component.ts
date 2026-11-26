import { AfterViewInit, Component, Input, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { MxSTemplateType } from 'src/app/enums/MxSTemplateType';
import { CommunicationService } from 'src/app/services/communication.service';
import { ResultObject } from 'src/app/models/ResultObject';
import { TemplateDisplayInformation } from 'src/app/models/TemplateDisplayInformation';
import { TemplateWellInformation } from 'src/app/models/TemplateWellInformation';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { CommonModule } from '@angular/common';
import { NzTableComponent, NzTableModule } from 'ng-zorro-antd/table';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzFormModule } from 'ng-zorro-antd/form';
import { MxSROCOptions } from 'src/app/enums/MxSROCOptions';
import { DateFormatPipe } from 'src/app/pipes/date-time-format.pipe';
import { EnumKeyValueListPipe } from 'src/app/pipes/enum-key-value.pipe';
import { AlphabeticalSortPipe } from 'src/app/pipes/aplabatic-sort.pipe';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { Subject, takeUntil } from 'rxjs';

const EMPTY_GUID = '00000000-0000-0000-0000-000000000000';

@Component({
  selector: 'app-import-template',
  standalone: true,
  imports: [CommonModule, NzTableModule, FormsModule, NzSelectModule, NzInputModule, NzIconModule, NzButtonModule, NzFormModule, DateFormatPipe, EnumKeyValueListPipe,
    AlphabeticalSortPipe, ReactiveFormsModule, NzCheckboxModule],
  templateUrl: './import-template.component.html',
  styleUrls: ['./import-template.component.less']
})

export class ImportTemplateComponent implements OnInit, AfterViewInit, OnDestroy {

  // when true, reads/writes the IFS-specific import template fields on the well instead of the regular ones
  @Input() isIfsMode: boolean = false;

  @ViewChild('virtualTable', { static: false }) nzTableComponent?: NzTableComponent<any>;
  private destroy$ = new Subject<boolean>();
  
  public selectedImportTemplateId: string = '';
  displayTemplates: string[] = ['All Wells', 'Wells pinned to my dashboard', 'Wells not pinned to my dashboard'];
  selectedTemplate: string = 'All Wells';
  public rocOptionList = MxSROCOptions;
  public selectedRocOptions: MxSROCOptions = MxSROCOptions.All;
  public searchTerm: any;
  public filteredImportTempDisplayInfo: Array<TemplateDisplayInformation> = new Array<TemplateDisplayInformation>();
  public filteredData: TemplateDisplayInformation[] = [];

  constructor(private _communicationService: CommunicationService,
    public _internalUserCommonService: InternalUserCommonService) { }

  ngOnInit(): void {
    this.defaultSelectedImportTemplateData()
    let templateTypeForImport = MxSTemplateType.Import;
    this._communicationService.getTemplateWellInformation(templateTypeForImport).subscribe((data: ResultObject) => {
      this._internalUserCommonService.importTemplateWellInformation = data.Data;
    })

    this._communicationService.getTemplateDisplayInformation(templateTypeForImport).subscribe((data: ResultObject) => {
      this._internalUserCommonService.importTemplateDisplayInformation = data.Data;
      this.filteredImportTempDisplayInfo = data.Data;
    })
    // Fallback to local array if API fails
    // if (!this._internalUserCommonService.importTemplateDisplayInformation?.length) {
      this._internalUserCommonService.importTemplateDisplayInformation = this._internalUserCommonService.importTemplateArr;
      this.filteredImportTempDisplayInfo = this._internalUserCommonService.importTemplateArr;
    // }

    const well = this._internalUserCommonService.selectedWellDataForInternalUser;
    this.selectedImportTemplateId = this.isIfsMode ? well.IFSImportTemplateId : well.ImportTemplateId;

  }


  public onChangeSelectedImportTemplate(templateDisplayInformation: TemplateDisplayInformation, index: number, event: boolean) {
    this._internalUserCommonService.importTemplateDisplayInformation.forEach((template, i) => {
      template.isTemplateNameChecked = (i === index);
    });

    this._internalUserCommonService.disabledAssignImportTemplateBtn = !event;
    if (templateDisplayInformation.isTemplateNameChecked) {
      this._internalUserCommonService.emitSelectedImportTemplateData.emit(templateDisplayInformation);
    }
    this.selectedImportTemplateId = templateDisplayInformation.Id
  }

  defaultSelectedImportTemplateData() {
    const well = this._internalUserCommonService.selectedWellDataForInternalUser;
    this._internalUserCommonService.selectedImportTemplateData.Id = this.isIfsMode ? well.IFSImportTemplateId : well.ImportTemplateId;
    this._internalUserCommonService.selectedImportTemplateData.ROC = well.ROC;
    this._internalUserCommonService.selectedImportTemplateData.TemplateName = this.isIfsMode ? well.IFSImportTemplateName : well.ImportTemplateName;
  }

  get currentImportTemplateName(): string {
    const well = this._internalUserCommonService.selectedWellDataForInternalUser;
    const name = this.isIfsMode ? well?.IFSImportTemplateName : well?.ImportTemplateName;
    return name || 'None';
  }

  public selectedtemplateData: TemplateDisplayInformation[] = [];
  public lastSelectedRow: number | null = null;

  public isSelected(rowData: any): boolean {
    //return this.selectedtemplateData.includes(rowData);
    return this._internalUserCommonService.selectedImportTemplateData?.Id === rowData?.Id
  }

  // public onSelectRow(event: MouseEvent, rowData: any, rowIndex: number): void {
  //   if (!(event.ctrlKey || event.shiftKey)) {
  //     this.clearSelection();
  //   }
  //   this.clearSelection();
  //   this.selectedtemplateData.push(rowData);
  //   this.lastSelectedRow = rowIndex;
  //   this._internalUserCommonService.selectedImportTemplateData = rowData;
  // }

  public onSelectRow(event: MouseEvent, rowData: any, rowIndex: number): void {
    this.clearSelection();
    this.selectedtemplateData.push(rowData);
    this.lastSelectedRow = rowIndex;
    this._internalUserCommonService.importTemplateDisplayInformation.forEach((template) => {
      template.isSelected = (template === rowData);
    });
    this._internalUserCommonService.emitSelectedImportTemplateData.emit(rowData);
    this.selectedImportTemplateId = rowData.Id;
  }

  public clearSelection(): void {
    this.selectedtemplateData = [];
    this.lastSelectedRow = null;
  }

  public onChangeDisplayTemplate() {
    let baseFilteredData: TemplateDisplayInformation[] = [...this.filteredImportTempDisplayInfo];

    if (this.selectedTemplate === 'Wells pinned to my dashboard') {
      baseFilteredData = baseFilteredData.filter(template =>
        this._internalUserCommonService.internalWellListArr.some(
          well => well.ImportTemplateId === template.Id && well.isAddToDashboardBtnDisable
        )
      );
    } else if (this.selectedTemplate === 'Wells not pinned to my dashboard') {
      baseFilteredData = baseFilteredData.filter(template =>
        this._internalUserCommonService.internalWellListArr.every(
          well => well.ImportTemplateId !== template.Id || !well.isAddToDashboardBtnDisable
        )
      );
    }
    this.filteredData = this.applyRocFilter(baseFilteredData);
    this._internalUserCommonService.importTemplateDisplayInformation = this.filterBySearchText(this.filteredData);
  }
  
  public getRocLabel(value: number): string {
    const label = MxSROCOptions[value];
    return label;
  }

  onRocChange() {
    this.filteredData = this.applyRocFilter(this.filteredImportTempDisplayInfo);
    this.onChangeDisplayTemplate();
  }

  private applyRocFilter(data: TemplateDisplayInformation[]): TemplateDisplayInformation[] {
    if (this.selectedRocOptions === -1) {
      return [...data];
    } else {
      return data.filter(template => template.ROC.toString() === this.getRocLabel(this.selectedRocOptions));
    }
  }

  public search(): void {
    let filteredData: TemplateDisplayInformation[] = this.filteredImportTempDisplayInfo;

    if (this.selectedTemplate === 'All Wells') {
      filteredData = [...filteredData];
    } else if (this.selectedTemplate === 'Wells pinned to my dashboard') {
      filteredData = filteredData.filter(template =>
        this._internalUserCommonService.internalWellListArr.some(
          well => well.ImportTemplateId === template.Id && well.isAddToDashboardBtnDisable
        )
      );
    } else if (this.selectedTemplate === 'Wells not pinned to my dashboard') {
      filteredData = filteredData.filter(template =>
        this._internalUserCommonService.internalWellListArr.every(
          well => well.ImportTemplateId !== template.Id || !well.isAddToDashboardBtnDisable
        )
      );
    }
    filteredData = this.applyRocFilter(filteredData);
    this._internalUserCommonService.importTemplateDisplayInformation = this.filterBySearchText(filteredData);
  }

  public filterBySearchText(wellList: any[]): any[] {
    const lowerCaseSearchQuery = this.searchTerm?.trim().toLowerCase();
    if (lowerCaseSearchQuery) {
      return wellList.filter((well) => well.TemplateName?.toLowerCase().includes(lowerCaseSearchQuery));
    }
    return wellList;
  }

  public onPaste(event: ClipboardEvent): void {
    const pastedText = event.clipboardData?.getData('text');
    this.searchTerm = pastedText;
    this.search();
    event.preventDefault();
  }

  get filteredTemplateWellInformation() {
    // GUIDs from the template list and the well information can differ in casing, so compare case-insensitively
    const selectedId = this.selectedImportTemplateId?.toLowerCase();
    if (!selectedId || selectedId === EMPTY_GUID) {
      return [];
    }
    if (this.isIfsMode) {
      // IFS template assignments aren't returned by the well-information endpoint, so derive them from the loaded well list
      return this._internalUserCommonService.internalWellListArr
        .filter((well) => well.IFSImportTemplateId?.toLowerCase() === selectedId)
        .map((well) => {
          const info = new TemplateWellInformation();
          info.WellId = well.Id;
          info.WellName = well.Name;
          info.LockedBy = well.LockedBy;
          info.ImportTemplateId = well.IFSImportTemplateId;
          return info;
        });
    }
    return this._internalUserCommonService.importTemplateWellInformation.filter(
      (item) => item.ImportTemplateId?.toLowerCase() === selectedId
    );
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
