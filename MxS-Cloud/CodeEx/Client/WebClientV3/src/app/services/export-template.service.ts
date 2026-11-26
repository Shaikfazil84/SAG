import { ElementRef, Injectable, ViewChild } from '@angular/core';
import { UntypedFormBuilder, UntypedFormGroup, Validators } from '@angular/forms';
import { CommunicationService } from './communication.service';
import { MxSROCOptions } from '../enums/MxSROCOptions';
import { MxSTemplateType } from '../enums/MxSTemplateType';
import { v4 as uuidv4 } from 'uuid';
import { CommonService } from './common.service';
import { InternalUserCommonService } from './internal-user-common.service';
import { MxSTimeZoneTypes } from '../enums/MxSTimeZoneTypes';
import { ResultObject } from '../models/ResultObject';
import { TemplateDisplayInformation } from '../models/TemplateDisplayInformation';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import { Subject } from 'rxjs';


export interface TransferColumnItem {
  title: string;
  variable: string;
}

@Injectable({ providedIn: 'root' })
export class ExportTemplateService {
  // ========== CONSTANTS ==========
  private readonly EXPORT_TEMPLATE_STORAGE_KEY = 'exportTemplate';

  private static readonly IFS_DETECTION_VARIABLES: string[] = [
    'InclinationFinal',
    'AzimuthFinal',
    'DNorthing',
    'DEasting',
    'DTVD',
    'DHorizontal',
    'DPosition'
  ];

  /**
   * Columns that WPF expects WITHOUT the 'CorrectedSurvey.' prefix
   * 
   * SOURCE: Based on WPF XAML analysis (CorrectedSurveysView.xaml)
   * - WPF bindings use SortMemberPath without prefix for these columns
   * - Angular internally uses "CorrectedSurvey.Gx", WPF saves/expects "Gx"
   * 
   * MAINTENANCE: When adding new survey columns, check the WPF XAML:
   * - If SortMemberPath="Gx" (no prefix) → Add to this set
   * - If SortMemberPath="CorrectedSurvey.Something" → Don't add here
   * - If path structure differs → Add to WPF_PATH_MAPPINGS instead
   */
  private static readonly WPF_UNPREFIXED_COLUMNS = new Set<string>([
    // Raw sensors
    'Gx', 'Gy', 'Gz', 'Bx', 'By', 'Bz',
    // MWD
    'MWDInclination', 'SagInclination', 'MWDShortCollar', 'MWDLongCollar',
    // MFM columns (all)
    'MFMLC', 'MFMSC', 'MFMNS', 'MFMEW', 'MFMTVD', 'MFMBt', 'MFMDip', 'MFMBv', 'MFMBh',
    'MFMBtBzCalc', 'MFMDipBzCalc', 'MFMBtDipBzCalc', 'MFMBtDipBzMeasured', 
    'MFMBvBzCalc', 'MFMBhBzCalc', 'MFMBzCalc', 'MFMDec',
    // Magnetic Model
    'MMDipe', 'MMBe', 'MMTotalDec',
    // IFR1 columns (all)
    'IFR1LC', 'IFR1SC', 'IFR1NS', 'IFR1EW', 'IFR1TVD', 'IFR1Bt', 'IFR1Dip', 'IFR1Bv', 'IFR1Bh',
    'IFR1BtBzCalc', 'IFR1DipBzCalc', 'IFR1BtDipBzCalc', 'IFR1BtDipBzMeasured',
    'IFR1BvBzCalc', 'IFR1BhBzCalc', 'IFR1BzCalc', 'IFR1Dec',
    // IFR2 columns (all)
    'IFR2LC', 'IFR2SC', 'IFR2NS', 'IFR2EW', 'IFR2TVD', 'IFR2Bt', 'IFR2Dip', 'IFR2Bv', 'IFR2Bh',
    'IFR2BtBzCalc', 'IFR2DipBzCalc', 'IFR2BtDipBzCalc', 'IFR2BtDipBzMeasured',
    'IFR2BvBzCalc', 'IFR2BhBzCalc', 'IFR2BzCalc', 'IFR2Dec',
    // Icarus columns (all)
    'IcaGxyzInc', 'IcaGx', 'IcaGy', 'IcaGz', 'IcaGt', 'IcaGoxy',
    // Cazandra columns (all)
    'CazAz', 'CazNS', 'CazEW', 'CazTVD', 'CazBt', 'CazDip', 'CazBtDip', 'CazBv', 'CazBh',
    'CazBx', 'CazBy', 'CazBz', 'CazBoxy',
    // Solution columns
    'SolGt', 'SolBt', 'SolDip', 'SolBtDip',
    // Other columns
    'GtRawQC', 'Ipm', 'Sigma', 'SurveyCategory',
    'RigTimeOffset', 'AtomicRigTime'
  ]);

  /**
   * Path mappings where Angular and WPF use different nested structures
   * Angular path -> WPF path
   */
  private static readonly WPF_PATH_MAPPINGS: Record<string, string> = {
    // WPF uses CorrectedSurvey.RawSurvey.Temperature instead of CorrectedSurvey.Temperature
    'CorrectedSurvey.Temperature': 'CorrectedSurvey.RawSurvey.Temperature',
    // WPF uses CorrectedSurvey.Run.ToolfaceOffset instead of CorrectedSurvey.ToolfaceOffset
    'CorrectedSurvey.ToolfaceOffset': 'CorrectedSurvey.Run.ToolfaceOffset'
  };

  /**
   * Reverse path mappings for loading WPF templates into Angular
   * WPF path -> Angular path
   */
  private static readonly ANGULAR_PATH_MAPPINGS: Record<string, string> = {
    'CorrectedSurvey.RawSurvey.Temperature': 'CorrectedSurvey.Temperature',
    'CorrectedSurvey.Run.ToolfaceOffset': 'CorrectedSurvey.ToolfaceOffset'
  };

  // ========== FORM & MODAL STATE ==========
  public newTemplateForm: UntypedFormGroup;
  public isNewTemplateModalVisible = false;
  public isEditMode = false;
  public isIfsTemplate = false;
  public templateActionHeader = 'Add';
  public exportDirectory = 'C:\\Users\\Public\\MaxSurvey\\Output';

  public templateSaved$ = new Subject<void>();

  // ========== TRANSFER LIST DATA ==========
  transferData: any[] = [];
  leftList: TransferColumnItem[] = [];
  rightList: TransferColumnItem[] = [];
  selectedList: TransferColumnItem[] = [];

  // ========== ORIGINAL STATE FOR RESET ==========
  private originalFormValues: any = null;
  private originalSelectedColumns: string[] = [];

  constructor(
    private fb: UntypedFormBuilder,
    private _commonService: CommonService,
    private _notification: NzNotificationService,
    private _communicationService: CommunicationService,
    public internalUserCommonService: InternalUserCommonService
  ) {
    this.newTemplateForm = this.createDefaultForm();
  }

  // ==================== PUBLIC METHODS ====================

  public showNewTemplateModal(): void {
    this.isEditMode = false;
    this.isIfsTemplate = false;
    this.templateActionHeader = 'Add';
    const defaultValues = this.createDefaultForm().value;
    this.newTemplateForm.reset(defaultValues);
    this.isNewTemplateModalVisible = true;
    this.prepareTransferLists();
    this.originalFormValues = { ...defaultValues };
    this.originalSelectedColumns = [];
  }

  public onCloseNewTemplateModal(): void {
    this.isNewTemplateModalVisible = false;
    this.isEditMode = false;
    this.newTemplateForm.reset();
  }

  public onResetNewTemplateData(): void {
    this.isIfsTemplate = false;
    if (this.originalFormValues) {
      this.newTemplateForm.patchValue(this.originalFormValues);
    } else {
      this.newTemplateForm.patchValue(this.createDefaultForm().value);
    }
    this.prepareTransferLists(this.originalSelectedColumns);
  }

  public submitonNewTemplateData(): void {
    const payload = this.buildTemplatePayload();
    this._communicationService.saveExportImportTemplate(payload).subscribe({
      next: () => {
        this.updateExportTemplateInLocalStorage(payload);
        this.clearRelatedCaches();
        this.handleSaveSuccess(payload.TemplateName)
      },
      error: (err) => console.error('Failed to save template:', err),
    });
    this.newTemplateForm.reset();
  }

  private updateExportTemplateInLocalStorage(template: any): void {
    if (!template?.Id) {
      console.warn('Cannot update localStorage: template ID is missing');
      return;
    }

    try {
      const storedTemplatesJson = localStorage.getItem(this.EXPORT_TEMPLATE_STORAGE_KEY);
      const templatesMap = storedTemplatesJson ? JSON.parse(storedTemplatesJson) : {};
      const selectedVars = this.selectedList.map(x => x.variable);
      
      templatesMap[template.Id] = selectedVars;
      
      localStorage.setItem(this.EXPORT_TEMPLATE_STORAGE_KEY, JSON.stringify(templatesMap));
    } catch (error) {
      console.error('Failed to update export template in localStorage:', error);
    }
  }

  /**
   * Clear headers and layout caches to force Surveys tab to reload with updated template
   */
  private clearRelatedCaches(): void {
    try {
      // Clear well headers cache to force reload
      const wellId = this.internalUserCommonService.selectedWellDataForInternalUser?.Id;
      if (wellId) {
        const headerKey = 'correctedSurveyHeaders';
        const headersJson = localStorage.getItem(headerKey);
        if (headersJson) {
          let headersArray = JSON.parse(headersJson);
          headersArray = headersArray.filter(item => item.wellId !== wellId);
          localStorage.setItem(headerKey, JSON.stringify(headersArray));
        }
      }

      // Clear global layout to prevent it overwriting new template order
      localStorage.removeItem('surveys_globalColumnLayout');
    } catch (error) {
      console.error('Failed to clear related caches:', error);
    }
  }

  public showAddOrEditTemplateModal(template: any): void {
    if (!template?.Id) return;
    this.isEditMode = true;
    this.templateActionHeader = 'Edit';
    this._communicationService.getExportImportTemplateFromUI(template.Id).subscribe((data: ResultObject) => {
      const selectedTemplate = data.Data?.ExportTemplateConfiguration;
      if (!selectedTemplate) return;
      this.internalUserCommonService.selectedTemplateData = selectedTemplate;
      const templateVars = selectedTemplate.TemplateContent?.split('á') ?? [];
      this.isIfsTemplate = templateVars.some(v => ExportTemplateService.IFS_DETECTION_VARIABLES.includes(v));
      this.prepareTransferLists(templateVars);

      const formValues = {
        TemplateName: selectedTemplate.TemplateName,
        Description: selectedTemplate.Description,
        ChangesMade: selectedTemplate.ChangesMade,
        OutputFolder: selectedTemplate.OutputFolder,
        TimeZoneType: selectedTemplate.TimeZoneType,
        ROC: MxSROCOptions[selectedTemplate.ROC],
        ExportNonDefinitiveSurveys: selectedTemplate.ExportNonDefinitiveSurveys,
        Id: template.Id // this is used for localstorage update
      };
      
      this.newTemplateForm.patchValue(formValues);
      
      // Store original state for reset
      this.originalFormValues = { ...formValues };
      this.originalSelectedColumns = [...templateVars];
      
      this.isNewTemplateModalVisible = true;
    });
  }

  public downloadTemplate(template: any): void {
    if (!template) return;
    this._communicationService.getExportImportTemplateFromUI(template.Id).subscribe({
      next: (res: ResultObject) => {
        const config = res?.Data?.ExportTemplateConfiguration;
        if (!config) return;

        this.internalUserCommonService.selectedTemplateData = config;
        this.downloadAsFile(config, `${config.TemplateName || 'template'}.ExportTemplate`);
        this.showNotification(`${config.TemplateName} Template downloaded successfully.`);
      },
      error: (err) => console.error('Download failed', err),
    });
  }

  // public handleFileUpload(event: Event): void {
  //   const file = (event.target as HTMLInputElement).files?.[0];
  //   if (!file) return;

  //   const reader = new FileReader();
  //   reader.onload = () => {
  //     try {
  //       const parsedData = this.parseTemplateFile(reader.result as string);
  //       this.processImportedTemplate(parsedData, file.name);
  //     } catch (err) {
  //       console.error('Import failed:', err);
  //     }
  //   };
  //   reader.readAsText(file);
  // }

  public getExportTemplateData(): void {
    const templateTypeForExport = MxSTemplateType.Export;
    this._communicationService.getTemplateDisplayInformation(templateTypeForExport).subscribe({
      next: (data: ResultObject) => {
        const templates = data.Data;
        const sortedTemplates = this.sortTemplatesByName(templates);
        this.internalUserCommonService.exportTemplateDisplayInformation = sortedTemplates;
      },
      error: (err) => {
        console.error('Failed to fetch export template data', err);
      }
    });
  }

  public sortTemplatesByName(templates: TemplateDisplayInformation[]): TemplateDisplayInformation[] {
    return templates.sort((a, b) => a.TemplateName?.localeCompare(b.TemplateName));
  }

  // ==================== PRIVATE HELPERS ====================

  private createDefaultForm(): UntypedFormGroup {
    return this.fb.group({
      TemplateName: ['', Validators.required],
      Description: [''],
      ChangesMade: [''],
      OutputFolder: [this.exportDirectory, Validators.required],
      TimeZoneType: [MxSTimeZoneTypes.RigTimeZone, Validators.required],
      ROC: [MxSROCOptions.All, Validators.required],
      ExportNonDefinitiveSurveys: [false],
      Id: [''],
      IsDefault: [false],
      State: [0]
    });
  }

  private handleSaveSuccess(templateName: string): void {
    this.isNewTemplateModalVisible = false;
    this.getExportTemplateData();
    this.internalUserCommonService.templateDisplayInformationForCorrectedSurveys();
    this.templateSaved$.next();
    const message = this.isEditMode
      ? `${templateName} Edited successfully.`
      : `${templateName} Saved successfully.`;

    this._notification.success('', message, {
      nzClass: 'notification-class',
      nzPlacement: 'topRight',
      nzDuration: 2000,
    });
    this.newTemplateForm.reset();
    this.isEditMode = false;
  }

 private prepareTransferLists(templateVars: string[] = []): void {
   const init = () => {
     if (templateVars.length > 0) {
       this.rightList = templateVars
         .map(varName => {
           // Convert WPF format to Angular format
           const angularVarName = this.toAngularColumnName(varName);
           let found = this.transferData.find(col => col.Variable === angularVarName);
           
           // Legacy fallback for backwards compatibility
           if (!found && !varName.includes('.')) {
             found = this.transferData.find(col => col.Variable === `CorrectedSurvey.${varName}`);
           }
           
           return found || { Variable: angularVarName, FriendlyName: varName };
         })
         .map(col => ({
           key: col.Variable,
           title: col.FriendlyName || col.Variable,
           variable: col.Variable,
           friendlyName: col.FriendlyName
         }));
       
       const selectedVariables = this.rightList.map(item => item.variable);
       this.leftList = this.mapColumns(col => {
         const isSelected = selectedVariables.some(selVar => 
           selVar === col.Variable || `CorrectedSurvey.${selVar}` === col.Variable
         );
         return !isSelected;
       });
     } else {
       this.rightList = [];
       this.leftList = this.mapColumns(col => true);
     }
     this.selectedList = [...this.rightList];
   };
   if (!this.transferData.length) {
     this.initializeTransferData(() => init());
   } else {
     init();
   }
 }

  private initializeTransferData(callback: () => void): void {
    this._communicationService.getAvailableColumnsForTemplate().subscribe({
      next: (columns) => {
        this.transferData = columns;
        callback();
      },
    });
  }

  private mapColumns(filterFn: (col: any) => boolean): TransferColumnItem[] {
    return this.transferData
      .filter(filterFn)
      .map(col => ({
        key: col.Variable,
        title: col.FriendlyName || col.Variable,
        variable: col.Variable,
        friendlyName: col.FriendlyName
      }));
  }

  /**
   * Converts Angular column name to WPF format by stripping 'CorrectedSurvey.' prefix for certain columns
   * and applying path transformations
   * @param variable Angular variable name (e.g., "CorrectedSurvey.Gx" or "CorrectedSurvey.Temperature")
   * @returns WPF-compatible variable name (e.g., "Gx" or "CorrectedSurvey.RawSurvey.Temperature")
   */
  public toWpfColumnName(variable: string): string {
    // First check if there's a direct path mapping
    if (ExportTemplateService.WPF_PATH_MAPPINGS[variable]) {
      return ExportTemplateService.WPF_PATH_MAPPINGS[variable];
    }
    
    if (!variable.startsWith('CorrectedSurvey.')) {
      return variable; // Already in correct format
    }
    
    // Extract the last part after 'CorrectedSurvey.'
    const columnName = variable.substring('CorrectedSurvey.'.length);
    
    // If this column should be without prefix in WPF, strip it
    if (ExportTemplateService.WPF_UNPREFIXED_COLUMNS.has(columnName)) {
      return columnName;
    }
    
    // Otherwise keep the full path
    return variable;
  }

  /**
   * Converts WPF column name to Angular format by adding 'CorrectedSurvey.' prefix if needed
   * and applying reverse path transformations
   * @param variable WPF variable name (e.g., "Gx" or "CorrectedSurvey.RawSurvey.Temperature")
   * @returns Angular-compatible variable name (e.g., "CorrectedSurvey.Gx" or "CorrectedSurvey.Temperature")
   */
  public toAngularColumnName(variable: string): string {
    // First check if there's a reverse path mapping
    if (ExportTemplateService.ANGULAR_PATH_MAPPINGS[variable]) {
      return ExportTemplateService.ANGULAR_PATH_MAPPINGS[variable];
    }
    
    if (variable.startsWith('CorrectedSurvey.')) {
      return variable; // Already has prefix
    }
    
    // If this is a known WPF unprefixed column, add the prefix
    if (ExportTemplateService.WPF_UNPREFIXED_COLUMNS.has(variable)) {
      return `CorrectedSurvey.${variable}`;
    }
    
    // Otherwise return as-is (might be a special column)
    return variable;
  }

  public buildTemplatePayload(): any {
    const form = this.newTemplateForm.value;
    const selectedVars = this.selectedList.map(x =>
      this.isIfsTemplate && x.variable === 'CorrectedSurvey.Depth' ? 'Depth' : this.toWpfColumnName(x.variable)
    );
    const columnString = selectedVars.join('á');
    const templateId = this.internalUserCommonService.selectedTemplateData?.TemplateName === form.TemplateName ? form.Id : uuidv4();

    const templateConfig = {
      OutputFolder: form.OutputFolder,
      TimeZoneType: form.TimeZoneType,
      TemplateContent: columnString,
      ColumnWidths: '80á80á70á180á160á110á100á100á70á70',
      ExportNonDefinitiveSurveys: form.ExportNonDefinitiveSurveys,
      IsActive: true,
      Id: templateId,
      WellId: uuidv4(),
      Description: form.Description,
      TemplateName: form.TemplateName,
      ImportFileName: '',
      IsDefault: form.IsDefault ?? false,
      ChangesMade: form.ChangesMade,
      ROC: MxSROCOptions[form.ROC],
      TemplateType: MxSTemplateType.Export
    };

    return {
      Data: this.encodeToBase64(JSON.stringify(templateConfig)),
      TemplateName: form.TemplateName,
      Description: form.Description,
      ImportFileName: null,
      IsDefault: form.IsDefault ?? false,
      TemplateType: MxSTemplateType.Export,
      ROC: MxSROCOptions[form.ROC],
      CreatedBy: this._commonService.userInfo.email.toLowerCase(),
      CreatedTime: new Date().toISOString(),
      LastEditedBy: this._commonService.userInfo.email.toLowerCase(),
      LastEditedTime: new Date().toISOString(),
      Id: templateId,
      State: form.State ?? 0
    };
  }

  private encodeToBase64(str: string): string {
    return btoa(encodeURIComponent(str).replace(/%([0-9A-F]{2})/g,
      (_, p1) => String.fromCharCode(parseInt(p1, 16))));
  }

  public parseTemplateFile(content: string): any {
    try {
      return JSON.parse(content);
    } catch (_) {
      const xml = new DOMParser().parseFromString(content, 'text/xml');
      if (xml.getElementsByTagName('parsererror').length > 0) throw new Error('Invalid file format');
      return this.xmlToJson(xml.documentElement);
    }
  }

  private xmlToJson(xml: Element): any {
    const obj: any = {};
    if (xml.attributes) {
      Array.from(xml.attributes).forEach(attr => obj[attr.name] = attr.value);
    }
    Array.from(xml.childNodes).forEach(child => {
      if (child.nodeType === 1) {
        const c = this.xmlToJson(child as Element);
        if (obj[child.nodeName]) {
          if (!Array.isArray(obj[child.nodeName])) obj[child.nodeName] = [obj[child.nodeName]];
          obj[child.nodeName].push(c);
        } else {
          obj[child.nodeName] = c;
        }
      } else if (child.nodeType === 3 && child.nodeValue?.trim()) {
        obj['text'] = child.nodeValue.trim();
      }
    });
    return obj;
  }

  public processImportedTemplate(data: any, fileName: string): void {
    const content = Array.isArray(data.TemplateContent) ? data.TemplateContent.join('á') : (data.TemplateContent || '');
    const templateData = {
      ...data,
      TemplateContent: content,
      ColumnWidths: data.ColumnWidths ?? '80á80á70á180á160á110á100á100á70á70',
      ImportFileName: fileName,
      TemplateType: MxSTemplateType.Export,
      ROC: this.resolveEnumValue(data.ROC, MxSROCOptions),
    };

    const payload = {
      Data: this.encodeToBase64(JSON.stringify(templateData)),
      TemplateName: data.TemplateName ? data.TemplateName : fileName,
      Description: data.Description,
      ImportFileName: fileName,
      IsDefault: false,
      TemplateType: MxSTemplateType.Export,
      ROC: templateData.ROC,
      CreatedBy: this._commonService.userInfo.email.toLowerCase(),
      CreatedTime: new Date().toISOString(),
      LastEditedBy: this._commonService.userInfo.email.toLowerCase(),
      LastEditedTime: new Date().toISOString(),
      Id: uuidv4(),
      State: 1
    };

    this._communicationService.saveExportImportTemplate(payload).subscribe({
      next: () => {
        this.showNotification(`${payload.ImportFileName} Imported successfully.`),
          this.getExportTemplateData();
        this.internalUserCommonService.templateDisplayInformationForCorrectedSurveys();
      },
      error: (err) => {
        console.error('❌ Template import failed:', err);
        this._notification.error('Import Failed', 'Could not save the imported template.', {
          nzClass: 'notification-class',
          nzPlacement: 'topRight',
          nzDuration: 3000,
        });
      }
    });
  }

  private resolveEnumValue(value: any, enumObj: any): number | null {
    if (value == null) return null;
    if (!isNaN(value)) return Number(value);
    return enumObj[value] ?? null;
  }

  private downloadAsFile(data: any, filename: string): void {
    const blob = new Blob([JSON.stringify(data, null, 2)], { type: 'application/json' });
    const url = window.URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = filename;
    a.click();
    window.URL.revokeObjectURL(url);
  }

  private showNotification(message: string): void {
    this._notification.success('', message, {
      nzClass: 'notification-class',
      nzPlacement: 'topRight',
      nzDuration: 2000,
    });
  }

  // ==================== MOVE/ORDER FUNCTIONS ====================
  moveToRight(items: TransferColumnItem[]): void {
    this.rightList.push(...items);
    this.leftList = this.leftList.filter(i => !items.includes(i));
    this.selectedList = this.rightList;
  }

  moveToLeft(items: TransferColumnItem[]): void {
    this.leftList.push(...items);
    this.rightList = this.rightList.filter(i => !items.includes(i));
    this.selectedList = this.rightList;
  }

  moveItemUp(item: TransferColumnItem): void {
    const index = this.rightList.indexOf(item);
    if (index > 0) [this.rightList[index - 1], this.rightList[index]] = [this.rightList[index], this.rightList[index - 1]];
  }

  moveItemDown(item: TransferColumnItem): void {
    const index = this.rightList.indexOf(item);
    if (index < this.rightList.length - 1) [this.rightList[index + 1], this.rightList[index]] = [this.rightList[index], this.rightList[index + 1]];
  }
}
