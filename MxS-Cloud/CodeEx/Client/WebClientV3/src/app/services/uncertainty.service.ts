import { Injectable, Inject, OnInit, EventEmitter } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { OdisseusToolCodeParams } from '../models/Odisseus/OdisseusToolCodeParams';
import { OdisseusToolCodeSection } from '../models/Odisseus/OdisseusToolCodeSection';
import { InternalUserCommonService } from './internal-user-common.service';
import { CommunicationService } from './communication.service';
import { OdisseusToolCode } from '../models/Odisseus/OdisseusToolCode';
import { forkJoin } from 'rxjs';
import { MxSState } from 'src/app/enums/MxSState';
import { NzNotificationService } from 'ng-zorro-antd/notification';

@Injectable({
  providedIn: 'root',
})
export class UncertaintyService {
  public selectedToolcodeSection$ = new BehaviorSubject<any>(null);
  public emitToolCodeFileChange: EventEmitter<boolean> = new EventEmitter<boolean>();
  public EmitWellDataChange: EventEmitter<boolean> = new EventEmitter<boolean>();

  public toolCodeParams: Array<OdisseusToolCodeParams> = [];
  public toolcodeSection: Array<OdisseusToolCodeSection> = new Array<OdisseusToolCodeSection>();
  public selectedSection: OdisseusToolCodeSection = null;
  public selectedToolCodeParam: OdisseusToolCodeParams = null;

  public toolCodeFiles: Array<OdisseusToolCode> = [];
  public selectedToolCodeFile: OdisseusToolCode = null;
  public toolcodeParamMap: { [toolCodeFileId: string]: any[] } = {};
  constructor(
    public _internalUserCommonService: InternalUserCommonService,
    public _communicationService: CommunicationService,
    private _notification: NzNotificationService,
  ) {
    this.getToolCodeFiles();
    this._internalUserCommonService.isUncertaintySectionUpdated.subscribe(data => {
      this.updateWellData();
    });
  }

  public getToolCodeFiles() {
  this._communicationService.GetallToolCodes().subscribe((data: any) => {
    if (data.Success && data.Data != null && data.Data.length > 0) {
      this.toolCodeFiles = [];
      const paramRequests = data.Data.map((item: any) => {
        this.toolCodeFiles.push(item);
        return this._communicationService.getToolCodeParmsById(item.Id);
      });
      
      forkJoin(paramRequests).subscribe({
        next: (responses: any[]) => {
          responses.forEach((getResponse, index) => {
            const toolCodeId = data.Data[index].Id;
            const toolCodeParams: OdisseusToolCodeParams[] = [];
            
            if (getResponse != null && 
                getResponse.Success && 
                getResponse.Data != null && 
                getResponse.Data.length > 0) {
              
              getResponse.Data.forEach((item: OdisseusToolCodeParams) => {
                item.FileId = toolCodeId;
                toolCodeParams.push(item);
              });
              this.toolcodeParamMap[toolCodeId] = toolCodeParams;
            }
          });
          
          if (this._internalUserCommonService.selectedWellDataForInternalUser?.OdisseusToolCodeSections?.length > 0) {
            this.setSelectedToolCodeFile();
          } else {
            this.selectedToolCodeFile = this.toolCodeFiles[0];
          }

          if (this.selectedToolCodeFile != null) {
            this.toolCodeParams = this.toolcodeParamMap[this.selectedToolCodeFile.Id];
            if (this.toolCodeParams && this.toolCodeParams.length > 0) {
              this.selectedToolCodeParam = this.toolCodeParams[0];
            }
            
            // this.uncertaintyForm.patchValue({
            //   ToolCodeFile: this.selectedToolCodeFile.Id,
            // }, { emitEvent: false });
            //this.onToolCodeSelect(this._internalUserCommonService.selectedWellDataForInternalUser.selectedToolCodeFile.Id);
            this.refreshToolCodeSections();
            this.emitToolCodeFileChange.emit(false);
          }
          this.selectLastSectionByDefault();
        },
        error: err => {
          console.error('Error fetching tool code parameters:', err);
          this._notification.error('Error', 'Failed to fetch tool code parameters');
        }
      });
    }
  });
  }

 updateWellData() {
  const wellData = this._internalUserCommonService.selectedWellDataForInternalUser;
  if (wellData?.OdisseusToolCodeSections?.length > 0) {
    if(this.toolCodeFiles && this.toolCodeFiles.length > 0){
      this.setSelectedToolCodeFile();
      // Update toolCodeParams and selectedToolCodeParam when switching wells
      if (this.selectedToolCodeFile) {
        this.toolCodeParams = this.toolcodeParamMap[this.selectedToolCodeFile.Id];
        if (this.toolCodeParams && this.toolCodeParams.length > 0) {
            this.selectedToolCodeParam = this.toolCodeParams[0];
        }
      }
      this.emitToolCodeFileChange.emit(true);
    }
    this.refreshToolCodeSections();
    this.selectLastSectionByDefault();
  } else {
    this.toolcodeSection = [];
    this.selectedSection = null;
    this.selectedToolcodeSection$.next(null);
  }
  this.EmitWellDataChange.emit(true);
    // this.emitToolCodeFileChange.emit(true);
}



private setSelectedToolCodeFile(): void {
  // To Set the Selected ToolCode file on reopening the saved well.
  if (this._internalUserCommonService.selectedWellDataForInternalUser?.OdisseusToolCodeSections?.length > 0 && 
      this.toolCodeFiles != null && 
      this.toolCodeFiles.length > 0) {
    
    const allToolCodeSectionForCurrentWell = this._internalUserCommonService.selectedWellDataForInternalUser.OdisseusToolCodeSections
      .filter(x => x.State !== 'Deleted' && !x.IsDeleted)
      .sort((a, b) => a.StartDepth - b.StartDepth);
    
    if (allToolCodeSectionForCurrentWell.length > 0 && 
        allToolCodeSectionForCurrentWell[0].OdisseusToolCodeParams != null) {
      
      const toolCodeParamFileId = allToolCodeSectionForCurrentWell[0].OdisseusToolCodeParams.FileId;
      
      // Iterate through the dictionary to find matching FileId
      for (const [key, value] of Object.entries(this.toolcodeParamMap)) {
        const matchFound = value.filter(c => c.FileId === toolCodeParamFileId);
        
        if (matchFound.length > 0) {
          const selectedToolCodeFileId = key;
          this.selectedToolCodeFile = this.toolCodeFiles.find(
            x => x.Id === selectedToolCodeFileId
          );
          break; // Exit loop once match is found
        }
      }
    } else {
      this.selectedToolCodeFile = this.toolCodeFiles[0];
    }
  } else {
    this.selectedToolCodeFile = this.toolCodeFiles[0];
  }
}

  private selectLastSectionByDefault(): void {
    const sections = this.toolcodeSection;
    if (sections && sections.length > 0) {
      const lastSection = sections[sections.length - 1];
      
      // Update the selection in the service
      this.selectedSection = lastSection;
      
      // Notify properties component
      this.selectedToolcodeSection$.next(lastSection);
    }
  }

  public refreshToolCodeSections() {
    if (this._internalUserCommonService.selectedWellDataForInternalUser) {
      //const selectedToolCodeFile = this._internalUserCommonService.selectedWellDataForInternalUser.selectedToolCodeFile;
      const toolCodeParams = this.toolcodeParamMap[this.selectedToolCodeFile.Id];
      if (this.selectedToolCodeFile && toolCodeParams && toolCodeParams.length) {
        const toolCodeNames = toolCodeParams
          .filter(param => param.FileId === this.selectedToolCodeFile?.Id)
          .map(param => param.ToolCodeName);

        const allToolCodeSectionsForCurrentWell =
          [...this._internalUserCommonService.selectedWellDataForInternalUser.OdisseusToolCodeSections.filter(
            section => section.State !== MxSState.Deleted
          ).sort((a, b) => a.StartDepth - b.StartDepth)];
        const filteredSections = allToolCodeSectionsForCurrentWell.filter(
          section =>
            toolCodeNames.includes(section.OdisseusToolCodeParams?.ToolCodeName) &&
            this.selectedToolCodeFile?.Id === section.OdisseusToolCodeParams?.FileId
        );
        this.toolcodeSection = filteredSections;
      }
    }
  }

}
