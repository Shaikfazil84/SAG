import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Subject } from 'rxjs';
import { catchError, takeUntil } from 'rxjs/operators';
import { of } from 'rxjs';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzToolTipModule } from 'ng-zorro-antd/tooltip';
import { NzEmptyModule } from 'ng-zorro-antd/empty';
import { UserAccessService, AccessRequest } from '../../../services/user-access.service';

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

@Component({
  selector: 'app-user-access',
  standalone: true,
  imports: [CommonModule, FormsModule, NzTableModule, NzButtonModule, NzInputModule, NzFormModule,
            NzPopconfirmModule, NzTagModule, NzIconModule, NzToolTipModule, NzEmptyModule],
  templateUrl: './user-access.component.html',
  styleUrls: ['./user-access.component.less']
})
export class UserAccessComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();

  // Manual add user
  addEmail = '';
  addEmailError = '';
  isAdding = false;

  // Pending requests
  pendingRequests: AccessRequest[] = [];
  isLoadingRequests = false;

  constructor(
    private userAccessService: UserAccessService,
    private notification: NzNotificationService
  ) {}

  ngOnInit(): void {
    this.loadPendingRequests();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  // --- Manual Add User ---

  validateAddEmail(): boolean {
    this.addEmailError = '';
    if (!this.addEmail || !this.addEmail.trim()) {
      this.addEmailError = 'Please enter an email address.';
      return false;
    }
    const halPattern = /^[a-zA-Z0-9.!#$%&'*+/=?^_`{|}~-]+@halliburton\.com$/i;
    if (!halPattern.test(this.addEmail.trim())) {
      this.addEmailError = 'Only @halliburton.com email addresses are allowed.';
      return false;
    }
    return true;
  }

  addInternalUser(): void {
    if (!this.validateAddEmail()) {
      return;
    }
    this.isAdding = true;
    loadingServiceShow(1, 'useraccess', true, 'Adding user to internal group...');

    this.userAccessService.addInternalUser(this.addEmail.trim()).pipe(
      takeUntil(this.destroy$),
      catchError(error => {
        this.isAdding = false;
        loadingServiceHide('useraccess');
        this.notification.error('', error?.error?.message || 'Failed to add user. Please try again.', {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 3000,
        });
        return of(null);
      })
    ).subscribe(response => {
      this.isAdding = false;
      loadingServiceHide('useraccess');
      if (response) {
        if (response.Success === true) {
          this.notification.success('', `User ${this.addEmail.trim()} has been added to the internal group.`, {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 3000,
          });
          this.addEmail = '';
        } else {
          this.notification.error('', response._messages || response.message || 'Failed to add user.', {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 3000,
          });
        }
      }
    });
  }

  // --- Pending Requests ---

  loadPendingRequests(): void {
    this.isLoadingRequests = true;
    this.userAccessService.getPendingRequests().pipe(
      takeUntil(this.destroy$),
      catchError(error => {
        this.isLoadingRequests = false;
        this.notification.error('', 'Failed to load pending requests.', {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 3000,
        });
        return of(null);
      })
    ).subscribe(response => {
      this.isLoadingRequests = false;
      if (response) {
        this.pendingRequests = response.Data || response || [];
      }
    });
  }

  approveRequest(request: AccessRequest): void {
    loadingServiceShow(1, 'useraccess', true, 'Approving user access...');

    this.userAccessService.approveRequest(request.Id!).pipe(
      takeUntil(this.destroy$),
      catchError(error => {
        loadingServiceHide('useraccess');
        this.notification.error('', error?.error?.message || 'Failed to approve request.', {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 3000,
        });
        return of(null);
      })
    ).subscribe(response => {
      loadingServiceHide('useraccess');
      if (response) {
        if (response.Success === true) {
          this.notification.success('', `Access approved for ${request.Email}.`, {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 3000,
          });
          this.loadPendingRequests();
        } else {
          this.notification.error('', response._messages || response.message || 'Failed to approve request.', {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 3000,
          });
        }
      }
    });
  }

  rejectRequest(request: AccessRequest): void {
    this.userAccessService.rejectRequest(request.Id!).pipe(
      takeUntil(this.destroy$),
      catchError(error => {
        this.notification.error('', 'Failed to reject request.', {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 3000,
        });
        return of(null);
      })
    ).subscribe(response => {
      if (response) {
        this.notification.success('', `Request from ${request.Email} has been dismissed.`, {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 3000,
        });
        this.loadPendingRequests();
      }
    });
  }
}
