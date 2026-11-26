import { Component, OnDestroy } from '@angular/core';
import { InternalUserDashboardComponent } from './i-user-dashboard/i-user-dashboard.component';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { CommonModule } from '@angular/common';
import { CommonService } from 'src/app/services/common.service';
import { ExternalUserDashboardComponent } from './e-user-dashboard/e-user-dashboard.component';
import { Subject, takeUntil } from 'rxjs';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [InternalUserDashboardComponent,CommonModule,ExternalUserDashboardComponent],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.less'
})
export class DashboardComponent implements OnDestroy {
  private destroy$ = new Subject<void>();
  isWebpageLoader:boolean = false;

  constructor(public _internalUserCommonService : InternalUserCommonService,
    public _commonService: CommonService
  ){
    this._internalUserCommonService.isWebPageLoader
      .pipe(takeUntil(this.destroy$))
      .subscribe(data=>{
        this.isWebpageLoader = data
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
