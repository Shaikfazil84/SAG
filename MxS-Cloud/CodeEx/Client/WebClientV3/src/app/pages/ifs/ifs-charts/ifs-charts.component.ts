import { CommonModule } from '@angular/common';
import { ChangeDetectionStrategy, Component, ChangeDetectorRef, ElementRef, EventEmitter, HostListener, Input, OnChanges, OnDestroy, OnInit, Output, SimpleChanges, ViewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ECharts, EChartsOption } from 'echarts';
import { NGX_ECHARTS_CONFIG, NgxEchartsModule } from 'ngx-echarts';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzEmptyModule } from 'ng-zorro-antd/empty';
import { NzPageHeaderModule } from 'ng-zorro-antd/page-header';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzTreeModule, NzTreeComponent, NzTreeNodeOptions, NzTreeNode, NzFormatEmitEvent } from 'ng-zorro-antd/tree';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { ThemeService } from 'src/app/services/theme.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { ExternalUserCommonService } from 'src/app/services/external-user-common.service';
import { CommonService } from 'src/app/services/common.service';
import { UnitsHandlingService } from 'src/app/services/units-handling.service';
import { IfsResultsResponse, IfsCalcOutputData, IfsFinalSurvey, IfsMwdSurvey, IfsMwdStation, IfsChartConfig, IfsMatrixColumn, IfsMatrixRow, IfsChartJsonConfig, IfsChartListJsonConfig, IfsChartSeriesJsonConfig } from 'src/app/models/Ifs/IfsModels';
import { take } from 'rxjs/operators';
import { CommunicationService } from 'src/app/services/communication.service';
import { forkJoin } from 'rxjs';
import { UserStateService } from 'src/app/services/user-state.service';
import { initializeUserState, UserStateManager } from 'src/app/core/user-state.mixin';
import { IfsChartSettingsComponent, IfsAxisConfig } from './ifs-chart-settings/ifs-chart-settings.component';
import { DraggableModalDirective } from 'src/app/directives/draggable-modal.directive';

// Shared zoom slider style matching home component (#0fc0db cyan)
const ZOOM_HANDLE_ICON = 'path://M 4 1 L 4 5 L 6 5 L 6 1 L 4 1';
const ZOOM_STYLE = {
  handleStyle: { color: '#0fc0db', borderColor: '#0fc0db' },
  fillerColor: 'rgba(15, 192, 219, 0.4)',
  backgroundColor: 'rgba(15, 192, 219, 0.1)',
  borderColor: '#0fc0db',
  handleIcon: ZOOM_HANDLE_ICON,
};

@Component({
  selector: 'app-ifs-charts',
  standalone: true,
  imports: [CommonModule, FormsModule, NgxEchartsModule, NzSelectModule, NzButtonModule, NzIconModule, NzCheckboxModule, NzEmptyModule, NzPageHeaderModule, NzTableModule, NzModalModule, NzTreeModule, IfsChartSettingsComponent, DraggableModalDirective],
  providers: [
    {
      provide: NGX_ECHARTS_CONFIG,
      useValue: {
        echarts: () => import('echarts')
      }
    }
  ],
  templateUrl: './ifs-charts.component.html',
  styleUrl: './ifs-charts.component.less',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class IfsChartsComponent implements OnInit, OnChanges, OnDestroy {
  @Input() response: IfsResultsResponse | null = null;
  @Input() selectedRun: string = '';

  @ViewChild('nzTreeComponent', { static: false }) nzTreeComponent!: NzTreeComponent;

  private echartsInstance?: ECharts;
  chartOptions: EChartsOption = {};
  selectedChart = 0;
  showLegend = true;
  hasData = false;
  isFullscreen = false;
  invertX = false;
  invertY = false;
  /** Hides the chart area while iterating charts for Excel export to avoid visible flicker. */
  isExporting = false;
  private _cancelExport = false;
  legendItems: { name: string; color: string; highlighted: boolean }[] = [];

  // Series Selection
  isSeriesSelectionModalVisible = false;
  seriesTreeNodes: NzTreeNodeOptions[] = [];
  defaultCheckedKeys: string[] = [];
  defaultExpandedKeys: string[] = [];
  isSeriesFilteringEnabled = false;
  private selectedSeriesKeys: Set<string> = new Set();

  // Per-chart UI state (keyed by chart value) so one chart's choices don't leak into others.
  private chartFilterStates: { [chartValue: number]: { selectedKeys: string[]; enabled: boolean } } = {};
  private chartLegendStates: { [chartValue: number]: boolean } = {};

  // Shared with the Results tab's Start Depth checkbox (owned by the parent).
  @Input() startDepthEnabled = true;

  // Chart Settings (Properties)
  isChartPropertiesModalVisible = false;
  xAxisConfig: IfsAxisConfig = { min: null, max: null, interval: null, decimals: 2, showGridlines: true, gridlineColor: '#808080', gridlineStyle: 'solid', gridlineWeight: 0.5 };
  yAxisConfig: IfsAxisConfig = { min: null, max: null, interval: null, decimals: 2, showGridlines: true, gridlineColor: '#808080', gridlineStyle: 'solid', gridlineWeight: 0.5 };
  y2AxisConfig: IfsAxisConfig | null = null;

  // State persistence
  private userStateManager: UserStateManager | null = null;
  public chartZoomStates: { [runChartKey: string]: { start: number; end: number; allDataZoom?: { start: number; end: number }[] } } = {};
  private isRestoringZoom = false;
  private zoomSaveRafId = 0;

  /** Composite key uniquely identifying the current run + chart combination */
  private get zoomKey(): string {
    return `${this.selectedRun || 'default'}_${this.selectedChart}`;
  }

  get selectedChartConfig(): IfsChartConfig | undefined {
    return this.chartList.find(c => c.value === this.selectedChart);
  }

  // Data Grid
  @Input() isDataGridVisible = false;
  @Output() isDataGridVisibleChange = new EventEmitter<boolean>();
  matrixColumns: IfsMatrixColumn[] = [];
  matrixDataRows: IfsMatrixRow[] = [];
  totalColumns = 0;
  columnPageSize = 17;
  chartHeight = 0;
  dataGridHeight = 210;
  visibleColumnStart = 0;
  visibleColumnEnd = 0;
  private gridScrollEl: HTMLElement | null = null;
  private gridScrollRafId = 0;

  get dataGridScrollX(): string {
    return (120 + this.totalColumns * 90) + 'px';
  }

  // Splitter drag state
  private isDraggingSplitter = false;
  private startY = 0;
  private startChartHeight = 0;
  private startDataGridHeight = 0;

  constructor(
    private cdr: ChangeDetectorRef,
    private notificationService: NzNotificationService,
    private themeService: ThemeService,
    public _internalUserCommonService: InternalUserCommonService,
    private _externalUserCommonService: ExternalUserCommonService,
    public _commonService: CommonService,
    private _unitsHandlingService: UnitsHandlingService,
    private _communicationService: CommunicationService,
    public _userStateService: UserStateService,
    private _el: ElementRef<HTMLElement>
  ) {
    this.loadJsonConfigs();
  }

  ngOnInit(): void {
    // Initialize user state management (persists selected chart + zoom states per well)
    this.userStateManager = initializeUserState<{ selectedChart?: number; chartZoomStates?: any; showLegend?: boolean; invertY?: boolean; chartFilterStates?: any; chartLegendStates?: any }>(
      'ifs-charts',
      this,
      () => ({
        selectedChart: this.selectedChart,
        chartZoomStates: Object.keys(this.chartZoomStates).length > 0 ? this.chartZoomStates : undefined,
        invertY: this.invertY,
        chartFilterStates: Object.keys(this.chartFilterStates).length > 0 ? this.chartFilterStates : undefined,
        chartLegendStates: Object.keys(this.chartLegendStates).length > 0 ? this.chartLegendStates : undefined
      }),
      (settings) => {
        if (!settings) return;
        if (settings.selectedChart !== undefined) {
          this.selectedChart = settings.selectedChart;
        }
        if (settings.chartZoomStates) {
          this.chartZoomStates = settings.chartZoomStates;
        }
        if (settings.chartFilterStates) {
          this.chartFilterStates = settings.chartFilterStates;
        }
        if (settings.chartLegendStates) {
          this.chartLegendStates = settings.chartLegendStates;
        }
        // Restore invertY; fall back to the chart default (TVD Compare = chart 4 inverts Y by default)
        this.invertY = settings.invertY !== undefined ? settings.invertY : this.selectedChart === 4;
        this.applyPerChartState(settings.showLegend);
      },
      () => {
        this.selectedChart = 0;
        this.chartZoomStates = {};
        this.chartFilterStates = {};
        this.chartLegendStates = {};
        this.showLegend = true;
        this.isSeriesFilteringEnabled = false;
        this.selectedSeriesKeys = new Set();
        this.invertY = false;
      }
    );
  }

  private applyPerChartState(legendFallback?: boolean): void {
    const savedFilter = this.chartFilterStates[this.selectedChart];
    if (savedFilter) {
      this.selectedSeriesKeys = new Set(savedFilter.selectedKeys);
      this.isSeriesFilteringEnabled = savedFilter.enabled;
    } else {
      this.selectedSeriesKeys = new Set();
      this.isSeriesFilteringEnabled = false;
    }
    this.showLegend = this.chartLegendStates[this.selectedChart] ?? legendFallback ?? true;
  }

  get depthUnit(): string {
    if (this._commonService.isInternalUser) {
      return this._internalUserCommonService.selectedWellDataForInternalUser?.UnitSystem === 1 ? 'm' : 'ft';
    }
    return this._externalUserCommonService.selectedWellDataForExternalUser?.UnitSystem === '1' ? 'm' : 'ft';
  }

  get isMetric(): boolean {
    return this.depthUnit === 'm';
  }

  /** Load chart list and series configuration from JSON files */
  private loadJsonConfigs(): void {
    forkJoin({
      chartList: this._communicationService.getIfsChartList(),
      seriesConfig: this._communicationService.getIfsChartSeriesConfig()
    }).pipe(take(1)).subscribe({
      next: (data: any) => {
        const chartListData = data.chartList as IfsChartListJsonConfig;
        this.baseChartList = chartListData.baseCharts || [];
        this.aziChartList = chartListData.aziCharts || [];
        this.chartSeriesConfig = data.seriesConfig || {};
        this.jsonConfigLoaded = true;
        // Rebuild chart if response is already available
        if (this.response?.Results) {
          this.buildChart();
        }
        this.cdr.markForCheck();
      },
      error: () => {
        // Fallback: configs will remain empty, charts won't render
        this.jsonConfigLoaded = false;
      }
    });
  }

  /** Convert a depth/distance value using UnitsHandlingService (synchronous via of()) */
  private convertDepthValue(value: number, callback: (convertedValue: number) => void): void {
    this._unitsHandlingService.getVariableInfo(value, 'Depth', 'English', 'Metric')
      .pipe(take(1))
      .subscribe({
        next: (convertedValue) => {
          callback(convertedValue !== null ? convertedValue : value);
        },
        error: () => {
          callback(value);
        }
      });
  }

  /** Convert a single depth/distance value synchronously (uses of() internally) */
  private convertDepth(value: number): number {
    if (!this.isMetric) return value;
    let converted = value;
    this.convertDepthValue(value, (result) => {
      converted = result;
    });
    return converted;
  }

  // Same palette as home/well-details charts
  private colors = ['#5470c6', '#91cc75', '#fac858', '#ee6666', '#73c0de', '#3ba272', '#fc8452', '#9a60b4', '#ea7ccc'];

  /** De-duplicate [x, y] data points by x-value, keeping the last entry per depth */
  private deduplicateByX(data: number[][]): number[][] {
    const map = new Map<number, number[]>();
    data.forEach(point => map.set(point[0], point));
    return Array.from(map.values());
  }

  chartList: IfsChartConfig[] = [];

  private baseChartList: IfsChartConfig[] = [];
  private aziChartList: IfsChartConfig[] = [];

  // JSON-loaded chart series configurations keyed by chart value
  private chartSeriesConfig: { [key: string]: IfsChartJsonConfig } = {};
  private jsonConfigLoaded = false;

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['response']) {
      this.buildChart();
    }
    if (changes['startDepthEnabled'] && !changes['startDepthEnabled'].firstChange) {
      this.applyStartDepthToConfig();
      this.buildChart();
    }
  }

  onChartInit(ec: ECharts): void {
    this.echartsInstance = ec;

    // Track zoom changes to persist state per run+chart combination
    ec.on('dataZoom', (params: any) => {
      if (this.isRestoringZoom) return;

      // Save zoom state using composite key (run + chart)
      const opt: any = ec.getOption();
      const allDz = opt?.dataZoom?.map((dz: any) => ({ start: dz.start, end: dz.end }));
      const firstDz = allDz?.[0];

      // If all dataZoom components are at default (0–100), remove the entry to save space
      const isDefault = allDz?.every((dz: any) => dz.start === 0 && dz.end === 100);
      if (isDefault) {
        delete this.chartZoomStates[this.zoomKey];
      } else {
        this.chartZoomStates[this.zoomKey] = {
          start: firstDz?.start ?? 0,
          end: firstDz?.end ?? 100,
          allDataZoom: allDz
        };
      }

      // Debounce save using requestAnimationFrame
      if (this.zoomSaveRafId) cancelAnimationFrame(this.zoomSaveRafId);
      this.zoomSaveRafId = requestAnimationFrame(() => {
        this.zoomSaveRafId = 0;
        this.userStateManager?.save();
      });
    });

    // Resize once ECharts finishes initial render
    const onInitResize = () => {
      ec.off('finished', onInitResize);
      ec.resize();
    };
    ec.on('finished', onInitResize);
  }

  onLegendHover(legend: { name: string; color: string; highlighted: boolean }): void {
    legend.highlighted = true;
    this.cdr.markForCheck();
    if (!this.echartsInstance) return;
    // Hide all series except the hovered one
    this.legendItems.forEach(item => {
      if (item.name !== legend.name) {
        this.echartsInstance!.dispatchAction({ type: 'legendUnSelect', name: item.name });
      } else {
        this.echartsInstance!.dispatchAction({ type: 'legendSelect', name: item.name });
      }
    });
  }

  onLegendLeave(legend: { name: string; color: string; highlighted: boolean }): void {
    legend.highlighted = false;
    this.cdr.markForCheck();
    if (!this.echartsInstance) return;
    // Restore all series
    this.legendItems.forEach(item => {
      this.echartsInstance!.dispatchAction({ type: 'legendSelect', name: item.name });
    });
  }

  changeChart(): void {
    this.invertX = false;
    this.invertY = this.selectedChart === 4;
    // Load this chart's own series filter + legend visibility (kept separate per chart)
    this.applyPerChartState();
    // Reset axis configurations
    this.xAxisConfig = { min: null, max: null, interval: null, decimals: 2, showGridlines: true, gridlineColor: '#808080', gridlineStyle: 'solid', gridlineWeight: 0.5 };
    this.yAxisConfig = { min: null, max: null, interval: null, decimals: 2, showGridlines: true, gridlineColor: '#808080', gridlineStyle: 'solid', gridlineWeight: 0.5 };
    this.y2AxisConfig = null;
    this.applyStartDepthToConfig();
    this.buildChart();
    this.userStateManager?.save();
    this.cdr.markForCheck();
    requestAnimationFrame(() => this.echartsInstance?.resize());
  }

  toggleInvertX(): void {
    this.invertX = !this.invertX;
    this.buildChart();
    this.cdr.markForCheck();
  }

  toggleInvertY(): void {
    this.invertY = !this.invertY;
    this.userStateManager?.save();
    this.buildChart();
    this.cdr.markForCheck();
  }

  toggleLegend(): void {
    this.showLegend = !this.showLegend;
    this.chartLegendStates[this.selectedChart] = this.showLegend;
    this.userStateManager?.save();
    this.cdr.markForCheck();
    requestAnimationFrame(() => this.echartsInstance?.resize());
  }

  /** Sets xAxisConfig.min based on startDepthEnabled flag. */
  private applyStartDepthToConfig(): void {
    if (this.startDepthEnabled && this.response?.Configuration?.StartDepth != null) {
      this.xAxisConfig.min = this.convertDepth(this.response.Configuration.StartDepth);
    } else {
      this.xAxisConfig.min = null;
    }
  }

  resetZoom(): void {
    if (this.echartsInstance) {
      this.echartsInstance.dispatchAction({ type: 'dataZoom', start: 0, end: 100 });
    }
  }

  copyChart(): void {
    this.saveOrCopyChart(false);
  }

  saveOrCopyChart(saveToFile: boolean): void {
    if (!this.echartsInstance) return;
    const backgroundColor = this.themeService.currentTheme === 'dark' || this.themeService.currentTheme === 'blue' ? '#0f222d' : '#ffffff';
    const chartDataURL = this.echartsInstance.getDataURL({
      type: 'png',
      pixelRatio: 2,
      backgroundColor
    });

    const chartImage = new Image();
    chartImage.src = chartDataURL;
    chartImage.onload = () => {
      const canvas = document.createElement('canvas');
      const ctx = canvas.getContext('2d')!;
      canvas.width = chartImage.width;
      canvas.height = chartImage.height;
      ctx.drawImage(chartImage, 0, 0);

      if (saveToFile) {
        const link = document.createElement('a');
        link.href = canvas.toDataURL('image/png');
        link.download = `ifs_chart_${this.selectedChartConfig?.name || 'chart'}.png`;
        link.style.display = 'none';
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
        this.notificationService.success('Image saved successfully', '');
      } else {
        canvas.toBlob((blob) => {
          if (blob) {
            navigator.clipboard.write([
              new ClipboardItem({ [blob.type]: blob })
            ]).then(() => {
              this.notificationService.success('Image copied to clipboard', '');
            }).catch(() => {
              this.notificationService.error('Failed to copy image', '');
            });
          }
        }, 'image/png');
      }
    };
  }

  toggleFullscreen(): void {
    this.isFullscreen = !this.isFullscreen;
    this._internalUserCommonService.chartsFullscreenChanged.emit(this.isFullscreen);
    this.cdr.detectChanges();
    requestAnimationFrame(() => this.echartsInstance?.resize());
    // Second resize after CSS fullscreen transition completes
    setTimeout(() => this.echartsInstance?.resize(), 450);
  }

  @HostListener('document:keydown.escape')
  onEscapeKey(): void {
    if (this.isFullscreen) {
      this.toggleFullscreen();
    }
  }

  /** Merge saved zoom start/end into each dataZoom entry so ECharts renders zoomed on first paint */
  private applySavedZoom(dataZoomConfig: any[]): any[] {
    const savedZoom = this.chartZoomStates[this.zoomKey];
    if (!savedZoom?.allDataZoom) return dataZoomConfig;
    return dataZoomConfig.map((dz, index) => {
      const saved = savedZoom.allDataZoom![index];
      if (saved) {
        return { ...dz, start: saved.start, end: saved.end };
      }
      return dz;
    });
  }

  // Shared dataZoom config: inside zoom + horizontal slider + vertical slider (left side)
  private getDataZoom(): any[] {
    return [
      { type: 'inside', filterMode: 'none' },
      {
        type: 'slider',
        xAxisIndex: 0,
        filterMode: 'none',
        height: 10,
        bottom: 4,
        labelFormatter: (value: number) => value.toFixed(3),
        ...ZOOM_STYLE,
      },
      {
        type: 'slider',
        yAxisIndex: 0,
        filterMode: 'none',
        width: 10,
        left: 20,
        brushSelect: false,
        handleIcon: ZOOM_HANDLE_ICON,
        handleSize: '100%',
        handleStyle: { color: '#0fc0db', borderColor: '#0fc0db' },
        textStyle: { color: '#0fc0db' },
        fillerColor: 'rgba(15, 192, 219, 0.4)',
        borderColor: '#0fc0db',
        backgroundColor: 'rgba(15, 192, 219, 0.1)',
        dataBackground: { lineStyle: { opacity: 0 }, areaStyle: { opacity: 0 } },
        emphasis: { handleStyle: { color: '#0fc0db' } },
        selectedDataBackground: {
          lineStyle: { color: '#0fc0db' },
          areaStyle: { color: 'rgba(15, 192, 219, 0.3)' }
        },
      },
      { type: 'inside', yAxisIndex: 0, filterMode: 'none' }
    ];
  }

  // Shared axis styling
  private xAxis(name: string): any {
    const unitSystemNum = this.isMetric ? 1 : 0;
    const cfg = this.xAxisConfig;
    return {
      type: 'value',
      name,
      nameLocation: 'middle',
      nameGap: 28,
      min: cfg.min != null ? cfg.min : 'dataMin',
      max: cfg.max != null ? cfg.max : undefined,
      interval: cfg.interval != null ? cfg.interval : undefined,
      inverse: this.invertX,
      axisLine: { lineStyle: { color: '#eee' } },
      nameTextStyle: { color: '#ffffff' },
      axisLabel: {
        color: '#eee',
        formatter: (v: number) => this._unitsHandlingService.formatNumberNoCommas(v, unitSystemNum, cfg.decimals || 2, 'Depth')
      },
      splitLine: {
        show: cfg.showGridlines,
        lineStyle: { color: cfg.gridlineColor || 'rgba(255,255,255,0.08)', width: cfg.gridlineWeight || 0.5, type: cfg.gridlineStyle || 'solid' }
      },
    };
  }

  private yAxis(name: string, formatType: number = 3, variableName: string = ''): any {
    const unitSystemNum = this.isMetric ? 1 : 0;
    const cfg = this.yAxisConfig;
    return {
      type: 'value',
      name,
      nameLocation: 'middle',
      nameGap: 80,
      scale: cfg.min == null && cfg.max == null,
      min: cfg.min != null ? cfg.min : undefined,
      max: cfg.max != null ? cfg.max : undefined,
      interval: cfg.interval != null ? cfg.interval : undefined,
      inverse: this.invertY,
      axisLine: { lineStyle: { color: '#eee' } },
      nameTextStyle: { color: '#ffffff' },
      axisLabel: {
        color: '#eee',
        formatter: (v: number) => this._unitsHandlingService.formatNumberNoCommas(v, unitSystemNum, cfg.decimals != null ? cfg.decimals : formatType, variableName)
      },
      splitLine: {
        show: cfg.showGridlines,
        lineStyle: { color: cfg.gridlineColor || 'rgba(255,255,255,0.08)', width: cfg.gridlineWeight || 0.5, type: cfg.gridlineStyle || 'solid' }
      },
    };
  }

  private baseOption(titleText: string, legendData: { name: string; color: string }[]): Partial<EChartsOption> {
    
    this.legendItems = legendData.map(item => ({
      name: item.name,
      color: item.color,
      highlighted: false
    }));
    const unitSystemNum = this.isMetric ? 1 : 0;

    return {
      title: { text: titleText, left: 'center', top: 4, textStyle: { fontSize: 13, color: '#eee' } },
      tooltip: {
        trigger: 'axis',
        axisPointer: {
          type: 'cross',
          label: {
            color: '#333333',
            formatter: (params: any) => this._unitsHandlingService.formatNumberNoCommas(
              params.value,
              unitSystemNum,
              params.axisDimension === 'x' ? (this.xAxisConfig.decimals || 2) : (this.yAxisConfig.decimals ?? 2),
              params.axisDimension === 'x' ? 'Depth' : ''
            )
          }
        },
        backgroundColor: 'rgba(40, 40, 40, 0.85)',
        borderColor: '#555',
        textStyle: { color: '#eee' },
      },
      legend: { show: false, data: legendData.map(l => l.name) },
      grid: { left: '130px', right: '80px', top: '50px', bottom: '70px' },
      dataZoom: this.getDataZoom(),
    };
  }

  private buildChart(): void {
    if (!this.response?.Results || !this.jsonConfigLoaded) {
      this.hasData = false;
      return;
    }

    // No input rows means the results are stale — render the chart as empty.
    if (!(this.response.Inputs?.length > 0)) {
      this.hasData = false;
      return;
    }

    this.applyStartDepthToConfig();

    // Reset legend state to prevent stale highlights from previous chart
    this.legendItems = [];

    // Build chart list based on UseAngDiffFilter
    const useAngDiffFilter = this.response.Configuration?.UseAngDiffFilter === true;
    this.chartList = useAngDiffFilter
      ? [...this.baseChartList, ...this.aziChartList]
      : [...this.baseChartList];

    const results = this.response.Results;
    const calcOutput = this.response.CalcOutput;
    const mwdData = this.response.MwdData || [];
    const finalSurvey = results.FinalSurvey || [];
    const mwdSurvey = results.MwdSurvey || [];

    this.hasData = finalSurvey.length > 0 || mwdSurvey.length > 0 ||
      (calcOutput?.FilteredCi?.length > 0) || (calcOutput?.SmoothedCi?.length > 0);
    if (!this.hasData) return;

    let newOptions: EChartsOption;
    const chartConfig = this.chartSeriesConfig[this.selectedChart.toString()];
    if (chartConfig) {
      const seriesDataMap = this.extractSeriesData(this.selectedChart, calcOutput, mwdData, finalSurvey, mwdSurvey);
      newOptions = this.buildChartFromConfig(chartConfig, seriesDataMap);
    } else {
      return;
    }

    // Clear the chart completely before applying new options to prevent
    // leftover state (colors, legend selections, zoom, axis configs) from
    // the previous chart bleeding into the new one.
    this.chartOptions = newOptions;
    if (this.echartsInstance) {
      this.echartsInstance.clear();
      this.echartsInstance.setOption(newOptions, { notMerge: true, lazyUpdate: false });

      // Resize once ECharts finishes rendering the new options
      const onBuildResize = () => {
        this.echartsInstance?.off('finished', onBuildResize);
        this.echartsInstance?.resize();
      };
      this.echartsInstance.on('finished', onBuildResize);
    } else {
      requestAnimationFrame(() => this.echartsInstance?.resize());
    }
    if (this.isDataGridVisible) {
      this.buildMatrixForDataGrid();
      const needsLayout = this.chartHeight === 0; // new instance after tab switch
      requestAnimationFrame(() => {
        if (needsLayout) {
          this.initDataGridLayout();
          this.echartsInstance?.resize();
        }
        this.attachGridScrollListener();
        this.cdr.markForCheck();
      });
    }
  }

  /**
   * Extract data arrays for each seriesKey based on the selected chart.
   * This is the only place where model-field-to-series mapping logic lives.
   */
  private extractSeriesData(
    chartValue: number,
    calcOutput: IfsCalcOutputData | undefined,
    mwdData: IfsMwdStation[],
    finalSurvey: IfsFinalSurvey[],
    mwdSurvey: IfsMwdSurvey[]
  ): Map<string, number[][]> {
    const dataMap = new Map<string, number[][]>();

    switch (chartValue) {
      case 0: { // Inc Sm
        dataMap.set('FilteredInc', this.deduplicateByX((calcOutput?.FilteredCi || [])
          .filter(p => p.Depth != null && p.Inc != null)
          .map(p => [this.convertDepth(p.Depth), p.Inc])));
        dataMap.set('SmoothedInc', this.deduplicateByX((calcOutput?.SmoothedCi || [])
          .filter(p => p.Depth != null && p.IncSm != null)
          .map(p => [this.convertDepth(p.Depth), p.IncSm])));
        break;
      }
      case 1: { // Inc Comp
        dataMap.set('Smoothed', this.deduplicateByX((calcOutput?.SmoothedCi || [])
          .filter(p => p.Depth != null && p.IncSm != null)
          .map(p => [this.convertDepth(p.Depth), p.IncSm])));
        dataMap.set('TiedToMWD', this.deduplicateByX((calcOutput?.TiedInc || [])
          .filter(p => p.Depth != null && p.IncSmTie != null)
          .map(p => [this.convertDepth(p.Depth), p.IncSmTie])));
        dataMap.set('MWDRawData', this.deduplicateByX((mwdData || [])
          .filter(p => p.Depth != null && p.Inc != null)
          .map(p => [this.convertDepth(p.Depth), p.Inc])));
        break;
      }
      case 2: { // NMeas
        dataMap.set('NMeasurements', this.deduplicateByX((calcOutput?.SmoothedCi || [])
          .filter(p => p.Depth != null && p.NMeas != null)
          .map(p => [this.convertDepth(p.Depth), p.NMeas])));
        break;
      }
      case 3: { // Inc Res
        dataMap.set('FinalInc', this.deduplicateByX(finalSurvey
          .filter(r => r.Depth != null && r.IncFinal != null)
          .map(r => [this.convertDepth(r.Depth), r.IncFinal])));
        dataMap.set('MWDInc', this.deduplicateByX((mwdData || [])
          .filter(r => r.Depth != null && r.Inc != null)
          .map(r => [this.convertDepth(r.Depth), r.Inc])));
        break;
      }
      case 4: { // TVD Comp
        const tvdFinal = this.deduplicateByX(finalSurvey
          .filter(r => r.Depth != null && r.TVD != null)
          .map(r => [this.convertDepth(r.Depth), this.convertDepth(r.TVD!)]));
        let tvdMwd = this.deduplicateByX((mwdSurvey || [])
          .filter(r => r.Depth != null && r.TVD != null)
          .map(r => [this.convertDepth(r.Depth), this.convertDepth(r.TVD!)]));
        if (tvdMwd.length === 0) {
          tvdMwd = this.deduplicateByX(finalSurvey
            .filter(r => r.Depth != null && r.TVDMwd != null)
            .map(r => [this.convertDepth(r.Depth), this.convertDepth(r.TVDMwd!)]));
        }
        const mwdTvdMap = new Map<number, number>();
        tvdMwd.forEach(([depth, tvd]) => mwdTvdMap.set(depth, tvd));
        const deltaTvd = this.deduplicateByX(finalSurvey
          .filter(r => r.Depth != null && r.TVD != null && mwdTvdMap.has(this.convertDepth(r.Depth)))
          .map(r => [this.convertDepth(r.Depth), this.convertDepth(r.TVD!) - mwdTvdMap.get(this.convertDepth(r.Depth))!]));
        dataMap.set('TVDFinal', tvdFinal);
        dataMap.set('TVDMWD', tvdMwd);
        dataMap.set('DeltaTVD', deltaTvd);
        break;
      }
      case 5: { // North Comp
        const northFinal = this.deduplicateByX(finalSurvey
          .filter(r => r.Depth != null && r.North != null)
          .map(r => [this.convertDepth(r.Depth), this.convertDepth(r.North!)]));
        const northMwd = this.deduplicateByX((mwdSurvey || [])
          .filter(r => r.Depth != null && r.North != null)
          .map(r => [this.convertDepth(r.Depth), this.convertDepth(r.North!)]));
        const mwdNorthMap = new Map<number, number>();
        northMwd.forEach(([depth, north]) => mwdNorthMap.set(depth, north));
        const deltaNorth = this.deduplicateByX(finalSurvey
          .filter(r => r.Depth != null && r.North != null && mwdNorthMap.has(this.convertDepth(r.Depth)))
          .map(r => [this.convertDepth(r.Depth), this.convertDepth(r.North!) - mwdNorthMap.get(this.convertDepth(r.Depth))!]));
        dataMap.set('NorthFinal', northFinal);
        dataMap.set('NorthMWD', northMwd);
        dataMap.set('DeltaNorth', deltaNorth);
        break;
      }
      case 6: { // East Comp
        const eastFinal = this.deduplicateByX(finalSurvey
          .filter(r => r.Depth != null && r.East != null)
          .map(r => [this.convertDepth(r.Depth), this.convertDepth(r.East!)]));
        const eastMwd = this.deduplicateByX((mwdSurvey || [])
          .filter(r => r.Depth != null && r.East != null)
          .map(r => [this.convertDepth(r.Depth), this.convertDepth(r.East!)]));
        const mwdEastMap = new Map<number, number>();
        eastMwd.forEach(([depth, east]) => mwdEastMap.set(depth, east));
        const deltaEast = this.deduplicateByX(finalSurvey
          .filter(r => r.Depth != null && r.East != null && mwdEastMap.has(this.convertDepth(r.Depth)))
          .map(r => [this.convertDepth(r.Depth), this.convertDepth(r.East!) - mwdEastMap.get(this.convertDepth(r.Depth))!]));
        dataMap.set('EastFinal', eastFinal);
        dataMap.set('EastMWD', eastMwd);
        dataMap.set('DeltaEast', deltaEast);
        break;
      }
      case 7: { // Azi Sm
        const filteredSource = calcOutput?.FilteredAz || calcOutput?.FilteredCi || [];
        dataMap.set('FilteredAzi', this.deduplicateByX(filteredSource
          .filter(p => p.Depth != null && p.Az != null)
          .map(p => [this.convertDepth(p.Depth), p.Az!])));
        const smoothedSource = calcOutput?.SmoothedAz || calcOutput?.SmoothedCi || [];
        dataMap.set('SmoothedAzi', this.deduplicateByX(smoothedSource
          .filter(p => p.Depth != null && p.AzSm != null)
          .map(p => [this.convertDepth(p.Depth), p.AzSm!])));
        break;
      }
      case 8: { // Azi Comp
        const smoothedSrcComp = calcOutput?.SmoothedAz || calcOutput?.SmoothedCi || [];
        dataMap.set('Smoothed', this.deduplicateByX(smoothedSrcComp
          .filter(p => p.Depth != null && p.AzSm != null)
          .map(p => [this.convertDepth(p.Depth), p.AzSm!])));
        const tiedSrc = calcOutput?.TiedAz || calcOutput?.TiedInc || [];
        dataMap.set('TiedToMWD', this.deduplicateByX(tiedSrc
          .filter(p => p.Depth != null && p.AzSmTie != null)
          .map(p => [this.convertDepth(p.Depth), p.AzSmTie!])));
        dataMap.set('MWDRawData', this.deduplicateByX((mwdData || [])
          .filter(p => p.Depth != null && p.Az != null)
          .map(p => [this.convertDepth(p.Depth), p.Az!])));
        break;
      }
      case 9: { // Azi Res
        dataMap.set('FinalAzi', this.deduplicateByX(finalSurvey
          .filter(r => r.Depth != null && r.AzFinal != null)
          .map(r => [this.convertDepth(r.Depth), r.AzFinal!])));
        dataMap.set('MWDAzi', this.deduplicateByX((mwdData || [])
          .filter(r => r.Depth != null && r.Az != null)
          .map(r => [this.convertDepth(r.Depth), r.Az!])));
        break;
      }
      case 10: { // dPosition
        const mwdNMap = new Map<number, number>();
        const mwdEMap = new Map<number, number>();
        const mwdTMap = new Map<number, number>();
        (mwdSurvey || []).forEach(r => {
          const depth = this.convertDepth(r.Depth);
          if (r.North != null) mwdNMap.set(depth, this.convertDepth(r.North));
          if (r.East != null) mwdEMap.set(depth, this.convertDepth(r.East));
          if (r.TVD != null) mwdTMap.set(depth, this.convertDepth(r.TVD));
        });
        dataMap.set('dNorth', this.deduplicateByX(finalSurvey
          .filter(r => r.Depth != null && r.North != null && mwdNMap.has(this.convertDepth(r.Depth)))
          .map(r => [this.convertDepth(r.Depth), this.convertDepth(r.North!) - mwdNMap.get(this.convertDepth(r.Depth))!])));
        dataMap.set('dEast', this.deduplicateByX(finalSurvey
          .filter(r => r.Depth != null && r.East != null && mwdEMap.has(this.convertDepth(r.Depth)))
          .map(r => [this.convertDepth(r.Depth), this.convertDepth(r.East!) - mwdEMap.get(this.convertDepth(r.Depth))!])));
        dataMap.set('dTVD', this.deduplicateByX(finalSurvey
          .filter(r => r.Depth != null && r.TVD != null && mwdTMap.has(this.convertDepth(r.Depth)))
          .map(r => [this.convertDepth(r.Depth), this.convertDepth(r.TVD!) - mwdTMap.get(this.convertDepth(r.Depth))!])));
        break;
      }
      case 11: { // Displacement
        const mwdNorthM = new Map<number, number>();
        const mwdEastM = new Map<number, number>();
        const mwdTvdM = new Map<number, number>();
        (mwdSurvey || []).forEach(r => {
          const depth = this.convertDepth(r.Depth);
          if (r.North != null) mwdNorthM.set(depth, this.convertDepth(r.North));
          if (r.East != null) mwdEastM.set(depth, this.convertDepth(r.East));
          if (r.TVD != null) mwdTvdM.set(depth, this.convertDepth(r.TVD));
        });
        dataMap.set('DeltaHorizontal', this.deduplicateByX(finalSurvey
          .filter(r => r.Depth != null && r.North != null && r.East != null
            && mwdNorthM.has(this.convertDepth(r.Depth)) && mwdEastM.has(this.convertDepth(r.Depth)))
          .map(r => {
            const depth = this.convertDepth(r.Depth);
            const dN = this.convertDepth(r.North!) - mwdNorthM.get(depth)!;
            const dE = this.convertDepth(r.East!) - mwdEastM.get(depth)!;
            return [depth, Math.sqrt(dN * dN + dE * dE)];
          })));
        dataMap.set('DeltaTotal', this.deduplicateByX(finalSurvey
          .filter(r => r.Depth != null && r.North != null && r.East != null && r.TVD != null
            && mwdNorthM.has(this.convertDepth(r.Depth)) && mwdEastM.has(this.convertDepth(r.Depth)) && mwdTvdM.has(this.convertDepth(r.Depth)))
          .map(r => {
            const depth = this.convertDepth(r.Depth);
            const dN = this.convertDepth(r.North!) - mwdNorthM.get(depth)!;
            const dE = this.convertDepth(r.East!) - mwdEastM.get(depth)!;
            const dTVD = this.convertDepth(r.TVD!) - mwdTvdM.get(depth)!;
            return [depth, Math.sqrt(dN * dN + dE * dE + dTVD * dTVD)];
          })));
        break;
      }
    }
    return dataMap;
  }

  /** Replace {unit} and {depthUnit} placeholders in JSON config strings */
  private resolveUnitPlaceholder(template: string): string {
    return template.replace(/\{unit\}/g, this.depthUnit).replace(/\{depthUnit\}/g, this.depthUnit);
  }

  /** Find the y-value of the data point whose x is closest to targetX. Returns null if no data. */
  private findNearestY(data: number[][], targetX: number): number | null {
    if (!data || data.length === 0) return null;
    let nearest: number[] | null = null;
    let minDiff = Infinity;
    for (const point of data) {
      if (point?.[0] == null || point[1] == null) continue;
      const diff = Math.abs(point[0] - targetX);
      if (diff < minDiff) {
        minDiff = diff;
        nearest = point;
      }
    }
    return nearest ? nearest[1] : null;
  }

  /**
   * Build an ECharts option from JSON chart config + extracted data.
   * All visual properties (colors, symbols, line widths, axis config) come from JSON.
   */
  private buildChartFromConfig(config: IfsChartJsonConfig, seriesDataMap: Map<string, number[][]>): EChartsOption {
    // Filter series based on selection
    const activeSeries = this.isSeriesFilteringEnabled
      ? config.series.filter(s => this.selectedSeriesKeys.has(s.seriesKey))
      : config.series;

    const legendData = activeSeries.map(s => ({
      name: s.name,
      color: this.colors[s.colorIndex % this.colors.length]
    }));
    const base = this.baseOption(config.title, legendData);
    const unitSystemNum = this.isMetric ? 1 : 0;

    // Build series from JSON config (only active series)
    const echartsSeriesArr: any[] = activeSeries.map(s => {
      const data = seriesDataMap.get(s.seriesKey) || [];
      const color = this.colors[s.colorIndex % this.colors.length];
      const seriesObj: any = {
        name: s.name,
        type: s.type,
        data,
        smooth: s.smooth,
        yAxisIndex: s.yAxisIndex,
        itemStyle: { color }
      };
      if (s.type === 'line') {
        seriesObj.lineStyle = { color, width: s.lineWidth };
      }
      if (s.symbol === 'none') {
        seriesObj.symbol = 'none';
      } else {
        seriesObj.symbol = s.symbol;
        seriesObj.symbolSize = s.symbolSize;
      }
      return seriesObj;
    });

    // Build Y-axis
    let yAxisConfig: any;
    if (config.dualAxis && config.rightYAxis) {
      yAxisConfig = [
        { ...this.yAxis(this.resolveUnitPlaceholder(config.yAxis.name), config.yAxis.formatType, config.yAxis.variableName), nameGap: config.yAxis.nameGap || 80 },
        {
          type: 'value',
          name: this.resolveUnitPlaceholder(config.rightYAxis.name),
          nameLocation: 'middle',
          nameGap: config.rightYAxis.nameGap || 75,
          scale: true,
          inverse: this.invertY,
          position: 'right',
          axisLine: { lineStyle: { color: '#eee' } },
          axisTick: { lineStyle: { color: '#eee' } },
          nameTextStyle: { color: '#ffffff' },
          axisLabel: {
            color: '#eee',
            formatter: (v: number) => this._unitsHandlingService.formatNumberNoCommas(v, unitSystemNum, config.rightYAxis!.formatType, config.rightYAxis!.variableName)
          },
          splitLine: { show: false },
        }
      ];
    } else {
      const yAxisObj = this.yAxis(this.resolveUnitPlaceholder(config.yAxis.name), config.yAxis.formatType, config.yAxis.variableName);
      if (config.yAxis.nameGap) yAxisObj.nameGap = config.yAxis.nameGap;
      if (config.yAxis.integerFormat) {
        yAxisObj.minInterval = 1;
        yAxisObj.axisLabel = { color: '#eee', formatter: (v: number) => Math.round(v).toString() };
      }
      yAxisConfig = yAxisObj;
    }

    // Build dataZoom
    let dataZoomConfig: any[];
    if (config.dualAxis) {
      dataZoomConfig = [
        { type: 'inside', xAxisIndex: 0, filterMode: 'none' },
        { type: 'inside', yAxisIndex: 0, filterMode: 'none' },
        { type: 'inside', yAxisIndex: 1, filterMode: 'none' },
        { type: 'slider', xAxisIndex: 0, height: 10, bottom: 4, ...ZOOM_STYLE },
        {
          type: 'slider', yAxisIndex: 0, filterMode: 'none', width: 10, left: 20,
          brushSelect: false, handleIcon: ZOOM_HANDLE_ICON, handleSize: '100%',
          handleStyle: { color: '#0fc0db', borderColor: '#0fc0db' },
          textStyle: { color: '#0fc0db' },
          fillerColor: 'rgba(15, 192, 219, 0.4)', borderColor: '#0fc0db',
          backgroundColor: 'rgba(15, 192, 219, 0.1)',
          dataBackground: { lineStyle: { opacity: 0 }, areaStyle: { opacity: 0 } },
          emphasis: { handleStyle: { color: '#0fc0db' } },
          selectedDataBackground: { lineStyle: { color: '#0fc0db' }, areaStyle: { color: 'rgba(15, 192, 219, 0.3)' } },
        },
        {
          type: 'slider', yAxisIndex: 1, filterMode: 'none', width: 10, right: 32,
          brushSelect: false, handleIcon: ZOOM_HANDLE_ICON, handleSize: '100%',
          handleStyle: { color: '#0fc0db', borderColor: '#0fc0db' },
          textStyle: { color: '#0fc0db' },
          fillerColor: 'rgba(15, 192, 219, 0.4)', borderColor: '#0fc0db',
          backgroundColor: 'rgba(15, 192, 219, 0.1)',
          dataBackground: { lineStyle: { opacity: 0 }, areaStyle: { opacity: 0 } },
          emphasis: { handleStyle: { color: '#0fc0db' } },
          selectedDataBackground: { lineStyle: { color: '#0fc0db' }, areaStyle: { color: 'rgba(15, 192, 219, 0.3)' } },
        }
      ];
    } else {
      dataZoomConfig = this.getDataZoom();
    }

    // Override tooltip formatter to use JSON config
    const tooltipConfig = config;
    (base as any).tooltip.formatter = (params: any) => {
      if (!Array.isArray(params) || params.length === 0) return '';
      const xVal = params[0].data?.[0];
      const depthStr = xVal != null
        ? this._unitsHandlingService.formatNumberNoCommas(xVal, unitSystemNum, 2, 'Depth')
        : '-';
      let html = `<b>Depth: ${depthStr} ${this.depthUnit}</b><br/>`;
      // Show every series at the hovered depth. Series can have different depth
      // sampling, so look up the nearest data point per series instead of relying
      // only on the params ECharts provides for the snapped x-value.
      echartsSeriesArr.forEach((s: any) => {
        const marker = `<span style="display:inline-block;margin-right:4px;border-radius:10px;width:10px;height:10px;background-color:${s.itemStyle?.color};"></span>`;
        const val = xVal != null ? this.findNearestY(s.data, xVal) : null;
        let valStr: string;
        let unit: string;
        if (val != null) {
          if (tooltipConfig.tooltipIntegerFormat) {
            valStr = Math.round(val).toString();
            unit = '';
          } else {
            valStr = this._unitsHandlingService.formatNumberNoCommas(val, unitSystemNum, tooltipConfig.tooltipFormatType, tooltipConfig.tooltipVariableName);
            unit = this.resolveUnitPlaceholder(tooltipConfig.tooltipUnit);
          }
        } else {
          valStr = '-';
          unit = tooltipConfig.tooltipIntegerFormat ? '' : this.resolveUnitPlaceholder(tooltipConfig.tooltipUnit);
        }
        html += `${marker} ${s.name}: ${valStr} ${unit}<br/>`;
      });
      return html;
    };

    return {
      ...base,
      xAxis: this.xAxis(`Depth (${this.depthUnit})`),
      yAxis: yAxisConfig,
      dataZoom: this.applySavedZoom(dataZoomConfig),
      ...(config.grid ? { grid: config.grid } : {}),
      series: echartsSeriesArr
    };
  }

  // ── Data Grid Methods ──

  toggleDataGrid(): void {
    this.isDataGridVisible = !this.isDataGridVisible;
    if (this.isDataGridVisible) {
      this.buildMatrixForDataGrid();
      this.initDataGridLayout();
    } else {
      this.chartHeight = 0;
      this.detachGridScrollListener();
    }
    this.isDataGridVisibleChange.emit(this.isDataGridVisible);
    this.cdr.markForCheck();
    requestAnimationFrame(() => {
      this.echartsInstance?.resize();
      if (this.isDataGridVisible) this.attachGridScrollListener();
    });
  }

  private initDataGridLayout(): void {
    const wrapper = document.querySelector('.chart-and-grid-wrapper') as HTMLElement;
    if (wrapper) {
      const availableHeight = wrapper.clientHeight - 6; // subtract splitter
      this.chartHeight = Math.floor(availableHeight * 0.65);
      this.dataGridHeight = Math.floor(availableHeight * 0.35);
    }
  }

  // Listens to the grid's horizontal scroll to report which columns are currently in view.
  private onGridScroll = (): void => {
    if (this.gridScrollRafId) return;
    this.gridScrollRafId = requestAnimationFrame(() => {
      this.gridScrollRafId = 0;
      this.updateVisibleColumnRange();
    });
  };

  private attachGridScrollListener(): void {
    const el = this._el.nativeElement.querySelector('.inline-data-grid cdk-virtual-scroll-viewport') as HTMLElement | null;
    if (el && el !== this.gridScrollEl) {
      this.detachGridScrollListener();
      this.gridScrollEl = el;
      el.addEventListener('scroll', this.onGridScroll, { passive: true });
    }
    this.updateVisibleColumnRange();
  }

  private detachGridScrollListener(): void {
    if (this.gridScrollEl) {
      this.gridScrollEl.removeEventListener('scroll', this.onGridScroll);
      this.gridScrollEl = null;
    }
  }

  private updateVisibleColumnRange(): void {
    if (this.totalColumns === 0) {
      this.visibleColumnStart = 0;
      this.visibleColumnEnd = 0;
      this.cdr.markForCheck();
      return;
    }
    const el = this.gridScrollEl;
    if (!el) {
      this.visibleColumnStart = 1;
      this.visibleColumnEnd = this.totalColumns;
      this.cdr.markForCheck();
      return;
    }
    const dataColWidth = 90;
    const seriesColWidth = 120; // sticky first column, not a data column
    const start = Math.floor(el.scrollLeft / dataColWidth);
    const visibleDataWidth = Math.max(0, el.clientWidth - seriesColWidth);
    const count = Math.max(1, Math.round(visibleDataWidth / dataColWidth));
    this.visibleColumnStart = Math.min(this.totalColumns, start + 1);
    this.visibleColumnEnd = Math.min(this.totalColumns, start + count);
    this.cdr.markForCheck();
  }

  closeDataGrid(): void {
    this.isDataGridVisible = false;
    this.detachGridScrollListener();
    this.isDataGridVisibleChange.emit(this.isDataGridVisible);
    this.cdr.markForCheck();
    requestAnimationFrame(() => this.echartsInstance?.resize());
  }

  /** Returns series data and images for ALL available chart types. */
  async getAllChartsExportData(): Promise<{ chartName: string; depthUnit: string; seriesData: { name: string; data: number[][] }[]; imageBase64: string | null }[]> {
    if (!this.response?.Results || !this.jsonConfigLoaded) return [];

    // Hide the chart visually so intermediate chart switches aren't visible to the user
    this.isExporting = true;
    this._cancelExport = false;
    this.cdr.markForCheck();

    // Save current state
    const savedChart = this.selectedChart;
    const savedFiltering = this.isSeriesFilteringEnabled;
    const savedSeriesKeys = new Set(this.selectedSeriesKeys);
    const savedInvertX = this.invertX;
    const savedInvertY = this.invertY;
    const savedXAxisConfig = { ...this.xAxisConfig };
    const savedYAxisConfig = { ...this.yAxisConfig };
    const savedY2AxisConfig = this.y2AxisConfig ? { ...this.y2AxisConfig } : null;

    const exports: { chartName: string; depthUnit: string; seriesData: { name: string; data: number[][] }[]; imageBase64: string | null }[] = [];

    try {
      for (const chart of this.chartList) {
        if (this._cancelExport) break;
        this.selectedChart = chart.value;
        // Use the user's current invert settings for the chart they were viewing; defaults for others
        if (chart.value === savedChart) {
          this.invertX = savedInvertX;
          this.invertY = savedInvertY;
        } else {
          this.invertX = false;
          this.invertY = chart.value === 4;
        }
        this.xAxisConfig = { min: null, max: null, interval: null, decimals: 2, showGridlines: true, gridlineColor: '#808080', gridlineStyle: 'solid', gridlineWeight: 0.5 };
        this.yAxisConfig = { min: null, max: null, interval: null, decimals: 2, showGridlines: true, gridlineColor: '#808080', gridlineStyle: 'solid', gridlineWeight: 0.5 };
        this.y2AxisConfig = null;
        // Restore per-chart filter and startDepth state
        this.applyPerChartState();
        this.applyStartDepthToConfig();
        this.buildChart();

        // Wait for ECharts to finish rendering before capturing
        if (this.echartsInstance) {
          await new Promise<void>(resolve => {
            const onFinished = () => { this.echartsInstance?.off('finished', onFinished); resolve(); };
            this.echartsInstance!.on('finished', onFinished);
          });
        }
        if (this._cancelExport) break;

        const series = this.chartOptions?.series as any[];
        if (!series || series.length === 0) continue;

        const seriesData = series
          .map(s => ({ name: s.name || '', data: ((s.data || []) as number[][]).filter(p => p[0] != null && p[1] != null) }))
          .filter(s => s.data.length > 0);
        if (seriesData.length === 0) continue;

        let imageBase64: string | null = null;
        if (this.echartsInstance) {
          this.echartsInstance.setOption(this.getExportThemeOverrides(), { notMerge: false, lazyUpdate: false });
          imageBase64 = this.echartsInstance.getDataURL({ type: 'png', pixelRatio: 2, backgroundColor: '#ffffff' });
        }
        exports.push({ chartName: chart.name, depthUnit: this.depthUnit, seriesData, imageBase64 });
      }
    } finally {
      // Restore original state (always runs, even on cancel)
      this.isSeriesFilteringEnabled = savedFiltering;
      this.selectedSeriesKeys = savedSeriesKeys;
      this.selectedChart = savedChart;
      this.invertX = savedInvertX;
      this.invertY = savedInvertY;
      this.xAxisConfig = savedXAxisConfig;
      this.yAxisConfig = savedYAxisConfig;
      this.y2AxisConfig = savedY2AxisConfig;
      this.applyStartDepthToConfig();
      this.buildChart();

      this.isExporting = false;
      this._cancelExport = false;
      this.cdr.markForCheck();
    }

    return exports;
  }

  /** Aborts an in-flight getAllChartsExportData() run and restores the visible chart. */
  cancelExportCache(): void {
    if (this.isExporting) this._cancelExport = true;
  }

  /** True once config + data are loaded and the ECharts instance is ready to capture images. */
  isReadyForExport(): boolean {
    return !!this.response?.Results && this.jsonConfigLoaded && this.hasData && !!this.echartsInstance;
  }

  // Rebuilds the chart from the current response — call after mutating response in place
  // (e.g. deleting input rows), since ngOnChanges only fires on @Input reference changes.
  refreshChart(): void {
    this.buildChart();
  }

  /** Builds light-theme overrides for exporting the chart on a white background. */
  private getExportThemeOverrides(): EChartsOption {
    const text = '#333333';
    const line = '#ca1212';
    const grid = 'rgba(0,0,0,0.12)';
    const lightAxis: any = {
      axisLine: { lineStyle: { color: line } },
      axisTick: { lineStyle: { color: line } },
      nameTextStyle: { color: text },
      axisLabel: { color: text },
      splitLine: { lineStyle: { color: grid, width: 1.5 } },
    };
    const yAxis = Array.isArray(this.chartOptions.yAxis)
      ? (this.chartOptions.yAxis as any[]).map(() => ({ ...lightAxis }))
      : lightAxis;
    // Render color index 1 (e.g. MWD Inc) in red for the downloaded Excel only.
    const series = (this.chartOptions.series as any[] || []).map(s => s?.itemStyle?.color === this.colors[1]
      ? { itemStyle: { color: '#ff0000' }, lineStyle: { color: '#ff0000' } } : {});
    return {
      title: { textStyle: { color: text } },
      xAxis: lightAxis,
      yAxis,
      legend: { show: this.showLegend, textStyle: { color: text }, top: 25, right: 10 },
      series,
    } as EChartsOption;
  }

  private buildMatrixForDataGrid(): void {
    this.matrixColumns = [];
    this.matrixDataRows = [];

    // Get current chart series data from chartOptions
    const series = this.chartOptions?.series as any[];
    if (!series || series.length === 0) return;

    // Collect all unique x-values
    const xValuesSet = new Set<number>();
    series.forEach(s => {
      (s.data || []).forEach((point: number[]) => {
        const x = point[0];
        if (x != null && isFinite(x)) xValuesSet.add(x);
      });
    });

    // Sort and create columns
    const sortedX = Array.from(xValuesSet).sort((a, b) => a - b);
    const unitSystemNum = this.isMetric ? 1 : 0;
    this.matrixColumns = sortedX.map(x => ({
      key: x.toString(),
      name: this._unitsHandlingService.formatNumberNoCommas(x, unitSystemNum, 2, 'Depth'),
      rawData: x
    }));
    this.totalColumns = this.matrixColumns.length;

    // Determine the value formatType from JSON config
    const chartCfg = this.chartSeriesConfig[this.selectedChart.toString()];
    const valueFormatType = chartCfg ? chartCfg.yAxis.formatType : 4;
    const valueVarName = chartCfg ? chartCfg.yAxis.variableName : 'Inc';
    const isIntegerFormat = chartCfg?.yAxis.integerFormat || false;

    // Build rows
    series.forEach(s => {
      const dataMap = new Map<number, number>();
      (s.data || []).forEach((point: number[]) => {
        if (point[0] != null && point[1] != null) {
          dataMap.set(point[0], point[1]);
        }
      });

      const row: IfsMatrixRow = { seriesName: s.name || '', values: [], rawValues: [] };
      this.matrixColumns.forEach(col => {
        const val = dataMap.get(col.rawData);
        if (val != null && isFinite(val)) {
          row.values.push(isIntegerFormat
            ? Math.round(val).toString()
            : this._unitsHandlingService.formatNumberNoCommas(val, unitSystemNum, valueFormatType, valueVarName));
          row.rawValues.push(val);
        } else {
          row.values.push('-');
          row.rawValues.push(NaN);
        }
      });
      this.matrixDataRows.push(row);
    });
  }

  private scrollDataGrid(direction: -1 | 1): void {
    // With virtual scrolling the horizontal scroll container is the cdk viewport, not .ant-table-body.
    const el = (this._el.nativeElement.querySelector('.inline-data-grid cdk-virtual-scroll-viewport')
      ?? this._el.nativeElement.querySelector('.inline-data-grid .ant-table-body')) as HTMLElement | null;
    if (el) el.scrollBy({ left: direction * this.columnPageSize * 90, behavior: 'smooth' });
  }

  loadPrevColumns(): void {
    this.scrollDataGrid(-1);
  }

  loadNextColumns(): void {
    this.scrollDataGrid(1);
  }

  copyDataGrid(): void {
    if (this.matrixDataRows.length === 0 || this.matrixColumns.length === 0) return;
    const headerRow = ['Series', ...this.matrixColumns.map(col => col.name)];
    const dataRows = this.matrixDataRows.map(row => [row.seriesName, ...row.values]);
    const text = [headerRow, ...dataRows].map(r => r.join('\t')).join('\n');
    navigator.clipboard.writeText(text).then(() => {
      this.notificationService.success('Data copied to clipboard', '');
    }).catch(() => {
      this.notificationService.error('Failed to copy data', '');
    });
  }

  trackByColumn(_: number, col: IfsMatrixColumn): string {
    return col.key;
  }

  trackByRow(_: number, row: IfsMatrixRow): string {
    return row.seriesName;
  }

  // ── Splitter resize ──

  onSplitterMouseDown(event: MouseEvent): void {
    event.preventDefault();
    this.isDraggingSplitter = true;
    this.startY = event.clientY;
    this.startChartHeight = this.chartHeight;
    this.startDataGridHeight = this.dataGridHeight;
    document.body.style.cursor = 'ns-resize';
    document.body.style.userSelect = 'none';
  }

  @HostListener('document:mousemove', ['$event'])
  onDocumentMouseMove(event: MouseEvent): void {
    if (!this.isDraggingSplitter) return;
    event.preventDefault();
    const deltaY = event.clientY - this.startY;
    const newChartHeight = this.startChartHeight + deltaY;
    const newDataGridHeight = this.startDataGridHeight - deltaY;

    // Minimum heights matching App Charts
    const minChartHeight = 200;
    const minDataGridHeight = 150;

    if (newChartHeight >= minChartHeight && newDataGridHeight >= minDataGridHeight) {
      this.chartHeight = newChartHeight;
      this.dataGridHeight = newDataGridHeight;
      requestAnimationFrame(() => this.echartsInstance?.resize());
    }
  }

  @HostListener('document:mouseup')
  onDocumentMouseUp(): void {
    if (this.isDraggingSplitter) {
      this.isDraggingSplitter = false;
      document.body.style.cursor = '';
      document.body.style.userSelect = '';
      requestAnimationFrame(() => this.echartsInstance?.resize());
    }
  }

  @HostListener('window:resize')
  onResize(): void {
    this.echartsInstance?.resize();
  }

  // ── External row hover (triggered from parent results grid) ──

  onExternalRowHover(rowIndex: number): void {
    if (!this.echartsInstance || !this.legendItems.length) return;
    // For IFS charts, the "row" in the results grid corresponds to a depth.
    // We highlight the nearest data point in all series at the given index.
    // Dispatch a showTip action to highlight the index across series.
    this.echartsInstance.dispatchAction({
      type: 'showTip',
      seriesIndex: 0,
      dataIndex: rowIndex
    });
  }

  onExternalRowLeave(): void {
    if (!this.echartsInstance) return;
    this.echartsInstance.dispatchAction({ type: 'hideTip' });
  }

  // ── Data grid row hover highlights corresponding series in chart + legend ──

  onDataGridRowHover(seriesName: string): void {
    const legend = this.legendItems.find(l => l.name === seriesName);
    if (legend) {
      this.onLegendHover(legend);
    }
  }

  onDataGridRowLeave(): void {
    // Restore all series
    this.legendItems.forEach(item => {
      item.highlighted = false;
    });
    this.cdr.markForCheck();
    if (!this.echartsInstance) return;
    this.legendItems.forEach(item => {
      this.echartsInstance!.dispatchAction({ type: 'legendSelect', name: item.name });
    });
  }

  // ── Series Selection Methods ──

  showSeriesSelectionModal(): void {
    this.generateSeriesTreeData();
    this.isSeriesSelectionModalVisible = true;
    this.cdr.markForCheck();
  }

  closeSeriesSelectionModal(): void {
    this.isSeriesSelectionModalVisible = false;
    this.cdr.markForCheck();
  }

  private generateSeriesTreeData(): void {
    const chartConfig = this.chartSeriesConfig[this.selectedChart.toString()];
    if (!chartConfig) return;

    const children: NzTreeNodeOptions[] = chartConfig.series.map(s => ({
      title: s.name,
      key: s.seriesKey,
      isLeaf: true,
      checked: this.isSeriesFilteringEnabled ? this.selectedSeriesKeys.has(s.seriesKey) : true
    }));

    this.seriesTreeNodes = [{
      title: 'All Series',
      key: 'all',
      expanded: true,
      children
    }];

    // Set checked/expanded keys
    if (this.isSeriesFilteringEnabled) {
      this.defaultCheckedKeys = [...this.selectedSeriesKeys];
    } else {
      this.defaultCheckedKeys = chartConfig.series.map(s => s.seriesKey);
    }
    this.defaultExpandedKeys = ['all'];
  }

  submitSeriesSelection(): void {
    if (!this.nzTreeComponent) return;

    const checkedNodes: NzTreeNode[] = this.nzTreeComponent.getCheckedNodeList();
    const halfCheckedNodes: NzTreeNode[] = this.nzTreeComponent.getHalfCheckedNodeList();

    // Collect all checked leaf keys
    const selectedKeys = new Set<string>();
    const collectLeafKeys = (nodes: NzTreeNode[]) => {
      nodes.forEach(node => {
        if (node.isLeaf) {
          selectedKeys.add(node.key);
        } else {
          collectLeafKeys(node.children);
        }
      });
    };

    collectLeafKeys(checkedNodes);
    // Also collect leaves from half-checked parents
    halfCheckedNodes.forEach(node => {
      node.children.forEach(child => {
        if (child.isChecked) {
          selectedKeys.add(child.key);
        }
      });
    });

    this.selectedSeriesKeys = selectedKeys;
    this.isSeriesFilteringEnabled = selectedKeys.size < (this.chartSeriesConfig[this.selectedChart.toString()]?.series.length || 0);
    // Persist this chart's filter selection independently of the other charts
    this.chartFilterStates[this.selectedChart] = {
      selectedKeys: [...selectedKeys],
      enabled: this.isSeriesFilteringEnabled
    };
    this.userStateManager?.save();
    this.isSeriesSelectionModalVisible = false;
    this.buildChart();
    this.cdr.markForCheck();
  }

  nzTreeClick(event: NzFormatEmitEvent): void {}
  nzTreeCheck(event: NzFormatEmitEvent): void {}

  expandAllSeriesNodes(): void {
    if (this.nzTreeComponent) {
      this.expandNodes(this.nzTreeComponent.getTreeNodes());
    }
  }

  collapseAllSeriesNodes(): void {
    if (this.nzTreeComponent) {
      this.collapseNodes(this.nzTreeComponent.getTreeNodes());
    }
  }

  private expandNodes(nodes: NzTreeNode[]): void {
    nodes.forEach(node => {
      node.isExpanded = true;
      if (node.children && node.children.length > 0) {
        this.expandNodes(node.children);
      }
    });
  }

  private collapseNodes(nodes: NzTreeNode[]): void {
    nodes.forEach(node => {
      node.isExpanded = false;
      if (node.children && node.children.length > 0) {
        this.collapseNodes(node.children);
      }
    });
  }

  // ── Chart Settings (Properties) Methods ──

  showChartProperties(): void {
    this.populateAxisConfigurationsFromChart();
    this.isChartPropertiesModalVisible = true;
    this.cdr.markForCheck();
  }

  private populateAxisConfigurationsFromChart(): void {
    this.applyStartDepthToConfig();
    const chartConfig = this.chartSeriesConfig[this.selectedChart.toString()];
    // Set y2AxisConfig for dual-axis charts
    if (chartConfig?.dualAxis) {
      if (!this.y2AxisConfig) {
        this.y2AxisConfig = { min: null, max: null, interval: null, decimals: 2, showGridlines: true, gridlineColor: '#808080', gridlineStyle: 'solid', gridlineWeight: 0.5 };
      }
    } else {
      this.y2AxisConfig = null;
    }
  }

  closeChartPropertiesModal(): void {
    this.isChartPropertiesModalVisible = false;
    this.cdr.markForCheck();
  }

  submitChartProperties(): void {
    this.isChartPropertiesModalVisible = false;
    this.buildChart();
    this.cdr.markForCheck();
  }

  ngOnDestroy(): void {
    if (this.zoomSaveRafId) cancelAnimationFrame(this.zoomSaveRafId);
    if (this.gridScrollRafId) cancelAnimationFrame(this.gridScrollRafId);
    this.detachGridScrollListener();
    this.userStateManager?.save();
    this.echartsInstance?.dispose();
  }
}
