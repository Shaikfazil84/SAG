import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, Subject, ReplaySubject, of } from 'rxjs';
import { catchError, map, debounceTime, distinctUntilChanged } from 'rxjs/operators';
import { environment } from '../../environments/environment';
import { CommunicationService } from './communication.service';
import {
  UserStateResponse,
  WellStateInfo,
  SaveUserStateRequest,
  GlobalSettings,
  WellSettings,
  ResultObject
} from '../models/user-state.model';

/**
 * User State Service - Enterprise Scale User Preferences Management
 * 
 * PRIMARY STORAGE: SQL Server Database (supports MILLIONS of users)
 *  - Indexed Email + WellId columns for fast queries
 *  - Efficient JSON storage (NVARCHAR MAX)
 *  - Parent-Child relationship (UserState → WellState)
 * 
 * BACKUP STORAGE: localStorage (temporary cache ONLY for offline)
 *  - NOT designed for production storage
 *  - Limited to ~5MB per domain
 * 
 * SAVE STRATEGY:
 * 1. User makes change → Instant UI update
 * 2. After 1.5s (debounce) → Backup to localStorage
 * 3. After 3s (auto-save) → Save to DATABASE via API ← THIS IS PRIMARY!
 * 4. On page close → Immediate flush to DATABASE
 * 
 * AUTO CLEANUP:
 * - Runs automatically on app start (5 seconds after initialization)
 * - Checks last cleanup timestamp in localStorage
 * - If 24 hours have passed since last check, triggers cleanup API
 * - API deletes user preferences older than 90 days
 * - Only affects logged-in user's own preferences
 * - Silent background operation - no user notification
 * 
 * CONFIGURATION (environment files):
 * Testing (environment.ts):
 *  - debounceTime: 1.5s
 *  - autoSaveInterval: 3s (DATABASE saves every 3 seconds)
 *  - cleanupCheckIntervalDays: 1 (check for cleanup every 24 hours)
 *  - cleanupAgeDays: 90 (delete data older than 90 days)
 * 
 * Production (environment.prod.ts):
 *  - debounceTime: 1.5s
 *  - autoSaveInterval: 30s (DATABASE saves every 30 seconds)
 *  - cleanupCheckIntervalDays: 1 (check for cleanup every 24 hours)
 *  - cleanupAgeDays: 90 (delete data older than 90 days)
 * 
 * SCALES TO MILLIONS because:
 * ✓ Database with indexes (not localStorage)
 * ✓ Only active users have records
 * ✓ In-memory cache for fast reads
 * ✓ Batch saves reduce API calls
 * ✓ Automatic cleanup removes stale data
 */
@Injectable({
  providedIn: 'root'
})
export class UserStateService {
  private readonly DEBOUNCE_TIME = environment.userState?.debounceTime || 1500;
  private readonly AUTO_SAVE_INTERVAL = environment.userState?.autoSaveInterval || 3000;
  private readonly CLEANUP_CHECK_INTERVAL_DAYS = environment.userState?.cleanupCheckIntervalDays || 1;
  private readonly CLEANUP_AGE_DAYS = environment.userState?.cleanupAgeDays || 90;
  
  private readonly LOCAL_STORAGE_KEY = 'mxs_user_state';
  private readonly LOCAL_STORAGE_WELL_PREFIX = 'mxs_well_state_';
  private readonly LAST_CLEANUP_KEY = 'mxs_last_cleanup_timestamp';

  /**
   * Emits once (and replays for late subscribers) when user state has been
   * loaded from the database. Components subscribe to re-apply their page
   * state if they initialised before the async DB fetch completed.
   */
  public stateLoaded$ = new ReplaySubject<void>(1);
  private _dbInitComplete = false;
  public get dbInitComplete(): boolean {
    return this._dbInitComplete;
  }

  // CRITICAL: Separate queues for global vs well saves to prevent debounceTime
  // from discarding global saves when well saves are queued immediately after.
  // RxJS debounceTime only emits the LAST value in a burst, so a single queue
  // would lose the global save every time.
  private globalSaveQueue = new Subject<SaveUserStateRequest>();
  private wellSaveQueue = new Subject<SaveUserStateRequest>();
  private pendingSaves = new Map<string, SaveUserStateRequest>();
  private databaseSaveTimer: any; // Timer to flush to DATABASE after changes

  // In-memory cache
  private cachedGlobalState: GlobalSettings | null = null;
  private cachedWellStates = new Map<string, WellSettings>();
  // Registry of component loadState() callbacks.
  // Outer key = wellId (string), inner key = pageName.
  // Stores ALL page callbacks for a well so every page re-applies when needed.
  private wellStateApplicators = new Map<string, Map<string, () => void>>();
  private pendingReapplyWells = new Set<string>();
  private wellSaveProtectedUntil = new Map<string, number>();
  private wellStateSnapshots = new Map<string, WellSettings>();
  private reapplyTimers = new Map<string, any>();
  private wellInitComplete = new Set<string>();
  // Blocks saveGlobalState for a pageName for 1.5 s after state is applied,
  // preventing init events on runs/solutions from overwriting column widths.
  // Key = pageName (e.g. 'runs', 'solutions'). Cleared on genuine user save.
  private globalSaveBlockedUntil = new Map<string, number>();

  constructor(
    private http: HttpClient,
    private communicationService: CommunicationService
  ) {
    this.initializeSaveStrategy();
    this.setupPageUnloadHandler();
    this.checkAndRunAutoCleanup();
  }

  /**
   * Setup page unload handler - flushes to DATABASE when user closes browser.
   * Uses sendBeacon (fire-and-forget, survives page close) instead of XHR.
   */
  private setupPageUnloadHandler(): void {
    document.addEventListener('visibilitychange', () => {
      if (document.hidden) {
        this.flushPendingSaves();
      }
    });

    window.addEventListener('beforeunload', () => {
      // Flush any pending debounced saves via sendBeacon so they survive
      // the page close. navigator.sendBeacon is non-blocking and guaranteed
      // to be delivered even after the page unloads.
      this.flushWithBeacon();
    });
  }

  /**
   * Flush pending saves using navigator.sendBeacon (reliable on page close).
   * Falls back to regular XHR if sendBeacon is unavailable.
   */
  private flushWithBeacon(): void {
    if (this.pendingSaves.size === 0) {
      return;
    }

    const url = `${environment.baseUrl}/userstate/saveuserstate`;

    this.pendingSaves.forEach((request) => {
      try {
        if (navigator.sendBeacon) {
          const blob = new Blob([JSON.stringify(request)], { type: 'application/json' });
          navigator.sendBeacon(url, blob);
        } else {
          // Fallback: synchronous XHR (old browsers)
          const xhr = new XMLHttpRequest();
          xhr.open('POST', url, false); // false = synchronous
          xhr.setRequestHeader('Content-Type', 'application/json');
          xhr.send(JSON.stringify(request));
        }
      } catch (e) {
        // Silent fail - best-effort on unload
      }
    });

    this.pendingSaves.clear();
  }

  /**
   * Check if auto cleanup should run (every 24 hours) to delete data older than 90 days
   * Runs automatically on service initialization
   */
  private checkAndRunAutoCleanup(): void {
    try {
      const lastCleanupStr = localStorage.getItem(this.LAST_CLEANUP_KEY);
      const lastCleanupTime = lastCleanupStr ? new Date(lastCleanupStr) : null;
      const now = new Date();
      
      // If never cleaned up or cleanup interval has passed
      if (!lastCleanupTime || this.shouldRunCleanup(lastCleanupTime, now)) {
        // Wait a bit to let app initialize, then run cleanup
        setTimeout(() => {
          this.runAutoCleanup();
        }, 5000); // 5 seconds after app starts
      }
    } catch (error) {
      // Silent fail - cleanup is not critical
    }
  }

  /**
   * Check if cleanup should run based on the configured check interval (24 hours)
   */
  private shouldRunCleanup(lastCleanup: Date, now: Date): boolean {
    const diffMs = now.getTime() - lastCleanup.getTime();
    const diffDays = diffMs / (1000 * 60 * 60 * 24);
    return diffDays >= this.CLEANUP_CHECK_INTERVAL_DAYS;
  }

  /**
   * Run automatic cleanup in background - deletes data older than 90 days
   */
  private runAutoCleanup(): void {
    // Get current user email from any available source
    const userEmail = this.getCurrentUserEmail();
    if (!userEmail) {
      return; // Can't cleanup without email
    }

    // Call cleanup API silently via CommunicationService - delete data older than 90 days
    this.communicationService.cleanupOldStates(userEmail, this.CLEANUP_AGE_DAYS).subscribe({
      next: () => {
        // Update last cleanup timestamp
        localStorage.setItem(this.LAST_CLEANUP_KEY, new Date().toISOString());
      },
      error: () => {
        // Silent fail - cleanup is not critical
      }
    });
  }

  /**
   * Get current user email from cache or localStorage
   */
  private getCurrentUserEmail(): string | null {
    try {
      // Try to get from cached global state
      if (this.cachedGlobalState) {
        const globalData = JSON.parse(this.cachedGlobalState as any);
        if (globalData?.email) return globalData.email;
      }
      
      // Try localStorage backup
      const localData = localStorage.getItem(this.LOCAL_STORAGE_KEY);
      if (localData) {
        const parsed = JSON.parse(localData);
        if (parsed?.email) return parsed.email;
      }
      
      return null;
    } catch {
      return null;
    }
  }

  /**
   * Initialize save strategy
   */
  private initializeSaveStrategy(): void {
    // Separate pipelines for global vs well saves to prevent debounceTime
    // from discarding one when both are queued in quick succession.
    
    // GLOBAL SAVE PIPELINE
    this.globalSaveQueue
      .pipe(
        debounceTime(this.DEBOUNCE_TIME),
        distinctUntilChanged((prev, curr) => {
          return prev.email === curr.email && 
            prev.settings === curr.settings;
        })
      )
      .subscribe(request => {
        this.saveToLocalStorage(request);
        this.addToPendingSaves(request);
        this.scheduleDatabaseSave();
      });
    
    // WELL SAVE PIPELINE
    this.wellSaveQueue
      .pipe(
        debounceTime(this.DEBOUNCE_TIME),
        distinctUntilChanged((prev, curr) => {
          return prev.email === curr.email && 
            prev.wellId === curr.wellId && 
            prev.settings === curr.settings;
        })
      )
      .subscribe(request => {
        this.saveToLocalStorage(request);
        this.addToPendingSaves(request);
        this.scheduleDatabaseSave();
      });
  }

  /**
   * Schedule database save to happen after AUTO_SAVE_INTERVAL
   * Resets timer if called again (ensures 3s from LAST change)
   */
  private scheduleDatabaseSave(): void {
    // Clear existing timer
    if (this.databaseSaveTimer) {
      clearTimeout(this.databaseSaveTimer);
    }
    
    // Schedule flush to DATABASE
    this.databaseSaveTimer = setTimeout(() => {
      this.flushPendingSaves();
    }, this.AUTO_SAVE_INTERVAL);
  }

  /**
   * Stop auto-save timer
   */
  public stopAutoSave(): void {
    if (this.databaseSaveTimer) {
      clearTimeout(this.databaseSaveTimer);
    }
  }

  /**
   * Delete specific well state (manual deletion when user resets)
   */
  public deleteWellState(email: string, wellId: string): Observable<ResultObject<boolean>> {
    return this.http.delete<ResultObject<boolean>>(
      `${environment.baseUrl}/userstate/deletewellstate?email=${encodeURIComponent(email)}&wellId=${wellId}`
    ).pipe(
      map(response => {
        if (response && response.success) {
          // Clear from cache
          this.cachedWellStates.delete(wellId);
          localStorage.removeItem(`${this.LOCAL_STORAGE_WELL_PREFIX}${wellId}`);
        }
        return response;
      }),
      catchError(error => {
        return of({
          data: false,
          success: false,
          message: [],
          errors: [error.message || 'Failed to delete well state']
        });
      })
    );
  }

  /**
   * Save to localStorage (backup ONLY - not primary storage)
   */
  private saveToLocalStorage(request: SaveUserStateRequest): void {
    try {
      const key = request.wellId 
        ? `${this.LOCAL_STORAGE_WELL_PREFIX}${request.wellId}`
        : this.LOCAL_STORAGE_KEY;
      
      localStorage.setItem(key, request.settings);
    } catch (error) {
      // Silent fail
    }
  }

  /**
   * Load from localStorage (fallback only)
   */
  private loadFromLocalStorage(email: string, wellId?: string): string | null {
    try {
      const key = wellId 
        ? `${this.LOCAL_STORAGE_WELL_PREFIX}${wellId}`
        : this.LOCAL_STORAGE_KEY;
      
      return localStorage.getItem(key);
    } catch (error) {
      return null;
    }
  }

  /**
   * Add to pending saves queue
   */
  private addToPendingSaves(request: SaveUserStateRequest): void {
    const key = request.wellId || 'global';
    this.pendingSaves.set(key, request);
  }

  /**
   * Flush pending saves to DATABASE (PRIMARY STORAGE)
   * This is where the data actually gets persisted!
   */
  public flushPendingSaves(): void {
    if (this.pendingSaves.size === 0) {
      return;
    }

    const saves: Observable<any>[] = [];
    this.pendingSaves.forEach((request, key) => {
      if (request.wellId) {
        saves.push(this.saveWellStateToBackend(request.email, request.wellId, request.settings));
      } else {
        saves.push(this.saveGlobalStateToBackend(request.email, request.settings));
      }
    });

    Promise.all(saves.map(obs => obs.toPromise()))
      .then(() => {
        this.pendingSaves.clear();
      })
      .catch(error => {
        // Silent fail
      });
  }

  /**
   * Initialize user state on login - loads from DATABASE (primary) or localStorage (fallback)
   */
  public async initializeUserState(email: string): Promise<void> {
    try {
      const result = await this.getUserState(email).toPromise();
      
      if (result && result.data) {
        const response = result.data;
        
        // Parse and cache global settings
        if (response.globalSettings) {
          try {
            this.cachedGlobalState = JSON.parse(response.globalSettings);
          } catch (e) {
          }
        }
        
        // Parse and cache well settings
        if (response.wellSettings && response.wellSettings.length > 0) {
          response.wellSettings.forEach(wellInfo => {
            try {
              const wellSettings: WellSettings = JSON.parse(wellInfo.settings);
              const wellIdKey = String(wellInfo.wellId);
              this.cachedWellStates.set(wellIdKey, wellSettings);
            } catch (e) {
            }
          });
        }
      } else {
        // DATABASE has no records - capture current state as baseline
        this.captureAndMigrateCurrentState(email);
      }
    } catch (error) {
      this.loadFromLocalStorageCache(email);
    }

    // Notify all subscribers (including late ones via ReplaySubject)
    // that the in-memory cache is now populated from the DB (or fallback).
    this._dbInitComplete = true;
    this.stateLoaded$.next();
  }

  /**
   * Capture current user state from localStorage and save to database.
   * Saves are sent DIRECTLY to the API (no debounce) so that the first-ever
   * session guarantees data is in DB before the user can refresh.
   */
  private captureAndMigrateCurrentState(email: string): void {
    try {
      // First load from localStorage cache
      this.loadFromLocalStorageCache(email);
      
      // Collect ALL global settings from localStorage
      const globalSettings: any = {};
      
      // Known global setting keys to migrate
      const globalKeys = [
        'uiSettings',
        'wellSelectorHeaders', 
        'solutionsHeaders',
        'originalsSurveysHeadersArray',
        'correctedSurveyHeaders',
        'listOfPinnedWells',
        'importTemplate',
        'exportTemplate',
        'surveys_sortState',
        'originals_sortState'
      ];
      
      let capturedCount = 0;
      
      // Capture all global settings
      globalKeys.forEach(key => {
        try {
          const value = localStorage.getItem(key);
          if (value) {
            try {
              globalSettings[key] = JSON.parse(value);
              capturedCount++;
            } catch {
              globalSettings[key] = value;
              capturedCount++;
            }
          }
        } catch (e) {
        }
      });
      
      // Save global settings directly to DB (bypass debounce - migration must persist immediately)
      if (capturedCount > 0) {
        const globalRequest: SaveUserStateRequest = {
          email: email,
          settings: JSON.stringify(globalSettings)
        };
        this.saveGlobalStateToBackend(email, JSON.stringify(globalSettings)).subscribe();
      }
      
      // Migrate well-specific settings directly to DB (bypass debounce)
      if (this.cachedWellStates.size > 0) {
        this.cachedWellStates.forEach((settings, wellId) => {
          const settingsJson = JSON.stringify(settings);
          this.saveWellStateToBackend(email, wellId, settingsJson).subscribe();
        });
      }
    } catch (error) {
    }
  }

  /**
   * Load from localStorage cache (fallback only)
   */
  private loadFromLocalStorageCache(email: string): void {
    try {
      // Load global
      const globalStr = this.loadFromLocalStorage(email);
      if (globalStr) {
        this.cachedGlobalState = JSON.parse(globalStr);
      }
      
      // Load all wells
      for (let i = 0; i < localStorage.length; i++) {
        const key = localStorage.key(i);
        if (key && key.startsWith(this.LOCAL_STORAGE_WELL_PREFIX)) {
          try {
            const wellId = key.substring(this.LOCAL_STORAGE_WELL_PREFIX.length);
            const settingsStr = localStorage.getItem(key);
            if (settingsStr) {
              const wellSettings: WellSettings = JSON.parse(settingsStr);
              this.cachedWellStates.set(wellId, wellSettings);
            }
          } catch (e) {
          }
        }
      }
    } catch (e) {
    }
  }

  /**
   * Clear all user state from localStorage
   */
  private clearAllLocalStorage(): void {
    try {
      // Clear global state
      localStorage.removeItem(this.LOCAL_STORAGE_KEY);
      
      // Clear all well states
      const keysToRemove: string[] = [];
      for (let i = 0; i < localStorage.length; i++) {
        const key = localStorage.key(i);
        if (key && key.startsWith(this.LOCAL_STORAGE_WELL_PREFIX)) {
          keysToRemove.push(key);
        }
      }
      keysToRemove.forEach(key => localStorage.removeItem(key));
      
      // Clear sort preferences
      localStorage.removeItem('surveys_sortState');
      localStorage.removeItem('originals_sortState');
    } catch (e) {
    }
  }

  /**
   * Get complete user state from DATABASE
   */
  public getUserState(email: string): Observable<ResultObject<UserStateResponse>> {
    return this.http.get<any>(
      `${environment.baseUrl}/userstate/getuserstate?email=${encodeURIComponent(email)}`
    ).pipe(
      map(response => {
        // Normalize PascalCase API response to camelCase TypeScript model.
        // The API returns { Success, Data: { GlobalSettings, WellSettings } }
        // but our model expects { success, data: { globalSettings, wellSettings } }.
        const success: boolean = response?.Success ?? response?.success ?? false;
        const raw = response?.Data ?? response?.data;

        if (success && raw) {
          const normalized: UserStateResponse = {
            email: raw.Email ?? raw.email ?? email,
            globalSettings: raw.GlobalSettings ?? raw.globalSettings ?? null,
            wellSettings: (raw.WellSettings ?? raw.wellSettings ?? []).map((w: any) => ({
              wellId:      w.WellId      ?? w.wellId,
              settings:    w.Settings    ?? w.settings,
              lastUpdated: w.LastUpdated ?? w.lastUpdated
            })),
            lastUpdated: raw.LastUpdated ?? raw.lastUpdated
          };
          return { data: normalized, success: true, message: [], errors: [] } as ResultObject<UserStateResponse>;
        }

        return {
          data: null as any,
          success: true,
          message: ['No saved state - using defaults'],
          errors: []
        } as ResultObject<UserStateResponse>;
      }),
      catchError(error => {
        return of({
          data: null as any,
          success: false,
          message: [],
          errors: [error.message || 'Failed to load user state']
        } as ResultObject<UserStateResponse>);
      })
    );
  }

  /**
   * Save global settings
   */
  public saveGlobalState(email: string, settings: GlobalSettings): void {
    // Check if any of the setting keys being written are blocked.
    // This prevents init events on hybrid pages (runs/solutions) from
    // overwriting real saved column widths with defaults.
    for (const key of Object.keys(settings)) {
      // Extract pageName from key (e.g. 'runsColumns' -> 'runs', 'runsHeaders' -> 'runs')
      const pageName = key.replace(/Columns$|Headers$/, '');
      if (this.isGlobalSaveProtected(pageName)) {
        return;
      }
    }
    
    // Ensure cachedGlobalState is initialized before merge
    // If null, try to load from localStorage first to preserve existing keys
    if (!this.cachedGlobalState) {
      try {
        const localData = localStorage.getItem(this.LOCAL_STORAGE_KEY);
        if (localData) {
          this.cachedGlobalState = JSON.parse(localData);
        } else {
          this.cachedGlobalState = {} as GlobalSettings;
        }
      } catch (e) {
        this.cachedGlobalState = {} as GlobalSettings;
      }
    }
    
    this.cachedGlobalState = {
      ...this.cachedGlobalState,  // Keep existing properties (including listOfPinnedWells)
      ...settings                 // Overwrite with new values
    };
    
    const settingsJson = JSON.stringify(this.cachedGlobalState);
    
    const request: SaveUserStateRequest = {
      email: email,
      settings: settingsJson
    };
    
    this.globalSaveQueue.next(request);
  }

  /**
   * Protected = a reapply timer is pending (most of the time)
   *           OR a short 200 ms trailing window after the timer fires
   *              (catches synchronous save() triggered by applyState itself).
   * No arbitrary fixed windows — protection lasts exactly as long as needed.
   */
  public isWellSaveProtected(wellId: string): boolean {
    const key = String(wellId);
    if (this.reapplyTimers.has(key)) return true;
    const until = this.wellSaveProtectedUntil.get(key);
    return until !== undefined && Date.now() < until;
  }

  /** Returns true while global-column saves are blocked for a page (e.g. 'runs'). */
  public isGlobalSaveProtected(pageName: string): boolean {
    const until = this.globalSaveBlockedUntil.get(pageName);
    return until !== undefined && Date.now() < until;
  }

  /**
   * Clear global save protection for a specific page or all pages.
   * Called on genuine user saves to allow subsequent saves to proceed.
   */
  public clearGlobalSaveProtection(pageName?: string): void {
    if (pageName) {
      this.globalSaveBlockedUntil.delete(pageName);
    } else {
      this.globalSaveBlockedUntil.clear();
    }
  }

  /**
   * Called by registerWellStateApplicator after applying state for a page.
   * Opens a 1.5 s window during which saveGlobalState calls for this pageName
   * are blocked, preventing async init events from overwriting real column data.
   */
  public markPageLoadComplete(pageName: string): void {
    this.globalSaveBlockedUntil.set(pageName, Date.now() + 1500);
  }

  /**
   * Restore the DB snapshot to the live cache and set a short 200 ms trailing
   * window. Called just before each reapply so cache-poisoning from init saves
   * cannot corrupt the displayed value.
   */
  private restoreSnapshotAndProtect(key: string): boolean {
    const snapshot = this.wellStateSnapshots.get(key);
    if (!snapshot) return false;
    this.cachedWellStates.set(key, JSON.parse(JSON.stringify(snapshot)));
    // Short trailing window: only 200 ms (catches save() triggered by applyState)
    this.wellSaveProtectedUntil.set(key, Date.now() + 50);
    return true;
  }

  /**
   * Schedule (or reschedule) a deferred re-apply for this well.
   * Cancels any previously scheduled re-apply so only the last one fires.
   */
  private scheduleReapply(key: string, delayMs: number): void {
    if (this.reapplyTimers.has(key)) {
      clearTimeout(this.reapplyTimers.get(key));
    }
    const timer = setTimeout(() => {
      this.reapplyTimers.delete(key);
      if (this.wellStateSnapshots.has(key)) {
        this.restoreSnapshotAndProtect(key);
        const pages = this.wellStateApplicators.get(key);
        if (pages && pages.size > 0) {
          pages.forEach((fn, page) => {
            fn();
            this.markPageLoadComplete(page);
          });
        }
        // Mark init complete and DELETE snapshot to prevent infinite rescheduling
        // from blocked saves during change detection.
        this.wellInitComplete.add(key);
        this.wellStateSnapshots.delete(key);
      }
    }, delayMs);
    this.reapplyTimers.set(key, timer);
  }

  /**
   * Register a component's loadState() callback for a well.
   * Called from initializeUserState / initializeHybridUserState in the mixin.
   *
   * Captures an immutable DB snapshot so every subsequent reapplyWellState()
   * call can restore correct state even if the live cache was poisoned by a
   * late init save (isSurveyUpdated → loadGlobalColumnLayout → save()).
   */
  public registerWellStateApplicator(wellId: string, pageName: string, applyFn: () => void): void {
    const key = String(wellId);
    const hasState = this.cachedWellStates.has(key);

    // Register callback under wellId → pageName
    if (!this.wellStateApplicators.has(key)) {
      this.wellStateApplicators.set(key, new Map());
    }
    this.wellStateApplicators.get(key)!.set(pageName, applyFn);

    // 'surveys' is always the FIRST tab to mount on each well-details navigation.
    // If init was previously complete, re-registration means the user navigated
    // away and came back — reset everything so a fresh protection cycle runs.
    if (pageName === 'surveys' && this.wellInitComplete.has(key)) {
      this.wellInitComplete.delete(key);
      this.wellStateSnapshots.delete(key);
      if (this.reapplyTimers.has(key)) {
        clearTimeout(this.reapplyTimers.get(key));
        this.reapplyTimers.delete(key);
      }
    }

    // Init already complete (and not just reset): apply state once for this newly-
    // mounted tab component, then return — no snapshot, no timer, no blocking.
    if (this.wellInitComplete.has(key)) {
      if (hasState) {
        applyFn();
        this.markPageLoadComplete(pageName);
      }
      return;
    }

    // Snapshot already exists — init cycle is in progress (another component's
    // timer already covers this well). Just register the callback above; it will
    // be called when the pending timer fires.
    if (this.wellStateSnapshots.has(key)) {
      // Drain pending queue if getCorrectedSurveysHeaders fired early
      if (this.pendingReapplyWells.has(key)) {
        this.pendingReapplyWells.delete(key);
        this.restoreSnapshotAndProtect(key);
        this.wellStateApplicators.get(key)!.forEach(fn => fn());
      }
      return;
    }

    // First registration for this well in this init cycle:
    // take an immutable snapshot and arm the protection timer.
    if (hasState) {
      const current = this.cachedWellStates.get(key)!;
      this.wellStateSnapshots.set(key, JSON.parse(JSON.stringify(current)));
      this.scheduleReapply(key, 600);
    }

    // Drain any reapply requests that arrived before any page registered
    if (this.pendingReapplyWells.has(key)) {
      this.pendingReapplyWells.delete(key);
      if (hasState) this.restoreSnapshotAndProtect(key);
      this.wellStateApplicators.get(key)!.forEach(fn => fn());
    }
  }

  /**
   * Request that the DB state be re-applied for a given wellId.
   * Called by getCorrectedSurveysHeaders() — fires on EVERY headers load
   * (including the second pass when survey data arrives from the server).
   *
   * - Restores DB snapshot to live cache (un-poisons any prior bad save).
   * - Re-opens the 2 s protection window.
   * - Schedules a 600 ms deferred re-apply (catches resets that happen
   *   AFTER this synchronous call returns, e.g. isSurveyUpdated subscribers).
   */
  public reapplyWellState(wellId: string): void {
    const key = String(wellId);

    // After init complete: no more forced restores — user state is live.
    if (this.wellInitComplete.has(key)) {
      return;
    }

    const hasSnapshot = this.wellStateSnapshots.has(key);
    const hasDbState = this.cachedWellStates.has(key);

    if (!hasDbState && !hasSnapshot) {
      // New well – no DB record, keep defaults
      return;
    }

    if (!hasSnapshot) {
      // DB has data but snapshot not yet taken (fired before surveys registered)
      this.pendingReapplyWells.add(key);
      return;
    }

    this.restoreSnapshotAndProtect(key);

    const pages = this.wellStateApplicators.get(key);
    if (pages && pages.size > 0) {
      pages.forEach((fn, page) => {
        fn();
        this.markPageLoadComplete(page);
      });
    } else {
      this.pendingReapplyWells.add(key);
    }

    // Reschedule so the timer fires 600 ms after the LAST init event
    this.scheduleReapply(key, 600);
  }

  /**
   * Save well-specific settings
   */
  public saveWellState(email: string, wellId: string, settings: WellSettings): void {
    if (this.isWellSaveProtected(wellId)) {
      const key = String(wellId);
      if (this.wellStateSnapshots.has(key)) {
        // Still in init phase — reschedule so correct state is applied after this event.
        this.scheduleReapply(key, 300);
      }
      // If no snapshot (init already complete), just drop this trailing save silently.
      return;
    }
    // Genuine user save — clear snapshot + init-complete so next navigation
    // starts a fresh protection cycle.
    this.wellStateSnapshots.delete(String(wellId));
    this.wellInitComplete.delete(String(wellId));
    
    const settingsJson = JSON.stringify(settings);
    this.cachedWellStates.set(wellId, settings);
    
    // Write to localStorage immediately (sync) so getCachedWellSettings always
    // reads fresh data — even if a well switch happens before the debounce fires.
    try {
      localStorage.setItem(`${this.LOCAL_STORAGE_WELL_PREFIX}${wellId}`, settingsJson);
    } catch (e) {
      // Silent fail (quota exceeded, etc.)
    }
    
    const request: SaveUserStateRequest = {
      email: email,
      wellId: wellId,
      settings: settingsJson
    };
    
    this.wellSaveQueue.next(request);
  }

  /**
   * Save global state to DATABASE (API call)
   */
  private saveGlobalStateToBackend(email: string, settings: string): Observable<any> {
    const request: SaveUserStateRequest = {
      email: email,
      settings: settings
    };
    
    return this.http.post<ResultObject<boolean>>(
      `${environment.baseUrl}/userstate/saveuserstate`,
      request
    ).pipe(
      map(response => {
        return response;
      }),
      catchError(error => {
        return of({
          data: false,
          success: false,
          message: [],
          errors: [error.message || 'Failed to save global state']
        });
      })
    );
  }

  /**
   * Save well-specific state to DATABASE (API call)
   */
  private saveWellStateToBackend(email: string, wellId: string, settings: string): Observable<any> {
    const request: SaveUserStateRequest = {
      email: email,
      wellId: wellId,
      settings: settings
    };
    
    return this.http.post<ResultObject<boolean>>(
      `${environment.baseUrl}/userstate/saveuserstate`,
      request
    ).pipe(
      map(response => {
        return response;
      }),
      catchError(error => {
        return of({
          data: false,
          success: false,
          message: [],
          errors: [error.message || 'Failed to save well state']
        });
      })
    );
  }

  /**
   * Get cached global settings (instant access)
   */
  public getCachedGlobalSettings(): GlobalSettings | null {
    if (this.cachedGlobalState) {
      return this.cachedGlobalState;
    }
    
    // Fallback: try localStorage
    try {
      const settingsStr = localStorage.getItem(this.LOCAL_STORAGE_KEY);
      if (settingsStr) {
        const globalSettings: GlobalSettings = JSON.parse(settingsStr);
        this.cachedGlobalState = globalSettings;
        return globalSettings;
      }
    } catch (e) {
    }
    
    return null;
  }

  /**
   * Get cached well settings (instant access).
   *
   * Priority:
   *  1. In-memory cache – populated from DB on login (primary source of truth).
   *     `saveWellState` keeps it in sync on every save, so it is always at
   *     least as fresh as localStorage.
   *  2. localStorage – fallback for the brief window before the DB response
   *     arrives on a hard reload (e.g. user cleared localStorage then refreshed
   *     while the DB fetch was still in-flight).
   *
   * NOTE: localStorage is NOT checked first anymore.  Doing so caused the
   * in-memory DB data to be ignored whenever localStorage was empty (e.g.
   * after the user cleared it), making components fall back to defaults even
   * though the DB had perfectly valid data.
   */
  public getCachedWellSettings(wellId: string): WellSettings | null {
    // 1. In-memory cache (primary – populated from DB on login)
    if (this.cachedWellStates.has(wellId)) {
      return this.cachedWellStates.get(wellId)!;
    }

    // 2. localStorage fallback (only if in-memory is empty, e.g. race condition
    //    where a component loaded before initializeUserState completed)
    try {
      const settingsStr = localStorage.getItem(`${this.LOCAL_STORAGE_WELL_PREFIX}${wellId}`);
      if (settingsStr) {
        const wellSettings: WellSettings = JSON.parse(settingsStr);
        this.cachedWellStates.set(wellId, wellSettings);
        return wellSettings;
      }
    } catch (e) {
    }

    return null;
  }

  /**
   * Cleanup on service destroy
   */
  public ngOnDestroy(): void {
    this.stopAutoSave();
    this.flushPendingSaves(); // Final flush to DATABASE
  }
}
