import { Component } from '@angular/core';
import { environment } from '../../../environments/environment';
import { FormGroup, FormBuilder, Validators, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { CommonService } from '../../services/common.services';
import { CommunicationService } from '../../services/communication.services';
import { ThemeService } from '../../services/theme.service';
import { CommonModule } from '@angular/common';
import { NgZorroAntdModule } from '../../shared/shared-module/ng-zorro-antd.module';
import { SignalRService } from '../../services/signalr.service';
import { NavigationEnd, Router } from '@angular/router';
import { FacLimit } from '../../models/WellBore/FacLimit';
import { finalize } from 'rxjs';
import { ProcessConfiguration } from '../../models/WellBore/ProcessConfiguration';
import { EmailConfiguration } from '../../models/WellBore/EmailConfiguration';
import { WitsmlConnection } from '../../models/WitsmlConnection';


type ThemeType = 'dark' | 'default' | 'blue' | 'green';

@Component({
  selector: 'app-header',
  imports: [CommonModule, FormsModule, ReactiveFormsModule, NgZorroAntdModule],
  templateUrl: './header.component.html',
  styleUrl: './header.component.less'
})


export class HeaderComponent {

  public isWitsmlDropdownVisible: boolean = false;
  public isFacLimitsDropdownVisible: boolean = false;
  public isProcessConfigDropdownVisible: boolean = false;
  public isEmailConfigurationDropdownVisible: boolean = false;

  public selectedTheme: ThemeType = 'blue';
  public environment = environment;
  public selectedDashboardView: string = 'Left'
  public selectedDashboardLayout: string = 'Dashboard'
  public isThemeSettingModalVisible: boolean = false;
  public themeOptions = [
    { label: 'Dark Theme', value: 'dark' },
    { label: 'Blue Theme', value: 'blue' },
  ];

  public witsmlAuthForm: FormGroup;
  public facLimitsForm: FormGroup;
  public emailConfigForm: FormGroup;
  public processConfigForm: FormGroup;
  public isWitsmlConnectionActive: boolean = false;
  public witsmlConnection: WitsmlConnection;
  public showAdvancedSettings: boolean = false;
  public surveyQueue: number;
  public originalProcessConfigFormData: any;
  public originalFacLimitsData: any;

  constructor(
    private themeService: ThemeService,
    public _commonService: CommonService,
    public _communicationService: CommunicationService,
    private _router: Router,
    private notification: NzNotificationService,
    private fb: FormBuilder,
    private _signalrService: SignalRService,
  ) {
    this.checkDefaultSettings()
    this.checkWitsmlConnectionStatus()
    this.loadWitsmlAuthForms()
    this.loadFacLimitsForm()
    this.loadEmailConfigForm()
    this.loadProcessConfigForm()
    this.updateEmailConfigForm()
    this.updateFacLimitsData()
    this.updateProcessConfigForm()
  }

  public ngOnInit(): void {
    this._commonService.emitWitsmlStatus.subscribe((data: boolean) => {
      if (data) {
        this.getSurveyQueue()
        this.updateSurveyCount()
      }
    })

  }

  loadFacLimitsForm() {
    this.facLimitsForm = this.fb.group({
      azimuthQCLimits: this.fb.control(0.1, [Validators.required]),
      inclinationQCLimits: this.fb.control(0.1, [Validators.required]),
      bTotalQCLimits: this.fb.control(0.1, [Validators.required]),
      gTotalQCLimits: this.fb.control(0.1, [Validators.required]),
      dipQCLimits: this.fb.control(0.1, [Validators.required]),
    })
  }


  updateFacLimitsData() {
    this._communicationService.getFacLimits().subscribe({
      next: (data: FacLimit) => {
        if (!data) return;

        this._commonService.facConfiguration = data;

        this.facLimitsForm.patchValue(
          {
            azimuthQCLimits: Number(data.azimuthQCLimits?.threshold || 0),
            inclinationQCLimits: Number(data.inclinationQCLimits?.threshold || 0),
            bTotalQCLimits: Number(data.bTotalQCLimits?.threshold || 0),
            gTotalQCLimits: Number(data.gTotalQCLimits?.threshold || 0),
            dipQCLimits: Number(data.dipQCLimits?.threshold || 0),
          },
          { emitEvent: false }
        );
        this.createOriginalCopyOfFACLimits(data);
        this.facLimitsForm.markAsPristine();
        this.facLimitsForm.updateValueAndValidity();
      },
      error: (err) => {
        console.error("Failed to fetch FAC Limits:", err);
      }
    });
  }



  submitFacLimits() {
    this.isFacLimitsDropdownVisible = false;
    showLoader(true, 'Updating FAC Limits');

    const updatedFacLimits = {
      ...this._commonService.facConfiguration,
      azimuthQCLimits: { ...this._commonService.facConfiguration.azimuthQCLimits, threshold: Number(this.facLimitsForm.get('azimuthQCLimits')?.value) },
      inclinationQCLimits: { ...this._commonService.facConfiguration.inclinationQCLimits, threshold: Number(this.facLimitsForm.get('inclinationQCLimits')?.value) },
      bTotalQCLimits: { ...this._commonService.facConfiguration.bTotalQCLimits, threshold: Number(this.facLimitsForm.get('bTotalQCLimits')?.value) },
      gTotalQCLimits: { ...this._commonService.facConfiguration.gTotalQCLimits, threshold: Number(this.facLimitsForm.get('gTotalQCLimits')?.value) },
      dipQCLimits: { ...this._commonService.facConfiguration.dipQCLimits, threshold: Number(this.facLimitsForm.get('dipQCLimits')?.value) },
    };

    this._communicationService.updateFacLimits(updatedFacLimits).pipe(
      finalize(() => showLoader(false))
    ).subscribe({
      next: () => {
        this.showNotification("success", "FAC Limits updated", "");
        this.createOriginalCopyOfFACLimits(updatedFacLimits);
        this.facLimitsForm.markAsPristine();
      },
      error: (err) => {
        console.error("FAC Limits update failed:", err);
        this.showNotification("error", "FAC Limits failed to update", "");
      }
    });

    this.facLimitsForm.updateValueAndValidity();
  }


  loadWitsmlAuthForms() {
    this.witsmlAuthForm = this.fb.group({
      url: this.fb.control('', [Validators.required, Validators.pattern(/^(http|https):\/\/[^ "]+$/)]),
      userName: this.fb.control('', [Validators.required]),
      password: this.fb.control('', [Validators.required]),
      timeout: this.fb.control(60000, [Validators.required]),
      version: this.fb.control(1, [Validators.required]),
      acceptInvalidCertificate: this.fb.control(false),
      proxyAddress: this.fb.control(''),
      proxyPort: this.fb.control(0, [Validators.min(0)]),
      proxyUserName: this.fb.control(''),
      proxyPassword: this.fb.control(''),
      preAuthenticate: this.fb.control(false),
      isAuthenticationBasic: this.fb.control(false),
    });
  }


  loadEmailConfigForm() {
    this.emailConfigForm = this.fb.group({
      from: this.fb.control('', [Validators.required, Validators.email]),
      smtpServer: this.fb.control('', [Validators.required]),
      port: this.fb.control(0, [Validators.required]),
      userName: this.fb.control('', [Validators.required]),
      password: this.fb.control('', [Validators.required]),
    });
  }


  updateEmailConfigForm() {
    this.isEmailConfigurationDropdownVisible = false;
    this._communicationService.getEmailConfiguration().subscribe((data: EmailConfiguration) => {
      if (data) {
        this.emailConfigForm.patchValue({
          from: data.from,
          smtpServer: data.smtpServer,
          port: data.port,
          userName: data.userName,
          password: data.password
        });

        this.emailConfigForm.markAsDirty();
        this.emailConfigForm.updateValueAndValidity();
      }
    });
  }


  submitEmailConfigForm() {
    this.isEmailConfigurationDropdownVisible = false
    showLoader(true, 'Updating Email Configuration')
    this._communicationService.updateEmailConfiguration(this.emailConfigForm.value).subscribe(data => {
      showLoader(false)
      this.showNotification("success", 'Email configuration updated', '')
    }, (err) => {
      this.showNotification("error", 'Email configuration failed to update', '')
      showLoader(false)
    })
    this.facLimitsForm.markAsDirty();
    this.facLimitsForm.updateValueAndValidity();
  }


  loadTheme() {
    const selectedTheme = this.selectedTheme as ThemeType;
    this.themeService.currentTheme = selectedTheme;
    this.themeService.loadTheme();
    const uiSettings = { theme: selectedTheme };
    localStorage.setItem('uiSettings', JSON.stringify(uiSettings));
  }

  checkDefaultSettings() {
    const storedSettings = localStorage.getItem('uiSettings');
    if (storedSettings) {
      const uiSettings = JSON.parse(storedSettings);
      this.selectedTheme = uiSettings.theme as ThemeType;
      this.selectedDashboardView = uiSettings.dashboardView;
      this.selectedDashboardLayout = uiSettings.dashboardLayout;
    } else {
      this.selectedTheme = this.themeService.currentTheme;
      this.selectedDashboardView = 'Top'; // Set your default dashboard view here
      this.selectedDashboardLayout = 'Dashboard'; // Set your default dashboard Layout here
    }
    this.submitThemeSettings()
  }

  submitThemeSettings(): void {
    this.isThemeSettingModalVisible = false;
    this.loadTheme();
    const uiSettings = {
      theme: this.selectedTheme,
      dashboardView: this.selectedDashboardView,
      dashboardLayout: this.selectedDashboardLayout
    };
    localStorage.setItem('uiSettings', JSON.stringify(uiSettings));
  }

  closeThemeSettingModal(): void {
    this.isThemeSettingModalVisible = false;
  }


  // updateLayout(){
  //   if(this._commonService.selectedDashboardLayout == "Map"){
  //     setTimeout(() => {
  //       this._commonService.initializeMap()

  //     }, 300);
  //   }
  // }

  updateSidebar() {
    this._commonService.isSidebarCollapsed = !this._commonService.isSidebarCollapsed
  }



  toggleAdvancedSettings() {
    this.showAdvancedSettings = !this.showAdvancedSettings;
  }

  getWitsmlConnectionStatus() {
    this._communicationService.getWitsmlConnection().subscribe((data: WitsmlConnection) => {
      this.witsmlConnection = data
      this.setFormData(data)

    })
  }

  checkWitsmlConnectionStatus() {
    showLoader(true, 'Validating WITSML Configuration...')
    this._communicationService.isWitsmlConnectionValid().subscribe(
      (data: boolean) => {
        this._commonService.emitWitsmlStatus.emit(data);
        if (data) {
          this.isWitsmlConnectionActive = data;
          this.getWitsmlConnectionStatus();
          showLoader(false);
        }
      },
      (err) => {
        showLoader(false);
        this._commonService.emitWitsmlStatus.emit(false);
      }
    );
  }


  setFormData(data: WitsmlConnection) {
    this.witsmlAuthForm.patchValue({
      url: data.url || '',
      userName: data.username || '',
      password: data.password || '',
      timeout: data.timeout || 60000,
      version: data.version || 1,
      acceptInvalidCertificate: data.acceptInvalidCertificate || false,
      proxyAddress: data?.proxyAddress || '',
      proxyPort: data?.proxyPort || 0,
      proxyUserName: data?.proxyUserName || '',
      proxyPassword: data?.proxyPassword || '',
      preAuthenticate: data.preAuthenticate || false,
      isAuthenticationBasic: data.isAuthenticationBasic || false,
    });
  }

  submitForm(): void {
    this.isWitsmlDropdownVisible = false
    if (this.witsmlAuthForm.valid) {
      const formValues = { ...this.witsmlAuthForm.value };
      const formdata = {
        Id: this.witsmlConnection?.id || this._commonService.randomUUID(),
        URL: formValues.url,
        Username: formValues.userName,
        Password: formValues.password,
        Timeout: formValues.timeout,
        Version: formValues.version,
        AcceptInvalidCertificate: formValues.acceptInvalidCertificate,
        IsAuthenticationBasic: formValues.isAuthenticationBasic,
        PreAuthenticate: formValues.preAuthenticate,
        JsonWebToken: null,
        Proxy: {
          ProxyAddress: formValues.proxyAddress,
          ProxyPort: formValues.proxyPort,
          ProxyUserName: formValues.proxyUserName,
          ProxyPassword: formValues.proxyPassword,
        },
      };

      showLoader(true, 'Processing WITSML Configuration...')

      this._communicationService.updateWitsmlConnection(formdata).subscribe({
        next: (response: boolean) => {
          this._commonService.emitWitsmlStatus.emit(true)
          showLoader(false)
          if (response) {
            this.showNotification('success', 'Success', 'WITSML connection updated successfully!');
          }
        },
        error: (error) => {
          showLoader(false)
          this.showNotification('error', 'Error', 'Failed to update WITSML connection. Please try again.',);
        },
      });
    } else {
      showLoader(false)
      this.showNotification('error', 'Validation Error', 'Please fill out the form correctly.');
      this.witsmlAuthForm.markAllAsTouched();
    }
  }



  testConnection(): void {
    this.isWitsmlDropdownVisible = false
    if (this.witsmlAuthForm.valid) {
      const formValues = { ...this.witsmlAuthForm.value };

      const formdata = {
        Id: this.witsmlConnection?.id,
        URL: formValues.url,
        Username: formValues.userName,
        Password: formValues.password,
        Timeout: formValues.timeout,
        Version: formValues.version,
        AcceptInvalidCertificate: formValues.acceptInvalidCertificate,
        IsAuthenticationBasic: formValues.isAuthenticationBasic,
        PreAuthenticate: formValues.preAuthenticate,
        JsonWebToken: null, // Default or dynamic value
        Proxy: {
          ProxyAddress: formValues.proxyAddress,
          ProxyPort: formValues.proxyPort,
          ProxyUserName: formValues.proxyUserName,
          ProxyPassword: formValues.proxyPassword,
        },
      };
      showLoader(true, 'Verifying WITSML Configuration...')
      this.isWitsmlDropdownVisible = false

      this._communicationService.testWitsmlConnection(formdata).subscribe({
        next: (response: boolean) => {
          showLoader(false)
          if (response) {
            this.showNotification('success', 'Connection Successful', 'WITSML connection tested successfully!');
          } else {
            this.showNotification('error', 'Connection Failed', 'Unable to establish a WITSML connection. Please check your inputs.');
          }
        },
        error: (error) => {
          showLoader(false)
          this.showNotification('error', 'Error', 'An error occurred while testing the WITSML connection.');
          console.error('API error:', error);
        },
      });
    } else {
      showLoader(false)
      this.showNotification('error', 'Validation Error', 'Please fill out the form correctly.');
      this.witsmlAuthForm.markAllAsTouched();
    }
  }


  resetForm(): void {
    this.witsmlAuthForm.reset()
    this.setFormData(this.witsmlConnection)
    this.witsmlAuthForm.markAsDirty();
    this.witsmlAuthForm.updateValueAndValidity();
  }

  resetfacLimitsForm() {
    this.updateFacLimitsData()
    this.facLimitsForm.markAsDirty();
    this.facLimitsForm.updateValueAndValidity();
  }

  showNotification(type: 'success' | 'error', title: string, message: string): void {
    this.notification.create(type, title, message);
  }

  getSurveyQueue() {
    this._communicationService.getSurveyQueue().subscribe((data: number) => {
      this.surveyQueue = data
    })
  }

  updateSurveyCount() {
    this._signalrService.surveyCountNofitication.subscribe((data: number) => {
      this.surveyQueue = data
    })
  }

  onDashboardViewChange() {
    if (this._router.url !== '/') {
      this._router.navigate(['/']);
    }
  }


  toggleDropdown(type: string, isVisible: boolean) {
    this.isEmailConfigurationDropdownVisible = type === 'email' ? isVisible : false;
    this.isWitsmlDropdownVisible = type === 'witsml' ? isVisible : false;
    this.isFacLimitsDropdownVisible = type === 'fac' ? isVisible : false;
    this.isProcessConfigDropdownVisible = type === 'process' ? isVisible : false;

    if (type === 'process' && !isVisible) {
      if (this.originalProcessConfigFormData) {
        this.processConfigForm.patchValue(this.originalProcessConfigFormData);
      }
    }
    if (type === 'fac' && !isVisible) {
      if (this.originalFacLimitsData) {
        debugger;
        this.facLimitsForm.patchValue(this.originalFacLimitsData);
      }
    }
  }


  routeToVendorCharts(): void {

    this._router.navigateByUrl('vendors-charts')

    // this._commonService.pieChartStatus = !this._commonService.pieChartStatus;
    // if(this._commonService.pieChartStatus){
    //   this._router.navigateByUrl('vendors-charts')
    // }
    // else{
    //   this._router.navigateByUrl('home')
    // }
  }

  routeToErrorSummary(): void {
    this._router.navigateByUrl('error-summary')
  }



  // process Configuration //

  loadProcessConfigForm() {
    this.processConfigForm = this.fb.group({
      autoRejectSurveys: this.fb.control(false),
      allowAllWellbores: this.fb.control(false),
      rejectSurveysMissingRawGB: this.fb.control(false),
      usedDeclinationReference: this.fb.control(false),
      usedDeclinationReferenceThreshold: this.fb.control(false, [Validators.required]),
      usedMagneticReference: this.fb.control(false),
      usedMagneticReferenceThreshold: this.fb.control(false, [Validators.required]),
      usedDipReference: this.fb.control(false),
      usedDipReferenceThreshold: this.fb.control(false, [Validators.required]),
      magneticReference: this.fb.control(false),
      dipReference: this.fb.control(false),
      surveyResolutionDepthCheckThreshold: this.fb.control(false),
      surveyResolutionThreshold: this.fb.control('', [Validators.required]),
      checkGravityRangeCheckLimits: this.fb.control(false),
      checkGravityRangeLowLimit: this.fb.control('', [Validators.required]),
      checkGravityRangeHighLimit: this.fb.control('', [Validators.required]),
      checkGravityReferenceRangeCheckLimits: this.fb.control(false),
      checkGravityReferenceRangeLowLimit: this.fb.control('', [Validators.required]),
      checkGravityReferenceRangeHighLimit: this.fb.control('', [Validators.required]),
      checkMagneticRangeCheckLimits: this.fb.control(false),
      checkMagneticRangeLowLimit: this.fb.control('', [Validators.required]),
      checkMagneticRangeHighLimit: this.fb.control('', [Validators.required]),
      checkMagneticReferenceRangeCheckLimits: this.fb.control(false),
      checkMagneticReferenceRangeLowLimit: this.fb.control('', [Validators.required]),
      checkMagneticReferenceRangeHighLimit: this.fb.control('', [Validators.required]),
    });
  }


  updateProcessConfigForm() {
    this._communicationService.getProcessConfiguration().subscribe((data: ProcessConfiguration) => {
      this._commonService.processConfigData = data
      if (data) {
        this.processConfigForm.patchValue({
          autoRejectSurveys: data.autoRejectSurveys,

          allowAllWellbores: data.allowAllWellbores,
          rejectSurveysMissingRawGB: data.rejectSurveysMissingRawGB ?? false,
          // magneticReference:  data.magneticReference,
          // dipReference: data.dipReference,

          usedDeclinationReference: data.usedDeclinationReference.checkThreshold,
          usedDeclinationReferenceThreshold: data.usedDeclinationReference.threshold,


          usedDipReference: data.usedDipReference.checkThreshold,
          usedDipReferenceThreshold: data.usedDipReference.threshold,


          usedMagneticReference: data.usedMagneticReference.checkThreshold,
          usedMagneticReferenceThreshold: data.usedMagneticReference.threshold,

          surveyResolutionDepthCheckThreshold: data.surveyResolutionDepth?.checkThreshold,
          surveyResolutionThreshold: data.surveyResolutionDepth?.threshold,

          checkGravityRangeCheckLimits: data.checkGravityRange?.checkRangeLimits,
          checkGravityRangeLowLimit: data.checkGravityRange?.lowLimit,
          checkGravityRangeHighLimit: data.checkGravityRange?.highLimit,

          checkGravityReferenceRangeCheckLimits: data.checkGravityReferenceRange?.checkRangeLimits,
          checkGravityReferenceRangeLowLimit: data.checkGravityReferenceRange?.lowLimit,
          checkGravityReferenceRangeHighLimit: data.checkGravityReferenceRange?.highLimit,

          checkMagneticRangeCheckLimits: data.checkMagneticRange?.checkRangeLimits,
          checkMagneticRangeLowLimit: data.checkMagneticRange?.lowLimit,
          checkMagneticRangeHighLimit: data.checkMagneticRange?.highLimit,

          checkMagneticReferenceRangeCheckLimits: data.checkMagneticReferenceRange?.checkRangeLimits,
          checkMagneticReferenceRangeLowLimit: data.checkMagneticReferenceRange?.lowLimit,
          checkMagneticReferenceRangeHighLimit: data.checkMagneticReferenceRange?.highLimit,
        });

        //TODO:- Swaroop - Storing the original copy in seperate variable to load for reset
        this.createOriginalCopyOfProcessConfig(data);
        this.processConfigForm.markAsDirty();
        this.processConfigForm.updateValueAndValidity();
      }
    });
  }


  resetProcessConfigForm() {
    this.updateProcessConfigForm()
  }


  submitProcessConfigForm() {
    if (!this.processConfigForm.valid || !this.processConfigForm.dirty) {
      return;
    }

    this.isProcessConfigDropdownVisible = false;
    showLoader(true, 'Updating Process Configuration');

    const updatedProcessConfig = {
      ...this._commonService.processConfigData,
      autoRejectSurveys: this.processConfigForm.get('autoRejectSurveys')?.value,
      allowAllWellbores: this.processConfigForm.get('allowAllWellbores')?.value,
      rejectSurveysMissingRawGB: this.processConfigForm.get('rejectSurveysMissingRawGB')?.value,

      magneticReference: this.processConfigForm.get('magneticReference')?.value,
      dipReference: this.processConfigForm.get('dipReference')?.value,

      surveyResolutionDepth: {
        ...this._commonService.processConfigData.surveyResolutionDepth,
        checkThreshold: this.processConfigForm.get('surveyResolutionDepthCheckThreshold')?.value,
        threshold: Number(this.processConfigForm.get('surveyResolutionThreshold')?.value),
        unit: this._commonService.processConfigData.surveyResolutionDepth?.unit
      },


      usedDeclinationReference: {
        ...this._commonService.processConfigData.usedDeclinationReference,
        checkThreshold: this.processConfigForm.get('usedDeclinationReference')?.value,
        threshold: Number(this.processConfigForm.get('usedDeclinationReferenceThreshold')?.value),
        unit: this._commonService.processConfigData.usedDeclinationReference?.unit
      },

      usedDipReference: {
        ...this._commonService.processConfigData.usedDipReference,
        checkThreshold: this.processConfigForm.get('usedDipReference')?.value,
        threshold: Number(this.processConfigForm.get('usedDipReferenceThreshold')?.value),
        unit: this._commonService.processConfigData.usedDipReference?.unit
      },

      usedMagneticReference: {
        ...this._commonService.processConfigData.usedMagneticReference,
        checkThreshold: this.processConfigForm.get('usedMagneticReference')?.value,
        threshold: Number(this.processConfigForm.get('usedMagneticReferenceThreshold')?.value),
        unit: this._commonService.processConfigData.usedMagneticReference?.unit
      },

      checkGravityRange: {
        ...this._commonService.processConfigData.checkGravityRange,
        checkRangeLimits: this.processConfigForm.get('checkGravityRangeCheckLimits')?.value,
        lowLimit: Number(this.processConfigForm.get('checkGravityRangeLowLimit')?.value),
        highLimit: Number(this.processConfigForm.get('checkGravityRangeHighLimit')?.value),
        unit: this._commonService.processConfigData.checkGravityRange?.unit
      },

      checkGravityReferenceRange: {
        ...this._commonService.processConfigData.checkGravityReferenceRange,
        checkRangeLimits: this.processConfigForm.get('checkGravityReferenceRangeCheckLimits')?.value,
        lowLimit: Number(this.processConfigForm.get('checkGravityReferenceRangeLowLimit')?.value),
        highLimit: Number(this.processConfigForm.get('checkGravityReferenceRangeHighLimit')?.value),
        unit: this._commonService.processConfigData.checkGravityReferenceRange?.unit
      },

      checkMagneticRange: {
        ...this._commonService.processConfigData.checkMagneticRange,
        checkRangeLimits: this.processConfigForm.get('checkMagneticRangeCheckLimits')?.value,
        lowLimit: Number(this.processConfigForm.get('checkMagneticRangeLowLimit')?.value),
        highLimit: Number(this.processConfigForm.get('checkMagneticRangeHighLimit')?.value),
        unit: this._commonService.processConfigData.checkMagneticRange?.unit
      },

      checkMagneticReferenceRange: {
        ...this._commonService.processConfigData.checkMagneticReferenceRange,
        checkRangeLimits: this.processConfigForm.get('checkMagneticReferenceRangeCheckLimits')?.value,
        lowLimit: Number(this.processConfigForm.get('checkMagneticReferenceRangeLowLimit')?.value),
        highLimit: Number(this.processConfigForm.get('checkMagneticReferenceRangeHighLimit')?.value),
        unit: this._commonService.processConfigData.checkMagneticReferenceRange?.unit
      }
    };

    this._communicationService.updateProcessConfiguration(updatedProcessConfig).pipe(
      finalize(() => showLoader(false))
    ).subscribe({
      next: () => {
        this.showNotification("success", "Process Configuration updated", "");
        this.createOriginalCopyOfProcessConfig(updatedProcessConfig);
        this.processConfigForm.markAsPristine();

      },
      error: (err) => {
        console.error("Process Configuration update failed:", err);
        this.showNotification("error", "Process Configuration failed to update", "");
      }
    });
    this.processConfigForm.updateValueAndValidity();
  }

  allowOnlyNumbers(event: KeyboardEvent): void {
    const char = String.fromCharCode(event.which);
    if (!/[0-9.]$/.test(char)) {
      event.preventDefault();
    }
  }
  createOriginalCopyOfProcessConfig(updatedProcessConfig: ProcessConfiguration) {
    this.originalProcessConfigFormData = ({
      autoRejectSurveys: updatedProcessConfig.autoRejectSurveys,
      allowAllWellbores: updatedProcessConfig.allowAllWellbores,

      rejectSurveysMissingRawGB: updatedProcessConfig.rejectSurveysMissingRawGB ?? false,

      usedDeclinationReference: updatedProcessConfig.usedDeclinationReference.checkThreshold,
      usedDeclinationReferenceThreshold: updatedProcessConfig.usedDeclinationReference.threshold,


      usedDipReference: updatedProcessConfig.usedDipReference.checkThreshold,
      usedDipReferenceThreshold: updatedProcessConfig.usedDipReference.threshold,


      usedMagneticReference: updatedProcessConfig.usedMagneticReference.checkThreshold,
      usedMagneticReferenceThreshold: updatedProcessConfig.usedMagneticReference.threshold,

      surveyResolutionDepthCheckThreshold: updatedProcessConfig.surveyResolutionDepth?.checkThreshold,
      surveyResolutionThreshold: updatedProcessConfig.surveyResolutionDepth?.threshold,

      checkGravityRangeCheckLimits: updatedProcessConfig.checkGravityRange?.checkRangeLimits,
      checkGravityRangeLowLimit: updatedProcessConfig.checkGravityRange?.lowLimit,
      checkGravityRangeHighLimit: updatedProcessConfig.checkGravityRange?.highLimit,

      checkGravityReferenceRangeCheckLimits: updatedProcessConfig.checkGravityReferenceRange?.checkRangeLimits,
      checkGravityReferenceRangeLowLimit: updatedProcessConfig.checkGravityReferenceRange?.lowLimit,
      checkGravityReferenceRangeHighLimit: updatedProcessConfig.checkGravityReferenceRange?.highLimit,

      checkMagneticRangeCheckLimits: updatedProcessConfig.checkMagneticRange?.checkRangeLimits,
      checkMagneticRangeLowLimit: updatedProcessConfig.checkMagneticRange?.lowLimit,
      checkMagneticRangeHighLimit: updatedProcessConfig.checkMagneticRange?.highLimit,

      checkMagneticReferenceRangeCheckLimits: updatedProcessConfig.checkMagneticReferenceRange?.checkRangeLimits,
      checkMagneticReferenceRangeLowLimit: updatedProcessConfig.checkMagneticReferenceRange?.lowLimit,
      checkMagneticReferenceRangeHighLimit: updatedProcessConfig.checkMagneticReferenceRange?.highLimit,
    });
  }

  createOriginalCopyOfFACLimits(data: FacLimit) {

    this.originalFacLimitsData = ({
      azimuthQCLimits: Number(data.azimuthQCLimits?.threshold || 0),
      inclinationQCLimits: Number(data.inclinationQCLimits?.threshold || 0),
      bTotalQCLimits: Number(data.bTotalQCLimits?.threshold || 0),
      gTotalQCLimits: Number(data.gTotalQCLimits?.threshold || 0),
      dipQCLimits: Number(data.dipQCLimits?.threshold || 0),
    }
    );
  }
}
