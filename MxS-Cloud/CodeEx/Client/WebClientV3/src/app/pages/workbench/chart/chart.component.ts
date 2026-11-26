import { Component, Input, OnInit, OnChanges, OnDestroy, SimpleChanges, ViewChild, HostListener, ChangeDetectorRef } from '@angular/core';
import { CommunicationService } from 'src/app/services/communication.service';
import * as _ from 'lodash';
import { forkJoin, Subject, takeUntil } from 'rxjs';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { WbChartPropertiesComponent } from './wb-chart-properties/wb-chart-properties.component';
import type { EChartsOption, ECharts } from 'echarts';
import { Well } from 'src/app/models/Well';
import { FormGroup, FormsModule } from '@angular/forms';
import { WorkbenchService } from '../workbench.service';
import { CommonModule } from '@angular/common';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzDividerModule } from 'ng-zorro-antd/divider';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NGX_ECHARTS_CONFIG, NgxEchartsModule } from 'ngx-echarts';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzGridModule } from 'ng-zorro-antd/grid';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { NzMessageModule } from 'ng-zorro-antd/message';
import { NzMessageService } from 'ng-zorro-antd/message';
import { ThemeService } from 'src/app/services/theme.service';
import { AzimuthSmoothingService } from 'src/app/services/AzimuthSmoothingService ';
import { UnitLabelPipe } from 'src/app/pipes/unit-label.pipe';
import { MxSIcarusSolution } from 'src/app/enums/MxSIcarusSolution';
import { MxSCazandraSolution } from 'src/app/enums/MxSCazandraSolution';
import { CommonService } from 'src/app/services/common.service';
import { DraggableModalDirective } from 'src/app/directives/draggable-modal.directive';

interface MatrixColumn {
  key: string;
  name: string;
  rawData: number;
  isHighlight?: boolean;
}

interface MatrixDataCell {
  data: string;
  rawValue: number;
  seriesName: string;
  xValue: number;
  decimal: number;
  isHighlight?: boolean;
}

interface MatrixRow {
  seriesName: string;
  values: string[];
  rawValues: number[];
  xValues: number[];
}

@Component({
  selector: 'app-chart',
  standalone: true,
  imports: [CommonModule, NzSelectModule, NzDividerModule, FormsModule, NzModalModule, NzButtonModule, NgxEchartsModule, NzTableModule, NzGridModule, WbChartPropertiesComponent, NzIconModule, NzCheckboxModule, NzInputNumberModule, NzMessageModule, DraggableModalDirective],
  providers: [
    {
      provide: NGX_ECHARTS_CONFIG,
      useValue: {
        echarts: () => import('echarts')
      }
    }
  ],
  templateUrl: './chart.component.html',
  styleUrls: ['./chart.component.less'],
})
export class ChartComponent implements OnInit, OnChanges, OnDestroy {
  private unitLabelPipe = new UnitLabelPipe();
  public matrixColumns: MatrixColumn[] = [];
  public matrixDataRows: MatrixRow[] = [];
  private matrixData: Map<string, Map<string, MatrixDataCell>> = new Map();
  public highlightedCells: Set<string> = new Set();
  public currTabData: any;
  // Store selectedChart per tab to prevent cross-tab interference
  private selectedChartPerTab: Map<string, number> = new Map();
  // Store zoom state per tab+chart to preserve zoom level across process/series changes
  private zoomStatePerTab: Map<string, any> = new Map();
  // Store legend visibility per tab+chart (in-memory only, resets on workbench open)
  private legendVisibilityPerTab: Map<string, boolean> = new Map();
  // Store autoScale state per tab+chart (in-memory only, resets on workbench open)
  private autoScalePerTab: Map<string, boolean> = new Map();
  // Store point label state per tab+chart (in-memory only, resets on workbench open)
  private pointLabelPerTab: Map<string, boolean> = new Map();
  // Store axis settings per tab+chart to preserve General Properties values across process clicks
  private axisSettingsPerTab: Map<string, {
    xAxisMin: number | null; xAxisMax: number;
    yAxisMin: number; yAxisMax: number;
    xAxisStep: number | null; yAxisStep: number | null;
    setYAxisMin: boolean;
  }> = new Map();
  public selectedChart = 1;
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
  private xAxisStyleValue: string = '1';
  private xAxisWeightValue: string = '1';
  private yAxisStyleValue: string = '1';
  private yAxisWeightValue: string = '1';
  public dropdownList: any;
  public selectedWellData: Well = new Well();
  public chartLegendList: any[] = [];
  public isSettingsVisible = false;
  public chartInstance: ECharts;
  public options: EChartsOption;
  public showLegend: boolean = true;
  public showToolbar: boolean = true; // Will be loaded per-tab in ngOnInit/ngOnChanges
  public autoScaleWithQC: boolean = false;
  public currentZoomStart = 0;
  public currentZoomEnd = 25;
  public xAxisMin: number | null;
  public xAxisMax: number = -Infinity;
  public xAxisStep: number | null;
  public yAxisStep: number | null;
  private showXInterlaced: boolean = false;
  public setYAxisMin = false;
  public yAxisMin: number = Infinity;
  public yAxisMax: number = -Infinity;
  public xAxisDecimal: number = 2;
  public yAxisDecimal: number = 2;
  private showYInterlaced: boolean = false;
  public showPointLabel: boolean = false;
  public showPumpStatus: boolean = false;
  public xAxisInterlacedColor = 'rgba(200, 200, 200, 0.3)';
  public yAxisInterlacedColor = 'rgba(200, 200, 200, 0.3)';
  public chartData: any;

  public maxXDecimalPlaces = 0;
  public maxYDecimalPlaces = 0;
  public dataGrid: any;
  public dataSeriesGridName: any;
  public isViewDataGridModalVisible = false;
  
  // Resizable heights
  public chartHeight: number = 400;
  public dataGridHeight: number = 300;
  public dataGridTableHeight: number = 250;
  private isDraggingSplitter: boolean = false;
  private startY: number = 0;
  private startChartHeight: number = 0;
  private startDataGridHeight: number = 0;
  private previousUnitSystem: number | null = null; // Track unit system changes for data grid
  private destroy$ = new Subject<void>();
  private unitSystemIntervalId: any = null;
  
  // Series Selection Properties
  public isViewSeriesSelectionModalVisible = false;
  public availableSeries: { name: string, selected: boolean, color: string, yAxisUnit: string }[] = [];
  public caz1Group: { name: string, selected: boolean, color: string, yAxis: string, yAxisUnit: string, solution: string, isReference: boolean }[] = [];
  public caz2Group: { name: string, selected: boolean, color: string, yAxis: string, yAxisUnit: string, solution: string, isReference: boolean }[] = [];
  public icarusGroup: { name: string, selected: boolean, color: string, yAxis: string, yAxisUnit: string, solution: string, isReference: boolean }[] = [];
  public showGroupedSeries = false;
  private seriesSelectionsPerTab: Map<string, { caz1: boolean[], caz2: boolean[], icarus: boolean[] }> = new Map();
  private filteringStatePerTab: Map<string, boolean> = new Map();
  public referenceSelections: { [groupName: string]: string } = {};
  public filteredSeriesData: any[] = [];
  public isSeriesFilteringEnabled = false;
  public hasDisplaySeries = true;
  public selectedAzimuthType: number = 0; // For azimuth format selection
  public showGroupFilter: boolean = false; // Show grouped series layout for multi-service charts
  public showReferenceColumn: boolean = false; // Show Reference Solution column (only Delta Position/Displacement)
  public chartSubtitle: string = ''; // Dynamic chart subtitle for Caz1/Caz2

  @ViewChild(WbChartPropertiesComponent, { static: false })
  wbChartPropertiesComponent: WbChartPropertiesComponent;
  @Input() activeSidebar: string = 'Icarus';
  chartXSeriesData: string[] = [];
  transformedSeriesData: { key: string, values: any[] }[] = [];
  filteredTransformedSeriesData: { key: string, values: any[] }[] = [];
  legendSelection: { [key: string]: boolean } = {};
  contextMenuVisible = false;
  contextMenuX = 0;
  contextMenuY = 0;
  tableContextMenuVisible = false;
  tableContextMenuX = 0;
  tableContextMenuY = 0;
  isFullscreen = false;

  // Context Menu Properties
  public selectedSeriesForContextMenu: any = null;
  public contextMenuPosition = { top: '0px', left: '0px' };

  // Chart Area Context Menu Properties
  public chartAreaContextMenuVisible = false;
  public chartAreaContextMenuPosition = { top: '0px', left: '0px' };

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

  constructor(
    public _internalUserCommonService: InternalUserCommonService,
    public _communicationService: CommunicationService,
    public _workbenchService: WorkbenchService,
    private cdr: ChangeDetectorRef,
    private message: NzMessageService,
     private themeService: ThemeService,
    private _commonService: CommonService
  ) { }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
    if (this.unitSystemIntervalId) {
      clearInterval(this.unitSystemIntervalId);
      this.unitSystemIntervalId = null;
    }
  }

  @HostListener('document:click')
  onDocumentClick(): void {
    this.contextMenuVisible = false;
    this.chartAreaContextMenuVisible = false;
    this.tableContextMenuVisible = false;
  }

  @HostListener('document:mousemove', ['$event'])
  onDocumentMouseMove(event: MouseEvent): void {
    if (this.isDraggingSplitter) {
      event.preventDefault();
      const deltaY = event.clientY - this.startY;
      const newChartHeight = this.startChartHeight + deltaY;
      const newDataGridHeight = this.startDataGridHeight - deltaY;
      
      // Minimum heights
      const minChartHeight = 200;
      const minDataGridHeight = 150;
      
      if (newChartHeight >= minChartHeight && newDataGridHeight >= minDataGridHeight) {
        this.chartHeight = newChartHeight;
        this.dataGridHeight = newDataGridHeight;
        this.dataGridTableHeight = newDataGridHeight - 50; // Account for header
        
        // Resize chart
        if (this.chartInstance) {
          setTimeout(() => this.chartInstance.resize(), 0);
        }
      }
    }
  }

  @HostListener('document:mouseup')
  onDocumentMouseUp(): void {
    if (this.isDraggingSplitter) {
      this.isDraggingSplitter = false;
      document.body.style.cursor = 'default';
      document.body.style.userSelect = 'auto';
    }
  }

  @HostListener('document:keydown.escape', ['$event'])
  onEscapeKeyDown(event: Event): void {
    if (this.isFullscreen) {
      this.toggleFullscreen();
    }
  }

  @HostListener('window:resize', ['$event'])
  onWindowResize(event: Event): void {
    if (this.chartInstance) {
      setTimeout(() => {
        if (this.chartInstance) {
          this.chartInstance.resize();
        }
      }, 100);
    }
  }

  ngOnInit(): void {
    this.selectedWellData = this._workbenchService.selectedWellData

    // Initialize previous unit system for change detection
    this.previousUnitSystem = this._workbenchService.selectedWellData?.UnitSystem ?? null;
    
    // Set up interval to check for unit system changes and rebuild data grid
    this.unitSystemIntervalId = setInterval(() => {
      const currentUnitSystem = this._workbenchService.selectedWellData?.UnitSystem ?? null;
      if (currentUnitSystem !== null && currentUnitSystem !== this.previousUnitSystem) {
        this.previousUnitSystem = currentUnitSystem;
        // Rebuild data grid if it's visible to apply unit conversion
        if (this.isViewDataGridModalVisible) {
          this.buildMatrixForDataGrid();
          this.cdr.detectChanges();
        }
      }
    }, 1000); // Check every 1s

    // Load selectedChart from tab-specific storage, default to 1
    this.selectedChart = this.selectedChartPerTab.get(this.activeSidebar) || 1;
    // Seed the map so the first chart switch has the correct previous key
    this.selectedChartPerTab.set(this.activeSidebar, this.selectedChart);
    
    // Load all toolbar states for current sidebar
    this.loadToolbarStates(this.activeSidebar);
    
    // Set initial chart subtitle
    this.updateChartSubtitle();

    this._workbenchService.chartStateChanged
      .pipe(takeUntil(this.destroy$))
      .subscribe((data) => {
      // Filter out null/initial value from BehaviorSubject
      if (!data) {
        return;
      }
      
      this.chartData = data;   
  
      this.updateChartSubtitle();
      
      // CRITICAL FIX: For CAZ tabs, combined legend list is already loaded, just update data
      // For Icarus tabs, reload legend list to get fresh chart definition
      if (this.activeSidebar === 'Caz1' || this.activeSidebar === 'Caz2') {
        // Combined series already loaded - just update with new data and reapply filtering
        this.updateSeries(this.chartData);
        this.plotPointLabel();
        this.applyStoredSeriesSelections();
        this.renderChart();
        if (this.isViewDataGridModalVisible) {
          this.buildMatrixForDataGrid();
        }
      } else {
        // Reload legend list to get fresh chart definition for current selectedChart
        this._communicationService.getWBData(`${this.activeSidebar}LegendList`).subscribe((legendData: any) => {
          this.chartLegendList = legendData[this.selectedChart]['data'];
          this.xAxisName = legendData[this.selectedChart].xAxisName?.replace(/\((ft|m)\)/gi, `(${this.unitLabelPipe.transform(this.selectedWellData.UnitSystem)})`) || legendData[this.selectedChart].xAxisName;
          this.yAxisName = legendData[this.selectedChart].yAxisName?.replace(/\((ft|m)\)/gi, `(${this.unitLabelPipe.transform(this.selectedWellData.UnitSystem)})`) || legendData[this.selectedChart].yAxisName;
          
          // Now update series and render with fresh legend list
          this.updateSeries(this.chartData);
          this.plotPointLabel();
          this.applyStoredSeriesSelections();
          this.renderChart();
          
          if (this.isViewDataGridModalVisible) {
            this.buildMatrixForDataGrid();
          }
        });
      }
    })

    this._communicationService.getWBData('ChartDropdownList').subscribe((data: any) => {
        this.dropdownList = data[this.activeSidebar];
      });

    // Load legend list - for Caz1/Caz2 tabs (ALL charts), load combined series
    if (this.activeSidebar === 'Caz1' || this.activeSidebar === 'Caz2') {
      this.loadCombinedSeriesGroups();
    } else {
      this._communicationService.getWBData(`${this.activeSidebar}LegendList`).subscribe((data: any) => {
        this.chartLegendList = data[this.selectedChart]['data'];
          this.xAxisName = data[this.selectedChart].xAxisName?.replace(/\((ft|m)\)/gi, `(${this.unitLabelPipe.transform(this.selectedWellData.UnitSystem)})`) || data[this.selectedChart].xAxisName;
          this.yAxisName = data[this.selectedChart].yAxisName?.replace(/\((ft|m)\)/gi, `(${this.unitLabelPipe.transform(this.selectedWellData.UnitSystem)})`) || data[this.selectedChart].yAxisName;
          this.initializeDefaultSeriesFiltering();
      });
    }
  }
    
    renderChart(): void {

    let maxDecimalPlaces = this.chartLegendList.reduce((max, legend) => {
      return legend.DecPlaces ? Math.max(max, legend.DecPlaces) : max;
    }, 0);

    // Apply series filtering if enabled
    const displaySeries = this.getDisplaySeries();

    // Check if all series are deselected
    this.hasDisplaySeries = displaySeries.length > 0;

    this.options = {
      grid: {
        left: '110px',
        right: '200px',
        top: '50px',
        bottom: '70px',
      },
      legend: {
        show: this.showLegend,
        data: displaySeries.map(series => series.name),
        orient: 'vertical',
        right: 10,
        top: 'center',
        textStyle: {
          color: 'white',
        },
        type: 'scroll',
        pageButtonItemGap: 5,
        pageButtonGap: 20,
        pageIconColor: '#1890ff',
        pageIconInactiveColor: '#666',
        pageTextStyle: {
          color: '#fff'
        }
        },
      tooltip: {
        trigger: 'item',
        formatter: (params: any) => {
          if (!params || !params.value) return '';
          const xAxisValue = params.value[0];
          const yValue = params.value[1];
          
          // Use 3 decimals for metric depths, 2 for English
          const unitSystem = this._workbenchService.selectedWellData?.UnitSystem ?? 0;
          const isMetric = unitSystem === 1;
          const xDecimals = isMetric ? 3 : 2;
          const xFormatted = typeof xAxisValue === 'number' ? xAxisValue.toFixed(xDecimals) : xAxisValue;
          
          const series = this.seriesData.find(s => s.name === params.seriesName);
          const decimal = series?.DecPlaces !== undefined ? series.DecPlaces : this.yAxisDecimal;
          const yFormatted = typeof yValue === 'number' ? yValue.toFixed(decimal) : yValue;
          
          let tooltipContent = `${params.marker} ${params.seriesName}<br/>`;
          tooltipContent += `X:${xFormatted}, Y:${yFormatted}`;
          
          return tooltipContent;
        }
      },

      xAxis: {
        type: 'value',
        name: this.xAxisName,
        nameLocation: 'middle',
        nameGap: 40,
        min: this.xAxisMin,
        max: this.xAxisMax,
        interval: this.xAxisStep,
        splitLine: {
          show: this.showXAxisSplitLine,
          lineStyle: this.xAxisSplitLineStyle,
        },
        nameTextStyle:{
          color:'#fff'
        },
        axisTick: {
          show: true,
          inside: this.xAxisTickInside,
          length: this.xAxisTickLength,
          lineStyle: {
            color: '#00e600',
          },
        },
        splitArea: {
          show: this.showXInterlaced,
          interval: 2,
          areaStyle: {
            color: ['transparent', this.xAxisInterlacedColor],
          },
        },
        axisLabel: {
          formatter: (value) => {
            // Use 3 decimals for metric, 2 for English
            const unitSystem = this._workbenchService.selectedWellData?.UnitSystem ?? 0;
            const isMetric = unitSystem === 1;
            const decimals = isMetric ? 3 : 2;
            return value.toFixed(decimals);
          },
        },
      },

      toolbox: {
        feature: {
          saveAsImage: {
            show: true,
            title: 'Save As Image',
            // backgroundColor:'rgba(15, 34, 45, 1)'
         backgroundColor : this.getCurrentThemeBackgroundColor()
          },
          restore: {
            show: true,
            title: 'Restore',
          },
        },
        right: 220,
        top: 5,
        orient: 'horizontal',
        itemSize: 16,
        itemGap: 10,
        iconStyle: {
          borderColor: '#fff',
        },
        emphasis: {
          iconStyle: {
            borderColor: '#1890ff',
          }
        }
      },

      yAxis: {
        type: 'value',
        name: this.hasDisplaySeries ? this.yAxisName : '',
        nameLocation: 'middle',
        nameRotate: 90,
        nameGap: 60,
        max: this.hasDisplaySeries && isFinite(this.yAxisMax) ? this.yAxisMax : undefined,
        min: this.hasDisplaySeries && isFinite(this.yAxisMin) ? this.yAxisMin : undefined,
        interval: this.hasDisplaySeries ? this.yAxisStep : undefined,
        show: this.hasDisplaySeries,
        splitLine: {
          show: this.hasDisplaySeries && this.showYAxisSplitLine,
          lineStyle: this.yAxisSplitLineStyle,
        },
        axisTick: {
          show: this.hasDisplaySeries,
          inside: this.yAxisTickInside,
          length: this.yAxisTickLength,
          lineStyle: {
            color: '#00e600',
          },
        },
        nameTextStyle:{
          color:'#fff'
        },
        splitArea: {
          show: this.hasDisplaySeries && this.showYInterlaced,
          interval: 2,
          areaStyle: {
            color: ['transparent', this.yAxisInterlacedColor],
          },
        },
        axisLabel: {
          show: this.hasDisplaySeries,
          formatter: function (value) {
          return value.toFixed(Math.max(2, maxDecimalPlaces));
        },
      },
    },

      dataZoom: [
        {
          type: 'slider',
          xAxisIndex: 0,
          height: 10,
          bottom: 0,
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
          type: 'slider',
          yAxisIndex: 1,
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
          type: 'slider',
          yAxisIndex: 2,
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
          type: 'slider',
          yAxisIndex: 3,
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
      series: displaySeries,
      animation: false,
    };
    
    // Restore saved zoom state for this tab+chart
    const zoomKey = `${this.activeSidebar}_Chart${this.selectedChart}`;
    const savedZoomState = this.zoomStatePerTab.get(zoomKey);
    if (savedZoomState && this.options.dataZoom) {
      // Preserve user's zoom levels by copying start/end values from saved state
      (this.options.dataZoom as any[]).forEach((zoom: any, index: number) => {
        if (savedZoomState[index]) {
          if (savedZoomState[index].start !== undefined) zoom.start = savedZoomState[index].start;
          if (savedZoomState[index].end !== undefined) zoom.end = savedZoomState[index].end;
        }
      });
    }
    
    // CRITICAL FIX: Manually update chart instance if it exists
    // This ensures chart updates immediately after pump filter changes
    if (this.chartInstance) {
      this.chartInstance.setOption(this.options, { notMerge: false });
    }
  }

  // Get the series to display based on filtering state
  private getDisplaySeries(): any[] {
    return this.isSeriesFilteringEnabled ? this.filteredSeriesData : this.seriesData;
  }

  ngOnChanges(changes: SimpleChanges): void {
   
    if (changes['activeSidebar'] && !changes['activeSidebar'].firstChange) {
      // Load all toolbar states for the new sidebar
      this.loadToolbarStates(this.activeSidebar);
      
      // Restore selectedChart for this tab from storage, default to 1
      this.selectedChart = this.selectedChartPerTab.get(this.activeSidebar) || 1;
      // Seed the map so the first chart switch has the correct previous key
      this.selectedChartPerTab.set(this.activeSidebar, this.selectedChart);
      
      // Update chart subtitle when switching tabs
      this.updateChartSubtitle();
      
      this._communicationService.getWBData('ChartDropdownList').subscribe((data: any) => {
          this.dropdownList = data[this.activeSidebar];
     
        });

      // CAZ tabs need combined series groups, other tabs use regular legend list
      if (this.activeSidebar === 'Caz1' || this.activeSidebar === 'Caz2') {
        this._communicationService.getWBData(`${this.activeSidebar}LegendList`).subscribe((data: any) => {
          this.xAxisName = data[this.selectedChart].xAxisName?.replace(/\((ft|m)\)/gi, `(${this.unitLabelPipe.transform(this.selectedWellData.UnitSystem)})`) || data[this.selectedChart].xAxisName;
          this.yAxisName = data[this.selectedChart].yAxisName?.replace(/\((ft|m)\)/gi, `(${this.unitLabelPipe.transform(this.selectedWellData.UnitSystem)})`) || data[this.selectedChart].yAxisName;
          this.xAxisMax = -Infinity;
          this.yAxisMin = Infinity;
          this.yAxisMax = -Infinity;
          this.setYAxisMin = false;
          this.selectedAzimuthType = 0;

          // Load combined series groups for CAZ tabs
          this.loadCombinedSeriesGroups();
        });
      } else {
        this._communicationService.getWBData(`${this.activeSidebar}LegendList`).subscribe((data: any) => {
          this.chartLegendList = data[this.selectedChart]['data'];
          this.xAxisName = data[this.selectedChart].xAxisName?.replace(/\((ft|m)\)/gi, `(${this.unitLabelPipe.transform(this.selectedWellData.UnitSystem)})`) || data[this.selectedChart].xAxisName;
          this.yAxisName = data[this.selectedChart].yAxisName?.replace(/\((ft|m)\)/gi, `(${this.unitLabelPipe.transform(this.selectedWellData.UnitSystem)})`) || data[this.selectedChart].yAxisName;
          this.xAxisMax = -Infinity;
          this.yAxisMin = Infinity;
          this.yAxisMax = -Infinity;
          this.setYAxisMin = false;
          this.selectedAzimuthType = 0;

          // Reset grouped series state when switching to non-grouped tabs
          this.showGroupedSeries = false;
          
          this.updateSeries(this.chartData);
          this.applyStoredSeriesSelections();
          this.renderChart();
          // Rebuild data grid if modal is visible when switching tabs
          if (this.isViewDataGridModalVisible) {
            this.buildMatrixForDataGrid();
          }
        });
      }
    }
  }

  public onChartInit(e: ECharts) {
    this.chartInstance = e;
    if (e) {
      this.renderChart();
    }

    this.chartInstance.on('legendselectchanged', (params: any) => {
      const selectedLegend = params.name; 
      this.legendSelection[selectedLegend] = params.selected[selectedLegend];
    });

    // Save zoom state whenever user zooms (scroll, drag slider, etc.)
    this.chartInstance.on('dataZoom', () => {
      const zoomKey = `${this.activeSidebar}_Chart${this.selectedChart}`;
      const opt: any = this.chartInstance.getOption();
      if (opt && opt.dataZoom) {
        this.zoomStatePerTab.set(zoomKey, opt.dataZoom);
      }
    });

    // Add legend hover event - show only hovered series, hide others
    this.chartInstance.getZr().on('mouseover', (params: any) => {
      const target = params.target;
      
      // Check if hovering over legend text or icon
      if (target && target.parent && target.parent.__legendDataIndex !== undefined) {
        const currentOption: any = this.chartInstance.getOption();
        const hoveredIndex = target.parent.__legendDataIndex;
        const hoveredSeriesName = currentOption.legend[0].data[hoveredIndex];
        
        // Get all series names
        const allSeriesNames = currentOption.series?.map((s: any) => s.name) || [];
        
        // Hide all series except the hovered one
        allSeriesNames.forEach((seriesName: string) => {
          if (seriesName !== hoveredSeriesName) {
            this.chartInstance.dispatchAction({
              type: 'legendUnSelect',
              name: seriesName
            });
          } else {
            this.chartInstance.dispatchAction({
              type: 'legendSelect',
              name: seriesName
            });
          }
        });
      }
    });

    // Restore all series when mouse leaves legend area
    this.chartInstance.getZr().on('mouseout', (params: any) => {
      const target = params.target;
      
      // Check if leaving legend
      if (target && target.parent && target.parent.__legendDataIndex !== undefined) {
        const currentOption: any = this.chartInstance.getOption();
        const allSeriesNames = currentOption.series?.map((s: any) => s.name) || [];
        
        // Restore all series
        allSeriesNames.forEach((seriesName: string) => {
          this.chartInstance.dispatchAction({
            type: 'legendSelect',
            name: seriesName
          });
        });
      }
    });

    // Add right-click context menu handler
    this.chartInstance.on('contextmenu', (params: any) => {
      if (params.componentType === 'series') {
        params.event.event.preventDefault();
        params.event.event.stopPropagation();

        // Immediately update state
        this.selectedSeriesForContextMenu = params;

        const mouseEvent = params.event.event as MouseEvent;
        this.contextMenuPosition = {
          top: `${mouseEvent.clientY}px`,
          left: `${mouseEvent.clientX}px`
        };

        // Reset checkbox states when context menu opens
        const seriesIndex = params.seriesIndex;
        const currentOption: any = this.chartInstance.getOption();
        if (currentOption.series && currentOption.series[seriesIndex]) {
          this.showPointLabel = currentOption.series[seriesIndex].label?.show || false;
        }

        this.contextMenuVisible = true;
        
        // Force immediate change detection for instant display
        this.cdr.detectChanges();
      } else {
        // Right-click on chart area (not on series)
        params.event.event.preventDefault();
        params.event.event.stopPropagation();

        const mouseEvent = params.event.event as MouseEvent;
        
        const menuWidth = 200;
        const menuHeight = 400;
        const viewportWidth = window.innerWidth;
        const viewportHeight = window.innerHeight;
        
        let posX = mouseEvent.clientX;
        let posY = mouseEvent.clientY;
        
        // Adjust if menu would go off right edge
        if (posX + menuWidth > viewportWidth) {
          posX = viewportWidth - menuWidth - 10;
        }
        
        // Adjust if menu would go off bottom edge
        if (posY + menuHeight > viewportHeight) {
          posY = viewportHeight - menuHeight - 10;
        }
        
        // Ensure menu doesn't go off left or top edge
        posX = Math.max(10, posX);
        posY = Math.max(10, posY);
        
        this.chartAreaContextMenuPosition = {
          top: `${posY}px`,
          left: `${posX}px`
        };

        this.chartAreaContextMenuVisible = true;
        
        // Force immediate change detection for instant display
        this.cdr.detectChanges();
      }
    });
  }

  updateSeries(chartData: any) {
    if (!this.chartLegendList || !chartData) {
      this.seriesData = [];
      return;
    }

    this.seriesData = [];
    let tempYMin = Number.POSITIVE_INFINITY;
    let tempYMax = Number.NEGATIVE_INFINITY;
    this.xAxisMin = null;
    this.xAxisMax = -Infinity;

    for (let i = 0; i < this.chartLegendList.length; i++) {
      const legendItem = this.chartLegendList[i];

      // Determine correct data source based on _sourceTab
      let dataSource = chartData;
      if (legendItem._sourceTab) {
        if (legendItem._sourceTab === 'Icarus') {
          dataSource = this._workbenchService.icarusFilteredData;
        } else if (legendItem._sourceTab === 'Caz1') {
          dataSource = this._workbenchService.cazOneFilteredData;
        } else if (legendItem._sourceTab === 'Caz2') {
          dataSource = this._workbenchService.cazTwoFilteredData;
        }
      }

      const fetchedData = this.fetchGraphData(
        {
          DecPlaces: legendItem.DecPlaces || 2,
          Chart: legendItem.Chart,
          _name: legendItem.name,
          key: legendItem.key,
          xAxisKey: legendItem.xAxisKey,
          flag: legendItem.flag,
          xAxisVariable: legendItem.xAxisVariable,
          yAxisVariable: legendItem.yAxisVariable,
          convertToSin: legendItem.convertData,
          requiresYAxisUnitConversion: legendItem.requiresYAxisUnitConversion,
          requiresXAxisUnitConversion: legendItem.requiresXAxisUnitConversion
        },
        dataSource
      );

      const seriesData = (fetchedData && fetchedData.length > 0) ? fetchedData : [];

      if (!fetchedData || fetchedData.length === 0) {
        console.warn(`No data for series: ${legendItem.name} - skipping series`);
        //continue; // Skip adding this series if it has no data
      } else {
      }
      
      // Apply thicker lines ONLY for cross-tab series (series from different tab)
      // OR use lineWidth from legend item if specified (for QC lines)
      let lineWeight = legendItem.lineWidth || 1; // Use lineWidth from JSON if present, otherwise default to 1
      if (legendItem._sourceTab && legendItem._sourceTab !== this.activeSidebar) {
        lineWeight = 3; // Thicker for cross-tab series
      }
      
      const seriesObject: any = {
        DecPlaces: legendItem.DecPlaces !== undefined ? legendItem.DecPlaces : 2,
        Chart: legendItem.Chart,
        name: this.updateSeriesNameForNorthReference(legendItem.name),
        type: legendItem.type,
        smooth: legendItem.smooth,
        symbol: legendItem.symbol === 'none' ? 'none' : (legendItem.symbol || 'circle'),
        symbolSize: legendItem.symbolSize || 6,
        lineStyle: {
          type: legendItem.lineType || 'solid',
          color: legendItem.color,
          width: lineWeight
        },
        emphasis: {
          focus: 'series',
          lineStyle: {
            width: lineWeight + 1
          },
          symbolSize: (legendItem.symbolSize || 6) + 2
        },
        itemStyle: {
          color: legendItem.color
        },
        data: seriesData,
        ExcludeFromAutoScale: legendItem.ExcludeFromAutoScale || false
      };

      this.seriesData.push(seriesObject);
    }

    this.chartXSeriesData = this.seriesData.length > 0 ? this.seriesData[0].data?.map(item => item[0] != null ? parseFloat(item[0]).toFixed(2) : '') : [];
    this.transformedSeriesData = this.transformSeriesData(this.seriesData);
    this.dataGrid = this.seriesData.map(x => x.data);
    this.dataSeriesGridName = this.seriesData.map(x => x.name);
    
    // Only apply default filtering if there are no stored selections for this tab/chart
    const tabKey = `${this.activeSidebar}_Chart${this.selectedChart}`;
    const hasStoredSelections = this.seriesSelectionsPerTab.has(tabKey);
    if (!hasStoredSelections) {
      this.initializeDefaultSeriesFiltering();
    }

    // this.seriesData.forEach(series => {
    //   const isQC = this.isQCSeries(series.name) || series.ExcludeFromAutoScale === true;
    //   if (isQC && !this.autoScaleWithQC) {
    //     series._originalData = series.data;
    //     series.data = [];
    //     series.tooltip = { show: false };
    //     series.silent = true;
    //   } else if (isQC && this.autoScaleWithQC && series._originalData) {
    //     series.data = series._originalData;
    //     delete series._originalData;
    //     series.tooltip = { show: true };
    //     series.silent = false;
    //   }
    // });

    let hasValidYData = false;

    this.seriesData?.forEach((series) => {
      const isQC = this.isQCSeries(series.name) || series.ExcludeFromAutoScale === true;
      if (isQC && !this.autoScaleWithQC) {
        return;
      }

      series?.data?.forEach((axis: any) => {
        const xValue = Number(axis[0]);
        const yValue = Number(axis[1]);

        if (!isNaN(xValue) && isFinite(xValue)) {
          const xDecimalPlaces = this.getDecimalPlaces(xValue);
          if (xDecimalPlaces > this.maxXDecimalPlaces) {
            this.maxXDecimalPlaces = xDecimalPlaces;
          }
          this.xAxisMax = Math.max(xValue, this.xAxisMax);
          if (this.xAxisMin === null) {
            this.xAxisMin = xValue;
          } else {
            this.xAxisMin = Math.min(xValue, this.xAxisMin);
          }
        }

        if (!isNaN(yValue) && isFinite(yValue)) {
          hasValidYData = true;
          const yDecimalPlaces = this.getDecimalPlaces(yValue);
          if (yDecimalPlaces > this.maxYDecimalPlaces) {
            this.maxYDecimalPlaces = yDecimalPlaces;
          }
          tempYMax = Math.max(yValue, tempYMax);
          tempYMin = Math.min(yValue, tempYMin);
        }
      });
    });

    // Single point: axis starts from that value
    if (this.xAxisMin !== null && isFinite(this.xAxisMax)) {
      const xRange = this.xAxisMax - this.xAxisMin;
      if (xRange === 0) {
        // Extend max, keep min at the data point value
        this.xAxisMax = this.xAxisMin + (Math.abs(this.xAxisMin) * 0.1 || 100);
      }
    }

    if (hasValidYData) {
      this.yAxisMax = tempYMax;
      this.yAxisMin = tempYMin;
      const yRange = this.yAxisMax - this.yAxisMin;
      if (yRange > 0) {
        // Increase padding from 5% to 10% for better visual spacing
        // This prevents charts (especially Dip chart) from appearing too tight on first open
        const padding = yRange * 0.10;
        this.yAxisMax += padding;
        this.yAxisMin -= padding;
      } else {
        this.yAxisMax += 0.1;
        this.yAxisMin -= 0.1;
      }
    } else {
      this.yAxisMax = 1;
      this.yAxisMin = 0;
    }

    // BtDip (id 11) and Delta Displacement (id 16): Y-axis minimum must always be 0
    // matching old workbench behaviour — displacement/BtDip are always non-negative.
    const yAxisZeroMinCharts = [11, 16];
    if (yAxisZeroMinCharts.includes(this.selectedChart) && !this.setYAxisMin) {
      this.yAxisMin = 0;
    }

    // Gt vs Hsg chart (id 1): X-axis is Hsg in degrees, step should be 90 (0, 90, 180, 270, 360)
    if (this.selectedChart === 1 && this.xAxisName?.includes('Hsg')) {
      this.xAxisStep = 90;
    }

    // Restore user-set axis settings if they exist (overrides auto-calculated values)
    const axisKey = `${this.activeSidebar}_Chart${this.selectedChart}`;
    const savedAxis = this.axisSettingsPerTab.get(axisKey);
    if (savedAxis) {
      this.xAxisMin = savedAxis.xAxisMin;
      this.xAxisMax = savedAxis.xAxisMax;
      this.yAxisMin = savedAxis.yAxisMin;
      this.yAxisMax = savedAxis.yAxisMax;
      this.xAxisStep = savedAxis.xAxisStep;
      this.yAxisStep = savedAxis.yAxisStep;
      this.setYAxisMin = savedAxis.setYAxisMin;
    }
  }

  getDecimalPlaces(num: number): number {
    if (!Number.isFinite(num)) {
      return 0;
    }
    // Convert to string to handle cases like 1.0001
    const numStr = num.toString();
    const decimalIndex = numStr.indexOf('.');
    return decimalIndex === -1 ? 0 : numStr.length - decimalIndex - 1;
  }

  private degreeToRadian(degree) {
    return degree * (Math.PI / 180);
  }

  private calcSineCurve(data) {
    let dSineCurve = new Array(25).fill(null).map(() => new Array(2).fill(0));

    //----- calculates the sine curve for a series of points
    let nElement;
    let nElements;
    let nCount = 0;

    //let dSumYVals = 0;
    let dAveYVals;
    let dSin;
    let dCos;
    let dSumSin2 = 0;
    let dSumCos2 = 0;
    let dSumSinCos = 0;
    let dSumGtSin = 0;
    let dSumGtCos = 0;

    let dACalc;
    let dBCalc;

    nElements = Math.floor(data.length / 2); // Calculate array size in case of multi column
    let dTemp: any = [];

    for (let i = 0; i <= nElements; i++) {
      for (let j = 0; j < 5; j++) {
        dTemp.push([i, j]);
      }
    }

    let dSumYVals: number = 0;
    let dValue: number = 0;

    let position = 1; // Starting position to access values

    for (let nElement = 0; nElement < data.length; nElement++) {
      let key = nElement.toString(); // Convert number to string to access properties
      let value = data[key]; // Access value using the key
      if (value) { // Check if value exists and is an object
        let dValue = data[position];
        if (dValue !== undefined && dValue !== 0.0) {
          nCount++;
          dSumYVals += parseFloat(dValue);
        }
      }
      // Increment position for the next iteration
      position += 2; // Incrementing by 2 as per your pattern
    }

    dAveYVals = dSumYVals / nCount;
    for (let nElement = 0; nElement < data.length; nElement += 2) { // Incrementing by 2 in each iteration
      if (data[nElement] !== 0) {
        let dSin = Math.sin(data[nElement]);
        let dCos = Math.cos(data[nElement]);
        dTemp[nElement][0] = Math.pow(dSin, 2);
        dTemp[nElement][1] = Math.pow(dCos, 2);
        dTemp[nElement][2] = dSin * dCos;
        dTemp[nElement][3] = (data[nElement + 1] - dAveYVals) * dSin;
        dTemp[nElement][4] = (data[nElement + 1] - dAveYVals) * dCos;
        dSumSin2 += dTemp[nElement][0];
        dSumCos2 += dTemp[nElement][1];
        dSumSinCos += dTemp[nElement][2];
        dSumGtSin += dTemp[nElement][3];
        dSumGtCos += dTemp[nElement][4];
      }
    }

    let dTemp0 = dSumSin2 * dSumCos2 - Math.pow(dSumSinCos, 2);
    let dTemp11 = dSumCos2 / dTemp0;
    let dTemp12 = -dSumSinCos / dTemp0;
    let dTemp21 = -dSumSinCos / dTemp0;
    let dTemp22 = dSumSin2 / dTemp0;
    let dTemp41 = dTemp11 * dSumGtSin + dTemp12 * dSumGtCos;
    let dTemp42 = dTemp21 * dSumGtSin + dTemp22 * dSumGtCos;
    dACalc = Math.sqrt(Math.pow(dTemp41, 2) + Math.pow(dTemp42, 2));
    dBCalc = Math.atan2(dTemp42, dTemp41);
    for (nElement = 0; nElement < 25; nElement++) {
      let degree = nElement * 15;
      dSineCurve[nElement][0] = this.degree2Radian(degree);
      dSineCurve[nElement][1] = dACalc * Math.sin(dSineCurve[nElement][0] + dBCalc) + dAveYVals;
    }

    return dSineCurve;
  }

  toScientificNotationNumber(number): number {
    let scientificString = number.toExponential();
    return scientificString;
  }

  public fetchGraphData(
    config: { DecPlaces: number, Chart: string, _name: string, key: string, xAxisKey?: string, flag?: number, xAxisVariable: string, yAxisVariable: string, convertToSin: boolean, requiresYAxisUnitConversion?: boolean, requiresXAxisUnitConversion?: boolean },
    chartData: any[]
  ) {
    const { DecPlaces, Chart, _name, key, xAxisKey, flag, xAxisVariable, yAxisVariable, convertToSin, requiresYAxisUnitConversion, requiresXAxisUnitConversion } = config;

    if (!chartData || !key || !chartData[key]) {
      console.warn(`Missing data for key: ${key} in chart: ${_name}`);
      return [];
    }

    // WPF EXACT REPLICATION: Use hybrid data source when xAxisKey is specified
    // X-axis from xAxisKey source (e.g., RawDatas.highside - original, unaffected by dGx/dGy/dGz)
    // Y-axis from key source (e.g., TfcDatas.gt, DiyDatas.gt - affected by adjustments)
    // This ensures X-axis stays constant when user changes dGx, but Y-axis updates
    if (!convertToSin && xAxisKey && xAxisKey !== key && chartData[xAxisKey]) {
      return this.buildHybridSeriesData(
        chartData[xAxisKey],
        chartData[key],
        xAxisVariable,
        yAxisVariable,
        flag || 1,
        DecPlaces
      );
    }

    if (!convertToSin) {
      if (Chart == "DeltaPosition") {
        let refPoints = this.ExtractReferencePoints()
        const extracteddataPoints = chartData[key]
        let deltaData = this.calculateDeltaPosition(extracteddataPoints, refPoints)
      }
      if (Chart == "DeltaDisplacement") {
        let refPoints = this.ExtractReferencePointsforDisplacement()
        const extracteddataPoints = chartData[key]
        let displacementData = this.CalculateDisplacement(extracteddataPoints, refPoints)
      }
      
      // Get unit system info once for use throughout
      const unitSystem = this._workbenchService.selectedWellData?.UnitSystem ?? 0;
      const isMetric = unitSystem === 1;
      
      const dataPoints = chartData[key]
        ?.filter((data: any) => data && data.msaState !== 1)
        .map((data: any) => {
          const xAxisValue = data[xAxisVariable];
          let yAxisValue = this.ensureNumber(data[yAxisVariable]);

          // Be +QC, Be -QC, Dipe +QC, and Dipe -QC now use pre-calculated values from service
          // (beMaxQc, beMinQc, dipeMaxQc, dipeMinQc) - no additional calculation needed
          
          // Nom Gt +QC and Nom Gt -QC: Use dynamic GtQcLimit from well properties (matching WPF)
          // WPF Reference: Gte + GtQc and Gte - GtQc
          if (_name === "Nom Gt +QC") {
            const gtQcLimit = Number(this._workbenchService.selectedWellData?.GtQcLimit) || 0.003;
            const baseValue = parseFloat(data[yAxisVariable]);
            yAxisValue = baseValue + gtQcLimit;
          } else if (_name === "Nom Gt -QC") {
            const gtQcLimit = Number(this._workbenchService.selectedWellData?.GtQcLimit) || 0.003;
            const baseValue = parseFloat(data[yAxisVariable]);
            yAxisValue = baseValue - gtQcLimit;
          }

          if (typeof xAxisValue === 'number' && !isNaN(xAxisValue) &&
            typeof yAxisValue === 'number' && !isNaN(yAxisValue) && isFinite(yAxisValue)) {
            const decimalPlaces = DecPlaces !== undefined ? DecPlaces : 2;

            // Apply unit conversion to X-axis (depth) if metric system is selected
            let convertedXValue = xAxisValue;
            let xDecimalPlaces = decimalPlaces;
            
            if (isMetric && (xAxisVariable === 'depth' || xAxisVariable === 'Depth' || xAxisVariable === 'MD' || xAxisVariable === 'md')) {
              // Convert feet to meters: multiply by 0.3048
              convertedXValue = xAxisValue * 0.3048;
              xDecimalPlaces = 3; // Use 3 decimal places for metric depths
            }

            // Apply unit conversion to X-axis if required (for Caz Chart 15 - Delta Position Eastings)
            // WPF Replication: DeltaChartViewModelBase applies ft→m conversion to both X and Y axes
            if (isMetric && requiresXAxisUnitConversion === true) {
              // Convert feet to meters: multiply by 0.3048
              convertedXValue = xAxisValue * 0.3048;
            }

            // Apply unit conversion to Y-axis if required (for position error charts)
            // WPF Replication: Position error charts (Northing/Easting/Lateral) need ft→m conversion
            let convertedYValue = yAxisValue;
            if (isMetric && requiresYAxisUnitConversion === true) {
              // Convert feet to meters: multiply by 0.3048
              convertedYValue = yAxisValue * 0.3048;
            }

            return [
              parseFloat(convertedXValue.toFixed(xDecimalPlaces)),
              parseFloat(convertedYValue.toFixed(decimalPlaces)),
              xDecimalPlaces // Store decimal places for later use
            ];
          }
          return undefined;
        })
        .filter((point: any) => point !== undefined);

      // Apply offset to duplicate depths (same depth, different DateTime)
      const depthOccurrences = new Map<string, number>();
      const offsetIncrement = isMetric ? 0.00001 : 0.0001;
      
      dataPoints.forEach((point: any) => {
        if (point && point.length >= 3) {
          let xValue = point[0];
          const xDecimalPlaces = point[2]; // Get decimal places stored in point
          const depthKey = xValue.toFixed(xDecimalPlaces);
          const occurrenceCount = depthOccurrences.get(depthKey) || 0;
          depthOccurrences.set(depthKey, occurrenceCount + 1);
          
          // Add tiny offset to duplicates (2nd, 3rd, 4th occurrence...)
          if (occurrenceCount > 0) {
            point[0] = xValue + (occurrenceCount * offsetIncrement);
          }
          // Remove the decimal places from the final point array
          point.pop();
        }
      });

      return dataPoints || [];
    } else {
      return this.buildDependentEntrysData(key, xAxisVariable, yAxisVariable, chartData, Chart);
    }
  }

  /**
   * Get CazandraSolution from the first reference survey's Solution,
   * matching WPF's SetChartSelectedSolution(viewModel, refSurveys).
   * Defaults to AzimuthLongCollarMavRaw (0) when referenceSurveys is empty or Solution is null.
   */
  getChartSelectedSolution(): MxSCazandraSolution {
    const refSurveys = this._workbenchService.referenceSurveys;
    if (refSurveys && refSurveys.length > 0 && refSurveys[0]?.Solution != null) {
      return refSurveys[0].Solution.CazandraSolution ?? MxSCazandraSolution.AzimuthLongCollarMavRaw;
    }
    return MxSCazandraSolution.AzimuthLongCollarMavRaw;
  }

  /**
   * Convert a MxSCazandraSolution enum to the series-identifier string shown in the
   * Reference Solution radio column, e.g. AzimuthLongCollarMavTFC → 'LC MAv (TFC)'.
   * Used to seed referenceSelections from the server solution value on first load.
   */
  private getCazandraSolutionAsRefString(solution: MxSCazandraSolution): string {
    switch (solution) {
      case MxSCazandraSolution.AzimuthShortCollarRaw:    return 'SC (Raw)';
      case MxSCazandraSolution.AzimuthShortCollarTFC:    return 'SC (TFC)';
      case MxSCazandraSolution.AzimuthShortCollarTrans:  return 'SC (Trans)';
      case MxSCazandraSolution.AzimuthShortCollarSFE:    return 'SC (SFE)';
      case MxSCazandraSolution.AzimuthShortCollarOSS:    return 'SC (OSS)';
      case MxSCazandraSolution.AzimuthLongCollarRaw:     return 'LC (Raw)';
      case MxSCazandraSolution.AzimuthLongCollarTFC:     return 'LC (TFC)';
      case MxSCazandraSolution.AzimuthLongCollarTrans:   return 'LC (Trans)';
      case MxSCazandraSolution.AzimuthLongCollarSFE:     return 'LC (SFE)';
      case MxSCazandraSolution.AzimuthLongCollarOSS:     return 'LC (OSS)';
      case MxSCazandraSolution.AzimuthLongCollarMavTFC:  return 'LC MAv (TFC)';
      case MxSCazandraSolution.AzimuthLongCollarMavTrans:return 'LC MAv (Trans)';
      case MxSCazandraSolution.AzimuthLongCollarMavSFE:  return 'LC MAv (SFE)';
      case MxSCazandraSolution.AzimuthLongCollarMavOSS:  return 'LC MAv (OSS)';
      case MxSCazandraSolution.AzimuthLongCollarMavRaw:
      default:                                           return 'LC MAv (Raw)';
    }
  }

  /**
   * Map a user-selected reference string (e.g. 'LC MAv (TFC)') to the data collection.
   * Falls back to server-derived solution when no user selection exists yet for this tab.
   */
  getRefCollectionForDelta(): { collection: any[], collectionName: string } {
    const userRef = this.referenceSelections[this.activeSidebar];

    // Determine processing stage from the user-selected ref or server solution
    let stage = 'Raw';
    if (userRef) {
      if (userRef.includes('(TFC)'))   stage = 'TFC';
      else if (userRef.includes('(Trans)')) stage = 'Trans';
      else if (userRef.includes('(SFE)'))  stage = 'SFE';
      else if (userRef.includes('(OSS)'))  stage = 'OSS';
    } else {
      const cazSolution = this.getChartSelectedSolution();
      if ([MxSCazandraSolution.AzimuthLongCollarMavTFC, MxSCazandraSolution.AzimuthShortCollarTFC, MxSCazandraSolution.AzimuthLongCollarTFC].includes(cazSolution))         stage = 'TFC';
      else if ([MxSCazandraSolution.AzimuthLongCollarMavTrans, MxSCazandraSolution.AzimuthShortCollarTrans, MxSCazandraSolution.AzimuthLongCollarTrans].includes(cazSolution)) stage = 'Trans';
      else if ([MxSCazandraSolution.AzimuthLongCollarMavSFE, MxSCazandraSolution.AzimuthShortCollarSFE, MxSCazandraSolution.AzimuthLongCollarSFE].includes(cazSolution))   stage = 'SFE';
      else if ([MxSCazandraSolution.AzimuthLongCollarMavOSS, MxSCazandraSolution.AzimuthShortCollarOSS, MxSCazandraSolution.AzimuthLongCollarOSS].includes(cazSolution))   stage = 'OSS';
    }

    switch (stage) {
      case 'TFC':   return { collection: this.chartData.TfcDatas, collectionName: 'TfcDatas' };
      case 'Trans': return { collection: this.chartData.TxyDatas, collectionName: 'TxyDatas' };
      case 'SFE':   return { collection: this.chartData.SfeDatas, collectionName: 'SfeDatas' };
      case 'OSS':   return { collection: this.chartData.DiyDatas, collectionName: 'DiyDatas' };
      default:      return { collection: this.chartData.RawDatas, collectionName: 'RawDatas' };
    }
  }

  /**
   * Map a user-selected reference string to the collar-type fields.
   * Falls back to server-derived solution when no user selection exists yet for this tab.
   */
  getRefFieldsForDelta(): { eastingField: string, northingField: string, fieldType: string } {
    const userRef = this.referenceSelections[this.activeSidebar];

    let collarType = 'LcMav'; // default
    if (userRef) {
      if (userRef.startsWith('SC'))       collarType = 'SC';
      else if (/^LC \(/.test(userRef))    collarType = 'LC';
      else                                collarType = 'LcMav';
    } else {
      const cazSolution = this.getChartSelectedSolution();
      if ([MxSCazandraSolution.AzimuthShortCollarRaw, MxSCazandraSolution.AzimuthShortCollarTFC, MxSCazandraSolution.AzimuthShortCollarTrans, MxSCazandraSolution.AzimuthShortCollarSFE, MxSCazandraSolution.AzimuthShortCollarOSS].includes(cazSolution))
        collarType = 'SC';
      else if ([MxSCazandraSolution.AzimuthLongCollarRaw, MxSCazandraSolution.AzimuthLongCollarTFC, MxSCazandraSolution.AzimuthLongCollarTrans, MxSCazandraSolution.AzimuthLongCollarSFE, MxSCazandraSolution.AzimuthLongCollarOSS].includes(cazSolution))
        collarType = 'LC';
    }

    switch (collarType) {
      case 'SC':    return { eastingField: 'eastingSc',    northingField: 'northingSc',    fieldType: 'SC' };
      case 'LC':    return { eastingField: 'eastingLc',    northingField: 'northingLc',    fieldType: 'LC' };
      default:      return { eastingField: 'eastingLcMav', northingField: 'northingLcMav', fieldType: 'LcMav' };
    }
  }

  ExtractReferencePoints() {
    const { collection } = this.getRefCollectionForDelta();
    const refPoints: any[] = [];
    if (collection == null) {
      return refPoints;
    }
    const { eastingField, northingField } = this.getRefFieldsForDelta();
    refPoints.push(...collection.map(data => ({
      x: data[eastingField],
      y: data[northingField]
    })));
    return refPoints;
  }

  ExtractReferencePointsforDisplacement() {
    const { collection } = this.getRefCollectionForDelta();
    const refPoints: any[] = [];
    if (collection == null) {
      return refPoints;
    }
    const { eastingField, northingField } = this.getRefFieldsForDelta();
    refPoints.push(...collection.map(data => ({
      x: data[northingField],
      y: data[eastingField]
    })));
    return refPoints;
  }

  calculateDeltaPosition(extracteddataPoints, refPoints) {
    for (let i = 0; i < extracteddataPoints.length; i++) {
      if (extracteddataPoints[i].depth !== null) {
        const srcItem = extracteddataPoints[i];
        const refItem = refPoints[i];

        extracteddataPoints[i].northingYSc = srcItem.northingSc - refItem.y;
        extracteddataPoints[i].eastingXSc = srcItem.eastingSc - refItem.x;
        extracteddataPoints[i].northingYLc = srcItem.northingLc - refItem.y;
        extracteddataPoints[i].eastingXLc = srcItem.eastingLc - refItem.x;
        extracteddataPoints[i].northingYLcMav = srcItem.northingLcMav - refItem.y;
        extracteddataPoints[i].eastingXLcMav = srcItem.eastingLcMav - refItem.x;
      }
    }
    return extracteddataPoints;
  }

  CalculateDisplacement(extracteddataPoints, refPoints) {
    for (let i = 0; i < extracteddataPoints.length; i++) {
      if (extracteddataPoints[i].depth !== null) {
        const srcItem = extracteddataPoints[i];
        const refItem = refPoints[i];
        extracteddataPoints[i].displacementLc = this.calculateDisplacement(srcItem.northingLc, srcItem.eastingLc, refItem.x, refItem.y);
        extracteddataPoints[i].displacementSc = this.calculateDisplacement(srcItem.northingSc, srcItem.eastingSc, refItem.x, refItem.y);
        extracteddataPoints[i].displacementLcMav = this.calculateDisplacement(srcItem.northingLcMav, srcItem.eastingLcMav, refItem.x, refItem.y);
      }
    }
    return extracteddataPoints;
  }

  calculateDisplacement(srcX: number, srcY: number, refX: number, refY: number): number {
    return Math.sqrt(Math.pow(srcX - refX, 2) + Math.pow(srcY - refY, 2));
  }

  ensureNumber(value: any): number | null {
    if (value === null || value === undefined) {
      return null;
    }
    return typeof value === 'number' ? value : parseFloat(value);
  }

  getWellBasedValue(name: string, data): number[] {
    if (data[name] && [name]['']) {
      return [data[name]['']];
    }
    return [];
  }

  //----------------------------------------------

  private buildDependentEntrysData(key: string, xAxisVariable: string, yAxisVariable: string, chartData: any[], Chart: string) {
    const extractedDataPoints = chartData[key];
    const filteredDataPoints = [];

    // Filter data points based on depth and exclude Excluded surveys (msaState === 1)
    for (let i = 0; i < extractedDataPoints.length; i++) {
      if (extractedDataPoints[i].depth !== null && extractedDataPoints[i].msaState !== 1) {
        filteredDataPoints.push(extractedDataPoints[i]);
      }
    }

    const result: Array<any> = [];
    const calcInputData: number[] = [];

    let index = -1;

    for (const workBenchData of filteredDataPoints) {
      if (!this.bitGet(workBenchData.flag, 0)) continue;

      index++;
      let highSide = this.getValueOrNaN(workBenchData.hsd);
      if (!isNaN(highSide)) {
        highSide = this.degree2Radian(highSide);
      }

      // Push highSide to the array
      calcInputData.push(highSide);

      let input;
      if (Chart === "SinGtRaw") {
        input = this.getValueOrNaN(workBenchData.gtm);
      } else {
        input = this.getValueOrNaN(workBenchData.gt);
      }

      // Push input to the array
      calcInputData.push(input);
    }

    const sineCurveData = this.calcSineCurve(calcInputData);

    for (let i = 0; i <= 24; i++) {
      if (isNaN(sineCurveData[i][1])) break;

      const x = this.radian2Degree(sineCurveData[i][0]).toFixed(6);
      const y = sineCurveData[i][1].toFixed(6);

      result.push([x, y]);
    }

    return result;
  }

  /**
   * Build hybrid series data using WPF's approach for ALL Gt vs Hsg series:
   * - X-axis: ALWAYS from RawDatas (original, unaffected by dGx/dGy/dGz)
   * - Y-axis: From respective processing stage (Raw/TFC/TransXY/SFE/DIY)
   * This ensures X-axis stays constant when user changes dGx, but Y-axis updates.
   * 
   * @param xSource - Source for X-axis data (always RawDatas)
   * @param ySource - Source for Y-axis data (RawDatas, TfcDatas, TxyDatas, SfeDatas, or DiyDatas)
   * @param xField - Field name in xSource (e.g., 'highside')
   * @param yField - Field name in ySource (e.g., 'gtm' for Raw, 'gt' for others)
   * @param flag - Flag value to filter by (1 for regular series, 4 for OSS series)
   * @param decimalPlaces - Number of decimal places for output
   */
  private buildHybridSeriesData(
    xSource: any[],
    ySource: any[],
    xField: string,
    yField: string,
    flag: number,
    decimalPlaces: number
  ): Array<[number, number]> {
    const result: Array<[number, number]> = [];

    if (!xSource || !ySource || xSource.length === 0 || ySource.length === 0) {
      return result;
    }

    // Calculate flag bit position: flag 1 = bit 0, flag 4 = bit 2
    const bitPosition = flag === 1 ? 0 : (flag === 4 ? 2 : 0);

    // Filter both datasets by appropriate flag bit and exclude Excluded surveys (msaState === 1)
    const filteredX = xSource.filter(d => d.flag && this.bitGet(d.flag, bitPosition) && d.msaState !== 1);
    const filteredY = ySource.filter(d => d.flag && this.bitGet(d.flag, bitPosition) && d.msaState !== 1);

    // Match X-source and Y-source data by depth (primary) or dateTime (fallback)
    // FIXED: Process ALL matches, not just first one, to support duplicate depths with different DateTimes
    for (const yData of filteredY) {
      // Find ALL matching x-data points (not just first)
      const matchingXData = filteredX.filter(r => {
        const depthMatch = Math.abs((r.depth ?? 0) - (yData.depth ?? 0)) < 0.01;
        if (depthMatch && r.dateTime && yData.dateTime) {
          // If both have dateTime, must match exactly
          return r.dateTime === yData.dateTime;
        }
        return depthMatch;
      });

      // Use first match if found
      const xData = matchingXData[0];

      if (xData) {
        const xValue = xData[xField];
        const yValue = yData[yField];

        if (typeof xValue === 'number' && !isNaN(xValue) && 
            typeof yValue === 'number' && !isNaN(yValue) && isFinite(yValue)) {
          result.push([
            parseFloat(xValue.toFixed(decimalPlaces)),
            parseFloat(yValue.toFixed(decimalPlaces))
          ]);
        }
      }
    }

    // Sort by X-axis for proper plotting
    result.sort((a, b) => a[0] - b[0]);

    return result;
  }

  //-----------------------------------

  public getValueOrNaN(value: number | null | undefined): number {
    return value !== null && value !== undefined ? value : NaN;
  }

  public degree2Radian(item: number): number {
    return item * this.getFactor(true);
  }

  private getFactor(isDegree2Radian: boolean = true): number {
    return isDegree2Radian ? Math.PI / 180.0 : 180.0 / Math.PI;
  }

  public bitGet(flag: number, bit: number): boolean {
    return Boolean(flag & (1 << bit));
  }

  public radian2Degree(item: number): number {
    return item * this.getFactor(false);
  }

  private updateSeriesNameForNorthReference(seriesName: string): string {
    if (!seriesName) return seriesName;
    
    // Get current north reference from well data
    const northRef = this._workbenchService.selectedWellData?.NorthReference;
    const northRefDisplay = this.getNorthReferenceDisplayText(northRef);
    
    // Replace any existing north reference indicator with the current one
    return seriesName
      .replace(/\(Grid\)/gi, `(${northRefDisplay})`)
      .replace(/\(True\)/gi, `(${northRefDisplay})`)
      .replace(/\(Magnetic\)/gi, `(${northRefDisplay})`);
  }
  private getNorthReferenceDisplayText(northRef: number | undefined): string {
    if (northRef === undefined || northRef === null) {
      return 'Grid'; // Default fallback
    }
    
    switch (northRef) {
      case 1: // MxSNorthReference.True
        return 'True';
      case 0: // MxSNorthReference.Grid
        return 'Grid';
      case 2: // MxSNorthReference.Magnetic
        return 'Magnetic';
      default:
        return 'Grid';
    }
  }

  public onChartChange(selectedLegend: string) {
    // Save current chart's point label state before switching
    const prevChartKey = `${this.activeSidebar}_Chart${this.selectedChartPerTab.get(this.activeSidebar) || this.selectedChart}`;
    this.pointLabelPerTab.set(prevChartKey, this.showPointLabel);

    // Store the selected chart for this specific tab
    this.selectedChartPerTab.set(this.activeSidebar, this.selectedChart);
    // Restore legend and autoScale from in-memory maps (default values if never set)
    const legendKey = `${this.activeSidebar}_Chart${this.selectedChart}`;
    this.showLegend = this.legendVisibilityPerTab.get(legendKey) ?? true;
    this.autoScaleWithQC = this.autoScalePerTab.get(legendKey) ?? false;
    
    this.selectedAzimuthType = 0;
    this.xAxisMax = -Infinity;
    this.yAxisMin = Infinity;
    this.yAxisMax = -Infinity;
    this.setYAxisMin = false;
    // Restore point label state for the new chart (default false if never visited)
    const newChartKey = `${this.activeSidebar}_Chart${this.selectedChart}`;
    this.showPointLabel = this.pointLabelPerTab.get(newChartKey) ?? false;

    // Load legend list - for Caz1/Caz2, load combined series for ALL charts
    if (this.activeSidebar === 'Caz1' || this.activeSidebar === 'Caz2') {
      
      this._communicationService.getWBData(`${this.activeSidebar}LegendList`).subscribe((axisData: any) => {
        this.xAxisName = axisData[selectedLegend]?.xAxisName?.replace(/\((ft|m)\)/gi, `(${this.unitLabelPipe.transform(this.selectedWellData.UnitSystem)})`) || axisData[selectedLegend]?.xAxisName || '';
        this.yAxisName = axisData[selectedLegend]?.yAxisName?.replace(/\((ft|m)\)/gi, `(${this.unitLabelPipe.transform(this.selectedWellData.UnitSystem)})`) || axisData[selectedLegend]?.yAxisName || '';
        
        this.loadCombinedSeriesGroups();
      });
    } else {
      this._communicationService.getWBData(`${this.activeSidebar}LegendList`).subscribe((data: any) => {

        this.chartLegendList = data[selectedLegend]['data'];
          this.xAxisName = data[this.selectedChart].xAxisName?.replace(/\((ft|m)\)/gi, `(${this.unitLabelPipe.transform(this.selectedWellData.UnitSystem)})`) || data[this.selectedChart].xAxisName;
          this.yAxisName = data[this.selectedChart].yAxisName?.replace(/\((ft|m)\)/gi, `(${this.unitLabelPipe.transform(this.selectedWellData.UnitSystem)})`) || data[this.selectedChart].yAxisName;
        this.updateSeries(this.chartData);
        this.plotPointLabel();
        this.applyStoredSeriesSelections();
        this.renderChart();
        
        if (this.isViewDataGridModalVisible) {
          this.buildMatrixForDataGrid();
        }
      });
    }
  }

  public showModal(): void {
    this.isSettingsVisible = true;
    setTimeout(() => this.restoreFormValues(), 0);
  }

  private restoreFormValues(): void {
    const comp = this.wbChartPropertiesComponent;
    
    comp.xAxisForm.patchValue({
      step: this.xAxisStep,
      showGridlines: this.showXAxisSplitLine,
      minimum: this.xAxisMin,
      tickMark: this.xAxisTickInside ? 1 : (this.xAxisTickLength === -10 ? 2 : 0),
      maximum: this.xAxisMax,
      color: '1',
      decimals: this.xAxisDecimal,
      style: this.xAxisStyleValue,
      weight: this.xAxisWeightValue,
      interlaced: this.showXInterlaced,
      interlacedColor: this.showXInterlaced ? '1' : ''
    }, { emitEvent: false });
    
    comp.yAxisForm.patchValue({
      step: this.yAxisStep,
      showGridlines: this.showYAxisSplitLine,
      minimum: this.yAxisMin,
      tickMark: this.yAxisTickInside ? 1 : (this.yAxisTickLength === -10 ? 2 : 0),
      maximum: this.yAxisMax,
      color: '1',
      decimals: this.yAxisDecimal,
      style: this.yAxisStyleValue,
      weight: this.yAxisWeightValue,
      interlaced: this.showYInterlaced,
      interlacedColor: this.showYInterlaced ? '1' : ''
    }, { emitEvent: false });
    
    comp.seriesForm.patchValue({
      pointLabels: this.showPointLabel,
      showPumpStatus: this.showPumpStatus
    }, { emitEvent: false });
    
    comp.xAxisColorCode = this.xAxisSplitLineStyle.color || '#808080';
    comp.yAxisColorCode = this.yAxisSplitLineStyle.color || '#808080';
    comp.xAxisInterlacedColorCode = this.xAxisInterlacedColor;
    comp.yAxisInterlacedColorCode = this.yAxisInterlacedColor;
    comp.currAttributes = comp.svgAttributes.get(this.xAxisStyleValue) || {};
    comp.currWidthAttributes = comp.svgAttributes.get(this.xAxisWeightValue) || {};
    comp.updateInterlacedColorState();
    comp.updateGridlinesState();
  }

  handleDefault(): void {
    // Clear saved axis settings so defaults take over
    const defaultKey = `${this.activeSidebar}_Chart${this.selectedChart}`;
    this.axisSettingsPerTab.delete(defaultKey);
    const comp = this.wbChartPropertiesComponent;
    comp.seriesForm.reset();
    comp.setSelectedColor('#808080');
    comp.xAxisForm.reset();
    comp.setSelectedColor('#808080');
    comp.yAxisForm.reset();
    comp.yAxisMinValueChanged = false;
    // Reset flags AFTER form.reset() because form.reset() triggers valueChanges which sets them to true
    ['step','minimum','maximum'].forEach(f => {
      comp.showXAxisResetBtn[f] = false;
      comp.showYAxisResetBtn[f] = false;
    });
    this.handleApply();
    // Delete AGAIN because handleApply saved null form values back to the map
    this.axisSettingsPerTab.delete(defaultKey);
  }

  handleOk(): void {
    this.isSettingsVisible = false;
  }

  handleCancel(): void {
    this.isSettingsVisible = false;
  }

  svgAttributes = new Map<string, any>([
    ['1', { x1: 0, y1: 1, x2: 30, y2: 1, strokeDasharray: '', strokeWidth: 0.1, strokeColor: '#9999ff' }],
    ['2', { x1: 0, y1: 1, x2: 30, y2: 1, strokeDasharray: '4', strokeWidth: 0.5, strokeColor: '#ff9999' }],
    ['3', { x1: 0, y1: 1, x2: 30, y2: 1, strokeDasharray: '1 1', strokeWidth: 0.5, strokeColor: '#ff9999' }],
    ['4', { x1: 0, y1: 1, x2: 30, y2: 1, strokeDasharray: '2 1', strokeWidth: 1, strokeColor: '#ff9999' }],
    ['5', { x1: 0, y1: 1, x2: 30, y2: 1, strokeDasharray: '2 1 1', strokeWidth: 2, strokeColor: '#ff9999' }],
  ]);

  handleApply(): void {
    const propertiesComp = this.wbChartPropertiesComponent;
    const seriesForm: FormGroup = propertiesComp.seriesForm;
    const xAxisForm: FormGroup = propertiesComp.xAxisForm;
    const yAxisForm: FormGroup = propertiesComp.yAxisForm;
    this.xAxisDecimal = xAxisForm.get('decimals').value;
    this.yAxisDecimal = yAxisForm.get('decimals').value;
    this.updateSeries(this.chartData);
    this.showXAxisSplitLine = xAxisForm.get('showGridlines').value;
    this.xAxisTickLength = xAxisForm.get("tickMark").value === 2 ? - 10 : 10;
    this.xAxisTickInside = xAxisForm.get("tickMark").value === 1;
    this.xAxisMax = xAxisForm.get("maximum").value;
    this.xAxisMin = xAxisForm.get("minimum").value;
    this.xAxisStep = xAxisForm.get('step').value;
    this.showXInterlaced = xAxisForm.get('interlaced').value;
    this.xAxisInterlacedColor = propertiesComp.xAxisInterlacedColorCode;
    this.xAxisStyleValue = xAxisForm.get('style').value;
    this.xAxisWeightValue = xAxisForm.get('weight').value;

    this.showYAxisSplitLine = yAxisForm.get("showGridlines").value;
    this.yAxisTickLength = yAxisForm.get("tickMark").value === 2 ? - 10 : 10;
    this.yAxisTickInside = yAxisForm.get('tickMark').value === 1;
    this.setYAxisMin = propertiesComp.yAxisMinValueChanged;
    this.yAxisMax = yAxisForm.get("maximum").value;
    this.yAxisMin = yAxisForm.get("minimum").value;
    this.yAxisStep = yAxisForm.get('step').value;
    this.yAxisDecimal = yAxisForm.get('decimals').value;
    this.showYInterlaced = yAxisForm.get('interlaced').value;
    this.yAxisInterlacedColor = propertiesComp.yAxisInterlacedColorCode;
    this.yAxisStyleValue = yAxisForm.get('style').value;
    this.yAxisWeightValue = yAxisForm.get('weight').value;

    this.showPointLabel = seriesForm.get('pointLabels').value
    this.showPumpStatus = seriesForm.get('showPumpStatus').value

    this.plotPointLabel()

    this.xAxisSplitLineStyle = {
      ...this.xAxisSplitLineStyle,
      color: propertiesComp.xAxisColorCode,
      width: this.svgAttributes.get(xAxisForm.get("weight").value).strokeWidth * 10,
      type: this.setAxisLineType(this.svgAttributes.get(xAxisForm.get("style").value).strokeDasharray),
      dashOffset: 10
    }

    this.yAxisSplitLineStyle = {
      ...this.yAxisSplitLineStyle,
      color: propertiesComp.yAxisColorCode,
      width: this.svgAttributes.get(yAxisForm.get("weight").value).strokeWidth * 10,
      type: this.setAxisLineType(this.svgAttributes.get(yAxisForm.get("style").value).strokeDasharray),
      dashOffset: 10
    }
    // this.updateSeries();
    
    // Save axis settings so Process clicks don't reset them
    const applyKey = `${this.activeSidebar}_Chart${this.selectedChart}`;
    this.axisSettingsPerTab.set(applyKey, {
      xAxisMin: this.xAxisMin,
      xAxisMax: this.xAxisMax,
      yAxisMin: this.yAxisMin,
      yAxisMax: this.yAxisMax,
      xAxisStep: this.xAxisStep,
      yAxisStep: this.yAxisStep,
      setYAxisMin: this.setYAxisMin
    });
    
    this.renderChart();
  }

  private setAxisLineType(strokeDashArr: string) {
    switch (strokeDashArr) {
      case '4':
        return 'dashed'
      case '1 1':
        return 'dotted'
      case '2 1':
        return [20, 10]
      case '2 1 1':
        return [20, 10, 10]
      default:
        return 'solid'
    }
  }

  toggleView(variable: any) {
    this[variable] = !this[variable];
    this.renderChart();
  }

  onLegendToggle() {
    // showLegend is already toggled by ngModel, just re-render chart
    const legendKey = `${this.activeSidebar}_Chart${this.selectedChart}`;
    this.legendVisibilityPerTab.set(legendKey, this.showLegend);
    this.renderChart();
    this.chartAreaContextMenuVisible = false;
  }

  onAutoScaleToggle() {
    // autoScaleWithQC is already toggled by ngModel
    const autoScaleKey = `${this.activeSidebar}_Chart${this.selectedChart}`;
    this.autoScalePerTab.set(autoScaleKey, this.autoScaleWithQC);
    this.updateSeries(this.chartData);
    this.plotPointLabel();
    if (this.selectedAzimuthType !== 0 && !this.isAzimuthFormatDisabled()) {
      this.adjustChart(this.selectedAzimuthType);
    }
    this.renderChart();
    this.chartAreaContextMenuVisible = false;
  }

  toggleAutoScaleWithQC(): void {
  this.autoScaleWithQC = !this.autoScaleWithQC;
  this.updateSeries(this.chartData);
  this.plotPointLabel();
  if (this.selectedAzimuthType !== 0 && !this.isAzimuthFormatDisabled()) {
    this.adjustChart(this.selectedAzimuthType);
  }
  this.renderChart();
}

  private isQCSeries(seriesName: string): boolean {
    return seriesName.includes('+QC') || 
           seriesName.includes('-QC') || 
           seriesName.includes('_QC');
  }

  onPointLabelsToggle() {
    // showPointLabel is already toggled by ngModel
    // Save per-chart in memory (resets on workbench open)
    const chartKey = `${this.activeSidebar}_Chart${this.selectedChart}`;
    this.pointLabelPerTab.set(chartKey, this.showPointLabel);
    this.plotPointLabel();
    this.renderChart();
    this.chartAreaContextMenuVisible = false;
  }

  onShowPumpStatusToggle() {
    // showPumpStatus is already toggled by ngModel
    this.chartAreaContextMenuVisible = false;
  }

  onToolbarToggle() {
    // showToolbar is already toggled by ngModel
    this.chartAreaContextMenuVisible = false;
  }

  onDataGridToggle() {
    if (this.isViewDataGridModalVisible) {
      this.buildMatrixForDataGrid();
      if (this.isFullscreen) {
        const availableHeight = window.innerHeight - 95;
        const splitterHeight = 6;
        this.chartHeight = Math.floor(availableHeight * 0.6) - splitterHeight;
        this.dataGridHeight = Math.floor(availableHeight * 0.4);
        this.dataGridTableHeight = this.dataGridHeight - 50;
      }
      setTimeout(() => {
        if (this.chartInstance) {
          this.chartInstance.resize();
        }
      }, 100);
    } else {
      if (this.isFullscreen) {
        this.chartHeight = window.innerHeight - 95;
      }
      setTimeout(() => {
        if (this.chartInstance) {
          this.chartInstance.resize();
        }
      }, 100);
    }
    this.chartAreaContextMenuVisible = false;
  }

  private loadToolbarStates(sidebar: string): void {
    // All states are in-memory only — resets to defaults on fresh workbench open
    const chartKey = `${sidebar}_Chart${this.selectedChart}`;
    this.showToolbar = true;
    this.showPointLabel = this.pointLabelPerTab.get(chartKey) ?? false;
    this.showPumpStatus = false;
    this.isViewDataGridModalVisible = false;
    this.showLegend = this.legendVisibilityPerTab.get(chartKey) ?? true;
    this.autoScaleWithQC = this.autoScalePerTab.get(chartKey) ?? false;
  }

  /**
   * Check if azimuth format selector should be disabled
   * Enable only for specific azimuth charts matching WPF implementation:
   * - Short Collar Az (Caz1 id:13)
   * - Long Collar Az (Caz1 id:14, Caz2 id:14)
   * - MAv Long Collar Az (Caz1 id:17, Caz2 id:17)
   */
  isAzimuthFormatDisabled(): boolean {
    // Check if we're in Caz1 or Caz2 sidebar
    const azimuthSidebars = ['Caz1', 'Caz2'];
    if (!azimuthSidebars.includes(this.activeSidebar)) {
      return true;
    }

    // Get the current chart name
    const currentChart = this.dropdownList?.find((chart: any) => chart.id === this.selectedChart);
    if (!currentChart) {
      return true;
    }

    // Enable only for the three azimuth charts (matching WPF IsAzimuthChart = true)
    const azimuthChartNames = ['Short Collar Az', 'Long Collar Az', 'MAv Long Collar Az'];
    return !azimuthChartNames.includes(currentChart.name);
  }

  /**
   * Adjust chart based on selected azimuth format
   * Matches WPF implementation
   */
  adjustChart(value: number): void {
    const AzimuthChartRangeForType: number[][] = [
      [NaN, NaN],      // Auto adjusted
      [-180, 180],     // -180° to 180°
      [0, 360]         // 0° to 360°
    ];

    const index = this.selectedAzimuthType as number;
    this.drawChart(AzimuthChartRangeForType[index][0], AzimuthChartRangeForType[index][1]);
    this.chartAreaContextMenuVisible = false;
  }

  /**
   * Draw chart with azimuth smoothing
   * Matches WPF drawChart implementation
   */
  drawChart(min: number, max: number): void {
    // Apply azimuth smoothing to series data
    for (let i = 0; i < this.seriesData.length; i++) {
      const series = this.seriesData[i];
      
      if (!series.data || series.data.length === 0) {
        continue;
      }

      // Extract Y-axis values (azimuth values)
      let yValues = series.data.map((point: any[]) => point[1]);
      
      // Apply azimuth smoothing
      const smoothedYValues = AzimuthSmoothingService.azimuthSmooth(yValues, min, max);
      
      // Update series data with smoothed values
      series.data.forEach((point: any[], index: number) => {
        point[1] = smoothedYValues[index];
      });
    }

    // Recalculate Y-axis min/max after smoothing
    this.yAxisMin = Infinity;
    this.yAxisMax = -Infinity;
    
    this.seriesData.forEach((series) => {
      series.data?.forEach((point: any[]) => {
        const yValue = Number(point[1]);
        if (!isNaN(yValue)) {
          this.yAxisMin = Math.min(yValue, this.yAxisMin);
          this.yAxisMax = Math.max(yValue, this.yAxisMax);
        }
      });
    });

    // Re-render chart with smoothed data
    this.renderChart();
    if (this.isViewDataGridModalVisible) {
      this.buildMatrixForDataGrid();
    }
  }

  toggleFullscreen() {
    this.isFullscreen = !this.isFullscreen;
    this._commonService.setFullscreen(this.isFullscreen);
    if (this.isFullscreen && this.isViewDataGridModalVisible) {
      const availableHeight = window.innerHeight - 95;
      const splitterHeight = 6;
      this.chartHeight = Math.floor(availableHeight * 0.6) - splitterHeight;
      this.dataGridHeight = Math.floor(availableHeight * 0.4);
      this.dataGridTableHeight = this.dataGridHeight - 50;
    }
    if (!this.isFullscreen) {
      this.chartHeight = 400;
      this.dataGridHeight = 300;
      this.dataGridTableHeight = 250;
    }
    
    // Resize chart after fullscreen toggle to ensure proper dimensions
    // Using multiple resize calls with different timings for smoother animation
    setTimeout(() => {
      if (this.chartInstance) {
        this.chartInstance.resize();
      }
    }, 100);
    
    setTimeout(() => {
      if (this.chartInstance) {
        this.chartInstance.resize();
      }
    }, 400); // Match CSS animation duration
    
    setTimeout(() => {
      if (this.chartInstance) {
        this.chartInstance.resize();
      }
    }, 600); // Final resize after all animations complete
  }

  onLegenHover(name: string) {
    this.chartInstance.dispatchAction({
      type: 'legendSelect',
      name,
    });
  }

  private plotPointLabel(): void {
    if (this.showPointLabel) {
      for (let data of this.seriesData) {
        data["label"] = { show: true, color: 'white' }
      }
      // Also apply to filtered series if filtering is enabled
      if (this.isSeriesFilteringEnabled && this.filteredSeriesData.length > 0) {
        for (let data of this.filteredSeriesData) {
          data["label"] = { show: true, color: 'white' }
        }
      }
    } else {
      for (let data of this.seriesData) {
        delete data["label"]
      }
      // Also remove from filtered series if filtering is enabled
      if (this.isSeriesFilteringEnabled && this.filteredSeriesData.length > 0) {
        for (let data of this.filteredSeriesData) {
          delete data["label"]
        }
      }
    }
  }

  public togglePointLabel(): void {
    this.showPointLabel = !this.showPointLabel;
    this.plotPointLabel()
    this.renderChart();
  }

  getFilteredTransformedSeriesData(): any[] {
    return this.transformedSeriesData.filter(series =>
      this.legendSelection[series.key] !== false
    );
  }
  showViewDataGridModal(): void {
    this.buildMatrixForDataGrid();
    this.isViewDataGridModalVisible = true;
    if (this.isFullscreen) {
      const availableHeight = window.innerHeight - 95;
      const splitterHeight = 6;
      this.chartHeight = Math.floor(availableHeight * 0.6) - splitterHeight;
      this.dataGridHeight = Math.floor(availableHeight * 0.4);
      this.dataGridTableHeight = this.dataGridHeight - 50;
    }
  }

  closeViewDataGridModal(): void {
    this.isViewDataGridModalVisible = false;
  }

  toggleViewDataGridModal(): void {
    if (this.isViewDataGridModalVisible) {
      this.closeViewDataGridModal();
    } else {
      this.showViewDataGridModal();
    }
  }

  isNullOrUndefinedOrBlank(value: any): boolean {
    return value === null || value === undefined || value === '';
  }

  // Function to transform the seriesData to key-value pairs
  transformSeriesData(data: any[]): { key: string, values: any[] }[] {
    const transformedData = data.map(series => {
      return {
        key: series.name,
        // values: series.data.map(item => item[1])
        values: series.data?.map(item => item[1] != null ? parseFloat(item[1]).toFixed(2) : '')
      };
    });
    return transformedData;
  }

  // Right-click handler for chart area (fallback for when echarts doesn't catch it)
  onChartAreaRightClick(event: MouseEvent): void {
    // Only handle if not already handled by echarts series click
    event.preventDefault();
    event.stopPropagation();
    
    const menuWidth = 200; // Approximate width of context menu
    const menuHeight = 400; // Approximate height of context menu
    const viewportWidth = window.innerWidth;
    const viewportHeight = window.innerHeight;
    
    let posX = event.clientX;
    let posY = event.clientY;
    
    // Adjust if menu would go off right edge
    if (posX + menuWidth > viewportWidth) {
      posX = viewportWidth - menuWidth - 10;
    }
    
    // Adjust if menu would go off bottom edge
    if (posY + menuHeight > viewportHeight) {
      posY = viewportHeight - menuHeight - 10;
    }
    
    // Ensure menu doesn't go off left or top edge
    posX = Math.max(10, posX);
    posY = Math.max(10, posY);
    
    this.chartAreaContextMenuPosition = {
      top: `${posY}px`,
      left: `${posX}px`
    };

    this.chartAreaContextMenuVisible = true;
    this.cdr.detectChanges();
  }

  onRightClick(event: MouseEvent): void {
    event.preventDefault();
    const container = (event.target as HTMLElement).closest('.data-grid');
    const containerRect = container?.getBoundingClientRect();
    this.tableContextMenuVisible = true;
    this.tableContextMenuX = event.clientX - (containerRect?.left ?? 0);
    this.tableContextMenuY = event.clientY - (containerRect?.top ?? 0);
  }

  copyFullPrecision(): void {
    this.tableContextMenuVisible = false;
    const headerRow = ['Series Name', ...this.chartXSeriesData];
    const dataRows = this.filteredTransformedSeriesData.map(item => { const values = item.values.map(v => (v != null ? v.toString() : '')); return [item.key, ...values]; });
    const fullData = [headerRow, ...dataRows];
    const text = fullData.map(row => row.join('\t')).join('\n');
    navigator.clipboard.writeText(text).then(() => {
      this.message.success('Data copied to clipboard successfully!');
    }).catch(() => {
      this.message.error('Failed to copy data to clipboard');
    });
  }

  copyFullPrecisionFromMenu(): void {
    this.chartAreaContextMenuVisible = false;
    
    // Use the same data source as the Copy Data button
    if (this.matrixDataRows.length === 0 || this.matrixColumns.length === 0) {
      // Build the matrix if not already built
      this.buildMatrixForDataGrid();
      
      
      if (this.matrixDataRows.length === 0 || this.matrixColumns.length === 0) {
        this.message.warning('No data available to copy');
        return;
      }
    }
    
    const headerRow = ['Series Name', ...this.matrixColumns.map(col => col.name)];
    const dataRows = this.matrixDataRows.map(row => {
      return [row.seriesName, ...row.values];
    });
    const fullData = [headerRow, ...dataRows];
    const text = fullData.map(row => row.join('\t')).join('\n');
    navigator.clipboard.writeText(text).then(() => {
      this.message.success('Data copied to clipboard successfully!');
    }).catch(() => {
      this.message.error('Failed to copy data to clipboard');
    });
  }

  // Series Selection Functionality
  showViewSeriesSelectionModal(): void {
    this.initializeAvailableSeries();
    this.isViewSeriesSelectionModalVisible = true;
  }

  closeViewSeriesSelectionModal(): void {
    this.isViewSeriesSelectionModalVisible = false;
  }

  private initializeAvailableSeries(): void {
    // For Caz1/Caz2 tabs (ALL charts), load combined series in 3 groups
    if (this.activeSidebar === 'Caz1' || this.activeSidebar === 'Caz2') {
      this.loadCombinedSeriesGroups(true);
    } else if (this.activeSidebar === 'Icarus') {
      // Standard single list for Icarus tab
      this.showGroupedSeries = false;
      const tabKey = `${this.activeSidebar}_Chart${this.selectedChart}`;
      const storedSelections = this.seriesSelectionsPerTab.get(tabKey);
      
      this.availableSeries = this.chartLegendList.map((legend, index) => ({
        name: legend.name,
        selected: storedSelections && storedSelections.icarus && storedSelections.icarus[index] !== undefined
          ? storedSelections.icarus[index]
          : this.isSeriesFilteringEnabled ? 
            this.filteredSeriesData.some(series => series.name === legend.name) : 
            (legend.defaultSelected !== undefined ? legend.defaultSelected : true),
        color: legend.color,
        yAxisUnit: this.extractYAxisUnit(this.yAxisName)
      }));
    } else {
      // Default fallback
      this.showGroupedSeries = false;
      const tabKey = `${this.activeSidebar}_Chart${this.selectedChart}`;
      const storedSelections = this.seriesSelectionsPerTab.get(tabKey);
      
      this.availableSeries = this.chartLegendList.map((legend, index) => ({
        name: legend.name,
        selected: storedSelections && storedSelections.icarus && storedSelections.icarus[index] !== undefined
          ? storedSelections.icarus[index]
          : this.isSeriesFilteringEnabled ? 
            this.filteredSeriesData.some(series => series.name === legend.name) : 
            (legend.defaultSelected !== undefined ? legend.defaultSelected : true),
        color: legend.color,
        yAxisUnit: this.extractYAxisUnit(this.yAxisName)
      }));
    }
  }

  private loadCombinedSeriesGroups(forModalOnly: boolean = false): void {
    this.showGroupedSeries = true;
    forkJoin({
      icarus: this._communicationService.getWBData('IcarusLegendList'),
      caz1: this._communicationService.getWBData('Caz1LegendList'),
      caz2: this._communicationService.getWBData('Caz2LegendList')
    }).subscribe((results: any) => {
      // Get data for the CURRENTLY SELECTED CHART
      const chartKey = this.selectedChart.toString();
      const icarusChartData = results.icarus[chartKey]?.data || results.icarus[this.selectedChart]?.data || [];
      const caz1ChartData = results.caz1[chartKey]?.data || results.caz1[this.selectedChart]?.data || [];
      const caz2ChartData = results.caz2[chartKey]?.data || results.caz2[this.selectedChart]?.data || [];
      
      // Get Y-axis name from chart data and apply dynamic unit conversion
      const caz1YAxis = (results.caz1[chartKey]?.yAxisName || '').replace(/\((ft|m)\)/gi, `(${this.unitLabelPipe.transform(this.selectedWellData.UnitSystem)})`);
      const caz2YAxis = (results.caz2[chartKey]?.yAxisName || '').replace(/\((ft|m)\)/gi, `(${this.unitLabelPipe.transform(this.selectedWellData.UnitSystem)})`);
      const icarusYAxis = (results.icarus[chartKey]?.yAxisName || '').replace(/\((ft|m)\)/gi, `(${this.unitLabelPipe.transform(this.selectedWellData.UnitSystem)})`);
      
      this.showGroupFilter = this.shouldShowGroupFilter(this.selectedChart);
      this.showReferenceColumn = this.shouldShowReferenceColumn(this.selectedChart);

      const tabKey = `${this.activeSidebar}_Chart${this.selectedChart}`;
      const storedSelections = this.seriesSelectionsPerTab.get(tabKey);     
      // --- Seed referenceSelections from server solution on first open of a delta chart ---
      // Only set once (don't overwrite if user has already picked a reference this session).
      if (this.showReferenceColumn) {
        const serverRefString = this.getCazandraSolutionAsRefString(this.getChartSelectedSolution());
        if (!this.referenceSelections['Caz1']) {
          this.referenceSelections['Caz1'] = serverRefString;
        }
        if (!this.referenceSelections['Caz2']) {
          this.referenceSelections['Caz2'] = serverRefString;
        }
      }

      this.caz1Group = caz1ChartData.map((s, index) => {
        const solution = this.extractSolutionType(s.name);
        const seriesId = this.extractSeriesIdentifier(s.name);
        // isRef: derived from persisted referenceSelections for Caz1 delta charts
        const isRef = this.showReferenceColumn && this.activeSidebar === 'Caz1'
          ? seriesId === this.referenceSelections['Caz1']
          : false;
        
        // Only add "Caz1" prefix if NOT on Caz1 tab
        const displayName = this.activeSidebar === 'Caz1' 
          ? this.updateSeriesNameForNorthReference(s.name)
          : `Caz1 ${this.updateSeriesNameForNorthReference(s.name)}`;
        
        return {
          name: displayName,
          selected: storedSelections && storedSelections.caz1 && storedSelections.caz1[index] !== undefined 
            ? storedSelections.caz1[index] 
            : (this.activeSidebar === 'Caz1'),
          color: s.color,
          yAxis: caz1YAxis,
          yAxisUnit: this.extractYAxisUnit(caz1YAxis),
          solution: solution,
          isReference: isRef
        };
      });
      
      this.caz2Group = caz2ChartData.map((s, index) => {
        const solution = this.extractSolutionType(s.name);
        const seriesId = this.extractSeriesIdentifier(s.name);
        // isRef: derived from persisted referenceSelections for Caz2 delta charts
        const isRef = this.showReferenceColumn && this.activeSidebar === 'Caz2'
          ? seriesId === this.referenceSelections['Caz2']
          : false;
        
        // Only add "Caz2" prefix if NOT on Caz2 tab
        const displayName = this.activeSidebar === 'Caz2' 
          ? this.updateSeriesNameForNorthReference(s.name)
          : `Caz2 ${this.updateSeriesNameForNorthReference(s.name)}`;
        
        return {
          name: displayName,
          selected: storedSelections && storedSelections.caz2 && storedSelections.caz2[index] !== undefined 
            ? storedSelections.caz2[index] 
            : (this.activeSidebar === 'Caz2'),
          color: s.color,
          yAxis: caz2YAxis,
          yAxisUnit: this.extractYAxisUnit(caz2YAxis),
          solution: solution,
          isReference: isRef
        };
      });

      let icarusFiltered = [];
      if (this.selectedChart === 1) {
        icarusFiltered = icarusChartData.filter(s => 
          s.name === 'Gt (Raw)' || s.name === 'Sin (Gt) (Raw)'
        );
      }
      
      this.icarusGroup = icarusFiltered.map((s, index) => {
        const solution = this.extractSolutionType(s.name);
        const seriesId = this.extractSeriesIdentifier(s.name);
        
        if (index === 0 && !this.referenceSelections['Icarus'] && icarusFiltered.length > 0) {
          this.referenceSelections['Icarus'] = seriesId;
        }
        
        // For Caz1/Caz2 tabs, Icarus series should be unchecked by default (even if defaultSelected is true)
        // defaultSelected only applies when viewing from Icarus tab itself
        const selectedValue = storedSelections && storedSelections.icarus && storedSelections.icarus[index] !== undefined 
          ? storedSelections.icarus[index] 
          : false;
        return {
          name: `Icarus ${this.updateSeriesNameForNorthReference(s.name)}`,
          selected: selectedValue,
          color: s.color,
          yAxis: icarusYAxis,
          yAxisUnit: this.extractYAxisUnit(icarusYAxis),
          solution: solution,
          isReference: seriesId === this.referenceSelections['Icarus']
        };
      });

      const combinedLegend = [];
      
      if (this.activeSidebar === 'Caz1') {
        caz1ChartData.forEach((s, index) => combinedLegend.push({
          ...s, 
          name: this.updateSeriesNameForNorthReference(s.name), 
          _sourceTab: 'Caz1',
          defaultSelected: this.caz1Group[index]?.selected !== false
        }));
        caz2ChartData.forEach((s, index) => combinedLegend.push({
          ...s, 
          name: `Caz2 ${this.updateSeriesNameForNorthReference(s.name)}`, 
          _sourceTab: 'Caz2',
          defaultSelected: this.caz2Group[index]?.selected !== false
        }));
        if (icarusFiltered.length > 0) {
          icarusFiltered.forEach((s, index) => combinedLegend.push({
            ...s, 
            name: `Icarus ${this.updateSeriesNameForNorthReference(s.name)}`, 
            _sourceTab: 'Icarus',
            defaultSelected: this.icarusGroup[index]?.selected !== false
          }));
        }
      } else {
        caz2ChartData.forEach((s, index) => combinedLegend.push({
          ...s, 
          name: this.updateSeriesNameForNorthReference(s.name), 
          _sourceTab: 'Caz2',
          defaultSelected: this.caz2Group[index]?.selected !== false
        }));
        caz1ChartData.forEach((s, index) => combinedLegend.push({
          ...s, 
          name: `Caz1 ${this.updateSeriesNameForNorthReference(s.name)}`, 
          _sourceTab: 'Caz1',
          defaultSelected: this.caz1Group[index]?.selected !== false
        }));
        if (icarusFiltered.length > 0) {
          icarusFiltered.forEach((s, index) => combinedLegend.push({
            ...s, 
            name: `Icarus ${this.updateSeriesNameForNorthReference(s.name)}`, 
            _sourceTab: 'Icarus',
            defaultSelected: this.icarusGroup[index]?.selected !== false
          }));
        }
      }
      
      this.chartLegendList = combinedLegend;
      
      // Only update chart if not loading for modal
      if (!forModalOnly && this.chartData) {
        this.updateSeries(this.chartData);
        this.plotPointLabel();
        
        // Apply filtering based on selections
        const selectedSeriesNames = [
          ...this.caz1Group.filter(s => s.selected).map(s => s.name),
          ...this.caz2Group.filter(s => s.selected).map(s => s.name),
          ...this.icarusGroup.filter(s => s.selected).map(s => s.name)
        ];
        
        if (selectedSeriesNames.length < this.chartLegendList.length) {
          this.isSeriesFilteringEnabled = true;
          this.filteredSeriesData = this.seriesData.filter(series => 
            selectedSeriesNames.includes(series.name)
          );
        } else {
          this.isSeriesFilteringEnabled = false;
          this.filteredSeriesData = [];
        }
        
        this.renderChart();
        
        if (this.isViewDataGridModalVisible) {
          this.buildMatrixForDataGrid();
        }
      }
    });
  }

  onSeriesSelectionChange(seriesName: string, selected: boolean): void {
    const series = this.availableSeries.find(s => s.name === seriesName);
    if (series) {
      series.selected = selected;
    }
  }

  selectAllSeries(): void {
    this.availableSeries.forEach(series => series.selected = true);
  }

  deselectAllSeries(): void {
    this.availableSeries.forEach(series => series.selected = false);
  }

  // Select/Deselect all for grouped series
  toggleAllCaz1(checked: boolean): void {
    this.caz1Group.forEach(s => s.selected = checked);
  }

  toggleAllCaz2(checked: boolean): void {
    this.caz2Group.forEach(s => s.selected = checked);
  }

  toggleAllIcarus(checked: boolean): void {
    this.icarusGroup.forEach(s => s.selected = checked);
  }

  isAllCaz1Selected(): boolean {
    return this.caz1Group.length > 0 && this.caz1Group.every(s => s.selected);
  }

  isAllCaz2Selected(): boolean {
    return this.caz2Group.length > 0 && this.caz2Group.every(s => s.selected);
  }

  isAllIcarusSelected(): boolean {
    return this.icarusGroup.length > 0 && this.icarusGroup.every(s => s.selected);
  }

  applySeriesSelection(): void {
    let selectedSeriesNames: string[] = [];
    
    if (this.showGroupedSeries) {
      // Save selections for this specific tab
      const tabKey = `${this.activeSidebar}_Chart${this.selectedChart}`;
      const selections = {
        caz1: this.caz1Group.map(s => s.selected),
        caz2: this.caz2Group.map(s => s.selected),
        icarus: this.icarusGroup.map(s => s.selected)
      };
      this.seriesSelectionsPerTab.set(tabKey, selections);
      
      // Collect selected series from all three groups
      selectedSeriesNames = [
        ...this.caz1Group.filter(s => s.selected).map(s => s.name),
        ...this.caz2Group.filter(s => s.selected).map(s => s.name),
        ...this.icarusGroup.filter(s => s.selected).map(s => s.name)
      ];
    } else {
      const tabKey = `${this.activeSidebar}_Chart${this.selectedChart}`;
      const selections = {
        caz1: [],
        caz2: [],
        icarus: this.availableSeries.map(s => s.selected)
      };
      this.seriesSelectionsPerTab.set(tabKey, selections);
      
      selectedSeriesNames = this.availableSeries
        .filter(series => series.selected)
        .map(series => series.name);
    }

    // For Delta Position / Delta Displacement charts always recompute raw delta data
    // because the reference selection may have changed (regardless of checkbox changes).
    if (this.showReferenceColumn && this.chartData) {
      this.updateSeries(this.chartData);
    }

    if (selectedSeriesNames.length === this.chartLegendList.length) {
      // All series selected - disable filtering to show all
      this.isSeriesFilteringEnabled = false;
      this.filteredSeriesData = [];
    } else {
      // Some or no series selected - enable filtering
      this.isSeriesFilteringEnabled = true;
      
      // Rebuild series data for grouped CAZ tabs if not already done above
      if (this.showGroupedSeries && !this.showReferenceColumn) {
        this.updateSeries(this.chartData);
      }
      
      this.filteredSeriesData = this.seriesData.filter(series => 
        selectedSeriesNames.includes(series.name)
      );
    }
    
    this.updateChartWithFilteredSeries();
    this.closeViewSeriesSelectionModal();

    if (this.isViewDataGridModalVisible) {
      this.buildMatrixForDataGrid();
  }
  }

  private updateChartWithFilteredSeries(): void {
    // Recalculate axis bounds from only the visible series so the chart rescales
    this.recalculateAxisBoundsForDisplaySeries();

    this.renderChart();
    
    // Update transformed data for data grid
    const displaySeries = this.getDisplaySeries();
    this.transformedSeriesData = this.transformSeriesData(displaySeries);
    this.buildMatrixForDataGrid();
  }

  /**
   * Recalculate axis min/max from the currently visible (display) series
   * so that the chart rescales when series are filtered.
   * Respects user-saved axis settings, autoScaleWithQC, and special chart rules.
   */
  private recalculateAxisBoundsForDisplaySeries(): void {
    // If user has manually set axis settings, those take precedence — skip auto-rescale
    const axisKey = `${this.activeSidebar}_Chart${this.selectedChart}`;
    const savedAxis = this.axisSettingsPerTab.get(axisKey);
    if (savedAxis) {
      this.xAxisMin = savedAxis.xAxisMin;
      this.xAxisMax = savedAxis.xAxisMax;
      this.yAxisMin = savedAxis.yAxisMin;
      this.yAxisMax = savedAxis.yAxisMax;
      this.xAxisStep = savedAxis.xAxisStep;
      this.yAxisStep = savedAxis.yAxisStep;
      this.setYAxisMin = savedAxis.setYAxisMin;
      return;
    }

    const displaySeries = this.getDisplaySeries();

    let tempYMin = Number.POSITIVE_INFINITY;
    let tempYMax = Number.NEGATIVE_INFINITY;
    this.xAxisMin = null;
    this.xAxisMax = -Infinity;
    let hasValidYData = false;

    displaySeries?.forEach((series) => {
      const isQC = this.isQCSeries(series.name) || series.ExcludeFromAutoScale === true;
      if (isQC && !this.autoScaleWithQC) {
        return;
      }

      series?.data?.forEach((axis: any) => {
        const xValue = Number(axis[0]);
        const yValue = Number(axis[1]);

        if (!isNaN(xValue) && isFinite(xValue)) {
          this.xAxisMax = Math.max(xValue, this.xAxisMax);
          if (this.xAxisMin === null) {
            this.xAxisMin = xValue;
          } else {
            this.xAxisMin = Math.min(xValue, this.xAxisMin);
          }
        }

        if (!isNaN(yValue) && isFinite(yValue)) {
          hasValidYData = true;
          tempYMax = Math.max(yValue, tempYMax);
          tempYMin = Math.min(yValue, tempYMin);
        }
      });
    });

    // Single-point X range
    if (this.xAxisMin !== null && isFinite(this.xAxisMax)) {
      const xRange = this.xAxisMax - this.xAxisMin;
      if (xRange === 0) {
        this.xAxisMax = this.xAxisMin + (Math.abs(this.xAxisMin) * 0.1 || 100);
      }
    }

    if (hasValidYData) {
      this.yAxisMax = tempYMax;
      this.yAxisMin = tempYMin;
      const yRange = this.yAxisMax - this.yAxisMin;
      if (yRange > 0) {
        const padding = yRange * 0.10;
        this.yAxisMax += padding;
        this.yAxisMin -= padding;
      } else {
        this.yAxisMax += 0.1;
        this.yAxisMin -= 0.1;
      }
    } else {
      this.yAxisMax = 1;
      this.yAxisMin = 0;
    }

    // BtDip (id 11) and Delta Displacement (id 16): Y-axis minimum must always be 0
    const yAxisZeroMinCharts = [11, 16];
    if (yAxisZeroMinCharts.includes(this.selectedChart) && !this.setYAxisMin) {
      this.yAxisMin = 0;
    }

    // Gt vs Hsg chart (id 1): X-axis step = 90
    if (this.selectedChart === 1 && this.xAxisName?.includes('Hsg')) {
      this.xAxisStep = 90;
    }
  }

  resetSeriesSelection(): void {
    this.isSeriesFilteringEnabled = false;
    this.filteredSeriesData = [];
    this.updateChartWithFilteredSeries();
    this.closeViewSeriesSelectionModal();
  }

  getSelectedSeriesCount(): number {
    return this.availableSeries.filter(series => series.selected).length;
  }

  getTotalSeriesCount(): number {
    return this.availableSeries.length;
  }

  // Reference Solution Methods (per-group)
  onReferenceSelectionChange(groupName: string, seriesIndex: number): void {
    let selectedSeriesId = '';
    switch(groupName) {
      case 'Caz1':
        selectedSeriesId = this.extractSeriesIdentifier(this.caz1Group[seriesIndex]?.name.replace('Caz1 ', '') || '');
        this.referenceSelections[groupName] = selectedSeriesId;
        this.caz1Group.forEach(s => s.isReference = this.extractSeriesIdentifier(s.name.replace('Caz1 ', '')) === selectedSeriesId);
        break;
      case 'Caz2':
        selectedSeriesId = this.extractSeriesIdentifier(this.caz2Group[seriesIndex]?.name.replace('Caz2 ', '') || '');
        this.referenceSelections[groupName] = selectedSeriesId;
        this.caz2Group.forEach(s => s.isReference = this.extractSeriesIdentifier(s.name.replace('Caz2 ', '')) === selectedSeriesId);
        break;
      case 'Icarus':
        selectedSeriesId = this.extractSeriesIdentifier(this.icarusGroup[seriesIndex]?.name.replace('Icarus ', '') || '');
        this.referenceSelections[groupName] = selectedSeriesId;
        this.icarusGroup.forEach(s => s.isReference = this.extractSeriesIdentifier(s.name.replace('Icarus ', '')) === selectedSeriesId);
        break;
    }
    // For Delta Position / Delta Displacement charts the reference choice directly
    // affects which data collection is used for the delta calculation inside updateSeries.
    // Trigger a full series rebuild immediately so the chart reflects the new reference.
    if (this.showReferenceColumn && this.chartData) {
      this.updateSeries(this.chartData);
      this.applyStoredSeriesSelections();
      this.renderChart();
      if (this.isViewDataGridModalVisible) {
        this.buildMatrixForDataGrid();
      }
      this.cdr.detectChanges();
    }
  }

  private extractSolutionType(seriesName: string): string {
    if (seriesName.includes('(Raw)')) return 'RAW';
    if (seriesName.includes('(TFC)')) return 'TFC';
    if (seriesName.includes('(Trans)')) return 'Trans';
    if (seriesName.includes('(SFE)')) return 'SFE';
    if (seriesName.includes('(OSS)')) return 'OSS';
    return 'RAW';
  }

  private extractSeriesIdentifier(seriesName: string): string {
    const match = seriesName.match(/([A-Z]+(?:\s+MAv)?)\s*\(([^)]+)\)/);
    return match ? `${match[1]} (${match[2]})` : seriesName;
  }

  private extractYAxisUnit(yAxisName: string): string {
    const match = yAxisName.match(/\(([^)]+)\)/);
    return match ? match[1] : yAxisName;
  }

  private shouldShowGroupFilter(chartId: number): boolean {
    const multiServiceCharts = [5, 6, 7, 8, 15, 16];
    return multiServiceCharts.includes(chartId);
  }

  /**
   * Controls whether the "Reference Solution" radio button column appears.
   * Matches WPF FilterGroup property which is only overridden to true
   * in DeltaPositionChartViewModel and DisplacementChartViewModel.
   */
  private shouldShowReferenceColumn(chartId: number): boolean {
    const deltaCharts = [15, 16]; // Delta Position, Delta Displacement
    return deltaCharts.includes(chartId);
  }

  /**
   * Update chart subtitle dynamically based on IcarusSolution property
   * Matches WPF behavior: reads from WorkBenchCalculationResult.IcarusSolution
   * WPF Reference: WorkBenchChartViewModelBase.SetTitle() method
   */
  updateChartSubtitle(): void {
    if (this.activeSidebar !== 'Caz1' && this.activeSidebar !== 'Caz2') {
      this.chartSubtitle = '';
      this.cdr.detectChanges();
      return;
    }
    
    // Read IcarusSolution from workbench service solutions (NOT hardcoded)
    const caz1Solution = this._workbenchService.cazOneSolution;
    const caz2Solution = this._workbenchService.cazTwoSolution;
    
    // Get IcarusSolution enum values
    const caz1SolutionValue = caz1Solution?.IcarusSolution;
    const caz2SolutionValue = caz2Solution?.IcarusSolution;
    
    // Convert enum to display text (matches WPF .ToString() behavior)
    const caz1Text = caz1SolutionValue !== undefined 
      ? this.getIcarusSolutionDisplayText(caz1SolutionValue)
      : 'N/A';
    
    const caz2Text = caz2SolutionValue !== undefined
      ? this.getIcarusSolutionDisplayText(caz2SolutionValue)
      : 'N/A';
    
    this.chartSubtitle = `Caz1=${caz1Text}, Caz2=${caz2Text}`;
    this.cdr.detectChanges();
  }

  /**
   * Get chart subtitle (for template binding)
   */
  getChartSubtitle(): string {
    return this.chartSubtitle;
  }

  /**
   * Convert IcarusSolution enum to display text
   * Angular enum values: TFC=0, Trans=1, SFE=2, OSS=3, RAW=4
   * Matches WPF .ToString() behavior
   */
  private getIcarusSolutionDisplayText(solution: number): string {
    const solutionEnum = solution as MxSIcarusSolution;
    
    switch (solutionEnum) {
      case MxSIcarusSolution.RAW: return 'RAW';
      case MxSIcarusSolution.TFC: return 'TFC';
      case MxSIcarusSolution.Trans: return 'Trans';
      case MxSIcarusSolution.SFE: return 'SFE';
      case MxSIcarusSolution.OSS: return 'OSS';
      default: return 'N/A';
    }
  }

  closeContextMenu(): void {
    this.contextMenuVisible = false;
    this.selectedSeriesForContextMenu = null;
  }

  // Initialize series filtering based on defaultSelected property
  private initializeDefaultSeriesFiltering(): void {
    const unselectedSeries = this.chartLegendList.filter(legend => legend.defaultSelected === false);
    if (unselectedSeries.length > 0) {
      this.isSeriesFilteringEnabled = true;
      const selectedSeriesNames = this.chartLegendList
        .filter(legend => legend.defaultSelected !== false)
        .map(legend => legend.name);
      
      if (this.seriesData && this.seriesData.length > 0) {
        this.filteredSeriesData = this.seriesData.filter(series => 
          selectedSeriesNames.includes(series.name)
        );
      }
    }
  }

  private applyStoredSeriesSelections(): void {
    const tabKey = `${this.activeSidebar}_Chart${this.selectedChart}`;
    const storedSelections = this.seriesSelectionsPerTab.get(tabKey);

    if (!storedSelections) {
      this.isSeriesFilteringEnabled = false;
      this.filteredSeriesData = [];
      this.initializeDefaultSeriesFiltering();
      return;
    }

    let selectedSeriesNames: string[] = [];

    // Check if we have grouped series selections (CAZ tabs)
    const hasGroupedSelections = (storedSelections.caz1?.length > 0) ||
                                  (storedSelections.caz2?.length > 0) ||
                                  (storedSelections.icarus?.length > 0);

    if (hasGroupedSelections && this.showGroupedSeries) {
      // Apply grouped series selections
      const caz1Selected = this.caz1Group
        .filter((item, index) => storedSelections.caz1?.[index])
        .map(item => item.name);

      const caz2Selected = this.caz2Group
        .filter((item, index) => storedSelections.caz2?.[index])
        .map(item => item.name);

      const icarusSelected = this.icarusGroup
        .filter((item, index) => storedSelections.icarus?.[index])
        .map(item => item.name);

      selectedSeriesNames = [...caz1Selected, ...caz2Selected, ...icarusSelected];
    } else if (storedSelections.icarus?.length > 0) {
      // Apply regular series selections (non-grouped)
      selectedSeriesNames = this.chartLegendList
        .filter((legend, index) => storedSelections.icarus[index])
        .map(legend => legend.name);
    } else {
      this.isSeriesFilteringEnabled = false;
      this.filteredSeriesData = [];
      this.initializeDefaultSeriesFiltering();
      return;
    }

    const allSelected = selectedSeriesNames.length === this.chartLegendList.length;

    if (allSelected) {
      this.isSeriesFilteringEnabled = false;
      this.filteredSeriesData = [];
    } else {
      this.isSeriesFilteringEnabled = true;
      this.filteredSeriesData = this.seriesData.filter(series =>
        selectedSeriesNames.includes(series.name)
      );
    }
  }

  toggleSeriesPointLabels(): void {
    if (!this.selectedSeriesForContextMenu) return;

    const seriesIndex = this.selectedSeriesForContextMenu.seriesIndex;
    if (this.chartInstance) {
      // Get current option
      const currentOption: any = this.chartInstance.getOption();

      if (currentOption.series && currentOption.series[seriesIndex]) {
        // Calculate max decimal places from chart legend list (same as renderChart)
        const maxDecimalPlaces = this.chartLegendList.reduce((max, legend) => {
          return legend.DecPlaces ? Math.max(max, legend.DecPlaces) : max;
        }, 0);

        // Update the specific series label directly
        currentOption.series[seriesIndex].label = {
          show: this.showPointLabel,
          position: 'top',
          distance: 5,
          fontSize: 9,
          formatter: (params: any) => {
            // Handle both array format [x, y] and object format
            const value = Array.isArray(params.data) ? params.data[1] : params.value;
            if (value !== null && value !== undefined) {
              const numValue = parseFloat(value);
              return isNaN(numValue) ? '' : numValue.toFixed(Math.max(2, maxDecimalPlaces));
            }
            return '';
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

        this.chartInstance.setOption(currentOption, {
          notMerge: false,
          replaceMerge: ['series']
        });
      }
    }

    this.closeContextMenu();
  }

  showSeriesProperties(): void {
    if (!this.selectedSeriesForContextMenu) return;

    const seriesIndex = this.selectedSeriesForContextMenu.seriesIndex;
    const seriesName = this.selectedSeriesForContextMenu.seriesName;

    this.isSeriesPropertiesModalVisible = true;

    if (this.chartInstance) {
      const option = this.chartInstance.getOption();
      const series: any = option['series'];

      if (series && series[seriesIndex]) {
        const currentSeries = series[seriesIndex];

        // Populate modal data with current series properties
        this.seriesPropertiesData = {
          seriesName: seriesName,
          seriesIndex: seriesIndex,
          pointLabels: this.showPointLabel,
          showPumpStatus: this.showPumpStatus,
          lineColor: currentSeries.lineStyle?.color || '#ffffff',
          lineStyle: currentSeries.lineStyle?.type || 'solid',
          lineWeight: currentSeries.lineStyle?.width || 1,
          markerShape: currentSeries.symbol || 'circle',
          markerSize: currentSeries.symbolSize || 6
        };

        // Store original properties for reset
        this.originalSeriesProperties = { ...this.seriesPropertiesData };
      }
    }

    this.closeContextMenu();
    
    // Force immediate change detection for instant modal display
    this.cdr.detectChanges();
  }

  closeSeriesPropertiesModal(): void {
    this.isSeriesPropertiesModalVisible = false;
  }

  setDefaultSeriesProperties(): void {
    // Reset to original series properties (what it was when modal opened)
    this.seriesPropertiesData = {
      ...this.originalSeriesProperties
    };
  }

  applySeriesProperties(): void {
    this.applySeriesPropertiesOnly();
    this.closeSeriesPropertiesModal();
  }

  applySeriesPropertiesOnly(): void {
    if (!this.chartInstance || this.seriesPropertiesData.seriesIndex === null) return;

    const seriesIndex = this.seriesPropertiesData.seriesIndex;
    const option: any = this.chartInstance.getOption();

    if (option.series && option.series[seriesIndex]) {
      // Update series properties
      option.series[seriesIndex].lineStyle = {
        color: this.seriesPropertiesData.lineColor,
        type: this.seriesPropertiesData.lineStyle,
        width: this.seriesPropertiesData.lineWeight
      };

      option.series[seriesIndex].symbol = this.seriesPropertiesData.markerShape;
      option.series[seriesIndex].symbolSize = this.seriesPropertiesData.markerSize;
      
      // Store showPumpStatus in series for later retrieval
      option.series[seriesIndex].showPumpStatus = this.seriesPropertiesData.showPumpStatus;

      // Calculate max decimal places from chart legend list (same as renderChart)
      const maxDecimalPlaces = this.chartLegendList.reduce((max, legend) => {
        return legend.DecPlaces ? Math.max(max, legend.DecPlaces) : max;
      }, 0);

      // Update point labels - sync with global showPointLabel
      this.showPointLabel = this.seriesPropertiesData.pointLabels;
      this.showPumpStatus = this.seriesPropertiesData.showPumpStatus;
      const plKey = `${this.activeSidebar}_Chart${this.selectedChart}`;
      this.pointLabelPerTab.set(plKey, this.showPointLabel);
      option.series[seriesIndex].label = {
        show: this.showPointLabel,
        position: 'top',
        distance: 5,
        fontSize: 9,
        formatter: (params: any) => {
          // Handle both array format [x, y] and object format
          const value = Array.isArray(params.data) ? params.data[1] : params.value;
          if (value !== null && value !== undefined) {
            const numValue = parseFloat(value);
            return isNaN(numValue) ? '' : numValue.toFixed(Math.max(2, maxDecimalPlaces));
          }
          return '';
        },
        backgroundColor: 'rgba(40, 40, 40, 0.8)',
        borderRadius: 3,
        padding: [2, 4],
        color: '#ffffff',
        borderColor: 'rgba(255, 255, 255, 0.2)',
        borderWidth: 1,
        overflow: 'break'
      };

      option.series[seriesIndex].labelLayout = {
        hideOverlap: true
      };

      // Apply the updated options
      this.chartInstance.setOption(option, {
        notMerge: false,
        replaceMerge: ['series']
      });
    }
  }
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
  private buildMatrixForDataGrid(): void {
    this.matrixColumns = [];
    this.matrixDataRows = [];
    this.matrixData.clear();
    this.highlightedCells.clear();

    if (!this.seriesData || this.seriesData.length === 0) {
      return;
    }
    
    const unitSystem = this._workbenchService.selectedWellData?.UnitSystem ?? 0;
    const isMetric = unitSystem === 1;
    const depthDecimalPlaces = isMetric ? 3 : 2;
    
    const displaySeries = this.getDisplaySeries();
    
    // Collect ALL unique x-values from chart data
    const xValuesSet = new Set<number>();
    displaySeries.forEach(series => {
      if (series.data && series.data.length > 0) {
        series.data.forEach((point: any[]) => {
          const xValue = parseFloat(point[0]);
          if (!isNaN(xValue) && isFinite(xValue)) {
            xValuesSet.add(xValue);
          }
        });
      }
    });
    
    // Sort and create columns
    Array.from(xValuesSet)
      .sort((a, b) => a - b)
      .forEach(exactValue => {
        const displayValue = exactValue.toFixed(depthDecimalPlaces);
        this.matrixColumns.push({
          key: exactValue.toString(),
          name: displayValue,
          rawData: exactValue,
          isHighlight: false
        });
      });
    
    // Build rows
    displaySeries.forEach(series => {
      const row: MatrixRow = {
        seriesName: series.name,
        values: [],
        rawValues: [],
        xValues: []
      };
      const rowDataMap = new Map<string, MatrixDataCell>();
      this.matrixData.set(series.name, rowDataMap);
      
      // Get series-specific decimal places (WPF FormatType precision)
      const seriesDecimalPlaces = series.DecPlaces !== undefined ? series.DecPlaces : (this.yAxisDecimal || 2);
      
      // Map series data by exact x-value
      const seriesDataMap = new Map<number, any[]>();
      if (series.data && series.data.length > 0) {
        series.data.forEach((point: any[]) => {
          const xValue = parseFloat(point[0]);
          seriesDataMap.set(xValue, point);
        });
      }
      
      this.matrixColumns.forEach(column => {
        let foundValue: string = '';
        let foundRawValue: number = NaN;
        let foundXValue: number = column.rawData;
        
        const dataPoint = seriesDataMap.get(column.rawData);
        if (dataPoint) {
          const yValue = parseFloat(dataPoint[1]);
          if (!isNaN(yValue) && isFinite(yValue)) {
            // Use series-specific DecPlaces to match WPF FormatType precision
            foundValue = yValue.toFixed(seriesDecimalPlaces);
            foundRawValue = yValue;
          }
        }
        row.values.push(foundValue);
        row.rawValues.push(foundRawValue);
        row.xValues.push(foundXValue);
        const cellData: MatrixDataCell = {
          data: foundValue,
          rawValue: foundRawValue,
          seriesName: series.name,
          xValue: foundXValue,
          decimal: seriesDecimalPlaces,
          isHighlight: false
        };
        rowDataMap.set(column.key, cellData);
      });

      this.matrixDataRows.push(row);
    });
  }

  onSeriesNameClick(seriesName: string): void {
    const isCurrentlyHighlighted = this.matrixColumns.some(column => {
      const key = this.getCellKey(seriesName, column.key);
      return this.highlightedCells.has(key);
    });
    if (isCurrentlyHighlighted) {
      this.matrixColumns.forEach(column => {
        const key = this.getCellKey(seriesName, column.key);
        this.highlightedCells.delete(key);
      });
    } else {
      this.matrixColumns.forEach(column => {
        const key = this.getCellKey(seriesName, column.key);
        this.highlightedCells.add(key);
      });
    }
  }

  private getCellKey(seriesName: string, columnKey: string): string {
    return `${seriesName}|${columnKey}`;
  }
  copyFullPrecisionDataGrid(): void {
    if (this.matrixDataRows.length === 0 || this.matrixColumns.length === 0) {
      this.message.warning('No data available to copy');
      return;
    }
    const headerRow = ['Series Name', ...this.matrixColumns.map(col => col.name)];
    const dataRows = this.matrixDataRows.map(row => {
      return [row.seriesName, ...row.values];
    });
    const fullData = [headerRow, ...dataRows];
    const text = fullData.map(row => row.join('\t')).join('\n');
    navigator.clipboard.writeText(text).then(() => {
      this.message.success('Data copied to clipboard successfully!');
    }).catch((err) => {
      this.message.error('Failed to copy data to clipboard');
    });
  }

  onSplitterMouseDown(event: MouseEvent): void {
    event.preventDefault();
    this.isDraggingSplitter = true;
    this.startY = event.clientY;
    this.startChartHeight = this.chartHeight;
    this.startDataGridHeight = this.dataGridHeight;
    document.body.style.cursor = 'ns-resize';
    document.body.style.userSelect = 'none';
  }
}
