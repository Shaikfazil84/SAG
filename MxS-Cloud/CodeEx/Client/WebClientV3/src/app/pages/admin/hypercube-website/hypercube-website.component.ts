import { ChangeDetectorRef, Component, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { FormsModule, ReactiveFormsModule, UntypedFormBuilder, UntypedFormGroup, Validators } from '@angular/forms';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { NzResizableModule, NzResizeEvent } from 'ng-zorro-antd/resizable';
import { NzTableComponent, NzTableModule, NzTableQueryParams } from 'ng-zorro-antd/table';
import { Subject, catchError, debounceTime, distinctUntilChanged, of, takeUntil } from 'rxjs';
import { Hypercube } from 'src/app/models/Admin/Hypercube';
import * as _ from 'lodash';
import { v4 as guid } from 'uuid';
import axios, { AxiosInstance, AxiosResponse } from 'axios';
import { CommonService } from 'src/app/services/common.service';
import { CommunicationService } from 'src/app/services/communication.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { CommonModule } from '@angular/common';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzDividerModule } from 'ng-zorro-antd/divider';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { AdminJsonService } from 'src/app/services/admin-json.service';
import { NzPageHeaderModule } from 'ng-zorro-antd/page-header';
import { NzDatePickerModule } from 'ng-zorro-antd/date-picker';
import { NzToolTipModule } from 'ng-zorro-antd/tooltip';
import { DraggableModalDirective } from '../../../directives/draggable-modal.directive';

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

interface ExternalWebRequest {
  Url: string | null;
  UserName: string | null;
  Password: string | null;
  ProxyUserName: string;
  ProxyPassword: string;
  ProxyDomain: string;
  ProxyUrl: string;
  Timeout: number;
}

@Component({
  selector: 'app-hypercube-website',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, NzInputModule, NzTableModule, NzResizableModule, NzButtonModule, NzPopconfirmModule, NzToolTipModule,
    NzFormModule, NzSelectModule, NzDividerModule, FormsModule, NzModalModule,NzButtonModule,NzIconModule,NzPageHeaderModule,NzDatePickerModule,DraggableModalDirective],
  templateUrl: './hypercube-website.component.html',
  styleUrl: './hypercube-website.component.less'
})

export class HypercubeWebsiteComponent implements OnInit, OnDestroy {

  public LatitudeRegEx: string = 'latitude=([-+]?[0-9]*\\.?[0-9]*)';
  public LongitudeRegEx: string = 'longitude=([-+]?[0-9]*\\.?[0-9]*)';
  public DepthRegEx: string = 'depth=([-+]?[0-9]*\\.?[0-9]*)';
  public DateRegEx: string = 'date=([-+]?[0-9]*\\.?[0-9]*)';

  public hyperCubeForm: UntypedFormGroup;
  // public hyperCubeData: Hypercube[] = [];
  // public hyperCubeRawData: Hypercube[] = [];
  private binaryData: Uint8Array | null = null;
  public selectedHypercubeSiteData: Hypercube[] = [];
  private static _httpClient: AxiosInstance | null = null;
  private destroy$ = new Subject<boolean>();
  @ViewChild('virtualTable', { static: false }) nzTableComponent?: NzTableComponent<any>;

  public selectedWell: string;
  public searchText: string = '';
  public sortColumn: string | null = null;
  public sortOrder: string | null = null;
  public precondarr: Array<any> = Array<any>()
  public pinnedWellListArr: Array<any> = Array<any>();
  public HyperCubeWebsiteModalTitle: string = 'Add HyperCube WebSite Info'

  public maxLatitudeValue: number;
  public minLongitudeValue: number;
  public maxLongitudeValue: number;
  public minLatitudeValue: number;
  public lastDeletedMaxDepth: number | null = null;
  public lastDeletedMinDepth: number | null = null;
  public lastSelectedRow: number | null = null;

  public selectedRow: any;
  public minDepthValue: any;
  public maxDepthValue: any;
  public selectedTemplateEvent: any;
  // public hyperCubeHeaders: any = [];
  
  public addNewData: boolean = false;
  public isGeoDecimal: boolean = false;
  public showAddTemplate: boolean = false;
  public showHyperCubeModal: boolean = false;

  constructor(
    public _internalUserCommonService: InternalUserCommonService,
    private _communicationService: CommunicationService,
    private fb: UntypedFormBuilder,
    private _notification: NzNotificationService,
    private cdr: ChangeDetectorRef,
    private _commonService: CommonService,
    public _adminJsonService: AdminJsonService,
  ) {
    if (_internalUserCommonService.internalUserdashboardCardCount > 0) {
      this._internalUserCommonService.internalWellListArr.forEach(element => {
        if (element.isAddToDashboardBtnDisable) {
          this.pinnedWellListArr.push({ label: element.Name, wellId: element.Id });
        }
      });
      if (this.pinnedWellListArr.length > 0) {
        this.selectedWell = this.pinnedWellListArr[0].wellId;
      }
    }
    // this._communicationService.getAdminHeaders("HyperCubeHeaders").subscribe((data => {
    //   this.hyperCubeHeaders = data;
    // }))
    // this.getHyperCubeWebsite();
  }

  ngOnInit(): void {
    this.hyperCubeForm = this.initHyperCubeForm();
    // this.hyperCubeForm.get('MinDepth').valueChanges
    //   .pipe(
    //     debounceTime(700), // Adjust debounce time as needed
    //     distinctUntilChanged()
    //   )
    //   .subscribe(value => {
    //     if (value !== null && value !== '') {
    //       const formattedValue = parseFloat(value).toFixed(3);
    //       this.hyperCubeForm.controls['MinDepth'].setValue(formattedValue, { emitEvent: false });
    //     }
    //   });
    // this.hyperCubeForm.get('MaxDepth').valueChanges
    //   .pipe(
    //     debounceTime(700), // Adjust debounce time as needed
    //     distinctUntilChanged()
    //   )
    //   .subscribe(value => {
    //     if (value !== null && value !== '') {
    //       const formattedValue = parseFloat(value).toFixed(3);
    //       this.hyperCubeForm.controls['MaxDepth'].setValue(formattedValue, { emitEvent: false });
    //     }
    //   });
  }

  private initHyperCubeForm() {
    const form = this.fb.group({
      HypercubeSiteName: ["", Validators.required],
      Websiteurl: ["", [Validators.required, Validators.pattern(/^https?:\/\/(www\.)?[\da-z.-]+\.[a-z.]{2,6}(\/[\w .-]*)*\/?$/i)]],
      Username: ["", Validators.required],
      Password: ["", Validators.required],
      SiteStatus: ['Active'],
      MinDate: [""],
      MaxDate: [""],
      MinDepth: ["", [Validators.pattern('^[0-9]*$')]],
      MaxDepth: ["", [Validators.pattern('^[0-9]*$')]],
      MinLatitude: ["", [Validators.pattern('^[0-9]*$')]],
      MaxLatitude: ["", [Validators.pattern('^[0-9]*$')]],
      MinLongitude: ["", [Validators.pattern('^[0-9]*$')]],
      MaxLongitude: ["", [Validators.pattern('^[0-9]*$')]],

    })
    this.minLatitudeValue = null;
    this.maxLatitudeValue = null;
    this.minLongitudeValue = null;
    this.maxLongitudeValue = null;
    this.minDepthValue = null;
    this.maxDepthValue = null;
    return form;
  }

  public search(event: Event, key: string, rawVariable: any, variable: any): void {
    rawVariable = this._adminJsonService.hyperCubeRawData;
    variable = this._adminJsonService.hyperCubeData;
    variable = [...rawVariable];
    this.searchText = (event.target as HTMLInputElement).value;
    this._adminJsonService.hyperCubeData = variable.filter(data => {
      const keyValue = data[key];
      return keyValue && keyValue.toLowerCase().includes(this.searchText.toLowerCase());
    });
  }

  onAddBtn() {
    this.HyperCubeWebsiteModalTitle = 'Add HyperCube WebSite Info'
    this.showHyperCubeModal = true;
    this.selectedRow = false;
  }

  handleModalCancel(modal: string, form?: string) {
    this.showHyperCubeModal = false;
    this.addNewData = false
    if (this.hyperCubeForm) {
      this.hyperCubeForm.reset();
    }
  }

  async GetHypercubeRange(form: any): Promise<void> {
    let payload: any = {};
    payload.HypercubeSiteName = this.hyperCubeForm.controls["HypercubeSiteName"].value
    payload.Websiteurl = this.hyperCubeForm.controls["Websiteurl"].value;
    payload.Username = this.hyperCubeForm.controls["Username"].value
    payload.Password = this.hyperCubeForm.controls["Password"].value;
    payload.SiteStatus = this.hyperCubeForm.controls["SiteStatus"].value
    const response = HypercubeWebsiteComponent.GetWebpageResponseAsync(this.CreateRequest(payload), "text/html");
    this.ParseHypercubeRangeResponse(payload, response);
  }

  CreateRequest(payload: any): ExternalWebRequest {
    const proxyUrl = payload?.Value?.SelectedApiServerSettings?.ProxyUrl || "";
    return {
      Url: payload.Websiteurl || "",
      UserName: payload?.Username || "",
      Password: payload?.Password || "",
      ProxyUrl: proxyUrl,
      ProxyUserName: "",
      ProxyPassword: "",
      ProxyDomain: "",
      Timeout: 0
    };
  }

  static async GetWebpageResponseAsync(parameters: ExternalWebRequest, contentType: string = ""): Promise<string> {
    const client = this.GetHttpClient(parameters);
    const headers: any = {};
    if (contentType) {
      headers['Content-Type'] = contentType;
    }
    headers['Authorization'] = `Basic ${btoa(`${parameters.UserName}:${parameters.Password}`)}`;
    try {
      const response: AxiosResponse = await client.get(parameters.Url, { headers });
      return response.data;
    } catch (error) {
      throw new Error(`Error fetching data: ${error.message}`);
    }
  }

  ParseHypercubeRangeResponse(payload: any, response: any): void {
    if (!response) {
      const responseLines = response.split('\n');
      const lines = responseLines.filter(t => t.includes('Coordinates'));
      if (lines.length > 0) {
        const firstLine = lines[0];
        const lastLine = lines[lines.length - 1];
        payload.MinLatitude = this.GetValuefromHtmlParsedAttributes(this.LatitudeRegEx, firstLine);
        payload.MinLongitude = this.GetValuefromHtmlParsedAttributes(this.LongitudeRegEx, firstLine);
        payload.MaxLatitude = this.GetValuefromHtmlParsedAttributes(this.LatitudeRegEx, lastLine);
        payload.MaxLongitude = this.GetValuefromHtmlParsedAttributes(this.LongitudeRegEx, lastLine);
        payload.MinDepth = this.GetValuefromHtmlParsedAttributes(this.DepthRegEx, firstLine);
        payload.MaxDepth = this.GetValuefromHtmlParsedAttributes(this.DepthRegEx, lastLine);
        const MinDate = this.GetValuefromHtmlParsedAttributes(this.DateRegEx, firstLine);
        const MaxDate = this.GetValuefromHtmlParsedAttributes(this.DateRegEx, lastLine);
        payload.MinDate = this.ConvertFromJulian(Math.round(MinDate));
        payload.MaxDate = this.ConvertFromJulian(Math.round(MaxDate));
      }
      else {
        //  this._messageService.Show("Unable to get HypercubeRange from BGS Hypercube. Please check the Url/Credentials provided.");
      }
    }
    else {
      this._notification.error('', 'Unable to get HypercubeRange from BGS Hypercube. Please check the Url/Credentials provided.', {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 5000,
      });
      return;
    }
  }

  private static GetHttpClient(parameters: ExternalWebRequest): AxiosInstance {
    if (!this._httpClient) {
      this._httpClient = axios.create({
        timeout: parameters.Timeout || 0,
        proxy: false
      });

      if (parameters.ProxyUrl) {
        const proxyConfig: any = {
          host: parameters.ProxyUrl
        };

        if (parameters.ProxyUserName) {
          proxyConfig.auth = {
            username: parameters.ProxyUserName,
            password: parameters.ProxyPassword || ''
          };
        }

        this._httpClient.defaults.proxy = proxyConfig;
      }
    }
    return this._httpClient;
  }

  GetValuefromHtmlParsedAttributes(regexPattern: string, lineText: string): number {
    const regex = new RegExp(regexPattern);
    const match = regex.exec(lineText);
    if (match && match.length === 2) {
      const matchedValue = match[1];
      const values = matchedValue.split('=');
      if (values && values.length === 2) {
        return parseFloat(values[1]);
      }
    }
    return 0;
  }

  ConvertFromJulian(mjd: number): Date {
    let a = mjd + 2468570;
    let b = Math.floor((4 * a) / 146097);
    a = a - Math.floor((146097 * b + 3) / 4);
    let c = Math.floor((4000 * (a + 1) / 1461001));
    a = a - Math.floor((1461 * c) / 4) + 31;
    let d = Math.floor((80 * a) / 2447);
    const Day = a - Math.floor((2447 * d) / 80);
    a = Math.floor(d / 11);
    const Month = d + 2 - 12 * a;
    const Year = 100 * (b - 49) + c + a;
    return new Date(Year, Month - 1, Day);
  }

  // convertToDepth(event: any, controlName: string) {
  //   const inputValue = event.target.value;
  //   const control = this.hyperCubeForm.get(controlName);

  //   if (inputValue.trim() === '') {
  //     control?.setErrors({ required: true });
  //   } else {
  //     const value = parseFloat(inputValue);
  //     if (!isNaN(value)) {
  //       const formattedValue = this.formatDepth(value);
  //       control?.setValue(formattedValue, { emitEvent: false });
  //       control?.setErrors(null);
  //     } else {
  //       control?.setErrors({ pattern: true });
  //     }
  //   }
  // }

originalValues: { [key: string]: any } = {};
convertToDepth(event: any, controlName: string) {
  const inputValue = event.target.value;
  const control = this.hyperCubeForm.get(controlName);
  if (!control) return;
  if (inputValue.trim() === '') {
    control.setErrors({ required: true });
    control.setValue(this.originalValues[controlName], { emitEvent: false });
  } else {
    const value = parseFloat(inputValue);
    if (!isNaN(value)) {
      const formattedValue = this.formatDepth(value);
      control.setValue(formattedValue, { emitEvent: false });
      control.setErrors(null);
      this.originalValues[controlName] = formattedValue;
    } else {
      control.setErrors({ pattern: true });
      control.setValue(this.originalValues[controlName], { emitEvent: false });
    }
  }
}

onFocus(controlName: string) {
  const control = this.hyperCubeForm.get(controlName);
  if (control) {
    this.originalValues[controlName] = control.value;
  }
}

  formatDepth(value: number): string {
    return value.toFixed(3);
  }

  // convertToLatitude(event: any, controlName: string) {
  //   const inputValue = event.target.value.trim();
  //   const latValue = parseFloat(inputValue);
  //   let adjustedLatValue;
  //   if (latValue > 90) {
  //     adjustedLatValue = 0;
  //   } else if (latValue < -90) {
  //     adjustedLatValue = 0;
  //   } else {
  //     adjustedLatValue = latValue;
  //   }
  //   if (controlName === 'MinLatitude') {
  //     this.minLatitudeValue = adjustedLatValue;
  //   } else if (controlName === 'MaxLatitude') {
  //     this.maxLatitudeValue = adjustedLatValue;
  //   }
  //   const showError = isNaN(latValue);
  //   const formattedLatValue = this.formatLatitude(adjustedLatValue);
  //   this.hyperCubeForm.get(controlName)?.setValue(formattedLatValue, { emitEvent: false });
  //   this.hyperCubeForm.get(controlName)?.setErrors(showError ? { required: true } : null);
  // }
  previousMinLatitudeValue: number | null = null;
  previousMaxLatitudeValue: number | null = null;
  
  convertToLatitude(event: any, controlName: string) {
      const inputValue = event.target.value.trim();
      const latValue = parseFloat(inputValue);
      let adjustedLatValue;
      if (this.previousMinLatitudeValue === null && controlName === 'MinLatitude') {
          this.previousMinLatitudeValue = this.minLatitudeValue;
      }
      if (this.previousMaxLatitudeValue === null && controlName === 'MaxLatitude') {
          this.previousMaxLatitudeValue = this.maxLatitudeValue;
      }
      if (isNaN(latValue) || inputValue === '') {
          adjustedLatValue = controlName === 'MinLatitude' ? this.previousMinLatitudeValue : this.previousMaxLatitudeValue;
      } else {
          if (latValue > 90) {
              adjustedLatValue = 0;
          } else if (latValue < -90) {
              adjustedLatValue = 0;
          } else {
              adjustedLatValue = latValue;
          }
      }
      if (controlName === 'MinLatitude') {
          this.minLatitudeValue = adjustedLatValue;
      } else if (controlName === 'MaxLatitude') {
          this.maxLatitudeValue = adjustedLatValue;
      }
      const showError = isNaN(latValue);
      const formattedLatValue = this.formatLatitude(adjustedLatValue);
      this.hyperCubeForm.get(controlName)?.setValue(formattedLatValue, { emitEvent: false });
      this.hyperCubeForm.get(controlName)?.setErrors(showError ? { required: true } : null);
  }
  
  // convertToLongitude(event: any, controlName: string) {
  //   const inputValue = event.target.value.trim();
  //   const longValue = parseFloat(inputValue);
  //   let adjustedLongValue
  //   if (longValue < -180 || longValue > 300) {
  //     adjustedLongValue = null;
  //   } else if (longValue >= 240) {
  //     adjustedLongValue = -120
  //   } else if (longValue >= 180) {
  //     adjustedLongValue = -179
  //   } else if (longValue >= 180.3) {
  //     adjustedLongValue = -179.41
  //   }
  //   else {
  //     adjustedLongValue = longValue
  //   }
  //   if (controlName === 'MinLongitude') {
  //     this.minLongitudeValue = adjustedLongValue;
  //   } else if (controlName === 'MaxLongitude') {
  //     this.maxLongitudeValue = adjustedLongValue;
  //   }
  //   const showError = isNaN(longValue);
  //   const formattedLongValue = this.formatLongitude(adjustedLongValue);
  //   this.hyperCubeForm.get(controlName)?.setValue(formattedLongValue, { emitEvent: false });
  //   this.hyperCubeForm.get(controlName)?.setErrors(showError ? { required: true } : null);
  // }

previousMinLongitudeValue: number | null = null;
previousMaxLongitudeValue: number | null = null;

convertToLongitude(event: any, controlName: string) {
    const inputValue = event.target.value.trim();
    const longValue = parseFloat(inputValue);
    let adjustedLongValue;
    if (this.previousMinLongitudeValue === null && controlName === 'MinLongitude') {
        this.previousMinLongitudeValue = this.minLongitudeValue;
    }
    if (this.previousMaxLongitudeValue === null && controlName === 'MaxLongitude') {
        this.previousMaxLongitudeValue = this.maxLongitudeValue;
    }
    if (isNaN(longValue) || inputValue === '') {
        adjustedLongValue = controlName === 'MinLongitude' ? this.previousMinLongitudeValue : this.previousMaxLongitudeValue;
    } else {
        if (longValue < -180 || longValue > 300) {
            adjustedLongValue = null;
        } else if (longValue >= 240) {
            adjustedLongValue = -120;
        } else if (longValue >= 180) {
            adjustedLongValue = -179;
        } else if (longValue >= 180.3) {
            adjustedLongValue = -179.41;
        } else {
            adjustedLongValue = longValue;
        }
    }
    if (controlName === 'MinLongitude') {
        this.minLongitudeValue = adjustedLongValue;
    } else if (controlName === 'MaxLongitude') {
        this.maxLongitudeValue = adjustedLongValue;
    }
    const showError = isNaN(longValue);
    const formattedLongValue = this.formatLongitude(adjustedLongValue);
    this.hyperCubeForm.get(controlName)?.setValue(formattedLongValue, { emitEvent: false });
    this.hyperCubeForm.get(controlName)?.setErrors(showError ? { required: true } : null);
}


  public onSaveHyperCube(form: string) {
    const hypercubeSiteName = this.hyperCubeForm.controls["HypercubeSiteName"].value;
    const username = this.hyperCubeForm.controls["Username"].value

    if (!hypercubeSiteName.trim(' ') || !username.trim(' ')) {
      this._notification.error('', `Please enter the valid 'HyperCube Details'`, {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 5000,
      });
      return;
    }

    if (this.minLatitudeValue > 90 || this.maxLatitudeValue > 90 || this.minLongitudeValue > 300 || this.maxLongitudeValue > 300) {
      this._notification.error('', `Please enter valid latitude and longitude values`, {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 5000,
      });
      return;
    }

    if (this.maxLatitudeValue < this.minLatitudeValue || this.maxLongitudeValue < this.minLongitudeValue) {
      this._notification.error('', `Plesae enter the valid latitude and longitude values`, {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 5000,
      });
      return;
    }
    const websiteUrlPattern = /^https?:\/\/(www\.)?[\da-z.-]+\.[a-z.]{2,6}(\/[\w .-]*)*\/?$/i;
    if (!websiteUrlPattern.test(this.hyperCubeForm.controls["Websiteurl"].value)) {
      this._notification.error('Invalid URL', 'Please enter the valid WebSite URL', {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 5000,
      });
      return;
    }
    this.hyperCubeForm.controls["MinLongitude"].setValue(this.minLongitudeValue)
    this.hyperCubeForm.controls["MaxLongitude"].setValue(this.maxLongitudeValue)
    this.hyperCubeForm.controls["MinLatitude"].setValue(this.minLatitudeValue)
    this.hyperCubeForm.controls["MaxLatitude"].setValue(this.maxLatitudeValue)

    const payload = this.OnSaveFormData(form);
    // Check and set date 
    const minDateControl = this.hyperCubeForm.get('MinDate');
    const maxDateControl = this.hyperCubeForm.get('MaxDate');
    const minDate = minDateControl.value;
    const maxDate = maxDateControl.value;

    if (!minDate) {
      minDateControl.setValue(null);
    }
    if (!maxDate) {
      maxDateControl.setValue(null);
    }
    this.hyperCubeForm.controls["MinDate"].setValue(minDate);
    this.hyperCubeForm.controls["MaxDate"].setValue(maxDate);

    if (minDate && maxDate && new Date(minDate) > new Date(maxDate)) {
      maxDateControl.setErrors({ 'InvalidDateRange': true });
      this._notification.error('Invalid Date Range', 'Please enter a valid Min date and Max date', {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 5000,
      });
      return;
    }
    //Depth
    const minDepthControl = this.hyperCubeForm.get('MinDepth');
    const maxDepthControl = this.hyperCubeForm.get('MaxDepth');
    const mindepth = minDepthControl.value;
    const maxdepth = minDepthControl.value;

    if (minDepthControl && maxDepthControl) {
      const minDepth = parseFloat(minDepthControl.value);
      const maxDepth = parseFloat(maxDepthControl.value);

      if (!isNaN(minDepth) && !isNaN(maxDepth) && minDepth > maxDepth) {
        maxDepthControl.setErrors({ 'InvalidDepth': true });
        this._notification.error('Invalid Depth', 'Please enter valid Min Depth and Max Depth', {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 5000,
        });
        return;
      }
      if ((minDepthControl.value === null && maxDepthControl.value === null) || (!isNaN(minDepth) && !isNaN(maxDepth))) {
        loadingServiceShow(1, 'addwellbtn', true, `Updating HyperCube WebSite`);
        this._communicationService.addHyperCube(payload).subscribe((Data: any) => {
          this.searchText = '';
          this._adminJsonService.getHyperCubeWebsite();
          this.showhyperCubeMessage();
          loadingServiceHide('addwellbtn');
          this.showHyperCubeModal = false;
        }, (err) => {
          this._internalUserCommonService.errorHandeling(err)
        })
        if (this.hyperCubeForm) {
          this.hyperCubeForm = this.initHyperCubeForm();
        }
        return;
      }
      if ((isNaN(minDepth) && minDepthControl.value !== '') || (isNaN(maxDepth) && maxDepthControl.value !== '')) {
        maxDepthControl.setErrors({ 'InvalidDepth': true });
        this._notification.error('Invalid Depth', 'Please enter valid numeric values for Min Depth and Max Depth', {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 5000,
        });
        return;
      }
    }

    if (this.selectedRow && 'MinDepth' in this.selectedRow && 'MaxDepth' in this.selectedRow) {
      if (minDepthControl.value === null || maxDepthControl.value === null) {
        // If new values are null, retain previous depth values
        this.minDepthValue = this.selectedRow['MinDepth'];
        this.maxDepthValue = this.selectedRow['MaxDepth'];
      }
    }

    this.hyperCubeForm.controls["MinDepth"].setValue(this.minDepthValue)
    this.hyperCubeForm.controls["MaxDepth"].setValue(this.maxDepthValue)

    if (!mindepth) {

      this.hyperCubeForm.controls["MinDepth"].setValue(this.minDepthValue)
    }
    else if (!maxdepth) {
      this.hyperCubeForm.controls["MaxDepth"].setValue(this.maxDepthValue)
    }

    loadingServiceShow(1, 'addwellbtn', true, `Updating HyperCube WebSite`);
    this._communicationService.addHyperCube(payload).subscribe((Data: any) => {
      this.searchText = '';
      this._adminJsonService.getHyperCubeWebsite();
      this.showhyperCubeMessage();
      loadingServiceHide('addwellbtn');
      this.showHyperCubeModal = false;
    }, (err) => {
      this._internalUserCommonService.errorHandeling(err)
    })
    if (this.hyperCubeForm) {
      this.hyperCubeForm = this.initHyperCubeForm();
      this.selectedRow = [];
      this.minLatitudeValue = null;
      this.maxLatitudeValue = null;
      this.minLongitudeValue = null;
      this.maxLongitudeValue = null;
      this.minDepthValue = null;
      this.maxDepthValue = null;
    }
    this.showAddTemplate = false
  }

  public showhyperCubeMessage() {
    this._notification.success('', 'HyperCube WebSite Added Successfully', {
      nzClass: 'notification-class',
      nzPlacement: 'topRight',
      nzDuration: 5000,
    });
  }

  private OnSaveFormData(form: string) {
    const controls = this[form].controls;
    const currentDate = new Date();
    const iso8601String = currentDate.toISOString();
    const id = this.selectedRow ? this.selectedRow.Id : guid();
    let payload = {
      ...this.selectedRow,
      Id: id,
      LastEditedBy: this._commonService.userInfo.email.toLowerCase(),
      LastEditedTime: iso8601String,
    };
    if (this.addNewData) {
      payload["CreatedBy"] = this._commonService.userInfo.email.toLowerCase();
    }

    Object.keys(controls).forEach(key => {
      payload[key] = controls[key].value;
    });
    return payload;

  }

  // public getHyperCubeWebsite() {
  //   this.fetchData("/BgsHyperCube/GetHyperCubeWebSites/{showActiveOnly}", (data: Hypercube[]) => {
  //     this.hyperCubeData = data;
  //     this.hyperCubeRawData = data;
  //   });
  // }

  // private fetchData(endpoint: string, successCallback: (data: any) => void) {
  //   loadingServiceShow(1, 'addwellbtn', true, 'Fetching HyperCube WebSite');
  //   this._communicationService.getAdminData(endpoint).pipe(
  //     catchError(error => {
  //       loadingServiceHide('addwellbtn');
  //       this._notification.error('', error.message, {
  //         nzClass: 'notification-class',
  //         nzPlacement: 'topRight',
  //         nzDuration: 2000,
  //       });
  //       return of(null);
  //     })
  //   ).subscribe(response => {
  //     loadingServiceHide('addwellbtn');
  //     if (response && response.Success === true) {
  //       successCallback(response.Data);
  //     } else {
  //       if (response) {
  //         this._notification.error('', response._messages, {
  //           nzClass: 'notification-class',
  //           nzPlacement: 'topRight',
  //           nzDuration: 2000,
  //         });
  //         return;
  //       }
  //     }
  //   });
  // }

  sortTableData(params: NzTableQueryParams, variable: any): void {
    variable = this._adminJsonService.hyperCubeData;
    const { sort } = params;
    const currentSort = sort.find((item) => item.value !== null);
    this.sortColumn = (currentSort && currentSort.key) || null;
    this.sortOrder = (currentSort && currentSort.value) || null;
    this.sort(variable);
    this.cdr.detectChanges();
  }

  sort(variable: any): void {
    if (this.sortColumn) {
      const data = variable.sort((a, b) => {
        const valueA = a[this.sortColumn];
        const valueB = b[this.sortColumn];
        if (valueA === null || valueA === undefined) {
          return this.sortOrder === 'ascend' ? -1 : 1;
        }

        if (valueB === null || valueB === undefined) {
          return this.sortOrder === 'ascend' ? 1 : -1;
        }

        if (typeof valueA === 'number' && typeof valueB === 'number') {
          return (valueA - valueB) * (this.sortOrder === 'ascend' ? 1 : -1);
        } else if (this.isDate(valueA) && this.isDate(valueB)) {
          const dateA = new Date(valueA).getTime();
          const dateB = new Date(valueB).getTime();
          return (dateA - dateB) * (this.sortOrder === 'ascend' ? 1 : -1);
        }

        if (this.sortOrder === 'ascend') {
          return valueA > valueB ? 1 : -1;
        } else {
          return valueB > valueA ? 1 : -1;
        }
      });
      this._adminJsonService.hyperCubeData = _.cloneDeep(data);

    }
  }

  isDate(value: any): boolean {
    return value instanceof Date || /^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(\.\d{3})?Z$/.test(value);
  }

  onResizehypercube({ width }: NzResizeEvent, FriendlyName: string): void {
    this._adminJsonService.hyperCubeHeaders = this._adminJsonService.hyperCubeHeaders.map(header => {
      if (header.FriendlyName === FriendlyName) {
        return { ...header, ColumnWidth: `${width}` };
      } else {
        return header;
      }
    });
  }

  getVariableValue(data: any, variable: string, IsDateFormat: boolean, enumType?, subName?, IsLatLongFormat?: boolean): any {
    if (data && variable) {
      if ((data[variable] === null || data[variable] === "") && subName) {
        return subName;
      }
      if (enumType === 'preConditionEnum' && data[variable] !== undefined) {
        return this[enumType][data[variable]];
      }
      if (variable === 'PreConditionRuleId' && this.precondarr.length > 0) {
        const preConditionIndex = this.precondarr.findIndex(x => x.Id === data[variable]);
        if (preConditionIndex !== -1) {
          return this.precondarr[preConditionIndex].RuleName;
        }
      }
      if (variable === 'MinLongitude' || variable === 'MaxLongitude') {
        return this.formatLongitude(data[variable])
      }
      if (variable === 'MinLatitude' || variable === 'MaxLatitude') {
        return this.formatLatitude(data[variable])
      }
      // Handle capitalization of boolean values
      if (typeof data[variable] === 'boolean') {
        return data[variable] ? 'True' : 'False';
      }
      if (variable === 'MinDate' || variable === 'MaxDate') {
        return this.formatDateToDDMMMYY(data[variable])
      }
      return data[variable];
    }
    return null;
  }

  formatDateToDDMMMYY(inputDate): string {

    if (!inputDate) {
      return '';
    }
    const dateObj = new Date(inputDate);
    const month = String(dateObj.getMonth() + 1).padStart(2, '0');
    const day = String(dateObj.getDate()).padStart(2, '0');
    const year = String(dateObj.getFullYear()).padStart(4, '0'); // Ensure year has 4 digits
    let hours = String(dateObj.getHours()).padStart(2, '0');
    let minutes = String(dateObj.getMinutes()).padStart(2, '0');
    let seconds = String(dateObj.getSeconds()).padStart(2, '0');
    if (hours === '00' && minutes === '00' && seconds === '00') {
      hours = '12';
    }
    const meridian = dateObj.getHours() < 12 ? 'AM' : 'PM';
    const formattedTime = `${hours}:${minutes}:${seconds} ${meridian}`;
    const formattedDate = `${month}/${day}/${year} ${formattedTime}`;
    return formattedDate;
  }

  formatLongitude(degrees: number | null): string {
    if (degrees === null || isNaN(degrees)) {
      return '';
    }
    if (degrees === 0) {
      return `0° 0' 0.0000" E`;
    }
    const degreeSymbol = '°';
    const minuteSymbol = "'";
    const secondSymbol = '"';
    const direction = degrees >= 0 ? 'E' : 'W';
    const absDegrees = Math.abs(degrees);
    const integerDegrees = Math.floor(absDegrees);
    const remainder = (absDegrees - integerDegrees) * 60;
    const integerMinutes = Math.floor(remainder);
    const seconds = (remainder - integerMinutes) * 60;
    return `${integerDegrees}${degreeSymbol} ${integerMinutes}${minuteSymbol} ${seconds.toFixed(4)}${secondSymbol} ${direction}`;
  }

  formatLatitude(degrees: number | null): string {
    if (degrees === null || isNaN(degrees)) {
      return '';
    }
    if (degrees === 0) {
      return `0° 0' 0.0000" N`;
    }
    const degreeSymbol = '°';
    const minuteSymbol = "'";
    const secondSymbol = '"';
    const direction = degrees >= 0 ? 'N' : 'S';
    const absDegrees = Math.abs(degrees);
    const integerDegrees = Math.floor(absDegrees);
    const remainder = (absDegrees - integerDegrees) * 60;
    const integerMinutes = Math.floor(remainder);
    const seconds = (remainder - integerMinutes) * 60;
    return `${integerDegrees}${degreeSymbol} ${integerMinutes}${minuteSymbol} ${seconds.toFixed(4)}${secondSymbol} ${direction}`;
  }

  public onEditHyperCube(modal: string, rowData: Hypercube, form: string) {
    this.onEditClick(modal, rowData, form)
  }

  private onEditClick(modal: string, rowData, form: string): void {
    this.HyperCubeWebsiteModalTitle = 'Edit HyperCube WebSite Info';

    // Create a new object to store formatted values without modifying rowData
    const formattedRowData = { ...rowData };
    // Format latitude and longitude values
    if (formattedRowData.hasOwnProperty('MaxLatitude')) {
      formattedRowData['MaxLatitude'] = this.formatLatitude(formattedRowData['MaxLatitude']);
      this.maxLatitudeValue = this.convertToDecimal(formattedRowData['MaxLatitude']);
    }
    if (formattedRowData.hasOwnProperty('MinLatitude')) {
      formattedRowData['MinLatitude'] = this.formatLatitude(formattedRowData['MinLatitude']);
      this.minLatitudeValue = this.convertToDecimal(formattedRowData['MinLatitude']);
    }
    if (formattedRowData.hasOwnProperty('MaxLongitude')) {
      formattedRowData['MaxLongitude'] = this.formatLongitude(formattedRowData['MaxLongitude']);
      this.maxLongitudeValue = this.convertToDecimal(formattedRowData['MaxLongitude']);
    }
    if (formattedRowData.hasOwnProperty('MinLongitude')) {
      formattedRowData['MinLongitude'] = this.formatLongitude(formattedRowData['MinLongitude']);
      this.minLongitudeValue = this.convertToDecimal(formattedRowData['MinLongitude']);
    }
    if (formattedRowData.hasOwnProperty('MinDepth')) {
      this.minDepthValue = formattedRowData['MinDepth'];

    }
    if (formattedRowData.hasOwnProperty('MaxDepth')) {
      this.maxDepthValue = formattedRowData['MaxDepth'];
    }
    // Set the formatted row data to selectedRow
    this.selectedRow = formattedRowData;
    const controls = this[form].controls;
    this[modal] = !this[modal];

    Object.keys(controls).forEach(key => {
      if (['MaxLatitude', 'MinLatitude', 'MaxLongitude', 'MinLongitude'].includes(key)) {
        this[form].controls[key].setValue(formattedRowData[key]);
      } else {
        this[form].controls[key].setValue(formattedRowData[key]);
      }
      if (key === "Locked" && formattedRowData[key] === false) {
        this[form].get(key).setValue(formattedRowData[key]);
        this[form].get(key).disable();
      } else {
        this[form].get(key).setValue(formattedRowData[key]);
      }
    });

    this.hyperCubeForm.controls['MinDepth'].setValue(this.hyperCubeForm.controls['MinDepth'].value.toFixed(3))
    this.hyperCubeForm.controls['MaxDepth'].setValue(this.hyperCubeForm.controls['MaxDepth'].value.toFixed(3))

  }

  public onDeleteHyperCube(id: string, HypercubeSiteName: string) {
    if (id) {
      this.deleteData(`/BgsHyperCube/DeleteHyperCubeWebSite`, id, HypercubeSiteName, "HyperCube WebSite Deleted Successfully", response => {
        if (response) {
          this.searchText = '';
          this._adminJsonService.getHyperCubeWebsite();
        }
      })
    }
  }

  private deleteData(endpoint: string, id: string, hypercubeSiteName: string, successMessage: string, successCallback: (data: any) => void) {
    loadingServiceShow(1, 'addwellbtn', true, `Deleting HyperCube WebSite '${hypercubeSiteName}'`);
    this._communicationService.deleteAdmin(endpoint, id).pipe(
      catchError(error => {
        loadingServiceHide('addwellbtn');
        this._notification.error('', error.message, {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
        return of(null);
      })).subscribe(response => {
        loadingServiceHide('addwellbtn');
        if (response && response.Success === true) {
          this._notification.success('', successMessage, {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 2000,
          });
          successCallback(response.Success);
        } else {
          this._notification.error('', response._messages, {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 2000,
          });
          return;
        }
      })
  }

  convertToDecimal(coordinate: string): number | null {
    const parts = coordinate.split(/[°'"]/);
    if (parts.length !== 4) {
      return null; // Invalid format
    }
    const degrees = parseFloat(parts[0]);
    const minutes = parseFloat(parts[1]);
    const seconds = parseFloat(parts[2]);
    const direction = parts[3].trim();

    if (isNaN(degrees) || isNaN(minutes) || isNaN(seconds) || !['N', 'S', 'E', 'W'].includes(direction)) {
      return null; // Invalid format
    }
    const decimalDegrees = degrees + (minutes / 60) + (seconds / 3600);
    return ['N', 'E'].includes(direction) ? decimalDegrees : -decimalDegrees;
  }

  public isSelected(rowData: any): boolean {
    return this.selectedHypercubeSiteData.includes(rowData);
  }

  public onSelectRow(event: MouseEvent, rowData: any, rowIndex: number): void {
    if (!(event.ctrlKey || event.shiftKey)) {
      this.clearSelection();
    }
    this.clearSelection();
    this.selectedHypercubeSiteData.push(rowData);
    this.lastSelectedRow = rowIndex;
  }

  public clearSelection(): void {
    this.selectedHypercubeSiteData = [];
    this.lastSelectedRow = null;
  }

  trackByIndex(_: number, data: any): number {
    return data.index;
  }

  ngAfterViewInit(): void {
    this.nzTableComponent?.cdkVirtualScrollViewport?.scrolledIndexChange
      .pipe(takeUntil(this.destroy$))
      .subscribe((data: number) => {
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next(true);
    this.destroy$.complete();
  }
}
