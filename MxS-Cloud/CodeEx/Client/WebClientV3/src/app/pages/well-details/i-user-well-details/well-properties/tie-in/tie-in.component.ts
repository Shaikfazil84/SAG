import { CommonModule } from '@angular/common';
import { Component, OnInit, effect, signal, computed, HostListener, OnDestroy } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { UnitsHandlingService } from 'src/app/services/units-handling.service';
import { UnitLabelPipe } from 'src/app/pipes/unit-label.pipe';
import { Subject, takeUntil } from 'rxjs';

@Component({
  selector: 'app-tie-in',
  standalone: true,
  imports: [CommonModule, NzFormModule, NzInputModule, FormsModule, UnitLabelPipe],
  templateUrl: './tie-in.component.html',
  styleUrl: './tie-in.component.less'
})

export class TieInComponent implements OnInit, OnDestroy {
  // Unit system signal and computed unit label
  unitSystemSignal = signal<number>(0);
  unitLabel = computed(() => this.unitSystemSignal() === 1 ? 'm' : 'ft');

  MeasuredDepth: string = '';
  Inclination: string = '';
  Azimuth: string = '';
  TVD: string = '';
  NSDeparture: string = '';
  EWDeparture: string = '';

  private destroy$ = new Subject<void>();
  private isInitialLoad = true;

  constructor(
    public _internalUserCommonService: InternalUserCommonService,
    private _unitsHandlingService: UnitsHandlingService
  ) {
    this._internalUserCommonService.isSurveyUpdated
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => {
        this.loadInitialData();
      });

    // Subscribe to unit system changes from service
    this._internalUserCommonService.unitSystemChanged
      .pipe(takeUntil(this.destroy$))
      .subscribe((newUnitSystem) => {
        this.unitSystemSignal.set(newUnitSystem);
      });

    // Effect for unit system changes - triggers when signal changes
    effect(() => {
      this.unitSystemSignal();
      if (!this.isInitialLoad) {
        this.refreshValuesOnUnitSystemChange();
      }
      this.isInitialLoad = false;
    });
  }

  ngOnInit(): void {
    // Load initial data in ngOnInit to ensure well data is available
    this.loadInitialData();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }


  loadInitialData() {
    const well = this._internalUserCommonService.selectedWellDataForInternalUser;
    
    // Update unit system signal FIRST before loading values
    this.unitSystemSignal.set(well.UnitSystem);

    // Load tie-in values for display - this will handle conversion and formatting
    this.loadTieInValuesForDisplay();
  }
  private formatValue(value: any): string {
    if (value === undefined || value === null) return '';
    const numValue = typeof value === 'string' ? parseFloat(value) : value;
    return !isNaN(numValue) ? numValue.toFixed(2) : '';
  }

  convertToDecimal(field: 'MeasuredDepth' | 'Inclination' | 'Azimuth' | 'TVD' | 'NSDeparture' | 'EWDeparture', value: string | number): void {
    if (value !== undefined && value !== null) {
      const roundedValue = parseFloat(Number(value).toFixed(2));
      this[field] = roundedValue.toFixed(2);
      this._internalUserCommonService.selectedWellDataForInternalUser[field] = roundedValue;
    }
  }

  // Load tie-in values for display based on current unit system
  loadTieInValuesForDisplay(): void {
    if (!this._internalUserCommonService.selectedWellDataForInternalUser) return;

    const wellData = this._internalUserCommonService.selectedWellDataForInternalUser;

    if (this.isMetricSystem()) {
      // Convert from feet (storage) to meters (display) for depth/distance fields
      if (wellData.MeasuredDepth != null) {
        this._unitsHandlingService.getVariableInfo(wellData.MeasuredDepth, 'MeasuredDepth', 'English', 'Metric').subscribe(convertedValue => {
          this.MeasuredDepth = this.formatValueForDisplay(convertedValue) || '';
        });
      }

      if (wellData.TVD != null) {
        this._unitsHandlingService.getVariableInfo(wellData.TVD, 'TVD', 'English', 'Metric').subscribe(convertedValue => {
          this.TVD = this.formatValueForDisplay(convertedValue) || '';
        });
      }

      if (wellData.NSDeparture != null) {
        this._unitsHandlingService.getVariableInfo(wellData.NSDeparture, 'NSDeparture', 'English', 'Metric').subscribe(convertedValue => {
          this.NSDeparture = this.formatValueForDisplay(convertedValue) || '';
        });
      }

      if (wellData.EWDeparture != null) {
        this._unitsHandlingService.getVariableInfo(wellData.EWDeparture, 'EWDeparture', 'English', 'Metric').subscribe(convertedValue => {
          this.EWDeparture = this.formatValueForDisplay(convertedValue) || '';
        });
      }
    } else {
      // Display in feet (no conversion needed) for depth/distance fields
      this.MeasuredDepth = this.formatValueForDisplay(wellData.MeasuredDepth);
      this.TVD = this.formatValueForDisplay(wellData.TVD);
      this.NSDeparture = this.formatValueForDisplay(wellData.NSDeparture);
      this.EWDeparture = this.formatValueForDisplay(wellData.EWDeparture);
    }

    // Angles don't need unit conversion - always display as-is with 2 decimals
    this.Inclination = this.formatAngleForDisplay(wellData.Inclination);
    this.Azimuth = this.formatAngleForDisplay(wellData.Azimuth);
  }

  // Format angles (Inclination, Azimuth) with 2 decimal places
  formatAngleForDisplay(value: any): string {
    if (value == null || value === '' || value === undefined) {
      return '';
    }
    const numValue = typeof value === 'string' ? parseFloat(value) : Number(value);
    if (isNaN(numValue)) {
      return '';
    }
    return numValue.toFixed(2);
  }

  // Method to refresh values when unit system changes
  refreshValuesOnUnitSystemChange(): void {
    this.loadTieInValuesForDisplay();
  }

  // Format value for display based on unit system
  // Format value for display based on unit system
  formatValueForDisplay(value: any): string {
    if (value == null || value === '' || value === undefined) {
      return '';
    }
    const numValue = typeof value === 'string' ? parseFloat(value) : Number(value);
    if (isNaN(numValue)) {
      return '';
    }

    if (this.isMetricSystem()) {
      return numValue.toFixed(3);
    } else {
      return numValue.toFixed(2);
    }
  }

  convertInputToFeetForStorage(value: string, propertyName: string): void {
    const numValue = parseFloat(value);
    if (isNaN(numValue)) return;

    if (this.isMetricSystem()) {
      // Convert from meters (input) to feet (storage)
      this._unitsHandlingService.getVariableInfo(numValue, propertyName, 'Metric', 'English').subscribe(convertedValue => {
        this._internalUserCommonService.selectedWellDataForInternalUser[propertyName] = convertedValue;
      });
    } else {
      // Store directly in feet (no conversion needed)
      this._internalUserCommonService.selectedWellDataForInternalUser[propertyName] = numValue;
    }
  }

  // Check if current unit system is metric
  isMetricSystem(): boolean {
    return this.unitSystemSignal() === 1;
  }

  // Blur handlers for depth/distance fields
  onMeasuredDepthInput(): void {
    // Update service data immediately as user types for real-time header updates
    const parsed = parseFloat(this.MeasuredDepth.toString());
    if (!isNaN(parsed)) {
      this.convertInputToFeetForStorage(this.MeasuredDepth.toString(), 'MeasuredDepth');
      this._internalUserCommonService.measuredDepthChanged.next();
    }
  }

  onMeasuredDepthBlur(): void {
    const parsed = parseFloat(this.MeasuredDepth.toString());
    if (!isNaN(parsed)) {
      this.convertInputToFeetForStorage(this.MeasuredDepth.toString(), 'MeasuredDepth');
      const decimals = this.isMetricSystem() ? 3 : 2;
      this.MeasuredDepth = parsed.toFixed(decimals);
    }
  }

  onTVDBlur(): void {
    const parsed = parseFloat(this.TVD.toString());
    if (!isNaN(parsed)) {
      this.convertInputToFeetForStorage(this.TVD.toString(), 'TVD');
      const decimals = this.isMetricSystem() ? 3 : 2;
      this.TVD = parsed.toFixed(decimals);
    }
  }

  onNSDepartureBlur(): void {
    const parsed = parseFloat(this.NSDeparture.toString());
    if (!isNaN(parsed)) {
      this.convertInputToFeetForStorage(this.NSDeparture.toString(), 'NSDeparture');
      const decimals = this.isMetricSystem() ? 3 : 2;
      this.NSDeparture = parsed.toFixed(decimals);
    }
  }

  onEWDepartureBlur(): void {
    const parsed = parseFloat(this.EWDeparture.toString());
    if (!isNaN(parsed)) {
      this.convertInputToFeetForStorage(this.EWDeparture.toString(), 'EWDeparture');
      const decimals = this.isMetricSystem() ? 3 : 2;
      this.EWDeparture = parsed.toFixed(decimals);
    }
  }

  // Blur handlers for angle fields (always 2 decimals)
  onInclinationBlur(): void {
    const parsed = parseFloat(this.Inclination.toString());
    if (!isNaN(parsed)) {
      this._internalUserCommonService.selectedWellDataForInternalUser.Inclination = parsed;
      this.Inclination = parsed.toFixed(2);
    }
  }

  onAzimuthBlur(): void {
    const parsed = parseFloat(this.Azimuth.toString());
    if (!isNaN(parsed)) {
      this._internalUserCommonService.selectedWellDataForInternalUser.Azimuth = parsed;
      this.Azimuth = parsed.toFixed(2);
    }
  }
  // ================== CONTEXT MENU LOGIC ==================
  contextMenuVisible = false;
  contextMenuPosition = { x: 0, y: 0 };
  currentInput: HTMLInputElement | null = null;

  @HostListener('document:click')
  hideMenu() {
    this.contextMenuVisible = false;
  }

  onRightClick(event: MouseEvent) {
    event.preventDefault();
    const input = (event.target as HTMLElement).closest('input') as HTMLInputElement | null;
    if (!input) return;
    this.currentInput = input;
    this.contextMenuPosition = { x: event.clientX, y: event.clientY };
    this.contextMenuVisible = true;
  }

  cutText() {
    if (!this.currentInput) return;
    navigator.clipboard.writeText(this.currentInput.value);
    this.currentInput.value = '';
    this.currentInput.dispatchEvent(new Event('input'));
    this.contextMenuVisible = false;
  }

  copyText() {
    if (!this.currentInput) return;
    navigator.clipboard.writeText(this.currentInput.value);
    this.contextMenuVisible = false;
  }

  async pasteText() {
    if (!this.currentInput) return;
    this.currentInput.value = await navigator.clipboard.readText();
    this.currentInput.dispatchEvent(new Event('input'));
    this.contextMenuVisible = false;
  }

}
