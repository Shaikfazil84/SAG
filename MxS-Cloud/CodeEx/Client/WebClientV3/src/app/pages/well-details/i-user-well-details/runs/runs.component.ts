import { CommonModule, DatePipe } from '@angular/common';
import { ChangeDetectorRef, Component, OnDestroy, OnInit } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzCollapseModule } from 'ng-zorro-antd/collapse';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzPageHeaderModule } from 'ng-zorro-antd/page-header';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { Subject, takeUntil } from 'rxjs';
import { CommonService } from 'src/app/services/common.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { RunService } from 'src/app/services/run.service';
import { AddRunComponent } from './add-run/add-run.component';
import { ShowRunsComponent } from './show-runs/show-runs.component';
import { ShowSolutionsComponent } from './show-solutions/show-solutions.component';
import { Ifr2Component } from './solution-properties/ifr2/ifr2.component';
import { CazandraComponent } from './solution-properties/cazandra/cazandra.component';
import { IcarusComponent } from './solution-properties/icarus/icarus.component';
import { DynamicQCLimitsComponent } from './solution-properties/dynamic-qc-limits/dynamic-qc-limits.component';
import { AutomaticSurveyAcceptanceComponent } from './solution-properties/automatic-survey-acceptance/automatic-survey-acceptance.component';
import { ASAHelper } from 'src/app/utilities/asaHelper';
import { DynamicTabsDirective } from 'src/app/directives/dynamic-tabs.directive';
import { NzTransferModule } from 'ng-zorro-antd/transfer';
import { RunSolutionJsonService } from 'src/app/services/run-solution-json.service';
import _ from 'lodash';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { RunInsiteQueryComponent, DirectionalRun } from './run-insite-query/run-insite-query.component';
import { UnitsHandlingService } from 'src/app/services/units-handling.service';
import { SignalRService } from 'src/app/services/signalr.service';
import { DraggableModalDirective } from 'src/app/directives/draggable-modal.directive';


@Component({
  selector: 'app-runs',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, NzPageHeaderModule, NzButtonModule, NzCollapseModule, NzTabsModule, NzModalModule, AddRunComponent, ShowRunsComponent,
    ShowSolutionsComponent, DynamicTabsDirective, NzTransferModule, NzIconModule, RunInsiteQueryComponent, DraggableModalDirective],
  providers: [DatePipe, RunService, ASAHelper, DynamicTabsDirective],
  templateUrl: './runs.component.html',
  styleUrl: './runs.component.less'
})

export class RunsComponent implements OnInit, OnDestroy {

  public selectedRunTabIndex = 0;
  public isSelectInsiteDirectionalRunVisible = false;
  public isLocalServerConnected: boolean = false;
  private destroy$ = new Subject<void>();
  
  constructor(
    public _runService: RunService,
    public _commonService: CommonService,
    public _runSolutionJsonService: RunSolutionJsonService,
    public _internalUserCommonService: InternalUserCommonService,
    private _unitsHandlingService: UnitsHandlingService,
    private _signalRService: SignalRService,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    // Subscribe to local SignalR connection status
    this._signalRService.isLocalServerConnected$
      .pipe(takeUntil(this.destroy$))
      .subscribe(connected => {
        this.isLocalServerConnected = connected;
        this.cdr.markForCheck();
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  runTabs = [
    { title: 'IFR 2', component: Ifr2Component, key: 'IFR2' },
    { title: 'Cazandra', component: CazandraComponent, key: 'cazandra' },
    { title: 'Icarus', component: IcarusComponent, key: 'icarus' },
    { title: 'Dynamic QC Limits', component: DynamicQCLimitsComponent, key: 'dynamicQCLimits' },
    { title: 'Automatic Survey Acceptance', component: AutomaticSurveyAcceptanceComponent, key: 'automaticSurveyAcceptance' },
  ];

  selectedRunTab(index: number): void {
    this.selectedRunTabIndex = index;
  }

  //<-----Runs------>
  onSettingsColumns() {
    const rightHeaders = this._runSolutionJsonService.runsHeaders
      .filter(h => h.Visible && h.Variable !== 'SLNumber')
      .map(header => ({ key: header.columnKey, title: header.FriendlyName || 'Unknown Title', direction: 'right' as any }));
    const leftHeaders = this._runSolutionJsonService.runsHeaders
      .filter(h => !h.Visible && h.Variable !== 'SLNumber')
      .map(header => ({ key: header.columnKey, title: header.FriendlyName || 'Unknown Title', direction: 'left' as any }))
      .sort((a, b) => a.title.localeCompare(b.title));
    this._runSolutionJsonService.runsHeadersList = [...leftHeaders, ...rightHeaders];
    this._runSolutionJsonService.isRunsColumnOptionVissible = true;
  }

  //<-----Solutions---->
  onSubmitSolutionColumOptions() {
    const rightHeaders = this._runSolutionJsonService.solutionsHeaders
      .filter(h => h.Visible && h.Variable !== 'SLNumber')
      .map(header => ({ key: header.ColumnKey, title: header.FriendlyName || 'Unknown Title', direction: 'right' as any }));
    const leftHeaders = this._runSolutionJsonService.solutionsHeaders
      .filter(h => !h.Visible && h.Variable !== 'SLNumber')
      .map(header => ({ key: header.ColumnKey, title: header.FriendlyName || 'Unknown Title', direction: 'left' as any }))
      .sort((a, b) => a.title.localeCompare(b.title));
    this._runSolutionJsonService.solutionsHeadersList = [...leftHeaders, ...rightHeaders];
    this._runSolutionJsonService.isSolutionColumnOptionVissible = true;
  }

  onQueryInsite() {
    this.isSelectInsiteDirectionalRunVisible = true;
  }

  onQueryInsiteOk(selectedRun: DirectionalRun) {
    if (selectedRun && selectedRun.rawData) {
      // Populate the Add/Edit Run form with the selected run data
      this.populateRunFormFromInsiteData(selectedRun.rawData);
      this.isSelectInsiteDirectionalRunVisible = false;
    }
  }

  private populateRunFormFromInsiteData(runData: any): void {
    if (!this._runService.isAddOrEditRunVisible) {
      this._runService.runActionHeader = 'Add';
      this._runService.isAddOrEditRunVisible = true;
    }

    // Preserve existing user-entered values for Comments and IsPending
    const existingComments = this._runService.addOrEditRunForm.get('Comments')?.value;
    const existingIsPending = this._runService.addOrEditRunForm.get('IsPending')?.value;

    // Check if well is in Metric (1) or English (0) units
    const isMetric = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem === 1;
    const decimalPlaces = isMetric ? 3 : 2;

    // Helper function to convert depth values from Insite (feet) to current well unit system
    const convertDepth = (value: number | null | undefined): string => {
      if (value === null || value === undefined) return '0.00';
      
      if (isMetric) {
        const request = { value: [value], from: 'ft', to: 'm', isshortunit: true };
        const result = this._unitsHandlingService._coreUnitManagerService.uomConvert(request);
        const convertedValue = result?.value?.[0];
        const num = typeof convertedValue === 'string' ? parseFloat(convertedValue) : convertedValue;
        return isNaN(num) ? value.toFixed(decimalPlaces) : num.toFixed(decimalPlaces);
      }
      return value.toFixed(decimalPlaces);
    };

    // Populate form with the InSite run data
    this._runService.addOrEditRunForm.patchValue({
      RunNumber: runData.RunNumber || '',
      SerialNumber: runData.SerialNumber || '',
      ToolType: runData.ToolType ?? 0,
      PrimaryOrSecondary: runData.PrimaryOrSecondary ?? 0,
      SagCorrectionLevel: runData.SagCorrectionLevel ?? 0,
      StartTime: runData.StartTime ? new Date(runData.StartTime) : new Date(),
      EndTime: runData.EndTime ? new Date(runData.EndTime) : new Date(),
      StartDepth: convertDepth(runData.StartDepth),
      NonMagAboveSensor: convertDepth(runData.NonMagAboveSensor),
      NonMagBelowSensor: convertDepth(runData.NonMagBelowSensor),
      DistanceToBit: convertDepth(runData.DistanceToBit),
      ToolfaceOffset: runData.ToolfaceOffset != null ? runData.ToolfaceOffset.toFixed(2) : null,
      InclinationTolerance: runData.InclinationTolerance?.toFixed(2) || '0.01',
      AzimuthLongCollarTolerance: runData.AzimuthLongCollarTolerance?.toFixed(2) || '0.01',
      // Keep existing user-entered values for Comments and IsPending
      Comments: existingComments || runData.Comments || '',
      IsPending: existingIsPending ?? runData.IsPending ?? false,
      ShowEnd: runData.ShowEnd ?? false
    });

    // Set EndDepth separately after ShowEnd to avoid event listener issues
    if (runData.ShowEnd) {
      this._runService.addOrEditRunForm.controls['EndDepth'].setValue('End');
      this._runService.addOrEditRunForm.controls['EndDepth'].disable();
    } else {
      this._runService.addOrEditRunForm.controls['EndDepth'].enable();
      this._runService.addOrEditRunForm.controls['EndDepth'].setValue(convertDepth(runData.EndDepth));
    }
  }

  onQueryInsiteCancel() {
    this.isSelectInsiteDirectionalRunVisible = false;
  }

  onQueryInsiteBrowse() {
    console.log('Browse server clicked');
  }
}
