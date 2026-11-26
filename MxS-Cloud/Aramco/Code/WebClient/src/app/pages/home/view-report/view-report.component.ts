import { Component } from '@angular/core';
import { CommonService } from '../../../services/common.services';
import { CommunicationService } from '../../../services/communication.services';
import { CommonModule } from '@angular/common';
import { NgZorroAntdModule } from '../../../shared/shared-module/ng-zorro-antd.module';
import { SurveyStatus } from '../../../models/WellBore/SurveyStatus';
import type { EChartsOption, ECharts } from 'echarts';
import { NGX_ECHARTS_CONFIG, NgxEchartsModule } from 'ngx-echarts';
import * as echarts from 'echarts';
import html2pdf from 'html2pdf.js';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-view-report',
  imports: [CommonModule, NgZorroAntdModule, NgxEchartsModule, FormsModule],
  providers: [
    {
      provide: NGX_ECHARTS_CONFIG,
      useValue: { echarts }
    }
  ],
  templateUrl: './view-report.component.html',
  styleUrl: './view-report.component.less'
})
export class ViewReportComponent {

  public wellBoreRequestResponse: any;
  public wellDataForPdf: any;
  public wellBoreDataForPdf: any;
  public filteredWellBoreDataForPdf: any;
  public wellboreSurveyHeadersForPdf: any;
  public dateForPrintView: Date = new Date();
  public originialWellBoreDataForCharts: any;
  public wellBoreDataForPdfData = []
  chartOptionsForPdf: EChartsOption[] = [];
  chartOptionsForPdfInstances: echarts.ECharts[] = [];
  chartDataArray: Array<any> = [];
  chartDataArrayForPdf: Array<any> = [];
  public selectedAzimuthType: number = 2;
  public reportVisibleArr: Array<any> = []
  // public chartNameArr: Array<any> = [
  //   {
  //     name: 'DeltaAzimuth',
  //     value: 5,
  //     chartName: 'Depth vs Delta Azimuth',
  //     isVisible: true
  //   },
  //   {
  //     name: 'deltaGravTotalField',
  //     value: 6,
  //     chartName: 'Depth vs Delta GTotal Field',
  //     isVisible: true
  //   },
  //   {
  //     name: 'deltaInclination',
  //     value: 7,
  //     chartName: 'Depth vs Delta Inclination',
  //     isVisible: true
  //   },
  //   {
  //     name: 'deltaMagDipAngle',
  //     value: 8,
  //     chartName: 'Depth vs Delta Mag Dip Angle',
  //     isVisible: true
  //   },
  //   {
  //     name: 'deltaMagTotalField',
  //     value: 9,
  //     chartName: 'Depth vs Delta Mag Total Field',
  //     isVisible: true
  //   },
  //   {
  //     name: 'Azimuth',
  //     value: 0,
  //     chartName: 'Depth vs Azimuth',
  //     isVisible: true
  //   },
  //   {
  //     name: 'Inclination',
  //     value: 1,
  //     chartName: 'Depth vs Inclination',
  //     isVisible: true
  //   },
  //   {
  //     name: 'GTotal',
  //     value: 2,
  //     chartName: 'Depth vs Gravity Total Field',
  //     isVisible: true
  //   },
  //   {
  //     name: 'Dip',
  //     value: 3,
  //     chartName: 'Depth vs Dip',
  //     isVisible: true
  //   },
  //   {
  //     name: 'BTotal',
  //     value: 4,
  //     chartName: 'Depth vs BTotal',
  //     isVisible: true
  //   }
  // ];

  constructor(public _commonService: CommonService, private _communicationService: CommunicationService) {

    this._commonService.emitSelectedWellboreIdForReport.subscribe(data => {
      this.viewPdfReportDrawer(data)
    })
  }



  viewPdfReportDrawer(well) {
    this.wellDataForPdf = well
    let wellId = well.wellboreInfo.wellboreId.value
    this.wellboreDataForPdfReport(wellId)
  }


  wellboreDataForPdfReport(wellboreId: string): void {
    showLoader(true, 'Loading Report')
    this._communicationService.getWellboreSurveys(wellboreId).subscribe(data => {
      showLoader(false);
      this.wellBoreRequestResponse = data?.wellboreSurveys
      if (!data?.wellboreSurveys?.length) {
        this.wellBoreDataForPdf = [];
        this.filteredWellBoreDataForPdf = [];
        this.wellBoreDataForPdfData = []
        this.wellboreSurveyHeadersForPdf = [];
        return;
      }

      this.originialWellBoreDataForCharts = data
      this.wellBoreDataForPdfData = data;
      const seenDepths = new Set();
      this.wellBoreDataForPdf = data.wellboreSurveys
        .map(item => ({
          surveyStatus: SurveyStatus[item.surveyStatus],
          gravAxialRaw: item.gravAxialRaw?.value?.toFixed(4),
          gravTran1Raw: item.gravTran1Raw?.value?.toFixed(4),
          gravTran2Raw: item.gravTran2Raw?.value?.toFixed(4),
          magAxialRaw: item.magAxialRaw?.value?.toFixed(2),
          magTran1Raw: item.magTran1Raw?.value?.toFixed(2),
          magTran2Raw: item.magTran2Raw?.value?.toFixed(2),
          serviceCompany: this.getAllServiceCompanyNames(item.logName.value),
          calculatedAzimuth: item.calculatedAzimuth?.value?.toFixed(2) ?? this.getLastNonNullValue('calculatedAzimuth'),
          measuredDepth: item.measuredDepth?.value?.toFixed(2) ?? this.getLastNonNullValue('measuredDepth'),
          inclination: item.inclination?.value?.toFixed(2) ?? this.getLastNonNullValue('inclination'),
          calculatedInclination: item.calculatedInclination?.value?.toFixed(2) ?? this.getLastNonNullValue('calculatedInclination'),
          azimuth: item.azimuth?.value?.toFixed(2) ?? this.getLastNonNullValue('azimuth'),
          gravTotalFieldCalc: item.gravTotalFieldCalc?.value?.toFixed(2) ?? this.getLastNonNullValue('gravTotalFieldCalc'),
          gravTotalFieldReference: item.gravTotalFieldReference?.value?.toFixed(2) ?? this.getLastNonNullValue('gravTotalFieldReference'),
          magDipAngleCalc: item.magDipAngleCalc?.value?.toFixed(2) ?? this.getLastNonNullValue('magDipAngleCalc'),
          magDipAngleReference: item.magDipAngleReference?.value?.toFixed(2) ?? this.getLastNonNullValue('magDipAngleReference'),
          magTotalFieldCalc: item.magTotalFieldCalc?.value?.toFixed(2) ?? this.getLastNonNullValue('magTotalFieldCalc'),
          magTotalFieldReference: item.magTotalFieldReference?.value?.toFixed(2) ?? this.getLastNonNullValue('magTotalFieldReference'),
          deltaAzimuth: item.deltaAzimuth?.value?.toFixed(2) ?? this.getLastNonNullValue('deltaAzimuth'),
          deltaGravTotalField: item.deltaGravTotalField?.value?.toFixed(2) ?? this.getLastNonNullValue('deltaGravTotalField'),
          deltaInclination: item.deltaInclination?.value?.toFixed(2) ?? this.getLastNonNullValue('deltaInclination'),
          deltaMagDipAngle: item.deltaMagDipAngle?.value?.toFixed(2) ?? this.getLastNonNullValue('deltaMagDipAngle'),
          deltaMagTotalField: item.deltaMagTotalField?.value?.toFixed(2) ?? this.getLastNonNullValue('deltaMagTotalField'),
          toolCode: item.toolCode?.value,
          iFR1LongCollarAzimuth: item.ifR1LongCollarAzimuth?.value?.toFixed(2),
          iFR1ShortCollarAzimuth: item.ifR1ShortCollarAzimuth?.value?.toFixed(2),
          deltaAzimuthTaget: this._commonService.facConfiguration.azimuthQCLimits.threshold,
          deltaGravTotalTaget: this._commonService.facConfiguration.gTotalQCLimits.threshold,
          deltaInclinationTarget: this._commonService.facConfiguration.inclinationQCLimits.threshold,
          deltaMagDipAngleTarget: this._commonService.facConfiguration.dipQCLimits.threshold,
          deltaMagTotalFieldTarget: this._commonService.facConfiguration.bTotalQCLimits.threshold,
        }))
        .filter(item => {
          if (item.measuredDepth === null || seenDepths.has(item.measuredDepth)) {
            return false;
          }
          seenDepths.add(item.measuredDepth);
          return true;
        })
        .sort((a, b) => (a.measuredDepth ?? 0) - (b.measuredDepth ?? 0));


      this.wellboreSurveyHeadersForPdf = [
        { key: 'surveyStatus', label: 'Survey Status', width: '120px' },
        { key: 'serviceCompany', label: 'Survey Company', width: '120px' },
        { key: 'gravAxialRaw', label: 'Grav Axial Raw', unit: this.getUnit('gravAxialRaw'), width: '120px' },
        { key: 'gravTran1Raw', label: 'Grav Tran1 Raw', unit: this.getUnit('gravTran1Raw'), width: '120px' },
        { key: 'gravTran2Raw', label: 'Grav Tran2 Raw', unit: this.getUnit('gravTran2Raw'), width: '120px' },
        { key: 'magAxialRaw', label: 'Mag Axial Raw', unit: this.getUnit('magAxialRaw'), width: '120px' },
        { key: 'magTran1Raw', label: 'Mag Tran1 Raw', unit: this.getUnit('magTran1Raw'), width: '120px' },
        { key: 'magTran2Raw', label: 'Mag Tran2 Raw', unit: this.getUnit('magTran2Raw'), width: '120px' },
        { key: 'inclination', label: 'Inclination', unit: this.getUnit('inclination'), width: '120px' },
        { key: 'calculatedInclination', label: 'Calc Inclination', unit: this.getUnit('calculatedInclination'), width: '120px' },
        { key: 'azimuth', label: 'Azimuth', unit: this.getUnit('azimuth'), width: '120px' },
        { key: 'calculatedAzimuth', label: 'Calc Azimuth', unit: this.getUnit('calculatedAzimuth'), width: '120px' },
        { key: 'measuredDepth', label: 'Measured Depth', unit: this.getUnit('measuredDepth'), width: '140px' },
        { key: 'iFR1ShortCollarAzimuth', label: 'IFR1ShortCollar Azimuth', unit: this.getUnit('ifR1ShortCollarAzimuth'), width: '120px' },
        { key: 'iFR1LongCollarAzimuth', label: 'IFR1LongCollar Azimuth', unit: this.getUnit('ifR1LongCollarAzimuth'), width: '120px' },
        { key: 'toolCode', label: 'Tool Code', width: '120px' },
      ];

      this.filteredWellBoreDataForPdf = this.wellBoreDataForPdf
      this.loadSurveyChartDataForPdf()
      // this.onSurveyTypeChange();
      // this.wellboreSurveyChartsForPdfReport()
    });
  }

  getUnit = (key: string): string => {
    const surveys = this.originialWellBoreDataForCharts.wellboreSurveys;
    for (const survey of surveys) {
      if (survey?.[key]?.valueUnit) {
        return survey[key].valueUnit;
      }
    }
    return ''; // Return empty string if unit is not found
  };

  private getLastNonNullValue(field: string) {
    if (!Array.isArray(this.wellBoreDataForPdf) || this.wellBoreDataForPdf.length === 0) {
      return null;
    }

    const lastValid = [...this.wellBoreDataForPdf]
      .reverse()
      .find(item => item && item[field] !== null && item[field] !== undefined);

    return lastValid ? lastValid[field] : null;
  }


  downloadReport() {
    const printContent = document.getElementById('into-data');
    const contentStartHeder = document.getElementById('contentStartHeder');
    const surveys = document.getElementById('surveys');
    const disclaimer = document.getElementById('disclaimer');

    let windowContent = '';
    let processedCharts = 0;
    showLoader(true, 'Downloading Report');

    const allCharts = this.chartOptionsForPdfInstances.map((chartInstance, i) => ({
      dataUrl: chartInstance.getDataURL({ pixelRatio: 4, backgroundColor: '#fff' }),
      name: this.wellBoreDataForPdfData[i]?.name || '',
      isVisible: this.wellBoreDataForPdfData[i]?.isVisible
    }));

    let visibleCharts = allCharts.filter(chart => chart.isVisible);

    if (visibleCharts.length === 0) {
      this.generatePdfReport(printContent, contentStartHeder, windowContent, surveys, disclaimer);
      showLoader(false);
      return;
    }

    visibleCharts.forEach((chart, i) => {
      if (i % 2 === 0) {
        windowContent += `<div class="a4 break" style="margin-top:3px;display:flex; flex-direction:column;gap:10px;">`;
      }

      windowContent += `
            <div style="width: 100%; border:1px solid #000;margin-bottom:10px;float:left">
                <div class="heading">
                    <h2>${chart.name}</h2>
                </div>
                <img src="${chart.dataUrl}" style="width:100%">
            </div>
        `;

      if (i % 2 === 1 || i === visibleCharts.length - 1) {
        windowContent += `</div>`;
      }

      processedCharts++;

      if (processedCharts === visibleCharts.length) {
        this.generatePdfReport(printContent, contentStartHeder, windowContent, surveys, disclaimer);
        showLoader(false);
      }
    });
  }




  generatePdfReport(printContent: HTMLElement | null, contentStartHeder: HTMLElement | null, windowContent: string, surveys: HTMLElement | null, disclaimer: HTMLElement | null) {
    if (printContent) {
      const pdfContent = document.createElement('div');
      pdfContent.innerHTML = `
<html>
<head>
  <title>Report</title>
  <style>
    page[size=A4] {
      width: 21cm;
      height: 29.7cm;
      display: block;
      margin: 0 auto;
      margin-bottom: .5cm;
      font-size: 9px;
      overflow: hidden;
    }

    page[size=A4auto] {
      width: 21cm;
      display: block;
      margin: 0 auto;
      margin-bottom: .5cm;
      font-size: 9px;
      overflow: hidden;
    }

    @media print {
      body, page[size=A4] {
        margin: 0;
        box-shadow: 0;
        -webkit-print-color-adjust: exact !important;
      }
    }

    body {
      font-family: Arial, Helvetica, sans-serif;
      color: #000;
      overflow: hidden;
    }

    table {
      font-size: 11px;
    }

    @page {
      size: A4;
      margin: 0;
    }

    @media print {
      body, html {
        width: 210mm;
        height: 297mm;
        display: block;
      }
    }

    .intro {
      background-color: #404040;
      height: 100%;
      overflow: hidden;
    }

    .into-content {
      background-color: #c00000;
      margin: 0em 0 0 0;
    }

    .into-content img {
      width: 100%;
    }

    .bg h2 {
      color: #fff;
      font-size: 22px;
      font-weight: 700;
      font-family: Arial, Helvetica, sans-serif;
      text-align: center;
      padding: 30px 0 30px 0;
      margin: 0;
    }

    .intro-table-content {
      margin: 0;
      color: #000;
      background-color: #fff;
      height: 100%;
    }

    .intro-table-content table {
      padding: 1em 0 0 0;
      margin: auto;
      font-size: 16px;
    }

    .intro-table-content table td {
      padding: 5px;
    }

    .intro-table-content table td:first-child {
      font-weight: 700;
      text-align: right;
    }

    .footer-logo {
      margin: 32em 1em 0 0;
      text-align: right;
    }

    .well-information {
      display: flex;
      flex-direction: column;
      align-items: center;
      padding: 1em;
    }

    .common-header {
      height: 5%;
      width: 100%;
      margin-bottom: 10px;
    }

    .common-header img {
      width: 100%;
      border: 0;
      outline: 0;
    }

    .common-content {
      width: 100%;
    }

    .common-footer {
      height: 5%;
      font-size: 9px;
      width: 100%;
      text-align: center;
    }

    .page-number {
      display: flex;
      justify-content: space-between;
    }

    .heading {
      background-color: #c00000;
      padding: 5px 10px;
    }

    .heading h2 {
      margin: 0;
      font-size: 11px;
      font-weight: 600;
      color: #fff;
      text-align: left;
    }

    .well-info-table {
      border: 1px solid #000;
      margin-bottom: 10px;
    }

    .refference-info-table {
      border: 1px solid #000;
      margin: 10px 0px;
    }

    .final-report-table {
      margin: 10px 0;
    }

    .final-report-table table {
      width: 100%;
    }

    .final-report-table td {
      padding: 5px;
      text-align: center;
    }

    .final-report-table tr:nth-child(even) {
      background-color: #f2f2f2;
    }

    .ant-table-thead {
      background: #e7e9eb !important;
    }

    .ant-table-thead th {
      padding: 5px 0px;
    }

    .margin10 {
      margin: 10px 0px;
    }

    .disclaimer {
      background: #c00000;
      height: 100%;
      color: #fff;
      display: flex;
      flex-direction: column;
      justify-content: end;
      font-size: 11px;
    }

    .disclaimer-text {
      padding: 10px;
      font-size: 9px;
      display: flex;
      justify-content: end;
      height: 100%;
    }

    .disclaimer-text h2 {
      color: #fff;
      font-size: 14px;
    }

    .about-report, .comments {
      border: 1px solid #000;
      margin-bottom: 10px;
      background-color: #c00000;
      display: block;
    }

    .comments-text, .disclaimer-text {
      padding: 15px 10px;
    }

    .about-report-text {
      padding: 10px 5px;
    }

    textarea {
      display: none;
    }

    .charts {
      margin: 10px;
    }

    .charts img {
      margin: 10px 0px;
      width: 100%;
    }

    .text-left {
      text-align: left;
    }

    .survey-table table {
      border-collapse: collapse;
      font-size: 9px;
      outline: 0;
      border: 0px;
      width: 100%;
    }

    th {
      text-align: left;
    }

    .well-info-table table {
      width: auto !important;
    }

    .well-info-table th {
      font-size: 9px;
      padding: 1px 1px;
    }

    .break {
      padding: 0px;
      margin: 0px;
      break-after: page;
      overflow: hidden;
    }

    .a41 {
      width: 21cm;
      height: 29.7cm;
      display: block;
      margin: 0 auto;
      margin-bottom: .5cm;
      font-size: 9px;
    }

    .survey-table td {
      border: 1px solid #eee;
      padding: 3px 3px;
    }

    .capitalize {
      text-transform: capitalize;
    }

    .survey-table td:first-child {
      width: 300px;
    }

    thead {
      display: table-header-group;
    }

    tfoot {
      display: table-footer-group;
    }

    table {
      width: 100%;
      border-collapse: collapse;
    }

    th, td {
      border: 1px solid #ddd;
    }

    tr {
      page-break-inside: avoid;
    }

    .page-break {
      page-break-before: always;
    }

    .report {
      width: 100% !important;
      border-collapse: collapse;
    }

    .report th, .report td {
      text-align: left;
      border: 1px solid #eee;
    }

    .a4auto {
      width: 21cm;
      display: block;
      margin: 0 auto;
      margin-bottom: .5cm;
      font-size: 9px;
    }
  </style>
</head>
<body>
  <div class="a4" style="position:relative;top:-19px">${printContent.innerHTML}</div>
  <div class="a41" style="position:relative;top:-35px">${contentStartHeder?.innerHTML ?? ''}</div>
  <div class="a4auto" style="position:relative;top:-10px">${windowContent}</div>
  <div style="position:relative;top:-15px">${surveys?.innerHTML ?? ''}</div>
  <div class="a4" style="margin-top:10px">${disclaimer?.innerHTML ?? ''}</div>
</body>
</html>
`;

      html2pdf(pdfContent, {

        margin: 0,
        filename: 'Report.pdf',
        image: { type: 'jpeg', quality: 0.98 },
        html2canvas: { scale: 2 },
        jsPDF: { orientation: 'portrait', unit: 'mm', format: 'a4', compress: true }
      }).then(() => {
        showLoader(false)
      });
    }
  }




  allSurveyChartChartForReportInit(chartInstance: echarts.ECharts, index: number) {
    this.chartOptionsForPdfInstances[index] = chartInstance;
  }

  generateChartOptionsForPdf() {
    this.chartOptionsForPdf = this.wellBoreDataForPdfData.map(chart => ({
      title: {
        text: chart.name,
        show: false,
        left: 'left',
        textStyle: {
          color: '#000'
        }
      },
      grid: {
        top: '8%',
      },
      legend: {
        data: chart.series.map(s => s.name),
        show: true,
        type: 'scroll',
        orient: 'horizontal',
        right: "0%",
        top: '0',
        textStyle: {
          color: '#000',
        },
        itemWidth: 12,
        itemHeight: 12,
        itemStyle: {
          borderRadius: 6,
          borderWidth: 1,
        },
        icon: 'roundRect'
      },
      xAxis: {
        type: 'category',
        name: chart.xAxisName,
        data: chart.series[0].data.map(d => d.x),
        nameTextStyle: {
          color: '#000',
        },
        axisLine: {
          lineStyle: {
            color: '#000',
          },
        },
        nameLocation: 'middle',
        nameGap: 25,
      },
      yAxis: {
        type: 'value',
        name: chart.yAxisName,
        nameLocation: 'middle',
        nameGap: 55,
        nameTextStyle: {
          color: '#000',
        },
        axisLabel: {
          color: '#000',
        },
        axisLine: {
          lineStyle: {
            color: '#eee',
          },
        },
      },
      series: chart.series.map(seriesItem => ({
        name: seriesItem.name,
        type: 'line',
        showSymbol: false,
        connectNulls: true,
        data: seriesItem.data.map(d => d.y), // Extract Y values
        itemStyle: {
          color: seriesItem.color,
        },
      })),
    }));
  }

  isValidValue(value: any): boolean {
    return value !== null && value !== undefined && !Number.isNaN(value);
  }


  // async wellboreSurveyChartsForPdfReport(){
  //   await this.loadSurveyChartDataForPdf()
  //   await console.log('chartDataArray', this.chartDataArray)
  // }

  loadSurveyChartDataForPdf() {
    this.chartDataArrayForPdf = [];
    const seriesConfig = [
      {
        chartName: 'Depth vs Delta Azimuth',
        xAxisName: `Measured Depth (${this.getUnit('measuredDepth')})`,
        yAxisName: `Delta Azimuth (${this.getUnit('deltaAzimuth')})`,
        series: [
          { name: `Delta Azimuth (${this.getUnit('deltaAzimuth')})`, yField: 'deltaAzimuth', color: '#D6BBA3' },
          { name: `Threshold (${this._commonService.facConfiguration.azimuthQCLimits.unit})`, yField: 'deltaAzimuthTaget', color: 'red' },
        ],
      },
      {
        chartName: 'Depth vs Delta Grav Total Field',
        xAxisName: `Measured Depth (${this.getUnit('measuredDepth')})`,
        yAxisName: `Delta Grav Total Field (${this.getUnit('deltaGravTotalField')})`,
        series: [
          { name: `Delta Grav Total Field (${this.getUnit('deltaGravTotalField')})`, yField: 'deltaGravTotalField', color: '#A3C6D6' },
          { name: `Threshold (${this._commonService.facConfiguration.gTotalQCLimits.unit})`, yField: 'deltaGravTotalTaget', color: 'red' },
        ],
      },
      {
        chartName: 'Depth vs Delta Inclination',
        xAxisName: `Measured Depth (${this.getUnit('measuredDepth')})`,
        yAxisName: `Delta Inclination (${this.getUnit('deltaInclination')})`,
        series: [
          { name: `Delta Inclination (${this.getUnit('deltaInclination')})`, yField: 'deltaInclination', color: '#D6A3C6' },
          { name: `Threshold (${this._commonService.facConfiguration.inclinationQCLimits.unit})`, yField: 'deltaInclinationTarget', color: 'red' },
        ],
      },
      {
        chartName: 'Depth vs Delta Mag Dip Angle',
        xAxisName: `Measured Depth (${this.getUnit('measuredDepth')})`,
        yAxisName: `Delta Mag Dip Angle (${this.getUnit('deltaMagDipAngle')})`,
        series: [
          { name: `Delta Mag Dip Angle (${this.getUnit('deltaMagDipAngle')})`, yField: 'deltaMagDipAngle', color: '#C6D6A3' },
          { name: `Threshold (${this._commonService.facConfiguration.dipQCLimits.unit})`, yField: 'deltaMagDipAngleTarget', color: 'red' },
        ],
      },
      {
        chartName: 'Depth vs Delta Mag Total Field',
        xAxisName: `Measured Depth (${this.getUnit('measuredDepth')})`,
        yAxisName: `Delta Mag Total Field (${this.getUnit('deltaMagTotalField')})`,
        series: [
          { name: `Delta Mag Total Field (${this.getUnit('deltaMagTotalField')})`, yField: 'deltaMagTotalField', color: '#A3D6BB' },
          { name: `Threshold (${this._commonService.facConfiguration.bTotalQCLimits.unit})`, yField: 'deltaMagTotalFieldTarget', color: 'red' },
        ],
      },
      {
        chartName: 'Depth vs Azimuth',
        xAxisName: `Measured Depth (${this.getUnit('measuredDepth')})`,
        yAxisName: `Azimuth (${this.getUnit('azimuth')})`,
        series: [
          { name: `Azimuth (${this.getUnit('azimuth')})`, yField: 'azimuth', color: '#A8654E' },
          { name: `Calculated Azimuth (${this.getUnit('azimuth')})`, yField: 'calculatedAzimuth', color: '#D6BBA3' },
        ],
      },
      {
        chartName: 'Depth vs Inclination',
        xAxisName: `Measured Depth (${this.getUnit('measuredDepth')})`,
        yAxisName: `Inclination (${this.getUnit('inclination')})`,
        series: [
          { name: `Inclination (${this.getUnit('inclination')})`, yField: 'inclination', color: '#A85E90' },
          { name: `Calculated Inclination (${this.getUnit('inclination')})`, yField: 'calculatedInclination', color: '#D1E4FF' },
        ],
      },
      {
        chartName: 'Depth vs Gravity Total Field',
        xAxisName: `Measured Depth (${this.getUnit('measuredDepth')})`,
        yAxisName: `Gravity Total Field (${this.getUnit('gravTotalFieldReference')})`,
        series: [
          { name: `Gravity Total Field Calc (${this.getUnit('gravTotalFieldReference')})`, yField: 'gravTotalFieldCalc', color: '#C8A176' },
          { name: `Gravity Total Field Reference (${this.getUnit('gravTotalFieldReference')})`, yField: 'gravTotalFieldReference', color: '#77E0FF' },
        ],
      },
      {
        chartName: 'Depth vs Dip',
        xAxisName: `Measured Depth (${this.getUnit('measuredDepth')})`,
        yAxisName: `Dip (${this.getUnit('magDipAngleReference')})`,
        series: [
          { name: `Mag Dip Angle Calc (${this.getUnit('magDipAngleReference')})`, yField: 'magDipAngleCalc', color: '#edc605' },
          { name: `Mag Dip Angle Reference (${this.getUnit('magDipAngleReference')})`, yField: 'magDipAngleReference', color: '#00AA55' },
        ],
      },
      {
        chartName: 'Depth vs BTotal',
        xAxisName: `Measured Depth (${this.getUnit('measuredDepth')})`,
        yAxisName: `BTotal (${this.getUnit('magTotalFieldReference')})`,
        series: [
          { name: `Mag Total Field Calc (${this.getUnit('magTotalFieldReference')})`, yField: 'magTotalFieldCalc', color: '#edc605' },
          { name: `Mag Total Field Reference (${this.getUnit('magTotalFieldReference')})`, yField: 'magTotalFieldReference', color: '#00AA55' },
        ],
      },
      // {
      //   chartName: 'Depth vs Delta Azimuth',
      //   xAxisName: `Measured Depth (${this.getUnit('measuredDepth')})`,
      //   yAxisName: `Delta Azimuth (${this.getUnit('deltaAzimuth')})`,
      //   series: [
      //     { name: `Delta Azimuth (${this.getUnit('deltaAzimuth')})`, yField: 'deltaAzimuth', color: '#D6BBA3' },
      //     { name: `Threshold (${this._commonService.facConfiguration.azimuthQCLimits.unit})`, yField: 'deltaAzimuthTaget', color: 'red' },
      //   ],
      // }
    ];

    this.wellBoreDataForPdfData = seriesConfig.map((config) => ({
      isVisible: true,
      name: config.chartName,
      xAxisName: config.xAxisName,
      yAxisName: config.yAxisName,
      series: config.series.map((seriesItem) => ({
        name: seriesItem.name,
        type: 'line',
        color: seriesItem.color,
        data: this.wellBoreDataForPdf.map((item) => ({
          x: item.measuredDepth ?? '',
          y: this.formatAzimuth(item[seriesItem.yField]),
        })),
      })),
    }));

    // this.wellBoreDataForPdfData.forEach(element =>{
    //   this.reportVisibleArr.push({name:element.chartName, isVisible:true})
    // })

    this.generateChartOptionsForPdf()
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

  getAllServiceCompanyNames(company: any): string {
    const formattedNames = this._commonService.formatName(company);
    return Array.isArray(formattedNames) ? formattedNames.join(', ') : formattedNames;
  }

  public isShowAutoApprovedSurveyEnable: boolean = false;
  showAutoApprovedSurvey() {
    // console.log(1,this.filteredWellBoreDataForPdf)
    this.filteredWellBoreDataForPdf = this.isShowAutoApprovedSurveyEnable
      ? this.wellBoreDataForPdf.filter(x => x.surveyStatus === "AutoApproved")
      : [...this.wellBoreDataForPdf];
  }



}
