import { Component, HostListener, ViewChild } from '@angular/core';
import { NzTableComponent } from 'ng-zorro-antd/table';
import { Subject, takeUntil } from 'rxjs';
import { CommunicationService } from '../../../services/communication.services';
import { SurveyStatus } from '../../../models/WellBore/SurveyStatus';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NgZorroAntdModule } from '../../../shared/shared-module/ng-zorro-antd.module';
import { CommonService } from '../../../services/common.services';
import { SurveyError } from '../../../enums/SurveyError';
import { Survey, Value } from '../../../models/WellBore/Survey';
import * as XLSX from 'xlsx';
import { saveAs } from 'file-saver';
import { UserSelectedToolCode } from '../../../enums/UserSelectedToolCode';

@Component({
  selector: 'app-view-survey',
  imports: [CommonModule, NgZorroAntdModule, FormsModule, ReactiveFormsModule],
  templateUrl: './view-survey.component.html',
  styleUrl: './view-survey.component.less'
})
export class ViewSurveyComponent {

  @ViewChild('virtualTable', { static: false }) nzTableComponent?: NzTableComponent<any>;
  private destroy$ = new Subject<boolean>();
  wellBoreRequestResponse: any;
  wellboreSurveyData: Array<Survey> = new Array<Survey>();
  visibleSurveyDrawer: boolean;
  wellboreSurveyHeaders: ({ key: string; label: string; unit?: undefined; width: string } | { key: string; label: string; unit: any; width: string })[];
  selectedSurveyType: string = "All";
  filteredSurveyData: Array<Survey> = new Array<Survey>();
  surveyStatusOptions: Array<any> = []
  surveyToolCodeOptions: Array<any> = []
  selectedRows: number[] = [];
  lastSelectedRow: number | null = null;
  currentSurvey: any;
  showMenu: boolean = false;
  showToolCodeMenu: boolean = false;
  menuPosition = { x: 0, y: 0 };
  isCommentModalVisible = false;
  comment = '';
  selectedStatus: number = 0;
  public surveyStatusEnum = SurveyStatus
  public surveyToolCodeEnum = UserSelectedToolCode
  public surveyErrorStatusEnum = SurveyError;

  public rightClickStatusOptions: { key: string; value: number }[] = [];

  public rightClickToolCodeStatusOptions: { key: string; value: number }[] = [];


  constructor(private _communicationService: CommunicationService, public _commonService: CommonService) {
    this.generateSurveyStausDropdown()
    this.generateToolCodeDropdown()
    this.generateSurveyStatusRightClickOptionList()
    this.generateToolCodeRightClickOptionList()

    if (this._commonService.lastSelectedWellboreId) {
      this.getWellboreSurveys(this._commonService.lastSelectedWellboreId);
    }
    this._commonService.emitSelectedWellboreId.subscribe(wellboreId => {
      this.getWellboreSurveys(wellboreId)
    })
  }


  getWellboreSurveys(wellboreId: string): void {
    this.wellBoreRequestResponse = [];
    this.wellboreSurveyData = [];
    this.visibleSurveyDrawer = true;
    this.selectedRows = [];
    showLoader(true, 'Retrieving Surveys...');

    this._communicationService.getWellboreSurveys(wellboreId).subscribe(data => {
      this.wellBoreRequestResponse = data;

      if (data) {
        this.wellboreSurveyData = this.wellBoreRequestResponse.wellboreSurveys
          .map((item: Survey) => ({
            id: item.id,
            surveyStatus: item.surveyStatus,
            overrideToolCode: item.overrideToolCode,
            calculatedAzimuth: item.calculatedAzimuth?.value,
            measuredDepth: item.measuredDepth?.value,
            gravAxialRaw: item.gravAxialRaw?.value,
            gravTran1Raw: item.gravTran1Raw?.value,
            gravTran2Raw: item.gravTran2Raw?.value,
            magAxialRaw: item.magAxialRaw?.value,
            magTran1Raw: item.magTran1Raw?.value,
            magTran2Raw: item.magTran2Raw?.value,
            inclination: item.inclination?.value,
            calculatedInclination: item.calculatedInclination?.value,
            azimuth: item.azimuth?.value,
            wellboreStateId: item.wellboreStateId,
            toolCode: item.toolCode,
            errors: item.errors,
            comment: item.comment,
            serviceCompany: this.getAllServiceCompanyNames(item.logName.value),
            iFR1LongCollarAzimuth: item.ifR1LongCollarAzimuth.value,
            iFR1ShortCollarAzimuth: item.ifR1ShortCollarAzimuth.value,
            msaSolutionAz: item.msaSolutionAz.value,
            msaSolutionInc: item.msaSolutionInc.value,
            msaSolutionBt: item.msaSolutionBt.value,
            msaSolutionGt: item.msaSolutionGt.value,
            msaSolutionDip: item.msaSolutionDip.value,
            msaService: item.msaService.value,
            msaComments: item.msaComments.value,
            longCollarAzimuth: item.longCollarAzimuth.value,
            shortCollarAzimuth: item.shortCollarAzimuth.value,

          }))
          .sort((a, b) => a.measuredDepth - b.measuredDepth);

        if (this.wellboreSurveyData.length > 0) {
          const surveys = this.wellBoreRequestResponse.wellboreSurveys;

          const getUnit = (key: string): string => {
            for (const survey of surveys) {
              if (survey?.[key]?.valueUnit) {
                return survey[key].valueUnit;
              }
            }
            return ''; // Return empty string if unit is not found
          };

          this.wellboreSurveyHeaders = [
            { key: 'surveyStatus', label: 'Survey Status', width: '120px' },
            { key: 'overrideToolCode', label: 'Survey Type', width: '120px' },
            { key: 'serviceCompany', label: 'Service Company', width: '180px' },
            { key: 'gravAxialRaw', label: 'Grav Axial Raw', unit: getUnit('gravAxialRaw'), width: '120px' },
            { key: 'gravTran1Raw', label: 'Grav Tran1 Raw', unit: getUnit('gravTran1Raw'), width: '120px' },
            { key: 'gravTran2Raw', label: 'Grav Tran2 Raw', unit: getUnit('gravTran2Raw'), width: '120px' },
            { key: 'magAxialRaw', label: 'Mag Axial Raw', unit: getUnit('magAxialRaw'), width: '120px' },
            { key: 'magTran1Raw', label: 'Mag Tran1 Raw', unit: getUnit('magTran1Raw'), width: '120px' },
            { key: 'magTran2Raw', label: 'Mag Tran2 Raw', unit: getUnit('magTran2Raw'), width: '120px' },
            { key: 'inclination', label: 'Inclination', unit: getUnit('inclination'), width: '120px' },
            { key: 'calculatedInclination', label: 'Calc Inclination', unit: getUnit('calculatedInclination'), width: '120px' },
            { key: 'azimuth', label: 'Azimuth', unit: getUnit('azimuth'), width: '120px' },
            { key: 'calculatedAzimuth', label: 'Calc Azimuth', unit: getUnit('calculatedAzimuth'), width: '120px' },
            { key: 'measuredDepth', label: 'Measured Depth', unit: getUnit('measuredDepth'), width: '140px' },
            { key: 'toolCode', label: 'Tool Code', width: '120px' },
            { key: 'longCollarAzimuth', label: 'LongCollarAzimuth', unit: getUnit('longCollarAzimuth'), width: '150px' },
            { key: 'shortCollarAzimuth', label: 'ShortCollarAzimuth', unit: getUnit('shortCollarAzimuth'), width: '150px' },
            { key: 'iFR1ShortCollarAzimuth', label: 'IFR1ShortCollarAzimuth', unit: getUnit('ifR1ShortCollarAzimuth'), width: '150px' },
            { key: 'iFR1LongCollarAzimuth', label: 'IFR1LongCollarAzimuth', unit: getUnit('ifR1LongCollarAzimuth'), width: '150px' },
            { key: 'msaSolutionAz', label: 'MSA Solution Az', unit: getUnit('msaSolutionAz'), width: '150px' },
            { key: 'msaSolutionInc', label: 'MSA Solution Inc', unit: getUnit('msaSolutionInc'), width: '150px' },
            { key: 'msaSolutionBt', label: 'MSA Solution Bt', unit: getUnit('msaSolutionBt'), width: '150px' },
            { key: 'msaSolutionGt', label: 'MSA Solution Gt', unit: getUnit('msaSolutionGt'), width: '150px' },
            { key: 'msaSolutionDip', label: 'MSA Solution Dip', unit: getUnit('msaSolutionDip'), width: '150px' },
            { key: 'msaService', label: 'MSA Service', width: '150px' },
            { key: 'msaComments', label: 'MSA Comments', width: '150px' },
            { key: 'messages', label: 'Message', width: '120px' },
          ];
        }
      }

      setTimeout(() => {
        showLoader(false);
      });

      this.onSurveyTypeChange();
    });
  }




  onSurveyTypeChange(): void {
    if (this.selectedSurveyType === 'All') {
      this.filteredSurveyData = [...this.wellboreSurveyData];
    }
    else if (this.selectedSurveyType === 'Gyro') {
      debugger;
      const statusMapping = UserSelectedToolCode;
      const targetToolCode = statusMapping[this.selectedSurveyType];

      this.filteredSurveyData = this.wellboreSurveyData.filter(
        item =>
          item.overrideToolCode === targetToolCode
      );
    }
    else {
      const statusMapping = SurveyStatus
      this.filteredSurveyData = this.wellboreSurveyData.filter(
        item => item.surveyStatus === statusMapping[this.selectedSurveyType]
      );
    }
    console.log('filteredSurveyData', this.filteredSurveyData);
  }


  generateSurveyStatusRightClickOptionList() {
    this.rightClickStatusOptions = Object.keys(this.surveyStatusEnum)
      .filter(key =>
        isNaN(Number(key)) &&
        this.surveyStatusEnum[key as keyof typeof SurveyStatus] !== this.surveyStatusEnum.AutoApproved &&
        this.surveyStatusEnum[key as keyof typeof SurveyStatus] !== this.surveyStatusEnum.AutoRejected
      )
      .map(key => ({ key, value: this.surveyStatusEnum[key as keyof typeof SurveyStatus] }));
  }

  generateToolCodeRightClickOptionList() {
    this.rightClickToolCodeStatusOptions = Object.keys(this.surveyToolCodeEnum)
      .filter(key =>
        isNaN(Number(key))
      )
      .map(key => ({ key, value: this.surveyToolCodeEnum[key as keyof typeof UserSelectedToolCode] }));
  }


  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent): void {
    const targetElement = event.target as HTMLElement;
    if (!targetElement.closest('ul[nz-menu]')) {
      this.closeContextMenu();
    }
  }


  scrollToIndex(index: number): void {
    this.nzTableComponent?.cdkVirtualScrollViewport?.scrollToIndex(index);
  }

  trackByIndex(_: number, data: any): number {
    return data.id;
  }

  generateSurveyStausDropdown() {
    this.surveyStatusOptions = Object.keys(this.surveyStatusEnum)
      .filter(key => isNaN(Number(key)))
      .map(key => ({ key, value: this.surveyStatusEnum[key as keyof typeof SurveyStatus] }));
  }

  generateToolCodeDropdown() {
    this.surveyToolCodeOptions = Object.keys(this.surveyToolCodeEnum)
      .filter(key => isNaN(Number(key)))
      .map(key => ({ key, value: this.surveyToolCodeEnum[key as keyof typeof UserSelectedToolCode] }));
  }

  ngAfterViewInit(): void {
    this.nzTableComponent?.cdkVirtualScrollViewport?.scrolledIndexChange
      .pipe(takeUntil(this.destroy$))
      .subscribe((data: number) => {
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next(true);
    this.destroy$.complete();
  }


  onSelectSurveyStatus(status: number): void {
    // const nonUpdatableSurveys = this.selectedRows
    // .map(index => this.filteredSurveyData[index])
    // .filter(survey => 
    //     survey.surveyStatus === this.surveyStatusEnum.AutoApproved || 
    //     survey.surveyStatus === this.surveyStatusEnum.AutoRejected
    // );


    // if (nonUpdatableSurveys.length > 0) {
    //   alert('Surveys with the status "Auto Approved or Auto Rejected" cannot be updated. Please deselect the "Auto Approved or Auto Rejected" surveys and try again.');
    //   return;
    // }

    this.selectedRows.forEach(index => {
      const survey = this.filteredSurveyData[index];
      if (survey) {
        survey.surveyStatus = status;
        const mainDataIndex = this.wellboreSurveyData.findIndex(item => item.id === survey.id);
        if (mainDataIndex !== -1) {
          this.wellboreSurveyData[mainDataIndex].surveyStatus = status;
        }
      }
    });

    this.isCommentModalVisible = true;
  }


  onSelectToolCode(status: number): void {
    this.selectedRows.forEach(index => {
      const survey = this.filteredSurveyData[index];
      if (survey) {
        survey.overrideToolCode = status;
        const mainDataIndex = this.wellboreSurveyData.findIndex(item => item.id === survey.id);
        if (mainDataIndex !== -1) {
          this.wellboreSurveyData[mainDataIndex].overrideToolCode = status;
          console.log(this.wellboreSurveyData[mainDataIndex].overrideToolCode)
        }
      }
    });
    this.handleOk();
  }
  onSurveyToolCodeChange(survey: any) {
    const mainDataIndex = this.wellboreSurveyData.findIndex(item => item.id === survey.id);
    if (mainDataIndex !== -1) {
      this.wellboreSurveyData[mainDataIndex].overrideToolCode = Number(survey.overrideToolCode);
    }
    this.handleOk();

  }

  onSurveyStatusChange(survey: any): void {
    const mainDataIndex = this.wellboreSurveyData.findIndex(item => item.id === survey.id);
    if (mainDataIndex !== -1) {
      this.wellboreSurveyData[mainDataIndex].surveyStatus = Number(survey.surveyStatus);
    }
    this.isCommentModalVisible = true;
  }


  singleSelectSurveyStatus(index: number): void {
    this.filteredSurveyData[index].surveyStatus = this.surveyStatusEnum.AutoApproved;

    this.selectedRows.forEach(index => {
      const survey = this.filteredSurveyData[index];
      if (survey) {
        survey.surveyStatus = this.selectedStatus;
        const mainDataIndex = this.wellboreSurveyData.findIndex(item => item.id === survey.id);
        if (mainDataIndex !== -1) {
          this.wellboreSurveyData[mainDataIndex].surveyStatus = this.selectedStatus;
        }
      }
    });

    this.isCommentModalVisible = true;
  }

  onRowClick(event: MouseEvent, index: number): void {
    if (event.shiftKey && this.lastSelectedRow !== null) {
      const start = Math.min(this.lastSelectedRow, index);
      const end = Math.max(this.lastSelectedRow, index);
      for (let i = start; i <= end; i++) {
        if (!this.selectedRows.includes(i)) {
          this.selectedRows.push(i);
        }
      }
    } else if (event.ctrlKey || event.metaKey) {
      const selectedIndex = this.selectedRows.indexOf(index);
      if (selectedIndex > -1) {
        this.selectedRows.splice(selectedIndex, 1);
      } else {
        this.selectedRows.push(index);
      }
    } else {
      this.selectedRows = [index];
    }
    this.lastSelectedRow = index;
  }

  onRightClick(event: MouseEvent, survey: any, index: number): void {
    event.preventDefault();
    if (!this.selectedRows.includes(index)) {
      this.selectedRows = [index];
    }
    this.lastSelectedRow = index;
    this.showMenu = true;
    this.currentSurvey = survey;
    this.menuPosition = { x: event.clientX, y: event.clientY };
  }
  onToolCodeRightClick(event: MouseEvent, survey: any, index: number): void {
    event.preventDefault();
    if (!this.selectedRows.includes(index)) {
      this.selectedRows = [index];
    }
    this.lastSelectedRow = index;
    this.showToolCodeMenu = true;
    this.currentSurvey = survey;
    this.menuPosition = { x: event.clientX, y: event.clientY };
  }



  handleCancel(): void {
    this.isCommentModalVisible = false;
    this.comment = '';
    this.selectedRows.forEach(index => {
      const survey = this.filteredSurveyData[index];
      if (survey) {
        const originalSurvey = this.wellBoreRequestResponse.wellboreSurveys.find(item => item.id === survey.id);
        if (originalSurvey) {
          survey.surveyStatus = originalSurvey.surveyStatus;
          survey.comment = originalSurvey.comment || '';
        }
      }
    });
  }

  handleOk(): void {
    const payload = this.selectedRows.map(rowIndex => ({
      wellboreId: this.wellBoreRequestResponse.wellboreState.wellboreInfo.wellboreId.value,
      wellboreSurveyId: this.wellboreSurveyData[rowIndex]?.id,
      surveyStatus: Number(this.wellboreSurveyData[rowIndex]?.surveyStatus),
      toolCode: Number(this.wellboreSurveyData[rowIndex]?.overrideToolCode),
      comment: this.comment,
    }));

    showLoader(true, 'Updating Survey Status...');

    this._communicationService.updateWellboreSurveyStatus(payload).subscribe((data: boolean) => {
      showLoader(false);

      if (data) {
        this.filteredSurveyData = this.filteredSurveyData.map((survey: any, index: number) => {
          if (this.selectedRows.includes(index) && survey.SurveyStatus !== 0) {
            const updatedSurvey = {
              ...survey,
              surveyStatus: this.wellboreSurveyData[index]?.surveyStatus,
              comment: this.comment,
            };

            const mainDataIndex = this.wellboreSurveyData.findIndex(item => item.id === survey.id);
            if (mainDataIndex !== -1) {
              this.wellboreSurveyData[mainDataIndex] = { ...this.wellboreSurveyData[mainDataIndex], ...updatedSurvey };
            }

            return updatedSurvey;
          }
          return survey;
        });
      }

      this.isCommentModalVisible = false;
      this.comment = '';
      this.closeContextMenu();
    });
  }



  closeContextMenu(): void {
    this.showMenu = false;
    this.showToolCodeMenu = false;
  }


  getAllServiceCompanyNames(company: any): string {
    const formattedNames = this._commonService.formatName(company);
    return Array.isArray(formattedNames) ? formattedNames.join(', ') : formattedNames;
  }



  InitiateRunMSA() {
    if (!this.wellBoreRequestResponse?.wellboreState?.wellboreInfo?.wellboreId?.value) {
      this._commonService.showNotification('error', 'Unable to identify wellbore', '');
      return;
    }
    
    this._communicationService.ProcessWellboreForMSA(this.wellBoreRequestResponse.wellboreState.wellboreInfo.wellboreId.value).subscribe((data: any) => {
      if(data){
        this._commonService.showNotification('success', 'MSA Initiated for '+ this.wellBoreRequestResponse.wellboreState.wellboreInfo.wellboreId.value, '')
      }
      else{
        this._commonService.showNotification('error', 'Failed to Initiate MSA for '+ this.wellBoreRequestResponse.wellboreState.wellboreInfo.wellboreId.value, '')
      }
    });
  }

  exportTableToExcel(fileName: string): void {
    debugger;
    if (!this.filteredSurveyData || this.filteredSurveyData.length === 0) {
      return;
    }

    const headers = this.wellboreSurveyHeaders.map(header => header.label + (header.unit ? ` (${header.unit})` : ''));
    const surveyStatusIndex = this.wellboreSurveyHeaders.findIndex(header => header.key === 'surveyStatus');
    if (surveyStatusIndex !== -1) {
      headers.splice(surveyStatusIndex + 1, 0, 'Errors');
    }



    const rows = this.filteredSurveyData.map(data => {
      return this.wellboreSurveyHeaders.flatMap((header) => {
        let fieldValue = data[header.key];

        if (header.key === 'surveyStatus' && fieldValue != null) {
          fieldValue = this.surveyStatusEnum[fieldValue] || fieldValue;
        }
        if (header.key === 'overrideToolCode' && fieldValue != null) {
          fieldValue = this.surveyToolCodeEnum[fieldValue] || fieldValue;
        }
        if (header.key === 'toolCode') {
          fieldValue = fieldValue.value
        }

        if (header.key === 'surveyStatus') {
          const errors = data?.errors?.length ? data.errors.flatMap(err => err.errorMessages || []).join('; ') : '';
          return [fieldValue, errors];
        }

        // if (header.key === 'messages') {
        //   const messages = data?.comment ? data?.comment : ''
        //   return [fieldValue, messages];
        // }
        if (header.key === 'messages') {
          return data?.comment ?? '';  // ✅ Only 1 column for Message
        }

        if (typeof fieldValue === 'number') {
          return fieldValue.toFixed(2);
        }

        return fieldValue != null ? fieldValue : '';
      });
    });

    const dataToExport = [headers, ...rows];
    const ws: XLSX.WorkSheet = XLSX.utils.aoa_to_sheet(dataToExport);

    const errorsColumnIndex = headers.indexOf('Errors');
    if (errorsColumnIndex !== -1) {
      ws['!cols'] = ws['!cols'] || [];
      ws['!cols'][errorsColumnIndex] = { wch: 50 };
    }
    const messageColumnIndex = headers.findIndex(h => h.toLowerCase().includes('message'));
    if (messageColumnIndex !== -1) {
      ws['!cols'] = ws['!cols'] || [];
      ws['!cols'][messageColumnIndex] = { wch: 40 };
    }

    const wb: XLSX.WorkBook = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, 'Survey Data');
    const wbout: ArrayBuffer = XLSX.write(wb, { bookType: 'xlsx', type: 'array' });
    saveAs(new Blob([wbout], { type: 'application/octet-stream' }), `${fileName}.xlsx`);
  }

}
