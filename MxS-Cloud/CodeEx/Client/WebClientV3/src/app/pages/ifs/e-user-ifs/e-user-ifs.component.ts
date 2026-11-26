import { CommonModule } from '@angular/common';
import { AfterViewInit, ChangeDetectorRef, Component, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { Subject, takeUntil, finalize } from 'rxjs';
import * as XLSX from 'xlsx';
import { NzTableComponent, NzTableModule } from 'ng-zorro-antd/table';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzEmptyModule } from 'ng-zorro-antd/empty';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzResizableModule, NzResizeEvent } from 'ng-zorro-antd/resizable';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { CommunicationService } from 'src/app/services/communication.service';
import { ExternalUserCommonService } from 'src/app/services/external-user-common.service';
import { SignalRService } from 'src/app/services/signalr.service';
import { ThirdPartyIfsResult } from 'src/app/models/thirdpartyifsresult';
import { ResultObject } from 'src/app/models/ResultObject';
import { IfsSubmitSurveysRequest } from 'src/app/models/Ifs/IfsModels';

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

@Component({
  selector: 'app-e-user-ifs',
  standalone: true,
  imports: [CommonModule, FormsModule, NzTableModule, NzTabsModule, NzSelectModule, NzEmptyModule, NzButtonModule, NzIconModule, NzModalModule, NzCheckboxModule, NzResizableModule],
  templateUrl: './e-user-ifs.component.html',
  styleUrl: './e-user-ifs.component.less'
})
export class ExternalUserIfsComponent implements OnInit, AfterViewInit, OnDestroy {

  private destroy$ = new Subject<void>();

  @ViewChild('ifsInputsTable', { static: false }) ifsInputsTable?: NzTableComponent<any>;
  @ViewChild('ifsTable', { static: false }) ifsTable?: NzTableComponent<any>;

  public wellId: string = '';
  public ifsResult: ThirdPartyIfsResult = new ThirdPartyIfsResult();
  public ifsResultsHeaders: Array<{ title: string, width: number, isDepth: boolean, sortIcon: string }> = [];
  public displayRows: any[] = [];
  public ifsInputsHeaders: Array<{ title: string, width: number, isDepth: boolean, sortIcon: string }> = [];
  public displayInputRows: any[] = [];
  public selectedTabIndex: number = 0;
  public selectedRunId: string = '';
  public errorMessage: string = '';
    public hasMissingIfsTemplates: boolean = false;
  public ifsResultsScroll = { x: '100%', y: 'calc(100vh - 140px)' };
  public ifsInputsScroll = { x: '100%', y: 'calc(100vh - 140px)' };

  // ── Download / Copy state ──
  public doNotCopyHeader: boolean = false;
  public doNotCopyInputHeader: boolean = false;

  // ── Import (upload → template-driven parse/validate → preview → confirm) state ──
  public isImportModalVisible: boolean = false;
  public importColumns: string[] = [];
  public importRows: Array<{ Values: Array<{ Value: any, ToolTip: string, State: number }>, _selected: boolean }> = [];
  public allSelected: boolean = true;
  public newColumnIndex: number = -1;
  public selectedSessionId: string = '';
  private previouslySelFile: string = '';

  // Preview grid layout: fixed widths keep the split header/body tables aligned.
  public readonly previewFixedColWidth = 50;
  public readonly previewDataColWidth = 160;
  public get previewScrollX(): string {
    return (this.previewFixedColWidth * 2 + this.importColumns.length * this.previewDataColWidth) + 'px';
  }

  constructor(
    private _communicationService: CommunicationService,
    public _externalUserCommonService: ExternalUserCommonService,
    private _route: ActivatedRoute,
    private _notification: NzNotificationService,
    private _signalRService: SignalRService,
    private _cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    this._route.paramMap.pipe(takeUntil(this.destroy$)).subscribe(params => {
      let wellId = params.get('wellId');
      if (!wellId && this._route.parent) {
        wellId = this._route.parent.snapshot.paramMap.get('wellId');
      }
      if (!wellId) {
        wellId = this._externalUserCommonService.selectedWellDataForExternalUser?.Id || '';
      }
      // Only reload when the user navigates to a different well.
      if (wellId && wellId !== this.wellId) {
        this.wellId = wellId;
        this.loadIfsResults();
      }
    });

    this._signalRService.IfsCompleted
      .pipe(takeUntil(this.destroy$))
      .subscribe(event => {
        if (this.wellId && (event.wellId === '' || event.wellId.toLowerCase() === this.wellId.toLowerCase())) {
          // Ignore broadcasts for a different run than the one currently selected.
          if (event.runId && this.selectedRunId && event.runId.toLowerCase() !== this.selectedRunId.toLowerCase()) {
            return;
          }
          this.loadIfsResults(this.selectedRunId || undefined);
          this._cdr.markForCheck();
        }
      });

    this._signalRService.IfsApprovalChanged
      .pipe(takeUntil(this.destroy$))
      .subscribe(event => {
        if (this.wellId && event.wellId.toLowerCase() === this.wellId.toLowerCase()) {
          this.loadIfsResults(this.selectedRunId || undefined);
          this._cdr.markForCheck();
        }
      });

    this._signalRService.SimpleReceived
      .pipe(takeUntil(this.destroy$))
      .subscribe((updatedWellId: string) => {
        if (!updatedWellId || !this.wellId || updatedWellId.toLowerCase() !== this.wellId.toLowerCase()) {
          return;
        }
        this.loadIfsResults(this.selectedRunId || undefined);
        this._cdr.markForCheck();
      });
  }

  public loadIfsResults(runId?: string): void {
    this.errorMessage = '';
    this.hasMissingIfsTemplates = false;
    loadingServiceShow(1, 'ifsResults', true, 'Fetching IFS Results');
    this._communicationService.getThirdPartyIfsResult(this.wellId, runId)
      .pipe(
        takeUntil(this.destroy$),
        finalize(() => loadingServiceHide('ifsResults'))
      )
      .subscribe((response: ResultObject) => {
        if (response?.Data) {
          this.ifsResult = response.Data;
          // Sort runs in ascending order by RunNumber (numeric-aware) so the dropdown lists 0200, 0300, 0500...
          if (this.ifsResult.Runs?.length) {
            this.ifsResult.Runs.sort((a, b) =>
              (a.RunNumber ?? '').toString().localeCompare((b.RunNumber ?? '').toString(), undefined, { numeric: true, sensitivity: 'base' })
            );
          }
          this.selectedRunId = this.ifsResult.SelectedRunId;
          this.selectedSessionId = this.getSessionIdForRun(this.selectedRunId);
          this.buildHeaders();
          this.buildInputHeaders();
          this.displayRows = this.ifsResult.IfsResults?.Rows || [];
          this.displayInputRows = this.ifsResult.IfsInputs?.Rows || [];
          this._cdr.detectChanges();
          this.scheduleViewportRefresh();
        }
        if (response?._messages && response._messages.length > 0) {
          this.errorMessage = response._messages[0];
          this.hasMissingIfsTemplates = this.errorMessage.startsWith('There are currently no templates assigned to the well:');
        }
      }, (err) => {
        this.errorMessage = err?.error?._messages?.[0] || 'Unable to fetch IFS results';
        this.hasMissingIfsTemplates = this.errorMessage.startsWith('There are currently no templates assigned to the well:');
        this._notification.error('', this.errorMessage, {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 4000
        });
      });
  }

  // Map the backend "D" prefixed delta columns to their proper delta-symbol display titles.
  private static readonly DELTA_COLUMN_TITLES: { [key: string]: string } = {
    'DNorthing': 'ΔNorthing',
    'DEasting': 'ΔEasting',
    'DTVD': 'ΔTVD',
    'DHorizontal': 'ΔHorizontal',
    'DPosition': 'ΔPosition'
  };

  private formatResultColumnTitle(column: string): string {
    for (const key of Object.keys(ExternalUserIfsComponent.DELTA_COLUMN_TITLES)) {
      if (column.startsWith(key)) {
        return ExternalUserIfsComponent.DELTA_COLUMN_TITLES[key] + column.slice(key.length);
      }
    }
    return column;
  }

  private buildHeaders(): void {
    this.ifsResultsHeaders = [];
    const columns = this.ifsResult.IfsResults?.Columns || [];
    columns.forEach((element: string) => {
      let width = 150;
      if (element.includes('Depth')) {
        width = 130;
      }
      this.ifsResultsHeaders.push({
        title: this.formatResultColumnTitle(element),
        width: width,
        isDepth: element.includes('Depth'),
        sortIcon: 'down'
      });
    });
    // x = '100%' lets the last column stretch to fill remaining space when the
    // columns are narrower than the container, and falls back to horizontal
    // scrolling (via column min-widths) when they are wider.
    this.ifsResultsScroll = { x: '100%', y: 'calc(100vh - 200px)' };
  }

  // Build the IFS Inputs grid headers (the IFS analog of the Well Details "Raw Surveys" columns).
  private buildInputHeaders(): void {
    this.ifsInputsHeaders = [];
    const columns = this.ifsResult.IfsInputs?.Columns || [];
    columns.forEach((element: string) => {
      let width = 150;
      if (element.includes('Depth')) {
        width = 130;
      } else if (element.includes('Time') || element.includes('Date')) {
        width = 200;
      }
      this.ifsInputsHeaders.push({
        title: element,
        width: width,
        isDepth: element.includes('Depth'),
        sortIcon: 'down'
      });
    });
    this.ifsInputsScroll = { x: '100%', y: 'calc(100vh - 200px)' };
  }

  // Resize a Results column (mirrors the Well Details resize behavior).
  public onResize({ width }: NzResizeEvent, title: string): void {
    this.ifsResultsHeaders = this.ifsResultsHeaders.map(e => (e.title === title ? { ...e, width } : e));
  }

  // Resize an Inputs column.
  public onInputResize({ width }: NzResizeEvent, title: string): void {
    this.ifsInputsHeaders = this.ifsInputsHeaders.map(e => (e.title === title ? { ...e, width } : e));
  }

  // Sort by any Results column (numeric, date or string) and toggle the column's sort icon.
  public sortData(col: { title: string, sortIcon: string }): void {
    this.sortGrid(col, this.ifsResultsHeaders, this.displayRows, rows => this.displayRows = rows);
  }

  // Sort by any Inputs column.
  public sortInputData(col: { title: string, sortIcon: string }): void {
    this.sortGrid(col, this.ifsInputsHeaders, this.displayInputRows, rows => this.displayInputRows = rows);
  }

  private sortGrid(
    col: { title: string, sortIcon: string },
    headers: Array<{ title: string }>,
    rows: any[],
    assign: (rows: any[]) => void
  ): void {
    const columnIndex = headers.findIndex(h => h.title === col.title);
    if (columnIndex === -1) {
      return;
    }
    const sortDirection = col.sortIcon === 'up' ? 1 : -1;
    if (rows && rows.length > 0) {
      rows.sort((a, b) => {
        if (!a.Values || !b.Values || !a.Values[columnIndex] || !b.Values[columnIndex]) {
          return 0;
        }
        const aValue = a.Values[columnIndex].Value;
        const bValue = b.Values[columnIndex].Value;
        const aNum = parseFloat(aValue);
        const bNum = parseFloat(bValue);
        if (aValue !== '' && bValue !== '' && !isNaN(aNum) && !isNaN(bNum)) {
          return sortDirection * (aNum - bNum);
        }
        const aDate = Date.parse(aValue);
        const bDate = Date.parse(bValue);
        if (!isNaN(aDate) && !isNaN(bDate)) {
          return sortDirection * (aDate - bDate);
        }
        return sortDirection * String(aValue ?? '').localeCompare(String(bValue ?? ''));
      });
      assign([]);
      setTimeout(() => {
        assign(rows);
        this._cdr.detectChanges();
      }, 1);
    }
    col.sortIcon = col.sortIcon === 'up' ? 'down' : 'up';
  }

  public onRunChange(runId: string): void {
    this.selectedRunId = runId;
    this.selectedSessionId = this.getSessionIdForRun(runId);
    this.loadIfsResults(runId);
  }

  private getSessionIdForRun(runId: string): string {
    const run = (this.ifsResult?.Runs || []).find(r => r.RunId === runId);
    return run ? run.SessionId : '';
  }

  public onImport(): void {
    this.isImportModalVisible = true;
  }

  public onImportCancel(): void {
    this.isImportModalVisible = false;
  }

  public onImportAfterClose(): void {
    this.previouslySelFile = '';
    this.importColumns = [];
    this.importRows = [];
    this.allSelected = true;
  }

  public resetFile(event: any): void {
    event.target.value = '';
  }

  public uploadInputs(event: any): void {
    if (!event?.target?.value) {
      return;
    }
    const validExts = ['.xlsx', '.xls', '.xlsm', '.XLSX', '.XLS', '.XLSM'];
    const fileValue: string = event.target.value;
    const fileExt = fileValue.substring(fileValue.lastIndexOf('.'));
    if (validExts.indexOf(fileExt) < 0) {
      this._notification.error('', 'Invalid file selected, valid files are of ' + validExts.toString() + ' types.', {
        nzClass: 'notification-class', nzPlacement: 'topRight', nzDuration: 3000
      });
      event.target.value = '';
      return;
    }

    const file: File = event.target.files[0];
    this.previouslySelFile = file?.name || '';
    loadingServiceShow(10000, 'ifsImportUpload', true, 'Uploading and validating file...');

    this._communicationService.parseThirdPartyIfsSurveys(this.wellId, file, this.selectedSessionId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (resData: ResultObject) => {
          loadingServiceHide('ifsImportUpload');
          const grid = resData?.Data?.ImportGridData;
          this.importColumns = grid?.Columns || [];
          this.newColumnIndex = this.importColumns.findIndex(c => c === 'New');
          this.importRows = (grid?.Rows || []).map((r: any) => ({ ...r, _selected: !this.isDuplicateRow(r) }));
          this.allSelected = this.importRows.some(r => !this.isDuplicateRow(r)) && this.importRows.every(r => this.isDuplicateRow(r) || r._selected);
          this._cdr.detectChanges();
          if (!resData?.Success && this.importRows.length === 0) {
            this._notification.error('', resData?._messages?.[0] || 'Failed to parse the file.', {
              nzClass: 'notification-class', nzPlacement: 'topRight', nzDuration: 4000
            });
          } else if (resData?._messages && resData._messages.length > 0) {
            resData._messages.forEach(m => this._notification.warning('', m, {
              nzClass: 'notification-class', nzPlacement: 'topRight', nzDuration: 5000
            }));
          }
        },
        error: (err) => {
          loadingServiceHide('ifsImportUpload');
          this._notification.error('', err?.error?._messages?.[0] || 'Server error while parsing the file.', {
            nzClass: 'notification-class', nzPlacement: 'topRight', nzDuration: 4000
          });
        }
      });
    // Allow re-selecting the same file next time.
    event.target.value = '';
  }

  public selectAllRows(checked: boolean): void {
    this.importRows.forEach(r => { if (!this.isDuplicateRow(r)) { r._selected = checked; } });
  }

  public onRowCheckboxChange(): void {
    const selectable = this.importRows.filter(r => !this.isDuplicateRow(r));
    this.allSelected = !!selectable.length && selectable.every(r => r._selected);
  }

  get hasSelectedImportRows(): boolean {
    return !!this.importRows?.some(r => r._selected && !this.isDuplicateRow(r));
  }

  public isDuplicateRow(row: { Values: Array<{ Value: any }> }): boolean {
    if (this.newColumnIndex < 0) {
      return false;
    }
    const value = row?.Values?.[this.newColumnIndex]?.Value;
    return value != null && String(value).toLowerCase() === 'no';
  }

  // Any row with an Error-state cell is a hard validation failure and cannot be submitted.
  public rowHasError(row: { Values: Array<{ State: number }> }): boolean {
    return (row?.Values || []).some(v => v.State === 3);
  }

  public submitUploadedResults(): void {
    const selectedRows = this.importRows.filter(r => r._selected);
    if (!selectedRows.length) {
      this._notification.error('', 'No rows selected to import.', {
        nzClass: 'notification-class', nzPlacement: 'topRight', nzDuration: 3000
      });
      return;
    }

    const request: IfsSubmitSurveysRequest = {
      WellId: this.wellId || null,
      RunId: this.selectedRunId || null,
      ImportGridData: {
        Columns: this.importColumns,
        Rows: selectedRows.map(r => ({
          Values: r.Values.map(v => ({ Value: v.Value, State: v.State }))
        }))
      }
    };

    loadingServiceShow(10000, 'ifsProcessing', true, 'Processing IFS...');
    this._communicationService.ifsSubmitSurveys(request)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (data: ResultObject) => {
          loadingServiceHide('ifsProcessing');
          if (data.Success) {
            this.isImportModalVisible = false;
            this._notification.success('', 'IFS surveys submitted successfully.', {
              nzClass: 'notification-class', nzPlacement: 'topRight', nzDuration: 3000
            });
            this.loadIfsResults(this.selectedRunId);
            return;
          }
          // Keep the modal open on a blocked submit so the user can de-select/fix the flagged rows and retry.
          this._notification.error('', data._messages?.[0] ?? 'Import failed.', {
            nzClass: 'notification-class', nzPlacement: 'topRight', nzDuration: 4000
          });
        },
        error: (err) => {
          loadingServiceHide('ifsProcessing');
          this.isImportModalVisible = false;
          this._notification.error('', err?.error?._messages?.[0] || 'Server error while processing IFS.', {
            nzClass: 'notification-class', nzPlacement: 'topRight', nzDuration: 4000
          });
        }
      });
  }

  // ── Download IFS Results as Excel ──
  public downloadIfsResults(): void {
    this.downloadGrid(this.displayRows, this.ifsResult.IfsResults?.Columns || [], 'IFS Results', 'IfsResults');
  }

  // ── Download IFS Inputs as Excel ──
  public downloadIfsInputs(): void {
    this.downloadGrid(this.displayInputRows, this.ifsResult.IfsInputs?.Columns || [], 'IFS Inputs', 'IfsInputs');
  }

  private downloadGrid(rows: any[], columns: string[], sheetName: string, fileSuffix: string): void {
    if (!rows.length) return;
    const jsonData: any[] = rows.map(row => {
      const obj: any = {};
      row.Values.forEach((v: any, i: number) => {
        obj[columns[i] || `Col${i}`] = v.Value;
      });
      return obj;
    });
    const worksheet: XLSX.WorkSheet = XLSX.utils.json_to_sheet(jsonData);
    const workbook: XLSX.WorkBook = { Sheets: { [sheetName]: worksheet }, SheetNames: [sheetName] };
    const fileName = `${this.ifsResult?.WellName || 'IFS'}_${fileSuffix}.xlsx`;
    XLSX.writeFile(workbook, fileName);
  }

  // ── Copy IFS Results to clipboard (respects "Do Not Copy Header" checkbox) ──
  public copyIfsResults(): void {
    this.copyGrid(this.displayRows, this.ifsResult.IfsResults?.Columns || [], this.doNotCopyHeader);
  }

  // ── Copy IFS Inputs to clipboard (respects "Do Not Copy Header" checkbox) ──
  public copyIfsInputs(): void {
    this.copyGrid(this.displayInputRows, this.ifsResult.IfsInputs?.Columns || [], this.doNotCopyInputHeader);
  }

  private copyGrid(rows: any[], columns: string[], doNotCopyHeader: boolean): void {
    if (!rows.length) {
      this._notification.warning('', 'No data to copy.', {
        nzClass: 'notification-class', nzPlacement: 'topRight', nzDuration: 2000
      });
      return;
    }
    let text = '';
    if (!doNotCopyHeader) {
      text += columns.join('\t') + '\n';
    }
    rows.forEach(row => {
      const rowValues = (row.Values || []).map((v: any) => v.Value != null ? v.Value.toString() : '');
      text += rowValues.join('\t') + '\n';
    });
    navigator.clipboard.writeText(text).then(() => {
      this._notification.success('', 'Data Copied!', {
        nzClass: 'notification-class', nzPlacement: 'topRight', nzDuration: 2000
      });
    }).catch(() => {
      this._notification.error('', 'Failed to copy data.', {
        nzClass: 'notification-class', nzPlacement: 'topRight', nzDuration: 2000
      });
    });
  }

  public trackByIndex(index: number): number {
    return index;
  }

  public onTabChange(_tabIndex: number): void {
    this.scheduleViewportRefresh();
  }

  ngAfterViewInit(): void {
    this.scheduleViewportRefresh();
  }

  private refreshVirtualScrollViewport(): void {
    this.ifsInputsTable?.cdkVirtualScrollViewport?.checkViewportSize();
    this.ifsTable?.cdkVirtualScrollViewport?.checkViewportSize();
  }

  private scheduleViewportRefresh(): void {
    const delays = [50, 200, 500, 1000];
    delays.forEach(delay => {
      setTimeout(() => this.refreshVirtualScrollViewport(), delay);
    });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
