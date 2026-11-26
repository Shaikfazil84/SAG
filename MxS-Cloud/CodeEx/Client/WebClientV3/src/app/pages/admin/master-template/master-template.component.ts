import { CommonModule } from '@angular/common';
import { AfterViewInit, ChangeDetectorRef, Component, OnInit, ViewChild } from '@angular/core';
import { FormsModule, ReactiveFormsModule, UntypedFormBuilder, UntypedFormGroup, Validators } from '@angular/forms';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { NzResizableModule, NzResizeEvent } from 'ng-zorro-antd/resizable';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzTableComponent, NzTableModule, NzTableQueryParams } from 'ng-zorro-antd/table';
import { Subject, catchError, of, takeUntil } from 'rxjs';
import { v4 as guid } from 'uuid';
import * as _ from 'lodash';
import { saveAs } from 'file-saver';
import { MasterTemplate } from 'src/app/models/Admin/MasterTemplate';
import { CommunicationService } from 'src/app/services/communication.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { NzPageHeaderModule } from 'ng-zorro-antd/page-header';
import { AdminJsonService } from 'src/app/services/admin-json.service';
import { NzToolTipModule } from 'ng-zorro-antd/tooltip';
import { DraggableModalDirective } from '../../../directives/draggable-modal.directive';

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

@Component({
  selector: 'app-master-template',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, NzSelectModule, NzInputModule, NzTableModule, FormsModule, NzResizableModule,
    NzButtonModule, NzModalModule, NzFormModule, NzIconModule, NzPopconfirmModule, NzPageHeaderModule, NzToolTipModule, DraggableModalDirective],
  templateUrl: './master-template.component.html',
  styleUrl: './master-template.component.less'
})

export class MasterTemplateComponent implements OnInit, AfterViewInit {

  @ViewChild('virtualTable', { static: false }) nzTableComponent?: NzTableComponent<MasterTemplate>;
  private destroy$ = new Subject<boolean>();
  public templateForm: UntypedFormGroup;
  private binaryData: Uint8Array | null = null;
  public selectedMasterTemplateData: MasterTemplate[] = [];

  public selectedWell: string;
  public searchText: string = '';
  private previouslySelFile: string = '';
  public sortOrder: string | null = null;
  public sortColumn: string | null = null;
  public pinnedWellListArr: Array<any> = Array<any>();
  public precondarr: Array<any> = Array<any>()
  public lastSelectedRow: number | null = null;

  public TemplateName: any;
  public selectedTemplateEvent: any;
  public showAddTemplate: boolean = false;
  public tableScroll = { x: '1600px', y: '750px' };

  constructor(
    public _internalUserCommonService: InternalUserCommonService,
    private _communicationService: CommunicationService,
    private fb: UntypedFormBuilder,
    private _notification: NzNotificationService,
    private cdr: ChangeDetectorRef,
    public _adminJsonService: AdminJsonService,
  ) {
    if (_internalUserCommonService.internalUserdashboardCardCount > 0) {
      this._internalUserCommonService.internalWellListArr.forEach(element => {
        if (element.isAddToDashboardBtnDisable) {
          this.pinnedWellListArr.push({ label: element.Name, wellId: element.Id });
        }
      });
      if (this.pinnedWellListArr.length > 0) {
        this.selectedWell = this.pinnedWellListArr[0].wellId;
      }
    }
  }

  ngOnInit(): void {
    this.templateForm = this.initTemplateForm();
  }

  private initTemplateForm() {
    const form = this.fb.group({
      TemplateName: ["", Validators.required],
      Description: ["", Validators.required],
      Path: ["", Validators.required]
    })
    return form;
  }

  public onDownloadBtn() {
    this._communicationService.getMetaData(this.selectedWell).subscribe((data: any) => {
      if (data) {
        this._communicationService.processMetaData(this.selectedWell).subscribe((metaDeta: any) => {
          let well = this._internalUserCommonService.DownloadMetadatas(metaDeta.Data?.Data, metaDeta.Data.Id); // Pass well name instead of id
        });
      }
    }, (err) => {
      this._internalUserCommonService.errorHandeling(err);
    });
  }

  public search(event: Event, key: string, rawVariable: any, variable: any): void {
    variable = this._adminJsonService.masterTemplateData;
    rawVariable = this._adminJsonService.masterTemplateRawData;
    variable = [...rawVariable];
    const searchText = (event.target as HTMLInputElement).value;
    this._adminJsonService.masterTemplateData= variable.filter(data => data[key].toLowerCase().includes(searchText.toLowerCase()))
  }

  onAddBtn() {
    this.showAddTemplate = true;
  }

  handleModalCancel() {
    this.showAddTemplate = false;
    if (this.templateForm) {
      this.templateForm.reset();
    }
  }

  public checkFileExist(e) {
    if (e.target.value == '' && this.previouslySelFile != '') {
      e.target.setAttribute('title', this.previouslySelFile);
    }
  }

  public uploadTemplate(event) {
    this.selectedTemplateEvent = event;
    if (!event.target.files || event.target.files.length === 0) {
      return false;
    }

    const form = this.templateForm;
    const file = event.target.files[0];
    const fileName = file.name;

    const allowedExtensions = ['.docx', '.xml'];
    const fileExtension = fileName.substring(fileName.lastIndexOf('.')).toLowerCase();
    if (!allowedExtensions.includes(fileExtension)) {
      this._notification.error('Invalid File Type.', 'Only .docx or .xml files are allowed.'), {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 5000,
      }
      return;
    }

    // if(form.controls["TemplateName"].value) {
    const fileNameWithoutExtension = fileName.substring(0, fileName.lastIndexOf('.'));
    form.controls["TemplateName"].setValue(fileNameWithoutExtension);
    // }
    form.controls["Path"].setValue(fileName);
    this.convertToBinaryData(file)
      .then((binaryData: ArrayBuffer) => {
        this.binaryData = new Uint8Array(binaryData);
      })
      .catch((error: any) => {
        this._notification.error('', error.message, {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
        return;
      });
  }

  private convertToBinaryData(file: File): Promise<ArrayBuffer> {
    return new Promise<ArrayBuffer>((resolve, reject) => {
      let reader = new FileReader();

      reader.onload = () => {
        let binaryData = reader.result as ArrayBuffer;
        this.binaryData = new Uint8Array(binaryData);
        resolve(binaryData);
      };

      reader.onerror = () => {
        reader.abort();
        reject(new DOMException("Problem parsing input file."));
      };
      reader.readAsArrayBuffer(file);
    });
  }

  public reset(event) {
    event.target.value = ''
  }

  public onSaveTemplate() {
    var files = this.selectedTemplateEvent.target.files;
    const templateName = this.templateForm.controls["TemplateName"].value;
    if (!templateName.trim(' ')) {
      this._notification.error('', `Please enter the valid 'Template Name'`, {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 5000,
      });
      return;
    }

    let payload: any = {};
    payload.Id = guid();
    payload.FileName = this.templateForm.controls["TemplateName"].value
    payload.Description = this.templateForm.controls["Description"].value;
    payload.IsEnabled = true;
    payload.FilePath = this.templateForm.controls["Path"].value;
    var dataBody = new FormData();
    for (var i = 0; i < files.length; i++) {
      dataBody.append(files[i].name, files[i]);
      dataBody.append("jsonstring", JSON.stringify(payload));
    }
    loadingServiceShow(1, 'addwellbtn', true, `Updating Master Template`);
    this._communicationService.uploadCustomerReportTemplate(dataBody, 'template').subscribe((data: any) => {
      if (data) {
        let templatePayload: any = {}
        templatePayload.Description = payload.Description
        templatePayload.TemplateName = payload.FileName
        templatePayload.TemplateType = "Master",
          templatePayload.Id = data.Data
        this._communicationService.addtemplate(templatePayload).subscribe((response: any) => {
          this._adminJsonService.getMasterTemplates();
          this.showSuccessMessage();
          loadingServiceHide('addwellbtn');
        }, (err) => {
          this._internalUserCommonService.errorHandeling(err)
        }
        )

      }
    }, (err) => {
      this._internalUserCommonService.errorHandeling(err)
      loadingServiceHide('addwellbtn');
    })
    if (this.templateForm) {
      this.templateForm.reset();
    }
    this.showAddTemplate = false
  }

  public showSuccessMessage() {
    this._notification.success('', 'Master Template Added Successfully', {
      nzClass: 'notification-class',
      nzPlacement: 'topRight',
      nzDuration: 5000,
    });
  }

  sortTableData(params: NzTableQueryParams, variable: any): void {
    variable = this._adminJsonService.masterTemplateData;
    const { sort } = params;
    const currentSort = sort.find((item) => item.value !== null);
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
      this._adminJsonService.masterTemplateData = _.cloneDeep(data);
    }
  }

  isDate(value: any): boolean {
    return value instanceof Date || /^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(\.\d{3})?Z$/.test(value);
  }

  onResizetemplate({ width }: NzResizeEvent, FriendlyName: string): void {
    this._adminJsonService.masterHeaders = this._adminJsonService.masterHeaders.map(header => {
      if (header.FriendlyName === FriendlyName) {
        return { ...header, ColumnWidth: `${width}` };
      } else {
        return header;
      }
    });
  }

  getVariableValue(data: any, variable: string, enumType?, subName?, IsLatLongFormat?: boolean): any {
    if (data && variable) {
      if ((data[variable] === null || data[variable] === "") && subName) {
        return subName;
      }
      if (enumType === 'preConditionEnum' && data[variable] !== undefined) {
        return this[enumType][data[variable]];
      }
      if (variable === 'PreConditionRuleId' && this.precondarr.length > 0) {
        const preConditionIndex = this.precondarr.findIndex(x => x.Id === data[variable]);
        if (preConditionIndex !== -1) {
          return this.precondarr[preConditionIndex].RuleName;
        }
      }
      if (variable === 'MinLongitude' || variable === 'MaxLongitude') {
        return this.formatLongitude(data[variable])
      }
      if (variable === 'MinLatitude' || variable === 'MaxLatitude') {
        return this.formatLatitude(data[variable])
      }
      if (typeof data[variable] === 'boolean') {
        return data[variable] ? 'True' : 'False';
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
    return `${integerDegrees}${degreeSymbol} ${integerMinutes}${minuteSymbol} ${seconds.toFixed(4)}${secondSymbol} ${direction}`;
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
    return `${integerDegrees}${degreeSymbol} ${integerMinutes}${minuteSymbol} ${seconds.toFixed(4)}${secondSymbol} ${direction}`;
  }

  public onDownloadTemplate(tableData) {
    if (tableData.Id) {
      let fileName = tableData.TemplateName.trim();
      loadingServiceShow(1, 'addwellbtn', true, `Downloading Master Template '${fileName}' `);
      this._communicationService.getAdminData(`/customerreport/template/download/${tableData.Id}`).subscribe(response => {
        loadingServiceHide('addwellbtn');
        const byteString = atob(response.Data.Data);
        const byteArray = new Uint8Array(byteString.length);
        for (let i = 0; i < byteString.length; i++) {
          byteArray[i] = byteString.charCodeAt(i);
        }
        const blob = new Blob([byteArray], { type: "application/vnd.openxmlformats-officedocument.wordprocessingml.document" });
        saveAs(blob, `${fileName}.docx`);
      }, (err) => {
        loadingServiceHide('addwellbtn');
        this._internalUserCommonService.errorHandeling(err)
      })
    }
  }

  public onDeleteTemplate(id: string, TemplateName) {
    if (id) {
      this.deleteData(`/customerreport/template`, id, TemplateName, "Master Template Deleted Successfully", response => {
        if (response) {
          this.searchText = '';
          this._adminJsonService.getMasterTemplates();
        }
      })
    }
  }

  private deleteData(endpoint: string, id: string, TemplateName: string, successMessage: string, successCallback: (data: any) => void) {
    loadingServiceShow(1, 'addwellbtn', true, `Deleting Master Template '${TemplateName}' `);
    this._communicationService.deleteAdmin(endpoint, id).pipe(
      catchError(error => {
      loadingServiceHide('addwellbtn');
      this._notification.error('', error.message, {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 2000,
      });
      return of(null);
    })).subscribe(response => {
      loadingServiceHide('addwellbtn');
      if (response && response.Success === true) {
        this._notification.success('', successMessage, {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
        successCallback(response.Success);
      } else {
        this._notification.error('', response._messages, {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
        return;
      }
    })
  }

  public isSelected(rowData: any): boolean {
    return this.selectedMasterTemplateData.includes(rowData);
  }

  public onSelectRow(event: MouseEvent, rowData: any, rowIndex: number): void {
    if (!(event.ctrlKey || event.shiftKey)) {
      this.clearSelection();
    }
    this.clearSelection();
    this.selectedMasterTemplateData.push(rowData);
    this.lastSelectedRow = rowIndex;
  }

  public clearSelection(): void {
    this.selectedMasterTemplateData = [];
    this.lastSelectedRow = null;
  }

  trackByIndex(index: number, item: any): number {
    return index;
  }
  
  ngAfterViewInit(): void {
    this.nzTableComponent?.cdkVirtualScrollViewport?.scrolledIndexChange
      .pipe(takeUntil(this.destroy$))
      .subscribe((data: number) => {});
  }

  ngOnDestroy(): void {
    this.destroy$.next(true);
    this.destroy$.complete();
  }

}
