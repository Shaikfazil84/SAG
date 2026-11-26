import { Component, OnInit, EventEmitter, ElementRef, ViewChild, AfterViewInit, ViewContainerRef, Type, ChangeDetectorRef, AfterContentChecked, HostListener, inject, ChangeDetectionStrategy, OnDestroy } from '@angular/core';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import { CommonService } from 'src/app/services/common.service';
import { MxSSolutionType } from 'src/app/enums/MxSSolutionType';
import { CommunicationService } from 'src/app/services/communication.service';
import { InternalWellDetailsService } from 'src/app/services/internal-well-details.service';
import { MxSTemplateType } from 'src/app/enums/MxSTemplateType';
import { ResultObject } from 'src/app/models/ResultObject';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { TemplateDisplayInformation } from 'src/app/models/TemplateDisplayInformation';
import _ from 'lodash';
import { Well } from 'src/app/models/Well';
import { NzResizeEvent } from 'ng-zorro-antd/resizable';
import { NgZorroAntdModule } from 'src/app/shared-module/ng-zorro-antd.module';
import { CommonModule } from '@angular/common';
import { InternalUserDashboardComponent } from '../../dashboard/i-user-dashboard/i-user-dashboard.component';
import { RunsComponent } from './runs/runs.component';
import { OriginalsComponent } from './originals/originals.component';
import { SurveysComponent } from './surveys/surveys.component';
import { ChartsComponent } from './charts/charts.component';
import { MultiWellIfr1Component } from './multi-well-ifr1/multi-well-ifr1.component';
import { PlanComponent } from './plan/plan.component';
import { WbChartPropertiesComponent } from './charts/wb-chart-properties/wb-chart-properties.component';
import { RunPropertiesComponent } from './runs/run-properties/run-properties.component';
import { ShowSolutionPropertiesComponent } from './runs/show-solution-properties/show-solution-properties.component';
import { DynamicTabsDirective } from 'src/app/directives/dynamic-tabs.directive';
import { UncertaintyComponent } from './uncertainty/uncertainty.component';
import { UncertaintyPropertiesComponent } from './uncertainty/uncertainty-properties/uncertainty-properties.component';
import { WellPropertiesComponent } from './well-properties/well-properties.component';

import { WorkbenchComponent } from '../../workbench/workbench.component';
import { DynamicTitleService } from 'src/app/services/title.services';
import { WaypointsComponent } from './waypoints/waypoints.component';
import { WaypointPropertiesComponent } from './waypoints/waypoint-properties/waypoint-properties.component';
import { MxsAuthorizationService } from 'src/app/services/mxs-authorization.service';
import { PdfHelpViewerComponent } from 'src/app/shared/components/pdf-help-viewer/pdf-help-viewer.component';
import { UserStateService } from 'src/app/services/user-state.service';
import { GlobalSettings } from 'src/app/models/user-state.model';


@Component({
  selector: 'app-i-user-well-details',
  standalone: true,
  imports: [NgZorroAntdModule,CommonModule,InternalUserDashboardComponent,RunsComponent,OriginalsComponent,SurveysComponent,ChartsComponent,PlanComponent,WbChartPropertiesComponent,
            RunPropertiesComponent,ShowSolutionPropertiesComponent,DynamicTabsDirective,UncertaintyComponent,UncertaintyPropertiesComponent,WellPropertiesComponent,WaypointPropertiesComponent,WorkbenchComponent,PdfHelpViewerComponent],
  providers:[DynamicTabsDirective,DynamicTitleService],
  templateUrl: './i-user-well-details.component.html',
  styleUrl: './i-user-well-details.component.less'
})
export class InternalUsersWellDetailsComponent  implements OnInit, AfterViewInit, OnDestroy {
  @ViewChild('mainTabs', { static: false }) mainTabs!: DynamicTabsDirective;
  public selectedUncompressedData: any[] = new Array<any>();
  private dynamicTitleService = inject(DynamicTitleService);
  private updateTableScrollDimensionsListener: () => void;
  public currTabIndex: number = 3;
  public selectedWorkBench:string = "Icarus";
  public isCollapsed = true;
  siderWidth = 320;
  contentHeight = 200;
  id = -1;
  private isUpdatingFromSubscription = false;
  private isUpdatingScrollDimensions = false; // Prevent rapid multiple scroll dimension updates
  private menuToggleTimeout: any; // Debounce timeout for menu toggle updates
  private contentHeightTimeout: any; // Debounce timeout for content height updates

  public isFullscreen: boolean = false;
  public solutionTypeList = MxSSolutionType;

  public isHelpModalVisible: boolean = false;
  public helpPdfUrl: string = 'MaxSurvey Client User Guide.pdf';
  private destroy$ = new Subject<void>();

  constructor(
    public _commonService: CommonService,
    private _communicationService : CommunicationService,
    public _internalUserCommonService : InternalUserCommonService,
    private cdRef : ChangeDetectorRef,
    public _mxsAuthorizationService: MxsAuthorizationService,
    private _userStateService: UserStateService
  ) { }

  isSaveRestricted(): boolean {
    let data = this._mxsAuthorizationService.getCurrentUserAuthRole();
    const isBasicUser = data === 'Basic';
    const isWellNotModified = !this._internalUserCommonService.selectedWellDataForInternalUser?.isWellUpdated;
    return isBasicUser || isWellNotModified;
  }

  resizeTimeout: any;

  @HostListener('window:resize', ['$event'])
  onWindowResize(event: Event) {
    clearTimeout(this.resizeTimeout);
    this.resizeTimeout = setTimeout(() => {
      this.updateScrollDimensions();
      this.cdRef.detectChanges();
    }, 400); // Increased to 400ms to match other update timings
  }

  ngOnInit(): void {

    // Restore dashboard panel height from saved state
    this.restoreDashboardPanelHeight();

    this._internalUserCommonService.updateContentHeight.pipe(takeUntil(this.destroy$)).subscribe(data=>{
      // Clear any pending update to debounce rapid calls
      if (this.contentHeightTimeout) {
        clearTimeout(this.contentHeightTimeout);
      }
      
      this.isUpdatingFromSubscription = true;
      this.contentHeightTimeout = setTimeout(() => {
        this.updateScrollDimensions();
        this.cdRef.detectChanges();
        this.isUpdatingFromSubscription = false;
        this.contentHeightTimeout = null;
      }, 400); // Increased to 400ms to match child debounce timeout
    })

    this._internalUserCommonService.isWellAddedOrRemovedFromDashboard.pipe(takeUntil(this.destroy$)).subscribe(data=>{
      // Clear any pending update to debounce rapid menu toggles
      if (this.menuToggleTimeout) {
        clearTimeout(this.menuToggleTimeout);
      }
      
      // Delay update to allow multiple rapid toggles to settle
      this.menuToggleTimeout = setTimeout(() => {
        this.updateScrollDimensions()
        // Use current selected tab (not always tabs[0]) to determine sidebar
        const currentTabKey = this.tabs[this.selectedTabIndex]?.key;
        const verticalTabKey = currentTabKey && this.tabToSidebarTabMapping[currentTabKey];
        if (verticalTabKey) {
          this.updateVerticalTab(verticalTabKey);
        }
        this.menuToggleTimeout = null;
      }, 400); // Increased to 400ms to match child debounce timeout
    })

    let templateType= MxSTemplateType.Import;
      this._communicationService.getTemplateWellInformation(templateType)
        .pipe(takeUntil(this.destroy$))
        .subscribe((data:ResultObject) => {
        this._internalUserCommonService.importTemplateWellInformation = data.Data
      })

      this._internalUserCommonService.emitSelectedExportTemplateData.pipe(takeUntil(this.destroy$)).subscribe((data:TemplateDisplayInformation) =>{
      this._internalUserCommonService.selectedExportTemplateData = data
    })

       this._internalUserCommonService.emitSelectedImportTemplateData.pipe(takeUntil(this.destroy$)).subscribe(data =>{
      this._internalUserCommonService.selectedImportTemplateData = data
    })

    this._internalUserCommonService.switchToChartsTab.pipe(takeUntil(this.destroy$)).subscribe(() => {
      const chartsTabIndex = 4;
      this.selectedTabIndex = chartsTabIndex;
      this.cdRef.detectChanges();
      this.selectTab(chartsTabIndex);
    })

    this._internalUserCommonService.switchToOriginalsTab.pipe(takeUntil(this.destroy$)).subscribe(() => {
      const originalsTabIndex = 2;
      this.selectedTabIndex = originalsTabIndex;
      this.cdRef.detectChanges();
      this.selectTab(originalsTabIndex);
    })

    this._internalUserCommonService.verticalTabVisibilityChanged.pipe(takeUntil(this.destroy$)).subscribe((visibilityArray: boolean[]) => {
      this.updateVerticalTabsVisibility(visibilityArray);
    })

    setTimeout(() => {
      const savedVisibility = this._internalUserCommonService.currentVerticalTabsVisibility;

      if (savedVisibility && savedVisibility.length > 0) {
        savedVisibility.forEach((visible: boolean, i: number) => {
          if (this.allVerticalTabs[i]) {
            this.allVerticalTabs[i].visible = visible;
          }
        });
      } else {
        for (let tab of this.allVerticalTabs) {
          tab.visible = true;
        }
      }

      this.verticalTabs = this.allVerticalTabs.filter(tab => tab.visible === true);

      // Always start on Surveys tab (index 3) with Uncertainty Properties sidebar
      const surveysTabIndex = 3;
      this.selectedTabIndex = surveysTabIndex;
      this._internalUserCommonService.selectedTabIndex = surveysTabIndex;
      const selectedTabKey = this.tabs[surveysTabIndex]?.key;
      this._internalUserCommonService.tabChanged.emit(selectedTabKey);
      this.updateVerticalTab('uncertaintyProperties');
      this._internalUserCommonService.isNavigatingFromDashboard = false;

      this.cdRef.detectChanges();
    }, 100);
  }

  toggleScreen() {
    let e = document.getElementsByClassName('well-details-fullscreen');
    const hasClass = e[0].classList.contains('fullscreen');
    if (hasClass) {
      e[0].classList.remove('fullscreen');
      this.isFullscreen = false;
    } else {
      e[0].classList.add('fullscreen');
      this.isFullscreen = true;
    }
  }

  openWellInNewTab(){
    let wellId = window.location.href.split('/').filter(Boolean).pop();
    this._communicationService.getCompressedWell(wellId)
      .pipe(takeUntil(this.destroy$))
      .subscribe((response: any) => {
      this._internalUserCommonService.selectedCompressedWell = response.Data
      let wellFromServer : Well = this._internalUserCommonService.parseCompressedData(response.Data);
      this.selectedUncompressedData.push(wellFromServer);
      this._internalUserCommonService.selectedWellDataForInternalUser = wellFromServer ;
      this._internalUserCommonService.sacredWell =  _.cloneDeep(wellFromServer);
    })
  }

  onContentResize({ height }: NzResizeEvent): void {
    cancelAnimationFrame(this.id);
    this.id = requestAnimationFrame(() => {
      this.contentHeight = height!;
      this.saveDashboardPanelHeight();
      // Notify the active tab component so it can recalculate table heights
      this.notifyActiveTabResize();
      setTimeout(() => {
        this.updateScrollDimensions()
      }, 1000);
    });

  }

  private notifyActiveTabResize(): void {
    const activeTabKey = this.tabs[this.selectedTabIndex]?.key;
    const activeComponent = this.mainTabs?.componentInstances?.[activeTabKey];
    if (activeComponent?.instance?.refreshData) {
      setTimeout(() => activeComponent.instance.refreshData(), 50);
    }
  }

  /**
   * Save dashboard panel height to global state so it persists across tab/page switches
   */
  private saveDashboardPanelHeight(): void {
    const email = this._commonService.userInfo?.email;
    if (!email) return;

    const globalSettings = this._userStateService.getCachedGlobalSettings() || {} as GlobalSettings;
    globalSettings.wellDetailsDashboardPanelHeight = this.contentHeight;
    this._userStateService.saveGlobalState(email, globalSettings);
  }

  /**
   * Restore dashboard panel height from global state
   */
  private restoreDashboardPanelHeight(): void {
    const globalSettings = this._userStateService.getCachedGlobalSettings();
    if (globalSettings?.wellDetailsDashboardPanelHeight && globalSettings.wellDetailsDashboardPanelHeight > 0) {
      this.contentHeight = globalSettings.wellDetailsDashboardPanelHeight;
    }
  }


  onSideResize({ width }: NzResizeEvent): void {
    cancelAnimationFrame(this.id);
    this.id = requestAnimationFrame(() => {
      this.siderWidth = width!;
    });
  }




  showEachComponentOnClick(){

  }


  allVerticalTabs = [
    { title: 'Well Properties', component: WellPropertiesComponent, key: 'wellProperties', visible: true },
    { title: 'Run Property', component: RunPropertiesComponent, key: 'runProperties', visible: true },
    { title: 'Solution Properties', component: ShowSolutionPropertiesComponent, key: 'solutionProperties', visible: true },
    { title: 'Uncertainty Properties', component: UncertaintyPropertiesComponent, key: 'uncertaintyProperties', visible: true },
    { title: 'Waypoint Properties', component: WaypointPropertiesComponent, key: 'waypointComponent', visible: true },
  ];

  verticalTabs = [...this.allVerticalTabs];



  verticalSelectedTab(index: number): void {
    this._internalUserCommonService.verticalTabselectedTabIndex = index;
    this.isPropertiesPanelCollapsed = true;
  }

  tabToSidebarTabMapping = {
    'runComponent': 'solutionProperties',
    'surveysComponent': 'uncertaintyProperties',
    'WaypointsComponent': 'waypointComponent',
    'uncertaintyComponent': 'uncertaintyProperties',
  };


  selectedTabIndex = 3; // Default to Surveys tab
  public tabs:Array<any> = [
    { title: 'Runs', component: RunsComponent, key: 'runComponent' },
    //{ title: 'Mag Settings', component: MagSettingsComponent, key: 'magSettingsComponent' },
    { title: 'Mag Settings', component: WaypointsComponent, key: 'WaypointsComponent' },
    { title: 'Originals', component: OriginalsComponent, key: 'originalsComponent' },
    { title: 'Surveys', component: SurveysComponent, key: 'surveysComponent' },
    { title: 'Charts', component: ChartsComponent, key: 'chartsAcceptanceComponent' },
    { title: 'Plan', component: PlanComponent, key: 'plansComponent' },
    { title: 'Uncertainty', component: UncertaintyComponent, key: 'uncertaintyComponent' }
  ];

  selectTab(index: number) {
    this.selectedTabIndex = index;
    if (index >= 0 && index < this.tabs.length) {
      this.selectedTabIndex = index;
      this._internalUserCommonService.selectedTabIndex = index;
      const selectedTabKey = this.tabs[index]?.key;
      this._internalUserCommonService.tabChanged.emit(selectedTabKey);
      if (selectedTabKey && this.tabToSidebarTabMapping[selectedTabKey]) {
        this.updateVerticalTab(this.tabToSidebarTabMapping[selectedTabKey]);
      }
    }
  }

  updateVerticalTab(selectedKey: string) {
    const verticalTabIndex = this.verticalTabs.findIndex(tab => tab.key === selectedKey);
    if (verticalTabIndex !== -1) {
      this._internalUserCommonService.verticalTabselectedTabIndex = verticalTabIndex;
    }
  }

  updateVerticalTabsVisibility(visibilityArray: boolean[]) {
    for (let i = 0; i < this.allVerticalTabs.length && i < visibilityArray.length; i++) {
      this.allVerticalTabs[i].visible = visibilityArray[i];
    }

    this.verticalTabs = [];
    for (let tab of this.allVerticalTabs) {
      if (tab.visible === true) {
        this.verticalTabs.push(tab);
      }
    }

    const selectedIndex = this._internalUserCommonService.verticalTabselectedTabIndex;
    if (this.verticalTabs.length === 0) {
      this._internalUserCommonService.verticalTabselectedTabIndex = 0;
    } else if (selectedIndex >= this.verticalTabs.length) {
      this._internalUserCommonService.verticalTabselectedTabIndex = 0;
    }

    this.cdRef.detectChanges();
  }

  isPropertiesPanelCollapsed = false;


  closePropertiesPanel(){
    this.isPropertiesPanelCollapsed = true
  }


  async updateScrollDimensions() {
    // Prevent rapid multiple calls causing flickering during scroll
    if (this.isUpdatingScrollDimensions) {
      return;
    }
    
    this.isUpdatingScrollDimensions = true;
    
    // Don't update tableScroll here - let child components handle it with their own calculations
    // This prevents flickering from parent and children setting different values
    
    // Emit event to trigger all child tab components (surveys, originals, etc.) to recalculate their heights
    // Only emit if this update was NOT triggered by a subscription (prevents circular updates)
    if (!this.isUpdatingFromSubscription) {
      this._internalUserCommonService.updateContentHeight.emit(true);
    }
    
    this.cdRef.detectChanges();
    
    // Reset flag after delay to allow next update - matches child component timing
    setTimeout(() => {
      this.isUpdatingScrollDimensions = false;
    }, 400);
  }

  ngAfterViewInit(): void {
    // Set initial tableScroll value to prevent undefined state
    this._internalUserCommonService.tableScroll = { x: '1200px', y: '700px' };
    
    // Trigger children to calculate proper dimensions
    this.updateScrollDimensions();
    setTimeout(() => {
      this.dynamicTitleService.init('Well Details :  ' + this._internalUserCommonService.selectedWellDataForInternalUser?.Name);
  },0);
  this._internalUserCommonService.isSurveyUpdated.pipe(takeUntil(this.destroy$)).subscribe(data=>{
      this.dynamicTitleService.init('Well Details :  ' + this._internalUserCommonService.selectedWellDataForInternalUser?.Name);
    })
    
    // Listen for window resize events from child components
    this.updateTableScrollDimensionsListener = () => {
      this.updateScrollDimensions();
    };
    window.addEventListener('updateTableScrollDimensions', this.updateTableScrollDimensionsListener);
  }

  ngOnDestroy(): void {
    // Clean up event listener to prevent memory leaks
    if (this.updateTableScrollDimensionsListener) {
      window.removeEventListener('updateTableScrollDimensions', this.updateTableScrollDimensionsListener);
    }
    
    // Clear any pending timeouts
    if (this.resizeTimeout) {
      clearTimeout(this.resizeTimeout);
    }
    
    if (this.menuToggleTimeout) {
      clearTimeout(this.menuToggleTimeout);
    }
    
    if (this.contentHeightTimeout) {
      clearTimeout(this.contentHeightTimeout);
    }

    this.destroy$.next();
    this.destroy$.complete();
  }

  openUserGuide() {
    this.isHelpModalVisible = true;
  }

  closeHelpModal() {
    this.isHelpModalVisible = false;
  }

}
