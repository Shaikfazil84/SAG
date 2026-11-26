import { Directive, OnInit, OnDestroy, inject } from '@angular/core';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import { CommonService } from '../services/common.service';
import { InternalUserCommonService } from '../services/internal-user-common.service';
import { UserStateService } from '../services/user-state.service';
import { WellSettings, PageTableSettings } from '../models/user-state.model';

/**
 * Base component for pages that need user state management
 * 
 * Usage:
 * ```typescript
 * export class MyComponent extends BaseUserStateComponent implements OnInit {
 *   constructor() {
 *     super('myPageName'); // Specify your page name
 *   }
 * 
 *   ngOnInit() {
 *     super.ngOnInit(); // Load saved state
 *     // Your component init code...
 *   }
 * 
 *   onTableChange() {
 *     // Update your page settings
 *     this.pageSettings = {
 *       columns: [...],
 *       tableHeight: 500,
 *       sortField: 'name',
 *       sortOrder: 'asc'
 *     };
 *     this.savePageState(); // Auto-saves to DB every 3s (testing) / 30s (prod)
 *   }
 * }
 * ```
 */
@Directive()
export abstract class BaseUserStateComponent implements OnInit, OnDestroy {
  protected _commonService = inject(CommonService);
  protected _internalUserCommonService = inject(InternalUserCommonService);
  protected _userStateService = inject(UserStateService);

  protected pageSettings: PageTableSettings | null = null;
  private readonly pageName: string;
  private readonly destroy$ = new Subject<void>();

  constructor(pageName: string) {
    this.pageName = pageName;
  }

  ngOnInit(): void {
    this.loadPageState();

    // Race-condition guard: same as in the mixin – retry once DB data arrives.
    this._userStateService.stateLoaded$
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => this.loadPageState());
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  /**
   * Load saved page state from cache (instant, no API call)
   */
  protected loadPageState(): void {
    const email = this._commonService.userInfo?.email;
    const wellId = this._internalUserCommonService.selectedWellDataForInternalUser?.Id;
    
    if (!email || !wellId) {
      return;
    }

    const wellSettings = this._userStateService.getCachedWellSettings(wellId);
    
    if (wellSettings?.pages?.[this.pageName]) {
      this.pageSettings = wellSettings.pages[this.pageName];
      this.applyPageState(this.pageSettings);
    }
  }

  /**
   * Save current page state to database (auto-debounced and batched)
   * - Debounced: 1.5 seconds (waits for user to stop making changes)
   * - Batched to DB: 3 seconds (testing) / 30 seconds (production)
   */
  protected savePageState(): void {
    const email = this._commonService.userInfo?.email;
    const wellId = this._internalUserCommonService.selectedWellDataForInternalUser?.Id;
    
    if (!email || !wellId) {
      return;
    }

    if (!this.pageSettings) {
      return;
    }

    // Get existing well settings or create new
    let wellSettings = this._userStateService.getCachedWellSettings(wellId);
    if (!wellSettings) {
      wellSettings = {
        wellId: wellId,
        wellName: this._internalUserCommonService.selectedWellDataForInternalUser?.Name,
        pages: {}
      };
    }

    // Update this page's settings
    wellSettings.pages[this.pageName] = this.pageSettings;

    // Save (automatically debounced → localStorage → DATABASE)
    this._userStateService.saveWellState(email, wellId, wellSettings);
  }

  /**
   * Override this method to apply loaded settings to your component
   * Called automatically after loadPageState()
   */
  protected abstract applyPageState(settings: PageTableSettings): void;
}
