import { AfterViewInit, ChangeDetectorRef, Component, ElementRef, HostListener, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { Subject, Subscription, interval } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import { CommonService } from 'src/app/services/common.service';
import { SignalRService } from 'src/app/services/signalr.service';
import { DatePipe } from '@angular/common';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { NzTableComponent } from 'ng-zorro-antd/table';
import { CommunicationService } from 'src/app/services/communication.service';
import { OktaAuthService } from 'src/app/services/oktaAuth.service';
import { AccessToken, IDToken, Token, TokenResponse, Tokens } from '@okta/okta-auth-js';

@Component({
  selector: 'app-home',
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.less'],
  })
export class HomeComponent implements OnInit, AfterViewInit, OnDestroy {

  @ViewChild('virtualTable', { static: false }) nzTableComponent?: NzTableComponent<any>;  
  // @HostListener('window:resize', ['$event'])


  private destroy$ = new Subject<void>();
  private logCleanupInterval$ = interval(60000);

  constructor(
    public _commonService: CommonService,
    private datePipe: DatePipe,
    public _signalRService: SignalRService,
    private notification: NzNotificationService,
    private cdr : ChangeDetectorRef,
    private oktaAuth: OktaAuthService,
    private _communicationService : CommunicationService,
  ) { }

  public selectedLogNotificationOption: string = 'Show Back Corrected Only';
  tableScroll = { x: '1200px', y: '600px' };

  public logNotificationOptionArr = [
    { "label": "Show Back Corrected Only", "value": 'Show Back Corrected Only' },
    { "label": "All", "value": "All" },
  ];

  public sortTypeArr = [
    { "label": "Latest", "value": "Latest" },
    { "label": "Oldest", "value": "Oldest" },
  ];

  public selectedSortType: string = 'Latest';
  private logMessagesSubscription: Subscription;

  ngOnInit(): void {
    this.geLatestLogs()
    this.subscribeToLogMessages();
    this.startLogCleanupInterval();

    // this.startSessionManagement();

   
    
      
  }

  private subscribeToLogMessages(): void {
    this.logMessagesSubscription = this._signalRService.logMessagesSubject$
      .subscribe((message: any) => {
        this.handleLogMessage(message);
      });
  }
  
  
  private startLogCleanupInterval(): void {
    this.logCleanupInterval$
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => {
        this.showRecentMessages();
      });
  }
  
  private showRecentMessages(): void {
    const currentDate = new Date();
    const sixHoursAgo = new Date(currentDate.getTime() - (6 * 60 * 60 * 1000)); // Six hours ago
    const recentMessages = this._commonService.logListArr.filter(logItem => 
      new Date(logItem.dateTime) >= sixHoursAgo
    );
  }
  
  handleLogMessage(data: any): void {
    const logItem = data;
    this.addLogItem(logItem);
      if (typeof data.message === 'string') {
      if (data.message.includes('Database server is down')) {
        this._commonService.insiteServerStatus = false;
      } else if (data.message.includes('Database server is up')) {
        this._commonService.insiteServerStatus = true;
      } else if (data.message.includes('survey(s) are reprocessed survey(s)') && this.selectedLogNotificationOption === 'Show Back Corrected Only') {
        this.notification.create(
          'warning',
          'Latest Back Corrected',
          data.message,
          { nzPlacement: 'bottomRight' }
        );
      }
    }
    this.trimLogList();
    this.sortData();

  }
  
  private addLogItem(logItem: any): void {
    // Add the new log item
    this._commonService.logListArr.push(logItem);
  
    // Ensure the log list stays within the 5000 limit
    this.trimLogList();
  
    // Sort logs by date (latest first) for display purposes
    // this._commonService.logListArr.sort((a, b) => new Date(b.dateTime).getTime() - new Date(a.dateTime).getTime());
    this.updateScrollDimensions()
    // Trigger change detection
    this.sortData();
    this.cdr.markForCheck();
  
    // Scroll to the last index if sorting by 'Oldest'
    if (this.selectedSortType === 'Oldest') {
      this.scrollToLastIndex();
    }
  }
  
  private trimLogList(): void {
    const maxLogSize = 5000; // Set the maximum log size to 5000
  
    if (this._commonService.logListArr.length > maxLogSize) {
      // Sort logs by date to remove the oldest entries first
      this._commonService.logListArr.sort((a, b) => 
        new Date(a.dateTime).getTime() - new Date(b.dateTime).getTime()
      );
  
      // Calculate how many excess entries to remove
      const excessCount = this._commonService.logListArr.length - maxLogSize;
  
      // Remove the oldest entries
      this._commonService.logListArr.splice(0, excessCount);
    }
  
    this.cdr.markForCheck();
  }
  


   
  sortData(): void {
      const updatedLogList = this._commonService.logListArr.map(logItem => ({
      ...logItem,
      dateTime: new Date(logItem.dateTime)
    }));
  
    if (this.selectedSortType === 'Latest') {
      updatedLogList.sort((a, b) => b.dateTime.getTime() - a.dateTime.getTime());
      this.scrollToIndex(0);
    } else if (this.selectedSortType === 'Oldest') {
      updatedLogList.sort((a, b) => a.dateTime.getTime() - b.dateTime.getTime());
    } else {
    }
  
    this._commonService.logListArr = [...updatedLogList];
    this.cdr.detectChanges();
  }
  
  formatDate(date: Date): string {
    return this.datePipe.transform(date, 'M/d/yyyy hh:mm:ss a');
  }

  downloadLogs(): void {
    let txtContent = '';
    for (const logItem of this._commonService.logListArr) {
      const formattedDate = this.formatDate(logItem.dateTime);
      txtContent += `${formattedDate} - ${logItem.message}\r\n`;
    }
    const currentDate = new Date();
    const filenameDate = this.formatDateForFilename(currentDate);
    const blob = new Blob([txtContent], { type: 'text/plain' });
    const url = window.URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = `log_data_${filenameDate}.txt`;
    a.click();
    window.URL.revokeObjectURL(url);
  }

  formatDateForFilename(date: Date): string {
    return this.datePipe.transform(date, 'M-d-yyyy_hh-mm-ssa');
  }

  clearLogs(): void {
    this._commonService.logListArr = [];
  }

  scrollToIndex(index: number): void {
    this.nzTableComponent?.cdkVirtualScrollViewport?.scrollToIndex(index);
  }

  private scrollToLastIndex(): void {
    const lastIndex = this._commonService.logListArr.length - 1;
    if (lastIndex >= 0) {
      setTimeout(() => {
        this.scrollToIndex(lastIndex);
      });
    }
  }


  trackByIndex(_: number, data: any): number {
    return data.index;
  }

 ngAfterViewInit(): void {
  this.nzTableComponent?.cdkVirtualScrollViewport?.scrolledIndexChange
    .pipe(takeUntil(this.destroy$))
    .subscribe((data: number) => {
      console.log('scroll index to', data);
    });

    setTimeout(() => {
      this.updateScrollDimensions();
      
    },);

    setTimeout(() => {
      this.cdr.detectChanges()
      this.sortData();

    }, 1000);
   
  
}


  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
    this.logMessagesSubscription?.unsubscribe();
    this.sessionInterval?.unsubscribe();
    
  }


  
 
onWindowResize(event: Event) {
  this.updateScrollDimensions();
  this.detectResize()
}
 
private detectResize() {
  const resizeObserver = new ResizeObserver(() => this.updateScrollDimensions());
  resizeObserver.observe(document.body);
}
 
// updateScrollDimensions() {
//   const windowWidth = window.innerWidth;
//   const windowHeight = window.innerHeight;
//   this.tableScroll = {
//     x: `100%`,  
//     y: `${Math.max(windowHeight - 185, 160)}px`
//   };
// }

@ViewChild('parentDiv') parentDiv: ElementRef;
@HostListener('window:resize', ['$event'])


onResize(event: Event) {
  this.updateScrollDimensions()
}

updateScrollDimensions() {
  setTimeout(() => {
    if(this.parentDiv){
      const parentHeight = this.parentDiv.nativeElement.clientHeight; // Use clientHeight or offsetHeight
      this.tableScroll = {
        x: `100%`, 
        y: `${Math.max(parentHeight - 80, 200)}px`
      };
    }
   
  });

}



getPath(){
  this._communicationService.getDirectory().subscribe(data=>{
  },(err)=>{
    this.notification.error('',err.error)
  })
}

private sessionInterval: Subscription | undefined;
private readonly SESSION_REFRESH_INTERVAL = 30 * 60 * 1000; // 10 minutes

private startSessionManagement(): void {
  this.sessionInterval = interval(this.SESSION_REFRESH_INTERVAL).subscribe(() => {
    this.oktaAuth.oktaAuth.tokenManager.renew('idToken');
  });
}


// private generateLogData(): Array<{ date: string; message: string }> {
//   const messages = [
//     "AzureStage server authenticated successfully",
//     "Database connection established",
//     "User login successful",
//     "File uploaded to S3 bucket",
//     "Cache cleared for performance optimization",
//     "Scheduled job executed",
//     "Data synchronized with remote server",
//     "API rate limit reached",
//     "Backup completed successfully",
//     "Notification email sent to user"
//   ];

//   const getRandomDate = (): string => {
//     const now = new Date();
//     const past = new Date(now.getTime() - 30 * 24 * 60 * 60 * 1000); // 30 days ago
//     const randomTime = new Date(past.getTime() + Math.random() * (now.getTime() - past.getTime()));
//     return randomTime.toLocaleString("en-US", { hour12: true });
//   };

//   const logData: Array<{ date: string; message: string }> = [];
//   for (let i = 0; i < 5000; i++) {
//     const date = getRandomDate();
//     const message = messages[Math.floor(Math.random() * messages.length)];
//     logData.push({ date, message });
//   }
//   this._commonService.logListArr = logData;
//   return logData;
// }

geLatestLogs(){
  this._communicationService.getLogs().subscribe((data:any)=>{
    if(data.data){
      this._commonService.logListArr = data.data
    }
  })
}



}