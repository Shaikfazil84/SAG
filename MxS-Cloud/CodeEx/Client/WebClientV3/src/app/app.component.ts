import { Component, inject, OnInit, OnDestroy, HostListener } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { Router, RouterOutlet, NavigationEnd } from '@angular/router';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzLayoutModule } from 'ng-zorro-antd/layout';
import { NzMenuModule } from 'ng-zorro-antd/menu';
import { NzResizableModule, NzResizeEvent } from 'ng-zorro-antd/resizable';
import { HeaderComponent } from './layout/header/header.component';
import { FooterComponent } from './layout/footer/footer.component';
import { SidebarComponent } from './layout/sidebar/sidebar.component';
import { OKTA_AUTH, OktaAuthStateService } from '@okta/okta-angular';
import { AuthState } from '@okta/okta-auth-js';
import { filter, map, takeUntil } from 'rxjs';
import { Subject } from 'rxjs';
import { CommonService } from './services/common.service';
import { NzModalService } from 'ng-zorro-antd/modal';
import { InternalUserCommonService } from './services/internal-user-common.service';
import { HorizontalMenuComponent } from './layout/horizontal-menu/horizontal-menu.component';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { GlobalClipboardService } from './services/global-clipboard.service';
import { MxsAuthorizationService } from './services/mxs-authorization.service';
@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, RouterOutlet, NzIconModule, NzLayoutModule, NzMenuModule, NzResizableModule,HeaderComponent,HorizontalMenuComponent,FooterComponent,SidebarComponent,NzTabsModule],
  providers: [DatePipe,NzModalService],
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.less']
})
export class AppComponent implements OnInit, OnDestroy {
  isCollapsed = false;
  siderWidth = 180;
  id = -1;
  public isWebpageLoader : boolean = false;
  private destroy$ = new Subject<void>();
  private keydownHandler: ((e: KeyboardEvent) => boolean) | null = null;
  private oktaStateService = inject(OktaAuthStateService);
  private oktaAuth = inject(OKTA_AUTH);
  public _commonService = inject(CommonService);
  public _internalUserCommonService = inject(InternalUserCommonService);
  private router = inject(Router);
  public isOpenWellPage = window.location.pathname.startsWith('/open-well');
  // Toggle to true to show horizontal menu in open-well windows
  public showHorizontalMenuInOpenWell = false;
  private _globalClipboardService = inject(GlobalClipboardService);
  public _mxsAuthorizationService = inject(MxsAuthorizationService);

  constructor() {
    // Block Ctrl+S at window level to prevent browser Save As dialog
    // BUT allow the event to reach @HostListener by NOT using stopImmediatePropagation
    // Store handler reference for cleanup
    this.keydownHandler = (e: KeyboardEvent) => {
      if ((e.ctrlKey || e.metaKey) && (e.key === 's' || e.key === 'S' || e.keyCode === 83)) {
        e.preventDefault(); // Blocks browser save
        // NOTE: Removed stopImmediatePropagation() to allow @HostListener to work
        (e as any).returnValue = false;
        return false;
      }
      return true;
    };
    window.addEventListener('keydown', this.keydownHandler, { capture: true, passive: false });
  }

  public isAuthenticated$ = this.oktaStateService.authState$.pipe(
    filter((s: AuthState) => !!s),
    map((s: AuthState) => s.isAuthenticated ?? false)
  );

   @HostListener('window:keydown', ['$event'])
    handleKeyboardEvent(event: KeyboardEvent) {
    if ((event.ctrlKey || event.metaKey) && event.key.toLowerCase() === 's') {
      event.preventDefault(); // Prevent browser's default save
      event.stopPropagation(); // Stop event from bubblingeck if any modal is already open by looking for modal elements in DOM
      const existingModal = document.querySelector('.ant-modal-wrap:not(.ant-modal-wrap-hidden)');
      if (existingModal) {
       
        return;
      }
      
      // Only save if there's actually a well selected
      if (!this._internalUserCommonService.selectedWellDataForInternalUser) {
        
        return;
      }

      if (this.isSaveRestricted()) {
        return;
      }

       // This triggers any pending blur/focusout events
      const activeElement = document.activeElement as HTMLElement;
      if (activeElement && activeElement.blur) {
        activeElement.blur();
      }
      
      // Add a small delay to allow any pending form changes to be processed
      // This ensures focusout/blur events fire before saving
      setTimeout(() => {
        this._internalUserCommonService.saveWell(); // Call your save method
      }, 10);
    }
  }
  async ngOnInit(): Promise<any> {


    await this._commonService.subscribeToAuthState()

    // Subscribe to route changes for open-well detection
    this.router.events.pipe(
      filter(event => event instanceof NavigationEnd),
      takeUntil(this.destroy$)
    ).subscribe((event: NavigationEnd) => {
      this.isOpenWellPage = event.urlAfterRedirects.startsWith('/open-well');
    });
  }

  ngOnDestroy(): void {
    // Cleanup subscriptions
    this.destroy$.next();
    this.destroy$.complete();

    // Remove event listener
    if (this.keydownHandler) {
      window.removeEventListener('keydown', this.keydownHandler, { capture: true } as any);
      this.keydownHandler = null;
    }
  }
  

  public async signIn() : Promise<void> {
    await this.oktaAuth.signInWithRedirect();
  }

  public async signOut(): Promise<void> {
    await this.oktaAuth.signOut();
  }

  
  onSideResize({ width }: NzResizeEvent): void {
    cancelAnimationFrame(this.id);
    this.id = requestAnimationFrame(() => {
      this.siderWidth = width!;
    });
  }

  // Global fallback paste handler for any components that might be missed
  @HostListener('window:keydown.control.v', ['$event'])
  onGlobalCtrlV(event: Event) {
    // Only log if we're in an input field - this helps debug paste issues
    if (this._globalClipboardService.isActiveElementInputField()) {
      this._globalClipboardService.logPasteAttempt('App Component Global Handler');
    }
  }

  isSaveRestricted(): boolean {
    let data = this._mxsAuthorizationService.getCurrentUserAuthRole();
    const isBasicUser = data === 'Basic';
    const isWellNotModified = !this._internalUserCommonService.selectedWellDataForInternalUser?.isWellUpdated;
    return isBasicUser || isWellNotModified;
  }
  
}
