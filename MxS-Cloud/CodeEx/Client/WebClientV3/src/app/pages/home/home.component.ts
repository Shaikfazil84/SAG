import { Component, inject, OnInit, OnDestroy } from '@angular/core';
import { Subject, takeUntil } from 'rxjs';
import { InternalUserHomeComponent } from './i-user-home/i-user-home.component';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { CommonModule } from '@angular/common';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { CommonService } from 'src/app/services/common.service';
import { ExternalUserHomeComponent } from './e-user-home/e-user-home.component';
import { environment } from 'src/environments/environment';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [InternalUserHomeComponent,CommonModule,NzSpinModule,ExternalUserHomeComponent],

  templateUrl: './home.component.html',
  styleUrl: './home.component.less'
})
export class HomeComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();
  environment = environment; 
  isWebpageLoader:boolean = false;

  constructor(public _internalUserCommonService : InternalUserCommonService,
    public _commonService: CommonService
  ){}

  ngOnInit(): void {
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
