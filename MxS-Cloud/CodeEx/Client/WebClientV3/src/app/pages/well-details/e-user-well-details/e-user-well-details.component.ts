import { AfterViewInit, Component, ElementRef, HostListener, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { CommonService } from 'src/app/services/common.service';
import { distinctUntilChanged } from 'rxjs/operators';
import { from } from 'rxjs';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import * as XLSX from 'xlsx';
import * as _ from 'lodash';
import { NzTableComponent, NzTableModule } from 'ng-zorro-antd/table';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import { ExternalUserCommonService } from 'src/app/services/external-user-common.service';
import { NzResizableModule, NzResizeEvent } from 'ng-zorro-antd/resizable';
import { SidebarService } from 'src/app/layout/sidebar/sidebar.service';
import { CommonModule } from '@angular/common';
import { NzPageHeaderModule } from 'ng-zorro-antd/page-header';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzInputModule } from 'ng-zorro-antd/input';
import { FormsModule } from '@angular/forms';
import { NzModalModule } from 'ng-zorro-antd/modal';

@Component({
  selector: 'app-e-user-well-details',
  standalone: true,
  imports: [CommonModule, NzPageHeaderModule, NzTableModule, NzTabsModule, NzCheckboxModule, NzButtonModule, NzResizableModule, NzIconModule, NzSelectModule, NzInputModule, FormsModule, NzModalModule],
  templateUrl: './e-user-well-details.component.html',
  styleUrl: './e-user-well-details.component.less'
})

export class ExternalUsersWellDetailsComponent implements OnInit, AfterViewInit, OnDestroy {

  @ViewChild('virtualTable', { static: false }) virtualTable: ElementRef;

  @ViewChild('myUploadedSurveys', { static: false }) myUploadedSurveys;
  selectedRows = new Set(); // tracks the selected rows
  public selectedAllSurveys: boolean = false;
  public selectedAllCorrectionSurveys: boolean = false;
  public listOfRunsForUploadSurveys: Array<string> = new Array<string>;
  public selectedRunNumberForUploadSurveys: string = 'All';
  public listOfRunsForCorrectionSurveys: Array<string> = new Array<string>;
  public selectedRunNumberForCorrectionSurveys: string = 'All';
  public fileName: string = 'CorrectedSurveys.csv';

  public runSortIcon: string = 'down'
  public dateTimeSortIcon: string = 'down'
  public depthSortIcon: string = 'down'
  public colWidth: '140px';
  public minWidth: '90px';

  public displayRawSurveyRowsData: any;
  public displayCorrectedSurveyRowsData: any;
  public correctedSurveysHeaders: any = [];
  public rawSurveysHeaders: any = [];

  resizing = false;
  initialX = 0;
  columnWidths: number[] = [];
  public rawSurveyScrollSize = { x: "auto", y: "50vh" };
  public correctedSurveyScrollSize = { x: "auto", y: "50vh" };

  @ViewChild('virtualTable', { static: false }) nzTableComponent?: NzTableComponent<any>;
  private destroy$ = new Subject();
  private resizeObserver?: ResizeObserver;

  public selectedCorrectedSurveyRows: Array<any> = new Array<any>();
  public lastSelectedCorrectedSurvey: number | null = null;
  public selectedRawSurveyRows: Array<any> = new Array<any>();
  public lastSelectedSurveyRow: number | null = null;
  public doNotCopyRawSurveyHeader: boolean = false;
  public doNotCopyCorrectedSurveyHeader: boolean = false;

  constructor(public _externalUserCommonService: ExternalUserCommonService,
    private _notification: NzNotificationService,
    private _sidebarService: SidebarService) {

  }

  ngOnInit(): void {
    // Subscribe to well data updates
    this._externalUserCommonService.currentWellDataForWellDetails
      .pipe(takeUntil(this.destroy$))
      .subscribe(data => {
      this.selectedRunNumberForCorrectionSurveys = 'All';
      this.selectedRunNumberForUploadSurveys = 'All';
      
      
      this.updateWellDetailsData(this._externalUserCommonService.selectedWellDataForExternalUser);
      this.correctedSurveysHeaders = [];
      this.rawSurveysHeaders = [];
      this.displayRawSurveyRowsData = this._externalUserCommonService.selectedWellDataForExternalUser.RawSurveys?.Rows;
      this.displayCorrectedSurveyRowsData = this._externalUserCommonService.selectedWellDataForExternalUser.CorrectedDefinitiveSurveys?.Rows;
      this.getWellInfo(this._externalUserCommonService.selectedWellDataForExternalUser);

      // Safety check: Ensure Columns exist before accessing
      const wellData = this._externalUserCommonService.selectedWellDataForExternalUser;
      if (!wellData?.RawSurveys?.Columns || !wellData?.CorrectedDefinitiveSurveys?.Columns) {
        console.warn('⚠️ [Well Details] Columns data not available yet');
        return;
      }

      let findCorrectedSurveyDateIndex = wellData.CorrectedDefinitiveSurveys.Columns.findIndex(x => x.includes('Time&Date'));
      let findRawSurveyDateIndex = wellData.RawSurveys.Columns.findIndex(x => x.includes('Time & Date'));
      let findCorrectedSurveyDepthIndex = wellData.CorrectedDefinitiveSurveys.Columns.findIndex(x => x.includes('Depth'));
      let findRawSurveyDepthIndex = wellData.RawSurveys.Columns.findIndex(x => x.includes('Depth'));
      
      wellData.RawSurveys.Columns.forEach(element => {
        let width = 120; // Default width
        if (element === 'Run') {
          width = 80;
        }
        else if (element === 'Time & Date') {
          width = 200;
        }
        else if (element === 'Depth (ft)') {
          width = 120;
        }
        this.rawSurveysHeaders.push({
          title: element,
          width: width,
          isTimeDateColumn: false,
          isDepth: false
        });
      });
      
      // Set column flags only if indices are valid
      if (findRawSurveyDateIndex > -1) {
        this.rawSurveysHeaders[findRawSurveyDateIndex].isTimeDateColumn = true;
      }
      if (findRawSurveyDepthIndex > -1) {
        this.rawSurveysHeaders[findRawSurveyDepthIndex].isDepth = true;
      }
      

      wellData.CorrectedDefinitiveSurveys.Columns.forEach(element => {
        let width = 150; // Default width
        if (element === 'Run') {
          width = 80;
        }
        else if (element === 'Time&Date [UTC ]') {
          width = 200;
        }
        else if (element === 'Depth (ft)') {
          width = 120;
        }
        this.correctedSurveysHeaders.push({
          title: element,
          width: width,
          isTimeDateColumn: false,
          isDepth: false
        });
      });

      if (findCorrectedSurveyDateIndex > -1) {
        this.correctedSurveysHeaders[findCorrectedSurveyDateIndex].isTimeDateColumn = true;
      }
      
      if (findCorrectedSurveyDepthIndex > -1) {
        this.correctedSurveysHeaders[findCorrectedSurveyDepthIndex].isDepth = true;
      }
      
      // Now sort after headers are populated
      this.sortDataOfRawSurveys('up', 'Depth (ft)', 'RS');
    });

    // Initial data load if data already exists (when navigating directly to well-details)
    if (this._externalUserCommonService.selectedWellDataForExternalUser?.RawSurveys?.Columns?.length > 0) {
      // Manually trigger the subscription with existing data
      this._externalUserCommonService.currentWellDataForWellDetails.emit(
        this._externalUserCommonService.selectedWellDataForExternalUser
      );
    } else {
    }

    // Initial setup - will be updated when subscription fires with real data
    this.updateScrollDimensions();
  }

  onResizeCorrectedSurvey({ width }: NzResizeEvent, col: string): void {
    this.correctedSurveysHeaders = this.correctedSurveysHeaders.map(e => (e.title === col ? { ...e, width: `${width}` } : e));
  }

  onResizeRawSurvey({ width }: NzResizeEvent, col: string): void {
    this.rawSurveysHeaders = this.rawSurveysHeaders.map(e => (e.title === col ? { ...e, width: `${width}` } : e))
  }

  onResizeUploadSurvey({ width }: NzResizeEvent, col: string) {
    this._externalUserCommonService.uploadSurveysHeaders = this._externalUserCommonService.uploadSurveysHeaders.map(e => (e.title === col ? { ...e, width: `${width}` } : e))
  }

  updateWellDetailsData(data) {
    // this.getWellInfo(data)
    this.listOfRunsForUploadSurveys = []
    this.listOfRunsForCorrectionSurveys = []
    this.selectedRunNumberForCorrectionSurveys = 'All'
    this.selectedRunNumberForUploadSurveys = 'All'

    // working Code //
    this.listOfRunsForUploadSurveys.push('All')
    let defaultData = data.RawSurveys.Rows
    this.listOfRunsForUploadSurveys = ['All'];
    this.selectedRunNumberForUploadSurveys = 'All';

    let rawSurveyRunIndex = data.RawSurveys.Columns.findIndex(x => x == 'Run')
    if (rawSurveyRunIndex > -1) {
      let runs = from(defaultData.map(x => x.Values[rawSurveyRunIndex].Value)).pipe(
        distinctUntilChanged()
      );
      runs.subscribe(run => {
        if (this.listOfRunsForUploadSurveys.indexOf(run.toString()) < 0) {
          this.listOfRunsForUploadSurveys.push(run.toString());
        }
        this.listOfRunsForUploadSurveys.sort((a, b) => {
          if (a.startsWith("All") && !b.startsWith("All")) {
            return -1;
          } else if (!a.startsWith("All") && b.startsWith("All")) {
            return 1;
          } else {
            return a.localeCompare(b);
          }
        });
      });
    }
    this.listOfRunsForCorrectionSurveys.push('All')
    let defaultDataForCorrectionSurveys = data.CorrectedDefinitiveSurveys.Rows
    this.listOfRunsForCorrectionSurveys = ['All'];
    this.selectedRunNumberForCorrectionSurveys = 'All';
    let correctedSurveyRunIndex = data.CorrectedDefinitiveSurveys.Columns.findIndex(x => x == 'Run')
    if (correctedSurveyRunIndex > -1) {
      let runsForCorrectionSurveys = from(defaultDataForCorrectionSurveys.map(x => x.Values[correctedSurveyRunIndex]?.Value)).pipe(
        distinctUntilChanged()
      );

      runsForCorrectionSurveys.subscribe(run => {
        if (this.listOfRunsForCorrectionSurveys.indexOf(run?.toString()) < 0) {
          this.listOfRunsForCorrectionSurveys.push(run?.toString());
        }
        this.listOfRunsForCorrectionSurveys.sort((a, b) => {
          if (a.startsWith("All") && !b.startsWith("All")) {
            return -1;
          } else if (!a.startsWith("All") && b.startsWith("All")) {
            return 1;
          } else {
            return a.localeCompare(b);
          }
        });
      });
    }
    // working Code //
  }

  copyTableData(id: string, doNotCopyHeader: boolean, selectedSurveyRows: any[]) {
    const table = document.getElementById(id);
    const rows = table?.querySelectorAll('tr');
    let text = '';

    const rowDataArray = id === 'rawSurveyTable' ? this.displayRawSurveyRowsData : this.displayCorrectedSurveyRowsData;
    const hasSelectedRows = selectedSurveyRows.length > 0;
    rows?.forEach((row, rowIndex) => {
      const cells = row.querySelectorAll('th, td');
      let hasContent = false;
      const isHeaderRow = rowIndex === 0;
      const rowDataIndex = isHeaderRow ? 0 : rowIndex - 2;
      const rowData = rowDataArray[rowDataIndex];

      if ((!doNotCopyHeader || !isHeaderRow) && (!hasSelectedRows || (id === 'rawSurveyTable' ? this.isSelectedRawSurvey(rowData) : this.isSelectedCorrectedSurvey(rowData)) || isHeaderRow)) {
        cells.forEach((cell, cellIndex) => {
          const cellContent = cell.textContent || '';
          if ((!doNotCopyHeader || cell.tagName.toLowerCase() === 'td') && cellContent) {
            hasContent = true;
            const paddedCellContent = cellContent.padEnd(20);
            text += paddedCellContent;
            if (cellIndex < cells.length - 1) {
              text += '\t';
            }
          }
        });

        if (hasContent) {
          text += '\n';
        }
      }
    });

    navigator.clipboard.writeText(text)
      .then(() => {
        this._notification.success('', 'Data Copied !', {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
        // Show success notification or perform any other actions
      })
      .catch((error) => {
        console.error('Error copying table data:', error);
        // Show error notification or perform error handling
      });
  }

  getWellInfo(data) {
    this._sidebarService.openHandler(2, true);
    const dateTimeColumnPattern = /Time\s*(&|\s)*\s*Date/i;

    const processSurveyData = (surveyData, targetType) => {
      const dateTimeColumnIndex = surveyData.Columns.findIndex(column => dateTimeColumnPattern.test(column));
      const depthColumnIndex = surveyData.Columns.findIndex(column => column === 'Depth(ft)' || column.includes('Depth'));

      if (dateTimeColumnIndex !== -1 || depthColumnIndex !== -1) {
        const sortedSurveys = surveyData.Rows.slice();
        sortedSurveys.sort((a, b) => {
          const aValue = new Date(a.Values[dateTimeColumnIndex]?.Value).getTime();
          const bValue = new Date(b.Values[dateTimeColumnIndex]?.Value).getTime();
          return aValue - bValue;
        });

        if (sortedSurveys.length > 0) {
          if (data.RawSurveys.Columns.includes('Depth (m)') || data.CorrectedDefinitiveSurveys.Columns.includes('Depth(m)')) {
            data.RawSurveys.Columns.depthUnit = '(m)';
          } else {
            data.RawSurveys.Columns.depthUnit = '(ft)';
          }

          const latestDepth = sortedSurveys[sortedSurveys.length - 1].Values[depthColumnIndex]?.Value;

          if (targetType === 'raw') {
            this._externalUserCommonService.selectedWellDataForExternalUser.rawSurveyDepth = latestDepth;
          } else if (targetType === 'corrected') {
            this._externalUserCommonService.selectedWellDataForExternalUser.depth = latestDepth;

            const lastCorrectedSurvey = sortedSurveys[sortedSurveys.length - 1];
            const lastCorrectedSurveyDateTime = new Date(lastCorrectedSurvey.Values[dateTimeColumnIndex]?.Value);
            const currentDate = new Date();
            const timeDiff = currentDate.getTime() - lastCorrectedSurveyDateTime.getTime();
            const daysDiff = Math.floor(timeDiff / (1000 * 60 * 60 * 24));
            this._externalUserCommonService.selectedWellDataForExternalUser.sinceLastSurvey = isNaN(daysDiff) ? null : daysDiff;

            if (data.CorrectedDefinitiveSurveys.Columns.includes('Depth (m)') || data.CorrectedDefinitiveSurveys.Columns.includes('Depth(m)')) {
              data.CorrectedDefinitiveSurveys.Columns.depthUnit = '(m)';
            } else {
              data.CorrectedDefinitiveSurveys.Columns.depthUnit = '(ft)';
            }
          }
        } else {
          console.log(`No surveys found in ${targetType} surveys.`);
        }
      } else {
        console.log(`Column information not found in ${targetType} surveys.`);
      }
    };

    if (data.RawSurveys.Rows.length > 0) {
      this._externalUserCommonService.selectedWellDataForExternalUser.totalSurveys = data.RawSurveys?.Rows?.length;
      processSurveyData(data.RawSurveys, 'raw');
    }

    if (data.CorrectedDefinitiveSurveys?.Rows?.length > 0) {
      this._externalUserCommonService.selectedWellDataForExternalUser.totalCorrectedSurveys = data.CorrectedDefinitiveSurveys?.Rows?.length;
      processSurveyData(data.CorrectedDefinitiveSurveys, 'corrected');
    }
  }
  public isFullscreen: boolean = false;

  toggleScreen(evt, id) {
    let e = document.getElementsByClassName('uploaded-modal-data');
    const hasClass = e[0].classList.contains('fullscreen');
    if (hasClass) {
      e[0].classList.remove('fullscreen');
      this.isFullscreen = false;
    } else {
      e[0].classList.add('fullscreen');
      this.isFullscreen = true;
    }
    this.updateScrollDimensions();
  }

  sortDataOfCorrectedSurevys(iconStatus, columnTitle, surveyName) {
    const sortDirection = iconStatus === 'up' ? 1 : -1;
    let rows = this.displayCorrectedSurveyRowsData;

    if (surveyName !== 'CS') {
      console.log('Invalid survey name');
      return;
    }

    const columnIndexOfCorrectedSurveys = this._externalUserCommonService.selectedWellDataForExternalUser.CorrectedDefinitiveSurveys.Columns.findIndex(e => e === columnTitle);

    if (columnIndexOfCorrectedSurveys === -1) {
      console.warn('[Well Details] Column not found for sorting:', columnTitle);
      return;
    }

    if (rows && rows.length > 0) {
      rows.sort((a, b) => {
        // Safety check: ensure Values array and index exist
        if (!a.Values || !b.Values || !a.Values[columnIndexOfCorrectedSurveys] || !b.Values[columnIndexOfCorrectedSurveys]) {
          return 0;
        }
        
        const aValue = a.Values[columnIndexOfCorrectedSurveys].Value;
        const bValue = b.Values[columnIndexOfCorrectedSurveys].Value;

        if (columnTitle === 'Run' || columnTitle.includes('Depth')) {
          return sortDirection * (parseFloat(aValue) - parseFloat(bValue));
        } else if (columnTitle.includes('Time&Date')) {
          const aDate: any = new Date(aValue);
          const bDate: any = new Date(bValue);
          return sortDirection * (aDate - bDate);
        } else {
          return 0; // No sorting for other columns
        }
      });

      // Update the data after sorting
      this.displayCorrectedSurveyRowsData = [];
      setTimeout(() => {
        this.displayCorrectedSurveyRowsData = rows;
      }, 1);
    }

    // Update sort icons based on the selected column
    if (columnTitle === 'Run') {
      this.runSortIcon = iconStatus === 'up' ? 'down' : 'up';
    } else if (columnTitle.includes('Time&Date')) {
      this.dateTimeSortIcon = iconStatus === 'up' ? 'down' : 'up';
    } else if (columnTitle.includes('Depth')) {
      this.depthSortIcon = iconStatus === 'up' ? 'down' : 'up';
    }
  }

  sortDataOfRawSurveys(iconStatus, columnTitle, surveyName) {
    const sortDirection = iconStatus === 'up' ? 1 : -1;
    let rows = this.displayRawSurveyRowsData;

    if (surveyName !== 'RS') {
      console.log('Invalid survey name');
      return;
    }

    const columnIndexOfRawSurveys = this._externalUserCommonService.selectedWellDataForExternalUser.RawSurveys.Columns.findIndex(e => e === columnTitle);

    if (columnIndexOfRawSurveys === -1) {
      console.warn('[Well Details] Column not found for sorting:', columnTitle);
      return;
    }

    if (rows && rows.length > 0) {
      rows.sort((a, b) => {
        // Safety check: ensure Values array and index exist
        if (!a.Values || !b.Values || !a.Values[columnIndexOfRawSurveys] || !b.Values[columnIndexOfRawSurveys]) {
          return 0;
        }
        
        const aValue = a.Values[columnIndexOfRawSurveys].Value;
        const bValue = b.Values[columnIndexOfRawSurveys].Value;
        if (columnTitle === 'Run' || columnTitle.includes('Depth')) {
          return sortDirection * (parseFloat(aValue) - parseFloat(bValue));
        } else if (columnTitle.includes('Time & Date')) {
          const aDate: any = new Date(aValue);
          const bDate: any = new Date(bValue);
          return sortDirection * (aDate - bDate);
        } else {
          return 0; // No sorting for other columns
        }
      });

      // Update the data after sorting
      this.displayRawSurveyRowsData = [];
      setTimeout(() => {
        this.displayRawSurveyRowsData = rows;
      }, 1);
    }

    // Update sort icons based on the selected column
    if (columnTitle === 'Run') {
      this.runSortIcon = iconStatus === 'up' ? 'down' : 'up';
    } else if (columnTitle.includes('Time & Date')) {
      this.dateTimeSortIcon = iconStatus === 'up' ? 'down' : 'up';
    } else if (columnTitle.includes('Depth')) {
      this.depthSortIcon = iconStatus === 'up' ? 'down' : 'up';
    }
  }

  exportexcel(): void {
    this._externalUserCommonService.selectedIndex = 2;
    let valuesArray = [];
    const columns = this._externalUserCommonService.selectedWellDataForExternalUser.CorrectedDefinitiveSurveys.Columns;

    // valuesArray.push(columns.map(column => column.Name));

    this._externalUserCommonService.selectedWellDataForExternalUser.CorrectedDefinitiveSurveys.Rows.forEach(element => {
      valuesArray.push(_.map(element.Values, 'Value'));
    });

    const jsonObj: any[] = [];
    for (const valueList of valuesArray) {
      const obj: any = {};
      for (let i = 0; i < columns.length; i++) {
        obj[columns[i]] = valueList[i];
      }
      jsonObj.push(obj);
    }

    let filteredData

    if (this.selectedRunNumberForCorrectionSurveys === 'All') {
      filteredData = jsonObj
    }
    else {
      filteredData = jsonObj.filter(item => item.Run === this.selectedRunNumberForCorrectionSurveys);
    }
    const worksheet: XLSX.WorkSheet = XLSX.utils.json_to_sheet(filteredData);
    const workbook: XLSX.WorkBook = { Sheets: { 'data': worksheet }, SheetNames: ['data'] };
    XLSX.writeFile(workbook, this.fileName);
  }

  onRowClick(event: MouseEvent, row: any) {
    if (event.shiftKey) {
      // Shift key was pressed
      const index1 = this._externalUserCommonService.selectedWellDataForExternalUser.RawSurveys?.Rows.indexOf(row); // index of clicked row
      const index2 = this._externalUserCommonService.selectedWellDataForExternalUser.RawSurveys?.Rows.indexOf([...this.selectedRows][0]); // index of first selected row
      const start = Math.min(index1, index2);
      const end = Math.max(index1, index2);
      const newSelection = this._externalUserCommonService.selectedWellDataForExternalUser.RawSurveys?.Rows.slice(start, end + 1); // rows between start and end
      this.selectedRows = new Set(newSelection);
    } else {
      // Shift key was not pressed
      if (this.selectedRows.has(row)) {
        this.selectedRows.delete(row); // unselect row
      } else {
        this.selectedRows.add(row); // select row
      }
    }
  }

  onRunNumberChange(data, surveyName) {
    if (surveyName == 'RS') {
      let rawSurveyRunIndex = this._externalUserCommonService.selectedWellDataForExternalUser.RawSurveys.Columns.findIndex(x => x == 'Run')
      if (this.selectedRunNumberForUploadSurveys !== 'All') {

        this.displayRawSurveyRowsData = data.filter((item) => {
          const value = item.Values[rawSurveyRunIndex].Value;
          return value === this.selectedRunNumberForUploadSurveys;
        });
      }
      else {
        this.displayRawSurveyRowsData = this._externalUserCommonService.selectedWellDataForExternalUser.RawSurveys?.Rows
      }
    }

    else if (surveyName == 'CS') {
      let correctedSurveyRunIndex = this._externalUserCommonService.selectedWellDataForExternalUser.CorrectedDefinitiveSurveys.Columns.findIndex(x => x == 'Run')
      if (this.selectedRunNumberForCorrectionSurveys !== 'All') {
        this.displayCorrectedSurveyRowsData = data.filter((item) => {
          const value = item.Values[correctedSurveyRunIndex].Value;
          return value === this.selectedRunNumberForCorrectionSurveys;
        });
      }
      else {
        this.displayCorrectedSurveyRowsData = this._externalUserCommonService.selectedWellDataForExternalUser.CorrectedDefinitiveSurveys?.Rows
      }
    }
  }

  onSelectRawSurveyRow(event: MouseEvent, rawData: any, rawIndex: number): void {
    if (!(event.ctrlKey || event.shiftKey)) {
      // If neither Ctrl nor Shift is pressed, deselect all other rows and select the clicked row
      this.clearRawSurveySelection();
      this.selectedRawSurveyRows.push(rawData);
      this.lastSelectedSurveyRow = rawIndex;
    } else if (event.ctrlKey) {
      // Ctrl + Click: Toggle the selected state of the clicked row
      if (this.isSelectedRawSurvey(rawData)) {
        this.selectedRawSurveyRows = this.selectedRawSurveyRows.filter(data => data !== rawData);
      } else {
        this.selectedRawSurveyRows.push(rawData);
      }
      // Update last selected row for future Shift + Click operations
      this.lastSelectedSurveyRow = rawIndex;
    } else if (event.shiftKey) {
      // Shift + Click: Select a range of rows from the last selected row to the current row
      if (this.selectedRawSurveyRows.length > 0) {
        const lastSelectedRawIndex = this.displayRawSurveyRowsData.findIndex(data => data === this.selectedRawSurveyRows[this.selectedRawSurveyRows.length - 1]);
        const start = Math.min(rawIndex, lastSelectedRawIndex);
        const end = Math.max(rawIndex, lastSelectedRawIndex);
        for (let i = start; i <= end; i++) {
          if (!this.isSelectedRawSurvey(this.displayRawSurveyRowsData[i])) {
            this.selectedRawSurveyRows.push(this.displayRawSurveyRowsData[i]);
          }
        }
      } else {
        this.selectedRawSurveyRows.push(rawData);
      }
    }
    this.lastSelectedSurveyRow = rawIndex;
  }

  clearRawSurveySelection(): void {
    this.selectedRawSurveyRows = [];
    this.lastSelectedSurveyRow = null;
  }

  isSelectedRawSurvey(rawData: any): boolean {
    return this.selectedRawSurveyRows.includes(rawData);
  }

  onSelectCorrectedSurveyRow(event: MouseEvent, rowData: any, rowIndex: number): void {
    if (!(event.ctrlKey || event.shiftKey)) {
      // If neither Ctrl nor Shift is pressed, deselect all other rows and select the clicked row
      this.clearCorrectedSurveySelection();
      this.selectedCorrectedSurveyRows.push(rowData);
      this.lastSelectedCorrectedSurvey = rowIndex;
    } else if (event.ctrlKey) {
      // Ctrl + Click: Toggle the selected state of the clicked row
      if (this.isSelectedCorrectedSurvey(rowData)) {
        this.selectedCorrectedSurveyRows = this.selectedCorrectedSurveyRows.filter(data => data !== rowData);
      } else {
        this.selectedCorrectedSurveyRows.push(rowData);
      }
      // Update last selected row for future Shift + Click operations
      this.lastSelectedCorrectedSurvey = rowIndex;
    } else if (event.shiftKey) {
      // Shift + Click: Select a range of rows from the last selected row to the current row
      if (this.selectedCorrectedSurveyRows.length > 0) {
        const lastSelectedIndex = this.displayCorrectedSurveyRowsData.findIndex(data => data === this.selectedCorrectedSurveyRows[this.selectedCorrectedSurveyRows.length - 1]);
        const start = Math.min(rowIndex, lastSelectedIndex);
        const end = Math.max(rowIndex, lastSelectedIndex);
        for (let i = start; i <= end; i++) {
          if (!this.isSelectedCorrectedSurvey(this.displayCorrectedSurveyRowsData[i])) {
            this.selectedCorrectedSurveyRows.push(this.displayCorrectedSurveyRowsData[i]);
          }
        }
      } else {
        this.selectedCorrectedSurveyRows.push(rowData);
      }
    }
    this.lastSelectedCorrectedSurvey = rowIndex;
  }

  clearCorrectedSurveySelection(): void {
    this.selectedCorrectedSurveyRows = [];
    this.lastSelectedCorrectedSurvey = null;
  }

  isSelectedCorrectedSurvey(rowData: any): boolean {
    return this.selectedCorrectedSurveyRows.includes(rowData);
  }

  onCancelUploadedModalData() {
    this._externalUserCommonService.uploadedModalDataCancel();
    if (this.isFullscreen) {
      this.toggleScreen('fullscreen', 'uploaded-modal-data');
      this.updateScrollDimensions();
    }
  }

  @HostListener('window:resize', ['$event'])
  tableScroll = { x: '1600px', y: '200px' };
  tableRawCorrectedScroll = { x: '1200px', y: '200px' };

  @HostListener('window:resize', ['$event'])
  onWindowResize(event: Event) {
    this.updateScrollDimensions();
  }

  private initResizeObserver() {
    if (!this.resizeObserver) {
      this.resizeObserver = new ResizeObserver(() => this.updateScrollDimensions());
      this.resizeObserver.observe(document.body);
    }
  }

  updateScrollDimensions() {
    const windowWidth = window.innerWidth;
    const windowHeight = window.innerHeight;

    if (this.isFullscreen) {
      this.tableScroll = {
        x: `${Math.max(windowWidth - 50, 600)}px`,
        y: `${Math.max(windowHeight - 110, 200)}px`
      };
    } else {
      this.tableScroll = {
        x: `${Math.max(windowWidth - 100, 600)}px`,
        y: `${Math.max(windowHeight - 300, 200)}px`
      };
    }

    this.tableRawCorrectedScroll = {
      x: `${Math.max(windowWidth - 100, 200)}px`,
      y: `${Math.max(windowHeight - 430, 200)}px`
    };
  }

  isSelectedUploadSurvey(rowData: any): boolean {
    for (let element of rowData.Values) {
      if (element.Value == true) {
        return true;
      }
    }
    return false;
  }

  ngOnDestroy(): void {
    this.destroy$.next(true);
    this.destroy$.complete();
    if (this.resizeObserver) {
      this.resizeObserver.disconnect();
      this.resizeObserver = undefined;
    }
  }

  trackByIndex(_: number, data: any): number {
    return data.index;
  }

  ngAfterViewInit(): void {
    this.initResizeObserver();
    this.nzTableComponent?.cdkVirtualScrollViewport?.scrolledIndexChange
      .pipe(takeUntil(this.destroy$))
      .subscribe((data: number) => {
      });
  }

}
