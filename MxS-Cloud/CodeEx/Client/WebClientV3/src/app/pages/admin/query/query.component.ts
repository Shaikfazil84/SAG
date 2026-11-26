import { Component, HostListener, OnDestroy, OnInit } from '@angular/core';
import { AbstractControl, FormGroup, ReactiveFormsModule, ValidatorFn, Validators } from '@angular/forms';
import { UntypedFormBuilder, UntypedFormGroup } from '@angular/forms';
import { CommunicationService } from 'src/app/services/communication.service';
import { catchError, takeUntil } from 'rxjs/operators';
import { Subject, Subscription, of } from 'rxjs';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import * as pako from 'pako';
import { Well } from 'src/app/models/Well';
import { NzResizableModule, NzResizeEvent } from 'ng-zorro-antd/resizable';
import * as XLSX from 'xlsx';
import { MxSROCOptions } from 'src/app/enums/MxSROCOptions';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { NzTableModule, NzTableQueryParams } from 'ng-zorro-antd/table';
import { MxSWellStatus } from 'src/app/enums/MxSWellStatus';
import { MxSASAStatusEnum } from 'src/app/enums/MxSASAStatusEnum';
import { MxSASAModeEnum } from 'src/app/enums/MxSASAModeEnum';
import { LockOptionsEnum } from 'src/app/enums/MxSLockEnum';
import { MxSWellType } from 'src/app/enums/MxSWellType';
import { MxSUnitSystemEnum } from 'src/app/enums/MxSUnitSystemEnum';
import { MxSLocationUnitEnum } from 'src/app/enums/MxSLOCUnit';
import { MxSNorthReference } from 'src/app/enums/MxSNorthReference';
import { HttpClient } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { FormsModule } from '@angular/forms';

declare function loadingServiceShow(zindex: number, id: string, flag: boolean, msg: string, subMessage?: string);
declare function loadingServiceHide(id);

@Component({
  selector: 'app-query',
  standalone: true,
  imports: [CommonModule,ReactiveFormsModule,FormsModule,NzFormModule,NzInputModule,NzButtonModule,NzSelectModule,NzTableModule,NzResizableModule,],
  templateUrl: './query.component.html',
  styleUrls: ['./query.component.less']
})
export class QueryComponent implements OnInit, OnDestroy {

  private querySubscription: Subscription;
  private cancelRequest$ = new Subject<void>();
  public queryForm: FormGroup;
  public WellStatus = MxSWellStatus;
  public wellTypeList = MxSWellType;
  public ASAModeEnum = MxSASAModeEnum;
  public rocOptionList = MxSROCOptions;
  public wellStatusList = MxSWellStatus;
  public unitSetEnum = MxSUnitSystemEnum;
  public unitsSystem = MxSUnitSystemEnum;
  public ASAStatusEnum = MxSASAStatusEnum;
  public lockOptionsList = LockOptionsEnum;
  public locationUnit = MxSLocationUnitEnum;
  public magNorthReference = MxSNorthReference;
  public QueryHeaderData: Well[] = [];
  public queryData: QueryComponent[] = [];
  public queryRawData: QueryComponent[] = [];
  public selectedQueryData: QueryComponent[] = [];
  private controller: AbortController = new AbortController();
  public sortOrder: string;
  public sortName: string | null = null;
  public sortValue: string | null = null;
  public selectedRunNumber: string = 'All'
  public lastSelectedRow: number | null = null;
  public queryHeaders: Array<any> = new Array<any>();
  public queryResultArr: Array<any> = new Array<any>();
  public filteredQueryResultArr: Array<any> = new Array<any>();
  public isQueryRunning = false;
  public selectedDatabase: string = 'main';
  public databaseOptions = [
    { label: 'Main DB', value: 'main' },
    { label: 'Archive DB', value: 'archive' }
  ];

  // WPF-like validation state
  public errorMessage: string = '';
  private readonly forbiddenVerbs: string[] = [
    'drop','create','insert','delete','alter','update','use','exec','restore',
    'database','truncate','into','sp_rename','sys.objects','sp_help'
  ];


  constructor(private _communicationService: CommunicationService,
    private fb: UntypedFormBuilder,
    private _notification: NzNotificationService,
    private _internalUserCommonService: InternalUserCommonService,
    private http: HttpClient) {
  }

  ngOnInit(): void {
    this.queryForm = this.fb.group({
      query: ["", [this.deleteValidator]] // Including deleteValidator within an array
    });

    // subscribe to control changes and mirror WPF ValidateQuery behaviour
    const ctrl = this.queryForm.get('query');
    if (ctrl) {
      ctrl.valueChanges.subscribe((value: string) => {
        const valid = this.validateQuery(value);
        this.errorMessage = valid ? '' : 'Query not allowed...';
      });
    }
  }

  customValidator(control) {
    if (control.value && control.value.trim().length === 0) {
      return { confirm: true };
    }
    return null;
  }

  private postData(endpoint: string, payload: any, successMessage: string, successCallback: (data: any) => void) {
    loadingServiceShow(1, 'addwellbtn', true, 'Running Query', 'testing');
    this._communicationService.postQuery(endpoint, payload).pipe(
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

  // WPF-style ValidateQuery
  private validateQuery(query: string | null | undefined): boolean {
    if (!query) return false;
    const q = (query || '').toLowerCase();
    if (q.trim().length === 0) return false;
    if (this.forbiddenVerbs.some(v => q.includes(v.trim()))) return false;
    const pattern = /or '([A-Za-z0-9\-]+)'=/;
    const pattern1 = / or ([A-Za-z0-9\-]+)=/;
    if (pattern.test(q) || pattern1.test(q)) return false;
    return true;
  }

  get canRunQuery(): boolean {
    const ctrl = this.queryForm.get('query');
    return !!ctrl && ctrl.value !== null && this.validateQuery(ctrl.value) && !this.isQueryRunning;
  }

  submitQuery() {
    // Prevent running when invalid
    if (!this.canRunQuery) {
      this.errorMessage = 'Query not allowed...';
      return;
    }

    const form = this.queryForm.controls;
  let payload = form["query"].value;
  payload = JSON.stringify(payload);
  let zipped = pako.gzip(payload);
  zipped = Array.from(zipped);
  const dataBody = new FormData();
  const blob = new Blob([new Uint8Array(zipped)], { type: 'application/octet-stream' });
  dataBody.append('Data', blob, 'data.gz');
  dataBody.append('databaseSource', this.selectedDatabase);

  this.isQueryRunning = true;
  loadingServiceShow(1, 'addwellbtn', true, 'Executing Query', 'Press Esc key to cancel');

  this.querySubscription = this._communicationService.submitQuery(dataBody)
    .pipe(takeUntil(this.cancelRequest$))
    .subscribe(
      (data: any) => {
        this.isQueryRunning = false; 
        loadingServiceHide('addwellbtn');

        if (!data.Data) {
          this.handleNoDataResponse(data._messages);
          return;
        } else if (data.Data.length === 0) {
          this.handleNoDataFound();
          return;
        }
        this.queryResultArr = data.Data;
        this.setHeaders();
        this.applyFilters();
      },
      (err) => {
        this.isQueryRunning = false; 
        this.queryResultArr = [];
        loadingServiceHide('addwellbtn');
      }
    );
}

  handleNoDataResponse(message: string) {
    loadingServiceHide('addwellbtn');
    this.queryResultArr = [];
    this.queryHeaders = [];
    this._notification.error('', message, {
      nzClass: 'notification-class',
      nzPlacement: 'topRight',
      nzDuration: 5000,
    });
  }

  handleNoDataFound() {
    loadingServiceHide('addwellbtn');
    this.queryResultArr = [];
    this.queryHeaders = [];
    this._notification.error('', 'No Data Found.', {
      nzClass: 'notification-class',
      nzPlacement: 'topRight',
      nzDuration: 5000,
    });
  }

  setHeaders() {
    let headers = [];
    // Add SL No column
    headers.push({
      ColumnWidth: 80, // Set width to 90px
      FormatType: null,
      FriendlyName: 'Sl.No', // Display name
      isFrozen: true, // Optionally set frozen to true if you want it to be fixed while scrolling horizontally
      UnitName: "",
      Variable: 'serialNumber', // Set a unique variable name
      Visible: true,
      columnKey: 'serialNumber'
    });

    // Populate the rest of the columns
    for (let key in this.queryResultArr[0]) {
      let maxWidth = 100;
      let columnWidth = Math.max(maxWidth, this.getMaxColumnWidth(key));
      let obj = {
        ColumnWidth: columnWidth,
        FormatType: null,
        FriendlyName: key,
        isFrozen: false,
        UnitName: "",
        Variable: key,
        Visible: true,
        columnKey: key
      }
      headers.push(obj);
    }
    this.queryHeaders = headers;
  }

  cancelQuery() {
    this.cancelRequest$.next();
  }

@HostListener('document:keydown.escape', ['$event'])
handleEscKey(event: KeyboardEvent) {
  if (event.key === 'Escape') {
    if (this.isQueryRunning) {
      this.cancelQuery();
      loadingServiceHide('addwellbtn');
      if (this.querySubscription) {
        this.querySubscription.unsubscribe();
      }
      this.queryResultArr = [];
      this.queryHeaders = [];
      this.isQueryRunning = false;
      this._notification.warning('', 'Query execution cancelled', {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 5000,
      });
    } else {
      this._notification.info('', 'Query already executed. Escape ignored.', {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 3000,
      });
    }
  }
}



  getMaxColumnWidth(columnKey: string): number {
    let max = 0;
    for (let data of this.queryResultArr) {
      let columnValue = data[columnKey] ? String(data[columnKey]) : '';
      let valueLength = columnValue.length;
      max = Math.max(max, valueLength);
    }
    const constantWidthAddition = 50;
    return (max + 2) * 8 + constantWidthAddition;
  }

  downloadFile() {
    this.queryResultArr;
    loadingServiceShow(1, 'addwellbtn', true, `Exporting Data`);
    this.exportToExcel(this.queryResultArr, 'Max_Survey');
    setTimeout(() => {
      loadingServiceHide('addwellbtn');
    }, 2000);
  }

  exportToExcel(data: any[], fileName: string): void {
    const ws: XLSX.WorkSheet = XLSX.utils.json_to_sheet(data);
    const range = XLSX.utils.decode_range(ws['!ref']);
    for (let R = range.s.r; R <= range.e.r; ++R) {
      for (let C = range.s.c; C <= range.e.c; ++C) {
        const cellAddress = { r: R, c: C };
        const cellRef = XLSX.utils.encode_cell(cellAddress);
        if (ws[cellRef] && this.isDateObject(ws[cellRef].v)) {
          ws[cellRef].v = this.formatDateToDDMMMYY(ws[cellRef].v);
          ws[cellRef].t = 's';
        }
      }
    }

    const wb: XLSX.WorkBook = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, 'Sheet 1');
    XLSX.writeFile(wb, `${fileName}.xlsx`);
  }

  onResize({ width }: NzResizeEvent, FriendlyName: string): void {
    this.queryHeaders = this.queryHeaders.map(header => {
      if (header.FriendlyName === FriendlyName) {
        return { ...header, ColumnWidth: `${width}px` };
      } else {
        return header;
      }
    });
  }

  sortTableData(params: NzTableQueryParams): void {
    const { sort } = params;
    const currentSort = sort.find((item) => item.value !== null);
    this.sortName = (currentSort && currentSort.key) || null;
    this.sortValue = (currentSort && currentSort.value) || null;
    this.applyFilters();
  }

  sortListBasedOnLastEditedTime(): void {
    this.filteredQueryResultArr.sort((a, b) => {
      const timeA = new Date(a.LastEditedTime).getTime();
      const timeB = new Date(b.LastEditedTime).getTime();
      return timeB - timeA;
    });
  }

  applyFilters(): void {
    this.filteredQueryResultArr = [...this.queryResultArr];
    this.filteredQueryResultArr = this.filterByRunNumber(this.filteredQueryResultArr, this.selectedRunNumber);

    if (this.sortName && this.sortName.trim() !== '') {
      this.sortFilteredWellList();
    } else {
      this.sortListBasedOnLastEditedTime();
    }

  }

  trackByIndex(index: number, item: any): number {
    return index;
  }

  sortFilteredWellList(): void {
    if (typeof this.sortName === 'string' && this.sortName.trim() !== '') {
      this.filteredQueryResultArr.sort((a, b) => {
        const valueA = a[this.sortName];
        const valueB = b[this.sortName];

        if (valueA === null || valueA === undefined) {
          return this.sortValue === 'ascend' ? -1 : 1;
        }

        if (valueB === null || valueB === undefined) {
          return this.sortValue === 'ascend' ? 1 : -1;
        }

        if (typeof valueA === 'number' && typeof valueB === 'number') {
          return (valueA - valueB) * (this.sortValue === 'ascend' ? 1 : -1);
        } else if (this.isDate(valueA) && this.isDate(valueB)) {
          const dateA = new Date(valueA).getTime();
          const dateB = new Date(valueB).getTime();
          return (dateA - dateB) * (this.sortValue === 'ascend' ? 1 : -1);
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
    } else {
      this.sortListBasedOnLastEditedTime();
    }
  }

  filterByRunNumber(wellList: any[], selectedFilterValue: string): any[] {
    if (selectedFilterValue === 'All') {
      return wellList;
    }
    if (selectedFilterValue && selectedFilterValue.trim() !== '') {
      return wellList.filter(item => item.Run.RunNumber === selectedFilterValue);
    }
    return wellList;
  }

  isDate(value: any): boolean {
    return value instanceof Date || /^\d{4,}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(\.\d{3})?Z?$/.test(value);
  }

  getVariableValue(data: any, variable: string, enumType?, subName?): any {
    if ((data[variable] === null || data[variable] === "") && subName) return subName;
    if (this.isDateObject(data[variable])) {
      return this.formatDateToDDMMMYY(data[variable]);
    }
    if (typeof data[variable] === 'boolean') {
      return data[variable];
    }
    if (enumType) {
      return this[enumType][variable];
    }
    return data[variable];
  }

  // formatDateToDDMMMYY(inputDate): string {
  //   const dateObj = new Date(inputDate);
  //   const month = String(dateObj.getMonth() + 1).padStart(2, '0');
  //   const day = String(dateObj.getDate()).padStart(2, '0');
  //   const year = String(dateObj.getFullYear()).padStart(4, '0');
  //   let hours = String(dateObj.getHours()).padStart(2, '0');
  //   let minutes = String(dateObj.getMinutes()).padStart(2, '0');
  //   let seconds = String(dateObj.getSeconds()).padStart(2, '0');

  //   if (hours === '00' && minutes === '00' && seconds === '00') {
  //     hours = '12';
  //   }
  //   const meridian = dateObj.getHours() < 12 ? 'AM' : 'PM';
  //   const formattedTime = `${hours}:${minutes}:${seconds} ${meridian}`;
  //   // Swapping month and day in the formatted date
  //   const formattedDate = `${month}/${day}/${year} ${formattedTime}`;
  //   return formattedDate;
  // }
  formatDateToDDMMMYY(inputDate: string | Date): string {
    if (typeof inputDate === 'string') {
      const isoMatch = inputDate.match(/^(\d{4,})-(\d{2})-(\d{2})T(\d{2}):(\d{2}):(\d{2})/);
      if (isoMatch) {
        const [, year, month, day, hour24, minute, second] = isoMatch;
        let hours = parseInt(hour24, 10);
        const meridian = hours < 12 ? 'AM' : 'PM';
        hours = hours % 12 || 12; // Convert to 12-hour format, handle 0 as 12
        const formattedTime = `${hours}:${minute}:${second} ${meridian}`;
        const formattedDate = `${parseInt(month, 10)}/${parseInt(day, 10)}/${year} ${formattedTime}`;
        return formattedDate;
      }
    }
    const dateObj = new Date(inputDate);
    
    const day = String(dateObj.getDate());
  
    // Get the month as a number (1-12)
    const month = String(dateObj.getMonth() + 1); // Month is zero-indexed (0-11), so add 1
    const year = String(dateObj.getFullYear());
    
    let hours = dateObj.getHours();
    const minutes = String(dateObj.getMinutes()).padStart(2, '0');
    const seconds = String(dateObj.getSeconds()).padStart(2, '0');
  
    const meridian = hours < 12 ? 'AM' : 'PM';
    hours = hours % 12 || 12; // Convert to 12-hour format, handle 0 as 12
  
    const formattedTime = `${hours}:${minutes}:${seconds} ${meridian}`;
    // Formatted date as DD-MM-YY
    const formattedDate = `${month}/${day}/${year} ${formattedTime}`;
    
    return formattedDate;
  }
  
  

  isDateObject(value: any): boolean {
    if (value === null || value === "" || typeof value !== 'string' || isNaN(Date.parse(value))) {
      return false;
    }
    if (!value.match(/^\d{4,}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(\.\d+)?$/)) {
      return false;
    }
    return true;
  }

  onResizeQueryHeaders({ width }: NzResizeEvent, FriendlyName: string): void {
    this.queryHeaders = this.queryHeaders.map(header => {
      if (header.FriendlyName === FriendlyName) {
        return { ...header, ColumnWidth: `${width}` };
      } else {
        return header;
      }
    });
  }

  isWhitespace(str: string): boolean {
    return str.trim().length === 0;
  }

  toTitleCase(str: string): string {
    return str.toLowerCase().split(' ').map(word => word.charAt(0).toUpperCase() + word.slice(1)).join(' ');
  }

  isChecked(data: any, variable: string): boolean {
    const value = this.getVariableValue(data, variable);
    return typeof value === 'boolean' ? value : false;
  }

  isBoolean(data, variable: string): boolean {
    return this.queryHeaders.some(header => header.Variable === variable && typeof this.getVariableValue(data, variable) === 'boolean');
  }

  deleteValidator: ValidatorFn = (control: AbstractControl) => {
    if (control.value && control.value.trim().length === 0) {
      return { confirm: true };
    }
    else if (!control.value) {
      return { error: true, confirm: true };
    } else if (/delete/i.test(control.value)) {
      return { confirm: true, message: 'The input cannot contain the word "delete"', error: true };
    }
    return null;
  }

  public isSelected(rowData: any): boolean {
    return this.selectedQueryData.includes(rowData);
  }

  public onSelectRow(event: MouseEvent, rowData: any, rowIndex: number): void {
    if (!(event.ctrlKey || event.shiftKey)) {
      this.clearSelection();
    }
    this.clearSelection();
    this.selectedQueryData.push(rowData);
    this.lastSelectedRow = rowIndex;
  }

  public clearSelection(): void {
    this.selectedQueryData = [];
    this.lastSelectedRow = null;
  }

  ngOnDestroy() {
    this.cancelRequest$.next();
    this.cancelRequest$.complete();
    if (this.querySubscription) {
      this.querySubscription.unsubscribe();
    }
  }

}
