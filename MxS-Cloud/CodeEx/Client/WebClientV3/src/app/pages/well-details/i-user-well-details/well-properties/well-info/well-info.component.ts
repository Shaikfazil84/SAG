import { AfterViewInit, Component, HostListener, OnInit, OnDestroy } from '@angular/core';
import { Subject, takeUntil } from 'rxjs';
import { MxSROCOptions } from 'src/app/enums/MxSROCOptions';
import { MxSWellType } from 'src/app/enums/MxSWellType';
import { CommunicationService } from 'src/app/services/communication.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import _ from 'lodash';
import { MxSUnitSystemEnum } from 'src/app/enums/MxSUnitSystemEnum';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzInputModule } from 'ng-zorro-antd/input';
import { EnumKeyValueListPipe } from 'src/app/pipes/enum-key-value.pipe';
import { MxSWellStatus } from 'src/app/enums/MxSWellStatus';

@Component({
  selector: 'app-well-info',
  standalone: true,
  imports: [CommonModule, NzFormModule, FormsModule, NzSelectModule, NzInputModule, EnumKeyValueListPipe],
  templateUrl: './well-info.component.html',
  styleUrls: ['./well-info.component.less']
})
export class WellInfoComponent implements OnInit, AfterViewInit, OnDestroy {
  private destroy$ = new Subject<void>();

  public wellTypeEnum = MxSWellType;
  // public statusEnum = MxSASAStatusEnum;
  public statusEnum = MxSWellStatus;
  public ROCEnum = MxSROCOptions;
  public UnitsetEnum = MxSUnitSystemEnum;

  public timeZone: any;
  public newMagModelData: any;
  public regionEntireList: any;
  public selectedCountries: any;
  public magneticModelList: any;
  public regions: string[] = [];
  public countrys: string[] = [];
  public districts: string[] = [];
  public regionsList: string[] = [];
  public selectedCountryListObj: any;
  public countriesList: string[] = [];
  public districtsList: string[] = [];
  public onChangeTagInfoStatus: Set<string> = new Set<string>();

  constructor(public _internalUserCommonService: InternalUserCommonService,
    private _communicationService: CommunicationService) {

  }

  ngAfterViewInit(): void { }

  ngOnInit(): void {
    this.getClientData()
    setTimeout(() => {
      this.updateRegion(this._internalUserCommonService.selectedWellDataForInternalUser.Region)
    }, 3000);
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  public getClientData() {

    this._communicationService.getRegionList()
      .pipe(takeUntil(this.destroy$))
      .subscribe((list) => {
        if (list) {
          this.regionEntireList = list;
          this.regions = this.regionsList = _.keys(this.regionEntireList);
        }
      })

    this._communicationService.getTimezoneList()
      .pipe(takeUntil(this.destroy$))
      .subscribe(data => {
        this.timeZone = data;
      })

    this._communicationService.getNewMagneticModelData()
      .pipe(takeUntil(this.destroy$))
      .subscribe(data => {
        this.newMagModelData = data;

      });
  }

  public updateRegion(region: string): void {
    this.countrys = [];
    this.districts = [];
    if (_.has(this.regionEntireList, region)) {
      this.selectedCountries = _.get(this.regionEntireList, region);
      this.countrys = _.keys(this.selectedCountries);
      
      // Only auto-select first country if current Country is not in the new list
      const currentCountry = this._internalUserCommonService.selectedWellDataForInternalUser.Country;
      if (!currentCountry || !this.countrys.includes(currentCountry)) {
        if (this.countrys.length > 0) {
          this._internalUserCommonService.selectedWellDataForInternalUser.Country = this.countrys[0];
          this.updateCountry(this.countrys[0], false);
        } else {
          this._internalUserCommonService.selectedWellDataForInternalUser.Country = null;
          this._internalUserCommonService.selectedWellDataForInternalUser.District = null;
        }
      } else {
        // Preserve current country and update districts for it
        this.updateCountry(currentCountry, false);
      }
    }
  }

  public updateCountry(country: string, onchange: boolean): void {
    this.districts = [];
    if (_.has(this.selectedCountries, country)) {
      this.districts = _.get(this.selectedCountries, country).sort();
      
      // Only auto-select district if current District is not in the new list
      const currentDistrict = this._internalUserCommonService.selectedWellDataForInternalUser.District;
      if (!currentDistrict || !this.districts.includes(currentDistrict)) {
        if (this.districts.length === 1) {
          this._internalUserCommonService.selectedWellDataForInternalUser.District = this.districts[0];
          this._internalUserCommonService.selectedWellDataForInternalUser.District = null;
        }
      }
      // If currentDistrict exists in districts array, it's already set and preserved
      
      if (onchange) {
        this.updateOnChangeTaginfoStatus('District');
      }
    }
  }

  public updateOnChangeTaginfoStatus(prop: string) {
    this.onChangeTagInfoStatus.add(prop);
  }

  public updateDistrict(district: string) {
    // Track that District was manually changed by user
    this.updateOnChangeTaginfoStatus('District');
  }

  public focusOutFunction(data) { }

  public getAverageReturnTime(): string {
    const value = this._internalUserCommonService.selectedWellDataForInternalUser?.AverageReturnTimeForWell;
    if (!value) return '';

    // Handle format: D.HH:MM:SS.fff or HH:MM:SS.fff
    let d = 0;
    let timePart = value;
    
    if (value.includes('.') && value.split('.').length > 2) {
      // Format includes days: D.HH:MM:SS.fff
      const parts = value.split('.');
      d = parseInt(parts[0], 10);
      timePart = parts.slice(1, -1).join('.') + '.' + parts[parts.length - 1];
    }

    const [h, m, s] = timePart.split(':');
    const [sec, frac] = s.split('.');
    const ms = frac ? parseInt(frac.substring(0, 3), 10) : 0;

    const result = [];
    if (d > 0) result.push(`${d}d`);
    if (+h > 0 || d > 0) result.push(`${+h}h`);
    result.push(`${+m}m`, `${+sec}s`, `${ms}ms`);
    
    return result.join(' ');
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
