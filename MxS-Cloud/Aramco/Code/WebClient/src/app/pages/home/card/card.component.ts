import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NgxEchartsModule } from 'ngx-echarts';
import { NgZorroAntdModule } from '../../../shared/shared-module/ng-zorro-antd.module';
import { CommonService } from '../../../services/common.services';
import { CdkFixedSizeVirtualScroll, CdkVirtualForOf, CdkVirtualScrollViewport } from '@angular/cdk/scrolling';
import { CommunicationService } from '../../../services/communication.services';

@Component({
  selector: 'app-card',
  imports: [CommonModule, NgZorroAntdModule, FormsModule, ReactiveFormsModule, NgxEchartsModule, CdkVirtualScrollViewport, CdkFixedSizeVirtualScroll, CdkVirtualForOf],
  templateUrl: './card.component.html',
  styleUrl: './card.component.less'
})
export class CardComponent {

  constructor(public _commonService: CommonService, private _communicationService: CommunicationService) {

  }

  getAllServiceCompanyNames(companies: any[]): string {
    return companies.map(company => this._commonService.formatName(company?.name)).join(', ');
  }

  InitiateRunMSA(well: any) {
    this._communicationService.ProcessWellboreForMSA(well.wellboreInfo.wellboreId.value).subscribe((data: any) => {
      if(data){
        this._commonService.showNotification('success', 'MSA Initiated for '+ well.wellboreInfo.wellboreId.value, '')
      }
      else{
        this._commonService.showNotification('error', 'Failed to Initiate MSA for '+ well.wellboreInfo.wellboreId.value, '')
      }

    });
  }


}
