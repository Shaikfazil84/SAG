import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NgZorroAntdModule } from '../../../shared/shared-module/ng-zorro-antd.module';
import { CommonService } from '../../../services/common.services';
import { CommunicationService } from '../../../services/communication.services';
import { DefaultXAxisConfiguration } from '../../../models/WellBore/DefaultXAxisConfiguration';
import { DefaultYAxisConfiguration } from '../../../models/WellBore/DefaultYAxisConfiguration';
import { NGX_ECHARTS_CONFIG, NgxEchartsModule } from 'ngx-echarts';
import { EChartsOption } from 'echarts';
import * as echarts from 'echarts';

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

  public wellBoreRequestResponse: any;
  public _allSurveyChartOption!: EChartsOption;
  public selectedSurveyChart: number = 5
  public wellboreSurveyChartData: Array<any> = [];
  public defaultXAxisConfiguration: DefaultXAxisConfiguration = new DefaultXAxisConfiguration()
  public defaultYAxisConfiguration: DefaultYAxisConfiguration = new DefaultYAxisConfiguration();
  public chartDataArray: Array<any> = [];
  public chartNameArr: Array<any> = [
    {
      name: 'DeltaAzimuth',
      value: 5,
      chartName: 'Depth vs Delta Azimuth'
    },
    {
      name: 'deltaGravTotalField',
      value: 6,
      chartName: 'Depth vs Delta GTotal Field'
    },
    {
      name: 'deltaInclination',
      value: 7,
      chartName: 'Depth vs Delta Inclination'
    },
    {
      name: 'deltaMagDipAngle',
      value: 8,
      chartName: 'Depth vs Delta Mag Dip Angle'
    },
    {
      name: 'deltaMagTotalField',
      value: 9,
      chartName: 'Depth vs Delta Mag Total Field'
    },
    {
      name: 'Azimuth',
      value: 0,
      chartName: 'Depth vs Azimuth'
    },
    {
      name: 'Inclination',
      value: 1,
      chartName: 'Depth vs Inclination'
    },
    {
      name: 'GTotal',
      value: 2,
      chartName: 'Depth vs Gravity Total Field'
    },
    {
      name: 'Dip',
      value: 3,
      chartName: 'Depth vs Dip'
    },
    {
      name: 'BTotal',
      value: 4,
      chartName: 'Depth vs BTotal'
    }
  ];
  
  public azimuthOptions = [
    { value: 2, label: '0° - 360°' },
    { value: 1, label: '-180° - 180°' },
  ];
  public selectedAzimuthType: number = 2;

  constructor(private _communicationService: CommunicationService, public _commonService: CommonService) {

    this._commonService.emitSelectedWellboreIdForCharts.subscribe(wellboreId => {
      setTimeout(() => {
        this.viewCharts(wellboreId)
        
      });
    })

  }


  viewCharts(wellboreId) {
    showLoader(true, 'Retrieving Surveys...');
    this.wellBoreRequestResponse = [];
  
    this._communicationService.getWellboreSurveys(wellboreId).subscribe(data => {
      showLoader(false);
      this.wellBoreRequestResponse = data;
  
      if (data?.wellboreSurveys?.length) {
        const seenDepths = new Set();
  
        this.wellboreSurveyChartData = data.wellboreSurveys
        .map(item => ({
          surveyStatus: item.surveyStatus,
          calculatedAzimuth: item.calculatedAzimuth?.value ?? this.getLastNonNullValue('calculatedAzimuth'),
          measuredDepth: item.measuredDepth?.value ?? this.getLastNonNullValue('measuredDepth'),
          inclination: item.inclination?.value ?? this.getLastNonNullValue('inclination'),
          calculatedInclination: item.calculatedInclination?.value ?? this.getLastNonNullValue('calculatedInclination'),
          azimuth: item.azimuth?.value ?? this.getLastNonNullValue('azimuth'),
          gravTotalFieldCalc: item.gravTotalFieldCalc?.value ?? this.getLastNonNullValue('gravTotalFieldCalc'),
          gravTotalFieldReference: item.gravTotalFieldReference?.value ?? this.getLastNonNullValue('gravTotalFieldReference'),
          magDipAngleCalc: item.magDipAngleCalc?.value ?? this.getLastNonNullValue('magDipAngleCalc'),
          magDipAngleReference: item.magDipAngleReference?.value ?? this.getLastNonNullValue('magDipAngleReference'),
          magTotalFieldCalc: item.magTotalFieldCalc?.value ?? this.getLastNonNullValue('magTotalFieldCalc'),
          magTotalFieldReference: item.magTotalFieldReference?.value ?? this.getLastNonNullValue('magTotalFieldReference'),
          deltaAzimuth: item.deltaAzimuth?.value ?? this.getLastNonNullValue('deltaAzimuth'),
          deltaGravTotalField: item.deltaGravTotalField?.value ?? this.getLastNonNullValue('deltaGravTotalField'),
          deltaInclination: item.deltaInclination?.value ?? this.getLastNonNullValue('deltaInclination'),
          deltaMagDipAngle: item.deltaMagDipAngle?.value ?? this.getLastNonNullValue('deltaMagDipAngle'),
          deltaMagTotalField: item.deltaMagTotalField?.value ?? this.getLastNonNullValue('deltaMagTotalField'),
          deltaAzimuthTaget: this._commonService.facConfiguration.azimuthQCLimits.threshold,
          deltaGravTotalTaget: this._commonService.facConfiguration.gTotalQCLimits.threshold,
          deltaInclinationTarget: this._commonService.facConfiguration.inclinationQCLimits.threshold,
          deltaMagDipAngleTarget : this._commonService.facConfiguration.dipQCLimits.threshold,
          deltaMagTotalFieldTarget : this._commonService.facConfiguration.bTotalQCLimits.threshold
        }))
  .filter(item => {
    if (item.measuredDepth === null || seenDepths.has(item.measuredDepth)) {
      return false;
    }
    seenDepths.add(item.measuredDepth);
    return true;
  })
  .sort((a, b) => (a.measuredDepth ?? 0) - (b.measuredDepth ?? 0));
      } else {
        this.wellboreSurveyChartData = [];
      }
  
      this.adjustChart(Number(this.selectedAzimuthType));
    });
  }
  
  private getLastNonNullValue(field: string) {
    const lastValid = this.wellboreSurveyChartData
      .slice()
      .reverse()
      .find(item => item[field] !== null);
    return lastValid ? lastValid[field] : null;
  }


  adjustChart(selectedType: number) {
    this.selectedAzimuthType = selectedType;
    this.loadSurveyChartData();
    this.generateChart(this.selectedSurveyChart);
  }

  loadSurveyChartData() {
    debugger;
    this.chartDataArray = [];
    const surveys = this.wellBoreRequestResponse?.wellboreSurveys || [];
  
    const getUnit = (key: string): string => {
      for (const survey of surveys) {
        if (survey?.[key]?.valueUnit) {
          return survey[key].valueUnit;
        }
      }
      return ""; 
    };
  
    const seriesConfig = [
      {
        chartName: 'Depth vs Azimuth',
        xAxisName: `Measured Depth (${getUnit('measuredDepth')})`,
        yAxisName: `Azimuth (${getUnit('azimuth')})`,
        series: [
          { name: `Azimuth (${getUnit('azimuth')})`, yField: 'azimuth', color: '#A8654E' },
          { name: `Calculated Azimuth (${getUnit('azimuth')})`, yField: 'calculatedAzimuth', color: '#D6BBA3' },
        ],
      },
      {
        chartName: 'Depth vs Inclination',
        xAxisName: `Measured Depth (${getUnit('measuredDepth')})`,
        yAxisName: `Inclination (${getUnit('inclination')})`,
        series: [
          { name: `Inclination (${getUnit('inclination')})`, yField: 'inclination', color: '#A85E90' },
          { name: `Calculated Inclination (${getUnit('inclination')})`, yField: 'calculatedInclination', color: '#D1E4FF' },
        ],
      },
      {
        chartName: 'Depth vs Gravity Total Field',
        xAxisName: `Measured Depth (${getUnit('measuredDepth')})`,
        yAxisName: `Gravity Total Field (${getUnit('gravTotalFieldReference')})`,
        series: [
          { name: `Gravity Total Field Calc (${getUnit('gravTotalFieldReference')})`, yField: 'gravTotalFieldCalc', color: '#C8A176' },
          { name: `Gravity Total Field Reference (${getUnit('gravTotalFieldReference')})`, yField: 'gravTotalFieldReference', color: '#77E0FF' },
        ],
      },
      {
        chartName: 'Depth vs Dip',
        xAxisName: `Measured Depth (${getUnit('measuredDepth')})`,
        yAxisName: `Dip (${getUnit('magDipAngleReference')})`,
        series: [
          { name: `Mag Dip Angle Calc (${getUnit('magDipAngleReference')})`, yField: 'magDipAngleCalc', color: '#edc605' },
          { name: `Mag Dip Angle Reference (${getUnit('magDipAngleReference')})`, yField: 'magDipAngleReference', color: '#00AA55' },
        ],
      },
      {
        chartName: 'Depth vs BTotal',
        xAxisName: `Measured Depth (${getUnit('measuredDepth')})`,
        yAxisName: `BTotal (${getUnit('magTotalFieldReference')})`,
        series: [
          { name: `Mag Total Field Calc (${getUnit('magTotalFieldReference')})`, yField: 'magTotalFieldCalc', color: '#edc605' },
          { name: `Mag Total Field Reference (${getUnit('magTotalFieldReference')})`, yField: 'magTotalFieldReference', color: '#00AA55' },
        ],
      },
      {
        chartName: 'Depth vs Delta Azimuth',
        xAxisName: `Measured Depth (${getUnit('measuredDepth')})`,
        yAxisName: `Delta Azimuth (${getUnit('deltaAzimuth')})`,
        series: [
          { name: `Delta Azimuth (${getUnit('deltaAzimuth')})`, yField: 'deltaAzimuth', color: '#D6BBA3' },
          { name: `Threshold (${this._commonService.facConfiguration.azimuthQCLimits.unit})`, yField: 'deltaAzimuthTaget', color: 'red' },
        ],
      },
      {
        chartName: 'Depth vs Delta Grav Total Field',
        xAxisName: `Measured Depth (${getUnit('measuredDepth')})`,
        yAxisName: `Delta Grav Total Field (${getUnit('deltaGravTotalField')})`,
        series: [
          { name: `Delta Grav Total Field (${getUnit('deltaGravTotalField')})`, yField: 'deltaGravTotalField', color: '#A3C6D6' },
          { name: `Threshold (${this._commonService.facConfiguration.gTotalQCLimits.unit})`, yField: 'deltaGravTotalTaget', color: 'red' },
        ],
      },
      {
        chartName: 'Depth vs Delta Inclination',
        xAxisName: `Measured Depth (${getUnit('measuredDepth')})`,
        yAxisName: `Delta Inclination (${getUnit('deltaInclination')})`,
        series: [
          { name: `Delta Inclination (${getUnit('deltaInclination')})`, yField: 'deltaInclination', color: '#D6A3C6' },
          { name: `Threshold (${this._commonService.facConfiguration.inclinationQCLimits.unit})`, yField: 'deltaInclinationTarget', color: 'red' },
        ],
      },
      {
        chartName: 'Depth vs Delta Mag Dip Angle',
        xAxisName: `Measured Depth (${getUnit('measuredDepth')})`,
        yAxisName: `Delta Mag Dip Angle (${getUnit('deltaMagDipAngle')})`,
        series: [
          { name: `Delta Mag Dip Angle (${getUnit('deltaMagDipAngle')})`, yField: 'deltaMagDipAngle', color: '#C6D6A3' },
          { name: `Threshold (${this._commonService.facConfiguration.dipQCLimits.unit})`, yField: 'deltaMagDipAngleTarget', color: 'red' },
        ],
      },
      {
        chartName: 'Depth vs Delta Mag Total Field',
        xAxisName: `Measured Depth (${getUnit('measuredDepth')})`,
        yAxisName: `Delta Mag Total Field (${getUnit('deltaMagTotalField')})`,
        series: [
          { name: `Delta Mag Total Field (${getUnit('deltaMagTotalField')})`, yField: 'deltaMagTotalField', color: '#A3D6BB' },
          { name: `Threshold (${this._commonService.facConfiguration.bTotalQCLimits.unit})`, yField: 'deltaMagTotalFieldTarget', color: 'red' },
        ],
      },
    ];
    
  debugger;
    this.chartDataArray = seriesConfig.map((config) => ({
      name: config.chartName,
      xAxisName: config.xAxisName,
      yAxisName: config.yAxisName,
      series: config.series.map((seriesItem) => ({
        name: seriesItem.name,
        type: 'line',
        color: seriesItem.color,
        showSymbol: 'none',
        data: this.wellboreSurveyChartData.map((item) => ({
          x: item.measuredDepth ?? NaN,
          y: this.formatAzimuth(item[seriesItem.yField]),
        })),
      })),
    }));
  }
  

  formatAzimuth(value: number | undefined): number {
    debugger;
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

  generateChart(index: number) {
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
        bottom: '80px',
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
        nameGap: 25,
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


}
