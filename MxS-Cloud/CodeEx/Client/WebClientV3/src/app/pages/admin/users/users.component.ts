import { Component, OnInit, OnDestroy } from '@angular/core';
import { ReactiveFormsModule, UntypedFormBuilder, UntypedFormGroup, Validators } from '@angular/forms';
import * as _ from 'lodash';
import { NzTableModule, NzTableQueryParams } from 'ng-zorro-antd/table';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { CommunicationService } from 'src/app/services/communication.service';
import { CommonService } from 'src/app/services/common.service';
import { catchError, takeUntil } from 'rxjs/operators';
import { of, Subject } from 'rxjs';
import { NzResizableModule, NzResizeEvent } from 'ng-zorro-antd/resizable';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { CommonModule } from '@angular/common';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzToolTipModule } from 'ng-zorro-antd/tooltip';
import { DraggableModalDirective } from '../../../directives/draggable-modal.directive';

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

@Component({
  selector: 'app-users', standalone: true,
  imports: [CommonModule,NzButtonModule,NzTableModule,NzResizableModule,NzPopconfirmModule,NzModalModule,
      ReactiveFormsModule,NzFormModule,NzInputModule,NzIconModule,NzToolTipModule,DraggableModalDirective],
  templateUrl: './users.component.html',
  styleUrls: ['./users.component.less']
})

export class UsersComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();

  public userForm: UntypedFormGroup;
  public UsersComponentData: UsersComponent[] = [];
  public UsersComponentRawData: UsersComponent[] = [];
  public selectedUsersComponentData: UsersComponent[] = [];
  public sortOrder: string | null = null;
  public sortColumn: string | null = null;
  public lastSelectedRow: number | null = null;
  public emailid: any;
  public adminData: any[] = [];
  public userHeaders: any = [];
  public validateForm: boolean;
  public isEmailValid: boolean = false;
  public isAddAdminModalVisible = false;

  constructor(private _communicationService: CommunicationService,
    private fb: UntypedFormBuilder,
    private _notification: NzNotificationService,
    public _internalUserCommonService: InternalUserCommonService,
    public _commonService: CommonService) {}

  ngOnInit(): void {
    this.getAdminUsers();
    this.userForm = this.fb.group({
      EmailId: ['', [Validators.required, Validators.email, Validators.pattern(/^[a-zA-Z0-9.!#$%&'*+/=?^_`{|}~-]+@halliburton\.com$/i)]],
      DisplayName: ["", Validators.required],
    })
    this.getUserHeader();
  }

  getUserHeader() {
    this._communicationService.getAdminHeaders("UserHeaders")
      .pipe(takeUntil(this.destroy$))
      .subscribe(data => {
        this.userHeaders = data;
      })
  }

  change(value: boolean): void {}

  onResizeUserTable({ width }: NzResizeEvent, FriendlyName: string): void {
    this.userHeaders = this.userHeaders.map(header => {
      if (header.FriendlyName === FriendlyName) {
        return { ...header, ColumnWidth: `${width}` };
      } else {
        return header;
      }
    });
  }

  private fetchData(endpoint: string, successCallback: (data: any) => void) {
    loadingServiceShow(1, 'addwellbtn', true, 'Fetching Admin User');
    this._communicationService.getAdminData(endpoint).pipe(
      takeUntil(this.destroy$),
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

  private postData(endpoint: string, payload: any, successMessage: string, successCallback: (data: any) => void) {
    // loadingServiceShow(1, 'addwellbtn', true, 'Adding Data');
    this._communicationService.postAdmin(endpoint, payload).pipe(
      takeUntil(this.destroy$),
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

  private getAdminUsers() {
    this.fetchData("/adminusermanagement/getalladminusers", data => {
      this.adminData = data;
    })
  }

  public getUserName(email: string) {
    const username = email.split('@')[0];
    const nameParts = username.split('.');
    if (nameParts.length >= 2) {
      const firstName = this.capitalizeFirstLetter(nameParts[0].trim());
      const lastName = this.capitalizeFirstLetter(nameParts[1].trim());
      return `${firstName} ${lastName}`;
    }
    return email;
  }

  sortTableData(params: NzTableQueryParams, variable: string): void {
    const { sort } = params;
    const currentSort = sort.find((item) => item.value !== null);
    this.sortColumn = (currentSort && currentSort.key) || null;
    this.sortOrder = (currentSort && currentSort.value) || null;
    this.sort(variable);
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

  onCheckUser() {
    let userEmail: string = this.userForm.get('EmailId').value.trim(); // Trim whitespace
    userEmail = userEmail;
    // const emailRegex = /^[a-zA-Z0-9._%+\-\s]+@halliburton\.com$/i;
    const emailRegex = /^[a-zA-Z0-9.!#$%&'*+/=?^_`{|}~-]+@halliburton\.com$/i;
    if (userEmail.includes(' ')) {
      this.userForm.reset();
      loadingServiceShow(1, 'addwellbtn', true, `Checking Admin User`);
      setTimeout(() => {
        this._notification.error('', `Admin User doesn't exist`);
        loadingServiceHide('addwellbtn');
      }, 1000)
      return;
    }

    loadingServiceShow(1, 'addwellbtn', true, `Checking Admin User`);
    setTimeout(() => {
      if (emailRegex.test(userEmail)) {
        this.userForm.controls["DisplayName"].setValue(userEmail);
      } else {
        this._notification.error('', `Admin User doesn't exist`);
      }
      loadingServiceHide('addwellbtn');
    }, 1000);
  }

  private capitalizeFirstLetter(word) {
    return word.charAt(0).toUpperCase() + word.slice(1);
  }

  updateNameVal(e) {
    if (this.userForm.controls['EmailId'].value.length === 0) {
      this.userForm.controls['DisplayName'].setValue("");
    }
  }

  OnAddUser() {
    const form = this.userForm.controls;
    if (form['EmailId'].value != form['DisplayName'].value) {
      this._notification.error('', "Invalid HAL Id!", {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 2000,
      });
      return of(null);
    }

    const emailId = form['EmailId'].value;
    const payload = {
      isDeletable: true,
      EmailId: emailId,
      DisplayName: form['DisplayName'].value
    };

    loadingServiceShow(1, 'addwellbtn', true, 'Adding Admin User');
    this._communicationService.onAddUser(payload)
      .pipe(takeUntil(this.destroy$))
      .subscribe((data: any) => {
      loadingServiceHide('addwellbtn');
      if (data) {
        this.userForm.reset();
        this.getAdminUsers();
        this._internalUserCommonService.showSuccessNotification(`Successfully added '${emailId}' as Admin User`);
      }
    }, (err) => {
      loadingServiceHide('addwellbtn');
      this._internalUserCommonService.errorHandeling(err);
    });

    this.isAddAdminModalVisible = false;
    if (this.userForm) {
      this.userForm.reset();
    }
  }

  public onDeleteUser(data, EmailId: string) {
    const payload = data;
    // let userInfo = JSON.parse(localStorage.getItem('UserInfo'));
    let userInfo = this._commonService.userInfo;
    let email = userInfo.email.toLowerCase();

    if (payload['EmailId'].toLowerCase() === email) {
      this._notification.error('Failed to delete', 'Failed to delete the user.The user selected for deletion is logged into Client on this machine', {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 5000,
      });
      return;
    }

    loadingServiceShow(1, 'addwellbtn', true, 'Deleting Admin User');
    this._communicationService.onRemoveUser(payload)
      .pipe(takeUntil(this.destroy$))
      .subscribe((data: any) => {
      loadingServiceHide('addwellbtn');
      if (data) {
        this.getAdminUsers();
        this._internalUserCommonService.showSuccessNotification(`Successfully deleted '${payload['EmailId']}' from the Admin User`);
      }
    }, (err) => {
      loadingServiceHide('addwellbtn');
      this._internalUserCommonService.errorHandeling(err);
    });

  }

  getVariableValue(data: any, variable: string, enumType?, subName?, IsLatLongFormat?: boolean): any {
    if (data && variable) {
      if ((data[variable] === null || data[variable] === "") && subName) {
        return subName;
      }
      // Handle capitalization of boolean values
      if (typeof data[variable] === 'boolean') {
        return data[variable] ? 'True' : 'False';
      }
      return data[variable];
    }
    return null;
  }

  showAddAdminModal(): void {
    this.userForm.reset();
    this.isAddAdminModalVisible = true;
  }
  
  closeAddAdminModal(): void {
    this.isAddAdminModalVisible = false;
  }

  onPaste(event: ClipboardEvent) {
    const pastedData = event.clipboardData?.getData('text');
    if (pastedData) {
      // Extract the first word
      const firstWord = pastedData.trim().split(' ')[0].trim();
      // Validate if it looks like an email address
      const emailRegex = /^[a-zA-Z0-9.!#$%&'*+/=?^_`{|}~-]+@halliburton\.com$/i;

      if (emailRegex.test(firstWord)) {
        this.userForm.get('EmailId').setValue(firstWord);
        this.isEmailValid = true;
      } else {
        this.isEmailValid = false;
        this._notification.error('', `Admin User doesn't exist`);
      }
      event.preventDefault(); // Prevent the default paste behavior
    }
  }

  public isSelected(rowData: any): boolean {
    return this.selectedUsersComponentData.includes(rowData);
  }

  public onSelectRow(event: MouseEvent, rowData: any, rowIndex: number): void {
    if (!(event.ctrlKey || event.shiftKey)) {
      this.clearSelection();
    }
    this.clearSelection();
    this.selectedUsersComponentData.push(rowData);
    this.lastSelectedRow = rowIndex;
  }

  public clearSelection(): void {
    this.selectedUsersComponentData = [];
    this.lastSelectedRow = null;
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

}