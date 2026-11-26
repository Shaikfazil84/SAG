import { CommonModule } from '@angular/common';
import { Component, OnInit, OnDestroy, ViewChild } from '@angular/core';
import { FormBuilder, FormsModule, ReactiveFormsModule, UntypedFormGroup, Validators } from '@angular/forms';
import { Subject, takeUntil } from 'rxjs';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzDatePickerModule } from 'ng-zorro-antd/date-picker';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzTableComponent, NzTableModule } from 'ng-zorro-antd/table';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { CommunicationService } from 'src/app/services/communication.service';
import { ObservatoryService } from 'src/app/services/observatory.service';
import { ChartsComponent } from './charts/charts.component';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-observatory',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, NzFormModule, NzSelectModule, NzCheckboxModule, NzDatePickerModule,
    NzInputModule, NzButtonModule, FormsModule, NzTableModule, NzIconModule, NzSpinModule],
  templateUrl: './observatory.component.html',
  styleUrl: './observatory.component.less'
})
export class ObservatoryComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();

  @ViewChild('virtualTable', { static: false }) nzTableComponent?: NzTableComponent<any>;

  public chartDataArray: Array<{ label: string, value: number[] }> = [];
  public isLoading: boolean = false;
  // public isChartVisible: boolean = false;
  public onChartSelection: any
  // public isDataVisible: boolean = false;
  public observatoryStations: any[] = [];
  // public selectedRows: any[] = [];
  // public contextMenuVisible: boolean = false;
  // public contextMenuPosition = { top: '0px', left: '0px' };
  public observatoryForm: UntypedFormGroup;
  public get isFullscreen(): boolean {
    return this._internalUserCommonService.isObservatoryFullscreen;
  }
  // public selectedChartName: number = 0;
  // public isChartSelectEnabled: boolean = false;
  // public chartNameArr: Array<any> = [
  //   {
  //     name: 'BTotal',
  //     value: 0,
  //   },
  //   {
  //     name: 'Dip',
  //     value: 1,
  //   },
  //   {
  //     name: 'Dec',
  //     value: 2,
  //   }
  // ]

  constructor(
    public _observatoryService: ObservatoryService,
    private fb: FormBuilder,
    private router: Router,
    public _internalUserCommonService: InternalUserCommonService,
    private _communicationService: CommunicationService,
    // private _notification: NzNotificationService
  ) {
  }

  ngOnInit(): void {
    this.observatoryForm = this.initObservatoryForm();
    this.getObservatoryStation();
    
    // Restore previously selected observatory if exists
    if (this._observatoryService.selectedObservatoryId) {
      this.restoreSelectedObservatory();
    }
  }

  public initObservatoryForm() {
    const currentDate = new Date();
    const currentTime = currentDate.toLocaleTimeString('en-GB', { hour12: false });
    const yesterday = new Date(currentDate.getTime() - 86400000);
    const form = this.fb.group({
      ObservatoryId: [""],
      StartDate: [yesterday, Validators.required],
      EndDate: [currentDate, Validators.required],
      UTCStartTime: [currentTime],
      UTCEndTime: [currentTime],
      showActiveObservatory: [true],
      obsDescription:[""],
    })
    return form;
  }

  public async getFirstAndLastValue(stationId: any) {
    try {
      const response: any = await this._communicationService.getFirstAndLastValue(stationId).toPromise();
      if (response.Success && response.Data) {
        this.observatoryForm.controls["EndDate"].setValue(new Date(response.Data.EndDate));
        this.observatoryForm.controls["UTCEndTime"].setValue(this.formatTimeWithAMPM(new Date(response.Data.EndTime)));
        this.observatoryForm.controls["StartDate"].setValue(new Date(response.Data.StartDate));
        this.observatoryForm.controls["UTCStartTime"].setValue(this.formatTimeWithAMPM(new Date(response.Data.StartTime)));
      }
    } catch (error) {
      console.error('Error fetching data', error);
    }
  }

  public getLastValue(stationId: any) {
    this._communicationService.getCurrentObservatoryStationDate(stationId)
      .pipe(takeUntil(this.destroy$))
      .subscribe((response: any) => {
        if (response.Success && response.Data) {
          this.observatoryForm.controls["EndDate"].setValue(new Date(response.Data.EndDate));
          this.observatoryForm.controls["UTCEndTime"].setValue(this.formatTimeWithAMPM(new Date(response.Data.EndTime)));
        }
      });
  }

  public getFirstValue(stationId: any) {
    this._communicationService.getBgsFirstObservatoryReadingDate(stationId)
      .pipe(takeUntil(this.destroy$))
      .subscribe((currentObservatory: any) => {
        if (currentObservatory.Success) {
          if (currentObservatory.Data) {
            const utcData = this.ensureUtcString(currentObservatory.Data);
            this.observatoryForm.controls["StartDate"].setValue(new Date(utcData));
            this.observatoryForm.controls["UTCStartTime"].setValue(this.formatTimeWithAMPM(new Date(utcData)));
          }
        }
      })
  }

  public getObservatoryStation(showActive: boolean = true) {
    this._communicationService.getObservatoryStations(`/observatorystations/${showActive}`)
      .pipe(takeUntil(this.destroy$))
      .subscribe((response: any) => {
        if (response.Success && response.Data) {
          this.observatoryStations = response.Data;
          // After loading stations, restore selection if exists
          if (this._observatoryService.selectedObservatoryId) {
            this.restoreSelectedObservatory();
          }
        }
      }, (error) => {
      })
  }

  onShowObservatory(checked: boolean) {
    this.getObservatoryStation(checked);
  }

  onObserStationChange(stationID: string): void {
    this.getFirstAndLastValue(stationID);
  }
  
  async onOkButtonClick() {
    if (this.observatoryForm.valid && this.observatoryForm.get('ObservatoryId').value) {
      this.isLoading = true;
      this._observatoryService.selDescription = this.observatoryForm.get('obsDescription').value || '';
      this._observatoryService.selectedObservatoryId = this.observatoryForm.get('ObservatoryId').value;
      this._observatoryService.selectedObservatoryData = this.selectedBgsWebsiteData[0];
      this._observatoryService.resetChartAxisRange = true;
      
      const startDateTime = this.combineDateAndTime(
        this.observatoryForm.get('StartDate').value,
        this.observatoryForm.get('UTCStartTime').value
      );
      const endDateTime = this.combineDateAndTime(
        this.observatoryForm.get('EndDate').value,
        this.observatoryForm.get('UTCEndTime').value
      );

      try {
        await this._observatoryService.updateObservatoryReadings(
          this.observatoryForm.get('ObservatoryId').value,
          startDateTime,
          endDateTime
        );
        this._observatoryService.isChartVisible = true;
        this._observatoryService.isDataVisible = false;
        this._observatoryService.isChartSelectEnabled = true;
        this._internalUserCommonService.isObservatoryModalVisible = false;
        this.router.navigate(['/observatory']);
      } catch (error) {
      } finally {
        this.isLoading = false;
      }
    } else {
      this._internalUserCommonService.isObservatoryModalVisible = false;
    }
  }

  onCancelButtonClick() {
    this._internalUserCommonService.isObservatoryModalVisible = false;
  }

  private combineDateAndTime(dateValue: any, timeValue: string): Date {
    const date = new Date(dateValue);
    if (timeValue) {
      const timeParts = timeValue.split(':').map(Number);
      date.setHours(timeParts[0] || 0, timeParts[1] || 0, timeParts[2] || 0, 0);
    }
    return date;
  }

  /** Ensures a date string is treated as UTC by appending 'Z' if no timezone indicator present */
  private ensureUtcString(dateStr: string): string {
    if (typeof dateStr === 'string' && !dateStr.endsWith('Z') && !dateStr.includes('+') && !dateStr.includes('-', 10)) {
      return dateStr + 'Z';
    }
    return dateStr;
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  // onShowChart() {
  //   this.isChartVisible = true;
  //   this.isDataVisible = false;
  // }

  // onShowData() {
  //   this.isChartVisible = false;
  //   this.isDataVisible = true;
  // }

  formatTimeWithAMPM(date: any): string {
    let d = new Date(date);
    if (typeof date === 'string' && /(am|pm)/i.test(date)) {
      let [t, m] = date.split(' ');
      let [h, min, s] = t.split(':').map(Number);
      h = m.toLowerCase() === 'pm' && h < 12 ? h + 12 : m.toLowerCase() === 'am' && h === 12 ? 0 : h;
      d.setHours(h, min, s || 0);
    }
    return d.toLocaleTimeString('en-GB', { hour12: false });
  }

  trackByIndex(index: number, data: any): any {
    return data.Id || index;
  }

  // onRightClick(event: MouseEvent): void {
  //   event.preventDefault();
  //   this.contextMenuVisible = true;
  //   this.contextMenuPosition = { top: `${event.clientY}px`, left: `${event.clientX}px` };
  // }

  // copySelectedData(): void {
  //   if (this.selectedRows.length === 0) {
  //     this._notification.info('Info', 'No rows selected to copy!');
  //     this.contextMenuVisible = false;
  //     return;
  //   }

  //   const table = document.querySelector('nz-table');
  //   const headerText = table ? Array.from(table.querySelectorAll('thead th'))
  //     .map(th => th.textContent.trim()).join('\t') : '';
  //   const rowsText = this.selectedRows.map((row, index) =>
  //     `${index + 1}\t${row.DateTime}\t${row.Dip}\t${row.BTotal}\t${row.Declination}\t${row.BgsWebSiteName}`
  //   ).join('\n');
  //   const textToCopy = `${headerText}\n${rowsText}`;
  //   const textarea = document.createElement('textarea');
  //   textarea.value = textToCopy;
  //   document.body.appendChild(textarea);
  //   textarea.select();

  //   const success = document.execCommand('copy');
  //   document.body.removeChild(textarea);

  //   if (success) {
  //     this._notification.success('Success', 'Data copied successfully');
  //     this.selectedRows = [];
  //   } else {
  //     this._notification.error('Error', 'Failed to copy text to clipboard');
  //   }

  //   this.contextMenuVisible = false;
  // }

  // selectAllRows(): void {
  //   this._observatoryService.observatoryReadings.forEach(row => row.selected = true);
  //   this.selectedRows = [...this._observatoryService.observatoryReadings];
  //   console.log('selected row', this._observatoryService.observatoryReadings)
  // }

  // onRowClick(row: any): void {
  //   if (row.selected) {
  //     row.selected = false;
  //     this.selectedRows = this.selectedRows.filter(selectedRow => selectedRow !== row);
  //   } else {
  //     row.selected = true;
  //     this.selectedRows.push(row);
  //   }
  // }

  // public changeChart(selected: any) {
  //   this.selectedChartName = selected;
  //   const selectedChart = this.chartNameArr.find(item => item.value === this.selectedChartName);
  //   this._observatoryService.onChartSelection(selectedChart.name);
  // }

  // saveChartAsImage(): void {
  //   const chartCanvas = document.querySelector('app-charts canvas') as HTMLCanvasElement;
  //   if (chartCanvas) {
  //     const imageURL = chartCanvas.toDataURL('image/png');
  //     const link = document.createElement('a');
  //     link.href = imageURL;
  //     link.download = 'chart.png';
  //     link.click();
  //   } else {
  //     console.error('Chart canvas not found.');
  //   }
  // }

  public selectedBgsWebsiteData: any[] = [];
  public lastSelectedRow: number | null = null;
  public isSelected(rowData: any): boolean {
    return this.selectedBgsWebsiteData.includes(rowData);
  }

  public onSelectRow(event: MouseEvent, rowData: any, rowIndex: number): void {
    if (!(event.ctrlKey || event.shiftKey)) {
      this.clearSelection();
    }
    this.clearSelection();
    this.selectedBgsWebsiteData.push(rowData);
    this.lastSelectedRow = rowIndex;
    this.observatoryForm.controls["ObservatoryId"].setValue(rowData.Id);
    this.onObserStationChange(rowData.Id);
    this.observatoryForm.controls["obsDescription"].setValue(rowData.Description);
  }

  public clearSelection(): void {
    this.selectedBgsWebsiteData = [];
    this.lastSelectedRow = null;
  }

  public restoreSelectedObservatory(): void {
    if (this._observatoryService.selectedObservatoryData && this.observatoryStations.length > 0) {
      const savedObservatory = this.observatoryStations.find(
        station => station.Id === this._observatoryService.selectedObservatoryId
      );
      
      if (savedObservatory) {
        const rowIndex = this.observatoryStations.indexOf(savedObservatory);
        this.selectedBgsWebsiteData = [savedObservatory];
        this.lastSelectedRow = rowIndex;
        this.observatoryForm.controls["ObservatoryId"].setValue(savedObservatory.Id);
        this.observatoryForm.controls["obsDescription"].setValue(savedObservatory.Description);
      }
    }
  }

  toggleFullscreen(): void {
    this._internalUserCommonService.isObservatoryFullscreen = !this._internalUserCommonService.isObservatoryFullscreen;
  }

}
