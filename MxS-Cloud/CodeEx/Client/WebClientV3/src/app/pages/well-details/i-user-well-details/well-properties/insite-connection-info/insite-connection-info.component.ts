import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { SaveWellService } from 'src/app/services/save-well.service';

@Component({
  selector: 'app-insite-connection-info',
  standalone: true,
  imports: [CommonModule,NzFormModule,FormsModule,NzInputModule],
  templateUrl: './insite-connection-info.component.html',
  styleUrls: ['./insite-connection-info.component.less']
})

export class InsiteConnectionInfoComponent {

  constructor(
    public _internalUserCommonService: InternalUserCommonService,
    public _saveWellService: SaveWellService) {
  }

  onFocusImportADIServer(id: any) {
    let value = this._internalUserCommonService.selectedWellDataForInternalUser.ImportADIServer;
    //this._saveWellService.GenerateUpdateQuery(value,'Well', 'ImportADIServer', id);
  }
  
}
