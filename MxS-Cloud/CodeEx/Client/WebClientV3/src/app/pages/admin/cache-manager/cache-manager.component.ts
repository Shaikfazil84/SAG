import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { NzPageHeaderModule } from 'ng-zorro-antd/page-header';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { NzTableModule } from 'ng-zorro-antd/table';
import { AdminJsonService } from 'src/app/services/admin-json.service';
import { CommunicationService } from 'src/app/services/communication.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

interface wellCache {
  Name: string;
  Status: boolean;
  WellId: string;
  isEnabled: boolean;
  LockedBy: string;
  LastEditedBy: string;
  LastEditedTime: Date;
}

@Component({
  selector: 'app-cache-manager',
  standalone: true,
  imports: [CommonModule,ReactiveFormsModule,NzTableModule,NzButtonModule,NzPageHeaderModule,NzPopconfirmModule,NzPageHeaderModule, 
    NzModalModule, NzFormModule],
  templateUrl: './cache-manager.component.html',
  styleUrl: './cache-manager.component.less'
})

export class CacheManagerComponent {

  public enabledWells: Array<wellCache> = new Array<wellCache>();
  public selectedCacheManagerData: Array<wellCache> = new Array<wellCache>();
  public lastSelectedRow: number;
  public serialNumber: number = 0;
  public selectedWells: any[] = [];
  public lastSelectedIndex: number | null = null;

  constructor(
    private _communicationService: CommunicationService,
    public _internalUserCommonService: InternalUserCommonService,
    private _notification: NzNotificationService,
    public _adminJsonService: AdminJsonService
  ) {

  }
  ngOnInit(): void {}

  clearWellsCache() {
    loadingServiceShow(1, 'addwellbtn', true, `Clearing Data`);
    this._communicationService.clearWellListCache().subscribe((data: any) => {
      this._adminJsonService.cacheWellList = [];
      loadingServiceHide('addwellbtn');
    }, (err) => {
      this._internalUserCommonService.errorHandeling(err)
    })
  }

  deleteSelectedCacheWells() {
    loadingServiceShow(1, 'addwellbtn', true, `Deleting Wells`);
    this._communicationService.deleteWellsFromCache(this.selectedWells).subscribe((data: any) => {
      if (data.Success) {
        this._adminJsonService.getCacheWells()
        this.showCachedeleteMessage()
        this.selectedWells = [];
        loadingServiceHide('addwellbtn');
      }
    }, (err) => {
      this._internalUserCommonService.errorHandeling(err)
    })
  }

  public showCachedeleteMessage() {
    this._notification.success('', 'Well Deleted Successfully', {
      nzClass: 'notification-class',
      nzPlacement: 'topRight',
      nzDuration: 5000,
    });
  }

  checkEnabledWells() {
    this.enabledWells = this._adminJsonService.cacheWellList.filter(well => well.isEnabled);
  }

  checkSelectedWells() {
    this.selectedWells = this.selectedCacheManagerData;
  }

  public isCacheManagerSelected(rowData: any): boolean {
    return this.selectedCacheManagerData.includes(rowData);
  }

  public onSelectRow(event: MouseEvent, rowData: any, rowIndex: number): void {
    if (!(event.ctrlKey || event.shiftKey)) {
      this.clearSelection();
      this.selectedCacheManagerData.push(rowData);
      this.lastSelectedRow = rowIndex;
    } else if (event.ctrlKey) {
      if (this.isCacheManagerSelected(rowData)) {
        this.selectedCacheManagerData = this.selectedCacheManagerData.filter(data => data !== rowData);
      } else {
        this.selectedCacheManagerData.push(rowData);
      }
      this.lastSelectedRow = rowIndex;
    } else if (event.shiftKey) {
      if (this.selectedCacheManagerData.length > 0) {
        const lastSelectedIndex = this._adminJsonService.cacheWellList.findIndex(data => data === this.selectedCacheManagerData[this.selectedCacheManagerData.length - 1]);
        const start = Math.min(rowIndex, lastSelectedIndex);
        const end = Math.max(rowIndex, lastSelectedIndex);
        for (let i = start; i <= end; i++) {
          if (!this.isCacheManagerSelected(this._adminJsonService.cacheWellList[i])) {
            this.selectedCacheManagerData.push(this._adminJsonService.cacheWellList[i]);
          }
        }
      } else {
        this.selectedCacheManagerData.push(rowData);
      }
    }
    this.checkSelectedWells();
    this.lastSelectedRow = rowIndex;
  }

  public clearSelection(): void {
    this.selectedCacheManagerData = [];
    this.checkSelectedWells();
    this.lastSelectedRow = null;
  }

  isCacheSelected(data: any): boolean {
    if (data.isEnabled === true) {
      return true;
    }
    return false;
  }

  sortData(sortKey: string, sortOrder: string): void {
    this._adminJsonService.cacheWellList.sort((a, b) => {
      let comparison = 0;
      if (sortKey === 'LastEditedTime') {
        // Convert date strings to Date objects for comparison
        const dateA = new Date(a[sortKey]);
        const dateB = new Date(b[sortKey]);
        comparison = dateA > dateB ? 1 : -1;
      } else {
        // General comparison for other string keys
        comparison = a[sortKey] > b[sortKey] ? 1 : -1;
      }

      return sortOrder === 'ascend' ? comparison : -comparison;
    });
  }

}
