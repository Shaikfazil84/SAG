import { CommonModule } from '@angular/common';
import { Component, OnInit, OnDestroy } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { NzModalService } from 'ng-zorro-antd/modal';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { Subject, takeUntil } from 'rxjs';

@Component({
  selector: 'app-gravitational-reference',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NzFormModule,
    NzInputModule,
    NzButtonModule,
    NzInputNumberModule
  ],
  templateUrl: './gravitational-reference.component.html',
  styleUrl: './gravitational-reference.component.less'
})
export class GravitationalReferenceComponent implements OnInit, OnDestroy {
  
  private destroy$ = new Subject<void>();
  private lastWellId: string | null = null;
  
  public gTotal: number = 0.0;
  public isUserInput: boolean = false;
  
  // Validation range for GTotal
  private readonly MIN_GTOTAL = 0.995;
  private readonly MAX_GTOTAL = 1.005;

  constructor(
    public _internalUserCommonService: InternalUserCommonService,
    private _notificationService: NzNotificationService,
    private _modalService: NzModalService
  ) {}

  ngOnInit(): void {
    this.loadGTotalValue();
    
    this._internalUserCommonService.isSurveyUpdated
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => {
        this.loadGTotalValue();
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  /**
   * Load GTotal value from the selected well data
   */
  private loadGTotalValue(): void {
    const wellData = this._internalUserCommonService.selectedWellDataForInternalUser;
    if (wellData) {
      // Load GTotal value from well data (defaults to 1.0 in Well model)
      // Round to 4 decimal places for display
      this.gTotal = Number(wellData.GTotal.toFixed(4));
      
      // Assume user input if value is not default 1.0
      this.isUserInput = wellData.GTotal !== 1.0;
    }
  }

  /**
   * Check if the well is locked
   */
  public isWellLocked(): boolean {
    return this._internalUserCommonService.isWellPropertiesLocked();
  }

  /**
   * Handle GTotal input change
   */
  public onGTotalChange(value: number): void {
    this.isUserInput = true;
    // Round to 4 decimal places
    this.gTotal = Number(value.toFixed(4));
    
    // Update the well data
    if (this._internalUserCommonService.selectedWellDataForInternalUser) {
      this._internalUserCommonService.selectedWellDataForInternalUser.GTotal = this.gTotal;
      
      // Validate range before updating solutions
      if (this.gTotal < this.MIN_GTOTAL || this.gTotal > this.MAX_GTOTAL) {
        // Don't update solutions if out of range
        this._internalUserCommonService.updateEditedWellStatus();
        return;
      }
      
      // If user input, update all solution TheoreticGravity values
      if (this.isUserInput) {
        this.notifySolutionModel();
      }
      
      this._internalUserCommonService.updateEditedWellStatus();
    }
  }

  /**
   * Update TheoreticGravity in all solutions across all runs
   * This matches the WPF NotifySolutionModel() method
   */
  private notifySolutionModel(): void {
    const wellData = this._internalUserCommonService.selectedWellDataForInternalUser;
    if (!wellData || !wellData.Runs) {
      return;
    }

    // Update TheoreticGravity in all solutions
    wellData.Runs.forEach(run => {
      if (run.Solutions && run.Solutions.length > 0) {
        run.Solutions.forEach(solution => {
          if (solution) {
            solution.TheoreticGravity = this.gTotal;
          }
        });
      }
    });

    // Trigger updates to refresh all affected UI components
    this._internalUserCommonService.isUncertaintySectionUpdated.emit(true);
    //this._internalUserCommonService.isSurveyUpdated.emit(true);
    this._internalUserCommonService.isSolutionUpdated.emit(true);

    // Reset IsUserInput flag after updating solutions
    this.isUserInput = false;
  }

  /**
   * Validate GTotal value
   */
  public isGTotalValid(): boolean {
    return this.gTotal >= this.MIN_GTOTAL && this.gTotal <= this.MAX_GTOTAL;
  }

  /**
   * Get validation status for GTotal
   */
  public getGTotalValidationStatus(): 'error' | 'warning' | '' {
    if (this.gTotal === 0 || this.gTotal === null || this.gTotal === undefined) {
      return '';
    }
    
    if (!this.isGTotalValid()) {
      return 'warning';
    }
    
    return '';
  }

  /**
   * Calculate gravity values using client-side formula
   */
  public calculateGravityValues(): void {
    const wellData = this._internalUserCommonService.selectedWellDataForInternalUser;
    
    if (!wellData) {
      this._notificationService.warning('Warning', 'No well data available');
      return;
    }

    const latitude = wellData.Latitude;

    // Check if latitude is available
    if (latitude === undefined || latitude === null) {
      this._notificationService.warning(
        'Missing Location Data',
        'Latitude is required to calculate gravity values. Please update the Location section first.'
      );
      return;
    }

    // Confirm if latitude is 0
    if (latitude === 0) {
      this._modalService.confirm({
        nzTitle: 'Invalid Latitude',
        nzContent: 'The latitude is set to 0. Are you sure you want to proceed with calculating gravity values?',
        nzOkText: 'Yes, proceed',
        nzCancelText: 'Cancel',
        nzOnOk: () => {
          this.performGravityCalculation(latitude);
        },
        nzOnCancel: () => {
          // User cancelled, do nothing
        }
      });
      return;
    }

    // If latitude is valid, proceed with calculation
    this.performGravityCalculation(latitude);
  }

  /**
   * Perform the actual gravity calculation
   */
  private performGravityCalculation(latitude: number): void {
    const wellData = this._internalUserCommonService.selectedWellDataForInternalUser;
    if (!wellData) {
      return;
    }

    // Calculate GTotal using the formula from WPF code
    // GTotal = (9.780327 * (1 + 0.0053024 * sin²(lat) - 0.0000058 * sin²(2*lat))) / 9.80665
    const latRadians = latitude * Math.PI / 180;
    const sinLat = Math.sin(latRadians);
    const sin2Lat = Math.sin(2 * latRadians);
    
    const calculatedValue = (9.780327 * (1 + 0.0053024 * sinLat * sinLat - 0.0000058 * sin2Lat * sin2Lat)) / 9.80665;
    
    // Round to 4 decimal places
    this.gTotal = Number(calculatedValue.toFixed(4));
    this.isUserInput = true;
    
    // Update well data
    wellData.GTotal = this.gTotal;
    
    // Validate range
    if (this.gTotal < this.MIN_GTOTAL || this.gTotal > this.MAX_GTOTAL) {
      this._notificationService.warning(
        'Warning',
        `Calculated GTotal (${this.gTotal.toFixed(4)}) is outside the valid range (${this.MIN_GTOTAL} - ${this.MAX_GTOTAL}). Solutions will not be updated.`
      );
      this._internalUserCommonService.updateEditedWellStatus();
      return;
    }
    
    // Update all solution TheoreticGravity values
    this.notifySolutionModel();
    
    this._internalUserCommonService.updateEditedWellStatus();
    
    this._notificationService.success(
      'Success',
      `Gravity values calculated successfully. GTotal: ${this.gTotal.toFixed(4)} g`
    );
  }

  /**
   * Format GTotal for display
   */
  public formatGTotal = (value: number): string => {
    if (value === null || value === undefined || value === 0) {
      return '0.0000';
    }
    return value.toFixed(4);
  }

  /**
   * Parse GTotal from user input
   */
  public parseGTotal = (value: string): string => {
    return value.replace(/[^\d.]/g, '');
  }

  /**
   * Get tooltip text for GTotal field
   */
  public getGTotalTooltip(): string {
    return `Value should be between ${this.MIN_GTOTAL} and ${this.MAX_GTOTAL}`;
  }
}
