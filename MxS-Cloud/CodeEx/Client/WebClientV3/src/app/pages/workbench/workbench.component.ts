import { ChangeDetectorRef, Component, inject, OnDestroy, ViewChild } from '@angular/core';
import { FormsModule, UntypedFormBuilder } from '@angular/forms';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { WorkbenchService } from './workbench.service';
import { MxSPumpStatusFilter } from 'src/app/enums/MxSPumpStatusFilter';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import { CommonModule, DatePipe } from '@angular/common';
import { NzLayoutModule } from 'ng-zorro-antd/layout';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { EnumKeyValueListPipe } from 'src/app/pipes/enum-key-value.pipe';
import { IcarusComponent } from './icarus/icarus.component';
import { CazOneComponent } from './caz-one/caz-one.component';
import { CazTwoComponent } from './caz-two/caz-two.component';
import { AziErrorComponent } from './azi-error/azi-error.component';
import { ChartComponent } from './chart/chart.component';
import { InputSidebarComponent } from './input-sidebar/input-sidebar.component';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { DynamicTitleService } from 'src/app/services/title.services';
import { NzModalService } from 'ng-zorro-antd/modal';

@Component({
  selector: 'app-workbench',
  standalone: true,
  imports: [CommonModule, NzLayoutModule, NzTabsModule, NzFormModule, FormsModule, NzSelectModule, NzCheckboxModule,NzSpinModule, 
    EnumKeyValueListPipe, IcarusComponent, CazOneComponent, CazTwoComponent, AziErrorComponent, ChartComponent, InputSidebarComponent],
    providers:[DynamicTitleService, DatePipe],
  templateUrl: './workbench.component.html',
  styleUrl: './workbench.component.less'
})

export class WorkbenchComponent implements OnDestroy {

  private destroy$ = new Subject<void>();
  @ViewChild(InputSidebarComponent) inputSidebarComponent: InputSidebarComponent;
  
  private dynamicTitleService = inject(DynamicTitleService);
  public activeSidebar: string = 'Icarus';
  
  // Use service's pumpStatus as single source of truth (shared across all tabs)
  public get pumpStatus(): number {
    return this._workbenchService.pumpStatus;
  }
  public set pumpStatus(value: number) {
    this._workbenchService.pumpStatus = value;
  }
  
  public currTab: number = 0;
  
  // Two-way bind defer processing with service
  public get deferProcessing(): boolean {
    return this._workbenchService.isDeferProcessing;
  }
  public set deferProcessing(value: boolean) {
    this._workbenchService.isDeferProcessing = value;
  }
  
  public pumpsEnum = MxSPumpStatusFilter;
  public loadWorkBenchPage:boolean = false;
  public isPlanSurveys: boolean = false;
  private readonly DEFER_PROCESSING_KEY = 'mxs_defer_processing';
  constructor(
    public _internalUserCommonService: InternalUserCommonService,
    private cdr: ChangeDetectorRef,
    private fb: UntypedFormBuilder,
    public _workbenchService: WorkbenchService,
    private _modal: NzModalService
  ) { 
    const savedState = localStorage.getItem(this.DEFER_PROCESSING_KEY);
    if (savedState !== null) {
      this.deferProcessing = savedState === 'true';
    }
  }

  ngOnInit(): void {
    
    // Subscribe to data loaded event
    this._workbenchService.isWorkbenchDataLoaded.pipe(takeUntil(this.destroy$)).subscribe(data=>{
      if (!data) return;
      
      // Don't show page yet - wait for data to be processed
      this.dynamicTitleService.init('Workbench :  ' + this._workbenchService.selectedWellData.Name);
      this.currTab = this._internalUserCommonService.activeWorkbenchTab;
      this.isPlanSurveys = this._workbenchService.isPlanSurveys;
      
      // If coming from Plan surveys and trying to access Icarus, Caz1 or Caz2, redirect to AziError
      if (this.isPlanSurveys && (this.currTab === 0 || this.currTab === 1 || this.currTab === 2)) {
        this.currTab = 3; // Redirect to AziError tab
        this._internalUserCommonService.activeWorkbenchTab = 3;
      }
    });
    
    // Subscribe to pump status changes (NOT nested)
    this._workbenchService.isPumpStatusChanged.pipe(takeUntil(this.destroy$)).subscribe(data => {
      if (data) {
        this.onPumpStatusChange(0);
      }
    });
    
    // Subscribe to allDataReadyForDisplay - only show page when all data is processed
    this._workbenchService.allDataReadyForDisplay.pipe(takeUntil(this.destroy$)).subscribe(ready => {
      if (ready) {
        this.loadWorkBenchPage = true;
        this.cdr.detectChanges();
        
        // Ensure chart data is emitted after UI is rendered
        setTimeout(() => {
          this.onTabChange(this.currTab);
        }, 10);
      }
    });
  
  }
  public onTabChange(tabIndex: number): void {
    // Prevent switching to disabled tabs
    if (this.isTabDisabled(tabIndex)) {
      return;
    }
    
    const tabs = new Map([
      ['0', 'Icarus'],
      ['1', 'Caz1'],
      ['2', 'Caz2'],
      ['3', 'AziError'],
    ]);
    this.activeSidebar = tabs.get(tabIndex.toString());
    
    // Store the current active tab index for tracking
    this.currTab = tabIndex;
    this._internalUserCommonService.activeWorkbenchTab = tabIndex;
    
    // Use setTimeout consistently for all tabs to ensure proper data loading
    setTimeout(() => {
      // WPF Behavior: All tabs are eagerly loaded when pump filter changes
      // Just display the already-loaded data for the selected tab
      if(this.activeSidebar == 'Icarus' && this._workbenchService.icarusData){
        this._workbenchService.setData(this._workbenchService.icarusData, this.activeSidebar);
      }
      else if(this.activeSidebar == 'Caz1' && this._workbenchService.cazOneData){
        this._workbenchService.setData(this._workbenchService.cazOneData, this.activeSidebar);
      }
      else if(this.activeSidebar == 'Caz2' && this._workbenchService.cazTwoData){
        this._workbenchService.setData(this._workbenchService.cazTwoData, this.activeSidebar);
      }
      else if(this.activeSidebar == 'AziError' && this._workbenchService.aziErrorData){
        this._workbenchService.setData(this._workbenchService.aziErrorData, this.activeSidebar);
      }
      this.cdr.detectChanges();
    }, 0);
  }

  private getTabChartData(tabData: any): any {
    // Check if tab has its own chart data (not shared references)
    const hasOwnChartData = (
      (tabData?.TfcDatas && tabData.TfcDatas.length > 0) ||
      (tabData?.TxyDatas && tabData.TxyDatas.length > 0) ||
      (tabData?.SfeDatas && tabData.SfeDatas.length > 0) ||
      (tabData?.DiyDatas && tabData.DiyDatas.length > 0)
    );

    if (hasOwnChartData) {
      // Tab has chart data, return it
      return tabData;
    } else {
      // Tab doesn't have chart data, return empty structure
      return {
        TfcDatas: [],
        TxyDatas: [],
        SfeDatas: [],
        DiyDatas: [],
        RawDatas: []
      };
    }
  }

  public onPumpStatusChange(event: number) {
    // Update global pump status (affects all tabs)
    this._workbenchService.pumpStatus = event;
    
    this.currTab = this._internalUserCommonService.activeWorkbenchTab;
    
    // Get current active tab name
    const tabNames = ['Icarus', 'Caz1', 'Caz2', 'AziError'];
    const currentTabName = tabNames[this.currTab];
    
    // Validate ONLY if current tab is Icarus, Caz1, or Caz2 (not plan surveys, not AziError)
    if (!this.isPlanSurveys && (this.currTab === 0 || this.currTab === 1 || this.currTab === 2)) {
      // Calculate filtered survey count for validation (matching WPF logic)
      const filteredSurveyCount = this.getFilteredSurveyCount(event);
      
      // Validate using input-sidebar component method
      if (this.inputSidebarComponent) {
        const validationResult = this.inputSidebarComponent.validateConsecutiveStationsForTab(
          currentTabName, 
          filteredSurveyCount
        );
        
        if (!validationResult.isValid) {
          // Show validation warning but continue with reload (non-blocking)
          this._modal.warning({
            nzTitle: 'MaxSurvey',
            nzContent: validationResult.errorMessage,
            nzOkText: 'OK',
            nzWidth: 500
          });
          // Don't return - continue with API call
        }
      }
    }
    
    // Proceed with reload regardless of validation result
    this._workbenchService.reloadWorkbenchWithPumpFilter(event);
  }

  // Helper method to calculate filtered survey count based on pump status filter
  private getFilteredSurveyCount(pumpStatusFilter: number): number {
    const referenceSurveys = this._workbenchService.referenceSurveys || [];
    
    switch (pumpStatusFilter) {
      case 0: // All
        return referenceSurveys.length;
      case 1: // On - show ON and N/A
        return referenceSurveys.filter(x => x.CorrectedSurvey && 
          (x.CorrectedSurvey.PumpStatus === 1 || x.CorrectedSurvey.PumpStatus === 0)).length;
      case 2: // Off - show OFF and N/A
        return referenceSurveys.filter(x => x.CorrectedSurvey && 
          (x.CorrectedSurvey.PumpStatus === 2 || x.CorrectedSurvey.PumpStatus === 0)).length;
      case 4: // NAandOff
        return referenceSurveys.filter(x => x.CorrectedSurvey && 
          (x.CorrectedSurvey.PumpStatus === 0 || x.CorrectedSurvey.PumpStatus === 2)).length;
      default:
        return referenceSurveys.filter(x => x.CorrectedSurvey && 
          x.CorrectedSurvey.PumpStatus === pumpStatusFilter).length;
    }
  }

  public isTabDisabled(tabIndex: number): boolean {
    if (this.isPlanSurveys && (tabIndex === 0 || tabIndex === 1 || tabIndex === 2)) {
      return true;
    }
    return false;
  }
  
  public onDeferProcessingChange(value: boolean): void {
    this.deferProcessing = value;
    localStorage.setItem(this.DEFER_PROCESSING_KEY, value.toString());
  }
  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
    this._workbenchService.cleanup();
  }

}
