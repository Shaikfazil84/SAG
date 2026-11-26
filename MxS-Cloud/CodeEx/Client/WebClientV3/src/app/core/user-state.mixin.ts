import { take } from 'rxjs/operators';
import { CommonService } from '../services/common.service';
import { InternalUserCommonService } from '../services/internal-user-common.service';
import { UserStateService } from '../services/user-state.service';

/**
 * Simple User State Mixin - Minimal code in components
 */

export interface UserStateComponent {
  _commonService: CommonService;
  _internalUserCommonService: InternalUserCommonService;
  _userStateService: UserStateService;
}

/**
 * Return type for initializeUserState with save and reload functions
 */
export interface UserStateManager {
  save: () => void;
  reload: () => void;
  clear: () => void;
}
export interface HybridStateConfig<T = any> {
  extractGlobalSettings: (state: T) => any;
  extractWellSettings: (state: T) => any;
  mergeSettings: (globalSettings: any, wellSettings: any) => T;
}
/**
 * Initialize state management for a component
 * @param pageName - Unique page identifier (e.g., 'charts', 'plan', 'runs')
 * @param component - Component instance
 * @param getCurrentState - Function that returns current state to save
 * @param applyState - Function that applies loaded state
 * @param resetToDefaults - Optional function to reset to default state when no saved settings exist
 * @returns Object with save() and reload() functions
 */
export function initializeUserState<T = any>(
  pageName: string,
  component: UserStateComponent,
  getCurrentState: () => T,
  applyState: (settings: T) => void,
  resetToDefaults?: () => void
): UserStateManager {
  // Initial load of saved state
  const loadState = () => {
    const email = component._commonService.userInfo?.email;
    const wellId = component._internalUserCommonService.selectedWellDataForInternalUser?.Id;
    
    if (email && wellId) {
      const wellSettings = component._userStateService.getCachedWellSettings(wellId);
      if (wellSettings?.pages?.[pageName]) {
        applyState(wellSettings.pages[pageName] as T);
      } else {
        if (resetToDefaults) {
          resetToDefaults();
        }
      }
    }
  };

  // Initial load (synchronous – reads from in-memory cache populated during login)
  loadState();

  // Register this component's loadState callback so UserStateService can re-apply
  // DB state after post-init events reset the UI to defaults (e.g. isSurveyUpdated).
  const _wellIdForApplicator = component._internalUserCommonService.selectedWellDataForInternalUser?.Id;
  if (_wellIdForApplicator != null) {
    component._userStateService.registerWellStateApplicator(String(_wellIdForApplicator), pageName, loadState);
  }

  // dbStateLoaded tracks whether the DB response has been processed at least once.
  // It starts false and flips to true when stateLoaded$ fires (synchronously if DB
  // data already arrived, asynchronously on first load).
  // save() is blocked until this flag is true to prevent accidental overwrites:
  // e.g. if applyState() triggers a setter that calls save() before columns are
  // populated from DB (which would overwrite 667px with the default 120px).
  
  // Check synchronously if DB already loaded (prevents ReplaySubject timing issue)
  let dbStateLoaded = component._userStateService.dbInitComplete;

  // Race-condition guard: if this component's ngOnInit ran BEFORE
  // initializeUserState() finished its async DB fetch (e.g. hard-refresh after
  // clearing localStorage), the cache was empty and resetToDefaults() was
  // called above.  stateLoaded$ is a ReplaySubject(1), so:
  //   • If the DB response already arrived  → fires synchronously right now.
  //   • If it hasn't arrived yet            → fires once when it does.
  // Either way we retry loadState() exactly once, which will now find real DB
  // data in the in-memory cache and overwrite the default state.
  if (!dbStateLoaded) {
    // DB not ready yet, wait for it to load then reload state
    component._userStateService.stateLoaded$
      .pipe(take(1))
      .subscribe(() => {
        dbStateLoaded = true;
        loadState();
      });
  } else {
    // DB already loaded during login, reload to ensure we have latest data from cache
    loadState();
  }

  // Return save and reload functions
  return {
    save: () => {
      // Block saves until DB state has been loaded — prevents default column
      // widths from overwriting real DB data during component initialization.
      if (!dbStateLoaded) return;

      const email = component._commonService.userInfo?.email;
      const wellId = component._internalUserCommonService.selectedWellDataForInternalUser?.Id;
      
      if (!email || !wellId) return;

      let wellSettings = component._userStateService.getCachedWellSettings(wellId);
      
      // If no cached settings exist (new well or cleared localStorage), create empty structure
      if (!wellSettings) {
        // Try String conversion as fallback
        const wellIdStr = String(wellId);
        wellSettings = component._userStateService.getCachedWellSettings(wellIdStr);
        
        if (!wellSettings) {
          // Create new well settings structure
          wellSettings = {
            wellId: String(wellId),
            wellName: component._internalUserCommonService.selectedWellDataForInternalUser?.Name,
            pages: {}
          };
        }
      }

      wellSettings.pages[pageName] = getCurrentState();
      component._userStateService.saveWellState(email, wellId, wellSettings);
    },
    reload: loadState,
    clear: () => {
      const email = component._commonService.userInfo?.email;
      const wellId = component._internalUserCommonService.selectedWellDataForInternalUser?.Id;
      
      if (!email || !wellId) return;

      // Step 1: Clear localStorage immediately
      try {
        localStorage.removeItem(`mxs_well_state_${wellId}`);
      } catch (e) {
        // Silent fail
      }

      // Step 2: Delete well state from backend (async - don't wait)
      component._userStateService.deleteWellState(email, wellId).subscribe();
      
      // Step 3: Reset to defaults IMMEDIATELY
      if (resetToDefaults) {
        resetToDefaults();
      }
    }
  };
}

/**
 * Initialize HYBRID state management (global + well-specific)
 * - Global settings (e.g., column config) apply to ALL wells
 * - Well-specific settings (e.g., table height, scroll) remain per-well
 * 
 * @param pageName - Unique page identifier (e.g., 'runs', 'solutions')
 * @param component - Component instance
 * @param getCurrentState - Function that returns current state to save
 * @param applyState - Function that applies loaded state
 * @param hybridConfig - Configuration for splitting global vs well-specific settings
 * @param resetToDefaults - Optional function to reset to default state
 * @returns Object with save() and reload() functions
 */
export function initializeHybridUserState<T = any>(
  pageName: string,
  component: UserStateComponent,
  getCurrentState: () => T,
  applyState: (settings: T) => void,
  hybridConfig: HybridStateConfig<T>,
  resetToDefaults?: () => void
): UserStateManager {
  
  // Load state on initialization
  const loadState = () => {
    const email = component._commonService.userInfo?.email;
    const wellId = component._internalUserCommonService.selectedWellDataForInternalUser?.Id;
    
    if (!email || !wellId) {
      if (resetToDefaults) resetToDefaults();
      return;
    }

    // Load global settings (column configuration)
    let globalSettings = component._userStateService.getCachedGlobalSettings();
    
    // FALLBACK: Check localStorage if cache is empty (handles refresh before DB save)
    if (!globalSettings) {
      try {
        const localData = localStorage.getItem('mxs_user_state');
        if (localData) {
          globalSettings = JSON.parse(localData);
        }
      } catch (e) {
        // Silent fail
      }
    }
    
    // Try multiple possible keys for backward compatibility
    let globalPageSettings = globalSettings?.[`${pageName}Columns`] || 
                             globalSettings?.[`${pageName}Headers`] || 
                             null;
    
    // FALLBACK: Check legacy localStorage keys (runsHeaders, solutionsHeaders, etc.)
    if (!globalPageSettings) {
      try {
        const legacyKey = `${pageName}Headers`;
        const legacyData = localStorage.getItem(legacyKey);
        if (legacyData) {
          const parsedData = JSON.parse(legacyData);
          globalPageSettings = { columns: parsedData.map((header: any, index: number) => ({
            name: header.FriendlyName,
            width: `${header.ColumnWidth}px`,
            visible: header.Visible !== false,
            order: header.Order !== undefined ? header.Order : index
          }))};
        }
      } catch (e) {
        // Silent fail
      }
    }

    // Load well-specific settings (table height, scroll, sort)
    const wellSettings = component._userStateService.getCachedWellSettings(wellId);
    
    const wellPageSettings = wellSettings?.pages?.[pageName] || null;

    // Merge and apply
    if (globalPageSettings || wellPageSettings) {
      const mergedState = hybridConfig.mergeSettings(globalPageSettings, wellPageSettings);
      applyState(mergedState);
    } else {
      if (resetToDefaults) resetToDefaults();
    }
  };

  // Initial load (synchronous – reads from in-memory cache populated during login)
  loadState();

  // Register this component's loadState callback so UserStateService can re-apply
  // DB state after post-init events reset the UI to defaults (e.g. isSurveyUpdated).
  const _wellIdForHybrid = component._internalUserCommonService.selectedWellDataForInternalUser?.Id;
  if (_wellIdForHybrid != null) {
    component._userStateService.registerWellStateApplicator(String(_wellIdForHybrid), pageName, loadState);
  }

  // Race-condition guard: same as initializeUserState – retry once DB data arrives.
  // If DB is already loaded (late mount), set flag immediately and reload state.
  let dbStateLoaded = component._userStateService.dbInitComplete;
  
  if (!dbStateLoaded) {
    // DB not ready yet, wait for it to load then reload state
    component._userStateService.stateLoaded$
      .pipe(take(1))
      .subscribe(() => {
        dbStateLoaded = true;
        loadState();
      });
  } else {
    // DB already loaded during login, reload to ensure we have latest data from cache
    loadState();
  }

  // Return save and reload functions
  return {
    save: () => {
      // Block saves until DB state has been loaded (prevents default values
      // overwriting real DB data during component initialization).
      if (!dbStateLoaded) return;

      const email = component._commonService.userInfo?.email;
      const wellId = component._internalUserCommonService.selectedWellDataForInternalUser?.Id;
      
      if (!email || !wellId) return;

      // Block ALL saves (both global columns AND well-specific settings) while
      // the init reapply timer is pending. saveWellState() has its own guard but
      // saveGlobalState() does not — without this check, init events would
      // overwrite real saved column widths with defaults in cachedGlobalState.
      if (component._userStateService.isWellSaveProtected(String(wellId))) return;

      // CRITICAL: Clear global save protection for this page BEFORE saving.
      // This ensures genuine user saves (resize, drag) aren't blocked by the
      // page load protection window. Once we've passed the isWellSaveProtected
      // check above, we know this is a real user action, not an init event.
      component._userStateService.clearGlobalSaveProtection(pageName);

      const currentState = getCurrentState();

      // --- SAVE GLOBAL SETTINGS (applies to ALL wells) ---
      const globalPageSettings = hybridConfig.extractGlobalSettings(currentState);
      if (globalPageSettings) {
        // CRITICAL: Only pass the page-specific keys we're updating, not the entire
        // globalSettings object. This prevents unrelated keys (like listOfPinnedWells)
        // from being checked by the blocking logic in saveGlobalState().
        const settingsToSave = {
          [`${pageName}Columns`]: globalPageSettings,
          [`${pageName}Headers`]: globalPageSettings
        };
        
        // BACKWARD COMPATIBILITY: Also save directly to legacy localStorage key
        try {
          localStorage.setItem(`${pageName}Headers`, JSON.stringify(globalPageSettings));
        } catch (e) {
          // Silent fail
        }
        
        component._userStateService.saveGlobalState(email, settingsToSave);
      }

      // --- SAVE WELL-SPECIFIC SETTINGS (applies to THIS well only) ---
      const wellPageSettings = hybridConfig.extractWellSettings(currentState);
      if (wellPageSettings) {
        let wellSettings = component._userStateService.getCachedWellSettings(wellId);
        if (!wellSettings) {
          // CRITICAL: NEVER create empty pages{} - would wipe all other tabs' data!
          // Cache should ALWAYS be populated after DB init. If missing, something is wrong.
          
          // Try String recovery in case wellId type mismatch
          const wellIdStr = String(wellId);
          wellSettings = component._userStateService.getCachedWellSettings(wellIdStr);
          
          if (!wellSettings) {
            return; // ABORT - better to skip this save than lose all other pages
          }
        }
        wellSettings.pages[pageName] = wellPageSettings;
        component._userStateService.saveWellState(email, wellId, wellSettings);
      }
    },
    reload: loadState,
    clear: () => {
      const email = component._commonService.userInfo?.email;
      const wellId = component._internalUserCommonService.selectedWellDataForInternalUser?.Id;
      
      if (!email) return;

      // Step 1: Clear GLOBAL settings (columns) from localStorage immediately
      try {
        localStorage.removeItem(`${pageName}Headers`);
        localStorage.removeItem(`${pageName}Columns`);
        localStorage.removeItem('mxs_user_state');
      } catch (e) {
        // Silent fail
      }

      // Step 2: Clear WELL-SPECIFIC settings from localStorage
      if (wellId) {
        try {
          localStorage.removeItem(`mxs_well_state_${wellId}`);
        } catch (e) {
          // Silent fail
        }
        
        // Delete from backend (async - don't wait)
        component._userStateService.deleteWellState(email, wellId).subscribe();
      }

      // Step 3: Clear global settings from backend (async - don't wait)
      try {
        let globalSettings = component._userStateService.getCachedGlobalSettings() || {};
        delete globalSettings[`${pageName}Headers`];
        delete globalSettings[`${pageName}Columns`];
        component._userStateService.saveGlobalState(email, globalSettings);
      } catch (e) {
        // Silent fail
      }

      // Step 4: Reset to defaults IMMEDIATELY (don't wait for backend)
      if (resetToDefaults) {
        resetToDefaults();
      }
    }
  };
}
