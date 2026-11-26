import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, ViewChild } from '@angular/core';
import { ReactiveFormsModule, UntypedFormBuilder, UntypedFormGroup, Validators } from '@angular/forms';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { NzResizableModule, NzResizeEvent } from 'ng-zorro-antd/resizable';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { v4 as guid } from 'uuid';
import * as _ from 'lodash';
import { NzTableComponent, NzTableModule, NzTableQueryParams } from 'ng-zorro-antd/table';
import { Subject, catchError, of, takeUntil } from 'rxjs';
import { BgsWebsite } from 'src/app/models/Admin/BgsWebsite';
import { CommonService } from 'src/app/services/common.service';
import { CommunicationService } from 'src/app/services/communication.service';
import { PayloadEncryptionService } from 'src/app/services/payload-encryption.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { AdminJsonService } from 'src/app/services/admin-json.service';
import { NzPageHeaderModule } from 'ng-zorro-antd/page-header';
import { NzToolTipModule } from 'ng-zorro-antd/tooltip';
import { DraggableModalDirective } from '../../../directives/draggable-modal.directive';

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

@Component({
  selector: 'app-bgs-website',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, NzResizableModule, NzTableModule, NzInputModule, NzButtonModule,
    NzPopconfirmModule, NzModalModule, NzFormModule, NzSelectModule, NzIconModule, NzPageHeaderModule, NzToolTipModule, DraggableModalDirective],
  templateUrl: './bgs-website.component.html',
  styleUrl: './bgs-website.component.less'
})
export class BgsWebsiteComponent {

  @ViewChild('virtualTable', { static: false }) nzTableComponent?: NzTableComponent<any>;
  private destroy$ = new Subject<boolean>();
  public bgsWebsiteForm: UntypedFormGroup;

  public selectedRow: any;
  public selectedBgsWebsiteData: BgsWebsite[] = [];
  public searchText: string = '';
  public sortColumn: string | null = null;
  public sortOrder: string | null = null;
  public BgsWebsiteModalTitle: string = 'Add BGS WebSite Info'
  public precondarr: Array<any> = Array<any>();
  public lastSelectedRow: number | null = null;
  public addNewData: boolean = false;
  public testBgsSuccess: boolean = false;
  public showBgsEditModal: boolean = false;

  constructor(
    public _internalUserCommonService: InternalUserCommonService,
    private _communicationService: CommunicationService,
    private fb: UntypedFormBuilder,
    private _notification: NzNotificationService,
    private cdr: ChangeDetectorRef,
    private _commonService: CommonService,
    public _adminJsonService: AdminJsonService,
    private _payloadEncryptionService: PayloadEncryptionService
  ) {
  }

  ngOnInit(): void {
    this.bgsWebsiteForm = this.initBgsWebsiteForm();
  }

  private initBgsWebsiteForm() {
    const form = this.fb.group({
      Websitename: ["", [Validators.required]],
      Websiteurl: ["", [Validators.required, Validators.pattern(/^https?:\/\/(www\.)?[\da-z.-]+\.[a-z.]{2,6}(\/[\w .-]*)*\/?$/i)]],
      Username: ["", Validators.required],
      Password: ["", [Validators.required,]],
      SiteStatus: ['Standby']
    })
    return form;
  }

  onKeyDown(event: KeyboardEvent) {
    if (event.key) {
      this.testBgsSuccess = false
    }
  }

  public search(event: Event, key: string, rawVariable: any, variable: any): void {
    variable = this._adminJsonService.bgsWebsiteData;
    rawVariable = this._adminJsonService.bgsWebsiteRawData;
    variable = [...rawVariable];
    const searchText = (event.target as HTMLInputElement).value;
    this._adminJsonService.bgsWebsiteData = variable.filter(data => data[key].toLowerCase().includes(searchText.toLowerCase()))
  }

  public onAddBtn(modal: string) {
    this.bgsWebsiteForm = this.initBgsWebsiteForm();
    this.showBgsEditModal = true
    this.BgsWebsiteModalTitle = 'Add BGS WebSite Info'
    this[modal] = true;
    this.addNewData = true;

  }

  sortTableData(params: NzTableQueryParams, variable: any): void {
    variable = this._adminJsonService.bgsWebsiteData;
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
      this._adminJsonService.bgsWebsiteData = _.cloneDeep(data);

    }
  }

  isDate(value: any): boolean {
    return value instanceof Date || /^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(\.\d{3})?Z$/.test(value);
  }

  onResizebgs({ width }: NzResizeEvent, FriendlyName: string): void {
    this._adminJsonService.bgsTableHeaders = this._adminJsonService.bgsTableHeaders.map(header => {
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

  public onBgsEditClick(modal: string, rowData: BgsWebsite, form: string) {
    this.onEditClick(modal, rowData, form)
  }

  private onEditClick(modal: string, rowData, form: string): void {

    this.BgsWebsiteModalTitle = 'Edit BGS WebSite Info';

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
        this[form].get(key).disable();
      } else {
        this[form].get(key).setValue(formattedRowData[key]);
      }
    });
  }

  public deleteBgs(id: string, BGSWebSiteName: string, SiteStatus: string) {
    if (SiteStatus === "Active") {

      this._notification.error('', 'You cannot delete an active BGS WebSite', {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 5000,
      });
      return;
    }
    if (id) {
      this.deleteData(`/observatories/website`, id, BGSWebSiteName, "BGS WebSite Deleted Successfully", response => {
        if (response) {
          // this._adminJsonService.getBgsWebsite();
          this._adminJsonService.bgsWebsiteData = this._adminJsonService.bgsWebsiteData.filter(
            site => site.Id !== id
          );
        }
      })
    }
  }

  private deleteData(endpoint: string, id: string, BGSWebSiteName: string, successMessage: string, successCallback: (data: any) => void) {
    loadingServiceShow(1, 'addwellbtn', true, `Deleting BGS WebSite '${BGSWebSiteName}'`);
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

  public onBgsModalCancel(modal: string) {
    this.handleModalCancel(modal, 'bgsWebsiteForm')
    this.testBgsSuccess = false;
  }

  public handleModalCancel(modal: string, form?: string) {
    this[modal] = false;
    this.selectedRow = null;
    this.addNewData = false;
    if (form) {
      this.bgsWebsiteForm = this.initBgsWebsiteForm();
    }
  }

  public async testBgsConnection(form: string) {
    const payload = this.OnSaveBGSForm(form);
    const websiteUrlPattern = /https?:\/\/([\da-z.-]+)\.([a-z.]{2,})([/\w .-]*)*\/?$/i;
    if (!websiteUrlPattern.test(payload['Websiteurl'])) {
      this._notification.error('', 'Invalid URL:The Format of the URL could not be determined', {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 5000,
      });
      return;
    }

    payload['Password'] = await this._payloadEncryptionService.encrypt(payload['Password']);

    if (payload['WebsiteUrl']) {
      this.postData('/observatories/website/test', payload, 'Verifying Connection', response => {
        if (response) {
          this.testBgsSuccess = true; // Enable save button when connection test succeeds
        }
      })
      return;
    }

    if (!payload['Websitename']) {
      this.postData('/observatories/website/test', payload, 'Verifying Connection', response => {
        if (response) {
          this.testBgsSuccess = true;
        }
      })
      return;
    }

    this.postData('/observatories/website/test', payload, 'Verifying Connection', response => {
      if (response) {
        this.testBgsSuccess = true;
      }
    })
  }

  private OnSaveBGSForm(form: string) {
    const controls = this[form].controls;
    const currentDate = new Date();
    const iso8601String = currentDate.toISOString();

    let payload = {
      ...this.selectedRow,
      Id: this.selectedRow ? this.selectedRow.Id : "00000000-0000-0000-0000-000000000000",
      LastEditedBy: this._commonService.userInfo.email.toLowerCase(),
      LastEditedTime: iso8601String,
    };

    if (this.addNewData) {
      payload["CreatedBy"] = this._commonService.userInfo.email.toLowerCase();
    }

    Object.keys(controls).forEach(key => {
      payload[key] = controls[key].value;
    });

    return payload;
  }

  private postData(endpoint: string, payload: any, successMessage: string, successCallback: (data: any) => void) {
    loadingServiceShow(1, 'addwellbtn', true, 'Verifying Test Connection');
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

  public async onSaveBgs(form: string) {
    loadingServiceShow(1, 'addwellbtn', true, `Updating BGS WebSite`);
    const payload = this.OnSaveFormData(form)
    payload['Password'] = await this._payloadEncryptionService.encrypt(payload['Password']);

    this.updateData('/observatories/website', payload, 'BGS WebSite Added Successfully', response => {
      if (response) {
        this.searchText = '';
        this._adminJsonService.getBgsWebsite();
        this.showBgsEditModal = false;
        loadingServiceHide('addwellbtn');
      }
    })
    this.testBgsSuccess = false;
    if (this.bgsWebsiteForm) {
      this.bgsWebsiteForm.reset();
      this.selectedRow = [];
    }
  }

  private updateData(endpoint: string, payload: any, successMessage: string, successCallback: (data: any) => void) {
    loadingServiceShow(1, 'addwellbtn', true, 'Updating BGS WebSite');
    this._communicationService.updateAdmin(endpoint, payload).pipe(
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

  private OnSaveFormData(form: string) {
    const controls = this[form].controls;
    const currentDate = new Date();
    const iso8601String = currentDate.toISOString();
    const id = this.selectedRow ? this.selectedRow.Id : guid();;
    let payload = {
      ...this.selectedRow,
      Id: id,
      LastEditedBy: this._commonService.userInfo.email.toLowerCase(),
      LastEditedTime: iso8601String,
    };
    if (this.addNewData) {
      payload["CreatedBy"] = this._commonService.userInfo.email.toLowerCase();
    }

    Object.keys(controls).forEach(key => {
      payload[key] = controls[key].value;
    });
    return payload;
  }

  public isSelected(rowData: any): boolean {
    return this.selectedBgsWebsiteData.includes(rowData);
  }

  public onSelectRow(event: MouseEvent, rowData: any, rowIndex: number): void {
    if (!(event.ctrlKey || event.shiftKey)) {
      this.clearSelection();
    }
    this.clearSelection();
    this.selectedBgsWebsiteData.push(rowData);
    this.lastSelectedRow = rowIndex;
  }

  public clearSelection(): void {
    this.selectedBgsWebsiteData = [];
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
