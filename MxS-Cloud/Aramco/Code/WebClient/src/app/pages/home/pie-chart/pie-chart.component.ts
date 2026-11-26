import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NgxEchartsModule, NGX_ECHARTS_CONFIG } from 'ngx-echarts';
import { NgZorroAntdModule } from '../../../shared/shared-module/ng-zorro-antd.module';
import { EChartsOption } from 'echarts';
import { CommonService } from '../../../services/common.services';
import * as echarts from 'echarts';


@Component({
  selector: 'app-pie-chart',
  imports: [CommonModule, NgZorroAntdModule, FormsModule, ReactiveFormsModule, NgxEchartsModule],
  providers: [
    {
      provide: NGX_ECHARTS_CONFIG,
      useValue: { echarts }
    }
  ],
  templateUrl: './pie-chart.component.html',
  styleUrl: './pie-chart.component.less'
})
export class PieChartComponent {

  public _allPieChartOption: EChartsOption[] = [];
  public pieChartData: Array<any> = [];

  constructor(public _commonService: CommonService) {
    this.preparePieChartData()
  }


  preparePieChartData() {
    this.pieChartData = this._commonService.wellBoreArr.reduce((acc, item) => {
      if (!Array.isArray(item?.processSummary)) return acc;

      item.processSummary.forEach(summary => {
        const serviceCompany = summary?.name || "Unknown Company";
        const totalSurveys = summary?.totalSurveys || 0;

        let autoApproved = summary?.totalAutoApprovedSurveys || 0;
        let userApproved = summary?.totalUserApprovedSurveys || 0;
        let autoRejected = summary?.totalAutoRejectedSurveys || 0;
        let userRejected = summary?.totalUserRejectedSurveys || 0;
        let unknown = summary?.totalUnknownSurveys || 0;

        const existingCompany = acc.find(group => group.serviceCompany === serviceCompany);

        if (existingCompany) {
          existingCompany.autoApproved += autoApproved;
          existingCompany.userApproved += userApproved;
          existingCompany.autoRejected += autoRejected;
          existingCompany.userRejected += userRejected;
          existingCompany.unknown += unknown;
          existingCompany.totalSurveys += totalSurveys;
        } else {
          acc.push({
            serviceCompany,
            totalSurveys,
            autoApproved,
            userApproved,
            autoRejected,
            userRejected,
            unknown
          });
        }
      });

      return acc;
    }, []);

    this.generateChartOptions();
  }






  generateChartOptions() {
    const colorMapping = {
      "Auto Approved": "rgba(26, 245, 37, 0.45)",
      "User Approved": "rgba(100, 160, 190, 0.8)",
      "Auto Rejected": "rgba(180, 60, 60, 0.8)",
      "User Rejected": "rgba(200, 90, 60, 0.8)",
      "Unknown": "rgba(68, 65, 65, 0.904)"
    };

    this._allPieChartOption = this.pieChartData.map(data => ({
      grid: {
        left: 0,
      },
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
          name: this._commonService.formatName(data.serviceCompany),
          type: 'pie',
          radius: '95%',
          left: 0,
          label: {
            show: true,
            position: 'inside',
            color: '#eee',
            formatter: (params) => Number(params.value) > 0 ? ` ${params.value} (${params.percent}%)` : ''
          },
          labelLine: {
            show: true
          },
          data: [
            { name: "Auto Approved", value: data.autoApproved, itemStyle: { color: colorMapping["Auto Approved"] } },
            { name: "User Approved", value: data.userApproved, itemStyle: { color: colorMapping["User Approved"] } },
            { name: "Auto Rejected", value: data.autoRejected, itemStyle: { color: colorMapping["Auto Rejected"] } },
            { name: "User Rejected", value: data.userRejected, itemStyle: { color: colorMapping["User Rejected"] } },
            { name: "Unknown", value: data.unknown, itemStyle: { color: colorMapping["Unknown"] } }
          ].filter(item => item.value > 0) // Filter out zero-value entries to declutter the chart
        }
      ]
    })) as EChartsOption[];

  }


}
