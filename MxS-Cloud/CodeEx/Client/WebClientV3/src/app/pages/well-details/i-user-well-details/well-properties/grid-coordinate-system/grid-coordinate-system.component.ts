import { CommonModule } from '@angular/common';
import { Component, OnInit, OnDestroy, signal, computed, effect } from '@angular/core';
import { Subject, takeUntil } from 'rxjs';
import { FormsModule } from '@angular/forms';
import { BrowserModule } from '@angular/platform-browser';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzCollapseModule } from 'ng-zorro-antd/collapse';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { MxSGeodeticScaleFactorEnum } from 'src/app/enums/MxSGeodeticScaleFactorEnum';
import { EnumKeyValueListPipe } from 'src/app/pipes/enum-key-value.pipe';
import { UnitLabelPipe } from 'src/app/pipes/unit-label.pipe';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { UnitsHandlingService } from 'src/app/services/units-handling.service';

@Component({
  selector: 'app-grid-coordinate-system',
  standalone: true,
  imports: [CommonModule, NzFormModule, NzSelectModule, NzInputModule, NzCollapseModule, NzCheckboxModule, EnumKeyValueListPipe, FormsModule, UnitLabelPipe],
  templateUrl: './grid-coordinate-system.component.html',
  styleUrl: './grid-coordinate-system.component.less'
})
export class GridCoordinateSystemComponent implements OnInit, OnDestroy {

  public longitude: any = '0° 0\' 0.0000" E';
  public latitude: any = '0° 0\' 0.0000" N';
  public median: any = 0;
  public medians: any = 0;
  public group: any[] = [];
  public country: any[] = [];
  public zone: any[] = [];
  public selectedZone: string = '';
  public hemisphere: string = '';

  public description: string = '';
  public source: string = '';
  public projection: string = '';
  public datum: string = '';
  public ellipsoid: string = '';
  public centralMeridian: any;
  public falseEasting: string = '';
  public falseNorthing: string = '';
  public scaleReduction: any;
  public equatorialRadius: string = '';
  public polarRadius: string = '';
  public inverseFlattening: any;
  public eccentricitySquared: any;
  public geodeticScaleFactorDisplay: string = '';

  private unitSystemSignal = signal<number>(0);
  public unitLabel = computed(() => this.unitSystemSignal() === 1 ? 'm' : 'ft');
  
  private destroy$ = new Subject<void>();
  private lastZoneDataId: string | null = null;
  private lastWellId: string | null = null;
  
  // Computed properties for formatted display values
  public get inverseFlatteningDisplay(): string {
    if (this.inverseFlattening === null || this.inverseFlattening === undefined) return '';
    const numValue = typeof this.inverseFlattening === 'string' ? parseFloat(this.inverseFlattening) : this.inverseFlattening;
    return isNaN(numValue) ? '' : numValue.toFixed(2);
  }

  public get eccentricitySquaredDisplay(): string {
    if (this.eccentricitySquared === null || this.eccentricitySquared === undefined) return '';
    const numValue = typeof this.eccentricitySquared === 'string' ? parseFloat(this.eccentricitySquared) : this.eccentricitySquared;
    return isNaN(numValue) ? '' : numValue.toFixed(8);
  }

  public get scaleReductionDisplay(): string {
    if (this.scaleReduction === null || this.scaleReduction === undefined) return '';
    const numValue = typeof this.scaleReduction === 'string' ? parseFloat(this.scaleReduction) : this.scaleReduction;
    return isNaN(numValue) ? '' : numValue.toFixed(8);
  }

  public get centralMeridianDisplay(): string {
    // Use median as the source value for Central Meridian display
    if (this.median === null || this.median === undefined) return '';
    const numValue = typeof this.median === 'string' ? parseFloat(this.median) : this.median;
    return isNaN(numValue) ? '' : numValue.toFixed(2);
  }
  public get centralMeridianDisplays(): string {
    // Use median as the source value for Central Meridian display
    if (this.median === null || this.median === undefined) return '';
    const numValue = typeof this.median === 'string' ? parseFloat(this.median) : this.median;
    return isNaN(numValue) ? '' : numValue.toFixed(3);
  }
  public get equatorialRadiusDisplay(): string {
    if (this.equatorialRadius === null || this.equatorialRadius === undefined) return '';
    const numValue = typeof this.equatorialRadius === 'string' ? parseFloat(this.equatorialRadius) : this.equatorialRadius;
    return isNaN(numValue) ? '' : numValue.toFixed(2);
  }

  public get polarRadiusDisplay(): string {
    if (this.polarRadius === null || this.polarRadius === undefined) return '';
    const numValue = typeof this.polarRadius === 'string' ? parseFloat(this.polarRadius) : this.polarRadius;
    return isNaN(numValue) ? '' : numValue.toFixed(2);
  }

  public geodeticScaleFactorEnum = MxSGeodeticScaleFactorEnum
  constructor(public _internalUserCommonService: InternalUserCommonService, private _unitsHandlingService: UnitsHandlingService) {
    // Subscribe to unit system changes from service
    this._internalUserCommonService.unitSystemChanged
      .pipe(takeUntil(this.destroy$))
      .subscribe((newUnitSystem) => {
        this.unitSystemSignal.set(newUnitSystem);
        // Reload grid values when unit system changes
        this.loadGridValuesForDisplay();
      });
  }

  ngOnInit(): void {
    const currentWell = this._internalUserCommonService.selectedWellDataForInternalUser;
    
    // Initialize unit system signal FIRST to ensure correct label display
    if (currentWell) {
      this.unitSystemSignal.set(currentWell.UnitSystem);
    }
    
    // Load initial grid data
    this.groupOrRegion();
    this.centralMedian();
    this.coordSysHemisphere();
    this.coordSysCountry();
    this.coordSysZone();
    this.gridCoordSysDetails();
    
    if (currentWell?.ProjectionGridSystem && !currentWell.zoneData) {
      this._internalUserCommonService.fetchZoneDataForWell(currentWell);
    }
    
    this._internalUserCommonService.zoneDataLoaded
      .pipe(takeUntil(this.destroy$))
      .subscribe((wellId: string) => {
        if (wellId === this._internalUserCommonService.selectedWellDataForInternalUser?.Id) {
          this.refreshGroupCountryZoneData();
        }
      });
    
    this._internalUserCommonService.isSurveyUpdated
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => {
        this.clearAllGridData();
        this.refreshGroupCountryZoneData();
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
  
  private refreshGroupCountryZoneData(): void {
    this.groupOrRegion();
    this.centralMedian();
    this.coordSysHemisphere();
    this.coordSysCountry();
    this.coordSysZone();
    this.gridCoordSysDetails();
  }
  
  private clearAllGridData(): void {
    this.description = '';
    this.source = '';
    this.projection = '';
    this.datum = '';
    this.ellipsoid = '';
    this.centralMeridian = null;
    this.falseEasting = '';
    this.falseNorthing = '';
    this.scaleReduction = null;
    this.equatorialRadius = '';
    this.polarRadius = '';
    this.inverseFlattening = null;
    this.eccentricitySquared = null;
    this.geodeticScaleFactorDisplay = '';
    this.longitude = '0° 0\' 0.0000" E';
    this.latitude = '0° 0\' 0.0000" N';
    this.median = 0;
    this.medians = 0;
    this.group = ['Undefined'];
    this.country = [];
    this.zone = [];
    this.selectedZone = '';
    this.hemisphere = '';
  }

  loadGridValuesForDisplay(): void {
    const currentWell = this._internalUserCommonService.selectedWellDataForInternalUser;
    if (!currentWell?.zoneData) return;

    const zoneData = currentWell.zoneData;

    if (this.isMetricSystem()) {
      if (zoneData.FalseEasting != null) {
        const numValue = parseFloat(zoneData.FalseEasting.toString());
        if (!isNaN(numValue)) {
          this._unitsHandlingService.getVariableInfo(numValue, 'FalseEasting', 'English', 'Metric').subscribe(convertedValue => {
            this.falseEasting = this.formatValueForDisplay(convertedValue) || '';
          });
        }
      }

      if (zoneData.FalseNorthing != null) {
        const numValue = parseFloat(zoneData.FalseNorthing.toString());
        if (!isNaN(numValue)) {
          this._unitsHandlingService.getVariableInfo(numValue, 'FalseNorthing', 'English', 'Metric').subscribe(convertedValue => {
            this.falseNorthing = this.formatValueForDisplay(convertedValue) || '';
          });
        }
      }

      if (zoneData.EquatorialRadius != null) {
        const numValue = parseFloat(zoneData.EquatorialRadius.toString());
        if (!isNaN(numValue)) {
          this._unitsHandlingService.getVariableInfo(numValue, 'EquatorialRadius', 'English', 'Metric').subscribe(convertedValue => {
            this.equatorialRadius = this.formatValueForDisplay(convertedValue) || '';
          });
        }
      }

      if (zoneData.PolarRadius != null) {
        const numValue = parseFloat(zoneData.PolarRadius.toString());
        if (!isNaN(numValue)) {
          this._unitsHandlingService.getVariableInfo(numValue, 'PolarRadius', 'English', 'Metric').subscribe(convertedValue => {
            this.polarRadius = this.formatValueForDisplay(convertedValue) || '';
          });
        }
      }
    } else {
      this.falseEasting = this.formatValueForDisplay(parseFloat(zoneData.FalseEasting?.toString() || '0'));
      this.falseNorthing = this.formatValueForDisplay(parseFloat(zoneData.FalseNorthing?.toString() || '0'));
      this.equatorialRadius = this.formatValueForDisplay(parseFloat(zoneData.EquatorialRadius?.toString() || '0'));
      this.polarRadius = this.formatValueForDisplay(parseFloat(zoneData.PolarRadius?.toString() || '0'));
    }

    this.loadGeodeticScaleFactorDisplay();
  }

  refreshValuesOnUnitSystemChange(): void {
    this.loadGridValuesForDisplay();
  }

  // Load and format the Geodetic Scale Factor value for display
  loadGeodeticScaleFactorDisplay(): void {
    const currentWell = this._internalUserCommonService.selectedWellDataForInternalUser;
    
    // If not overriding and zone data has ScaleReduction, use it
    if (currentWell && !currentWell.OverrideGeodeticScaleFactor && currentWell.zoneData?.ScaleReduction != null) {
      currentWell.GeodeticScaleFactorValue = currentWell.zoneData.ScaleReduction;
    }
    
    const value = currentWell?.GeodeticScaleFactorValue;
    if (value != null && !isNaN(value)) {
      this.geodeticScaleFactorDisplay = value.toFixed(8);
    } else {
      this.geodeticScaleFactorDisplay = '0.00000000';
    }
  }

  formatValueForDisplay(value: number | null | undefined): string {
    if (value === null || value === undefined) {
      return '';
    }

    return value.toFixed(2);
  }

  isMetricSystem(): boolean {
    return this.unitSystemSignal() === 1;
  }

  convertInputToFeetForStorage(value: string, propertyName: string): void {
    const numValue = parseFloat(value);
    if (isNaN(numValue)) return;

    const currentWell = this._internalUserCommonService.selectedWellDataForInternalUser;
    if (!currentWell?.zoneData) return;

    if (this.isMetricSystem()) {
      this._unitsHandlingService.getVariableInfo(numValue, propertyName, 'Metric', 'English').subscribe(convertedValue => {
        // Store the converted value back to zone data
        switch (propertyName) {
          case 'FalseEasting':
            currentWell.zoneData.FalseEasting = convertedValue;
            break;
          case 'FalseNorthing':
            currentWell.zoneData.FalseNorthing = convertedValue;
            break;
          case 'EquatorialRadius':
            currentWell.zoneData.EquatorialRadius = convertedValue;
            break;
          case 'PolarRadius':
            currentWell.zoneData.PolarRadius = convertedValue;
            break;
        }
      });
    } else {
      switch (propertyName) {
        case 'FalseEasting':
          currentWell.zoneData.FalseEasting = numValue;
          break;
        case 'FalseNorthing':
          currentWell.zoneData.FalseNorthing = numValue;
          break;
        case 'EquatorialRadius':
          currentWell.zoneData.EquatorialRadius = numValue;
          break;
        case 'PolarRadius':
          currentWell.zoneData.PolarRadius = numValue;
          break;
      }
    }
  }

  onFalseEastingBlur(): void {
    const parsed = parseFloat(this.falseEasting);
    if (!isNaN(parsed)) {
      this.convertInputToFeetForStorage(this.falseEasting, 'FalseEasting');
      this.falseEasting = parsed.toFixed(2);
    }
  }

  onFalseNorthingBlur(): void {
    const parsed = parseFloat(this.falseNorthing);
    if (!isNaN(parsed)) {
      this.convertInputToFeetForStorage(this.falseNorthing, 'FalseNorthing');
      this.falseNorthing = parsed.toFixed(2);
    }
  }

  onGeodeticScaleFactorBlur(): void {
    const parsed = parseFloat(this.geodeticScaleFactorDisplay);
    if (!isNaN(parsed)) {
      this._internalUserCommonService.selectedWellDataForInternalUser.GeodeticScaleFactorValue = parsed;
      this.geodeticScaleFactorDisplay = parsed.toFixed(8);
      this._internalUserCommonService.updateEditedWellStatus();
    }
  }

  onEquatorialRadiusBlur(): void {
    const parsed = parseFloat(this.equatorialRadius);
    if (!isNaN(parsed)) {
      this.convertInputToFeetForStorage(this.equatorialRadius, 'EquatorialRadius');
      this.equatorialRadius = parsed.toFixed(2);
    }
  }

  onPolarRadiusBlur(): void {
    const parsed = parseFloat(this.polarRadius);
    if (!isNaN(parsed)) {
      this.convertInputToFeetForStorage(this.polarRadius, 'PolarRadius');
      this.polarRadius = parsed.toFixed(2);
    }
  }

  groupOrRegion(): void {
    const currentWell = this._internalUserCommonService.selectedWellDataForInternalUser;
    if (currentWell?.coordSysGroup && currentWell.coordSysGroup.length > 0) {
      this.group = [...currentWell.coordSysGroup];
    } else {
      this.group = ['Undefined'];
    }
  }

  centralMedian(): void {
    const currentWell = this._internalUserCommonService.selectedWellDataForInternalUser;
    this.median = currentWell?.zoneData?.CentralMeridian || 0;
  }

  coordSysHemisphere(): void {
    const currentWell = this._internalUserCommonService.selectedWellDataForInternalUser;
    const zoneData = currentWell?.zoneData;
    if (zoneData?.CurrentHemisphere?.Key) {
      this.hemisphere = zoneData.CurrentHemisphere.Key;
    } else if (zoneData?.Hemisphere) {
      this.hemisphere = zoneData.Hemisphere;
    } else {
      // Try to derive from zone ID (e.g., UTM-31S → Southern)
      const gridSys = currentWell?.ProjectionGridSystem as string;
      if (gridSys) {
        const utmMatch = gridSys.match(/^UTM-\d+([NS])$/i);
        if (utmMatch) {
          this.hemisphere = utmMatch[1].toUpperCase() === 'S' ? 'Southern' : 'Northern';
        } else {
          this.hemisphere = '';
        }
      } else {
        this.hemisphere = '';
      }
    }
  }

  coordSysCountry(){
    const currentWell = this._internalUserCommonService.selectedWellDataForInternalUser;
    if (currentWell?.coordSysCountry && currentWell.coordSysCountry.length > 0) {
      this.country = [...currentWell.coordSysCountry];
    } else {
      this.country = [];
    }
  }

  coordSysZone(): void {
    const currentWell = this._internalUserCommonService.selectedWellDataForInternalUser;
    if (currentWell?.coordSysZone && currentWell.coordSysZone.length > 0) {
      this.zone = [...currentWell.coordSysZone];
      this.selectedZone = this.zone[0] || '';
    } else {
      this.zone = [];
      this.selectedZone = '';
    }
  }

  gridCoordSysDetails() {
    const currentWell = this._internalUserCommonService.selectedWellDataForInternalUser;
    const zoneData = currentWell?.zoneData;
    
    this.description = zoneData?.Description || '';
    this.source = zoneData?.Source || '';
    this.projection = zoneData?.Projection || '';
    this.datum = zoneData?.Datum || '';
    this.ellipsoid = zoneData?.Ellipsoid || '';
    this.median = zoneData?.CentralMeridian || '0.00';
    this.medians = zoneData?.CentralMeridian || '0.000';
    this.longitude = zoneData?.LongitudeOriginString || '0° 0\' 0.0000" E';
    this.latitude = zoneData?.LatitudeOriginString || '0° 0\' 0.0000" N';
    this.scaleReduction = zoneData?.ScaleReduction || '0.00000000';
    this.inverseFlattening = zoneData?.InverseFlattening || '0.00';
    this.eccentricitySquared = zoneData?.EccentricitySquared || '0.00000000';
    
    // Load the four grid fields with proper unit conversion
    this.loadGridValuesForDisplay();
    this.loadGeodeticScaleFactorDisplay();
  }
}

