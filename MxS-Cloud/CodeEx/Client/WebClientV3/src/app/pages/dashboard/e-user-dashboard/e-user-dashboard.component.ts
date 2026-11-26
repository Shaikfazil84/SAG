import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzGridModule } from 'ng-zorro-antd/grid';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzTableModule } from 'ng-zorro-antd/table';
import { MxSASAStatusEnum } from 'src/app/enums/MxSASAStatusEnum';
import { MxSWellStatus } from 'src/app/enums/MxSWellStatus';
import { SidebarService } from 'src/app/layout/sidebar/sidebar.service';
import { ExternalUserCommonService } from 'src/app/services/external-user-common.service';

@Component({
  selector: 'app-e-user-dashboard',
  standalone: true,
  imports: [CommonModule, NzCardModule, NzTableModule, NzIconModule, NzModalModule, NzCheckboxModule, FormsModule, NzGridModule ],
  templateUrl: './e-user-dashboard.component.html',
  styleUrl: './e-user-dashboard.component.less'
})

export class ExternalUserDashboardComponent implements OnInit {

  public wellStatusList = MxSWellStatus;
  public asaStatusList = MxSASAStatusEnum;

  constructor(public _externalUserCommonService: ExternalUserCommonService,
    public sidebarservice: SidebarService,
    private router: Router) { }

  ngOnInit(): void {
    setTimeout(() => {
      this._externalUserCommonService.externalWellList.forEach(element => {
        if (element.RawSurveys.Rows.length > 0) {
          this.processRawSurveys(element);
        }

        if (element.CorrectedDefinitiveSurveys.Rows.length > 0) {
          this.processCorrectedSurveys(element);
        }
      });
    }, 3000);
  }
  
  private processCorrectedSurveys(element: any): void {
    const dateTimeColumnPattern = /Time\s*(&|\s)*\s*Date/i;
    const dateTimeColumnIndex = this.getColumnIndex(element.CorrectedDefinitiveSurveys.Columns, dateTimeColumnPattern);

    // if (dateTimeColumnIndex !== -1) {
    const sortedCorrectedSurveys = this.sortSurveysByDate(element.CorrectedDefinitiveSurveys.Rows, dateTimeColumnIndex);

    if (sortedCorrectedSurveys.length > 0) {
      const lastCorrectedSurvey = sortedCorrectedSurveys[sortedCorrectedSurveys.length - 1];
      const lastCorrectedSurveyValues = lastCorrectedSurvey.Values;

      const startDate = new Date(lastCorrectedSurveyValues?.[dateTimeColumnIndex]?.Value);
      const endDate = new Date();
      const daysDiff = this.calculateDaysDiff(startDate, endDate);
      element.sinceLastSurvey = daysDiff;

      element.sinceLastSurvey = isNaN(daysDiff) ? null : daysDiff;


      const depthColumnIndex = this.getColumnIndex(element.CorrectedDefinitiveSurveys.Columns, 'Depth');
      if (depthColumnIndex !== -1) {
        if (element.CorrectedDefinitiveSurveys.Columns.includes('Depth(m)') || element.CorrectedDefinitiveSurveys.Columns.includes('Depth (m)')) {
          element.depthUnit = '(m)';
        } else {
          element.depthUnit = '(ft)';
        }

        element.depth = lastCorrectedSurveyValues[depthColumnIndex]?.Value;
      } else {
        console.log(`Column 'Depth(ft)' not found in CorrectedDefinitiveSurveys.`);
      }

      element.totalCorrectedSurveys = sortedCorrectedSurveys.length;
    } else {
      console.log('No corrected surveys available.');
    }
    // } 

  }

  private sortSurveysByDate(surveys: any[], dateTimeColumnIndex: number): any[] {
    return surveys.slice().sort((a, b) => {
      const dateA = new Date(a.Values?.[dateTimeColumnIndex]?.Value);
      const dateB = new Date(b.Values?.[dateTimeColumnIndex]?.Value);
      return dateA.getTime() - dateB.getTime();
    });
  }

  private calculateDaysDiff(startDate: Date, endDate: Date): number {
    const millisecondsPerDay = 24 * 60 * 60 * 1000;
    const diffInDays = Math.floor((endDate.getTime() - startDate.getTime()) / millisecondsPerDay);
    return diffInDays;
  }

  private processRawSurveys(element: any): void {
    const depthColumIndex = this.getColumnIndex(element.RawSurveys.Columns, 'Depth');
    console.log('element.RawSurveys.Columns', element.RawSurveys.Columns.includes('Depth (m)'))
    const timeColumnIndex = this.getColumnIndex(element.RawSurveys.Columns, /Time\s*(&|\s)*\s*Date/i);

    if (element.CorrectedDefinitiveSurveys.Columns.includes('Depth(m)') || element.RawSurveys.Columns.includes('Depth (m)')) {
      element.depthUnit = '(m)'
    }
    else {
      element.depthUnit = '(ft)'
    }

    if (depthColumIndex !== -1 && timeColumnIndex !== -1) {
      const surveysWithDepthAndTime = element.RawSurveys.Rows.filter(row =>
        row.Values[depthColumIndex]?.Value !== undefined &&
        row.Values[timeColumnIndex]?.Value !== undefined
      );

      if (surveysWithDepthAndTime.length > 0) {
        surveysWithDepthAndTime.sort((a, b) => {
          const aTime = new Date(a.Values[timeColumnIndex].Value).getTime();
          const bTime = new Date(b.Values[timeColumnIndex].Value).getTime();
          return bTime - aTime;
        });

        // Get the latest depth value based on timestamp
        element.rawSurveyDepth = surveysWithDepthAndTime[0]?.Values[depthColumIndex]?.Value;
      } else {
        console.log(`No valid depth and time data found in RawSurveys.`);
      }
    } else {
      console.log(`Column 'Depth(ft)' or 'Time&Date' not found in RawSurveys.`);
    }

    element.totalSurveys = element.RawSurveys.Rows.length;
  }

  private getColumnIndex(columns: string[], columnNameOrPattern: string | RegExp): number {
    return columns.findIndex(column => {
      if (typeof columnNameOrPattern === 'string') {
        return column.includes(columnNameOrPattern);
      } else if (columnNameOrPattern instanceof RegExp) {
        return columnNameOrPattern.test(column);
      }
      return false;
    });
  }

  private sortSurveysByDepth(rows: any[], depthColumIndex: number): any[] {
    return rows.slice().sort((a, b) => {
      const aValue = new Date(a.Values[depthColumIndex]?.Value).getTime();
      const bValue = new Date(b.Values[depthColumIndex]?.Value).getTime();
      return aValue - bValue;
    });
  }

  navigateToDetails(dashboardData) {
    this._externalUserCommonService.selecteWellDetails(dashboardData.Id);
    this.router.navigateByUrl('/well-details/' + dashboardData.Id);
  }

}