import { CommonModule } from '@angular/common';
import { AfterViewInit, ChangeDetectorRef, Component, HostListener, inject, OnInit, ViewChild, signal } from '@angular/core';
import { FormGroup, FormsModule, ReactiveFormsModule, UntypedFormBuilder } from '@angular/forms';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzCollapseModule } from 'ng-zorro-antd/collapse';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzTableComponent, NzTableModule } from 'ng-zorro-antd/table';
import { NzTransferModule, TransferChange, TransferDirection, TransferItem, TransferSelectChange } from 'ng-zorro-antd/transfer';
import { catchError, elementAt, EMPTY, lastValueFrom, map, Observable, Subject, take, takeUntil } from 'rxjs';
import { MxSConstant } from 'src/app/constants/MxSConstant';
import { MxSUnitSystemEnum } from 'src/app/enums/MxSUnitSystemEnum';
import { IFR1BackCalculatorWell } from 'src/app/models/MIB/IFR1BackCalculatorWell';
import { ResultObject } from 'src/app/models/ResultObject';
import { Well } from 'src/app/models/Well';
import { CommunicationService } from 'src/app/services/communication.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import * as pako from 'pako';
import { IFR1BackCalculatorResult } from 'src/app/models/MIB/IFR1BackCalculatorResult';
import { MathUtils } from 'src/app/utilities/MathUtils';
import { MultiWellIFR1BackCalculatorInput } from 'src/app/models/MIB/MultiWellIFR1BackCalculatorInput';
import { CorrectedSurvey } from 'src/app/models/CorrectedSurvey';
import { RawSurvey } from 'src/app/models/RawSurvey ';
import { MxSState } from 'src/app/enums/MxSState';
import { Run } from 'src/app/models/Runs';
import { MultiWellIFR1BackCalculatorOutput } from 'src/app/models/MIB/MultiWellIFR1BackCalculatorOutput';
import { MultiWellIFR1BackCalculatorService } from 'src/app/services/MultiWellIFR1BackCalculator.service';
import { NzResizableModule, NzResizeEvent } from 'ng-zorro-antd/resizable';
import { NzModalModule, NzModalService } from 'ng-zorro-antd/modal';
import { NzSwitchModule } from 'ng-zorro-antd/switch';
import { NzMenuModule } from 'ng-zorro-antd/menu';
import _ from 'lodash';
import { MultiIFR1JSONService } from 'src/app/services/multi-IFR1-json';
import { NzDividerModule } from 'ng-zorro-antd/divider';
import { CommonService } from 'src/app/services/common.service';
import { FormatHelper } from 'src/app/utilities/formatHelper';
import { VariableValuePipe } from 'src/app/pipes/home-variable.pipe';
import { MxSSurveyType } from 'src/app/enums/MxSSurveyType';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { ContextMenuService } from 'src/app/services/content-menu.service';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { DraggableModalDirective } from 'src/app/directives/draggable-modal.directive';
declare function loadingServiceShow(zindex, id, flag, msg, subMessage?);
declare function loadingServiceHide(id);

@Component({
  selector: 'app-multi-well-ifr1',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, NzInputModule, NzIconModule, NzFormModule, NzSelectModule, NzCheckboxModule, NzCollapseModule, NzMenuModule, NzDividerModule,
    NzTableModule, NzButtonModule, NzCheckboxModule, NzTagModule, FormsModule, NzTransferModule, NzCollapseModule, NzResizableModule, NzModalModule, NzTransferModule, NzSwitchModule, 
    VariableValuePipe, NzDividerModule, DraggableModalDirective],
  templateUrl: './multi-well-ifr1.component.html',
  styleUrl: './multi-well-ifr1.component.less'
})
export class MultiWellIfr1Component implements OnInit, AfterViewInit {
  private _latitudeInDecimal: any = 0.0;
  private _longitudeInDecimal: any = 0.0;
  private _selectedDistanceUnit: string = MxSConstant.Kilometer;
  private _selectedTVDUnit: string = MxSConstant.DEPTHUNITENGLISHFULLNAME;
  private _distanceUnit: any = MxSConstant.Kilometer;
  private _listOfAllWells: Array<Well> = new Array<Well>();
  private destroy$ = new Subject<void>();

  public selectedWells: IFR1BackCalculatorWell[] = [];
  public potentialWells: IFR1BackCalculatorWell[] = [];
  public results: IFR1BackCalculatorResult[] = [];
  public inputIFR1BackCalculatorResult: IFR1BackCalculatorResult;
  public selectedWell: Well;
  public distance: number = new IFR1BackCalculatorWell().distance;
  public isDefinitiveOnly: boolean = true;
  public tVDss: string = '';
  public isInputResultVisual: boolean = false;
  public isInputResultFullScreen: boolean = false;
  public isLatitudeButtonDisabled: boolean = false;
  public isLongitudeButtonDisabled : boolean = true;
  public stringLatitude : string ='';
  public stringLongitude : string ='';

  public selectedWellsToCopy: Array<IFR1BackCalculatorWell> = [];
  public selectedResults: Array<IFR1BackCalculatorResult> = [];

  public multiifr1DistanceOptionArr: { label: string; value: string }[] = [
    {
      label: 'mile',
      value: 'mile'
    },
    {
      label: 'kilometer',
      value: 'kilometer'
    }
  ];
  public multiifr1TVDOptionArr: { label: string; value: string }[] = [
    {
      label: 'feet',
      value: 'feet'
    },
    {
      label: 'metres',
      value: 'metres'
    }
  ];
  public multiIFR1Form: FormGroup;
  public _multiIFR1JsonService = inject(MultiIFR1JSONService)
  public inputIFR1BackCalcResultViewHeader: any = [];
  public multiWellIFR1ResultsHeaderArr: any[];
  public multiIFR1HeadersArrTempArr: Array<any> = Array<any>()
  public multiIFR1HeadersDefaultArr: Array<any> = Array<any>()
  public usersList: Array<any> = Array<any>()
  public usersTempList: Array<any> = Array<any>()

  public isTransferChanged: boolean = false;
  public isMultiIFR1ResultsColumnVisible: boolean = false;
  public showSearch: boolean = false;
  public disabled: boolean = false;
  public sortName: string | null = null;
  public sortValue: string | null = null;
  public isWellSelectorTransferListModified = signal<boolean>(false);
  public isMultiIFR1ResultsTransferListModified = signal<boolean>(false);
  public showMultiIFR1Menu = false;
  public showWellSelectorMenu = false;
  public menuPosition = { x: 0, y: 0 };
  public selectedResultViewData: Array<any> = new Array<any>();
  public selectedResultTableHeader: Array<IFR1BackCalculatorResult> = new Array<IFR1BackCalculatorResult>();
  public selectedResult : Array<IFR1BackCalculatorWell> = new Array<IFR1BackCalculatorWell>();
  public potentialResult: Array<IFR1BackCalculatorWell> = new Array<IFR1BackCalculatorWell>();
  public isLatitude : boolean = false;
  @ViewChild('virtualTable', { static: false }) nzTableComponent?: NzTableComponent<RawSurvey>;


  constructor(public _internalUserCommonService: InternalUserCommonService,
    private _multiWellIFR1BackCalculatorService: MultiWellIFR1BackCalculatorService,
    private _communicationService: CommunicationService,
    private fb: UntypedFormBuilder,
    private _modalService: NzModalService,
    public _commonService: CommonService,
    private contextMenuService: ContextMenuService,
    private cdr: ChangeDetectorRef,
    private _notification: NzNotificationService,) {
   
  }

  ngOnInit(){
    this.selectedWell = this._internalUserCommonService.selectedWellDataForInternalUser !== null && this._internalUserCommonService.selectedWellDataForInternalUser !== undefined ? this._internalUserCommonService.selectedWellDataForInternalUser : this._internalUserCommonService.selectedMultiWellDataForInternalUser;
    this.getLocalStoredValues();
    if(this.selectedWell !== null && this.selectedWell !== undefined){
      this.intializeMIB();
      this.multiWellIFR1ResultsList();
      this.stringLatitude = FormatHelper.ParseGeoLatitudeToString(this._latitudeInDecimal, false);
      this.stringLongitude = FormatHelper.ParseGeoLongitudeToString(this._longitudeInDecimal, false);
      this.multiIFR1Form = this.initializeMultiIFR1Form();
      this.inputIFR1BackCalcResultView();
    }
  }

  initializeMultiIFR1Form() {
    return this.fb.group({
      Latitude: [this.stringLatitude],
      Longitude: [this.stringLongitude],
      Distance: [this.distance],
      DistanceUnit: [this._selectedDistanceUnit],
      TVDStart: [this.tVDss],
      TVDStartUnit: [this._selectedTVDUnit],
      Definitive: [this.isDefinitiveOnly],
    });
  }


  getLocalStoredValues(){
    const storedDefinitive = localStorage.getItem('definitive');
    const storedDistance = localStorage.getItem('distance');
    const storedTVDSS = localStorage.getItem('tVDStart');
  
    this.isDefinitiveOnly = storedDefinitive !== null ? JSON.parse(storedDefinitive) : this.isDefinitiveOnly;
    this.distance = storedDistance !== null ? JSON.parse(storedDistance) : this.distance;
    this.tVDss = storedTVDSS !== null && storedTVDSS !== '' ? JSON.parse(storedTVDSS) : this.tVDss;
  }

  isListEmpty(direction: 'left' | 'right'): boolean {
    if (direction === 'left') {
      return !this.potentialWells || this.potentialWells.length === 0;
    } else {
      return !this.selectedWells || this.selectedWells.length === 0;
    }
  }

  getHeadersByDirection(direction: 'left' | 'right'): any[] {
    return direction === 'left' 
      ? this._multiIFR1JsonService.availableWellsHeaders 
      : this._multiIFR1JsonService.selectedWellsHeaders;
  }

  public searchMIBWells() {
    loadingServiceShow(1, 'addwellbtn', true, 'Please Wait. Filtering Wells');
    // Ensure the selected distance unit is updated from the form before searching
    this._selectedDistanceUnit = this.multiIFR1Form.get('DistanceUnit')?.value;
    this.updatePotentialWellList(null);
    loadingServiceHide('addwellbtn');
  }

  public convertLatLon(value: string) {
    this.isLatitude = value === 'latitude';
  
    const convertToGeoString = (coord: string, isLat: boolean) =>
      isLat
        ? FormatHelper.ToGeoLatitudeString(coord, this.isLatitude)
        : FormatHelper.ToGeoLongitudeString(coord, this.isLatitude);
  
    const latitude = this.multiIFR1Form.controls['Latitude']?.value;
    const longitude = this.multiIFR1Form.controls['Longitude']?.value;
  
    this.stringLatitude = convertToGeoString(latitude, true);
    this.stringLongitude = convertToGeoString(longitude, false);
  
    this.multiIFR1Form.controls['Latitude'].setValue(this.stringLatitude);
    this.multiIFR1Form.controls['Longitude'].setValue(this.stringLongitude);
  
    this.potentialWells = this.convertLonAndLatti(this.potentialWells, this.isLatitude);
    this.selectedWells = this.convertLonAndLatti(this.selectedWells, this.isLatitude);
  
    this.isLatitudeButtonDisabled = this.isLatitude;
    this.isLongitudeButtonDisabled = !this.isLatitude;
  }
  
  convertLonAndLatti(ifr1BackCalculatorWell: IFR1BackCalculatorWell[], isGeoDecimal: boolean): IFR1BackCalculatorWell[] {
    ifr1BackCalculatorWell.forEach((multiWell: IFR1BackCalculatorWell) => {
      multiWell.updatedLatitude = FormatHelper.ToGeoLatitudeString(multiWell.well.Latitude, isGeoDecimal);
      multiWell.updatedLongitude = FormatHelper.ToGeoLongitudeString(multiWell.well.Longitude, isGeoDecimal);
    });
    return ifr1BackCalculatorWell;
  }
 
  ParseGeoLatitudeLongitudeToString(ifr1BackCalculatorWell: IFR1BackCalculatorWell[]): IFR1BackCalculatorWell[]{
    ifr1BackCalculatorWell.forEach((multiWell: IFR1BackCalculatorWell) => {
      multiWell.updatedLatitude = FormatHelper.ParseGeoLatitudeToString(multiWell.well.Latitude);
      multiWell.updatedLongitude =  FormatHelper.ParseGeoLongitudeToString(multiWell.well.Longitude);
    });
    return ifr1BackCalculatorWell;
  }


  updateMutliWellData(value: string) {
    if(value === 'distance'){
      this.distance = this.multiIFR1Form.get('Distance')?.value;
      localStorage.setItem('distance', JSON.stringify(this.distance));
    }
    else if(value === 'distanceUnit'){
      this._selectedDistanceUnit = this.multiIFR1Form.get('DistanceUnit')?.value;
    }
    else if(value === 'tVDStart'){
      this.tVDss = this.multiIFR1Form.get('TVDStart')?.value;
      localStorage.setItem('tVDStart', this.tVDss);
    }
    else if(value === 'tVDStartUnit'){
     this._selectedTVDUnit = this.multiIFR1Form.get('TVDStartUnit')?.value;
    }
    else if(value === 'definitive'){
     this.isDefinitiveOnly = this.multiIFR1Form.get('Definitive')?.value;
     localStorage.setItem('definitive', JSON.stringify(this.isDefinitiveOnly));
    }
  }

  // Getter for the currently selected distance unit
  get selectedDistanceUnit(): string {
    return this._selectedDistanceUnit;
  }

allowOnlyDecimalNumbers(event: KeyboardEvent): void {
  const char = String.fromCharCode(event.which || event.keyCode); 
  const isValidChar = /[0-9.\-]$/.test(char);

  if (!isValidChar) {
    event.preventDefault();
    return;
  }

  const input = event.target as HTMLInputElement;
  if (char === '.' && input.value.includes('.')) {
    event.preventDefault();
  }
}
  
  public async calculateResults() {
    loadingServiceShow(1, 'addwellbtn', true, 'Please wait. Calculating Results');
    let tvdssStartValue = -Number.MAX_VALUE;
    if (!this.tVDss || !isNaN(Number(this.tVDss))) {
      tvdssStartValue = this.tVDss !== '' && !isNaN(Number(this.tVDss)) ? parseFloat(this.tVDss) : tvdssStartValue;

      try {
        let allCorrectedSurveys: any[] = [];
        this.results = [];

        for (const well of this.selectedWells) {
          const serverWell = await this.getWell(well.well.Id);
          if (serverWell) {
            const correctedSurveys = this.getCorrectedSurveys(serverWell);
            if (correctedSurveys && correctedSurveys.length > 0) {
              allCorrectedSurveys.push(...correctedSurveys);
              this.computeResult(serverWell.Name, tvdssStartValue, correctedSurveys);
            }
          }
        }
        if (allCorrectedSurveys.length > 0) {
          let DipeErrorEstimate = 0.0;
          let DipeAccuracy = 0.0;
          let DBeErrorEstimate = 0.0;
          let DBeAccuracy = 0.0;

          for (const result of this.results) {
            if (result.output) {
              DipeErrorEstimate += Math.pow(result.output.dipeErrorEstimate, 2);
              DipeAccuracy += Math.pow(result.output.dipeAccuracy, 2);
              DBeErrorEstimate += Math.pow(result.output.dBeErrorEstimate, 2);
              DBeAccuracy += Math.pow(result.output.dBeAccuracy, 2);
            }
          }
          this.results.push({ output: null, wellName: '' });

          this.computeResult("Combined", tvdssStartValue, allCorrectedSurveys);

          let combinedResult = new IFR1BackCalculatorResult();
          let ifroutput = new MultiWellIFR1BackCalculatorOutput();
          ifroutput.dipeErrorEstimate = Math.sqrt(DipeErrorEstimate);
          ifroutput.dipeAccuracy = Math.sqrt(DipeAccuracy);
          ifroutput.dBeErrorEstimate = Math.sqrt(DBeErrorEstimate);
          ifroutput.dBeAccuracy = Math.sqrt(DBeAccuracy);
          ifroutput.inputs = null;

          combinedResult.output = ifroutput;
          combinedResult.wellName = 'RSS Average';
          this.results.push(combinedResult);
        }
      } catch (error) {
        // Failed to calculate results
        loadingServiceHide('addwellbtn');
      }
    }
    else {
      // TVDss should be a non-numeric number
    }
    loadingServiceHide('addwellbtn');
  }

  isRowInvalid(data: any): boolean {
    return Object.values(data).some(value => value === null || value === undefined || value === '');
  }

  private AddWellTOPotentialWells(availableColumnsWells: IFR1BackCalculatorWell[]): void {
    let wellCollection = availableColumnsWells as IFR1BackCalculatorWell[];
    const wells: IFR1BackCalculatorWell[] = Array.isArray(wellCollection) ? wellCollection : [];
    wellCollection = this.convertLonAndLatti(wellCollection, this.isLatitude);

    wells.forEach(calculatorWell => {
      const index = this.selectedWells.findIndex(w => w.well.Id === calculatorWell.well.Id);
      if (index !== -1) {
        this.selectedWells = this.selectedWells.filter(w => w.well.Id !== calculatorWell.well.Id);
      }
      this.potentialWells = [...this.potentialWells, calculatorWell];
    });
  }

  private AddWellToSelectedWells(selectedColumnsWells: IFR1BackCalculatorWell[]): void {
    let wellCollection = selectedColumnsWells as IFR1BackCalculatorWell[];
    const wells: IFR1BackCalculatorWell[] = Array.isArray(wellCollection) ? wellCollection : [];
    wellCollection = this.convertLonAndLatti(wellCollection, this.isLatitude);

    wells.forEach(calculatorWell => {
      if (!this.selectedWells.some(w => w.well.Id === calculatorWell.well.Id)) {
        this.selectedWells = [...this.selectedWells, calculatorWell];
      }
      const index = this.potentialWells.findIndex(w => w.well.Id === calculatorWell.well.Id);
      if (index !== -1) {
        this.potentialWells = this.potentialWells.filter(w => w.well.Id !== calculatorWell.well.Id);
      }
    });
  }

  TransferData(event: { from: string; to: string; list: any[] }) {
    if (event.to === 'right') {
      const updatedList = event.list.map(({ title, key, hide, direction, ...rest }) => rest);
      this.AddWellToSelectedWells(updatedList);
    } else if (event.to === 'left') {
      const updatedList = event.list.map(({ title, key, hide, direction, ...rest }) => rest);
      this.AddWellTOPotentialWells(updatedList);
    }
  }

  getTransferData() {
    return [
      ...this.potentialWells.map(well => ({
        key: String(well.well.Id),
        title: well.well.Name,
        direction: 'left' as TransferDirection,
        disabled: well.disabled,
        checked: well.checked,
        well: well.well,
        distance: well.distance,
        updatedLatitude: well.updatedLatitude,
        updatedLongitude: well.updatedLongitude
      })),
      ...this.selectedWells.map(well => ({
        key: String(well.well.Id),
        title: well.well.Name,
        direction: 'right' as TransferDirection,
        disabled: well.disabled,
        checked: well.checked,
        well: well.well,
        distance: well.distance,
        updatedLatitude: well.updatedLatitude,
        updatedLongitude: well.updatedLongitude
      }))
    ];
  }

  sortTableData(params: any, direction: 'left' | 'right'): void {
    const { sort } = params;
    const currentSort = sort && Array.isArray(sort) ? sort.find((item: any) => item.value !== null) : null;
    this.sortName = (currentSort && currentSort.key) || null;
    this.sortValue = (currentSort && currentSort.value) || null;

    // Only enable sorting for the left (available) list per request
    if (direction !== 'left') return;

    if (this.sortName && this.sortName.trim() !== '') {
      const key = this.sortName;
      const dir = this.sortValue === 'ascend' ? 1 : -1;
      const listToSort = this.potentialWells;
      if (Array.isArray(listToSort)) {
        listToSort.sort((a: any, b: any) => {
          const valA = a[key] ?? (a.well ? a.well[key] : undefined);
          const valB = b[key] ?? (b.well ? b.well[key] : undefined);
          if (valA === null || valA === undefined) return -1 * dir;
          if (valB === null || valB === undefined) return 1 * dir;
          if (typeof valA === 'number' && typeof valB === 'number') return (valA - valB) * dir;
          const sA = String(valA).toLowerCase();
          const sB = String(valB).toLowerCase();
          if (sA < sB) return -1 * dir;
          if (sA > sB) return 1 * dir;
          return 0;
        });
      }
    }
  }

  onItemSelectAll(checked: boolean, direction: string) {
    if(direction == 'left'){
      this.potentialWells.forEach(well => well.checked = checked);
    }
    else if(direction == 'right'){
    this.selectedWells.forEach(well => well.checked = checked);
    }
  }

  private async intializeMIB() {
    loadingServiceShow(1, 'addwellbtn', true, 'Please wait. Loading Multi-Well IFR1 Calculator');
    this.initDefaultValues();
    await this.updateWellList();
    this.updatePotentialWellList(this.selectedWell);
    loadingServiceHide('addwellbtn');
  }

  private computeResult(wellName: string, tvdssStartValue: number, correctedSurveys: CorrectedSurvey[]): void {
    if (tvdssStartValue > Number.MIN_SAFE_INTEGER) {
      let tvdssInEnglishUnits = tvdssStartValue;
      if (this._selectedTVDUnit === MxSConstant.DEPTHUNITMETRICFULLNAME) {
        tvdssInEnglishUnits = tvdssInEnglishUnits * MxSConstant.METRICTOFEET;
      }
      correctedSurveys = correctedSurveys.filter(c => c.TVDss != null && c.TVDss >= tvdssInEnglishUnits);
    }

    if (correctedSurveys.length >= 9) {
      const backCalculatorOutput = this._multiWellIFR1BackCalculatorService.CalculateAcc(this.getBackCalcsInput(correctedSurveys));
      if (backCalculatorOutput) {
        let ifrResult = new IFR1BackCalculatorResult();
        ifrResult.output = backCalculatorOutput;
        ifrResult.wellName = wellName;
        this.results.push(ifrResult);
      }
    } else {
      let ifrResult = new IFR1BackCalculatorResult();
      let multiIfr = new MultiWellIFR1BackCalculatorOutput();
      multiIfr.errorMessage = "The number of surveys should be greater than 9 to process";

      ifrResult.wellName = wellName;
      ifrResult.output = multiIfr;
      this.results.push(ifrResult);
    }
  }

  private getBackCalcsInput(correctedSurveys: CorrectedSurvey[]): MultiWellIFR1BackCalculatorInput[] {
    return correctedSurveys.map(correctedSurvey => {
      const input = new MultiWellIFR1BackCalculatorInput(correctedSurvey);
      input.isValid = this.hasAllValues(input);
      return input;
    });
  }

  hasAllValues(data: MultiWellIFR1BackCalculatorInput): boolean {
    return Object.values(data).every(value => value !== null);
  }

  private initDefaultValues() {
    this._latitudeInDecimal = this.selectedWell.Latitude;
    this._longitudeInDecimal = this.selectedWell.Longitude;
    if (this.selectedWell.UnitSystem == MxSUnitSystemEnum.English) {
      this._selectedDistanceUnit = MxSConstant.Mile;
      this._selectedTVDUnit = MxSConstant.DEPTHUNITENGLISHFULLNAME;
    }
    else {
      this._selectedDistanceUnit = MxSConstant.Kilometer;
      this._selectedTVDUnit = MxSConstant.DEPTHUNITMETRICFULLNAME;
    }
    this._distanceUnit = this._selectedDistanceUnit;
  }

  private updateWellList(): Promise<void> {
    const payload = {
      wellName: '',
      roc: '',
      lockStatus: '',
      getArchived: false,
      updateLastSearchResult: false,
      lockedBy: ''
    };

    return lastValueFrom(
      this._communicationService.getInternalUsersWellList(payload).pipe(
        take(1),
        catchError(() => EMPTY),
        map((data: ResultObject) => {
          const binData = window.atob(data.Data);
          return JSON.parse(pako.inflate(binData, { to: 'string' }));
        })
      )
    ).then((wellList: Well[]) => {
      this._listOfAllWells = wellList;
    });
  }


  private updatePotentialWellList(selectedWell: Well) {
    this.selectedWells = [];
    this.potentialWells = [];
    this.results = [];

    if (this._listOfAllWells !== null && this._listOfAllWells.length > 0) {
      this._distanceUnit = this._selectedDistanceUnit;
      
      // Update the distance unit in both header arrays
      this._multiIFR1JsonService.availableWellsHeaders = this._multiIFR1JsonService.availableWellsHeaders.map(header => {
        if (header.Variable === 'distance') {
          return { ...header, UnitName: this._selectedDistanceUnit };
        }
        return header;
      });
      
      this._multiIFR1JsonService.selectedWellsHeaders = this._multiIFR1JsonService.selectedWellsHeaders.map(header => {
        if (header.Variable === 'distance') {
          return { ...header, UnitName: this._selectedDistanceUnit };
        }
        return header;
      });
      
      if (!MathUtils.compareDouble(this._latitudeInDecimal, 0.0) && !MathUtils.compareDouble(this._longitudeInDecimal, 0.0)) {
        let distanceInKMs: number = this.distance;
        if (this._selectedDistanceUnit === MxSConstant.Mile) {
          distanceInKMs = distanceInKMs * MxSConstant.MileToKilometer;
        }

        this._listOfAllWells.forEach((well) => {
          const distance = this._multiWellIFR1BackCalculatorService.calculateDistance(this._latitudeInDecimal, this._longitudeInDecimal, well.Latitude, well.Longitude);

          if (distance <= distanceInKMs) {
            let wellDistance = distance;

            if (this._selectedDistanceUnit === MxSConstant.Mile) {
              wellDistance /= MxSConstant.MileToKilometer;
            }

            let ifr1Well = new IFR1BackCalculatorWell();
            ifr1Well.well = well;
            ifr1Well.distance = wellDistance;

            if (MathUtils.compareDouble(distance, 0.0)) {
              this.selectedWells.push(ifr1Well);
            }
            else {
              this.potentialWells.push(ifr1Well);
            }
          }
        })
      }
      else if (selectedWell !== null)
         {
          let ifr1Well = new IFR1BackCalculatorWell();
          ifr1Well.well = selectedWell;
          ifr1Well.distance = 0.0;
          this.selectedWells.push(ifr1Well);
      }
      this.selectedWells.sort((a, b) => a.distance - b.distance);
      this.potentialWells.sort((a, b) => a.distance - b.distance);
     
      this.potentialWells = this.convertLonAndLatti(this.potentialWells, this.isLatitude);
      this.selectedWells = this.convertLonAndLatti(this.selectedWells, this.isLatitude);
    }
  }

  showInputResultModel(ifr1BackCalculatorResult: IFR1BackCalculatorResult) {
  this.inputIFR1BackCalcResult = ifr1BackCalculatorResult;
  this.inputIFR1BackCalculatorResult = ifr1BackCalculatorResult;
  this.isInputResultVisual = true;
}
public isActiveTab: boolean = true;
public inputIFR1BackCalcResult: IFR1BackCalculatorResult | null = null;

  @HostListener('document:keydown.escape')
  onEscapeKeyDown(): void {
    if (this.isInputResultFullScreen) {
      this.toggleInputResultFullScreen();
    }
  }

  async getWell(wellId: string) {
    try {
      const serverWell = await this.getWellFromServer(wellId);
      return serverWell;
    } catch (error) {
    }
  }

  private async getWellFromServer(wellId: string) {
    try {
      const response: any = await this._communicationService.getCompressedWell(wellId).pipe(takeUntil(this.destroy$), catchError(err => {
        this._internalUserCommonService.errorHandeling(err);
        return EMPTY;
      })).toPromise();

      return this._internalUserCommonService.parseCompressedData(response.Data);
    } catch (error) {
      this._internalUserCommonService.errorHandeling(error);
      throw error;
    }
  }

  private getCorrectedSurveys(well: any) {
    let allCorrectedSurveys: Array<CorrectedSurvey> = [];
    const sortedRuns = [...well.Runs].sort((r1, r2) => r1.RunNumber - r2.RunNumber);
    for (const run of sortedRuns) {
      allCorrectedSurveys.push(...this.processCorrectedSurveys(run));
    }
    if (this.isDefinitiveOnly && allCorrectedSurveys != null && allCorrectedSurveys.length > 0) {
      allCorrectedSurveys = allCorrectedSurveys.filter(c => c.SurveyType === MxSSurveyType.Definitive);
    }
    return allCorrectedSurveys;
  }

  private processCorrectedSurveys(run: Run) {
    const rawSurveys = run.RawSurveys || [];
    return this.filterAndSortCorrectedSurveys(rawSurveys);
  }

  private filterAndSortCorrectedSurveys(rawSurveys: any[]): any[] {
    const correctedSurveys = rawSurveys
      .filter(survey => survey.CorrectedSurvey && !this.isShortSurvey(survey) && survey.CorrectedSurvey.state !== MxSState.Deleted)
      .map(survey => survey.CorrectedSurvey)
      .flat();

    return correctedSurveys.filter(survey => survey != null && survey.State !== MxSState.Deleted)
      .sort((a, b) => a.Depth !== b.Depth ? a.Depth - b.Depth : a.DateTime - b.DateTime);
  }

  private isShortSurvey(rawSurvey: RawSurvey): boolean {
    const values: (number | null)[] = [rawSurvey.Bx, rawSurvey.By, rawSurvey.Bz, rawSurvey.Gx, rawSurvey.Gy, rawSurvey.Gz];
    return this.isAllNull(values);
  }

  private isAllNull(list: (number | null)[]): boolean {
    return list.every(item => item === null);
  }

  trackByIndex(index: number, item: any): number {
    return item?.index || index;
  }

  ngAfterViewInit(): void {
    this.nzTableComponent?.cdkVirtualScrollViewport?.scrolledIndexChange
      .pipe(takeUntil(this.destroy$))
      .subscribe((data: number) => {
      });
    
    setTimeout(() => {
      this.checkWellSelectorTransferListModified();
      this.checkMultiIFR1ResultsTransferListModified();
    }, 100);
  }

  onResize({ width }: NzResizeEvent, FriendlyName: string): void {
    this.multiWellIFR1ResultsHeaderArr = this.multiWellIFR1ResultsHeaderArr.map(header => {
      if (header.FriendlyName === FriendlyName) {
        return { ...header, ColumnWidth: width };
      } else {
        return header;
      }
    });
  }

  //Right click Option
  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent) {
    this.hideRunMenu();
  }
@HostListener('document:keydown', ['$event'])
onKeyDown(event: KeyboardEvent): void {
  if (!this.isActiveTab) return;
  if ((event.ctrlKey || event.metaKey) && event.key.toLowerCase() === 'a') {
    event.preventDefault();
    const t = this.lastActiveTable;
    if (t === 'potential' || (!t && this.potentialWells?.length)) {
      this.potentialResult = [...(this.potentialWells || [])];
      this.potentialWells?.forEach(w => (w.checked = true));
      this.lastActiveTable = 'potential';
    } else if (t === 'selected' || (!t && this.selectedWells?.length)) {
      this.selectedResult = [...(this.selectedWells || [])];
      this.selectedWells?.forEach(w => (w.checked = true));
      this.lastActiveTable = 'selected';
    } else if (t === 'results' || (!t && this.results?.length)) {
      this.selectedResultTableHeader = [...(this.results || [])];
      this.lastActiveTable = 'results';
    } else {
      this.selectedResultViewData = this.inputIFR1BackCalcResult?.output?.inputs ? [...this.inputIFR1BackCalcResult.output.inputs] : [];
      this.lastActiveTable = 'inputs';
    }
    this.cdr.detectChanges();
  }
}


  hideRunMenu() {
    this.showMultiIFR1Menu = false;
    this.showWellSelectorMenu = false;
    this.availableWellShowMenu = false;
    this.selectedWellShowMenu = false;
    this.resultsShowMenu = false;
    this.inputsShowMenu = false;
  }

  //Colomn Options for Results
  public multiWellIFR1ResultsList() {
    this._communicationService.getMultiWellIFR1Results().subscribe(results => {
      this.multiWellIFR1ResultsHeaderArr = results.sort((a, b) => a.Order - b.Order);
      this.multiIFR1HeadersArrTempArr = _.cloneDeep(results);
      this.multiIFR1HeadersDefaultArr = _.cloneDeep(results);
      this.getAvailableHeaders(results);
    });
  }

  public inputIFR1BackCalcResultView(){
    this._communicationService.getinputIFR1BackCalcResultViewHeader().subscribe(results => {
      this.inputIFR1BackCalcResultViewHeader = results;
    });
  }


  getAvailableHeaders(data) {
    data.forEach(element => {
      this.usersList.push({
        key: element.toString(),
        title: element.FriendlyName,
        direction: element.Visible ? 'right' : 'left'
      });
      this.usersTempList.push({
        key: element.toString(),
        title: element.FriendlyName,
        direction: element.Visible ? 'right' : 'left'
      });
    });
    this.usersList.sort((a, b) => a.title.localeCompare(b.title));
  }

  public onpenMultiIFR1Modal() {
    // Rebuild usersList without SerialNumber, maintaining order for right items
    const rightItems = this.multiWellIFR1ResultsHeaderArr
      .filter(header => header.Visible && header.Variable !== 'SerialNumber')
      .map(header => ({
        key: header.FriendlyName,
        title: header.FriendlyName,
        direction: 'right' as const
      }));
    
    const leftItems = this.multiWellIFR1ResultsHeaderArr
      .filter(header => !header.Visible && header.Variable !== 'SerialNumber')
      .map(header => ({
        key: header.FriendlyName,
        title: header.FriendlyName,
        direction: 'left' as const
      }));
    
    leftItems.sort((a, b) => a.title.localeCompare(b.title));
    this.usersList = [...leftItems, ...rightItems];
    
    this.isMultiIFR1ResultsColumnVisible = true;
    this.checkMultiIFR1ResultsTransferListModified();
  }

  get exactlyOneSelectedResultColumn(): boolean {
    const selected = this.usersList
      .filter(i => (i as any).direction === 'right' && (i as any).checked);
    return selected.length === 1;
  }

  moveResultColumnUp(): void {
    const list = this.usersList;
    const rightItems = list.filter(i => (i as any).direction === 'right');
    const selected = rightItems.filter(i => (i as any).checked);
    if (selected.length !== 1) return;
    const idx = rightItems.findIndex(i => i['title'] === selected[0]['title']);
    if (idx <= 0) return;
    [rightItems[idx - 1], rightItems[idx]] = [rightItems[idx], rightItems[idx - 1]];
    const leftItems = list.filter(i => (i as any).direction === 'left');
    this.usersList = [...leftItems, ...rightItems];
  }

  moveResultColumnDown(): void {
    const list = this.usersList;
    const rightItems = list.filter(i => (i as any).direction === 'right');
    const selected = rightItems.filter(i => (i as any).checked);
    if (selected.length !== 1) return;
    const idx = rightItems.findIndex(i => i['title'] === selected[0]['title']);
    if (idx >= rightItems.length - 1) return;
    [rightItems[idx + 1], rightItems[idx]] = [rightItems[idx], rightItems[idx + 1]];
    const leftItems = list.filter(i => (i as any).direction === 'left');
    this.usersList = [...leftItems, ...rightItems];
  }

  public change(transferredList: TransferChange): void {
    this.isTransferChanged = transferredList.to.length > 0 || transferredList.from.length > 0;
    
    const usersList = this.usersList;
    const movedTitles = new Set(transferredList.list.map((item: TransferItem) => item['title']));
    const existingRightItems = usersList.filter(
      i => (i as any).direction === 'right' && !movedTitles.has(i['title'])
    );
    
    transferredList.list.forEach((item: TransferItem) => {
      const index = usersList.findIndex(x => x['title'] === item['title']);
      if (index > -1) {
        (usersList[index] as any).direction = transferredList.to === 'right' ? 'right' : 'left';
      }
    });
    
    const leftItems = usersList.filter(i => (i as any).direction === 'left');
    leftItems.sort((a, b) => a.title.localeCompare(b.title));
    
    if (transferredList.to === 'right') {
      const newlyAdded = usersList.filter(i => (i as any).direction === 'right' && movedTitles.has(i['title']));
      this.usersList = [...leftItems, ...existingRightItems, ...newlyAdded];
    } else {
      this.usersList = [...leftItems, ...existingRightItems];
    }
    
    // Update temp array
    transferredList.list.forEach((item: TransferItem) => {
      const index: number = this.multiIFR1HeadersArrTempArr.findIndex(x => x.FriendlyName === item['title']);
      if (index > -1) {
        this.multiIFR1HeadersArrTempArr[index].Visible = transferredList.to === 'right';
      }
    });

    this.checkMultiIFR1ResultsTransferListModified();
  }

  checkMultiIFR1ResultsTransferListModified(): void {
    const isModified = this.multiIFR1HeadersDefaultArr.some((original, index) => {
      const temp = this.multiIFR1HeadersArrTempArr.find(h => h.FriendlyName === original.FriendlyName);
      return temp && original.Visible !== temp.Visible;
    });
    this.isMultiIFR1ResultsTransferListModified.set(isModified);
  }

  filterOption = (inputValue: string, item: any) => {
    return item.title.toLowerCase().indexOf(inputValue.toLowerCase()) > -1;
  }

  public defaultMultiIFR1ColumnOptions() {
    this.getUserConfirmStatus('Reset To Default Column', 'Yes', 'No', 'Are you sure you want to reset to \'Default\' columns?').subscribe((confirmStatus: boolean) => {
      if (confirmStatus) {
        // Filter out SerialNumber from transfer list
        const allHeaders = this.multiIFR1HeadersDefaultArr
          .filter(header => header.Variable !== 'SerialNumber')
          .map(header => ({
            key: header.FriendlyName,
            title: header.FriendlyName,
            direction: header.Visible ? 'right' : 'left'
          }));
        
        const rightItems = allHeaders.filter(h => h.direction === 'right');
        const leftItems = allHeaders.filter(h => h.direction === 'left');
        leftItems.sort((a, b) => a.title.localeCompare(b.title));
        this.usersList = [...leftItems, ...rightItems];
        
        this.multiIFR1HeadersArrTempArr = _.cloneDeep(this.multiIFR1HeadersDefaultArr);
        this.checkMultiIFR1ResultsTransferListModified();
      }
    });
    this.isTransferChanged = true;
  }

  public onCancelMultiIFR1ColumnOption() {
    this.usersList = this.multiWellIFR1ResultsHeaderArr.map(header => ({
      key: header.FriendlyName,
      title: header.FriendlyName,
      direction: header.Visible ? 'right' : 'left'
    }));
    this.multiIFR1HeadersArrTempArr = _.cloneDeep(this.multiWellIFR1ResultsHeaderArr);
    this.showSearch = false;
    this.isMultiIFR1ResultsColumnVisible = false;
    this.isTransferChanged = false;
    this.checkMultiIFR1ResultsTransferListModified();
  }

  isMultiIFR1ColumDataValid(): boolean {
    return this.multiIFR1HeadersArrTempArr?.some(header => header.Visible);
  }

  public onSubmitMultiIFR1ColumOptions() {
    // Get the selected (right side) items from usersList in their current order
    const rightItems = this.usersList.filter(i => (i as any).direction === 'right');
    
    // Update visibility based on usersList
    this.multiIFR1HeadersArrTempArr.forEach(header => {
      if (header.Variable === 'SerialNumber') return; // Skip SerialNumber
      const itemInList = this.usersList.find(i => i['title'] === header.FriendlyName);
      if (itemInList) {
        header.Visible = (itemInList as any).direction === 'right';
      }
    });

    // Reorder visible headers based on the order in rightItems
    const orderedHeaders: any[] = [];
    const serialNumberHeader = this.multiIFR1HeadersArrTempArr.find(h => h.Variable === 'SerialNumber');
    if (serialNumberHeader) orderedHeaders.push(serialNumberHeader);
    
    rightItems.forEach(item => {
      const header = this.multiIFR1HeadersArrTempArr.find(h => h.FriendlyName === item['title'] && h.Variable !== 'SerialNumber');
      if (header) orderedHeaders.push(header);
    });
    
    // Add remaining invisible headers
    this.multiIFR1HeadersArrTempArr.forEach(header => {
      if (!orderedHeaders.includes(header)) orderedHeaders.push(header);
    });

    this.multiWellIFR1ResultsHeaderArr = orderedHeaders;
    this.multiIFR1HeadersArrTempArr = _.cloneDeep(orderedHeaders);
    
    this.usersList = this.multiWellIFR1ResultsHeaderArr
      .filter(header => header.Variable !== 'SerialNumber')
      .map(header => ({
        key: header.FriendlyName,
        title: header.FriendlyName,
        direction: header.Visible ? 'right' : 'left'
      }));
    
    this.showSearch = false;
    this.isMultiIFR1ResultsColumnVisible = false;
    this.isTransferChanged = false;
  }

  public getUserConfirmStatus(title: string, okText: string, cancelText: string, content: string): Observable<boolean> {
    let confirmStatus: boolean = false;
    return this._modalService.confirm(
      {
        nzTitle: title,
        nzContent: content,
        nzOkText: okText,
        nzCancelText: cancelText,
        nzClassName: 'confirm-popup',
        nzOnOk(): void {
          confirmStatus = true;
        },
        nzOnCancel(): void {
          confirmStatus = false;
        }
      }).afterClose.pipe(map(() => {
        return confirmStatus;
      }));
  }

  //Well Selector Column Options
  public isWellSelectorColumnOptionVisible: boolean = false;
  public currentWellSelectorTableType: string = '';

  onResizeWellSelector({ width }: NzResizeEvent, FriendlyName: string, direction: 'left' | 'right'): void {
    // Only update the specific table being resized
    if (direction === 'left') {
      this._multiIFR1JsonService.availableWellsHeaders = this._multiIFR1JsonService.availableWellsHeaders.map(header => {
        if (header.FriendlyName === FriendlyName) {
          return { ...header, ColumnWidth: width };
        }
        return header;
      });
    } else {
      this._multiIFR1JsonService.selectedWellsHeaders = this._multiIFR1JsonService.selectedWellsHeaders.map(header => {
        if (header.FriendlyName === FriendlyName) {
          return { ...header, ColumnWidth: width };
        }
        return header;
      });
    }
  }

  defaultWellSelectorColumnOptions() {
    this.getUserConfirmStatus('Reset To Default Column', 'Yes', 'No', 'Are you sure you want to reset to "Default" columns?').subscribe((confirmStatus: boolean) => {
      if (confirmStatus) {
        const defaultHeaders = this._multiIFR1JsonService.wellSelectorsHeaderDefaultArr;
        
        // Filter out SerialNumber and create headersList
        const allHeaders = defaultHeaders
          .filter(header => header.Variable !== 'SerialNumber')
          .map(header => ({
            key: header.columnKey,
            title: header.FriendlyName || 'Unknown Title',
            direction: header.Visible ? 'right' : 'left'
          }));
        
        const rightItems = allHeaders.filter(h => h.direction === 'right');
        const leftItems = allHeaders.filter(h => h.direction === 'left');
        leftItems.sort((a, b) => a.title.localeCompare(b.title));
        this._multiIFR1JsonService.headersList = [...leftItems, ...rightItems];

        // Reset the appropriate table's headers
        if (this.currentWellSelectorTableType === 'available') {
          this._multiIFR1JsonService.availableWellsHeaders = _.cloneDeep(defaultHeaders);
          this._multiIFR1JsonService.availableWellsHeadersTemp = _.cloneDeep(defaultHeaders);
          localStorage.removeItem('multiWellSelectorAvailableHeaders');
        } else {
          this._multiIFR1JsonService.selectedWellsHeaders = _.cloneDeep(defaultHeaders);
          this._multiIFR1JsonService.selectedWellsHeadersTemp = _.cloneDeep(defaultHeaders);
          localStorage.removeItem('multiWellSelectorSelectedHeaders');
        }
        
        this.checkWellSelectorTransferListModified();
      }
    });
    this.isTransferChanged = true;
  }

  openWellSelectorModal(tableType: string) {
    this.currentWellSelectorTableType = tableType;
    this.isWellSelectorColumnOptionVisible = true;
    
    // Load the appropriate headers based on table type
    const headers = tableType === 'available' 
      ? this._multiIFR1JsonService.availableWellsHeaders 
      : this._multiIFR1JsonService.selectedWellsHeaders;
    
    // Filter out SerialNumber and map headers
    const allHeaders = headers
      .filter(header => header.Variable !== 'SerialNumber')
      .map(header => ({
        key: header.columnKey,
        title: header.FriendlyName || 'Unknown Title',
        direction: header.Visible ? 'right' : 'left'
      }));
    
    // Separate and sort - left items alphabetically, right items maintain order
    const rightItems = allHeaders.filter(h => h.direction === 'right');
    const leftItems = allHeaders.filter(h => h.direction === 'left');
    leftItems.sort((a, b) => a.title.localeCompare(b.title));
    
    this._multiIFR1JsonService.headersList = [...leftItems, ...rightItems];
    
    // Update temp arrays
    if (tableType === 'available') {
      this._multiIFR1JsonService.availableWellsHeadersTemp = _.cloneDeep(this._multiIFR1JsonService.availableWellsHeaders);
    } else {
      this._multiIFR1JsonService.selectedWellsHeadersTemp = _.cloneDeep(this._multiIFR1JsonService.selectedWellsHeaders);
    }
    
    this.checkWellSelectorTransferListModified();
  }

  get exactlyOneSelectedWellColumn(): boolean {
    const selected = this._multiIFR1JsonService.headersList
      .filter(i => (i as any).direction === 'right' && (i as any).checked);
    return selected.length === 1;
  }

  moveWellColumnUp(): void {
    const list = this._multiIFR1JsonService.headersList;
    const rightItems = list.filter(i => (i as any).direction === 'right');
    const selected = rightItems.filter(i => (i as any).checked);
    if (selected.length !== 1) return;
    const idx = rightItems.findIndex(i => i['title'] === selected[0]['title']);
    if (idx <= 0) return;
    [rightItems[idx - 1], rightItems[idx]] = [rightItems[idx], rightItems[idx - 1]];
    const leftItems = list.filter(i => (i as any).direction === 'left');
    this._multiIFR1JsonService.headersList = [...leftItems, ...rightItems];
  }

  moveWellColumnDown(): void {
    const list = this._multiIFR1JsonService.headersList;
    const rightItems = list.filter(i => (i as any).direction === 'right');
    const selected = rightItems.filter(i => (i as any).checked);
    if (selected.length !== 1) return;
    const idx = rightItems.findIndex(i => i['title'] === selected[0]['title']);
    if (idx >= rightItems.length - 1) return;
    [rightItems[idx + 1], rightItems[idx]] = [rightItems[idx], rightItems[idx + 1]];
    const leftItems = list.filter(i => (i as any).direction === 'left');
    this._multiIFR1JsonService.headersList = [...leftItems, ...rightItems];
  }

  onChangeWellSelector(transferredList: TransferChange): void {
    this.isTransferChanged = transferredList.to.length > 0 || transferredList.from.length > 0;

    const headersList = this._multiIFR1JsonService.headersList;
    const movedTitles = new Set(transferredList.list.map((item: TransferItem) => item['title']));
    const existingRightItems = headersList.filter(
      i => (i as any).direction === 'right' && !movedTitles.has(i['title'])
    );
    
    transferredList.list.forEach((item: TransferItem) => {
      const index = headersList.findIndex(x => x['title'] === item['title']);
      if (index > -1) {
        (headersList[index] as any).direction = transferredList.to === 'right' ? 'right' : 'left';
      }
    });
    
    const leftItems = headersList.filter(i => (i as any).direction === 'left');
    leftItems.sort((a, b) => a.title.localeCompare(b.title));
    
    if (transferredList.to === 'right') {
      const newlyAdded = headersList.filter(i => (i as any).direction === 'right' && movedTitles.has(i['title']));
      this._multiIFR1JsonService.headersList = [...leftItems, ...existingRightItems, ...newlyAdded];
    } else {
      this._multiIFR1JsonService.headersList = [...leftItems, ...existingRightItems];
    }

    // Update temp arrays
    const tempArray = this.currentWellSelectorTableType === 'available'
      ? this._multiIFR1JsonService.availableWellsHeadersTemp
      : this._multiIFR1JsonService.selectedWellsHeadersTemp;

    transferredList.list.forEach((item: TransferItem) => {
      const index = tempArray.findIndex(x => x.FriendlyName === item['title']);
      if (index > -1) {
        tempArray[index].Visible = transferredList.to === 'right';
      }
    });

    this.checkWellSelectorTransferListModified();
  }

  checkWellSelectorTransferListModified(): void {
    // Compare current transfer list state against the default array (like runs component)
    const isModified = this._multiIFR1JsonService.wellSelectorsHeaderDefaultArr.some(original => {
      const listItem = this._multiIFR1JsonService.headersList.find(h => h['key'] === original.columnKey);
      return listItem && ((listItem as any).direction === 'right') !== original.Visible;
    });
    this.isWellSelectorTransferListModified.set(isModified);
  }

  onSearchToggleChange(value: boolean): void {
    if (!value) {
      this._multiIFR1JsonService.headersList = _.cloneDeep(this._multiIFR1JsonService.usersTempList);
    }
  }

  isWellSelectorColumDataValid(): boolean {
    const tempArray = this.currentWellSelectorTableType === 'available'
      ? this._multiIFR1JsonService.availableWellsHeadersTemp
      : this._multiIFR1JsonService.selectedWellsHeadersTemp;
    return tempArray?.some(header => header.Visible);
  }

  onSubmitWellSelectorColumOptions() {
    const headerArray = this.currentWellSelectorTableType === 'available'
      ? this._multiIFR1JsonService.availableWellsHeaders
      : this._multiIFR1JsonService.selectedWellsHeaders;

    // Get the selected (right side) items from headersList in their current order
    const rightItems = this._multiIFR1JsonService.headersList.filter(i => (i as any).direction === 'right');
    
    // Update visibility and order based on headersList
    headerArray.forEach(header => {
      if (header.Variable === 'SerialNumber') return; // Skip SerialNumber
      const itemInList = this._multiIFR1JsonService.headersList.find(i => i['key'] === header.columnKey);
      if (itemInList) {
        header.Visible = (itemInList as any).direction === 'right';
      }
    });

    // Reorder visible headers based on the order in rightItems
    const orderedHeaders: any[] = [];
    const serialNumberHeader = headerArray.find(h => h.Variable === 'SerialNumber');
    if (serialNumberHeader) orderedHeaders.push(serialNumberHeader);
    
    rightItems.forEach(item => {
      const header = headerArray.find(h => h.columnKey === item['key'] && h.Variable !== 'SerialNumber');
      if (header) orderedHeaders.push(header);
    });
    
    // Add remaining invisible headers
    headerArray.forEach(header => {
      if (!orderedHeaders.includes(header)) orderedHeaders.push(header);
    });

    // Update the header arrays with new order
    if (this.currentWellSelectorTableType === 'available') {
      this._multiIFR1JsonService.availableWellsHeaders = orderedHeaders;
      this._multiIFR1JsonService.availableWellsHeadersTemp = _.cloneDeep(orderedHeaders);
      // Save to localStorage
      const visibleHeaders = orderedHeaders
        .filter(header => header.Visible && header.columnKey)
        .map(header => ({ key: header.columnKey }));
      localStorage.setItem('multiWellSelectorAvailableHeaders', JSON.stringify(visibleHeaders));
    } else {
      this._multiIFR1JsonService.selectedWellsHeaders = orderedHeaders;
      this._multiIFR1JsonService.selectedWellsHeadersTemp = _.cloneDeep(orderedHeaders);
      // Save to localStorage
      const visibleHeaders = orderedHeaders
        .filter(header => header.Visible && header.columnKey)
        .map(header => ({ key: header.columnKey }));
      localStorage.setItem('multiWellSelectorSelectedHeaders', JSON.stringify(visibleHeaders));
    }

    this.showSearch = false;
    this.isWellSelectorColumnOptionVisible = false;
    this.isTransferChanged = false;
  }

  onCancelWellSelectorColumnOption() {
    const headerArray = this.currentWellSelectorTableType === 'available'
      ? this._multiIFR1JsonService.availableWellsHeaders
      : this._multiIFR1JsonService.selectedWellsHeaders;

    this.isWellSelectorColumnOptionVisible = false;
    this._multiIFR1JsonService.headersList = headerArray.map(header => ({
      key: header.columnKey,
      title: header.FriendlyName || 'Unknown Title',
      direction: header.Visible ? 'right' : 'left'
    }));
    
    // Reset temp arrays
    if (this.currentWellSelectorTableType === 'available') {
      this._multiIFR1JsonService.availableWellsHeadersTemp = _.cloneDeep(this._multiIFR1JsonService.availableWellsHeaders);
    } else {
      this._multiIFR1JsonService.selectedWellsHeadersTemp = _.cloneDeep(this._multiIFR1JsonService.selectedWellsHeaders);
    }
    
    this.showSearch = false;
    this.isTransferChanged = false;
    this.checkWellSelectorTransferListModified();
  }

  onLatitudeChange(event: Event) {
    let inputValue = event.toString();
    let latitudeString = FormatHelper.PreprocessGeographicString(inputValue, false);
    let lati = FormatHelper.ParseGeographicLongitude(latitudeString);
    if (this.getRoundValueByPrecision(this._latitudeInDecimal, 4) != this.getRoundValueByPrecision(lati, 4)) {
      this._latitudeInDecimal = lati;
    }
  }

  onLongitudeChange(event: Event) {
    let inputValue = event.toString();
    let longitudeString = FormatHelper.PreprocessGeographicString(inputValue, false);
    let longi = FormatHelper.ParseGeographicLongitude(longitudeString);

    if (this.getRoundValueByPrecision(this._longitudeInDecimal, 4) !== 
    this.getRoundValueByPrecision(longi, 4)) {
      if (longi * this._longitudeInDecimal < 0.0 && Math.abs(this._longitudeInDecimal) + Math.abs(longi) === 360.0) {
        return;
      }
      this._longitudeInDecimal = longi;
    }
  }

  getRoundValueByPrecision(value: number, precision: number): number {
    const factor = Math.pow(10, precision);
    return Math.round(value * factor) / factor;
  }

  public onCancelResultView(): void {
    this.isInputResultVisual = false;
    this.inputsShowMenu = false;
    this.isInputResultFullScreen = false;
  }

  public toggleInputResultFullScreen(): void {
    this.isInputResultFullScreen = !this.isInputResultFullScreen;
    setTimeout(() => this.cdr.detectChanges());
  }

  public onResultViewHeaderResize({ width }: NzResizeEvent, FriendlyName: string): void {
    this.inputIFR1BackCalcResultViewHeader = this.inputIFR1BackCalcResultViewHeader.map(header => {
      if (header.FriendlyName === FriendlyName) {
        return { ...header, ColumnWidth: `${width}` };
      } else {
        return header;
      }
    })
  }

private lastActiveTable: 'potential' | 'selected' | 'results' | 'inputs' | null = null;
private wasAllSelectedMap: Record<'potential'|'selected'|'results'|'inputs', boolean> = {
  potential: false,
  selected: false,
  results: false,
  inputs: false
};

  
onSelectRow(event: MouseEvent, rowData: any, rowIndex: number, selectedVariable: string, tableData: any, menuName?: string) {
  if (menuName) this[menuName] = false;

  this.lastActiveTable = selectedVariable === 'potentialResult' ? 'potential'
                      : selectedVariable === 'selectedResult' ? 'selected'
                      : selectedVariable === 'selectedResultTableHeader' ? 'results'
                      : 'inputs';

  if (event.ctrlKey) {
    const arr = (this as any)[selectedVariable] as any[] || [];
    const id = this.getIdForRow(selectedVariable, rowData);
    const idx = arr.findIndex(it => this.getIdForRow(selectedVariable, it) === id);
    if (idx > -1) {
      arr.splice(idx, 1);
      if (selectedVariable === 'potentialResult' || selectedVariable === 'selectedResult') {
        const master = selectedVariable === 'potentialResult' ? this.potentialWells : this.selectedWells;
        const mIdx = master?.findIndex?.((w: any) => w?.well?.Id === id) ?? -1;
        if (mIdx > -1) master[mIdx].checked = false;
      }
    } else {
      arr.push(rowData);
      if (selectedVariable === 'potentialResult' || selectedVariable === 'selectedResult') {
        const master = selectedVariable === 'potentialResult' ? this.potentialWells : this.selectedWells;
        const mIdx = master?.findIndex?.((w: any) => w?.well?.Id === id) ?? -1;
        if (mIdx > -1) master[mIdx].checked = true;
      }
    }
    (this as any)[selectedVariable] = arr;
    this.cdr.detectChanges();
  } else {
    this.contextMenuService.selectRow(event, rowData, rowIndex, tableData);
    (this as any)[selectedVariable] = this.contextMenuService.getSelectedData();
  }
  this.hideMenu();
}
private getIdForRow(varName: string, row: any): any {
  if (!row) return null;
  if (varName === 'potentialResult' || varName === 'selectedResult') return row?.well?.Id ?? row?.Id ?? JSON.stringify(row);
  if (varName === 'selectedResultTableHeader') return row?.wellName ?? JSON.stringify(row);
  return row?.Id ?? JSON.stringify(row);
}

  clearSelection(selectedVariable: string): void {
    this[selectedVariable] = [];
  }

  isSelected(rowData: any, selectedVariable: string): boolean {
    return this[selectedVariable].includes(rowData);
  }


  onRightClick(event: MouseEvent, rowData: any, rowIndex: number, selectedVariable: string, tableData: any, menuName?: string) {
    const targetElement = event?.target as HTMLElement;
    if (event) {
      event.preventDefault();
      event.stopPropagation();
      if (this[selectedVariable] && this[selectedVariable].length <= 1 && rowData) {
        this.contextMenuService.selectRow(event, rowData, rowIndex, tableData);
        this[selectedVariable] = this.contextMenuService.getSelectedData();
      }
      this.contextMenuService.openMenu(event);

      if (menuName == 'resultsShowMenu') {
        this[menuName] = true;
        this.inputsShowMenu = false
        this.availableWellShowMenu = false;
        this.selectedWellShowMenu = false;
      }
      else if (menuName == 'inputsShowMenu') {
        this[menuName] = true;
        this.resultsShowMenu = false;
        this.availableWellShowMenu = false;
        this.selectedWellShowMenu = false;
      }
      else if (menuName == 'selectedWellShowMenu') {
        this[menuName] = true;
        this.resultsShowMenu = false;
        this.inputsShowMenu = false
        this.availableWellShowMenu = false;
      }
      else if (menuName == 'availableWellShowMenu') {
        this[menuName] = true;
        this.resultsShowMenu = false;
        this.inputsShowMenu = false
        this.selectedWellShowMenu = false;
      }
      this.menuPosition = this.contextMenuService.menuPosition;
    }
  }
  public availableWellShowMenu : boolean = false;
  public selectedWellShowMenu : boolean = false;
  public resultsShowMenu : boolean = false;
  public inputsShowMenu : boolean = false;
  hideMenu() {
    this.contextMenuService.closeMenu();
    this.resultsShowMenu = false;
    this.inputsShowMenu = false;
  }

  copyResults(withPrecision: boolean, headerName: string) {
    const headers = this.multiWellIFR1ResultsHeaderArr;
    const data = this.buildClipboardData(this.selectedResultTableHeader, headers, withPrecision, (item, i, variable) => {
      if (variable === 'SerialNumber') return i + 1;
      if (variable === 'wellName') return item.wellName;
      if (variable === 'inputs') return item.output?.inputs?.length ?? '';
      if (variable in item) return item[variable];
      if (item.output && variable in item.output) return item.output[variable];
      return '';
    });
    this.copyToClipboard(data);
    this.resultsShowMenu = false;
  }

  copyResultView(withPrecision: boolean, headerName: string) {
    const headers = this.inputIFR1BackCalcResultViewHeader;
    const data = this.buildClipboardData(this.selectedResultViewData, headers, withPrecision, (item, i, variable) => {
      if (variable === 'SerialNumber') return i + 1;
      return item[variable];
    });
    this.copyToClipboard(data);
    this.inputsShowMenu = false;
  }

  copyMultiWell(withPrecision: boolean, headerName: string, dir: string) {
    const headers = dir === 'left' 
      ? this._multiIFR1JsonService.availableWellsHeaders 
      : this._multiIFR1JsonService.selectedWellsHeaders;
    const dataSource = dir === 'left' ? this.potentialResult : this.selectedResult;
    const data = this.buildClipboardData(dataSource, headers, withPrecision, (item, i, variable) => {
      if (variable === 'SerialNumber') return i + 1;
      if (variable === 'distance') return item.distance;
      if (variable === 'Latitude') return this.stringLatitude;
      if (variable === 'Longitude') return this.stringLongitude;
      if (item.well && variable in item.well) return item.well[variable];
      return '';
    });
    this.copyToClipboard(data);
    if (dir === 'left') {
      this.availableWellShowMenu = false;
    } else {
      this.selectedWellShowMenu = false;
    }
  }

  isCopyOrFullPrecisionEnabled(): boolean {
    return this.selectedResultTableHeader?.length === 0;
  }

  isCopyOrFullPrecisionResultViewEnabled(): boolean {
    return this.selectedResultViewData?.length === 0;
  }

  isCopyOrFullPrecisionavailableWellEnabled(): boolean {
    return this.potentialResult?.length === 0;
  }

  isCopyOrFullPrecisionselectedWellEnabled(): boolean {
    return this.selectedResult?.length === 0;
  }

  private buildClipboardData(
    dataSource: any[],
    headers: any[],
    withPrecision: boolean,
    customValueGetter: (item: any, i: number, variable: string) => any
  ): string {
    const visibleHeaders = headers.filter(header => header.Visible);
    const headerRow = visibleHeaders.map(header =>
      header.UnitName ? `${header.FriendlyName} (${header.UnitName})` : header.FriendlyName
    ).join('\t');
  
    const rows = dataSource.map((item, i) =>
      visibleHeaders.map(header => {
        const value = customValueGetter(item, i, header.Variable);
        return this.formatValue(header, value, withPrecision);
      }).join('\t')
    ).join('\n');
  
    return `${headerRow}\n${rows}`;
  }

  private formatValue(header: any, value: any, withPrecision: boolean): string {
    if (value === null || value === undefined) return '';
  
    if (header.EnumName) {
      return this[header.EnumName][value] || '';
    }
  
    if (header.FormatType !== undefined && typeof value === 'number' && withPrecision) {
      if (header.FormatType === 0) return Math.round(value).toString();
      return value.toFixed(header.FormatType);
    }
  
    if (header.IsDateFormat) {
      return this._internalUserCommonService.formatDateToDDMMMYY(value) || '';
    }
  
    return value;
  }

  private copyToClipboard(data: string) {
    navigator.clipboard.writeText(data)
      .then(() => {
        this._notification.success('', 'copied to clipboard', {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
      })
      .catch(() => {
        this._notification.error('', 'Failed to copy to clipboard', {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
      });
  }
public onHeaderClick(directionOrTable: string, variable: string): void {
  if (!this.isActiveTab || variable !== 'SerialNumber') return;
  const tableKey: 'potential'|'selected'|'results'|'inputs' =
    directionOrTable === 'left' ? 'potential' :
    directionOrTable === 'right' ? 'selected' :
    directionOrTable === 'results' ? 'results' : 'inputs';
  const cfg = {
    potential: {
      list: this.potentialWells,
      selected: 'potentialResult'
    },
    selected: {
      list: this.selectedWells,
      selected: 'selectedResult'
    },
    results: {
      list: this.results,
      selected: 'selectedResultTableHeader'
    },
    inputs: {
      list: this.inputIFR1BackCalcResult?.output?.inputs,
      selected: 'selectedResultViewData'
    }
  }[tableKey];
  if (!cfg?.list?.length) return;
  const selectedArr = this[cfg.selected] ?? [];
  const allSelected = selectedArr.length === cfg.list.length;
  this[cfg.selected] = allSelected ? [] : [...cfg.list];
  this.wasAllSelectedMap[tableKey] = !allSelected;
  cfg.list.forEach(i => ('checked' in i) && (i.checked = !allSelected));
  this.lastActiveTable = tableKey;
  this.cdr.detectChanges();
}
}
