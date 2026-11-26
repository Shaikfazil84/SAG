import { CommonModule } from '@angular/common';
import { AfterViewInit, ChangeDetectionStrategy, ChangeDetectorRef, Component, DoCheck, ElementRef, EventEmitter, HostListener, Input, NgZone, OnChanges, OnDestroy, OnInit, Output, SimpleChanges, ViewChild } from '@angular/core';
import { Subject, of } from 'rxjs';
import { takeUntil, tap, catchError, finalize } from 'rxjs/operators';
import { NzTableModule, NzTableSortOrder } from 'ng-zorro-antd/table';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzEmptyModule } from 'ng-zorro-antd/empty';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzPageHeaderModule } from 'ng-zorro-antd/page-header';
import { NzResizableModule, NzResizeEvent } from 'ng-zorro-antd/resizable';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzFormModule } from 'ng-zorro-antd/form';
import { FormsModule } from '@angular/forms';
import { IfsResultsResponse, IfsTableColumn } from 'src/app/models/Ifs/IfsModels';
import { ThemeService } from 'src/app/services/theme.service';
import { IfsChartsComponent } from '../ifs-charts/ifs-charts.component';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { ExternalUserCommonService } from 'src/app/services/external-user-common.service';
import { CommonService } from 'src/app/services/common.service';
import { UnitsHandlingService } from 'src/app/services/units-handling.service';
import { CommunicationService } from 'src/app/services/communication.service';
import { NzModalModule, NzModalRef, NzModalService } from 'ng-zorro-antd/modal';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { NzContextMenuService, NzDropDownModule, NzDropdownMenuComponent } from 'ng-zorro-antd/dropdown';
import { NzToolTipModule } from 'ng-zorro-antd/tooltip';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import * as ExcelJS from 'exceljs';
import { saveAs } from 'file-saver';

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

@Component({
  selector: 'app-ifs-results',
  standalone: true,
  imports: [CommonModule, FormsModule, NzTableModule, NzButtonModule, NzEmptyModule, NzIconModule, NzPageHeaderModule, NzResizableModule, NzSelectModule, NzFormModule, IfsChartsComponent, NzModalModule, NzDropDownModule, NzToolTipModule, NzCheckboxModule],
  templateUrl: './ifs-results.component.html',
  styleUrl: './ifs-results.component.less',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class IfsResultsComponent implements OnInit, AfterViewInit, OnDestroy, OnChanges, DoCheck {
  @Input() response: IfsResultsResponse | null = null;
  @Input() runOptions: Array<{ value: string; label: string }> = [];
  @Input() selectedRun: string = '';
  @Output() selectedRunChange = new EventEmitter<string>();
  @Input() processDisabled: boolean = false;
  @Input() processDisabledReason: string = 'No active IFS data available.';
  @Input() importDisabled: boolean = false;
  @Input() inputsDisabled: boolean = false;
  @Input() lockReason: string = '';
  @Input() activeTab: 'data' | 'inputs' | 'filteredCi' | 'calc' | 'charts' = 'data';
  @Output() activeTabChange = new EventEmitter<'data' | 'inputs' | 'filteredCi' | 'calc' | 'charts'>();
  @Output() reset = new EventEmitter<void>();
  @Output() process = new EventEmitter<void>();
  @Output() import = new EventEmitter<void>();
  @ViewChild('ifsChartsRef') ifsChartsRef!: IfsChartsComponent;
  @ViewChild('inputsContextMenu') inputsContextMenuRef!: NzDropdownMenuComponent;

  chartsDataGridVisible = false;
  private cachedAllChartsExportData: { chartName: string; depthUnit: string; seriesData: { name: string; data: number[][] }[]; imageBase64: string | null }[] | null = null;
  // Keeps <app-ifs-charts> mounted off-screen while we cache export data after leaving the Charts tab.
  keepChartsMountedForCache = false;
  private cachePromise: Promise<void> | null = null;

  hoveredDepth: number | null = null;
  selectedDepth: number | null = null;
  selectedTheme: string = '';
  showNorth = true;
  showEast = true;
  showTVD = true;

  // Independent hover/select state for Calc tab panels
  calcHoveredIndex: { smoothed: number | null; interpolated: number | null; tied: number | null } = { smoothed: null, interpolated: null, tied: null };
  calcSelectedIndex: { smoothed: number | null; interpolated: number | null; tied: number | null } = { smoothed: null, interpolated: null, tied: null };

  // Sorted data arrays
  finalSurveyData: any[] = [];
  mwdSurveyData: any[] = [];
  inputsData: any[] = [];
  filteredCiData: any[] = [];
  smoothedCiData: any[] = [];
  interpolatedMwdData: any[] = [];
  tiedIncData: any[] = [];

  // Multi-select state for inputs table
  selectedInputRows = new Set<any>();
  contextMenuRow: any = null;
  isDraggingInputs = false;

  // Export cancellation state (ESC to cancel Excel export)
  private isExporting = false;
  private exportCancelled = false;
  private dragStartIdx: number | null = null;
  private lastSelectedInputIdx: number | null = null;
  private dragPreservedSelection: any[] = [];
  private wasDraggingInputs = false;
  private dragMouseUpListener = () => { this.isDraggingInputs = false; };
  private _bulkUpdating = false;

  // Pre-filtered visible headers — recomputed only when data/config changes.
  visibleFinalSurveyHeaders: IfsTableColumn[] = [];
  visibleMwdSurveyHeaders: IfsTableColumn[] = [];
  visibleInputsHeaders: IfsTableColumn[] = [];
  visibleFilteredCiHeaders: IfsTableColumn[] = [];
  visibleSmoothedCiHeaders: IfsTableColumn[] = [];
  visibleInterpolatedMwdHeaders: IfsTableColumn[] = [];
  visibleTiedIncHeaders: IfsTableColumn[] = [];

  // Dynamic scroll widths computed from visible header widths
  finalSurveyScrollX = '780px';
  mwdSurveyScrollX = '780px';
  inputsScrollX = '740px';
  filteredCiScrollX = '570px';
  smoothedCiScrollX = '500px';
  interpolatedMwdScrollX = '400px';
  tiedIncScrollX = '400px';

  // Header configurations loaded from json/ifs/IfsResultsHeaders.json
  finalSurveyHeaders: IfsTableColumn[] = [];
  mwdSurveyHeaders: IfsTableColumn[] = [];
  inputsHeaders: IfsTableColumn[] = [];
  filteredCiHeaders: IfsTableColumn[] = [];
  smoothedCiHeaders: IfsTableColumn[] = [];
  interpolatedMwdHeaders: IfsTableColumn[] = [];
  tiedIncHeaders: IfsTableColumn[] = [];

  // Conditional visibility for Calc tab Az columns (driven by UseAngDiffFilter)
  showAzColumns = false;

  startDepthEnabled = true;

  trackByIndex = (index: number): number => index;

  // Stable trackBy by Depth — keeps the same DOM row when sorting/toggling.
  trackByDepth = (index: number, row: any): number => (row?.Depth ?? index);

  // Stable trackBy for header *ngFor.
  trackByHeaderKey = (_: number, header: IfsTableColumn): string => header.key;

  private destroy$ = new Subject<void>();

  // Cached last unitSystem so we can detect changes in ngDoCheck
  private _lastUnitSystem: 'Metric' | 'English' | null = null;

  get unitSystem(): 'Metric' | 'English' {
    if (this._commonService.isInternalUser) {
      return this._internalUserCommonService.selectedWellDataForInternalUser?.UnitSystem === 1 ? 'Metric' : 'English';
    }
    return this._externalUserCommonService.selectedWellDataForExternalUser?.UnitSystem === '1' ? 'Metric' : 'English';
  }

  getUnitLabel(header: IfsTableColumn): string {
    if (!header.unitName) return '';
    if (header.requiresUnitConversion) {
      return this.unitSystem === 'Metric' ? 'm' : 'ft';
    }
    return header.unitName;
  }

  formatValueNoCommas(value: any, header: IfsTableColumn): string {
    if (value == null || value === undefined) return '-';
    const numericValue = typeof value === 'string' ? parseFloat(value) : value;
    if (isNaN(numericValue)) return '-';
    const unitSystemNum = this.unitSystem === 'Metric' ? 1 : 0;
    return this._unitsHandlingService.formatNumberNoCommas(numericValue, unitSystemNum, header.FormatType, header.key);
  }

  onResize({ width }: NzResizeEvent, header: IfsTableColumn): void {
    header.width = `${width}px`;
    this.recomputeScrollWidths();
  }

  private recomputeScrollWidths(): void {
    this.finalSurveyScrollX = this.computeScrollX(this.visibleFinalSurveyHeaders);
    this.mwdSurveyScrollX = this.computeScrollX(this.visibleMwdSurveyHeaders);
    this.inputsScrollX = this.computeScrollX(this.visibleInputsHeaders);
    this.filteredCiScrollX = this.computeScrollX(this.visibleFilteredCiHeaders);
    this.smoothedCiScrollX = this.computeScrollX(this.visibleSmoothedCiHeaders);
    this.interpolatedMwdScrollX = this.computeScrollX(this.visibleInterpolatedMwdHeaders);
    this.tiedIncScrollX = this.computeScrollX(this.visibleTiedIncHeaders);
  }

  private leftBody: HTMLElement | null = null;
  private rightBody: HTMLElement | null = null;
  private leftHandler!: () => void;
  private rightHandler!: () => void;
  private observer: MutationObserver | null = null;
  private previousTab: string = 'data';

  constructor(
    private el: ElementRef,
    private cdr: ChangeDetectorRef,
    private zone: NgZone,
    public _internalUserCommonService: InternalUserCommonService,
    private _externalUserCommonService: ExternalUserCommonService,
    public _commonService: CommonService,
    private _unitsHandlingService: UnitsHandlingService,
    private _communicationService: CommunicationService,
    public _themeService: ThemeService,
    private _modalService: NzModalService,
    private _notification: NzNotificationService,
    private _nzContextMenuService: NzContextMenuService,
  ) {}

  ngOnInit(): void {
    document.addEventListener('mouseup', this.dragMouseUpListener);
    // Load header configurations from JSON
    this._communicationService.getIfsResultsHeaders().pipe(takeUntil(this.destroy$)).subscribe((data: any) => {
      this.finalSurveyHeaders = data.finalSurveyHeaders;
      this.mwdSurveyHeaders = data.mwdSurveyHeaders;
      this.inputsHeaders = data.inputsHeaders;
      this.filteredCiHeaders = data.filteredCiHeaders || [];
      this.smoothedCiHeaders = data.smoothedCiHeaders || [];
      this.interpolatedMwdHeaders = data.interpolatedMwdHeaders || [];
      this.tiedIncHeaders = data.tiedIncHeaders || [];
      this.refreshUnitLabels();
      this.recomputeVisibleHeaders();

      this.formatRows(this.finalSurveyData, this.finalSurveyHeaders);
      this.formatRows(this.mwdSurveyData, this.mwdSurveyHeaders);
      this.formatRows(this.inputsData, this.inputsHeaders);
      this.formatRows(this.filteredCiData, this.filteredCiHeaders);
      this.formatRows(this.smoothedCiData, this.smoothedCiHeaders);
      this.formatRows(this.interpolatedMwdData, this.interpolatedMwdHeaders);
      this.formatRows(this.tiedIncData, this.tiedIncHeaders);

      this.cdr.markForCheck();
    });

    // Subscribe to unit-system changes so we re-format cached cells
    this._internalUserCommonService.unitSystemChanged
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => {
        this._lastUnitSystem = this.unitSystem;
        this.refreshUnitLabels();
        this.formatRows(this.finalSurveyData, this.finalSurveyHeaders);
        this.formatRows(this.mwdSurveyData, this.mwdSurveyHeaders);
        this.formatRows(this.inputsData, this.inputsHeaders);
        this.formatRows(this.filteredCiData, this.filteredCiHeaders);
        this.formatRows(this.smoothedCiData, this.smoothedCiHeaders);
        this.formatRows(this.interpolatedMwdData, this.interpolatedMwdHeaders);
        this.formatRows(this.tiedIncData, this.tiedIncHeaders);
        this.cdr.markForCheck();
      });
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['response']) {
      const runKey = this.response?.Configuration?.RunId?.toLowerCase();
      if (runKey) {
        this.startDepthEnabled = !this._internalUserCommonService.ifsStartDepthDisabledRunIds.has(runKey);
      }
      this.initSortedData();
      // Re-bind sync after Angular renders the new data
      this.cdr.markForCheck();
      requestAnimationFrame(() => this.rebindSync());
    }
  }

  // Re-format pre-computed cell strings if the unit system changed.
  ngDoCheck(): void {
    const current = this.unitSystem;
    if (current !== this._lastUnitSystem) {
      this._lastUnitSystem = current;
      this.refreshUnitLabels();
      this.formatRows(this.finalSurveyData, this.finalSurveyHeaders);
      this.formatRows(this.mwdSurveyData, this.mwdSurveyHeaders);
      this.formatRows(this.inputsData, this.inputsHeaders);
      this.formatRows(this.filteredCiData, this.filteredCiHeaders);
      this.formatRows(this.smoothedCiData, this.smoothedCiHeaders);
      this.formatRows(this.interpolatedMwdData, this.interpolatedMwdHeaders);
      this.formatRows(this.tiedIncData, this.tiedIncHeaders);
      this.cdr.markForCheck();
    }
  }

  ngAfterViewInit(): void {
    // Use MutationObserver to detect when virtual scroll viewports are rendered
    this.observer = new MutationObserver(() => {
      const viewports = this.el.nativeElement.querySelectorAll('.results-split cdk-virtual-scroll-viewport');
      if (viewports.length >= 2 && !this.leftBody) {
        this.bindSync();
        // Job done — stop observing to avoid firing on every virtual scroll DOM mutation
        this.observer?.disconnect();
      }
    });
    this.observer.observe(this.el.nativeElement, { childList: true, subtree: true });
    // Also try immediately in case already rendered
    if (this.bindSync()) {
      this.observer.disconnect();
    }
  }

  async onTabChange(tab: 'data' | 'inputs' | 'filteredCi' | 'calc' | 'charts'): Promise<void> {
    const leavingCharts = this.activeTab === 'charts' && tab !== 'charts';
    const returningToCharts = this.activeTab !== 'charts' && tab === 'charts';

    // If a background chart-cache is still running and the user is coming back to Charts,
    // cancel it so the visible chart isn't hijacked by the export loop's chart switching.
    if (returningToCharts && this.cachePromise && this.ifsChartsRef) {
      this.ifsChartsRef.cancelExportCache();
    }

    this.previousTab = this.activeTab;
    this.activeTab = tab;
    this.activeTabChange.emit(tab);
    if (tab === 'data') {
      // Re-bind sync when returning to data tab
      this.unbindSync();
      this.cdr.markForCheck();
      requestAnimationFrame(() => this.rebindSync());
    }

    // When leaving Charts, keep the component mounted off-screen and cache export data
    // in the background so the tab switch itself is instant.
    if (leavingCharts && this.ifsChartsRef) {
      const chartsRef = this.ifsChartsRef;
      this.keepChartsMountedForCache = true;
      this.cdr.markForCheck();
      this.cachePromise = (async () => {
        try {
          this.cachedAllChartsExportData = await chartsRef.getAllChartsExportData();
        } catch {
          // ignore — export will fall back to response-derived data
        } finally {
          this.keepChartsMountedForCache = false;
          this.cachePromise = null;
          this.cdr.markForCheck();
        }
      })();
    }

    this.cdr.markForCheck();
  }

  onProcess(): void {
    this.process.emit();
  }
  get approveDisabled(): boolean {
    const lockedBy = this._internalUserCommonService.selectedWellDataForInternalUser?.LockedBy?.toLowerCase();
    const currentUser = this._commonService.userInfo?.email?.toLowerCase();
    return !lockedBy || lockedBy !== currentUser;
  }

  onApprovalChange(isApproved: boolean): void {
    if (this.approveDisabled) return;
    const sessionId = this.response?.Configuration?.Id;
    const wellId = this.response?.Configuration?.WellId;
    if (!sessionId || !wellId) return;
    this._communicationService.ifsApproveSession(sessionId, isApproved, wellId).pipe(
      takeUntil(this.destroy$)
    ).subscribe({
      next: (res) => {
        if (res?.Success && this.response?.Configuration) {
          this.response.Configuration.IsApproved = isApproved;
          this._notification.success('IFS Approval', isApproved ? 'Results approved for external users' : 'Approval removed');
          this.cdr.markForCheck();
        } else {
          this._notification.error('IFS Approval', res?._messages?.[0] || 'Failed to update approval');
        }
      },
      error: () => {
        this._notification.error('IFS Approval', 'Failed to update approval');
      }
    });
  }

  isColumnVisible(header: IfsTableColumn): boolean {
    if (!header.conditionalKey) return true;
    return (this as any)[header.conditionalKey];
  }

  onRowHover(row: any): void {
    const d = row?.Depth ?? null;
    if (d === this.hoveredDepth) return;
    this.hoveredDepth = d;
    this.cdr.markForCheck();
  }

  onRowLeave(): void {
    if (this.hoveredDepth === null) return;
    this.hoveredDepth = null;
    this.cdr.markForCheck();
  }

  onRowSelect(row: any): void {
    this.selectedDepth = row?.Depth ?? null;
    this.selectedTheme = this._themeService.currentTheme;
    this.cdr.markForCheck();
  }

  // ── Calc tab: independent hover/select per panel ──
  onCalcRowHover(panel: 'smoothed' | 'interpolated' | 'tied', index: number): void {
    if (this.calcHoveredIndex[panel] === index) return;
    this.calcHoveredIndex[panel] = index;
    this.cdr.markForCheck();
  }

  onCalcRowLeave(panel: 'smoothed' | 'interpolated' | 'tied'): void {
    if (this.calcHoveredIndex[panel] === null) return;
    this.calcHoveredIndex[panel] = null;
    this.cdr.markForCheck();
  }

  onCalcRowSelect(panel: 'smoothed' | 'interpolated' | 'tied', index: number): void {
    this.calcSelectedIndex[panel] = index;
    this.selectedTheme = this._themeService.currentTheme;
    this.cdr.markForCheck();
  }

  // Notify IFS charts component about hover on data grid row
  onDataRowHoverForChart(row: any): void {
    this.hoveredDepth = row?.Depth ?? null;
    if (this.ifsChartsRef) {
      this.ifsChartsRef.onExternalRowHover(0);
    }
  }

  onDataRowLeaveForChart(): void {
    this.hoveredDepth = null;
    if (this.ifsChartsRef) {
      this.ifsChartsRef.onExternalRowLeave();
    }
  }

  private rebindSync(): void {
    this.unbindSync();
    this.leftBody = null;
    this.rightBody = null;
    this.bindSync();
  }

  private bindSync(): boolean {
    const splitContainer = this.el.nativeElement.querySelector('.results-split');
    if (!splitContainer) return false;
    const viewports = splitContainer.querySelectorAll('cdk-virtual-scroll-viewport');
    if (viewports.length < 2) return false;
    this.leftBody = viewports[0] as HTMLElement;
    this.rightBody = viewports[1] as HTMLElement;

    this.leftHandler = () => {
      this.rightBody!.removeEventListener('scroll', this.rightHandler);
      this.rightBody!.scrollTop = this.leftBody!.scrollTop;
      requestAnimationFrame(() => {
        this.rightBody?.addEventListener('scroll', this.rightHandler);
      });
    };
    this.rightHandler = () => {
      this.leftBody!.removeEventListener('scroll', this.leftHandler);
      this.leftBody!.scrollTop = this.rightBody!.scrollTop;
      requestAnimationFrame(() => {
        this.leftBody?.addEventListener('scroll', this.leftHandler);
      });
    };

    // Run scroll listeners outside Angular — they only mutate scrollTop, no CD needed.
    this.zone.runOutsideAngular(() => {
      this.leftBody!.addEventListener('scroll', this.leftHandler);
      this.rightBody!.addEventListener('scroll', this.rightHandler);
    });
    return true;
  }

  private unbindSync(): void {
    this.leftBody?.removeEventListener('scroll', this.leftHandler);
    this.rightBody?.removeEventListener('scroll', this.rightHandler);
  }

  private applyStartDepthFilter(rows: any[]): any[] {
    const startDepth = this.response?.Configuration?.StartDepth;
    if (!this.startDepthEnabled || startDepth == null) return rows;
    return rows.filter(r => (r?.Depth ?? -Infinity) >= startDepth);
  }

  toggleStartDepth(): void {
    if (this.inputsDisabled) return;
    this.startDepthEnabled = !this.startDepthEnabled;
    const runKey = this.response?.Configuration?.RunId?.toLowerCase();
    if (runKey) {
      const disabled = this._internalUserCommonService.ifsStartDepthDisabledRunIds;
      if (this.startDepthEnabled) disabled.delete(runKey); else disabled.add(runKey);
    }
    this.initSortedData();
    this.cdr.markForCheck();
  }

  private initSortedData(): void {
    this.inputsData = this.applyStartDepthFilter([...(this.response?.Inputs || [])]);
    // Without input rows the previously computed results are stale — show every
    // derived tab (Results/Filtered CI/Calc/Charts) as empty until Process re-runs.
    const hasInputs = (this.response?.Inputs || []).length > 0;
    this.finalSurveyData = hasInputs ? this.applyStartDepthFilter([...(this.response?.Results?.FinalSurvey || [])]) : [];
    this.mwdSurveyData = hasInputs ? this.applyStartDepthFilter([...(this.response?.Results?.MwdSurvey || [])]) : [];
    this.filteredCiData = hasInputs ? this.applyStartDepthFilter([...(this.response?.CalcOutput?.FilteredCi || [])]) : [];
    this.smoothedCiData = hasInputs ? this.applyStartDepthFilter([...(this.response?.CalcOutput?.SmoothedCi || [])]) : [];
    this.interpolatedMwdData = hasInputs ? this.applyStartDepthFilter([...(this.response?.CalcOutput?.InterpolatedMwd || [])]) : [];
    this.tiedIncData = hasInputs ? this.applyStartDepthFilter([...(this.response?.CalcOutput?.TiedInc || [])]) : [];

    // Determine Az column visibility from UseAngDiffFilter
    this.showAzColumns = this.response?.Configuration?.UseAngDiffFilter === true;

    // Pre-filter visible headers
    this.recomputeVisibleHeaders();

    // Pre-format every visible cell once
    this._lastUnitSystem = this.unitSystem;
    this.refreshUnitLabels();
    this.formatRows(this.finalSurveyData, this.finalSurveyHeaders);
    this.formatRows(this.mwdSurveyData, this.mwdSurveyHeaders);
    this.formatRows(this.inputsData, this.inputsHeaders);
    this.formatRows(this.filteredCiData, this.filteredCiHeaders);
    this.formatRows(this.smoothedCiData, this.smoothedCiHeaders);
    this.formatRows(this.interpolatedMwdData, this.interpolatedMwdHeaders);
    this.formatRows(this.tiedIncData, this.tiedIncHeaders);
  }

  private recomputeVisibleHeaders(): void {
    this.visibleFinalSurveyHeaders = this.finalSurveyHeaders.filter(h => this.isColumnVisible(h));
    this.visibleMwdSurveyHeaders = this.mwdSurveyHeaders.filter(h => this.isColumnVisible(h));
    this.visibleInputsHeaders = this.inputsHeaders.filter(h => this.isColumnVisible(h));
    this.visibleFilteredCiHeaders = this.filteredCiHeaders.filter(h => this.isColumnVisible(h));
    this.visibleSmoothedCiHeaders = this.smoothedCiHeaders.filter(h => this.isColumnVisible(h));
    this.visibleInterpolatedMwdHeaders = this.interpolatedMwdHeaders.filter(h => this.isColumnVisible(h));
    this.visibleTiedIncHeaders = this.tiedIncHeaders.filter(h => this.isColumnVisible(h));

    this.recomputeScrollWidths();
  }

  private computeScrollX(headers: IfsTableColumn[]): string {
    const total = headers.reduce((sum, h) => sum + (parseInt(h.width, 10) || 0), 0);
    return total > 0 ? `${total}px` : '100%';
  }

  // Cache per-header unit-label string; recomputed only when units actually change.
  private refreshUnitLabels(): void {
    for (const h of this.finalSurveyHeaders) h._unitLabel = this.getUnitLabel(h);
    for (const h of this.mwdSurveyHeaders) h._unitLabel = this.getUnitLabel(h);
    for (const h of this.inputsHeaders) h._unitLabel = this.getUnitLabel(h);
    for (const h of this.filteredCiHeaders) h._unitLabel = this.getUnitLabel(h);
    for (const h of this.smoothedCiHeaders) h._unitLabel = this.getUnitLabel(h);
    for (const h of this.interpolatedMwdHeaders) h._unitLabel = this.getUnitLabel(h);
    for (const h of this.tiedIncHeaders) h._unitLabel = this.getUnitLabel(h);
  }

  // Stores a display string for every (row, column) into row._fmt[key].
  // Uses column-first batched conversion to minimize per-row overhead on large datasets.
  private formatRows(rows: any[], headers: IfsTableColumn[]): void {
    if (!rows || rows.length === 0 || !headers || headers.length === 0) return;
    const unit = this.unitSystem;
    const unitNum = unit === 'Metric' ? 1 : 0;
    const fromShort = 'ft'; // Data is stored in English
    const toShort = unit === 'Metric' ? 'm' : 'ft';
    const needsConversion = fromShort !== toShort;
    const coreService = this._unitsHandlingService._coreUnitManagerService;

    // Ensure _fmt objects exist
    for (const row of rows) {
      if (!row._fmt) row._fmt = {};
    }

    for (const header of headers) {
      if (header.key === 'slNo' || header.key === 'Enabled') continue;
      const key = header.key;

      if (key === 'DateTime') {
        for (const row of rows) {
          row._fmt[key] = row[key] != null ? this.formatDateTime(row[key]) : '-';
        }
        continue;
      }

      if (header.requiresUnitConversion && needsConversion) {
        // Batch: collect all non-null values and their indices
        const values: number[] = [];
        const indices: number[] = [];
        for (let i = 0; i < rows.length; i++) {
          const raw = rows[i][key];
          if (raw == null) {
            rows[i]._fmt[key] = '-';
          } else {
            values.push(typeof raw === 'string' ? parseFloat(raw) : raw);
            indices.push(i);
          }
        }
        if (values.length > 0) {
          // Single bulk conversion call for entire column
          const result = coreService.uomConvert({
            value: values,
            from: fromShort,
            to: toShort,
            isshortunit: true
          });
          const converted = result?.value || [];
          for (let j = 0; j < indices.length; j++) {
            const num = converted[j];
            const val = typeof num === 'string' ? parseFloat(num) : num;
            rows[indices[j]]._fmt[key] = isNaN(val) ? '-' :
              this._unitsHandlingService.formatNumberNoCommas(val, unitNum, header.FormatType, key);
          }
        }
      } else {
        // No conversion needed — just format
        for (const row of rows) {
          const raw = row[key];
          if (raw == null) {
            row._fmt[key] = '-';
          } else {
            row._fmt[key] = this._unitsHandlingService.formatNumberNoCommas(
              raw, unitNum, header.FormatType, key);
          }
        }
      }
    }
  }

  private formatDateTime(value: any): string {
    if (!value) return '-';
    const d = new Date(value);
    if (isNaN(d.getTime())) return '-';
    const mm = String(d.getMonth() + 1).padStart(2, '0');
    const dd = String(d.getDate()).padStart(2, '0');
    const yyyy = d.getFullYear();
    const hh = String(d.getHours()).padStart(2, '0');
    const min = String(d.getMinutes()).padStart(2, '0');
    const ss = String(d.getSeconds()).padStart(2, '0');
    return `${mm}/${dd}/${yyyy} ${hh}:${min}:${ss}`;
  }

  private formatDateTimeExport(value: any): string {
    if (!value) return '-';
    const d = new Date(value);
    if (isNaN(d.getTime())) return '-';
    const mm = String(d.getMonth() + 1).padStart(2, '0');
    const dd = String(d.getDate()).padStart(2, '0');
    const yyyy = d.getFullYear();
    const hh = String(d.getHours()).padStart(2, '0');
    const min = String(d.getMinutes()).padStart(2, '0');
    const ss = String(d.getSeconds()).padStart(2, '0');
    // Extract full fractional seconds from the raw string to preserve any
    // sub-millisecond precision the backend provides (e.g. .NET's 7-digit ticks).
    // Falls back to 3-digit milliseconds if no fractional part is present.
    const rawStr = String(value);
    const fracMatch = rawStr.match(/\.(\d+)/);
    const frac = fracMatch ? fracMatch[1].replace(/0+$/, '') || '0' : String(d.getMilliseconds()).padStart(3, '0');
    return `${mm}/${dd}/${yyyy} ${hh}:${min}:${ss}.${frac}`;
  }

  onResultsSortChange(sortOrder: NzTableSortOrder, header: IfsTableColumn, source: 'final' | 'mwd'): void {
    // Update sort state on the source table headers
    const sourceHeaders = source === 'final' ? this.finalSurveyHeaders : this.mwdSurveyHeaders;
    sourceHeaders.forEach(h => h.sortOrder = h.key === header.key ? sortOrder : null);

    // Sync sort state to the other table by matching column name
    const targetHeaders = source === 'final' ? this.mwdSurveyHeaders : this.finalSurveyHeaders;
    targetHeaders.forEach(h => h.sortOrder = h.name === header.name ? sortOrder : null);

    // Sort both data arrays
    const finalHeader = this.finalSurveyHeaders.find(h => h.name === header.name);
    const mwdHeader = this.mwdSurveyHeaders.find(h => h.name === header.name);

    this.finalSurveyData = this.sortData(
      this.applyStartDepthFilter(this.response?.Results?.FinalSurvey || []),
      finalHeader?.key || header.key,
      sortOrder
    );
    this.mwdSurveyData = this.sortData(
      this.applyStartDepthFilter(this.response?.Results?.MwdSurvey || []),
      mwdHeader?.key || header.key,
      sortOrder
    );

    // Re-format after sort since array references changed
    this.formatRows(this.finalSurveyData, this.finalSurveyHeaders);
    this.formatRows(this.mwdSurveyData, this.mwdSurveyHeaders);
    this.cdr.markForCheck();
  }

  onInputsSortChange(sortOrder: NzTableSortOrder, header: IfsTableColumn): void {
    this.inputsHeaders.forEach(h => h.sortOrder = h.key === header.key ? sortOrder : null);
    this.inputsData = this.sortData(
      this.applyStartDepthFilter(this.response?.Inputs || []),
      header.key,
      sortOrder
    );
    this.formatRows(this.inputsData, this.inputsHeaders);
    this.cdr.markForCheck();
  }

  onFilteredCiSortChange(sortOrder: NzTableSortOrder, header: IfsTableColumn): void {
    this.filteredCiHeaders.forEach(h => h.sortOrder = h.key === header.key ? sortOrder : null);
    this.filteredCiData = this.sortData(
      this.applyStartDepthFilter(this.response?.CalcOutput?.FilteredCi || []),
      header.key,
      sortOrder
    );
    this.formatRows(this.filteredCiData, this.filteredCiHeaders);
    this.cdr.markForCheck();
  }

  onSmoothedCiSortChange(sortOrder: NzTableSortOrder, header: IfsTableColumn): void {
    this.smoothedCiHeaders.forEach(h => h.sortOrder = h.key === header.key ? sortOrder : null);
    this.smoothedCiData = this.sortData(
      this.applyStartDepthFilter(this.response?.CalcOutput?.SmoothedCi || []),
      header.key,
      sortOrder
    );
    this.formatRows(this.smoothedCiData, this.smoothedCiHeaders);
    this.cdr.markForCheck();
  }

  onInterpolatedMwdSortChange(sortOrder: NzTableSortOrder, header: IfsTableColumn): void {
    this.interpolatedMwdHeaders.forEach(h => h.sortOrder = h.key === header.key ? sortOrder : null);
    this.interpolatedMwdData = this.sortData(
      this.applyStartDepthFilter(this.response?.CalcOutput?.InterpolatedMwd || []),
      header.key,
      sortOrder
    );
    this.formatRows(this.interpolatedMwdData, this.interpolatedMwdHeaders);
    this.cdr.markForCheck();
  }

  onTiedIncSortChange(sortOrder: NzTableSortOrder, header: IfsTableColumn): void {
    this.tiedIncHeaders.forEach(h => h.sortOrder = h.key === header.key ? sortOrder : null);
    this.tiedIncData = this.sortData(
      this.applyStartDepthFilter(this.response?.CalcOutput?.TiedInc || []),
      header.key,
      sortOrder
    );
    this.formatRows(this.tiedIncData, this.tiedIncHeaders);
    this.cdr.markForCheck();
  }

  onInputEnabledChange(row: any): void {
    if (this.inputsDisabled) return;
    if (!row?.Id || this._bulkUpdating) return;
    this._communicationService.ifsSetInputEnabled([{ Id: row.Id, Enabled: row.Enabled }]).subscribe();
  }

  onInputMouseDown(event: MouseEvent, row: any, index: number): void {
    if (event.button !== 0) return;
    if (event.shiftKey) return;
    event.preventDefault();
    this.selectedTheme = this._themeService.currentTheme;
    this.wasDraggingInputs = false;
    this.isDraggingInputs = true;
    this.dragStartIdx = index;

    if (event.ctrlKey) {
      this.dragPreservedSelection = Array.from(this.selectedInputRows);
    } else {
      this.dragPreservedSelection = [];
      this.selectedInputRows.clear();
      this.selectedInputRows.add(row);
      this.lastSelectedInputIdx = index;
    }
    this.cdr.markForCheck();
  }

  onInputClick(event: MouseEvent, row: any, index: number): void {
    if (this.wasDraggingInputs) {
      this.wasDraggingInputs = false;
      return;
    }
    this.selectedTheme = this._themeService.currentTheme;

    if (event.shiftKey && this.lastSelectedInputIdx !== null) {
      const start = Math.min(this.lastSelectedInputIdx, index);
      const end = Math.max(this.lastSelectedInputIdx, index);
      for (let i = start; i <= end; i++) {
        if (this.inputsData[i]) this.selectedInputRows.add(this.inputsData[i]);
      }
      this.cdr.markForCheck();
      return;
    }

    if (event.ctrlKey) {
      if (this.selectedInputRows.has(row)) {
        this.selectedInputRows.delete(row);
      } else {
        this.selectedInputRows.add(row);
      }
      this.lastSelectedInputIdx = index;
      this.cdr.markForCheck();
    }
  }

  selectAllInputRows(): void {
    this.selectedInputRows.clear();
    this.inputsData.forEach(r => this.selectedInputRows.add(r));
    this.lastSelectedInputIdx = this.inputsData.length ? 0 : null;
    this.selectedTheme = this._themeService.currentTheme;
    this.cdr.markForCheck();
  }

  clearInputSelection(): void {
    if (!this.selectedInputRows.size) return;
    this.selectedInputRows.clear();
    this.lastSelectedInputIdx = null;
    this.cdr.markForCheck();
  }

  toggleSelectAllInputRows(): void {
    const allSelected = this.inputsData.length > 0 && this.inputsData.every(r => this.selectedInputRows.has(r));
    if (allSelected) {
      this.clearInputSelection();
    } else {
      this.selectAllInputRows();
    }
  }

  @HostListener('document:keydown', ['$event'])
  onInputsKeyDown(event: KeyboardEvent): void {
    if (this.activeTab !== 'inputs') return;
    const active = document.activeElement as HTMLElement;
    const inField = active && (active.tagName === 'INPUT' || active.tagName === 'TEXTAREA' || active.isContentEditable);

    if (event.key === 'Escape') {
      if (this.selectedInputRows.size) {
        event.preventDefault();
        this.clearInputSelection();
      }
      return;
    }

    if (event.key === 'Delete' || event.key === 'Del') {
      if (inField || !this.selectedInputRows.size) return;
      event.preventDefault();
      this.deleteInputRow();
      return;
    }

    if (event.ctrlKey && (event.key === 'a' || event.key === 'A')) {
      if (inField) return;
      event.preventDefault();
      this.selectAllInputRows();
      return;
    }

    if (event.ctrlKey && (event.key === 'c' || event.key === 'C')) {
      if (inField || !this.selectedInputRows.size) return;
      event.preventDefault();
      this.copySelectedInputRows();
    }
  }

  copySelectedInputRows(): void {
    if (!this.selectedInputRows.size) return;
    const headers = this.visibleInputsHeaders || [];
    if (!headers.length) return;

    const headerLine = headers
      .map(h => (h.unitName ? `${h.name} (${h._unitLabel})` : h.name))
      .join('\t');

    // Preserve the table's row order regardless of selection order.
    const orderedRows = this.inputsData.filter(r => this.selectedInputRows.has(r));
    const dataLines = orderedRows.map(row => {
      const rowIndex = this.inputsData.indexOf(row);
      return headers
        .map(h => {
          if (h.key === 'slNo') return String(rowIndex + 1);
          if (h.key === 'Enabled') return row.Enabled ? 'Enabled' : 'Disabled';
          const value = row._fmt?.[h.key];
          return value == null ? '' : String(value);
        })
        .join('\t');
    });

    const text = [headerLine, ...dataLines].join('\n');
    navigator.clipboard.writeText(text)
      .then(() => this._notification.success('', 'Data copied to clipboard'))
      .catch(() => this._notification.error('', 'Failed to copy to clipboard'));
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent): void {
    if (this.activeTab !== 'inputs' || !this.selectedInputRows.size) return;

    if (this.wasDraggingInputs) {
      this.wasDraggingInputs = false;
      return;
    }
    const target = event.target as HTMLElement;
    if (target.closest('.data-row') || target.closest('.ant-dropdown-menu') || target.closest('th')) {
      return;
    }
    this.clearInputSelection();
  }

  onInputMouseEnterRow(row: any, index: number): void {
    this.onRowHover(row);
    if (!this.isDraggingInputs || this.dragStartIdx === null) return;
    this.wasDraggingInputs = true;
    const start = Math.min(this.dragStartIdx, index);
    const end = Math.max(this.dragStartIdx, index);
    const merged = new Set<any>(this.dragPreservedSelection);
    for (let i = start; i <= end; i++) {
      if (this.inputsData[i]) merged.add(this.inputsData[i]);
    }
    this.selectedInputRows = merged;
    this.cdr.markForCheck();
  }

  onInputsContextMenu(event: MouseEvent, row: any): void {
    event.preventDefault();
    if (!this.selectedInputRows.has(row)) return;
    this.contextMenuRow = row;
    this._nzContextMenuService.create(event, this.inputsContextMenuRef);
  }
  enableSelectedInputRows(): void {
    if (this.inputsDisabled) return;
    this.setSelectedInputRowsEnabled(true);
  }

  disableSelectedInputRows(): void {
    if (this.inputsDisabled) return;
    this.setSelectedInputRowsEnabled(false);
  }

  private setSelectedInputRowsEnabled(enabled: boolean): void {
    const rows = Array.from(this.selectedInputRows).filter(r => r?.Id && r.Enabled !== enabled);
    if (!rows.length) return;

    this._bulkUpdating = true;
    const updates = rows.map(row => {
      row.Enabled = enabled;
      return { Id: row.Id, Enabled: enabled };
    });
    this._bulkUpdating = false;
    this.cdr.markForCheck();

    loadingServiceShow(10000, 'ifsInputUpdate', true, 'Updating input rows...');
    this._communicationService.ifsSetInputEnabled(updates).pipe(
      tap(res => {
        if (!res?.Success) {
          rows.forEach(row => row.Enabled = !enabled);
          this._notification.error('Update Failed', res?._messages?.[0] || 'Failed to update the selected input rows');
          this.cdr.markForCheck();
        }
      }),
      catchError(() => {
        rows.forEach(row => row.Enabled = !enabled);
        this._notification.error('Update Failed', 'An error occurred while updating the input rows');
        this.cdr.markForCheck();
        return of(null);
      }),
      finalize(() => loadingServiceHide('ifsInputUpdate'))
    ).subscribe();
  }

  deleteInputRow(): void {
    if (this.inputsDisabled) return;
    const rows = Array.from(this.selectedInputRows).filter(r => r?.Id);
    if (!rows.length) return;

    this._modalService.confirm({
      nzTitle: 'Delete Input Row(s)',
      nzContent: `Are you sure you want to delete the selected ${rows.length} input row(s)?`,
      nzOkText: 'Yes',
      nzCancelText: 'No',
      nzOnOk: () => this.performInputRowDelete(rows)
    });
  }

  private performInputRowDelete(rows: any[]): void {
    const ids = rows.map(r => r.Id);
    loadingServiceShow(10000, 'ifsInputUpdate', true, 'Deleting input rows...');
    this._communicationService.ifsDeleteInputs(ids).pipe(
      tap(res => {
        if (res?.Success) {
          const idSet = new Set(ids);
          if (this.response) {
            this.response.Inputs = (this.response.Inputs || []).filter(x => !idSet.has(x.Id));
            // Deleting an input invalidates the previously computed results — clear the
            // Results/Filtered CI/Calc/Charts tabs until the user re-runs Process.
            this.response.Results = { FinalSurvey: [], MwdSurvey: [] };
            this.response.CalcOutput = { FilteredCi: [], SmoothedCi: [], InterpolatedMwd: [], TiedInc: [] };
          }
          rows.forEach(r => this.selectedInputRows.delete(r));
          this.initSortedData();
          this.ifsChartsRef?.refreshChart();
          this.cdr.markForCheck();
          // Deleting the last inputs makes the run NA, but no SignalR broadcast fires when the
          // session was already unapproved/stale - refresh the dashboard cards directly.
          this._internalUserCommonService.loadIfsStatuses();
        } else {
          this._notification.error('Delete Failed', res?._messages?.[0] || 'Failed to delete input rows');
        }
      }),
      catchError(() => {
        this._notification.error('Delete Failed', 'An error occurred while deleting the input rows');
        return of(null);
      }),
      finalize(() => loadingServiceHide('ifsInputUpdate'))
    ).subscribe();
  }

  get noResultsReason(): string {
    if (!this.response) return 'No IFS session results found.';
    const inputs  = this.response.Inputs  || [];
    const mwdData = this.response.MwdData || [];

    if (inputs.length === 0) {
      return 'No CI data imported. Use Import to upload CI readings, then click Process.';
    }
    const enabledCount = inputs.filter(i => i.Enabled).length;
    if (enabledCount === 0) {
      return `All ${inputs.length} CI input${inputs.length > 1 ? 's are' : ' is'} disabled. → Enable at least one row in the Inputs tab, then click Process.`;
    }
    if (mwdData.length < 2) {
      return `Only ${mwdData.length} MWD survey${mwdData.length === 1 ? '' : 's'} available for this run — IFS requires at least 2.`;
    }
    return 'Last processing produced no results. Click Process to retry.';
  }

  private sortData(data: any[], key: string, order: NzTableSortOrder): any[] {
    if (!order) return [...data];
    return [...data].sort((a, b) => {
      const valA = a[key];
      const valB = b[key];
      if (valA == null && valB == null) return 0;
      if (valA == null) return order === 'ascend' ? -1 : 1;
      if (valB == null) return order === 'ascend' ? 1 : -1;
      let diff: number;
      if (key === 'DateTime') {
        diff = new Date(valA).getTime() - new Date(valB).getTime();
      } else {
        diff = valA - valB;
      }
      return order === 'ascend' ? diff : -diff;
    });
  }

  get exportDisabled(): boolean {
    return !this.response?.Inputs?.length;
  }

  // ── Export to Excel ──
  private _exportEscListener: ((e: KeyboardEvent) => void) | null = null;

  async onExport(): Promise<void> {
    if (!this.response || this.exportDisabled) return;

    this.isExporting = true;
    this.exportCancelled = false;
    loadingServiceShow(10000, 'ifsExport', true, 'Generating Excel export... (Press ESC to cancel)');

    // Direct capture-phase listener runs even when heavy sync work delays Angular's HostListener.
    this._exportEscListener = (e: KeyboardEvent) => {
      if (e.key === 'Escape' && this.isExporting) {
        e.preventDefault();
        e.stopPropagation();
        this.exportCancelled = true;
        this.ifsChartsRef?.cancelExportCache?.();
      }
    };
    document.addEventListener('keydown', this._exportEscListener, true);
    window.addEventListener('keydown', this._exportEscListener, true);

    // Yields to the UI thread so pending ESC keydowns are dispatched between build steps.
    const yieldToUi = () => new Promise<void>(resolve => setTimeout(resolve, 0));
    const cancelled = () => this.exportCancelled;

    try {
      const config = this.response.Configuration;
      const useAzi = config?.UseAngDiffFilter === true;
      const mwdData = this.response.MwdData || [];
      const inputs = this.response.Inputs || [];

      const wb = new ExcelJS.Workbook();

      // ── Input sheet ──
      this.buildInputSheet(wb, config, mwdData, inputs, useAzi);
      await yieldToUi();
      if (cancelled()) return;

      // ── Calc sheet ──
      this.buildCalcSheet(wb, useAzi);
      await yieldToUi();
      if (cancelled()) return;

      // ── Results sheet ──
      this.buildResultsSheet(wb, useAzi);
      await yieldToUi();
      if (cancelled()) return;

      // ── Chart data + image — one sheet per chart type ──
      const allCharts = await this.getAllChartsExportData();
      if (cancelled()) return;
      for (const chart of allCharts) {
        this.buildChartSheet(wb, chart);
        await yieldToUi();
        if (cancelled()) return;
      }

      const fileName = config?.WellId ? config.WellId.replace(/\.[^/.]+$/, '') : 'IFS_Export';
      const buf = await wb.xlsx.writeBuffer();
      if (cancelled()) return;
      saveAs(new Blob([buf], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' }), `${fileName}.xlsx`);
    } finally {
      if (this._exportEscListener) {
        document.removeEventListener('keydown', this._exportEscListener, true);
        window.removeEventListener('keydown', this._exportEscListener, true);
        this._exportEscListener = null;
      }
      loadingServiceHide('ifsExport');
      if (this.exportCancelled) {
        this._notification.info('Export Cancelled', 'Excel export was cancelled.');
      }
      this.isExporting = false;
      this.exportCancelled = false;
    }
  }

  /** Resolves all chart export data: live charts component → cache → response fallback. */
  private async getAllChartsExportData(): Promise<{ chartName: string; depthUnit: string; seriesData: { name: string; data: number[][] }[]; imageBase64: string | null }[]> {
    if (this.activeTab === 'charts' && this.ifsChartsRef) {
      return await this.ifsChartsRef.getAllChartsExportData();
    }
    // If a background cache started when leaving the Charts tab is still running, wait for it.
    if (this.cachePromise) {
      try { await this.cachePromise; } catch { /* fall through */ }
    }
    if (this.cachedAllChartsExportData?.length) {
      return this.cachedAllChartsExportData;
    }
    // Exported from a non-Charts tab without a warmed cache: mount the charts
    // component off-screen and wait until ECharts has rendered so real chart
    // images can be captured, then export from it.
    if (this.response?.Results) {
      this.keepChartsMountedForCache = true;
      this.cdr.markForCheck();
      const deadline = Date.now() + 8000;
      while (Date.now() < deadline && !this.exportCancelled) {
        await new Promise<void>(resolve => setTimeout(resolve, 50));
        if (this.ifsChartsRef?.isReadyForExport()) {
          try {
            return await this.ifsChartsRef.getAllChartsExportData();
          } finally {
            this.keepChartsMountedForCache = false;
            this.cdr.markForCheck();
          }
        }
      }
      this.keepChartsMountedForCache = false;
      this.cdr.markForCheck();
    }
    return this.buildAllChartsFromResponse();
  }

  /** Extracts chart series directly from the response when the charts component is unavailable. */
  private buildAllChartsFromResponse(): { chartName: string; depthUnit: string; seriesData: { name: string; data: number[][] }[]; imageBase64: string | null }[] {
    if (!this.response) return [];
    const depthUnit = this.unitSystem === 'Metric' ? 'm' : 'ft';
    const calcOutput = this.response.CalcOutput;
    const results = this.response.Results;
    const mwdData = this.response.MwdData || [];
    const charts: { chartName: string; depthUnit: string; seriesData: { name: string; data: number[][] }[]; imageBase64: string | null }[] = [];

    const buildSeries = (items: { name: string; data: number[][] }[]) => items.filter(s => s.data.length > 0);

    if (calcOutput?.FilteredCi?.length || calcOutput?.SmoothedCi?.length) {
      charts.push({ chartName: 'Inc Sm', depthUnit, imageBase64: null, seriesData: buildSeries([
        { name: 'Filtered Inc', data: (calcOutput?.FilteredCi || []).filter(p => p.Depth != null && p.Inc != null).map(p => [this.convertDepth(p.Depth)!, p.Inc]) },
        { name: 'Smoothed Inc', data: (calcOutput?.SmoothedCi || []).filter(p => p.Depth != null && p.IncSm != null).map(p => [this.convertDepth(p.Depth)!, p.IncSm]) },
      ])});
    }
    if (calcOutput?.SmoothedCi?.length) {
      charts.push({ chartName: 'NMeas', depthUnit, imageBase64: null, seriesData: buildSeries([
        { name: 'NMeasurements', data: calcOutput.SmoothedCi.filter(p => p.Depth != null && p.NMeas != null).map(p => [this.convertDepth(p.Depth)!, p.NMeas]) },
      ])});
    }
    if (results?.FinalSurvey?.length || mwdData.length) {
      charts.push({ chartName: 'Inc Res', depthUnit, imageBase64: null, seriesData: buildSeries([
        { name: 'Final Inc', data: (results?.FinalSurvey || []).filter(r => r.Depth != null && r.IncFinal != null).map(r => [this.convertDepth(r.Depth)!, r.IncFinal]) },
        { name: 'MWD Inc', data: mwdData.filter(r => r.Depth != null && r.Inc != null).map(r => [this.convertDepth(r.Depth)!, r.Inc]) },
      ])});
    }
    if (results?.FinalSurvey?.length) {
      charts.push({ chartName: 'TVD Comp', depthUnit, imageBase64: null, seriesData: buildSeries([
        { name: 'Final TVD', data: results.FinalSurvey.filter(r => r.Depth != null && r.TVD != null).map(r => [this.convertDepth(r.Depth)!, this.convertDepth(r.TVD!)!]) },
      ])});
    }

    return charts.filter(c => c.seriesData.length > 0);
  }

  /** Convert a depth/distance value from English to the current unit system for export. */
  private convertDepth(value: number | null | undefined): number | null {
    if (value == null) return null;
    if (this.unitSystem === 'English') return value;
    let converted = value;
    this._unitsHandlingService.getVariableInfo(value, 'Depth', 'English', 'Metric')
      .subscribe(v => { converted = v; });
    return converted;
  }

  private get exportDepthUnit(): string {
    return this.unitSystem === 'Metric' ? 'm' : 'ft';
  }

  private hdr(name: string, unit?: string): string {
    return unit ? `${name} (${unit})` : name;
  }

  private buildInputSheet(
    wb: ExcelJS.Workbook,
    config: any,
    mwdData: any[],
    inputs: any[],
    useAzi: boolean
  ): void {
    const ws = wb.addWorksheet('Input');
    const depthUnit = this.exportDepthUnit;

    // Configuration rows
    ws.addRow([this.hdr('IncDiffLimit', '°'), null, this.hdr('DepthIncrement', depthUnit), null, 'Min nMeas', null, this.hdr('StartDepth', depthUnit)]);
    ws.addRow([
      config?.IncDiffLimit ?? '', null,
      this.convertDepth(config?.DepthIncrement) ?? '', null,
      config?.MinNMeas ?? '', null,
      this.convertDepth(config?.StartDepth) ?? ''
    ]);
    ws.addRow([]);
    ws.addRow(['MWD Data', null, null, null, 'Cont Inc Data']);
    if (useAzi) {
      ws.addRow([this.hdr('Depth', depthUnit), this.hdr('Inc', '°'), this.hdr('Az', '°'), null, this.hdr('Depth', depthUnit), this.hdr('Inc', '°'), this.hdr('Az', '°'), 'DateTime', 'Status']);
    } else {
      ws.addRow([this.hdr('Depth', depthUnit), this.hdr('Inc', '°'), this.hdr('Az', '°'), null, this.hdr('Depth', depthUnit), this.hdr('Inc', '°'), 'DateTime', 'Status']);
    }

    const maxRows = Math.max(mwdData.length, inputs.length);
    for (let i = 0; i < maxRows; i++) {
      const mwd = mwdData[i];
      const ci = inputs[i];
      const row: any[] = [
        this.convertDepth(mwd?.Depth),
        mwd?.Inc ?? null,
        mwd?.Az ?? null,
        null
      ];
      const status = ci ? (ci.Enabled ? 'Enabled' : 'Disabled') : null;
      if (useAzi) {
        row.push(this.convertDepth(ci?.Depth), ci?.Inc ?? null, ci?.Az ?? null, ci?.DateTime ? this.formatDateTimeExport(ci.DateTime) : null, status);
      } else {
        row.push(this.convertDepth(ci?.Depth), ci?.Inc ?? null, ci?.DateTime ? this.formatDateTimeExport(ci.DateTime) : null, status);
      }
      ws.addRow(row);
    }
  }

  private buildCalcSheet(wb: ExcelJS.Workbook, useAzi: boolean): void {
    const ws = wb.addWorksheet('Calc');
    const depthUnit = this.exportDepthUnit;
    const filtered = this.response?.CalcOutput?.FilteredCi || [];
    const smoothed = this.response?.CalcOutput?.SmoothedCi || [];
    const interpolated = this.response?.CalcOutput?.InterpolatedMwd || [];
    const tied = this.response?.CalcOutput?.TiedInc || [];

    if (useAzi) {
      ws.addRow([
        'Filtered CI', null, null,
        'SmoothedCI', null, null, null, null,
        'InterpolatedMwd', null, null,
        'TiedInc', null, null
      ]);
      ws.mergeCells(1, 1, 1, 3);
      ws.mergeCells(1, 4, 1, 8);
      ws.mergeCells(1, 9, 1, 11);
      ws.mergeCells(1, 12, 1, 14);
      ws.addRow([
        this.hdr('Depth', depthUnit), this.hdr('Inc', '°'), this.hdr('Az', '°'),
        this.hdr('Depth', depthUnit), this.hdr('IncSm', '°'), 'NMeas',         this.hdr('AzSm', '°'), 'NMeasAz',
        this.hdr('Depth', depthUnit), this.hdr('IncInterp', '°'), this.hdr('AzInterp', '°'),
        this.hdr('Depth', depthUnit), this.hdr('IncSmTie', '°'), this.hdr('AzSmTie', '°')
      ]);
    } else {
      ws.addRow([
        'IFS Filtered Inc', null,
        'IFS Smoothed Inc', null, null,
        'MWD Interpolated Data', null, null,
        'IFS Inc Tied to MWD'
      ]);
      ws.mergeCells(1, 1, 1, 2);
      ws.mergeCells(1, 3, 1, 5);
      ws.mergeCells(1, 6, 1, 8);
      ws.mergeCells(1, 9, 1, 10);
      ws.addRow([
        this.hdr('Depth', depthUnit), this.hdr('Inc', '°'),
        this.hdr('Depth', depthUnit), this.hdr('IncSm', '°'), 'NMeas',
        this.hdr('Depth', depthUnit), this.hdr('IncInterp', '°'), this.hdr('AzInterp', '°'),
        this.hdr('Depth', depthUnit), this.hdr('IncSmTie', '°')
      ]);
    }

    const maxRows = Math.max(filtered.length, smoothed.length, interpolated.length, tied.length);
    for (let i = 0; i < maxRows; i++) {
      const fc = filtered[i];
      const sm = smoothed[i];
      const interp = interpolated[i];
      const ti = tied[i];
      if (useAzi) {
        ws.addRow([
          this.convertDepth(fc?.Depth), fc?.Inc ?? null, fc?.Az ?? null,
          this.convertDepth(sm?.Depth), sm?.IncSm ?? null, sm?.NMeas ?? null, sm?.AzSm ?? null, sm?.NMeasAz ?? null,
          this.convertDepth(interp?.Depth), interp?.IncInterp ?? null, interp?.AzInterp ?? null,
          this.convertDepth(ti?.Depth), ti?.IncSmTie ?? null, ti?.AzSmTie ?? null
        ]);
      } else {
        ws.addRow([
          this.convertDepth(fc?.Depth), fc?.Inc ?? null,
          this.convertDepth(sm?.Depth), sm?.IncSm ?? null, sm?.NMeas ?? null,
          this.convertDepth(interp?.Depth), interp?.IncInterp ?? null, interp?.AzInterp ?? null,
          this.convertDepth(ti?.Depth), ti?.IncSmTie ?? null
        ]);
      }
    }
  }

  private buildResultsSheet(wb: ExcelJS.Workbook, useAzi: boolean): void {
    const ws = wb.addWorksheet('Results');
    const depthUnit = this.exportDepthUnit;
    const finalSurvey = this.response?.Results?.FinalSurvey || [];
    const mwdSurvey = this.response?.Results?.MwdSurvey || [];

    if (useAzi) {
      ws.addRow(['Final Survey', null, null, null, null, null, null, null, 'MWD Survey', null, null, null, null, null, null]);
      ws.addRow([
        this.hdr('Depth', depthUnit), this.hdr('Inc', '°'), this.hdr('Azi', '°'), this.hdr('North', depthUnit), this.hdr('East', depthUnit), this.hdr('TVD', depthUnit), this.hdr('DL', '°'), null,
        this.hdr('Depth', depthUnit), this.hdr('Inc', '°'), this.hdr('Azi', '°'), this.hdr('North', depthUnit), this.hdr('East', depthUnit), this.hdr('TVD', depthUnit), this.hdr('DL', '°')
      ]);
    } else {
      ws.addRow(['Final Survey', null, null, null, null, null, null, 'MWD Survey', null, null, null, null, null]);
      ws.addRow([
        this.hdr('Depth', depthUnit), this.hdr('Inc', '°'), this.hdr('Azi', '°'), this.hdr('North', depthUnit), this.hdr('East', depthUnit), this.hdr('TVD', depthUnit), null,
        this.hdr('Depth', depthUnit), this.hdr('Inc', '°'), this.hdr('Azi', '°'), this.hdr('North', depthUnit), this.hdr('East', depthUnit), this.hdr('TVD', depthUnit)
      ]);
    }

    const maxRows = Math.max(finalSurvey.length, mwdSurvey.length);
    for (let i = 0; i < maxRows; i++) {
      const fs = finalSurvey[i];
      const ms = mwdSurvey[i];
      if (useAzi) {
        ws.addRow([
          this.convertDepth(fs?.Depth), fs?.IncFinal ?? null, fs?.AzFinal ?? null, this.convertDepth(fs?.North), this.convertDepth(fs?.East), this.convertDepth(fs?.TVD), fs?.DL ?? null, null,
          this.convertDepth(ms?.Depth), ms?.Inc ?? null, ms?.Az ?? null, this.convertDepth(ms?.North), this.convertDepth(ms?.East), this.convertDepth(ms?.TVD), ms?.DL ?? null
        ]);
      } else {
        ws.addRow([
          this.convertDepth(fs?.Depth), fs?.IncFinal ?? null, fs?.AzFinal ?? null, this.convertDepth(fs?.North), this.convertDepth(fs?.East), this.convertDepth(fs?.TVD), null,
          this.convertDepth(ms?.Depth), ms?.Inc ?? null, ms?.Az ?? null, this.convertDepth(ms?.North), this.convertDepth(ms?.East), this.convertDepth(ms?.TVD)
        ]);
      }
    }
  }

  /** Builds a single Excel sheet with the embedded chart image. */
  private buildChartSheet(
    wb: ExcelJS.Workbook,
    chartExport: { chartName: string; depthUnit: string; seriesData: { name: string; data: number[][] }[]; imageBase64: string | null }
  ): void {
    if (!chartExport.imageBase64) return;
    const sheetName = chartExport.chartName.substring(0, 31);
    const ws = wb.addWorksheet(sheetName);

    const base64 = chartExport.imageBase64.replace(/^data:image\/\w+;base64,/, '');
    const imageId = wb.addImage({ base64, extension: 'png' });
    ws.addImage(imageId, {
      tl: { col: 0, row: 0 },
      ext: { width: 900, height: 450 }
    });
  }

  onImport(){
    this.import.emit();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
    this.observer?.disconnect();
    this.unbindSync();
    document.removeEventListener('mouseup', this.dragMouseUpListener);
  }
}
