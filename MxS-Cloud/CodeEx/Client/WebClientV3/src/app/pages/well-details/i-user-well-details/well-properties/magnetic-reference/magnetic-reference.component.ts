import { CommonModule, DatePipe } from '@angular/common';
import { Component, HostListener, inject, OnInit, OnDestroy } from '@angular/core';
import { FormBuilder, FormsModule, ReactiveFormsModule, UntypedFormGroup, Validators } from '@angular/forms';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzCollapseModule } from 'ng-zorro-antd/collapse';
import { NzDatePickerModule } from 'ng-zorro-antd/date-picker';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { Subject, takeUntil } from 'rxjs';
import { MxSNorthReference } from 'src/app/enums/MxSNorthReference';
import { CalcMagValues } from 'src/app/models/CalcMagValues';
import { MagneticModel } from 'src/app/models/MagneticModel';
import { ResultObject } from 'src/app/models/ResultObject';
import { EnumKeyValueListPipe } from 'src/app/pipes/enum-key-value.pipe';
import { AlphabeticalSortPipe } from 'src/app/pipes/aplabatic-sort.pipe';
import { CommonService } from 'src/app/services/common.service';
import { CommunicationService } from 'src/app/services/communication.service';
import { JSONService } from 'src/app/services/default-json.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { NgZorroAntdModule } from 'src/app/shared-module/ng-zorro-antd.module';
import { DraggableModalDirective } from '../../../../../directives/draggable-modal.directive';

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

@Component({
  selector: 'app-magnetic-reference',
  standalone: true,
  imports: [CommonModule, NzFormModule, NzSelectModule, NzInputModule, NzCollapseModule, NzDatePickerModule, NzButtonModule, ReactiveFormsModule, NgZorroAntdModule, EnumKeyValueListPipe, AlphabeticalSortPipe, FormsModule, NzModalModule, DraggableModalDirective],
  providers: [DatePipe],
  templateUrl: './magnetic-reference.component.html',
  styleUrl: './magnetic-reference.component.less'
})

export class MagneticReferenceComponent implements OnInit, OnDestroy {

  public magModelData: any = [];
  public northReference = MxSNorthReference;
  Dip: string | number;
  MagneticDeclination: string | number;
  TotalCorrection: string | number;
  Declination: string | number;
  GridConvergence: string | number;
  BTotal: string | number;
  MagneticFieldStrength: string | number;
  MagneticDipAngle: string | number;
  public _jsonService = inject(JSONService)
  private destroy$ = new Subject<void>();
  constructor(public _internalUserCommonService: InternalUserCommonService, private _communicationService: CommunicationService, private fb: FormBuilder, private _notification: NzNotificationService, public _commonService: CommonService, private datePipe: DatePipe,

  ) {
    this.magneticModels();
    this.loadInitialData();
  }
  ngOnInit(): void {
    this.magneticModelForm = this.fb.group({
      MagneticModelName: ['', Validators.required],
      MagneticModelDescription: ['', Validators.required]
    });

    // Subscribe to well changes
    this._internalUserCommonService.isSurveyUpdated
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => {
        this.loadInitialData();
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  private loadInitialData(): void {
    const well = this._internalUserCommonService.selectedWellDataForInternalUser;
    
    this.Dip = this.formatValue(well.MagDip);
    this.MagneticDeclination = this.formatValue(well.MagneticDeclination);
    
    const totalCorrectionValue = well.TotalCorrection;
    if (totalCorrectionValue !== undefined && totalCorrectionValue !== null) {
      const numValue = typeof totalCorrectionValue === 'string' ? parseFloat(totalCorrectionValue) : totalCorrectionValue;
      this.TotalCorrection = !isNaN(numValue) ? numValue.toFixed(3) : '';
    } else {
      this.TotalCorrection = '';
    }
    
    const declinationValue = well.Declination;
    if (declinationValue !== undefined && declinationValue !== null) {
      const numValue = typeof declinationValue === 'string' ? parseFloat(declinationValue) : declinationValue;
      this.Declination = !isNaN(numValue) ? numValue.toFixed(3) : '';
    } else {
      this.Declination = '';
    }
    
    const gridConvergenceValue = well.GridConvergence;
    if (gridConvergenceValue !== undefined && gridConvergenceValue !== null) {
      const numValue = typeof gridConvergenceValue === 'string' ? parseFloat(gridConvergenceValue) : gridConvergenceValue;
      this.GridConvergence = !isNaN(numValue) ? numValue.toFixed(3) : '';
    } else {
      this.GridConvergence = '';
    }
    
    const magFieldStrength = well.MagFieldStrength;
    if (magFieldStrength !== undefined && magFieldStrength !== null) {
      const numValue = typeof magFieldStrength === 'string' ? parseFloat(magFieldStrength) : magFieldStrength;
      this.BTotal = !isNaN(numValue) ? numValue.toFixed(0) : '';
    } else {
      this.BTotal = '';
    }
    
    const bTotalValue = well.BTotal;
    if (bTotalValue !== undefined && bTotalValue !== null) {
      const numValue = typeof bTotalValue === 'string' ? parseFloat(bTotalValue) : bTotalValue;
      this.MagneticFieldStrength = !isNaN(numValue) ? numValue.toFixed(0) : '';
    } else {
      this.MagneticFieldStrength = '';
    }
    
    const dipValue = well.Dip;
    if (dipValue !== undefined && dipValue !== null) {
      const numValue = typeof dipValue === 'string' ? parseFloat(dipValue) : dipValue;
      this.MagneticDipAngle = !isNaN(numValue) ? numValue.toFixed(3) : '';
    } else {
      this.MagneticDipAngle = '';
    }
  }
  magneticModels() {
    if (this._internalUserCommonService.magneticModelInfo.length > 0) {
      this.magModelData = this._internalUserCommonService.magneticModelInfo.map(i => i.Id);
    }

    if (this._internalUserCommonService.selectedWellDataForInternalUser.MagneticDeclination === undefined) {
      this._internalUserCommonService.selectedWellDataForInternalUser.MagneticDeclination = 0;
    }

    if (this._internalUserCommonService.selectedWellDataForInternalUser.TotalCorrection === undefined) {
      this._internalUserCommonService.selectedWellDataForInternalUser.TotalCorrection = 0;
    }
  }

  async onCalculateMagValues() {
    let magValues: CalcMagValues = new CalcMagValues();
    magValues.ProjectionGridSystem = this._internalUserCommonService.selectedWellDataForInternalUser?.ProjectionGridSystem;
    magValues.MagneticModel = this._internalUserCommonService.selectedWellDataForInternalUser?.MagneticModel;
    magValues.MagneticCalcDate = this._internalUserCommonService.selectedWellDataForInternalUser?.MagneticCalcDate;
    magValues.Elevation = this._internalUserCommonService.selectedWellDataForInternalUser?.Elevation;
    magValues.Latitude = this._internalUserCommonService.selectedWellDataForInternalUser?.Latitude;
    magValues.Longitude = this._internalUserCommonService.selectedWellDataForInternalUser?.Longitude;
    magValues.Northing = this._internalUserCommonService.selectedWellDataForInternalUser?.Northing;
    magValues.Easting = this._internalUserCommonService.selectedWellDataForInternalUser?.Easting;

    const data: ResultObject = await this._communicationService.calculateMagValues(magValues).toPromise();
    if (data.Success) {
      let magValuesResult: CalcMagValues = data?.Data;
      if (data.Data != null) {
        this._internalUserCommonService.selectedWellDataForInternalUser.MagFieldStrength = Number(magValuesResult?.MagneticFieldStrength.toFixed())
        this._internalUserCommonService.selectedWellDataForInternalUser.MagDip = magValuesResult?.MagneticDipAngle;
        this._internalUserCommonService.selectedWellDataForInternalUser.MagneticDeclination = magValuesResult?.MagneticDeclination;

        // Update local component properties for UI binding
        this.BTotal = magValuesResult?.MagneticFieldStrength?.toFixed(0) ?? '';
        this.Dip = this.formatValue(magValuesResult?.MagneticDipAngle);
        this.MagneticDeclination = this.formatValue(magValuesResult?.MagneticDeclination);
      }
    }
  }

  private formatValue(value: any): string {
    if (value === undefined || value === null) return '';
    const numValue = typeof value === 'string' ? parseFloat(value) : value;
    return !isNaN(numValue) ? numValue : '';
  }

  convertToDecimal(value: string | number, decimal: number, propertyName: string, localProperty: string) {
    if (value) {
      let roundedValue;

      if (typeof value === 'string') {
        roundedValue = Number(parseFloat(value).toFixed(decimal));
      } else if (typeof value === 'number') {
        roundedValue = Number(value.toFixed(decimal));
      }

      this._internalUserCommonService.selectedWellDataForInternalUser[propertyName] = roundedValue;
      this[localProperty] = parseFloat(roundedValue).toFixed(decimal);

      this._internalUserCommonService.updateEditedWellStatus();
    }
  }

  sortData(sortKey: string, sortOrder: string) {
    this._jsonService.magneticModelInfo = [...this._jsonService.magneticModelInfo].sort((a, b) => {
      const valueA = a[sortKey];
      const valueB = b[sortKey];

      if (sortOrder === 'ascend') {
        return valueA > valueB ? 1 : valueA < valueB ? -1 : 0;
      } else if (sortOrder === 'descend') {
        return valueA < valueB ? 1 : valueA > valueB ? -1 : 0;
      }
      return 0;
    });
  }
  public magneticModelForm: UntypedFormGroup;
  private previouslySelFile: string = '';
  public uploadedFile: any;
  public magneticModel: MagneticModel = new MagneticModel();
  public selectedRowIndex: number | null = null;
  isVisibleTop = false;

  showModalTop(): void {
    this.isVisibleTop = true;
  }

  private saveMagneticModel(closeModal: boolean = false): void {
    // Validate form
    if (this.magneticModelForm.invalid) {
      Object.values(this.magneticModelForm.controls).forEach(control => {
        control.markAsDirty();
        control.updateValueAndValidity();
      });
      return;
    }

    // Get form values (these are the user's edited values)
    const modelName = this.magneticModelForm.get('MagneticModelName')?.value;
    const modelDescription = this.magneticModelForm.get('MagneticModelDescription')?.value;

    // Update magneticModel object with form values
    this.magneticModel.Name = modelName;
    this.magneticModel.Description = modelDescription;

    // Prepare FormData for API call (matching home component format)
    loadingServiceShow(1, 'addwellbtn', true, 'Uploading Magnetic Model');
    const formData = new FormData();
    formData.append('model', JSON.stringify(this.magneticModel));
    formData.append('file', this.uploadedFile);

    // Save to database
    this._communicationService.AddMagneticModel(formData)
      .pipe(takeUntil(this.destroy$))
      .subscribe(
      (data: ResultObject) => {
        loadingServiceHide('addwellbtn');
        if (data.Success) {
          this._notification.success('', 'Magnetic Model Uploaded Successfully', {
            nzClass: 'notification-class',
            nzPlacement: 'topRight',
            nzDuration: 2000,
          });

          // Refresh the magnetic models list from server
          this.refreshMagneticModelsList();

          // Reset for next upload
          this.magneticModel = new MagneticModel();
          this.uploadedFile = null;
          this.magneticModelForm.reset();

          if (closeModal) {
            this.isVisibleTop = false;
          }
        } else {
          if (!data.Success) {
            this._notification.error('', data._messages[0], {
              nzClass: 'notification-class',
              nzPlacement: 'topRight',
              nzDuration: 5000,
            });
          }
        }
      },
      err => {
        loadingServiceHide('addwellbtn');
        this._internalUserCommonService.errorHandeling(err);
      }
    );
  }

  private refreshMagneticModelsList(): void {
    this._communicationService.getMagneticModelsInfo()
      .pipe(takeUntil(this.destroy$))
      .subscribe((data: any) => {
      if (data.Success && data.Data) {
        this._jsonService.magneticModelInfo = Object.keys(data.Data).map(key => ({
          Id: key,
          value: data.Data[key]
        }));

        this._internalUserCommonService.magneticModelInfo = this._jsonService.magneticModelInfo;
      }
    }, (err) => {
      console.error('Error refreshing magnetic models list:', err);
    });
  }

  handleApplyTop(): void {
    // Save without closing the modal
    this.saveMagneticModel(false);
  }

  handleOkTop(): void {
    // Save and close the modal
    this.saveMagneticModel(true);
  }

  handleCancelTop(): void {
    this.isVisibleTop = false;
    this.magneticModelForm.reset();
    this.uploadedFile = null;
  }
  selectRow(index: number) {
    this.selectedRowIndex = index;
  }
  public reset(event) {
    event.target.value = ''
  }
  public checkFileExist(e) {
    if (e.target.value == '' && this.previouslySelFile != '') {
      e.target.setAttribute('title', this.previouslySelFile);
    }
  }
  uploadMagneticModel(event) {
    if (event.target.value == '') {
      return false;
    }
    let validExts = new Array('.dat', '.DAT');
    let fileExt = event.target.value;
    fileExt = fileExt.substring(fileExt.lastIndexOf('.'));
    if (validExts.indexOf(fileExt) < 0) {
      this._notification.error('', 'Invalid file selected, valid files are of ' +
        validExts.toString() + ' file.', {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 2000,
      });
      event.target.value = '';
      return false;
    }
    else {
      this.uploadedFile = event.target.files[0];
      this.updateFileNameAndDescription(this.uploadedFile.name);
    }
  }
  private updateFileNameAndDescription(fileName: any) {
    let modelName = this.magneticModelForm.controls["MagneticModelName"].value
    let description = this.magneticModelForm.controls["MagneticModelDescription"].value

    let ID = fileName.substring(0, fileName.lastIndexOf(".")).toUpperCase();

    if (fileName.endsWith("_backup.dat")) {
      ID = fileName.substring(0, fileName.length - this.getBackupSuffix().length).toUpperCase();
    }

    let Description = "Unknown Source";

    if (ID.length >= 8 && ID.substring(0, 4) === "BGGM") {
      const y = parseInt(ID.substring(4, 8), 10);
      Description = `British Geological Society (1945-${y + 2})`;
    }

    // Only auto-fill the model name if the field is empty
    // This prevents overwriting user's manual edits
    if (!modelName || modelName.trim() === '') {
      this.magneticModelForm.get('MagneticModelName')?.setValue(ID);
      this.magneticModel.Name = ID;
    }

    // Only auto-fill the description if the field is empty
    if (!description || description.trim() === '') {
      this.magneticModelForm.get('MagneticModelDescription')?.setValue(Description);
      this.magneticModel.Description = Description;
    }
    
    this.magneticModel.CreatedBy = this._commonService.userInfo.email.toLowerCase();
  }
  
  private getBackupSuffix(): string {
    const currentDate = new Date();
    const formattedDate = this.datePipe.transform(currentDate, '_yyyy-MM-dd-HH-mm-ss-SSSS') + '_backup.dat';
    return formattedDate;
  }


  onChangeGridDeclinationInput(inputValue: string, controlName: 'Declination' | 'GridConvergence') {
    let referenceTo: MxSNorthReference = this._internalUserCommonService.selectedWellDataForInternalUser.NorthReference;
    let declination: number;
    let gridConvergence: number;
    if (controlName === 'Declination') {
      declination = Number.parseFloat(inputValue);
      gridConvergence = Number(this.GridConvergence);
    } else {
      gridConvergence = Number.parseFloat(inputValue);
      declination = Number(this.Declination);
    }
    let totalCorrection = this._internalUserCommonService.calculateTotalCorrection(declination, gridConvergence, referenceTo);
    this.TotalCorrection = totalCorrection.toFixed(3);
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
