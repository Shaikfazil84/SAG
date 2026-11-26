import { CommonModule } from '@angular/common';
import { Component, OnInit, OnDestroy, signal, computed, effect, HostListener } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Subject, takeUntil } from 'rxjs';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { CartCordsUnitSets, CartCordsUnitSetsDescriptions } from 'src/app/enums/MxSCartCordsUnitSets';
import { MxSCoordinateType } from 'src/app/enums/MxSCoordinateType';
import { MxSFormatType } from 'src/app/enums/MxSFormatTypeEnum';
import { CalcMagValues } from 'src/app/models/CalcMagValues';
import { Coordinates } from 'src/app/models/Coordinates';
import { ResultObject } from 'src/app/models/ResultObject';
import { CommunicationService } from 'src/app/services/communication.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { UnitsHandlingService } from 'src/app/services/units-handling.service';
import { FormatHelper } from 'src/app/utilities/formatHelper';

@Component({
  selector: 'app-location',
  standalone: true,
  imports: [CommonModule, NzFormModule, NzInputModule, NzButtonModule, FormsModule],
  templateUrl: './location.component.html',
  styleUrl: './location.component.less'
})

export class LocationComponent implements OnInit, OnDestroy {

  public latitude: any;
  public longitude: any;
  public wgslatitude: any;
  public wgslongitude: any;
  public isGeoDecimal: boolean = false;
  public formatTypeProperties: any[] = [];
  public elevation: string = '';
  public northingDisplayValue: number = 0;
  public eastingDisplayValue: number = 0;
  
  // Track previous values to prevent unnecessary API calls
  private previousValues: { [key: string]: any } = {};
  
  private destroy$ = new Subject<void>();
  private unitSystemSignal = signal<number>(0);
  public unitLabel = computed(() => this.unitSystemSignal() === 1 ? 'm' : 'ft');

  constructor(public _internalUserCommonService: InternalUserCommonService, private _communicationService: CommunicationService, private _unitsHandlingService: UnitsHandlingService) {

    this.isGeoDecimal = this.getStoredLatitudeFormat();
    if (this._internalUserCommonService.selectedWellDataForInternalUser) {
      this.unitSystemSignal.set(this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem);
    }
    
    effect(() => {
      const unitSystem = this.unitSystemSignal();
      const currentWell = this._internalUserCommonService.selectedWellDataForInternalUser;
      if (currentWell && currentWell.UnitSystem !== unitSystem) {
        this.refreshValuesOnUnitSystemChange();
      }
    });
    
    effect(() => {
      const unitSystem = this.unitSystemSignal();
      this.loadLocationValuesForDisplay();
    });

    this.getFormatTypeProperties();
    this.loadLocationValuesForDisplay();
  }

  ngOnInit() {
    this.setupUnitSystemMonitoring();
    this.setupWellDataMonitoring();
  }

  ngOnDestroy() {
    this.destroy$.next();
    this.destroy$.complete();
  }

  private getStoredLatitudeFormat(): boolean {
    const stored = localStorage.getItem('locationLatitudeFormatIsDecimal');
    return stored === 'true';
  }

  private setStoredLatitudeFormat(isDecimal: boolean): void {
    localStorage.setItem('locationLatitudeFormatIsDecimal', isDecimal.toString());
  }

  private setupWellDataMonitoring(): void {
    // Subscribe to well data changes (when new well created or existing well edited)
    this._internalUserCommonService.isSurveyUpdated
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => {
        this.loadLocationValuesForDisplay();
      });
  }

  private setupUnitSystemMonitoring(): void {
    this._internalUserCommonService.unitSystemChanged
      .pipe(takeUntil(this.destroy$))
      .subscribe((newUnitSystem: number) => {
        if (newUnitSystem !== this.unitSystemSignal()) {
          this.unitSystemSignal.set(newUnitSystem);
          this.refreshValuesOnUnitSystemChange();
        }
      });
  }

  loadLocationValuesForDisplay(): void {
    if (!this._internalUserCommonService.selectedWellDataForInternalUser) return;

    if (this.isMetricSystem()) {
      if (this._internalUserCommonService.selectedWellDataForInternalUser.Elevation != null) {
        this._unitsHandlingService.getVariableInfo(this._internalUserCommonService.selectedWellDataForInternalUser.Elevation, 'Elevation', 'English', 'Metric').subscribe(convertedValue => {
          this.elevation = this.formatValueForDisplay(convertedValue) || '';
        });
      }
    } else {
      this.elevation = this.formatValueForDisplay(this._internalUserCommonService.selectedWellDataForInternalUser.Elevation);
    }

    this.northingDisplayValue = this.getNorthingValue(this._internalUserCommonService.selectedWellDataForInternalUser.Northing);
    this.eastingDisplayValue = this.getEastingValue(this._internalUserCommonService.selectedWellDataForInternalUser.Easting);
    const lat = this._internalUserCommonService.selectedWellDataForInternalUser.Latitude;
    const lon = this._internalUserCommonService.selectedWellDataForInternalUser.Longitude;
    const wgsLat = this._internalUserCommonService.selectedWellDataForInternalUser.WgsLatitude;
    const wgsLon = this._internalUserCommonService.selectedWellDataForInternalUser.WgsLongitude;
    this.latitude = lat != null ? FormatHelper.ToGeoLatitudeString(lat.toString(), this.isGeoDecimal) : (this.isGeoDecimal ? '0.00000000 N' : '0° 0\' 0.0000" N');
    this.longitude = lon != null ? FormatHelper.ToGeoLongitudeString(lon.toString(), this.isGeoDecimal) : (this.isGeoDecimal ? '0.00000000 E' : '0° 0\' 0.0000" E');
    this.wgslatitude = wgsLat != null ? FormatHelper.ToGeoLatitudeString(wgsLat.toString(), this.isGeoDecimal) : (this.isGeoDecimal ? '0.00000000 N' : '0° 0\' 0.0000" N');
    this.wgslongitude = wgsLon != null ? FormatHelper.ToGeoLongitudeString(wgsLon.toString(), this.isGeoDecimal) : (this.isGeoDecimal ? '0.00000000 E' : '0° 0\' 0.0000" E');
  }

  // Method to refresh values when unit system changes
  refreshValuesOnUnitSystemChange(): void {
    this.loadLocationValuesForDisplay();
  }

  // Format value for display based on unit system
formatValueForDisplay(value: any, decimalPlaces?: number): string {
  if (value == null || value === '' || value === undefined) {
    return '';
  }
  const numValue = typeof value === 'string' ? parseFloat(value) : Number(value);
  if (isNaN(numValue)) {
    return '';
  }
  
  // If decimal places specified, use that
  if (decimalPlaces !== undefined) {
    return numValue.toFixed(decimalPlaces);
  }
  
  if (this.isMetricSystem()) {
    return numValue.toFixed(3); 
  } else {
    return numValue.toFixed(2); 
  }
}

  // Check if current unit system is metric
  isMetricSystem(): boolean {
    return this.unitSystemSignal() === 1;
  }

  onElevationBlur(): void {
    const parsed = parseFloat(this.elevation);
    const value = isNaN(parsed) ? null : parsed;

    if (value !== null) {
      // Store the user's input value for storage conversion
      this.convertInputToFeetForStorage(value, this._internalUserCommonService.selectedWellDataForInternalUser, 'Elevation');
      // Keep the original input value in the UI (don't change what user entered)
      const formatted = this.formatValueForDisplay(value);
      this.elevation = formatted;
    }
  }

  // Convert input from display units to feet for storage (same pattern as run-properties)
  private convertInputToFeetForStorage(inputValue: number, targetObject: any, propertyName: string): void {
    if (this.isMetricSystem()) {
      // User entered meters, convert to feet for storage
      this._unitsHandlingService.getVariableInfo(inputValue, propertyName, 'Metric', 'English').subscribe(convertedValue => {
        targetObject[propertyName] = convertedValue;
        this._internalUserCommonService.updateEditedWellStatus();
      });
    } else {
      // User entered feet, store directly
      targetObject[propertyName] = inputValue;
      this._internalUserCommonService.updateEditedWellStatus();
    }
  }

  async updateLatitude(value: string) {
    const parsedValue = FormatHelper.ParseGeoLatitudeToDouble(value);
    this.latitude = FormatHelper.ToGeoLatitudeString(parsedValue.toString(), this.isGeoDecimal);
    this._internalUserCommonService.selectedWellDataForInternalUser.Latitude = parsedValue;
    this.previousValues['Latitude'] = this.latitude;
  }

  async updateLongitude(value: string) {
    const parsedValue = FormatHelper.ParseGeoLongitudeToDouble(value);
    this.longitude = FormatHelper.ToGeoLongitudeString(parsedValue.toString(), this.isGeoDecimal);
    this._internalUserCommonService.selectedWellDataForInternalUser.Longitude = parsedValue;
    this.previousValues['Longitude'] = this.longitude;
  }

  convertStringToDouble() {
    this.isGeoDecimal = !this.isGeoDecimal;
    this.setStoredLatitudeFormat(this.isGeoDecimal);

    this.latitude = FormatHelper.ToGeoLatitudeString(this.latitude, this.isGeoDecimal);
    this.longitude = FormatHelper.ToGeoLongitudeString(this.longitude, this.isGeoDecimal);
    this.wgslatitude = FormatHelper.ToGeoLatitudeString(this.wgslatitude, this.isGeoDecimal);
    this.wgslongitude = FormatHelper.ToGeoLongitudeString(this.wgslongitude, this.isGeoDecimal);
  }

  convertDoubleToString() {
    this.isGeoDecimal = !this.isGeoDecimal;
    this.setStoredLatitudeFormat(this.isGeoDecimal);

    this.latitude = FormatHelper.ToGeoLatitudeString(this.latitude, this.isGeoDecimal);
    this.longitude = FormatHelper.ToGeoLongitudeString(this.longitude, this.isGeoDecimal);
    this.wgslatitude = FormatHelper.ToGeoLatitudeString(this.wgslatitude, this.isGeoDecimal);
    this.wgslongitude = FormatHelper.ToGeoLongitudeString(this.wgslongitude, this.isGeoDecimal);
  }

  async focusFunctionForLatitude() {
    await this.convertGeographicToCartesian('Latitude');
  }

  async focusFunctionForLongitude() {
    await this.convertGeographicToCartesian('Longitude');
  }

  async focusFunctionForCartesian(coordinateType: 'Northing' | 'Easting'): Promise<void> {
    await this.convertCartesianToGeographic(coordinateType);
  }

  async coordinateMapToGeo() {
    let coordinates = new Coordinates();
    coordinates.ProjectionGridSystem = this._internalUserCommonService.selectedWellDataForInternalUser?.ProjectionGridSystem;
    coordinates.CoordinateType = MxSCoordinateType.Cartesian;
    coordinates.Northing = this._internalUserCommonService.selectedWellDataForInternalUser.Northing;
    coordinates.Easting = this._internalUserCommonService.selectedWellDataForInternalUser.Easting;
    coordinates = await this.getCoordinatesData(coordinates)

    this._internalUserCommonService.selectedWellDataForInternalUser.Latitude = coordinates.Latitude;
    this._internalUserCommonService.selectedWellDataForInternalUser.Longitude = coordinates.Longitude;
    this._internalUserCommonService.selectedWellDataForInternalUser.WgsLatitude = coordinates.WgsLatitude;
    this._internalUserCommonService.selectedWellDataForInternalUser.WgsLongitude = coordinates.WgsLongitude;

    this.latitude = FormatHelper.ToGeoLatitudeString(coordinates.Latitude.toString(), this.isGeoDecimal);
    this.longitude = FormatHelper.ToGeoLongitudeString(coordinates.Longitude.toString(), this.isGeoDecimal);
    this.wgslatitude = FormatHelper.ToGeoLatitudeString(coordinates.WgsLatitude.toString(), this.isGeoDecimal);
    this.wgslongitude = FormatHelper.ToGeoLongitudeString(coordinates.WgsLongitude.toString(), this.isGeoDecimal);
  }

  async getCoordinatesData(coordinates: Coordinates): Promise<Coordinates> {
    const result: any = await this._communicationService.getCoordinatesData(coordinates).toPromise();
    if (result.Success) {
      return result.Data;
    }
  }

  getFormatTypeProperties() {
    this._communicationService.getFormatTypeProperties().subscribe((data: any) => {
      if (data) {
        this.formatTypeProperties = data;
      }
    });
  }

  getCartCordsUnitPrecision(cartesianCordUnitSet: string): number {
    const formatType = this.formatTypeProperties.find(i => i.Type === Number(MxSFormatType.NorthingEasting));
    const unit = cartesianCordUnitSet === CartCordsUnitSetsDescriptions.find(i => i.value === CartCordsUnitSets.USFeet).name ? CartCordsUnitSetsDescriptions.find(i => i.value === CartCordsUnitSets.English).name : cartesianCordUnitSet;
    return formatType.Formats.find(f => f.UnitName === unit).Precision;
  }

  getCordsValue(): number {
    return FormatHelper.GetCartCordsValue(this._internalUserCommonService.selectedWellDataForInternalUser.Northing,
      this._internalUserCommonService.selectedWellDataForInternalUser.CartesianCordsUnitOption,
      this._internalUserCommonService.selectedWellDataForInternalUser.ProjectionDescription,
      this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem);
  }

  convertToDecimal(value: string | number, decimal: number, propertyName: string, localProperty: string) {
    if (value) {
      let roundedValue;

      if (typeof value === 'string') {
        roundedValue = Number(parseFloat(value).toFixed(3));
      } else if (typeof value === 'number') {
        roundedValue = Number(value.toFixed(3));
      }

      this._internalUserCommonService.selectedWellDataForInternalUser[propertyName] = roundedValue;
      this[localProperty] = parseFloat(roundedValue).toFixed(decimal);

      this._internalUserCommonService.updateEditedWellStatus();
    }
  }

  formatNumber(value: number, decimalPlaces: number): string {
    return new Intl.NumberFormat('en-US', {
        minimumFractionDigits: decimalPlaces,
        maximumFractionDigits: decimalPlaces
    }).format(value);
  }

  // Helper methods for coordinate conversion
  getNorthingValue(northing: number): number {
    if (!this._internalUserCommonService.selectedWellDataForInternalUser) return 0;
    
    const cartesianUnitOption = this._internalUserCommonService.selectedWellDataForInternalUser.CartesianCordsUnitOption;
    const unitSystem = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem;
    const projectionDescription = this._internalUserCommonService.selectedWellDataForInternalUser.ProjectionDescription;
    
    return FormatHelper.GetCartCordsValue(
      northing,
      cartesianUnitOption,
      projectionDescription,
      unitSystem
    );
  }

  getEastingValue(easting: number): number {
    if (!this._internalUserCommonService.selectedWellDataForInternalUser) return 0;
    
    const cartesianUnitOption = this._internalUserCommonService.selectedWellDataForInternalUser.CartesianCordsUnitOption;
    const unitSystem = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem;
    const projectionDescription = this._internalUserCommonService.selectedWellDataForInternalUser.ProjectionDescription;
    
    return FormatHelper.GetCartCordsValue(
      easting,
      cartesianUnitOption,
      projectionDescription,
      unitSystem
    );
  }

  getAddonAfterValue(): string {
    if (!this._internalUserCommonService.selectedWellDataForInternalUser) return 'ft';
    
    const cartesianUnitOption = this._internalUserCommonService.selectedWellDataForInternalUser.CartesianCordsUnitOption;
    const unitSystem = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem;
    const projectionDescription = this._internalUserCommonService.selectedWellDataForInternalUser.ProjectionDescription;
    
    const unitSet = FormatHelper.getCartCordsUnitSet(
      cartesianUnitOption,
      projectionDescription,
      unitSystem
    );

    const unitDescr = CartCordsUnitSetsDescriptions.find(u => u.value === unitSet);
    return unitDescr ? unitDescr.name : 'ft';
  }

  private async convertGeographicToCartesian(coordinateType: 'Latitude' | 'Longitude'): Promise<void> {
    const currentLatitude: string = this.latitude;
    const currentLongitude: string = this.longitude;

    if (coordinateType === 'Latitude') {
      if (currentLatitude === this.previousValues['Latitude']) {
        return;
      }
      const stringLatitude = FormatHelper.ToGeoLatitudeString(currentLatitude, this.isGeoDecimal);
      this.latitude = stringLatitude;
      this.previousValues['Latitude'] = stringLatitude;
    } else {
      if (currentLongitude === this.previousValues['Longitude']) {
        return;
      }
      const stringLongitude = FormatHelper.ToGeoLongitudeString(currentLongitude, this.isGeoDecimal);
      this.longitude = stringLongitude;
      this.previousValues['Longitude'] = stringLongitude;
    }

    let coordinates: Coordinates = new Coordinates();
    coordinates.CoordinateType = MxSCoordinateType.Geographic;
    coordinates.ProjectionGridSystem = this._internalUserCommonService.selectedWellDataForInternalUser.ProjectionGridSystem;
    coordinates.Latitude = FormatHelper.ParseGeoLatitudeToDouble(this.latitude);
    coordinates.Longitude = FormatHelper.ParseGeoLongitudeToDouble(this.longitude);

    coordinates = await this.getCoordinatesData(coordinates);

    this._internalUserCommonService.selectedWellDataForInternalUser.Northing = coordinates.Northing;
    this._internalUserCommonService.selectedWellDataForInternalUser.Easting = coordinates.Easting;
    
    this.northingDisplayValue = this.getNorthingValue(coordinates.Northing);
    this.eastingDisplayValue = this.getEastingValue(coordinates.Easting);
    
    this.previousValues['NorthingDisplayValue'] = this.northingDisplayValue;
    this.previousValues['EastingDisplayValue'] = this.eastingDisplayValue;
    
    this._internalUserCommonService.updateEditedWellStatus();
  }

  private async convertCartesianToGeographic(coordinateType: 'Northing' | 'Easting'): Promise<void> {
    if (coordinateType === 'Northing') {
      if (this.northingDisplayValue === this.previousValues['NorthingDisplayValue']) {
        return;
      }
    } else {
      if (this.eastingDisplayValue === this.previousValues['EastingDisplayValue']) {
        return;
      }
    }

    const unitString = this.getAddonAfterValue();
    
    let coordinates: Coordinates = new Coordinates();
    coordinates.CoordinateType = MxSCoordinateType.Cartesian;
    coordinates.ProjectionGridSystem = this._internalUserCommonService.selectedWellDataForInternalUser.ProjectionGridSystem;
    coordinates.Northing = FormatHelper.convertCoordinateMapToMetric(unitString, this.northingDisplayValue);
    coordinates.Easting = FormatHelper.convertCoordinateMapToMetric(unitString, this.eastingDisplayValue);

    coordinates = await this.getCoordinatesData(coordinates);

    const newLatitude = FormatHelper.ToGeoLatitudeString(coordinates.Latitude.toString(), this.isGeoDecimal);
    const newLongitude = FormatHelper.ToGeoLongitudeString(coordinates.Longitude.toString(), this.isGeoDecimal);
    
    this.latitude = newLatitude;
    this.longitude = newLongitude;
    this._internalUserCommonService.selectedWellDataForInternalUser.Latitude = coordinates.Latitude;
    this._internalUserCommonService.selectedWellDataForInternalUser.Longitude = coordinates.Longitude;
    this._internalUserCommonService.selectedWellDataForInternalUser.Northing = coordinates.Northing;
    this._internalUserCommonService.selectedWellDataForInternalUser.Easting = coordinates.Easting;
    
    this.northingDisplayValue = this.getNorthingValue(coordinates.Northing);
    this.eastingDisplayValue = this.getEastingValue(coordinates.Easting);

    this.previousValues['Latitude'] = newLatitude;
    this.previousValues['Longitude'] = newLongitude;
    this.previousValues['NorthingDisplayValue'] = this.northingDisplayValue;
    this.previousValues['EastingDisplayValue'] = this.eastingDisplayValue;
    
    this._internalUserCommonService.updateEditedWellStatus();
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
