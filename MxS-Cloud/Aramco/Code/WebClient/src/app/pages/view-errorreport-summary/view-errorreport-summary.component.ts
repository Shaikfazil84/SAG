import { Component } from '@angular/core';
import { CommonService } from '../../services/common.services';
import { CommonModule } from '@angular/common';
import { NgZorroAntdModule } from '../../shared/shared-module/ng-zorro-antd.module';
import { NGX_ECHARTS_CONFIG, NgxEchartsModule } from 'ngx-echarts';
import { FormsModule } from '@angular/forms';
import { EChartsOption } from 'echarts';
import * as echarts from 'echarts';
import jsPDF from 'jspdf';
import html2canvas from 'html2canvas';
import { CommunicationService } from '../../services/communication.services';
import { SurveyErrorColors } from '../../enums/SurveyErrorColors';
import { SurveyError } from '../../enums/SurveyError';
import { DataMissingEnum } from '../../enums/DataMissingEnum';
import { NzTableModule } from 'ng-zorro-antd/table';

@Component({
  selector: 'view-errorreport-summary',
  standalone: true,
  imports: [CommonModule, NgZorroAntdModule, NgxEchartsModule, FormsModule, NzTableModule],
  providers: [
    {
      provide: NGX_ECHARTS_CONFIG,
      useValue: { echarts }
    }
  ],
  templateUrl: './view-errorreport-summary.component.html',
  styleUrl: './view-errorreport-summary.component.less'
})
export class ViewErrorreportSummaryComponent {
  constructor(private _communicationService: CommunicationService, public _commonService: CommonService
  ) { }

  ngOnInit(): void {
    this.getErrorSummary();
  }

  onChartInit(ec: any, index: number): void {
    this.chartInstances[index] = ec;
  }



  selectedChart: string = 'errorSummary';
  currentDate = new Date();
  isVisibleSummary = true;
  isVisibleDetails = true;
  isVisibleErrors = true;
  dateForPrintView: Date = new Date();
  errorSummaryChart: EChartsOption = {};
  surveyApprovalSummaryCharts: any;
  DataMissingEnum = DataMissingEnum;
  DataMissingEnumDisplayMap: { [key: number]: string } = {
    [DataMissingEnum.RawSensorValues]: 'Raw Sensor Values',
    [DataMissingEnum.MeasuredDepth]: 'Measured Depth',
    [DataMissingEnum.TVD]: 'TVD',
    [DataMissingEnum.Inclination]: 'Inclination',
    [DataMissingEnum.Azimuth]: 'Azimuth',
    [DataMissingEnum.GravTotalFieldReference]: 'Grav Total Field Reference',
    [DataMissingEnum.MagTotalFieldReference]: 'Mag Total Field Reference',
    [DataMissingEnum.MagDipAngleReference]: 'Mag Dip Angle Reference',
    [DataMissingEnum.Declination]: 'Declination',
    [DataMissingEnum.GridConvergence]: 'Grid Convergence',
    [DataMissingEnum.MagneticTotalFieldCalc]: 'Magnetic Total Field (Calc)',
    [DataMissingEnum.GravityTotalFieldCalc]: 'Gravity Total Field (Calc)',
    [DataMissingEnum.MagneticDipAngleCalc]: 'Magnetic Dip Angle (Calc)',
    [DataMissingEnum.Latitude]: 'Latitude',
    [DataMissingEnum.Longitude]: 'Longitude'
  };
  chartInstances: any[] = [];

  vendorMissingErrors: {
    provider: string;
    errors: { type: DataMissingEnum; count: number }[];
  }[] = [];

  errorSummaryPerServiceProviderCharts: {
    title: string;
    options: EChartsOption;
    errors: { name: string; count: number }[];   // ✅ keep errors for display
  }[] = [];

  getErrorSummary() {
    this._communicationService.getErrorSummmary().subscribe((data: any) => {
      if (!data || !data.errorSummary) return;
      const errorSummary = data.errorSummary.filter(e => e.count > 0);
      const vendorErrors = Object.entries(data.errorSummaryPerServiceProvider || {}).map(
        ([provider, errors]: any) => ({
          provider,
          errors: errors.filter(e => e.count > 0)
        })
      );
      this.vendorMissingErrors = Object.entries(data.dataMissingErrorsPerServiceProvider || {}).map(
        ([provider, errors]: any) => ({
          provider,
          errors: errors
            .filter((e: any) => e.count > 0)
            .map((e: any) => ({
              type: e.dataMissing,
              count: e.count
            }))
        })
      );

      if (errorSummary.length > 0) {
        this.errorSummaryChart = this.createPieChart(
          'Overall Summary',
          errorSummary.map(e => this.getErrorName(e.surveyErrorEnum)),
          errorSummary.map(e => e.count),
          errorSummary.map(e => SurveyErrorColors[e.surveyErrorEnum] || 'rgba(128,128,128,1)')
        );
      }
      const surveyApprovalSummary = data.surveyApprovalSummaryPerServiceProvider || [];
      this.surveyApprovalSummaryCharts = surveyApprovalSummary
        .filter(s => s.totalSurveys > 0)
        .map(s => ({
          title: this.getAllServiceCompanyNames(s.serviceProvider),
          totalSurveys: s.totalSurveys,
          autoApprovedSurveys: s.autoApprovedSurveys,
          gyroSurveys: s.gyroSurveys
        }));


      this.errorSummaryPerServiceProviderCharts = vendorErrors
        .filter(v => v.errors.length > 0)
        .map(v => ({
          title: this.getAllServiceCompanyNames(v.provider),
          options: this.createPieChart(
            this.getAllServiceCompanyNames(v.provider),
            v.errors.map(e => this.getErrorName(e.surveyErrorEnum)),
            v.errors.map(e => e.count),
            v.errors.map(e => SurveyErrorColors[e.surveyErrorEnum] || 'rgba(128,128,128,1)')
          ),
          errors: v.errors.map(e => ({
            name: this.getErrorName(e.surveyErrorEnum),
            count: e.count
          }))


        }));
    });
  }

  getApprovalPercentage(autoApproved: number, total: number): string {
    if (!total) return '0';
    return ((autoApproved / total) * 100).toFixed(2);
  }

  getApprovalSummaryForVendor(title: string) {
    return this.surveyApprovalSummaryCharts.find(v => v.title === title);
  }
  getErrorsForVendor(vendorTitle: any) {
    return this.vendorMissingErrors.filter(x => this.getAllServiceCompanyNames(x.provider) === vendorTitle);
  }

  createPieChart(title: string, labels: string[], data: number[], colors: string[]): EChartsOption {
    const total = data.reduce((a, b) => a + b, 0);
    return {
      title: [{
        text: String(total),
        subtext: 'Total Surveys',
        top: '45%',
        left: '50%',
        textAlign: 'center',
        textStyle: { fontSize: 35, color: '#000' },
        subtextStyle: { fontSize: 20 }
      }],
      tooltip: { trigger: 'item', formatter: '{a} <br/>{b}: {c} ({d}%)' },
      legend: {
        orient: 'vertical',
        right: 10,                 // move to right
        top: 'middle',
        width: 100,                // reserve space for names
        textStyle: { color: '#000' }
      },
      series: [{
        name: title,
        type: 'pie',
        radius: ['60%', '100%'],
        center: ['50%', '50%'],
        label: {
          show: true,
          position: 'inside',
          color: '#eee',
          formatter: p => Number(p.value) > 0 ? `${p.value} (${p.percent}%)` : ''
        },
        data: labels.map((label, i) => ({
          value: data[i],
          name: label,
          itemStyle: { color: colors[i % colors.length] }
        }))
      }]
    };
  }

  getErrorName(errorCode: number): string {
    return SurveyError[errorCode]?.replace(/([a-z])([A-Z])/g, '$1 $2') || `Unknown (${errorCode})`;
  }

  getAllServiceCompanyNames(provider: any): string {
    const formatted = this._commonService.formatName(provider);
    return Array.isArray(formatted) ? formatted.join(', ') : formatted;
  }

  async downloadPDF() {
    const pdf = new jsPDF('p', 'pt', 'a4');
    const pageW = 595.28, pageH = 841.89;

    const addPageFromElement = async (el: HTMLElement) => {
      document.body.appendChild(el);
      await new Promise(resolve => setTimeout(resolve, 100));
      const canvas = await html2canvas(el, { scale: 2, useCORS: true });
      const img = canvas.toDataURL('image/jpeg', 1.0);
      pdf.addImage(img, 'JPEG', 0, 0, pageW, pageH);
      document.body.removeChild(el);
    };

    // ✅ 1. Cover Page
    const intro = document.getElementById('report-intro');
    if (intro) {
      const clone = intro.cloneNode(true) as HTMLElement;
      clone.style.width = '794px';
      clone.style.height = '1123px';
      await addPageFromElement(clone);
      pdf.addPage();
    }

    // ✅ 2. Vendor Pages

    const vendorSections = document.getElementsByClassName('vendor-section');
    for (let i = 0; i < this.errorSummaryPerServiceProviderCharts.length; i++) {
      debugger;

      const vendor = this.errorSummaryPerServiceProviderCharts[i];

      const original = vendorSections[i] as HTMLElement;
      const clone = original.cloneNode(true) as HTMLElement;

      // Inject chart image
      const chartInstance = this.chartInstances[i];
      if (chartInstance) {
        const chartImg = chartInstance.getDataURL({ pixelRatio: 2, backgroundColor: '#fff' });
        const chartContainer = clone.querySelector('.chart-container');
        if (chartContainer) {
          chartContainer.innerHTML = '';
          const imgEl = document.createElement('img');
          imgEl.src = chartImg;
          imgEl.style.width = '100%';
          imgEl.style.marginTop = '10px';
          chartContainer.appendChild(imgEl);
        }
      }

      clone.style.width = '794px';
      clone.style.height = '1123px';
      clone.style.background = '#fff';

      await addPageFromElement(clone);
      pdf.addPage();
    }

    const disclaimerWrapper = document.querySelector('.a4-auto');
    if (disclaimerWrapper) {
      const clone = disclaimerWrapper.cloneNode(true) as HTMLElement;
      clone.style.width = '794px';
      clone.style.height = '1123px';
      clone.style.background = '#fff';
      await addPageFromElement(clone);
    }


    pdf.save('Error_Summary_Report.pdf');
  }

  getPercentage(count: number, vendor: any): string {
    if (!vendor || !vendor.errors || vendor.errors.length === 0) return '0';
    const total = vendor.errors.reduce((sum, e) => sum + e.count, 0);
    if (total === 0) return '0';
    return ((count / total) * 100).toFixed(2);
  }
  
  getMissingErrorName(value: number): string {
    return DataMissingEnum[value];
  };
}



