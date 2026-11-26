import { CommonModule } from '@angular/common';
import { Component, OnInit, OnDestroy, HostListener } from '@angular/core';
import { ReactiveFormsModule, UntypedFormBuilder, UntypedFormGroup } from '@angular/forms';
import { Subject, Subscription, takeUntil } from 'rxjs';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';

@Component({
  selector: 'app-qc-limits',
  standalone: true,
  imports: [CommonModule, NzFormModule, NzCheckboxModule, NzInputModule, NzCheckboxModule, ReactiveFormsModule],
  templateUrl: './qc-limits.component.html',
  styleUrl: './qc-limits.component.less'
})

export class QcLimitsComponent implements OnInit, OnDestroy {

  public validateQCLimitsForm: UntypedFormGroup;
  previousValues: { [key: string]: any } = {};
  public isStaticQCEnabled: boolean = true;
  private wellSavedSubscription: Subscription = new Subscription();
  private destroy$ = new Subject<void>();

  constructor(private fb: UntypedFormBuilder, public _internalUserCommonService: InternalUserCommonService) {
    this.validateQCLimitsForm = this.initAddWellForm();
    this.isStaticQCEnabled = this._internalUserCommonService.selectedWellDataForInternalUser?.IsEnableStaticQc ?? true;
  }

  ngOnInit(): void {
    this._internalUserCommonService.isSurveyUpdated
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => {
        this.loadQCLimitsData();
      });

    setTimeout(() => {
      this.formatDecimalValues();
    }, 100);

    this.wellSavedSubscription = this._internalUserCommonService.isWellSaved
      .pipe(takeUntil(this.destroy$))
      .subscribe((isSaved) => {
        if (isSaved) {
          setTimeout(() => {
            this.formatDecimalValues();
          }, 200);
        }
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
    if (this.wellSavedSubscription) {
      this.wellSavedSubscription.unsubscribe();
    }
  }



  private loadQCLimitsData(): void {
    this.validateQCLimitsForm = this.initAddWellForm();
    this.isStaticQCEnabled = this._internalUserCommonService.selectedWellDataForInternalUser?.IsEnableStaticQc ?? true;
    setTimeout(() => {
      this.formatDecimalValues();
    }, 100);
  }

  private formatDecimalValues(): void {
    // Format decimal values when the page loads
    const wellData = this._internalUserCommonService.selectedWellDataForInternalUser;
    if (wellData) {
      this.formatToDecimal('GtQcLimit', 4);
      this.formatToDecimal('DipQcLimit', 3);
      this.formatToDecimal('LowAzimuthQcLimit', 2);
      this.formatToDecimal('HighAzimuthQcLimit', 2);
    }
  }

  // Public method that can be called after saving to reformat decimals
  public refreshDecimalFormatting(): void {
    this.formatDecimalValues();
  }
  public initAddWellForm() {
  const isLocked = this._internalUserCommonService.isWellPropertiesLocked();
  const isStaticQcValue = this._internalUserCommonService.selectedWellDataForInternalUser?.IsEnableStaticQc ?? true;

  return this.fb.group({
    // GtQcLimit: [this._internalUserCommonService.selectedWellDataForInternalUser?.GtQcLimit],
    GtQcLimit: [{ value: this.formatNumber(this._internalUserCommonService.selectedWellDataForInternalUser?.GtQcLimit, 4), disabled: isLocked }],
    BtDipQcLimit: [{ value: this._internalUserCommonService.selectedWellDataForInternalUser?.BtDipQcLimit, disabled: isLocked }],
    BtQcLimit: [{ value: this._internalUserCommonService.selectedWellDataForInternalUser?.BtQcLimit, disabled: isLocked }],
    LowAzimuthQcLimit: [{ value: this._internalUserCommonService.selectedWellDataForInternalUser?.LowAzimuthQcLimit, disabled: isLocked }],
     // DipQcLimit: [this._internalUserCommonService.selectedWellDataForInternalUser?.DipQcLimit],
    DipQcLimit: [{ value: this.formatNumber(this._internalUserCommonService.selectedWellDataForInternalUser?.DipQcLimit, 3), disabled: isLocked }],
    HighAzimuthQcLimit: [{ value: this._internalUserCommonService.selectedWellDataForInternalUser?.HighAzimuthQcLimit, disabled: isLocked }],
    IsEnableStaticQc: [{ value: isStaticQcValue, disabled: isLocked }]
  });
}

  // public checkUIDisable():boolean{
  //   let conDisabled = this._internalUserCommonService.isWellPropertiesLocked();
  //   if(conDisabled){
  //     this.validateQCLimitsForm.disable();
  //   }else{
  //     this.validateQCLimitsForm.enable();
  //   }
  //   return conDisabled;
  // }

  onEnableStaticQCChange() {
    const enableStaticQC = this.validateQCLimitsForm.get('IsEnableStaticQc');
    this.isStaticQCEnabled = enableStaticQC?.value ?? true;
    
    // Update the well data
    this._internalUserCommonService.selectedWellDataForInternalUser.IsEnableStaticQc = this.isStaticQCEnabled;
    this._internalUserCommonService.updateEditedWellStatus();
    
    if (this.isStaticQCEnabled) {
      this.validateQCLimitsForm.get('BtDipQcLimit')?.enable();
      this.validateQCLimitsForm.get('BtQcLimit')?.enable();
      this.validateQCLimitsForm.get('GtQcLimit')?.enable();
      this.validateQCLimitsForm.get('LowAzimuthQcLimit')?.enable();
      this.validateQCLimitsForm.get('DipQcLimit')?.enable();
      this.validateQCLimitsForm.get('HighAzimuthQcLimit')?.enable();
    } else {
      this.validateQCLimitsForm.get('GtQcLimit')?.disable();
      this.validateQCLimitsForm.get('BtDipQcLimit')?.disable();
      this.validateQCLimitsForm.get('BtQcLimit')?.disable();
      this.validateQCLimitsForm.get('LowAzimuthQcLimit')?.disable();
      this.validateQCLimitsForm.get('DipQcLimit')?.disable();
      this.validateQCLimitsForm.get('HighAzimuthQcLimit')?.disable();
    }
  }

  updateFormValue(formControlName: string) {
    this.validateQCLimitsForm[formControlName] = this.validateQCLimitsForm.controls[formControlName].value;
  }


  setDefaultIfEmpty(controlName: string) {
    const wellData = this._internalUserCommonService.selectedWellDataForInternalUser;
    if (wellData) {
      const currentValue = wellData[controlName];
      // If value is empty, null, undefined, or empty string, set to 0
      if (currentValue === null || currentValue === undefined || currentValue === '' || 
          (typeof currentValue === 'string' && currentValue.trim() === '')) {
        wellData[controlName] = 0;
      }
    }
  }


  formatToDecimal(controlName: string, decimal: number) {
    const wellData = this._internalUserCommonService.selectedWellDataForInternalUser;
    if (wellData && wellData[controlName] !== null && wellData[controlName] !== undefined && wellData[controlName] !== '') {
      const value = parseFloat(wellData[controlName]);
      if (!isNaN(value)) {
        wellData[controlName] = value.toFixed(decimal);
      }
    }
  }

   formatNumber(value: number, decimalPlaces: number): string {
    return new Intl.NumberFormat('en-US', {
        minimumFractionDigits: decimalPlaces,
        maximumFractionDigits: decimalPlaces
    }).format(value);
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
