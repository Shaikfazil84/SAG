import { ChangeDetectorRef, Component, inject, OnDestroy, OnInit } from '@angular/core';
import { environment } from '../../../environments/environment.development';
import { SidebarService } from '../sidebar/sidebar.service';
import { NavigationEnd, Router } from '@angular/router';
import { Observable, Subject, Subscription, of, combineLatest } from 'rxjs';
import { map, startWith, takeUntil } from 'rxjs/operators';
import { authService } from '../../services/auth.service';
import { CommonService } from '../../services/common.service';
import { CommunicationService } from '../../services/communication.service';
import { ExternalUserCommonService } from '../../services/external-user-common.service';
import { InternalUserCommonService } from '../../services/internal-user-common.service';
import { SignalRService } from '../../services/signalr.service';
import { ThemeService } from '../../services/theme.service';
import { MxsAuthorizationService } from '../../services/mxs-authorization.service';
import { UserStateService } from '../../services/user-state.service';
import { OKTA_AUTH, OktaAuthStateService } from '@okta/okta-angular';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { CommonModule } from '@angular/common';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzDropDownModule } from 'ng-zorro-antd/dropdown';
import { NzAvatarModule } from 'ng-zorro-antd/avatar';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzInputModule } from 'ng-zorro-antd/input';
import OktaAuth from '@okta/okta-auth-js';
import { PdfHelpViewerComponent } from '../../shared/components/pdf-help-viewer/pdf-help-viewer.component';
import { DraggableModalDirective } from '../../directives/draggable-modal.directive';

type ThemeType = 'dark' | 'default' | 'blue' | 'green';


@Component({
  selector: 'app-header',
  standalone: true,
  imports: [CommonModule,FormsModule,NzIconModule, NzButtonModule,NzDropDownModule,NzAvatarModule,NzModalModule,ReactiveFormsModule,NzFormModule,NzSelectModule,NzInputModule,PdfHelpViewerComponent,DraggableModalDirective],
  templateUrl: './header.component.html',
  styleUrl: './header.component.less'
})



export class HeaderComponent implements OnInit, OnDestroy {

  private destroy$ = new Subject<void>();
  public environment = environment;
  selectedTheme: ThemeType = 'blue'; // Default value or initialization
  public serverConnectionStatus : boolean;
  public selectedDashboardView: string = 'Left'
  public selectedDashboardLayout: string = 'Dashboard'
  public selected
  public isAdmin = false;
  public isLocalServerConnected : boolean = false;
  public isSelectedDashboardPage: boolean = false;
  public routerSubscription: Subscription;
  public isAuthorized$: Observable<boolean>;
  private oktaAuth = inject(OKTA_AUTH);
  private oktaStateService = inject(OktaAuthStateService);
  public isFullscreen: boolean = false;

  public externalUserDashboardLayoutArr =  [
    {
      label : 'Grid',
      value : 'Grid',
    },
    {
      label : 'Dashboard',
      value : 'Dashboard',
    }    
  ]


  themeOptions = [
    { label: 'Dark Theme', value: 'dark' },
    { label: 'Default Theme', value: 'default' },
    { label: 'Blue Theme', value: 'blue' },
    { label: 'Green Theme', value: 'green' },
  ];
  constructor(public _authService : authService,
    public _commonService : CommonService,
    private themeService: ThemeService,
    public sidebarservice: SidebarService,
    public _externalUserCommonService: ExternalUserCommonService,
    public _internalUserCommonService: InternalUserCommonService,
    private cdr:ChangeDetectorRef,
    private _signalRService : SignalRService,
    private mxsAuthService: MxsAuthorizationService,
    private _userStateService: UserStateService){  
      this.checkLocalServerStatus()
      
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
          const userEmail = this._authService.userInfo?.email || this._commonService.userInfo?.email || '';
          const isExternalByEmail = userEmail && !userEmail.toLowerCase().includes('@halliburton.com');
          return this._commonService.isExternalUser || isExternalByEmail;
        } catch (error) {
          console.error('[Header Constructor] Error checking user type:', error);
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
          return mxsAuthResult;
        })
      );

      this._signalRService.localServerConnectionStatus.pipe(takeUntil(this.destroy$)).subscribe(data=>{
        this.serverConnectionStatus = data
      })
    }

    ngOnInit(): void {
      // Load settings immediately on init (fast render, prevents flash)
      // Will be corrected by stateLoaded$ subscription if database has different values
      if (!this._userStateService.dbInitComplete) {
        this.checkDefaultSettings();
      }
      
      // Subscribe to database state load - ensures database is source of truth
      // stateLoaded$ is ReplaySubject(1), so fires immediately if DB already loaded
      this._userStateService.stateLoaded$.pipe(takeUntil(this.destroy$)).subscribe(() => {
        this.checkDefaultSettings();
      });
      
      this._commonService.isFullscreen$.pipe(takeUntil(this.destroy$)).subscribe(isFullscreen => {
        this.isFullscreen = isFullscreen;
      });
      
      // Subscribe to charts fullscreen changes
      this._internalUserCommonService.chartsFullscreenChanged.pipe(takeUntil(this.destroy$)).subscribe(isChartsFullscreen => {
        this.isFullscreen = isChartsFullscreen;
        this.cdr.detectChanges();
      });
      
      // this.routerSubscription = this.router.events.subscribe(event => {
      //   if (event instanceof NavigationEnd) {
      //     this.isSelectedDashboardPage = this.router.url.includes('/dashboard');
      //   }
      // });
    }

  updateSidebar(){
    this._commonService.isSidebarCollapsed = !this._commonService.isSidebarCollapsed
  }


  loadTheme() {
    const selectedTheme = this.selectedTheme as ThemeType;
    this.themeService.setTheme(selectedTheme);
  }
  

  // private checkIsAdmin() {
  //   this._communicationService.getAdminData("/adminusermanagement/isadmin").subscribe(response => {
  //     if (response && response.Success) {
  //       this.isAdmin = response.Data;
  //     }
  //   })
  // }

  
  
  selectedFontSize: number = 14;

  public fontArr =  [
    {
      label : '12',
      value : 12,
    },
    {
      label : '13',
      value : 13,
    },
    {
      label : '14',
      value : 14,
    },
    {
      label : '15',
      value : 15,
    },
    {
      label : '16',
      value : 16,
    }      
  ]
  updateFontSize() {
    const elements = document.querySelectorAll('.content *'); // Select all descendants of .content
    elements.forEach((element: HTMLElement) => {
      element.style.fontSize = this.selectedFontSize + 'px';
    });
  }

  public isServerSettingModalVisible : boolean = false
  
  showServerSettingModal(): void {
    this.isServerSettingModalVisible = true;
  }

  closeServerSettingModal(): void {
    this.isServerSettingModalVisible = false;
  }

  submitServerSettings(){
    this.isServerSettingModalVisible = false;
  }

  public checkLocalServerStatus(){
    this._signalRService.isLocalServerConnected$.pipe(takeUntil(this.destroy$)).subscribe(data=>{
        this.isLocalServerConnected = data
    })
  }

  isDashboardSettingModalVisible = false;

  public initialTheme: ThemeType;
  public initialDashboardView: string;
  public initialDashboardLayout: string;

  // PDF Help Viewer properties
  public isHelpModalVisible: boolean = false;
  public helpPdfUrl: string = 'MaxSurvey Client User Guide.pdf';

showDashboardSettingModal(): void {
  // Sync modal values with actual service values first (in case they diverged)
  // Also sync theme from themeService to reflect currently applied theme
  this.selectedTheme = this.themeService.currentTheme as ThemeType;
  
  if (this._internalUserCommonService.selectedDashboardView) {
    this.selectedDashboardView = this._internalUserCommonService.selectedDashboardView;
  }
  if (this._internalUserCommonService.selectedDashboardLayout) {
    this.selectedDashboardLayout = this._internalUserCommonService.selectedDashboardLayout;
  }
  
  this.isDashboardSettingModalVisible = true;
  
  // Store the initial settings to revert in case of cancellation
  this.initialTheme = this.selectedTheme;
  this.initialDashboardView = this.selectedDashboardView;
  this.initialDashboardLayout = this.selectedDashboardLayout;
}

checkDefaultSettings(){
  // Priority: Database cache (mxs_user_state) > localStorage (uiSettings) > service defaults
  // This ensures database is source of truth
  const cachedGlobalSettings = this._userStateService.getCachedGlobalSettings();
  
  if (cachedGlobalSettings && (cachedGlobalSettings['theme'] || cachedGlobalSettings['dashboardView'] || cachedGlobalSettings['dashboardLayout'])) {
    // 1. Load from database cache (highest priority - source of truth)
    this.selectedTheme = (cachedGlobalSettings['theme'] as ThemeType) || this.themeService.currentTheme;
    this.selectedDashboardView = cachedGlobalSettings['dashboardView'] || this._internalUserCommonService.selectedDashboardView || 'Top';
    this.selectedDashboardLayout = cachedGlobalSettings['dashboardLayout'] || this._internalUserCommonService.selectedDashboardLayout || 'Dashboard';
    
    // Sync localStorage with database values to prevent future mismatches
    const uiSettings = {
      theme: this.selectedTheme,
      dashboardView: this.selectedDashboardView,
      dashboardLayout: this.selectedDashboardLayout
    };
    localStorage.setItem('uiSettings', JSON.stringify(uiSettings));
  } else {
    // 2. Try localStorage if database not available
    const storedSettings = localStorage.getItem('uiSettings');
    if (storedSettings) {
      const uiSettings = JSON.parse(storedSettings);
      this.selectedTheme = uiSettings.theme as ThemeType;
      this.selectedDashboardView = uiSettings.dashboardView;
      this.selectedDashboardLayout = uiSettings.dashboardLayout;
    } else {
      // 3. Fallback to service values or hardcoded defaults
      this.selectedTheme = this.themeService.currentTheme;
      this.selectedDashboardView = this._internalUserCommonService.selectedDashboardView || 'Top';
      this.selectedDashboardLayout = this._internalUserCommonService.selectedDashboardLayout || 'Dashboard';
    }
  }
  
  this.submitDashboardSettings();
}

submitDashboardSettings(): void {
  this.isDashboardSettingModalVisible = false;
  this.loadTheme();
  // this.updateFontSize();
  this._internalUserCommonService.selectedDashboardView = this.selectedDashboardView;
  this._internalUserCommonService.selectedDashboardLayout = this.selectedDashboardLayout;

  // Store the selected theme and dashboard view in localStorage
  const uiSettings = {
    theme: this.selectedTheme,
    dashboardView: this.selectedDashboardView,
    dashboardLayout: this.selectedDashboardLayout
  };
  localStorage.setItem('uiSettings', JSON.stringify(uiSettings));
  
  // Save to database (simple, non-blocking)
  const email = this._commonService.userInfo?.email;
  if (email) {
    const globalSettings = this._userStateService.getCachedGlobalSettings() || {};
    globalSettings['theme'] = this.selectedTheme;
    globalSettings['dashboardView'] = this.selectedDashboardView;
    globalSettings['dashboardLayout'] = this.selectedDashboardLayout;
    this._userStateService.saveGlobalState(email, globalSettings);
  }
  
  this._internalUserCommonService.updateContentHeight.emit(true);
}

closeDashboardSettingModal(): void {
  // Revert to the initial settings if the modal is closed without submitting
  this.selectedTheme = this.initialTheme;
  this.selectedDashboardView = this.initialDashboardView;
  this.selectedDashboardLayout = this.initialDashboardLayout;
  
  this.isDashboardSettingModalVisible = false;
}

  ngOnDestroy() {
    this.destroy$.next();
    this.destroy$.complete();
    if (this.routerSubscription) {
      this.routerSubscription.unsubscribe();
    }
  }

  showHideHorizontalMenu(){
    this._internalUserCommonService.isHorizontalMenuVisible = !this._internalUserCommonService.isHorizontalMenuVisible
    this._internalUserCommonService.updateContentHeight.emit(true)
  }

  openUserGuide() {
    this.isHelpModalVisible = true;
  }

  closeHelpModal() {
    this.isHelpModalVisible = false;
  }
}
