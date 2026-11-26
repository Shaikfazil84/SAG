import { CommonModule } from '@angular/common';
import { AfterViewInit, Component, HostListener, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ECharts, EChartsOption } from 'echarts';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzModalModule, NzModalService } from 'ng-zorro-antd/modal';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzTableComponent, NzTableModule, NzTableQueryParams } from 'ng-zorro-antd/table';
import { NzTreeModule, NzTreeNodeOptions } from 'ng-zorro-antd/tree';
import { NGX_ECHARTS_CONFIG, NgxEchartsModule } from 'ngx-echarts';
import { Subject, takeUntil } from 'rxjs';
import { ChartAxisScale } from 'src/app/models/Charts/ChartAxisScale';
import { MxSChart } from 'src/app/services/chart.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { ObservatoryService } from 'src/app/services/observatory.service';
import { ChartPropertiesComponent } from './chart-properties/chart-properties.component';
import { DefaultXAxisConfiguration } from 'src/app/models/Charts/DefaultXAxisConfiguration';
import { DefaultYAxisConfiguration } from 'src/app/models/Charts/DefaultYAxisConfiguration';
import { TimeHelperService } from 'src/app/services/time-helper.service';
import { DraggableModalDirective } from 'src/app/directives/draggable-modal.directive';

@Component({
  selector: 'app-charts',
  standalone: true,
  imports: [CommonModule, NgxEchartsModule, NzButtonModule, NzCheckboxModule, NzFormModule, NzSelectModule, NzTableModule, NzTreeModule, FormsModule, NzIconModule, NzModalModule, ChartPropertiesComponent, DraggableModalDirective],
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

export class ChartsComponent implements OnInit, AfterViewInit, OnDestroy {

  @ViewChild('virtualTable', { static: false }) nzTableComponent?: NzTableComponent<any>;
  @ViewChild(ChartPropertiesComponent) chartPropertiesComponent?: ChartPropertiesComponent;
  private destroy$ = new Subject<boolean>();

  public _allChartOptions!: EChartsOption;
  public options: EChartsOption;
  private echartsInstance?: ECharts;
  public charts: MxSChart[] = [];
  private _chartsData;
  public series: any;
  public ChartYAxisScale1 = new ChartAxisScale();

  public selectedRows: any[] = [];
  public selectedChartName: number = 0;
  public contextMenuVisible: boolean = false;
  public chartContextMenuVisible: boolean = false;
  public contextMenuPosition = { top: '0px', left: '0px' };
  public chartContextMenuPosition = { top: '0px', left: '0px' };
  public selChartStr:string = '';
  public showSeriesSelection: boolean = true;
  public showToolbar: boolean = true;
  public showTooltip: boolean = true;
  public showLegend: boolean = true;
  public isSeriesSelectionModalVisible: boolean = false;
  public seriesTreeNodes: NzTreeNodeOptions[] = [];
  public showYAxis: boolean = true;
  public seriesCheckedState: boolean = true;
  public yAxisCheckedState: boolean = true;
  public localTimeZone: string = '';

  public sortKey: string | null = null;
  public sortOrder: string | null = null;
  public sortedObservatoryReadings: any[] = [];
  public tableScrollHeight: string = '700px';
  private horizontalMenuCheckInterval?: number;

  public chartNameArr: Array<any> = [
    {
      name: 'BTotal',
      value: 0,
    },
    {
      name: 'Declination',
      value: 1,
    },
    {
      name: 'Dip',
      value: 2,
    }
  ]
  public defaultXAxisConfiguration: DefaultXAxisConfiguration = new DefaultXAxisConfiguration();

  allChartInit(ec: ECharts) {
    this.echartsInstance = ec;
    // Ensure chart sizes correctly on init
    setTimeout(() => {
      ec.resize();
    }, 100);
  }

  @HostListener('window:resize')
  onResize() {
    this.calculateTableHeight();
    if (this.echartsInstance) {
      this.echartsInstance.resize();
    }
  }

  calculateTableHeight() {
    const headerHeight = 95; // Header + buttons + chart options area
    const footerHeight = 50; // Footer/padding
    const horizontalMenuHeight = this._internalUserCommonService.isHorizontalMenuVisible ? (window.innerHeight * 0.14) : 0;
    const availableHeight = window.innerHeight - headerHeight - footerHeight - horizontalMenuHeight;
    this.tableScrollHeight = `${Math.max(500, availableHeight)}px`;
  }

  getYAxisUnit(): string {
    switch (this.selChartStr) {
      case 'BTotal':
        return '(nT)';
      case 'Dip':
      case 'Declination':
        return '(°)';
      default:
        return '';
    }
  }

  getChartColor(): string {
    switch (this.selChartStr) {
      case 'BTotal':
        return '#69f';
      case 'Dip':
        return '#00d966';
      case 'Declination':
        return '#ff69b4';
      default:
        return '#69f';
    }
  }

  private formatDateTimeLabel(value: any): string {
    const date = new Date(value);
    const day = date.getDate().toString().padStart(2, '0');
    const month = date.toLocaleString('en-GB', { month: 'short' });
    const year = date.getFullYear().toString().slice(-2);
    const hours = date.getHours().toString().padStart(2, '0');
    const minutes = date.getMinutes().toString().padStart(2, '0');
    const seconds = date.getSeconds().toString().padStart(2, '0');
    return `${day}-${month}-${year} ${hours}:${minutes}:${seconds}`;
  }

  ngOnInit() {
    // Initialize time zone using existing TimeHelperService (matches WPF's LocalTimeZone property)
    this.localTimeZone = this.timeHelper.getLocalTimeZone();
    this.selectedChartName = 0; // Reset to BTotal
    const selectedChart = this.chartNameArr.find(item => item.value === this.selectedChartName);
    this.selChartStr = selectedChart?.name || 'BTotal';
    this.updateSeriesTreeNodes();
    this.GenerateChart();
    this.GetAllChartData();
    this.calculateTableHeight(); // Calculate initial table height
    this._internalUserCommonService.xAxisObChartsSettingsData
      .pipe(takeUntil(this.destroy$))
      .subscribe((data) => {
        if (data) {
          this.defaultXAxisConfiguration = data;
          this.GetAllChartData();
          if (this.echartsInstance) {
            this.echartsInstance.setOption(this._allChartOptions);
          }
        }
      });

    this._internalUserCommonService.yAxisSettingsData
      .pipe(takeUntil(this.destroy$))
      .subscribe((data) => {
        if (data) {
          this.ChartYAxisScale1 = data;
          this.GetAllChartData();
          if (this.echartsInstance) {
            this.echartsInstance.setOption(this._allChartOptions);
          }
        }
      });

    // Subscribe to horizontal menu changes to resize chart
    this._internalUserCommonService.updateContentHeight
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => {
        if (this.echartsInstance) {
          // Use requestAnimationFrame to ensure browser has recalculated layout
          requestAnimationFrame(() => {
            this.echartsInstance?.resize();
            // Double-check after transition
            setTimeout(() => {
              this.echartsInstance?.resize();
            }, 350);
          });
        }
      });
  }

  constructor(
    public _observatoryService: ObservatoryService,
    public _internalUserCommonService: InternalUserCommonService,
    private _notification: NzNotificationService,
    private modal: NzModalService,
    private timeHelper: TimeHelperService
  ) {
    this._observatoryService.isChartDataChange
      .pipe(takeUntil(this.destroy$))
      .subscribe(data => {
      if (data) {
        // Update selectedChartName to match the current chart in service
        const currentChart = this.chartNameArr.find(item => item.name === this._observatoryService.selOption);
        if (currentChart) {
          this.selectedChartName = currentChart.value;
        }
        this.selChartStr = this._observatoryService.selOption || 'BTotal';
        this.sortKey = null;
        this.sortOrder = null;
        this.sortedObservatoryReadings = [...this._observatoryService.observatoryReadings];
        if (this._observatoryService.resetChartAxisRange) {
          this.defaultXAxisConfiguration.min = NaN;
          this.defaultXAxisConfiguration.max = NaN;
          this._observatoryService.resetChartAxisRange = false;
        }
        this.GenerateChart();
        this.GetAllChartData();
        if (this.echartsInstance) {
          this.echartsInstance.setOption(this._allChartOptions, true);
        }
      }      
    })
  }

  reloadChartZoom() {
    if (this.echartsInstance) {
      this.echartsInstance.dispatchAction({
        type: 'dataZoom',
        start: 0,
        end: 100
      });
    }
  }

  GetAllChartData() {
    this._allChartOptions = {
      color: [this.getChartColor()],
      grid: {
        left: 75,
        right: this.showLegend ? 120 : 20,
        top: 30,
        bottom: 70,
        containLabel: true
      },
      legend: this.showLegend ? {
        data: [this.selChartStr],
        right: 20,
        top: 'middle',
        orient: 'vertical',
        textStyle: {
          color: '#ccc'
        },
        selectedMode: false
      } : { show: false },
      tooltip: this.showTooltip ? {
        trigger: 'axis',
        formatter: (params) => {
          const point = params[0];
          return `X: ${this.formatDateTimeLabel(point.value[0])}<br/>Y: ${point.value[1]}`;
        }
      } : { show: false },
      xAxis: {
        type: 'time',
        min: !isNaN(this.defaultXAxisConfiguration.min as number) && this.defaultXAxisConfiguration.min !== null ? this.defaultXAxisConfiguration.min : undefined,
        max: !isNaN(this.defaultXAxisConfiguration.max as number) && this.defaultXAxisConfiguration.max !== null ? this.defaultXAxisConfiguration.max : undefined,
        interval: !isNaN(this.defaultXAxisConfiguration.interval as number) && this.defaultXAxisConfiguration.interval !== null ? this.defaultXAxisConfiguration.interval : undefined,
        name: 'Date/Time',
        nameLocation: 'middle',
        nameGap: 60,
        nameTextStyle: {
          color: '#ccc',
          fontSize: 12,
          fontWeight: 'bold'
        },
        axisLabel: {
          formatter: (value) => this.formatDateTimeLabel(value),
          rotate: 25,
          color: '#ccc',
          fontSize: 10,
          margin: 8,
          hideOverlap: true as any  // TypeScript 
          
        },
        splitLine: {
          show: this.defaultXAxisConfiguration.splitLine.show,
          lineStyle: { 
            color: this.defaultXAxisConfiguration.splitLine.lineStyle.color,
            width: this.defaultXAxisConfiguration.splitLine.lineStyle.width,
            type: this.defaultXAxisConfiguration.splitLine.lineStyle.type
          }
        },
        axisTick: {
          show: true,
          inside: this.defaultXAxisConfiguration.tickMark === 1, // 0=Outside, 1=Inside, 2=Across
          length: this.defaultXAxisConfiguration.tickMark === 2 ? 10 : 5 // Longer for Across
        },
        splitArea: {
          show: this.defaultXAxisConfiguration.splitArea.show,
          areaStyle: {
            color: this.defaultXAxisConfiguration.splitArea.areaStyle.color
          }
        }
      },
      yAxis: {
        type: 'value',
        min: !isNaN(this.ChartYAxisScale1.defaultMin) && this.ChartYAxisScale1.defaultMin !== null ? this.ChartYAxisScale1.defaultMin : undefined,
        max: !isNaN(this.ChartYAxisScale1.defaultMax) && this.ChartYAxisScale1.defaultMax !== null ? this.ChartYAxisScale1.defaultMax : undefined,
        interval: !isNaN(this.ChartYAxisScale1.defaultStep) && this.ChartYAxisScale1.defaultStep !== null ? this.ChartYAxisScale1.defaultStep : undefined,
        name: `${this.selChartStr} ${this.getYAxisUnit()}`,
        nameLocation: 'middle',
        nameGap: 55,
        nameTextStyle: {
          color: '#ccc',
          fontSize: 12,
          fontWeight: 'bold'
        },
        axisLabel: {
          formatter: (value: number) => {
            const decimals = this.ChartYAxisScale1.decimalPlaces ?? 2;
            return value.toFixed(decimals);
          }
        },
        axisTick: {
          show: true,
          inside: this.ChartYAxisScale1.tickMark === 1, // 0=Outside, 1=Inside, 2=Across (using Inside for Across)
          length: this.ChartYAxisScale1.tickMark === 2 ? 10 : 5 // Longer for Across
        },
        splitLine: {
          show: this.ChartYAxisScale1.splitLine.show,
          lineStyle: {
            color: this.ChartYAxisScale1.splitLine.lineStyle.color,
            width: this.ChartYAxisScale1.splitLine.lineStyle.width,
            type: this.ChartYAxisScale1.splitLine.lineStyle.type
          }
        },
        splitArea: {
          show: this.ChartYAxisScale1.splitArea.show,
          areaStyle: {
            color: this.ChartYAxisScale1.splitArea.areaStyle.color
          }
        }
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
      dataZoom: [
        {
          type: 'slider',
          xAxisIndex: 0,
          height: 10,
          bottom: 0,
          filterMode: 'weakFilter',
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
          labelFormatter: function (value) {
            const date = new Date(new Date(Number(value)).toLocaleString('en-GB', { timeZone: 'Asia/Kolkata' }));
            const day = date.getDate().toString().padStart(2, '0');
            const month = date.toLocaleString('en-GB', { month: 'short' });
            const year = date.getFullYear().toString().slice(-2);
            const hours = date.getHours().toString().padStart(2, '0');
            const minutes = date.getMinutes().toString().padStart(2, '0');
            const seconds = date.getSeconds().toString().padStart(2, '0');
            return `${day}-${month}-${year} ${hours}:${minutes}:${seconds}`;
          }
        },
        {
          type: 'slider',
          yAxisIndex: 0,
          filterMode: 'none',
          width: 10,
          left: 10,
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
      ],
      series: this.series
    }
  }

  GenerateChart() {
    const chartColor = this.getChartColor();
    this.series = [{
      name: this.selChartStr,
      data: [] = this._observatoryService.mergerdSeries,
      type: 'line',
      lineStyle: {
        width: 1,
        color: chartColor
      },
      itemStyle: {
        color: chartColor
      },
      symbol: 'none'
    }];
    this.getYScaleValue(this._observatoryService.yseries);
    this.calculateYAxisScaleValues();
    this.setXAxisDefaultRange();
  }

  private setXAxisDefaultRange() {
    if (this._observatoryService.mergerdSeries && this._observatoryService.mergerdSeries.length > 0) {
      const firstPoint = this._observatoryService.mergerdSeries[0];
      const lastPoint = this._observatoryService.mergerdSeries[this._observatoryService.mergerdSeries.length - 1];

      if (isNaN(this.defaultXAxisConfiguration.min as number) || this.defaultXAxisConfiguration.min === null) {
        this.defaultXAxisConfiguration.min = new Date(firstPoint[0]);
      }
      if (isNaN(this.defaultXAxisConfiguration.max as number) || this.defaultXAxisConfiguration.max === null) {
        this.defaultXAxisConfiguration.max = new Date(lastPoint[0]);
      }
    }
  }

  private getYScaleValue(values: number[]) {
    const filteredValues = values.filter(value => value !== null && !isNaN(value));

    let minValue = Math.min(...filteredValues);
    let maxValue = Math.max(...filteredValues);
    // if (isNaN(this.ChartYAxisScale1.actualMin) || this.ChartYAxisScale1.actualMin > minValue) {
    //   this.ChartYAxisScale1.actualMin = minValue;
    //   this.ChartYAxisScale1.defaultMin = minValue;
    // }
    // if (isNaN(this.ChartYAxisScale1.actualMax) || this.ChartYAxisScale1.actualMax < maxValue) {
    //   this.ChartYAxisScale1.actualMax = maxValue;
    //   this.ChartYAxisScale1.defaultMax = maxValue;
    // }
    this.ChartYAxisScale1.actualMin = minValue;
    this.ChartYAxisScale1.defaultMin = minValue;
    this.ChartYAxisScale1.actualMax = maxValue;
    this.ChartYAxisScale1.defaultMax = maxValue;
  }

  private calculateYAxisScaleValues() {
    this.ChartYAxisScale1.defaultMin = parseFloat(this.calculateMin(this.ChartYAxisScale1.actualMin, this.ChartYAxisScale1.actualMax, NaN, 1, false).toFixed(5));
    this.ChartYAxisScale1.defaultMax = parseFloat(this.calculateMax(this.ChartYAxisScale1.actualMin, this.ChartYAxisScale1.actualMax, NaN, 1, false).toFixed(5));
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

  private valueOutOfRange(calcValue: number, defaultValue: number, plus: number): boolean {
    if (plus > 0) {
      return isNaN(defaultValue) || defaultValue > calcValue;
    } else {
      return isNaN(defaultValue) || defaultValue < calcValue;
    }
  }

  onShowChart() {
    this._observatoryService.isChartVisible = true;
    this._observatoryService.isDataVisible = false;
  }

  onShowData() {
    this._observatoryService.isChartVisible = false;
    this._observatoryService.isDataVisible = true;
    this.sortedObservatoryReadings = [...this._observatoryService.observatoryReadings];
    this.calculateTableHeight(); // Recalculate height when switching to data tab
  }

  sortObservatoryData(params: NzTableQueryParams): void {
    const col = params.sort.find(s => s.value);
    this.sortKey = col ? col.key : null;
    this.sortOrder = col ? col.value : null;
    const data = [...this._observatoryService.observatoryReadings];
    if (this.sortKey && this.sortOrder) {
      const key = this.sortKey;
      const asc = this.sortOrder === 'ascend';
      data.sort((a, b) => {
        const va = a[key];
        const vb = b[key];
        if (va == null && vb == null) return 0;
        if (va == null) return asc ? -1 : 1;
        if (vb == null) return asc ? 1 : -1;
        if (typeof va === 'string') return asc ? va.localeCompare(vb) : vb.localeCompare(va);
        return asc ? va - vb : vb - va;
      });
    }
    this.sortedObservatoryReadings = data;
  }

  public changeChart(selected: any) {
    this.selectedChartName = selected;
    const selectedChart = this.chartNameArr.find(item => item.value === this.selectedChartName);
    this.selChartStr = selectedChart.name;
    this.updateSeriesTreeNodes();
    this._observatoryService.onChartSelection(selectedChart.name);
    // Ensure yAxis title updates immediately
    if (this._allChartOptions && this.echartsInstance) {
      const updatedOptions = {
        ...this._allChartOptions,
        yAxis: {
          ...this._allChartOptions.yAxis,
          name: `${this.selChartStr} ${this.getYAxisUnit()}`
        },
        legend: this.showLegend ? { ...(this._allChartOptions.legend || {}), data: [this.selChartStr] } : { show: false }
      };
      this.echartsInstance.setOption(updatedOptions, true);
    }
  }

  copySelectedData(): void {
    if (this.selectedRows.length === 0) {
      this._notification.info('Info', 'No rows selected to copy!');
      this.contextMenuVisible = false;
      return;
    }

    this.contextMenuVisible = false;

    // Show confirmation dialog
    this.modal.confirm({
      nzTitle: 'Copy Cells',
      nzContent: 'Do you want to copy the headers as well as the data?',
      nzOkText: 'Yes',
      nzCancelText: 'No',
      nzOnOk: () => this.performCopy(true),
      nzOnCancel: () => this.performCopy(false)
    });
  }

  private performCopy(includeHeaders: boolean): void {
    const table = document.querySelector('nz-table');
    let textToCopy = '';

    if (includeHeaders && table) {
      const headerText = Array.from(table.querySelectorAll('thead th'))
        .map(th => th.textContent?.trim()).join('\t');
      textToCopy = headerText + '\n';
    }

    const rowsText = this.selectedRows.map((row, index) =>
      `${index + 1}\t${this._internalUserCommonService.formatDateToDDMMMYY(row.DateTime)}\t${row.Dip}\t${row.BTotal.toFixed(0)}\t${row.Declination}\t${row.BgsWebSiteName}\t${row.Id}`
    ).join('\n');

    textToCopy += rowsText;

    const textarea = document.createElement('textarea');
    textarea.value = textToCopy;
    document.body.appendChild(textarea);
    textarea.select();

    const success = document.execCommand('copy');
    document.body.removeChild(textarea);

    if (success) {
      this._notification.success('Success', 'Data copied successfully');
      this.selectedRows = [];
    } else {
      this._notification.error('Error', 'Failed to copy text to clipboard');
    }
  }

  selectAllRows(): void {
    this._observatoryService.observatoryReadings.forEach(row => row.selected = true);
    this.selectedRows = [...this._observatoryService.observatoryReadings];
    this.contextMenuVisible = false;
  }

  // onRowClick(row: any): void {
  //   if (row.selected) {
  //     row.selected = false;
  //     this.selectedRows = this.selectedRows.filter(selectedRow => selectedRow !== row);
  //   } else {
  //     row.selected = true;
  //     this.selectedRows.push(row);
  //   }
  // }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent): void {
    // Close context menu when clicking outside
    this.contextMenuVisible = false;
    this.chartContextMenuVisible = false;
  }

  onRightClick(event: MouseEvent): void {
    event.preventDefault();
    event.stopPropagation(); // Prevent the document click from closing it immediately
    this.contextMenuVisible = true;
    this.contextMenuPosition = { top: `${event.clientY}px`, left: `${event.clientX}px` };
  }

  onChartRightClick(event: MouseEvent): void {
    event.preventDefault();
    event.stopPropagation();
    this.chartContextMenuVisible = true;
    this.chartContextMenuPosition = { top: `${event.clientY}px`, left: `${event.clientX}px` };
  }

  toggleSeriesSelection(): void {
    this.updateSeriesTreeNodes();
    this.isSeriesSelectionModalVisible = true;
    this.chartContextMenuVisible = false;
  }

  updateSeriesTreeNodes(): void {
    const unit = this.getYAxisUnit();
    const yAxisTitle = `${this.selChartStr} ${unit}`.trim();
    this.seriesTreeNodes = [
      {
        title: 'Series',
        key: 'series-header',
        checked: this.seriesCheckedState,
        expanded: true,
        children: [
          {
            title: this.selChartStr,
            key: 'series-data',
            selectable: false,
            disableCheckbox: true,
            isLeaf: true
          }
        ]
      },
      {
        title: 'Y Axis',
        key: 'yaxis-header',
        checked: this.yAxisCheckedState,
        expanded: true,
        children: [
          {
            title: yAxisTitle,
            key: 'yaxis-data',
            selectable: false,
            disableCheckbox: true,
            isLeaf: true
          }
        ]
      }
    ];
  }

  closeSeriesSelectionModal(): void {
    this.isSeriesSelectionModalVisible = false;
  }

  onSeriesTreeCheck(event: any): void {
    const checkedNode = event.node;
    const checkedKey = checkedNode.key;
    
    if (checkedKey === 'series-header') {
      const yAxisNode = this.seriesTreeNodes.find(n => n.key === 'yaxis-header');
      if (yAxisNode) {
        yAxisNode.checked = checkedNode.isChecked;
      }
    } else if (checkedKey === 'yaxis-header') {
      if (!checkedNode.isChecked) {
        const seriesNode = this.seriesTreeNodes.find(n => n.key === 'series-header');
        if (seriesNode) {
          seriesNode.checked = false;
        }
      }
    }
    this.seriesTreeNodes = [...this.seriesTreeNodes];
  }

  applySeriesSelection(): void {
    const seriesNode = this.seriesTreeNodes.find(n => n.key === 'series-header');
    const yAxisNode = this.seriesTreeNodes.find(n => n.key === 'yaxis-header');
    
    this.seriesCheckedState = seriesNode?.checked || false;
    this.yAxisCheckedState = yAxisNode?.checked || false;
    
    this.showYAxis = this.seriesCheckedState && this.yAxisCheckedState;
    
    if (this.echartsInstance) {
      const updatedOptions = {
        ...this._allChartOptions,
        yAxis: this.showYAxis ? this._allChartOptions.yAxis : { show: false },
        series: this.seriesCheckedState ? this._allChartOptions.series : []
      };
      this.echartsInstance.setOption(updatedOptions, true);
    }
    
    this.isSeriesSelectionModalVisible = false;
  }

  toggleToolbar(): void {
    this.showToolbar = !this.showToolbar;
    this.chartContextMenuVisible = false;
  }

  toggleTooltip(): void {
    this.showTooltip = !this.showTooltip;
    if (this.echartsInstance) {
      const updatedOptions = {
        ...this._allChartOptions,
        tooltip: this.showTooltip ? {
          trigger: 'axis',
          formatter: (params) => {
            const point = params[0];
            return `X: ${this.formatDateTimeLabel(point.value[0])}<br/>Y: ${point.value[1]}`;
          }
        } : { show: false }
      };
      this.echartsInstance.setOption(updatedOptions, true);
    }
    this.chartContextMenuVisible = false;
  }

  toggleLegend(): void {
    this.showLegend = !this.showLegend;
    if (this.echartsInstance) {
      const updatedOptions = {
        ...this._allChartOptions,
        legend: this.showLegend ? {
          data: [this.selChartStr],
          right: 20,
          top: 'middle',
          orient: 'vertical',
          textStyle: { color: '#ccc' },
          selectedMode: false
        } : { show: false }
      };
      this.echartsInstance.setOption(updatedOptions, true);
    }
    this.chartContextMenuVisible = false;
  }

  openChartProperties(): void {
    this.showChartProperties();
    this.chartContextMenuVisible = false;
  }

  copyChartFullPrecision(): void {
    this.saveChartAsImage();
    this.chartContextMenuVisible = false;
  }

  saveChartAsImage(): void {
    if (!this.echartsInstance) {
      console.error('Chart instance not found.');
      this._notification.error('Error', 'Chart not ready. Please try again.');
      return;
    }

    try {
      // Get the chart title
      const chartTitle = `${this._observatoryService.selOption}: IIFR data for ${this._observatoryService.selDescription}`;
      
      // Create a temporary canvas to combine title and chart
      const tempCanvas = document.createElement('canvas');
      const chartCanvas = document.querySelector('app-charts canvas') as HTMLCanvasElement;
      
      if (!chartCanvas) {
        console.error('Chart canvas not found.');
        this._notification.error('Error', 'Chart canvas not found.');
        return;
      }

      const ctx = tempCanvas.getContext('2d');
      if (!ctx) {
        console.error('Could not get canvas context.');
        return;
      }

      // Set canvas size (add extra height for title)
      const titleHeight = 60;
      tempCanvas.width = chartCanvas.width;
      tempCanvas.height = chartCanvas.height + titleHeight;

      // Fill background
      ctx.fillStyle = '#2f3e46';
      ctx.fillRect(0, 0, tempCanvas.width, tempCanvas.height);

      // Draw title
      ctx.fillStyle = '#ffffff';
      ctx.font = 'bold 18px Arial';
      ctx.textAlign = 'center';
      ctx.fillText(chartTitle, tempCanvas.width / 2, 35);

      // Draw chart below title
      ctx.drawImage(chartCanvas, 0, titleHeight);

      // Convert to blob and copy to clipboard
      tempCanvas.toBlob((blob) => {
        if (blob) {
          const item = new ClipboardItem({ 'image/png': blob });
          navigator.clipboard.write([item]).then(() => {
            this._notification.success('Success', 'Chart copied to clipboard.');
          }).catch((err) => {
            console.error('Failed to copy to clipboard:', err);
            // Fallback: download the image
            const imageURL = tempCanvas.toDataURL('image/png');
            const link = document.createElement('a');
            link.href = imageURL;
            link.download = 'chart.png';
            link.click();
            this._notification.info('Info', 'Chart downloaded. Clipboard access denied.');
          });
        }
      }, 'image/png');
    } catch (error) {
      console.error('Error saving chart:', error);
      this._notification.error('Error', 'Failed to save chart.');
    }
  }

  trackByIndex(_: number, data: any): number {
    return data.index;
  }

  //chart settings
  public isObservatoryChartPropModalVisible: boolean = false;
  showChartProperties() {
    this.isObservatoryChartPropModalVisible = true;
  }

  closeChartPropertiesModal() {
    this.isObservatoryChartPropModalVisible = false;
  }

  updateXAxisSettings() {
    this._internalUserCommonService.xAxisObChartsSettingsData
      .pipe(takeUntil(this.destroy$))
      .subscribe(data => {
      this.defaultXAxisConfiguration.min = data.min
      this.defaultXAxisConfiguration.max = data.max
      this.defaultXAxisConfiguration.interval = data.interval
      this.defaultXAxisConfiguration = data

    })
  }

  applyChartProperties() {
    if (this.chartPropertiesComponent) {
      this.chartPropertiesComponent.applyXAxisChanges();
      this.chartPropertiesComponent.applyYAxisChanges();
    }
    this.GetAllChartData();
    if (this.echartsInstance) {
      this.echartsInstance.setOption(this._allChartOptions);
    }
  }

  submitChartProperties() {
    if (this.chartPropertiesComponent) {
      this.chartPropertiesComponent.applyXAxisChanges();
      this.chartPropertiesComponent.applyYAxisChanges();      
    }
    this.GetAllChartData();
    if (this.echartsInstance) {
      this.echartsInstance.setOption(this._allChartOptions);
    }
    this.isObservatoryChartPropModalVisible = false;
  }

  ngAfterViewInit(): void {
    this.nzTableComponent?.cdkVirtualScrollViewport?.scrolledIndexChange
      .pipe(takeUntil(this.destroy$)).subscribe((data: number) => { });
    
    // Recalculate table height after view initialization
    setTimeout(() => {
      this.calculateTableHeight();
    }, 100);
    
    // Watch for horizontal menu visibility changes and recalculate height
    this.horizontalMenuCheckInterval = window.setInterval(() => {
      if (this._observatoryService.isDataVisible) {
        this.calculateTableHeight();
      }
    }, 500);
  }

  ngOnDestroy(): void {
    // Clear interval to prevent memory leak
    if (this.horizontalMenuCheckInterval) {
      window.clearInterval(this.horizontalMenuCheckInterval);
    }
    
    this.destroy$.next(true);
    this.destroy$.complete();
  }

  public lastSelectedObservatoryRow: number | null = null;

  @HostListener('document:keydown', ['$event'])
  onKeyDown(event: KeyboardEvent): void {
    // Only handle Ctrl+A when data view is visible
    if (!this._observatoryService.isDataVisible) {
      return;
    }
    
    // Handle Ctrl+A for Select All
    if (event.ctrlKey && (event.key === 'a' || event.key === 'A')) {
      event.preventDefault();
      this.selectAllRows();
    }
  }

  onSelectRow(event: MouseEvent, rawData: any, rawIndex: number): void {
    if (!(event.ctrlKey || event.shiftKey)) {
      this.clearSelection();
      this.selectedRows.push(rawData);
      this.lastSelectedObservatoryRow = rawIndex;
    } else if (event.ctrlKey) {
      if (this.isSelected(rawData)) {
        this.selectedRows = this.selectedRows.filter(data => data !== rawData);
      } else {
        this.selectedRows.push(rawData);
      }
      this.lastSelectedObservatoryRow = rawIndex;
    } else if (event.shiftKey) {
      if (this.selectedRows.length > 0) {
        const lastSelectedRawIndex = this._observatoryService.observatoryReadings.findIndex(data => data === this.selectedRows[this.selectedRows.length - 1]);
        const start = Math.min(rawIndex, lastSelectedRawIndex);
        const end = Math.max(rawIndex, lastSelectedRawIndex);
        for (let i = start; i <= end; i++) {
          if (!this.isSelected(this._observatoryService.observatoryReadings[i])) {
            this.selectedRows.push(this._observatoryService.observatoryReadings[i]);
          }
        }
      } else {
        this.selectedRows.push(rawData);
      }
    }
    this.lastSelectedObservatoryRow = rawIndex;
  }

  clearSelection(): void {
    this.selectedRows = [];
    this.lastSelectedObservatoryRow = null;
  }

  isSelected(rawData: any): boolean {
    return this.selectedRows.includes(rawData);
  }

}
