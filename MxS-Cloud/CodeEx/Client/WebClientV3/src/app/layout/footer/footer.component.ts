import { Component, OnInit, OnDestroy } from '@angular/core';
import { Subject, takeUntil } from 'rxjs';
import { CommunicationService } from 'src/app/services/communication.service';

@Component({
  selector: 'app-footer',
  standalone: true,
  imports: [],
  templateUrl: './footer.component.html',
  styleUrl: './footer.component.less'
})
export class FooterComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();
  public applicationVersion: string;
  public currentYear: number; 
  
  constructor(private _communicationService : CommunicationService){
    this.currentYear = new Date().getFullYear();
  }

  ngOnInit(): void {
    this.getVersion();
  }

  getVersion(){
    this._communicationService.getVersion()
      .pipe(takeUntil(this.destroy$))
      .subscribe((data: any) =>{
        this.applicationVersion = data.Data;
      })
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
