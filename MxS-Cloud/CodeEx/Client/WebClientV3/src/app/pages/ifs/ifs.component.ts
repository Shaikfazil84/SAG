import { CommonModule } from '@angular/common';
import { ChangeDetectionStrategy, ChangeDetectorRef, Component, OnDestroy, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { Subject, switchMap, map, takeUntil } from 'rxjs';
import { FormsModule } from '@angular/forms';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzEmptyModule } from 'ng-zorro-antd/empty';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzTableModule, NzTableSortOrder } from 'ng-zorro-antd/table';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzToolTipModule } from 'ng-zorro-antd/tooltip';
import { IfsResultsComponent } from './ifs-results/ifs-results.component';
import { ExternalUserIfsComponent } from './e-user-ifs/e-user-ifs.component';
import { CommunicationService } from 'src/app/services/communication.service';
import { IfsResultsResponse, IfsUploadRow, IfsTableColumn, IfsSubmitUploadRowsRequest } from 'src/app/models/Ifs/IfsModels';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { UnitsHandlingService } from 'src/app/services/units-handling.service';
import { CommonService } from 'src/app/services/common.service';
import { SignalRService } from 'src/app/services/signalr.service';
import { UserStateService } from 'src/app/services/user-state.service';
import { IfsLoaderService } from 'src/app/services/ifs-loader.service';
import { initializeUserState, UserStateManager } from 'src/app/core/user-state.mixin';
import { DraggableModalDirective } from 'src/app/directives/draggable-modal.directive';

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

@Component({
  selector: 'app-ifs',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NzIconModule,
    NzEmptyModule,
    NzSelectModule,
    NzFormModule,
    NzButtonModule,
    NzModalModule,
    NzTableModule,
    NzCheckboxModule,
    NzToolTipModule,
    DraggableModalDirective,
    IfsResultsComponent,
    ExternalUserIfsComponent
  ],
  templateUrl: './ifs.component.html',
  styleUrl: './ifs.component.less',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class IfsComponent implements OnDestroy, OnInit {
  private destroy$ = new Subject<void>();

  readonly window = window;
  currentStep = 0;
  calculationResponse: IfsResultsResponse | null = null;
  isProcessing = false;
  activeIfsTab: 'data' | 'inputs' | 'filteredCi' | 'calc' | 'charts' = 'data';

  private _wellId: string | null = null;
  isLoading = false;
  activeSessionId: string | null = null;

  private _externalLoaderActive = false;
  private userStateManager: UserStateManager | null = null;
  private _selectedRunNumber: string = '';

  configBarDepthIncrement: number | null = null;
  configBarStartDepth: number | null = null;

  // rounds to 1 decimal without thousands-separator grouping
  formatConfigBarValue(value: number | null): string {
    if (value == null || isNaN(Number(value))) return '';
    return (Math.round(Number(value) * 10) / 10).toString();
  }

  private getRoundValueByPrecision(value: number, precision: number): number {
    return Math.sign(value) * Math.round(Math.abs(value) * Math.pow(10, precision)) / Math.pow(10, precision);
  }

  private updateConfigBarDisplayValues(): void {
    const config = this.calculationResponse?.Configuration;
    if (!config) {
      this.configBarDepthIncrement = null;
      this.configBarStartDepth = null;
      this._cdr.markForCheck();
      return;
    }
    if (this.unitSystem === 'Metric') {
      this._unitsHandlingService.getVariableInfo(config.DepthIncrement, 'DepthIncrement', 'English', 'Metric')
        .pipe(takeUntil(this.destroy$))
        .subscribe({
          next: v => { this.configBarDepthIncrement = this.getRoundValueByPrecision(Number(v), 3); this._cdr.markForCheck(); },
          error: () => { this.configBarDepthIncrement = config.DepthIncrement; this._cdr.markForCheck(); }
        });
      this._unitsHandlingService.getVariableInfo(config.StartDepth, 'StartDepth', 'English', 'Metric')
        .pipe(takeUntil(this.destroy$))
        .subscribe({
          next: v => { this.configBarStartDepth = this.getRoundValueByPrecision(Number(v), 3); this._cdr.markForCheck(); },
          error: () => { this.configBarStartDepth = config.StartDepth; this._cdr.markForCheck(); }
        });
    } else {
      this.configBarDepthIncrement = config.DepthIncrement;
      this.configBarStartDepth = config.StartDepth;
      this._cdr.markForCheck();
    }
  }

  // ── Process config modal state ──
  isProcessConfigModalVisible = false;
  processConfig = {
    IncDiffLimit: 5,
    DepthIncrement: 30,
    MinNMeas: 5,
    StartDepth: 0,
    TieMWD: false,
  };

  // upper bound for Start Depth / Depth Increment, unit-aware (1,000,000 ft / 304,800 m)
  get maxDepthLimit(): number {
    return this.unitSystem === 'Metric' ? 304800 : 1000000;
  }

  // reuses the same MaxSurvey well-lock rule: editable only when locked by the current user
  get isIfsWellLocked(): boolean {
    return this._internalUserCommonService.isWellPropertiesLocked();
  }

  get wellLockReason(): string {
    const well = this._internalUserCommonService.selectedWellDataForInternalUser;
    if (!well?.Locked) return 'Well is not locked. Lock the well to make changes. ';
    return 'Well is locked by another user.';
  }

  get isProcessConfigValid(): boolean {
    const c = this.processConfig;
    const max = this.maxDepthLimit;
    const pos  = (v: any) => v != null && !isNaN(Number(v)) && Number(v) > 0;   // must be > 0
    const nneg = (v: any) => v != null && !isNaN(Number(v)) && Number(v) >= 0;  // must be >= 0
    const bounded = (v: any) => nneg(v) && Number(v) <= max;
    return pos(c.IncDiffLimit) && bounded(c.DepthIncrement) && pos(c.MinNMeas) && bounded(c.StartDepth);
  }

  get hasDefinitiveSurveys(): boolean {
    return !!(this.calculationResponse?.MwdData?.some(m => m.IsDefinitive));
  }

  get hasInputs(): boolean {
    return (this.calculationResponse?.Inputs?.length || 0) > 0;
  }

  // ── Import state ──
  isImportModalVisible = false;
  uploadResults: IfsUploadRowSelectable[] | null = null;
  allSelected = true;
  private lastSelectedIndex: number | null = null;
  private previouslySelFile: string = '';
  private _modalClose$ = new Subject<void>();

  // ── Import table headers (loaded from JSON) ──
  importHeaders: IfsTableColumn[] = [];

  // ── Import table sort state ──
  importSortKey: string | null = null;
  importSortOrder: NzTableSortOrder = null;

  constructor(
    private _communicationService: CommunicationService,
    private _notification: NzNotificationService,
    public _internalUserCommonService: InternalUserCommonService,
    public _commonService: CommonService,
    private _route: ActivatedRoute,
    private _signalRService: SignalRService,
    private _cdr: ChangeDetectorRef,
    public _userStateService: UserStateService,
    private _unitsHandlingService: UnitsHandlingService,
    private _ifsLoaderService: IfsLoaderService
  ) {}

  get unitSystem(): 'Metric' | 'English' {
    if (this._commonService.isInternalUser) {
      return this._internalUserCommonService.selectedWellDataForInternalUser?.UnitSystem === 1 ? 'Metric' : 'English';
    }
    return 'English'
  }

  getUnitLabel(header: IfsTableColumn): string {
    if (!header.unitName) return '';
    if (header.requiresUnitConversion) {
      return this.unitSystem === 'Metric' ? 'm' : 'ft';
    }
    return header.unitName;
  }

  ngOnInit(): void {
    if (this._commonService.isExternalUser) {
      return;
    }

    // Load header configurations from JSON
    this._communicationService.getIfsResultsHeaders().pipe(takeUntil(this.destroy$)).subscribe((data: any) => {
      // Import table: use inputsHeaders but skip slNo and Enabled (we have custom # and checkbox columns)
      const inputsHeaders: IfsTableColumn[] = data.inputsHeaders || [];
      this.importHeaders = inputsHeaders
        .filter(h => h.key !== 'slNo' && h.key !== 'Enabled')
        .map(h => ({ ...h }));

      this._cdr.markForCheck();
    });

    // Initialize user state management (persists selected run + active tab per well)
    this.userStateManager = initializeUserState<{ selectedRun?: string; activeTab?: string }>(
      'ifs',
      this,
      () => ({
        selectedRun: this.selectedRunNumber || undefined,
        activeTab: this.activeIfsTab
      }),
      (settings) => {
        if (!settings) return;
        if (settings.activeTab) {
          this.activeIfsTab = settings.activeTab as 'data' | 'inputs' | 'filteredCi' | 'calc' | 'charts';
        }
        if (settings.selectedRun) {
          // Validate saved run still exists
          const runs = this.filteredRunsWithDisplay;
          const exists = runs.some(r => r.value === settings.selectedRun);
          if (exists) {
            this.selectedRunNumber = settings.selectedRun;
          } else if (runs.length > 0) {
            this.selectedRunNumber = runs[0].value;
          }
        }
      },
      () => {
        this.activeIfsTab = 'data';
      }
    );

    this._route.params.pipe(takeUntil(this.destroy$)).subscribe(params => {
      const wellId = params['wellId'];
      this._wellId = wellId || null;

      this._internalUserCommonService.syncUnitSystemFromWellData(wellId);

      // Reset state when well changes
      this.currentStep = 0;
      this.calculationResponse = null;
      this.activeSessionId = null;

      // Auto-select first available run if current selection is invalid
      const runs = this.filteredRunsWithDisplay;
      if (runs.length > 0 && !runs.some(r => r.value === this.selectedRunNumber)) {
        this.selectedRunNumber = runs[0].value;
      }

      if (this._wellId) {
        setTimeout(() => this.loadLatestResults());
      }
      this._cdr.markForCheck();
    });

    // Reload results whenever the server finishes a realtime IFS auto-processing for this well.
    this._signalRService.IfsCompleted
      .pipe(takeUntil(this.destroy$))
      .subscribe(event => {
        if (this._wellId && (event.wellId === '' || event.wellId.toLowerCase() === this._wellId.toLowerCase())) {
          // Ignore broadcasts for a different run than the one currently selected
          if (event.runId && this.runId && event.runId.toLowerCase() !== this.runId.toLowerCase()) {
            return;
          }
          if (event.sessionId) {
            this.activeSessionId = event.sessionId;
            this.syncExternalLoader();
            this.loadSessionResults(event.sessionId);
          } else {
            this.loadLatestResults();
          }
          this._cdr.markForCheck();
        }
      });

    // Well data saved — reload so the Approved flag reflects the server-side reset.
    this._signalRService.SimpleReceived
      .pipe(takeUntil(this.destroy$))
      .subscribe((updatedWellId: string) => {
        if (this._wellId && updatedWellId && updatedWellId.toLowerCase() === this._wellId.toLowerCase()) {
          if (this.activeSessionId) {
            this.loadSessionResults(this.activeSessionId);
          } else {
            this.loadLatestResults();
          }
          this._cdr.markForCheck();
        }
      });

    // Session approval/stale state changed elsewhere (e.g. disabling an input on this well) —
    // reload in place so the Approve checkbox / Stale badge reflect it without leaving the tab.
    this._signalRService.IfsApprovalChanged
      .pipe(takeUntil(this.destroy$))
      .subscribe(event => {
        if (this._wellId && event.wellId && event.wellId.toLowerCase() === this._wellId.toLowerCase()) {
          if (this.activeSessionId) {
            this.loadSessionResults(this.activeSessionId);
          } else {
            this.loadLatestResults();
          }
          this._cdr.markForCheck();
        }
      });

    this._internalUserCommonService.unitSystemChanged
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => this.updateConfigBarDisplayValues());

    // selectedWellDataForInternalUser (source of the Run dropdown) refreshes asynchronously after
    // SimpleReceived, on its own tick - re-check here so a newly created Run appears without
    // leaving the tab, even though this component is OnPush.
    this._internalUserCommonService.wellListUpdated
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => this._cdr.markForCheck());

    this._ifsLoaderService.loadingSessions$
      .pipe(takeUntil(this.destroy$))
      .subscribe(sessions => {
        const isLoading = !!(this.activeSessionId && sessions.has(this.activeSessionId));
        if (isLoading) {
          if (!this._externalLoaderActive) {
            this._externalLoaderActive = true;
            loadingServiceShow(10000, 'ifsProcessing', true, 'Processing IFS...');
          }
        } else {
          if (this._externalLoaderActive) {
            this._externalLoaderActive = false;
            loadingServiceHide('ifsProcessing');
          }
        }
      });
  }

  get wellId(): string | null {
    return this._wellId;
  }

  get runId(): string | null {
    return this.effectiveRunId;
  }

  get selectedRunNumber(): string {
    if (this._selectedRunNumber) return this._selectedRunNumber;
    // Default to first available run
    const runs = this.filteredRunsWithDisplay;
    return runs.length > 0 ? runs[0].value : '';
  }
  set selectedRunNumber(value: string) {
    this._selectedRunNumber = value;
  }

  get hasRuns(): boolean {
    return this.filteredRunsWithDisplay.length > 0;
  }

  get filteredRunsWithDisplay(): Array<{ value: string; label: string; originalRun: any }> {
    const runs = this._internalUserCommonService.selectedWellDataForInternalUser?.Runs || [];
    const sortedRuns = [...runs].sort((r1: any, r2: any) => Number(r1.RunNumber) - Number(r2.RunNumber));
    return sortedRuns
      .filter((run: any) => run.RunNumber && run.RunNumber !== '0000' && run.RunNumber !== '0')
      .map((run: any) => ({
        value: run.SerialNumber ? `${run.RunNumber}-${run.SerialNumber}` : run.RunNumber?.toString(),
        label: run.SerialNumber ? `${run.RunNumber}-${run.SerialNumber}` : run.RunNumber,
        originalRun: run,
      }));
  }

  private getFilterRun(): any | null {
    const value = this.selectedRunNumber;
    if (!value) return null;
    const runs = this._internalUserCommonService.selectedWellDataForInternalUser?.Runs || [];
    return runs.find((r: any) => {
      const v = r.SerialNumber ? `${r.RunNumber}-${r.SerialNumber}` : r.RunNumber?.toString();
      return v === value;
    }) || null;
  }

  get effectiveRunId(): string | null {
    return this.getFilterRun()?.Id || null;
  }

  // Run number string shown in the well-bar / used for display.
  get effectiveRunNumber(): string {
    const filterRun = this.getFilterRun();
    if (!filterRun?.RunNumber) return '—';
    return filterRun.SerialNumber
      ? `${filterRun.RunNumber}-${filterRun.SerialNumber}`
      : filterRun.RunNumber;
  }

  filterByRun(): void {
    // Clear current results then reload for the newly-filtered run.
    this.currentStep = 0;
    this.calculationResponse = null;
    this.configBarDepthIncrement = null;
    this.configBarStartDepth = null;
    this.activeSessionId = null;
    if (this._wellId) {
      this.loadLatestResults();
    }
    this.userStateManager?.save();
    this._cdr.markForCheck();
  }

  onReset() {
    this.currentStep = 0;
    this.calculationResponse = null;
    this.configBarDepthIncrement = null;
    this.configBarStartDepth = null;
    this._cdr.markForCheck();
  }

  onReprocess(): void {
    if (!this.activeSessionId) return;
    if (this.isIfsWellLocked) {
      this._notification.error('IFS', 'Well must be locked by you before processing IFS.');
      return;
    }
    const config = this.calculationResponse?.Configuration;
    this.processConfig = {
      IncDiffLimit: config?.IncDiffLimit ?? 5,
      DepthIncrement: config?.DepthIncrement ?? 30,
      MinNMeas: config?.MinNMeas ?? 5,
      StartDepth: config?.StartDepth ?? 0,
      TieMWD: (config?.TieMWD ?? false) && this.hasDefinitiveSurveys,
    };
    this.isProcessConfigModalVisible = true;
    this._cdr.markForCheck();

    // Convert depth fields for display when well is Metric (English → Metric)
    if (this.unitSystem === 'Metric') {
      this._unitsHandlingService.getVariableInfo(this.processConfig.DepthIncrement, 'DepthIncrement', 'English', 'Metric')
        .pipe(takeUntil(this.destroy$))
        .subscribe({
          next: v => { this.processConfig.DepthIncrement = this.getRoundValueByPrecision(Number(v), 3); this._cdr.markForCheck(); },
          error: () => {}
        });
      this._unitsHandlingService.getVariableInfo(this.processConfig.StartDepth, 'StartDepth', 'English', 'Metric')
        .pipe(takeUntil(this.destroy$))
        .subscribe({
          next: v => { this.processConfig.StartDepth = this.getRoundValueByPrecision(Number(v), 3); this._cdr.markForCheck(); },
          error: () => {}
        });
    }
  }

  onProcessConfigConfirm(): void {
    if (!this.activeSessionId) return;
    if (this.isIfsWellLocked) {
      this._notification.error('IFS', 'Well must be locked by you before processing IFS.');
      return;
    }
    this.isProcessConfigModalVisible = false;
    loadingServiceShow(10000, 'ifsProcessing', true, 'Processing IFS...');

    const sessionId = this.activeSessionId;

    const callApi = (depthIncrement: number, startDepth: number) => {
      this._communicationService.ifsUpdateSessionConfig({
        SessionId: sessionId,
        IncDiffLimit: this.processConfig.IncDiffLimit,
        DepthIncrement: depthIncrement,
        MinNMeas: this.processConfig.MinNMeas,
        StartDepth: startDepth,
        TieMWD: this.processConfig.TieMWD,
      }).pipe(takeUntil(this.destroy$)).subscribe({
        next: result => {
          loadingServiceHide('ifsProcessing');
          if (!result.Success) {
            this._notification.error('IFS Processing Failed',
              result._messages?.[0] || 'Reprocessing failed');
            // Inputs are persisted regardless of calc outcome; refresh so the grid isn't stale.
            this.loadLatestResults();
          } else {
            this._notification.success('IFS Processing', 'IFS processed successfully.');
            if (this.calculationResponse?.Configuration) {
              // show saved values right away instead of waiting for the SignalR result push
              Object.assign(this.calculationResponse.Configuration, {
                IncDiffLimit: this.processConfig.IncDiffLimit,
                DepthIncrement: depthIncrement,
                MinNMeas: this.processConfig.MinNMeas,
                StartDepth: startDepth,
                TieMWD: this.processConfig.TieMWD,
              });
              this.updateConfigBarDisplayValues();
            }
          }
          this._cdr.markForCheck();
        },
        error: err => {
          loadingServiceHide('ifsProcessing');
          this._notification.error('IFS Processing Failed',
            err?.error?._messages?.[0] || err?.message || 'Error reprocessing IFS');
          this._cdr.markForCheck();
        }
      });
    };

    if (this.unitSystem === 'Metric') {
      this._unitsHandlingService.getVariableInfo(this.processConfig.DepthIncrement, 'DepthIncrement', 'Metric', 'English')
        .pipe(
          switchMap(depthIncrement =>
            this._unitsHandlingService.getVariableInfo(this.processConfig.StartDepth, 'StartDepth', 'Metric', 'English')
              .pipe(map(startDepth => [Number(depthIncrement), Number(startDepth)] as const))
          ),
          takeUntil(this.destroy$)
        )
        .subscribe({
          next: ([depthIncrement, startDepth]) => callApi(depthIncrement, startDepth),
          error: () => callApi(this.processConfig.DepthIncrement, this.processConfig.StartDepth)
        });
    } else {
      callApi(this.processConfig.DepthIncrement, this.processConfig.StartDepth);
    }
  }

  onProcessConfigCancel(): void {
    this.isProcessConfigModalVisible = false;
  }

  loadLatestResults(): void {
    if (!this.wellId) return;

    this.isLoading = true;
    loadingServiceShow(10000, 'ifsLoadSession', true, 'Loading IFS results...');
    this._communicationService.ifsGetSessionsByWell(this.wellId, this.runId || undefined)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (result) => {
          if (result.Success && result.Data && result.Data.length > 0) {
            const latestSession = result.Data[0];
            this.activeSessionId = latestSession.Id;

            this.syncExternalLoader();
            this.loadSessionResults(latestSession.Id);
          } else {
            this.isLoading = false;
            loadingServiceHide('ifsLoadSession');
          }
          this._cdr.markForCheck();
        },
        error: () => {
          this.isLoading = false;
          loadingServiceHide('ifsLoadSession');
          this._cdr.markForCheck();
        }
      });
  }

  private loadSessionResults(sessionId: string): void {
    this._communicationService.ifsGetResults(sessionId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (result) => {
          this.isLoading = false;
          loadingServiceHide('ifsLoadSession');
          if (result.Success && result.Data) {
            this.calculationResponse = result.Data as IfsResultsResponse;
            this.currentStep = 2;
            this.updateConfigBarDisplayValues();
          } else {
            this._notification.error('IFS', 'Failed to load session results');
          }
          this._cdr.markForCheck();
        },
        error: () => {
          this.isLoading = false;
          loadingServiceHide('ifsLoadSession');
          this._notification.error('IFS', 'Error loading session results');
          this._cdr.markForCheck();
        }
      });
  }

  ngOnDestroy() {
    this.destroy$.next();
    this.destroy$.complete();
    this._modalClose$.complete();
  }

  saveIfsState(): void {
    this.userStateManager?.save();
  }
  private syncExternalLoader(): void {
    if (this.activeSessionId && this._ifsLoaderService.isLoading(this.activeSessionId)) {
      if (!this._externalLoaderActive) {
        this._externalLoaderActive = true;
        loadingServiceShow(10000, 'ifsProcessing', true, 'Processing IFS...');
      }
    }
  }

  // ── Import methods ──
  onImport(): void {
    if (this.isIfsWellLocked) {
      this._notification.error('IFS', 'Well must be locked by you before importing IFS surveys.');
      return;
    }
    this.isImportModalVisible = true;
  }

  onImportCancel(): void {
    this.isImportModalVisible = false;
  }

  onImportAfterClose(): void {
    this._modalClose$.next();
    this.previouslySelFile = '';
    this.uploadResults = null;
  }

  checkFileExist(e: any): void {
    if (e.target.value === '' && this.previouslySelFile !== '') {
      e.target.setAttribute('title', this.previouslySelFile);
    }
  }

  resetFile(event: any): void {
    event.target.value = '';
  }

  uploadInputs(event: any): void {
    if (event.target.value === '') {
      return;
    }

    const validExts = ['.xlsx', '.xls', '.xlsm', '.XLSX', '.XLS', '.XLSM'];
    let fileExt = event.target.value;
    fileExt = fileExt.substring(fileExt.lastIndexOf('.'));
    if (validExts.indexOf(fileExt) < 0) {
      this._notification.error(
        '',
        'Invalid file selected, valid files are of ' + validExts.toString() + ' types.',
        {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        }
      );
      event.target.value = '';
      return;
    }

    const file = event.target.files[0];
    const wellId = this._internalUserCommonService.selectedWellDataForInternalUser?.Id || null;
    const runId = this.effectiveRunId || null;
    const sessionId = this.activeSessionId || null;

    loadingServiceShow(10000, 'ifsImportUpload', true, 'Uploading and processing file...');

    this._communicationService.ifsUploadAndProcess(file, wellId, runId, sessionId)
      .pipe(takeUntil(this.destroy$), takeUntil(this._modalClose$))
      .subscribe({
        next: (resData) => {
          loadingServiceHide('ifsImportUpload');
          if (!resData.Success) {
            this._notification.error('IFS Upload Failed',
              resData._messages?.[0] || 'Upload failed.');
            this._cdr.detectChanges();
            return;
          }

          const data = resData.Data;
          this.uploadResults = (data?.MergedData || []).map((r: IfsUploadRow) => ({ ...r, _selected: r.IsNew && !this.isRowOutOfRange(r) }));
          this.onCiRowCheckboxChange();
          this._cdr.detectChanges();
        },
        error: (error) => {
          loadingServiceHide('ifsImportUpload');
          this._notification.error('IFS Upload Failed',
            error?.error?._messages?.[0] || error?.message || 'Error uploading IFS file');
          this._cdr.detectChanges();
        }
      });
  }

  uploadedModalDataCancel(): void {
    this.onImportCancel();
  }
  isRowOutOfRange(row: IfsUploadRowSelectable): boolean {
    return (row.Inc ?? 0) > 180 || (row.Az ?? 0) > 360;
  }

  isRowSelectable(row: IfsUploadRowSelectable): boolean {
    return row.IsNew && !this.isRowOutOfRange(row);
  }

  selectAllRows(checked: boolean): void {
    if (!this.uploadResults) return;
    // Only selectable rows (new, in-range) can be checked.
    this.uploadResults.forEach(r => { if (this.isRowSelectable(r)) r._selected = checked; });
    this._cdr.markForCheck();
  }

  get hasSelectedUploadRows(): boolean {
    return !!this.uploadResults?.some(r => r._selected && this.isRowSelectable(r));
  }

  onCiRowCheckboxChange(): void {
    const selectable = this.uploadResults?.filter(r => this.isRowSelectable(r)) ?? [];
    this.allSelected = selectable.length > 0 && selectable.every(r => r._selected);
    this._cdr.markForCheck();
  }

  onCiRowSelect(event: MouseEvent, row: IfsUploadRowSelectable, index: number): void {
    if (!this.isRowSelectable(row)) return;
    row._selected = !row._selected;
    this.lastSelectedIndex = index;
    this.onCiRowCheckboxChange();
  }

  onCiRowMouseDown(event: MouseEvent, row: IfsUploadRowSelectable, index: number): void {
    this.lastSelectedIndex = index;
  }

  onCiRowMouseEnter(event: MouseEvent, row: IfsUploadRowSelectable, index: number): void {
    if (event.buttons === 1 && this.lastSelectedIndex !== null && this.uploadResults) {
      const [start, end] = [this.lastSelectedIndex, index].sort((a, b) => a - b);
      for (let i = start; i <= end; i++) {
        // Skip rows that aren't selectable (duplicate or out-of-range).
        if (this.isRowSelectable(this.uploadResults[i])) {
          this.uploadResults[i]._selected = true;
        }
      }
      this.onCiRowCheckboxChange();
    }
  }


  submitUploadedResults(): void {
    if (this.isIfsWellLocked) {
      this._notification.error('IFS', 'Well must be locked by you before importing IFS surveys.');
      return;
    }


    const selectedRows = (this.uploadResults || []).filter(r => r._selected);
    if (!selectedRows.length) {
      this._notification.error('', 'No rows selected to import.', {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 2000,
      });
      return;
    }

    const request: IfsSubmitUploadRowsRequest = {
      WellId: this._wellId,
      RunId: this.effectiveRunId,
      Rows: selectedRows.map(r => ({
        Depth: r.Depth,
        Inc: r.Inc,
        Az: r.Az ?? null,
        DateTime: r.DateTime ?? null,
        IsNew: r.IsNew,
      })),
    };

    loadingServiceShow(10000, 'ifsProcessing', true, 'Processing IFS...');

    this._communicationService.ifsSubmitUploadRows(request)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (data) => {
          loadingServiceHide('ifsProcessing');
          this.isImportModalVisible = false;
          if (data.Success) {
            this._notification.success('IFS Import', 'IFS surveys imported successfully.', {
              nzClass: 'notification-class',
              nzPlacement: 'topRight',
              nzDuration: 2000,
            });
            // Reload results after successful process
            this.loadLatestResults();
            this._cdr.markForCheck();
            return;
          }
          this._notification.error('IFS Processing Failed',
            data._messages?.[0] ?? 'Import failed.');
          // Inputs are persisted regardless of calc outcome; refresh so the grid isn't stale.
          this.loadLatestResults();
          this._cdr.markForCheck();
        },
        error: (err) => {
          loadingServiceHide('ifsProcessing');
          this.isImportModalVisible = false;
          this._notification.error('IFS Processing Failed',
            err?.error?._messages?.[0] || err?.message || 'Error processing IFS');
          this.loadLatestResults();
          this._cdr.markForCheck();
        }
      });
  }

  formatDateTime(value: any): string {
    if (!value) return '-';
    const d = new Date(value);
    if (isNaN(d.getTime())) return '-';
    const mm = String(d.getMonth() + 1).padStart(2, '0');
    const dd = String(d.getDate()).padStart(2, '0');
    const yyyy = d.getFullYear();
    const hh = String(d.getHours()).padStart(2, '0');
    const min = String(d.getMinutes()).padStart(2, '0');
    const ss = String(d.getSeconds()).padStart(2, '0');
    return `${mm}/${dd}/${yyyy} ${hh}:${min}:${ss}`;
  }

  // ── Import table sorting ──
  onImportSortChange(order: NzTableSortOrder, header: IfsTableColumn): void {
    this.importHeaders.forEach(h => h.sortOrder = h.key === header.key ? order : null);
    this.importSortKey = order ? header.key : null;
    this.importSortOrder = order;
    if (!this.uploadResults || !order) return;
    this.uploadResults = [...this.uploadResults].sort((a, b) => {
      const key = header.key;
      const valA = key === 'DateTime' ? (a.DateTime ? new Date(a.DateTime).getTime() : 0) : ((a as any)[key] ?? 0);
      const valB = key === 'DateTime' ? (b.DateTime ? new Date(b.DateTime).getTime() : 0) : ((b as any)[key] ?? 0);
      const diff = valA - valB;
      return order === 'ascend' ? diff : -diff;
    });
    this._cdr.markForCheck();
  }
}

type IfsUploadRowSelectable = IfsUploadRow & { _selected?: boolean };
