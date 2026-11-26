import { CommonModule } from '@angular/common';
import { Component, HostListener } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzModalService } from 'ng-zorro-antd/modal';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { MxSASAModeEnum } from 'src/app/enums/MxSASAModeEnum';
import { MxSASAStatusEnum } from 'src/app/enums/MxSASAStatusEnum';
import { EnumKeyValueListPipe } from 'src/app/pipes/enum-key-value.pipe';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { CommunicationService } from 'src/app/services/communication.service';
import * as pako from 'pako';

@Component({
  selector: 'app-asa',
  standalone: true,
  imports: [CommonModule, NzFormModule, NzInputModule, NzSelectModule, FormsModule, EnumKeyValueListPipe, NzButtonModule],
  providers: [],
  templateUrl: './asa.component.html',
  styleUrl: './asa.component.less'
})

export class AsaComponent {

  public asaModeEnum = MxSASAModeEnum;
  public ASAStatus = MxSASAStatusEnum;
  public asaErrorMessage: string | null = null;
  private _pendingASAMode: any;
  private currentWellId: string | null = null;

  get selectedASAMode(): any {
    const wellId = this._internalUserCommonService.selectedWellDataForInternalUser?.Id;
    if (wellId !== this.currentWellId) {
      this.currentWellId = wellId;
      this._pendingASAMode = null;
    }

    if (this._pendingASAMode !== undefined && this._pendingASAMode !== null) {
      return this._pendingASAMode;
    }
    return this._internalUserCommonService.selectedWellDataForInternalUser?.ASAMode;
  }

  set selectedASAMode(value: any) {
    this._pendingASAMode = value;
    // Update the well object immediately so the header reflects the change
    if (this._internalUserCommonService.selectedWellDataForInternalUser) {
      this._internalUserCommonService.selectedWellDataForInternalUser.ASAMode = value;
    }
  }

  constructor(
    public _internalUserCommonService: InternalUserCommonService,
    private modal: NzModalService,
    private _communicationService: CommunicationService
  ) { }

  ngOnInit() {
    this._pendingASAMode = null;
    this.currentWellId = this._internalUserCommonService.selectedWellDataForInternalUser?.Id;
  }

  applyAndReset() {
    if (this._internalUserCommonService.selectedWellDataForInternalUser.isWellUpdated) {
      this.showPendingChangesPopup();
    }
    else {
      // CRITICAL FIX: Capture the intended ASAMode BEFORE any modifications to the well object
      // to prevent the getter from reading a modified value when well switching occurs
      const intendedASAMode = this.selectedASAMode;

      if (this._internalUserCommonService.selectedWellDataForInternalUser.isAddToDashboardBtnDisable) {
        this._internalUserCommonService.selectedWellDataForInternalUser.ASAMode = MxSASAModeEnum.OFF;
      }
      
      let maxSessionCount: number = Number(this._internalUserCommonService.selectedWellDataForInternalUser.ASASessionCount) || 1;

      this._internalUserCommonService.selectedWellDataForInternalUser.ASASessionCount = maxSessionCount;

      if (this._internalUserCommonService.selectedWellDataForInternalUser.ASAStatusEnum === MxSASAStatusEnum.SuspendedSessionExpired) {
        this._internalUserCommonService.selectedWellDataForInternalUser.ASAStatusEnum = MxSASAStatusEnum.NA;
      }

      if (maxSessionCount > 10) {
        this.showInfoPopup();
        this._internalUserCommonService.selectedWellDataForInternalUser.ASASessionCount = null;
        return;
      }
      if (maxSessionCount >= 1 && maxSessionCount <= 10) {
        this.asaErrorMessage = null;
        this.updateASALeft();
      } else {
        this.showInfoPopup();
        this._internalUserCommonService.selectedWellDataForInternalUser.ASASessionCount = null;
        return;
      }

      this._internalUserCommonService.selectedWellDataForInternalUser.ASAMode = intendedASAMode;
      
      // Prepare payload for ASA Reset API
      const asaResetPayload = {
        Well: null,
        ASASessionCount: this._internalUserCommonService.selectedWellDataForInternalUser.ASASessionCount,
        ASAMode: this._internalUserCommonService.selectedWellDataForInternalUser.ASAMode,
        WellId: this._internalUserCommonService.selectedWellDataForInternalUser.Id,
        NewClient: true
      };
      
      // Convert payload to JSON string and compress using pako
      const jsonString = JSON.stringify(asaResetPayload);
      const zipped = pako.gzip(jsonString);
      
      // Create FormData with compressed data as Blob
      const formData = new FormData();
      formData.append('asaReset', new Blob([zipped]));
      
      // Call the Reset ASA Session API
      this._communicationService.resetASASession(formData).subscribe(
        (response: any) => {
          if (response && response.Success) {
          } else {
            console.error('ASA Session reset failed', response);
          }
        },
        (error) => {
          console.error('Error resetting ASA Session', error);
          this._internalUserCommonService.errorHandeling(error);
        }
      );
    }

  }
  updateASALeft() {
    const asaMode = this._internalUserCommonService.selectedWellDataForInternalUser.ASAMode;
    const maxSessionCount = this._internalUserCommonService.selectedWellDataForInternalUser.ASASessionCount;
    this._internalUserCommonService.selectedWellDataForInternalUser.ASAStatusEnum = MxSASAStatusEnum.NA;
    if (asaMode === this._internalUserCommonService.ASAModeEnum.OFF) {
      this._internalUserCommonService.selectedWellDataForInternalUser.ASAPendingSessionCount = maxSessionCount;
    } else if (
      asaMode === this._internalUserCommonService.ASAModeEnum.Live ||
      asaMode === this._internalUserCommonService.ASAModeEnum.Simulation
    ) {
      this._internalUserCommonService.selectedWellDataForInternalUser.ASAPendingSessionCount = maxSessionCount;
    }
  }

  onInputChange(event: any): void {
    let value = event.target.value;
    value = value.replace(/\D/g, '');
    if (value.includes('.')) {
      value = value.replace('.', '');
    }
    this._internalUserCommonService.selectedWellDataForInternalUser.ASASessionCount = value;
  }

  showInfoPopup() {
    this.modal.info({
      nzTitle: 'Max Survey',
      nzContent: 'The ASA Max Session count is invalid. Please enter a value between 1 and 10.',
      nzOkText: 'OK',
    });
  }

  showPendingChangesPopup() {
    this.modal.info({
      nzTitle: 'Max Survey',
      nzContent: 'There are pending changes in the well, Please Save the Well and try again.',
      nzOkText: 'OK',
    });
  }

  // Display 0 for ASA Left when ASA Mode is OFF or Simulation
  get asaLeftDisplayValue(): number {
    const asaMode = this._internalUserCommonService.selectedWellDataForInternalUser.ASAMode;
    if (asaMode === MxSASAModeEnum.OFF || asaMode === MxSASAModeEnum.Simulation) {
      return 0;
    }
    return this._internalUserCommonService.selectedWellDataForInternalUser.ASAPendingSessionCount;
  }

  // ================== CONTEXT MENU LOGIC ==================
  contextMenuVisible = false;
  contextMenuPosition = { x: 0, y: 0 };
  currentInput: HTMLInputElement | null = null;

@HostListener('document:click')
hideMenu() {
  this.contextMenuVisible = false;
}

onRightClick(event: MouseEvent) {
  event.preventDefault();
  const input = (event.target as HTMLElement).closest('input') as HTMLInputElement | null;
  if (!input) return;
  this.currentInput = input;
  this.contextMenuPosition = { x: event.clientX, y: event.clientY };
  this.contextMenuVisible = true;
}

cutText() {
  if (!this.currentInput) return;
  navigator.clipboard.writeText(this.currentInput.value);
  this.currentInput.value = '';
  this.currentInput.dispatchEvent(new Event('input'));
  this.contextMenuVisible = false;
}

copyText() {
  if (!this.currentInput) return;
  navigator.clipboard.writeText(this.currentInput.value);
  this.contextMenuVisible = false;
}

async pasteText() {
  if (!this.currentInput) return;
  this.currentInput.value = await navigator.clipboard.readText();
  this.currentInput.dispatchEvent(new Event('input'));
  this.contextMenuVisible = false;
}

}
