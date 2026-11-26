import { Component } from '@angular/core';
import { NgxEchartsModule, NGX_ECHARTS_CONFIG } from 'ngx-echarts';
import { NgZorroAntdModule } from '../../../shared/shared-module/ng-zorro-antd.module';
import { EChartsOption } from 'echarts';
import * as echarts from 'echarts';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { CommunicationService } from '../../../services/communication.services';
import { SurveyError } from '../../../enums/SurveyError';
import { SurveyErrorColors } from '../../../enums/SurveyErrorColors';
import { CommonService } from '../../../services/common.services';
import { jsPDF } from 'jspdf';
import autoTable from 'jspdf-autotable';

@Component({
  selector: 'app-error-summary-charts',
   imports: [CommonModule, NgZorroAntdModule, FormsModule, ReactiveFormsModule, NgxEchartsModule],
   providers: [
    {
      provide: NGX_ECHARTS_CONFIG,
      useValue: { echarts }
    }
  ],
  templateUrl: './error-summary-charts.component.html',
  styleUrl: './error-summary-charts.component.less'
})
export class ErrorSummaryChartsComponent {

  selectedChart: string = 'errorSummary';
  errorSummaryChart: EChartsOption = {};
  errorSummaryPerServiceProviderCharts: { title: string; options: EChartsOption }[] = [];
 

  constructor(private _communicationService: CommunicationService, public _commonService:CommonService) {}

  ngOnInit(): void {
    this.getErrorSummary();
  }

  getErrorSummary() {
    this._communicationService.getErrorSummmary().subscribe((data: any) => {
      if (!data || !data.errorSummary) return;
  
      const errorSummary = data.errorSummary.filter(e => e.count > 0);
      const errorSummaryPerServiceProvider = Object.entries(data.errorSummaryPerServiceProvider || {}).map(
        ([provider, errors]: any) => ({
          provider,
          errors: errors.filter(e => e.count > 0)
        })
      );
  
      if (errorSummary.length > 0) {
        this.errorSummaryChart = this.createPieChart(
          'Overall Summary',
          errorSummary.map(e => this.getErrorName(e.surveyErrorEnum)),
          errorSummary.map(e => e.count),
          errorSummary.map(e => SurveyErrorColors[e.surveyErrorEnum] || 'rgba(128, 128, 128, 1)')
        );
      }
  
      this.errorSummaryPerServiceProviderCharts = errorSummaryPerServiceProvider
        .filter(providerData => providerData.errors.length > 0)
        .map(providerData => ({
          title: `${this.getAllServiceCompanyNames(providerData.provider)}`,
          options: this.createPieChart(
            `${this.getAllServiceCompanyNames(providerData.provider)}`,
            providerData.errors.map(e => this.getErrorName(e.surveyErrorEnum)),
            providerData.errors.map(e => e.count),
            providerData.errors.map(e => SurveyErrorColors[e.surveyErrorEnum] || 'rgba(128, 128, 128, 1)')
          )
        }));
    });
  }
  

  getErrorName(errorCode: number): string {
    if (!SurveyError[errorCode]) return `Unknown Error (${errorCode})`;
  
    return SurveyError[errorCode]
      .replace(/([a-z])([A-Z])/g, '$1 $2') // Add space before capital letters
      .replace(/QC Failure/g, 'QC Failure') // Ensure "QC Failure" remains intact
      .replace(/QC/g, 'QC '); // Add space after "QC" if it's not followed by "Failure"
  }
  
  

  createPieChart(title: string, labels: string[], data: number[], errorColors: string[]): EChartsOption {
    const totalSurveys = data.reduce((sum, val) => sum + val, 0);
  
    return {
      title: [
        {
          text:  String(totalSurveys), 
          subtext: 'Total Surveys',
          subtextStyle: {
            fontSize: 20
          },
          top: '45%',
          left: '50%',
          textStyle: {
            color: '#fff',
            fontSize: 35,
          },
          textAlign: "center"
        }       
      ],
      // title: {
      //   text: title,
      //   left: 'center',
      //   show: false
      // },
      tooltip: {
        trigger: 'item',
        formatter: '{a} <br/>{b}: {c} ({d}%)'
      },
      legend: {
        orient: 'vertical',
        right: '0',
        top: 'top',
        textStyle: {
          color: '#fff'
        },
      },
      series: [
        {
          name: title,
          type: 'pie',
          radius: ['50%', '95%'],
          center: ['50%', '50%'],
          avoidLabelOverlap: true,
          label: {
            show: true,
            position: 'inside',
            color: '#eee',
            formatter: (params) => Number(params.value) > 0 ? `${params.value} (${params.percent}%)` : ''
          },
          labelLine: {
            show: true
          },
          data: labels.map((label, index) => ({
            value: data[index],
            name: label,
            itemStyle: { color: errorColors[index % errorColors.length] }
          })),
          emphasis: {
            label: {
              show: true,
              fontSize: 14,
              fontWeight: 'bold'
            }
          }
        }
      ],
      // graphic: {
      //   type: 'text',
      //   left: 'center',
      //   top: 'center',
      //   style: {
      //     text: `Total Surveys\n${totalSurveys}`,
      //     fill: '#fff',
      //     fontSize: 22,
      //     fontWeight: 'bold'
      //   }
      // }
    };
  }
  
  
  getAllServiceCompanyNames(company: any): string {
    const formattedNames = this._commonService.formatName(company);
    return Array.isArray(formattedNames) ? formattedNames.join(', ') : formattedNames;
  }

  
  data: ReportData[] = [
    { id: 1, name: 'Test A', status: 'Completed', date: '2025-06-25' },
    { id: 2, name: 'Test B', status: 'Pending', date: '2025-06-24' },
  ];

  generatePDF(): void {
    debugger;
    const doc = new jsPDF();

    doc.setFontSize(16);
    doc.text('Report Summary', 14, 20);

    autoTable(doc, {
      startY: 30,
      head: [['ID', 'Name', 'Status', 'Date']],
      body: this.data.map(item => [item.id, item.name, item.status, item.date]),
    });

    doc.save('report.pdf');
  }

}


export interface ReportData {
  id: number;
  name: string;
  status: string;
  date: string;
}