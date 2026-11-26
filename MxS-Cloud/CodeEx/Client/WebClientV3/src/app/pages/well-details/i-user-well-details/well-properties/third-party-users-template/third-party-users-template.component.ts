import { CommonModule } from '@angular/common';
import { Component, ViewChild } from '@angular/core';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzModalModule, NzModalService } from 'ng-zorro-antd/modal';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { ImportTemplateComponent } from './user-assignment/import-template/import-template.component';
import { ExportTemplateComponent } from './user-assignment/export-template/export-template.component';
import { UserListTemplateComponent } from './user-assignment/user-list-template/user-list-template.component';
import { CommonService } from 'src/app/services/common.service';
import { TemplateDisplayInformation } from 'src/app/models/TemplateDisplayInformation';
import { DraggableModalDirective } from '../../../../../directives/draggable-modal.directive';

@Component({
  selector: 'app-third-party-users-template',
  standalone: true,
  imports: [CommonModule, NzFormModule, NzButtonModule, NzModalModule, ImportTemplateComponent, ExportTemplateComponent, UserListTemplateComponent, DraggableModalDirective],
  templateUrl: './third-party-users-template.component.html',
  styleUrl: './third-party-users-template.component.less'
})

export class ThirdPartyUsersTemplateComponent {
  public isTransferValid: boolean = false;
  
  @ViewChild(UserListTemplateComponent) userListTemplate!: UserListTemplateComponent;
  
  public isUserListModalVisible: boolean = false;
  public isImportTemplateManagerModalVisible: boolean = false;
  public isExportTemplateManagerModalVisible: boolean = false;
  public isIFSImportTemplateManagerModalVisible: boolean = false;
  public isIFSExportTemplateManagerModalVisible: boolean = false;
  isDisabled: boolean = false;

  constructor(
    public _internalUserCommonService: InternalUserCommonService,
    public _commonService: CommonService,
    private modal: NzModalService
  ) { }

  ngOnInit() {
    //this.isDisabled = this._internalUserCommonService?.selectedWellDataForInternalUser?.LockedBy?.toLowerCase() !== this._commonService?.userInfo?.email?.toLowerCase();
    this.checkUIDisable();
    this._internalUserCommonService.triggerEventFrom3MWDTransfer.subscribe(data =>{
      this.isTransferValid = data;
    })
  }

  public checkUIDisable():boolean{
    let conDisabled = this._internalUserCommonService.isWellPropertiesLocked();
    if(conDisabled){
      this.isDisabled = true;
    }else{
      this.isDisabled = false;
    }
    return conDisabled;
  }

  public showImportTemplateManagerModal(): void {
    this.isImportTemplateManagerModalVisible = true;
  }
  public closeImportTemplateManagerModal(): void {
    this.isImportTemplateManagerModalVisible = false;

    if (this._internalUserCommonService.importTemplateDisplayInformation) {
      this._internalUserCommonService.importTemplateDisplayInformation.forEach(template => {
        template.isTemplateNameChecked = false;
      });
    }

    this._internalUserCommonService.selectedImportTemplateData = new TemplateDisplayInformation();
  }

public assignSelectedImportTemplate(): void {
  this.isImportTemplateManagerModalVisible = false;

  const currentTemplateId = this._internalUserCommonService.selectedWellDataForInternalUser.ImportTemplateId;
  const selectedId = this._internalUserCommonService.selectedImportTemplateData?.Id || null;
  
  if (currentTemplateId !== selectedId) {
    if (!selectedId) {
      this._internalUserCommonService.selectedWellDataForInternalUser.ImportTemplateId = null;
      this._internalUserCommonService.selectedWellDataForInternalUser.ImportTemplateName = '';
    } else {
      this._internalUserCommonService.selectedWellDataForInternalUser.ImportTemplateId = selectedId;
      this._internalUserCommonService.selectedWellDataForInternalUser.ImportTemplateName = this._internalUserCommonService.selectedImportTemplateData.TemplateName;
    }
    this._internalUserCommonService.wellModifiedStatus(this._internalUserCommonService.selectedWellDataForInternalUser.Id, true);
  }

  // Clear the selection after assignment
  if (this._internalUserCommonService.importTemplateDisplayInformation) {
    this._internalUserCommonService.importTemplateDisplayInformation.forEach(template => {
      template.isTemplateNameChecked = false;
    });
  }
  this._internalUserCommonService.selectedImportTemplateData = new TemplateDisplayInformation();
}

public assignSelectedExportTemplate(): void {
  this.isExportTemplateManagerModalVisible = false;

  const currentTemplateId = this._internalUserCommonService.selectedWellDataForInternalUser.ExportTemplateId;
  const selectedId = this._internalUserCommonService.selectedExportTemplateData?.Id || null;

  if (currentTemplateId !== selectedId) {
    if (!selectedId) {
      this._internalUserCommonService.selectedWellDataForInternalUser.ExportTemplateId = null;
      this._internalUserCommonService.selectedWellDataForInternalUser.ExportTemplateName = '';
    } else {
      this._internalUserCommonService.selectedWellDataForInternalUser.ExportTemplateId = selectedId;
      this._internalUserCommonService.selectedWellDataForInternalUser.ExportTemplateName = this._internalUserCommonService.selectedExportTemplateData.TemplateName;
    }
    this._internalUserCommonService.wellModifiedStatus(this._internalUserCommonService.selectedWellDataForInternalUser.Id, true);
  }
}

  public showExportTemplateManagerModal(): void {
    this.isExportTemplateManagerModalVisible = true;
  }

  public closeExportTemplateManagerModal(): void {
    this.isExportTemplateManagerModalVisible = false;

    if (this._internalUserCommonService.exportTemplateDisplayInformation) {
      this._internalUserCommonService.exportTemplateDisplayInformation.forEach(template => {
        template.isTemplateNameChecked = false;
      });
    }

    this._internalUserCommonService.selectedExportTemplateData = new TemplateDisplayInformation();
  }

  public showIFSImportTemplateManagerModal(): void {
    this.isIFSImportTemplateManagerModalVisible = true;
  }

  public closeIFSImportTemplateManagerModal(): void {
    this.isIFSImportTemplateManagerModalVisible = false;

    if (this._internalUserCommonService.importTemplateDisplayInformation) {
      this._internalUserCommonService.importTemplateDisplayInformation.forEach(template => {
        template.isTemplateNameChecked = false;
      });
    }

    this._internalUserCommonService.selectedImportTemplateData = new TemplateDisplayInformation();
  }

  public assignSelectedIFSImportTemplate(): void {
    this.isIFSImportTemplateManagerModalVisible = false;

    const currentTemplateId = this._internalUserCommonService.selectedWellDataForInternalUser.IFSImportTemplateId;
    const selectedId = this._internalUserCommonService.selectedImportTemplateData?.Id || null;

    if (currentTemplateId !== selectedId) {
      if (!selectedId) {
        this._internalUserCommonService.selectedWellDataForInternalUser.IFSImportTemplateId = null;
        this._internalUserCommonService.selectedWellDataForInternalUser.IFSImportTemplateName = '';
      } else {
        this._internalUserCommonService.selectedWellDataForInternalUser.IFSImportTemplateId = selectedId;
        this._internalUserCommonService.selectedWellDataForInternalUser.IFSImportTemplateName = this._internalUserCommonService.selectedImportTemplateData.TemplateName;
      }
      this._internalUserCommonService.wellModifiedStatus(this._internalUserCommonService.selectedWellDataForInternalUser.Id, true);
    }

    // Clear the selection after assignment
    if (this._internalUserCommonService.importTemplateDisplayInformation) {
      this._internalUserCommonService.importTemplateDisplayInformation.forEach(template => {
        template.isTemplateNameChecked = false;
      });
    }
    this._internalUserCommonService.selectedImportTemplateData = new TemplateDisplayInformation();
  }

  public showIFSExportTemplateManagerModal(): void {
    this.isIFSExportTemplateManagerModalVisible = true;
  }

  public closeIFSExportTemplateManagerModal(): void {
    this.isIFSExportTemplateManagerModalVisible = false;

    if (this._internalUserCommonService.exportTemplateDisplayInformation) {
      this._internalUserCommonService.exportTemplateDisplayInformation.forEach(template => {
        template.isTemplateNameChecked = false;
      });
    }

    this._internalUserCommonService.selectedExportTemplateData = new TemplateDisplayInformation();
  }

  public assignSelectedIFSExportTemplate(): void {
    this.isIFSExportTemplateManagerModalVisible = false;

    const currentTemplateId = this._internalUserCommonService.selectedWellDataForInternalUser.IFSExportTemplateId;
    const selectedId = this._internalUserCommonService.selectedExportTemplateData?.Id || null;

    if (currentTemplateId !== selectedId) {
      if (!selectedId) {
        this._internalUserCommonService.selectedWellDataForInternalUser.IFSExportTemplateId = null;
        this._internalUserCommonService.selectedWellDataForInternalUser.IFSExportTemplateName = '';
      } else {
        this._internalUserCommonService.selectedWellDataForInternalUser.IFSExportTemplateId = selectedId;
        this._internalUserCommonService.selectedWellDataForInternalUser.IFSExportTemplateName = this._internalUserCommonService.selectedExportTemplateData.TemplateName;
      }
      this._internalUserCommonService.wellModifiedStatus(this._internalUserCommonService.selectedWellDataForInternalUser.Id, true);
    }

    // Clear the selection after assignment
    if (this._internalUserCommonService.exportTemplateDisplayInformation) {
      this._internalUserCommonService.exportTemplateDisplayInformation.forEach(template => {
        template.isTemplateNameChecked = false;
      });
    }
    this._internalUserCommonService.selectedExportTemplateData = new TemplateDisplayInformation();
  }

  public showUserListModal(): void {
    if (this._internalUserCommonService.selectedWellDataForInternalUser.isWellUpdated) {
      this.showPendingChangesPopup();
    }
    else {
      this.isUserListModalVisible = true;
    }
  }

  public closeUserListModal(): void {
    this.isUserListModalVisible = false;
    this._internalUserCommonService.selectedUsersListForAssignment = []
  }

  public submitAssociateUserFor3MWD() {
    this.isUserListModalVisible = false;
    this._internalUserCommonService.associateUserFor3MWD()
  }

  showPendingChangesPopup() {
    this.modal.info({
      nzTitle: 'Max Survey',
      nzContent: 'There are pending changes in the well, Please Save the Well and try again.',
      nzOkText: 'OK',
    });
  }

     confirmRemoveUserAssociation(): void {
    this.modal.confirm({
      nzTitle: 'MaxSurvey',
      nzContent: 'Are you sure Do you want to remove 3MWD User Association for this well?',
      nzOkText: 'Yes',
      nzCancelText: 'No',
      nzOnOk: () => this._internalUserCommonService.removeUserAssociation()
    });
  }

}
