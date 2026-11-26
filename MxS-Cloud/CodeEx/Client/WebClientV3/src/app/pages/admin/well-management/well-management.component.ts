import { ChangeDetectorRef, Component, ViewChild } from '@angular/core';
import { FormsModule, ReactiveFormsModule, UntypedFormBuilder, UntypedFormGroup } from '@angular/forms';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { NzResizableModule, NzResizeEvent } from 'ng-zorro-antd/resizable';
import { NzTableComponent, NzTableModule, NzTableQueryParams } from 'ng-zorro-antd/table';
import { TransferItem } from 'ng-zorro-antd/transfer';
import { Subject, catchError, of, takeUntil } from 'rxjs';
import { Well } from 'src/app/models/Well';
import * as _ from 'lodash';
import { CommonService } from 'src/app/services/common.service';
import { CommunicationService } from 'src/app/services/communication.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { CommonModule } from '@angular/common';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { DateFormatPipe } from 'src/app/pipes/date-time-format.pipe';
import { AdminJsonService } from 'src/app/services/admin-json.service';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzPageHeaderModule } from 'ng-zorro-antd/page-header';
import { NzToolTipModule } from 'ng-zorro-antd/tooltip';
import { DraggableModalDirective } from '../../../directives/draggable-modal.directive';

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

@Component({
  selector: 'app-well-management',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, NzTableModule, NzInputModule, FormsModule, NzResizableModule, NzModalModule,
    NzFormModule, NzPopconfirmModule, DateFormatPipe, NzIconModule, NzButtonModule, NzCheckboxModule, NzPageHeaderModule, NzToolTipModule, DraggableModalDirective],
  templateUrl: './well-management.component.html',
  styleUrl: './well-management.component.less'
})

export class WellManagementComponent {

  @ViewChild('virtualTable', { static: false }) nzTableComponent?: NzTableComponent<any>;


  private destroy$ = new Subject<boolean>();

  public wellForm: UntypedFormGroup;
  public list: TransferItem[] = [];
  public searchText: string = '';
  public sortOrder: string | null = null;
  public sortColumn: string | null = null;
  public precondarr: Array<any> = Array<any>();
  public lastSelectedRow: number | null = null;
  public selectedRow: any;
  public originalWellData: any;
  public wellStation: any;
  public wellList: any[] = [];
  public selectedManagementData: any[] = [];
  public addNewData: boolean = false;
  public showManagementModal: boolean = false;
  // public wellStations: any[] = [];
  // wellManagementForm: any;
  // public managementHeaders: any = [];

  constructor(
    public _internalUserCommonService: InternalUserCommonService,
    private _communicationService: CommunicationService,
    private _notification: NzNotificationService,
    private cdr: ChangeDetectorRef,
    private fb: UntypedFormBuilder,
    private _commonService: CommonService,
    public _adminJsonService: AdminJsonService
  ) {

  }

  ngOnInit(): void {
    // this._communicationService.getAdminHeaders("ManagementHeaders").subscribe((data => {
    //   this.managementHeaders = data;
    //   this.getwellStation();
    // }))
    // this.getAllToolCodes();

    this.wellList = this._internalUserCommonService.internalWellListArr;
    const wells = this._internalUserCommonService.internalWellListArr
    for (let i = 0; i < wells.length; i++) {
      this.list.push({
        key: i.toString(),
        title: wells[i].Name
      });
    }

    this.wellForm = this.initWellForm();

    this.wellForm.get('LockedBy')!.disable();

    // Subscribe to changes in the Locked control
    this.wellForm.get('Locked')!.valueChanges.subscribe(locked => {
      if (!locked) {
        this.wellForm.get('LockedBy')!.setValue(''); // Clear value when unchecked
      }

      if (locked === false) {
        this.wellForm.get('LockedBy')!.disable();
      } else {
        this.wellForm.get('LockedBy')!.enable();
      }
    });
  }

  private initWellForm() {
    const form = this.fb.group({
      Name: [{ value: '', disabled: true }],
      Company: [{ value: '', disabled: true }],
      LockedBy: [{ value: '', disabled: true }],
      Locked: [false],
      Archived: [false]

    })

    return form;
  }

  public searchWells(event: Event, key: string): void {
    const searchText = (event.target as HTMLInputElement).value.toLowerCase();
    this.wellList = this._internalUserCommonService.internalWellListArr.filter(data => {
      return data[key] && data[key].toLowerCase().includes(searchText);
    });
  }

  /**
   * Refreshes the well list by fetching fresh data from the server
   */
  public refreshWellList(): void {
    const currentSearchText = this.searchText.toLowerCase();
    
    // Call the service method to reload wells from server
    this._internalUserCommonService.internalUserWellList();
    
    // Subscribe to wellListUpdated event to refresh local list after data loads
    const subscription = this._internalUserCommonService.wellListUpdated
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => {
        // Reapply current search filter if any
        if (currentSearchText) {
          this.wellList = this._internalUserCommonService.internalWellListArr.filter(data => {
            return data['Name'] && data['Name'].toLowerCase().includes(currentSearchText);
          });
        } else {
          this.wellList = [...this._internalUserCommonService.internalWellListArr];
        }
        
        // Refresh the list for transfer items
        this.list = [];
        const wells = this._internalUserCommonService.internalWellListArr;
        for (let i = 0; i < wells.length; i++) {
          this.list.push({
            key: i.toString(),
            title: wells[i].Name
          });
        }
        
        this.cdr.detectChanges();
        subscription.unsubscribe();
        
        this._notification.success('Refresh Complete', 'Well list updated successfully', {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
      });
  }

  sortTableData(params: NzTableQueryParams, variable: string): void {
    const { sort } = params;
    const currentSort = sort.find((item) => item.value !== null);
    this.sortColumn = (currentSort && currentSort.key) || null;
    this.sortOrder = (currentSort && currentSort.value) || null;
    this.sort(variable);
    this.cdr.detectChanges();
  }

  sort(variable: string): void {
    if (this.sortColumn) {
      const data = this[variable].sort((a, b) => {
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
      this[variable] = _.cloneDeep(data);

    }
  }

  isDate(value: any): boolean {
    return value instanceof Date || /^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(\.\d{3})?Z$/.test(value);
  }

  onResizemanagement({ width }: NzResizeEvent, FriendlyName: string): void {
    this._adminJsonService.managementHeaders = this._adminJsonService.managementHeaders.map(header => {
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

  public onWellManagementEdit(modal: string, rowData, form: string) {
    this.onEditClick(modal, rowData, form)
  }

  private onEditClick(modal: string, rowData, form: string): void {

    // Store reference to original well data
    this.originalWellData = rowData;

    // Create a new object to store formatted values without modifying rowData
    const formattedRowData = { ...rowData };

    // Format latitude and longitude values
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

    // Set the formatted row data to selectedRow
    this.selectedRow = formattedRowData;

    const controls = this[form].controls;
    this[modal] = !this[modal];

    Object.keys(controls).forEach(key => {
      if (['MaxLatitude', 'MinLatitude', 'MaxLongitude', 'MinLongitude'].includes(key)) {
        this[form].controls[key].setValue(formattedRowData[key]);
      } else {
        this[form].controls[key].setValue(formattedRowData[key]);
      }

      if (key === "Locked" && formattedRowData[key] === false) {
        this[form].get(key).setValue(formattedRowData[key]);
        // this[form].get(key).disable();
      } else {
        this[form].get(key).setValue(formattedRowData[key]);
      }
    });
  }

  onDeleteWell(id: string, index, Name) {
    let i = this._internalUserCommonService.internalWellListArr.findIndex((x) => x.Id == id);
    this.deleteData("/wells/DeleteWell", id, "Well Deleted Successfully", response => {
      if (response) {
        if (i > -1) {

          this._internalUserCommonService.internalWellListArr.splice(i, 1);
          const searchValue = this.searchText.toLowerCase();
          this.wellList = this._internalUserCommonService.internalWellListArr.filter(item =>item['Name'] && item['Name'].toLowerCase().includes(searchValue));
          //this.wellList = [...this._internalUserCommonService.internalWellListArr];
          this.cdr.detectChanges();
          //this.searchText = '';
        }

      }
    });
  }

  private deleteData(endpoint: string, id: string, successMessage: string, successCallback: (data: any) => void) {
    loadingServiceShow(1, 'addwellbtn', true, 'Deleting Well');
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

  public handleModalCancel(modal: string, form?: string) {
    this[modal] = false;
    this.addNewData = false;
    this.selectedRow = null;
    this.originalWellData = null;
    this.showManagementModal = false;
  }

  public onSaveWell(form: any) {
    const payload = this.OnSaveForm(form);
    payload.LockedBy = payload.Locked ? this._commonService.userInfo.email.toLowerCase() : "";
    
    // Check if the Archived status changed from false to true
    const wasArchived = this.originalWellData?.Archived || false;
    const isNowArchived = payload.Archived || false;
    const shouldArchive = !wasArchived && isNowArchived;
    
    if (shouldArchive) {
      // When archiving: sync to archive DB first, then delete from main DB
      this.archiveAndDeleteWell(payload);
    } else {
      // Normal update (not archiving)
      this.postData("/wells/SaveWellInfo", payload, "Updating Well", data => {
        // Update the local wellList for the admin table UI
        this.wellList = this.wellList.map(well =>
          well.Id === payload.Id ? { ...well, ...payload } : well
        );

        // Update only the specific well in-place (preserves all other wells and their dashboard state)
        const idx = this._internalUserCommonService.internalWellListArr.findIndex(w => w.Id === payload.Id);
        if (idx !== -1) {
          this._internalUserCommonService.internalWellListArr[idx] = {
            ...this._internalUserCommonService.internalWellListArr[idx],
            ...payload
          };
        }
      });
    }
    
    this.showManagementModal = false
  }

  MapWell(well: Well, form: UntypedFormGroup, email: string): void {
    well.Locked = form.controls['Locked'] ? form.controls['Locked'].value : false;
    well.LockedBy = form.controls['LockedBy'] ? form.controls['LockedBy'].value : null;
    well.Archived = form.controls['Archived'] ? form.controls['Archived'].value : false;
  }

private OnSaveForm(form: string) {
  const controls = this[form].controls;
  const currentDate = new Date();
  const iso8601String = currentDate.toISOString();

  // Copy all well properties except arrays (to avoid circular references)
  let payload: any = {};
  
  for (let key in this.originalWellData) {
    if (this.originalWellData.hasOwnProperty(key)) {
      const value = this.originalWellData[key];
      if (!Array.isArray(value)) {
        payload[key] = value;
      }
    }
  }
  
  payload.LastEditedBy = this._commonService.userInfo.email.toLowerCase();
  payload.LastEditedTime = iso8601String;

  if (this.addNewData) {
    payload.CreatedBy = this._commonService.userInfo.email.toLowerCase();
  }

  Object.keys(controls).forEach(key => {
    payload[key] = controls[key].value;
  });

  return payload;
}


  private postData(endpoint: string, payload: any, successMessage: string, successCallback: (data: any) => void) {
    loadingServiceShow(1, 'addwellbtn', true, 'Updating Well');
    this._communicationService.postAdmin(endpoint, payload).pipe(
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

  onObserStationChange(id: string): void {
    const form = this.wellForm;
    const wellStation = this._adminJsonService.wellStations;
    const filterwellStation = wellStation.find(station => {
      return station.Id === id;
    })

  }

  public isSelected(rowData: any): boolean {
    return this.selectedManagementData.includes(rowData);
  }

  public onSelectRow(event: MouseEvent, rowData: any, rowIndex: number): void {
    if (!(event.ctrlKey || event.shiftKey)) {
      this.clearSelection();
    }
    this.clearSelection();
    this.selectedManagementData.push(rowData);
    this.lastSelectedRow = rowIndex;
  }

  public clearSelection(): void {
    this.selectedManagementData = [];
    this.lastSelectedRow = null;
  }

  ngOnDestroy(): void {
    this.destroy$.next(true);
    this.destroy$.complete();
  }

  scrollToIndex(index: number): void {
    this.nzTableComponent?.cdkVirtualScrollViewport?.scrollToIndex(index);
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

  private archiveAndDeleteWell(payload: any): void {
    loadingServiceShow(1, 'addwellbtn', true, 'Archiving Well...');
    
    this._communicationService.postAdmin("/wells/SaveWellInfo", payload).pipe(
      catchError(error => {
        loadingServiceHide('addwellbtn');
        this._notification.error('Archive Failed', error.message, {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 3000,
        });
        return of(null);
      })
    ).subscribe(saveResponse => {
      if (saveResponse && saveResponse.Success) {

        this._communicationService.SyncWellsToArchive(payload.Id).pipe(
          catchError(error => {
            loadingServiceHide('addwellbtn');
            this._notification.error('Archive Failed', error.message, {
              nzClass: 'notification-class',
              nzPlacement: 'topRight',
              nzDuration: 3000,
            });
            return of(null);
          })
        ).subscribe(syncResponse => {
          loadingServiceHide('addwellbtn');
          if (syncResponse && syncResponse.Success === true) {
            this.wellList = this.wellList.filter(well => well.Id !== payload.Id);
            this._internalUserCommonService.internalWellListArr = 
              this._internalUserCommonService.internalWellListArr.filter(well => well.Id !== payload.Id);
            
            this.cdr.detectChanges();
            
            this._notification.success('Archive Complete', 
              syncResponse._messages || `Well "${payload.Name}" has been moved to archive database`, {
              nzClass: 'notification-class',
              nzPlacement: 'topRight',
              nzDuration: 3000,
            });
          } else {
            this._notification.error('Archive Failed', 
              syncResponse?._messages || 'Could not archive well', {
              nzClass: 'notification-class',
              nzPlacement: 'topRight',
              nzDuration: 4000,
            });
          }
        });
      } else {
        loadingServiceHide('addwellbtn');
        this._notification.error('Archive Failed', 
          'Could not mark well as archived', {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 3000,
        });
      }
    });
  }

}
