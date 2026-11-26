import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit, ViewChild, TemplateRef } from '@angular/core';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { Router, NavigationEnd } from '@angular/router';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzMenuModule } from 'ng-zorro-antd/menu';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { MxsAuthorizationService } from 'src/app/services/mxs-authorization.service';
import { CommonService } from 'src/app/services/common.service';
import { BillingReportComponent } from "../../pages/billing-report/billing-report.component";
import { AudioSettingsComponent } from 'src/app/pages/audio-settings/audio-settings.component';
import { RouterLink } from '@angular/router';
import { ObservatoryComponent } from 'src/app/pages/observatory/observatory.component';
import { ExportTemplateManagerComponent } from 'src/app/pages/export-template-manager/export-template-manager.component';
import { Observable, Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import { AudioAlertService } from 'src/app/services/audio-alert.service';
import { NzModalService } from 'ng-zorro-antd/modal';
import { Ifr1SettingsComponent } from './ifr1-settings.component';
import { DraggableModalDirective } from '../../directives/draggable-modal.directive';

@Component({
  selector: 'app-horizontal-menu',
  standalone: true,
  imports: [NzMenuModule, NzIconModule, CommonModule, FormsModule, ReactiveFormsModule, NzModalModule, NzButtonModule, BillingReportComponent,
    AudioSettingsComponent, RouterLink, ObservatoryComponent,ExportTemplateManagerComponent,DraggableModalDirective],
  templateUrl: './horizontal-menu.component.html',
  styleUrl: './horizontal-menu.component.less'
})
export class HorizontalMenuComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();
  @ViewChild('bgsTitle', { static: true }) bgsTitle!: TemplateRef<any>;
  @ViewChild('billingTitle', { static: true }) billingTitle!: TemplateRef<any>;
  @ViewChild('audioTitle', { static: true }) audioTitle!: TemplateRef<any>;
  @ViewChild('observatoryTitle', { static: true }) observatoryTitle!: TemplateRef<any>;
  @ViewChild('exportTitle', { static: true }) exportTitle!: TemplateRef<any>;
  get exportTitleText(): string {
    return 'Export Template Manager' + (this._internalUserCommonService.selectedWellDataForInternalUser?.Name ? ' [' + this._internalUserCommonService.selectedWellDataForInternalUser.Name + ']' : '');
  }
  public isAuthorized$: Observable<boolean>;
  public isAudibleAlertsEnabled: boolean = false;
  public isUploadWellVisible: boolean = false;

  public horizontalMenuArr: Array<any> = [
    {
      DisplayName: 'Well Tools',
      id: '101',
      nzicon: 'home',
    },
    {
      DisplayName: 'Surveys',
      id: '102',
      nzicon: 'home',
    },
    {
      DisplayName: 'Charts',
      id: '103',
      nzicon: 'home',
    },
    {
      DisplayName: 'Workbench',
      id: '104',
      nzicon: 'home',
    },
    {
      DisplayName: 'View',
      id: '105',
      nzicon: 'home',
    },
    {
      DisplayName: 'Admin',
      id: '106',
      nzicon: 'home',
    },
  ];
  
  public selectedMenuId: string = '101'; // Default selected menu
  public selectedChartValue: number | null = null; // Track selected chart
  public selectedWorkbenchValue: number | null = null; // Track selected workbench
  public isSelectBillingReportVisible: boolean = false;
  
  // Admin menu items
  public adminMenuItems: Array<any> = [
    {
      name: 'Pages',
      route: 'pages',
      icon: 'icons/AdminPages.png'
    },
    {
      name: 'Users',
      route: 'users',
      icon: 'icons/AdminUsers.png'
    },
    {
      name: 'Query',
      route: 'query',
      icon: 'icons/ExecuteSql.png'
    }
  ];
  public isAudioSettingsModalVisible: boolean = false;
  public isSelectmultiwellifrVisible: boolean = false;
  public isExportTemplateVisible: boolean = false;
  public isBgsConfigVisible: boolean = false;

  // General Options for Surveys
  public autoProcessSurvey: boolean = true;
  public mergeAllSpreadsheet: boolean = false;
  public reprocessDefinitiveWarning: boolean;
  public scrollToEnd: boolean = true;
  public definitivePositionWarning: boolean = true;
  public persistSortOrder: boolean = false;
  public useBracketsOnDashboard: boolean = true;
  public highlightRecentWells: boolean = true;
  public showDecimalDegrees: boolean = false;

  // Chart names array - should match the one in charts.component.ts
  public chartNameArr: Array<any> = [
    {
      name: 'Azimuth',
      value: 0,
    },
    {
      name: 'BT Dip',
      value: 1,
    },
    {
      name: 'BTotal',
      value: 2,
    },
    {
      name: 'Declination',
      value: 3,
    },
    {
      name: 'Dip',
      value: 4,
    },
    {
      name: 'Gt vs Hsg',
      value: 5,
    },
    {
      name: 'Bh & Bv',
      value: 6,
    },
    {
      name: 'Inclination',
      value: 7,
    },
    {
      name: 'GTotal',
      value: 8,
    },
    {
      name: 'NEV Uncertainties',
      value: 9,
    },
    {
      name: 'HLA Uncertainties',
      value: 10,
    },
    {
      name: 'Horizontal Ellipse Semi Axes',
      value: 11,
    },
    {
      name: 'Ellipsoid Semi Axes',
      value: 12,
    }
  ];

  // Workbench options array - should match the workbench types in surveys component
  public workbenchNameArr: Array<any> = [
    {
      name: 'Icarus',
      value: 0,
    },
    {
      name: 'Cazandra',
      value: 1,
    },
    {
      name: 'AziError',
      value: 3,
    }
  ];

  // Vertical tab visibility controls - should match the vertical tabs in i-user-well-details component
  public verticalTabsVisibility: Array<any> = [
    {
      title: 'Well Properties',
      key: 'wellProperties',
      visible: true,
    },
    {
      title: 'Run Property',
      key: 'runProperties', 
      visible: true,
    },
    {
      title: 'Solution Properties',
      key: 'solutionProperties',
      visible: true,
    },
    {
      title: 'Uncertainty Properties',
      key: 'uncertaintyProperties',
      visible: true,
    },
    {
      title: 'Waypoint Properties',
      key: 'waypointComponent',
      visible: true,
    }
  ];

  // Getter for selectedWell to match i-user-home component pattern
  get selectedWell(): Array<any> {
    return this._internalUserCommonService.userSelectedWells;
  }

  // Getter for selectedWellData to match i-user-home component pattern  
  get selectedWellData(): Array<any> {
    return this._internalUserCommonService.userSelectedWells;
  }
  selectMenu(id: string): void {
    this.selectedMenuId = id;
  }

  constructor(
    public _internalUserCommonService: InternalUserCommonService,
    public  mxsAuthService: MxsAuthorizationService,
    public _commonService: CommonService,
    public router: Router,
    private audioAlertService: AudioAlertService,
    private modal: NzModalService
  ) {
    this.selectMenu('101');
    this.isAuthorized$ = this.mxsAuthService.isAuthorized$;
    // Initialize selectedChartValue from service
    this.selectedChartValue = this._internalUserCommonService.currentSelectedChart;
    
    // Subscribe to router events to trigger change detection on route changes
    this.router.events.pipe(takeUntil(this.destroy$)).subscribe(event => {
      if (event instanceof NavigationEnd) {
        // Force change detection by accessing a property
        // This ensures the template re-evaluates when route changes
      }
    });
  }

  public openBGSConfig() {
    const modalRef = this.modal.create({
      nzTitle: this.bgsTitle,
      nzContent: Ifr1SettingsComponent,
      nzFooter: null,
      nzWidth: 640
    });

    // Wire component-level close event to the modal so Cancel behaves like WPF
    // (component emits `closed` with `true`/`false`)
    // getContentComponent returns the component instance used as content
    setTimeout(() => {
      try {
        const comp: any = (modalRef as any).getContentComponent && (modalRef as any).getContentComponent();
        if (comp && comp.closed && comp.closed.subscribe) {
          comp.closed.subscribe((result: boolean) => {
            // Close the modal and pass the boolean result
            modalRef.close(result);
          });
        }
      } catch (e) {
        // ignore if content component not available
      }
    }, 0);
  }

  ngOnInit(): void {
    this.loadAudibleAlertsState();
    
    // Load visibility from service if available (persists during navigation)
    if (this._internalUserCommonService.currentVerticalTabsVisibility) {
      this._internalUserCommonService.currentVerticalTabsVisibility.forEach((visible, i) => {
        if (this.verticalTabsVisibility[i]) {
          this.verticalTabsVisibility[i].visible = visible;
        }
      });
    }
    
    // Load highlightRecentWells preference from localStorage (default: true)
    const savedHighlight = localStorage.getItem('highlightRecentWells');
    this.highlightRecentWells = savedHighlight !== null ? savedHighlight === 'true' : true;
    
    const savedUseBrackets = localStorage.getItem('useBracketsOnDashboard');
    this.useBracketsOnDashboard = savedUseBrackets !== null ? savedUseBrackets === 'true' : true;
    
    const svc = this._internalUserCommonService;
    const savedAutoProcess = localStorage.getItem('autoProcessSurvey');
    if (savedAutoProcess !== null) svc.isAutoProcessEnabled = savedAutoProcess === 'true';
    this.autoProcessSurvey = svc.isAutoProcessEnabled;
    svc.isAutoProcessEnabledChanged.pipe(takeUntil(this.destroy$)).subscribe(val => this.autoProcessSurvey = val);
    // Load scrollToEnd from localStorage
    const savedScrollToEnd = localStorage.getItem('scrollToEnd');
    this.scrollToEnd = savedScrollToEnd !== null ? savedScrollToEnd === 'true' : true;
    
    const savedDefinitiveWarning = localStorage.getItem('definitivePositionWarning');
    this.definitivePositionWarning = savedDefinitiveWarning !== null ? savedDefinitiveWarning === 'true' : true;
    this.reprocessDefinitiveWarning = this._internalUserCommonService.reprocessDefinitiveWarning;
    const savedReprocessWarning = localStorage.getItem('reprocessDefinitiveWarning');
    if (savedReprocessWarning !== null) {
      this.reprocessDefinitiveWarning = savedReprocessWarning === 'true';
      this._internalUserCommonService.reprocessDefinitiveWarning = this.reprocessDefinitiveWarning;
    }
    const savedMergeAll = localStorage.getItem('mergeAllSpreadsheet');
    if (savedMergeAll !== null) {
      this.mergeAllSpreadsheet = savedMergeAll === 'true';
      this._internalUserCommonService.mergeAllSpreadsheet = this.mergeAllSpreadsheet;
    }
    this._internalUserCommonService.definitivePositionWarning = this.definitivePositionWarning;
    this._internalUserCommonService.scrollToBottomEnabled.next(this.scrollToEnd);
    this._internalUserCommonService.highlightRecentWellsChanged.emit(this.highlightRecentWells);
    this._internalUserCommonService.useBracketsOnDashboardChanged.emit(this.useBracketsOnDashboard);
    
    // Load showDecimalDegrees from localStorage
    const savedShowDecimalDegrees = localStorage.getItem('showDecimalDegrees');
    this.showDecimalDegrees = savedShowDecimalDegrees === 'true';
    this._internalUserCommonService.showDecimalDegrees = this.showDecimalDegrees;
    
    // Load persistSortOrder from localStorage (default: false - unchecked by default)
    const savedPersistSortOrder = localStorage.getItem('persistSortOrder');
    this.persistSortOrder = savedPersistSortOrder !== null ? savedPersistSortOrder === 'true' : false;
    this._internalUserCommonService.persistSortOrder = this.persistSortOrder;
    
    // Subscribe to chart selection changes to update horizontal menu highlight
    this._internalUserCommonService.chartSelectionChanged.pipe(takeUntil(this.destroy$)).subscribe((chartValue: number) => {
      this.selectedChartValue = chartValue;
    });
    
    // Subscribe to survey selection changes to update workbench enable/disable state
    this._internalUserCommonService.surveySelectionChanged.pipe(takeUntil(this.destroy$)).subscribe(() => {
      // Trigger change detection when survey selection changes
      // This will update the disabled state of workbench items
    });

    // Emit initial vertical tabs visibility state (all visible by default)
    setTimeout(() => {
      const visibilityBooleans = this.verticalTabsVisibility.map(t => t.visible);
      this._internalUserCommonService.verticalTabVisibilityChanged.emit(visibilityBooleans);
    }, 200);
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  triggerAction(event: string) {
    // Set flag to indicate this action is from horizontal menu
    this._internalUserCommonService.isFromHorizontalMenu = true;
    
    // For deleteWell, editWell, or newWell, navigate to home page first if not already there
    // This ensures the home component is loaded and listening to events
    if (!this.router.url.includes('/home') && (event === 'editWell' || event === 'deleteWell' || event === 'newWell')) {
    
      this.router.navigate(['/home']).then(() => {
       
        setTimeout(() => {
          
          this._internalUserCommonService.triggerEventFromHorizontalMenu.emit(event);
        }, 200);
      });
    } else {
      
      // Already on home page, trigger directly
      this._internalUserCommonService.triggerEventFromHorizontalMenu.emit(event);
    }
  }
  public openBillingReportModal() {
    this.isSelectBillingReportVisible = true
  }

  public cancelBillingReportModal() {
    this.isSelectBillingReportVisible = false;
  }

  public openAudioSettingsModal(){
    this.isAudioSettingsModalVisible = true;
  }

  public cancelAudioSettingsModal(){
    this.isAudioSettingsModalVisible = false;
  }

  public openObservatoryModal(){
    this._internalUserCommonService.isObservatoryModalVisible = true;
  }

  public cancelObservatoryModal() {
    this._internalUserCommonService.isObservatoryModalVisible = false;
    this._internalUserCommonService.isObservatoryFullscreen = false;
  }

  public exportTemplate(){
    this.isExportTemplateVisible=true;
  }

  public cancelExportModal(){
    this.isExportTemplateVisible=false;
  }

  public importSurveyFromInSite(){
    // TODO: Implement import survey from InSite functionality
  }

  public importSurveyFromFile(){
    // Check if well is locked by current user
    if (this._internalUserCommonService.selectedWellDataForInternalUser?.LockedBy?.toLowerCase() !== this._commonService.userInfo?.email?.toLowerCase()) {
      return;
    }

    // Switch to Originals tab first, then trigger the import
    this._internalUserCommonService.switchToOriginalsTab.emit(true);
    
    // Delay to ensure tab switch completes and originals component is fully loaded and subscribed
 
      this._internalUserCommonService.triggerImportSurveyFromFile.emit(true);
  
  }

  public importSurveyFromDatagrid(){
    // Check if well is locked by current user
    if (this._internalUserCommonService.selectedWellDataForInternalUser?.LockedBy?.toLowerCase() !== this._commonService.userInfo?.email?.toLowerCase()) {
      return;
    }

    // Switch to Originals tab first, then trigger the import
    this._internalUserCommonService.switchToOriginalsTab.emit(true);
    
    // Delay to ensure tab switch completes and originals component is fully loaded and subscribed
  
      this._internalUserCommonService.triggerImportSurveyFromDatagrid.emit(true);
  
  }

  /**
   * Handle general option checkbox changes
   */
  public onGeneralOptionChange(option: string, value: boolean): void {
    // Update auto process setting in internal user common service
    if (option === 'autoProcessSurvey') {
      this._internalUserCommonService.isAutoProcessEnabled = value;
      this.autoProcessSurvey = value;
      localStorage.setItem('autoProcessSurvey', value.toString());
    }
    if (option === 'scrollToEnd') {
      this.scrollToEnd = value;
      localStorage.setItem('scrollToEnd', value.toString());
      this._internalUserCommonService.scrollToBottomEnabled.next(value);
    }
    // Update highlight recent wells setting
    if (option === 'highlightRecentWells') {
      this.highlightRecentWells = value;
      // Persist preference so it remains when navigating away
      localStorage.setItem('highlightRecentWells', value.toString());
      this._internalUserCommonService.highlightRecentWellsChanged.emit(value);
    }
    // Update use brackets on dashboard setting
    if (option === 'useBracketsOnDashboard') {
      this.useBracketsOnDashboard = value;
      localStorage.setItem('useBracketsOnDashboard', value.toString());
      this._internalUserCommonService.useBracketsOnDashboardChanged.emit(value);
    }
    // Update merge all spreadsheet setting
    if (option === 'mergeAllSpreadsheet') {
      this._internalUserCommonService.mergeAllSpreadsheet = value;
      localStorage.setItem('mergeAllSpreadsheet', value.toString());
    }
    // Update reprocess definitive warning setting
    if (option === 'reprocessDefinitiveWarning') {
      this._internalUserCommonService.reprocessDefinitiveWarning = value;
      localStorage.setItem('reprocessDefinitiveWarning', value.toString());
    }
    // Update definitive position warning setting
    if (option === 'definitivePositionWarning') {
      this.definitivePositionWarning = value;
      localStorage.setItem('definitivePositionWarning', value.toString());
      this._internalUserCommonService.definitivePositionWarning = value;
    }
    // Update show decimal degrees setting
    if (option === 'showDecimalDegrees') {
      this.showDecimalDegrees = value;
      localStorage.setItem('showDecimalDegrees', value.toString());
      this._internalUserCommonService.showDecimalDegrees = value;
      this._internalUserCommonService.showDecimalDegreesChanged.emit(value);
    }
    // Update persist sort order setting
    if (option === 'persistSortOrder') {
      this.persistSortOrder = value;
      localStorage.setItem('persistSortOrder', value.toString());
      this._internalUserCommonService.persistSortOrder = value;
      
      // If unchecked, clear all saved sort states
      if (!value) {
        localStorage.removeItem('surveys_sortState');
        localStorage.removeItem('originals_sortState');
      }
      
      // Emit change to notify survey grids
      this._internalUserCommonService.persistSortOrderChanged.emit(value);
    }
  }

  /**
   * Load the global audible alerts enabled state from localStorage
   */
  private loadAudibleAlertsState(): void {
    this.isAudibleAlertsEnabled = this.audioAlertService.isGloballyEnabled();
  }

  /**
   * Handle the audible alerts checkbox change
   */
  public onAudibleAlertsChange(): void {
    // Update the global enabled state
    this.audioAlertService.updateGloballyEnabled(this.isAudibleAlertsEnabled);
    
    if (this.isAudibleAlertsEnabled) {
      // Enable text-to-speech by default when enabling audible alerts
      this.audioAlertService.updateGlobalSettings(true, false, true);
      
      // Enable the "New Survey" alert by default
      this.audioAlertService.updateAudioAlertSetting('New' as any, {
        isActive: true
      });
    }
    // Note: We don't disable individual settings when globally disabled,
    // just the globallyEnabled flag controls the master switch
  }

  /**
   * Handle chart selection from horizontal menu
   */
  public selectChart(chartValue: number): void {
    // Track the selected chart for visual feedback
    this.selectedChartValue = chartValue;
    
    // Switch to Charts tab first, then select the specific chart
    this._internalUserCommonService.switchToChartsTab.emit(true);
    
    // Small delay to ensure tab switch happens first
    setTimeout(() => {
      this._internalUserCommonService.chartSelectionChanged.emit(chartValue);
    }, 100);
  }

  /**
   * Handle workbench selection from horizontal menu
   */
  public selectWorkbench(workbenchValue: number): void {
    this.selectedWorkbenchValue = workbenchValue;
    
    const currentTabIndex = this._internalUserCommonService.selectedTabIndex;
    
    if (currentTabIndex === 5 && workbenchValue === 3) {
      const allPlanSurveys = this._internalUserCommonService.selectedWellDataForInternalUser?.AllPlanSurveys || [];
      
      if (allPlanSurveys.length === 0) {
        // Show error modal when no plan surveys are available
        this.modal.error({
          nzTitle: 'No Survey',
          nzContent: 'No survey is selected.',
          nzOkText: 'OK',
          nzCancelText: null
        });
        return;
      }
      
      // Launch AziError with all plan surveys (cast to any to match plan component behavior)
      this._internalUserCommonService.addSurveysToWorkbench(allPlanSurveys as any, 3, true);
      return;
    }
    
    // For Surveys tab, if no surveys are selected, use all filtered surveys
    if (currentTabIndex === 3) {
      const selectedSurveys = this._internalUserCommonService.selectedSurveysCount > 0
        ? null  // Let surveys component handle it with selected surveys
        : this._internalUserCommonService.filteredRawSurveyArr; // Use all surveys if none selected
      
      if (selectedSurveys && selectedSurveys.length > 0) {
        // Directly launch workbench with all surveys
        this._internalUserCommonService.addSurveysToWorkbench(selectedSurveys as any, workbenchValue, false);
        return;
      }
    }
    
    // For other cases, emit workbench launch event - surveys component will handle it
    this._internalUserCommonService.launchWorkbench.emit(workbenchValue);
  }

  /**
   * Check if workbench is restricted based on user role
   */
  public isWorkbenchRestricted(): boolean {
    const role = this.mxsAuthService.getCurrentUserAuthRole();
    return role === 'Basic' || role === 'Standard';
  }

  public isCopyOrFullPrecisionEnabled(): boolean {
    return (
      this._internalUserCommonService.filteredRawSurveyArr?.length === 0 ||
      !this._internalUserCommonService.filteredRawSurveyArr ||
      this._internalUserCommonService.selectedSurveysCount === 0
    );
  }

  public isWorkbenchDisabled(): boolean {
    // Workbench should only be enabled on Surveys tab (index 3) or Plan tab (index 5)
    const currentTabIndex = this._internalUserCommonService.selectedTabIndex;
    if (currentTabIndex !== 3 && currentTabIndex !== 5) {
      return true;
    }

    // Check if well is not selected
    if (!this._internalUserCommonService.selectedWellDataForInternalUser) {
      return true;
    }
    
    if (currentTabIndex === 3) {
      // Check if no surveys are available in current well
      if (!this._internalUserCommonService.filteredRawSurveyArr ||
        this._internalUserCommonService.filteredRawSurveyArr.length === 0) {
        return true;
      }
      if (this._internalUserCommonService.selectedSurveysCount === 0) {
        return true;
      }
    }
    return false;
  }

  public isWorkbenchOptionDisabled(workbenchValue: number): boolean {
    const currentTabIndex = this._internalUserCommonService.selectedTabIndex;
    if (currentTabIndex === 5) {
      return workbenchValue !== 3;
    }
    return this.isWorkbenchDisabled();
  }
  public getWorkbenchTooltip(workbench: any): string {
    const currentTabIndex = this._internalUserCommonService.selectedTabIndex;

    // Check if not on Surveys tab (tab index 3) or Plan tab (tab index 5)
    if (currentTabIndex !== 3 && currentTabIndex !== 5) {
      return 'Please navigate to Surveys tab to use workbench';
    }

    // Special case for Plan tab - only AziError is available
    if (currentTabIndex === 5 && workbench.value !== 3) {
      return 'Only AziError is available in Plan tab';
    }

    // Check if no surveys are available
    if (!this._internalUserCommonService.filteredRawSurveyArr ||
        this._internalUserCommonService.filteredRawSurveyArr.length === 0) {
      return 'No surveys available';
    }
    if (currentTabIndex === 3 && this._internalUserCommonService.selectedSurveysCount === 0) {
      return 'Please select surveys to use workbench';
    }

    return workbench.name;
  }

  /**
   * Handle vertical tab visibility change
   */
  public onVerticalTabVisibilityChange(tabKey: string, visible: boolean): void {
    // Update the visibility in the local array
    const tab = this.verticalTabsVisibility.find(t => t.key === tabKey);
    if (tab) {
      tab.visible = visible;
    }
    
    // Step 2: Extract the visibility values as boolean array
    const visibilityBooleans = this.verticalTabsVisibility.map(t => t.visible);
    
    // Step 3: Save to localStorage for persistence across page reloads
    localStorage.setItem('verticalTabsVisibility', JSON.stringify(visibilityBooleans));
    
    // Step 4: Save to service for current session
    this._internalUserCommonService.currentVerticalTabsVisibility = visibilityBooleans;
    
    // Step 5: Emit to notify child component to update tabs
    this._internalUserCommonService.verticalTabVisibilityChanged.emit(visibilityBooleans);
  }

  /**
   * Check if a well is currently pinned to the dashboard
   */
  public isWellPinnedToDashboard(): boolean {
    return this._internalUserCommonService.selectedWellDataForInternalUser != null;
  }

  /**
   * Check if currently on home page
   */
  public isOnHomePage(): boolean {
    const url = this.router.url;
    // Check if on home page or root - these are the well list pages
    return url === '/home' || url === '/' || url.startsWith('/home?') || url.startsWith('/home/');
  }

  /**
   * Check if import survey actions should be enabled
   * Import surveys should only be enabled when:
   * 1. NOT on home page (must be inside a well detail view)
   * 2. A well is pinned/selected
   * 3. Current user has the lock on that well
   */
  public isImportSurveyEnabled(): boolean {
    // If on home page, always disable
    if (this.isOnHomePage()) {
      return false;
    }
    
    // Must have a well pinned
    if (!this.isWellPinnedToDashboard()) {
      return false;
    }
    
    // Must have lock on the well
    const lockedBy = this._internalUserCommonService.selectedWellDataForInternalUser?.LockedBy?.toLowerCase();
    const currentUser = this._commonService.userInfo?.email?.toLowerCase();
    
    return lockedBy === currentUser;
  }

  /**
   * Navigate to admin page
   */
  public navigateToAdminPage(route: string): void {
    this.router.navigate(['/admin/' + route]);
  }

  /**
   * Check if admin menu should be visible
   */
  public isAdminMenuVisible(): boolean {
    return this._internalUserCommonService.isUserIsAdmin && 
           this._commonService.isInternalUser && 
           this.mxsAuthService.getCurrentUserAuthRole() === 'Full';
  }

  /**
   * Check if any wells are pinned to dashboard
   * Customer Report should only be enabled when wells are pinned
   */
  public hasAnyPinnedWells(): boolean {
    const pinnedWells = this._internalUserCommonService.internalWellListArr.filter(
      well => well.isAddToDashboardBtnDisable
    );
    return pinnedWells.length > 0;
  }

}
