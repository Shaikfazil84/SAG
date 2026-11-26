import { Component, EventEmitter, Output } from '@angular/core';
import * as XLSX from 'xlsx';
import { saveAs } from 'file-saver';
import { HttpClient } from '@angular/common/http';
import { CommunicationService } from 'src/app/services/communication.service';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { BillingReportRequest } from 'src/app/models/BillingReportRequest.';
import { CommonModule } from '@angular/common';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzDatePickerModule } from 'ng-zorro-antd/date-picker';
import { FormsModule } from '@angular/forms';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { MxSROCOptions } from 'src/app/enums/MxSROCOptions';

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

@Component({
  selector: 'app-billing-report',
  standalone: true,
  imports: [CommonModule, NzFormModule, NzDatePickerModule, FormsModule, NzButtonModule, NzCheckboxModule],
  templateUrl: './billing-report.component.html',
  styleUrl: './billing-report.component.less'
})

export class BillingReportComponent {

  @Output() closeModal = new EventEmitter<void>();

  public isDefinitive: boolean = true;
  public fromDate: Date = new Date();
  public toDate: Date = new Date();
  constructor(
    private http: HttpClient,
    private communicationService: CommunicationService,
    private notification: NzNotificationService) {
    this.fromDate = new Date(this.toDate);
    this.fromDate.setMonth(this.toDate.getMonth() - 1);
  }

  public generateReport(): void {
    if (this.fromDate.getTime() > this.toDate.getTime()) {
      const formattedFromDate = this.formatDate(this.fromDate);
      const formattedToDate = this.formatDate(this.toDate);
      this.notification.error('Error', `From date cannot be later than To date. Selected: ${formattedFromDate} - ${formattedToDate}`);
      return;
    }

    const payload: BillingReportRequest = {
      startDate: this.fromDate,
      endDate: this.toDate,
      isDefinitive: this.isDefinitive
    };

    loadingServiceShow(1, 'addwellbtn', true, 'Generating Billing Report');

    this.communicationService.getGenerateBillingReportTemplates(payload).subscribe(
      (response: any) => {

        if (!response.Data || response.Data.length === 0) {
          return;
        }
        const modifiedData = response.Data.map((item: any) => {
          return {
            ...item,
            ROC: MxSROCOptions[item.ROC] || item.ROC,
            DateTime: item.DateTime ? this.formatExcelDateTime(item.DateTime) : '',
            StartDateTime: item.StartDateTime ? this.formatExcelDateTime(item.StartDateTime) : '',
            EndDateTime: item.EndDateTime ? this.formatExcelDateTime(item.EndDateTime) : ''
          };
        });

        const ws: XLSX.WorkSheet = XLSX.utils.json_to_sheet(modifiedData);
        
        // Add autofilter to enable filter options on headers
        const range = XLSX.utils.decode_range(ws['!ref'] || 'A1');
        ws['!autofilter'] = { ref: XLSX.utils.encode_range(range) };
        
        const wb: XLSX.WorkBook = XLSX.utils.book_new();
        XLSX.utils.book_append_sheet(wb, ws, 'Sheet1');
        const wbout: ArrayBuffer = XLSX.write(wb, { bookType: 'xlsx', type: 'array' });
        const blob = new Blob([wbout], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });

        saveAs(blob, 'Billing_Raw.xlsx');
        this.notification.success('Success', 'The billing report has been successfully generated.');
        loadingServiceHide('addwellbtn');
        this.closeModal.emit();
      },
      (error) => {
        loadingServiceHide('addwellbtn');
        console.error('Error generating report:', error);
        // const formattedFromDate = this.formatDate(this.fromDate);
        // const formattedToDate = this.formatDate(this.toDate);
        // const currentTime = new Date();
        // const formattedCurrentTime = currentTime.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
        const formattedFromDate = this.formatDate(this.fromDate) + ' 00:00:00';
        const formattedToDate = this.formatDate(this.toDate) + ' 23:59:59';
        this.notification.error('Error', `BillingReports were not found on startDate ${formattedFromDate} and ${formattedToDate}` 
        );
        this.closeModal.emit();
      });
  }
  
  formatExcelDateTime(dateValue: any): string {
    if (!dateValue) return '';
    const date = new Date(dateValue);
    if (isNaN(date.getTime())) return dateValue;
    
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    
    return `${year}-${month}-${day}`;
  }

  formatDate(date: Date): string {
  const month = String(date.getMonth() + 1).padStart(2, '0');
  const day = String(date.getDate()).padStart(2, '0');
  const year = date.getFullYear();
  return `${month}/${day}/${year}`;
 }


  // private formatDate(date: Date): string {
  //   return date.toLocaleDateString('en-GB', { day: '2-digit', month: 'short', year: '2-digit' });
  // }

}


