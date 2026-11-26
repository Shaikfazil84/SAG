import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, ViewChild } from '@angular/core';
import { FormsModule, ReactiveFormsModule, UntypedFormBuilder, UntypedFormGroup, Validators } from '@angular/forms';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { NzResizableModule, NzResizeEvent } from 'ng-zorro-antd/resizable';
import { NzTableComponent, NzTableModule, NzTableQueryParams } from 'ng-zorro-antd/table';
import { Subject, catchError, of, takeUntil } from 'rxjs';
import * as _ from 'lodash';
import { v4 as guid } from 'uuid';
import { CommunicationService } from 'src/app/services/communication.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { AdminJsonService } from 'src/app/services/admin-json.service';
import { NzPageHeaderModule } from 'ng-zorro-antd/page-header';
import { NzToolTipModule } from 'ng-zorro-antd/tooltip';
import { DraggableModalDirective } from '../../../directives/draggable-modal.directive';

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

@Component({
  selector: 'app-tool-codes',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, NzInputModule, NzTableModule, FormsModule, NzResizableModule, NzModalModule,
    NzPopconfirmModule, NzFormModule, NzButtonModule, NzIconModule, NzPageHeaderModule, NzToolTipModule, DraggableModalDirective],
  templateUrl: './tool-codes.component.html',
  styleUrl: './tool-codes.component.less'
})

export class ToolCodesComponent {


  @ViewChild('virtualTable', { static: false }) nzTableComponent?: NzTableComponent<any>;
  private destroy$ = new Subject<boolean>();
  public showAddToolCode: boolean = false;
  // public toolCodesArr: Array<any> = Array<any>();
  public sortColumn: string | null = null;
  public sortOrder: string | null = null;
  // public toolCodeHeaders: any = [];
  public precondarr: Array<any> = Array<any>();
  public toolCodeForm: UntypedFormGroup;
  private previouslySelFile: string = '';
  public selectedToolCodeUploadedEvent: any;
  // public toolCodeRawData: any = [];
  public searchText: string = '';
  public toolStations: any[] = [];
  public toolForm: UntypedFormGroup;

  public selectedToolCodeData: any[] = [];
  public lastSelectedRow: number | null = null;


  constructor(
    public _internalUserCommonService: InternalUserCommonService,
    private _communicationService: CommunicationService,
    private _notification: NzNotificationService,
    private cdr: ChangeDetectorRef,
    private fb: UntypedFormBuilder,
    public _adminJsonService: AdminJsonService
  ) {
    // this._communicationService.getAdminHeaders("ToolCodeHeaders").subscribe((data => {
    //   this.toolCodeHeaders = data;
    // }))

    // this.getAllToolCodes();
  }

  ngOnInit(): void {
    this.toolCodeForm = this.initToolCodeForm();
    // this.getToolStation();
  }

  private initToolCodeForm() {
    const form = this.fb.group({
      FileName: ["", Validators.required],
      Description: ["", Validators.required],
       Path: ["", Validators.required]
    })
    return form;
  }

  public search(event: Event, key: string, rawVariable: any, variable: any): void {
    rawVariable = this._adminJsonService.toolCodeRawData
    variable = this._adminJsonService.toolCodesArr;
    // this[variable] = [...this[rawVariable]];
    variable = [...rawVariable];
    this.searchText = (event.target as HTMLInputElement).value;
    this._adminJsonService.toolCodesArr = variable.filter(data => data[key].toLowerCase().includes(this.searchText.toLowerCase()))
  }

  public onAddBtn(modal: string) {
    this.showAddToolCode = true;
  }

  // public getAllToolCodes() {
  //   loadingServiceShow(1, 'addwellbtn', true, 'Fetching Tool Code');
  //   this._communicationService.getAllToolCode().subscribe(data => {
  //     loadingServiceHide('addwellbtn');
  //     this.toolCodesArr = data.Data;
  //     this.toolCodeRawData = data.Data;
  //   }
  //     , (err) => {
  //       loadingServiceHide('addwellbtn');
  //     }
  //   )
  // }

  sortTableData(params: NzTableQueryParams, variable: any): void {
    variable = this._adminJsonService.toolCodesArr;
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
      this._adminJsonService.toolCodesArr = _.cloneDeep(data);

    }
  }

  isDate(value: any): boolean {
    return value instanceof Date || /^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(\.\d{3})?Z$/.test(value);
  }

  onResizeToolcode({ width }: NzResizeEvent, FriendlyName: string): void {
    this._adminJsonService.toolCodeHeaders = this._adminJsonService.toolCodeHeaders.map(header => {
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
      // Handle capitalization of boolean values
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

  downloadToolCode(toolcode) {
    let fileName = toolcode.FileName;
    loadingServiceShow(1, 'addwellbtn', true, `Downloading Tool Code '${fileName}'`);
    this._communicationService.DownloadToolCode(toolcode.Id).subscribe((Tooldata: any) => {
      loadingServiceHide('addwellbtn');
      if (Tooldata) {
        let well = this._internalUserCommonService.DownloadToolCode(Tooldata.Data.Data, toolcode)
      }
    }, (err) => {
      this._internalUserCommonService.errorHandeling(err)
    })
  }

  deleteToolCode(toolcode, index) {
    let fileName = toolcode.FileName;
    loadingServiceShow(1, 'addwellbtn', true, `Deleting Tool Code '${fileName}'`);
    this._communicationService.DeleteToolCode(toolcode.Id).subscribe((Tooldata: any) => {
      this._adminJsonService.toolCodesArr.splice(index, 1);
      if (this._adminJsonService.toolCodesArr.length === 0) {
        this._adminJsonService.toolCodesArr = [];
      } else {
        this._adminJsonService.getAllToolCodes();
      }
      this.searchText = '';
      this._adminJsonService.getAllToolCodes();
      this.showSuccessdeleteMessage();
      loadingServiceHide('addwellbtn');
    }, (err) => {
      this._internalUserCommonService.errorHandeling(err)
    })
  }

  public showSuccessdeleteMessage() {
    this._notification.success('', 'Tool Code Deleted Successfully', {
      nzClass: 'notification-class',
      nzPlacement: 'topRight',
      nzDuration: 5000,
    });
  }

  public handleModalCancel(modal: string, form?: string) {
    this.showAddToolCode = false;
    if (form) {
      this[form].reset();
    }
    if (this.toolCodeForm) {
      this.toolCodeForm.reset();
    }
  }

  public checkFileExist(e) {
    if (e.target.value == '' && this.previouslySelFile != '') {
      e.target.setAttribute('title', this.previouslySelFile);
    }
  }

  public uploadToolCode(event) {
    let payload: any = {};
    payload.FileName = this.toolCodeForm.controls["FileName"].value
    this.selectedToolCodeUploadedEvent = event
    if (event.target.value == '') {
      return false;
    }
    const form = this.toolCodeForm;
    const file = event.target.files[0];
    const fileName = file.name;

    let validExts = new Array('.xml');
    let fileExt = event.target.value;
    fileExt = fileExt.substring(fileExt.lastIndexOf('.'));
    if (validExts.indexOf(fileExt) < 0) {
      this._notification.error('', `Selected file '${fileName}' is not a valid ToolCode file. `)
      validExts.toString() + ' types.', {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 2000,
      };
      event.target.value = '';
      return false;
    }
    const fileNameWithoutExtension = fileName.substring(0, fileName.lastIndexOf('.'));
    form.controls["FileName"].setValue(fileNameWithoutExtension)

    form.controls["Path"].setValue(fileName)
  }

  public reset(event) {
    event.target.value = ''
  }

  public onSaveToolCodeTemplate() {
    var files = this.selectedToolCodeUploadedEvent.target.files;

    const fileName = this.toolCodeForm.controls["FileName"].value;
    const description = this.toolCodeForm.controls["Description"].value;

    let payload: any = {
      Id: guid(),
      FileName: fileName,
      Description: description,
      IsEnabled: true,
      FilePath: ''
    };

    var dataBody = new FormData();
    for (var i = 0; i < files.length; i++) {
      dataBody.append(files[i].name, files[i]);
    }
    dataBody.append("jsonstring", JSON.stringify(payload));

    loadingServiceShow(1, 'addwellbtn', true, `Updating '${payload['FileName']}' Tool Code`);
    this._communicationService.uploadToolCode(dataBody).subscribe(data => {
      loadingServiceHide('addwellbtn');
      if (data && data.Data) {
        let payload2: any = {
          Id: data.Data,
          FileName: fileName,
          Description: description,
          IsEnabled: true,
          FilePath: ''
        };

        var dataBody1 = new FormData();
        for (var i = 0; i < files.length; i++) {
          dataBody1.append(files[i].name, files[i]);
        }
        dataBody1.append("jsonstring", JSON.stringify(payload2));

        let id = data.Data;
        this._communicationService.AddToolCode(id, dataBody1).subscribe(toolData => {
          this.searchText = '';
          this._adminJsonService.getAllToolCodes();
          this._notification.success('', `File '${payload2['FileName']}' imported successfully, containing ${data._messages}`, {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 5000,
          });
          if (this.toolCodeForm) {
            this.toolCodeForm.reset();
          }
          loadingServiceHide('addwellbtn');
          this.showAddToolCode = false;
        }, (err) => {
          this._internalUserCommonService.errorHandeling(err);
          loadingServiceHide('addwellbtn');
        });
      } else {
        this._notification.error('', `Selected File '${payload['FileName']}' is not a valid ToolCode File `, {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 5000,
        });
        if (this.toolCodeForm) {
          this.toolCodeForm.reset();
        }
        loadingServiceHide('addwellbtn');
        this.showAddToolCode = false;
      }
    }, (err) => {
      this._notification.error('', `Selected File '${payload['FileName']}' is not a valid ToolCode File `, {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 5000,
      });
      loadingServiceHide('addwellbtn');
      this.showAddToolCode = false;
      if (this.toolCodeForm) {
        this.toolCodeForm.reset();
      }
    }

    )
  }

  public getToolStation(showActive: boolean = true) {
    this.fetchData(`/toolstations/${showActive}`, data => {
      this.toolStations = data;
    });
  }

  private fetchData(endpoint: string, successCallback: (data: any) => void) {
    loadingServiceShow(1, 'addwellbtn', true, 'Fetching Tool Code');
    this._communicationService.getAdminData(endpoint).pipe(
      catchError(error => {
        loadingServiceHide('addwellbtn');
        this._notification.error('', error.message, {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
        return of(null);
      })
    ).subscribe(response => {
      loadingServiceHide('addwellbtn');
      if (response && response.Success === true) {
        successCallback(response.Data);
      } else {
        if (response) {
          this._notification.error('', response._messages, {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 2000,
          });
          return;
        }
      }
    });
  }

  onObserStationChange(id: string): void {
    const form = this.toolForm;
    const toolStation = this.toolStations;
    const filterToolStation = toolStation.find(station => {
      return station.Id === id;
    })

  }

  public isSelected(rowData: any): boolean {
    return this.selectedToolCodeData.includes(rowData);
  }

  public onSelectRow(event: MouseEvent, rowData: any, rowIndex: number): void {
    if (!(event.ctrlKey || event.shiftKey)) {
      this.clearSelection();
    }
    this.clearSelection();
    this.selectedToolCodeData.push(rowData);
    this.lastSelectedRow = rowIndex;
  }

  public clearSelection(): void {
    this.selectedToolCodeData = [];
    this.lastSelectedRow = null;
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

}
