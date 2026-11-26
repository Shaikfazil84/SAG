/**
 * User State Management Models
 * Matches backend structure for user preferences
 */

/**
 * Response model for getting complete user state (global + all wells)
 */
export interface UserStateResponse {
  email: string;
  globalSettings: string;  // JSON string
  wellSettings: WellStateInfo[];
  lastUpdated: Date;
}

/**
 * Well-specific state information
 */
export interface WellStateInfo {
  wellId: string;
  settings: string;  // JSON string
  lastUpdated: Date;
}

/**
 * Request model for saving user state
 */
export interface SaveUserStateRequest {
  email: string;
  wellId?: string;  // Optional - if provided, saves well-specific state
  settings: string;  // JSON string
}

/**
 * Global settings structure (parsed from GlobalSettings JSON)
 */
export interface GlobalSettings {
  email?: string;
  theme?: string;
  dashboardView?: string;
  homeColumns?: ColumnSettings[];
  lockFilter?: number; // Lock column filter preference (LockOptionsEnum)
  rocFilter?: number; // ROC column filter preference (MxSROCOptions)
  homeDashboardPanelHeight?: number; // Dashboard panel height on home page
  wellDetailsDashboardPanelHeight?: number; // Dashboard panel height on well details page
  dashboardZoom?: number; // Dashboard zoom slider position (0-100, default 50 = middle = 0% actual zoom)
  [key: string]: any; // Allow additional properties for backward compatibility with legacy localStorage data
}

/**
 * Well-specific settings structure (parsed from WellSettings JSON)
 */
export interface WellSettings {
  wellId: string;
  wellName?: string;
  pages: {
    runs?: PageTableSettings;
    solutions?: PageTableSettings;
    originals?: PageTableSettings;
    magSettings?: PageTableSettings;
    surveys?: {
      raw?: PageTableSettings;
      corrected?: PageTableSettings;
      derived?: PageTableSettings;
    };
    uncertainty?: PageTableSettings & {
      splitPanePosition?: number;
    };
    charts?: ChartSettings;
  };
}

/**
 * Column settings for tables
 */
export interface ColumnSettings {
  name: string;
  width?: string;
  visible?: boolean;
  order?: number;
}

/**
 * Table settings for a page
 */
export interface PageTableSettings {
  columns?: ColumnSettings[];
  templateColumns?: { [templateId: string]: ColumnSettings[] }; // Template-specific column settings
  tableHeight?: number;
  scrollTop?: number;
  sortField?: string;
  sortOrder?: 'asc' | 'desc';
  selectedRunNumber?: string;
  selectedCategory?: number;
  importTemplateId?: string;
  exportTemplateId?: string;
  viewTemplateId?: string;
  isAutoProcessEnabled?: boolean;
  isSkipPreviewEnabled?: boolean;
  isShowDefinativeEnabled?: boolean;
  columnLayoutTimestamp?: number; // Timestamp when column layout was saved for this well
}

/**
 * Chart-specific settings
 */
export interface ChartSettings {
  selectedChart?: number;
  showLegends?: boolean;
  showQC?: boolean;
  showToolbar?: boolean;
  showLegend?: boolean;
  showPumpStatus?: boolean;
  pointLabels?: boolean;
  isSeriesFilteringEnabled?: boolean;
  selectedKeys?: string;
  seriesSelectedParentKeys?: { [runKey: string]: string[] };
  chartFilterStates?: { [chartType: number]: { selectedKeys: string; seriesSelectedParentKeys: { [runKey: string]: string[] } } };
  chartToolbarStates?: { [chartType: number]: { pointLabels: boolean, showLegends: boolean, showPumpStatus: boolean, showQC: boolean } };
  selectedAzimuthType?: number;
  chartZoomStates?: { [chartType: number]: { start: number, end: number, allDataZoom?: { start: number, end: number }[] } }; // Zoom per chart type (X-axis + all Y-axis sliders)
  seriesProperties?: { [seriesName: string]: any }; // Per-series custom properties (labels, colors, line styles, etc.)
  currentZoomState?: {
    start?: number;
    end?: number;
  };
  xAxisConfig?: {
    decimal?: number;
    step?: number;
    interlacedColor?: string;
  };
  yAxisConfig?: {
    decimal?: number;
    step?: number;
    interlacedColor?: string;
  };
  chartSplitHeight?: number;
  dataGridSplitHeight?: number;
  // Legacy properties for backward compatibility
  zoomLevel?: {
    start: number;
    end: number;
  };
  seriesVisible?: string[];
  xAxisMin?: number;
  xAxisMax?: number;
  yAxisMin?: number;
  yAxisMax?: number;
  chartType?: string;
}

/**
 * Result object wrapper (matches backend ResultObject pattern)
 */
export interface ResultObject<T> {
  data: T | null;
  success: boolean;
  message: string[];
  errors: string[];
}
