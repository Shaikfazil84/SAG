import { CommonModule } from '@angular/common';
import { Component, OnDestroy, signal, computed, effect } from '@angular/core';
import { NzCollapseModule } from 'ng-zorro-antd/collapse';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import { InsiteConnectionInfoComponent } from './insite-connection-info/insite-connection-info.component';
import { ThirdPartyUsersTemplateComponent } from './third-party-users-template/third-party-users-template.component';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { UnitsHandlingService } from 'src/app/services/units-handling.service';
import { MxSASAModeEnum } from 'src/app/enums/MxSASAModeEnum';
import { AsaComponent } from "./asa/asa.component";
import { PositionAndDCComponent } from './position-and-dc/position-and-dc.component';
import { WellInfoComponent } from './well-info/well-info.component';
import { LocationComponent } from "./location/location.component";
import { GridCoordinateSystemComponent } from './grid-coordinate-system/grid-coordinate-system.component';
import { MagneticReferenceComponent } from './magnetic-reference/magnetic-reference.component';
import { GravitationalReferenceComponent } from './gravitational-reference/gravitational-reference.component';
import { TieInComponent } from './tie-in/tie-in.component';
import { QcLimitsComponent } from './qc-limits/qc-limits.component';
import { CustomerReportComponent } from "./customer-report/customer-report.component";
import { CommentsComponent } from "./comments/comments.component";

@Component({
  selector: 'app-well-properties',
  standalone: true,
  imports: [CommonModule, NzCollapseModule, InsiteConnectionInfoComponent, ThirdPartyUsersTemplateComponent, AsaComponent, PositionAndDCComponent, WellInfoComponent,
    LocationComponent, GridCoordinateSystemComponent, MagneticReferenceComponent, GravitationalReferenceComponent, TieInComponent, QcLimitsComponent, CustomerReportComponent, CommentsComponent],
  templateUrl: './well-properties.component.html',
  styleUrl: './well-properties.component.less'
})

export class WellPropertiesComponent implements OnDestroy {

  public asaModeEnum = MxSASAModeEnum;
  public formattedMeasuredDepth = signal<string>('N/A');
  
  // Signal to track unit system changes
  private unitSystemSignal = signal<number>(0);
  
  private destroy$ = new Subject<void>();

  // Computed signal that reads from the signal
  public unitLabel = computed(() => {
    return this.unitSystemSignal() === 1 ? 'm' : 'ft';
  });
  
  constructor(
    public _internalUserCommonService : InternalUserCommonService,
    private _unitsHandlingService: UnitsHandlingService
  ){
    // Update the signal when unit system changes
    this._internalUserCommonService.unitSystemChanged
      .pipe(takeUntil(this.destroy$))
      .subscribe((newUnitSystem: number) => {
        this.unitSystemSignal.set(newUnitSystem);
        this.updateFormattedMeasuredDepth();
      });

    // Update when measured depth changes (from tie-in input)
    this._internalUserCommonService.measuredDepthChanged
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => {
        this.updateFormattedMeasuredDepth();
      });

    // Update when well data refreshes (well switch, save, etc.)
    // Component is kept alive by DynamicTabsDirective, so constructor doesn't rerun on well switch
    this._internalUserCommonService.isSurveyUpdated
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => {
        this.unitSystemSignal.set(this._internalUserCommonService.selectedWellDataForInternalUser?.UnitSystem || 0);
        this.updateFormattedMeasuredDepth();
      });

    // Initialize the signal with current unit system
    this.unitSystemSignal.set(this._internalUserCommonService.selectedWellDataForInternalUser?.UnitSystem || 0);

    // Initial update
    this.updateFormattedMeasuredDepth();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  updateFormattedMeasuredDepth(): void {
    const measuredDepth = this._internalUserCommonService?.selectedWellDataForInternalUser?.MeasuredDepth;
    
    if (typeof measuredDepth !== 'number' || isNaN(measuredDepth)) {
      this.formattedMeasuredDepth.set('N/A');
      return;
    }

    if (this.isMetricSystem()) {
      // Convert from feet to meters
      this._unitsHandlingService.getVariableInfo(measuredDepth, 'MeasuredDepth', 'English', 'Metric').subscribe(convertedValue => {
        const decimals = 3;
        this.formattedMeasuredDepth.set(convertedValue.toFixed(decimals));
      });
    } else {
      // Display in feet
      const decimals = 2;
      this.formattedMeasuredDepth.set(measuredDepth.toFixed(decimals));
    }
  }

  isMetricSystem(): boolean {
    return this._internalUserCommonService.selectedWellDataForInternalUser?.UnitSystem === 1;
  }

  getFormattedMeasuredDepth(): string {
    return this.formattedMeasuredDepth();
  }
  
}
