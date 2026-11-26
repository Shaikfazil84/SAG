import { Component, OnInit, OnDestroy, HostListener } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { CommonModule } from '@angular/common';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { Subject } from 'rxjs';
import { take, takeUntil } from 'rxjs/operators';
import * as _ from 'lodash';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { CommonService } from 'src/app/services/common.service';
import { CommunicationService } from 'src/app/services/communication.service';
import { SignalRService } from 'src/app/services/signalr.service';
import { ThemeService } from 'src/app/services/theme.service';
import { InternalUsersWellDetailsComponent } from '../well-details/i-user-well-details/i-user-well-details.component';
import { Well } from 'src/app/models/Well';
import { environment } from 'src/environments/environment';

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

@Component({
  selector: 'app-open-well',
  standalone: true,
  imports: [CommonModule, NzSpinModule, InternalUsersWellDetailsComponent],
  templateUrl: './open-well.component.html',
  styleUrl: './open-well.component.less'
})
export class OpenWellComponent implements OnInit, OnDestroy {
  isLoading = true;
  errorMessage: string;
  environment = environment;
  private wellId: string;
  private destroy$ = new Subject<void>();
  private isWindowClosing = false;

  constructor(
    private route: ActivatedRoute,
    public _internalUserCommonService: InternalUserCommonService,
    public _commonService: CommonService,
    private _communicationService: CommunicationService,
    private _signalRService: SignalRService,
    private _themeService: ThemeService
  ) {}

  ngOnInit(): void {
    this.wellId = this.route.snapshot.paramMap.get('wellId');
    if (this._internalUserCommonService.isWebpageLoaded) {
      this.loadWell();
    } else {
      this._internalUserCommonService.isWebPageLoader
        .pipe(take(1), takeUntil(this.destroy$))
        .subscribe(() => this.loadWell());
    }
  }

  private async loadWell(): Promise<void> {
    try {
      loadingServiceShow(1, 'openwell', true, 'Loading Well');

      const response: any = await this._communicationService
        .getCompressedWell(this.wellId)
        .pipe(take(1))
        .toPromise();

      const well: Well = this._internalUserCommonService.parseCompressedData(response.Data);
      well.isAddToDashboardBtnDisable = true;
      well.isActiveWell = true;

      // Add to tracking arrays so updateWellData can find and update them
      this._internalUserCommonService.internalWellListArr.push(well);
      this._internalUserCommonService.selectedUncompressedData.push(well);
      this._internalUserCommonService.filteredWellList = [...this._internalUserCommonService.internalWellListArr];

      // Set as selected BEFORE updateWellData so that event emissions work
      this._internalUserCommonService.selectedWellDataForInternalUser = well;

      // Mark as standalone well window - dashboard well name should not be clickable
      this._internalUserCommonService.isStandaloneWellWindow = true;

      // Load General Options from localStorage BEFORE updateWellData so that settings like
      // scrollToBottomEnabled are correct when applyFilters() reads them during initial data load.
      this.loadGeneralOptionsFromLocalStorage();

      // Process surveys, charts, etc.
      this._internalUserCommonService.updateWellData(well, this.wellId);

      // Clone the processed well as sacred copy for save-diff
      this._internalUserCommonService.sacredWell = _.cloneDeep(
        this._internalUserCommonService.selectedWellDataForInternalUser
      );
      this._internalUserCommonService.internalUserdashboardCardCount = 1;

      // Fetch zone/coordinate data
      this._internalUserCommonService.fetchZoneDataForWell(well);

      // Pin well for SignalR real-time updates
      this._signalRService.pinWell([this.wellId]);

      // Initialize SignalR subscriptions for real-time updates
      this._internalUserCommonService.initializeSignalRSubscriptions();

      // Set browser tab title
      document.title = (well.Name || 'Well') + ' - MaxSurvey';

      this.isLoading = false;
      loadingServiceHide('openwell');
    } catch (error) {
      console.error('Error loading well:', error);
      this.errorMessage = 'Failed to load well data. Please try again.';
      this.isLoading = false;
      loadingServiceHide('openwell');
    }
  }

  private loadGeneralOptionsFromLocalStorage(): void {
    const svc = this._internalUserCommonService;

    const autoProcess = localStorage.getItem('autoProcessSurvey');
    if (autoProcess !== null) svc.isAutoProcessEnabled = autoProcess === 'true';

    const scrollToEnd = localStorage.getItem('scrollToEnd');
    svc.scrollToBottomEnabled.next(scrollToEnd !== null ? scrollToEnd === 'true' : true);

    const showDecimal = localStorage.getItem('showDecimalDegrees');
    svc.showDecimalDegrees = showDecimal === 'true';

    const persistSort = localStorage.getItem('persistSortOrder');
    svc.persistSortOrder = persistSort !== null ? persistSort === 'true' : false;

    const mergeAll = localStorage.getItem('mergeAllSpreadsheet');
    svc.mergeAllSpreadsheet = mergeAll !== null ? mergeAll === 'true' : false;

    const reprocessWarn = localStorage.getItem('reprocessDefinitiveWarning');
    svc.reprocessDefinitiveWarning = reprocessWarn !== null ? reprocessWarn === 'true' : true;

    const defPosWarn = localStorage.getItem('definitivePositionWarning');
    svc.definitivePositionWarning = defPosWarn !== null ? defPosWarn === 'true' : true;
  }

  @HostListener('window:beforeunload')
  onBeforeUnload(): void {
    // Mark that window is closing (not just route change)
    this.isWindowClosing = true;
    this.cleanup();
  }

  ngOnDestroy(): void {
    this.cleanup();
  }

  private cleanup(): void {
    this.destroy$.next();
    this.destroy$.complete();
    
    // Only remove well from arrays if window is actually closing
    // If just navigating to /well-details in same window, keep the well in dashboard
    if (this.wellId && this.isWindowClosing) {
      this._signalRService.unPinWell(this.wellId);
      // Remove well from singleton service arrays to free memory
      const idx = this._internalUserCommonService.internalWellListArr.findIndex(w => w.Id === this.wellId);
      if (idx !== -1) this._internalUserCommonService.internalWellListArr.splice(idx, 1);
      const idx2 = this._internalUserCommonService.selectedUncompressedData.findIndex(w => w.Id === this.wellId);
      if (idx2 !== -1) this._internalUserCommonService.selectedUncompressedData.splice(idx2, 1);
      // Reset standalone window flag
      this._internalUserCommonService.isStandaloneWellWindow = false;
    }
  }
}
