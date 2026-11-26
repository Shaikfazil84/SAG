import { Injectable, inject } from '@angular/core';
import { OKTA_AUTH } from '@okta/okta-angular';
import { InternalUserCommonService } from './internal-user-common.service';
import { authService } from './auth.service';
import { ExternalUserCommonService } from './external-user-common.service';
import { UserStateService } from './user-state.service';
import { MxsAuthorizationService } from './mxs-authorization.service';
import { SignalRService } from './signalr.service';
import { environment } from 'src/environments/environment';
import { BehaviorSubject } from 'rxjs';
import { take } from 'rxjs/operators';


interface Claim {
  claim: string;
  value: string;
}

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

@Injectable({
  providedIn: 'root'
})
export class CommonService  {

  public isInternalUser: boolean = false;
  public isExternalUser: boolean = false;
  public userInfo : any;
  public isUserAuthenticated : boolean = false
  public isOpenWellPageIsActive: boolean = false;
  public isSidebarCollapsed : boolean =  true;
  private oktaStateService = inject(authService);
  private _inUserService = inject(InternalUserCommonService);
  private _exUserService = inject(ExternalUserCommonService);
  private _userStateService = inject(UserStateService);
  private oktaAuth = inject(OKTA_AUTH);
  private _mxsAuthService = inject(MxsAuthorizationService);
  private _signalRService = inject(SignalRService);

  // Flag: true when internal user has MWD auth role (should see 3rd party UI)
  public isMWDUser: boolean = false;

  // Fullscreen state management
  private _isFullscreen = new BehaviorSubject<boolean>(false);
  public isFullscreen$ = this._isFullscreen.asObservable();

  public setFullscreen(value: boolean): void {
    this._isFullscreen.next(value);
  }
  

  constructor()
  {
    if (!environment.userauthentication) {
      let user :any = {
        email : 'RigSiteUser@Halliburton.com'
      }
      this.userInfo = user;
      this.isInternalUser  =true;
      
      // Enable local SignalR for rig site users
      this._signalRService.enableLocalConnection();
      this._inUserService.loadInternalUserData();
      
      // Initialize user state for rig site user
      this._userStateService.initializeUserState(user.email).then(() => {
      }).catch(err => {
        console.warn('[CommonService] Failed to load rig site user preferences:', err);
      });
      
      if (!window.location.pathname.startsWith('/open-well')) {
        this._inUserService.internalUserWellList();
      }
    }
  }

  private isAuthHandled = false;

  subscribeToAuthState() {
    this.oktaStateService.authStateSubject.subscribe(data => {
      if (data && !this.isAuthHandled) {
        this.handleAuthenticatedUser();
        this.isAuthHandled = true;
      } else {
        this.isUserAuthenticated = false;
      }
    });
  }
  
  
  async handleAuthenticatedUser() {
    this.isUserAuthenticated = true;
    loadingServiceShow(1, 'addwellbtn', true, 'Fetching User');
    try {
      const idToken = this.oktaAuth.getIdToken();
      
      if (idToken) {
        const user = this.decodeIdToken(idToken);
        this.userInfo = user;
        
        // Initialize user state preferences
        if (user?.email) {
          await this._userStateService.initializeUserState(user.email);
        }
        
        if (user?.email?.toLowerCase().includes('@halliburton.com')) {
          // Check auth role FIRST before loading any wells
          // Keep spinner visible during auth check to avoid blank page flash
          this._mxsAuthService.checkMxsAuthorization().pipe(take(1)).subscribe(isAuthorized => {
            loadingServiceHide('addwellbtn');
            const role = this._mxsAuthService.getCurrentUserAuthRole();
            if (role === 'MWD') {
              // MWD user → 3rd party UI, skip internal well loading entirely
              this.isMWDUser = true;
              this.isExternalUser = true;
              // 3MWD users start with the sidebar expanded so menu labels (IFS, Well Details) are visible
              this.isSidebarCollapsed = false;
              this._exUserService.thirdPartyInit();
            } else {
              // Regular internal user → load internal wells and enable local SignalR
              this.isInternalUser = true;
              this._signalRService.enableLocalConnection();
              this._inUserService.loadInternalUserData();
              const url = window.location.href;
              if (!url.includes('workbench') && !url.includes('open-well')) {
                this._inUserService.internalUserWellList();
              }
            }
          });
        } else if (user?.email) {
          loadingServiceHide('addwellbtn');
          this.isExternalUser = true;
          // 3MWD users start with the sidebar expanded so menu labels (IFS, Well Details) are visible
          this.isSidebarCollapsed = false;
          this._exUserService.thirdPartyInit();
        } else {
          loadingServiceHide('addwellbtn');
          window.location.href = '/login';
        }
      } else {
        throw new Error('ID Token not found');
      }
    } catch (error) {
      loadingServiceHide('addwellbtn');
      console.error('Error fetching user info:', error);
      window.location.href = '/login';
    }
  }
  

  decodeIdToken(token: string): any {
    const tokenParts = token.split('.');
    if (tokenParts.length !== 3) {
      throw new Error('Invalid ID Token format');
    }
    const decodedPayload = atob(tokenParts[1]);
    return JSON.parse(decodedPayload);
  }
  

  ngAfterViewInit(): void { }


  
}

