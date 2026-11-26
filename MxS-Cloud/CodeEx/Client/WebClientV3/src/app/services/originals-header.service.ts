import { Injectable } from '@angular/core';
import { CommunicationService } from './communication.service';
import _ from 'lodash';
import { TransferItem } from 'ng-zorro-antd/transfer';
import { NzNotificationService } from 'ng-zorro-antd/notification';


declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);


@Injectable({
  providedIn: 'root'
})

export class OriginalsHeaderService {


  public selectedImportTemplate: string;
  public selectedImportTemplateName: string;
  public selectedDisplayTemplateinformation: Array<any> = new Array<any>();
  public defaultTemplateColumns: Array<string> = new Array<string>();
  public headersForSurveyUploadFromFile: any;

  
  constructor(private _communicationService: CommunicationService,private _notification:NzNotificationService) {
  }

  templateDisplayInformation() {
    let templateType = 0;
    this._communicationService.getTemplateDisplayInformation(templateType).subscribe((data: any) => {
      this.selectedDisplayTemplateinformation = data.Data;
      this.selectedImportTemplate = this.selectedDisplayTemplateinformation[0].Id;
      this.GetExportImportTemplateFromUI();
    }, (err) => {
      this.errorHandeling(err);
    });
  }


  getHeadersUploadSurveyFromFile() {
    this._communicationService.getHeaderForUploadSurveyFromFile().subscribe((data: any) => {
      this.headersForSurveyUploadFromFile = data;
    });
  }

  GetExportImportTemplateFromUI() {
    loadingServiceHide('addwellbtn');
    const templateName = this.selectedImportTemplate;
    const localStorageKey = 'importTemplate';
    const cachedData = localStorage.getItem(localStorageKey);
    const importTemplate = cachedData ? JSON.parse(cachedData) : {};

    if (importTemplate[templateName]) {
      this.defaultTemplateColumns = importTemplate[templateName];
    } else {
      loadingServiceShow(1, 'addwellbtn', true, 'Loading Template');
      this._communicationService.getExportImportTemplateFromUI(this.selectedImportTemplate).subscribe(
        (data: any) => {
          loadingServiceHide('addwellbtn');
          const mappingConfigurations = data.Data.ImportTemplateConfiguration.MappingConfigurations;
          const variableKeys = mappingConfigurations
            .map((item: any) => item.Variable.Key.replace(/"/g, ''))
            .filter((key: string) => key.trim().length > 0);
          this.defaultTemplateColumns = variableKeys;
          importTemplate[templateName] = variableKeys;
          localStorage.setItem(localStorageKey, JSON.stringify(importTemplate));
        }
      ), (err) => {
        this.errorHandeling(err)
      };
    }
  }

  errorHandeling(err) {
    loadingServiceHide('addwellbtn');
    if (err.error?._messages?.length > 0) {
      this._notification.error('', err.error._messages[0], {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 5000
      })
    }
    else {
      this._notification.error('', err.message, {
        nzClass: 'notification-class',
        nzPlacement: 'topRight',
        nzDuration: 5000
      })
    }

  }


}