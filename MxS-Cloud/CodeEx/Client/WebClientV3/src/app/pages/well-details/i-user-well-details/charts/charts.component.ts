import { AfterViewInit, ChangeDetectorRef, Component, ElementRef, EventEmitter, HostListener, OnDestroy, OnInit, Output, ViewChild } from '@angular/core';
import { ECharts, EChartsOption, number } from 'echarts';
import { MxSSurveyStatus } from 'src/app/enums/MxSSurveyStatus';
import { MxSAppConstants, SeriesBTotalConstants, SeriesBhBvConstants, SeriesBtDipConstants, SeriesDeclinationConstants, SeriesDipConstants, SeriesEllipsoidConstants, SeriesGTotalConstants, SeriesGtVsHsgConstants, SeriesHaUncertainityConstants, SeriesHorizontalEclipseConstants, SeriesInclinationConstants, SeriesNAmesConstants, SeriesNevConstants } from 'src/app/models/MxSAppConstants';
import { ChartService, MxSChart, Series } from 'src/app/services/chart.service';
import { CommunicationService } from 'src/app/services/communication.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { CommonService } from 'src/app/services/common.service';
import { saveAs } from 'file-saver';
import { MxSState } from 'src/app/enums/MxSState';
import { ChartAxisScale } from 'src/app/models/Charts/ChartAxisScale';
import { NzFormatEmitEvent, NzTreeComponent, NzTreeNode, NzTreeNodeOptions } from 'ng-zorro-antd/tree';
import { PumpStatusInfo } from 'src/app/models/Charts/PumpStatusInfo';
import { AxisConfigurations } from 'src/app/models/Charts/ChartAxisConfiguration';
import { Observable, Subject, Subscription } from 'rxjs';
import { skip, take, takeUntil } from 'rxjs/operators';
import { DefaultXAxisConfiguration } from 'src/app/models/Charts/DefaultXAxisConfiguration';
import { DefaultYAxisConfiguration } from 'src/app/models/Charts/DefaultYAxisConfiguration';
import { Solution } from 'src/app/models/Solutions';
import { DefaultSecondYAxisConfiguration } from 'src/app/models/Charts/Default2YAxisConfiguration';
import { DefaultThirdYAxisConfiguration } from 'src/app/models/Charts/Default3YAxisConfiguration';
import { DefaultFourthYAxisConfiguration } from 'src/app/models/Charts/Default4YAxisConfiguration';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { AzimuthSmoothingService } from 'src/app/services/AzimuthSmoothingService ';
import { NgZorroAntdModule } from 'src/app/shared-module/ng-zorro-antd.module';
import { CommonModule } from '@angular/common';
import { NGX_ECHARTS_CONFIG, NgxEchartsModule } from 'ngx-echarts';
import { WbChartPropertiesComponent } from './wb-chart-properties/wb-chart-properties.component';
import { FormsModule } from '@angular/forms';
import { AlphabeticalSortPipe } from 'src/app/pipes/aplabatic-sort.pipe';
import { MxSSolutionService, containsService } from 'src/app/enums/MxSSolutionService';
import { SolutionServiceGroup } from 'src/app/enums/SolutionServiceGroup';
import { Run } from 'src/app/models/Runs';
import { UnitsHandlingService } from 'src/app/services/units-handling.service';
import { MxSFormatType } from 'src/app/enums/MxSFormatTypeEnum';
import _ from 'lodash'; // If you're using lodash
import { ThemeService } from 'src/app/services/theme.service';
import { UserStateService } from 'src/app/services/user-state.service';
import { initializeUserState } from 'src/app/core/user-state.mixin';
import { ChartSettings } from 'src/app/models/user-state.model';
import { DraggableModalDirective } from 'src/app/directives/draggable-modal.directive';



@Component({
  selector: 'app-charts',
  standalone: true,
  imports: [NgZorroAntdModule, CommonModule, NgxEchartsModule, WbChartPropertiesComponent, FormsModule, DraggableModalDirective],
  providers: [
    {
      provide: NGX_ECHARTS_CONFIG,
      useValue: {
        echarts: () => import('echarts')
      }
    }
  ],
  templateUrl: './charts.component.html',
  styleUrl: './charts.component.less'
})
export class ChartsComponent implements OnInit, OnDestroy, AfterViewInit {

  public _allChartOptions!: EChartsOption;
  public legendsNameArr: Array<any> = Array<any>();
  public xseriesDataGrid: Array<any> = Array<any>();
  public yseriesDataGrid: Array<any> = Array<any>();
  public previousRunNo = '';
  public defaultChartConfiguation: any;
  public chartSeriesDataObj: any = [];
  public chartXSeriesDataObj: any = []; // Component-scoped X-axis data for grid (prevents race conditions)
  public AllCorrectedSurveys: any = [];
  public chartXSeriesData: any = [];
  public selectedChartName: number = 0;
  public xaxisName: any;
  public Title: any;
  public charts: MxSChart[] = [];
  public allChartsData: any[] = new Array<any>();
  private ChartAxisScale1 = new ChartAxisScale();
  private ChartAxisScale2 = new ChartAxisScale();
  private ChartAxisScale3 = new ChartAxisScale();
  private ChartAxisScale4 = new ChartAxisScale();
  private XAxisChartScale = new ChartAxisScale();
  public showLegends: boolean = true;
  public showQC: boolean = false;
  public currentHighlightedSeries: string | null = null;
  private scrollDebounceTimeout: any = null;
  private selectedKeys: string = 'all';
  private seriesSelctedParentKeys: Map<string, string[]> = new Map<string, string[]>();
  private destroy$ = new Subject<boolean>();
  private isActiveTab: boolean = false;
  private needsRefresh: boolean = false;
  public results: any = [];
  public axisConfig: any;
  public defaultXAxisConfiguration: DefaultXAxisConfiguration = new DefaultXAxisConfiguration();
  public defaultYAxisConfiguration: DefaultYAxisConfiguration = new DefaultYAxisConfiguration();
  public defaultSecondYAxisConfiguration: DefaultSecondYAxisConfiguration = new DefaultSecondYAxisConfiguration();
  public defaultThirdYAxisConfiguration: DefaultThirdYAxisConfiguration = new DefaultThirdYAxisConfiguration();
  public defaultFourthYAxisConfiguration: DefaultFourthYAxisConfiguration = new DefaultFourthYAxisConfiguration();
  public colorsArrays: { [key: number]: (string | null)[] }[] = [];
  public RunNullCountArrays: { [key: number]: (number | null) }[] = [];
  yseriesDataGridKeyValue: { key: string, value: any[] }[] = [];
  formattedXHeaders: string[] = [];
  formattedGridData: { key: string, values: string[], nullFlags: boolean[] }[] = [];
  seriesSelectionData: any[] = []; // Component-scoped series selection data (prevents race conditions)

  // Horizontal virtual scrolling for columns
  columnBufferSize: number = 242; // Number of columns to render - render all for better performance
  currentColumnStart: number = 0;
  totalColumns: number = 0;
  visibleXHeaders: string[] = [];
  visibleGridData: { key: string, values: string[], nullFlags: boolean[] }[] = [];
  private scrollUpdateScheduled: boolean = false;
  private pendingScrollLeft: number = 0;

  // Default color palette for duplicate series with RandomColorBrushWhenDuplicated
  private defaultColorPalette = [
    '#5470c6', // Blue
    '#91cc75', // Green
    '#fac858', // Yellow
    '#ee6666', // Red
    '#73c0de', // Cyan
    '#3ba272', // Dark Green
    '#fc8452', // Orange
    '#9a60b4', // Purple
    '#ea7ccc'  // Pink
  ];

  public isSeriesFilteringEnabled: boolean = false;
  private previousSelectedchartType: number = 100;
  private IgnoredKeys: Map<string, Set<string>> = new Map(); // Map<runNumber, Set<seriesName>>
  private selectedSeriesNamesForFiltering = [];
  private previousWellName: string = '';
  public selectedAzimuthType: number = 0;
  yAxisDatazoom: number;
  secondYAxisDatazoom: number;
  thirdYAxisDatazoom: number;
  fourthYAxisDatazoom: number;
  private echartsInstance?: ECharts;
  private defaultDecimalPlaces: number = 2; // Default decimal places for axis labels
  public isFullscreen: boolean = false;

  // Context Menu Properties
  public contextMenuVisible: boolean = false;
  public selectedSeriesForContextMenu: any = null;
  public contextMenuPosition = { top: '0px', left: '0px' };
  public isPropertiesChecked: boolean = false;
  public selectedSeriesPointLabelsState: boolean = false; // Track label state for the clicked series

  // Chart Context Menu Properties
  public chartContextMenuVisible: boolean = false;
  public chartContextMenuPosition = { top: '0px', left: '0px' };
  public showToolbar: boolean = true;

  // Series Properties Modal
  public isSeriesPropertiesModalVisible: boolean = false;
  public seriesPropertiesData: any = {
    seriesName: '',
    seriesIndex: null,
    pointLabels: false,
    showPumpStatus: false,
    lineColor: '#ffffff',
    lineStyle: 'solid',
    lineWeight: 1,
    markerShape: 'circle',
    markerSize: 6
  };

  // Store original series properties for default reset
  private originalSeriesProperties: any = {
    lineColor: '#ffffff',
    lineStyle: 'solid',
    lineWeight: 1,
    markerShape: 'circle',
    markerSize: 6,
    pointLabels: false,
    showPumpStatus: false
  };
  private customSeriesProperties: Map<string, any> = new Map();

  // Marker shape options for dropdown
  public markerShapeOptions = [
    { value: 'none', label: 'None' },
    { value: 'circle', label: 'Dot' },
    { value: 'diamond', label: 'Diamond' },
    { value: 'rect', label: 'Box' },
    { value: 'cross', label: 'Cross' },
    { value: 'diagonalCross', label: 'DiagonalCross' },
    { value: 'star4', label: 'Star4' },
    { value: 'star8', label: 'Star8' },
    { value: 'triangle', label: 'Triangle' }
  ];

  // Line style options for dropdown
  public lineStyleOptions = [
    { value: 'solid', label: 'Solid' },
    { value: 'dashed', label: 'Dashed' },
    { value: 'dotted', label: 'Dotted' }
  ];


  @Output() defaultXAxisConfigurationChange = new EventEmitter<any>();
  @Output() defaultYAxisConfigurationChange = new EventEmitter<any>();
  @Output() defaultSecondYAxisConfigurationChange = new EventEmitter<any>();
  @Output() defaultThirdYAxisConfigurationChange = new EventEmitter<any>();
  @Output() defaultFourthYAxisConfigurationChange = new EventEmitter<any>();



  public chartNameArr: Array<any> = [
    {
      name: 'Azimuth',
      value: 0,
    },
    {
      name: 'BtDip',
      value: 1,
    },
    {
      name: 'BTotal',
      value: 2,
    },
    {
      name: 'Declination',
      value: 3,
    },
    {
      name: 'Dip',
      value: 4,
    },
    {
      name: 'Gt vs Hsg',
      value: 5,
    },
    {
      name: 'Bh & Bv',
      value: 6,
    },
    {
      name: 'Inclination',
      value: 7,
    },
    {
      name: 'GTotal',
      value: 8,
    },
    {
      name: 'NEV Uncertainties',
      value: 9,
    },
    {
      name: 'HLA Uncertainties',
      value: 10,
    },
    {
      name: 'Horizontal Ellipse Semi Axes',
      value: 11,
    },
    {
      name: 'Ellipsoid Semi Axes',
      value: 12,
    }

  ]


  public seriesData: any[] = [];
  public xAxisName: string = 'Hsg (°)';
  public yAxisName: string = 'Gt (g)';
  public showXAxisSplitLine: boolean = true;
  public showYAxisSplitLine: boolean = true;
  public xAxisSplitLineStyle: any = {
    color: "#808080"
  }
  public yAxisSplitLineStyle: any = {
    color: "#808080"
  }
  public xAxisTickInside: boolean = true;
  public yAxisTickInside: boolean = false;
  public xAxisTickLength: number = 10;
  public yAxisTickLength: number = 10;
  public dropdownList: any;
  public chartLegendList: any[] = [];
  public isSettingsVisible = false;
  public options: EChartsOption;
  public showLegend: boolean = true;
  public currentZoomStart = 0;
  public currentZoomEnd = 100;
  public chartZoomStates: { [chartType: number]: { start: number, end: number, allDataZoom?: { start: number, end: number }[] } } = {}; // Store zoom per chart type (X-axis + all Y-axis sliders)
  public chartFilterStates: { [chartType: number]: { selectedKeys: string; seriesSelectedParentKeys: { [runKey: string]: string[] } } } = {}; // Store series filter selections per chart type
  public chartToolbarStates: { [chartType: number]: { pointLabels: boolean, showLegends: boolean, showPumpStatus: boolean, showQC: boolean } } = {}; // Store toolbar states per chart type
  // public xAxisMin: number | null;
  // public xAxisMax: number = -Infinity;
  public xAxisStep: number | null;
  public yAxisStep: number | null;
  private showXInterlaced: boolean = false;
  public setYAxisMin = false;
  // public yAxisMin: number = Infinity;
  // public yAxisMax: number = -Infinity;
  public xAxisDecimal: number = 2;
  public yAxisDecimal: number = 2;
  private showYInterlaced: boolean = false;
  private showPointLabel: boolean = false;
  public xAxisInterlacedColor = 'rgba(200, 200, 200, 0.3)';
  public yAxisInterlacedColor = 'rgba(200, 200, 200, 0.3)';
  private currentUnitSystem: number = 0; // 0 = Imperial, 1 = Metric
  private unitSystemSubscription?: Subscription;
  private chartConfigSubscription?: Subscription;
  private isGeneratingChart: boolean = false;
  private isRestoringZoom: boolean = false;
  private zoomSaveRafId: number = 0;

  // User state management
  private userStateManager: any;
  private currentWellId: string | null = null;

  constructor(public _chartservice: ChartService,
    private _communicationService: CommunicationService,
    private cdr: ChangeDetectorRef,
    private _notificationService: NzNotificationService,
    public _internalCommonService: InternalUserCommonService,
    private _unitsHandlingService: UnitsHandlingService,
    private themeService: ThemeService,
    public _userStateService: UserStateService,
    public _commonService: CommonService,
    private _hostElementRef: ElementRef
  ) {

  }

  // Alias for mixin interface compatibility
  _internalUserCommonService = this._internalCommonService;

   @HostListener('document:click')
  onDocumentClick(): void {
    if (this.contextMenuVisible || this.chartContextMenuVisible) {
      this.enableChartInteractions();
    }
    this.contextMenuVisible = false;
    this.chartContextMenuVisible = false;
  }

  @HostListener('document:keydown.escape')
  onEscapeKeyDown(): void {
    if (this.isFullscreen) {
      this.toggleFullscreen();
    }
  }


  ngOnDestroy(): void {
    // Mark destroyed first so any in-flight async callbacks bail out before
    // touching the view (avoids ViewDestroyedError / dangling resize calls).
    this._isComponentDestroyed = true;
    if (this._resizeRafId) {
      cancelAnimationFrame(this._resizeRafId);
      this._resizeRafId = 0;
    }

    // Clean up destroy subject
    this.destroy$.next(true);
    this.destroy$.complete();

    // Clean up subscriptions
    if (this.unitSystemSubscription) {
      this.unitSystemSubscription.unsubscribe();
    }

    // Cancel any pending chart configuration
    if (this.chartConfigSubscription) {
      this.chartConfigSubscription.unsubscribe();
    }

    // Clean up tree generation timeout to prevent memory leaks
    if (this.treeGenerationTimeout) {
      clearTimeout(this.treeGenerationTimeout);
      this.treeGenerationTimeout = null;
    }

    // Clean up zoom debounce
    if (this.zoomSaveRafId) {
      cancelAnimationFrame(this.zoomSaveRafId);
      this.zoomSaveRafId = 0;
    }

    // Detach ECharts event listeners to prevent callbacks on destroyed component
    if (this.echartsInstance) {
      this.echartsInstance.off('dataZoom');
      this.echartsInstance.off('finished');
    }

    // Reset tree generation flag
    this.isGeneratingTree = false;
    this.customSeriesProperties.clear();

    // Clean up existing properties
    this.allChartsData = null;
    this.charts = null;
    this.chartXSeriesDataObj = null;
    this.chartSeriesDataObj = null;

    // Clean up document-level event listeners
    document.removeEventListener('mousemove', this.boundOnMouseMove);
    document.removeEventListener('mouseup', this.boundOnMouseUp);
    if (this.scrollTableElement) {
      this.scrollTableElement.removeEventListener('scroll', this.boundOnTableScroll);
      this.scrollTableElement = null;
    }
  }

  ngOnInit(): void {
    this.loadDefaultData()
    this.updateDataAfterWellChange()
    this.subscribeToUnitSystemChanges()
    this._internalCommonService.updateContentHeight.emit(true)
    
    // Store initial well ID
    this.currentWellId = this._internalCommonService.selectedWellDataForInternalUser?.Id;
    
    // Initialize user state management with well change detection
    this.userStateManager = initializeUserState<ChartSettings>(
      'charts',
      this,
      () => {
        // Sync current chart's toolbar state into chartToolbarStates before saving
        this.chartToolbarStates[this.selectedChartName] = {
          pointLabels: this.seriesPropertiesData.pointLabels,
          showLegends: this.showLegends,
          showPumpStatus: this.showPumpStatus,
          showQC: this.showQC
        };
        return {
        selectedChart: this.selectedChartName,
        showLegends: this.showLegends,
        showQC: this.showQC,
        showToolbar: this.showToolbar,
        showLegend: this.showLegend,
        showPumpStatus: this.showPumpStatus,
        pointLabels: this.seriesPropertiesData.pointLabels,
        isSeriesFilteringEnabled: this.isSeriesFilteringEnabled,
        selectedAzimuthType: this.selectedAzimuthType,
        chartZoomStates: this.chartZoomStates,
        chartFilterStates: Object.keys(this.chartFilterStates).length > 0 ? this.chartFilterStates : undefined,
        chartToolbarStates: Object.keys(this.chartToolbarStates).length > 0 ? this.chartToolbarStates : undefined,
        seriesProperties: this.customSeriesProperties.size > 0 ? Object.fromEntries(this.customSeriesProperties) : undefined,
        xAxisConfig: { decimal: this.xAxisDecimal, step: this.xAxisStep, interlacedColor: this.xAxisInterlacedColor },
        yAxisConfig: { decimal: this.yAxisDecimal, step: this.yAxisStep, interlacedColor: this.yAxisInterlacedColor },
        chartSplitHeight: this.chartSplitHeight,
        dataGridSplitHeight: this.dataGridSplitHeight
      }},
      (settings) => {
        // CRITICAL: Clear customSeriesProperties FIRST to prevent carrying over from previous well
        this.customSeriesProperties.clear();
        
        // Reset settings to defaults before loading well settings (prevents carryover)
        this.seriesPropertiesData.pointLabels = false;
        this.showPumpStatus = false;
        this.selectedAzimuthType = 0;
        
        // Reset filter state to prevent leaking from previous well
        this.selectedKeys = 'all';
        this.isSeriesFilteringEnabled = false;
        this.seriesSelctedParentKeys = new Map<string, string[]>();
        this.chartFilterStates = {};
        this.chartToolbarStates = {};
        
        if (!settings) return;
        if (settings.selectedChart !== undefined) this.selectedChartName = settings.selectedChart;
        if (settings.showLegends !== undefined) this.showLegends = settings.showLegends;
        if (settings.showQC !== undefined) this.showQC = settings.showQC;
        if (settings.showToolbar !== undefined) this.showToolbar = settings.showToolbar;
        if (settings.showLegend !== undefined) this.showLegend = settings.showLegend;
        if (settings.showPumpStatus !== undefined) this.showPumpStatus = settings.showPumpStatus;
        if (settings.pointLabels !== undefined) this.seriesPropertiesData.pointLabels = settings.pointLabels; // Load per-well
        if (settings.isSeriesFilteringEnabled !== undefined) this.isSeriesFilteringEnabled = settings.isSeriesFilteringEnabled;
        if (settings.selectedAzimuthType !== undefined) this.selectedAzimuthType = settings.selectedAzimuthType;
        if (settings.chartFilterStates) {
          this.chartFilterStates = settings.chartFilterStates;
          // Restore filter state for the currently selected chart
          const savedFilter = this.chartFilterStates[this.selectedChartName];
          if (savedFilter && this.isSeriesFilteringEnabled) {
            this.selectedKeys = savedFilter.selectedKeys;
            this.seriesSelctedParentKeys = new Map(Object.entries(savedFilter.seriesSelectedParentKeys) as [string, string[]][]);
          }
        }
        if (settings.chartToolbarStates) {
          this.chartToolbarStates = settings.chartToolbarStates;
          // Apply toolbar state for the currently selected chart type
          const savedToolbar = this.chartToolbarStates[this.selectedChartName];
          if (savedToolbar) {
            this.seriesPropertiesData.pointLabels = savedToolbar.pointLabels;
            this.showLegends = savedToolbar.showLegends;
            this.showPumpStatus = savedToolbar.showPumpStatus;
            this.showQC = savedToolbar.showQC;
          }
        }
        
        // Load per-series custom properties for this well
        if (settings.seriesProperties) {
          this.customSeriesProperties = new Map(Object.entries(settings.seriesProperties));
        }
        
        // Restore zoom states per chart type
        if (settings.chartZoomStates) {
          this.chartZoomStates = settings.chartZoomStates;
          // Apply zoom for current chart type
          const zoomState = this.chartZoomStates[this.selectedChartName];
          if (zoomState) {
            this.currentZoomStart = zoomState.start || 0;
            this.currentZoomEnd = zoomState.end || 100;
          } else {
            this.currentZoomStart = 0;
            this.currentZoomEnd = 100;
          }
        }
        
        if (settings.xAxisConfig) {
          this.xAxisDecimal = settings.xAxisConfig.decimal || 2;
          this.xAxisStep = settings.xAxisConfig.step;
          this.xAxisInterlacedColor = settings.xAxisConfig.interlacedColor || 'rgba(200, 200, 200, 0.3)';
        }
        if (settings.yAxisConfig) {
          this.yAxisDecimal = settings.yAxisConfig.decimal || 2;
          this.yAxisStep = settings.yAxisConfig.step;
          this.yAxisInterlacedColor = settings.yAxisConfig.interlacedColor || 'rgba(200, 200, 200, 0.3)';
        }
        if (settings.chartSplitHeight) this.chartSplitHeight = settings.chartSplitHeight;
        if (settings.dataGridSplitHeight) this.dataGridSplitHeight = settings.dataGridSplitHeight;
      },
      () => {
        // Reset to defaults
        this.selectedChartName = 0;
        this.showLegends = true;
        this.showQC = false;
        this.showPumpStatus = false;
        this.selectedAzimuthType = 0;
        this.xAxisDecimal = 2;
        this.yAxisDecimal = 2;
        this.chartZoomStates = {};
        this.currentZoomStart = 0;
        this.currentZoomEnd = 100;
        this.seriesPropertiesData.pointLabels = false;
        this.customSeriesProperties.clear();
        // Reset filter state
        this.selectedKeys = 'all';
        this.isSeriesFilteringEnabled = false;
        this.seriesSelctedParentKeys = new Map<string, string[]>();
        this.chartFilterStates = {};
        this.chartToolbarStates = {};
      }
    );
    
    // Subscribe to chart selection changes from horizontal menu
    this._internalCommonService.chartSelectionChanged
      .pipe(takeUntil(this.destroy$))
      .subscribe((chartValue: number) => {
      const chartTypeChanged = chartValue !== this.previousSelectedchartType;
      if (chartTypeChanged) {
        // Save current toolbar states for previous chart type
        this.chartToolbarStates[this.previousSelectedchartType] = {
          pointLabels: this.seriesPropertiesData.pointLabels,
          showLegends: this.showLegends,
          showPumpStatus: this.showPumpStatus,
          showQC: this.showQC
        };

        this.resetFilteringState();
        this.previousSelectedchartType = chartValue;

        // Restore toolbar states for the new chart type or reset to defaults
        const savedToolbar = this.chartToolbarStates[chartValue];
        if (savedToolbar) {
          this.seriesPropertiesData.pointLabels = savedToolbar.pointLabels;
          this.showLegends = savedToolbar.showLegends;
          this.showPumpStatus = savedToolbar.showPumpStatus;
          this.showQC = savedToolbar.showQC;
        } else {
          this.seriesPropertiesData.pointLabels = false;
          this.showLegends = true;
          this.showPumpStatus = false;
          this.showQC = false;
        }
        
        // Apply saved zoom for this chart type or reset to default
        const zoomState = this.chartZoomStates[chartValue];
        if (zoomState) {
          this.currentZoomStart = zoomState.start;
          this.currentZoomEnd = zoomState.end;
        } else {
          // Reset zoom to default for new chart type
          this.currentZoomStart = 0;
          this.currentZoomEnd = 100;
        }
      }
      this.selectedChartName = chartValue;
      // Update the service property
      this._internalCommonService.currentSelectedChart = chartValue;
      this.cdr.detectChanges();
      setTimeout(() => {
        this.loadDefaultData();
      }, 100);
    });
    
    this._internalCommonService.isWellAddedOrRemovedFromDashboard
      .pipe(takeUntil(this.destroy$))
      .subscribe(data => {
      setTimeout(() => {
        this.updateScrollDimensions()
      }, 300);
    })

    this._internalCommonService.updateContentHeight
      .pipe(takeUntil(this.destroy$))
      .subscribe(data => {
      setTimeout(() => {
        this.updateScrollDimensions()
      }, 300);
    })

  }


  applyFilter() {
    this._internalCommonService.selectedWellDataForInternalUser.AllChartData
    this.cdr.detectChanges()
  }

  public isLoading: boolean
  loadDefaultData(): Promise<void> { // Ensure the function returns a Promise
    return new Promise<void>((resolve, reject) => {
      this.isLoading = true; // Show the loader

      Promise.resolve()
        .then(() => this.generateChart())
        .then(() => this.updateXAxisSettings())
        .then(() => this.updateYAxisSettings())
        .then(() => this.updateSecondYAxisSettings())
        .then(() => this.updateThirdYAxisSettings())
        .then(() => this.updateFourthYAxisSettings())
        .then(() => {
          // Apply saved azimuth type after chart is fully loaded
          if (this.selectedAzimuthType !== 0 && this.selectedChartName === 0) {
            this.adjustChart(this.selectedAzimuthType);
          }
          resolve();
        }) // Resolve the promise when done
        .catch(error => {
          console.error("Error initializing component:", error);
          reject(error); // Reject the promise in case of an error
        })
        .finally(() => {
          setTimeout(() => {
            this.isLoading = false; // Hide the loader
          });
        });
    });
  }

  updateDataAfterWellChange() {
    this._internalCommonService.isChartDataUpdated
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => {
      // Skip heavy chart rebuild when tab is hidden to prevent DOM accumulation
      if (!this.isActiveTab) {
        this.needsRefresh = true;
        return;
      }
      // Clear component-scoped chart data to prevent showing stale data from previous well
      this.chartXSeriesDataObj = [];
      this.yseriesDataGridKeyValue = [];
      this.formattedXHeaders = [];
      this.formattedGridData = [];
      this.seriesSelectionData = []; // Clear series selection data for new well
      
      this.loadDefaultData();
    });

    // Track tab active state for deferred refresh
    this._internalCommonService.tabChanged
      .pipe(takeUntil(this.destroy$))
      .subscribe(tabKey => {
        if (tabKey === 'chartsAcceptanceComponent') {
          this.isActiveTab = true;
          // Recalculate chart height now that the chart's host is re-attached
          // to the DOM. Any updateContentHeight events that fired while this
          // tab was detached (e.g. user dragged the dashboard splitter while
          // Surveys was active) were skipped because hostEl was disconnected.
          // setTimeout(0) lets the re-inserted view complete its layout pass
          // before we measure the parent container.
          setTimeout(() => this.updateScrollDimensions(), 0);
          if (this.needsRefresh) {
            this.needsRefresh = false;
            this.chartXSeriesDataObj = [];
            this.yseriesDataGridKeyValue = [];
            this.formattedXHeaders = [];
            this.formattedGridData = [];
            this.seriesSelectionData = [];
            this.loadDefaultData();
          }
        } else {
          this.isActiveTab = false;
        }
      });
  }

  subscribeToUnitSystemChanges() {
    this._internalCommonService.unitSystemChanged
      .pipe(skip(1)) // Skip the initial emission
      .subscribe((unitSystem: number) => {
        this.currentUnitSystem = unitSystem;
        this.reloadAxisConfigurationForUnitSystem();
        this.convertChartXAxisData();
        this.refreshDataGrid();
        this.generateChart();
      });
  }


  /**
   * Reload axis configuration when unit system changes to update unit symbols
   */
  private reloadAxisConfigurationForUnitSystem(): void {
    const config = this.chartConfigurations.get(this.selectedChartName);
    if (config) {
      this.loadAxisConfiguration(config.settingsName, config.multipleYAxis)
        .then(() => {
          // Regenerate chart options to apply the new axis titles with updated unit symbols
          this.GetAllChartData(this.selectedChartName);
        })
        .catch(error => {
          // Error reloading axis configuration for unit system change
        });
    }
  }

  /**
   * Convert X-axis data when unit system changes
   */
  private convertChartXAxisData(): void {
    // Do nothing - we don't modify the original data
    // All conversion is handled in the display formatting methods
  }

  private refreshDataGrid() {
    // Force a refresh of the data grid by triggering change detection
    // This ensures that the new unit formatting is applied immediately
    if (this.yseriesDataGridKeyValue && this.yseriesDataGridKeyValue.length > 0) {
      // Trigger change detection for the data grid
      this.cdr.markForCheck();
    }
  }


  updateXAxisSettings() {
    this._internalCommonService.xAxisSettingsData
      .pipe(takeUntil(this.destroy$))
      .subscribe(data => {
      this.defaultXAxisConfiguration.min = data.min
      this.defaultXAxisConfiguration.max = data.max
      this.defaultXAxisConfiguration.interval = data.interval
      this.defaultXAxisConfiguration = data

    })
  }

  updateYAxisSettings() {
    this._internalCommonService.yAxisSettingsData
      .pipe(takeUntil(this.destroy$))
      .subscribe(data => {
      this.defaultYAxisConfiguration.min = data.min
      this.defaultYAxisConfiguration.max = data.max
      this.defaultYAxisConfiguration.interval = data.interval
      this.defaultYAxisConfiguration = data

    })
  }

  updateSecondYAxisSettings() {
    this._internalCommonService.secondYAxisSettingsData
      .pipe(takeUntil(this.destroy$))
      .subscribe(data => {
      this.defaultSecondYAxisConfiguration.min = data.min
      this.defaultSecondYAxisConfiguration.max = data.max
      this.defaultSecondYAxisConfiguration.interval = data.interval
      this.defaultSecondYAxisConfiguration = data
    })
  }

  updateThirdYAxisSettings() {
    this._internalCommonService.thirdYAxisSettingsData
      .pipe(takeUntil(this.destroy$))
      .subscribe(data => {
      this.defaultThirdYAxisConfiguration.min = data.min
      this.defaultThirdYAxisConfiguration.max = data.max
      this.defaultThirdYAxisConfiguration.interval = data.interval
      this.defaultThirdYAxisConfiguration = data
    })
  }

  updateFourthYAxisSettings() {
    this._internalCommonService.fourthYAxisSettingsData
      .pipe(takeUntil(this.destroy$))
      .subscribe(data => {
      this.defaultFourthYAxisConfiguration.min = data.min
      this.defaultFourthYAxisConfiguration.max = data.max
      this.defaultFourthYAxisConfiguration.interval = data.interval
      this.defaultFourthYAxisConfiguration = data
    })
  }

  public getSelectedChartName(): string {
    const selectedChart = this.chartNameArr.find(item => item.value === this.selectedChartName);
    return selectedChart ? selectedChart.name : '';
  }

  GetAllChartData(selectedChart) {
    // Check for well change before loading chart data
    this.checkWellChange();
    
    let decmialForYAxis = this.defaultYAxisConfiguration.decimalPlaces
    let decmialForSecondYAxis = this.defaultSecondYAxisConfiguration.decimalPlaces
    let decmialForThirdYAxis = this.defaultThirdYAxisConfiguration.decimalPlaces
    let decmialForFourthYAxis = this.defaultFourthYAxisConfiguration.decimalPlaces
    const decimalPlaces = this.defaultDecimalPlaces;

    const yAxis: any = {
      type: 'value',
      axisLabel: {
        formatter: function (value) {
          // Specify the number of decimals you want, for example, 2 decimals
          return value.toFixed(decmialForYAxis);
        }
      },
      name: this.axisConfig?.YaxisTitle,
      axisLine: {
        onZero: true,
        lineStyle: {
          color: '#eee',
        }
      },
      offset: 0,
      nameLocation: 'middle',
      nameGap: 87,
      min: this.defaultYAxisConfiguration.min,
      max: this.defaultYAxisConfiguration.max,
      interval: this.defaultYAxisConfiguration.interval = isNaN(this.defaultYAxisConfiguration.interval) ? null : this.defaultYAxisConfiguration.interval,
      splitLine: {
        show: true,
        lineStyle: {
          // color: 'gray',
          // width: 1.0,
          // type: 'dashed'
          color: this.defaultYAxisConfiguration.splitLine.lineStyle.color,
          width: this.defaultYAxisConfiguration.splitLine.lineStyle.width,
          type: this.defaultYAxisConfiguration.splitLine.lineStyle.type,
        },
      },
      minorSplitLine: {
        show: true,
        lineStyle: {
          color: '#2f4d6973',
          width: 1
        }
      },
      minorTick: {
        splitNumber: 1
      },
      splitArea: {
        show: this.defaultYAxisConfiguration.splitArea.show,
        areaStyle: {
          color: this.defaultYAxisConfiguration.splitArea.areaStyle.color
        }
      },
    };
    const yAxis2: any = {
      show: Number.isNaN(this.ChartAxisScale2.defaultMin) ? false : true,
      type: 'value',
      axisLabel: {
        formatter: function (value) {
          // Specify the number of decimals you want, for example, 2 decimals
          return value.toFixed(decmialForSecondYAxis);
        }
      },
      name: this.axisConfig?.Y2axisTitle,
      axisLine: {
        show: true,
        lineStyle: {
          color: '#fff',
        }
      },
      nameLocation: 'middle',
      nameGap: 90,
      offset: 0,
      position: 'right',
      min: this.defaultSecondYAxisConfiguration.min,
      max: this.defaultSecondYAxisConfiguration.max,
      interval: this.defaultSecondYAxisConfiguration.interval = isNaN(this.defaultSecondYAxisConfiguration.interval) ? null : this.defaultSecondYAxisConfiguration.interval,
      splitLine: {
        show: true,
        lineStyle: {
          // color: 'gray',
          // width: 1.0,
          // type: 'dashed'
          color: this.defaultSecondYAxisConfiguration.splitLine.lineStyle.color,
          width: this.defaultSecondYAxisConfiguration.splitLine.lineStyle.width,
          type: this.defaultSecondYAxisConfiguration.splitLine.lineStyle.type,
        },
      },
      minorSplitLine: {
        show: true,
        lineStyle: {
          color: '#2f4d6973',
          width: 1
        }
      },
      minorTick: {
        splitNumber: 1
      },
      splitArea: {
        show: this.defaultSecondYAxisConfiguration.splitArea.show,
        areaStyle: {
          color: this.defaultSecondYAxisConfiguration.splitArea.areaStyle.color
        }
      },

    };
    const yAxis3: any = {
      show: Number.isNaN(this.ChartAxisScale3.defaultMin) ? false : true,
      type: 'value',
      axisLabel: {
        formatter: function (value) {
          // Specify the number of decimals you want, for example, 2 decimals
          return value.toFixed(decmialForThirdYAxis);
        }
      },
      name: this.axisConfig?.Y3axisTitle,
      axisLine: {
        show: true,
        lineStyle: {
          color: '#eee',
        }
      },
      nameLocation: 'middle',
      nameGap: 110,
      position: 'right',
      min: this.defaultThirdYAxisConfiguration.min,
      max: this.defaultThirdYAxisConfiguration.max,
      interval: this.defaultThirdYAxisConfiguration.interval = isNaN(this.defaultThirdYAxisConfiguration.interval) ? null : this.defaultThirdYAxisConfiguration.interval,
      offset: (!Number.isNaN(this.ChartAxisScale2.defaultMin) || !Number.isNaN(this.ChartAxisScale4.defaultMin)) ? 120 : 0,
      splitLine: {
        show: true,
        lineStyle: {
          // color: 'gray',
          // width: 1.0,
          // type: 'dashed'
          color: this.defaultThirdYAxisConfiguration.splitLine.lineStyle.color,
          width: this.defaultThirdYAxisConfiguration.splitLine.lineStyle.width,
          type: this.defaultThirdYAxisConfiguration.splitLine.lineStyle.type,
        },
      },
      minorSplitLine: {
        show: true,
        lineStyle: {
          color: '#ff000',
          width: 1
        }
      },
      minorTick: {
        splitNumber: 1
      },
      splitArea: {
        show: this.defaultThirdYAxisConfiguration.splitArea.show,
        areaStyle: {
          color: this.defaultThirdYAxisConfiguration.splitArea.areaStyle.color
        }
      },
    }
    const yAxis4: any = {
      show: Number.isNaN(this.ChartAxisScale4.defaultMin) ? false : true,
      type: 'value',
      axisLabel: {
        formatter: function (value) {
          return value.toFixed(decmialForFourthYAxis);
        }
      },
      name: this.axisConfig?.Y4axisTitle,
      axisLine: {
        show: true,
        lineStyle: {
          color: '#eee',
        }
      },
      nameLocation: 'middle',
      nameGap: 90,
      position: 'right',
      min: this.defaultFourthYAxisConfiguration.min,
      max: this.defaultFourthYAxisConfiguration.max,
      interval: this.defaultFourthYAxisConfiguration.interval = isNaN(this.defaultFourthYAxisConfiguration.interval) ? null : this.defaultFourthYAxisConfiguration.interval,
      offset: 250,
      splitLine: {
        show: true,
        lineStyle: {
          color: this.defaultFourthYAxisConfiguration.splitLine.lineStyle.color,
          width: this.defaultFourthYAxisConfiguration.splitLine.lineStyle.width,
          type: this.defaultFourthYAxisConfiguration.splitLine.lineStyle.type,
        },
      },
      minorSplitLine: {
        show: true,
        lineStyle: {
          color: '#ff000',
          width: 1
        }
      },
      minorTick: {
        splitNumber: 1
      },
      splitArea: {
        show: this.defaultFourthYAxisConfiguration.splitArea.show,
        areaStyle: {
          color: this.defaultFourthYAxisConfiguration.splitArea.areaStyle.color
        }
      },
    }
    this._allChartOptions = {
      legend: {
        show: false,
        type: 'scroll',
        orient: 'vertical',
        right: "0%",
        top: '0%',
        textStyle: {
          color: '#ffffff',
        },

      },
      label: {
        show: this.seriesPropertiesData.pointLabels,
        position: 'top',
        fontSize: 10,
        color: '#ffffff',
        backgroundColor: 'rgba(40, 40, 40, 0.85)',
        borderRadius: 3,
        padding: [2, 4],
        formatter: (params: any) => {
          return params.data[1]?.toFixed(2) ?? '';
        }
      },
      tooltip: {
        show: true,
        trigger: 'item',
        padding: 0,
        appendToBody: true,
        confine: false,
        formatter: function (params) {
          var seriesName = params.seriesName;
          var dataX = params.data[0].toFixed(decimalPlaces);
          var dataY = params.data[1].toFixed(decmialForYAxis);
          return '<div style="background-color:#363434;color:#ffffff;border:0px;padding:2px 5px">' +
            seriesName + '<br/>' +
            'x : ' + dataX + '<br/>' +
            'y : ' + dataY +
            '</div>';

        }


      },
      animation: false,
      title: {
        text: this.Title,
        show: false,
        left: "center",
        top: "top",
        textStyle: {
          fontSize: 16,
          color: "#fff",
        },
      },
      grid: {

        left: '100px',
        right: this.getRightSpaceForCharts(),
        bottom: '50px',
        top: '10px',
      },
      toolbox: {
        show: false,
        feature: {
          dataZoom: {
            yAxisIndex: 'none'
          },
          restore: {},
          saveAsImage: {},
          dataView: {}
        }
      },
      xAxis: {
        type: 'value',
        axisLabel: {
          formatter: function (value) {
            // Safety check to ensure value is a number before calling toFixed
            if (typeof value === 'number' && !isNaN(value)) {
              return value.toFixed(decimalPlaces);
            }
            return String(value); // Fallback to string conversion
          }
        },
        min: this.defaultXAxisConfiguration.min,
        max: this.selectedChartName === 5 ? this.defaultXAxisConfiguration.max : (typeof this.defaultXAxisConfiguration.max === 'number' ? this.defaultXAxisConfiguration.max + 0.1 : this.defaultXAxisConfiguration.max),

        interval: this.defaultXAxisConfiguration.interval ? this.defaultXAxisConfiguration.interval : null,
        name: this.axisConfig?.XaxisTitle,
        nameTextStyle: {
          color: '#ffffff',
        },
        axisLine: {
          // onZero: false,
          lineStyle: {
            color: '#eee',
          }
        },
        nameLocation: 'middle',
        nameGap: 25,
        splitLine: {
          show: this.defaultXAxisConfiguration.splitLine.show,
          lineStyle: {
            color: this.defaultXAxisConfiguration.splitLine.lineStyle.color,
            width: this.defaultXAxisConfiguration.splitLine.lineStyle.width,
            type: this.defaultXAxisConfiguration.splitLine.lineStyle.type,
          }
        },
        splitArea: {
          show: this.defaultXAxisConfiguration.splitArea.show,
          areaStyle: {
            color: this.defaultXAxisConfiguration.splitArea.areaStyle.color
          }
        }
      },
      yAxis: [yAxis, yAxis2, yAxis3, yAxis4],

      dataZoom: [
        {
          type: 'slider',
          xAxisIndex: 0,
          height: 10,
          bottom: 0,
          start: this.currentZoomStart,
          end: this.currentZoomEnd,
          filterMode: 'none',
          brushSelect: false,
          handleIcon: 'path://M 4 1 L 4 5 L 6 5 L 6 1 L 4 1',
          handleSize: '100%',
          handleStyle: {
            color: '#0fc0db',
            borderColor: '#0fc0db'
          },
          textStyle: {
            color: '#0fc0db'
          },
          fillerColor: 'rgba(15, 192, 219, 0.4)', // The color inside the selection area
          borderColor: '#0fc0db',
          backgroundColor: 'rgba(15, 192, 219, 0.1)',  // Color of the slider background
          dataBackground: {
            lineStyle: {
              opacity: 0,
            },
            areaStyle: {
              opacity: 0,
            },
          },
          emphasis: {
            handleStyle: {
              color: '#0fc0db',
            },
          },
          selectedDataBackground: {
            lineStyle: {
              color: '#0fc0db'  // Selected data line style
            },
            areaStyle: {
              color: 'rgba(15, 192, 219, 0.3)'  // Selected data area style
            }
          },
        },
        {
          type: 'slider',
          yAxisIndex: 0,
          filterMode: 'none',
          width: 10,
          left: 20,
          brushSelect: false,
          handleIcon: 'path://M 4 1 L 4 5 L 6 5 L 6 1 L 4 1',
          handleSize: '100%',
          handleStyle: {
            color: '#0fc0db',
            borderColor: '#0fc0db'
          },
          textStyle: {
            color: '#0fc0db'
          },
          fillerColor: 'rgba(15, 192, 219, 0.4)', // The color inside the selection area
          borderColor: '#0fc0db',
          backgroundColor: 'rgba(15, 192, 219, 0.1)',  // Color of the slider background
          dataBackground: {
            lineStyle: {
              opacity: 0,
            },
            areaStyle: {
              opacity: 0,
            },
          },
          emphasis: {
            handleStyle: {
              color: '#0fc0db',
            },
          },
          selectedDataBackground: {
            lineStyle: {
              color: '#0fc0db'  // Selected data line style
            },
            areaStyle: {
              color: 'rgba(15, 192, 219, 0.3)'  // Selected data area style
            }
          },
        },
        {
          show: (typeof this.defaultSecondYAxisConfiguration.min === 'number' && !isNaN(this.defaultSecondYAxisConfiguration.min)) ? true : false,
          type: 'slider',
          yAxisIndex: 1,
          filterMode: 'none',
          width: 10,
          right: this.secondYAxisDatazoom,
          brushSelect: false,
          handleIcon: 'path://M 4 1 L 4 5 L 6 5 L 6 1 L 4 1',
          handleSize: '100%',
          handleStyle: {
            color: '#0fc0db',
            borderColor: '#0fc0db'
          },
          textStyle: {
            color: '#0fc0db'
          },
          fillerColor: 'rgba(15, 192, 219, 0.4)', // The color inside the selection area
          borderColor: '#0fc0db',
          backgroundColor: 'rgba(15, 192, 219, 0.1)',  // Color of the slider background
          dataBackground: {
            lineStyle: {
              opacity: 0,
            },
            areaStyle: {
              opacity: 0,
            },
          },
          emphasis: {
            handleStyle: {
              color: '#0fc0db',
            },
          },
          selectedDataBackground: {
            lineStyle: {
              color: '#0fc0db'  // Selected data line style
            },
            areaStyle: {
              color: 'rgba(15, 192, 219, 0.3)'  // Selected data area style
            }
          },
        },
        {
          show: (typeof this.defaultThirdYAxisConfiguration.min === 'number' && !isNaN(this.defaultThirdYAxisConfiguration.min)) ? true : false,
          type: 'slider',
          yAxisIndex: 2,
          filterMode: 'none',
          width: 10,
          right: this.thirdYAxisDatazoom,
          brushSelect: false,
          handleIcon: 'path://M 4 1 L 4 5 L 6 5 L 6 1 L 4 1',
          handleSize: '100%',
          handleStyle: {
            color: '#0fc0db',
            borderColor: '#0fc0db'
          },
          textStyle: {
            color: '#0fc0db'
          },
          fillerColor: 'rgba(15, 192, 219, 0.4)', // The color inside the selection area
          borderColor: '#0fc0db',
          backgroundColor: 'rgba(15, 192, 219, 0.1)',  // Color of the slider background
          dataBackground: {
            lineStyle: {
              opacity: 0,
            },
            areaStyle: {
              opacity: 0,
            },
          },
          emphasis: {
            handleStyle: {
              color: '#0fc0db',
            },
          },
          selectedDataBackground: {
            lineStyle: {
              color: '#0fc0db'  // Selected data line style
            },
            areaStyle: {
              color: 'rgba(15, 192, 219, 0.3)'  // Selected data area style
            }
          },
        },
        {
          show: (typeof this.defaultFourthYAxisConfiguration.min === 'number' && !isNaN(this.defaultFourthYAxisConfiguration.min)) ? true : false,
          type: 'slider',
          yAxisIndex: 3,
          filterMode: 'none',
          width: 10,
          right: this.fourthYAxisDatazoom,
          brushSelect: false,
          handleIcon: 'path://M 4 1 L 4 5 L 6 5 L 6 1 L 4 1',
          handleSize: '100%',
          handleStyle: {
            color: '#0fc0db',
            borderColor: '#0fc0db'
          },
          textStyle: {
            color: '#0fc0db'
          },
          fillerColor: 'rgba(15, 192, 219, 0.4)', // The color inside the selection area
          borderColor: '#0fc0db',
          backgroundColor: 'rgba(15, 192, 219, 0.1)',  // Color of the slider background
          dataBackground: {
            lineStyle: {
              opacity: 0,
            },
            areaStyle: {
              opacity: 0,
            },
          },
          emphasis: {
            handleStyle: {
              color: '#0fc0db',
            },
          },
          selectedDataBackground: {
            lineStyle: {
              color: '#0fc0db'  // Selected data line style
            },
            areaStyle: {
              color: 'rgba(15, 192, 219, 0.3)'  // Selected data area style
            }
          },


        },
        {
          type: 'inside',
          xAxisIndex: 0,
          filterMode: 'none',
          backgroundColor: 'transparent'
        },
        {
          type: 'inside',
          yAxisIndex: 0,
          filterMode: 'none',
          backgroundColor: 'transparent'
        },
        {
          type: 'inside',
          yAxisIndex: 1,
          filterMode: 'none',
          backgroundColor: 'transparent'
        },
        {
          type: 'inside',
          yAxisIndex: 2,
          filterMode: 'none',
          backgroundColor: 'transparent'
        },
        {
          type: 'inside',
          yAxisIndex: 3,
          filterMode: 'none',
          backgroundColor: 'transparent'
        },
      ],

      series: this.chartSeriesDataObj

    };

    // Restore saved zoom states for ALL dataZoom entries (X-axis + all Y-axis sliders)
    const savedZoom = this.chartZoomStates[this.selectedChartName];
    if (savedZoom?.allDataZoom && this._allChartOptions.dataZoom) {
      const dataZoomArray = this._allChartOptions.dataZoom as any[];
      savedZoom.allDataZoom.forEach((saved: any, index: number) => {
        if (dataZoomArray[index] && saved) {
          if (saved.start !== undefined) dataZoomArray[index].start = saved.start;
          if (saved.end !== undefined) dataZoomArray[index].end = saved.end;
        }
      });
    }
  }

  isAllNumbers(input: string): boolean {
    return /^\d+$/.test(input);
  }

  getCorrectedSurveysForSolution(solution: any, rawSurveys: any): any {
    let result: any = [];
    rawSurveys.forEach(survey => {
      if (survey.SolutionId !== null && survey.SolutionId === solution.Id) {
        if (survey.CorrectedSurvey !== null && !this.isShortSurvey(survey)) {
          result.push(survey.CorrectedSurvey);
        }
      }
    });
    return result;
  }

  GetValidSolutions(run: any): any {
    return run.Solutions.filter(solution =>
      solution.State !== MxSState.Deleted
    );
  }

  isShortSurvey(rawSurvey: any): boolean {
    const values: (number | null)[] = [rawSurvey.Bx, rawSurvey.By, rawSurvey.Bz, rawSurvey.Gx, rawSurvey.Gy, rawSurvey.Gz];
    return this.isAllNull(values);
  }

  isAllNull(list: (number | null)[]): boolean {
    return list.every(item => item === null);
  }

  private isProcessedSurvey(survey: any, includeShortSurveys: boolean = false): boolean {

    let result: boolean = survey.RawSurvey != null
      && survey.SurveyStatus != MxSSurveyStatus.Error
      && survey.SurveyStatus != MxSSurveyStatus.WaitObs
      && survey.SurveyStatus != MxSSurveyStatus.WaitObsOver5Minutes
      && survey.SurveyStatus != MxSSurveyStatus.WaitObsOver10Minutes
      && survey.SurveyStatus != MxSSurveyStatus.WaitObsOver20Minutes;

    if (!includeShortSurveys) {
      result = result
        && survey.RawSurvey.Depth > 0
        && survey.SurveyStatus != MxSSurveyStatus.New;
    }
    return result;
  }

  changeChart() {
    // Clear series selections when chart type changes
    const chartTypeChanged = this.selectedChartName !== this.previousSelectedchartType;
    if (chartTypeChanged) {
      // Save current toolbar states (point labels, legends, pump status) for previous chart type
      this.chartToolbarStates[this.previousSelectedchartType] = {
        pointLabels: this.seriesPropertiesData.pointLabels,
        showLegends: this.showLegends,
        showPumpStatus: this.showPumpStatus,
        showQC: this.showQC
      };

      // Save current filter state for the previous chart type before resetting
      if (this.isSeriesFilteringEnabled) {
        this.chartFilterStates[this.previousSelectedchartType] = {
          selectedKeys: this.selectedKeys,
          seriesSelectedParentKeys: Object.fromEntries(Array.from(this.seriesSelctedParentKeys.entries()))
        };
      } else {
        delete this.chartFilterStates[this.previousSelectedchartType];
      }
      this.resetFilteringState();
      this.previousSelectedchartType = this.selectedChartName;

      // Restore toolbar states for the new chart type or reset to defaults
      const savedToolbar = this.chartToolbarStates[this.selectedChartName];
      if (savedToolbar) {
        this.seriesPropertiesData.pointLabels = savedToolbar.pointLabels;
        this.showLegends = savedToolbar.showLegends;
        this.showPumpStatus = savedToolbar.showPumpStatus;
        this.showQC = savedToolbar.showQC;
      } else {
        this.seriesPropertiesData.pointLabels = false;
        this.showLegends = true;
        this.showPumpStatus = false;
        this.showQC = false;
      }

      // Restore filter state for the new chart type if it was previously saved
      const savedFilter = this.chartFilterStates[this.selectedChartName];
      if (savedFilter) {
        this.isSeriesFilteringEnabled = true;
        this.selectedKeys = savedFilter.selectedKeys;
        this.seriesSelctedParentKeys = new Map(Object.entries(savedFilter.seriesSelectedParentKeys) as [string, string[]][]);
      }
      
      // Apply saved zoom for this chart type or reset to default
      const zoomState = this.chartZoomStates[this.selectedChartName];
      if (zoomState) {
        this.currentZoomStart = zoomState.start;
        this.currentZoomEnd = zoomState.end;
      } else {
        // Reset zoom to default for new chart type
        this.currentZoomStart = 0;
        this.currentZoomEnd = 100;
      }
    }

    // Update the service property to track current chart
    this._internalCommonService.currentSelectedChart = this.selectedChartName;
    // Emit the chart selection change for horizontal menu to track
    this._internalCommonService.chartSelectionChanged.emit(this.selectedChartName);

    this.generateChart();
    this.userStateManager?.save();
  }

  initializeSeriesSelectedParentKeys(pumpstatus: string): void {
    this.seriesSelctedParentKeys.forEach((value: string[], key: string) => {
      const pumpStatusEntry = `${key}-${pumpstatus}`;
      if (!value.includes(pumpStatusEntry)) {
        value.push(pumpStatusEntry);
      }
    });
  }

  filterBasedOnSelectedSeries(chartsData: any): any {
    // When filtering is not enabled, return all data unfiltered
    if (!this.isSeriesFilteringEnabled || this.selectedKeys === 'all') {
      return chartsData;
    }
    const filteredSeries: any[] = [];
    const filteredXSeriesSet: Set<any> = new Set(); // Use a Set for filteredXSeries to avoid duplicates
    const runKeys = this.selectedKeys.split(',').filter(key => key && key !== '');
    
    const selectedSeriesKeys = new Set<string>();
    if (this.seriesSelctedParentKeys.size > 0) {
      this.initializeSeriesSelectedParentKeys('PumpStatus');
      this.seriesSelctedParentKeys.forEach((value: string[], key: string) => {
        value.forEach(element1 => {
          selectedSeriesKeys.add(element1);
        });
      });
    }
    
    const runsWithSpecificSeries = new Set(this.seriesSelctedParentKeys.keys());
    const fullySelectedRuns = runKeys.filter(runKey => 
      !runsWithSpecificSeries.has(runKey) && 
      runKey !== 'all' && 
      runKey !== 'all-bv' && 
      runKey !== 'all-bh'
    );
    
    chartsData.forEach(element => {
      element.YAxisSeries.forEach((series: any) => {
        const nameParts = series.name.split('-');
        const serialNo = nameParts[0];
        const runNo = nameParts[1];
        const seriesKey = nameParts[nameParts.length - 1];
        
        let isSelected = false;
        
        if (selectedSeriesKeys.size > 0) {
          // Include SerialNumber to distinguish between runs with same RunNumber
          const matchingKey = `${serialNo}-${runNo}-${seriesKey}`;
          isSelected = selectedSeriesKeys.has(matchingKey);
          // Also check legacy format for backward compatibility
          if (!isSelected) {
            const legacyKey = `${runNo}-${seriesKey}`;
            isSelected = selectedSeriesKeys.has(legacyKey);
          }
        }
        if (!isSelected && fullySelectedRuns.includes(runNo)) {
          isSelected = true;
        }
        if (!isSelected && (runKeys.includes('all') || runKeys.includes('all-bv') || runKeys.includes('all-bh'))) {
          if (runKeys.includes('all')) {
            isSelected = true;
          } else if (runKeys.includes('all-bv') && seriesKey.includes('Bv')) {
            isSelected = true;
          } else if (runKeys.includes('all-bh') && seriesKey.includes('Bh')) {
            isSelected = true;
          }
        }
        if (isSelected) {
          filteredSeries.push(series);
          const xEntries = this.getEntry(element.Title, runNo, serialNo, element.XSeriesBasedOnRun);
          if (xEntries) {
            xEntries.forEach(entry => filteredXSeriesSet.add(entry));
          }
        }
      });
    });

    // Convert Set back to an Array for the createChart method
    return this.createChart(chartsData, filteredSeries, Array.from(filteredXSeriesSet));
  }

  private isMatchingSeries(series: any, runno: string, serieKey: string): boolean {
    // For Bh & Bv chart, series.name format is like "BhandBv-0600-IFR1 Bh" or "BhandBv-0600-11478185-IFR1 Bh"
    // We need to check if the series name ends with the serieKey and contains the runno
    const nameParts = series.name.split('-');
    const seriesRunNo = nameParts[1]; 
    const seriesKey = nameParts[nameParts.length - 1];
    
    return seriesKey === serieKey && seriesRunNo === runno;
  }

  private filterByRunKeys(
    chartsData: any[],
    runKeys: string[],
    filteredSeries: any[],
    filteredXSeriesSet: Set<any>
  ): void {
    for (const key of runKeys) {
      for (const element of chartsData) {
        for (const series of element.YAxisSeries) {
          const serialNo = series.name.split('-')[0];
          const runNo = series.name.split('-')[1];
          if (key === 'all' || key === 'all-bv' || key === 'all-bh') {
            const seriesName = series.name.split('-').pop();
            if (key === 'all-bv' && !seriesName.includes('Bv')) {
              continue;
            }
            if (key === 'all-bh' && !seriesName.includes('Bh')) {
              continue;
            }
            
            filteredSeries.push(series);
            
            if (key === 'all') {
              let chart = this.getEntry2(element.Title, 0, element.XSeriesBasedOnRun);
              const combinedArray = Object.values(chart).flat();
              combinedArray.forEach(x => filteredXSeriesSet.add(x));
            } else {
              this.getEntry(element.Title, runNo, serialNo, element.XSeriesBasedOnRun).forEach(entry => {
                filteredXSeriesSet.add(entry);
              });
            }
          } else if (runNo === key) {
            filteredSeries.push(series);
            this.getEntry(element.Title, runNo, serialNo, element.XSeriesBasedOnRun).forEach(entry => {
              filteredXSeriesSet.add(entry);
            });
          }
        }
      }
      
      if (key === 'all') {
        return;
      }
    }
  }

  private createChart(chartsData: any[], filteredSeries: any[], filteredXSeries: any[]): any[] {
    return [{
      Title: chartsData[0].Title,
      YAxisSeries: filteredSeries,
      XAxisSeries: filteredXSeries,
      XSeriesBasedOnRun: chartsData[0].XSeriesBasedOnRun
    }];
  }

  /**
   * Efficient deep copy utility - replaces JSON.parse(JSON.stringify()) for better performance
   */
  private deepCopy(obj: any): any {
    if (obj === null || typeof obj !== 'object') return obj;
    if (obj instanceof Date) return new Date(obj.getTime());
    if (obj instanceof Array) return obj.map(item => this.deepCopy(item));
    if (typeof obj === 'object') {
      const copy = {};
      Object.keys(obj).forEach(key => {
        copy[key] = this.deepCopy(obj[key]);
      });
      return copy;
    }
  }

  /**
   * Configure series item style with pump status support
   */
  private configureSeriesItemStyle(series: any, runNo: string, seriesType: any[], PumpStatusInfo: any, pumpStatusDataMap?: Map<string, (number | null)[]>): void {
   series.itemStyle = { color: series.lineStyle.color };

   if (this.showPumpStatus) {
     for (const prop in PumpStatusInfo) {
       if (PumpStatusInfo[prop] === true) {
         const matchingEntry = seriesType.find(entry => entry.key === runNo);
         if (series.seriesName === prop && matchingEntry) {
           const pumpStatusData = pumpStatusDataMap?.get(runNo);
           
           if (pumpStatusData) {
             const colorArray = matchingEntry.value;
             const defaultColor = series.lineStyle.color;
             // Capture 'this' reference so formatter reads LIVE pointLabels value
             const self = this;
             series.itemStyle = {
               color: (params: any) => {
                 return colorArray[params.dataIndex] || defaultColor;
               }
             };
             series.label = {
               show: true,
               position: 'top',
               fontSize: 14,
               fontWeight: 'bold',
               rich: {
                 pump: {
                   fontSize: 14,
                   fontWeight: 'bold',
                   color: 'inherit'
                 },
                 val: {
                   fontSize: 10,
                   color: '#ffffff',
                   backgroundColor: 'rgba(40, 40, 40, 0.85)',
                   borderRadius: 3,
                   padding: [2, 4]
                 }
               },
               formatter: (params: any) => {
                 const pumpStatus = pumpStatusData[params.dataIndex];
                 const showPointLabels = self.seriesPropertiesData.pointLabels;
                 const dataLabel = params.data[1]?.toFixed(2) ?? '';
                 if (pumpStatus === 1) {
                   return showPointLabels ? `{pump|+}\n{val|${dataLabel}}` : '{pump|+}';
                 } else if (pumpStatus === 2) {
                   return showPointLabels ? `{pump|−}\n{val|${dataLabel}}` : '{pump|−}';
                 }
                 return showPointLabels ? `{val|${dataLabel}}` : '';
               }
             };
           } else {
             series.itemStyle = {
               color: (params: any) => {
                 return matchingEntry.value[params.dataIndex] || series.lineStyle.color;
               }
             };
             // No pump data but pointLabels may still be on
             if (this.seriesPropertiesData.pointLabels) {
               series.label = {
                 show: true,
                 position: 'top',
                 fontSize: 8,
                 formatter: (params: any) => params.data[1]?.toFixed(2) ?? ''
               };
             }
           }
           return;
         }
       }
     }
   }
 }
  private handleYAxisScaleCalculation(series: any, ySeriesData: any[], seriesConfig?: any): void {
    // WPF Logic: if (series.Configuration.ExcludeFromAutoScale && !ShowQC) return;
    // This is the ONLY place where "Auto Scale with QC" is implemented
    if (seriesConfig && seriesConfig.ExcludeFromAutoScale === true && !this.showQC) {
      return; // Skip QC series from Y-axis calculation when showQC is false
    }
    
    const yAxisIndex = series.yAxisIndex;
    
    if (yAxisIndex === 0) {
      this.getYScaleValue(ySeriesData, 0);
    } else if (yAxisIndex >= 1 && yAxisIndex <= 3) {
      this.getYScaleValue(ySeriesData, yAxisIndex);
    }
  }

  // Chart configuration lookup table for O(1) performance
  private readonly chartConfigurations = new Map([
    [0, { configName: 'Azimuth.chart', settingsName: 'Azimuth', multipleYAxis: false }],
    [1, { configName: 'BtDip.chart', settingsName: 'BtDip', multipleYAxis: true }],
    [2, { configName: 'BTotal.chart', settingsName: 'BTotal', multipleYAxis: true }],
    [3, { configName: 'Declination.chart', settingsName: 'Declination', multipleYAxis: true }],
    [4, { configName: 'Dip.chart', settingsName: 'Dip', multipleYAxis: true }],
    [5, { configName: 'GtvsHsg.chart', settingsName: 'GtvsHsg', multipleYAxis: true }],
    [6, { configName: 'Bh&Bv.chart', settingsName: 'BhandBv', multipleYAxis: true }],
    [7, { configName: 'Inclination.chart', settingsName: 'Inclination', multipleYAxis: true }],
    [8, { configName: 'GTotal.chart', settingsName: 'GTotal', multipleYAxis: true }],
    [9, { configName: 'NevUncertainity.chart', settingsName: 'NEVUncertaintiies', multipleYAxis: true }],
    [10, { configName: 'HALUncertainity.chart', settingsName: 'HLAUncertaintiies', multipleYAxis: true }],
    [11, { configName: 'Horizontal&Ellipsoid.chart', settingsName: 'HorizontalEllipseSemiAxes', multipleYAxis: true }],
    [12, { configName: 'Horizontal&Ellipsoid.chart', settingsName: 'HorizontalEllipseSemiAxes', multipleYAxis: true }]
  ]);

  generateChart() {
    // Check for well change before generating chart
    this.checkWellChange();
    
    // CRITICAL FIX: Prevent concurrent chart generation
    // If chart is already being generated, cancel the previous request
    if (this.isGeneratingChart) {
      // Cancel previous chart configuration subscription
      if (this.chartConfigSubscription) {
        this.chartConfigSubscription.unsubscribe();
        this.chartConfigSubscription = undefined;
      }
    }

    this.isGeneratingChart = true;
    this.initializeChartScales();
    this.clearChartData();

    const config = this.chartConfigurations.get(this.selectedChartName);
    if (!config) {
      console.error('Unknown chart type:', this.selectedChartName);
      this.isGeneratingChart = false;
      return;
    }

    // First, load the axis configuration, then proceed with chart configuration
    this.loadAxisConfiguration(config.settingsName, config.multipleYAxis)
      .then(() => this.loadChartConfiguration(config.configName))
      .catch(error => {
        this.isGeneratingChart = false;
      });
  }

  private initializeChartScales(): void {
    this.ChartAxisScale1.defaultMin = NaN;
    this.ChartAxisScale1.defaultMax = NaN;
    this.ChartAxisScale2.defaultMin = NaN;
    this.ChartAxisScale2.defaultMax = NaN;
    this.ChartAxisScale3.defaultMin = NaN;
    this.ChartAxisScale3.defaultMax = NaN;
    this.ChartAxisScale1.actualMin = NaN;
    this.ChartAxisScale1.actualMax = NaN;
    this.ChartAxisScale2.actualMin = NaN;
    this.ChartAxisScale2.actualMax = NaN;
    this.ChartAxisScale3.actualMin = NaN;
    this.ChartAxisScale3.actualMax = NaN;
    this.ChartAxisScale4.actualMin = NaN;
    this.ChartAxisScale4.actualMax = NaN;
    this.ChartAxisScale4.defaultMin = NaN;
    this.ChartAxisScale4.defaultMax = NaN;
  }

  private clearChartData(): void {
    this.legendsNameArr = [];
    this.chartSeriesDataObj = [];
    this.xseriesDataGrid = [];
    this.chartXSeriesData = [];
    this.yseriesDataGrid = [];
    this.yseriesDataGridKeyValue = [];
    this.IgnoredKeys = new Map(); // Clear the Map
    // Clear component-scoped data to prevent stale data
    this.chartXSeriesDataObj = [];
    this.seriesSelectionData = [];
    this.formattedXHeaders = [];
    this.formattedGridData = [];
  }

  private loadAxisConfiguration(chartName: string, multipleYAxis: boolean): Promise<void> {
    return new Promise((resolve, reject) => {
      this.getConfigurationSettings(chartName, 'Y', multipleYAxis, resolve, reject);
    });
  }

  private loadChartConfiguration(chartConfigName: string): void {
    // Cancel previous subscription if exists
    if (this.chartConfigSubscription) {
      this.chartConfigSubscription.unsubscribe();
    }

    this.chartConfigSubscription = this._communicationService.getChartConfiguration(chartConfigName).subscribe({
      next: (data: any) => {
        this.defaultChartConfiguation = data;
        let newConfiguration = this.deepCopy(data);
        
        if (this._internalCommonService.selectedWellDataForInternalUser && this._internalCommonService.selectedWellDataForInternalUser.AllChartData && this._internalCommonService.selectedWellDataForInternalUser.AllChartData.length > 0) {
          let originalChartData = this._internalCommonService.selectedWellDataForInternalUser.AllChartData[this.selectedChartName];
          let chartsData = [_.cloneDeep(originalChartData)];
          chartsData = this.filterBasedOnSelectedSeries(chartsData);
          // Handle async conversion for metric system
          if (this.selectedChartName != 5 && this._internalCommonService.selectedWellDataForInternalUser.UnitSystem == 1) {
            this.defaultDecimalPlaces = 3;
            this.convertFeetToMetric(chartsData).then((convertedChartsData) => {
              this.processChartData(convertedChartsData, newConfiguration);
              this.isGeneratingChart = false; // Reset flag after processing
            }).catch((error) => {
              console.error('Conversion failed, using original data:', error);
              this.processChartData(chartsData, newConfiguration);
              this.isGeneratingChart = false; // Reset flag after processing
            });
          } else {
            this.defaultDecimalPlaces = 2;
            this.processChartData(chartsData, newConfiguration);
            this.isGeneratingChart = false; // Reset flag after processing
          }
        } else {
          this.isGeneratingChart = false; // Reset flag if no data
        }
      },
      error: (error) => {
        this.isGeneratingChart = false; // Reset flag on error
      }
    });
    this.getDataGridData();
  }

  /**
   * Process chart data after conversion (extracted from loadChartConfiguration for reusability)
   */
  private processChartData(chartsData: any, newConfiguration: any): void {
    if (chartsData && chartsData.length > 0) {
      // ✅ CRITICAL FIX: Clear all arrays at the start to prevent duplicates
      this.yseriesDataGridKeyValue = [];
      this.legendsNameArr = [];
      this.chartSeriesDataObj = [];
      
      // Populate chart service with XAxisSeries data FIRST for data grid functionality
      // Build complete X-axis array - with option to show unique or all duplicates
      if (chartsData[0] && chartsData[0].XSeriesBasedOnRun) {
        const allXValues: (number | null)[] = [];
        const chartName = chartsData[0].Title;
        
        // Get the X values for this specific chart
        const chartXSeriesData = chartsData[0].XSeriesBasedOnRun[chartName];
        
        if (chartXSeriesData) {
          // Get all run numbers and sort them to maintain consistent order
          const runNumbers = Object.keys(chartXSeriesData).sort();
          
          // Collect all X values from all runs in run number order to preserve duplicates
          for (const runKey of runNumbers) {
            const runXValues = chartXSeriesData[runKey];
            if (Array.isArray(runXValues)) {
              allXValues.push(...runXValues);
            }
          }
        }
        
        // Keep all X values including duplicates for data grid
        // Each run's data appears at its own position in the unified X-axis
        const finalXValues = allXValues.sort((a, b) => {
          if (a === null || a === undefined) return 1;
          if (b === null || b === undefined) return -1;
          return a - b;
        });
        
        // Store in component scope first (this is what grid will use to prevent race conditions)
        this.chartXSeriesDataObj = finalXValues;
        // Also update service for backward compatibility with other code
        this._chartservice.chartXSeriesDataObj = finalXValues;
      }

      // Store series selection data from the selected well object (not from global service)
      // This ensures series selection shows correct run numbers for this well
      // CRITICAL: Only populate if the current well actually has chart data (AllChartData exists and has data)
      const hasChartData = this._internalCommonService.selectedWellDataForInternalUser?.AllChartData && 
                           this._internalCommonService.selectedWellDataForInternalUser.AllChartData.length > 0;
      
      if (hasChartData && 
          this._internalCommonService.selectedWellDataForInternalUser?.AllSeriesSelectionData && 
          this._internalCommonService.selectedWellDataForInternalUser.AllSeriesSelectionData.length > 0) {
        this.seriesSelectionData = [...this._internalCommonService.selectedWellDataForInternalUser.AllSeriesSelectionData];
      } else {
        // Do NOT fallback to service data - this can cause stale data from previous wells
        // Keep seriesSelectionData empty if this well has no chart data
        this.seriesSelectionData = [];
      }

      chartsData.forEach(element => {
        if (element && element.YAxisSeries) {
          // STEP 1: Count duplicates for each series name (before processing)
          const seriesNameCount = new Map<string, number>();
          element.YAxisSeries.forEach(ySeries => {
            let yseriesName = ySeries.name.split('-').pop();
            seriesNameCount.set(yseriesName, (seriesNameCount.get(yseriesName) || 0) + 1);
            
          });

          // Track which color to use for each duplicate series
          const seriesColorIndex = new Map<string, number>();

          let seriesType = [];
          const ySeriesWithPumpStatus = element.YAxisSeries.filter(element => element.name.includes('PumpStatus'));
          let PumpStatuRunno;
          this.colorsArrays = [];
          const pumpStatusDataMap = new Map<string, (number | null)[]>();
          for (let i = 0; i < ySeriesWithPumpStatus.length; i++) {
            PumpStatuRunno = ySeriesWithPumpStatus[i].name.split('-')[1];
            const colorsArray = this.generateColorsArrayByKey(ySeriesWithPumpStatus[i].data, PumpStatuRunno);
            if (colorsArray != null)
              this.colorsArrays.push(colorsArray);
            pumpStatusDataMap.set(PumpStatuRunno, ySeriesWithPumpStatus[i].data);
          }
          element.YAxisSeries.forEach(ySeries => {
            let inputString = ySeries.name;
            let yseriesName = inputString.split('-').pop();
            let i = this.defaultChartConfiguation.findIndex(c => c.name == yseriesName);
            if (i >= 0) {
              newConfiguration[i].data = [];
              let runNo = inputString.split('-')[1];
              const serialNo = inputString.split('-')[0];
              newConfiguration[i].name = ySeries.name.replace(/_/g, '-');
              const matchedRun = this._internalCommonService.selectedWellDataForInternalUser.Runs.find((run: Run) => run.RunNumber === runNo && run.SerialNumber === serialNo);

              // Handle RandomColorBrushWhenDuplicated for series like Solution Gt
              const seriesConfig = this.defaultChartConfiguation[i];
              const hasDuplicates = seriesNameCount.get(yseriesName) > 1;
              
              if (seriesConfig.RandomColorBrushWhenDuplicated && hasDuplicates) {
                // Get the current index for this series name
                const currentColorIndex = seriesColorIndex.get(yseriesName) || 0;
                
                // Assign color from the default color palette
                const colorIndex = currentColorIndex % this.defaultColorPalette.length;
                newConfiguration[i].lineStyle.color = this.defaultColorPalette[colorIndex];
                newConfiguration[i].itemStyle = { color: this.defaultColorPalette[colorIndex] };
                
                // Increment color index for next duplicate of this series
                seriesColorIndex.set(yseriesName, currentColorIndex + 1);
              } else if (!seriesConfig.RandomColorBrushWhenDuplicated || !hasDuplicates) {
                // Use the default color from configuration for single occurrences or non-random series
                newConfiguration[i].itemStyle = { color: seriesConfig.lineStyle.color };
              }

              this.setupGroupName(newConfiguration[i]);
              
              let results = this.setSeriesVisibility(newConfiguration[i], matchedRun, yseriesName);
              
              // RESTORE ORIGINAL LOGIC - Don't modify legend or visibility
              if (newConfiguration[i].Hidden == false || this.isSeriesFilteringEnabled) {
                const legendName = ySeries.name.replace(/_/g, '-');
                
                // Check if this legend already exists to prevent duplicates
                const existingLegendIndex = this.legendsNameArr.findIndex(l => l.name === legendName);
                
                const legendEntry = { 
                  name: legendName, 
                  seriesName: newConfiguration[i].seriesName, 
                  color: newConfiguration[i].lineStyle.color, 
                  width: newConfiguration[i].lineStyle.width, 
                  lineStyleType: newConfiguration[i].lineStyle.type, 
                  type: newConfiguration[i].type, 
                  symbol: newConfiguration[i].symbol, 
                  symbolSize: newConfiguration[i].symbolSize, 
                  showSymbol: newConfiguration[i].showSymbol
                };
                
                if (existingLegendIndex === -1) {
                  // Legend doesn't exist, add it
                  this.legendsNameArr.push(legendEntry);
                } else {
                  // Legend exists, update it (important for color changes from RandomColorBrushWhenDuplicated)
                  this.legendsNameArr[existingLegendIndex] = legendEntry;
                }
                
                let runNo = inputString.split('-')[1];
                if (this.showPumpStatus == true) {
                  const colres = this.getColorsArrayForRun(runNo);
                  let exists = seriesType.some(item => item.key === runNo && item.value === colres);
                  if (!exists && colres != null) {
                    seriesType.push({ key: runNo, value: colres });
                  }
                }

                const series = newConfiguration[i];
                const xValuesForRun = this.getEntry(element.Title, runNo, serialNo, element.XSeriesBasedOnRun);
                
                let processedYData = ySeries.data;
                
                const currentUnitSystem = this._internalCommonService.selectedWellDataForInternalUser?.UnitSystem ?? 0;
                if (Number(currentUnitSystem) === 1 && this.isTemperatureSeries(ySeries.name)) {
                  processedYData = ySeries.data.map(val => this.fahrenheitToCelsius(val));
                }
                

                const result: (number | null)[][] = mergeArrays(xValuesForRun, processedYData);
                
                // FIX: For Gt vs Hsg chart, when all X values (Hsg) are identical,
                // QC and Nom reference lines collapse to zero-length and become invisible.
                // WPF draws these as horizontal lines spanning the full X-axis (0-360).
                // Replicate that by adding endpoint data at X-axis boundaries.
                // Only apply to reference line series (Nom Gt, QC), NOT data series (Solution Gt).
                if (this.selectedChartName === 5 && result.length > 0) {
                  const isReferenceLine = yseriesName === 'Nom Gt' || yseriesName.includes('QC');
                  if (isReferenceLine) {
                    const uniqueX = new Set(result.map(p => p[0]));
                    if (uniqueX.size === 1) {
                      const yVal = result[0][1];
                      const xMin = Number(this.defaultXAxisConfiguration.min) || 0;
                      const xMax = Number(this.defaultXAxisConfiguration.max) || 360;
                      const xPoint = Number(result[0][0]);
                      if (xPoint !== xMin) result.unshift([xMin, yVal]);
                      if (xPoint !== xMax) result.push([xMax, yVal]);
                    }
                  }
                }

                this.results = [];
                this.results.push(result);
                series.data.push(...result);
                
                // Map Y values to their corresponding X values in the unified X-axis array
                const mappedYValues = this.mapYValuesToUnifiedXAxis(
                  xValuesForRun,
                  processedYData,
                  this.chartXSeriesDataObj // Use component-scoped data
                );

                // Add series to data grid - each run's series is separate
                // ySeries.name includes run number (e.g., "0100-Solution_Gt"), so each is unique
                this.yseriesDataGridKeyValue.push({ key: ySeries.name, value: mappedYValues });

                // Configure series item style with pump status support
                this.configureSeriesItemStyle(series, runNo, seriesType, PumpStatusInfo, pumpStatusDataMap);

                // Y-axis scale calculation - ORIGINAL LOGIC, just call it
                // The QC filtering will happen inside handleYAxisScaleCalculation
                this.handleYAxisScaleCalculation(series, processedYData, newConfiguration[i]);
                
                // Add series to chartSeriesDataObj for rendering - ORIGINAL LOGIC (unchanged)
                if (this.chartSeriesDataObj) {
                  this.chartSeriesDataObj.push({ ...series });
                  const seriesName = ySeries.name.replace(/_/g, '-');
                  const customProps = this.customSeriesProperties.get(seriesName);
                  if (customProps) {
                    const lastIndex = this.chartSeriesDataObj.length - 1;
                    this.chartSeriesDataObj[lastIndex].lineStyle = {
                      ...this.chartSeriesDataObj[lastIndex].lineStyle,
                      color: customProps.lineColor,
                      type: customProps.lineStyle,
                      width: customProps.lineWeight
                    };
                    this.chartSeriesDataObj[lastIndex].itemStyle = {
                      ...this.chartSeriesDataObj[lastIndex].itemStyle,
                      color: customProps.lineColor
                    };
                    this.chartSeriesDataObj[lastIndex].symbol = this.getEchartsSymbol(customProps.markerShape);
                    this.chartSeriesDataObj[lastIndex].symbolSize = customProps.markerSize;
                    if (customProps.pointLabels) {
                      this.chartSeriesDataObj[lastIndex].label = {
                        show: true,
                        position: 'top',
                        distance: 4,
                        fontSize: 8,
                        formatter: (params: any) => {
                          return params.data[1]?.toFixed(2) || '';
                        },
                        backgroundColor: 'rgba(40, 40, 40, 0.8)',
                        borderRadius: 3,
                        padding: [2, 4],
                        color: '#ffffff',
                        borderColor: 'rgba(255, 255, 255, 0.2)',
                        borderWidth: 1,
                        overflow: 'break'
                      };
                      this.chartSeriesDataObj[lastIndex].labelLayout = {
                        hideOverlap: true
                      };
                    }
                    const legendIndex = this.legendsNameArr.findIndex(l => l.name === seriesName);
                    if (legendIndex !== -1) {
                      this.legendsNameArr[legendIndex].color = customProps.lineColor;
                      this.legendsNameArr[legendIndex].width = customProps.lineWeight;
                      this.legendsNameArr[legendIndex].lineStyleType = customProps.lineStyle;
                      this.legendsNameArr[legendIndex].symbol = this.getEchartsSymbol(customProps.markerShape);
                      this.legendsNameArr[legendIndex].symbolSize = customProps.markerSize;
                    }
                  }
                }
              }
              else {
                this.addIgnoredKey(runNo, yseriesName);
              }
            }
          });
        }
      });
      chartsData.forEach(element => {
        if (element && element.XAxisSeries)
          element.XAxisSeries.forEach(xseries => {
            this.xseriesDataGrid.push(xseries);
          });
      });
    }

    if (chartsData[0]) {
      this.calculateYAxisScaleValues(chartsData[0]);
    }


    // Check if filtering is actually enabled and has selections to preserve
    const hasActiveSelections = this.isSeriesFilteringEnabled || this.seriesSelctedParentKeys.size > 0;
    this.generateSeriesTreeViewData(false, hasActiveSelections);

    // Only reset filtering state if no selections were preserved
    if (!hasActiveSelections) {
      this.isSeriesFilteringEnabled = false;
      this.selectedKeys = 'all';
    }

    this.GetAllChartData(this.selectedChartName);
    if (this.selectedChartName === 6) {
      this.sortBhBvLegends();
    }
    this.preFormatGridData();

    // Restore azimuth range (-180/180 or 0/360) after chart regeneration
    // Prevents reverting to default 360° when pump status or series selection changes
    // Save and restore filtering state since drawChart resets it
    if (this.selectedChartName === 0 && this.selectedAzimuthType !== 0) {
      const savedFilteringEnabled = this.isSeriesFilteringEnabled;
      const savedSelectedKeys = this.selectedKeys;
      const savedSeriesSelectedParentKeys = new Map(this.seriesSelctedParentKeys);
      this.adjustChart(this.selectedAzimuthType);
      this.isSeriesFilteringEnabled = savedFilteringEnabled;
      this.selectedKeys = savedSelectedKeys;
      this.seriesSelctedParentKeys = savedSeriesSelectedParentKeys;
    }
  }

  private sortBhBvLegends(): void {
    if (!this.legendsNameArr || this.legendsNameArr.length === 0) {
      return;
    }
    const originalIndices = new Map<string, number>();
    this.legendsNameArr.forEach((item, index) => {
      originalIndices.set(item.name, index);
    });
    const seriesTypeOrder = new Map<string, number>();
    let orderIndex = 0;
    
    this.legendsNameArr.forEach(item => {
      const name = item.name || '';
      const parts = name.split('-');
      const last = parts[parts.length - 1] || '';
      const lastSpace = last.lastIndexOf(' ');
      const seriesType = lastSpace >= 0 ? last.substring(0, lastSpace) : last;
      
      if (!seriesTypeOrder.has(seriesType)) {
        seriesTypeOrder.set(seriesType, orderIndex++);
      }
    });

    const sortFunction = (a: any, b: any) => {
      const aName = a.name || '';
      const bName = b.name || '';
      const aParts = aName.split('-');
      const bParts = bName.split('-');
      const aLast = aParts[aParts.length - 1] || '';
      const bLast = bParts[bParts.length - 1] || '';
      const aLastSpace = aLast.lastIndexOf(' ');
      const bLastSpace = bLast.lastIndexOf(' ');
      const aSeriesType = aLastSpace >= 0 ? aLast.substring(0, aLastSpace) : aLast;
      const bSeriesType = bLastSpace >= 0 ? bLast.substring(0, bLastSpace) : bLast;
      const aBvBh = aLastSpace >= 0 ? aLast.substring(aLastSpace + 1) : '';
      const bBvBh = bLastSpace >= 0 ? bLast.substring(bLastSpace + 1) : '';
      if (aSeriesType !== bSeriesType) {
        const aOrder = seriesTypeOrder.get(aSeriesType) ?? 999;
        const bOrder = seriesTypeOrder.get(bSeriesType) ?? 999;
        return aOrder - bOrder;
      }
      
      if (aBvBh !== bBvBh) {
        return aBvBh === 'Bv' ? -1 : 1;
      }
      const aOriginalIndex = originalIndices.get(aName) ?? 999;
      const bOriginalIndex = originalIndices.get(bName) ?? 999;
      return aOriginalIndex - bOriginalIndex;
    };
    this.legendsNameArr.sort(sortFunction);
    if (this.chartSeriesDataObj && this.chartSeriesDataObj.length > 0) {
      this.chartSeriesDataObj.sort(sortFunction);
    }
}

  /**
   * Pre-format all grid data once to eliminate function calls during scroll.
   * This is critical for performance with large column counts.
   */
  private preFormatGridData(): void {
    // Format X-axis headers once using component-scoped data
    // This prevents showing wrong well's data during multi-well loading or SignalR updates
    this.formattedXHeaders = (this.chartXSeriesDataObj || []).map(xValue =>
      this.formatValueForDisplay(xValue, true)
    );

    this.totalColumns = this.formattedXHeaders.length;
    
    // Format all Y values once
    this.formattedGridData = this.yseriesDataGridKeyValue.map(item => {
      const values: string[] = [];
      const nullFlags: boolean[] = [];

      item.value.forEach(val => {
        const isNull = val === null || val === undefined || (typeof val === 'number' && isNaN(val));
        nullFlags.push(isNull);
        values.push(isNull ? '-' : this.formatValueForDisplay(val, false));
      });

      return {
        key: item.key.replace(/_/g, '-'),
        values: values,
        nullFlags: nullFlags
      };
    });
    
    // Initialize visible columns (first 100)
    this.currentColumnStart = 0;
    this.updateVisibleColumns();
  }

  /**
   * Update visible columns based on scroll position
   */
  private updateVisibleColumns(): void {
    const endIdx = Math.min(this.currentColumnStart + this.columnBufferSize, this.totalColumns);

    // Slice visible X headers
    this.visibleXHeaders = this.formattedXHeaders.slice(this.currentColumnStart, endIdx);

    // Slice visible grid data
    this.visibleGridData = this.formattedGridData.map(item => ({
      key: item.key,
      values: item.values.slice(this.currentColumnStart, endIdx),
      nullFlags: item.nullFlags.slice(this.currentColumnStart, endIdx)
    }));
  }

  /**
   * Scroll to a specific column index
   */
  scrollToColumn(columnIndex: number): void {
    // Skip if all columns fit in buffer (no virtual scrolling needed)
    if (this.totalColumns <= this.columnBufferSize) {
      return;
    }

    const safeIndex = Math.max(0, Math.min(columnIndex, this.totalColumns - this.columnBufferSize));

    if (safeIndex !== this.currentColumnStart) {
      this.currentColumnStart = safeIndex;
      this.updateVisibleColumns();
      this.cdr.detectChanges();
    }
  }

  // TrackBy functions for performance
  trackByIndex(index: number): number {
    return index;
  }

  trackByKey(index: number, item: any): string {
    return item.key;
  }

  CheckNanData(ySeries: number[]): boolean {
    const seriesNotNaNCollection = ySeries.filter(item => !isNaN(item));
    if (seriesNotNaNCollection.length === 0) {
      return false;
    }
    return true;
  }
  addIgnoredKey(runNumber: string, seriesName: string) {
    if (!this.IgnoredKeys.has(runNumber)) {
      this.IgnoredKeys.set(runNumber, new Set());
    }
    
    const runIgnoredKeys = this.IgnoredKeys.get(runNumber);
    if (runIgnoredKeys && !runIgnoredKeys.has(seriesName)) {
      runIgnoredKeys.add(seriesName);
    }
  }

  // Helper method to check if a key should be ignored
  isKeyIgnored(runNumber: string, seriesName: string): boolean {
    const runIgnoredKeys = this.IgnoredKeys.get(runNumber);
    return runIgnoredKeys ? runIgnoredKeys.has(seriesName) : false;
  }


  public getEntry(chartName: string, runNumber: any, serialNumber: any, xseriesforparticularrun: any): (number | null)[] | undefined {
    const chart = xseriesforparticularrun[chartName];
    if (chart) {
      // Use composite key: RunNumber-SerialNumber
      const runKey = `${runNumber}-${serialNumber}`;
      const xValues = chart[runKey];
      return xValues;
    }
    return undefined;
  }

  public getEntry2(chartName: string, runNumber: number, xseriesforparticularrun: any): number | null | undefined | any {
    const chart = xseriesforparticularrun[chartName];

    if (runNumber == 0) {
      return chart;
    }
    if (!chart) {
      return undefined; // If the chart doesn't exist, return undefined
    }

    const keys = Object.keys(chart).map(Number); // Convert keys to numbers for comparison
    const index = keys.indexOf(runNumber);

    if (index > 0) {
      let totalLength = 0;
      for (let i = 0; i < index; i++) {
        const key = keys[i];
        totalLength += chart[key].length;
      }
      return totalLength;
    } else if (index === 0) {
      return null;
    } else {
      return undefined;
    }
  }



  generateColorsArray(originalArray: (number | null)[]): (string | null)[] {
    return originalArray.map(item => {
      if (item === 2) {
        return 'red';
      } else if (item === 1) {
        return 'blue';
      }
      else {
        return null;
      }
    });
  }
  private GiveMeNulls(count: number): Array<number | null> {

    const data: Array<number | null> = [];
    for (let i = 0; i < count; i++) {
      data.push(null);
    }
    return data;
  }

  /**
   * Maps Y values to their corresponding positions in the unified X-axis array.
   * For each X value in the unified array, finds the matching X value in the run's X values
   * and returns the corresponding Y value, or null if no match is found.
   * 
   * @param runXValues - X values for the specific run
   * @param runYValues - Y values for the specific run
   * @param unifiedXValues - Unified sorted X values across all runs
   * @returns Array of Y values mapped to unified X-axis positions, with nulls for missing data
   */
  private mapYValuesToUnifiedXAxis(
    runXValues: (number | null)[] | undefined,
    runYValues: (number | null)[],
    unifiedXValues: (number | null)[]
  ): (number | null)[] {
    if (!runXValues || !runYValues || !unifiedXValues) {
      return [];
    }

    // Since both runXValues and unifiedXValues can have duplicates,
    // we need to match them one-to-one
    const result: (number | null)[] = [];
    
    // Create a working copy of run data to track which values we've used
    const runDataPairs: Array<{ x: number | null, y: number | null, used: boolean }> = [];
    for (let i = 0; i < Math.min(runXValues.length, runYValues.length); i++) {
      runDataPairs.push({
        x: runXValues[i],
        y: runYValues[i],
        used: false
      });
    }
    
    // For each unified X value (including duplicates), find a matching unused run value
    unifiedXValues.forEach(xValue => {
      if (xValue === null || xValue === undefined) {
        result.push(null);
        return;
      }
      
      // Find first unused matching X value
      const matchIndex = runDataPairs.findIndex(pair => 
        !pair.used && pair.x === xValue
      );
      
      if (matchIndex !== -1) {
        result.push(runDataPairs[matchIndex].y);
        runDataPairs[matchIndex].used = true; // Mark as used so we don't reuse it
      } else {
        result.push(null);
      }
    });
    
    return result;
  }

  getColorsArrayForRun(runNo: number): (string | null)[] | null {
    for (const colorsArray of this.colorsArrays) {
      if (colorsArray[runNo]) {
        return colorsArray[runNo];
      }
    }
    return null;
  }

  isNaN(value: any): boolean {
    return isNaN(value);
  }

  generateColorsArrayByKey(originalArray: (number | null)[], key: string): { [key: number]: (string | null)[] } {
    const colorsArray: (string | null)[] = this.generateColorsArray(originalArray);
    if (!colorsArray.every(element => element === null))
      return { [key]: colorsArray };
    else {
      return null;
    }
  }

  generateColorsArrays(originalArrays: (number | null)[][]): { [key: string]: (string | null)[] } {
    const colorsArrays: { [key: string]: (string | null)[] } = {};
    for (let i = 0; i < originalArrays.length; i++) {
      const colorsArray = this.generateColorsArray(originalArrays[i]);
      colorsArrays[i + 1] = colorsArray; // Assuming run numbers start from 1
    }
    return colorsArrays;
  }
  getConfigurationSettings(chartName: string, chartType: string, multipleYAxis: boolean, resolve?: () => void, reject?: (error: any) => void) {

    this._communicationService.getDefaultTemplate()
      .pipe(takeUntil(this.destroy$))
      .subscribe({

      next: (configurations: any) => {
        configurations.forEach(element => {
          if (element.ChartType == chartName && chartType == element.AxisType) {
            this.axisConfig = new AxisConfigurations();
            this.axisConfig.YaxisTitle = element?.DefaultYAxis.AxisTitle + this.getYAxisUnitSymbol(element.DefaultYAxis.UnitSymbol);
            this.axisConfig.Ymin = element?.DefaultYAxis.Min;
            this.axisConfig.Ymax = element?.DefaultYAxis.Max;
            this.axisConfig.XMin = element?.XAxis?.Min;
            this.axisConfig.XMax = element?.XAxis?.Max;
            this.axisConfig.YunitLabel = element?.DefaultYAxis?.UnitLabel;
            this.axisConfig.YDecimal = element?.DefaultYAxis?.Decimals;
            this.axisConfig.XaxisTitle = element?.XAxis?.AxisTitle + this.getXAxisUnitSymbol(element.XAxis.UnitSymbol);
            this.axisConfig.XunitSymbol = element?.XAxis.UnitLabel;
            this.axisConfig.Y2axisTitle = element?.Y2Axis ? (element.Y2Axis.AxisTitle || '') + this.getYAxisUnitSymbol(element.Y2Axis.UnitSymbol || '') : '';
            this.axisConfig.Y2min = element?.Y2Axis?.Min;
            this.axisConfig.Y2max = element?.Y2Axis?.Max;
            this.axisConfig.Y2unitLabel = element?.Y2Axis?.UnitLabel;
            this.axisConfig.Y2Decimal = element?.Y2Axis?.Decimals;
            this.axisConfig.Y3axisTitle = element?.Y3Axis ? (element.Y3Axis.AxisTitle || '') + this.getYAxisUnitSymbol(element.Y3Axis.UnitSymbol || '') : '';
            this.axisConfig.Y3min = element?.Y3Axis?.Min;
            this.axisConfig.Y3max = element?.Y3Axis?.Max;
            this.axisConfig.Y3unitLabel = element?.Y3Axis?.UnitLabel;
            this.axisConfig.Y3Decimal = element?.Y3Axis?.Decimals;
            this.axisConfig.Y4axisTitle = element?.Y4Axis ? (element.Y4Axis.AxisTitle || '') + this.getYAxisUnitSymbol(element.Y4Axis.UnitSymbol || '') : '';
            this.axisConfig.Y4min = element?.Y4Axis?.Min;
            this.axisConfig.Y4max = element?.Y4Axis?.Max;
            this.axisConfig.Y4Decimal = element?.Y4Axis?.Decimals;
          }
        });
        // Call resolve after axis configuration is loaded
        if (resolve) resolve();
      },
      error: (error) => {
        if (reject) reject(error);
      }
    });
  }


  private calculateScale(axisMin: number, axisMax: number, defaultValue: number, calculationValue: number,
    plus: number, axisRawPhase: number, useFixedBoundaryValue: boolean): number {
    let offset: number = (axisMax - axisMin) / 4;

    if (axisMax === axisMin) {
      offset = axisMax === 0.0 ? 100 : Math.abs(axisMax / 2);
    }

    const calcValue: number = calculationValue + offset * plus;
    let value: number;

    if (useFixedBoundaryValue) {
      value = isNaN(defaultValue) ? calcValue : defaultValue;
    } else {
      value = this.valueOutOfRange(calcValue, defaultValue, plus) ? calcValue : defaultValue;
    }
    let result = value / axisRawPhase;
    return value / axisRawPhase;
  }

  private valueOutOfRange(calcValue: number, defaultValue: number, plus: number): boolean {
    if (plus > 0) {
      return isNaN(defaultValue) || defaultValue > calcValue;
    } else {
      return isNaN(defaultValue) || defaultValue < calcValue;
    }
  }



  private getYScaleValue(values: number[], axis: number) {
    const filteredValues = values.filter(value => value !== null && !isNaN(value));
    if (axis == 0) {
      let minValue = Math.min(...filteredValues);
      let maxValue = Math.max(...filteredValues);
      if (isNaN(this.ChartAxisScale1.actualMin) || this.ChartAxisScale1.actualMin > minValue) {
        this.ChartAxisScale1.actualMin = minValue;
        this.ChartAxisScale1.defaultMin = minValue;
      }
      if (isNaN(this.ChartAxisScale1.actualMax) || this.ChartAxisScale1.actualMax < maxValue) {
        this.ChartAxisScale1.actualMax = maxValue;
        this.ChartAxisScale1.defaultMax = maxValue;
      }
    }
    else if (axis == 1) {

      let minValue = Math.min(...filteredValues);
      let maxValue = Math.max(...filteredValues);
      if (isNaN(this.ChartAxisScale2.actualMin) || this.ChartAxisScale2.actualMin > minValue) {
        this.ChartAxisScale2.actualMin = minValue;
        this.ChartAxisScale2.defaultMin = minValue;
      }
      if (isNaN(this.ChartAxisScale2.actualMax) || this.ChartAxisScale2.actualMax < maxValue) {
        this.ChartAxisScale2.actualMax = maxValue;
        this.ChartAxisScale2.defaultMax = maxValue;
      }
    }
    else if (axis == 2) {
      let minValue = Math.min(...filteredValues);
      let maxValue = Math.max(...filteredValues);
      if (isNaN(this.ChartAxisScale3.actualMin) || this.ChartAxisScale3.actualMin > minValue) {
        this.ChartAxisScale3.actualMin = minValue;
        this.ChartAxisScale3.defaultMin = minValue;
      }
      if (isNaN(this.ChartAxisScale3.actualMax) || this.ChartAxisScale3.actualMax < maxValue) {
        this.ChartAxisScale3.actualMax = maxValue;
        this.ChartAxisScale3.defaultMax = maxValue;
      }
    }
    else if (axis == 3) {
      let minValue = Math.min(...filteredValues);
      let maxValue = Math.max(...filteredValues);
      if (isNaN(this.ChartAxisScale4.actualMin) || this.ChartAxisScale4.actualMin > minValue) {
        this.ChartAxisScale4.actualMin = minValue;
        this.ChartAxisScale4.defaultMin = minValue;
      }
      if (isNaN(this.ChartAxisScale4.actualMax) || this.ChartAxisScale4.actualMax < maxValue) {
        this.ChartAxisScale4.actualMax = maxValue;
        this.ChartAxisScale4.defaultMax = maxValue;
      }
    }
  }

  private calculateYAxisScaleValues(chartsxseriesData: any) {
    this.ChartAxisScale1.defaultMin = parseFloat(this.calculateMin(this.ChartAxisScale1.actualMin, this.ChartAxisScale1.actualMax, this.axisConfig?.Ymin, 1, false).toFixed(5));
    this.ChartAxisScale1.defaultMax = parseFloat(this.calculateMax(this.ChartAxisScale1.actualMin, this.ChartAxisScale1.actualMax, this.axisConfig?.Ymax, 1, false).toFixed(5));

    this.ChartAxisScale2.defaultMin = parseFloat(this.calculateMin(this.ChartAxisScale2.actualMin, this.ChartAxisScale2.actualMax, this.axisConfig?.Y2min, 1, false).toFixed(2));
    this.ChartAxisScale2.defaultMax = parseFloat(this.calculateMax(this.ChartAxisScale2.actualMin, this.ChartAxisScale2.actualMax, this.axisConfig?.Y2max, 1, false).toFixed(2));

    this.ChartAxisScale3.defaultMin = parseFloat(this.calculateMin(this.ChartAxisScale3.actualMin, this.ChartAxisScale3.actualMax, this.axisConfig?.Y3min, 1, false).toFixed(2));
    this.ChartAxisScale3.defaultMax = parseFloat(this.calculateMax(this.ChartAxisScale3.actualMin, this.ChartAxisScale3.actualMax, this.axisConfig?.Y3max, 1, false).toFixed(2));

    this.ChartAxisScale4.defaultMin = parseFloat(this.calculateMin(this.ChartAxisScale4.actualMin, this.ChartAxisScale4.actualMax, this.axisConfig?.Y4min, 1, false).toFixed(2));
    this.ChartAxisScale4.defaultMax = parseFloat(this.calculateMax(this.ChartAxisScale4.actualMin, this.ChartAxisScale4.actualMax, this.axisConfig?.Y4max, 1, false).toFixed(2));
    this.defaultYAxisConfiguration = new DefaultYAxisConfiguration();
    this.defaultSecondYAxisConfiguration = new DefaultSecondYAxisConfiguration();
    this.defaultThirdYAxisConfiguration = new DefaultThirdYAxisConfiguration();
    this.defaultFourthYAxisConfiguration = new DefaultFourthYAxisConfiguration();
    this.defaultXAxisConfiguration = new DefaultXAxisConfiguration();
    // Special handling for Gt vs Hsg chart (chart type 5) - always use config range
    let minValue: number;
    let maxValue: number;

    if (this.selectedChartName === 5) { // Gt vs Hsg chart
      minValue = Number(this.axisConfig?.XMin);
      maxValue = Number(this.axisConfig?.XMax);
      this.defaultXAxisConfiguration.interval = 90; // Hsg axis: 0, 90, 180, 270, 360
    } else {
      minValue = Math.min(...chartsxseriesData.XAxisSeries);
      maxValue = Math.max(...chartsxseriesData.XAxisSeries);
    } this.defaultXAxisConfiguration.min = minValue;
    this.defaultXAxisConfiguration.max = maxValue;

    this.defaultYAxisConfiguration.min = this.ChartAxisScale1.defaultMin;
    this.defaultYAxisConfiguration.max = this.ChartAxisScale1.defaultMax;

    this.defaultSecondYAxisConfiguration.min = this.ChartAxisScale2.defaultMin;
    this.defaultSecondYAxisConfiguration.max = this.ChartAxisScale2.defaultMax;


    this.defaultThirdYAxisConfiguration.min = this.ChartAxisScale3.defaultMin;
    this.defaultThirdYAxisConfiguration.max = this.ChartAxisScale3.defaultMax;

    this.defaultFourthYAxisConfiguration.min = this.ChartAxisScale4.defaultMin;
    this.defaultFourthYAxisConfiguration.max = this.ChartAxisScale4.defaultMax;

    this.defaultYAxisConfiguration.decimalPlaces = this.axisConfig?.YDecimal;
    this.defaultSecondYAxisConfiguration.decimalPlaces = this.axisConfig?.Y2Decimal;
    this.defaultThirdYAxisConfiguration.decimalPlaces = this.axisConfig?.Y3Decimal;
    this.defaultFourthYAxisConfiguration.decimalPlaces = this.axisConfig?.Y4Decimal;


    this.defaultXAxisConfigurationChange.emit(this.defaultXAxisConfiguration);
    this.defaultYAxisConfigurationChange.emit(this.defaultYAxisConfiguration);
    this.defaultSecondYAxisConfigurationChange.emit(this.defaultSecondYAxisConfiguration);
    this.defaultThirdYAxisConfigurationChange.emit(this.defaultThirdYAxisConfiguration);
    this.defaultFourthYAxisConfigurationChange.emit(this.defaultFourthYAxisConfiguration);

  }

  private calculateMin(axisMin: number, axisMax: number, defaultValue: number, axisRawPhase: number,
    useFixedBoundaryValue: boolean): number {
    if (isNaN(axisMax) || isNaN(axisMin))
      return axisMin;

    return this.calculateScale(axisMin, axisMax, defaultValue, axisMin, -1, axisRawPhase, useFixedBoundaryValue);
  }

  private calculateMax(axisMin: number, axisMax: number, defaultValue: number, axisRawPhase: number,
    useFixedBoundaryValue: boolean): number {
    if (isNaN(axisMax) || isNaN(axisMin))
      return axisMax;

    return this.calculateScale(axisMin, axisMax, defaultValue, axisMax, 1, axisRawPhase, useFixedBoundaryValue);
  }

  showActiveLines(legend) {
    // Store the currently highlighted series
    this.currentHighlightedSeries = legend.name;
    const labelEnabled = this.seriesPropertiesData.pointLabels;
    for (let i = 0; i < this.chartSeriesDataObj.length; i++) {
      if (this.chartSeriesDataObj[i].name === legend.name) {
        this.chartSeriesDataObj[i].lineStyle = { color: legend.color, width: legend.width, type: legend.lineStyleType }
        this.chartSeriesDataObj[i].type = legend.type
        this.chartSeriesDataObj[i].symbol = legend.symbol;
        this.chartSeriesDataObj[i].symbolSize = legend.symbolSize;
        if (legend.showSymbol) {
          this.chartSeriesDataObj[i].showSymbol = legend.showSymbol;
        }
        // ECharts caches label.show=false from dimming other series.
        // Must explicitly set label on hovered series when labels are enabled.
        if (labelEnabled && !this.chartSeriesDataObj[i].label) {
          this.chartSeriesDataObj[i].label = { show: true };
          this.chartSeriesDataObj[i]._addedLabelOnHover = true;
        } else if (this.chartSeriesDataObj[i].label) {
          this.chartSeriesDataObj[i].label = { ...this.chartSeriesDataObj[i].label, show: labelEnabled };
        }
      }
      else {
        this.chartSeriesDataObj[i].lineStyle.width = 0;
        this.chartSeriesDataObj[i].symbolSize = 0;
        // Hide labels on non-hovered series
        if (labelEnabled || this.chartSeriesDataObj[i].label) {
          this.chartSeriesDataObj[i]._savedLabel = this.chartSeriesDataObj[i].label || null;
          this.chartSeriesDataObj[i].label = this.chartSeriesDataObj[i].label
            ? { ...this.chartSeriesDataObj[i].label, show: false }
            : { show: false };
        }
      }
    }

    // Update only the series data to preserve zoom state
    if (this.echartsInstance) {
      this.echartsInstance.setOption({
        series: this.chartSeriesDataObj
      }, false); // false means don't merge, just update series
    }
    // Highlight corresponding legend and data grid items
    this.highlightLegendAndGrid(legend.name);
  }



  resetActiveLines(legend) {
    // Clear the currently highlighted series
    this.currentHighlightedSeries = null;
    for (let i = 0; i < this.chartSeriesDataObj.length; i++) {
      for (let j = 0; j < this.legendsNameArr.length; j++) {
        if (this.chartSeriesDataObj[i].name === this.legendsNameArr[j].name) {
          this.chartSeriesDataObj[i].symbol = this.legendsNameArr[j].symbol;
          this.chartSeriesDataObj[i].lineStyle = { color: this.legendsNameArr[j].color, width: this.legendsNameArr[j].width, type: this.legendsNameArr[j].lineStyleType }
          this.chartSeriesDataObj[i].symbolSize = this.legendsNameArr[j].symbolSize;
          // Restore saved labels from hover
          if (this.chartSeriesDataObj[i].hasOwnProperty('_savedLabel')) {
            if (this.chartSeriesDataObj[i]._savedLabel) {
              this.chartSeriesDataObj[i].label = this.chartSeriesDataObj[i]._savedLabel;
            } else {
              this.chartSeriesDataObj[i].label = { show: this.seriesPropertiesData.pointLabels };
            }
            delete this.chartSeriesDataObj[i]._savedLabel;
          }
          if (this.chartSeriesDataObj[i]._addedLabelOnHover) {
            this.chartSeriesDataObj[i].label = { show: this.seriesPropertiesData.pointLabels };
            delete this.chartSeriesDataObj[i]._addedLabelOnHover;
          }
          break;
        }
      }
    }

    // Update only the series data to preserve zoom state
    if (this.echartsInstance) {
      this.echartsInstance.setOption({
        series: this.chartSeriesDataObj
      }, false); // false means don't merge, just update series
    }

    // Remove highlighting from legend and data grid items
    this.clearLegendAndGridHighlight();
  }

  onDataGridSeriesHover(seriesName: string) {
    const matchingLegend = this.legendsNameArr.find(l => l.name === seriesName);
    if (matchingLegend) {
      this.showActiveLines(matchingLegend);
      if (this.scrollDebounceTimeout) {
        clearTimeout(this.scrollDebounceTimeout);
      }
      this.scrollDebounceTimeout = setTimeout(() => {
        this.scrollLegendToSeries(seriesName);
      }, 50);
    }
  }
 
  onDataGridRowHover(seriesName: string) {
    const matchingLegend = this.legendsNameArr.find(l => l.name === seriesName);
    if (matchingLegend) {
      this.showActiveLines(matchingLegend);
      
      if (this.scrollDebounceTimeout) {
        clearTimeout(this.scrollDebounceTimeout);
      }
      this.scrollDebounceTimeout = setTimeout(() => {
        this.scrollLegendToSeries(seriesName);
      }, 50);
    }
  }

  onDataGridSeriesLeave() {
    this.resetActiveLines(null);
  }

  highlightLegendAndGrid(seriesName: string) {
    const legendElements = document.querySelectorAll('.legend[data-series]');
    legendElements.forEach((el: HTMLElement) => {
      if (el.getAttribute('data-series') === seriesName) {
        el.classList.add('highlighted');
      } else {
        el.classList.remove('highlighted');
      }
    });

    const gridCells = document.querySelectorAll('td[data-series]');
    gridCells.forEach((el: HTMLElement) => {
      const cellSeriesName = el.getAttribute('data-series');
      const rowElement = el.parentElement;
      
      if (cellSeriesName === seriesName) {
        rowElement?.classList.add('highlighted');
        el.classList.add('highlighted');
      } else {
        rowElement?.classList.remove('highlighted');
        el.classList.remove('highlighted');
      }
    });
  }

  clearLegendAndGridHighlight() {
    const legendElements = document.querySelectorAll('.legend[data-series].highlighted');
    legendElements.forEach((el: HTMLElement) => {
      el.classList.remove('highlighted');
    });

    const gridRows = document.querySelectorAll('tr.highlighted');
    gridRows.forEach((el: HTMLElement) => {
      el.classList.remove('highlighted');
    });

    const gridCells = document.querySelectorAll('td[data-series].highlighted');
    gridCells.forEach((el: HTMLElement) => {
      el.classList.remove('highlighted');
    });
  }
 
  onChartSeriesHover(seriesName: string) {
    const matchingLegend = this.legendsNameArr.find(l => l.name === seriesName);
    if (matchingLegend) {
      this.showActiveLines(matchingLegend);
      
      if (this.scrollDebounceTimeout) {
        clearTimeout(this.scrollDebounceTimeout);
      }
      this.scrollDebounceTimeout = setTimeout(() => {
        this.scrollLegendToSeries(seriesName);
        this.scrollDataGridToSeries(seriesName);
      }, 50);
    }
  }

  onLegendSeriesHover(legend: any) {
    this.showActiveLines(legend);
    if (this.scrollDebounceTimeout) {
      clearTimeout(this.scrollDebounceTimeout);
    }
    this.scrollDebounceTimeout = setTimeout(() => {
      this.scrollDataGridToSeries(legend.name);
    }, 50);
  }

  scrollLegendToSeries(seriesName: string) {
    try {
      const legendsWrapper = this.legendsContainer?.nativeElement || document.querySelector('.legends');
      if (!legendsWrapper) return;
      const legendContainer = legendsWrapper.querySelector('.legend-items-container') as HTMLElement;
      if (!legendContainer) {
        return;
      }
      const legendItem = legendContainer.querySelector(`[data-series="${seriesName}"]`);
      if (!legendItem) return;
      const containerHeight = legendContainer.clientHeight;
      const containerScrollTop = legendContainer.scrollTop;
      const itemTop = (legendItem as HTMLElement).offsetTop;
      const itemHeight = (legendItem as HTMLElement).clientHeight;
      const itemBottom = itemTop + itemHeight;
      const maxScrollTop = legendContainer.scrollHeight - containerHeight;
      if (itemTop >= containerScrollTop && itemBottom <= containerScrollTop + containerHeight) {
        return; 
      }
      const targetScroll = itemTop - (containerHeight / 2) + (itemHeight / 2);
      legendContainer.scrollTop = Math.max(0, Math.min(targetScroll, maxScrollTop));
    } catch (error) {
      console.warn('Error scrolling legend:', error);
    }
  }
 
  scrollDataGridToSeries(seriesName: string) {
    try {
      // Try to find inline data grid first (split view)
      let gridContainer = document.querySelector('.data-grid-inline tbody');
      if (!gridContainer) {
        // If not found, try the modal data grid
        gridContainer = document.querySelector('.view-data-grid-modal tbody');
      }
      if (!gridContainer) return;

      const gridRow = gridContainer.querySelector(`td[data-series="${seriesName}"]`)?.parentElement;
      if (!gridRow) return;

      let scrollContainer: any = gridContainer.closest('.ant-table-body');
      if (!scrollContainer) {
        scrollContainer = gridContainer.closest('.ant-table-wrapper');
      }
      if (!scrollContainer) {
        scrollContainer = gridContainer.parentElement?.parentElement;
      }
      if (!scrollContainer) return;

      const containerHeight = scrollContainer.clientHeight;
      const containerScrollTop = scrollContainer.scrollTop;
      const rowTop = (gridRow as HTMLElement).offsetTop;
      const rowHeight = (gridRow as HTMLElement).clientHeight;
      const rowBottom = rowTop + rowHeight;

      if (rowTop >= containerScrollTop && rowBottom <= containerScrollTop + containerHeight) {
        return; // Row is already visible
      }

      const targetScroll = rowTop - (containerHeight / 2) + (rowHeight / 2);
      scrollContainer.scrollTop = Math.max(0, targetScroll);
    } catch (error) {
      console.warn('Error scrolling data grid:', error);
    }
  }

  toggleLegendVisibility(newValue: boolean) {
    this.showLegends = newValue;
    this.chartToolbarStates[this.selectedChartName] = {
      pointLabels: this.seriesPropertiesData.pointLabels,
      showLegends: this.showLegends,
      showPumpStatus: this.showPumpStatus,
      showQC: this.showQC
    };
    this.userStateManager?.save();
  }

  /**
   * Toggle "Auto Scale with QC" feature (matching WPF implementation)
   * 
   * WPF Behavior: This checkbox ONLY affects Y-axis scale calculation
   * 
   * What this does:
   *   ✅ When enabled (showQC=true): QC series are INCLUDED in Y-axis min/max calculation
   *   ✅ When disabled (showQC=false): QC series are EXCLUDED from Y-axis min/max calculation
   * 
   * What this DOES NOT do:
   *   ❌ Does NOT hide/show QC series on the chart
   *   ❌ Does NOT add/remove QC series from legend
   *   ❌ Does NOT modify series visibility
   * 
   * Implementation:
   *   - Sets this.showQC flag
   *   - Regenerates chart (calls generateChart())
   *   - In handleYAxisScaleCalculation(): skips series with ExcludeFromAutoScale=true when showQC=false
   * 
   * This is purely a Y-axis "Auto Scale" feature, not a visibility toggle.
   */
  toggleQCSeriesVisibility(showQC: boolean) {
    this.showQC = showQC;
    this.chartToolbarStates[this.selectedChartName] = {
      pointLabels: this.seriesPropertiesData.pointLabels,
      showLegends: this.showLegends,
      showPumpStatus: this.showPumpStatus,
      showQC: this.showQC
    };
    
    // Preserve series filtering state before regenerating chart
    const savedFilteringEnabled = this.isSeriesFilteringEnabled;
    const savedSelectedKeys = this.selectedKeys;
    const savedSeriesSelectedParentKeys = new Map(this.seriesSelctedParentKeys);
    
    // Regenerate the chart to recalculate Y-axis with new showQC state
    if (this.selectedChartName != 0) {
      this.generateChart();
      
      // Restore series filtering state after regeneration
      this.isSeriesFilteringEnabled = savedFilteringEnabled;
      this.selectedKeys = savedSelectedKeys;
      this.seriesSelctedParentKeys = savedSeriesSelectedParentKeys;
    }
    this.userStateManager?.save();
  }
  
  toggleLabelPointVisibility(newValue: boolean) {
    this.seriesPropertiesData.pointLabels = newValue;
    this.chartToolbarStates[this.selectedChartName] = {
      pointLabels: this.seriesPropertiesData.pointLabels,
      showLegends: this.showLegends,
      showPumpStatus: this.showPumpStatus,
      showQC: this.showQC
    };

    // Toolbar is the master control - clear all per-series point label overrides
    this.customSeriesProperties.forEach((props, key) => {
      if (props.pointLabels !== undefined) {
        delete props.pointLabels;
        if (Object.keys(props).length === 0) {
          this.customSeriesProperties.delete(key);
        }
      }
    });

    // Clear per-series label objects left by hover (showActiveLines/resetActiveLines)
    // These override chart-level label setting in ECharts
    if (this.chartSeriesDataObj && this.chartSeriesDataObj.length > 0) {
      for (let i = 0; i < this.chartSeriesDataObj.length; i++) {
        delete this.chartSeriesDataObj[i].label;
        delete this.chartSeriesDataObj[i]._savedLabel;
        delete this.chartSeriesDataObj[i]._addedLabelOnHover;
      }
    }
    
    // Preserve series filtering state before regenerating chart
    const savedFilteringEnabled = this.isSeriesFilteringEnabled;
    const savedSelectedKeys = this.selectedKeys;
    const savedSeriesSelectedParentKeys = new Map(this.seriesSelctedParentKeys);
    
    this.generateChart();
    
    // Restore series filtering state after regeneration
    this.isSeriesFilteringEnabled = savedFilteringEnabled;
    this.selectedKeys = savedSelectedKeys;
    this.seriesSelctedParentKeys = savedSeriesSelectedParentKeys;
    
    this.userStateManager?.save();
  }

  public showPumpStatus: boolean = false;
  togglePumpStatusVisibility(newValue: boolean) {
    this.showPumpStatus = newValue;
    this.chartToolbarStates[this.selectedChartName] = {
      pointLabels: this.seriesPropertiesData.pointLabels,
      showLegends: this.showLegends,
      showPumpStatus: this.showPumpStatus,
      showQC: this.showQC
    };
    
    // Preserve series filtering state before regenerating chart
    const savedFilteringEnabled = this.isSeriesFilteringEnabled;
    const savedSelectedKeys = this.selectedKeys;
    const savedSeriesSelectedParentKeys = new Map(this.seriesSelctedParentKeys);
    
    this.generateChart();
    
    // Restore series filtering state after regeneration
    this.isSeriesFilteringEnabled = savedFilteringEnabled;
    this.selectedKeys = savedSelectedKeys;
    this.seriesSelctedParentKeys = savedSeriesSelectedParentKeys;
    
    this.userStateManager?.save();
  }

  // Chart Context Menu Handlers
  onChartRightClick(event: MouseEvent): void {
    event.preventDefault();
    event.stopPropagation();
    
    const menuWidth = 240;
    const menuHeight = 450; // Increased to account for all menu items
    const padding = 10;
    const viewportWidth = window.innerWidth;
    const viewportHeight = window.innerHeight;
    
    let posX = event.clientX;
    let posY = event.clientY;
    
    // Check if menu would overflow bottom
    if (posY + menuHeight > viewportHeight) {
      // Position above cursor if there's more space above
      if (posY > viewportHeight - posY) {
        posY = Math.max(padding, posY - menuHeight);
      } else {
        // Otherwise position at bottom with padding
        posY = viewportHeight - menuHeight - padding;
      }
    }
    
    // Check if menu would overflow right
    if (posX + menuWidth > viewportWidth) {
      posX = Math.max(padding, viewportWidth - menuWidth - padding);
    }
    
    // Ensure minimum padding from edges
    posX = Math.max(padding, Math.min(posX, viewportWidth - menuWidth - padding));
    posY = Math.max(padding, Math.min(posY, viewportHeight - menuHeight - padding));
    
    this.chartContextMenuPosition = {
      top: `${posY}px`,
      left: `${posX}px`
    };

    this.disableChartInteractions();
    this.chartContextMenuVisible = true;
  }

  showViewSeriesSelectionFromMenu(): void {
    this.enableChartInteractions();
    this.chartContextMenuVisible = false;
    this.showViewSeriesSelectionModal();
  }

  showChartPropertiesFromMenu(): void {
    this.enableChartInteractions();
    this.chartContextMenuVisible = false;
    this.showChartProperties();
  }

  viewDataGridFromMenu(): void {
    this.enableChartInteractions();
    this.chartContextMenuVisible = false;
    this.toggleDataGridView();
  }

  openAzimuthSelect(): void {
    if (this.azimuthSelect && !this.isSelectDisabled()) {
      // Use setTimeout to ensure the dropdown opens after the mouseenter event
      setTimeout(() => {
        this.azimuthSelect.openDropdown();
      }, 100);
    }
  }

  toggleToolbarVisibility(): void {
    if (this._allChartOptions) {
      this._allChartOptions = {
        ...this._allChartOptions,
        toolbox: {
          show: false,
          feature: {
            dataZoom: {
              yAxisIndex: 'none'
            },
            restore: {},
            saveAsImage: {},
            dataView: {}
          }
        }
      };
    }
    this.enableChartInteractions();
    this.chartContextMenuVisible = false;
    this.userStateManager?.save();
  }


  public selectedDataGridData: Array<any> = new Array<any>();
  getDataGridData() {
    if (this.allChartsData && this.allChartsData.length > 0) {
      this.allChartsData[this.selectedChartName]
    }
  }

  isNumeric(value: any): boolean {
    return !isNaN(parseFloat(value)) && isFinite(value);
  }

  isViewDataGridModalVisible = false;
  isDataGridVisible = false;

  // Resizable splitter properties
  private isResizing = false;
  private startY = 0;
  private startChartHeight = 0;
  public chartSplitHeight = 0;
  public dataGridSplitHeight = 0;
  private minChartHeight = 200; // Minimum height for chart
  private minDataGridHeight = 150; // Minimum height for data grid

  // Bound references for proper removeEventListener
  private boundOnMouseMove = this.onMouseMove.bind(this);
  private boundOnMouseUp = this.onMouseUp.bind(this);
  private boundOnTableScroll = this.onTableScroll.bind(this);
  private scrollTableElement: HTMLElement | null = null;

  showViewDataGridModal(): void {
    this.isViewDataGridModalVisible = true;
  }

  toggleDataGridView(): void {
    this.isDataGridVisible = !this.isDataGridVisible;
    this.chartContextMenuVisible = false;
    
    if (this.isDataGridVisible) {
      this.initializeSplitHeights();
      
      // If in fullscreen, resize chart to match new split heights
      if (this.isFullscreen && this.echartsInstance) {
        setTimeout(() => {
          this.echartsInstance.resize();
        }, 100);
      }
    }
  }

  closeDataGridView(): void {
    this.isDataGridVisible = false;
  }

  getDataGridScrollHeight(): number {
    return Math.max(100, this.dataGridSplitHeight - 60);
  }

  toggleDataGridViewFromMenu(): void {
    this.toggleDataGridView();
  }

  // Resizable splitter methods
  startResize(event: MouseEvent): void {
    this.isResizing = true;
    this.startY = event.clientY;
    this.startChartHeight = this.chartSplitHeight;
    
    // Add document listeners for mouse move and up
    document.addEventListener('mousemove', this.boundOnMouseMove);
    document.addEventListener('mouseup', this.boundOnMouseUp);
    document.body.style.cursor = 'ns-resize';
    document.body.style.userSelect = 'none';
    
    event.preventDefault();
  }

  private onMouseMove(event: MouseEvent): void {
    if (!this.isResizing) return;
    
    const deltaY = event.clientY - this.startY;
    const newChartHeight = this.startChartHeight + deltaY;
    
    // Get the actual container height
    let totalAvailableHeight = this.chartHeight;
    if (this.isFullscreen) {
      // In fullscreen, get the actual chart-wrapper element height
      const chartWrapper = document.querySelector('.chart-wrapper');
      if (chartWrapper) {
        totalAvailableHeight = (chartWrapper as HTMLElement).offsetHeight;
      } else {
        // Fallback to viewport calculation
        totalAvailableHeight = window.innerHeight - 100;
      }
    }
    
    const newDataGridHeight = totalAvailableHeight - newChartHeight - 6; // 6px for splitter
    
    // Enforce minimum heights
    if (newChartHeight >= this.minChartHeight && newDataGridHeight >= this.minDataGridHeight) {
      this.chartSplitHeight = newChartHeight;
      this.dataGridSplitHeight = newDataGridHeight;
      
      // Force change detection
      this.cdr.markForCheck();
      
      // Trigger chart resize
      if (this.echartsInstance) {
        setTimeout(() => {
          this.echartsInstance.resize();
        }, 10);
      }
    }
  }

  private onMouseUp(): void {
    this.isResizing = false;
    document.removeEventListener('mousemove', this.boundOnMouseMove);
    document.removeEventListener('mouseup', this.boundOnMouseUp);
    document.body.style.cursor = '';
    document.body.style.userSelect = '';
  }

  private initializeSplitHeights(): void {
    // Calculate available height based on fullscreen mode
    let availableHeight = this.chartHeight;
    
    if (this.isFullscreen) {
      // In fullscreen, calculate height from viewport minus header
      // Header is approximately 95px in fullscreen (page header + toolbar)
      availableHeight = window.innerHeight - 95;
    } else {
      // Get actual chart wrapper height from DOM if chartHeight is not set
      if (!availableHeight || availableHeight === 0) {
        const chartWrapper = document.querySelector('.chart-wrapper') as HTMLElement;
        if (chartWrapper) {
          availableHeight = chartWrapper.offsetHeight;
        } else {
          // Fallback to a reasonable default
          availableHeight = 600;
        }
      }
    }
    
    // Ensure we have a valid height
    if (!availableHeight || availableHeight < 400) {
      availableHeight = 600; // Default fallback
    }
    
    // Initialize with 60/40 split
    this.chartSplitHeight = Math.floor(availableHeight * 0.6);
    this.dataGridSplitHeight = Math.floor(availableHeight * 0.4) - 6; // 6px for splitter
    
    // Ensure minimum heights
    if (this.chartSplitHeight < this.minChartHeight) {
      this.chartSplitHeight = this.minChartHeight;
      this.dataGridSplitHeight = availableHeight - this.minChartHeight - 6;
    }
    if (this.dataGridSplitHeight < this.minDataGridHeight) {
      this.dataGridSplitHeight = this.minDataGridHeight;
      this.chartSplitHeight = availableHeight - this.minDataGridHeight - 6;
    }
    
    // Final safety check to ensure dataGridSplitHeight is always positive and reasonable
    if (this.dataGridSplitHeight < 100) {
      this.dataGridSplitHeight = 150; // Minimum usable height for data grid
      this.chartSplitHeight = availableHeight - this.dataGridSplitHeight - 6;
    }
  }

  closeViewDataGridModal(): void {
    this.isViewDataGridModalVisible = false;
    // Remove scroll listener and clear reference
    if (this.scrollTableElement) {
      this.scrollTableElement.removeEventListener('scroll', this.boundOnTableScroll);
      this.scrollTableElement = null;
    }
    this.scrollListenerAttached = false;
  }

  /**
   * Setup scroll listener after modal opens
   */
  setupScrollListener(): void {
    if (this.scrollListenerAttached) return;

    setTimeout(() => {
      if (this.dataGridTable && this.dataGridTable.nativeElement) {
        const tableBody = this.dataGridTable.nativeElement.querySelector('.ant-table-body');
        if (tableBody) {
          this.scrollTableElement = tableBody;
          tableBody.addEventListener('scroll', this.boundOnTableScroll);
          this.scrollListenerAttached = true;
        }
      }
    }, 100);
  }

  /**
   * Handle horizontal scroll event on the table container
   */
  onTableScroll(event: Event): void {
    const target = event.target as HTMLElement;
    this.pendingScrollLeft = target.scrollLeft;

    // Use requestAnimationFrame to schedule update without blocking scroll
    if (!this.scrollUpdateScheduled) {
      this.scrollUpdateScheduled = true;
      requestAnimationFrame(() => {
        this.processScrollUpdate(target);
        this.scrollUpdateScheduled = false;
      });
    }
  }

  private processScrollUpdate(target: HTMLElement): void {
    // Skip virtual scrolling if all columns fit in buffer
    if (this.totalColumns <= this.columnBufferSize) {
      return;
    }

    const scrollLeft = this.pendingScrollLeft;
    const scrollWidth = target.scrollWidth;
    const clientWidth = target.clientWidth;

    // Calculate scroll percentage
    const maxScrollLeft = scrollWidth - clientWidth;
    const scrollPercentage = maxScrollLeft > 0 ? scrollLeft / maxScrollLeft : 0;

    // Calculate which column we should be showing based on scroll percentage
    const targetColumnIndex = Math.floor(scrollPercentage * Math.max(0, this.totalColumns - this.columnBufferSize));

    // Calculate the new start position based on scroll percentage
    const newStart = Math.max(0, Math.min(
      targetColumnIndex - 10, // Show 10 columns before target for smoother experience
      this.totalColumns - this.columnBufferSize
    ));

    // Update if there's a significant change (increase threshold for smoother scrolling)
    if (Math.abs(newStart - this.currentColumnStart) > 10) {
      this.currentColumnStart = newStart;
      this.updateVisibleColumns();
      this.cdr.detectChanges();
    }
  }


  isViewSeriesSelectionModalVisible = false;


  @ViewChild('nzTreeComponent', { static: false }) nzTreeComponent!: NzTreeComponent;
  @ViewChild('nzTreeComponentBv', { static: false }) nzTreeComponentBv!: NzTreeComponent;
  @ViewChild('nzTreeComponentBh', { static: false }) nzTreeComponentBh!: NzTreeComponent;
  @ViewChild('dataGridTable', { static: false, read: ElementRef }) dataGridTable!: ElementRef;
  @ViewChild('legendsContainer', { static: false, read: ElementRef }) legendsContainer!: ElementRef;
  @ViewChild('azimuthSelect', { static: false }) azimuthSelect: any;
  defaultCheckedKeys = [];
  defaultCheckedKeysBv = [];
  defaultCheckedKeysBh = [];
  defaultSelectedKeys = [];
  defaultExpandedKeys = [];
  defaultExpandedKeysBv = [];
  defaultExpandedKeysBh = [];
  private scrollListenerAttached = false;

  nodes: NzTreeNodeOptions[] = []
  nodesBv: NzTreeNodeOptions[] = []
  nodesBh: NzTreeNodeOptions[] = []
  
  get isBhBvChart(): boolean {
    return this.selectedChartName === 6;
  }

  /**
   * Check if well changed and reload settings if needed
   */
  private checkWellChange(): void {
    const newWellId = this._internalCommonService.selectedWellDataForInternalUser?.Id;
    if (newWellId && this.currentWellId !== newWellId) {
      this.currentWellId = newWellId;
      if (this.userStateManager) {
        this.userStateManager.reload();
      }
    }
  }

  ngAfterViewInit(): void {
    // Check for well change when view initializes
    this.checkWellChange();
    this.updateScrollDimensions();

    // Check if this component is visible after view init (means tab is active on load)
    setTimeout(() => {
      const element = document.querySelector('app-charts') as HTMLElement;
      if (element && element.offsetParent !== null) {
        this.isActiveTab = true;
        // Process any deferred refresh that arrived before offsetParent check
        if (this.needsRefresh) {
          this.needsRefresh = false;
          this.chartXSeriesDataObj = [];
          this.yseriesDataGridKeyValue = [];
          this.formattedXHeaders = [];
          this.formattedGridData = [];
          this.seriesSelectionData = [];
          this.loadDefaultData();
        }
      }
    }, 100);
  }

  nzClick(event: NzFormatEmitEvent): void {
  }

  nzCheck(event: NzFormatEmitEvent): void {
  }

  nzSelect(keys: string[]): void {
  }

  private isGeneratingTree = false; // Flag to prevent concurrent tree generation
  private treeGenerationTimeout: any; // Debounce timeout

  showViewSeriesSelectionModal(): void {
    
    // Clear any pending tree generation
    if (this.treeGenerationTimeout) {
      clearTimeout(this.treeGenerationTimeout);
    }

    // Prevent multiple simultaneous tree generation calls
    if (this.isGeneratingTree) {
      console.warn('Tree generation already in progress, skipping');
      return;
    }

    try {
      this.isGeneratingTree = true;

      // Check if chart type or well has changed
      const currentWellName = this._internalCommonService.selectedWellDataForInternalUser?.Name || '';
      const chartTypeChanged = this.selectedChartName !== this.previousSelectedchartType;
      const wellChanged = currentWellName !== this.previousWellName;


      let shouldPreserveSelections = !chartTypeChanged && !wellChanged && this.isSeriesFilteringEnabled;


      // Use debounced setTimeout to prevent blocking the UI thread
      this.treeGenerationTimeout = setTimeout(() => {
        try {
          // Regenerate tree with current selections preserved when opening modal (if applicable)
          this.generateSeriesTreeViewData(false, shouldPreserveSelections);
          this.isViewSeriesSelectionModalVisible = true;
        } catch (error) {
          console.error('Error generating tree data:', error);
        } finally {
          this.isGeneratingTree = false;
          this.treeGenerationTimeout = null;
        }
      }, 50); // Small delay to allow UI to update

    } catch (error) {
      console.error('Error in showViewSeriesSelectionModal:', error);
      this.isGeneratingTree = false;
    }
  }

  /**
   * Helper method to get all currently checked keys from tree nodes
   * Added safety checks to prevent infinite recursion
   */
  private getAllCheckedKeys(nodes: any[], checkedKeys: string[], visited: Set<string> = new Set()): void {
    if (!nodes || nodes.length === 0) return;

    nodes.forEach(node => {
      // Prevent infinite recursion with circular references
      if (visited.has(node.key)) {
        console.warn('Circular reference detected in tree node:', node.key);
        return;
      }
      visited.add(node.key);

      if (node.isChecked) {
        checkedKeys.push(node.key);
      }

      if (node.children && node.children.length > 0) {
        this.getAllCheckedKeys(node.children, checkedKeys, visited);
      }

      visited.delete(node.key); // Allow reuse in other branches
    });
  }



  getCheckedAndChildrenNodes() {
    const checkedNodes: NzTreeNode[] = [];
    const parentKeys: Set<string> = new Set();
    
    // Handle Bh & Bv chart with two separate trees
    if (this.selectedChartName === 6) {
      // Get checked nodes from both trees
      if (this.nzTreeComponentBv) {
        this.traverseNodes(this.nzTreeComponentBv.getTreeNodes(), checkedNodes, parentKeys);
      }
      if (this.nzTreeComponentBh) {
        this.traverseNodes(this.nzTreeComponentBh.getTreeNodes(), checkedNodes, parentKeys);
      }
    } else {
      // Standard single tree
      this.traverseNodes(this.nzTreeComponent.getTreeNodes(), checkedNodes, parentKeys);
    }
    
    this.selectedKeys = '';
    this.seriesSelctedParentKeys = new Map<string, string[]>();
    let treeArray: Tree[] = [];

    const uniqueKeys = new Set<string>();

    checkedNodes.forEach((element, index) => {
      if (element.children.length === 0 && element.parentNode != null) {
        let grandParentName: string | undefined;
        let parentName: string = element.parentNode.key;

        if (element.parentNode.parentNode != null) {
          grandParentName = element.parentNode.parentNode.key;
        }

        if (parentName != '' && grandParentName) {
          // Ensure seriesSelctedParentKeys has an array for the grandParentName
          if (grandParentName == 'all' || grandParentName == 'all-bv' || grandParentName == 'all-bh') {
            if (!this.seriesSelctedParentKeys.has(parentName)) {
              this.seriesSelctedParentKeys.set(parentName, []);
            }
          }
          else if (!this.seriesSelctedParentKeys.has(grandParentName)) {
            this.seriesSelctedParentKeys.set(grandParentName, []);
          }

          // Push element.key to the array associated with grandParentName
          const keyArray = this.seriesSelctedParentKeys.get(grandParentName == 'all' || grandParentName == 'all-bv' || grandParentName == 'all-bh' ? parentName : grandParentName);
          if (keyArray) {
            if (grandParentName == 'all' || grandParentName == 'all-bv' || grandParentName == 'all-bh') {
              keyArray.push(element.key);
              this.seriesSelctedParentKeys.set(parentName, keyArray);
            }
            else {
              keyArray.push(element.key);
              this.seriesSelctedParentKeys.set(grandParentName, keyArray);
            }
          }
        }
      }
    });

    checkedNodes.forEach((element, index) => {
      if (element.children.length > 0) {
        if (index === 0) {
          this.selectedKeys += element.key;
        } else {
          this.selectedKeys += ',' + element.key;
        }
      }
    });


    // Close modal and enable filtering
    this.isViewSeriesSelectionModalVisible = false;
    this.isSeriesFilteringEnabled = true;

    // Persist filter state for this chart type
    this.chartFilterStates[this.selectedChartName] = {
      selectedKeys: this.selectedKeys,
      seriesSelectedParentKeys: Object.fromEntries(Array.from(this.seriesSelctedParentKeys.entries()))
    };

    // Only regenerate chart with new selections - don't reload all data
    this.generateChart();
    this.userStateManager?.save();
  }


  traverseNodes(nodes: NzTreeNode[], checkedNodes: NzTreeNode[], parentKeys: Set<string>): void {
    nodes.forEach(node => {
      if (node.isChecked) {
        checkedNodes.push(node);

        let parentNode = node.parentNode;
        while (parentNode) {
          if (!parentKeys.has(parentNode.key)) {
            parentKeys.add(parentNode.key);
          }
          parentNode = parentNode.parentNode;
        }
      }

      if (node.getChildren().length > 0) {
        if (!checkedNodes.some(checkedNode => checkedNode.key === node.key)) {
          this.traverseNodes(node.getChildren(), checkedNodes, parentKeys);
        }
      }
    });
  }






  closeViewSeriesSelectionModal(): void {
    this.isViewSeriesSelectionModalVisible = false;
  }

  /**
   * Expand all nodes in the series selection tree(s)
   */
  expandAllSeriesNodes(): void {
    if (this.selectedChartName === 6) {
      // Expand both Bv and Bh trees
      if (this.nzTreeComponentBv) {
        this.expandAllNodes(this.nzTreeComponentBv.getTreeNodes());
      }
      if (this.nzTreeComponentBh) {
        this.expandAllNodes(this.nzTreeComponentBh.getTreeNodes());
      }
    } else {
      if (this.nzTreeComponent) {
        this.expandAllNodes(this.nzTreeComponent.getTreeNodes());
      }
    }
  }

  /**
   * Collapse all nodes in the series selection tree(s)
   */
  collapseAllSeriesNodes(): void {
    if (this.selectedChartName === 6) {
      // Collapse both Bv and Bh trees
      if (this.nzTreeComponentBv) {
        this.collapseAllNodes(this.nzTreeComponentBv.getTreeNodes());
      }
      if (this.nzTreeComponentBh) {
        this.collapseAllNodes(this.nzTreeComponentBh.getTreeNodes());
      }
    } else {
      if (this.nzTreeComponent) {
        this.collapseAllNodes(this.nzTreeComponent.getTreeNodes());
      }
    }
  }

  /**
   * Recursively expand all tree nodes
   */
  private expandAllNodes(nodes: NzTreeNode[]): void {
    nodes.forEach(node => {
      node.isExpanded = true;
      if (node.children && node.children.length > 0) {
        this.expandAllNodes(node.children);
      }
    });
  }

  /**
   * Recursively collapse all tree nodes
   */
  private collapseAllNodes(nodes: NzTreeNode[]): void {
    nodes.forEach(node => {
      node.isExpanded = false;
      if (node.children && node.children.length > 0) {
        this.collapseAllNodes(node.children);
      }
    });
  }

  /**
   * Recursively collect all node keys for expand/collapse operations
   */
  private getAllNodeKeys(nodes: NzTreeNode[], keys: string[]): void {
    nodes.forEach(node => {
      keys.push(node.key);
      if (node.children && node.children.length > 0) {
        this.getAllNodeKeys(node.children, keys);
      }
    });
  }

  expandBvTree(): void {
    if (this.nzTreeComponentBv) {
      this.expandAllNodes(this.nzTreeComponentBv.getTreeNodes());
    }
  }
  
  collapseBvTree(): void {
    if (this.nzTreeComponentBv) {
      this.collapseAllNodes(this.nzTreeComponentBv.getTreeNodes());
    }
  }

  expandBhTree(): void {
    if (this.nzTreeComponentBh) {
      this.expandAllNodes(this.nzTreeComponentBh.getTreeNodes());
    }
  }

  collapseBhTree(): void {
    if (this.nzTreeComponentBh) {
      this.collapseAllNodes(this.nzTreeComponentBh.getTreeNodes());
    }
  }

  /**
   * Generate tree view data for series filtering with improved performance and cleaner logic
   * Always clears and regenerates the tree structure for consistency
   */
  generateSeriesTreeViewData(azimuthformat: boolean = false, preserveSelections: boolean = false): void {
    // Trust the caller's preserveSelections flag - callers already handle well/chart change checks,
    // and applyState resets + restores filter state correctly for the new well before this is called.
    const shouldPreserveSelections = preserveSelections;

    // Store current selections if we need to preserve them
    const currentCheckedKeys = shouldPreserveSelections ? [...this.defaultCheckedKeys] : [];
    const currentSeriesSelectedParentKeys = shouldPreserveSelections ? new Map(this.seriesSelctedParentKeys) : new Map();
    const currentSelectedKeys = shouldPreserveSelections ? this.selectedKeys : '';
    const currentFilteringEnabled = shouldPreserveSelections ? this.isSeriesFilteringEnabled : false;

    // Always clear and reinitialize tree structure for consistency
    this.clearTreeStructure();

    // Get series names based on chart type
    const seriesNames = this.getSeriesNamesForChart();
    if (!seriesNames) {
      return;
    }

    // Always rebuild the tree structure
    this.buildTreeStructure(seriesNames);

    // Setup checked keys based on current selections or preserved state
    if (shouldPreserveSelections) {
      this.restoreSelections(currentCheckedKeys, currentSeriesSelectedParentKeys, currentSelectedKeys, currentFilteringEnabled);
    } else {
      this.setupCheckedKeys();
      this.resetFilteringState();
    }

    // Update tracking variables
    this.updateTrackingVariables();
  }

  /**
   * Clear all tree-related data structures
   */
  private clearTreeStructure(): void {
    this.nodes = [];
    this.nodesBv = [];
    this.nodesBh = [];
    this.defaultCheckedKeys = [];
    this.defaultCheckedKeysBv = [];
    this.defaultCheckedKeysBh = [];
    this.defaultExpandedKeys = [];
    this.defaultExpandedKeysBv = [];
    this.defaultExpandedKeysBh = [];
    // Always initialize seriesSelctedParentKeys to ensure clean state
    this.seriesSelctedParentKeys = new Map<string, string[]>();
  }

  /**
   * Restore previous selections when preserving state
   * CRITICAL: Rebuilds checked keys ONLY from saved state (seriesSelectedParentKeys + selectedKeys)
   * Ignores stale checkedKeys parameter which may contain incorrect data from previous tree state
   * 
   * KEY LOGIC:
   * - "all" in selectedKeys: Check only root "all" node (tree auto-checks all descendants)
   * - Runs in seriesSelectedParentKeys: Check ONLY specific leaf nodes (individual series), NOT parent
   * - Runs in selectedKeys: Check parent node (which auto-checks all children)
   */
  private restoreSelections(
    checkedKeys: string[],
    seriesSelectedParentKeys: Map<string, string[]>,
    selectedKeys: string,
    filteringEnabled: boolean
  ): void {

    // Restore the main state
    this.seriesSelctedParentKeys = new Map(seriesSelectedParentKeys);
    this.selectedKeys = selectedKeys;
    this.isSeriesFilteringEnabled = filteringEnabled;

    // Build checked keys set ONLY from the authoritative saved state
    // DO NOT use checkedKeys parameter - it contains stale data from previous tree
    const mergedCheckedKeys = new Set<string>();

    // SPECIAL CASE: If "all" is in selectedKeys, ONLY add "all" - tree will auto-check everything
    if (this.selectedKeys.includes('all')) {
      mergedCheckedKeys.add('all');
    } else {
      // Step 1: Add keys from restored seriesSelectedParentKeys (specific series selections)
      // These are runs where user selected specific series (not the whole run)
      // CRITICAL: Only add leaf nodes (series keys), NOT the parent run key
      // Adding parent would make tree think entire run is selected
      this.seriesSelctedParentKeys.forEach((value: string[], key: string) => {
        // DO NOT add the run key (parent node) - only add specific series
        // Add each specific series key (leaf nodes)
        value.forEach(element => {
          mergedCheckedKeys.add(element);
        });
      });

      // Step 2: Add keys from restored selectedKeys (fully selected runs)
      // These are runs that are fully selected (all series)
      if (this.selectedKeys) {
        const runKeys = this.selectedKeys.split(',').filter(key => key && key !== '');
        // For each fully selected run, add the run key (parent node)
        // The tree component will auto-check children when parent is checked
        runKeys.forEach(runKey => {
          if (runKey !== 'all') {
            mergedCheckedKeys.add(runKey);
          }
        });
      }
    }

    // Set checked keys for standard chart
    this.defaultCheckedKeys = Array.from(mergedCheckedKeys);
    
    // For Bh & Bv chart, also set the separate tree checked keys
    if (this.selectedChartName === 6) {
      const bvCheckedKeys = new Set<string>();
      const bhCheckedKeys = new Set<string>();
      
      // Check if "all-bv" or "all-bh" is in selectedKeys
      const selectedKeysList = this.selectedKeys.split(',').filter(key => key && key !== '');
      
      // Process selectedKeys for root and run nodes
      selectedKeysList.forEach(key => {
        if (key === 'all-bv') {
          bvCheckedKeys.add('all-bv');
        } else if (key === 'all-bh') {
          bhCheckedKeys.add('all-bh');
        } else if (key !== 'all') {
          // It's a run key - check if it has specific series selections
          if (!this.seriesSelctedParentKeys.has(key)) {
            // No specific series - the whole run is selected for both trees
            bvCheckedKeys.add(key);
            bhCheckedKeys.add(key);
          }
        }
      });
      
      // Process specific series from seriesSelctedParentKeys
      this.seriesSelctedParentKeys.forEach((seriesArray: string[], runKey: string) => {
        seriesArray.forEach(seriesKey => {
          // Extract the actual series name (last part after split by '-')
          const parts = seriesKey.split('-');
          const seriesName = parts[parts.length - 1];
          
          // Determine if it's Bv or Bh based on series name
          if (seriesName.includes('Bv') || seriesName.endsWith(' Bv')) {
            bvCheckedKeys.add(seriesKey);
          } else if (seriesName.includes('Bh') || seriesName.endsWith(' Bh')) {
            bhCheckedKeys.add(seriesKey);
          }
        });
      });
      
      this.defaultCheckedKeysBv = Array.from(bvCheckedKeys);
      this.defaultCheckedKeysBh = Array.from(bhCheckedKeys);
    }
  }

  /**
   * Get series names constants based on selected chart type
   */
  private getSeriesNamesForChart(): any[] | null {
    const seriesMap = {
      0: SeriesNAmesConstants,
      1: SeriesBtDipConstants,
      2: SeriesBTotalConstants,
      3: SeriesDeclinationConstants,
      4: SeriesDipConstants,
      5: SeriesGtVsHsgConstants,
      6: SeriesBhBvConstants,
      7: SeriesInclinationConstants,
      8: SeriesGTotalConstants,
      9: SeriesNevConstants,
      10: SeriesHaUncertainityConstants,
      11: SeriesHorizontalEclipseConstants,
      12: SeriesEllipsoidConstants
    };

    const seriesConstants = seriesMap[this.selectedChartName];
    return seriesConstants ? Object.values(seriesConstants) : null;
  }

  /**
   * Build the complete tree structure
   * For Bh & Bv chart, builds two separate trees
   */
  private buildTreeStructure(seriesNames: any[]): void {
    // Check if this is Bh & Bv chart - build separate trees
    if (this.selectedChartName === 6) {
      this.buildBhBvSeparateTrees(seriesNames);
      return;
    }

    // Safety check for series selection data - use component-scoped data
    // MUST check BEFORE adding root node to prevent empty tree with just "All" node
    if (!this.seriesSelectionData || this.seriesSelectionData.length === 0) {
      console.warn('No series selection data available');
      return;
    }

    // Initialize root node for standard charts
    this.nodes.push({
      title: 'All',
      key: 'all',
      children: [],
    });
    this.defaultExpandedKeys.push('all');

    // Extract unique combinations instead of processing every element
    const uniqueCombinations = this.extractUniqueRunSerialCombinations(this.seriesSelectionData);

    // Track processed keys to avoid duplicates
    const processedRuns = new Set<string>();

    // Build tree from unique combinations only
    try {
      uniqueCombinations.forEach((combination, index) => {
        if (!combination || !combination.runNumber) {
          console.warn('Invalid combination at index', index, combination);
          return;
        }
        this.buildRunNodeFromCombination(combination, seriesNames, processedRuns);
      });

    } catch (error) {
      console.error('Error building tree structure:', error);
    }
  }

  /**
   * Extract unique run/serial combinations to avoid duplicate nodes
   */
  private extractUniqueRunSerialCombinations(data: any[]): any[] {
    const combinationsMap = new Map<string, any>();

    data.forEach(element => {
      if (!element || !element.runNumber) return;

      const key = element.serialNumber && element.serialNumber !== ''
        ? `${element.runNumber}-${element.serialNumber}`
        : element.runNumber;

      if (!combinationsMap.has(key)) {
        combinationsMap.set(key, {
          runNumber: element.runNumber,
          serialNumber: element.serialNumber || ''
        });
      }
    });

    return Array.from(combinationsMap.values());
  }

  /**
   * Build run node from unique combination
   */
  private buildRunNodeFromCombination(
    combination: any,
    seriesNames: any[],
    processedRuns: Set<string>
  ): void {
    const runKey = combination.runNumber;

    // Add run node if not already processed
    if (!processedRuns.has(runKey)) {
      this.nodes[0].children.push({
        title: runKey,
        key: runKey,
        children: []
      });
      processedRuns.add(runKey);
      this.defaultExpandedKeys.push(runKey);
    }

    const runNodeIndex = this.nodes[0].children.findIndex(child => child.key === runKey);

    if (combination.serialNumber && combination.serialNumber !== '') {
      this.buildSerialNodeFromCombination(combination, seriesNames, runNodeIndex);
    } else {
      this.buildSeriesNodes(seriesNames, runNodeIndex, runKey, null);
    }
  }

  /**
   * Build serial node from unique combination
   */
  private buildSerialNodeFromCombination(
    combination: any,
    seriesNames: any[],
    runNodeIndex: number
  ): void {
    const serialKey = combination.serialNumber;
    const runNode = this.nodes[0].children[runNodeIndex];

    // Check if serial node already exists
    const existingSerialIndex = runNode.children.findIndex(child => child.key === serialKey);

    if (existingSerialIndex === -1) {
      runNode.children.push({
        title: serialKey,
        key: serialKey,
        children: []
      });
      this.defaultExpandedKeys.push(serialKey);

      const serialNodeIndex = runNode.children.length - 1;
      // Pass composite key including serialNumber for unique identification
      const compositeRunKey = `${combination.serialNumber}-${combination.runNumber}`;
      this.buildSeriesNodes(seriesNames, runNodeIndex, compositeRunKey, serialNodeIndex);
    }
  }

  /**
   * Get total node count for debugging
   */
  private getTotalNodeCount(): number {
    let count = 0;

    const countNodes = (nodes: any[]): void => {
      nodes.forEach(node => {
        count++;
        if (node.children && node.children.length > 0) {
          countNodes(node.children);
        }
      });
    };

    countNodes(this.nodes);
    return count;
  }

  /**
   * Build run number nodes and their children
   */
  private buildRunNode(
    element: any,
    seriesNames: any[],
    processedRuns: Set<string>,
    processedSerials: Map<string, Set<string>>
  ): void {
    const runKey = element.runNumber;

    // Add run node if not already processed
    if (!processedRuns.has(runKey)) {
      this.nodes[0].children.push({
        title: runKey,
        key: runKey,
        children: []
      });
      processedRuns.add(runKey);
      processedSerials.set(runKey, new Set<string>());
      this.defaultExpandedKeys.push(runKey);
    }

    const runNodeIndex = this.nodes[0].children.findIndex(child => child.key === runKey);

    if (element.serialNumber && element.serialNumber !== '') {
      this.buildSerialNode(element, seriesNames, runNodeIndex, processedSerials);
    } else {
      this.buildSeriesNodes(seriesNames, runNodeIndex, runKey, null);
    }
  }

  /**
   * Build serial number nodes and their children
   */
  private buildSerialNode(
    element: any,
    seriesNames: any[],
    runNodeIndex: number,
    processedSerials: Map<string, Set<string>>
  ): void {
    const runKey = element.runNumber;
    const serialKey = element.serialNumber;
    const serialSet = processedSerials.get(runKey);

    if (serialSet && !serialSet.has(serialKey)) {
      this.nodes[0].children[runNodeIndex].children.push({
        title: serialKey,
        key: serialKey,
        children: []
      });
      serialSet.add(serialKey);
      this.defaultExpandedKeys.push(serialKey);

      const serialNodeIndex = this.nodes[0].children[runNodeIndex].children.findIndex(
        child => child.key === serialKey
      );
      this.buildSeriesNodes(seriesNames, runNodeIndex, runKey, serialNodeIndex);
    }
  }

  /**
   * Build series leaf nodes
   * For Bh & Bv chart (type 6), creates separate trees for Bv and Bh
   */
  private buildSeriesNodes(
    seriesNames: any[],
    runNodeIndex: number,
    runKey: string,
    serialNodeIndex: number | null
  ): void {
    // Check if this is Bh & Bv chart (type 6) - needs separate trees
    if (this.selectedChartName === 6) {
      // Don't build in the standard tree - will build separate trees later
      return;
    } else {
      // Standard series nodes for other chart types
      const targetNode = serialNodeIndex !== null
        ? this.nodes[0].children[runNodeIndex].children[serialNodeIndex]
        : this.nodes[0].children[runNodeIndex];
      this.buildStandardSeriesNodes(seriesNames, targetNode, runKey);
    }
  }

  /**
   * Build grouped series nodes for Bh & Bv chart
   * Groups series under "Bv" and "Bh" parent nodes side by side
   */
  private buildBhBvGroupedSeriesNodes(
    seriesNames: any[],
    targetNode: any,
    runKey: string
  ): void {
    // This method is no longer used - replaced by buildBhBvSeparateTrees
  }

  /**
   * Build separate tree structures for Bv and Bh
   * Creates two independent trees displayed side by side
   */
  private buildBhBvSeparateTrees(seriesNames: any[]): void {
    // Safety check - MUST check BEFORE adding root nodes to prevent empty trees with just "ALL" nodes
    if (!this.seriesSelectionData || this.seriesSelectionData.length === 0) {
      console.warn('No series selection data available');
      return;
    }

    // Separate series into Bv and Bh
    const bvSeries: any[] = [];
    const bhSeries: any[] = [];

    seriesNames.forEach(seriesName => {
      if (seriesName.includes('Bv')) {
        bvSeries.push(seriesName);
      } else if (seriesName.includes('Bh')) {
        bhSeries.push(seriesName);
      }
    });

    // Initialize Bv tree root
    this.nodesBv.push({
      title: 'ALL',
      key: 'all-bv',
      children: [],
    });
    this.defaultExpandedKeysBv.push('all-bv');

    // Initialize Bh tree root
    this.nodesBh.push({
      title: 'ALL',
      key: 'all-bh',
      children: [],
    });
    this.defaultExpandedKeysBh.push('all-bh');

    // Extract unique combinations
    const uniqueCombinations = this.extractUniqueRunSerialCombinations(this.seriesSelectionData);

    // Build Bv tree
    uniqueCombinations.forEach((combination) => {
      if (!combination || !combination.runNumber) return;
      this.buildRunNodeForBvBh(combination, bvSeries, this.nodesBv, this.defaultExpandedKeysBv, this.defaultCheckedKeysBv, 'bv');
    });

    // Build Bh tree
    uniqueCombinations.forEach((combination) => {
      if (!combination || !combination.runNumber) return;
      this.buildRunNodeForBvBh(combination, bhSeries, this.nodesBh, this.defaultExpandedKeysBh, this.defaultCheckedKeysBh, 'bh');
    });
  }

  /**
   * Build run node for Bv or Bh tree
   */
  private buildRunNodeForBvBh(
    combination: any,
    seriesNames: any[],
    treeNodes: any[],
    expandedKeys: any[],
    checkedKeys: any[],
    type: 'bv' | 'bh'
  ): void {
    const runKey = combination.runNumber;

    // Find or create run node
    let runNode = treeNodes[0].children.find(child => child.key === runKey);
    if (!runNode) {
      runNode = {
        title: runKey,
        key: runKey,
        children: []
      };
      treeNodes[0].children.push(runNode);
      expandedKeys.push(runKey);
    }

    // If has serial number, create serial node
    if (combination.serialNumber && combination.serialNumber !== '') {
      let serialNode = runNode.children.find(child => child.key === combination.serialNumber);
      if (!serialNode) {
        serialNode = {
          title: combination.serialNumber,
          key: combination.serialNumber,
          children: []
        };
        runNode.children.push(serialNode);
        expandedKeys.push(combination.serialNumber);
      }

      // Add series to serial node with composite key
      const compositeRunKey = `${combination.serialNumber}-${combination.runNumber}`;
      this.addSeriesToNode(serialNode, seriesNames, compositeRunKey, checkedKeys);
    } else {
      // Add series directly to run node
      this.addSeriesToNode(runNode, seriesNames, runKey, checkedKeys);
    }
  }

  /**
   * Add series nodes to a parent node
   */
  private addSeriesToNode(
    parentNode: any,
    seriesNames: any[],
    runKey: string,
    checkedKeys: any[]
  ): void {
    seriesNames.forEach(seriesName => {
      // runKey may be composite (SerialNo-RunNo) or just RunNo
      const seriesKey = `${runKey}-${seriesName}`;
      const unitSymbol = this.getUnitSymbolForSeries(seriesName);

      // Check if series already exists
      if (!parentNode.children.find(child => child.key === seriesKey)) {
        parentNode.children.push({
          title: `${seriesName.replace(/_/g, '-')} ${unitSymbol}`,
          key: seriesKey,
          disableCheckbox: false,
          isLeaf: true,
        });

        // Extract just the runNumber for ignored keys check
        const parts = runKey.split('-');
        const runNumberForCheck = parts.length > 1 ? parts[parts.length - 1] : runKey;
        
        // Auto-check if not in ignored keys
        if (!this.isKeyIgnored(runNumberForCheck, seriesName) && !this.isSeriesFilteringEnabled) {
          checkedKeys.push(seriesKey);
        }
      }
    });
  }

  /**
   * Build standard series nodes (no grouping)
   */
  private buildStandardSeriesNodes(
    seriesNames: any[],
    targetNode: any,
    runKey: string
  ): void {
    let addedCount = 0;
    seriesNames.forEach(seriesName => {
      // runKey may be composite (SerialNo-RunNo) or just RunNo
      const seriesKey = `${runKey}-${seriesName}`;

      // Get the correct unit symbol for this series based on its Y-axis assignment
      const unitSymbol = this.getUnitSymbolForSeries(seriesName);

      targetNode.children.push({
        title: `${seriesName.replace(/_/g, '-')} ${unitSymbol}`,
        key: seriesKey,
        disableCheckbox: false,
        isLeaf: true,
      });

      // Extract just the runNumber for ignored keys check (last part before seriesName, or the entire key if no composite)
      const parts = runKey.split('-');
      const runNumberForCheck = parts.length > 1 ? parts[parts.length - 1] : runKey;
      
      // Auto-check if not in ignored keys for THIS SPECIFIC RUN and filtering is not enabled
      // This will be merged with preserved selections in restoreSelections if needed
      if (!this.isKeyIgnored(runNumberForCheck, seriesName) && !this.isSeriesFilteringEnabled) {
        this.defaultCheckedKeys.push(seriesKey);
        addedCount++;
      }
    });

    if (addedCount > 0) {
      console.log(`Added ${addedCount} auto-checked series for ${runKey}`);
    }
  }

  /**
   * Setup checked keys based on current selections
   */
  private setupCheckedKeys(): void {
    // Only clear checked keys if QC is not shown
    if (!this.showQC) {
      // Keys from seriesSelectedParentKeys
      this.seriesSelctedParentKeys.forEach((value: string[]) => {
        value.forEach(element => {
          if (!this.defaultCheckedKeys.includes(element)) {
            this.defaultCheckedKeys.push(element);
          }
        });
      });

      // Keys from selectedKeys for filtering
      if (this.isSeriesFilteringEnabled && this.selectedKeys) {
        const runKeys = this.selectedKeys.split(',').filter(key => key && key !== '');
        runKeys.forEach(element => {
          if (!this.defaultCheckedKeys.includes(element)) {
            this.defaultCheckedKeys.push(element);
          }
        });
      }
    }
  }

  /**
   * Update tracking variables for change detection
   */
  private updateTrackingVariables(): void {
    this.previousWellName = this._internalCommonService.selectedWellDataForInternalUser?.Name || '';
    this.previousSelectedchartType = this.selectedChartName;
  }

  /**
   * Reset filtering state when chart type or well changes
   */
  private resetFilteringState(): void {
    this.isSeriesFilteringEnabled = false;
    this.selectedKeys = 'all';
    this.seriesSelctedParentKeys = new Map<string, string[]>();
  }




  public isChartPropertiesModalVisible: boolean = false;


  showChartProperties() {
    this.isChartPropertiesModalVisible = true;
  }

  submitChartProperties() {
    // this.yAxisMin = this.defaultXAxisConfiguration.min;
    // this.yAxisMax = this.defaultXAxisConfiguration.max
    this.GetAllChartData(this.selectedChartName);
    this.isChartPropertiesModalVisible = false;
  }
  closeChartPropertiesModal() {
    this.isChartPropertiesModalVisible = false;
  }

  isNullOrUndefinedOrBlank(value: string | null | undefined): boolean {
    // Check if value is null or undefined
    if (value === null || value === undefined) {
      return true;
    }

    // Check if value is a string and if it's blank (no characters after trimming)
    if (typeof value === 'string' && value.trim() === '') {
      return true;
    }

    // Handle other cases where value is not null, undefined, or blank
    return false;
  }

  /**
   * Utility method to format values for display in data grid
   * Returns empty string for NaN, null, or undefined values
   * @param value - The value to format
   * @param isXSeries - Whether this is an X-series value (affects decimal precision and unit conversion)
   * @returns Formatted value for display
   */
  formatValueForDisplay(value: any, isXSeries: boolean = false): string {
    if (value === null || value === undefined || (typeof value === 'number' && isNaN(value))) {
      return '';
    }

    let numericValue = typeof value === 'number' ? value : parseFloat(value);
    if (isNaN(numericValue)) {
      return value.toString();
    }

    // For X-series (depth/distance values), values are already converted in processChartData
    // Just format them with appropriate decimal places
    if (isXSeries) {
      const decimalFormat = this.getDecimalFormat(MxSFormatType.MeasuredDepthDistance);
      const decimalPlaces = parseInt(decimalFormat.split('.')[1]) || 2;
      return numericValue.toFixed(decimalPlaces);
    }

    // For Y-series, use axis configuration decimal places for consistency with chart display
    // Use defaultYAxisConfiguration.decimalPlaces if available, otherwise fall back to yAxisDecimal
    const decimalPlaces = this.defaultYAxisConfiguration?.decimalPlaces ?? this.yAxisDecimal;
    return numericValue.toFixed(decimalPlaces);
  }

  /**
   * Synchronous formatting for depth values (for immediate display)
   * This is used for template binding where async operations aren't suitable
   */
  private formatDepthValueSync(value: number): string {
    const currentUnitSystem = this._internalCommonService.selectedWellDataForInternalUser?.UnitSystem ?? 0;
    const decimalFormat = this.getDecimalFormat(MxSFormatType.MeasuredDepthDistance);
    const decimalPlaces = parseInt(decimalFormat.split('.')[1]) || 2;

    // Only apply unit conversion if chart type is not 'Gt vs Hsg' (5) or 'GTotal' (8)
    const shouldApplyConversion = this.selectedChartName !== 5 && this.selectedChartName !== 8;

    // If metric system and conversion should be applied, convert from feet to meters using the service
    if (Number(currentUnitSystem) === 1 && shouldApplyConversion) {
      // Use the existing convertDepthValue method which uses getVariableInfo
      let convertedValue = value; // fallback to original value

      this.convertDepthValue(value, 'English', 'Metric', (serviceConvertedValue) => {
        convertedValue = serviceConvertedValue;
      });

      // Return formatted value with appropriate decimal places
      return convertedValue.toFixed(decimalPlaces);
    }

    // For imperial system or when conversion is not needed, show original values
    return value.toFixed(decimalPlaces);
  }

  /**
   * Async method to convert depth values using UnitsHandlingService
   * This should be used when loading/processing data, not for template display
   */
  private convertDepthValue(value: number, fromUnit: string, toUnit: string, callback: (convertedValue: number) => void): void {
    this._unitsHandlingService.getVariableInfo(value, 'depth', fromUnit, toUnit)
      .pipe(take(1)) // Ensure we only take one value and complete
      .subscribe({
        next: (convertedValue) => {
          if (convertedValue !== null) {
            callback(convertedValue);
          }
        },
        error: (error) => {
          console.warn('Unit conversion failed, using original value:', error);
          callback(value);
        }
      });
  }

  /**
   * Get decimal format using the existing units handling service
   */
  private getDecimalFormat(formatType: any): string {
    const currentWellUnitSystem = Number(this._internalCommonService.selectedWellDataForInternalUser?.UnitSystem ?? 0);
    return this._unitsHandlingService.getDecimalFormat(currentWellUnitSystem, formatType);
  }

  /**
   * Get the appropriate X-axis unit symbol based on the current unit system
   * Only excludes 'Gt vs Hsg' (chart type 5) which uses degree units
   */
  private getXAxisUnitSymbol(originalUnitSymbol: string): string {
    const currentUnitSystem = this._internalCommonService.selectedWellDataForInternalUser?.UnitSystem ?? 0;
    const shouldConvertUnits = this.selectedChartName !== 5;

    // If metric system and chart type supports conversion, convert feet to meters unit symbol
    if (Number(currentUnitSystem) === 1 && shouldConvertUnits) {
      // Convert common depth unit symbols from imperial to metric
      if (originalUnitSymbol === ' (ft)' || originalUnitSymbol === ' ft' || originalUnitSymbol.includes('ft')) {
        return originalUnitSymbol.replace(/ft/g, 'm');
      }
    }

    // Return original unit symbol for imperial system or non-convertible chart types
    return originalUnitSymbol;
  }

  
  private getYAxisUnitSymbol(originalUnitSymbol: string): string {
    const currentUnitSystem = this._internalCommonService.selectedWellDataForInternalUser?.UnitSystem ?? 0;
    const isUncertaintyChart = this.selectedChartName >= 9 && this.selectedChartName <= 12;

    if (Number(currentUnitSystem) === 1 && isUncertaintyChart) {
      if (originalUnitSymbol.includes('ft')) {
        return originalUnitSymbol.replace(/ft/g, 'm');
      }
    }

    if (originalUnitSymbol.includes('°F') || originalUnitSymbol.includes('°C')) {
      if (Number(currentUnitSystem) === 1) {
        return originalUnitSymbol.replace(/°F/g, '°C');
      } else {
        return originalUnitSymbol.replace(/°C/g, '°F');
      }
    }

    return originalUnitSymbol;
  }

  private fahrenheitToCelsius(fahrenheit: number | null): number | null {
    if (fahrenheit === null || fahrenheit === undefined || isNaN(fahrenheit)) {
      return fahrenheit;
    }
    return (fahrenheit - 32) * 5 / 9;
  }

  private celsiusToFahrenheit(celsius: number | null): number | null {
    if (celsius === null || celsius === undefined || isNaN(celsius)) {
      return celsius;
    }
    return celsius * 9 / 5 + 32;
  }

  private isTemperatureSeries(seriesName: string): boolean {
    return seriesName && (seriesName.toLowerCase().includes('temp') || seriesName.toLowerCase().includes('temperature'));
  }

  /**
   * Extract unit symbol from Y-axis title based on yAxisIndex
   * This ensures each series displays its correct unit symbol in the legend
   * For example, in BtDip chart: BtDip series show "nT", Azimuth series show "°"
   * Temperature units are adjusted based on unit system: °F for Imperial (0), °C for Metric (1)
   */
  private getUnitSymbolForYAxis(yAxisIndex: number): string {
    if (!this.axisConfig) {
      return '';
    }

    let axisTitle = '';
    switch (yAxisIndex) {
      case 0:
        axisTitle = this.axisConfig.YaxisTitle || '';
        break;
      case 1:
        axisTitle = this.axisConfig.Y2axisTitle || '';
        break;
      case 2:
        axisTitle = this.axisConfig.Y3axisTitle || '';
        break;
      case 3:
        axisTitle = this.axisConfig.Y4axisTitle || '';
        break;
      default:
        return '';
    }

    // Extract unit symbol from axis title (usually in format "Title (unit)" or "Title unit")
    // Common patterns: "BtDip (nT)", "Azimuth (°)", "Dip °", etc.
    const symbolMatch = axisTitle.match(/\(([^)]+)\)|([°nTg]+)$/);
    let unitSymbol = '';
    if (symbolMatch) {
      unitSymbol = symbolMatch[1] || symbolMatch[2] || '';
    }

    // Handle temperature unit conversion based on unit system
    // UnitSystem: 0 = Imperial (ft), 1 = Metric (m)
    const currentUnitSystem = this._internalCommonService.selectedWellDataForInternalUser?.UnitSystem ?? 0;
    if (unitSymbol.includes('°F') || unitSymbol.includes('°C')) {
      // If unit system is metric (1), show °C; if imperial (0), show °F
      unitSymbol = Number(currentUnitSystem) === 1 ? '°C' : '°F';
    }

    return unitSymbol;
  }

  /**
   * Get unit symbol for a series by looking up its yAxisIndex in the chart configuration
   * Used in series selection tree to show correct unit for each series
   */
  private getUnitSymbolForSeries(seriesName: string): string {
    if (!this.defaultChartConfiguation || !this.axisConfig) {
      return this.axisConfig?.YunitLabel || '';
    }

    // Find the series configuration
    const seriesConfig = this.defaultChartConfiguation.find(c => c.name === seriesName);
    
    if (seriesConfig && seriesConfig.yAxisIndex !== undefined) {
      // Get unit symbol from the correct Y-axis based on yAxisIndex
      return this.getUnitSymbolForYAxis(seriesConfig.yAxisIndex);
    }

    // Fallback to default Y-axis unit label
    return this.axisConfig?.YunitLabel || '';
  }

  getRightSpaceForCharts() {
    if (!Number.isNaN(this.ChartAxisScale2.defaultMin) &&
      !Number.isNaN(this.ChartAxisScale3.defaultMin) &&
      !Number.isNaN(this.ChartAxisScale4.defaultMin)) {
      this.secondYAxisDatazoom = 280,
        this.thirdYAxisDatazoom = 140,
        this.fourthYAxisDatazoom = 30
      return '350px';
    }
    else if (!Number.isNaN(this.ChartAxisScale2.defaultMin) &&
      !Number.isNaN(this.ChartAxisScale3.defaultMin)) {
      this.secondYAxisDatazoom = 170,
        this.thirdYAxisDatazoom = 30
      return '250px';
    }
    else if (!Number.isNaN(this.ChartAxisScale2.defaultMin) ||
      !Number.isNaN(this.ChartAxisScale3.defaultMin) ||
      !Number.isNaN(this.ChartAxisScale4.defaultMin)) {
      this.secondYAxisDatazoom = 40,
        this.thirdYAxisDatazoom = 40,
        this.fourthYAxisDatazoom = 40
      return '120px';
    }
    else {
      return '35px'
    }
  }

  copyDataGridData() {
    // Close context menu and re-enable interactions
    this.enableChartInteractions();
    this.chartContextMenuVisible = false;
    
    let copiedData = '';

    // Include table headers
    copiedData += ' \t'; // Adding a blank header column
    (this.chartXSeriesDataObj || []).forEach((xSeries, index) => {
      if (index > 0) {
        copiedData += '\t'; // add tab for each header except the first one
      }
      // Handle NaN values for headers and apply X-series formatting
      copiedData += this.formatValueForDisplay(xSeries, true);
    });
    copiedData += '\n';

    // Iterate through your data and concatenate it into a string for copying
    this.yseriesDataGridKeyValue.forEach(item => {
      // Escape the key to prevent Excel formula interpretation
      const escapedKey = this.escapeForExcel(item['key']);
      copiedData += escapedKey + '\t'; // assuming you want to separate key and values by tab
      item.value.forEach((value, index) => {
        if (index > 0) {
          copiedData += '\t'; // add tab for each subsequent value in the row
        }
        // Handle NaN values and apply Y-series formatting
        const formattedValue = this.formatValueForDisplay(value, false);
        copiedData += this.escapeForExcel(formattedValue);
      });
      copiedData += '\n'; // new line for each row
    });

    // Now copy 'copiedData' to clipboard or perform any desired action

    // Example of copying to clipboard
    const el = document.createElement('textarea');
    el.value = copiedData;
    document.body.appendChild(el);
    el.select();
    document.execCommand('copy');
    document.body.removeChild(el);

    // Optionally, you can also notify the user that data has been copied
    // using notification or console log
    this._notificationService.success('Data copied to clipboard!', '')
  }

  /**
   * Escape values for Excel to prevent formula interpretation
   * Excel treats cells starting with =, -, +, @ as formulas
   */
  private escapeForExcel(value: string): string {
    if (!value || value === '') {
      return value;
    }
    
    const firstChar = value.charAt(0);
    // If the value starts with characters that Excel interprets as formula, prefix with single quote
    if (firstChar === '=' || firstChar === '-' || firstChar === '+' || firstChar === '@') {
      return "'" + value;
    }
    
    return value;
  }


  allChartInit(ec: ECharts) {
    this.echartsInstance = ec;

    this.echartsInstance.on('mouseout', (params: any) => {
    });

    // Track zoom changes to persist state per chart type
    this.echartsInstance.on('dataZoom', (params: any) => {
      // Skip saving if we're programmatically restoring zoom
      if (this.isRestoringZoom) return;
      
      // Get X-axis start/end from the event params
      if (params.batch && params.batch.length > 0) {
        const zoomData = params.batch[0];
        if (zoomData.start !== undefined && zoomData.end !== undefined) {
          this.currentZoomStart = zoomData.start;
          this.currentZoomEnd = zoomData.end;
        }
      } else if (params.start !== undefined && params.end !== undefined) {
        this.currentZoomStart = params.start;
        this.currentZoomEnd = params.end;
      }
      
      // Save zoom state for current chart type including all Y-axis sliders
      const opt: any = this.echartsInstance.getOption();
      const allDz = opt?.dataZoom?.map((dz: any) => ({ start: dz.start, end: dz.end }));
      this.chartZoomStates[this.selectedChartName] = {
        start: this.currentZoomStart,
        end: this.currentZoomEnd,
        allDataZoom: allDz
      };
      
      // Debounce save using requestAnimationFrame — no setTimeout, auto-coalesces to next frame
      if (this.zoomSaveRafId) cancelAnimationFrame(this.zoomSaveRafId);
      this.zoomSaveRafId = requestAnimationFrame(() => {
        this.zoomSaveRafId = 0;
        this.userStateManager?.save();
      });
    });

    // Apply saved zoom state once ECharts finishes initial render
    const onFinished = () => {
      this.echartsInstance.off('finished', onFinished);
      const savedZoom = this.chartZoomStates[this.selectedChartName];
      if (savedZoom?.allDataZoom) {
        this.isRestoringZoom = true;
        const batch = savedZoom.allDataZoom.map((dz: any, index: number) => ({
          dataZoomIndex: index,
          start: dz.start,
          end: dz.end
        }));
        this.echartsInstance.dispatchAction({ type: 'dataZoom', batch });
        this.isRestoringZoom = false;
      } else if (this.currentZoomStart !== 0 || this.currentZoomEnd !== 100) {
        this.isRestoringZoom = true;
        this.echartsInstance.dispatchAction({
          type: 'dataZoom',
          dataZoomIndex: 0,
          start: this.currentZoomStart,
          end: this.currentZoomEnd
        });
        this.isRestoringZoom = false;
      }
    };
    this.echartsInstance.on('finished', onFinished);

    // Add right-click context menu handler
    this.echartsInstance.on('contextmenu', (params: any) => {
      if (params.componentType === 'series') {
        params.event.event.preventDefault();
        params.event.event.stopPropagation();

        // Immediately update state and trigger change detection
        this.selectedSeriesForContextMenu = params;

        const mouseEvent = params.event.event as MouseEvent;
        this.contextMenuPosition = {
          top: `${mouseEvent.clientY}px`,
          left: `${mouseEvent.clientX}px`
        };

        // Reset checkbox states when context menu opens
        const seriesIndex = params.seriesIndex;
        const currentOption: any = this.echartsInstance.getOption();
        if (currentOption.series && currentOption.series[seriesIndex]) {
          // Set the context menu checkbox to the current state of the clicked series
          this.selectedSeriesPointLabelsState = currentOption.series[seriesIndex].label?.show || false;
        }
        this.isPropertiesChecked = false;

        this.disableChartInteractions();
        this.contextMenuVisible = true;

        // Force immediate change detection
        this.cdr.detectChanges();
      }
    });
  }

  reloadChartZoom() {
    this.echartsInstance.dispatchAction({
      type: 'dataZoom',
      start: 0,
      end: 100
    });
  }

  /**
   * Disable chart interactions when context menu is open
   */
  private disableChartInteractions(): void {
    if (this.echartsInstance) {
      // Only disable tooltip and dataZoom, don't remove event handlers
      // This preserves the internal ECharts event handling
      this.echartsInstance.setOption({
        tooltip: {
          show: false
        },
        dataZoom: [{
          disabled: true
        }, {
          disabled: true
        }]
      });
    }
  }

  /**
   * Re-enable chart interactions when context menu is closed
   */
  private enableChartInteractions(): void {
    if (this.echartsInstance) {
      // Re-enable tooltip and dataZoom
      this.echartsInstance.setOption({
        tooltip: {
          show: true
        },
        dataZoom: [{
          disabled: false
        }, {
          disabled: false
        }]
      });
      // No need to manually re-add handlers - ECharts manages its own events
    }
  }

  /**
   * Get the background color for the current theme
   * Returns the appropriate background color based on the active theme
   */
  private getCurrentThemeBackgroundColor(): string {
    const theme = this.themeService.currentTheme;

    // Theme background colors based on @body-background or @lighter-shade-1 from theme files
    const themeBackgrounds: { [key: string]: string } = {
      'dark': '#1A1B1B',    // @lighter-shade-1 from dark.less
      'default': '#e6e7e7', // @lighter-shade-2 from default.less
      'blue': '#22313a',    // @lighter-shade-1 from blue.less
      'green': '#53817b'    // @lighter-shade-1 from green.less
    };

    return themeBackgrounds[theme] || '#000000'; // Default to black if theme not found
  }

  /**
   * Get the text color for the current theme
   * Returns white for dark themes and black for light themes
   */
  private getCurrentThemeTextColor(): string {
    const theme = this.themeService.currentTheme;

    // Text colors based on @primary-text-color from theme files
    const themeTextColors: { [key: string]: string } = {
      'dark': '#ffffff',    // White text for dark theme
      'default': '#000000', // Black text for light theme
      'blue': '#ffffff',    // White text for blue theme
      'green': '#ffffff'    // White text for green theme
    };

    return themeTextColors[theme] || '#ffffff'; // Default to white if theme not found
  }


  saveOrCopyChart(saveToFile: boolean): void {
    if (this.echartsInstance) {
      // Get current theme background and text colors
      const backgroundColor = this.getCurrentThemeBackgroundColor();
      const textColor = this.getCurrentThemeTextColor();

      const chartDataURL = this.echartsInstance.getDataURL({
        type: 'png',
        pixelRatio: 2,
        backgroundColor: backgroundColor
      });

      const chartImage = new Image();
      chartImage.src = chartDataURL;
      chartImage.onload = () => {
        const canvas = document.createElement('canvas');
        const ctx = canvas.getContext('2d');

        const chartWidth = chartImage.width;
        const chartHeight = chartImage.height;

        const legendItemWidth = 400; // Width for each legend item
        const legendHeight = 30; // Height of each legend row
        const legendPadding = 10; // Padding between legend items
        const legendsPerRow = Math.floor(chartWidth / legendItemWidth);
        const legendRows = Math.ceil(this.legendsNameArr.length / legendsPerRow);
        const legendTotalHeight = legendRows * legendHeight + (legendRows - 1) * legendPadding;

        const canvasWidth = chartWidth;
        const canvasHeight = chartHeight + (this.showLegends ? legendTotalHeight : 0);

        canvas.width = canvasWidth;
        canvas.height = canvasHeight;

        // Set background color for the legends area using current theme
        if (this.showLegends) {
          ctx!.fillStyle = backgroundColor;
          ctx!.fillRect(0, 0, canvasWidth, legendTotalHeight);
        }

        // Draw the legends
        if (this.showLegends) {
          let legendX = 10;
          let legendY = 10; // Initial vertical position for legends

          this.legendsNameArr.forEach((legend, index) => {
            if (index > 0 && index % legendsPerRow === 0) {
              // Move to the next row
              legendX = 10;
              legendY += legendHeight + legendPadding;
            }

            ctx!.fillStyle = legend.color;
            ctx!.fillRect(legendX, legendY, 20, 20);

            ctx!.fillStyle = textColor; // Use theme-appropriate text color
            ctx!.font = '16px Arial';
            ctx!.fillText(`${legend.name} - ${legend.seriesName}`, legendX + 30, legendY + 15);

            legendX += legendItemWidth; // Move to the next legend position
          });
        }

        // Draw the chart below the legends
        ctx?.drawImage(chartImage, 0, legendTotalHeight, chartWidth, chartHeight);

        if (saveToFile) {
          // Save as file
          const link = document.createElement('a');
          link.href = canvas.toDataURL('image/png');
          link.download = 'chart_with_legend.png';
          link.style.display = 'none';
          document.body.appendChild(link);
          link.click();
          document.body.removeChild(link);
          this._notificationService.success('Image saved successfully', '')
        } else {
          // Copy to clipboard
          canvas.toBlob((blob) => {
            navigator.clipboard.write([
              new ClipboardItem({
                [blob.type]: blob
              })
            ]).then(() => {
              this._notificationService.success('Image copied to clipboard', '')
              // Optionally show a success message or perform other actions
            }).catch((error) => {
              this._notificationService.success('Failed to copy image to clipboard', error)
              // Handle clipboard copy error
            });
          }, 'image/png');
        }
      };
    }
  }

  adjustChart(value: number): void {
    const AzimuthChartRangeForType: number[][] = [
      [NaN, NaN],
      [-180, 180],
      [0, 360]
    ];


    const index = this.selectedAzimuthType as number;
    this.drawChart(AzimuthChartRangeForType[index][0], AzimuthChartRangeForType[index][1]);
    
    // Save the selected azimuth type to user state
    this.userStateManager?.save();
  }

  drawChart(min: number, max: number): void {
    // Reset Y-axis scales only, NOT X-axis
    this.ChartAxisScale1.defaultMin = NaN;
    this.ChartAxisScale1.defaultMax = NaN;
    this.ChartAxisScale2.defaultMin = NaN;
    this.ChartAxisScale2.defaultMax = NaN;
    this.ChartAxisScale3.defaultMin = NaN;
    this.ChartAxisScale3.defaultMax = NaN;
    this.ChartAxisScale1.actualMin = NaN;
    this.ChartAxisScale1.actualMax = NaN;
    this.ChartAxisScale2.actualMin = NaN;
    this.ChartAxisScale2.actualMax = NaN;
    this.ChartAxisScale3.actualMin = NaN;
    this.ChartAxisScale3.actualMax = NaN;
    this.ChartAxisScale4.actualMin = NaN;
    this.ChartAxisScale4.actualMax = NaN;
    this.ChartAxisScale4.defaultMin = NaN;
    this.ChartAxisScale4.defaultMax = NaN;

    // Store current X-axis configuration before processing
    const currentXAxisMin = this.defaultXAxisConfiguration.min;
    const currentXAxisMax = this.defaultXAxisConfiguration.max;

    let xseries = [];
    let yseries = [];
    for (let i = 0; i < this.chartSeriesDataObj.length; i++) {
      const element = this.chartSeriesDataObj[i];
      element.data.forEach(dataPoint => {
        xseries.push(dataPoint[0]); // 0-index values (depth - X axis)
        yseries.push(dataPoint[1]); // 1-index values (azimuth - Y axis)
      });
      const updatedYseries = AzimuthSmoothingService.azimuthSmooth(yseries, min, max);
      element.yAxisIndex = 0;
      if (element.yAxisIndex === 0) {
        this.getYScaleValue(updatedYseries, 0);
      }


      let index = 0;

      const element2 = this.chartSeriesDataObj[i];
      element2.data.forEach(dataPoint => {
        dataPoint[1] = updatedYseries[index]; // Update y-value with smoothed data
        index++;
      });

      // Update data grid values to match the smoothed azimuth values
      const seriesName = element2.name;
      // Try to find with current name first (chart name with dashes)
      let dataGridEntry = this.yseriesDataGridKeyValue.find(item => item.key === seriesName);
      
      // If not found, try matching with underscores converted back
      // Chart names have underscores replaced with dashes (e.g., "Run1-Az-RSS")
      // Data grid names keep underscores (e.g., "Run1-Az_RSS")
      if (!dataGridEntry) {
        // Try to intelligently convert back by checking variations
        // Split by dash, find parts with series names, and try underscore variants
        dataGridEntry = this.yseriesDataGridKeyValue.find(item => {
          // Compare by replacing underscores with dashes in data grid key
          return item.key.replace(/_/g, '-') === seriesName;
        });
      }
      
      if (dataGridEntry) {
        // Map the smoothed Y values to the unified X-axis for data grid
        const xValuesForSeries = element2.data.map(dp => dp[0]); // Extract X values from chart data
        const mappedSmoothedYValues = this.mapYValuesToUnifiedXAxis(
          xValuesForSeries,
          updatedYseries,
          this.chartXSeriesDataObj // Use component-scoped data
        );
        dataGridEntry.value = mappedSmoothedYValues;
      }

      xseries = [];
      yseries = [];


    }
    this.axisConfig.Ymin = NaN;
    this.axisConfig.Ymax = NaN;
    let chartsData = [this._internalCommonService.selectedWellDataForInternalUser.AllChartData[this.selectedChartName]];
    this.calculateYAxisScaleValues(chartsData[0]);

    // Restore X-axis configuration after calculateYAxisScaleValues
    // to prevent depth axis from being recalculated
    this.defaultXAxisConfiguration.min = currentXAxisMin;
    this.defaultXAxisConfiguration.max = currentXAxisMax;

    // Refresh the formatted grid data to reflect the smoothed azimuth values
    this.preFormatGridData();

    // Preserve series filtering state during azimuth smoothing
    const savedFilteringEnabled = this.isSeriesFilteringEnabled;
    const savedSelectedKeys = this.selectedKeys;
    const savedSeriesSelectedParentKeys = new Map(this.seriesSelctedParentKeys);
    
    this.generateSeriesTreeViewData(true, savedFilteringEnabled);
    
    // Restore series filtering state after regeneration
    this.isSeriesFilteringEnabled = savedFilteringEnabled;
    this.selectedKeys = savedSelectedKeys;
    this.seriesSelctedParentKeys = savedSeriesSelectedParentKeys;
    
    this.GetAllChartData(this.selectedChartName);
  }

  toggleFullscreen() {
    this.isFullscreen = !this.isFullscreen;
    
    // Emit fullscreen state change through service
    this._internalCommonService.chartsFullscreenChanged.emit(this.isFullscreen);
    
    // Force full re-render by toggling data grid visibility
    if (this.isDataGridVisible) {
      const wasVisible = this.isDataGridVisible;
      this.isDataGridVisible = false;
      this.cdr.detectChanges();
      
      setTimeout(() => {
        this.isDataGridVisible = wasVisible;
        this.initializeSplitHeights();
        this.cdr.detectChanges();
        
        // Resize chart after data grid is restored
        if (this.echartsInstance) {
          this.echartsInstance.resize();
        }
      }, 50);
    }
    
    // Resize chart for fullscreen transition
    setTimeout(() => {
      if (this.echartsInstance) {
        this.echartsInstance.resize();
      }
    }, 100);

    // Final resize after CSS animation completes
    setTimeout(() => {
      if (this.echartsInstance) {
        this.echartsInstance.resize();
      }
    }, 450);
  }

  getXandYSeriesData(series: any) {

  }
  isSelectDisabled(): boolean {
    return this.selectedChartName !== 0;
  }

  trackByValue(index: number, item: any): any {
    return item.value; // or another unique identifier
  }

  containsService(runService: MxSSolutionService, solutionService: MxSSolutionService): boolean {
    // Import the function from the enum file to maintain consistency
    return containsService(runService, solutionService);
  }

  getMappingSolutionServiceFromGroup(solutionServiceGroup: SolutionServiceGroup): MxSSolutionService {
    if (solutionServiceGroup === SolutionServiceGroup.IFR1) {
      return MxSSolutionService.MFMIFR;
    }
    if (solutionServiceGroup === SolutionServiceGroup.IFR2) {
      return MxSSolutionService.MFMIIFR;
    }

    return MxSSolutionService.MFM;
  }

  ifCurrentSeriesMatchService(
    seriesConfiguration: any,
    run: Run,
    solutionServiceGroup: SolutionServiceGroup
  ): boolean {

    // Step 1: Get all mapped services for the group
    const mappedServices = this.getMappingSolutionServiceFromGroup(solutionServiceGroup);

    // Step 2: Check if there is any matching solution
    const hasMatchingSolution = run.Solutions.some(solution => {
      // a. Check if the solution's service is in the mapped services
      const isServiceMapped = this.containsService(solution.Service, mappedServices);
      // b. Get corrected surveys for this solution
      const correctedSurveys = this.getCorrectedSurveysForSolution(solution, run.RawSurveys || []);

      // c. Check if any corrected survey is a processed survey
      const hasProcessedSurvey = correctedSurveys.some(survey => this.isProcessedSurvey(survey, false));

      // All conditions must be met
      return isServiceMapped && hasProcessedSurvey;
    });

    // Step 3: Check if the series configuration group matches the input group
    const groupFromConfig = this.mapNumberToSolutionServiceGroup(seriesConfiguration.SolutionServiceGroup);
    const isGroupMatching = groupFromConfig === solutionServiceGroup;

    // Final return: both conditions must be true
    return hasMatchingSolution && isGroupMatching;
  }

  ifCurrentSeriesMatchServices(seriesConfiguration: any, run: Run): boolean {
    const solutionServiceGroups: SolutionServiceGroup[] = [
      SolutionServiceGroup.MFM,
      SolutionServiceGroup.IFR1,
      SolutionServiceGroup.IFR2
    ];

    return solutionServiceGroups.some(service =>
      this.ifCurrentSeriesMatchService(seriesConfiguration, run, service)
    );
  }

  setSeriesVisibility(seriesConfiguration: any | null, run: Run | null, yseriesName: string): boolean {
    const value = this.mapNumberToSolutionServiceGroup(seriesConfiguration.SolutionServiceGroup)
    if (
      !seriesConfiguration ||
      value === SolutionServiceGroup.All
    ) {
      return true;
    }

    if (!run || !run.Solutions || run.Solutions.length === 0) {
      return false;
    }

    seriesConfiguration.Hidden = true;
    if (this.ifCurrentSeriesMatchServices(seriesConfiguration, run)) {
      if (
        this.checkIfBtotalOrDipChart(seriesConfiguration) ||
        this.checkIfBhAndBvChart(seriesConfiguration)
      ) {
        seriesConfiguration.Hidden = true;
      } else {
        seriesConfiguration.Hidden = false;
        return true;
      }
    }
    if (seriesConfiguration.Hidden = true) {

    }

    return false;
  }


  checkIfBhAndBvChart(seriesConfiguration: any): boolean {
    return MxSAppConstants.BhandBv.includes(seriesConfiguration.GroupName) &&
      !MxSAppConstants.BhandBv.includes('Measured');
  }



  checkIfBtotalOrDipChart(seriesConfiguration: any): boolean {
    const groupName = seriesConfiguration.GroupName;
    const isDipChart = groupName === MxSAppConstants.Dip;
    const isBTotalChart = groupName === MxSAppConstants.BTotal;
    const value = this.mapNumberToSolutionServiceGroup(seriesConfiguration.SolutionServiceGroup)
    if (isDipChart || isBTotalChart) {
      const suffix = isDipChart ? 'Dip' : 'Bt';
      const expectedEnding = `${value} ${suffix}`;
      return seriesConfiguration.name.endsWith(expectedEnding);
    }

    return false;
  }

  mapNumberToSolutionServiceGroup(value: number): SolutionServiceGroup | undefined {
    const mapping: { [key: number]: SolutionServiceGroup } = {
      0: SolutionServiceGroup.All,
      1: SolutionServiceGroup.MFM,
      2: SolutionServiceGroup.IFR1,
      3: SolutionServiceGroup.IFR2
    };
    return mapping[value];
  }
  setupGroupName(seriesConfiguration: any | null): void {
    if (!seriesConfiguration) {
      return;
    }

    if (!seriesConfiguration.GroupName || seriesConfiguration.GroupName.trim() === '') {
      seriesConfiguration.GroupName = this.getSelectedChartName();
    }
  }




  public chartHeight: number = 600;
  private _isComponentDestroyed: boolean = false;
  private _resizeRafId: number = 0;

  async updateScrollDimensions() {
    // Bail out if the view is gone or being torn down to avoid running change
    // detection on a destroyed view (would throw ViewDestroyedError).
    if (this._isComponentDestroyed) {
      return;
    }
    const hostEl = this._hostElementRef?.nativeElement as HTMLElement | undefined;
    if (hostEl && !hostEl.isConnected) {
      // Host detached (e.g. user switched away from the Charts tab). Skip.
      return;
    }

    // Prefer measuring the actual available space from the chart host's parent
    // (.tab-content). This adapts dynamically when the dashboard panel is
    // resized via the splitter, instead of relying on fixed pixel offsets that
    // become wrong as soon as the user drags the panel.
    let scrollHeight = 0;
    const tabContentEl = hostEl?.closest('.tab-content') as HTMLElement | null;
    const containerEl = tabContentEl ?? (hostEl?.parentElement as HTMLElement | null);

    if (containerEl && containerEl.clientHeight > 100) {
      // Subtract the actual page-header height (rendered inside chart-container-wrapper)
      // so the chart-wrapper exactly fills the remaining space.
      const pageHeaderEl = hostEl?.querySelector('nz-page-header') as HTMLElement | null;
      const headerOffset = pageHeaderEl ? pageHeaderEl.offsetHeight + 6 : 56;
      scrollHeight = containerEl.clientHeight - headerOffset;
    } else {
      // Fallback: derive from the host's bounding rect so the chart still fills
      // the remaining viewport space below whatever is above it (dashboard panel,
      // tab buttons, etc.).
      const wellPageDiv = document.getElementById('wellPageDiv');
      const contentDivHeight = wellPageDiv ? wellPageDiv.clientHeight : window.innerHeight;
      if (hostEl && hostEl.isConnected) {
        const rect = hostEl.getBoundingClientRect();
        const wellRect = wellPageDiv ? wellPageDiv.getBoundingClientRect() : { top: 0 } as DOMRect;
        const topOffset = Math.max(0, rect.top - wellRect.top);
        const pageHeaderEl = hostEl.querySelector('nz-page-header') as HTMLElement | null;
        const headerOffset = pageHeaderEl ? pageHeaderEl.offsetHeight + 6 : 56;
        scrollHeight = contentDivHeight - topOffset - headerOffset;
      } else {
        // Last-resort static fallback (preserves old behavior)
        const dashboardCardCount = this._internalCommonService.internalUserdashboardCardCount;
        const storedSettings = localStorage.getItem('uiSettings') ? JSON.parse(localStorage.getItem('uiSettings')) : null;
        if (dashboardCardCount > 0 && storedSettings) {
          const dashboardView = storedSettings.dashboardView;
          if (dashboardView === 'Top' || dashboardView === 'Bottom') {
            scrollHeight = contentDivHeight - 280;
          } else {
            scrollHeight = contentDivHeight - 80;
          }
        } else {
          scrollHeight = contentDivHeight - 80;
        }
      }
    }

    const previousChartHeight = this.chartHeight;
    const newChartHeight = Math.max(scrollHeight, 200);

    // No-op when nothing changed - avoids needless change detection / resize churn.
    if (newChartHeight === previousChartHeight) {
      return;
    }
    this.chartHeight = newChartHeight;

    // Re-balance the chart/data-grid splitter when the available height changes,
    // preserving the previous chart-vs-grid ratio if possible.
    if (this.isDataGridVisible && !this.isFullscreen) {
      const previousTotal = (this.chartSplitHeight || 0) + (this.dataGridSplitHeight || 0) + 6;
      const ratio = previousTotal > 0 ? (this.chartSplitHeight / previousTotal) : 0.6;
      const available = this.chartHeight;
      let newChartSplit = Math.floor(available * ratio);
      let newGridSplit = available - newChartSplit - 6;
      if (newChartSplit < this.minChartHeight) {
        newChartSplit = this.minChartHeight;
        newGridSplit = available - newChartSplit - 6;
      }
      if (newGridSplit < this.minDataGridHeight) {
        newGridSplit = this.minDataGridHeight;
        newChartSplit = available - newGridSplit - 6;
      }
      if (newChartSplit > 0 && newGridSplit > 0) {
        this.chartSplitHeight = newChartSplit;
        this.dataGridSplitHeight = newGridSplit;
      }
    }

    if (this._isComponentDestroyed) {
      return;
    }
    try {
      this.cdr.detectChanges();
    } catch {
      // View was destroyed between guard and detectChanges - safe to ignore.
      return;
    }

    // Resize the ECharts instance so the chart canvas actually fills the new
    // container size (otherwise the X-axis can be cropped after a drag-resize).
    // Coalesce multiple rapid calls into a single rAF to avoid layout thrash.
    if (this._resizeRafId) {
      cancelAnimationFrame(this._resizeRafId);
    }
    this._resizeRafId = requestAnimationFrame(() => {
      this._resizeRafId = 0;
      if (this._isComponentDestroyed || !this.echartsInstance) {
        return;
      }
      try {
        this.echartsInstance.resize();
      } catch {
        // Instance may have been disposed; ignore.
      }
    });
  }

  private convertFeetToMetric(chartsData: any): Promise<any> {
    return new Promise((resolve, reject) => {
      const conversionPromises: Promise<void>[] = [];

      // Convert XAxisSeries from feet to metric using UnitsHandlingService
      const xAxisPromise = new Promise<void>((resolveXAxis) => {
        const xAxisConversions = chartsData[0].XAxisSeries.map((data: number) => {
          return new Promise<number>((resolveConversion) => {
            this._unitsHandlingService.getVariableInfo(data, 'depth', 'English', 'Metric')
              .pipe(take(1))
              .subscribe({
                next: (convertedValue) => {
                  resolveConversion(convertedValue !== null ? convertedValue : data);
                },
                error: () => {
                  resolveConversion(data); // Fallback to original value
                }
              });
          });
        });

        Promise.all(xAxisConversions).then((convertedValues) => {
          chartsData[0].XAxisSeries = convertedValues;
          resolveXAxis();
        });
      });

      conversionPromises.push(xAxisPromise);

      // Convert Y-axis values for uncertainty charts (9-12)
      const isUncertaintyChart = this.selectedChartName >= 9 && this.selectedChartName <= 12;
      if (isUncertaintyChart && chartsData[0].YAxisSeries) {
        chartsData[0].YAxisSeries.forEach((series: any) => {
          if (series.data && Array.isArray(series.data)) {
            const yAxisPromise = new Promise<void>((resolveYAxis) => {
              const yAxisConversions = series.data.map((yValue: number | null) => {
                return new Promise<number | null>((resolveConversion) => {
                  if (yValue === null || yValue === undefined) {
                    resolveConversion(null);
                    return;
                  }

                  this._unitsHandlingService.getVariableInfo(yValue, 'depth', 'English', 'Metric')
                    .pipe(take(1))
                    .subscribe({
                      next: (convertedValue) => {
                        resolveConversion(convertedValue !== null ? convertedValue : yValue);
                      },
                      error: () => {
                        resolveConversion(yValue);
                      }
                    });
                });
              });

              Promise.all(yAxisConversions).then((convertedData) => {
                series.data = convertedData;
                resolveYAxis();
              });
            });

            conversionPromises.push(yAxisPromise);
          }
        });
      }

      // Convert XSeriesBasedOnRun from feet to metric using UnitsHandlingService
      for (const chartName in chartsData[0].XSeriesBasedOnRun) {
        if (chartsData[0].XSeriesBasedOnRun.hasOwnProperty(chartName)) {
          const runs = chartsData[0].XSeriesBasedOnRun[chartName];

          for (const runNumber in runs) {
            if (runs.hasOwnProperty(runNumber)) {
              const runPromise = new Promise<void>((resolveRun) => {
                const runConversions = runs[runNumber].map((data: number | null) => {
                  if (data === null) {
                    return Promise.resolve(null);
                  }

                  return new Promise<number | null>((resolveConversion) => {
                    this._unitsHandlingService.getVariableInfo(data, 'depth', 'English', 'Metric')
                      .pipe(take(1))
                      .subscribe({
                        next: (convertedValue) => {
                          resolveConversion(convertedValue !== null ? convertedValue : data);
                        },
                        error: () => {
                          resolveConversion(data); // Fallback to original value
                        }
                      });
                  });
                });

                Promise.all(runConversions).then((convertedValues) => {
                  runs[runNumber] = convertedValues;
                  resolveRun();
                });
              });

              conversionPromises.push(runPromise);
            }
          }
        }
      }

      // Wait for all conversions to complete
      Promise.all(conversionPromises)
        .then(() => {
          resolve(chartsData);
        })
        .catch((error) => {
          console.error('Error converting feet to metric:', error);
          reject(error);
        });
    });
  }

  closeContextMenu(): void {
    this.enableChartInteractions();
    this.contextMenuVisible = false;
    this.selectedSeriesForContextMenu = null;
  }

  toggleSeriesPointLabels(): void {
    if (!this.selectedSeriesForContextMenu) return;

    const seriesIndex = this.selectedSeriesForContextMenu.seriesIndex;
    if (this.echartsInstance) {
      // Get current option
      const currentOption: any = this.echartsInstance.getOption();

      if (currentOption.series && currentOption.series[seriesIndex]) {
        // Update the specific series label directly
        currentOption.series[seriesIndex].label = {
          show: this.selectedSeriesPointLabelsState,
          position: 'top',
          distance: 5,
          fontSize: 9,
          formatter: (params: any) => {
            return params.data[1]?.toFixed(2) || '';
          },
          backgroundColor: 'rgba(40, 40, 40, 0.8)',
          borderRadius: 3,
          padding: [2, 4],
          color: '#ffffff',
          borderColor: 'rgba(255, 255, 255, 0.2)',
          borderWidth: 1,
          overflow: 'break'
        };

        // Enable label layout to prevent overlap
        currentOption.series[seriesIndex].labelLayout = {
          hideOverlap: true
        };

        this.echartsInstance.setOption(currentOption, {
          notMerge: true,
          lazyUpdate: false
        });

        // Also update chartSeriesDataObj to keep in sync
        if (this.chartSeriesDataObj[seriesIndex]) {
          this.chartSeriesDataObj[seriesIndex].label = currentOption.series[seriesIndex].label;
          this.chartSeriesDataObj[seriesIndex].labelLayout = currentOption.series[seriesIndex].labelLayout;
        }
        
        // Update the checkbox if properties modal is open for this series
        if (this.isSeriesPropertiesModalVisible && this.seriesPropertiesData.seriesIndex === seriesIndex) {
          this.seriesPropertiesData.pointLabels = this.selectedSeriesPointLabelsState;
        }
        
        // Store the label state in customSeriesProperties for this series
        const seriesName = currentOption.series[seriesIndex]?.name || '';
        if (seriesName) {
          const existingProps = this.customSeriesProperties.get(seriesName) || {};
          this.customSeriesProperties.set(seriesName, {
            ...existingProps,
            pointLabels: this.selectedSeriesPointLabelsState
          });
        }
        
        // Save state to persist per-well
        this.userStateManager?.save();
        
        // Trigger change detection
        this.cdr.detectChanges();
      }
    }

    this.closeContextMenu();
  }

  showSeriesProperties(): void {
    if (!this.selectedSeriesForContextMenu) return;

    const seriesIndex = this.selectedSeriesForContextMenu.seriesIndex;
    const seriesName = this.selectedSeriesForContextMenu.seriesName;

    this.isSeriesPropertiesModalVisible = true;

    if (this.echartsInstance) {
      const option = this.echartsInstance.getOption();
      const series: any = option['series'];

      if (series && series[seriesIndex]) {
        const currentSeries = series[seriesIndex];

        // Populate modal data with current series properties
        this.seriesPropertiesData = {
          seriesName: seriesName,
          seriesIndex: seriesIndex,
          pointLabels: currentSeries.label?.show || false,
          showPumpStatus: false,
          lineColor: currentSeries.lineStyle?.color || '#ffffff',
          lineStyle: currentSeries.lineStyle?.type || 'solid',
          lineWeight: currentSeries.lineStyle?.width || 1,
          markerShape: this.getMarkerShape(currentSeries.symbol),
          markerSize: currentSeries.symbolSize || 6
        };

        // Store original properties for default reset
        this.originalSeriesProperties = {
          lineColor: currentSeries.lineStyle?.color || '#ffffff',
          lineStyle: currentSeries.lineStyle?.type || 'solid',
          lineWeight: currentSeries.lineStyle?.width || 1,
          markerShape: this.getMarkerShape(currentSeries.symbol),
          markerSize: currentSeries.symbolSize || 6,
          pointLabels: currentSeries.label?.show || false,
          showPumpStatus: false
        };

        // Force immediate change detection
        this.cdr.detectChanges();
      }
    }

    this.closeContextMenu();
  }


  getMarkerShape(symbol: string): string {
    if (!symbol || symbol === 'none') return 'none';

    const symbolMap: { [key: string]: string } = {
      'none': 'none',
      'circle': 'circle',
      'rect': 'rect',
      'roundRect': 'rect',
      'triangle': 'triangle',
      'diamond': 'diamond',
      'cross': 'cross',
      'diagonalCross': 'diagonalCross',
      'star4': 'star4',
      'star8': 'star8'
    };

    return symbolMap[symbol] || 'circle';
  }

  getEchartsSymbol(shape: string): string {
    const shapeMap: { [key: string]: string } = {
      'none': 'none',
      'circle': 'circle',
      'rect': 'rect',
      'box': 'rect',
      'triangle': 'triangle',
      'diamond': 'diamond',
      'cross': 'path://M-0.5,-0.5 L0.5,0.5 M0.5,-0.5 L-0.5,0.5',
      'diagonalCross': 'path://M-0.7,-0.7 L0.7,0.7 M0.7,-0.7 L-0.7,0.7',
      'star4': 'path://M0,1 L0.22,0.22 L1,0 L0.22,-0.22 L0,-1 L-0.22,-0.22 L-1,0 L-0.22,0.22 Z',
      'star8': 'path://M0,1 L0.15,0.15 L1,0.15 L0.3,0.3 L0.45,1 L0,0.5 L-0.45,1 L-0.3,0.3 L-1,0.15 L-0.15,0.15 L0,1 L0.15,-0.15 L1,-0.15 L0.3,-0.3 L0.45,-1 L0,-0.5 L-0.45,-1 L-0.3,-0.3 L-1,-0.15 L-0.15,-0.15 Z'
    };

    return shapeMap[shape] || 'circle';
  }

  closeSeriesPropertiesModal(): void {
    this.isSeriesPropertiesModalVisible = false;
    this.isPropertiesChecked = false;
  }

  applySeriesPropertiesChanges(): void {
    if (this.seriesPropertiesData.seriesIndex === undefined || this.seriesPropertiesData.seriesIndex === null) return;

    const seriesIndex = this.seriesPropertiesData.seriesIndex;

    if (this.echartsInstance) {
      const currentOption: any = this.echartsInstance.getOption();

      if (currentOption.series && currentOption.series[seriesIndex]) {
        currentOption.series[seriesIndex].lineStyle = {
          ...currentOption.series[seriesIndex].lineStyle,
          color: this.seriesPropertiesData.lineColor,
          type: this.seriesPropertiesData.lineStyle,
          width: this.seriesPropertiesData.lineWeight
        };

        currentOption.series[seriesIndex].itemStyle = {
          ...currentOption.series[seriesIndex].itemStyle,
          color: this.seriesPropertiesData.lineColor
        };

        currentOption.series[seriesIndex].symbol = this.getEchartsSymbol(this.seriesPropertiesData.markerShape);
        currentOption.series[seriesIndex].symbolSize = this.seriesPropertiesData.markerSize;

        currentOption.series[seriesIndex].label = {
          show: this.seriesPropertiesData.pointLabels,
          position: 'top',
          distance: 4,
          fontSize: 8,
          formatter: (params: any) => {
            return params.data[1]?.toFixed(2) || '';
          },
          backgroundColor: 'rgba(40, 40, 40, 0.8)',
          borderRadius: 3,
          padding: [2, 4],
          color: '#ffffff',
          borderColor: 'rgba(255, 255, 255, 0.2)',
          borderWidth: 1,
          overflow: 'break'
        };

        currentOption.series[seriesIndex].labelLayout = {
          hideOverlap: true
        };

        this.echartsInstance.setOption(currentOption, {
          notMerge: true,
          lazyUpdate: false
        });
      }

      if (this.chartSeriesDataObj && this.chartSeriesDataObj[seriesIndex]) {
        this.chartSeriesDataObj[seriesIndex].lineStyle = {
          ...this.chartSeriesDataObj[seriesIndex].lineStyle,
          color: this.seriesPropertiesData.lineColor,
          type: this.seriesPropertiesData.lineStyle,
          width: this.seriesPropertiesData.lineWeight
        };
        this.chartSeriesDataObj[seriesIndex].itemStyle = {
          ...this.chartSeriesDataObj[seriesIndex].itemStyle,
          color: this.seriesPropertiesData.lineColor
        };
        this.chartSeriesDataObj[seriesIndex].symbol = this.getEchartsSymbol(this.seriesPropertiesData.markerShape);
        this.chartSeriesDataObj[seriesIndex].symbolSize = this.seriesPropertiesData.markerSize;
        let seriesName = this.chartSeriesDataObj[seriesIndex].name;
        if (seriesName) {
          this.customSeriesProperties.set(seriesName, {
            lineColor: this.seriesPropertiesData.lineColor,
            lineStyle: this.seriesPropertiesData.lineStyle,
            lineWeight: this.seriesPropertiesData.lineWeight,
            markerShape: this.seriesPropertiesData.markerShape,
            markerSize: this.seriesPropertiesData.markerSize,
            pointLabels: this.seriesPropertiesData.pointLabels,
            showPumpStatus: this.seriesPropertiesData.showPumpStatus
          });
        }
      }

      this.updateLegendProperties(seriesIndex);
      
      // Save state to persist per-well
      this.userStateManager?.save();
    }
  }

  applySeriesProperties(): void {
    this.applySeriesPropertiesChanges();
    this.closeSeriesPropertiesModal();
  }

  applySeriesPropertiesOnly(): void {
    this.applySeriesPropertiesChanges();
  }

  updateLegendProperties(seriesIndex: number): void {
    if (this.legendsNameArr && this.legendsNameArr[seriesIndex]) {
      this.legendsNameArr[seriesIndex].color = this.seriesPropertiesData.lineColor;
      this.legendsNameArr[seriesIndex].width = this.seriesPropertiesData.lineWeight;
      this.legendsNameArr[seriesIndex].lineStyleType = this.seriesPropertiesData.lineStyle;
      this.legendsNameArr[seriesIndex].symbol = this.getEchartsSymbol(this.seriesPropertiesData.markerShape);
      this.legendsNameArr[seriesIndex].symbolSize = this.seriesPropertiesData.markerSize;
      this.cdr.detectChanges();
    }
  }

  setDefaultSeriesProperties(): void {
    this.seriesPropertiesData.lineColor = this.originalSeriesProperties.lineColor;
    this.seriesPropertiesData.lineStyle = this.originalSeriesProperties.lineStyle;
    this.seriesPropertiesData.lineWeight = this.originalSeriesProperties.lineWeight;
    this.seriesPropertiesData.markerShape = this.originalSeriesProperties.markerShape;
    this.seriesPropertiesData.markerSize = this.originalSeriesProperties.markerSize;
    this.seriesPropertiesData.pointLabels = this.originalSeriesProperties.pointLabels;
    this.seriesPropertiesData.showPumpStatus = this.originalSeriesProperties.showPumpStatus;
    this.cdr.detectChanges();
  }

}


function mergeArrays(arr1: number[], arr2: (number | null)[]): (number | null)[][] {
  const merged: (number | null)[][] = [];
  const minLength = Math.min(arr1.length, arr2.length);
  for (let i = 0; i < minLength; i++) {
    merged.push([arr1[i], arr2[i]]);
  }
  return merged;
}

export class Tree {
  Grandparent: string;
  GrandParentChecked: boolean;
  ParentChecked: boolean;
  Parent: string;
  child: string[] = [];
}

