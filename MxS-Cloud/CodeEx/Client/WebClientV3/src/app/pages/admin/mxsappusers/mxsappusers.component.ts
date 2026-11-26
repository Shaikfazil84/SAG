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
import { NzSelectModule } from 'ng-zorro-antd/select';
import { DraggableModalDirective } from '../../../directives/draggable-modal.directive';

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

export interface MxSAuthUser {
  NetworkId: string;
  EmailId: string;
  IsDeletable: boolean;
  IsActive: boolean;
  AuthRole: string | number;
  DisplayName: string;
  Id?: string;
  CreatedBy?: string;
  CreatedTime?: string;
  LastEditedBy?: string;
  LastEditedTime?: string;
  State?: number;
}

@Component({
  selector: 'app-mxsappusers', 
  standalone: true,
  imports: [CommonModule, NzButtonModule, NzTableModule, NzResizableModule, NzPopconfirmModule, NzModalModule,
      ReactiveFormsModule, NzFormModule, NzInputModule, NzIconModule, NzToolTipModule, NzSelectModule, DraggableModalDirective],
  templateUrl: './mxsappusers.component.html',
  styleUrls: ['./mxsappusers.component.less']
})

export class MxsAppUsersComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();

  public userForm: UntypedFormGroup;
  public mxsAuthUsersData: MxSAuthUser[] = [];
  public selectedMxsAuthUsersData: MxSAuthUser[] = [];
  public sortOrder: string | null = null;
  public sortColumn: string | null = null;
  public lastSelectedRow: number | null = null;
  public mxsAuthUserHeaders: any = [];
  public validateForm: boolean;
  public isEmailValid: boolean = false;
  public isAddMxsUserModalVisible = false;
  public isEditMode = false;
  public currentEditUser: MxSAuthUser | null = null;
  public authRoles: any[] = [
    { label: 'Basic', value: 'Basic' },
    { label: 'Standard', value: 'Standard' },
    { label: 'Full', value: 'Full' }
  ];

  // MWD users table
  public isMwdModal = false; // tracks whether modal is for MWD user add/edit

  /** Regular users (Basic/Standard/Full) */
  get regularUsersData(): MxSAuthUser[] {
    return this.mxsAuthUsersData.filter(u => this.getAuthRoleName(Number(u.AuthRole)) !== 'MWD');
  }

  /** MWD users only */
  get mwdUsersData(): MxSAuthUser[] {
    return this.mxsAuthUsersData.filter(u => this.getAuthRoleName(Number(u.AuthRole)) === 'MWD');
  }

  constructor(private _communicationService: CommunicationService,
    private fb: UntypedFormBuilder,
    private _notification: NzNotificationService,
    public _internalUserCommonService: InternalUserCommonService,
    public _commonService: CommonService) {}

  ngOnInit(): void {
    this.getMxsAuthUsers();
    this.userForm = this.fb.group({
      EmailId: ['', [Validators.required, Validators.email, Validators.pattern(/^[a-zA-Z0-9.!#$%&'*+/=?^_`{|}~-]+@halliburton\.com$/i)]],
      DisplayName: ["", Validators.required],
      AuthRole: ["Basic", Validators.required]
    });
    this.getMxsAuthUserHeaders();
  }

  getMxsAuthUserHeaders() {
    this._communicationService.getAdminHeaders("MxsAuthUserHeaders")
      .pipe(takeUntil(this.destroy$))
      .subscribe(data => {
        this.mxsAuthUserHeaders = data;
      })
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  change(value: boolean): void {}

  onResizeMxsUserTable({ width }: NzResizeEvent, FriendlyName: string): void {
    this.mxsAuthUserHeaders = this.mxsAuthUserHeaders.map(header => {
      if (header.FriendlyName === FriendlyName) {
        return { ...header, ColumnWidth: `${width}` };
      } else {
        return header;
      }
    });
  }

  private fetchData(endpoint: string, successCallback: (data: any) => void) {
    loadingServiceShow(1, 'addwellbtn', true, 'Fetching MaxSurvey Users');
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

  private getMxsAuthUsers() {
    this.fetchData("/mxsauthuserusermanagement/getallmxsauthusers", data => {
      this.mxsAuthUsersData = data;
    });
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

  onCheckMxsUser() {
    let userEmail: string = this.userForm.get('EmailId').value.trim();
    const emailRegex = /^[a-zA-Z0-9.!#$%&'*+/=?^_`{|}~-]+@halliburton\.com$/i;
    
    if (userEmail.includes(' ')) {
      this.userForm.reset();
      this.userForm.controls['AuthRole'].setValue('Basic');
      loadingServiceShow(1, 'addwellbtn', true, 'Checking MaxSurvey User');
      setTimeout(() => {
        this._notification.error('', 'MaxSurvey User doesn\'t exist');
        loadingServiceHide('addwellbtn');
      }, 1000);
      return;
    }

    loadingServiceShow(1, 'addwellbtn', true, 'Checking MaxSurvey User');
    setTimeout(() => {
      if (emailRegex.test(userEmail)) {
        this.userForm.controls["DisplayName"].setValue(userEmail);
      } else {
        this._notification.error('', 'MaxSurvey User doesn\'t exist');
      }
      loadingServiceHide('addwellbtn');
    }, 1000);
  }

  private capitalizeFirstLetter(word: string): string {
    return word.charAt(0).toUpperCase() + word.slice(1);
  }

  updateNameVal(e: any) {
    if (this.userForm.controls['EmailId'].value.length === 0) {
      this.userForm.controls['DisplayName'].setValue("");
    }
  }

  OnAddMxsUser() {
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
    const displayName = form['DisplayName'].value;
    const authRoleString = form['AuthRole'].value;

    // Convert AuthRole string to numeric enum
    let authRoleNumber = 0; // Basic
    if (authRoleString === 'Standard') authRoleNumber = 1;
    else if (authRoleString === 'Full') authRoleNumber = 2;
    else if (authRoleString === 'MWD') authRoleNumber = 3;

    const payload = {
      networkId: emailId.split('@')[0],
      emailId: emailId,
      displayName: displayName,
      authRole: authRoleNumber,
      isDeletable: true,
      isActive: true,
    };

    loadingServiceShow(1, 'addwellbtn', true, 'Adding MaxSurvey User');
    this._communicationService.postAdmin("/mxsauthuserusermanagement/addmxsauthuser", payload).pipe(
      catchError(error => {
        loadingServiceHide('addwellbtn');
        this._internalUserCommonService.errorHandeling(error);
        return of(null);
      })
    ).subscribe(response => {
      loadingServiceHide('addwellbtn');
      if (response && response.Success === true) {
        this.userForm.reset();
        this.userForm.controls['AuthRole'].setValue('Basic');
        this.getMxsAuthUsers();
        this._internalUserCommonService.showSuccessNotification(`Successfully added '${emailId}' as MaxSurvey User`);
        this.isAddMxsUserModalVisible = false;
      } else if (response) {
        this._notification.error('', response._messages, {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
      }
    });
  }

  OnUpdateMxsUser() {
    if (!this.currentEditUser) return;

    const form = this.userForm.controls;
    if (form['EmailId'].value != form['EmailId'].value) {
      this._notification.error('', "Invalid HAL Id!", {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 2000,
      });
      return of(null);
    }

    const emailId = form['EmailId'].value;
    const displayName = form['DisplayName'].value;
    const authRoleString = form['AuthRole'].value;

    // Convert AuthRole string to numeric enum
    let authRoleNumber = 0; // Basic
    if (authRoleString === 'Standard') authRoleNumber = 1;
    else if (authRoleString === 'Full') authRoleNumber = 2;
    else if (authRoleString === 'MWD') authRoleNumber = 3;

    const payload = {
      id: this.currentEditUser.Id,
      networkId: emailId.split('@')[0],
      emailId: emailId,
      displayName: displayName,
      authRole: authRoleNumber,
      isDeletable: this.currentEditUser.IsDeletable,
      isActive: this.currentEditUser.IsActive,
      createdBy: this.currentEditUser.CreatedBy,
      createdTime: this.currentEditUser.CreatedTime,
      lastEditedBy: "System",
      lastEditedTime: new Date().toISOString(),
      state: this.currentEditUser.State || 0
    };

    loadingServiceShow(1, 'addwellbtn', true, 'Updating MaxSurvey User');
    this._communicationService.postAdmin("/mxsauthuserusermanagement/updatemxsauthuser", payload).pipe(
      catchError(error => {
        loadingServiceHide('addwellbtn');
        this._internalUserCommonService.errorHandeling(error);
        return of(null);
      })
    ).subscribe(response => {
      loadingServiceHide('addwellbtn');
      if (response && response.Success === true) {
        this.userForm.reset();
        this.userForm.controls['AuthRole'].setValue('Basic');
        this.getMxsAuthUsers();
        this._internalUserCommonService.showSuccessNotification(`Successfully updated '${emailId}' MaxSurvey User`);
        this.isAddMxsUserModalVisible = false;
        this.isEditMode = false;
        this.currentEditUser = null;
      } else if (response) {
        this._notification.error('', response._messages, {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
      }
    });
  }

  public onDeleteMxsUser(data: MxSAuthUser) {
    const payload = data;
    let userInfo = this._commonService.userInfo;
    let email = userInfo.email.toLowerCase();

    if (payload.EmailId.toLowerCase() === email) {
      this._notification.error('Failed to delete', 'Failed to delete the user. The user selected for deletion is logged into Client on this machine', {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 5000,
      });
      return;
    }

    loadingServiceShow(1, 'addwellbtn', true, 'Deleting MaxSurvey User');
    this._communicationService.postAdmin("/mxsauthuserusermanagement/removemxsauthuser", payload).pipe(
      catchError(error => {
        loadingServiceHide('addwellbtn');
        this._internalUserCommonService.errorHandeling(error);
        return of(null);
      })
    ).subscribe(response => {
      loadingServiceHide('addwellbtn');
      if (response && response.Success === true) {
        this.getMxsAuthUsers();
        this._internalUserCommonService.showSuccessNotification(`Successfully deleted '${payload.EmailId}' from MaxSurvey Users`);
      } else if (response) {
        this._notification.error('', response._messages, {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
      }
    });
  }

  getVariableValue(data: any, variable: string, enumType?: string, subName?: string, IsLatLongFormat?: boolean): any {
    if (data && variable) {
      if ((data[variable] === null || data[variable] === "") && subName) {
        return subName;
      }
      
      // Handle DisplayName - use NetworkId if DisplayName is empty
      if (variable === 'DisplayName' && (!data[variable] || data[variable].trim() === '')) {
        return data['NetworkId'] || '';
      }
      
      // Handle AuthRole enum conversion
      if (variable === 'AuthRole' && typeof data[variable] === 'number') {
        return this.getAuthRoleName(data[variable]);
      }
      
      // Handle capitalization of boolean values
      if (typeof data[variable] === 'boolean') {
        return data[variable] ? 'True' : 'False';
      }
      return data[variable];
    }
    return null;
  }

  // Convert AuthRole number to display name
  getAuthRoleName(authRoleNumber: number): string {
    switch(authRoleNumber) {
      case 0: return 'Basic';
      case 1: return 'Standard';
      case 2: return 'Full';
      case 3: return 'MWD';
      default: return 'Basic';
    }
  }

  showAddMxsUserModal(): void {
    this.isEditMode = false;
    this.currentEditUser = null;
    this.isMwdModal = false;
    this.userForm.reset();
    this.userForm.controls['AuthRole'].setValue('Basic');
    this.isAddMxsUserModalVisible = true;
  }

  showEditMxsUserModal(user: MxSAuthUser): void {
    this.isEditMode = true;
    this.currentEditUser = user;
    this.isMwdModal = this.getAuthRoleName(Number(user.AuthRole)) === 'MWD';
    this.userForm.patchValue({
      EmailId: user.EmailId,
      DisplayName: user.DisplayName || user.NetworkId,
      AuthRole: this.getAuthRoleName(Number(user.AuthRole))
    });
    this.isAddMxsUserModalVisible = true;
  }

  showAddMwdUserModal(): void {
    this.isEditMode = false;
    this.currentEditUser = null;
    this.isMwdModal = true;
    this.userForm.reset();
    this.userForm.controls['AuthRole'].setValue('MWD');
    this.isAddMxsUserModalVisible = true;
  }
  
  closeAddMxsUserModal(): void {
    this.isAddMxsUserModalVisible = false;
    this.isEditMode = false;
    this.isMwdModal = false;
    this.currentEditUser = null;
    this.userForm.reset();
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
        this.userForm.get('DisplayName').setValue(this.getUserName(firstWord));
        this.isEmailValid = true;
      } else {
        this.isEmailValid = false;
        this._notification.error('', 'MaxSurvey User doesn\'t exist');
      }
      event.preventDefault(); // Prevent the default paste behavior
    }
  }

  public isSelected(rowData: any): boolean {
    return this.selectedMxsAuthUsersData.includes(rowData);
  }

  public onSelectRow(event: MouseEvent, rowData: any, rowIndex: number): void {
    if (!(event.ctrlKey || event.shiftKey)) {
      this.clearSelection();
    }
    this.clearSelection();
    this.selectedMxsAuthUsersData.push(rowData);
    this.lastSelectedRow = rowIndex;
  }

  public clearSelection(): void {
    this.selectedMxsAuthUsersData = [];
    this.lastSelectedRow = null;
  }
}
