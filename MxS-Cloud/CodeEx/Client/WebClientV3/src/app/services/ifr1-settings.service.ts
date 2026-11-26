import { Injectable } from '@angular/core';

export interface Ifr1Settings {
  websiteId: string;
}

const STORAGE_KEY = 'mxs_bgs_config_v2';

// Held plaintext BGS credentials; removed from every browser on first load of this version.
const LEGACY_STORAGE_KEY = 'mxs_bgs_config_v1';

@Injectable({ providedIn: 'root' })
export class IfR1SettingsService {
  constructor() {
    localStorage.removeItem(LEGACY_STORAGE_KEY);
  }

  // An empty websiteId tells the server to fall back to the active BGS website.
  get(): Ifr1Settings {
    const raw = localStorage.getItem(STORAGE_KEY);
    if (!raw) {
      return { websiteId: '' };
    }
    try {
      const data = JSON.parse(raw) as Ifr1Settings;
      return { websiteId: data?.websiteId || '' };
    } catch {
      localStorage.removeItem(STORAGE_KEY);
      return { websiteId: '' };
    }
  }

  save(cfg: Ifr1Settings) {
    localStorage.setItem(STORAGE_KEY, JSON.stringify({ websiteId: cfg.websiteId || '' }));
  }
}
