import { Component } from '@angular/core';
import { InternalUsersWellDetailsComponent } from './i-user-well-details/i-user-well-details.component';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';
import { CommonModule } from '@angular/common';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { CommonService } from 'src/app/services/common.service';
import { ExternalUsersWellDetailsComponent } from './e-user-well-details/e-user-well-details.component';
import { environment } from 'src/environments/environment';

@Component({
  selector: 'app-well-details',
  standalone: true,
  imports: [InternalUsersWellDetailsComponent, CommonModule, NzSpinModule, ExternalUsersWellDetailsComponent],
  templateUrl: './well-details.component.html',
  styleUrl: './well-details.component.less'
})
export class WellDetailsComponent {
  environment = environment;
  isWebpageLoader: boolean = false;
  constructor(public _internalUserCommonService: InternalUserCommonService,
    public _commonService: CommonService
  ) {

  }


}
