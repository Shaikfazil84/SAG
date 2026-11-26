import { CommonModule } from '@angular/common';
import { Component, OnInit, OnDestroy } from '@angular/core';
import { NzFormModule } from 'ng-zorro-antd/form';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { CommunicationService } from 'src/app/services/communication.service';
import { NzMessageService } from 'ng-zorro-antd/message';
import { DateFormatPipe } from 'src/app/pipes/date-time-format.pipe';
import { Subscription } from 'rxjs';
import * as pako from 'pako';

@Component({
  selector: 'app-customer-report',
  standalone: true,
  imports: [CommonModule, NzFormModule],
  templateUrl: './customer-report.component.html',
  styleUrl: './customer-report.component.less'
})

export class CustomerReportComponent implements OnInit, OnDestroy {

  public customerReport: any = null;
  private wellChangeSubscription: Subscription;
  private wellDetailsLoadedSubscription: Subscription;

  constructor(
    public _internalUserCommonService: InternalUserCommonService,
    private _communicationService: CommunicationService,
    private _message: NzMessageService
  ) {}

  ngOnInit(): void {
    // Load immediately if well data is available
    if (this._internalUserCommonService.selectedWellDataForInternalUser?.Id) {
      this.loadCustomerReportMetadata();
    }
    
    // Subscribe to well changes (when well is selected or updated)
    this.wellChangeSubscription = this._internalUserCommonService.isSurveyUpdated.subscribe(() => {
      this.loadCustomerReportMetadata();
    });

    // Subscribe to well details page loaded event (for initial load)
    this.wellDetailsLoadedSubscription = this._internalUserCommonService.isWellDetailsPageLoaded.subscribe(() => {
      this.loadCustomerReportMetadata();
    });
  }

  ngOnDestroy(): void {
    if (this.wellChangeSubscription) {
      this.wellChangeSubscription.unsubscribe();
    }
    if (this.wellDetailsLoadedSubscription) {
      this.wellDetailsLoadedSubscription.unsubscribe();
    }
  }

  private loadCustomerReportMetadata(): void {
    const wellId = this._internalUserCommonService.selectedWellDataForInternalUser?.Id;
    
    if (!wellId || wellId === '00000000-0000-0000-0000-000000000000') {
      this.customerReport = null;
      return;
    }

    this._communicationService.getMetaData(wellId).subscribe({
      next: (response: any) => {
        // Decompress CompressedWell data if it exists
        if (response?.Data?.CompressedWell?.Data) {
          try {
            const decompressedWell = this.decompressData(response.Data.CompressedWell.Data);
          } catch (error) {
            console.error('Error decompressing well data:', error);
          }
        }
        
        if (response && response.Success && response.Data && response.Data.CustomerReport && response.Data.CustomerReport.Data) {
          this.customerReport = response.Data.CustomerReport.Data;
        } else {
          this.customerReport = null;
        }
      },
      error: (error) => {
        console.error('Error loading customer report metadata:', error);
        this.customerReport = null;
      }
    });
  }

  public downloadReport(): void {
    const wellId = this._internalUserCommonService.selectedWellDataForInternalUser?.Id;
    
    if (!wellId || wellId === '00000000-0000-0000-0000-000000000000') {
      this._message.warning('No well selected');
      return;
    }

    const messageId = this._message.loading('Downloading Report...', { nzDuration: 0 }).messageId;
    
    this._communicationService.downloadCustomerReport(wellId).subscribe({
      next: (response: any) => {
        this._message.remove(messageId);
        
        if (response && response.Success && response.Data && response.Data.ReportData) {
          this.openReport(response.Data.ReportData);
        } else {
          this._message.error('Report data not available');
        }
      },
      error: (error) => {
        this._message.remove(messageId);
        console.error('Error downloading report:', error);
        this._message.error('Error downloading report');
      }
    });
  }

  private openReport(reportData: any): void {
    let blob: Blob;
    
    if (typeof reportData === 'string') {
      // Base64 string
      const byteCharacters = atob(reportData);
      const byteNumbers = new Array(byteCharacters.length);
      for (let i = 0; i < byteCharacters.length; i++) {
        byteNumbers[i] = byteCharacters.charCodeAt(i);
      }
      const byteArray = new Uint8Array(byteNumbers);
      blob = new Blob([byteArray], { type: 'application/vnd.openxmlformats-officedocument.wordprocessingml.document' });
    } else if (Array.isArray(reportData)) {
      // Byte array
      blob = new Blob([new Uint8Array(reportData)], { type: 'application/vnd.openxmlformats-officedocument.wordprocessingml.document' });
    } else {
      blob = new Blob([reportData], { type: 'application/vnd.openxmlformats-officedocument.wordprocessingml.document' });
    }

    const url = window.URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    const wellName = this._internalUserCommonService.selectedWellDataForInternalUser?.Name || 'CustomerReport';
    link.download = `${wellName}.docx`;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
    window.URL.revokeObjectURL(url);
  }

  private decompressData(base64Data: string): any {
    try {
      // Decode base64 to binary
      const binaryString = atob(base64Data);
      const bytes = new Uint8Array(binaryString.length);
      for (let i = 0; i < binaryString.length; i++) {
        bytes[i] = binaryString.charCodeAt(i);
      }
      
      // Decompress using pako
      const decompressed = pako.inflate(bytes, { to: 'string' });
      
      // Parse JSON
      return JSON.parse(decompressed);
    } catch (error) {
      console.error('Decompression error:', error);
      throw error;
    }
  }

  public formatDate(date: Date | string): string {
    return DateFormatPipe.formatUtcToLocal(date);
  }

  public getDisplayName(email: string): string {
    if (!email) return '';
    return email.split('@')[0].replace('.', ' ');
  }
}
