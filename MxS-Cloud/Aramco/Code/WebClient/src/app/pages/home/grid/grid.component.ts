import { AfterViewInit, Component, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { CommonService } from '../../../services/common.services';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { NgZorroAntdModule } from '../../../shared/shared-module/ng-zorro-antd.module';
import { NzTableComponent } from 'ng-zorro-antd/table';
import { Subject, takeUntil } from 'rxjs';
import { Router } from '@angular/router';
import { CommunicationService } from '../../../services/communication.services';

@Component({
  selector: 'app-grid',
  imports: [CommonModule, NgZorroAntdModule, FormsModule, ReactiveFormsModule],
  templateUrl: './grid.component.html',
  styleUrl: './grid.component.less'
})
export class GridComponent implements OnInit, AfterViewInit, OnDestroy {

  @ViewChild('virtualTable', { static: false }) nzTableComponent?: NzTableComponent<any>;
  private destroy$ = new Subject<boolean>();
  
  constructor(public _commonService:CommonService,private router:Router, private _communicationService: CommunicationService){

  }

  ngOnInit(): void {
    
  }

  getAllServiceCompanyNames(companies: any[]): string {
    return companies.map(company => this._commonService.formatName(company?.name)).join(', ');
  }


  scrollToIndex(index: number): void {
    this.nzTableComponent?.cdkVirtualScrollViewport?.scrollToIndex(index);
  }

  trackByIndex(_: number, data: any): number {
    return data.wellboreInfo?.wellboreId?.value;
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

  InitiateRunMSA(well: any) {
    this._communicationService.ProcessWellboreForMSA(well.wellboreInfo.wellboreId.value).subscribe((data: any) => {
      if(data){
        this._commonService.showNotification('success', 'MSA Initiated for '+ well.wellboreInfo.wellboreId.value, '')
      }
      else{
        this._commonService.showNotification('error', 'Failed to Initiate MSA for '+ well.wellboreInfo.wellboreId.value, '')
      }

    });
  }
  
}
