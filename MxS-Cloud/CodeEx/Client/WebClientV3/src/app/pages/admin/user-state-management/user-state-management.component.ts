import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { NzModalModule, NzModalService } from 'ng-zorro-antd/modal';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzDividerModule } from 'ng-zorro-antd/divider';
import { NzAlertModule } from 'ng-zorro-antd/alert';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { CommunicationService } from 'src/app/services/communication.service';
import { UserStateService } from 'src/app/services/user-state.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { authService } from 'src/app/services/auth.service';
import { CommonService } from 'src/app/services/common.service';

@Component({
  selector: 'app-user-state-management',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NzButtonModule,
    NzInputModule,
    NzCardModule,
    NzModalModule,
    NzSpinModule,
    NzFormModule,
    NzInputNumberModule,
    NzIconModule,
    NzDividerModule,
    NzAlertModule,
    NzSelectModule
  ],
  templateUrl: './user-state-management.component.html',
  styleUrls: ['./user-state-management.component.less']
})
export class UserStateManagementComponent {
  // Delete User State
  deleteUserEmail: string = '';
  isDeleteUserLoading: boolean = false;

  // Delete Well State
  deleteWellEmail: string = '';
  deleteWellId: string = '';
  isDeleteWellLoading: boolean = false;
  wellsList: Array<{id: string, name: string}> = [];
  isLoadingWells: boolean = false;

  // Cleanup Old States
  cleanupDaysOld: number = 90;
  isCleanupLoading: boolean = false;

  constructor(
    private communicationService: CommunicationService,
    private notification: NzNotificationService,
    private modal: NzModalService,
    private userStateService: UserStateService,
    private internalUserCommonService: InternalUserCommonService,
    private authSvc: authService,
    private commonService: CommonService
  ) {
    // Auto-populate logged-in user's email
    const userEmail = this.authSvc.userInfo?.email || this.commonService.userInfo?.email || '';
    this.deleteUserEmail = userEmail;
    this.deleteWellEmail = userEmail;
  }

  /**
   * Clear wells list when email changes
   */
  onEmailChange(): void {
    // Clear wells list when email changes
    this.wellsList = [];
    this.deleteWellId = '';
  }

  /**
   * Load wells that have state data for the specified user
   */
  loadWells(): void {
    if (!this.deleteWellEmail || !this.deleteWellEmail.trim()) {
      this.notification.warning('', 'Please enter email address first', { nzPlacement: 'topRight', nzDuration: 3000 });
      return;
    }
    
    // Clear previous wells list
    this.wellsList = [];
    this.deleteWellId = '';
    this.isLoadingWells = true;
    
    // Call API to get only wells with state data for this user
    this.communicationService.getWellsWithState(this.deleteWellEmail).subscribe({
      next: (response: any) => {
        this.isLoadingWells = false;
        if (response.Success === true || response.Success === 'true') {
          const wells = response.Data || response.data || [];
          this.wellsList = wells.map((well: any) => ({
            id: well.wellId || well.WellId,
            name: well.wellName || well.WellName || well.wellId
          }));
          
          if (this.wellsList.length === 0) {
            this.notification.info('', 'No wells with state data found for this user', { nzPlacement: 'topRight', nzDuration: 3000 });
          }
        } else {
          const errorMsg = response._messages?.[0] || response.message || 'Failed to load wells';
          this.notification.warning('', errorMsg, { nzPlacement: 'topRight', nzDuration: 3000 });
        }
      },
      error: (error) => {
        this.isLoadingWells = false;
        const errorMsg = error.error?._messages?.[0] || error.error?.message || 'Error loading wells with state data';
        this.notification.error('', errorMsg, { nzPlacement: 'topRight', nzDuration: 3000 });
      }
    });
  }

  /**
   * Delete all state for a user (Global + All Wells)
   */
  deleteUserState(): void {
    if (!this.deleteUserEmail || !this.deleteUserEmail.trim()) {
      this.notification.warning('', 'Please enter a valid email address', { nzPlacement: 'topRight', nzDuration: 3000 });
      return;
    }

    this.modal.confirm({
      nzTitle: 'Confirm Delete User State',
      nzContent: `Are you sure you want to delete ALL state for user:<br><br>
                  <strong>${this.deleteUserEmail}</strong><br><br>
                  This will remove all global preferences and well-specific preferences.<br><br>
                  <span style="color: #faad14;">⚠ This action cannot be undone!</span>`,
      nzOkText: 'Yes',
      nzCancelText: 'No',
      nzOnOk: () => this.confirmDeleteUserState()
    });
  }

  private confirmDeleteUserState(): void {
    this.isDeleteUserLoading = true;

    this.communicationService.deleteUserState(this.deleteUserEmail).subscribe({
      next: (response: any) => {
        this.isDeleteUserLoading = false;
        if (response.Success === true || response.Success === 'true') {
          const successMsg = response._messages?.[0] || response.message || 'User state deleted successfully';
          this.notification.success('', successMsg, { nzPlacement: 'topRight', nzDuration: 3000 });
          
          // Clear client-side cache
          this.clearUserClientCache(this.deleteUserEmail);
          
          this.deleteUserEmail = '';
        } else {
          const errorMsg = response._messages?.[0] || response.message || response.errorMessage || 'Failed to delete user state';
          this.notification.warning('', errorMsg, { nzPlacement: 'topRight', nzDuration: 3000 });
        }
      },
      error: (error) => {
        this.isDeleteUserLoading = false;
        const errorMsg = error.error?._messages?.[0] || error.error?.message || error.error?.errorMessage || 'No state found for this user';
        this.notification.error('', errorMsg, { nzPlacement: 'topRight', nzDuration: 3000 });
      }
    });
  }

  /**
   * Delete state for a specific well
   */
  deleteWellState(): void {
    if (!this.deleteWellEmail || !this.deleteWellEmail.trim()) {
      this.notification.warning('', 'Please enter a valid email address', { nzPlacement: 'topRight', nzDuration: 3000 });
      return;
    }

    if (!this.deleteWellId || !this.deleteWellId.trim()) {
      this.notification.warning('', 'Please select a well', { nzPlacement: 'topRight', nzDuration: 3000 });
      return;
    }

    const selectedWell = this.wellsList.find(w => w.id === this.deleteWellId);
    const wellDisplay = selectedWell ? selectedWell.name : this.deleteWellId;

    this.modal.confirm({
      nzTitle: 'Confirm Delete Well State',
      nzContent: `Are you sure you want to delete well state?<br><br>
                  <strong>Email:</strong> ${this.deleteWellEmail}<br>
                  <strong>Well:</strong> ${wellDisplay}<br><br>
                  Note: User's global preferences will remain intact.<br><br>
                  <span style="color: #faad14;">⚠ This action cannot be undone!</span>`,
      nzOkText: 'Yes',
      nzCancelText: 'No',
      nzOnOk: () => this.confirmDeleteWellState()
    });
  }

  private confirmDeleteWellState(): void {
    this.isDeleteWellLoading = true;

    this.communicationService.deleteWellState(this.deleteWellEmail, this.deleteWellId).subscribe({
      next: (response: any) => {
        this.isDeleteWellLoading = false;
        if (response.Success === true || response.Success === 'true') {
          const successMsg = response._messages?.[0] || response.message || 'Well state deleted successfully';
          this.notification.success('', successMsg, { nzPlacement: 'topRight', nzDuration: 3000 });
          
          // Clear client-side cache for this well
          this.clearWellClientCache(this.deleteWellId);
          
          this.deleteWellEmail = '';
          this.deleteWellId = '';
        } else {
          const errorMsg = response._messages?.[0] || response.message || response.errorMessage || 'Failed to delete well state';
          this.notification.warning('', errorMsg, { nzPlacement: 'topRight', nzDuration: 3000 });
        }
      },
      error: (error) => {
        this.isDeleteWellLoading = false;
        const errorMsg = error.error?._messages?.[0] || error.error?.message || error.error?.errorMessage || 'No state found for this well';
        this.notification.error('', errorMsg, { nzPlacement: 'topRight', nzDuration: 3000 });
      }
    });
  }

  /**
   * Cleanup old states not updated in X days
   */
  cleanupOldStates(): void {
    if (!this.cleanupDaysOld && this.cleanupDaysOld !== 0) {
      this.notification.warning('', 'Please enter a valid number of days', { nzPlacement: 'topRight', nzDuration: 3000 });
      return;
    }

    if (this.cleanupDaysOld < 0) {
      this.notification.warning('', 'Days must be a positive number', { nzPlacement: 'topRight', nzDuration: 3000 });
      return;
    }

    this.modal.confirm({
      nzTitle: 'Confirm Cleanup Old States',
      nzContent: `This will remove YOUR old states that haven't been updated in the last:<br><br>
                  <strong style="font-size: 18px;">${this.cleanupDaysOld} ${this.cleanupDaysOld === 1 ? 'day' : 'days'}</strong><br><br>
                  This only affects your own preferences and helps maintain performance.<br><br>
                  <span style="color: #faad14;">⚠ This action cannot be undone!</span>`,
      nzOkText: 'Yes',
      nzCancelText: 'No',
      nzOnOk: () => this.confirmCleanupOldStates()
    });
  }

  private confirmCleanupOldStates(): void {
    this.isCleanupLoading = true;
    const userEmail = this.authSvc.userInfo?.email || this.commonService.userInfo?.email || '';

    this.communicationService.cleanupOldStates(userEmail, this.cleanupDaysOld).subscribe({
      next: (response: any) => {
        this.isCleanupLoading = false;
        if (response.Success === true || response.Success === 'true') {
          const deletedCount = response.Data || response.result || 0;
          const successMsg = response._messages?.[0] || response.message || `Successfully cleaned up ${deletedCount} old state record(s)`;
          this.notification.success('', successMsg, { nzPlacement: 'topRight', nzDuration: 3000 });
          
          // Clear client-side cache after cleanup
          this.clearClientCacheAfterCleanup();
        } else {
          const errorMsg = response._messages?.[0] || response.message || response.errorMessage || 'Failed to cleanup old states';
          this.notification.warning('', errorMsg, { nzPlacement: 'topRight', nzDuration: 3000 });
        }
      },
      error: (error) => {
        this.isCleanupLoading = false;
        const errorMsg = error.error?._messages?.[0] || error.error?.message || error.error?.errorMessage || 'You have no old Well states to cleanup';
        this.notification.error('', errorMsg, { nzPlacement: 'topRight', nzDuration: 3000 });
      }
    });
  }

  /**
   * Clear client-side cache for a user (localStorage + in-memory)
   */
  private clearUserClientCache(email: string): void {
    try {
      // Clear ALL localStorage (global + well-specific)
      localStorage.removeItem('mxs_user_state');
      localStorage.removeItem('listOfPinnedWells');
      
      // Clear all well states
      const keysToRemove: string[] = [];
      for (let i = 0; i < localStorage.length; i++) {
        const key = localStorage.key(i);
        if (key && key.startsWith('mxs_well_state_')) {
          keysToRemove.push(key);
        }
      }
      keysToRemove.forEach(key => localStorage.removeItem(key));
      
      // Clear global column settings (user-based)
      localStorage.removeItem('runsHeaders');
      localStorage.removeItem('solutionsHeaders');
      localStorage.removeItem('planHeaders');
      localStorage.removeItem('originalsHeaders');
      localStorage.removeItem('correctedSurveyHeaders');
      localStorage.removeItem('surveys_globalColumnLayout');
      
      // Clear other user-specific data
      localStorage.removeItem('exportTemplate');
      localStorage.removeItem('importTemplate');
      localStorage.removeItem('correctedSurveyHeaders');
      localStorage.removeItem('originalsSurveysHeadersArray');
      localStorage.removeItem('selectedTheme');
      localStorage.removeItem('uiSettings'); // Dashboard view/layout settings
      localStorage.removeItem('dashboardView'); // Legacy key
      
      // Reload page after a short delay to ensure clean state
      setTimeout(() => {
        window.location.reload();
      }, 2500);
    } catch (error) {
      console.error('Error clearing user cache:', error);
    }
  }

  /**
   * Clear client-side cache for a specific well (ONLY well-specific settings)
   */
  private clearWellClientCache(wellId: string): void {
    try {
      // Clear ONLY well-specific localStorage (NOT global column settings)
      const wellKey = `mxs_well_state_${wellId}`;
      localStorage.removeItem(wellKey);
      
      // DO NOT clear global column settings like:
      // - runsHeaders, solutionsHeaders, planHeaders (these are user-based, not well-based)
      // - These should persist across all wells
      
      // Reload page after a short delay to ensure clean state
      setTimeout(() => {
        window.location.reload();
      }, 2500);
    } catch (error) {
      console.error('Error clearing well cache:', error);
    }
  }

  /**
   * Helper method to clear a well from a headers array in localStorage
   */
  private clearWellFromHeadersArray(storageKey: string, wellId: string): void {
    // This method is no longer needed - keeping for backward compatibility
  }

  /**
   * Clear all client-side cache after cleanup operation
   */
  private clearClientCacheAfterCleanup(): void {
    try {
      // Clear only well-specific localStorage (old well states)
      const keysToRemove: string[] = [];
      for (let i = 0; i < localStorage.length; i++) {
        const key = localStorage.key(i);
        if (key && key.startsWith('mxs_well_state_')) {
          keysToRemove.push(key);
        }
      }
      keysToRemove.forEach(key => localStorage.removeItem(key));
      
      // DO NOT clear global column settings (runsHeaders, solutionsHeaders, etc.)
      // These are user-based and should persist
      
      // Reload page after a short delay to ensure clean state
      setTimeout(() => {
        window.location.reload();
      }, 2500);
    } catch (error) {
      console.error('Error clearing cache after cleanup:', error);
    }
  }
}
