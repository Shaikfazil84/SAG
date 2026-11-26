import { CommonModule } from '@angular/common';
import { Component, Input, OnChanges } from '@angular/core';
import { NgZorroAntdModule } from '../../shared/shared-module/ng-zorro-antd.module';
import { NGX_ECHARTS_CONFIG, NgxEchartsModule } from 'ngx-echarts';
import * as echarts from 'echarts';
import { EChartsOption } from 'echarts';
import { DefaultXAxisConfiguration } from '../../models/DefaultXAxisConfiguration';
import { DefaultYAxisConfiguration } from '../../models/DefaultYAxisConfiguration';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MeasurementUnit } from '../../models/MeasurementUnit';

@Component({
  selector: 'app-view-charts',
  imports: [CommonModule, NgZorroAntdModule, FormsModule, ReactiveFormsModule, NgxEchartsModule],
  providers: [
    {
      provide: NGX_ECHARTS_CONFIG,
      useValue: { echarts }
    }
  ],
  templateUrl: './view-charts.component.html',
  styleUrl: './view-charts.component.less'
})
export class ViewChartsComponent {
  @Input() data: any[] = [];
  @Input() measurmentUnit: MeasurementUnit;
  public surveys: any[] = [];
  public _allSurveyChartOption: EChartsOption;
  public azimuthChartOption: EChartsOption;
  public inclinationChartOption: EChartsOption;
  public selectedAzimuthType: number = 2;
  public selectedSurveyChart: number = 1;
  public chartDataArray: Array<any> = [];
  public defaultXAxisConfiguration: DefaultXAxisConfiguration = new DefaultXAxisConfiguration()
  public defaultYAxisConfiguration: DefaultYAxisConfiguration = new DefaultYAxisConfiguration();
  public chartNameArr: Array<any> = [{ name : 'Azimuth', value: 0, chartName: 'Depth vs Azimuth' }, {name: 'Inclination', value: 1, chartName: 'Depth vs Inclination' }]
  public azimuthOptions: Array<any> = [{value: 1, label: '-180° - 180°'}, {value:2, label: '0° - 360°'}]

  constructor() {
  }

  ngOnInit(): void {
    debugger;
    this.surveys = this.data;
    this.showChart(this.selectedAzimuthType);
  }

  showChart(selectedType: number){
    this.selectedAzimuthType = selectedType;
    this.loadSurvyChartData();
    this.generateSurveyChart(this.selectedSurveyChart);
  }

  loadSurvyChartData(){
    const seriesConfig = [
      {
        chartName: 'Depth vs Azimuth',
        xAxisName: `Depth (${this.measurmentUnit.depthUnit})`,
        yAxisName: `Azimuth (${this.measurmentUnit.azimuthUnit})`,
        series: [
          {name: 'Azimuth', yField: 'azimuth', color: '#A8654E'}
        ]
      },
      {
        chartName: 'Depth vs Inclination',
        xAxisName: `Depth (${this.measurmentUnit.depthUnit})`,
        yAxisName: `Inclination (${this.measurmentUnit.inclinationUnit})`,
        series: [
          {name: 'Inclination', yField: 'inclination', color: '#A85E90'}
        ]
      }
    ]

    this.chartDataArray = seriesConfig.map((config) => ({
      name: config.chartName,
      xAxisName: config.xAxisName,
      yAxisName: config.yAxisName,
      series: config.series.map((seriesItem) => ({
        name: seriesItem.name,
        type: 'line',
        color: seriesItem.color,
        showSymbol: 'none',
        data: this.surveys.map((item) => ({
          x: item.depth?.toFixed(2) ?? NaN,
          y: this.formatAzimuth(item[seriesItem.yField])
        })),
      })),
    }));

  }

  generateSurveyChart(index: number){
    const selectedChart = this.chartDataArray[index];
    this._allSurveyChartOption = {
      legend: {
        show: true,
        type: 'scroll',
        orient: 'horizontal',
        right: "0%",
        top: '0%',
        textStyle: {
          color: '#ffffff',
        },
        itemWidth: 12,
        itemHeight: 12,
        itemStyle: {
          borderRadius: 6,
          borderWidth: 1,
        },
        icon: 'roundRect'
      },
      grid: {
        left: '100px',
        right: '10px',
        bottom: '70px',
        top: '30px',
      },
      tooltip: {
        show: true,
        trigger: 'axis',
        axisPointer: {
          type: 'line',
        },
        padding: 0,
        formatter: function (params) {
          if (!Array.isArray(params)) return 'N/A';

          const depth = params[0]?.axisValue || 'N/A'; // Depth is the X-axis value

          let tooltipContent = params
            .map((item) => {
              const seriesName = item.seriesName || 'N/A';
              const dataValue = typeof item.data === 'number' ? item.data.toFixed(4) : 'N/A';
              return `
              <div style="margin-bottom: 5px;">
                <strong>${seriesName}</strong>: ${dataValue}
              </div>
            `;
            })
            .join('');

          return `
          <div style="background-color:#363434;color:#fff;border-radius:4px;padding:10px;line-height:1.5">
            <div style="margin-bottom: 5px;">
              <strong>${selectedChart?.xAxisName}</strong>: ${depth}
            </div>
            ${tooltipContent}
          </div>
        `;
        },
      },
      title: {
        text: selectedChart.name,
        show: false,
        left: 'center',
        top: 'top',
        textStyle: {
          fontSize: 16,
          color: '#fff',
        },
      },
      animation: false,
      xAxis: {
        type: 'category',
        name: selectedChart.xAxisName,
        data: selectedChart.series[0].data.map((d) => d.x),
        nameTextStyle: {
          color: this.defaultYAxisConfiguration.splitLine.lineStyle.color,
        },
        axisLine: {
          lineStyle: {
            color: '#eee',
          },
        },
        nameLocation: 'middle',
        nameGap: 35,
        axisLabel: {
          color: this.defaultYAxisConfiguration.splitLine.lineStyle.color,
        },
        splitLine: {
          show: this.defaultXAxisConfiguration.splitLine.show,
          lineStyle: {
            color: this.defaultXAxisConfiguration.splitLine.lineStyle.color,
            width: this.defaultXAxisConfiguration.splitLine.lineStyle.width,
            type: this.defaultXAxisConfiguration.splitLine.lineStyle.type,
          },
        },
      },
      yAxis: {
        type: 'value',
        name: selectedChart.yAxisName,
        nameLocation: 'middle',
        nameGap: 45,
        axisLabel: {
          color: this.defaultYAxisConfiguration.splitLine.lineStyle.color,
        },
        nameTextStyle: {
          color: this.defaultYAxisConfiguration.splitLine.lineStyle.color,
        },
        axisLine: {
          lineStyle: {
            color: '#eee',
          },
        },
        splitLine: {
          show: this.defaultYAxisConfiguration.splitLine.show,
          lineStyle: {
            color: this.defaultYAxisConfiguration.splitLine.lineStyle.color,
            width: this.defaultYAxisConfiguration.splitLine.lineStyle.width,
            type: this.defaultYAxisConfiguration.splitLine.lineStyle.type,
          },
        },
      },
      series: selectedChart.series.map((seriesItem) => ({
        name: seriesItem.name,
        showSymbol: false,
        connectNulls: true,
        type: 'line',
        color: seriesItem.color,
        data: seriesItem.data.map((d) => d.y),
      })),
      dataZoom: [
        {
          type: 'slider',
          xAxisIndex: 0,
          height: 8,
          bottom: 10,
          filterMode: 'none',
          brushSelect: false,
          handleIcon: 'path://M 4 1 L 4 5 L 6 5 L 6 1 L 4 1',
          handleSize: '100%',
          handleStyle: {
            color: 'rgba(160, 160, 160, 0.3)', // Muted gray color for handle
            borderColor: 'rgba(160, 160, 160, 0.4)'
          },
          textStyle: {
            color: '#a0a0a0' // Muted text color
          },
          fillerColor: 'rgba(160, 160, 160, 0.1)', // Lower opacity muted gray
          borderColor: 'rgba(160, 160, 160, 0.1)',
          backgroundColor: 'rgba(160, 160, 160, 0.05)', // Transparent muted gray
          dataBackground: {
            lineStyle: {
              opacity: 0,
            },
            areaStyle: {
              opacity: 0,
            },
          },
          selectedDataBackground: {
            lineStyle: {
              color: '#a0a0a0'
            },
            areaStyle: {
              color: 'rgba(160, 160, 160, 0.08)' // Muted and very transparent
            }
          },
        },
        {
          type: 'slider',
          yAxisIndex: 0,
          left: 20,
          width: 8,
          filterMode: 'none',
          brushSelect: false,
          handleIcon: 'path://M 4 1 L 4 5 L 6 5 L 6 1 L 4 1',
          handleSize: '100%',
          handleStyle: {
            color: 'rgba(160, 160, 160, 0.3)', // Muted gray color for handle
            borderColor: 'rgba(160, 160, 160, 0.4)'
          },
          textStyle: {
            color: '#a0a0a0' // Muted text color
          },
          fillerColor: 'rgba(160, 160, 160, 0.1)', // Lower opacity muted gray
          borderColor: 'rgba(160, 160, 160, 0.1)',
          backgroundColor: 'rgba(160, 160, 160, 0.05)', // Transparent muted gray
          dataBackground: {
            lineStyle: {
              opacity: 0,
            },
            areaStyle: {
              opacity: 0,
            },
          },
          selectedDataBackground: {
            lineStyle: {
              color: '#a0a0a0'
            },
            areaStyle: {
              color: 'rgba(160, 160, 160, 0.08)' // Muted and very transparent
            }
          },
        },
      ],
    };
  }
  
  formatAzimuth(value: number | undefined): number {
    
    if (value === undefined || isNaN(value)) return NaN;
    switch (Number(this.selectedAzimuthType)) {
      case 1: // -180° to 180°
        return value > 180 ? value - 360 : value;
      case 2: // 0° to 360°
        return value < 0 ? value + 360 : value;
      default: // Auto adjusted
        return value;
    }
  }
}
