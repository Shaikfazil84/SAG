import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzCollapseModule } from 'ng-zorro-antd/collapse';
import { NzDividerModule } from 'ng-zorro-antd/divider';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzModalService, NzModalRef } from 'ng-zorro-antd/modal';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { NzPageHeaderModule } from 'ng-zorro-antd/page-header';
import { NzTableModule } from 'ng-zorro-antd/table';
import { CommunicationService } from 'src/app/services/communication.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

@Component({
  selector: 'app-undo-save',
  standalone: true,
  imports: [NzTableModule, NzDividerModule, CommonModule, NzButtonModule, NzCollapseModule, NzIconModule, NzInputModule, FormsModule, NzPageHeaderModule],
  templateUrl: './undo-save.component.html',
  styleUrl: './undo-save.component.less'
})
export class UndoSaveComponent {
  public wellBackups: any[] = [];
  public filteredWellBackups: any[] = [];
  selectedWellId: string = '';
  searchTerm: string = '';

  constructor(private _communicationService: CommunicationService, private _notification: NzNotificationService, public _internalUserCommonService: InternalUserCommonService,
    private modal: NzModalService) {
    this.getAllWellBackups();
  }

  // getAllWellBackups() {
  //   this._communicationService.GetAllWellBackups().subscribe((data: any) => {
  //     if (data.Success) {
  //       this.wellBackups = data.Data.map((backup: any) => ({ ...backup, isActive: false, details: [] }));
  //       this.filteredWellBackups = [...this.wellBackups];
  //     }
  //   });
  // }
  getAllWellBackups() {
    loadingServiceShow(1, 'addwellbtn', true, 'Loading UndoSave');
    this._communicationService.GetAllWellBackups().subscribe((data: any) => {
      loadingServiceHide('addwellbtn');
      if (data.Success) {
        this.wellBackups = data.Data
          .map((backup: any) => ({ ...backup, isActive: false, details: [] }))
          .sort((a, b) => a.WellName?.localeCompare(b.WellName));

        this.filteredWellBackups = [...this.wellBackups];
      }
    });
  }
  // filterWellBackups() {
  //   const term = this.searchTerm.toLowerCase();
  //   this.filteredWellBackups = this.wellBackups.filter(panel =>
  //     panel.WellName?.toLowerCase().includes(term)
  //   );
  // }

  filterWellBackups() {
    const term = this.searchTerm.toLowerCase();
    this.filteredWellBackups = this.wellBackups
      .filter(panel => panel.WellName?.toLowerCase().includes(term))
      .sort((a, b) => a.WellName.localeCompare(b.WellName));
  }

  onPanelActiveChange(panel: any) {
    panel.isActive = !panel.isActive;
    if (panel.isActive) {
      this.getWellBackupDetails(panel);
    } else {
      panel.details = [];
    }
  }
  getWellBackupDetails(panel: any) {
    this._communicationService.GetWellBackupDetails(panel.WellId).subscribe((data: any) => {
      if (data.Success) {
        panel.details = data.Data;
        panel.details.sort((a, b) => new Date(a.LastUpdated).getTime() - new Date(b.LastUpdated).getTime());
      }
    });
  }

  openUndoPopup(detail: any): void {
    const modalRef: NzModalRef = this.modal.create({
      nzTitle: 'Undo Save Confirmation',
      nzContent: `<p>Are you sure you want to undo the save for <strong>${detail.LastUpdatedBy}</strong>?</p>`,
      nzClosable: true,
      nzFooter: [
        { label: 'No', onClick: () => modalRef.close() },
        { label: 'Yes', type: 'primary', onClick: () => { this.undoSave(detail); modalRef.close(); } }
      ]
    });
  }

  private undoSave(detail: any): void {
    this._communicationService.SaveBackupWellToMain(detail.DetailId, detail.WellId).subscribe((data: any) => {
      if (data.Success) {
        let wellname = this.wellBackups.find(well => well.WellId == detail.WellId).WellName;
        this._notification.success('', `'${wellname ? wellname : ''} ' Undo operation completed successfully`, {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 2000,
        });
      }
    }, (err) => {
      this.errorHandeling(err);
    });
  }

  errorHandeling(err) {
    if (err.error?._messages?.length > 0) {
      this._notification.error('', err.error._messages[0], {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 5000
      });
    } else {
      this._notification.error('', err.message, {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 5000
      });
    }
  }

  trackByIndex(_: number, data: any): number {
    return data.index;
  }
}
