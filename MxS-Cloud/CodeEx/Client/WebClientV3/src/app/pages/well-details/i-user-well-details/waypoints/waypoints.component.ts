import { CommonModule } from '@angular/common';
import {
  AfterViewInit,
  ChangeDetectorRef,
  Component,
  ElementRef,
  HostListener,
  OnDestroy,
  ViewChild,
  signal,
} from '@angular/core';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzCollapseModule } from 'ng-zorro-antd/collapse';
import { NzDividerModule } from 'ng-zorro-antd/divider';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzMenuModule } from 'ng-zorro-antd/menu';
import { NzModalModule, NzModalService } from 'ng-zorro-antd/modal';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { NzPageHeaderModule } from 'ng-zorro-antd/page-header';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { NzResizableModule, NzResizeEvent } from 'ng-zorro-antd/resizable';
import { NzTableComponent, NzTableModule, NzTableQueryParams } from 'ng-zorro-antd/table';
import { NzTransferModule, TransferChange, TransferItem } from 'ng-zorro-antd/transfer';
import { MxSConstant } from 'src/app/constants/MxSConstant';
import { MxSNorthReference } from 'src/app/enums/MxSNorthReference';
import { MxSWaypointTypeEnum } from 'src/app/enums/MxSWaypointTypeEnum';
import { Waypoint } from 'src/app/models/Waypoint';
import { VariableValuePipe } from 'src/app/pipes/home-variable.pipe';
import { CommonService } from 'src/app/services/common.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { MagSettingJsonService } from 'src/app/services/mag-setting-json.service';
import { v4 as uuidv4 } from 'uuid';
import * as _ from 'lodash';
import { ContextMenuService } from 'src/app/services/content-menu.service';
import { GlobalClipboardService } from 'src/app/services/global-clipboard.service';
import { map, Observable, Subject, takeUntil } from 'rxjs';
import {
  IFR1WaypointMode,
  MFMWaypointMode,
  MxSIFR1WaypointMode,
  MxSMFMWaypointMode,
  MxSWaypointModeEnum,
} from 'src/app/enums/MxSWaypointModeEnum';
import { FormatHelper } from 'src/app/utilities/formatHelper';
import { BGSWaypointsSummary } from 'src/app/models/Waypoint/BGSWaypointsSummary';
import { BGSWaypoint } from 'src/app/models/Waypoint/BGSWaypoint';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { CommunicationService } from 'src/app/services/communication.service';
import { IfR1SettingsService } from 'src/app/services/ifr1-settings.service';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { BGSWaypointSelectedFile } from 'src/app/models/Waypoint/BGSWaypointSelectedFile';
import { WellValidationService } from 'src/app/services/well-validation-helper.service';
import { Well } from 'src/app/models/Well';
import { UnitFromatPipe } from 'src/app/pipes/unit-fromat.pipe';
import { UnitLabelPipe } from 'src/app/pipes/unit-label.pipe';
import { UnitsHandlingService } from 'src/app/services/units-handling.service';
import { MFMIFRValidatorService } from 'src/app/utilities/MFMIFRValidator.util';
import { CdkDragDrop, DragDropModule, moveItemInArray } from '@angular/cdk/drag-drop';
import { SolutionService } from 'src/app/services/solution-service';
import { UserStateService } from 'src/app/services/user-state.service';
import { initializeUserState } from 'src/app/core/user-state.mixin';
import { ColumnSettings, PageTableSettings } from 'src/app/models/user-state.model';
import { DraggableModalDirective } from 'src/app/directives/draggable-modal.directive';

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

@Component({
  selector: 'app-waypoints',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    NzCollapseModule,
    NzPageHeaderModule,
    NzTableModule,
    NzResizableModule,
    NzButtonModule,
    NzModalModule,
    FormsModule,
    NzDividerModule,
    NzFormModule,
    NzMenuModule,
    NzTransferModule,
    NzIconModule,
    NzInputModule,
    NzCheckboxModule,
    NzPopconfirmModule,
    VariableValuePipe,
    NzSelectModule,
    NzTabsModule,
    UnitFromatPipe,
    UnitLabelPipe,
    DragDropModule,
    DraggableModalDirective
  ],
  templateUrl: './waypoints.component.html',
  styleUrl: './waypoints.component.less',
})
export class WaypointsComponent implements AfterViewInit, OnDestroy {
  @ViewChild('virtualTable', { static: false }) nzTableComponent?: NzTableComponent<any>;
  private destroy$ = new Subject<boolean>();

  public showMenu = false;
  public IFRMenu = false;
  public ImportMenu = false;
  public currentWaypoint: Waypoint;
  public lastSelectedWaypointRow: number;
  public selectedWaypoints: Array<Waypoint> = new Array<Waypoint>();
  public selectedWaypointType: 'MFM' | 'IFR1' | null = null;
  public mfmSortName: string | null = 'StartDepth';
  public mfmSortValue: string | null = 'ascend';
  public ifr1SortName: string | null = 'StartDepth';
  public ifr1SortValue: string | null = 'ascend';
  public menuPosition = { x: 0, y: 0 };
  public isMFMColumnOptionVissible: boolean = false;
  public ShowSearch: boolean = false;
  public disabled: boolean = false;
  public isIFR1ColumnOptionVissible: boolean = false;
  public importButtonEnabled: boolean;
  public filename: string = '';
  public waypointModalVissible: boolean = false;
  public isImportColumnOptionVissible: boolean = false;
  public SelectedMagSettingData: any[] = [];
  public previouslySelFile: string;
  public sortName: string | null = null;
  public sortValue: string | null = null;
  public importedWaypoints: any[] = [];
  public importedWaypointsFromQueryBGS: any[] = [];
  public selectAll: boolean = true;
  public selectedUncheckedData: any[] = [];
  public isBGSWebQueryVisible: boolean = false;
  public ifrDataList: any[] = [];
  public ifrTextFileContent: any;
  public selectedbgsSummaryValues: BGSWaypointSelectedFile = new BGSWaypointSelectedFile();
  public ifrDistanceValue: string;
  public selectedDistanceOption: string = 'mile';
  public northReferenceEnum = MxSNorthReference;
  public importGridResultsHeaderArr: any[];
  public importWaypointHeadersArrTempArr: Array<any> = Array<any>();
  public importWaypointHeadersDefaultArr: Array<any> = Array<any>();
  public usersImportList: Array<any> = Array<any>();
  public usersImportTempList: Array<any> = Array<any>();
  public importGridHeaderMenu: boolean = false;
  public selectedWaypoint: any = [];
  public selectedWellData: Well = new Well();
  importheaderList: any;
  public showSearch: any;
  public importGridMenu = false;
  public isTransferChanged: boolean = false;
  public isMFMTransferListModified = signal<boolean>(true);
  public isIFR1TransferListModified = signal<boolean>(true);
  public selectedWaypointsMap: Map<string, any> = new Map();

  // Shift+Click range selection anchor index
  private lastSelectedWaypointIndex: number = -1;

  // Drag selection
  private dragStartIdx: number = -1;
  private dragPreservedSelection: any[] = []; // Preserved selection for Ctrl+Drag batch select
  private wasDragging = false; // Differentiates Ctrl+Click from Ctrl+Drag

  // Table resize properties
  private static readonly TABLE_OVERHEAD = 117; // page-header + collapse headers + margins
  public mfmTableHeight: number = Math.max(210, Math.floor((window.innerHeight - 360) / 2));
  public ifr1TableHeight: number = Math.max(210, Math.floor((window.innerHeight - 360) / 2));
  public maxTableHeight: number = window.innerHeight * 0.8; // 80% of viewport height
  private parentResizeObserver: ResizeObserver | null = null;
  private resizeDebounceTimer: any = null;

  // Table active state tracking for Ctrl+A
  public isMFMTableActive: boolean = false;
  public isIFR1TableActive: boolean = false;

  // User state management
  private userStateManager: any;

  public ifrDistanceOptionArr: any[] = [
    {
      label: 'mile',
      value: 'mile',
    },
    {
      label: 'kilometer',
      value: 'kilometer',
    },
  ];

  constructor(
    public _internalUserCommonService: InternalUserCommonService,
        private _unitsHandlingService: UnitsHandlingService,
    public _magSettingJsonService: MagSettingJsonService,
    private cdr: ChangeDetectorRef,
    private elementRef: ElementRef,
    public _commonService: CommonService,
    private _notification: NzNotificationService,
    private contextMenuService: ContextMenuService,
    private _modalService: NzModalService,
    private _communoicationService: CommunicationService,
    public _wellValidationService: WellValidationService,
    private _globalClipboardService: GlobalClipboardService,
    private _iMFMIFRService:MFMIFRValidatorService,
    private _ifr1SettingsService: IfR1SettingsService,
    private _solutionService: SolutionService,
    public _userStateService: UserStateService
  ) {
    // Let updateDataAfterWellChange handle the initial selection
    // to avoid conflicts between constructor and subscription logic
  }

  ngOnInit(): void {
    this.selectedWellData = this._internalUserCommonService.selectedWellDataForInternalUser;
    
    // Set initial selection for the last waypoint
    this.setInitialWaypointSelection();
    
    // Initialize user state management with MFM and IFR1 column settings
    this.userStateManager = initializeUserState<PageTableSettings>('waypoints', this, 
      () => ({
        scrollTop: this.nzTableComponent?.cdkVirtualScrollViewport?.measureScrollOffset('top') || 0,
        columns: [
          ...this._magSettingJsonService.MFMWaypointsarr.map((h: any) => ({
            name: `MFM_${h.FriendlyName}`,
            width: h.ColumnWidth,
            visible: h.Visible,
            order: this._magSettingJsonService.MFMWaypointsarr.indexOf(h)
          })),
          ...this._magSettingJsonService.IFR1Waypointarr.map((h: any) => ({
            name: `IFR1_${h.FriendlyName}`,
            width: h.ColumnWidth,
            visible: h.Visible,
            order: this._magSettingJsonService.IFR1Waypointarr.indexOf(h)
          }))
        ]
      }), 
      (settings) => {
        if (settings?.scrollTop !== undefined) {
          setTimeout(() => {
            this.nzTableComponent?.cdkVirtualScrollViewport?.scrollToOffset(settings.scrollTop || 0);
          }, 100);
        }
        
        // Restore column widths
        if (settings?.columns && settings.columns.length > 0) {
          settings.columns.forEach(col => {
            if (col.name.startsWith('MFM_')) {
              const friendlyName = col.name.replace('MFM_', '');
              const header = this._magSettingJsonService.MFMWaypointsarr.find(
                (h: any) => h.FriendlyName === friendlyName
              );
              if (header) {
                if (col.width) header.ColumnWidth = col.width;
                if (col.visible !== undefined) header.Visible = col.visible;
                if (col.order !== undefined) header.Order = col.order;
              }
            } else if (col.name.startsWith('IFR1_')) {
              const friendlyName = col.name.replace('IFR1_', '');
              const header = this._magSettingJsonService.IFR1Waypointarr.find(
                (h: any) => h.FriendlyName === friendlyName
              );
              if (header) {
                if (col.width) header.ColumnWidth = col.width;
                if (col.visible !== undefined) header.Visible = col.visible;
                if (col.order !== undefined) header.Order = col.order;
              }
            }
          });
          this._magSettingJsonService.mfmUserList = this._magSettingJsonService.MFMWaypointsarr.map(header => ({
            key: header['FriendlyName'],
            title: header['FriendlyName'],
            direction: header['Visible'] ? 'right' : 'left'
          }));
          this._magSettingJsonService.MFMWaypointsTemparr = _.cloneDeep(this._magSettingJsonService.MFMWaypointsarr);
          
          this._magSettingJsonService.IFR1UserList = this._magSettingJsonService.IFR1Waypointarr.map(header => ({
            key: header['FriendlyName'],
            title: header['FriendlyName'],
            direction: header['Visible'] ? 'right' : 'left'
          }));
          this._magSettingJsonService.IFR1WaypointTemparr = _.cloneDeep(this._magSettingJsonService.IFR1Waypointarr);
        }
      }
    );
    
    this.updateDataAfterWellChange();
    this.checkMFMTransferListModified();
    this.checkIFR1TransferListModified();
    this.setDistanceByUnit();
  }

  private setInitialWaypointSelection() {
    const currentWellId = this.selectedWellData?.Id;
    const waypoints = this.selectedWellData?.Waypoints?.filter(
      m => m.Type === MxSWaypointTypeEnum.MFM
    );
    
    this.selectLastWaypoint(waypoints, currentWellId);
  }

  private selectLastWaypoint(waypoints: any[], currentWellId: string) {
    if (waypoints?.length > 0) {
      const selected = waypoints[waypoints.length - 1]; // Select the last waypoint
      
      // Clear selection but set the type based on the waypoint being selected
      this.currentWaypoint = null;
      this.selectedWaypoints = [];
      // Set selectedWaypointType based on the waypoint type
      if (selected.Type === MxSWaypointTypeEnum.MFM) {
        this.selectedWaypointType = 'MFM';
      } else if (selected.Type === MxSWaypointTypeEnum.IFR1) {
        this.selectedWaypointType = 'IFR1';
      }
      
      this.selectedWaypointsMap.set(currentWellId, selected);
      this.currentWaypoint = selected;
      this.selectedWaypoints.push(this.currentWaypoint);
      this._internalUserCommonService.selectedWaypoint = selected;
      this._internalUserCommonService.selectedWaypointSubject?.next({
        selectedWaypoint: selected,
        selectedProperty: '',
      });
    }
  }
  
  setDistanceByUnit() {
    const currentWell = this._internalUserCommonService.selectedWellDataForInternalUser;
    if (currentWell) {
      if (currentWell.UnitSystem === 0) {
        this.selectedDistanceOption = 'mile'; 
      } else {
        this.selectedDistanceOption = 'kilometer';
      }
    }
  }
  
  /**
   * Check if well changed and reload settings if needed
   */
  private currentWellId: string | null = null;
  
  private checkWellChange(): void {
    const newWellId = this._internalUserCommonService.selectedWellDataForInternalUser?.Id;
    if (newWellId && this.currentWellId !== newWellId) {
      this.currentWellId = newWellId;
      if (this.userStateManager) {
        this.userStateManager.reload();
      }
    } else if (this.currentWellId === null) {
      // First load
      this.currentWellId = newWellId;
    }
  }
  
  updateDataAfterWellChange() {
    // Check for well change first
    this.checkWellChange();
    
    this._internalUserCommonService.isSurveyUpdated.pipe(takeUntil(this.destroy$)).subscribe(data => {
      this.selectedWellData = this._internalUserCommonService.selectedWellDataForInternalUser;
      const currentWellId = this.selectedWellData?.Id;
      this.setDistanceByUnit();
      const waypoints = this.selectedWellData?.Waypoints?.filter(
        m => m.Type === MxSWaypointTypeEnum.MFM
      );

      this.selectLastWaypoint(waypoints, currentWellId);
      
      if (waypoints?.length > 0) {
         this._internalUserCommonService.suppressIFRWPCompute = false;
        this.selectDefaultWaypoint();
      } else {
        // Clear stale waypoint selection for wells with no MFM waypoints
        this._internalUserCommonService.selectedWaypoint = null;
        this._internalUserCommonService.isWaypointUpdated.emit(true);
      }
    });
  }

  getMFMWaypoints() {
    this._wellValidationService.isWayPointOverlap(
      this._internalUserCommonService.selectedWellDataForInternalUser,
      MxSWaypointTypeEnum.MFM
    );

    const mfmWaypoints: any = (
      this._internalUserCommonService.selectedWellDataForInternalUser.Waypoints || []
    ).filter(m => m.Type === MxSWaypointTypeEnum.MFM);

    mfmWaypoints.sort((a, b) => a.StartDepth - b.StartDepth);

    return mfmWaypoints;
  }

  addMFMWaypoint() {
    this.addWaypoint(MxSWaypointTypeEnum.MFM);
  }

  copyMFMWaypoint() {
    this.updateWaypoint(this.copyWaypoint(this.selectedWaypoints[0], new Waypoint()));
  }

  deleteMFMWaypoint() {
    const isDisabled =
      this._internalUserCommonService.selectedWellDataForInternalUser?.LockedBy?.toLowerCase() !==
        this._commonService.userInfo?.email?.toLowerCase() || this.getMFMWaypoints().length === 0;

    if (isDisabled) {
      return;
    }
    this.getUserConfirmStatus(
      'Delete MFM Waypoint',
      'Yes',
      'No',
      'Are you sure you want to delete the Waypoint?'
    ).subscribe((confirmStatus: boolean) => {
      if (confirmStatus) {
        this.deleteWaypoint();
      }
    });
  }

  getIFR1Waypoints() {
    this._wellValidationService.isWayPointOverlap(
      this._internalUserCommonService.selectedWellDataForInternalUser,
      MxSWaypointTypeEnum.IFR1
    );

    const ifr1Waypoints: any =
      this._internalUserCommonService.selectedWellDataForInternalUser.Waypoints.filter(
        m => m.Type === MxSWaypointTypeEnum.IFR1
      ) ?? [];
    ifr1Waypoints.sort((a, b) => a.StartDepth - b.StartDepth);

    return ifr1Waypoints;
  }

  addIFR1Waypoint() {
    this.addWaypoint(MxSWaypointTypeEnum.IFR1);
  }

  copyIFR1Waypoint() {
    this.updateWaypoint(this.copyWaypoint(this.selectedWaypoints[0], new Waypoint()));
  }

  deleteIFR1Waypoint() {
    this.getUserConfirmStatus(
      'Delete IFR1 Waypoint',
      'Yes',
      'No',
      'Are you sure you want to delete the Waypoint?'
    ).subscribe((confirmStatus: boolean) => {
      if (confirmStatus) {
        this.deleteWaypoint();
      }
    });
  }

  pullGridConvergence() {
    if (this.selectedWaypoints) {
      for (let i = 0; i < this.selectedWaypoints.length; i++) {
        this.selectedWaypoints[i].GridConvergence =
          this._internalUserCommonService.selectedWellDataForInternalUser.GridConvergence;
        this.selectedWaypoints[i].Source = 'Pull from well';
        this.updateWaypoint(this.selectedWaypoints[i], true);
      }
      this._internalUserCommonService.isWaypointUpdated.emit(true);
    }
  }

  importWaypoint() {
    this.waypointModalVissible = true;
  }

  upload(event) {
    this.importButtonEnabled = true;

    if (event.target.value === '') {
      return false;
    }

    let validExtension = ['.dat', '.DAT'];
    let fileExtension = event.target.value;
    fileExtension = fileExtension.substring(fileExtension.lastIndexOf('.'));

    if (validExtension.indexOf(fileExtension) < 0) {
      this._notification.error('', 'Invalid File Type, Only ".dat" File is allowed.', {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 2000,
      });

      event.target.value = '';
      return false;
    }

    let file = event.target.files[0];
    this.filename = file.name;
    let reader = new FileReader();

    reader.onload = (e: any) => {
      try {
        let wayPointsFileContent = e.target.result;
        this.processDatFile(wayPointsFileContent);
        this.importedWaypoints.forEach(wp => (wp.selected = true));
        this.selectedUncheckedData = [];
        this.updateImportButtonState();
      } catch (error) {
        this._notification.error('', 'Error reading the .dat file.', {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });

        event.target.value = '';
      }
    };

    reader.readAsText(file);
  }

  importData() {
    const hasWaypoints = this.importedWaypoints?.length > 0;
    if (hasWaypoints) {
      const importedWaypoints = this.importedWaypoints.filter(
        waypoint => waypoint.selected && !this.selectedUncheckedData.includes(waypoint)
      );
      if (importedWaypoints.length > 0) {
        // Check if well unit system is metric - if so, we need to convert pasted values to English for database
        const isMetricWell = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem === 1;
        
        importedWaypoints.forEach(waypoint => {
          // CRITICAL: If well is metric and data was pasted (_isImportedData flag)
          // Convert the pasted metric values to English (feet) for database storage
          // Database always stores in feet, regardless of well unit system
          if (isMetricWell && waypoint._isImportedData) {
            // Convert depth values from metric to feet for database storage using UnitsHandlingService
            if (waypoint.StartDepth !== null && waypoint.StartDepth !== undefined) {
              this._unitsHandlingService.getVariableInfo(waypoint.StartDepth, 'StartDepth', 'Metric', 'English')
                .subscribe(converted => {
                  if (converted !== null) waypoint.StartDepth = converted;
                });
            }
            if (waypoint.EndDepth !== null && waypoint.EndDepth !== undefined && waypoint.EndDepth !== MxSConstant.MaximumDepth) {
              this._unitsHandlingService.getVariableInfo(waypoint.EndDepth, 'EndDepth', 'Metric', 'English')
                .subscribe(converted => {
                  if (converted !== null) waypoint.EndDepth = converted;
                });
            }
            if (waypoint.VerticalDepth !== null && waypoint.VerticalDepth !== undefined) {
              this._unitsHandlingService.getVariableInfo(waypoint.VerticalDepth, 'VerticalDepth', 'Metric', 'English')
                .subscribe(converted => {
                  if (converted !== null) waypoint.VerticalDepth = converted;
                });
            }
          }
          
          waypoint.Source = 'Imported';
          waypoint.Type = MxSWaypointTypeEnum.IFR1;
          waypoint.MagneticDipAngle = 0;
          waypoint.MagneticFieldStrength = 0;
          waypoint.MagneticDeclination = 0;
          waypoint.HyperCube = null;
          waypoint.IFR1WaypointMode = MxSIFR1WaypointMode.WayPoint;
          waypoint.WaypointMode = MxSMFMWaypointMode.Waypoint;
          // Only set GridConvergence if not already present (clipboard paste sets it from column 8)
          // For .dat file imports, GridConvergence is not in the parsed data — original code used 0
          if (waypoint.GridConvergence === undefined || waypoint.GridConvergence === null) {
            waypoint.GridConvergence = 0;
          }
          waypoint.IsGeographicLocationInDecimal = false;
          waypoint.IsForceMagDate = false;
          waypoint.IFRTotalCorrection = 0;
          waypoint.Dip = 0;
          waypoint.Deleted = false;
          waypoint.Btotal = 0;
          waypoint.BGGMTotalCorrection = 0;
          waypoint.TotalCorrection = 0;
          waypoint.ShowEnd = false;
          waypoint.WellId = this._internalUserCommonService.selectedWellDataForInternalUser.Id;
          waypoint.CreatedTime = new Date();
          waypoint.LastEditedTime = new Date();
          waypoint.LastEditedBy = this._commonService.userInfo.email;
          waypoint.CreatedBy = this._commonService.userInfo.email;
          (waypoint.IsStartDepthValid = false), (waypoint.IsEndDepthValid = false);
          
          // Ensure imported waypoint has a magnetic model - if not set, use default
          if (!waypoint.MagneticModel || waypoint.MagneticModel.trim() === '') {
            try {
              const defaultModel = this._solutionService.getMaxBGGMMagneticModel();
              if (defaultModel) {
                waypoint.MagneticModel = defaultModel;
              }
            } catch (error) {
            }
          }
          
          // Remove the _isImportedData flag after conversion - it's no longer needed
          // The data is now in the correct format (English/feet) for the database
          delete waypoint._isImportedData;
          
          // waypoint.Id = this.generateUniqueId();
          //   this.updateWaypoint(waypoint, true);
        });
        this._internalUserCommonService.wellModifiedStatus(
          this._internalUserCommonService.selectedWellDataForInternalUser.Id,
          true
        );
        this._notification.success('', 'Waypoints imported successfully.', {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
        this._internalUserCommonService.selectedWellDataForInternalUser.Waypoints = [
          ...(this._internalUserCommonService.selectedWellDataForInternalUser.Waypoints || []),
          ...importedWaypoints,
        ];
        this.importedWaypoints = [];
        this.filename = '';
        this.waypointModalVissible = false;
      } else {
        this._notification.warning('', 'No selected waypoints available for import.', {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
      }
    } else {
      this._notification.warning('', 'No data available for import.', {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 2000,
      });
    }
  }

  // copyImportedWaypoint() {
  //   if (navigator.clipboard && Array.isArray(this.SelectedMagSettingData) && this.SelectedMagSettingData.length > 0) {
  //     const clipboardText = JSON.stringify(this.SelectedMagSettingData).replace(/[\u0000-\u001F\u007F]/g, "");
  //     let excelText = '';
  //       for (let i = 0; i < this.SelectedMagSettingData.length; i++) {
  //           const magSetting = this.SelectedMagSettingData[i];
  //           const valuesArray = Object.values(magSetting).map(value => {
  //               if (value === null || value === undefined) return "null";
  //               if (value === "") return '""';
  //               return value;
  //           });
  //           excelText += valuesArray.join('\t') + '\n';
  //       }

  //     navigator.clipboard.writeText(excelText)
  //       .then(() => {
  //         this._notification.success('', 'Waypoints are copied to clipboard', {
  //           nzClass: 'notification-class',
  //           nzPlacement: 'topRight',
  //           nzDuration: 2000,
  //         });
  //       })
  //       .catch((err) => {
  //         this._notification.error('', 'Failed to copy to clipboard', {
  //           nzClass: 'notification-class',
  //           nzPlacement: 'topRight',
  //           nzDuration: 2000,
  //         });
  //       });
  //   } else {
  //     this._notification.error('', 'Clipboard API not supported', {
  //       nzClass: 'notification-class',
  //       nzPlacement: 'topRight',
  //       nzDuration: 2000,
  //     });
  //   }
  // }

  copyImportedWaypoint() {
    if (
      navigator.clipboard &&
      Array.isArray(this.SelectedMagSettingData) &&
      this.SelectedMagSettingData.length > 0
    ) {
      let tsvText = '';
      this.SelectedMagSettingData.forEach(magSetting => {
        const fields = [
          'Name',
          'MagneticModel',
          'CalculatedDate',
          'StartDepth',
          'EndDepth',
          'Latitude',
          'Longitude',
          'VerticalDepth',
          'GridConvergence',
          'BGGMDeclination',
          'CADecOffset',
          'IFRDeclination',
          'BGGMDip',
          'CADipOffset',
          'IFRDip',
          'BGGMBTotal',
          'CABtOffset',
          'IFRBTotal',
          'RefDip',
          'RefDeclination',
          'RefBTotal',
        ];
        const values = fields.map(f => {
          let val = magSetting[f];
          if (val === null || val === undefined) return 'null';
          if (val === '') return '""';
          return val;
        });
        tsvText += values.join('\t') + '\n';
      });
      navigator.clipboard
        .writeText(tsvText)
        .then(() => {
          this._notification.success('', 'Waypoints copied to clipboard', { nzDuration: 2000 });
        })
        .catch(() => {
          this._notification.error('', 'Failed to copy to clipboard', { nzDuration: 2000 });
        });
    } else {
      this._notification.error('', 'Clipboard API not supported', { nzDuration: 2000 });
    }
  }

  onPaste(event: ClipboardEvent): void {
    // Only prevent default if we're actually going to handle the paste
    const clipboardData = event.clipboardData;
    const pastedText = clipboardData?.getData('text');
    if (!pastedText) {
      // Don't show error or prevent default - let normal paste work
      return;
    }

    const parsedData = this.parseClipboardData(pastedText);
    if (parsedData === null) {
      // Validation errors already shown by parseClipboardData
      event.preventDefault();
      return;
    }
    if (parsedData && parsedData.length > 0) {
      // Only now prevent default since we're handling the paste
      event.preventDefault();
      
      parsedData.forEach(waypoint => (waypoint.selected = true));

      this.importedWaypoints = [...(this.importedWaypoints || []), ...parsedData];
      this.importButtonEnabled = true;

      this._notification.success('', 'Waypoints pasted successfully', {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 2000,
      });
    } else {
      // Data doesn't look like waypoint data - let normal paste work
    }
  }

  @HostListener('document:paste', ['$event'])
  handlePasteEvent(event: ClipboardEvent) {
    // Only handle paste if:
    // 1. Waypoint modal is open
    // 2. Not in an input field 
    // 3. The paste contains potential waypoint data (TSV format with multiple columns)
    
    if (!this.waypointModalVissible) {
      // Modal not open - let normal paste work everywhere
      return;
    }
    
    if (this._globalClipboardService.isActiveElementInputField()) {
      // In an input field - let normal paste work
      return;
    }
    
    // Check if clipboard contains potential waypoint data before interfering
    const clipboardData = event.clipboardData;
    const pastedText = clipboardData?.getData('text');
    
    if (!pastedText || !this.looksLikeWaypointData(pastedText)) {
      // Doesn't look like waypoint data - let normal paste work
      return;
    }
    
    // Only now handle as waypoint paste
    this._globalClipboardService.logPasteAttempt('Waypoints Component');
    this.onPaste(event);
  }

  // Quick check to see if pasted data looks like waypoint data
  private looksLikeWaypointData(text: string): boolean {
    if (!text || text.trim() === '') {
      return false;
    }
    
    // Check for JSON array (starts with [ and contains waypoint-like properties)
    if (text.trim().startsWith('[')) {
      return text.includes('MagneticModel') || text.includes('StartDepth') || text.includes('Latitude');
    }
    
    // Check for TSV data (multiple tabs and likely numeric values)
    const lines = text.trim().split('\n');
    if (lines.length === 0) {
      return false;
    }
    
    // Look for lines with multiple tab-separated values (likely waypoint data)
    for (const line of lines.slice(0, 3)) { // Check first 3 lines
      const columns = line.split('\t');
      if (columns.length >= 10) { // Waypoints have many columns
        // Check if it contains some numbers (waypoint data has coordinates, depths, etc.)
        const hasNumbers = columns.some(col => !isNaN(parseFloat(col)) && isFinite(parseFloat(col)));
        if (hasNumbers) {
          return true;
        }
      }
    }
    
    return false;
  }

  pasteImportedWaypoint() {
    navigator.clipboard.readText().then(
      clipboardText => {
        // Check if clipboard is empty or only whitespace
        if (!clipboardText || clipboardText.trim() === '') {
          this._notification.warning('', 'Clipboard is empty', {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 2000,
          });
          return;
        }
        
        const parsedData = this.parseClipboardData(clipboardText);
        if (parsedData === null) {
          // Validation errors already shown by parseClipboardData
          return;
        }
        if (parsedData && parsedData.length > 0) {
          parsedData.forEach(waypoint => (waypoint.selected = true));
          this.importedWaypoints = [...(this.importedWaypoints || []), ...parsedData];
          this.importButtonEnabled = true;
          this._notification.success('', 'Waypoints pasted from clipboard', {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 2000,
          });
        } else {
          this.showErrorMessage(); // Default error for unrecognized data
        }
      },
      err => {
        this._notification.error('', 'No valid data to paste from clipboard', {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
      }
    );
  }

  // Consolidated error message method - handles both single and multiple errors
  public showErrorMessage(errors?: string | string[]) {
    let title = 'MaxSurvey';
    let content = 'Row: 1 Message: Do not have valid value.'; // Default fallback
    
    if (errors) {
      if (Array.isArray(errors)) {
        title = 'MaxSurvey - Validation Errors';
        content = errors.join('<br/>');
      } else {
        content = errors;
      }
    }
    
    this._modalService.error({
      nzTitle: title,
      nzContent: content,
      nzOkText: 'OK',
      nzClassName: 'custom-modal-class',
    });
  }

  parseClipboardData(data: string): any[] {
    const errors: string[] = [];
    let parsedWaypoints: any[] = [];

    // Check for empty data upfront
    if (!data || data.trim() === '') {
      return []; // Return empty array for empty data
    }

    try {
      const jsonData = JSON.parse(data);
      if (Array.isArray(jsonData)) {
        let jsonWaypoints = jsonData.map((waypoint, index) => ({
          // SerialNumber: index + 1,
          Id: uuidv4(),
          ...waypoint,
          _isImportedData: true, // Flag to prevent unit conversion - user knows the units
        }));

        // Handle REF waypoint for JSON data too
        const refWaypoint = jsonWaypoints.find(waypoint => waypoint.Name?.toUpperCase().trim() === "REF");
        if (refWaypoint) {
          // Remove REF waypoint from the main list
          jsonWaypoints = jsonWaypoints.filter(waypoint => waypoint.Name?.toUpperCase().trim() !== "REF");
          
          // Use existing method to update waypoints with REF values
          const tempSelectedWaypoints = this.selectedWaypoints;
          this.selectedWaypoints = jsonWaypoints;
          this.updateWaypointRefValues(refWaypoint);
          this.selectedWaypoints = tempSelectedWaypoints;
        }
        
        return jsonWaypoints;
      }
    } catch (error) {
    }

    // Parse TSV data with WPF-equivalent validations
    const waypointsFromExcel = this.getWaypointsFromExcel(data, errors);
    if (errors.length > 0) {
      this.showErrorMessage(errors);
      return null; // Return null to indicate validation failed
    }
    
    return waypointsFromExcel || [];
  }

  // Equivalent to WPF GetWaypointsFromExcel method
  private getWaypointsFromExcel(content: string, errors: string[]): any[] {
    if (!content || content.trim() === '') {
      // Return empty array instead of throwing error
      // Error will be handled by caller if needed
      return [];
    }

    let wayPoints: any[] = [];
    const rows = content.trim().split('\n');
    
    for (let rowNumber = 0; rowNumber < rows.length; rowNumber++) {
      const line = rows[rowNumber];
      const displayRowNumber = rowNumber + 1;
      
      // Skip empty lines
      if (!line || line.trim() === '') {
        continue;
      }
      
      // Check if row contains at least one number (equivalent to ContainNumber)
      if (!this.containNumber(line)) {
        errors.push(`Row: ${displayRowNumber} Message: Do not have valid value.`);
        continue;
      }
      
      const columns = line.split('\t');
      
      // Validate column count (exactly 18 columns expected)
      if (columns.length !== 18) {
        errors.push(`Row: ${displayRowNumber} Message: Values are not enough. Expected 18 columns, got ${columns.length}.`);
        continue;
      }
      
      try {
        const waypoint = this.parseStringToWaypoint(columns);
        waypoint.Id = uuidv4();
        waypoint._isImportedData = true; // Flag to prevent unit conversion - user knows the units
        wayPoints.push(waypoint);
      } catch (error) {
        errors.push(`Row: ${displayRowNumber} Message: ${error.message}`);
        continue;
      }
    }
    
    // Handle REF waypoint
    const refWaypoint = wayPoints.find(waypoint => waypoint.Name?.toUpperCase().trim() === "REF");
    if (refWaypoint) {
      wayPoints = wayPoints.filter(waypoint => waypoint.Name?.toUpperCase().trim() !== "REF");
      
      const tempSelectedWaypoints = this.selectedWaypoints;
      this.selectedWaypoints = wayPoints;
      this.updateWaypointRefValues(refWaypoint);
      this.selectedWaypoints = tempSelectedWaypoints;
    }
    
    return wayPoints;
  }

  // Equivalent to WPF ParserStringToWaypoint method
  private parseStringToWaypoint(columns: string[]): any {
    const waypoint: any = {
      Name: columns[0] || '',
      _isImportedData: true, // Flag to preserve original values - NO CONVERSION
    };

    // MagneticModel validation (equivalent to MFM null check)
    if (!columns[1] || columns[1].trim() === '') {
      throw new Error('Value: MFM is null.');
    }
    waypoint.MagneticModel = columns[1];

    // Date validation
    if (!columns[2] || !this.tryParseDate(columns[2])) {
      throw new Error('Value: Date is invalid.');
    }
    waypoint.CalculatedDate = this.formatDateToDDMMMYY(columns[2]);

    // StartDepth (From) - Store as-is, NO CONVERSION
    // User knows the unit of data they're pasting
    const startDepth = this.tryParseDouble(columns[3]);
    if (startDepth === null) {
      throw new Error('Value: From is invalid.');
    }
    waypoint.StartDepth = startDepth; // No conversion - store raw value

    // EndDepth (To) - Store as-is, NO CONVERSION
    const endDepth = this.tryParseDouble(columns[4]);
    if (endDepth === null) {
      throw new Error('Value: To is invalid.');
    }
    waypoint.EndDepth = endDepth; // No conversion - store raw value

    // Latitude validation
    const latitude = this.tryParseDouble(columns[5]);
    if (latitude === null) {
      throw new Error('Value: Latitude is invalid.');
    }
    waypoint.Latitude = latitude;

    // Longitude validation
    const longitude = this.tryParseDouble(columns[6]);
    if (longitude === null) {
      throw new Error('Value: Longitude is invalid.');
    }
    waypoint.Longitude = longitude;

    // Elevation (VerticalDepth) - Store as-is, NO CONVERSION
    const elevation = this.tryParseDouble(columns[7]);
    if (elevation === null) {
      throw new Error('Value: Elev is invalid.');
    }
    waypoint.VerticalDepth = elevation; // No conversion - store raw value

    // Grid Convergence validation
    const gridConvergence = this.tryParseDouble(columns[8]);
    if (gridConvergence === null) {
      throw new Error('Value: Grid Conv is invalid.');
    }
    waypoint.GridConvergence = gridConvergence;

    // BGGM Declination (MFM Dec) validation
    const bggmDeclination = this.tryParseDouble(columns[9]);
    if (bggmDeclination === null) {
      throw new Error('Value: MFM Dec is invalid.');
    }
    waypoint.BGGMDeclination = bggmDeclination;

    // Crust Declination validation
    const crustDeclination = this.tryParseDouble(columns[10]);
    if (crustDeclination === null) {
      throw new Error('Value: Crust Dec is invalid.');
    }
    waypoint.CADecOffset = crustDeclination;

    // IFR Declination validation
    const ifrDeclination = this.tryParseDouble(columns[11]);
    if (ifrDeclination === null) {
      throw new Error('Value: IFR1 Dec is invalid.');
    }
    waypoint.IFRDeclination = ifrDeclination;

    // BGGM Dip (MFM Dip) validation
    const bggmDip = this.tryParseDouble(columns[12]);
    if (bggmDip === null) {
      throw new Error('Value: MFM Dip is invalid.');
    }
    waypoint.BGGMDip = bggmDip;

    // Crust Dip validation
    const crustDip = this.tryParseDouble(columns[13]);
    if (crustDip === null) {
      throw new Error('Value: Crust Dip is invalid.');
    }
    waypoint.CADipOffset = crustDip;

    // IFR Dip validation
    const ifrDip = this.tryParseDouble(columns[14]);
    if (ifrDip === null) {
      throw new Error('Value: IFR1 Dip is invalid.');
    }
    waypoint.IFRDip = ifrDip;

    // BGGM Field (MFM Field) validation
    const bggmField = this.tryParseDouble(columns[15]);
    if (bggmField === null) {
      throw new Error('Value: MFM Field is invalid.');
    }
    waypoint.BGGMBTotal = bggmField;

    // Crust Field validation
    const crustField = this.tryParseDouble(columns[16]);
    if (crustField === null) {
      throw new Error('Value: Crust Field is invalid.');
    }
    waypoint.CABtOffset = crustField;

    // IFR Field validation
    const ifrField = this.tryParseDouble(columns[17]);
    if (ifrField === null) {
      throw new Error('Value: IFR1 Field is invalid.');
    }
    waypoint.IFRBTotal = ifrField;

    return waypoint;
  }

  // Equivalent to WPF ContainNumber method
  private containNumber(input: string): boolean {
    for (let i = 0; i < input.length; i++) {
      if (!isNaN(parseInt(input.charAt(i)))) {
        return true;
      }
    }
    return false;
  }

  // Helper method for safe double parsing
  private tryParseDouble(value: string): number | null {
    if (!value || value.trim() === '') {
      return null;
    }
    const parsed = parseFloat(value.trim());
    return isNaN(parsed) ? null : parsed;
  }

  // Helper method for date parsing
  private tryParseDate(dateStr: string): boolean {
    if (!dateStr || dateStr.trim() === '') {
      return false;
    }
    const date = new Date(dateStr.trim());
    return !isNaN(date.getTime());
  }

  validateWaypoint(waypoint: any, rowIndex: number): string | null {
    const errors: string[] = [];
    if (!waypoint.IFRDeclination || isNaN(waypoint.IFRDeclination)) {
      errors.push(`Row: ${rowIndex} Message: Value: IFR1 Field is invalid.`);
    }

    if (!waypoint.CalculatedDate || !this.isValidDate(waypoint.CalculatedDate)) {
      errors.push(`Row: ${rowIndex} Message: Value: Date is invalid.`);
    }
    return errors.length > 0 ? errors.join('\n') : null;
  }

  isValidDate(dateStr: string): boolean {
    return /^\d{2}-[a-zA-Z]{3}-\d{2}$/.test(dateStr); // Format: "20-Apr-14"
  }

  generateUniqueId(): string {
    return uuidv4();
  }

  private updateWaypointRefValues(refWaypoint: Waypoint): void {
    if (refWaypoint != null && this.selectedWaypoints?.length > 0) {
      this.selectedWaypoints.forEach(selectedWaypoint => {
        selectedWaypoint.RefBTotal = refWaypoint.IFRBTotal;
        selectedWaypoint.RefDip = refWaypoint.IFRDip;
        selectedWaypoint.RefDeclination = refWaypoint.IFRDeclination;
      });
    }
  }

  isSelected(rowData): boolean {
    if (this.selectedWaypoints && this.selectedWaypoints?.length > 0) {
      return this.selectedWaypoints?.findIndex(w => w?.Id == rowData.Id) != -1;
    }

    return this.currentWaypoint == rowData;
  }

  onWaypointSelectRow(rowData: any, waypointType: 'MFM' | 'IFR1', event?: MouseEvent): void {
    // If Ctrl, Shift, or drag just occurred, skip this function as onSelectRow handles it
    if (event && (event.ctrlKey || event.shiftKey)) {
      return;
    }
    if (this.wasDragging) {
      return;
    }
    
    // Set the selected waypoint type FIRST for proper delete button behavior
    this.selectedWaypointType = waypointType;
    
    // Clear selection but preserve the type we just set
    this.currentWaypoint = null;
    this.selectedWaypoints = [];
    
    // Set new selection
    this.currentWaypoint = rowData;
    this.selectedWaypoints.push(this.currentWaypoint);
    const wellId = this.selectedWellData?.Id;
    this.selectedWaypointsMap.set(wellId, rowData);
    this._internalUserCommonService.selectedWaypoint = this.currentWaypoint;
    this._internalUserCommonService.selectedWaypointSubject?.next({
      selectedWaypoint: this.currentWaypoint,
      selectedProperty: '',
    });
    this._internalUserCommonService.suppressIFRWPCompute = false;
    this.selectDefaultWaypoint();
  }

  onSelectRow(
    event: MouseEvent,
    rowData: any,
    rowIndex: number,
    selectedVariable: string,
    tableData: any,
    menuName?: string
  ) {
    this[menuName] = false;
    
    // Shift+Click range selection
    if (event.shiftKey && selectedVariable === 'selectedWaypoints') {
      if (this.lastSelectedWaypointIndex !== -1) {
        const start = Math.min(this.lastSelectedWaypointIndex, rowIndex);
        const end = Math.max(this.lastSelectedWaypointIndex, rowIndex);
        this.selectedWaypoints = tableData.slice(start, end + 1);
        // Set waypoint type based on the table being selected
        if (this.selectedWaypoints.length > 0) {
          const firstSelected = this.selectedWaypoints[0];
          this.selectedWaypointType = firstSelected.Type === MxSWaypointTypeEnum.MFM ? 'MFM' : 'IFR1';
        }
      } else {
        // No anchor yet, treat as normal click
        this.selectedWaypoints = [rowData];
        this.lastSelectedWaypointIndex = rowIndex;
        if (selectedVariable === 'selectedWaypoints') {
          this.selectedWaypointType = rowData.Type === MxSWaypointTypeEnum.MFM ? 'MFM' : 'IFR1';
        }
      }
      this.cdr.detectChanges();
      this.hideAllMenu();
      return;
    }

    // Check if Ctrl key is pressed for toggle selection
    if (event.ctrlKey) {
      // If a Ctrl+Drag just occurred, skip toggle — drag already handled selection
      if (this.wasDragging) {
        this.wasDragging = false;
        this.hideAllMenu();
        return;
      }
      // Toggle selection: add if not selected, remove if already selected
      const index = this[selectedVariable].findIndex(item => item.Id === rowData.Id);
      if (index > -1) {
        // Already selected, remove it
        this[selectedVariable].splice(index, 1);
        
        // Update selectedWaypointType if we deselected the current type
        if (selectedVariable === 'selectedWaypoints') {
          // If we still have selections, set type based on remaining items
          if (this.selectedWaypoints.length > 0) {
            const firstSelected = this.selectedWaypoints[0];
            this.selectedWaypointType = firstSelected.Type === MxSWaypointTypeEnum.MFM ? 'MFM' : 'IFR1';
          } else {
            // No selections left, clear the type
            this.selectedWaypointType = null;
          }
        }
      } else {
        // Not selected, add it
        this[selectedVariable].push(rowData);
        
        // Update selectedWaypointType based on the added waypoint
        if (selectedVariable === 'selectedWaypoints') {
          this.selectedWaypointType = rowData.Type === MxSWaypointTypeEnum.MFM ? 'MFM' : 'IFR1';
        }
      }
      // Update anchor for subsequent Shift+Click
      this.lastSelectedWaypointIndex = rowIndex;
      this.cdr.detectChanges();
    } else {
      // Normal click (no modifier) — update anchor index
      this.lastSelectedWaypointIndex = rowIndex;
    }

    this.hideAllMenu();
  }

  onRightClick(
    event: MouseEvent,
    rowData: any,
    rowIndex: number,
    selectedVariable: string,
    tableData: any,
    menuName: string
  ) {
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
        this.IFRMenu = false;
        this.ImportMenu = false;
        this.importGridMenu = false;
      } else if (menuName == 'IFRMenu') {
        this[menuName] = true;
        this.showMenu = false;
        this.ImportMenu = false;
        this.importGridMenu = false;
      } else if (menuName == 'ImportMenu') {
        this[menuName] = true;
        this.showMenu = false;
        this.IFRMenu = false;
        this.importGridMenu = false;
      } else if (menuName == 'importGridMenu') {
        this[menuName] = true;
        this.showMenu = false;
        this.IFRMenu = false;
        this.ImportMenu = false;
      }
      this.menuPosition = this.contextMenuService.menuPosition;
    }
  }

  hideAllMenu() {
    this.contextMenuService.closeMenu();
    this.showMenu = false;
    this.IFRMenu = false;
    this.ImportMenu = false;
    this.importGridMenu = false;
  }

  onSettingsColumns() {
    this.isMFMColumnOptionVissible = true;
    const rightItems = this._magSettingJsonService.MFMWaypointsarr
      .filter(h => h['Visible'] && h['Variable'] !== 'SerialNumber')
      .map(h => ({ key: h['FriendlyName'], title: h['FriendlyName'], direction: 'right' as const }));
    const leftItems = this._magSettingJsonService.MFMWaypointsarr
      .filter(h => !h['Visible'] && h['Variable'] !== 'SerialNumber')
      .map(h => ({ key: h['FriendlyName'], title: h['FriendlyName'], direction: 'left' as const }))
      .sort((a, b) => a.title.localeCompare(b.title));
    this._magSettingJsonService.mfmUserList = [...leftItems, ...rightItems];
    this._magSettingJsonService.MFMWaypointsTemparr = _.cloneDeep(this._magSettingJsonService.MFMWaypointsarr);
  }

  filterOption = (inputValue: string, item: any) => {
    return item.title.toLowerCase().indexOf(inputValue.toLowerCase()) > -1;
  };

  onMFMColumnOptionCancel() {
    this._magSettingJsonService.MFMWaypointsTemparr = _.cloneDeep(this._magSettingJsonService.MFMWaypointsarr);
    const rightItems = this._magSettingJsonService.MFMWaypointsarr
      .filter(h => h['Visible'] && h['Variable'] !== 'SerialNumber')
      .map(h => ({ key: h['FriendlyName'], title: h['FriendlyName'], direction: 'right' as const }));
    const leftItems = this._magSettingJsonService.MFMWaypointsarr
      .filter(h => !h['Visible'] && h['Variable'] !== 'SerialNumber')
      .map(h => ({ key: h['FriendlyName'], title: h['FriendlyName'], direction: 'left' as const }))
      .sort((a, b) => a.title.localeCompare(b.title));
    this._magSettingJsonService.mfmUserList = [...leftItems, ...rightItems];
    this.showSearch = false;
    this.isMFMColumnOptionVissible = false;
    this.checkMFMTransferListModified();
  }

  defaultMFMColumnOptions() {
    this.getUserConfirmStatus(
      'Reset To Default Column',
      'Yes',
      'No',
      'Are you sure you want to reset to ‘Default’ columns?'
    ).subscribe((confirmStatus: boolean) => {
      if (confirmStatus) {
        this._magSettingJsonService.MFMWaypointsTemparr = _.cloneDeep(this._magSettingJsonService.mfmDefaultArray);
        const allHeaders = this._magSettingJsonService.mfmDefaultArray
          .filter(header => header['Variable'] !== 'SerialNumber')
          .map(header => ({
            key: header['FriendlyName'],
            title: header['FriendlyName'],
            direction: (header['Visible'] ? 'right' : 'left') as 'right' | 'left'
          }));
        const rightItems = allHeaders.filter(h => h.direction === 'right');
        const leftItems = allHeaders.filter(h => h.direction === 'left');
        leftItems.sort((a, b) => a.title.localeCompare(b.title));
        this._magSettingJsonService.mfmUserList = [...leftItems, ...rightItems];
        this.checkMFMTransferListModified();
      }
    });
  }

  onSubmitMFMColumOptions() {
    const rightItems = this._magSettingJsonService.mfmUserList.filter((x: any) => x['direction'] === 'right');
    if (rightItems.length === 0) {
      this._modalService.confirm({
        nzTitle: 'MaxSurvey',
        nzContent: 'Choose at least one column.',
        nzOkText: 'OK',
        nzCancelText: null,
        nzIconType: 'exclamation-circle'
      });
      return;
    }
    const leftItems = this._magSettingJsonService.mfmUserList.filter((x: any) => x['direction'] !== 'right');
    const orderedList = [...rightItems, ...leftItems];
    const slNoHeader = this._magSettingJsonService.MFMWaypointsarr.find(x => x['Variable'] === 'SerialNumber');
    const newArr: any[] = slNoHeader ? [slNoHeader] : [];
    orderedList.forEach((item: any, idx: number) => {
      const h = this._magSettingJsonService.MFMWaypointsarr.find(x => x['FriendlyName'] === item['key']);
      if (h) {
        h['Visible'] = item['direction'] === 'right';
        h['Order'] = idx + 1;
        newArr.push(h);
      }
    });
    this._magSettingJsonService.MFMWaypointsarr = newArr;
    this._magSettingJsonService.MFMWaypointsTemparr = _.cloneDeep(this._magSettingJsonService.MFMWaypointsarr);
    const finalRight = this._magSettingJsonService.mfmUserList.filter((x: any) => x['direction'] === 'right');
    const finalLeft = this._magSettingJsonService.mfmUserList.filter((x: any) => x['direction'] !== 'right').sort((a: any, b: any) => a['title'].localeCompare(b['title']));
    this._magSettingJsonService.mfmUserList = [...finalLeft, ...finalRight];
    this.showSearch = false;
    this.isMFMColumnOptionVissible = false;
    localStorage.setItem(
      'MFMWaypointsarr',
      JSON.stringify(this._magSettingJsonService.MFMWaypointsarr)
    );
    this.userStateManager?.save();
  }

  changeMFM(transferredList: TransferChange): void {
    const movedKeys = transferredList.list.map((x: any) => x['key'] as string);
    const prevRightKeys = this._magSettingJsonService.mfmUserList
      .filter((x: any) => x['direction'] === 'right' && !movedKeys.includes(x['key'] as string))
      .map((x: any) => x['key'] as string);
    movedKeys.forEach(key => {
      const h = this._magSettingJsonService.MFMWaypointsTemparr.find(x => x['FriendlyName'] === key);
      if (h) h['Visible'] = transferredList.to === 'right';
    });
    if (transferredList.to === 'right') {
      const rightList = prevRightKeys.map(k => ({ key: k, title: k, direction: 'right' as const }));
      const addedList = movedKeys.map(k => ({ key: k, title: k, direction: 'right' as const }));
      const leftList = this._magSettingJsonService.mfmUserList
        .filter((x: any) => x['direction'] === 'left' && !movedKeys.includes(x['key'] as string))
        .map((x: any) => ({ key: x['key'], title: x['title'], direction: 'left' as const }))
        .sort((a: any, b: any) => a['title'].localeCompare(b['title']));
      this._magSettingJsonService.mfmUserList = [...leftList, ...rightList, ...addedList];
    } else {
      const stillRight = this._magSettingJsonService.mfmUserList
        .filter((x: any) => x['direction'] === 'right' && !movedKeys.includes(x['key'] as string))
        .map((x: any) => ({ key: x['key'], title: x['title'], direction: 'right' as const }));
      const leftList = [
        ...this._magSettingJsonService.mfmUserList.filter((x: any) => x['direction'] === 'left' && !movedKeys.includes(x['key'] as string)).map((x: any) => ({ key: x['key'], title: x['title'], direction: 'left' as const })),
        ...movedKeys.map(k => ({ key: k, title: k, direction: 'left' as const }))
      ].sort((a: any, b: any) => a['title'].localeCompare(b['title']));
      this._magSettingJsonService.mfmUserList = [...leftList, ...stillRight];
    }
    this.checkMFMTransferListModified();
  }

  onSettingsIFR1Columns() {
    this.isIFR1ColumnOptionVissible = true;
    const rightItems = this._magSettingJsonService.IFR1Waypointarr
      .filter(h => h['Visible'] && h['Variable'] !== 'SerialNumber')
      .map(h => ({ key: h['FriendlyName'], title: h['FriendlyName'], direction: 'right' as const }));
    const leftItems = this._magSettingJsonService.IFR1Waypointarr
      .filter(h => !h['Visible'] && h['Variable'] !== 'SerialNumber')
      .map(h => ({ key: h['FriendlyName'], title: h['FriendlyName'], direction: 'left' as const }))
      .sort((a, b) => a.title.localeCompare(b.title));
    this._magSettingJsonService.IFR1UserList = [...leftItems, ...rightItems];
    this._magSettingJsonService.IFR1WaypointTemparr = _.cloneDeep(this._magSettingJsonService.IFR1Waypointarr);
  }

  onSubmitIFR1ColumOptions() {
    const rightItems = this._magSettingJsonService.IFR1UserList.filter((x: any) => x['direction'] === 'right');
    if (rightItems.length === 0) {
      this._modalService.confirm({
        nzTitle: 'MaxSurvey',
        nzContent: 'Choose at least one column.',
        nzOkText: 'OK',
        nzCancelText: null,
        nzIconType: 'exclamation-circle'
      });
      return;
    }
    const leftItems = this._magSettingJsonService.IFR1UserList.filter((x: any) => x['direction'] !== 'right');
    const orderedList = [...rightItems, ...leftItems];
    const slNoHeader = this._magSettingJsonService.IFR1Waypointarr.find(x => x['Variable'] === 'SerialNumber');
    const newArr: any[] = slNoHeader ? [slNoHeader] : [];
    orderedList.forEach((item: any, idx: number) => {
      const h = this._magSettingJsonService.IFR1Waypointarr.find(x => x['FriendlyName'] === item['key']);
      if (h) {
        h['Visible'] = item['direction'] === 'right';
        h['Order'] = idx + 1;
        newArr.push(h);
      }
    });
    this._magSettingJsonService.IFR1Waypointarr = newArr;
    this._magSettingJsonService.IFR1WaypointTemparr = _.cloneDeep(this._magSettingJsonService.IFR1Waypointarr);
    const finalRight = this._magSettingJsonService.IFR1UserList.filter((x: any) => x['direction'] === 'right');
    const finalLeft = this._magSettingJsonService.IFR1UserList.filter((x: any) => x['direction'] !== 'right').sort((a: any, b: any) => a['title'].localeCompare(b['title']));
    this._magSettingJsonService.IFR1UserList = [...finalLeft, ...finalRight];
    this.isIFR1ColumnOptionVissible = false;
    localStorage.setItem(
      'IFR1Waypointarr',
      JSON.stringify(this._magSettingJsonService.IFR1Waypointarr)
    );
    this.userStateManager?.save();
  }

  onIFR1ColumnOptionCancel() {
    this._magSettingJsonService.IFR1WaypointTemparr = _.cloneDeep(this._magSettingJsonService.IFR1Waypointarr);
    const rightItems = this._magSettingJsonService.IFR1Waypointarr
      .filter(h => h['Visible'] && h['Variable'] !== 'SerialNumber')
      .map(h => ({ key: h['FriendlyName'], title: h['FriendlyName'], direction: 'right' as const }));
    const leftItems = this._magSettingJsonService.IFR1Waypointarr
      .filter(h => !h['Visible'] && h['Variable'] !== 'SerialNumber')
      .map(h => ({ key: h['FriendlyName'], title: h['FriendlyName'], direction: 'left' as const }))
      .sort((a, b) => a.title.localeCompare(b.title));
    this._magSettingJsonService.IFR1UserList = [...leftItems, ...rightItems];
    this.showSearch = false;
    this.isIFR1ColumnOptionVissible = false;
    this.checkIFR1TransferListModified();
  }

  changeIFR1(transferredList: TransferChange): void {
    const movedKeys = transferredList.list.map((x: any) => x['key'] as string);
    const prevRightKeys = this._magSettingJsonService.IFR1UserList
      .filter((x: any) => x['direction'] === 'right' && !movedKeys.includes(x['key'] as string))
      .map((x: any) => x['key'] as string);
    movedKeys.forEach(key => {
      const h = this._magSettingJsonService.IFR1WaypointTemparr.find(x => x['FriendlyName'] === key);
      if (h) h['Visible'] = transferredList.to === 'right';
    });
    if (transferredList.to === 'right') {
      const rightList = prevRightKeys.map(k => ({ key: k, title: k, direction: 'right' as const }));
      const addedList = movedKeys.map(k => ({ key: k, title: k, direction: 'right' as const }));
      const leftList = this._magSettingJsonService.IFR1UserList
        .filter((x: any) => x['direction'] === 'left' && !movedKeys.includes(x['key'] as string))
        .map((x: any) => ({ key: x['key'], title: x['title'], direction: 'left' as const }))
        .sort((a: any, b: any) => a['title'].localeCompare(b['title']));
      this._magSettingJsonService.IFR1UserList = [...leftList, ...rightList, ...addedList];
    } else {
      const stillRight = this._magSettingJsonService.IFR1UserList
        .filter((x: any) => x['direction'] === 'right' && !movedKeys.includes(x['key'] as string))
        .map((x: any) => ({ key: x['key'], title: x['title'], direction: 'right' as const }));
      const leftList = [
        ...this._magSettingJsonService.IFR1UserList.filter((x: any) => x['direction'] === 'left' && !movedKeys.includes(x['key'] as string)).map((x: any) => ({ key: x['key'], title: x['title'], direction: 'left' as const })),
        ...movedKeys.map(k => ({ key: k, title: k, direction: 'left' as const }))
      ].sort((a: any, b: any) => a['title'].localeCompare(b['title']));
      this._magSettingJsonService.IFR1UserList = [...leftList, ...stillRight];
    }
    this.checkIFR1TransferListModified();
  }

  checkMFMTransferListModified(): void {
    const isModified = this._magSettingJsonService.mfmDefaultArray?.some(original => {
      const current = this._magSettingJsonService.mfmUserList.find((x: any) => x['key'] === original['FriendlyName']);
      if (!current) return false;
      return ((current as any)['direction'] === 'right') !== original['Visible'];
    });
    this.isMFMTransferListModified.set(!!isModified);
  }

  get exactlyOneSelectedMFMItem(): boolean {
    return this._magSettingJsonService.mfmUserList.filter((x: any) => x['checked'] && x['direction'] === 'right').length === 1;
  }

  moveUpMFM(): void {
    const list = this._magSettingJsonService.mfmUserList;
    const rightItems = list.filter((x: any) => x['direction'] === 'right');
    const checkedIdx = rightItems.findIndex((x: any) => x['checked']);
    if (checkedIdx <= 0) return;
    [rightItems[checkedIdx - 1], rightItems[checkedIdx]] = [rightItems[checkedIdx], rightItems[checkedIdx - 1]];
    const leftItems = list.filter((x: any) => x['direction'] !== 'right');
    this._magSettingJsonService.mfmUserList = [...leftItems, ...rightItems];
  }

  moveDownMFM(): void {
    const list = this._magSettingJsonService.mfmUserList;
    const rightItems = list.filter((x: any) => x['direction'] === 'right');
    const checkedIdx = rightItems.findIndex((x: any) => x['checked']);
    if (checkedIdx < 0 || checkedIdx >= rightItems.length - 1) return;
    [rightItems[checkedIdx], rightItems[checkedIdx + 1]] = [rightItems[checkedIdx + 1], rightItems[checkedIdx]];
    const leftItems = list.filter((x: any) => x['direction'] !== 'right');
    this._magSettingJsonService.mfmUserList = [...leftItems, ...rightItems];
  }

  checkIFR1TransferListModified(): void {
    const isModified = this._magSettingJsonService.IFR1DefaultArray?.some(original => {
      const current = this._magSettingJsonService.IFR1UserList.find((x: any) => x['key'] === original['FriendlyName']);
      if (!current) return false;
      return ((current as any)['direction'] === 'right') !== original['Visible'];
    });
    this.isIFR1TransferListModified.set(!!isModified);
  }

  get exactlyOneSelectedIFR1Item(): boolean {
    return this._magSettingJsonService.IFR1UserList.filter((x: any) => x['checked'] && x['direction'] === 'right').length === 1;
  }

  moveUpIFR1(): void {
    const list = this._magSettingJsonService.IFR1UserList;
    const rightItems = list.filter((x: any) => x['direction'] === 'right');
    const checkedIdx = rightItems.findIndex((x: any) => x['checked']);
    if (checkedIdx <= 0) return;
    [rightItems[checkedIdx - 1], rightItems[checkedIdx]] = [rightItems[checkedIdx], rightItems[checkedIdx - 1]];
    const leftItems = list.filter((x: any) => x['direction'] !== 'right');
    this._magSettingJsonService.IFR1UserList = [...leftItems, ...rightItems];
  }

  moveDownIFR1(): void {
    const list = this._magSettingJsonService.IFR1UserList;
    const rightItems = list.filter((x: any) => x['direction'] === 'right');
    const checkedIdx = rightItems.findIndex((x: any) => x['checked']);
    if (checkedIdx < 0 || checkedIdx >= rightItems.length - 1) return;
    [rightItems[checkedIdx], rightItems[checkedIdx + 1]] = [rightItems[checkedIdx + 1], rightItems[checkedIdx]];
    const leftItems = list.filter((x: any) => x['direction'] !== 'right');
    this._magSettingJsonService.IFR1UserList = [...leftItems, ...rightItems];
  }

  defaultIFR1ColumnOptions() {
    this.getUserConfirmStatus(
      'Reset to default column',
      'Yes',
      'No',
      'Are you sure to reset to default columns?'
    ).subscribe((confirmStatus: boolean) => {
      if (confirmStatus) {
        this._magSettingJsonService.IFR1WaypointTemparr = _.cloneDeep(this._magSettingJsonService.IFR1DefaultArray);
        // Sl.No (SerialNumber) excluded from transfer list if exists
        const allHeaders = this._magSettingJsonService.IFR1DefaultArray
          .filter(header => header['Variable'] !== 'SerialNumber')
          .map(header => ({
            key: header['FriendlyName'],
            title: header['FriendlyName'],
            direction: (header['Visible'] ? 'right' : 'left') as 'right' | 'left'
          }));
        // Keep right (visible) items in default order, sort only left (hidden) items
        const rightItems = allHeaders.filter(h => h.direction === 'right');
        const leftItems = allHeaders.filter(h => h.direction === 'left');
        leftItems.sort((a, b) => a.title.localeCompare(b.title));
        this._magSettingJsonService.IFR1UserList = [...leftItems, ...rightItems];
        this.checkIFR1TransferListModified();
      }
    });
  }

  public importWaypointColumnModal() {
    this.importWaypointHeadersArrTempArr = _.cloneDeep(
      this._magSettingJsonService.ImportWaypointarr
    );
    const uniqueHeaders = new Map();

    this.importheaderList = this._magSettingJsonService.ImportWaypointarr;
    this.importheaderList.forEach(element => {
      if (!uniqueHeaders.has(element.FriendlyName)) {
        const newHeader = {
          key: element.FriendlyName,
          title: element.FriendlyName,
          direction: element.Visible ? 'right' : 'left',
        };
        uniqueHeaders.set(element.FriendlyName, newHeader);
      }
    });

    this.importheaderList = Array.from(uniqueHeaders.values());
    this.importGridHeaderMenu = true;
  }

  public onCancelImportGridColumnOption() {
    this.importGridHeaderMenu = false;
    this._magSettingJsonService.ImportWaypointarr = _.cloneDeep(
      this.importWaypointHeadersArrTempArr
    );
    this.cdr.detectChanges();
  }

  onChangeImport(transferredList: TransferChange): void {
    this.isTransferChanged = transferredList.to.length > 0 || transferredList.from.length > 0;

    transferredList.list.forEach((item: TransferItem) => {
      const index = this.importheaderList.findIndex(x => x.key === item.title);
      if (index > -1) {
        this.importheaderList[index].direction = transferredList.to === 'right' ? 'right' : 'left';
        this.importheaderList[index].Visible = transferredList.to === 'right';
      }
    });
  }

  public defaultImportGridColumnOptions() {
    this.getUserConfirmStatus(
      'Are you sure to reset to default columns?',
      'Yes',
      'No',
      ''
    ).subscribe((confirmStatus: boolean) => {
      if (confirmStatus) {
        this.importheaderList = this.importWaypointHeadersDefaultArr.map(header => ({
          key: header.columnKey,
          title: header.FriendlyName || 'Unknown Title',
          direction: header.Visible ? 'right' : 'left',
        }));

        this._magSettingJsonService.ImportWaypointarr = _.cloneDeep(
          this.importWaypointHeadersArrTempArr
        );
        this.importheaderList.sort((a, b) => a.title.localeCompare(b.title));
      }
    });

    this.isTransferChanged = true;
  }

  public onSubmitImportGridColumOptions() {
    this._magSettingJsonService.ImportWaypointarr = this.importheaderList.map(header => {
      const existingHeader = this.importWaypointHeadersArrTempArr.find(
        h => h.FriendlyName === header.title
      );
      return {
        FriendlyName: header.title,
        Visible: header.direction === 'right',
        ColumnWidth: existingHeader ? existingHeader.ColumnWidth : 100,
        UnitName: existingHeader ? existingHeader.UnitName : '',
        columnKey: header.key,
        Variable: existingHeader ? existingHeader.Variable : null,
        FormatType: existingHeader ? existingHeader.FormatType : null,
      };
    });

    this.importWaypointHeadersArrTempArr = _.cloneDeep(
      this._magSettingJsonService.ImportWaypointarr
    );
    this.isTransferChanged = false;
    this.importGridHeaderMenu = false;
    this.cdr.detectChanges();
  }

  sortTableData(params: NzTableQueryParams, tableType: number): void {
    const { sort } = params;
    const currentSort = sort.find(item => item.value !== null);

    if (tableType === 0) {
      // MFM table
      this.mfmSortName = (currentSort && currentSort.key) || 'StartDepth';
      this.mfmSortValue = (currentSort && currentSort.value) || 'ascend';
    } else if (tableType === 1) {
      // IFR1 table
      this.ifr1SortName = (currentSort && currentSort.key) || 'StartDepth';
      this.ifr1SortValue = (currentSort && currentSort.value) || 'ascend';
    }
    this.search(tableType);
  }

  search(tableType: number): void {
    const waypoints = this._internalUserCommonService.selectedWellDataForInternalUser?.Waypoints;
    if (!waypoints) {
      return;
    }
    let data = _.cloneDeep(waypoints.filter(waypoint => waypoint.Type === tableType));
    const sortName = tableType === 0 ? this.mfmSortName : this.ifr1SortName;
    const sortValue = tableType === 0 ? this.mfmSortValue : this.ifr1SortValue;
    if (sortName) {
      data.sort((a, b) => {
        if (sortValue === 'ascend') {
          return a[sortName] > b[sortName] ? 1 : -1;
        } else {
          return b[sortName] > a[sortName] ? 1 : -1;
        }
      });
    }

    this._internalUserCommonService.selectedWellDataForInternalUser.Waypoints = waypoints.map(
      waypoint => {
        if (waypoint.Type === tableType) {
          return data.shift() || waypoint;
        }
        return waypoint;
      }
    );
  }

  trackByIndex(_: number, data: any): number {
    return data.index;
  }

  onMFMResize({ width }: NzResizeEvent, FriendlyName: string): void {
    this._magSettingJsonService.MFMWaypointsarr = this._magSettingJsonService.MFMWaypointsarr.map(
      header => {
        if (header.FriendlyName === FriendlyName) {
          return { ...header, ColumnWidth: width };
        } else {
          return header;
        }
      }
    );
    
    // Save column width to user state
    this.userStateManager?.save();
  }

  onIFR2Resize({ width }: NzResizeEvent, FriendlyName: string): void {
    this._magSettingJsonService.IFR1Waypointarr = this._magSettingJsonService.IFR1Waypointarr.map(
      header => {
        if (header.FriendlyName === FriendlyName) {
          return { ...header, ColumnWidth: width };
        } else {
          return header;
        }
      }
    );
    
    // Save column width to user state
    this.userStateManager?.save();
  }

  // Column reordering handlers for drag-drop functionality
  dropMFMColumn(event: CdkDragDrop<string[]>): void {
    // Skip the first column (SerialNumber) - adjust indices accordingly
    const adjustedPrevIndex = event.previousIndex + 1;
    const adjustedCurrentIndex = event.currentIndex + 1;
    
    moveItemInArray(this._magSettingJsonService.MFMWaypointsarr, adjustedPrevIndex, adjustedCurrentIndex);
    
    // Save to localStorage
    localStorage.setItem(
      'MFMWaypointsarr',
      JSON.stringify(this._magSettingJsonService.MFMWaypointsarr)
    );
    
    this.cdr.detectChanges();
  }

  dropIFR1Column(event: CdkDragDrop<string[]>): void {
    // Skip the first column (SerialNumber) - adjust indices accordingly
    const adjustedPrevIndex = event.previousIndex + 1;
    const adjustedCurrentIndex = event.currentIndex + 1;
    
    moveItemInArray(this._magSettingJsonService.IFR1Waypointarr, adjustedPrevIndex, adjustedCurrentIndex);
    
    // Save to localStorage
    localStorage.setItem(
      'IFR1Waypointarr',
      JSON.stringify(this._magSettingJsonService.IFR1Waypointarr)
    );
    
    this.cdr.detectChanges();
  }

  formatValue(value: any, formatType: number | null): string {
    if (value === undefined || value === null || value === '') {
      return ''; // Don't force 0.000 for empty values
    }

    if (isNaN(value)) {
      return value;
    }

    if (formatType == null) {
      return parseFloat(value).toFixed(0); // Default rounding to 0 decimal places
    }

    switch (formatType) {
      case 1:
        return parseFloat(value).toFixed(1);
      case 2:
        return parseFloat(value).toFixed(2);
      case 3:
        return parseFloat(value).toFixed(3);
      case 4:
        return parseFloat(value).toFixed(4);
      default:
        return value.toString(); // Ensure the original value is retained
    }
  }

  getVariableValue(
    waypoint: any,
    variable: string,
    enumType: any,
    decimalPlaces: number,
    isDate: boolean
  ): any {
    const keys = variable.split('.');
    let value = waypoint;
    for (const key of keys) {
      if (key == 'NorthReference') {
        let northReference =
          this._internalUserCommonService.selectedWellDataForInternalUser.NorthReference;
        value = northReference;
        break;
      }

      if (variable == 'TotalCorrection') {
        let t = waypoint.TotalCorrection;
        value = t;
        break;
      }

      if (key == 'IFRTotalCorrection') {
        let ifr = this.calculateTotalCorrection(
          waypoint.IFRDeclination ?? 0,
          waypoint.GridConvergence ?? 0,
          this._internalUserCommonService.selectedWellDataForInternalUser.NorthReference
        );
        value = ifr;
        break;
      }

      if (key === 'Latitude') {
        value = FormatHelper.ParseGeoLatitudeToString(value[key]);
        value = FormatHelper.ToGeoLatitudeString(
          value,
          waypoint.IsGeographicLocationInDecimal || false
        );
      } else if (key === 'Longitude') {
        value = FormatHelper.ParseGeoLongitudeToString(value[key]);
        value = FormatHelper.ToGeoLongitudeString(
          value,
          waypoint.IsGeographicLocationInDecimal || false
        );
      } else {
        value = value[key];
      }
    }

    if (variable == 'WaypointMode') {
      switch (waypoint.Type) {
        case MxSWaypointTypeEnum.MFM:
          value = MFMWaypointMode.find(x => x.value === waypoint.WaypointMode).name;
          break;
        default:
          value = null;
          break;
      }
    }

    if (variable == 'IFR1WaypointMode') {
      switch (waypoint.Type) {
        case MxSWaypointTypeEnum.IFR1:
          value = IFR1WaypointMode.find(x => x.value === waypoint.IFR1WaypointMode).name;
          break;
        default:
          value = null;
          break;
      }
    }

    if (variable == 'VerticalDepth') {
      if (waypoint.Type === MxSWaypointTypeEnum.MFM) {
        value = waypoint.Elevation;
      } else {
        value = waypoint.VerticalDepth;
      }
    }
    if (variable == 'EndDepth') {
      if (waypoint.ShowEnd && waypoint.EndDepth == MxSConstant.MaximumDepth) {
        value = 'End';
      }
      // else if(waypoint.ShowEnd){
      //   value = 'End';
      // }
      else {
        value = waypoint.EndDepth;
      }
    }

    
    const requiresUnitConversion = this.requiresUnitConversion(variable);

    if (typeof value === 'number' || (value !== null && value !== undefined && !isNaN(Number(value)))) {
      const numericValue = Number(value);
      
     
      if (!requiresUnitConversion) {
        if (decimalPlaces != null) {
          value = numericValue.toFixed(decimalPlaces);
        } else {
          value = Math.round(numericValue);
        }
      } else {
        value = numericValue;
      }
    }
    if (enumType) {
      return this[enumType][value];
    }

    if (isDate) {
      value = this.formatDateToDDMMMYY(value);
    }
    return value;
  }

  /**
   * Determines if a variable requires unit conversion
   * Variables that need unit conversion should NOT be formatted before conversion
   * to preserve precision through the conversion pipeline
   */
  private requiresUnitConversion(variable: string): boolean {
    const unitConversionVariables = [
      'StartDepth',
      'EndDepth',
      'VerticalDepth',
      'MeasuredDepth',
      'Elevation'
    ];
    
    return unitConversionVariables.includes(variable);
  }

  onCheckboxChange(waypoint: any, checked: boolean) {
    if (!checked) {
      this.selectedUncheckedData.push(waypoint);
    } else {
      const index = this.selectedUncheckedData.findIndex(wp => wp === waypoint);
      if (index > -1) {
        this.selectedUncheckedData.splice(index, 1);
      }
    }
    this.updateImportButtonState();
  }

  onSelectAll(checked: boolean) {
    this.importedWaypoints.forEach(waypoint => {
      waypoint.selected = checked;
      if (!checked) {
        this.selectedUncheckedData.push(waypoint);
      } else {
        const index = this.selectedUncheckedData.findIndex(wp => wp === waypoint);
        if (index > -1) {
          this.selectedUncheckedData.splice(index, 1);
        }
      }
    });
    this.updateImportButtonState();
  }

  onSettingsImportColumns(): void {
    this.isImportColumnOptionVissible = true;
    this._magSettingJsonService.ImportUserList.sort((a, b) => a.title.localeCompare(b.title));
  }
  onSubmitImportColumOptions() {
    this._magSettingJsonService.ImportWaypointarr = _.cloneDeep(
      this._magSettingJsonService.ImportWaypointTemparr
    );
    this._magSettingJsonService.ImportTempList = _.cloneDeep(
      this._magSettingJsonService.ImportUserList
    );
    this.isImportColumnOptionVissible = false;
  }
  onImportColumnOptionCancel() {
    this._magSettingJsonService.ImportWaypointTemparr = _.cloneDeep(
      this._magSettingJsonService.ImportWaypointarr
    );
    this._magSettingJsonService.ImportUserList = _.cloneDeep(
      this._magSettingJsonService.ImportTempList
    );
    this.isImportColumnOptionVissible = false;
  }

  changeImport(transferredList: TransferChange): void {
    transferredList.list.map((item: TransferItem) => {
      const index: number = this._magSettingJsonService.ImportWaypointarr.findIndex(
        x => x.FriendlyName == item['title']
      );
      if (index > -1) {
        this._magSettingJsonService.ImportWaypointTemparr[index].Visible =
          transferredList.to === 'right' ? true : false;
      }
    });
  }

  defaultImportColumnOptions() {
    this.getUserConfirmStatus(
      'Reset to default column',
      'Yes',
      'No',
      'Are you sure to reset to default columns?'
    ).subscribe((confirmStatus: boolean) => {
      if (confirmStatus) {
        this._magSettingJsonService.ImportUserList = _.cloneDeep(
          this._magSettingJsonService.ImportTempList
        );
        this._magSettingJsonService.ImportWaypointTemparr = _.cloneDeep(
          this._magSettingJsonService.ImportDefaultArray
        );
      }
    });
  }

  sortimportTableData(params: NzTableQueryParams): void {
    const { sort } = params;
    const currentSort = sort.find(item => item.value !== null);
    this.sortName = (currentSort && currentSort.key) || null;
    this.sortValue = (currentSort && currentSort.value) || null;
    this.searchimport();
  }

  searchimport(): void {
    if (this.sortName && this.importedWaypoints) {
      const data = _.cloneDeep(this.importedWaypoints);
      data.sort((a, b) => {
        const aValue = a[this.sortName] || '';
        const bValue = b[this.sortName] || '';
        if (this.sortValue === 'ascend') {
          return aValue > bValue ? 1 : -1;
        } else {
          return bValue > aValue ? 1 : -1;
        }
      });
      this.importedWaypoints = data;
    }
  }

  onImportResize({ width }: NzResizeEvent, FriendlyName: string): void {
    this._magSettingJsonService.ImportWaypointarr =
      this._magSettingJsonService.ImportWaypointarr.map(header => {
        if (header.FriendlyName === FriendlyName) {
          return { ...header, ColumnWidth: width };
        } else {
          return header;
        }
      });
  }

  waypointModalCancel() {
    this.waypointModalVissible = false;
    this.importedWaypoints = [];
    this.filename = '';
    this.importButtonEnabled = false;
  }

  updateImportButtonState() {
    // this.importButtonEnabled = this.importedWaypoints.some(waypoint => waypoint.selected && !this.selectedUncheckedData.includes(waypoint));
    const hasSelected = this.importedWaypoints.some(wp => wp.selected);
    this.importButtonEnabled = hasSelected;
  }

  isImportWaypointSelected(rowData): boolean {
    return this.SelectedMagSettingData.includes(rowData);
  }

  onImportWaypointSelectRow(rowData: any): void {
    this.SelectedMagSettingData = [];
    this.SelectedMagSettingData.push(rowData);
  }

  // public checkFileExist(e) {
  //   if (e.target.value == '' && this.previouslySelFile != '') {
  //     e.target.setAttribute('title', this.previouslySelFile);
  //   }
  // }

  public reset(event) {
    event.target.value = '';
  }

  private addWaypoint(type: MxSWaypointTypeEnum) {
    let waypoint = new Waypoint();
    waypoint.Id = uuidv4();
    (waypoint.WellId = this._internalUserCommonService.selectedWellDataForInternalUser.Id),
      (waypoint.Source = this._commonService.userInfo.email),
      (waypoint.Type = type),
      (waypoint.EndDepth = MxSConstant.MaximumDepth),
      (waypoint.ShowEnd = true),
      (waypoint.Elevation =
        this._internalUserCommonService.selectedWellDataForInternalUser.Elevation),
      (waypoint.Latitude =
        this._internalUserCommonService.selectedWellDataForInternalUser.Latitude),
      (waypoint.Longitude =
        this._internalUserCommonService.selectedWellDataForInternalUser.Longitude),
      (waypoint.CalculatedDate = new Date()),
      (waypoint.MagneticModel =
        this._internalUserCommonService.selectedWellDataForInternalUser?.MagneticModel),
      (waypoint.BGGMBTotal =
        this._internalUserCommonService.selectedWellDataForInternalUser.BTotal),
      (waypoint.BGGMDip = this._internalUserCommonService.selectedWellDataForInternalUser.Dip),
      (waypoint.BGGMDeclination =
        this._internalUserCommonService.selectedWellDataForInternalUser.Declination),
      (waypoint.BGGMTotalCorrection =
        this._internalUserCommonService.selectedWellDataForInternalUser.TotalCorrection),
      (waypoint.Btotal = 0),
      (waypoint.CABtOffset = 0),
      (waypoint.CADecOffset = 0),
      (waypoint.CADipOffset = 0),
      (waypoint.Deleted = false),
      (waypoint.Dip = 0),
      (waypoint.Gravity = 0),
      (waypoint.IFRBTotal = 0),
      (waypoint.IFRDeclination = 0),
      (waypoint.IFRDip = 0),
      (waypoint.IFRTotalCorrection = 0),
      (waypoint.IsForceMagDate = false),
      (waypoint.IsGeographicLocationInDecimal = false),
      (waypoint.GridConvergence =
        this._internalUserCommonService.selectedWellDataForInternalUser.GridConvergence),
      (waypoint.WaypointMode = MxSMFMWaypointMode.Waypoint),
      (waypoint.IFR1WaypointMode = MxSIFR1WaypointMode.WayPoint);
    (waypoint.IsStartDepthValid = false),
      (waypoint.IsEndDepthValid = false),
      //just check again
      (waypoint.HyperCube = null),
      (waypoint.LastEditedBy = this._commonService.userInfo.email);
    (waypoint.LastEditedTime = new Date()),
      (waypoint.MagneticDeclination = 0),
      (waypoint.MagneticFieldStrength = 0),
      (waypoint.MagneticDipAngle = 0),
      (waypoint.MeasuredDepth = 0),
      (waypoint.RefDeclination = 0),
      (waypoint.RefDip = 0),
      (waypoint.RefBTotal = 0),
      (waypoint.VerticalDepth = 0),
      (waypoint.StartDepth = 0);
    waypoint.CreatedTime = new Date();
    waypoint.NorthReference = MxSNorthReference.Grid;

    waypoint.Name = this.GenerateWaypointName(MxSConstant.NewWaypointPrefix);
    waypoint.BGGMTotalCorrection = this.calculateTotalCorrection(
      waypoint.BGGMDeclination,
      waypoint.GridConvergence,
      this._internalUserCommonService.selectedWellDataForInternalUser.NorthReference
    );
    waypoint.IFRTotalCorrection = this.calculateTotalCorrection(
      waypoint.IFRDeclination,
      waypoint.GridConvergence,
      this._internalUserCommonService.selectedWellDataForInternalUser.NorthReference
    );
    
    // If waypoint doesn't have a magnetic model set (null, undefined, or empty string),
    // set it to the latest BGGM model (e.g., BGGM2019)
    if (!waypoint.MagneticModel || waypoint.MagneticModel.trim() === '') {
      try {
        const defaultModel = this._solutionService.getMaxBGGMMagneticModel();
        if (defaultModel) {
          waypoint.MagneticModel = defaultModel;
        }
      } catch (error) {
      }
    }
    this._internalUserCommonService.suppressIFRWPCompute = true; 
    this.updateWaypoint(waypoint);
  }

  private copyWaypoint(sourceWaypoint: Waypoint, newWaypoint: Waypoint): Waypoint {
    newWaypoint.Id = uuidv4();
    newWaypoint.WellId = sourceWaypoint.WellId;
    newWaypoint.Source = sourceWaypoint.Source;
    newWaypoint.EndDepth = sourceWaypoint.EndDepth;
    newWaypoint.ShowEnd = sourceWaypoint.ShowEnd;
    newWaypoint.Elevation = sourceWaypoint.Elevation;
    newWaypoint.Latitude = sourceWaypoint.Latitude;
    newWaypoint.Longitude = sourceWaypoint.Longitude;
    newWaypoint.CalculatedDate = sourceWaypoint.CalculatedDate;
    newWaypoint.MagneticModel = sourceWaypoint.MagneticModel;
    newWaypoint.BGGMBTotal = sourceWaypoint.BGGMBTotal;
    newWaypoint.BGGMDip = sourceWaypoint.BGGMDip;
    newWaypoint.BGGMDeclination = sourceWaypoint.BGGMDeclination;
    newWaypoint.BGGMTotalCorrection = sourceWaypoint.BGGMTotalCorrection;
    newWaypoint.Btotal = sourceWaypoint.Btotal;
    newWaypoint.CABtOffset = sourceWaypoint.CABtOffset;
    newWaypoint.CADecOffset = sourceWaypoint.CADecOffset;
    newWaypoint.CADipOffset = sourceWaypoint.CADipOffset;
    newWaypoint.Deleted = sourceWaypoint.Deleted;
    newWaypoint.Dip = sourceWaypoint.Dip;
    newWaypoint.Gravity = sourceWaypoint.Gravity;
    newWaypoint.IFRBTotal = sourceWaypoint.IFRBTotal;
    newWaypoint.IFRDeclination = sourceWaypoint.IFRDeclination;
    newWaypoint.IFRDip = sourceWaypoint.IFRDip;
    newWaypoint.IFRTotalCorrection = sourceWaypoint.IFRTotalCorrection;
    newWaypoint.IsForceMagDate = sourceWaypoint.IsForceMagDate;
    newWaypoint.IsGeographicLocationInDecimal = sourceWaypoint.IsGeographicLocationInDecimal;
    newWaypoint.GridConvergence = sourceWaypoint.GridConvergence;
    newWaypoint.WaypointMode = sourceWaypoint.WaypointMode;
    newWaypoint.IFR1WaypointMode = sourceWaypoint.IFR1WaypointMode;
    newWaypoint.HyperCube = sourceWaypoint.HyperCube;
    newWaypoint.LastEditedBy = sourceWaypoint.LastEditedBy;
    newWaypoint.LastEditedTime = sourceWaypoint.LastEditedTime;
    newWaypoint.MagneticDeclination = sourceWaypoint.MagneticDeclination;
    newWaypoint.MagneticFieldStrength = sourceWaypoint.MagneticFieldStrength;
    newWaypoint.MagneticDipAngle = sourceWaypoint.MagneticDipAngle;
    newWaypoint.MeasuredDepth = sourceWaypoint.MeasuredDepth;
    newWaypoint.RefDeclination = sourceWaypoint.RefDeclination;
    newWaypoint.RefDip = sourceWaypoint.RefDip;
    newWaypoint.RefBTotal = sourceWaypoint.RefBTotal;
    newWaypoint.VerticalDepth = sourceWaypoint.VerticalDepth;
    newWaypoint.StartDepth = sourceWaypoint.StartDepth;
    newWaypoint.Type = sourceWaypoint.Type;
    newWaypoint.CreatedTime = sourceWaypoint.CreatedTime;
    (newWaypoint.IsStartDepthValid = sourceWaypoint.IsStartDepthValid),
      (newWaypoint.IsEndDepthValid = sourceWaypoint.IsEndDepthValid),
      (newWaypoint.Name = this.GenerateWaypointName(sourceWaypoint.Name, 'Copy'));
    
    // Ensure copied waypoint has a magnetic model - if source doesn't have one, use default
    if (!newWaypoint.MagneticModel || newWaypoint.MagneticModel.trim() === '') {
      try {
        const defaultModel = this._solutionService.getMaxBGGMMagneticModel();
        if (defaultModel) {
          newWaypoint.MagneticModel = defaultModel;
        }
      } catch (error) {
      }
    }
    
    return newWaypoint;
  }

  private updateWaypoint(waypoint: Waypoint, isImported: boolean = false) {
    // Ensure Waypoints array is initialized (for wells created through InSite)
    if (!this._internalUserCommonService.selectedWellDataForInternalUser.Waypoints) {
      this._internalUserCommonService.selectedWellDataForInternalUser.Waypoints = [];
    }
    
    const waypointIndex =
      this._internalUserCommonService.selectedWellDataForInternalUser?.Waypoints?.findIndex(
        w => w.Id === waypoint.Id
      );
    if (waypointIndex === -1) {
      this._internalUserCommonService.selectedWellDataForInternalUser.Waypoints.push(waypoint);
    } else {
      this._internalUserCommonService.selectedWellDataForInternalUser.Waypoints[waypointIndex] =
        waypoint;
    }
    this._internalUserCommonService.wellModifiedStatus(
      this._internalUserCommonService.selectedWellDataForInternalUser.Id,
      true
    );

    if (!isImported) {
      this.currentWaypoint = waypoint;
      this.selectedWaypoints = [];
      this.selectedWaypoints.push(this.currentWaypoint);
      const wellId = this._internalUserCommonService.selectedWellDataForInternalUser?.Id;
      this.selectedWaypointsMap.set(wellId, waypoint);
      this._internalUserCommonService.selectedWaypoint = waypoint;
      this._internalUserCommonService.selectedWaypointSubject?.next({
        selectedWaypoint: waypoint,
        selectedProperty: '',
      });
      
      // Set the selectedWaypointType based on the waypoint type for proper delete button behavior
      if (waypoint.Type === MxSWaypointTypeEnum.MFM) {
        this.selectedWaypointType = 'MFM';
      } else if (waypoint.Type === MxSWaypointTypeEnum.IFR1) {
        this.selectedWaypointType = 'IFR1';
      }
      
      this.selectDefaultWaypoint();
    }
  }

  // private deleteWaypoint() {
  //   if (this.selectedWaypoints?.length > 0) {

  //     this.selectedWaypoints.forEach((w) => {
  //       const index = this._internalUserCommonService.selectedWellDataForInternalUser.Waypoints.findIndex(w1 => w1.Id === w.Id);
  //       if (index > -1) {
  //         this._internalUserCommonService.selectedWellDataForInternalUser.Waypoints.splice(index, 1);
  //       }
  //     });

  //     this.clearWaypointSelection();
  //     const mfmWaypoints = this.getMFMWaypoints();
  //     this.currentWaypoint = mfmWaypoints[mfmWaypoints.length - 1];
  //     this.selectedWaypoints.push(this.currentWaypoint);
  //     this.selectDefaultWaypoint();
  //     this._internalUserCommonService.wellModifiedStatus(this._internalUserCommonService.selectedWellDataForInternalUser.Id, true)
  //   }
  // }
  private deleteWaypoint() {
    const wellData = this._internalUserCommonService.selectedWellDataForInternalUser;
    const waypoints = wellData?.Waypoints;

    if (this.selectedWaypoints?.length > 0 && waypoints?.length > 0) {
      this.selectedWaypoints.forEach(w => {
        const index = waypoints.findIndex(wp => wp.Id === w.Id);
        if (index > -1) {
          waypoints.splice(index, 1);
        }
      });
      this.clearWaypointSelection();
      
      // Try to select another waypoint after deletion
      const currentWellId = wellData.Id;
      if (waypoints.length > 0) {
        // Select the last remaining waypoint (any type)
        const newSelected = waypoints[waypoints.length - 1];
        this.currentWaypoint = newSelected;
        this.selectedWaypoints.push(newSelected);
        
        // Set the selectedWaypointType based on the new selected waypoint
        if (newSelected.Type === MxSWaypointTypeEnum.MFM) {
          this.selectedWaypointType = 'MFM';
        } else if (newSelected.Type === MxSWaypointTypeEnum.IFR1) {
          this.selectedWaypointType = 'IFR1';
        }
        
        this.selectedWaypointsMap.set(currentWellId, newSelected);
        this._internalUserCommonService.selectedWaypoint = newSelected;
        this._internalUserCommonService.selectedWaypointSubject?.next({
          selectedWaypoint: newSelected,
          selectedProperty: '',
        });
      } else {
        // No waypoints left
        this.currentWaypoint = null;
        this.selectedWaypointType = null;
        this.selectedWaypointsMap.delete(currentWellId);
        this._internalUserCommonService.selectedWaypoint = null;
        this._internalUserCommonService.selectedWaypointSubject?.next({
          selectedWaypoint: null,
          selectedProperty: '',
        });
      }
      this._internalUserCommonService.isWaypointUpdated.emit(true);
      this._internalUserCommonService.wellModifiedStatus(wellData.Id, true);
    }
  }

  private GenerateWaypointName(prefix: string, suffix?: string): string {
    let fullname: string;
    let found: boolean = false;
    let index: number = 1;
    do {
      fullname = suffix !== undefined ? `${prefix} ${suffix} ${index}` : `${prefix} ${index}`;
      const wp = this._internalUserCommonService.selectedWellDataForInternalUser.Waypoints.find(
        x => x.Name === fullname
      );
      found = wp !== undefined;
      index++;
    } while (found);
    const result: string = !found ? fullname : '';
    return result;
  }

  private calculateTotalCorrection(
    declination: number,
    gridConvergence: number,
    referenceTo: MxSNorthReference
  ): number {
    let totalCorrection: number = declination;
    switch (referenceTo) {
      case MxSNorthReference.Magnetic:
        totalCorrection = 0;
        break;
      case MxSNorthReference.Grid:
        totalCorrection = declination - gridConvergence;
        break;
      case MxSNorthReference.True:
        totalCorrection = declination;
        break;
      default:
        break;
    }

    return totalCorrection;
  }

  private clearWaypointSelection(): void {
    this.currentWaypoint = null;
    this.selectedWaypoints = [];
    this.selectedWaypointType = null;
  }

  private getUserConfirmStatus(
    title: string,
    okText: string,
    cancelText: string,
    content: string
  ): Observable<boolean> {
    let confirmStatus: boolean = false;
    return this._modalService
      .confirm({
        nzTitle: title,
        nzContent: content,
        nzOkText: okText,
        nzCancelText: cancelText,
        nzClassName: 'confirm-popup',
        nzOnOk(): void {
          confirmStatus = true;
        },
        nzOnCancel(): void {
          confirmStatus = false;
        },
      })
      .afterClose.pipe(
        map(() => {
          return confirmStatus;
        })
      );
  }

  private selectDefaultWaypoint() {
    this._internalUserCommonService.isWaypointUpdated.emit(true);
  }

  private processDatFile(wayPointsFileContent: string) {
    let parsedData: BGSWaypointsSummary[] | null = this.parseWaypoints(
      wayPointsFileContent,
      this.filename
    );

    if (parsedData) {
      this.importedWaypoints = [
        ...(this.importedWaypoints || []),
        ...parsedData.flatMap(data => data.waypoints || []),
      ];

      this.importedWaypoints.forEach(waypoint => {
        waypoint.selected = true;
      });
      this._notification.success('', 'File uploaded successfully.', {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 2000,
      });
    } else {
      this._notification.error('', 'Error processing the .dat file.', {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 2000,
      });
    }
  }

  private parseWaypoints(wayPointsFileContent: string, fileName: string): BGSWaypointsSummary[] {
    let ifrData: BGSWaypointsSummary | null = null;
    const result: BGSWaypointsSummary[] = [];

    const fileContent = this.readWayPointFileContent(wayPointsFileContent, fileName);
    if (fileContent && fileContent.length > 11) {
      try {
        ifrData = this.parseIfrData(fileName, fileContent);
        if (ifrData) {
          const depthConversion = this.getDepthConversion(ifrData);
          const waypoints = this.parseWayPoint(fileContent, depthConversion);
          if (waypoints) {
            this.updateWayPointsProperties(waypoints, ifrData);
            // ifrData.waypoints = this.assignStartEndDepth(waypoints);
            ifrData.waypoints = this.assignStartEndDepth(waypoints.filter(wp => wp.Name !== 'REF'));
            result.push(ifrData);
          }
        }
      } catch {
        // TODO: handle exceptions
      }
    }

    return result;
  }

  private readWayPointFileContent(wayPointsFileContent: string, fileName: string): string[] | null {
    if (!wayPointsFileContent) {
      throw new Error('wayPointsFileContent is null or empty');
    }
    if (!fileName) {
      throw new Error('fileName is null or empty');
    }
    if (wayPointsFileContent.trim() === '') {
      return null;
    }

    const startIndex = wayPointsFileContent.indexOf('Field:');
    if (startIndex >= 0) {
      wayPointsFileContent = wayPointsFileContent.substring(startIndex);
      const fileContent = wayPointsFileContent.split('\n').filter(item => item.trim() !== '');
      return fileContent;
    } else {
      return null;
    }
  }

  private parseIfrData(fileName: string, src: string[]) {
    // let ifrData = new BGSWaypointsSummary
    // ifrData.Id = uuidv4();
    // ifrData.FileName = fileName;
    // ifrData.CreatedBy = this._commonService.userInfo.email.toLowerCase();
    // ifrData.CreatedTime = new Date();
    // ifrData.LastEditedBy = this._commonService.userInfo.email.toLowerCase();
    // ifrData.LastEditedTime = new Date();
    const ifrData: BGSWaypointsSummary = {
      FileName: fileName,
      Field: '',
      PadRigInstallation: '',
      Well: '',
      Depths: '',
      TvdReferenceTo: '',
      ReferenceToMsl: '',
      Datum: '',
      Position: '',
      Date: '',
      MagneticFieldModel: '',
      RefLatitude: 0,
      RefLongitude: 0,
      waypoints: [],
      CreatedBy: this._commonService.userInfo.email.toLowerCase(),
      CreatedTime: new Date(),
      LastEditedBy: this._commonService.userInfo.email.toLowerCase(),
      LastEditedTime: new Date(),
      Id: uuidv4(),
    };

    for (let i = 0; i < 12; i++) {
      src[i] = src[i].replace(/\"/g, '');

      if (src[i].trim().startsWith('Field')) {
        ifrData.Field = src[i].split(':')[1]?.trim();
        continue;
      }

      if (src[i].trim().startsWith('Pad/')) {
        ifrData.PadRigInstallation = src[i].split(':')[1]?.trim();
        continue;
      }

      if (src[i].trim().startsWith('Well')) {
        ifrData.Well = src[i].split(':')[1]?.trim();
        continue;
      }

      if (src[i].trim().startsWith('Depths')) {
        ifrData.Depths = src[i].split(':')[1]?.trim();
        continue;
      }
      if (src[i].trim().startsWith('TVD')) {
        ifrData.TvdReferenceTo = src[i].split(':')[1]?.trim();
        continue;
      }
      if (src[i].trim().startsWith('Reference')) {
        ifrData.ReferenceToMsl = src[i].split(':')[1]?.trim();
        continue;
      }
      if (src[i].trim().startsWith('Datum')) {
        ifrData.Datum = src[i].split(':')[1]?.trim();
        continue;
      }
      if (src[i].trim().startsWith('Position')) {
        if (src[i].trim().includes(':')) {
          ifrData.Position = src[i].split(':')[1]?.trim();
        } else {
          ifrData.Position = src[i].split(' ')[1]?.trim();
        }
        continue;
      }
      if (src[i].trim().startsWith('Date')) {
        ifrData.Date = src[i].split(':')[1]?.trim();
        continue;
      }
      if (src[i].trim().startsWith('Magnetic')) {
        if (src[i].trim().includes(':')) {
          ifrData.MagneticFieldModel = src[i].split(':')[1]?.trim();
        } else {
          ifrData.MagneticFieldModel = src[i].split(' ').filter(Boolean).pop();
        }
        continue;
      }

      if (src[i].trim().startsWith('REF')) {
        const sections = src[i].trim().split(' ');
        if (sections.length >= 4) {
          ifrData.RefLatitude = parseFloat(sections[2]);
          ifrData.RefLongitude = parseFloat(sections[3]);
        }
      }

      if (!ifrData) {
        throw new Error('Importing file is in bad format');
      }

      return ifrData;
    }
  }

  private getDepthConversion(ifrData: BGSWaypointsSummary): number {
    let depthConversion = 1.0;
    switch (ifrData.Depths) {
      case 'metres':
        depthConversion *= MxSConstant.METRICTOFEET;
        break;
      case 'kilometres':
        depthConversion *= 1000 * MxSConstant.METRICTOFEET;
        break;
    }
    return depthConversion;
  }

  private parseWayPoint(src: string[], depthConversion: number): BGSWaypoint[] {
    const waypoints: BGSWaypoint[] = [];
    for (let i = 12; i < src.length; i++) {
      try {
        const items = src[i]
          .trim()
          .split(' ')
          .filter(item => item.trim() !== '');
        if (items.length >= 14) {
          const checkValue = parseFloat(items[1].trim());
          if (!isNaN(checkValue)) {
            const waypoint: BGSWaypoint = {
              Name: items[0].trim(),
              MeasuredDepth: parseFloat(items[1].trim()) * depthConversion,
              Latitude: parseFloat(items[2].trim()),
              Longitude: parseFloat(items[3].trim()),
              VerticalDepth: parseFloat(items[4].trim()) * depthConversion,
              BGGMDeclination: parseFloat(items[5].trim()),
              CADecOffset: parseFloat(items[6].trim()),
              IFRDeclination: parseFloat(items[7].trim()),
              BGGMDip: parseFloat(items[8].trim()),
              CADipOffset: parseFloat(items[9].trim()),
              IFRDip: parseFloat(items[10].trim()),
              BGGMBTotal: parseFloat(items[11].trim()),
              CABtOffset: parseFloat(items[12].trim()),
              IFRBTotal: parseFloat(items[13].trim()),
              Summary: undefined,
              Summary_Id: '',
              StartDepth: 0,
              EndDepth: 0,
              Elevation: 0,
              Gravity: 0,
              CalculatedDate: '',
              MagneticModel: '',
              RefDeclination: 0,
              RefDip: 0,
              RefBTotal: 0,
              Type: 1,
              CreatedBy: this._commonService.userInfo.email.toLowerCase(),
              CreatedTime: new Date(),
              LastEditedBy: this._commonService.userInfo.email.toLowerCase(),
              LastEditedTime: new Date(),
              Id: uuidv4(),
            };
            waypoints.push(waypoint);
          }
        }
      } catch {}
    }
    if (!waypoints.length) {
      throw new Error('importing file is in bad format');
    }
    return waypoints;
  }

  private updateWayPointsProperties(waypoints: BGSWaypoint[], ifrData: BGSWaypointsSummary): void {
    let refDec = 0,
      refDip = 0,
      refBtotal = 0;
    const refWaypoint = waypoints.find(waypoint => waypoint.Name.toUpperCase().trim() === 'REF');
    if (refWaypoint) {
      waypoints = waypoints.filter(waypoint => waypoint !== refWaypoint);
      refDec = refWaypoint.IFRDeclination;
      refDip = refWaypoint.IFRDip;
      refBtotal = refWaypoint.IFRBTotal;
    }
    waypoints.forEach(waypoint => {
      waypoint.RefBTotal = refBtotal;
      waypoint.RefDeclination = refDec;
      waypoint.RefDip = refDip;
 
      this.setCalculateDate(waypoint, ifrData.Date);
      this.setMagneticModel(waypoint, ifrData.MagneticFieldModel);
    });
  }

  private setCalculateDate(waypoint: any, date: string): void {
    if (date && date.trim() !== '') {
      const formattedDate = this.formatDateToDDMMMYY(this.convertStringToDate(date));
      waypoint.CalculatedDate = formattedDate;
    }
  }

  private formatDateToDDMMMYY(inputDate) {
    const dateObj = new Date(inputDate);
    const day = String(dateObj.getDate()).padStart(2, '0');
    const month = dateObj.toLocaleString('en-us', { month: 'short' });
    const year = String(dateObj.getFullYear()).slice(-2); // Get last two digits of the year
    const formattedDate = `${day}-${month}-${year}`;
    return formattedDate;
  }

  private convertStringToDate(dateString: string): string {
    if (!dateString || dateString.trim() === '') {
      return ''; // or throw an error based on your application logic
    }

    const parts = dateString.split(' ');
    if (parts.length !== 3) {
      throw new Error('Invalid date format');
    }

    const day = parseInt(parts[0], 10);
    const month = parseInt(parts[1], 10) - 1; // JavaScript months are 0-indexed
    const year = parseInt(parts[2], 10);

    const dateObj = new Date(year, month, day);

    const options: Intl.DateTimeFormatOptions = {
      day: 'numeric',
      month: 'short',
      year: 'numeric',
    };

    return dateObj.toLocaleDateString('en-GB', options);
  }

  private setMagneticModel(waypoint: BGSWaypoint, magneticFieldModel: string | undefined): void {
    if (magneticFieldModel) {
      waypoint.MagneticModel = magneticFieldModel;
    }
  }

  private assignStartEndDepth(waypoints: BGSWaypoint[]): BGSWaypoint[] {
    if (!waypoints) {
      return [];
    }

    const result = waypoints.sort((a, b) => a.MeasuredDepth - b.MeasuredDepth);
    if (result.length < 2) {
      return result;
    }

    for (let i = 0; i < result.length - 1; i++) {
      result[i].EndDepth = result[i + 1].StartDepth =
        (result[i].MeasuredDepth + result[i + 1].MeasuredDepth) / 2;
    }

    result[0].StartDepth = result[0].MeasuredDepth * 2 - result[0].EndDepth;
    result[result.length - 1].EndDepth =
      result[result.length - 1].MeasuredDepth * 2 - result[result.length - 1].StartDepth;

    return result;
  }

  getBackgroundColor(variable: string, wayPoint: Waypoint): string {
    if (variable === 'StartDepth') {
      return wayPoint.IsStartDepthValid ? 'transparent' : 'red';
    } else if (variable === 'EndDepth') {
      return wayPoint.IsEndDepthValid ? 'transparent' : 'red';
    } else {
      return 'transparent';
    }
  }

  public getWaypointsFileNamesFromWebsite() {
    const cfg = this._ifr1SettingsService.get();

    loadingServiceShow(1, 'addwellbtn', true, 'Loading BGS Websites');
    this._communoicationService.getWaypointsFileNamesFromWebsite(cfg.websiteId).subscribe(
      (result: any) => {
        loadingServiceHide('addwellbtn');
        if (result && result.Success && result.Data) {
          this.ifrDataList = result.Data;
        } else {
          this.ifrDataList = [];
          this._notification.warning('', 'No BGS website data available.', {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 2000,
          });
        }
      },
      err => {
        loadingServiceHide('addwellbtn');
        this.ifrDataList = [];
        this._internalUserCommonService.errorHandeling(err);
      }
    );
  }

  private getIFRDataFromWebsite() {
    const cfg = this._ifr1SettingsService.get();

    // Use the selected item filename instead of hardcoded value
    const selectedFileName = this.selectedItem;
    this.filename = this.selectedItem;
    loadingServiceShow(1, 'addwellbtn', true, 'Loading BGS Waypoint Summary');
    this._communoicationService
      .getWaypointsFromWebsite(cfg.websiteId, this.selectedItem)
      .subscribe(
        (result: any) => {
          loadingServiceHide('addwellbtn');
          if (result && result.Success && result.Data) {
            this.ifrTextFileContent = result.Data;
            let parsedData: BGSWaypointsSummary[] | null = this.parseWaypoints(
              this.ifrTextFileContent,
              this.filename
            );
            
            if (parsedData && parsedData.length > 0) {
              // Replace instead of appending to avoid merging with previous data
              this.importedWaypointsFromQueryBGS = parsedData.flatMap(data => data.waypoints || []);
              
              const bgsWaypointSummary = parsedData[0];
              let selectedFile = new BGSWaypointSelectedFile();
              selectedFile.Field = bgsWaypointSummary.Field;
              selectedFile.PadRigInstallation = bgsWaypointSummary.PadRigInstallation;
              selectedFile.Well = bgsWaypointSummary.Well;
              selectedFile.Depths = bgsWaypointSummary.Depths;
              selectedFile.TvdReferenceTo = bgsWaypointSummary.TvdReferenceTo;
              selectedFile.ReferenceToMsl = bgsWaypointSummary.ReferenceToMsl;
              selectedFile.Datum = bgsWaypointSummary.Datum;
              selectedFile.Position = bgsWaypointSummary.Position;
              selectedFile.Date = bgsWaypointSummary.Date;
              selectedFile.MagneticFieldModel = bgsWaypointSummary.MagneticFieldModel;
              selectedFile.RefLatitude = bgsWaypointSummary.RefLatitude;
              selectedFile.RefLongitude = bgsWaypointSummary.RefLongitude;

              this.selectedbgsSummaryValues = selectedFile;

              this.importedWaypointsFromQueryBGS.forEach(waypoint => {
                waypoint.selected = true;
              });
            } else {
              this.importedWaypointsFromQueryBGS = [];
              this._notification.warning('', 'No waypoint data found in the selected file.', {
                nzClass: 'notification-class',
                nzPlacement: 'topRight',
                nzDuration: 2000,
              });
            }
          } else {
            this.importedWaypointsFromQueryBGS = [];
            this._notification.warning('', 'No data received from BGS website.', {
              nzClass: 'notification-class',
              nzPlacement: 'topRight',
              nzDuration: 2000,
            });
          }
        },
        err => {
          loadingServiceHide('addwellbtn');
          this.importedWaypointsFromQueryBGS = [];
          this._internalUserCommonService.errorHandeling(err);
        }
      );
  }

  // Panel state tracking
  public isMFMPanelActive: boolean = true;
  public isIFR1PanelActive: boolean = true;

  // Dynamic table scroll configurations
  get mfmTableScroll(): { x: string; y: string } {
    // Calculate total width from visible columns
    const totalWidth = this._magSettingJsonService.MFMWaypointsarr
      ?.filter(h => h.Visible)
      ?.reduce((sum, h) => {
        const width = typeof h.ColumnWidth === 'number' ? h.ColumnWidth : parseInt(String(h.ColumnWidth)) || 100;
        return sum + width;
      }, 0) || 1600;
    
    // Calculate scroll height accounting for header (~40px)
    const scrollHeight = this.mfmTableHeight - 40;
    return { x: `${totalWidth}px`, y: `${scrollHeight}px` };
  }

  get ifr1TableScroll(): { x: string; y: string } {
    // Calculate total width from visible columns
    const totalWidth = this._magSettingJsonService.IFR1Waypointarr
      ?.filter(h => h.Visible)
      ?.reduce((sum, h) => {
        const width = typeof h.ColumnWidth === 'number' ? h.ColumnWidth : parseInt(String(h.ColumnWidth)) || 100;
        return sum + width;
      }, 0) || 1600;
    
    // Calculate scroll height accounting for header (~40px)
    const scrollHeight = this.ifr1TableHeight - 40;
    return { x: `${totalWidth}px`, y: `${scrollHeight}px` };
  }

  tableScroll = { x: '1600px', y: '250px' };

  // Handle MFM panel active change
  onMFMPanelActiveChange(active: boolean): void {
    this.isMFMPanelActive = active;
    this.adjustTableHeights();
  }

  // Handle IFR1 panel active change
  onIFR1PanelActiveChange(active: boolean): void {
    this.isIFR1PanelActive = active;
    this.adjustTableHeights();
  }

  // Adjust table heights based on available parent space
  private adjustTableHeights(): void {
    const parentHeight = this.elementRef.nativeElement.parentElement?.clientHeight || 0;
    const overhead = WaypointsComponent.TABLE_OVERHEAD;
    const minTableHeight = 80;

    if (parentHeight < 200) {
      return;
    }

    const availableForTables = parentHeight - overhead;

    if (!this.isMFMPanelActive && this.isIFR1PanelActive) {
      this.ifr1TableHeight = Math.max(minTableHeight, availableForTables - 40);
    } else if (this.isMFMPanelActive && !this.isIFR1PanelActive) {
      this.mfmTableHeight = Math.max(minTableHeight, availableForTables - 40);
    } else {
      // Both open - always 50/50 split
      const perTable = Math.max(minTableHeight, Math.floor(availableForTables / 2));
      this.mfmTableHeight = perTable;
      this.ifr1TableHeight = perTable;
    }

    this.cdr.detectChanges();
  }

  // Called by DynamicTabsDirective on tab re-activation
  refreshData(): void {
    requestAnimationFrame(() => this.adjustTableHeights());
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent) {
    const targetElement = event.target as HTMLElement;
    this.isInsideTable = targetElement.closest('nz-table') !== null;
    // this.isInsideIFR1Table = targetElement.closest('nz-table') !== null;
    if (!targetElement.closest('nz-table')) {
      this.hideAllMenu();
    }
    if (this.showMenu || this.IFRMenu || this.ImportMenu) {
      this.hideAllMenu();
    }
  }

  //Disabled right click menu for MFM and IFR1//

  isWaypointCopyDisabled(): boolean {
    return (
      this.selectedWaypointType !== 'MFM' ||
      this.selectedWaypoints?.length !== 1 ||
      this._internalUserCommonService.selectedWellDataForInternalUser?.LockedBy?.toLowerCase() !==
        this._commonService.userInfo?.email?.toLowerCase() ||
      this.getMFMWaypoints().length === 0
    );
  }

  isWaypointDeletionDisabled(): boolean {
    // Enable MFM Delete button ONLY when:
    // 1. A waypoint is selected AND
    // 2. The selected waypoint is MFM type AND
    // 3. Well is not locked AND
    // 4. MFM waypoints exist
    
    const hasSelection = this.selectedWaypoints && this.selectedWaypoints.length > 0;
    const isMFMSelected = this.selectedWaypointType === 'MFM';
    const isNotLocked = this._internalUserCommonService.selectedWellDataForInternalUser?.LockedBy?.toLowerCase() === 
      this._commonService.userInfo?.email?.toLowerCase();
    const hasMFMWaypoints = this.getMFMWaypoints().length > 0;
    
    // Enable MFM delete ONLY when MFM row is selected
    const shouldEnable = hasSelection && isMFMSelected && isNotLocked && hasMFMWaypoints;
    
    // Return true to DISABLE, false to ENABLE
    return !shouldEnable;
  }

  isCopyDisabled(): boolean {
    return (
      this.selectedWaypointType !== 'IFR1' ||
      this.selectedWaypoints?.length !== 1 ||
      this._internalUserCommonService.selectedWellDataForInternalUser?.LockedBy?.toLowerCase() !==
        this._commonService.userInfo?.email?.toLowerCase() ||
      this.getIFR1Waypoints().length === 0
    );
  }

  isDeleteDisabled(): boolean {
    // Enable IFR1 Delete button ONLY when:
    // 1. A waypoint is selected AND
    // 2. The selected waypoint is IFR1 type AND
    // 3. Well is not locked AND  
    // 4. IFR1 waypoints exist
    
    const hasSelection = this.selectedWaypoints && this.selectedWaypoints.length > 0;
    const isIFR1Selected = this.selectedWaypointType === 'IFR1';
    const isNotLocked = this._internalUserCommonService.selectedWellDataForInternalUser?.LockedBy?.toLowerCase() === 
      this._commonService.userInfo?.email?.toLowerCase();
    const hasIFR1Waypoints = this.getIFR1Waypoints().length > 0;
    
    // Enable IFR1 delete ONLY when IFR1 row is selected
    const shouldEnable = hasSelection && isIFR1Selected && isNotLocked && hasIFR1Waypoints;
    
    // Return true to DISABLE, false to ENABLE
    return !shouldEnable;
  }

  handlePullGridConvergence(): void {
    const isDisabled =
      this._internalUserCommonService.selectedWellDataForInternalUser?.LockedBy?.toLowerCase() !==
        this._commonService.userInfo?.email?.toLowerCase() || this.getIFR1Waypoints().length === 0;

    if (isDisabled) {
      return;
    }

    this.pullGridConvergence();
  }
  //Disabled right click menu for MFM and IFR1//

  //BGS Web Query
  public openBGSWebQueryModal() {
    this.isBGSWebQueryVisible = true;
    // Initialize distance unit based on current well's unit system when modal opens
    this.setDistanceByUnit();
  }
  public onSubmitBGSWebQuery() {
    this.isBGSWebQueryVisible = false;
    if (this.importedWaypointsFromQueryBGS) {
      this.importedWaypoints = this.importedWaypointsFromQueryBGS;
      this.updateImportButtonState();
      this.clearBgsImportedData();
    }
  }
  public onCancelBGSWebQuery() {
    this.isBGSWebQueryVisible = false;
    this.clearBgsImportedData();
  }

  clearBgsImportedData() {
    this.importedWaypointsFromQueryBGS = [];
    this.ifrTextFileContent = null;
    this.ifrDataList = [];
    this.selectedbgsSummaryValues = null;
    this.selectedItem = null;
  }

  onBGSQueryWebResize({ width }: NzResizeEvent, FriendlyName: string): void {
    this._magSettingJsonService.bgsQueryWebList = this._magSettingJsonService.bgsQueryWebList.map(
      header => {
        if (header.FriendlyName === FriendlyName) {
          return { ...header, ColumnWidth: width };
        } else {
          return header;
        }
      }
    );
  }

  ngAfterViewInit(): void {
    this.nzTableComponent?.cdkVirtualScrollViewport?.scrolledIndexChange
      .pipe(takeUntil(this.destroy$))
      .subscribe((data: number) => {
        this.userStateManager?.save();
      });

    // Watch parent for size changes (top well-list drag, bottom dashboard drag, window resize)
    const parent = this.elementRef.nativeElement.parentElement;
    if (parent) {
      this.parentResizeObserver = new ResizeObserver(() => {
        if (this.resizeDebounceTimer) clearTimeout(this.resizeDebounceTimer);
        this.resizeDebounceTimer = setTimeout(() => this.adjustTableHeights(), 50);
      });
      this.parentResizeObserver.observe(parent);
    }

    // Initial calculation
    requestAnimationFrame(() => this.adjustTableHeights());
  }

  selectedItem: any = null;

  isImportBgsSelected(rowData: any): boolean {
    return this.selectedItem === rowData;
  }

  public selectedFileName: any;
  selectItem(item: any): void {
    this.selectedItem = item;
    this.getIFRDataFromWebsite();
  }

  ngOnDestroy(): void {
    this.destroy$.next(true);
    this.destroy$.complete();
    if (this.parentResizeObserver) {
      this.parentResizeObserver.disconnect();
      this.parentResizeObserver = null;
    }
    if (this.resizeDebounceTimer) {
      clearTimeout(this.resizeDebounceTimer);
    }
  }

  public isInsideTable: boolean = false;
  
  @HostListener('document:keydown', ['$event'])
  onKeyDown(event: KeyboardEvent): void {
    // Handle Ctrl+A for Select All
    if (event.ctrlKey && (event.key === 'a' || event.key === 'A')) {
      // Check which table is active and select all accordingly
      if (this.isMFMTableActive) {
        event.preventDefault();
        this.selectedWaypoints = this.getMFMWaypoints();
        this.selectedWaypointType = 'MFM';
      } else if (this.isIFR1TableActive) {
        event.preventDefault();
        this.selectedWaypoints = this.getIFR1Waypoints();
        this.selectedWaypointType = 'IFR1';
      }
    }
  }
  
  // Method to select all MFM waypoints (called from Sl.No header click)
  selectAllMFMWaypoints(): void {
    this.selectedWaypoints = this.getMFMWaypoints();
    this.selectedWaypointType = 'MFM';
  }
  
  // Method to select all IFR1 waypoints (called from Sl.No header click)
  selectAllIFR1Waypoints(): void {
    this.selectedWaypoints = this.getIFR1Waypoints();
    this.selectedWaypointType = 'IFR1';
  }

  getDecimalFormat(header: any): string {
    const currentWellUnitSystem =
      this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem;
    if (currentWellUnitSystem === 1) {
      return '1.3-3';
    }
    const minFractionDigits = 2;
    const maxFractionDigits = Math.max(header.FormatType || 2, minFractionDigits);
    return `1.${minFractionDigits}-${maxFractionDigits}`;
  }
  formatValueNoCommas(value: any, header: any): string {
    if (value == null || value == undefined) return '';
    const numericValue = parseFloat(value);
    if (isNaN(numericValue)) return value.toString();

    const currentWellUnitSystem = this._internalUserCommonService.selectedWellDataForInternalUser.UnitSystem;
    return this._unitsHandlingService.formatNumberNoCommas(numericValue, currentWellUnitSystem, header.FormatType, header.FriendlyName);
  }

  getTdWarning(variable: string, waypoint: Waypoint): { color: string, textColor: string; tooltip?: string } {

   const warning = { color: 'transparent', textColor: 'white', tooltip: null };
    let selectedWell: Well = this._internalUserCommonService.selectedWellDataForInternalUser;

    if (variable === 'GridConvergence') {
      const msg = this._iMFMIFRService.getGridConvergenceWarning(waypoint, selectedWell);
      if (msg) {
        warning.color = '#ffdf70';
              warning.textColor = '#0e0d0dff'; 
        warning.tooltip = msg;
      }
    } else if (variable === 'IFRDeclination') {
      const msg = this._iMFMIFRService.getDeclinationWarning(waypoint, selectedWell);
      if (msg) {
        warning.color = '#ffdf70';
              warning.textColor = '#0e0d0dff'; 
        warning.tooltip = msg;
      }
    
    } else if (variable === 'BGGMDeclination') {
      // Only apply warning color for MFM waypoints (Type 0)
      if (waypoint.Type === MxSWaypointTypeEnum.MFM) {
        const msg = this._iMFMIFRService.getDeclinationWarning(waypoint, selectedWell);
        if (msg) {
          warning.color = '#ffdf70';
          warning.textColor = '#0e0d0dff'; 
          warning.tooltip = msg;
        }
      }
    }
    // --- CASE 2: StartDepth / EndDepth (validation red, no tooltip)
     else if (variable === 'StartDepth') {
      warning.color = waypoint.IsStartDepthValid ? 'transparent' : 'red';
    } else if (variable === 'EndDepth') {
      warning.color = waypoint.IsEndDepthValid ? 'transparent' : 'red';
    }
    // --- CASE 3: Default — transparent, no tooltip
    else {
      warning.color = 'transparent';
    }
    return warning;
  }

  // Table resize handlers
  onMFMTableResize({ height }: NzResizeEvent): void {
    requestAnimationFrame(() => {
      this.mfmTableHeight = Math.max(26, Math.min(height!, this.maxTableHeight));
      // Fill remaining space with IFR1
      const parentHeight = this.elementRef.nativeElement.parentElement?.clientHeight || 0;
      if (parentHeight > 200 && this.isIFR1PanelActive) {
        const remaining = parentHeight - WaypointsComponent.TABLE_OVERHEAD - this.mfmTableHeight;
        this.ifr1TableHeight = Math.max(80, remaining);
      }
      this.cdr.detectChanges();
    });
  }

  onIFR1TableResize({ height }: NzResizeEvent): void {
    requestAnimationFrame(() => {
      this.ifr1TableHeight = Math.max(26, Math.min(height!, this.maxTableHeight));
      this.cdr.detectChanges();
    });
  }

  // Drag selection methods
  onRowMouseDown(e: MouseEvent, row: any, idx: number, sv: string, td: any): void {
    // Ignore right-click (button 2) to allow context menu
    if (e.button === 2) return;
    
    // If Shift key is pressed, let onSelectRow handle the selection logic
    if (e.shiftKey) return;
    
    const el = e.target as HTMLElement;
    if (['INPUT', 'SELECT', 'TEXTAREA', 'BUTTON', 'A'].includes(el.tagName) || 
        el.closest('.ant-select, .ant-input, .ant-btn, .custom-select, .underline, .editable-text')) return;
    e.preventDefault();
    this.wasDragging = false;
    this.dragStartIdx = idx;

    if (e.ctrlKey) {
      // Ctrl+Drag: preserve current selection; don't modify this[sv] yet
      // Actual selection update happens in onRowMouseEnter when drag occurs
      // If no drag occurs, onSelectRow handles the Ctrl+Click toggle
      this.dragPreservedSelection = [...(this[sv] || [])];
    } else {
      // Normal drag: clear previous selection
      this.dragPreservedSelection = [];
      this[sv] = [];
      if (!this[sv].includes(row)) this[sv].push(row);
    }
    this.cdr.detectChanges();
  }

  onRowMouseEnter(e: MouseEvent, row: any, idx: number, sv: string, td: any): void {
    if (this.dragStartIdx === -1) return;
    this.wasDragging = true;
    const start = Math.min(this.dragStartIdx, idx);
    const end = Math.max(this.dragStartIdx, idx);
    const newRange = td.slice(start, end + 1);
    // Merge preserved selection (from Ctrl+Drag) with new drag range
    const merged = [...this.dragPreservedSelection];
    for (const item of newRange) {
      if (!merged.includes(item)) merged.push(item);
    }
    this[sv] = merged;
    this.cdr.detectChanges();
  }

  @HostListener('document:mouseup')
  onDocumentMouseUp(): void {
    this.dragStartIdx = -1;
    this.dragPreservedSelection = [];
  }
}

