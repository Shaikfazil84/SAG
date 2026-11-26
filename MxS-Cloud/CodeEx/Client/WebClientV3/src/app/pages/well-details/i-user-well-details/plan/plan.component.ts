import { AfterViewInit, Component, HostListener, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { NzResizableModule, NzResizeEvent } from 'ng-zorro-antd/resizable';
import { NzTableComponent, NzTableModule, NzTableQueryParams } from 'ng-zorro-antd/table';
import { map, Observable, Subject, takeUntil } from 'rxjs';
import { Well } from 'src/app/models/Well';
import * as _ from 'lodash';
import { CommonService } from 'src/app/services/common.service';
import { CommunicationService } from 'src/app/services/communication.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NzPageHeaderModule } from 'ng-zorro-antd/page-header';
import { NzMenuModule } from 'ng-zorro-antd/menu';
import { NzModalModule, NzModalService } from 'ng-zorro-antd/modal';
import { NzDividerModule } from 'ng-zorro-antd/divider';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzInputModule } from 'ng-zorro-antd/input';
import { SurveyPlanJsonService } from 'src/app/services/survey-plan-json.service';
import { ContextMenuService } from 'src/app/services/content-menu.service';
import { GlobalClipboardService } from 'src/app/services/global-clipboard.service';
import { UserStateService } from 'src/app/services/user-state.service';
import { initializeUserState } from 'src/app/core/user-state.mixin';
import { ColumnSettings, PageTableSettings } from 'src/app/models/user-state.model';
import { VariableValuePipe } from 'src/app/pipes/home-variable.pipe';
import { WellValidationService } from 'src/app/services/well-validation-helper.service';
import { MessageConstants } from 'src/app/utilities/messageConstants';
import { UnitFromatPipe } from 'src/app/pipes/unit-fromat.pipe';
import { UnitLabelPipe } from 'src/app/pipes/unit-label.pipe';
import { UnitsHandlingService } from 'src/app/services/units-handling.service';
import { PlanSurvey } from 'src/app/models/PlanSurvey';
import { Waypoint } from 'src/app/models/Waypoint';
import { MxSState } from 'src/app/enums/MxSState';
import { MxSWaypointTypeEnum } from 'src/app/enums/MxSWaypointTypeEnum';
import { MxSCalculationType } from 'src/app/enums/MxSCalculationType';
import { Run } from 'src/app/models/Runs';
import { CdkDragDrop, DragDropModule, moveItemInArray } from '@angular/cdk/drag-drop';
import { DraggableModalDirective } from '../../../../directives/draggable-modal.directive';

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

@Component({
  selector: 'app-plan',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, NzPageHeaderModule, NzTableModule, NzResizableModule, NzMenuModule,
    NzModalModule, NzDividerModule, FormsModule, NzButtonModule, NzInputModule, VariableValuePipe, UnitFromatPipe, UnitLabelPipe, DragDropModule, DraggableModalDirective],
  templateUrl: './plan.component.html',
  styleUrl: './plan.component.less'
})

export class PlanComponent implements OnInit, AfterViewInit, OnDestroy {
  @ViewChild('virtualTable', { static: false }) nzTableComponent?: NzTableComponent<any>;
  private destroy$ = new Subject<boolean>();
  private isActiveTab: boolean = false;
  private needsRefresh: boolean = false;

  public importSurveyDataArr: any[] = [];
  public plansData: Array<any> = new Array<any>()
  public logMessages: string[] = [];  // Array to store log messages
  public logMessagesString: string = '';
  public sortName: string | null = null;
  public sortValue: string | null = null;
  public isImportSurveysVisible = false;
  
  public importDataGridHeadersArr: any = [
    {
      Order: 0,
      FriendlyName: "Depth",
      Visible: true,
      Variable: "Depth",
      UnitName: "ft",
      ColumnWidth: 120,
      FormatType: 2,
      showSortIcon: true,
       "RequiresUnitConversion": true
    },
    {
      Order: 1,
      FriendlyName: "Inclination",
      Visible: true,
      Variable: "Inclination",
      UnitName: "°",
      ColumnWidth: 120,
      FormatType: 2,
      showSortIcon: true ,
      "RequiresUnitConversion": false
    },
    {
      Order: 2,
      FriendlyName: "Azimuth <Magnetic>",
      Visible: true,
      Variable: "Azimuth",
      UnitName: "°",
      ColumnWidth: 200,
      FormatType: 2,
      showSortIcon: true,
      "RequiresUnitConversion": false
    }
  ]
  WayPoints: Waypoint[];

  // User state management
  private userStateManager: any;
  private currentWellId: string | null = null;

  constructor(
    public _commonService: CommonService,
    private _unitsHandlingService: UnitsHandlingService,
    private _modalService: NzModalService,
    private _notification: NzNotificationService,
    private _communicationService: CommunicationService,
    public _internalUserCommonService: InternalUserCommonService,
    private contextMenuService: ContextMenuService,
    public _wellValidationService: WellValidationService,
    public _surveyPlanJsonService: SurveyPlanJsonService, 
    private modal: NzModalService,
    private _globalClipboardService: GlobalClipboardService,
    public _userStateService: UserStateService
  ) { }

  ngOnInit(): void {
    this.getPlanSurveys();
    this.applyFilter(this.plansData);
    this.updatePlanData();
    this.selectPlanRun(); // Ensure run "0000" is selected for plan surveys
    
    // Store initial well ID
    this.currentWellId = this._internalUserCommonService.selectedWellDataForInternalUser?.Id;
    
    // Initialize user state management with well change detection
    this.userStateManager = initializeUserState<PageTableSettings>(
      'plan',
      this,
      () => ({
        columns: this._surveyPlanJsonService.planHeadersArr.map((header, index) => ({
          name: header.FriendlyName,
          width: header.ColumnWidth?.toString() || '150px',
          visible: true,
          order: index
        })),
        sortField: this.sortName || undefined,
        sortOrder: (this.sortValue as 'asc' | 'desc') || undefined
      }),
      (settings) => {
        if (!settings) return;
        if (settings.columns && Array.isArray(settings.columns)) {
          const columnMap = new Map(settings.columns.map((col: ColumnSettings) => [col.name, col]));
          this._surveyPlanJsonService.planHeadersArr = this._surveyPlanJsonService.planHeadersArr.map((header) => {
            const savedCol = columnMap.get(header.FriendlyName);
            if (savedCol && savedCol.width) {
              return { ...header, ColumnWidth: parseFloat(savedCol.width) };
            }
            return header;
          });
        }
        if (settings.sortField) {
          this.sortName = settings.sortField;
          this.sortValue = settings.sortOrder || 'ascend';
        }
        if (settings.scrollTop !== undefined) {
          setTimeout(() => {
            this.nzTableComponent?.cdkVirtualScrollViewport?.scrollToOffset(settings.scrollTop || 0);
          }, 100);
        }
      },
      () => {
        // Reset to defaults
        this._surveyPlanJsonService.planHeadersArr.forEach(header => {
          header.ColumnWidth = 150;
        });
      }
    );
    
    // Subscribe to tab changes to track if this component is active
    this._internalUserCommonService.tabChanged
      .pipe(takeUntil(this.destroy$))
      .subscribe((tabKey: string) => {
        if (tabKey === 'plansComponent') {
          this.isActiveTab = true;
          // Process deferred data update if well switched while tab was hidden
          if (this.needsRefresh) {
            this.needsRefresh = false;
            this.getPlanSurveys();
            this.applyFilter(this.plansData);
          }
          this.selectPlanRun(); // Select run "0000" when plan tab becomes active
        } else {
          // Another tab is active
          this.isActiveTab = false;
        }
      });
  }

  updatePlanData() {
    this._internalUserCommonService.isSurveyUpdated.pipe(takeUntil(this.destroy$)).subscribe(data => {
      // Skip heavy data processing when tab is hidden to prevent DOM accumulation
      if (!this.isActiveTab) {
        this.needsRefresh = true;
        return;
      }
      this.getPlanSurveys() 
      this.applyFilter(this.plansData);
    })
  }

  selectPlanRun() {
    // Always select run "0000" for plan surveys
    const planRun = this._internalUserCommonService.selectedWellDataForInternalUser?.Runs?.find(run => run.RunNumber === "0000");
    if (planRun) {
      this._internalUserCommonService.selectedRun = planRun;
      this._internalUserCommonService.isRunNumberUpdated.emit(true);
    }
  }

  getPlanSurveys() {
    // Check for well change and reload settings if needed
    this.checkWellChange();
    
    this.plansData = this._internalUserCommonService.selectedWellDataForInternalUser?.AllPlanSurveys
    this.WayPoints = this._internalUserCommonService.selectedWellDataForInternalUser?.Waypoints
      this.processPlanData();
  }

  /**
   * Check if well changed and reload settings if needed
   */
  private checkWellChange(): void {
    const newWellId = this._internalUserCommonService.selectedWellDataForInternalUser?.Id;
    if (newWellId && this.currentWellId !== newWellId) {
      this.currentWellId = newWellId;
      
      // Reset column widths to defaults before reloading state
      this._surveyPlanJsonService.planHeadersArr.forEach(header => {
        header.ColumnWidth = 150; // Default width
      });
      
      // Reload user state for new well
      if (this.userStateManager) {
        this.userStateManager.reload();
      }
    }
  }

  trackByIndex(_: number, data: any): number {
    return data.index;
  }

  public onPlanHeaderResize({ width }: NzResizeEvent, FriendlyName: string): void {
    // Check for well change before resizing
    this.checkWellChange();
    
    this._surveyPlanJsonService.planHeadersArr = this._surveyPlanJsonService.planHeadersArr.map(header => {
      if (header.FriendlyName === FriendlyName) {
        return { ...header, ColumnWidth: width };
      } else {
        return header;
      }
    });
    this.userStateManager?.save();
  }

  // Column reordering handler for plan survey table drag-drop functionality
  dropPlanColumn(event: CdkDragDrop<string[]>): void {
    // Check for well change before reordering
    this.checkWellChange();
    
    moveItemInArray(this._surveyPlanJsonService.planHeadersArr, event.previousIndex, event.currentIndex);
    
    // Save to user state
    this.userStateManager?.save();
  }

  // Column reordering handler for import survey table drag-drop functionality
  dropImportDataGridColumn(event: CdkDragDrop<string[]>): void {
    moveItemInArray(this.importDataGridHeadersArr, event.previousIndex, event.currentIndex);
    
    // Save to localStorage
    localStorage.setItem(
      'importDataGridHeadersArr',
      JSON.stringify(this.importDataGridHeadersArr)
    );
  }

  // Start Import Survey(s) From Datagrid
  public onImportDataGridResize({ width }: NzResizeEvent, FriendlyName: string): void {
    this.importDataGridHeadersArr = this.importDataGridHeadersArr.map(header => {
      if (header.FriendlyName === FriendlyName) {
        return { ...header, ColumnWidth: `${width}` };
      } else {
        return header;
      }
    })
  }

  public showImportSurveysFromDatagridModal(): void {
    this.isImportSurveysVisible = true;
  }

  public onCancelImportSurveys(): void {
    this.isImportSurveysVisible = false;
    this.clearPastedImpoerSurveyData();
  }

  public onSubmitImportSurveys(): void {
    this.isImportSurveysVisible = false;
    let payload: any = {
      CompressedWell: '',
      SelectedPlanSurveys: [],
      SelectedRawSurveys: [],
      SelectedRun: '0000'  // Plan surveys always go to run "0000"
    };
    payload.CompressedWell = this._internalUserCommonService.getCompressSelectedWellData();
    payload.SelectedPlanSurveys = this.selectedImportData;
    loadingServiceShow(1, 'addwellbtn', true, 'Importing Surveys');
    this._communicationService.submitPlanSurveys(payload).subscribe(data => {
      loadingServiceHide('addwellbtn');
      if (data.Success) {
        this.updateExcelData(data)
        this._internalUserCommonService.wellModifiedStatus(this._internalUserCommonService.selectedWellDataForInternalUser.Id, true)
      }
    }, (err) => {
      this._internalUserCommonService.errorHandeling(err)
      loadingServiceHide('addwellbtn');
    });
    this.isImportSurveysVisible = false;
    this.clearPastedImpoerSurveyData();
  }
  public clearPastedImpoerSurveyData(): void {
    this.importSurveyDataArr = [];
    this.logMessages = [];
    this.logMessagesString = '';
    this.selectedImportData = [];
  }

  public onPasteImportSurveys(): void {
    this.handlePasteForImportSurveys();
    this.selectedImportData = [];
  }

  updateExcelData(data) {
    this.plansData = []
    let updateWell: Well = this._internalUserCommonService.parseCompressedData(data.Data.Well);
    updateWell.isActiveWell = true

    // Set CreatedBy and LastEditedBy for imported plan surveys
    const currentUserEmail = this._commonService.userInfo?.email;
    const currentTime = new Date();

    if (updateWell?.Runs?.length > 0) {
      updateWell.Runs.forEach(run => {
        // Update Run-level metadata
        if (!run.LastEditedBy) {
          run.LastEditedBy = currentUserEmail;
          run.LastEditedTime = currentTime;
          run.CreatedBy = currentUserEmail;
        }

        // Update Solutions
        if (run.Solutions?.length > 0) {
          run.Solutions.forEach(solution => {
            if (!solution.LastEditedBy) {
              solution.LastEditedBy = currentUserEmail;
              solution.LastEditedTime = currentTime;
              solution.CreatedBy = currentUserEmail;
            }

            // Update Plan Surveys
            if (solution.PlanSurveys?.length > 0) {
              solution.PlanSurveys.forEach(planSurvey => {
                // Set CreatedBy if this is a new survey
                if (!planSurvey.CreatedBy) {
                  planSurvey.CreatedBy = currentUserEmail;
                  planSurvey.CreatedTime = currentTime;
                }
                
                // Always update LastEditedBy for imported surveys
                planSurvey.LastEditedBy = currentUserEmail;
                planSurvey.LastEditedTime = currentTime;
              });
            }
          });
        }

        // Update Raw Surveys (if any plan surveys get converted to raw)
        if (run.RawSurveys?.length > 0) {
          run.RawSurveys.forEach(rawSurvey => {
            if (!rawSurvey.CreatedBy) {
              rawSurvey.CreatedBy = currentUserEmail;
              rawSurvey.CreatedTime = currentTime;
            }
            rawSurvey.LastEditedBy = currentUserEmail;
            rawSurvey.LastEditedTime = currentTime;

            if (rawSurvey.CorrectedSurvey) {
              if (!rawSurvey.CorrectedSurvey.CreatedBy) {
                rawSurvey.CorrectedSurvey.CreatedBy = currentUserEmail;
                rawSurvey.CorrectedSurvey.CreatedTime = currentTime;
              }
              rawSurvey.CorrectedSurvey.LastEditedBy = currentUserEmail;
              rawSurvey.CorrectedSurvey.LastEditedTime = currentTime;
              rawSurvey.CorrectedSurvey.TypeEditedBy = currentUserEmail;
            }
          });
        }
      });
    }

    this._internalUserCommonService.selectedWellDataForInternalUser = updateWell;
    this._internalUserCommonService.updateWellData(this._internalUserCommonService.selectedWellDataForInternalUser, this._internalUserCommonService.selectedWellDataForInternalUser.Id)
  }

  public selectDefaultImportSurvey() {
    this.selectedImportData = [...this.importSurveyDataArr];
  }

  handlePasteForImportSurveys() {
    this.importSurveyDataArr = [];
    navigator.clipboard.readText().then(text => {
      this.parseSurveyData(text);
      this.applyFilter(this.importSurveyDataArr);
      this.selectDefaultImportSurvey();
    }).catch(err => {
      console.error('Failed to read clipboard contents: ', err);
    });
  }

  parseSurveyData(data: string) {
    try {
      const rows = data.split('\n');
      const newData = [];
      let addedRows = 0;
      let invalidRows = 0;

      const isValidFloat = (num: string): boolean => {
        const floatRegex = /^-?\d*(\.\d+)?$/;
        return floatRegex.test(num) && !isNaN(parseFloat(num));
      };

      for (let row of rows) {
        const cols = row.split('\t').map(col => col.trim());
        const depth = cols[0] ? cols[0].trim() : '';
        const inclination = cols[1] ? cols[1].trim() : '';
        const azimuth = cols[2] ? cols[2].trim() : '';

        // Validate if at least one of the first three columns has a valid float
        const hasValidFloat = isValidFloat(depth) || isValidFloat(inclination) || isValidFloat(azimuth);

        if (hasValidFloat) {
          const survey = {
            Depth: isValidFloat(depth) ? parseFloat(depth) : 0,
            Inclination: isValidFloat(inclination) ? parseFloat(inclination) : null,
            Azimuth: isValidFloat(azimuth) ? parseFloat(azimuth) : null
          };
          newData.push(survey);
          addedRows++;
        } else {
          invalidRows;
        }
      }

      if (addedRows > 0) {
        this.importSurveyDataArr = [...this.importSurveyDataArr, ...newData];
        this.logMessages.push(`Finished pasting surveys in ${addedRows} rows.`);
      } else if (invalidRows === 0) {
        this.logMessages.push(`Finished pasting surveys in ${invalidRows} rows.`);
      }
      this.logMessagesString = this.logMessages.join('\n');

    } catch (error) {
      console.error('Error parsing data: ', error);
    }
  }

  @HostListener('window:keydown.control.v', ['$event'])
  onCtrlV(event: Event) {
    const keyboardEvent = event as KeyboardEvent;
    this._globalClipboardService.handleGlobalPaste(
      keyboardEvent,
      () => this.handlePasteForImportSurveys(),
      'Plan Component',
      true, // Always allow paste in plan component
      'nz-table, .import-survey-container'
    );
  }

  public deleteSelectedSurveys(): void {
    if (this.selectedImportData.length > 0) {
      this.importSurveyDataArr = this.importSurveyDataArr.filter(data => !this.selectedImportData.includes(data));
      this.selectedImportData = [];
    }
  }

  public deleteAllSurveys(): void {
    this.importSurveyDataArr = [];
  }

  public sortTableData(params: NzTableQueryParams, planType: string): void {
    const { sort } = params;
    const currentSort = sort.find((item) => item.value !== null);
    this.sortName = (currentSort && currentSort.key) || null;
    this.sortValue = (currentSort && currentSort.value) || null;
    // this.applyFilter();
    switch (planType) {
      case 'importSurvey':
        this.applyFilter(this.importSurveyDataArr); // Apply filters first
        break;
      case 'planSurvey':
        this.applyFilter(this.plansData);
        break;
      default:
        break;
    }
    this.userStateManager?.save();
  }

  public applyFilter(dataArray: any[]): void {
    if (this.sortName && this.sortName.trim() !== '') {
      this.sortFilteredImportSurveys(dataArray);
    } else {
      dataArray.sort((a, b) => a.Depth - b.Depth);
    }
  }

  public sortFilteredImportSurveys(dataArray: any[]): void {
    if (typeof this.sortName === 'string' && this.sortName.trim() !== '') {
      dataArray.sort((a, b) => {
        const valueA = a[this.sortName];
        const valueB = b[this.sortName];

        if (valueA === null || valueA === undefined) {
          return this.sortValue === 'ascend' ? -1 : 1;
        }

        if (valueB === null || valueB === undefined) {
          return this.sortValue === 'ascend' ? 1 : -1;
        }

        if (typeof valueA === 'number' && typeof valueB === 'number') {
          return (valueA - valueB) * (this.sortValue === 'ascend' ? 1 : -1);
        } else {
          const strValueA = String(valueA).toLowerCase();
          const strValueB = String(valueB).toLowerCase();

          if (strValueA < strValueB) {
            return this.sortValue === 'ascend' ? -1 : 1;
          } else if (strValueA > strValueB) {
            return this.sortValue === 'ascend' ? 1 : -1;
          } else {
            return 0;
          }
        }
      });
    }
  }
  // Ends Import Survey(s) From Datagrid
  public async copyPlanData(withPrecision: boolean): Promise<void> {
    const visibleHeaders = this._surveyPlanJsonService.planHeadersArr.filter(header => header.Visible);
    const currentUnitSystem = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem;
    const isMetric = currentUnitSystem === 1;
    
    const headerRow = visibleHeaders.map(header => {
      const unitLabel = this.getUnitLabel(header);
      const nameWithUnit = unitLabel ? `${header.FriendlyName} (${unitLabel})` : header.FriendlyName;
      return nameWithUnit;
    }).join('\t');

    const clipboardDataPromises = this.selectedPlanData.map(async rawSurvey => {
      const rowDataPromises = visibleHeaders.map(async header => {
        const variable = header.Variable;
        const formatType = header.FormatType;
        const requiresUnitConversion = header.RequiresUnitConversion;

        const keys = variable.split('.');
        let value: any | string | number = rawSurvey;
        for (const key of keys) {
          value = value[key];
        }

        if (value === null || value === undefined) {
          return '';
        }

        // Apply unit conversion if required and value is numeric
        if (requiresUnitConversion && typeof value === 'number' && isMetric) {
          try {
            const convertedValue = await this._unitsHandlingService
              .getVariableInfo(value, variable, 'English', 'Metric')
              .toPromise();
            
            if (convertedValue !== null && convertedValue !== undefined) {
              value = convertedValue;
            }
          } catch (error) {
            console.error(`Error converting ${variable}:`, error);
          }
        }

        // Apply precision formatting
        if (formatType !== undefined && typeof value === 'number' && withPrecision) {
          if (requiresUnitConversion) {
            // Use formatNumberNoCommas for proper decimal places based on unit system
            return this._unitsHandlingService.formatNumberNoCommas(
              value, 
              currentUnitSystem, 
              formatType, 
              header.FriendlyName
            );
          }
          return value.toFixed(formatType);
        }

        return value;
      });
      
      const rowData = await Promise.all(rowDataPromises);
      return rowData.join('\t');
    });

    const clipboardDataRows = await Promise.all(clipboardDataPromises);
    const clipboardData = clipboardDataRows.join('\n');

    const dataWithHeaders = `${headerRow}\n${clipboardData}`;

    navigator.clipboard.writeText(dataWithHeaders)
      .then(() => {
        this._notification.success('', 'Plan Surveys copied to clipboard', {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
      })
      .catch(err => {

        this._notification.error('', 'Failed to copied clipboard', {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
      });
  }

  // public deletePlanData(): void {
  //   this.getUserConfirmStatusforPlan('MaxSurvey',
  //     'The deletion of surveys will be automatically saved to the server along with other pending changes. Are you sure you want to delete survey(s)?',
  //     'Yes', 'No').subscribe((confirmStatus: boolean) => {

  //       if (confirmStatus) {

  //         this.plansData = this.plansData.filter(filteredSurvey => {
  //           return !this.selectedPlanData.some(selectedSurvey => selectedSurvey.Id === filteredSurvey.Id);
  //         });

  //         this._internalUserCommonService.selectedWellAllPlanSurveys = this._internalUserCommonService.selectedWellAllPlanSurveys.filter(rawSurvey => {
  //           return !this.selectedPlanData.some(selectedSurvey => selectedSurvey.Id === rawSurvey.Id);
  //         });

  //         const updatedRuns = this._internalUserCommonService.selectedWellDataForInternalUser.Runs.map(run => {
  //           const updatedSolutions = run.Solutions.map(solution => {
  //             const updatedPlanSurveys = solution.PlanSurveys.filter(planSurvey => {
  //               return !this.selectedPlanData.some(selectedSurvey => selectedSurvey.Id === planSurvey.Id);
  //             });
  //             return {
  //               ...solution,
  //               PlanSurveys: updatedPlanSurveys,
  //             };
  //           });
  //           return {
  //             ...run,
  //             Solutions: updatedSolutions,
  //           };
  //         });
  //         this._internalUserCommonService.selectedWellDataForInternalUser = {
  //           ...this._internalUserCommonService.selectedWellDataForInternalUser,
  //           Runs: updatedRuns,
  //         };
  //       }
  //       this._internalUserCommonService.saveWell();
  //       this._internalUserCommonService.wellModifiedStatus(this._internalUserCommonService.selectedWellDataForInternalUser.Id, false);
  //     });
  // }

  public deletePlanData(): void {
    const validationResult = this._wellValidationService.isWellValidToSave(
      this._internalUserCommonService.selectedWellDataForInternalUser,
      true,
      true
    );

    if (!validationResult.isValidToSave) {
      if (validationResult.errorMessage === MessageConstants.EndDepthLessThanStartDepthMsg) {
        const wellName = this._internalUserCommonService.selectedWellDataForInternalUser.Name;
        this.modal.error({
          nzTitle: 'MaxSurvey',
          nzContent: `The plan surveys cannot be deleted as the well "${wellName}" has the following validation errors ${MessageConstants.EndDepthLessThanStartDepthMsg}`,
          nzOkText: 'OK',
          nzCancelText: 'Cancel',
          nzOnOk: () => { }
        });
        return;
      }
    }

    this.getUserConfirmStatusforPlan(
      'MaxSurvey',
      'The deletion of surveys will be automatically saved to the server along with other pending changes. Are you sure you want to delete survey(s)?',
      'Yes',
      'No'
    ).subscribe((confirmStatus: boolean) => {
      if (confirmStatus) {
        const well = this._internalUserCommonService.selectedWellDataForInternalUser;
        const currentUserEmail = this._commonService.userInfo?.email?.toLowerCase();
        const wellLockedBy = well.LockedBy?.toLowerCase();

        if (!wellLockedBy || wellLockedBy !== currentUserEmail) {
          if (!wellLockedBy) {
            this.modal.error({
              nzTitle: 'MaxSurvey',
              nzContent: `The well "${well.Name}" is not locked. Please lock the well before deleting plan surveys.`,
              nzOkText: 'OK'
            });
          } else {
            this.modal.error({
              nzTitle: 'MaxSurvey',
              nzContent: `The well "${well.Name}" is locked by another user. You cannot delete plan surveys.`,
              nzOkText: 'OK'
            });
          }
          return;
        }

        this.plansData = this.plansData.filter(filteredSurvey => {
          return !this.selectedPlanData.some(selectedSurvey => selectedSurvey.Id === filteredSurvey.Id);
        });

        this._internalUserCommonService.selectedWellAllPlanSurveys = this._internalUserCommonService.selectedWellAllPlanSurveys.filter(rawSurvey => {
          return !this.selectedPlanData.some(selectedSurvey => selectedSurvey.Id === rawSurvey.Id);
        });

        const updatedRuns = this._internalUserCommonService.selectedWellDataForInternalUser.Runs.map(run => {
          const updatedSolutions = run.Solutions.map(solution => {
            const updatedPlanSurveys = solution.PlanSurveys.filter(planSurvey => {
              return !this.selectedPlanData.some(selectedSurvey => selectedSurvey.Id === planSurvey.Id);
            });
            return { ...solution, PlanSurveys: updatedPlanSurveys };
          });
          return { ...run, Solutions: updatedSolutions };
        });

        this._internalUserCommonService.selectedWellDataForInternalUser = {
          ...this._internalUserCommonService.selectedWellDataForInternalUser,
          Runs: updatedRuns
        };
        
        this._internalUserCommonService.saveWell();
        this._internalUserCommonService.wellModifiedStatus(this._internalUserCommonService.selectedWellDataForInternalUser.Id, false);
      }
    });
  }


// --- PlanComponent.ts ---
public processPlanData(): void {
  if (!this.plansData || this.plansData.length === 0) {
    return;
  }

  this.plansData.forEach(planSurvey => {
    if (planSurvey.Solution) {
      const calculationType = this.getCalculationType(planSurvey);

      if (calculationType === MxSCalculationType.IFR || calculationType === MxSCalculationType.IIFR) {
        const waypoint = this.getRelateWaypoint(planSurvey, MxSWaypointTypeEnum.IFR1);
        if (waypoint) {
          planSurvey.NomBt = waypoint.IFRBTotal;
          planSurvey.NomDip = waypoint.IFRDip;
          planSurvey.NomDeclination = waypoint.IFRDeclination;
          planSurvey.NomGrid = waypoint.GridConvergence;
        } else {
          this.populateNominalValuesWithMFMWaypoint(planSurvey);
        }
      } else if (calculationType === MxSCalculationType.MFM) {
        this.populateNominalValuesWithMFMWaypoint(planSurvey);
      }

      // Update AziError fields based on the business logic from old application
      this.updateSurveyNominalInputs(planSurvey.Solution, planSurvey);
    }
  });
}

// --- Helper methods ---
private populateNominalValuesWithMFMWaypoint(planSurvey: PlanSurvey): void {
  const waypoint = this.getRelateWaypoint(planSurvey, MxSWaypointTypeEnum.MFM); // Correct Enum
  if (waypoint) {
    planSurvey.NomBt = waypoint.BGGMBTotal;
    planSurvey.NomDip = waypoint.BGGMDip;
    planSurvey.NomDeclination = waypoint.BGGMDeclination;
    planSurvey.NomGrid = waypoint.GridConvergence;
  }
}

private updateSurveyNominalInputs(solution: any, planSurvey: PlanSurvey): void {
  if (!solution.UseNominalValuesForAziError) {
    // Use solution values if not using nominal values
    planSurvey.AziErrorBe = solution.AziErrorBe || 0.0;
    planSurvey.AziErrorDecle = solution.AziErrorDecle || 0.0;
    planSurvey.AziErrorDipe = solution.AziErrorDipe || 0.0;
    planSurvey.AziErrorConve = solution.AziErrorGridConvergence || 0.0;
  } else {
    // For Plan surveys, use nominal values
    planSurvey.AziErrorBe = planSurvey.NomBt || 0.0;
    planSurvey.AziErrorDecle = planSurvey.NomDeclination || 0.0;
    planSurvey.AziErrorDipe = planSurvey.NomDip || 0.0;
    planSurvey.AziErrorConve = planSurvey.NomGrid || 0.0;
  }

  // Handle AziErrordDecle calculation
  if (solution.AziErrordDecle != null) {
    planSurvey.AziErrordDecle = solution.AziErrordDecle;
  } else {
    // Calculate total declination error if not directly available
    // This would need the GetTotalDeclinationError logic from AziErrorSettingViewModel
    planSurvey.AziErrordDecle = planSurvey.AziErrorDecle || 0.0;
  }
}

private getRun(planSurvey: PlanSurvey): Run | null {
  return planSurvey.Solution?.Run ?? null;
}

private getWell(planSurvey: PlanSurvey): Well | null {
  const run = this.getRun(planSurvey);
  return run?.Well ?? null;
}

private getWayPoints(planSurvey: PlanSurvey): Waypoint[] {
  // Use component-level WayPoints if available
  if (this.WayPoints && this.WayPoints.length) {
    return this.WayPoints;
  }

  // fallback to planSurvey
  const well = this.getWell(planSurvey);
  return well?.Waypoints ?? []; 
}


private getRelateWaypoint(planSurvey: PlanSurvey, waypointType: MxSWaypointTypeEnum): Waypoint | null {
  const waypoints = this.getWayPoints(planSurvey);
  if (!waypoints.length) return null;

  const depth = Number(planSurvey.Depth || 0);

  return waypoints.find(wp => {
    const startDepth = Number(wp.StartDepth || 0);
    const endDepth = Number(wp.EndDepth || 0);

    return startDepth <= depth &&
           endDepth > depth &&
           ('State' in wp ? wp.State !== MxSState.Deleted : true) &&
           wp.Type === waypointType;
  }) ?? null;
}


private getCalculationType(planSurvey: PlanSurvey): MxSCalculationType {
  // If Service is numeric, use it directly
  const serviceValue: number = Number(planSurvey.Solution?.Service ?? 0);

  const ifr1Flag = 2;
  const ifr2Flag = 4;

  if ((serviceValue & ifr2Flag) !== 0) {
    return MxSCalculationType.IIFR;
  } else if ((serviceValue & ifr1Flag) !== 0) {
    return MxSCalculationType.IFR;
  }
  
  return MxSCalculationType.MFM;
}


  public showAziErrorModal(): void {
    if (this.plansData.length === 0) {
      this.modal.error({
        nzTitle: 'Error',
        nzContent: 'No survey is selected.',
        nzOkText: 'OK'
      });
    } else if (this.plansData.length == 0) {
      this.modal.error({
        nzTitle: 'Error',
        nzContent: 'Nullable object must have a value.',
        nzOkText: 'OK'
      });
    } else {
      this._internalUserCommonService.addSurveysToWorkbench(this.selectedPlanData, 3, true);
    }
  }

  public getUserConfirmStatusforPlan(title: string, content: string, okText: string, cancelText: string,): Observable<boolean> {
    let confirmStatus: boolean = false;
    return this._modalService.confirm(
      {
        nzTitle: title,
        nzContent: content,
        nzOkText: okText,
        nzCancelText: cancelText,
        nzClassName: 'confirm-popup', nzWidth: '600px',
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

  ngAfterViewInit(): void {
    this.nzTableComponent?.cdkVirtualScrollViewport?.scrolledIndexChange
      .pipe(takeUntil(this.destroy$)).subscribe((data: number) => {
        this.userStateManager?.save();
      });

    // Check if this component is visible after view init (means tab is active on load)
    setTimeout(() => {
      const element = document.querySelector('app-plan') as HTMLElement;
      if (element && element.offsetParent !== null) {
        this.isActiveTab = true;
        // Process any deferred refresh that arrived before offsetParent check
        if (this.needsRefresh) {
          this.needsRefresh = false;
          this.getPlanSurveys();
          this.applyFilter(this.plansData);
        }
      }
    }, 100);
  }

  ngOnDestroy(): void {
    this.destroy$.next(true);
    this.destroy$.complete();
  }

  //RightMenu and onSelectRow refactor code// 
  public menuPosition = { x: 0, y: 0 };
  public selectedImportData: Array<any> = new Array<any>();
  public selectedPlanData: Array<any> = new Array<any>();
  public showMenu = false;
  public showImportMenu = false;

  // Drag selection
  private dragStartIdx: number = -1;

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent) {
    const targetElement = event.target as HTMLElement;
    this.isInsideTable = targetElement.closest('nz-table') !== null;
    if (!targetElement.closest('nz-table')) {
      this.hideAllMenu();
    }
    if (this.showMenu || this.showImportMenu) {
      this.hideAllMenu();
    }
  }

  onRightClick(event: MouseEvent, rowData: any, rowIndex: number, selectedVariable: string, tableData: any, menuName: string) {
    const targetElement = event.target as HTMLElement;
    if (targetElement.closest('nz-table')) {
      event.preventDefault();
      event.stopPropagation();
      if (this[selectedVariable] && this[selectedVariable].length <= 1 && rowData) {
        this.contextMenuService.selectRow(event, rowData, rowIndex, tableData);
        this[selectedVariable] = this.contextMenuService.getSelectedData();
      }
      this.contextMenuService.openMenu(event);
      if (menuName == 'showMenu') {
        this[menuName] = true;
        this.showImportMenu = false
      }
      else if (menuName == 'showImportMenu') {
        this[menuName] = true;
        this.showMenu = false
      }
      this.menuPosition = this.contextMenuService.menuPosition;
    }
  }

  hideAllMenu() {
    this.contextMenuService.closeMenu();
    this.showMenu = false;
    this.showImportMenu = false;
  }

  onSelectRow(event: MouseEvent, rowData: any, rowIndex: number, selectedVariable: string, tableData: any, menuName: string) {
    this[menuName] = false
    this.contextMenuService.selectRow(event, rowData, rowIndex, tableData);
    this[selectedVariable] = this.contextMenuService.getSelectedData();
    this.hideAllMenu()
  }

  clearSelection(selectedVariable: string): void {
    this[selectedVariable] = [];
  }

  isSelected(rowData: any, selectedVariable: string): boolean {
    return this[selectedVariable].includes(rowData);
  }

  //RightMenu  and onSelectRow refactor code// 

  isDeleteDisabled(): boolean {
    return this.plansData.length === 0 ||
    //  this._internalUserCommonService.selectedWellDataForInternalUser.LockedBy?.toLowerCase() !== this._commonService.userInfo?.email?.toLowerCase() ||
      this.selectedPlanData.length === 0;
  }

  isCopyDisabled(): boolean {
    return this.plansData.length === 0 || 
      this.selectedPlanData.length === 0;
  }


  getDecimalFormat(header: any): string {
    const currentWellUnitSystem = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem
    if (currentWellUnitSystem === 1) {
      return '1.3-3';
    }
    const minFractionDigits = 2;
    const maxFractionDigits = Math.max(header.FormatType || 2, minFractionDigits);
    return `1.${minFractionDigits}-${maxFractionDigits}`;
  }



  public isInsideTable: boolean = false;
  @HostListener('document:keydown', ['$event'])
  onKeyDown(event: KeyboardEvent): void {
    // Prevent Ctrl+A and Ctrl+C from working when typing in input fields or textareas
    const target = event.target as HTMLElement;
    const isInputField = target.tagName === 'INPUT' || target.tagName === 'TEXTAREA';
    
    // Handle Ctrl+A for selecting all rows
    if (this.isInsideTable && event.ctrlKey && (event.key === 'a' || event.key === 'A')) {
      if (!isInputField) {
        event.preventDefault();
        const hasSelected = this.selectedPlanData?.length > 0;
        const hasImportSelected = this.selectedImportData?.length > 0;
        if (hasSelected) {
          this.selectedPlanData = this.plansData;
        }
        else {
          this.selectedImportData = this.importSurveyDataArr;
        }
      }
    }
    
    // Handle Ctrl+C for copying selected rows
    if (event.ctrlKey && (event.key === 'c' || event.key === 'C')) {
      // Only copy if this tab is active
      if (!this.isActiveTab) {
        return;
      }
      
      // Don't copy if in input field or no selections
      if (!isInputField && this.selectedPlanData?.length > 0) {
        event.preventDefault();
        this.copyPlanData(true);
      }
    }
  }

formatValueNoCommas(value: any, header: any): string {
  if (value == null || value == undefined) return '';
  const numericValue = parseFloat(value);
  if (isNaN(numericValue)) return value.toString();

  const currentWellUnitSystem = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem;
  return this._unitsHandlingService.formatNumberNoCommas(numericValue, currentWellUnitSystem, header.FormatType, header.FriendlyName);
}
 getNestedValue(obj: any, path: string): any {
    return path.split('.').reduce((acc, key) => acc?.[key], obj);
  }

  getUnitLabel(header: any): string {
    if (!header.RequiresUnitConversion) {
      return header.UnitName;
    }

    // Define unit mappings for different measurement types
    const unitMappings: { [key: string]: { metric: string; english: string } } = {
      'Temperature': {
        metric: '°C',
        english: '°F'
      }
      // Add more unit mappings as needed for future columns
    };

    const isMetric = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem === 1;

    // Check if we have a specific mapping for this column
    const mapping = unitMappings[header.FriendlyName];
    if (mapping) {
      return isMetric ? mapping.metric : mapping.english;
    }

    // Fall back to the generic unit label for distance/length measurements
    return isMetric ? 'm' : 'ft'; // Default fallback for length measurements
  }

  // Drag selection methods
  onRowMouseDown(e: MouseEvent, row: any, idx: number, sv: string, td: any): void {
    // Ignore right-click (button 2) to allow context menu
    if (e.button === 2) return;
    
    // If Ctrl key is pressed, let onSelectRow handle the selection logic
    // Don't interfere with Ctrl+click functionality
    if (e.ctrlKey) return;
    
    const el = e.target as HTMLElement;
    if (['INPUT', 'SELECT', 'TEXTAREA', 'BUTTON', 'A'].includes(el.tagName) || 
        el.closest('.ant-select, .ant-input, .ant-btn, .custom-select, .underline, .editable-text')) return;
    e.preventDefault();
    this.dragStartIdx = idx;
    this[sv] = [];
    if (!this[sv].includes(row)) this[sv].push(row);
  }

  onRowMouseEnter(e: MouseEvent, row: any, idx: number, sv: string, td: any): void {
    if (this.dragStartIdx === -1) return;
    const start = Math.min(this.dragStartIdx, idx);
    const end = Math.max(this.dragStartIdx, idx);
    this[sv] = td.slice(start, end + 1);
  }

  @HostListener('document:mouseup')
  onDocumentMouseUp(): void { this.dragStartIdx = -1; }
}

