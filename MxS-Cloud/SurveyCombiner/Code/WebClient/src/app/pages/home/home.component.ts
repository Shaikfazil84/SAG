import { CommonModule } from '@angular/common';
import { Component, OnChanges, OnInit, ViewChild } from '@angular/core';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzTableComponent, NzTableModule } from 'ng-zorro-antd/table';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { Subject, takeUntil } from 'rxjs';
import { JobManagerService } from '../../services/jobmanager.service';
import { ViewChartsComponent } from '../view-charts/view-charts.component';

@Component({
  selector: 'app-home',
  imports: [CommonModule, NzTabsModule, NzButtonModule, NzTableModule, ViewChartsComponent],
  templateUrl: './home.component.html',
  styleUrl: './home.component.less'
})
export class HomeComponent {
  @ViewChild('primary', { static: false }) nzTableComponent?: NzTableComponent<any>;
  @ViewChild('secondary', { static: false }) nzSecondaryTableComponent?: NzTableComponent<any>;
  @ViewChild('result', { static: false }) nzResultTableComponent?: NzTableComponent<any>;

  private destroy$ = new Subject<boolean>();
  public selectedTabIndex: number = 0;

  constructor(public jobManagerService: JobManagerService) {
  }

  onTabChange(index: number): void {
    this.selectedTabIndex = index;
  }

  getWellandRun(): string {
    const wellRunIdentifier = this.jobManagerService.memoryProcessData?.wellRunIdentifier;
    const wellId = wellRunIdentifier?.wellId || '';
    const runNumber = wellRunIdentifier?.runNumber || '';
  
    if(wellId || runNumber){
      return `( ${wellId} | ${runNumber} )`
    }
    else{
      return ''
    }
  }
  

  scrollToIndex(index: number): void {
    this.nzTableComponent?.cdkVirtualScrollViewport?.scrollToIndex(index);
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
  }

  ngOnDestroy(): void {
    this.destroy$.next(true);
    this.destroy$.complete();
  }

}




