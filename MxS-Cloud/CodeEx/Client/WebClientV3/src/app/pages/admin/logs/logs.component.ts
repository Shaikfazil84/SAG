import { Component, ViewChild } from '@angular/core';
import { NzTableComponent, NzTableModule } from 'ng-zorro-antd/table';
import { Subject, takeUntil } from 'rxjs';
import { CommunicationService } from 'src/app/services/communication.service';
import * as XLSX from 'xlsx';
import { saveAs } from 'file-saver';
import { CommonModule } from '@angular/common';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzInputModule } from 'ng-zorro-antd/input';
import { FormsModule } from '@angular/forms';
import { NzButtonModule } from 'ng-zorro-antd/button';

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

@Component({
  selector: 'app-logs',
  standalone: true,
  imports: [CommonModule,NzSelectModule,NzInputModule,FormsModule,NzButtonModule,NzTableModule],
  templateUrl: './logs.component.html',
  styleUrls: ['./logs.component.less']
})

export class LogsComponent {

  @ViewChild('virtualTable', { static: false }) nzTableComponent?: NzTableComponent<any>;
  private destroy$ = new Subject<boolean>();
  public LogsDataArr: Array<any> = new Array<any>()
  public LogsDataArrTemp: Array<any> = new Array<any>()
  public selectedLogTime: number = 24;
  public disableLogBtn: boolean = false;

  public selectedLogs: string = 'exceptions';
  public logTypeArr: any[] = [
    {
      label: 'Exceptions',
      value: 'exceptions'
    },
    {
      label: 'Traces',
      value: 'traces'
    },
    {
      label: 'Requests',
      value: 'requests'
    }
  ];

  public selectedDownloadFileExt: string = '.xlsx';
  public downloadLogArr: any[] = [
    {
      label: '.xlsx',
      value: '.xlsx'
    },
    {
      label: '.txt',
      value: '.txt'
    }
  ];

  constructor(private _communicationService: CommunicationService) {
    this.getAvailableLogs('exceptions')
    this.checkMaxTime()
  }

  getAvailableLogs(e) {
    loadingServiceShow(1, 'addwellbtn', true, 'Fetching Logs');
    this._communicationService.GetLogs(this.selectedLogTime, e).subscribe(
      (data) => {
        loadingServiceHide('addwellbtn');
        this.LogsDataArr = data.tables[0].rows
        if (e == 'requests') {
          this.LogsDataArrTemp = data.tables[0].rows
            .filter(row => row[1] !== 'n/a')
            .map(row => [new Date(row[0]), row[4], row[3]]) // Convert date strings to Date objects
            .sort((a, b) => b[0] - a[0]); // Sort based on date and time in descending order
        }
        else if (e == 'exceptions') {
          this.LogsDataArrTemp = data.tables[0].rows
            .filter(row => row[1] !== 'n/a')
            .map(row => {
              let dateObject = new Date(row[0]);
              let messageText = row[8] || 'N/A'; // Use index 8 for exception message
              return [dateObject, messageText, row[1]];
            })
            .sort((a, b) => b[0] - a[0]);
        }
        else {
          this.LogsDataArrTemp = data.tables[0].rows
            .filter(row => row[1] !== 'n/a')
            .map(row => {
              // Log each row to see structure
              return [new Date(row[0]), row[1], row[6]];
            })
            .sort((a, b) => b[0] - a[0]);
        }
      },
      (err) => {
        loadingServiceHide('addwellbtn');
      }
    );
  }

  checkMaxTime() {

    if (this.selectedLogTime > 96 || !this.selectedLogTime) {
      this.disableLogBtn = true;
    }
    else {
      this.disableLogBtn = false;
    }
  }

  trackByIndex(_: number, data: any): number {
    return data.index;
  }

  ngAfterViewInit(): void {
    this.nzTableComponent?.cdkVirtualScrollViewport?.scrolledIndexChange
      .pipe(takeUntil(this.destroy$))
      .subscribe((data: number) => {
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next(true);
    this.destroy$.complete();
  }

  exportToFile(extension: string): void {
    if (extension == '.xlsx') {
      this.exportToExcel();
    }
    else {
      this.exportToTxt();
    }
  }

  private exportToTxt(): void {
    const textToWrite = JSON.stringify(this.LogsDataArr, null, 2);
    const blob = new Blob([textToWrite], { type: 'text/plain' });
    const fileName = 'logs_data.txt';
    this.saveFile(blob, fileName);
  }

  private exportToExcel(): void {
    const worksheet: XLSX.WorkSheet = XLSX.utils.json_to_sheet(this.LogsDataArr);
    const workbook: XLSX.WorkBook = { Sheets: { 'data': worksheet }, SheetNames: ['data'] };
    const excelBuffer: any = XLSX.write(workbook, { bookType: 'xlsx', type: 'array' });
    const fileName = 'logs_data.xlsx';
    const blob = new Blob([excelBuffer], { type: 'application/octet-stream' });
    this.saveFile(blob, fileName);
  }

  private saveFile(blob: Blob, fileName: string): void {
    const link = document.createElement('a');
    link.download = fileName;
    link.href = window.URL.createObjectURL(blob);

    // Explicit cast to 'any' to avoid TypeScript error
    if ((window.navigator as any).msSaveOrOpenBlob) {
      // For IE or Edge browsers
      (window.navigator as any).msSaveOrOpenBlob(blob, fileName);
    } else {
      // For other browsers
      link.onclick = () => {
        link.onclick = null; // Prevent multiple clicks
        document.body.removeChild(link);
      };
      link.style.display = 'none';
      document.body.appendChild(link);
      link.click();
    }
    window.URL.revokeObjectURL(link.href);
  }

}
