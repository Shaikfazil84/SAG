import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, ViewChild } from '@angular/core';
import { FormsModule, ReactiveFormsModule, UntypedFormGroup } from '@angular/forms';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzModalModule, NzModalService } from 'ng-zorro-antd/modal';
import { NzPageHeaderModule } from 'ng-zorro-antd/page-header';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { NzResizableModule, NzResizeEvent } from 'ng-zorro-antd/resizable';
import { NzTableComponent, NzTableModule, NzTableQueryParams } from 'ng-zorro-antd/table';
import { NzToolTipModule } from 'ng-zorro-antd/tooltip';
import { TransferItem } from 'ng-zorro-antd/transfer';
import { Subject } from 'rxjs';
import { DateFormatPipe } from 'src/app/pipes/date-time-format.pipe';
import { AdminJsonService } from 'src/app/services/admin-json.service';
import { CommonService } from 'src/app/services/common.service';
import { CommunicationService } from 'src/app/services/communication.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import * as _ from 'lodash';
import { NzNotificationService } from 'ng-zorro-antd/notification';
declare function loadingServiceShow(zindex, id, flag, msg, subMessage?);
declare function loadingServiceHide(id);
@Component({
  selector: 'app-archive',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, NzTableModule, NzInputModule, FormsModule, NzResizableModule, NzModalModule,
    NzFormModule, NzPopconfirmModule, DateFormatPipe, NzIconModule, NzButtonModule, NzCheckboxModule, NzPageHeaderModule, NzToolTipModule],
  templateUrl: './archive.component.html',
  styleUrl: './archive.component.less'
})
export class ArchiveComponent {

  @ViewChild('virtualTable', { static: false }) nzTableComponent?: NzTableComponent<any>;


  private destroy$ = new Subject<boolean>();

  public wellForm: UntypedFormGroup;
  public list: TransferItem[] = [];
  public searchText: string = '';
  public sortOrder: string | null = null;
  public sortColumn: string | null = null;
  public precondarr: Array<any> = Array<any>();
  public lastSelectedRow: number | null = null;
  public selectedRow: any;
  public wellStation: any;
  public wellList: any[] = [];
  public originalWellList: any[] = []; // Store original data for search functionality
  public selectedManagementData: any[] = [];
  public addNewData: boolean = false;
  public showManagementModal: boolean = false;
  public handleModalCancel(modal: string, form?: string) {
    this[modal] = false;
    this.addNewData = false;
    this.selectedRow = null;
    this.showManagementModal = false;
  }


  constructor(public _internalUserCommonService: InternalUserCommonService,
    private _communicationService: CommunicationService, private modal: NzModalService, private notification: NzNotificationService,
    public _adminJsonService: AdminJsonService,
    private _commonService: CommonService,
    private cdr: ChangeDetectorRef) {

  }

  ngOnInit(): void {
    this.getArchiveWells();
  }

  getArchiveWells() {
    loadingServiceShow(1, 'addwellbtn', true, 'Loading Archive Wells');
    this._communicationService.GetArchiveWellList().subscribe((data: any) => {
      loadingServiceHide('addwellbtn');
      if (data.Success) {
        this.originalWellList = data.Data; // Store original data
        this.wellList = [...data.Data]; // Create a copy for display
      }
    
    });
  }

  public isSelected(rowData: any): boolean {
    return this.selectedManagementData.includes(rowData);
  }

  public onSelectRow(event: MouseEvent, rowData: any, rowIndex: number): void {
    if (!(event.ctrlKey || event.shiftKey)) {
      this.clearSelection();
    }
    this.clearSelection();
    this.selectedManagementData.push(rowData);
    this.lastSelectedRow = rowIndex;
  }

  public clearSelection(): void {
    this.selectedManagementData = [];
    this.lastSelectedRow = null;
  }

  onResizemanagement({ width }: NzResizeEvent, FriendlyName: string): void {
    this._adminJsonService.managementHeaders = this._adminJsonService.managementHeaders.map(header => {
      if (header.FriendlyName === FriendlyName) {
        return { ...header, ColumnWidth: `${width}` };
      } else {
        return header;
      }
    });
  }

  sortTableData(params: NzTableQueryParams, variable: string): void {
    const { sort } = params;
    const currentSort = sort.find((item) => item.value !== null);
    this.sortColumn = (currentSort && currentSort.key) || null;
    this.sortOrder = (currentSort && currentSort.value) || null;
    this.sort(variable);
    this.cdr.detectChanges();
  }

  trackByIndex(_: number, data: any): number {
    return data.index;
  }

  sort(variable: string): void {
    if (this.sortColumn) {
      const data = this[variable].sort((a, b) => {
        const valueA = a[this.sortColumn];
        const valueB = b[this.sortColumn];
        if (valueA === null || valueA === undefined) {
          return this.sortOrder === 'ascend' ? -1 : 1;
        }

        if (valueB === null || valueB === undefined) {
          return this.sortOrder === 'ascend' ? 1 : -1;
        }

        if (typeof valueA === 'number' && typeof valueB === 'number') {
          return (valueA - valueB) * (this.sortOrder === 'ascend' ? 1 : -1);
        } else if (this.isDate(valueA) && this.isDate(valueB)) {
          const dateA = new Date(valueA).getTime();
          const dateB = new Date(valueB).getTime();
          return (dateA - dateB) * (this.sortOrder === 'ascend' ? 1 : -1);
        }

        if (this.sortOrder === 'ascend') {
          return valueA > valueB ? 1 : -1;
        } else {
          return valueB > valueA ? 1 : -1;
        }


      });
      this[variable] = _.cloneDeep(data);

    }
  }

  public searchWells(event: Event, key: string): void {
    const searchText = (event.target as HTMLInputElement).value.toLowerCase();
    
    if (searchText.trim() === '') {
      // If search is empty, restore original data
      this.wellList = [...this.originalWellList];
    } else {
      // Filter from original data, not current filtered data
      this.wellList = this.originalWellList.filter(data => {
        return data[key] && data[key].toLowerCase().includes(searchText);
      });
    }
  }
  isDate(value: any): boolean {
    return value instanceof Date || /^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(\.\d{3})?Z$/.test(value);
  }

  // private deleteData(endpoint: string, id: string, successMessage: string, successCallback: (data: any) => void) {
  // }


  public showConfirm(wellId: string): void {
    this.modal.confirm({
      nzTitle: 'Are you sure you want to move the well to the main database? Delete it manually from the existing database if it exists',
      nzOkText: 'Ok',
      nzCancelText: 'Cancel',
      nzOnOk: () => {
        this.onMoveWell(wellId);
      },
      nzOnCancel: () => {

      }
    });
  }

  onMoveWell(wellId: string): void {
    loadingServiceShow(1, 'addwellbtn', true, 'Moving well data');
    this._communicationService.SaveArchiveWell(wellId).subscribe((data: any) => {
      loadingServiceHide('addwellbtn');
      if (data.Success) {
        this.notification.success('Success', 'Well moved successfully to the main database');
      }
    },(err)=>{
      this._internalUserCommonService.errorHandeling(err)
    })
  }

}
