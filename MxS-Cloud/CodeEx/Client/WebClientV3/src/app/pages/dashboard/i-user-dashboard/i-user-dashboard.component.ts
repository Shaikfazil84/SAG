import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ChangeDetectorRef, Component, Input, OnDestroy, OnInit } from '@angular/core';
import { NavigationEnd, Router } from '@angular/router';
import { CdkDragDrop, DragDropModule, moveItemInArray } from '@angular/cdk/drag-drop';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzGridModule } from 'ng-zorro-antd/grid';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzModalRef, NzModalService } from 'ng-zorro-antd/modal';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzDropDownModule } from 'ng-zorro-antd/dropdown';
import { NzMenuModule } from 'ng-zorro-antd/menu';
import { NzSliderModule } from 'ng-zorro-antd/slider';
import { filter, first, Subscription, take, Subject, takeUntil } from 'rxjs';
import { MxSASAModeEnum } from 'src/app/enums/MxSASAModeEnum';
import { MxSASAStatusEnum } from 'src/app/enums/MxSASAStatusEnum';
import { MxSState } from 'src/app/enums/MxSState';
import { MxSUnitSystemEnum } from 'src/app/enums/MxSUnitSystemEnum';
import { MxSWellStatus } from 'src/app/enums/MxSWellStatus';
import { MxSIfsStatus, IFS_STATUS_TEXT, IFS_STATUS_COLOR } from 'src/app/enums/MxSIfsStatus';
import { Well } from 'src/app/models/Well';
import { UnitFromatPipe } from 'src/app/pipes/unit-fromat.pipe';
import { CommunicationService } from 'src/app/services/communication.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { UnitsHandlingService } from 'src/app/services/units-handling.service';
import { UserStateService } from 'src/app/services/user-state.service';
import { CommonService } from 'src/app/services/common.service';

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

@Component({
  selector: 'app-i-user-dashboard',
  standalone: true,
  imports: [NzCardModule, NzIconModule, NzGridModule, CommonModule, NzTableModule, UnitFromatPipe, DragDropModule, NzDropDownModule, NzMenuModule, NzSliderModule, FormsModule],
  templateUrl: './i-user-dashboard.component.html',
  styleUrl: './i-user-dashboard.component.less'
})
export class InternalUserDashboardComponent implements OnInit, OnDestroy {
  private destroy$ = new Subject<void>();

  @Input() enableZoom: boolean = true; // Control zoom feature - true for /dashboard, false for /home

  public selecteddashboardDataData: any[] = [];
  public lastSelectedRow: number | null = null;
  public wellStatusList = MxSWellStatus;
  public ASAStatusEnum = MxSASAStatusEnum;
  public ASAModeEnum = MxSASAModeEnum;
  public WellStatus = MxSWellStatus;
  public WellUnitSystem = MxSUnitSystemEnum;
  private newSurveyCountStartDepth: Map<string, number> = new Map<string, number>();
  public isGridViewEnabled: boolean = false;
  public wellUpdatedConfirmModal?: NzModalRef;
  private wellChangeSubscription?: Subscription;
  private bracketsSubscription?: Subscription;
  private wellListUpdatedSubscription?: Subscription;
  public useBracketsOnDashboard: boolean = false;
  public contextMenuVisible: boolean = false;
  public contextMenuPosition = { x: '0px', y: '0px' };
  public contextMenuWellId: string = null;
  public showSlider: boolean = false;
  public zoomLevel: number = 50; // Slider position at 50% (middle) = 0% actual zoom (baseline)
  private openedWellWindows: Map<string, Window> = new Map<string, Window>();

  constructor(public _internalUserCommonService: InternalUserCommonService,
    private _communicationService: CommunicationService,
    public _unitsHandlingService: UnitsHandlingService,
    private modal: NzModalService,
    private router: Router,
    private cdr: ChangeDetectorRef,
    private _userStateService: UserStateService,
    public _commonService: CommonService) {

    this._internalUserCommonService.modelService = modal;
  }

  ngOnInit(): void {
    // Wait for database to load before loading dashboard settings
    this._userStateService.stateLoaded$.pipe(take(1)).subscribe(() => {
      this.loadDashboardSettings();
    });
    
    // Default to true
    this.useBracketsOnDashboard = true;
    
    // Subscribe to useBracketsOnDashboard changes
    this.bracketsSubscription = this._internalUserCommonService.useBracketsOnDashboardChanged.subscribe(value => {
      this.useBracketsOnDashboard = value;
      this.cdr.detectChanges();
    });
    
    // Subscribe to well changes to update dashboard
    this.wellChangeSubscription = this._internalUserCommonService.isWellAddedOrRemovedFromDashboard.subscribe(() => {
      this.cdr.detectChanges();
    });

    // Repaint when the well list / IFS statuses are refreshed.
    this.wellListUpdatedSubscription = this._internalUserCommonService.wellListUpdated.subscribe(() => {
      this.cdr.detectChanges();
    });

    // Debug: Log all ProcessingStatus values to see what we're getting
    setTimeout(() => {
      this._internalUserCommonService.internalWellListArr.forEach((well, index) => {
      });
    }, 1000);
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
    
    if (this.wellChangeSubscription) {
      this.wellChangeSubscription.unsubscribe();
    }
    if (this.bracketsSubscription) {
      this.bracketsSubscription.unsubscribe();
    }
    if (this.wellListUpdatedSubscription) {
      this.wellListUpdatedSubscription.unsubscribe();
    }
  }

  // TrackBy function to help Angular detect changes in the well list
  trackByWellId(index: number, well: Well): string {
    return well.Id;
  }

  navigateToDetails(wellId) {
    if (this._internalUserCommonService.selectedWellDataForInternalUser &&
      this._internalUserCommonService.selectedWellDataForInternalUser?.isWellUpdated) {
      this.showConfirmationPopup(wellId);
    }
    else {
      this.redirectWellToSelectedWellDetailsPage(wellId)
    }
  }

  // navigateToDetails(wellId: string) {
  //   this.redirectWellToSelectedWellDetailsPage(wellId);
  //   if (this.showConfirmationPopup() &&  this._internalUserCommonService.selectedWellDataForInternalUser?.isWellUpdated) {
  //       this.redirectWellToSelectedWellDetailsPage(wellId);
  //   }
  // }

  async showConfirmationPopup(targetWellId: string): Promise<void> {
    if (this._internalUserCommonService.selectedWellDataForInternalUser &&
      this._internalUserCommonService.selectedWellDataForInternalUser?.isWellUpdated) {

      // Show validation-aware modal and wait for user decision
      const shouldNavigate = await this._internalUserCommonService.showNavigationModal();
      
      if (shouldNavigate) {
        // User chose Save (and it completed) or Discard - proceed with navigation
        this.redirectWellToSelectedWellDetailsPage(targetWellId);
      }
      // If shouldNavigate is false, user clicked Cancel/Stay - do nothing (stay on current page)
    }
  }


  async redirectWellToSelectedWellDetailsPage(wellId: string) {
    loadingServiceShow(1, 'addwellbtn', true, 'Updating Well');
    const isOnWellDetailsPage = window.location.href.includes('well-details');

    // Set flag to indicate navigation from dashboard (pinned well)
    this._internalUserCommonService.isNavigatingFromDashboard = true;

    await this.router.navigateByUrl('/well-details/' + wellId);

    if (isOnWellDetailsPage) {
      await this._internalUserCommonService.selecteWellDetails(wellId);
        loadingServiceHide('addwellbtn');

    } else {
      setTimeout(() => {
        this._internalUserCommonService.selecteWellDetails(wellId);
         loadingServiceHide('addwellbtn');
      }, 100);
    }

  }



  setDashboardView(e) {
    this.isGridViewEnabled = e;
    this.saveDashboardSettings();
  }
  public isSelected(rowData: any): boolean {
    return this.selecteddashboardDataData.includes(rowData);
  }

  public onSelectRow(event: MouseEvent, rowData: any, rowIndex: number): void {
    if (!(event.ctrlKey || event.shiftKey)) {
      this.clearSelection();
    }
    this.clearSelection();
    this.selecteddashboardDataData.push(rowData);
    this.lastSelectedRow = rowIndex;
  }

  public onGridRowClick(event: MouseEvent, rowData: any, rowIndex: number): void {
    // In standalone well window, don't navigate (well details already shown)
    if (this._internalUserCommonService.isStandaloneWellWindow) {
      return;
    }
    this.onSelectRow(event, rowData, rowIndex);
    this.navigateToDetails(rowData.Id);
  }

  public clearSelection(): void {
    this.selecteddashboardDataData = [];
    this.lastSelectedRow = null;
  }

  public openWell(well) {
    // this._internalUserCommonService.addWellToDashboard(well);
    window.open('open-well/' + well.Id, '_blank');
  }

  showConfirm(wellId: string): void {
    const wellData = this._internalUserCommonService.selectedWellDataForInternalUser;

    if (wellData.isWellUpdated) {
      this.wellUpdatedConfirmModal = this.modal.confirm({
        nzTitle: 'Well is modified. Are you sure you want to redirect?',
        nzContent: 'When clicked the OK button, changes will not be saved.',
        nzOnOk: () => this.handleWellRedirection(wellId)
      });
    }
  }

  private handleWellRedirection(wellId: string) {
    this._internalUserCommonService.selectedWellDataForInternalUser = this._internalUserCommonService.sacredWell
    this._internalUserCommonService.updateWellData(this._internalUserCommonService.selectedWellDataForInternalUser, this._internalUserCommonService.selectedWellDataForInternalUser.Id)
    this._internalUserCommonService.wellModifiedStatus(
      this._internalUserCommonService.selectedWellDataForInternalUser.Id,
      false
    );
    setTimeout(() => {
      this.redirectWellToSelectedWellDetailsPage(wellId);
    }, 100);
  }


  public unlockWell(well: Well) {
    if (well) {
      if (!well.Locked) {
        this._internalUserCommonService.showErrorNotification(well.Name + ' ' + 'is already unlocked')
      }
      else {
        loadingServiceShow(1, 'addwellbtn', true, 'Unlocking Well');
        this._communicationService.unlockWell(well.Id)
          .pipe(takeUntil(this.destroy$))
          .subscribe((response: any) => {
          if (response.Success) {
            let wellIndex = this._internalUserCommonService.internalWellListArr.findIndex(x => x.Id == well.Id);
            this._internalUserCommonService.internalWellListArr[wellIndex].Locked = false;
            this._internalUserCommonService.internalWellListArr[wellIndex].LockedBy = "";
            this._internalUserCommonService.internalWellListArr[wellIndex].isWellUpdatedWithin24hours = true;
            loadingServiceHide('addwellbtn');
            this._internalUserCommonService.showSuccessNotification(well.Name + ' Unlocked Successfully')
          }
        }, (err) => {
          this._internalUserCommonService.errorHandeling(err)
        })
      }
    }
  }

  public lockWell(well: Well) {
    if (well) {
      if (well.Locked) {
        this._internalUserCommonService.showErrorNotification(well.Name + ' ' + 'is already locked')
      }
      else {
        loadingServiceShow(1, 'addwellbtn', true, 'Well locked successfully');
        this._communicationService.lockWell(well.Id)
          .pipe(takeUntil(this.destroy$))
          .subscribe((response: any) => {
          if (response.Success) {
            let wellIndex = this._internalUserCommonService.internalWellListArr.findIndex(x => x.Id == well.Id);
            this._internalUserCommonService.internalWellListArr[wellIndex].Locked = false;
            this._internalUserCommonService.internalWellListArr[wellIndex].LockedBy = "";
            this._internalUserCommonService.internalWellListArr[wellIndex].isWellUpdatedWithin24hours = true;
            loadingServiceHide('addwellbtn');
            this._internalUserCommonService.showSuccessNotification(well.Name + ' Locked Successfully')
          }
        }, (err) => {
          this._internalUserCommonService.errorHandeling(err)
        })
      }
    }
  }

  public editWellFromDashboard(dashboardData: any): void {  // Set the well as active in the array
    this._internalUserCommonService.internalWellListArr.forEach(well => {
      well.isActiveWell = (well.Id === dashboardData.Id);
    });   // Set the selected well in the service
    this._internalUserCommonService.selectedWellDataForInternalUser = dashboardData;

    // Navigate to home page first
    this.router.navigate(['/home']).then(() => {
      // Wait for component to initialize
      setTimeout(() => {
        this._internalUserCommonService.isFromHorizontalMenu = true;
        this._internalUserCommonService.triggerEventFromHorizontalMenu.emit('editWell');
      }, 100);
    });
  }

  public onCardClick(event: any, wellId: number): void {
    // Don't navigate if clicking on action buttons
    const target = event.target as HTMLElement;
    const actionIcon = target.closest('.action-icon');

    if (actionIcon) {
      event.stopPropagation();
      event.preventDefault();
      return;
    }

    // In standalone well window, don't navigate (well details already shown)
    if (this._internalUserCommonService.isStandaloneWellWindow) {
      return;
    }

    this.navigateToDetails(wellId);
  }

  public testRemoveClick(event: any, dashboardData: any): void {
    // CRITICAL: Stop ALL event propagation IMMEDIATELY
    if (event) {
      event.stopPropagation();
      event.preventDefault();
      event.stopImmediatePropagation(); // Stop other listeners on the same element
    }

    // Find the actual well object from the service array to ensure we have the latest state
    const wellFromService = this._internalUserCommonService.internalWellListArr.find(w => w.Id === dashboardData.Id);
    if (wellFromService) {
      this._internalUserCommonService.removeWellFromDashboard(wellFromService);
    } else {
      console.error('❌ Well not found in service array!', dashboardData.Name);
    }
  }

  /**
   * Check if a well has any pending runs
   */
  public hasPendingRuns(well: any): boolean {
    if (!well || !well.Runs || well.Runs.length === 0) {
      return false;
    }

    // Check if any run in the well has IsPending = true
    return well.Runs.some(run => run.IsPending === true);
  }

  public getIfsStatusText(status: number): string {
    return IFS_STATUS_TEXT[status ?? MxSIfsStatus.NA] ?? 'NA';
  }

  public getIfsStatusColor(status: number): string {
    return IFS_STATUS_COLOR[status ?? MxSIfsStatus.NA] ?? IFS_STATUS_COLOR[MxSIfsStatus.NA];
  }

  /**
   * Handle card drop event for reordering dashboard wells
   */
  onCardDrop(event: CdkDragDrop<any[]>): void {
    const visibleWells = this._internalUserCommonService.internalWellListArr.filter(well => well.isAddToDashboardBtnDisable);

    if (event.previousIndex !== event.currentIndex) {
      // Find the indices in the full array
      const draggedWell = visibleWells[event.previousIndex];
      const targetWell = visibleWells[event.currentIndex];

      const fullArrayPreviousIndex = this._internalUserCommonService.internalWellListArr.findIndex(w => w.Id === draggedWell.Id);
      const fullArrayCurrentIndex = this._internalUserCommonService.internalWellListArr.findIndex(w => w.Id === targetWell.Id);

      // Move item in the full array
      moveItemInArray(this._internalUserCommonService.internalWellListArr, fullArrayPreviousIndex, fullArrayCurrentIndex);

      // Trigger change detection
      this.cdr.detectChanges();
    }
  }
  public getASALeftValue(dashboardData: any): number {
    if (dashboardData.ASAMode === MxSASAModeEnum.OFF ||
      dashboardData.ASAMode === MxSASAModeEnum.Simulation) {
      return 0;
    }
    return dashboardData.ASAPendingSessionCount;
  }

  public onContextMenu(event: MouseEvent, wellId: string): void {
    event.preventDefault();
    event.stopPropagation();
    
    // In standalone well window, don't show context menu (redundant - well already open)
    if (this._internalUserCommonService.isStandaloneWellWindow) {
      return;
    }
    
    this.contextMenuPosition = {
      x: event.clientX + 'px',
      y: event.clientY + 'px'
    };
    this.contextMenuWellId = wellId;
    this.contextMenuVisible = true;
  }

  public closeContextMenu(): void {
    this.contextMenuVisible = false;
    this.contextMenuWellId = null;
  }

  public closeAllWells(): void {
    // Close all opened well windows
    this.openedWellWindows.forEach((win) => {
      if (win && !win.closed) {
        win.close();
      }
    });
    this.openedWellWindows.clear();
    
    // Remove all wells from dashboard using the proper service method
    const wellsToRemove = this._internalUserCommonService.internalWellListArr.filter(well => well.isAddToDashboardBtnDisable);
    
    wellsToRemove.forEach(well => {
      this._internalUserCommonService.removeWellFromDashboard(well);
    });
    
    this.closeContextMenu();
  }

  public resetZoom(): void {
    this.zoomLevel = 50; // Reset slider to middle (50%) = 0% actual zoom (baseline)
    this.saveZoomLevel();
    this.closeContextMenu();
  }

  public toggleSlider(): void {
    if (!this.enableZoom) return; // Don't show slider if zoom is disabled
    this.showSlider = !this.showSlider;
    this.closeContextMenu();
  }

  public onZoomChange(value: number): void {
    this.zoomLevel = value;
    this.saveZoomLevel();
  }

  // Get actual zoom percentage for display (slider 50 = 0%, slider 0 = -50%, slider 100 = +50%)
  public getActualZoom(): number {
    return this.zoomLevel - 50;
  }

  public isWellOpenedInNewTab(wellId: string): boolean {
    const win = this.openedWellWindows.get(wellId);
    return win != null && !win.closed;
  }

  public editWellFromContextMenu(): void {
    if (!this.canEditWell()) {
      this.closeContextMenu();
      return;
    }

    const wellData = this.getWellDataFromContextMenu();
    if (wellData) {
      this.editWellFromDashboard(wellData);
      this.closeContextMenu();
    }
  }

  public canEditWell(): boolean {
    if (!this.contextMenuWellId) return false;
    const wellData = this.getWellDataFromContextMenu();
    if (!wellData) return false;
    
    // Use same condition as home component - well must be locked by current user to edit
    return wellData.LockedBy?.toLowerCase() === this._commonService.userInfo?.email?.toLowerCase();
  }

  private getWellDataFromContextMenu(): any {
    return this._internalUserCommonService.internalWellListArr.find(
      well => well.Id === this.contextMenuWellId
    );
  }

  public openWellInNewTab(): void {
    if (this.contextMenuWellId) {
      const win = window.open('/open-well/' + this.contextMenuWellId, '_blank');
      if (win) {
        this.openedWellWindows.set(this.contextMenuWellId, win);
      }
      this.closeContextMenu();
    }
  }

  /**
   * Close the zoom slider
   */
  public closeSlider(): void {
    this.showSlider = false;
  }

  /**
   * Load dashboard settings from database or localStorage fallback
   */
  private loadDashboardSettings(): void {
    const email = this._commonService.userInfo?.email;
    
    if (!email) {
      // Default to Card view and 50% zoom
      this.isGridViewEnabled = false;
      this.zoomLevel = 50;
      return;
    }

    // Load from database cache (populated during login)
    const globalSettings = this._userStateService.getCachedGlobalSettings();
    
    // Use 'dashboardLayout' key (not 'dashboardView' which is for position Top/Left)
    if (globalSettings?.['dashboardLayout']) {
      // Database has settings
      this.isGridViewEnabled = globalSettings['dashboardLayout'] === 'Grid';
      // Update the service value that the template uses
      this._internalUserCommonService.selectedDashboardLayout = globalSettings['dashboardLayout'];
    } else {
      // No DB data - use defaults (Card view)
      this.isGridViewEnabled = false;
      this._internalUserCommonService.selectedDashboardLayout = 'Dashboard'; // 'Dashboard' = Card view
    }
    
    // Load zoom level from database only if zoom is enabled
    if (this.enableZoom) {
      if (globalSettings?.['dashboardZoom'] !== undefined) {
        this.zoomLevel = globalSettings['dashboardZoom'];
      } else {
        this.zoomLevel = 50; // Default to 50%
      }
    } else {
      this.zoomLevel = 0; // No zoom for home page
    }
  }

  /**
   * Save dashboard settings to both localStorage and database
   */
  private saveDashboardSettings(): void {
    const email = this._commonService.userInfo?.email;
    
    if (!email) {
      return;
    }

    // Save to localStorage immediately
    try {
      localStorage.setItem('dashboardView', JSON.stringify(this.isGridViewEnabled));
    } catch (e) {
      // Silent fail
    }

    // Save to database (debounced + auto-save)
    const globalSettings = this._userStateService.getCachedGlobalSettings() || {};
    // Use 'dashboardLayout' key to match Header component
    // Values: 'Grid' for grid view, 'Dashboard' for card view (matches header dropdown)
    globalSettings['dashboardLayout'] = this.isGridViewEnabled ? 'Grid' : 'Dashboard';
    
    this._userStateService.saveGlobalState(email, globalSettings);
  }

  /**
   * Save zoom level to database
   */
  private saveZoomLevel(): void {
    if (!this.enableZoom) return; // Don't save if zoom is disabled
    
    const email = this._commonService.userInfo?.email;
    
    if (!email) {
      return;
    }

    // Save to database (debounced + auto-save)
    const globalSettings = this._userStateService.getCachedGlobalSettings() || {};
    globalSettings['dashboardZoom'] = this.zoomLevel;
    
    this._userStateService.saveGlobalState(email, globalSettings);
  }

}
