import { Injectable, EventEmitter, inject } from '@angular/core';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { Well } from '../models/Well';
import { SaveWellService } from './save-well.service';

@Injectable({
  providedIn: 'root',
})
export class WellConfigService {
  
  public isModified: boolean = false;
  public selectedWellDataForInternalUser: Well;
  public sacredWell: Well;
  public modelService: any;
  public customRestoreMessage?: string;
  
  // Callback function to call the original saveWell method
  private originalSaveWellCallback: () => void;
  
  // Event emitters - will be set by InternalUserCommonService
  public isSurveyUpdated: EventEmitter<boolean>;
  public isChartDataUpdated: EventEmitter<boolean>;

  constructor(
    private _notification: NzNotificationService,
    private _saveWellService: SaveWellService
  ) {}

  // Main method to check modifications and handle save with three-button modal
  checkModificationsAndSave(
    selectedWell: Well, 
    sacredWell: Well, 
    originalSaveWellCallback: () => void, 
    modalService: any, 
    checkRuns: boolean = true, 
    customRestoreMessage?: string,
    isSurveyUpdated?: EventEmitter<boolean>,
    isChartDataUpdated?: EventEmitter<boolean>
  ) {
    this.selectedWellDataForInternalUser = selectedWell;
    this.sacredWell = sacredWell;
    this.originalSaveWellCallback = originalSaveWellCallback;
    this.modelService = modalService;
    this.customRestoreMessage = customRestoreMessage;
    
    // Use passed event emitters if provided (from InternalUserCommonService)
    if (isSurveyUpdated) {
      this.isSurveyUpdated = isSurveyUpdated;
    }
    if (isChartDataUpdated) {
      this.isChartDataUpdated = isChartDataUpdated;
    }
    
    if (checkRuns) {
      this.checkEmptyRunsAndSave();
    } else {
      this.saveWell();
    }
  }

  checkEmptyRunsAndSave() {
    const well = this.selectedWellDataForInternalUser;
    if (!well?.Runs || well.Runs.length === 0) {
      this.showEmptyRunsModal();
    } else {
      this.saveWell();
    }
  }

  showEmptyRunsModal() {
    const modal = this.modelService.create({
      nzTitle: 'ERROR - EMPTY RUNS',
      nzContent: `Well doesn’t contain any runs. Are you sure you want to save the well?`,
      nzFooter: [
        {
          label: 'Yes',
          type: 'primary',
          onClick: () => {
            modal.destroy();
            this.showSecondEmptyRunsModal();
          }
        },
        {
          label: 'No',
          onClick: () => {
            modal.destroy();
            this.showRestoreStateModal();
          }
        }
      ]
    });
  }

  showSecondEmptyRunsModal() {
    const modal = this.modelService.create({
      nzTitle: 'ERROR - EMPTY RUNS',
      nzContent: `Saving well without runs cannot be recovered, please confirm if you want to proceed further?`,
      nzFooter: [
        {
          label: 'Yes',
          type: 'primary',
          onClick: () => {
            modal.destroy();
            //this.downloadWellBackup();
            this.saveWell();
          }
        },
        {
          label: 'No',
          onClick: () => {
            modal.destroy();
            this.showRestoreStateModal();
          }
        }
      ]
    });
  }

  showRestoreStateModal() {
    const message = this.customRestoreMessage || 
      `The database has been changed for this Well after your last Get from the server. Please close the Well and re-open the Well to save the Well.<br/><br/>Please note that the pending changes will not be saved.<br/><br/>PLEASE CLOSE WELL AND OPEN AGAIN TO RESTORE STATE`;
    this.modelService.info({
      nzTitle: 'Error Saving Well',
      nzContent: message,
      nzOkText: 'OK',
      nzWidth: 500
    });
  }

  downloadWellBackup() {
    try {
      const sanitizedFileName = this.sacredWell.Name?.replace(/\s+/g, '_') || 'well_backup';
      const jsonBlob = new Blob([this._saveWellService.stringifyWithCircularReferences(this.sacredWell)], {
        type: 'application/json',
      });
      const downloadLink = document.createElement('a');
      downloadLink.href = window.URL.createObjectURL(jsonBlob);
      downloadLink.download = `${sanitizedFileName}_backup.json`;
      document.body.appendChild(downloadLink);
      downloadLink.click();
      document.body.removeChild(downloadLink);
      this._notification.success('', `Backup downloaded: ${sanitizedFileName}_backup.json`, {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 3000,
      });
    } catch (error) {
      console.error('Error downloading well backup:', error);
      this._notification.error('', 'Failed to download well backup', {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 3000,
      });
    }
  }

  // Your exact saveWell implementation
  saveWell() {
    const well = this.selectedWellDataForInternalUser;
    const rawSurveys = well.AllRawSurveys || [];
    const correctedSurveys = this.sacredWell.AllCorrectedSurveys || [];
    let modifiedCorrectedSurveys = well.AllCorrectedSurveys || [];

    const allCorrect = well.AllCorrectedSurveys || [];
    let originalCorrectedSurveys = correctedSurveys || [];
    
    if (!originalCorrectedSurveys?.length && well.AllCorrectedSurveys?.length) {
      // Case 1️⃣ : Original corrected empty → compare with Raw
      this.isModified = this.compareGsBsWithRawSurveys(rawSurveys, correctedSurveys);
      modifiedCorrectedSurveys = well.AllCorrectedSurveys;
    } else {
      // Case 2️⃣ : Compare modified corrected vs original corrected
      this.isModified = this.compareGsBsInCorrectedSurveys(
        modifiedCorrectedSurveys,
        originalCorrectedSurveys
      );
    }
    
    if (!originalCorrectedSurveys?.length && well.AllCorrectedSurveys?.length) {
      // Case 1️⃣ : Original corrected empty → compare with Raw
      this.isModified = this.compareGsBsWithRawSurveys(rawSurveys, correctedSurveys);
      modifiedCorrectedSurveys = well.AllCorrectedSurveys;
    } else {
      // Case 2️⃣ : Compare modified corrected vs original corrected
      this.isModified = this.compareGsBsInCorrectedSurveys(
        modifiedCorrectedSurveys,
        originalCorrectedSurveys
      );
    }

    if (this.isModified) {
      const modal = this.modelService.create({
        nzTitle: 'Warning',
        nzContent: `
          Depth, Gs, Bs, and/or Sag Inc has been edited for one or more surveys.<br>
          The user modified cells are shaded with blue background.<br>
          Are you sure you wish to save?
        `,
        nzFooter: [
          {
            label: 'Yes',
            type: 'primary',
            onClick: () => {
              // Call the original saveWell method from internal-common-service
              if (this.originalSaveWellCallback) {
                this.originalSaveWellCallback();
              }
              modal.destroy();
            }
          },
          {
            label: 'No',
            onClick: () => {
              this.RestoreOriginalGsBsValues();
              modal.destroy();
            }
          },
          {
            label: 'Cancel',
            onClick: () => {
              modal.destroy();
            }
          }
        ]
      });
    } else {
      // If no modifications, directly call the original saveWell method
      if (this.originalSaveWellCallback) {
        this.originalSaveWellCallback();
      }
    }
  }

  RestoreOriginalGsBsValues() {
    let modifiedCorrectedSurveys = this.selectedWellDataForInternalUser.AllCorrectedSurveys || [];
    let originalCorrectedSurveys = this.sacredWell.AllCorrectedSurveys || [];
    
    for (const modifiedSurvey of modifiedCorrectedSurveys) {
      // Find the corresponding original survey by Id (more reliable than Depth since Depth can be modified)
      const originalSurvey = originalCorrectedSurveys.find(
        (orig) => orig.Id === modifiedSurvey.Id
      );
      
      if (originalSurvey) {
        // Restore the original values
        modifiedSurvey.Depth = originalSurvey.Depth;
        modifiedSurvey.Gx = originalSurvey.Gx;
        modifiedSurvey.Gy = originalSurvey.Gy;
        modifiedSurvey.Gz = originalSurvey.Gz;
        modifiedSurvey.Bx = originalSurvey.Bx;
        modifiedSurvey.By = originalSurvey.By;
        modifiedSurvey.Bz = originalSurvey.Bz;
        if (originalSurvey.SagInclination !== undefined) {
          modifiedSurvey.SagInclination = originalSurvey.SagInclination;
        }
        if (originalSurvey.SagInc !== undefined) {
          modifiedSurvey.SagInc = originalSurvey.SagInc;
        }
      }
    }
    
    // Also update the AllRawSurveys if they have CorrectedSurvey references
    const rawSurveys = this.selectedWellDataForInternalUser.AllRawSurveys || [];
    const originalRawSurveys = this.sacredWell.AllRawSurveys || [];
    
    for (const rawSurvey of rawSurveys) {
      if (rawSurvey.CorrectedSurvey) {
        // Find by Id (more reliable than Depth since Depth can be modified)
        const originalRaw = originalRawSurveys.find(
          (orig) => orig.Id === rawSurvey.Id
        );
        
        if (originalRaw && originalRaw.CorrectedSurvey) {
          // Restore corrected survey values
          rawSurvey.CorrectedSurvey.Depth = originalRaw.CorrectedSurvey.Depth;
          rawSurvey.CorrectedSurvey.Gx = originalRaw.CorrectedSurvey.Gx;
          rawSurvey.CorrectedSurvey.Gy = originalRaw.CorrectedSurvey.Gy;
          rawSurvey.CorrectedSurvey.Gz = originalRaw.CorrectedSurvey.Gz;
          rawSurvey.CorrectedSurvey.Bx = originalRaw.CorrectedSurvey.Bx;
          rawSurvey.CorrectedSurvey.By = originalRaw.CorrectedSurvey.By;
          rawSurvey.CorrectedSurvey.Bz = originalRaw.CorrectedSurvey.Bz;
          if (originalRaw.CorrectedSurvey.SagInclination !== undefined) {
            rawSurvey.CorrectedSurvey.SagInclination = originalRaw.CorrectedSurvey.SagInclination;
          }
          if (originalRaw.CorrectedSurvey.SagInc !== undefined) {
            rawSurvey.CorrectedSurvey.SagInc = originalRaw.CorrectedSurvey.SagInc;
          }
        }
      }
    }
    
    // Emit events to update the UI (only if emitters are injected)
    if (this.isSurveyUpdated) {
      this.isSurveyUpdated.emit(true);
    }
    if (this.isChartDataUpdated) {
      this.isChartDataUpdated.emit(true);
    }
  }

  compareGsBsWithRawSurveys(rawSurveys: any[], correctedSurveys: any[]): boolean {
    if (!rawSurveys?.length || !correctedSurveys?.length) return false;

    for (const corrected of correctedSurveys) {
      // Find by CorrectedSurvey Id to handle cases where Depth has been modified
      const raw = rawSurveys.find(
        (r) => r.CorrectedSurvey?.Id === corrected.Id
      );

      if (raw && raw.RunNo === corrected.RunNo) {
        if (
          !this.compareDouble(raw.Depth, corrected.Depth) ||
          !this.compareDouble(raw.Gx, corrected.Gx) ||
          !this.compareDouble(raw.Gy, corrected.Gy) ||
          !this.compareDouble(raw.Gz, corrected.Gz) ||
          !this.compareDouble(raw.Bx, corrected.Bx) ||
          !this.compareDouble(raw.By, corrected.By) ||
          !this.compareDouble(raw.Bz, corrected.Bz) ||
          !this.compareDouble(raw.SagInclination ?? raw.SagInc, corrected.SagInclination ?? corrected.SagInc)
        ) {
          return true;
        }
      }
    }
    return false;
  }

  compareGsBsInCorrectedSurveys(modified: any[], original: any[]): boolean {
    if (!modified?.length || !original?.length) return false;

    for (let i = 0; i < modified.length; i++) {
      const mod = modified[i];
      // Find by Id to handle cases where Depth has been modified
      const orig = original.find(
        (o) => o.Id === mod.Id
      );

      if (!orig) continue;

      if (
        !this.compareDouble(orig.Depth, mod.Depth) ||
        !this.compareDouble(orig.Gx, mod.Gx) ||
        !this.compareDouble(orig.Gy, mod.Gy) ||
        !this.compareDouble(orig.Gz, mod.Gz) ||
        !this.compareDouble(orig.Bx, mod.Bx) ||
        !this.compareDouble(orig.By, mod.By) ||
        !this.compareDouble(orig.Bz, mod.Bz) ||
        !this.compareDouble(orig.SagInclination ?? orig.SagInc, mod.SagInclination ?? mod.SagInc)
      ) {
        return true;
      }
    }
    return false;
  }

  compareDouble(a: number, b: number, tolerance: number = 0.000001): boolean {
    // If both are null/undefined, they are equal
    if (a == null && b == null) return true;
    
    // If one is null and the other is not, they are different
    if (a == null || b == null) return false;
    
    return Math.abs(a - b) < tolerance;
  }

  // Method to set the modal service
  setModalService(modalService: any) {
    this.modelService = modalService;
  }

  // Method to set well data
  setWellData(selectedWell: Well, sacredWell: Well) {
    this.selectedWellDataForInternalUser = selectedWell;
    this.sacredWell = sacredWell;
  }
}
