import { Component, inject, OnDestroy, OnInit } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { environment } from '../../../environments/environment';
import { MxSASAModeEnum } from '../../enums/MxSASAModeEnum';
import { MxSASAStatusEnum } from '../../enums/MxSASAStatusEnum';
import { MxSWellStatus } from '../../enums/MxSWellStatus';
import { CommonService } from '../../services/common.service';
import { CommunicationService } from '../../services/communication.service';
import { ExternalUserCommonService } from '../../services/external-user-common.service';
import { InternalUserCommonService } from '../../services/internal-user-common.service';
import { SignalRService } from '../../services/signalr.service';
import { MxsAuthorizationService } from '../../services/mxs-authorization.service';
import { authService } from '../../services/auth.service';
import { SidebarService } from './sidebar.service';
import { OktaAuthStateService, OKTA_AUTH } from '@okta/okta-angular';
import { NzLayoutModule } from 'ng-zorro-antd/layout';
import { NzMenuModule } from 'ng-zorro-antd/menu';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { CommonModule } from '@angular/common';
import { NzModalRef, NzModalService } from 'ng-zorro-antd/modal';
import { Observable, Subject, of, combineLatest } from 'rxjs';
import { map, startWith, takeUntil } from 'rxjs/operators';
import OktaAuth from '@okta/okta-auth-js';

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);


@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [NzLayoutModule,NzMenuModule,NzIconModule,RouterLink,CommonModule],
  templateUrl: './sidebar.component.html',
  styleUrl: './sidebar.component.less'
})
export class SidebarComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();
  public serverConnectionLight: boolean = false;
  public isOpenWellPageIsActive : boolean = false
  public environment = environment
  public wellStatusList = MxSWellStatus;
  public ASAStatusEnum = MxSASAStatusEnum;
  public ASAModeEnum = MxSASAModeEnum;
  public WellStatus = MxSWellStatus;
  public wellUpdatedConfirmModal?: NzModalRef;
  public isAuthorized$: Observable<boolean>;

  private oktaStateService = inject(OktaAuthStateService);
  private oktaAuth = inject(OKTA_AUTH);

  constructor(public _commonService: CommonService,
    public _externalUserCommonService: ExternalUserCommonService,
    public _internalUserCommonService: InternalUserCommonService,  
    public _communicationService: CommunicationService,
    public signalRService : SignalRService,
    public sidebarservice: SidebarService,
    private modal: NzModalService,
    private router: Router,
    public mxsAuthService: MxsAuthorizationService,
    private authSvc: authService) {
    
    // Helper function to decode token and check if external user
    const checkIfExternalUser = (): boolean => {
      try {
        // Try to get token directly from Okta
        const idToken = this.oktaAuth.getIdToken();
        if (idToken) {
          // Decode the JWT token
          const tokenParts = idToken.split('.');
          if (tokenParts.length === 3) {
            const payload = JSON.parse(atob(tokenParts[1]));
            const email = payload.email || '';
            const isExternal = email && !email.toLowerCase().includes('@halliburton.com');
            return isExternal;
          }
        }
        
        // Fallback to service flags if token not available
        const userEmail = this.authSvc.userInfo?.email || this._commonService.userInfo?.email || '';
        const isExternalByEmail = userEmail && !userEmail.toLowerCase().includes('@halliburton.com');
        return this._commonService.isExternalUser || isExternalByEmail;
      } catch (error) {
        console.error('[Sidebar Constructor] Error checking user type:', error);
        return false;
      }
    };

    // Create a reactive observable that waits for authentication and then checks user type
    // This ensures we wait for the token to be available before making decisions
    this.isAuthorized$ = this.oktaStateService.authState$.pipe(
      map(authState => {
        // If not authenticated, don't show
        if (!authState?.isAuthenticated) {
          return false;
        }
        
        // Check if user is external NOW (after token is available)
        const isExternal = checkIfExternalUser();
        if (isExternal) {
          // External users always authorized
          return true;
        }
        
        // For internal users, return false and let the authorization service handle it
        return false;
      })
    );

    // For internal users, merge with authorization service observable
    this.isAuthorized$ = combineLatest([
      this.isAuthorized$,
      this.mxsAuthService.isAuthorized$.pipe(startWith(false))
    ]).pipe(
      map(([authStateResult, mxsAuthResult]) => {
        // If auth state says show (external user), show immediately
        if (authStateResult === true) {
          return true;
        }
        
        // Otherwise, check if external user (re-check with latest flags)
        const isExternal = checkIfExternalUser();
        if (isExternal) {
          return true;
        }
        // For internal users, use MXS authorization result
        return mxsAuthResult;
      })
    );
  
    this.oktaStateService.authState$.pipe(takeUntil(this.destroy$)).subscribe(data => {
      if (!environment.userauthentication ||data.isAuthenticated) {
        this.subscribeToConnectionStatus();
        if (localStorage.getItem('isServerConnected') == 'true') {
          this.serverConnectionLight = true;
        }
        if (localStorage.getItem('isServerConnected') == 'false') {
          this.serverConnectionLight = false;
        }

        // this.getVersion();
        // this.checkIsAdmin();
      }
    })
   
  }

  ngOnInit(): void {
  
  }

  // private checkIsAdmin() {
  //   this._communicationService.getAdminData("/adminusermanagement/isadmin").subscribe(response => {
  //     if (response && response.Success) {
  //       this.isAdmin = response.Data;
  //     }
  //   })
  // }

  public subscribeToConnectionStatus(): void {
    this.signalRService.isServerConnected$.pipe(takeUntil(this.destroy$)).subscribe((data: any) => {
      if (data === true) {
        this.serverConnectionLight = true;
      }
      if (data === false) {
        this.serverConnectionLight = false;
      }
    });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  // navigateToDetails(dashboardData){
  //   this._internalUserCommonService.selecteWellDetails(dashboardData.Id);
  //   window.open('/well-details/' + dashboardData.Id, '_blank');
  // }

  navigateToDetails(wellId: string) {
    // Check if current well has unsaved changes BEFORE showing loading spinner
    if (this._internalUserCommonService.selectedWellDataForInternalUser &&
        this._internalUserCommonService.selectedWellDataForInternalUser?.isWellUpdated) {
      this.showConfirmationPopup(wellId);
    } else {
      this.redirectWellToSelectedWellDetailsPage(wellId);
    }
  }

  async showConfirmationPopup(targetWellId: string): Promise<void> {
    if (this._internalUserCommonService.selectedWellDataForInternalUser &&
        this._internalUserCommonService.selectedWellDataForInternalUser?.isWellUpdated) {

      // Show validation-aware modal and wait for user decision
      const shouldNavigate = await this._internalUserCommonService.showNavigationModal();
      
      if (shouldNavigate) {
        // User chose Save (and it completed) or Discard - proceed with navigation
        this.redirectWellToSelectedWellDetailsPage(targetWellId);
      }
      // If shouldNavigate is false, user clicked Cancel/Stay - do nothing (stay on current page)
    }
  }

  async redirectWellToSelectedWellDetailsPage(wellId: string) {
    loadingServiceShow(1, 'addwellbtn', true, 'Updating Well');
    const isOnWellDetailsPage = window.location.href.includes('well-details');
    await this.router.navigateByUrl('/well-details/' + wellId);
    if (isOnWellDetailsPage) {
      await this._internalUserCommonService.selecteWellDetails(wellId);
      loadingServiceHide('addwellbtn');
    } else {
      setTimeout(() => {
        this._internalUserCommonService.selecteWellDetails(wellId);
        loadingServiceHide('addwellbtn');
      }, 100);
    }
  }

  /**
   * Check if any wells are pinned to dashboard
   * Customer Report should only be enabled when wells are pinned
   */
  public hasAnyPinnedWells(): boolean {
    const pinnedWells = this._internalUserCommonService.internalWellListArr.filter(
      well => well.isAddToDashboardBtnDisable
    );
    return pinnedWells.length > 0;
  }

  /**
   * Handle customer report click - prevent navigation if no wells pinned
   */
  public onCustomerReportClick(event: Event): void {
    if (!this.hasAnyPinnedWells()) {
      event.preventDefault();
      event.stopPropagation();
      return;
    }
    this.sidebarservice.openHandler(107);
  }


}
